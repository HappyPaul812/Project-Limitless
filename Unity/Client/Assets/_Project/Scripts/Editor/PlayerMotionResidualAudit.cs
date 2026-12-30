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
    public static class PlayerMotionResidualAudit
    {
        private const string Armed = "PlayerMotionResidualAudit.Armed";
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private static readonly string Output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../MotionResidualEvidence"));
        private static IEnumerator routine;
        private static int exitCode = 1;

        static PlayerMotionResidualAudit()
        {
            EditorApplication.playModeStateChanged += OnState;
            EditorApplication.update += Update;
        }

        public static void Run() => Launch(false);
        public static void RunFresh() => Launch(true);

        private static void Launch(bool freshOnly)
        {
            SessionState.SetBool(Armed + ".FreshOnly", freshOnly);
            Directory.CreateDirectory(Output);
            File.Delete(Path.Combine(Output, freshOnly ? "FreshFailure.txt" : "Failure.txt"));
            string sandbox = Path.Combine(Output, "IsolatedSave-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(sandbox);
            GameSaveService.AuditSaveDirectory = sandbox;
            UserSettingsService.BeginAudit(sandbox);
            File.WriteAllText(UserSettingsService.SettingsFilePath, JsonUtility.ToJson(new UserSettingsData { MuteAll = false, BgmVolume = 0, VoiceVolume = 0, SfxVolume = 100, SkipOpeningIntro = true }));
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
                    ? VerifyFreshSlot(Resources.LoadAll<JobDefinition>("JobDefinitions").Single(j => j.JobId == "fighter"))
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
            var slime = Resources.LoadAll<MonsterDefinition>("MonsterDefinitions").Single(m => m.MonsterId == "grass_slime");
            var jobs = Resources.LoadAll<JobDefinition>("JobDefinitions").ToDictionary(j => j.JobId);
            foreach (var job in new[] { "fighter", "mage" })
            {
                GameSessionData.Reset();
                GameSessionData.ConfigurePlayer(PlayerVisualType.Male, "전투 검수");
                GameSessionData.SelectPlayerPath("path.hearing");
                GameSessionData.SelectJob(job);
                var entry = PlayerAppearanceCatalog.Load().Entries.Single(e => e.appearanceId == GameSessionData.SelectedAppearanceId);
                BattleEncounterContext.Set(slime, null, null, entry.frames[4], Vector2.zero, Vector2.zero);
                var load = SceneManager.LoadSceneAsync("Battle");
                while (!load.isDone) yield return null;
                yield return null;
                while (GameObject.Find("TieBreakOverlay") != null) yield return null;
                var scene = Object.FindAnyObjectByType<BattleSceneController>();
                scene.StopAllCoroutines();
                var views = (IDictionary)Field(scene, "combatantViews");
                var player = views.Keys.Cast<Combatant>().Single(c => c.Id == "player");
                var enemy = views.Keys.Cast<Combatant>().First(c => c.Side == BattleSide.Enemies);
                object view = views[player];
                Image image = (Image)view.GetType().GetField("SpriteImage").GetValue(view);
                if (job == "fighter")
                {
                    var names = views.Values.Cast<object>().Select(v =>
                        ((RectTransform)v.GetType().GetField("ActionRoot").GetValue(v)).Find("CombatantName").GetComponent<RectTransform>()).ToArray();
                    var sprites = views.Values.Cast<object>().Select(v =>
                        ((Image)v.GetType().GetField("SpriteImage").GetValue(v)).rectTransform).ToArray();
                    Canvas.ForceUpdateCanvases();
                    for (int i = 0; i < names.Length; i++)
                    for (int j = 0; j < sprites.Length; j++)
                        if (i != j) Require(!BoundsOf(names[i]).Overlaps(BoundsOf(sprites[j])), $"name {i} overlaps sprite {j}");
                    Capture(image.canvas, "Battle_16x9.png", 1280, 720);
                    Capture(image.canvas, "Battle_16x10.png", 1280, 800);
                }
                var actionRoot = (RectTransform)view.GetType().GetField("ActionRoot").GetValue(view);
                Vector2 home = actionRoot.anchoredPosition;
                foreach (bool skill in new[] { false, true })
                {
                    scene.StopAllCoroutines();
                    actionRoot.anchoredPosition = home;
                    SetField(scene, "actionPlaying", false);
                    SetField(scene, "currentActor", player);
                    enemy.RestoreCurrentResources(enemy.MaxHp, enemy.MaxMp);
                    string label = job + (skill ? "_skill" : "_attack");
                    Require(AudioRenderer.Start(), "AudioRenderer.Start");
                    var lines = new List<string> { "Time,Peak,HP,Sprite,Projectile" };
                    float start = Time.time;
                    try
                    {
                        if (!skill) Call(scene, "PlayBasicAttack", player, enemy, 100, null, false, false);
                        else
                        {
                            var selected = BattleSkillCatalog.GetSkills(jobs[job]).Single(x =>
                                x.Id == (job == "fighter" ? BattleSkillCatalog.FighterNandoId : BattleSkillCatalog.MageFireballId));
                            Call(scene, job == "fighter" ? "PlayFighterMeleeSkill" : "PlayFireball", player, enemy, selected);
                        }
                        for (int i = 0; i < 120; i++)
                        {
                            int count = AudioRenderer.GetSampleCountForCaptureFrame();
                            float peak = 0;
                            using (var samples = new NativeArray<float>(count * 2, Allocator.Temp))
                            {
                                Require(AudioRenderer.Render(samples), "AudioRenderer.Render");
                                for (int j = 0; j < samples.Length; j++) peak = Mathf.Max(peak, Mathf.Abs(samples[j]));
                            }
                            lines.Add(FormattableString.Invariant($"{Time.time - start:F3},{peak:F7},{enemy.CurrentHp},{image.sprite?.name},{(GameObject.Find("BattleProjectile") != null || GameObject.Find("SkillFireballProjectile") != null)}"));
                            yield return null;
                        }
                        File.WriteAllLines(Path.Combine(Output, label + ".csv"), lines);
                    }
                    finally { AudioRenderer.Stop(); }
                }
            }
        }

        private static IEnumerator VerifyFreshSlot(JobDefinition job)
        {
            Time.captureDeltaTime = 1f / 60f;
            var steps = new List<string>();
            string path = Path.Combine(Output, "FreshSlot.txt");
            void Record(string step) { steps.Add(step); File.WriteAllLines(path, steps); }

            GameSessionData.Reset();
            Require(!GameSaveService.TryLoadSlot(1, out _), "fresh isolated slot empty");
            var boot = SceneManager.LoadSceneAsync("Bootstrap");
            while (!boot.isDone) yield return null;
            for (int i = 0; i < 10; i++) yield return null;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var keyboard = InputSystem.AddDevice<Keyboard>("MotionResidualAuditKeyboard");
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Enter));
            for (int i = 0; i < 8; i++) yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            string slot = "StartMenuCanvas/SlotPanel/SlotScroll/Viewport/Content/Slot01/Action";
            for (int i = 0; i < 120 && GameObject.Find(slot) == null; i++) yield return null;
            if (GameObject.Find(slot) == null)
            {
                Call(Object.FindAnyObjectByType<BootstrapLoader>(), "CreateStartInterface", 1);
                Record("Title virtual key did not open the menu in batch. Invoked the existing slot-screen entry.");
            }
            Click(slot);
            var wait = WaitScene("CharacterCreation");
            while (wait.MoveNext()) yield return null;
            Record("Empty isolated slot 01 opened through the Bootstrap slot button.");
            var creation = Object.FindAnyObjectByType<CharacterCreationController>();
            Click("MaleButton");
            ((InputField)Field(creation, "nameInputField")).text = "신규진행검수";
            Click("StartButton");
            wait = WaitScene("PathSelection"); while (wait.MoveNext()) yield return null;
            var pathUi = Object.FindAnyObjectByType<PathSelectionController>();
            var paths = (PlayerPathDefinition[])Field(pathUi, "pathDefinitions");
            Call(pathUi, "SelectPath", Array.FindIndex(paths, p => p.Id == "path.hearing"));
            ((Button)Field(pathUi, "chooseButton")).onClick.Invoke();
            wait = WaitScene("JobSelection"); while (wait.MoveNext()) yield return null;
            var jobUi = Object.FindAnyObjectByType<JobSelectionController>();
            Call(jobUi, "SelectJob", job);
            ((Button)Field(jobUi, "nextButton")).onClick.Invoke();
            wait = WaitScene("FinalConfirmation"); while (wait.MoveNext()) yield return null;
            Click("StartButton");
            wait = WaitScene("World_StarterVillage"); while (wait.MoveNext()) yield return null;
            Require(GameSaveService.TryLoadSlot(1, out var save) && save.AppearanceId == GameSessionData.SelectedAppearanceId,
                "new game checkpoint");
            Record("Character creation UI opened World_StarterVillage and wrote slot 01 with the selected appearance.");
            var player = Object.FindAnyObjectByType<PlayerController>();
            Vector3 initial = player.transform.position;
            for (int i = 0; i < 180 && PlayerController.IsMovementLocked; i++)
            {
                if (i % 20 == 0 && DialoguePresenter.Instance?.IsOpen == true)
                    DialoguePresenter.Instance.AdvanceFromInput();
                yield return null;
            }
            bool manualMovement = false;
            foreach (Key direction in new[] { Key.RightArrow, Key.UpArrow, Key.LeftArrow, Key.DownArrow })
            {
                if (Vector3.Distance(initial, player.transform.position) > .1f) break;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(direction));
                for (int frame = 0; frame < 30; frame++)
                {
                    manualMovement |= player.HasManualMovement;
                    yield return null;
                }
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                yield return null;
            }
            Record($"Movement precheck position={player.transform.position} lock={PlayerController.IsMovementLocked} manual={manualMovement} timeScale={Time.timeScale} fixedDelta={Time.fixedDeltaTime} dialogue={DialoguePresenter.Instance?.IsOpen}.");
            if (Vector3.Distance(initial, player.transform.position) <= .1f)
            {
                foreach (Vector2 direction in new[] { Vector2.right, Vector2.up, Vector2.left, Vector2.down })
                {
                    if (Vector3.Distance(initial, player.transform.position) > .1f) break;
                    player.SetGuidedMovement(direction);
                    for (int frame = 0; frame < 30; frame++) yield return null;
                }
                player.SetGuidedMovement(Vector2.zero);
                yield return null;
            }
            Require(Vector3.Distance(initial, player.transform.position) > .1f, "real physics movement via input or guided controls");
            Record(FormattableString.Invariant($"World physics movement {initial} -> {player.transform.position}."));
            foreach (string id in new[] { MainQuest01NpcFlow.RepresentativeId, MainQuest01NpcFlow.GuardId })
            {
                var npc = Object.FindObjectsByType<VillageNpcRole>().Single(role => role.NpcId == id);
                var interaction = player.GetComponent<InteractionSystem>();
                for (int frame = 0; frame < 1400 && interaction.CurrentTarget != npc.GetComponent<NpcController>(); frame++)
                {
                    Vector2 delta = npc.transform.position - player.transform.position;
                    player.SetGuidedMovement(delta.normalized);
                    yield return null;
                }
                player.SetGuidedMovement(Vector2.zero);
                yield return null;
                Require(interaction.CurrentTarget == npc.GetComponent<NpcController>(), $"walk to {id}");
                for (int page = 0; page < 20; page++)
                {
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
                    for (int i = 0; i < 10; i++) yield return null;
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                    for (int i = 0; i < 10; i++) yield return null;
                    if (DialoguePresenter.Instance?.IsOpen == false) break;
                }
                Record($"Reached {id} and submitted normal NPC interaction.");
            }
            Require(QuestService.GetState(MainQuest01NpcFlow.QuestId) == QuestState.Completed, "Main01 complete");
            Record("Main01 completed from normal NPC interaction.");
            var walk = Walk(player, () => new Vector2(0, -5.25f), () => Mathf.Abs(player.transform.position.x) < .25f, 420);
            while (walk.MoveNext()) yield return null;
            walk = Walk(player, () => new Vector2(0, -7.4f), () => SceneManager.GetActiveScene().name != "World_StarterVillage", 420);
            while (walk.MoveNext()) yield return null;
            wait = WaitScene("Field_01"); while (wait.MoveNext()) yield return null;
            Record("South Gate movement reached Field_01 via the game transition trigger.");
            player = Object.FindAnyObjectByType<PlayerController>();
            Record($"Field_01 entry position={player.transform.position}.");
            Vector2 east = new Vector2(2.55f, player.transform.position.y);
            walk = Walk(player, () => east, () => player == null || Vector2.Distance(player.transform.position, east) < .18f, 240);
            while (walk.MoveNext()) yield return null;
            Vector2 pastBee = new Vector2(2.55f, 2.8f);
            walk = Walk(player, () => pastBee, () => player == null || Vector2.Distance(player.transform.position, pastBee) < .18f, 280);
            while (walk.MoveNext()) yield return null;
            walk = Walk(player, () => new Vector2(.4f, 1f),
                () => SceneManager.GetActiveScene().name != "Field_01" ||
                    QuestService.ActiveMainQuest?.CurrentObjective?.TargetId == MainQuest02FieldFlow.EncounterId, 700);
            while (walk.MoveNext()) yield return null;
            if (SceneManager.GetActiveScene().name == "Field_01")
            {
                Require(QuestService.ActiveMainQuest?.CurrentObjective?.TargetId == MainQuest02FieldFlow.EncounterId, "Main02 investigation trigger");
                Record("Main02 investigation objective advanced by physical location entry.");
                var monster = Object.FindObjectsByType<MonsterFieldController>().Single(m => m.SpawnDefinition.SpawnId == MainQuest02FieldFlow.QuestSpawnId);
                walk = Walk(player, () => monster == null ? Vector2.zero : (Vector2)monster.transform.position,
                    () => SceneManager.GetActiveScene().name != "Field_01", 700);
                while (walk.MoveNext()) yield return null;
            }
            wait = WaitScene("Battle"); while (wait.MoveNext()) yield return null;
            Record($"Battle entered from physical contact on Field_01. StableEncounterId={BattleEncounterContext.StableEncounterId}");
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
                    Capture(image.canvas, "FreshSlot_Field01_Attack.png", 1280, 720);
                }
                if (GameObject.Find("DefeatReturn") != null)
                {
                    Capture(image.canvas, "FreshSlot_Field01_Defeat.png", 1280, 720);
                    Record($"Field battle defeat. Commands={commands}, targets={targetsPressed}, attackDisplayed={attackShown}, skills={skillsUsed}.");
                    break;
                }
                yield return null;
            }
            Record($"Field battle UI commands={commands} targets={targetsPressed} attackDisplayed={attackShown} skills={skillsUsed} result={GameObject.Find("VictoryReturn") != null}. Message={((Text)Field(controller, "messageText")).text}");
            Require(attackShown && GameObject.Find("VictoryReturn") != null, "Field battle actual victory and motion");
            Click("VictoryReturn");
            wait = WaitScene("Field_01"); while (wait.MoveNext()) yield return null;
            Record("Attack sprite played, victory UI selected, and the game returned to Field_01.");
            Record($"Main02 next objective={QuestService.ActiveMainQuest?.CurrentObjective?.TargetId}.");
            InputSystem.RemoveDevice(keyboard);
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
