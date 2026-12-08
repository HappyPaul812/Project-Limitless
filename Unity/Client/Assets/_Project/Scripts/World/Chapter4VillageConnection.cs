using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectLimitless.World
{
    /// <summary>기존 시작 마을 씬 파일을 보존하면서 동쪽 출입구와 Chapter4 복귀 지점을 설치합니다.</summary>
    internal static class Chapter4VillageConnection
    {
        private const string FirstField = "World_Chapter4_F1";
        private const string ReturnSpawn = "Spawn_StarterVillage_FromChapter4";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            SceneManager.sceneLoaded -= Install;
            SceneManager.sceneLoaded += Install;
        }

        private static void Install(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "World_StarterVillage" || !Application.CanStreamedLevelBeLoaded(FirstField)) return;

            // 동쪽 경계 안에서 전환하므로 기존 울타리를 교체하거나 월드 밖으로 나갈 필요가 없습니다.
            var root = new GameObject("Chapter4 동쪽 출입구");
            SceneManager.MoveGameObjectToScene(root, scene);
            var trigger = new GameObject("빛의 가로수길", typeof(BoxCollider2D), typeof(SceneTransitionTrigger));
            trigger.transform.SetParent(root.transform, false);
            trigger.transform.position = new Vector2(8.7f, -3f);
            trigger.GetComponent<BoxCollider2D>().size = new Vector2(.7f, 2.6f);
            trigger.GetComponent<SceneTransitionTrigger>().Configure(FirstField, "Spawn_FromStarterVillage");

            var spawn = new GameObject(ReturnSpawn, typeof(SceneSpawnPoint));
            spawn.transform.SetParent(root.transform, false);
            spawn.transform.position = new Vector2(6.5f, -3f);
            spawn.GetComponent<SceneSpawnPoint>().Configure(ReturnSpawn);
        }
    }
}
