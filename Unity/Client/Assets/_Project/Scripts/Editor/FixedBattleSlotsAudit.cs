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
    /// <summary>고정 전투 슬롯과 승인 표시 배율을 격리 Battle Scene의 두 화면비에서 검사합니다.</summary>
    [InitializeOnLoad]
    public static class FixedBattleSlotsAudit
    {
        private const string Armed = "FixedBattleSlotsAudit.Armed";
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private static readonly string Output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../FixedBattleSlotsEvidence"));
        private static IEnumerator routine;
        private static int exitCode = 1;

        static FixedBattleSlotsAudit()
        {
            EditorApplication.playModeStateChanged += OnState;
            EditorApplication.update += Update;
        }

        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Isolated batch only.");
            Directory.CreateDirectory(Output);
            File.Delete(Path.Combine(Output, "Failure.txt"));
            string sandbox = Path.Combine(Output, "Layout-" + Guid.NewGuid().ToString("N"));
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
            if (state != PlayModeStateChange.EnteredEditMode) return;
            SessionState.SetBool(Armed, false);
            EditorApplication.Exit(exitCode);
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
            var slime = Resources.LoadAll<MonsterDefinition>("MonsterDefinitions").Single(m => m.MonsterId == "grass_slime");
            var boss = Resources.Load<MonsterDefinition>("Main28FrostTyrant/FrostTyrant");
            string[] ids = { "player", CompanionRosterService.TaeonId, CompanionRosterService.SerinId };
            var report = new List<string>();
            var homes = new Dictionary<(BattleSide, FormationSlot), Vector3>();
            for (int front = 3; front >= -1; front--)
            {
                bool bossCase = front == -1;
                int alliesFront = bossCase ? 2 : front;
                GameSessionData.Reset();
                GameSessionData.ConfigurePlayer(PlayerVisualType.Male, "배치 검수");
                GameSessionData.SelectPlayerPath("path.mobility");
                GameSessionData.SelectJob("sharpshooter");
                CompanionRosterService.UnlockIntroCompanions();
                CompanionRosterService.UnlockSerin();
                Require(CompanionRosterService.TrySetComposition(ids.Skip(1), ids.Select((id, i) =>
                    (id, row: i < alliesFront ? FormationRow.Front : FormationRow.Rear)).ToDictionary(x => x.id, x => x.row)), "ally composition");
                var entry = PlayerAppearanceCatalog.Resolve(GameSessionData.SelectedAppearanceId);
                if (bossCase) BattleEncounterContext.SetStoryEncounter(Chapter3Main28Flow.EncounterId, boss, null,
                    null, entry.frames[4], Vector2.zero, Vector2.zero);
                else BattleEncounterContext.Set(slime, null, null, entry.frames[4], Vector2.zero, Vector2.zero);
                var load = SceneManager.LoadSceneAsync("Battle");
                while (!load.isDone) yield return null;
                yield return null;
                float deadline = Time.realtimeSinceStartup + 8f;
                while (GameObject.Find("TieBreakOverlay") != null && Time.realtimeSinceStartup < deadline) yield return null;
                var scene = Object.FindAnyObjectByType<BattleSceneController>();
                scene.StopAllCoroutines();
                var views = (IDictionary)Field(scene, "combatantViews");
                var field = (RectTransform)Field(scene, "battlefieldTransform");
                if (!bossCase) ReplaceEnemyViews(scene, views, field, front);
                var members = views.Keys.Cast<Combatant>().ToArray();
                string label = bossCase ? "LargeBoss" : $"Front{front}_Rear{3 - front}";
                foreach (Combatant member in members)
                {
                    var root = ViewField<RectTransform>(views, member, "ActionRoot");
                    var image = ViewField<Image>(views, member, "SpriteImage");
                    var name = ViewField<RectTransform>(views, member, "NamePlate");
                    Require(Mathf.Abs(name.position.x - image.rectTransform.position.x) < .01f &&
                        BoundsOf(name).yMax < BoundsOf(image.rectTransform).yMin, "name directly below " + member.Id);
                    foreach (Combatant other in members.Where(c => c != member && c.Side == member.Side))
                        Require(!BoundsOf(root).Overlaps(BoundsOf(ViewField<RectTransform>(views, other, "ActionRoot"))),
                            $"{label} selectable slot rectangles do not overlap: {member.Id}, {other.Id}");
                    var size = ViewField<Vector2>(views, member, "PreferredSpriteSize");
                    if (!member.IsBoss) Require(image.rectTransform.sizeDelta == size, "full display size " + member.Id);
                    if (bossCase && member.IsBoss)
                    {
                        Rect title = BoundsOf(field.Find("FormationLane_1").GetComponent<RectTransform>());
                        Require(BoundsOf(image.rectTransform).yMax < title.yMin, "large boss remains below front row title");
                    }
                    if (member.Id == CompanionRosterService.TaeonId)
                    {
                        var idle = Resources.LoadAll<Sprite>("BattleCharacters/Taeon/Taeon_Battle_Final")
                            .Single(sprite => sprite.name == "Taeon_Idle_00");
                        Require(image.sprite.texture == idle.texture && idle.rect.size == new Vector2(209, 209) &&
                            image.rectTransform.sizeDelta == new Vector2(145,145),
                            $"official Taeon sprite at full size: {image.sprite.name} {image.rectTransform.sizeDelta}");
                    }
                    if (!bossCase)
                    {
                        var key = (member.Side, member.Slot);
                        if (homes.TryGetValue(key, out var home))
                            Require(Vector3.SqrMagnitude(home - (Vector3)root.anchoredPosition) < .01f, "same fixed slot position");
                        else homes.Add(key, root.anchoredPosition);
                    }
                    report.Add($"{label}: {member.Side}/{member.Slot} home={root.localPosition} size={image.rectTransform.sizeDelta} sprite={image.sprite.name}");
                }
                var canvas = members.Select(c => ViewField<Image>(views, c, "SpriteImage").canvas).First();
                Capture(canvas, label + "_16x9.png", 1280, 720);
                Capture(canvas, label + "_16x10.png", 1280, 800);
                if (front == 3)
                {
                    var fixedPositions = members.ToDictionary(c => c, c => ViewField<RectTransform>(views, c, "ActionRoot").localPosition);
                    var ally = members.Single(c => c.Id == CompanionRosterService.TaeonId);
                    ally.TakeDamage(ally.MaxHp, false);
                    var defeated = ViewField<BattleCharacterSpriteAnimator>(views, ally, "CharacterAnimation");
                    defeated.PlayDefeat();
                    for (int frame = 0; frame < 32; frame++) yield return null;
                    Require(defeated.IsDefeated, "Taeon defeat sprite state");
                    Call(scene, "LayoutFormation", Field(scene, "allies"));
                    foreach (Combatant member in members)
                        Require(ViewField<RectTransform>(views, member, "ActionRoot").localPosition == fixedPositions[member], "KO does not reflow slots");
                    Capture(canvas, "Knockout_16x9.png", 1280, 720);
                    Capture(canvas, "Knockout_16x10.png", 1280, 800);
                    report.Add("KO: all slot positions unchanged");
                    var target = members.First(c => c.Side == BattleSide.Enemies);
                    var presenter = scene.gameObject.AddComponent<BattleActionPresenter>();
                    foreach (var owner in members.Where(c => c.Id == "player" || c.Id == CompanionRosterService.SerinId))
                    {
                        var beast = BeastCompanionCatalog.GetEquippedOrDefault(owner);
                        bool done = false;
                        presenter.StartCoroutine(presenter.PlayBeastCompanionAssault(ViewField<RectTransform>(views, owner, "ActionRoot"),
                            ViewField<RectTransform>(views, target, "ActionRoot"), ViewField<Image>(views, target, "SpriteImage"),
                            (Font)Field(scene, "battleFont"), beast, () => 0, _ => { }, () => done = true));
                        for (int i = 0; i < 160 && (GameObject.Find($"BeastCompanion_{beast.Id}") == null ||
                            field.Find("SkillCallout") == null) && !done; i++) yield return null;
                        var callout = field.Find("SkillCallout") as RectTransform;
                        Require(callout != null && GameObject.Find($"BeastCompanion_{beast.Id}") != null, "pet and callout " + beast.Id);
                        Canvas.ForceUpdateCanvases();
                        Require(BoundsOf(callout).yMax < BoundsOf(field).yMax &&
                            !BoundsOf(callout).Overlaps(BoundsOf((RectTransform)Field(scene, "hpHudTransform"))),
                            $"callout clear of HUD: {BoundsOf(callout)}, field={BoundsOf(field)}, hud={BoundsOf((RectTransform)Field(scene, "hpHudTransform"))}");
                        Capture(canvas, $"Pet_{beast.Id}_16x9.png", 1280, 720);
                        Capture(canvas, $"Pet_{beast.Id}_16x10.png", 1280, 800);
                        for (int i = 0; i < 250 && !done; i++) yield return null;
                        report.Add($"Pet {beast.Id}: actual skill callout clear of HP HUD");
                    }
                }
                File.WriteAllLines(Path.Combine(Output, "Verification.txt"), report);
            }
            Require(homes.Count == 12, "all 12 side/row/column combinations");
        }

        // 양측에 동일한 네 편성을 재현하기 위해 같은 조우의 적 정의를 제품 View 경로로 다시 배치합니다.
        private static void ReplaceEnemyViews(BattleSceneController scene, IDictionary views, RectTransform field, int front)
        {
            var setups = (IDictionary)Field(scene, "participantSetups");
            var originals = views.Keys.Cast<Combatant>().Where(c => c.Side == BattleSide.Enemies).ToArray();
            var formation = new Formation(BattleSide.Enemies);

            for (int i = 0; i < originals.Length; i++)
            {
                var previous = originals[i];
                ViewField<RectTransform>(views, previous, "ActionRoot").gameObject.SetActive(false);
                views.Remove(previous);
                var slot = i < front ? new FormationSlot(FormationRow.Front, i) : new FormationSlot(FormationRow.Rear, i - front);
                var enemy = new Combatant(previous.Id, previous.DisplayName, previous.Side, slot, previous.MaxHp,
                    previous.Attack, previous.Agility, previous.ActionPriority, previous.BasicRange, false);
                formation.Place(enemy);
                setups.Add(enemy, setups[previous]);
            }
            Call(scene, "CreateFormationViews", field, Field(scene, "battleCanvasRect"), Field(scene, "battleFont"), formation);
        }

        private static T ViewField<T>(IDictionary views, Combatant member, string field)
        {
            object view = views[member];
            return (T)view.GetType().GetField(field).GetValue(view);
        }

        private static Rect BoundsOf(RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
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

        private static void Call(object target, string name, params object[] arguments) =>
            target.GetType().GetMethod(name, Private).Invoke(target, arguments);

        private static void Require(bool result, string check)
        {
            if (!result) throw new InvalidOperationException(check);
        }
    }
}
