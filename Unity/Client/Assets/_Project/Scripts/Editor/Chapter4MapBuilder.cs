using System;
using System.IO;
using System.Linq;
using ProjectLimitless.CameraSystem;
using ProjectLimitless.Player;
using ProjectLimitless.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ProjectLimitless.EditorTools
{
    /// <summary>승인 Sprite를 참조하여 Chapter4 전용 씬을 생성하고 출입구 여유를 검사합니다.</summary>
    public static partial class Chapter4MapBuilder
    {
        private const string Project = "Assets/_Project/";
        private const string Art = Project + "Art/Chapter4/";
        private const string Scenes = Project + "Scenes/";
        private const string Prefix = "World_Chapter4_";
        private const float GateWidth = 3.5f;
        private static Transform ground;
        private static Transform props;
        private static Transform markers;

        public static void Build()
        {
            string region = Environment.GetEnvironmentVariable("LIMITLESS_CHAPTER4_REGION");
            if (!Application.isBatchMode || string.IsNullOrWhiteSpace(region))
                throw new InvalidOperationException("Chapter4 생성은 지역을 지정한 배치 실행에서만 가능합니다.");

            if (region != "F1")
            {
                BuildFromLayout(region);
                return;
            }

            string scenePath = Scenes + Prefix + region + ".unity";
            if (File.Exists(scenePath)) throw new IOException("기존 맵 보호: " + scenePath);

            // 기존 월드의 플레이어와 카메라 설정을 재사용하여 입력과 외형 교체 동작을 유지합니다.
            var template = EditorSceneManager.OpenScene(Scenes + "World_NorthF3.unity");
            var playerRoot = Object.Instantiate(Object.FindAnyObjectByType<PlayerController>().transform.root.gameObject);
            var cameraRoot = Object.Instantiate(Camera.main.transform.root.gameObject);
            playerRoot.name = "Player";
            cameraRoot.name = "Main Camera";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.MoveGameObjectToScene(playerRoot, scene);
            SceneManager.MoveGameObjectToScene(cameraRoot, scene);
            EditorSceneManager.CloseScene(template, true);
            SceneManager.SetActiveScene(scene);

            var player = playerRoot.GetComponentInChildren<PlayerController>();
            player.transform.position = new Vector2(-17.5f, 0);
            player.GetComponent<Rigidbody2D>().position = player.transform.position;
            var camera = cameraRoot.GetComponentInChildren<Camera>();
            camera.orthographicSize = 4.5f;
            camera.transform.position = new Vector3(-12, 0, -10);
            var follow = camera.GetComponent<CameraFollow>();
            follow.SetTarget(player.transform);

            var bounds = new GameObject("World Bounds", typeof(WorldBounds2D)).GetComponent<WorldBounds2D>();
            bounds.Configure(Vector2.zero, new Vector2(40, 16));
            follow.SetWorldBounds(bounds);
            ground = new GameObject("지면").transform;
            props = new GameObject("환경 및 NPC").transform;
            markers = new GameObject("연결 예정 위치").transform;

            // 전환이 실패하면 출입구 바로 바깥의 안전벽이 맵 이탈을 막습니다.
            WorldBounds2D.CreateBoundaryColliders(bounds.transform, bounds.Bounds, .45f,
                new WorldBoundaryOpening(WorldBoundarySide.Left, 0, GateWidth),
                new WorldBoundaryOpening(WorldBoundarySide.Right, 0, GateWidth));
            Exit("서쪽 · 시작 마을", new Vector2(-20, 0), new Vector2(1, GateWidth),
                "World_StarterVillage", "Spawn_StarterVillage_FromChapter4");
            Spawn("Spawn_FromStarterVillage", new Vector2(-17.5f, 0));
            Spawn("Spawn_FromF2", new Vector2(17.5f, 0));
            Exit("동쪽 · 마력 수로", new Vector2(20, 0), new Vector2(1, GateWidth), Prefix + "F2", "Spawn_FromF1");
            Box("서쪽 출입구 끝 안전벽", new Vector2(-20.65f, 0), new Vector2(.3f, GateWidth));
            Box("동쪽 출입구 끝 안전벽", new Vector2(20.65f, 0), new Vector2(.3f, GateWidth));
            LayoutF1();

            Validate(scene, player);
            if (!EditorSceneManager.SaveScene(scene, scenePath)) throw new IOException(scenePath);
            EditorBuildSettings.scenes = EditorBuildSettings.scenes
                .Concat(new[] { new EditorBuildSettingsScene(scenePath, true) }).ToArray();
            Debug.Log("CHAPTER4_MAP_PASS " + region);
        }

        private static void LayoutF1()
        {
            const string region = "F1";
            var dirt = Load(region, "Dirt_128");
            var dirtNorth = Load(region, "Dirt_North_128");
            var dirtSouth = Load(region, "Dirt_South_128");
            var stone = Load(region, "Stone_128");
            var stoneNorth = Load(region, "Stone_North_128");
            var stoneSouth = Load(region, "Stone_South_128");
            var transition = Load(region, "Transition_Soft_128");
            var grass = new[] { Load(region, "Grass_VarA_128"), Load(region, "Grass_VarB_128") };
            for (int y = -8; y < 8; y++)
            for (int x = -20; x < 20; x++)
            {
                var position = new Vector2(x + .5f, y + .5f);
                Place(grass[(x * 7 + y * 3) & 1], position, Vector2.one, -100, ground).transform.localPosition += Vector3.forward;
                if (y < -3 || y > 2) continue;
                Sprite path = y == -3 ? (x < 0 ? dirtSouth : stoneSouth)
                    : y == 2 ? (x < 0 ? dirtNorth : stoneNorth)
                    : x < -1 ? dirt : x < 1 ? transition : stone;
                Place(path, position, Vector2.one, -99, ground).transform.localPosition += Vector3.forward * .5f;
            }

            for (int i = 0; i < 9; i++)
            {
                float x = -18 + i * 4.5f;
                Prop(region, i % 2 == 0 ? "StreetTree_A_512x640" : "StreetTree_B_512x640",
                    new Vector2(x, 5.6f), 2.1f, new Vector2(.58f, .45f));
                Prop(region, i % 2 == 0 ? "StreetTree_B_512x640" : "StreetTree_A_512x640",
                    new Vector2(x + .35f, -6.6f), 2.1f, new Vector2(.58f, .45f));
            }

            // 메인 조사등은 북쪽, 서브 조사등은 관리인이 있는 남쪽에 모아 짧은 측면 왕복으로 배치합니다.
            foreach (var (feet, broken) in new[]
            {
                (new Vector2(-14, 3.15f), false), (new Vector2(4, 3.15f), true),
                (new Vector2(-9.5f, -3.6f), false), (new Vector2(-6.5f, -3.6f), true)
            })
            {
                Prop(region, broken ? "MagicStreetLamp_Broken_256x512" : "MagicStreetLamp_Active_256x512",
                    feet, .75f, new Vector2(.45f, .35f));
                Prop(region, "LowStonePlinth_Straight_256x128",
                    feet + new Vector2(1.15f, Mathf.Sign(feet.y) * .5f), 1.35f, new Vector2(1.1f, .35f));
            }
            Prop(region, "ManaConduit_Straight_256x128", new Vector2(5.2f, 3.1f), 1.35f, Vector2.zero);
            Prop(region, "QuestProp_ServiceToolkit_256x256", new Vector2(-11.5f, -3.7f), .7f, Vector2.zero);
            var keeper = LoadExact("NPC/LL_C4_NPC_LampKeeper_512.png");
            PlaceAtFeet(keeper, new Vector2(-12.5f, -3.6f), 1.15f, new Vector2(.48f, .36f));

            Marker("Main31 · 정상 가로등 조사", -14, 2);
            Marker("Main31 · 고장 가로등 조사", 4, 2);
            Marker("Main31 · 지정 기갑토끼 1", 7.5f, 1.6f);
            Marker("서브 · 관리인 수락 및 보고", -12.5f, -2.7f);
            Marker("서브 · 가로등 조사 A", -9.5f, -2.45f);
            Marker("서브 · 가로등 조사 B", -6.5f, -2.45f);
            Marker("서브 · 지정 기갑토끼와 전류살쾡이", -4, -4.35f);

        }

        private static Sprite Load(string region, string name)
        {
            string path = AssetDatabase.FindAssets("t:Texture2D", new[] { Art + "Environment/" + region })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Single(asset => Path.GetFileNameWithoutExtension(asset).EndsWith("_" + name, StringComparison.Ordinal));
            return LoadExact(path.Substring(Art.Length));
        }

        private static Sprite LoadExact(string relativePath) =>
            AssetDatabase.LoadAssetAtPath<Sprite>(Art + relativePath)
            ?? throw new InvalidOperationException("승인 Sprite를 읽을 수 없습니다: " + relativePath);

        private static GameObject Place(Sprite sprite, Vector2 center, Vector2 size, int order, Transform parent)
        {
            var go = new GameObject(sprite.name, typeof(SpriteRenderer));
            go.transform.SetParent(parent, false);
            var scale = new Vector2(size.x / sprite.bounds.size.x, size.y / sprite.bounds.size.y);
            go.transform.localScale = new Vector3(scale.x, scale.y, 1);
            go.transform.position = center - Vector2.Scale(sprite.bounds.center, scale);
            var view = go.GetComponent<SpriteRenderer>();
            view.sprite = sprite;
            view.sortingOrder = order;
            return go;
        }

        private static void Prop(string region, string asset, Vector2 feet, float width, Vector2 footprint) =>
            PlaceAtFeet(Load(region, asset), feet, width, footprint);

        private static void PlaceAtFeet(Sprite sprite, Vector2 feet, float width, Vector2 footprint)
        {
            // 충돌은 투명 여백과 나무 수관을 제외한 지면의 발판에만 적용합니다.
            float height = width * sprite.bounds.size.y / sprite.bounds.size.x;
            Place(sprite, feet + Vector2.up * (height * .42f), new Vector2(width, height),
                feet.y < -4.5f ? 10 : -5, props);
            if (footprint != Vector2.zero) Box(sprite.name + " 충돌", feet, footprint, props);
        }

        private static GameObject Box(string name, Vector2 center, Vector2 size, Transform parent = null)
        {
            var go = new GameObject(name, typeof(BoxCollider2D));
            go.transform.SetParent(parent, false);
            go.transform.position = center;
            go.GetComponent<BoxCollider2D>().size = size;
            return go;
        }

        private static void Spawn(string id, Vector2 position)
        {
            var go = new GameObject(id, typeof(SceneSpawnPoint));
            go.transform.position = position;
            go.GetComponent<SceneSpawnPoint>().Configure(id);
        }

        private static void Exit(string name, Vector2 center, Vector2 size, string target, string spawn) =>
            Box(name, center, size).AddComponent<SceneTransitionTrigger>().Configure(target, spawn);

        private static Transform Marker(string name, float x, float y)
        {
            var go = new GameObject(name);
            go.transform.SetParent(markers, false);
            go.transform.position = new Vector2(x, y);
            return go.transform;
            return go.transform;
        }

        private static void Validate(Scene scene, PlayerController player)
        {
            var objects = scene.GetRootGameObjects();
            var colliders = objects.SelectMany(go => go.GetComponentsInChildren<BoxCollider2D>())
                .Where(box => box.gameObject != player.gameObject).ToArray();
            var spawns = objects.SelectMany(go => go.GetComponentsInChildren<SceneSpawnPoint>()).ToArray();
            foreach (var spawn in spawns)
            foreach (var collider in colliders)
            {
                // 도착 후 2.5 WU 회전 구역이 Trigger와 정적 충돌면에 닿는지 확인합니다.
                Vector2 delta = spawn.transform.position - collider.transform.TransformPoint(collider.offset);
                Vector2 half = collider.size * .5f + Vector2.one * 1.25f;
                if (Mathf.Abs(delta.x) < half.x && Mathf.Abs(delta.y) < half.y)
                    throw new InvalidOperationException(spawn.name + " 회전 공간 충돌: " + collider.name);
            }
            Debug.Log($"CHAPTER4_COLLIDERS {colliders.Length} SPAWNS {spawns.Length}");
        }
    }
}
