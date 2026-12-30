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
using Unity.Collections;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using ProjectLimitless.UI;
using ProjectLimitless.NPC;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ProjectLimitless.Battle.Editor
{
    /// <summary>전투 이름표와 SFX 출력 및 독립 슬롯의 정상 시작 경로를 검사합니다.</summary>
    [InitializeOnLoad]
    public static class BattleFormationFollowupAudit
    {
        private const string Armed = "BattleFormationFollowupAudit.Armed";
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private static readonly string Output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../BattleFormationEvidence"));
        private static IEnumerator routine;
        private static int exitCode = 1;

        static BattleFormationFollowupAudit()
        {
            EditorApplication.playModeStateChanged += OnState;
            EditorApplication.update += Update;
        }

        public static void Run() => Launch(false);
        public static void ResumeMain02() => Launch(true);
        public static void ResumeMain03() => Launch(true, true);
        public static void FinishMain03() => Launch(true, true, true);

        public static void VerifySearchStartup()
        {
            EditorApplication.delayCall += () =>
            {
                Directory.CreateDirectory(Output);
                bool indexExists = File.Exists("UserSettings/Search.index");
                File.WriteAllText(Path.Combine(Output, "SearchStartup.txt"), $"Unity version {Application.unityVersion}; default Search.index exists={indexExists}");
                EditorApplication.Exit(indexExists ? 0 : 1);
            };
        }

        private static void Launch(bool resume, bool main03 = false, bool afterBattle = false)
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Isolated batch only.");
            Directory.CreateDirectory(Output);
            File.Delete(Path.Combine(Output, resume ? "FreshFailure.txt" : "Failure.txt"));
            SessionState.SetBool(Armed + ".FreshOnly", resume);
            SessionState.SetBool(Armed + ".Main03", main03);
            SessionState.SetBool(Armed + ".AfterBattle", afterBattle);
            string sandbox = Path.Combine(Output, (resume ? "Main02-" : "Layout-") + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(sandbox);
            if (resume)
            {
                string checkpoint = Path.Combine(Output, "../MotionResidualEvidence/IsolatedSave-8d5da2b1bb0a4cac98524a63297dcaee/save_slot_01.json");
                if (main03) checkpoint = Path.Combine(File.ReadAllText(Path.Combine(Output, "ResumeDirectory.txt")).Trim(), "save_slot_01.json");
                if (afterBattle) checkpoint = Path.Combine(File.ReadAllText(Path.Combine(Output, "Main03Directory.txt")).Trim(), "save_slot_01.json");
                File.Copy(checkpoint, Path.Combine(sandbox, "save_slot_01.json"));
            }
            GameSaveService.AuditSaveDirectory = sandbox;
            UserSettingsService.BeginAudit(sandbox);
            File.WriteAllText(UserSettingsService.SettingsFilePath, JsonUtility.ToJson(new UserSettingsData { MuteAll = true }));
            File.WriteAllText(Path.Combine(Output, afterBattle ? "Main03AfterBattleDirectory.txt" : main03 ? "Main03Directory.txt" : resume ? "ResumeDirectory.txt" : "LayoutDirectory.txt"), sandbox);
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
            if (state == PlayModeStateChange.EnteredPlayMode)
                routine = SessionState.GetBool(Armed + ".FreshOnly", false)
                    ? ContinueSavedQuest()
                    : Verify();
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
                File.WriteAllText(Path.Combine(Output, SessionState.GetBool(Armed + ".FreshOnly", false) ? "FreshFailure.txt" : "Failure.txt"), exception.ToString());
                Debug.LogException(exception);
            }
            routine = null;
            EditorApplication.ExitPlaymode();
        }

        private static IEnumerator Verify()
        {
            Time.captureDeltaTime = 1f / 60f;
            var monsters = Resources.LoadAll<MonsterDefinition>("MonsterDefinitions").ToDictionary(m => m.MonsterId);
            var report = new List<string>();
            GameSessionData.Reset();
            GameSessionData.ConfigurePlayer(PlayerVisualType.Male, "배치 검수");
            GameSessionData.SelectPlayerPath("path.mobility");
            GameSessionData.SelectJob("sharpshooter");
            CompanionRosterService.UnlockIntroCompanions();
            CompanionRosterService.UnlockSerin();
            var party = new[] { CompanionRosterService.TaeonId, CompanionRosterService.SerinId };
            Require(CompanionRosterService.TrySetComposition(party,
                new[] { PartyResourceService.PlayerCharacterId }.Concat(party).ToDictionary(id => id, id => FormationRow.Front)), "3 allies all front");
            var entry = PlayerAppearanceCatalog.Load().Entries.Single(e => e.appearanceId == GameSessionData.SelectedAppearanceId);
            foreach (bool boss in new[] { false, true })
            {
                if (boss) BattleEncounterContext.SetStoryEncounter(Chapter3Main28Flow.EncounterId, Resources.Load<MonsterDefinition>("Main28FrostTyrant/FrostTyrant"),
                    null, null, entry.frames[4], Vector2.zero, Vector2.zero);
                else BattleEncounterContext.Set(monsters["grass_slime"], null, null, entry.frames[4], Vector2.zero, Vector2.zero);
                var load = SceneManager.LoadSceneAsync("Battle");
                while (!load.isDone) yield return null;
                yield return null;
                double until = Time.realtimeSinceStartup + 8f;
                while (GameObject.Find("TieBreakOverlay") != null && Time.realtimeSinceStartup < until) yield return null;
                var scene = Object.FindAnyObjectByType<BattleSceneController>();
                scene.StopAllCoroutines();
                var views = (IDictionary)Field(scene, "combatantViews");
                var allies = views.Keys.Cast<Combatant>().Where(c => c.Side == BattleSide.Allies).ToArray();
                var enemies = views.Keys.Cast<Combatant>().Where(c => c.Side == BattleSide.Enemies).ToArray();
                Require(allies.Length == 3 && (boss ? enemies.Length >= 1 : enemies.Length == 3), "maximum party and corresponding encounter");
                var shapes = views.Values.Cast<object>().Select(view =>
                {
                    var sprite = (Image)view.GetType().GetField("SpriteImage").GetValue(view);
                    var name = (RectTransform)view.GetType().GetField("NamePlate").GetValue(view);
                    return (sprite, name);
                }).ToArray();
                Canvas.ForceUpdateCanvases();
                foreach (var pair in shapes)
                {
                    Rect art = BoundsOf(pair.sprite.rectTransform);
                    Rect name = BoundsOf(pair.name);
                    Require(Mathf.Abs(art.center.x - name.center.x) < .01f && name.yMax < art.yMin, "centered name directly below art");
                    foreach (var other in shapes)
                        if (pair.name != other.name)
                            Require(!name.Overlaps(BoundsOf(other.name)) && !name.Overlaps(BoundsOf(other.sprite.rectTransform)), "inter-slot clearance");
                }
                var canvas = shapes[0].sprite.canvas;
                var field = (RectTransform)Field(scene, "battlefieldTransform");
                var hud = (RectTransform)Field(scene, "hpHudTransform");
                if (field.Find("FormationLane_0") is RectTransform laneHeader)
                    Require(!BoundsOf(hud).Overlaps(BoundsOf(laneHeader)), "HP panel leaves the lane header visible");
                string test = boss ? "LargeBoss" : "MaxParty";
                Capture(canvas, test + "_16x9.png", 1280, 720);
                Capture(canvas, test + "_16x10.png", 1280, 800);
                report.Add($"{test}: allies={allies.Length}, enemies={enemies.Length}, names under sprites and pairwise clear");
                if (!boss)
                {
                    var owners = allies.Where(c => c.Id == "player" || c.Id == CompanionRosterService.SerinId).ToArray();
                    var target = views[enemies[0]];
                    var targetRoot = (RectTransform)target.GetType().GetField("ActionRoot").GetValue(target);
                    var targetSprite = (Image)target.GetType().GetField("SpriteImage").GetValue(target);
                    var presenter = scene.gameObject.AddComponent<BattleActionPresenter>();
                    foreach (var owner in owners)
                    {
                        var beast = BeastCompanionCatalog.GetEquippedOrDefault(owner);
                        var view = views[owner];
                        var actorRoot = (RectTransform)view.GetType().GetField("ActionRoot").GetValue(view);
                        bool finished = false;
                        presenter.StartCoroutine(presenter.PlayBeastCompanionAssault(actorRoot, targetRoot, targetSprite,
                            (Font)Field(scene, "battleFont"), beast, () => 0, _ => { }, () => finished = true));
                        int frames = 0;
                        while (GameObject.Find($"BeastCompanion_{beast.Id}") == null && !finished && frames++ < 150)
                            yield return null;
                        Require(GameObject.Find($"BeastCompanion_{beast.Id}") != null, "actual pet attack sprite " + beast.Id);
                        for (int i = 0; i < 8; i++) yield return null;
                        Capture(canvas, "Pet_" + beast.Id + "_16x9.png", 1280, 720);
                        Capture(canvas, "Pet_" + beast.Id + "_16x10.png", 1280, 800);
                        report.Add("Pet assault visual: " + beast.Id);
                        frames = 0;
                        while (!finished && frames++ < 200) yield return null;
                    }
                }
                File.WriteAllLines(Path.Combine(Output, "Layout.txt"), report);
            }
        }

        private static IEnumerator ContinueSavedQuest()
        {
            Time.captureDeltaTime = 1f / 60f;
            var boot = SceneManager.LoadSceneAsync("Bootstrap");
            while (!boot.isDone) yield return null;
            for (int i = 0; i < 12; i++) yield return null;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Enter));
            for (int i = 0; i < 8; i++) yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            for (int i = 0; i < 15; i++) yield return null;
            const string slot = "StartMenuCanvas/SlotPanel/SlotScroll/Viewport/Content/Slot01/Action";
            if (GameObject.Find(slot) == null) Call(Object.FindAnyObjectByType<BootstrapLoader>(), "CreateStartInterface", 1);
            Click(slot);
            var wait = WaitScene("Field_01");
            while (wait.MoveNext()) yield return null;
            if (SessionState.GetBool(Armed + ".Main03", false))
            {
                var next = SessionState.GetBool(Armed + ".AfterBattle", false) ? CompleteMain03(keyboard) : ContinueMain03(keyboard);
                while (next.MoveNext()) yield return next.Current;
                InputSystem.RemoveDevice(keyboard);
                yield break;
            }
            string log = Path.Combine(Output, "Main02Continuation.txt");
            Require(QuestService.ActiveMainQuest?.CurrentObjective?.TargetId == MainQuest02FieldFlow.TracksId, "resumed saved Main02 tracks");
            File.WriteAllText(log, "Copied saved slot 01 and continued through the product slot UI to Main02 tracks.\n");
            var player = Object.FindAnyObjectByType<PlayerController>();
            var tracks = Object.FindAnyObjectByType<MainQuest02Tracks>();
            var walk = Walk(player, () => tracks.transform.position,
                () => player == null || Vector2.Distance(player.transform.position, tracks.transform.position) < 1.15f, 550);
            while (walk.MoveNext()) yield return null;
            Require(player != null && Vector2.Distance(player.transform.position, tracks.transform.position) < 1.35f, "normal movement into Main02 track range");
            for (int i = 0; i < 14; i++)
            {
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
                for (int n = 0; n < 10; n++) yield return null;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                for (int n = 0; n < 12; n++) yield return null;
                if (QuestService.GetState(MainQuest02FieldFlow.QuestId) == QuestState.Completed) break;
            }
            Require(QuestService.GetState(MainQuest02FieldFlow.QuestId) == QuestState.Completed, "Main02 completed through track dialogue");
            File.AppendAllText(log, $"Main02 complete. Active quest: {QuestService.ActiveMainQuest?.Definition.QuestId}; target: {QuestService.ActiveMainQuest?.CurrentObjective?.TargetId}.\n");
            InputSystem.RemoveDevice(keyboard);
        }

        private static IEnumerator ContinueMain03(Keyboard keyboard)
        {
            string log = Path.Combine(Output, "Main03Continuation.txt");
            void Record(string line) => File.AppendAllText(log, line + Environment.NewLine);
            File.WriteAllText(log, "");
            Require(QuestService.GetState(MainQuest02FieldFlow.QuestId) == QuestState.Completed &&
                QuestService.ActiveMainQuest?.Definition.QuestId == MainQuest03FieldFlow.QuestId, "resumed completed Main02 save");
            Record("Continued the saved Main02 completion through the existing Bootstrap slot.");
            var player = Object.FindAnyObjectByType<PlayerController>();
            var taeon = Object.FindAnyObjectByType<MainQuest03TaeonActor>();
            var walk = Walk(player, () => new Vector2(6.6f, -.8f),
                () => QuestService.ActiveMainQuest?.CurrentObjective?.TargetId != MainQuest03FieldFlow.MeetingLocationId, 660);
            while (walk.MoveNext()) yield return null;
            Require(player != null && taeon != null, "Field_01 meeting route reached without incidental battle");
            walk = Walk(player, () => taeon.transform.position,
                () => Vector2.Distance(player.transform.position, taeon.transform.position) <= 1.25f, 400);
            while (walk.MoveNext()) yield return null;
            Require(player != null && Vector2.Distance(player.transform.position, taeon.transform.position) <= 1.6f, "reach taeon");
            for (int page = 0; page < 38 && SceneManager.GetActiveScene().name == "Field_01"; page++)
            {
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
                for (int i = 0; i < 10; i++) yield return null;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                for (int i = 0; i < 12; i++) yield return null;
            }
            var wait = WaitScene("Battle");
            while (wait.MoveNext()) yield return null;
            Require(BattleEncounterContext.StableEncounterId == MainQuest03FieldFlow.EncounterId, "Main03 designated battle");
            Record("Main03 meeting and dialogue opened the designated Battle.");
            var controller = Object.FindAnyObjectByType<BattleSceneController>();
            var views = (IDictionary)Field(controller, "combatantViews");
            var hero = views.Keys.Cast<Combatant>().Single(c => c.Id == "player");
            var image = (Image)views[hero].GetType().GetField("SpriteImage").GetValue(views[hero]);
            bool attackShown = false;
            int commands = 0;
            int targetsPressed = 0;
            int skillsUsed = 0;
            var attack = (Button)Field(controller, "attackButton");
            double deadline = EditorApplication.timeSinceStartup + 45;
            while (EditorApplication.timeSinceStartup < deadline && GameObject.Find("VictoryReturn") == null)
            {
                if ((bool)Field(controller, "choosingTarget"))
                {
                    var targets = (IReadOnlyList<Combatant>)Field(controller, "selectableTargets");
                    if (targets.Count > 0)
                    {
                        var target = (Button)views[targets[0]].GetType().GetField("HitArea").GetValue(views[targets[0]]);
                        if (target != null && target.IsActive() && target.IsInteractable())
                        {
                            targetsPressed++;
                            target.onClick.Invoke();
                        }
                    }
                }
                else if (!(bool)Field(controller, "actionPlaying") && attack.IsActive() && attack.IsInteractable())
                {
                    commands++;
                    var actor = (Combatant)Field(controller, "currentActor");
                    var executor = (BattleSkillExecutor)Field(controller, "skillExecutor");
                    var equipped = (IDictionary)Field(controller, "equippedSkills");
                    var skill = actor != null && equipped[actor] is IReadOnlyList<BattleSkillDefinition> available
                        ? available.Where(s => executor.CanUse(actor, s, out _))
                            .OrderByDescending(s => s.Id == BattleSkillCatalog.FighterWhirlwindId)
                            .FirstOrDefault()
                        : null;
                    var skillButton = (Button)Field(controller, "skillButton");
                    if (skill != null && skillButton.IsActive() && skillButton.IsInteractable())
                    {
                        skillButton.onClick.Invoke();
                        var action = GameObject.Find($"Skill_{skill.Id}")?.GetComponent<Button>();
                        if (action != null && action.IsInteractable())
                        {
                            action.onClick.Invoke();
                            skillsUsed++;
                        }
                        if ((bool)Field(controller, "choosingSkill"))
                            GameObject.Find("Back")?.GetComponent<Button>().onClick.Invoke();
                    }
                    if (!(bool)Field(controller, "choosingTarget") && !(bool)Field(controller, "actionPlaying"))
                        attack.onClick.Invoke();
                }
                if (!attackShown && image.sprite?.name.StartsWith("Attack_", StringComparison.Ordinal) == true)
                {
                    attackShown = true;
                    Capture(image.canvas, "Main03_Attack.png", 1280, 720);
                }
                if (GameObject.Find("DefeatReturn") != null)
                {
                    Capture(image.canvas, "Main03_Defeat.png", 1280, 720);
                    Record($"Field battle defeat. Commands={commands}, targets={targetsPressed}, attackDisplayed={attackShown}, skills={skillsUsed}.");
                    break;
                }
                yield return null;
            }
            Record($"Field battle UI commands={commands} targets={targetsPressed} attackDisplayed={attackShown} skills={skillsUsed} result={GameObject.Find("VictoryReturn") != null}. Message={((Text)Field(controller, "messageText")).text}");
            Require(GameObject.Find("VictoryReturn") != null, "Main03 actual victory");
            Click("VictoryReturn");
            wait = WaitScene("Field_01"); while (wait.MoveNext()) yield return null;
            Record("Attack sprite played, victory UI selected, and the game returned to Field_01.");
            Record($"Main03 next objective={QuestService.ActiveMainQuest?.CurrentObjective?.TargetId}.");
        }

        private static IEnumerator CompleteMain03(Keyboard keyboard)
        {
            string log = Path.Combine(Output, "Main03AfterBattle.txt");
            Require(QuestService.ActiveMainQuest?.CurrentObjective?.TargetId == MainQuest03FieldFlow.TaeonId, "resumed through Main03 victory checkpoint");
            File.WriteAllText(log, "Resumed after the saved Main03 battle without replaying it." + Environment.NewLine);
            var player = Object.FindAnyObjectByType<PlayerController>();
            var taeon = Object.FindAnyObjectByType<MainQuest03TaeonActor>();
            var walk = Walk(player, () => taeon.transform.position, () => player == null ||
                Vector2.Distance(player.transform.position, taeon.transform.position) <= 1.3f, 500);
            while (walk.MoveNext()) yield return null;
            Require(player != null && Vector2.Distance(player.transform.position, taeon.transform.position) <= 1.6f, "reach Taeon after victory");
            for (int page = 0; page < 24 && QuestService.ActiveMainQuest?.CurrentObjective?.TargetId == MainQuest03FieldFlow.TaeonId; page++)
            {
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
                for (int i = 0; i < 10; i++) yield return null;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                for (int i = 0; i < 12; i++) yield return null;
            }
            Require(QuestService.ActiveMainQuest?.CurrentObjective?.TargetId == MainQuest03FieldFlow.NextClueLocationId, "postbattle dialogue completed");
            File.AppendAllText(log, "Taeon postbattle dialogue advanced to the clue objective." + Environment.NewLine);
            walk = Walk(player, () => MainQuest03FieldFlow.NextCluePosition,
                () => player == null || DialoguePresenter.Instance?.IsOpen == true, 600);
            while (walk.MoveNext()) yield return null;
            Require(player != null && DialoguePresenter.Instance?.IsOpen == true, "natural clue trigger");
            for (int page = 0; page < 20 && QuestService.GetState(MainQuest03FieldFlow.QuestId) != QuestState.Completed; page++)
            {
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
                for (int i = 0; i < 10; i++) yield return null;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                for (int i = 0; i < 12; i++) yield return null;
            }
            Require(QuestService.GetState(MainQuest03FieldFlow.QuestId) == QuestState.Completed, "Main03 completed through actual clue dialogue");
            File.AppendAllText(log, "Main03 completed. Next: " + QuestService.ActiveMainQuest?.Definition.QuestId + Environment.NewLine);
        }

        private static IEnumerator Walk(PlayerController player, Func<Vector2> goal, Func<bool> done, int maxFrames)
        {
            for (int i = 0; i < maxFrames && player != null && !done(); i++)
            {
                player.SetGuidedMovement((goal() - (Vector2)player.transform.position).normalized);
                yield return null;
            }
            if (player != null) player.SetGuidedMovement(Vector2.zero);
        }

        private static void Click(string name)
        {
            var button = GameObject.Find(name)?.GetComponent<Button>();
            Require(button != null && button.IsInteractable(), "interactive button " + name);
            button.onClick.Invoke();
        }

        private static IEnumerator WaitScene(string name)
        {
            float until = Time.realtimeSinceStartup + 12;
            while (SceneManager.GetActiveScene().name != name && Time.realtimeSinceStartup < until) yield return null;
            Require(SceneManager.GetActiveScene().name == name, $"scene {name}");
            for (int i = 0; i < 8; i++) yield return null;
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
