using System;
using System.Collections;
using System.IO;
using System.Linq;
using ProjectLimitless.Core;
using ProjectLimitless.Player;
using ProjectLimitless.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.LowLevel;
using Object = UnityEngine.Object;

namespace ProjectLimitless.EditorTools
{
    /// <summary>격리 Save로 물리 Trigger 전환과 도착 자동 저장을 검증하고 월드 카메라 화면을 기록합니다.</summary>
    [InitializeOnLoad]
    public static class Chapter4MapAudit
    {
        private const string Key = "Limitless.Chapter4MapAudit";
        private const string Village = "World_StarterVillage";
        private const string Prefix = "World_Chapter4_";
        private static readonly string Root = Path.GetFullPath("Chapter4Evidence");
        private static IEnumerator sequence;
        private static double deadline;
        private static readonly System.Collections.Generic.List<string> Checks = new();

        static Chapter4MapAudit()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Key, false)) return;
                GameSaveService.AuditSaveDirectory = Path.Combine(Root, "AuditSaves");
                UserSettingsService.BeginAudit(Path.Combine(Root, "AuditSettings"));
                UserSettingsService.SetMuteAll(true);
                Application.runInBackground = true;
                deadline = EditorApplication.timeSinceStartup + 180;
                Checks.Clear();
                sequence = Run();
                EditorApplication.update += Tick;
            };
        }

        public static void RunBatch()
        {
            if (!Application.isBatchMode || !Application.dataPath.Contains("chapter4-maps-"))
                throw new InvalidOperationException("Chapter4 격리 배치에서만 검증합니다.");
            Directory.CreateDirectory(Root);
            File.Delete(Path.Combine(Root, "IntegratedPASS.txt"));
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SessionState.SetBool(Key, true);
            EditorApplication.EnterPlaymode();
        }

        private static void Tick()
        {
            try
            {
                if (EditorApplication.timeSinceStartup > deadline) throw new TimeoutException("검증 시간 제한");
                if (sequence.MoveNext()) return;
                Finish(0);
            }
            catch (Exception failure)
            {
                Debug.LogException(failure);
                Finish(1);
            }
        }

        private static void Finish(int code)
        {
            EditorApplication.update -= Tick;
            SessionState.SetBool(Key, false);
            File.WriteAllLines(Path.Combine(Root, "Checks.txt"), Checks);
            GameSaveService.FinishAudit();
            EditorApplication.Exit(code);
        }

        private static IEnumerator Run()
        {
            string[] route =
            {
                Village, Prefix + "F1", Prefix + "F2", Prefix + "Lumiterra",
                Prefix + "PaulHome", Prefix + "Lumiterra", Prefix + "Workshop", Prefix + "Lumiterra",
                Prefix + "F3", Prefix + "B1", Prefix + "B2", Prefix + "B1", Prefix + "F3",
                Prefix + "Lumiterra", Prefix + "F2", Prefix + "F1", Village
            };
            GameSessionData.Reset();
            GameSaveService.SelectSlot(1);
            GameSessionData.ConfigurePlayer(PlayerVisualType.Male, "Chapter4 QA");
            GameSessionData.SelectPlayerPath("path.mobility");
            GameSessionData.SelectJob("fighter");
            SceneManager.LoadSceneAsync(Village);
            var photographed = new System.Collections.Generic.HashSet<string>();

            for (int i = 0; i < route.Length; i++)
            {
                string sceneName = route[i];
                float cutoff = Time.realtimeSinceStartup + 15;
                while (SceneManager.GetActiveScene().name != sceneName && Time.realtimeSinceStartup < cutoff)
                    yield return null;
                Check(SceneManager.GetActiveScene().name == sceneName, "Scene " + sceneName);
                for (int frame = 0; frame < 8; frame++) yield return null;
                var player = Object.FindAnyObjectByType<PlayerController>();
                Check(player != null, "Player " + sceneName);
                Check(SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(root =>
                        root.GetComponentsInChildren<Transform>(true))
                    .All(child => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject) == 0),
                    "Missing Script 0 " + sceneName);

                if (i > 0)
                {
                    Check(GameSaveService.TryLoadSlot(1, out var saved) && saved.CurrentSceneId == sceneName,
                        "도착 자동저장·다시 읽기 " + sceneName);
                    Check(string.IsNullOrEmpty(GameSessionData.PendingSpawnPointId), "Spawn 소비 " + sceneName);
                }


                if (i == 2 || i == 9 || i == 10)
                {
                    // 실제 PlayerController가 Rigidbody2D 이동을 수행합니다. 통과 후 반대 방향으로 움직여 이탈도 확인합니다.
                    var start = (Vector2)player.transform.position;
                    var waypoints = i == 2
                        ? new[] { new Vector2(-9, -.5f), new Vector2(-9, .3f), new Vector2(-9, -.5f),
                            new Vector2(11, -.5f), new Vector2(10, -.5f) }
                        : new[] { new Vector2(0, i == 9 ? -9f : -10.5f), new Vector2(0, i == 9 ? -8f : -9.5f) };
                    foreach (var targetPoint in waypoints)
                    {
                        float movementEnd = Time.realtimeSinceStartup + 14;
                        var body = player.GetComponent<Rigidbody2D>();
                        while (Vector2.Distance(body.position, targetPoint) > .11f && Time.realtimeSinceStartup < movementEnd)
                        {
                            Vector2 delta = targetPoint - body.position;
                            player.SetGuidedMovement(Vector2.ClampMagnitude(delta * 4, 1));
                            yield return null;
                        }
                        player.SetGuidedMovement(Vector2.zero);
                        Check(Vector2.Distance(body.position, targetPoint) <= .11f,
                            "휠체어 물리 이동 " + sceneName + " " + targetPoint + " 현재 " + body.position);
                    }
                }

                if (i == 10)
                {
                    // 슬롯을 다시 읽는 것에 더해 실제 시작 메뉴의 이어하기로 B2 좌표가 복원되는지 검사합니다.
                    Vector2 savedPoint = player.GetComponent<Rigidbody2D>().position;
                    Check(GameSaveService.SaveCurrentWorldPosition(savedPoint, sceneName), "B2 복귀 좌표 저장");
                    OpeningIntroLaunchContext.ReturnFromReplay();
                    SceneManager.LoadSceneAsync("Bootstrap");
                    cutoff = Time.realtimeSinceStartup + 15;
                    UnityEngine.UI.Button action = null;
                    while (action == null && Time.realtimeSinceStartup < cutoff)
                    {
                        action = GameObject.Find("StartMenuCanvas/SlotPanel/SlotScroll/Viewport/Content/Slot01/Action")
                            ?.GetComponent<UnityEngine.UI.Button>();
                        yield return null;
                    }
                    Check(action != null, "Bootstrap 슬롯 1 이어하기");
                    GameSessionData.Reset();
                    action.onClick.Invoke();
                    cutoff = Time.realtimeSinceStartup + 15;
                    while (SceneManager.GetActiveScene().name != sceneName && Time.realtimeSinceStartup < cutoff)
                        yield return null;
                    Check(SceneManager.GetActiveScene().name == sceneName, "이어하기 B2 복귀");
                    for (int frame = 0; frame < 8; frame++) yield return null;
                    player = Object.FindAnyObjectByType<PlayerController>();
                    Check(Vector2.Distance(player.GetComponent<Rigidbody2D>().position, savedPoint) < .15f,
                        "이어하기 B2 실제 좌표 복원");
                }
                if (sceneName != Village && photographed.Add(sceneName))
                {
                    var region = sceneName.Substring(Prefix.Length);
                    var bounds = Object.FindAnyObjectByType<WorldBounds2D>().Bounds;
                    Vector2 focus = region switch
                    {
                        "F1" => new Vector2(2, .75f),
                        "F2" => new Vector2(3f, .7f),
                        "F3" => new Vector2(10, -3.8f),
                        "B1" => new Vector2(1.4f, 3.3f),
                        "B2" => new Vector2(.1f, 7f),
                        _ => Vector2.zero
                    };
                    SetPosition(player, focus);
                    var camera = Camera.main;
                    camera.aspect = 1280f / 720f;
                    camera.transform.position = new Vector3(focus.x, focus.y, camera.transform.position.z);
                    yield return null;
                    // RenderTexture와 화면비를 미리 맞춰 실제 CameraFollow가 해당 뷰포트를 먼저 제한하게 합니다.
                    Vector2 viewport = new Vector2(camera.aspect, 1f) * camera.orthographicSize;
                    Vector2 center = camera.transform.position;
                    const float edgeTolerance = .02f;
                    Check(center.x - viewport.x >= bounds.min.x - edgeTolerance &&
                          center.x + viewport.x <= bounds.max.x + edgeTolerance &&
                          center.y - viewport.y >= bounds.min.y - edgeTolerance &&
                          center.y + viewport.y <= bounds.max.y + edgeTolerance, "16:9 카메라 경계 " + sceneName);
                    Capture(camera, region);
                    if (region == "F1" || region == "B2")
                    {
                        Vector2 detail = region == "F1" ? new Vector2(-9.2f, -2.6f) : new Vector2(.15f, -10f);
                        SetPosition(player, detail);
                        camera.transform.position = new Vector3(detail.x, detail.y, camera.transform.position.z);
                        for (int frame = 0; frame < 10; frame++) yield return null;
                        Capture(camera, region == "F1" ? "F1_Management" : "B2_Arena");
                    }
                    Debug.Log($"CHAPTER4_AUDIT_VIEW {region} {bounds.size}");
                }

                if (i + 1 >= route.Length) break;
                string next = route[i + 1];
                var gate = Object.FindObjectsByType<SceneTransitionTrigger>()
                    .FirstOrDefault(trigger =>
                        new SerializedObject(trigger).FindProperty("targetScene").stringValue == next);
                Check(gate != null, "물리 Trigger " + sceneName + " → " + next);
                SetPosition(player, gate.transform.position);
            }
            File.WriteAllText(Path.Combine(Root, "IntegratedPASS.txt"), "16 Scene Trigger transitions, 16 isolated save rereads, F2/B1/B2 guided physical movement, B2 Bootstrap Continue.");
            Debug.Log("CHAPTER4_INTEGRATED_PASS");
        }

        private static void SetPosition(PlayerController player, Vector2 point)
        {
            var body = player.GetComponent<Rigidbody2D>();
            body.position = point;
            body.linearVelocity = Vector2.zero;
            player.transform.position = point;
            Physics2D.SyncTransforms();
        }

        private static void Capture(Camera camera, string region)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            const int width = 1280, height = 720;
            var target = RenderTexture.GetTemporary(width, height, 24);
            var previous = RenderTexture.active;
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                File.WriteAllBytes(Path.Combine(Root, region + ".png"), texture.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = null;
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                Object.Destroy(texture);
            }
        }

        private static void Check(bool passed, string label)
        {
            Checks.Add((passed ? "PASS " : "FAIL ") + label);
            if (!passed) throw new InvalidOperationException(label);
        }
    }
}
