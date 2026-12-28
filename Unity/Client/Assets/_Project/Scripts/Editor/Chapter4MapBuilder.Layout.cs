using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ProjectLimitless.CameraSystem;
using ProjectLimitless.Player;
using ProjectLimitless.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectLimitless.EditorTools
{
    public static partial class Chapter4MapBuilder
    {
        private const float PixelsPerUnit = 128;
        private const string Layouts = Project + "Scripts/Editor/Chapter4Layouts/";

        [Serializable]
        private class PixelBox
        {
            public float x, y, w, h;
        }

        [Serializable]
        private sealed class Piece : PixelBox
        {
            public string path;
            public int rotation, order;
        }

        [Serializable]
        private sealed class LandMark
        {
            public string name;
            public float x, y;
        }

        [Serializable]
        private sealed class Layout
        {
            public int width, height;
            public Piece[] pieces, npcs;
            public PixelBox[] solids;
            public LandMark[] markers;

            public Vector2 Point(float x, float y) =>
                new Vector2(x - width * .5f, height * .5f - y) / PixelsPerUnit;
        }

        private static void BuildFromLayout(string region)
        {
            // 납품 Layout의 픽셀 좌표를 공용 128 PPU로 바꾸고 등록 원장의 Sprite만 참조합니다.
            var paths = new Dictionary<string, Sprite>();
            var layout = JsonUtility.FromJson<Layout>(File.ReadAllText(Layouts + region + ".json"));
            string scenePath = Scenes + Prefix + region + ".unity";
            if (File.Exists(scenePath)) throw new IOException("기존 맵 보호: " + scenePath);
            var template = EditorSceneManager.OpenScene(Scenes + "World_NorthF3.unity");
            var playerRoot = UnityEngine.Object.Instantiate(
                UnityEngine.Object.FindAnyObjectByType<PlayerController>().transform.root.gameObject);
            var cameraRoot = UnityEngine.Object.Instantiate(Camera.main.transform.root.gameObject);
            playerRoot.name = "Player";
            cameraRoot.name = "Main Camera";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.MoveGameObjectToScene(playerRoot, scene);
            SceneManager.MoveGameObjectToScene(cameraRoot, scene);
            EditorSceneManager.CloseScene(template, true);
            SceneManager.SetActiveScene(scene);
            ground = new GameObject("지면").transform;
            props = new GameObject("환경 및 NPC").transform;
            markers = new GameObject("연결 예정 위치").transform;
            var obstacles = new GameObject("승인 배치 차단 영역").transform;
            foreach (var piece in layout.pieces)
            {
                if (!paths.TryGetValue(piece.path, out Sprite sprite))
                {
                    sprite = AssetDatabase.LoadAssetAtPath<Sprite>(piece.path);
                    if (!sprite) throw new IOException("승인 Sprite 없음: " + piece.path);
                    paths.Add(piece.path, sprite);
                }
                Vector2 center = layout.Point(piece.x + piece.w * .5f, piece.y + piece.h * .5f);
                var go = Place(sprite, center, sprite.rect.size / PixelsPerUnit, piece.order,
                    piece.order == -100 ? ground : props);
                var offset = center - (Vector2)go.transform.position;
                var rotation = Quaternion.Euler(0, 0, piece.rotation);
                go.transform.rotation = rotation;
                go.transform.position = (Vector3)center - rotation * (Vector3)offset;
            }
            foreach (var solid in layout.solids)
                Box("지면 차단", layout.Point(solid.x + solid.w * .5f, solid.y + solid.h * .5f),
                    new Vector2(solid.w, solid.h) / PixelsPerUnit, obstacles);
            foreach (var npc in layout.npcs)
            {
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(npc.path);
                if (!sprite) throw new IOException("승인 NPC 없음: " + npc.path);
                PlaceAtFeet(sprite, layout.Point(npc.x, npc.y), 1.15f,
                    new Vector2(npc.w, npc.h) / PixelsPerUnit);
            }
            foreach (var mark in layout.markers)
            {
                Vector2 point = layout.Point(mark.x, mark.y);
                var marker = Marker(mark.name, point.x, point.y);
                // 승인 배치의 스킬 상인 위치에 기존 스킬 상점 입력을 연결합니다.
                if (region == "Lumiterra" && mark.name == "스킬 상인")
                    marker.gameObject.AddComponent<Chapter3SkillShop>();
            }

            var bounds = new GameObject("World Bounds", typeof(WorldBounds2D)).GetComponent<WorldBounds2D>();
            bounds.Configure(Vector2.zero, new Vector2(layout.width, layout.height) / PixelsPerUnit);
            var openings = new List<WorldBoundaryOpening>();
            Vector2 start = ConfigureGates(region, layout, openings);
            WorldBounds2D.CreateBoundaryColliders(bounds.transform, bounds.Bounds, .45f, openings.ToArray());

            var player = playerRoot.GetComponentInChildren<PlayerController>();
            player.transform.position = start;
            player.GetComponent<Rigidbody2D>().position = start;
            var camera = cameraRoot.GetComponentInChildren<Camera>();
            camera.orthographicSize = 4.5f;
            camera.backgroundColor = new Color(.126f, .169f, .208f);
            camera.transform.position = new Vector3(start.x, start.y, -10);
            var follow = camera.GetComponent<CameraFollow>();
            follow.SetTarget(player.transform);
            follow.SetWorldBounds(bounds);

            Validate(scene, player);
            if (!EditorSceneManager.SaveScene(scene, scenePath)) throw new IOException(scenePath);
            EditorBuildSettings.scenes = EditorBuildSettings.scenes
                .Concat(new[] { new EditorBuildSettingsScene(scenePath, true) }).ToArray();
            Debug.Log("CHAPTER4_MAP_PASS " + region);
        }

        private static Vector2 ConfigureGates(string region, Layout layout, List<WorldBoundaryOpening> openings)
        {
            // 경계 바깥의 짧은 안전벽은 미등록 씬이나 로드 실패로 인한 맵 이탈을 막습니다.
            Vector2 Edge(WorldBoundarySide side, float axisPx, string neighbour, string ownSpawn, string targetSpawn,
                float width = GateWidth, Vector2? arrivalPoint = null)
            {
                bool lateral = side == WorldBoundarySide.Left || side == WorldBoundarySide.Right;
                Vector2 direction = side switch
                {
                    WorldBoundarySide.Left => Vector2.left,
                    WorldBoundarySide.Right => Vector2.right,
                    WorldBoundarySide.Top => Vector2.up,
                    _ => Vector2.down
                };
                float edgeX = side == WorldBoundarySide.Left ? 0 : layout.width;
                float edgeY = side == WorldBoundarySide.Top ? 0 : layout.height;
                Vector2 gate = lateral ? layout.Point(edgeX, axisPx) : layout.Point(axisPx, edgeY);
                openings.Add(new WorldBoundaryOpening(side, lateral ? gate.y : gate.x, width));
                Exit("출입구 · " + neighbour, gate, lateral ? new Vector2(1, width) : new Vector2(width, 1),
                    Prefix + neighbour, targetSpawn);
                Box("출입구 끝 안전벽", gate + direction * .66f,
                    lateral ? new Vector2(.3f, width) : new Vector2(width, .3f));
                Vector2 arrival = arrivalPoint ?? (gate - direction * 2.5f);
                Spawn(ownSpawn, arrival);
                return arrival;
            }

            void Door(float x, float y, float arrivalX, float arrivalY, string room)
            {
                Exit(room + " 입구", layout.Point(x, y), new Vector2(1.5f, .6f), Prefix + room, "Spawn_FromCity");
                Spawn("Spawn_From" + room, layout.Point(arrivalX, arrivalY));
            }

            switch (region)
            {
                case "F2":
                    Edge(WorldBoundarySide.Right, 1088, "Lumiterra", "Spawn_FromCity", "Spawn_FromF2");
                    return Edge(WorldBoundarySide.Left, 1088, "F1", "Spawn_FromF1", "Spawn_FromF2");
                case "Lumiterra":
                    Door(1920, 720, 1760, 960, "PaulHome");
                    Door(3264, 736, 3264, 981, "Workshop");
                    Edge(WorldBoundarySide.Right, 1216, "F3", "Spawn_FromF3", "Spawn_FromCity");
                    return Edge(WorldBoundarySide.Left, 1216, "F2", "Spawn_FromF2", "Spawn_FromCity");
                case "PaulHome":
                case "Workshop":
                    return Edge(WorldBoundarySide.Bottom, layout.width * .5f, "Lumiterra", "Spawn_FromCity",
                        "Spawn_From" + region, 2f, region == "PaulHome" ? layout.Point(704, 1050) : layout.Point(896, 1170));
                case "F3":
                    Spawn("Spawn_GroundMaintenance", layout.Point(3360, 1664));
                    Edge(WorldBoundarySide.Right, 1216, "B1", "Spawn_FromB1", "Spawn_FromF3");
                    return Edge(WorldBoundarySide.Left, 1216, "Lumiterra", "Spawn_FromCity", "Spawn_FromF3");
                case "B1":
                    Edge(WorldBoundarySide.Bottom, 1536, "B2", "Spawn_FromB2", "Spawn_FromB1");
                    return Edge(WorldBoundarySide.Top, 1536, "F3", "Spawn_FromF3", "Spawn_FromB1");
                case "B2":
                    return Edge(WorldBoundarySide.Top, 1536, "B1", "Spawn_FromB1", "Spawn_FromB2");
                default:
                    throw new ArgumentException("정의되지 않은 지역: " + region);
            }
        }
    }
}
