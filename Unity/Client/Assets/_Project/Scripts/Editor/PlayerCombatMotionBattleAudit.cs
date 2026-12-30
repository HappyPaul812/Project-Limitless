using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ProjectLimitless.Core;
using ProjectLimitless.Monster;
using ProjectLimitless.Player;
using ProjectLimitless.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ProjectLimitless.Battle.Editor
{
    /// <summary>격리 Battle Scene에서 선택 조합, 실전 공격과 HP 전환, 네 클립의 표시 프레임을 확인합니다.</summary>
    [InitializeOnLoad]
    public static class PlayerCombatMotionBattleAudit
    {
        private const string Armed = "PlayerCombatMotionBattleAudit.Armed";
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private static readonly string Output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../MotionEvidence"));
        private static IEnumerator routine;
        private static int exitCode = 1;

        static PlayerCombatMotionBattleAudit()
        {
            EditorApplication.playModeStateChanged += OnState;
            EditorApplication.update += Update;
        }

        public static void Run()
        {
            Directory.CreateDirectory(Output);
            File.Delete(Path.Combine(Output, "Failure.txt"));
            string sandbox = Path.Combine(Output, "IsolatedSave");
            Directory.CreateDirectory(sandbox);
            GameSaveService.AuditSaveDirectory = sandbox;
            UserSettingsService.BeginAudit(sandbox);
            File.WriteAllText(UserSettingsService.SettingsFilePath, JsonUtility.ToJson(new UserSettingsData { MuteAll = true }));
            SessionState.SetBool(Armed, true);
            EditorSettings.enterPlayModeOptionsEnabled = true;
            EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
            Application.runInBackground = true;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            EditorApplication.EnterPlaymode();
        }

        private static void OnState(PlayModeStateChange state)
        {
            if (!SessionState.GetBool(Armed, false)) return;
            if (state == PlayModeStateChange.EnteredPlayMode) routine = Verify();
            if (state == PlayModeStateChange.EnteredEditMode)
            {
                SessionState.SetBool(Armed, false);
                EditorApplication.Exit(exitCode);
            }
        }

        private static void Update()
        {
            if (routine == null) return;
            try
            {
                if (routine.MoveNext()) return;
                exitCode = 0;
            }
            catch (Exception exception)
            {
                File.WriteAllText(Path.Combine(Output, "Failure.txt"), exception.ToString());
                Debug.LogException(exception);
            }
            routine = null;
            EditorApplication.ExitPlaymode();
        }

        private static IEnumerator Verify()
        {
            Time.captureDeltaTime = 1f / 60f;
            string results = Path.Combine(Output, "BattleRuntime.csv");
            File.WriteAllText(results, "AppearanceId,Row,Idle,Attack,Skill,Hit,KO,Revive,ImpactSeconds,ImpactSprite\n");
            var entries = PlayerAppearanceCatalog.Load().Entries;
            Require(entries.Count == 50, "Official catalog size");
            var monster = Resources.LoadAll<MonsterDefinition>("MonsterDefinitions").Single(m => m.MonsterId == "grass_slime");
            var jobs = Resources.LoadAll<JobDefinition>("JobDefinitions").ToDictionary(job => job.JobId);
            int combination = 0;
            foreach (var entry in entries)
            {
                string id = entry.appearanceId;
                GameSessionData.Reset();
                GameSessionData.ConfigurePlayer(Enum.Parse<PlayerVisualType>(entry.gender), "전투 모션 검수");
                GameSessionData.SelectPlayerPath(entry.PathStableId);
                GameSessionData.SelectJob(entry.JobStableId);
                Require(GameSessionData.SelectedAppearanceId == id, $"{id} selected");
                var row = combination++ % 2 == 0 ? FormationRow.Front : FormationRow.Rear;
                Require(CompanionRosterService.TrySetComposition(Array.Empty<string>(),
                    new Dictionary<string, FormationRow> { [PartyResourceService.PlayerCharacterId] = row }), $"{id} formation");
                Sprite idle = entry.frames[4];
                BattleEncounterContext.Set(monster, null, null, idle, Vector2.zero, Vector2.zero);
                IEnumerator load = LoadBattle();
                while (load.MoveNext()) yield return load.Current;
                var scene = Object.FindAnyObjectByType<BattleSceneController>();
                Require(scene != null, $"{id} BattleSceneController");
                var views = (IDictionary)Field(scene, "combatantViews");
                var player = views.Keys.Cast<Combatant>().Single(c => c.Id == "player");
                var enemy = views.Keys.Cast<Combatant>().First(c => c.Side == BattleSide.Enemies);
                Require(player.Slot.Row == row, $"{id} real formation row");
                object view = views[player];
                Image image = (Image)view.GetType().GetField("SpriteImage").GetValue(view);
                var motion = image.GetComponent<BattleCharacterSpriteAnimator>();
                Require(motion != null && motion.IsConfigured && image.sprite == idle, $"{id} initial Idle");
                var canvas = image.canvas;
                bool representative = id.EndsWith("hearing.fighter.male", StringComparison.Ordinal) ||
                    (entry.PathStableId == "path.mobility" && entry.JobStableId == "healer" && entry.gender == "Male");

                if (representative)
                {
                    float readyDeadline = Time.realtimeSinceStartup + 8f;
                    while (GameObject.Find("TieBreakOverlay") != null && Time.realtimeSinceStartup < readyDeadline)
                        yield return null;
                    Require(GameObject.Find("TieBreakOverlay") == null, $"{id} tie-break overlay cleared");
                }

                // 공격은 Battle의 실제 피해 연출 진입점을 통과합니다. 다음 Scene에서는 검수 세션을 다시 초기화합니다.
                scene.StopAllCoroutines();
                var actionRoot = (RectTransform)view.GetType().GetField("ActionRoot").GetValue(view);
                Vector2 home = actionRoot.anchoredPosition;
                int enemyHp = enemy.CurrentHp;
                float started = Time.time;
                float impactSeconds = -1f;
                string impactSprite = string.Empty;
                enemy.HpChanged += () =>
                {
                    if (impactSeconds >= 0f) return;
                    impactSeconds = Time.time - started;
                    impactSprite = image.sprite?.name;
                };
                Call(scene, "PlayBasicAttack", player, enemy, 100, null, false, false);
                IEnumerator wait = Observe(image, id, "Attack", 4, representative ? canvas : null);
                while (wait.MoveNext()) yield return wait.Current;
                float impactDeadline = Time.realtimeSinceStartup + 5f;
                while (enemy.CurrentHp == enemyHp && Time.realtimeSinceStartup < impactDeadline) yield return null;
                Require(enemy.CurrentHp < enemyHp, $"{id} attack impact");
                scene.StopAllCoroutines();

                // 스킬은 종류에 따라 기존 Battle의 실제 시전 진입점을 사용합니다.
                actionRoot.anchoredPosition = home;
                SetField(scene, "actionPlaying", false);
                SetField(scene, "currentActor", player);
                var (skillId, method) = entry.JobStableId switch
                {
                    "fighter" => (BattleSkillCatalog.FighterNandoId, "PlayFighterMeleeSkill"),
                    "guardian" => (BattleSkillCatalog.GuardianIronWallId, "PlayGuardianIronWall"),
                    "healer" => (BattleSkillCatalog.HealerHealingLightId, "PlayHealingLight"),
                    "sharpshooter" => (BattleSkillCatalog.SharpshooterAimId, "PlayAimedShot"),
                    _ => (BattleSkillCatalog.MageFireballId, "PlayFireball")
                };
                var skill = BattleSkillCatalog.GetSkills(jobs[entry.JobStableId]).Single(s => s.Id == skillId);
                if (entry.JobStableId == "guardian") Call(scene, method, skill);
                else if (entry.JobStableId == "healer")
                {
                    player.TakeDamage(15);
                    Call(scene, method, player, player, skill);
                }
                else
                {
                    enemy.RestoreCurrentResources(enemy.MaxHp, enemy.MaxMp);
                    Call(scene, method, player, enemy, skill);
                }
                wait = Observe(image, id, "Skill", 4, representative ? canvas : null);
                while (wait.MoveNext()) yield return wait.Current;

                float skillDeadline = Time.realtimeSinceStartup + 5f;
                while ((bool)Field(scene, "actionPlaying") && Time.realtimeSinceStartup < skillDeadline) yield return null;
                Require(!(bool)Field(scene, "actionPlaying"), $"{id} completed skill action");
                scene.StopAllCoroutines();
                actionRoot.anchoredPosition = home;
                player.TakeDamage(1);
                Call(scene, "RefreshCombatantViews", new object[] { null });
                wait = Observe(image, id, "Hit", 2, representative ? canvas : null);
                while (wait.MoveNext()) yield return wait.Current;

                player.TakeDamage(player.MaxHp, false);
                Call(scene, "RefreshCombatantViews", new object[] { null });
                wait = Observe(image, id, "KO", 3, representative ? canvas : null);
                while (wait.MoveNext()) yield return wait.Current;
                float until = Time.time + .3f;
                while (Time.time < until) yield return null;
                Require(motion.IsDefeated && image.sprite.name == "KO_03", $"{id} KO hold");
                Call(player, "Revive", .25f);
                Call(scene, "RefreshCombatantViews", new object[] { null });
                Require(!motion.IsDefeated && image.sprite == idle, $"{id} revived Idle");
                if (representative)
                {
                    Capture(canvas, id + "_Idle_16x9.png", 1280, 720);
                    Capture(canvas, id + "_Idle_16x10.png", 1280, 800);
                }
                File.AppendAllText(results, FormattableString.Invariant(
                    $"{id},{player.Slot.Row},PASS,PASS,PASS,PASS,PASS,PASS,{impactSeconds:F3},{impactSprite}\n"));
            }

            IEnumerator regression = VerifyChapterEncounters(entries[0]);
            while (regression.MoveNext()) yield return regression.Current;
        }

        // 각 장에서 다른 기존 조우 경로를 실제 Battle Scene으로 열어 참가자·UI·기본 공격 연결을 확인합니다.
        private static IEnumerator VerifyChapterEncounters(PlayerAppearanceCatalog.Entry entry)
        {
            var monsters = Resources.LoadAll<MonsterDefinition>("MonsterDefinitions").ToDictionary(monster => monster.MonsterId);
            var chapter4 = Resources.Load<FieldMonsterSpawnDefinition>("Chapter4Encounters/ch4_armored_rabbit");
            var cases = new[]
            {
                (1, MainQuest03EncounterBridge.EncounterId, monsters["grass_slime"], (FieldMonsterSpawnDefinition)null),
                (2, Chapter2Main20Flow.EncounterId, monsters["veinfire_colossus"], (FieldMonsterSpawnDefinition)null),
                (3, Chapter3Main22Flow.EncounterId, monsters["frost_vole"], (FieldMonsterSpawnDefinition)null),
                (4, chapter4.SpawnId, chapter4.Monster, chapter4)
            };
            string results = Path.Combine(Output, "ChapterBattles.csv");
            File.WriteAllText(results, "Chapter,Encounter,Row,Allies,Enemies,BasicAttack\n");
            foreach (var (chapter, encounter, monster, spawn) in cases)
            {
                GameSessionData.Reset();
                GameSessionData.ConfigurePlayer(Enum.Parse<PlayerVisualType>(entry.gender), "전투 회귀 검수");
                GameSessionData.SelectPlayerPath(entry.PathStableId);
                GameSessionData.SelectJob(entry.JobStableId);
                BattleEncounterContext.SetStoryEncounter(encounter, monster, spawn, null, entry.frames[4], Vector2.zero, Vector2.zero);
                var load = LoadBattle();
                while (load.MoveNext()) yield return load.Current;
                var scene = Object.FindAnyObjectByType<BattleSceneController>();
                Require(scene != null && BattleEncounterContext.StableEncounterId == encounter, encounter);
                var views = (IDictionary)Field(scene, "combatantViews");
                var allies = views.Keys.Cast<Combatant>().Where(c => c.Side == BattleSide.Allies).ToArray();
                var enemies = views.Keys.Cast<Combatant>().Where(c => c.Side == BattleSide.Enemies).ToArray();
                var player = allies.Single(c => c.Id == "player");
                var target = enemies.First(c => c.IsAlive);
                var playerView = views[player];
                var image = (Image)playerView.GetType().GetField("SpriteImage").GetValue(playerView);
                Require(image.sprite == entry.frames[4], $"{encounter} official Idle");
                Require(image.canvas != null, $"{encounter} battle canvas");
                float openDeadline = Time.realtimeSinceStartup + 8f;
                while (GameObject.Find("TieBreakOverlay") != null && Time.realtimeSinceStartup < openDeadline) yield return null;
                scene.StopAllCoroutines();
                int hp = target.CurrentHp;
                Call(scene, "PlayBasicAttack", player, target, 100, null, false, false);
                var observed = Observe(image, entry.appearanceId, "Attack", 4, null);
                while (observed.MoveNext()) yield return observed.Current;
                float hitDeadline = Time.realtimeSinceStartup + 5f;
                while (hp == target.CurrentHp && Time.realtimeSinceStartup < hitDeadline) yield return null;
                Require(hp > target.CurrentHp, $"{encounter} damage");
                Capture(image.canvas, $"Chapter{chapter}_Battle.png", 1280, 720);
                File.AppendAllText(results, $"{chapter},{encounter},{player.Slot.Row},{allies.Length},{enemies.Length},PASS\n");
            }
        }

        private static IEnumerator LoadBattle()
        {
            var load = SceneManager.LoadSceneAsync("Battle");
            while (!load.isDone) yield return null;
            yield return null;
        }

        private static IEnumerator Observe(Image image, string id, string motion, int count, Canvas canvas)
        {
            var seen = new HashSet<Sprite>();
            float deadline = Time.realtimeSinceStartup + 10f;
            while (seen.Count < count && Time.realtimeSinceStartup < deadline)
            {
                Sprite sprite = image.sprite;
                if (sprite != null && sprite.name.StartsWith(motion + "_", StringComparison.Ordinal) && seen.Add(sprite))
                {
                    var expected = Resources.Load<Sprite>($"PlayerCombatMotions/{id}/{motion}_{seen.Count:00}");
                    Require(sprite == expected, $"{id} {motion} frame {seen.Count}");
                    if (canvas != null) Capture(canvas, $"{id}_{sprite.name}.png", 1280, 720);
                }
                yield return null;
            }
            Require(seen.Count == count, $"{id} {motion} saw {seen.Count}/{count} frames, final sprite {image.sprite?.name}");
        }

        private static void Capture(Canvas canvas, string name, int width, int height)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            var cameraObject = new GameObject("PlayerCombatMotionAuditCamera", typeof(Camera));
            var camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            var render = new RenderTexture(width, height, 24);
            var oldTarget = RenderTexture.active;
            var oldMode = canvas.renderMode;
            var oldCamera = canvas.worldCamera;
            float oldDistance = canvas.planeDistance;
            var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = render;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 5;
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = render;
                image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                image.Apply();
                File.WriteAllBytes(Path.Combine(Output, name), image.EncodeToPNG());
            }
            finally
            {
                canvas.renderMode = oldMode;
                canvas.worldCamera = oldCamera;
                canvas.planeDistance = oldDistance;
                RenderTexture.active = oldTarget;
                camera.targetTexture = null;
                render.Release();
                Object.Destroy(render);
                Object.Destroy(image);
                Object.Destroy(cameraObject);
            }
        }

        private static object Field(object target, string name) => target.GetType().GetField(name, Private).GetValue(target);
        private static void SetField(object target, string name, object value) =>
            target.GetType().GetField(name, Private).SetValue(target, value);

        private static void Call(object target, string name, params object[] arguments) =>
            target.GetType().GetMethod(name, Private).Invoke(target, arguments);

        private static void Require(bool result, string check)
        {
            if (!result) throw new InvalidOperationException(check);
        }
    }
}
