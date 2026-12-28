using System.Collections;
using ProjectLimitless.Core;
using ProjectLimitless.Player;
using ProjectLimitless.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectLimitless.World
{
    /// <summary>기존 시작 마을 씬 파일을 보존하면서 동쪽 출입구와 Chapter4 복귀 지점을 설치합니다.</summary>
    internal sealed class Chapter4VillageConnection : MonoBehaviour
    {
        private const string Main30 = "main_30_chapter4";
        private const string Consent = "ch4_carriage_consent";
        private const string Arrival = "ch4_starter_arrival";
        private const string CarriageSpawn = "Spawn_Main30_CarriageArrival";
        private const string StarterVillage = "World_StarterVillage";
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
            if (scene.name != StarterVillage || !Application.CanStreamedLevelBeLoaded(FirstField)) return;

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

            // 이미 검증된 시작 마을의 마차 하차 지면을 쓰되 Main21 도착 기록과 분리합니다.
            var arrival = new GameObject(CarriageSpawn, typeof(SceneSpawnPoint), typeof(Chapter4VillageConnection));
            arrival.transform.SetParent(root.transform, false);
            arrival.transform.position = Chapter2Main21Flow.Positions[9];
            arrival.GetComponent<SceneSpawnPoint>().Configure(CarriageSpawn);
        }

        private static bool Current(string target) =>
            QuestService.ActiveMainQuest?.Definition.QuestId == Main30 &&
            QuestService.ActiveMainQuest.CurrentObjective?.TargetId == target;

        internal static bool TryOfferCarriage()
        {
            if (SceneManager.GetActiveScene().name != Chapter3Main23Flow.Village ||
                (!Current(Consent) && !Current(Arrival))) return false;

            // 승인된 마차 일러스트가 들어오기 전에도 명시적 승차 선택과 실제 씬 이동은 이용할 수 있습니다.
            Main21ChoicePanel.Show("귀환 마차 · 서릿길 마을 → 시작 마을",
                new[] { "마차에 탄다", "아직 준비가 안 됐다" }, choice =>
                {
                    if (choice != 0) return;
                    if (Current(Consent) && !QuestService.TryCommitChapter4Action(Main30, QuestObjectiveType.GenericSignal, Consent))
                    {
                        DialoguePresenter.Instance?.Show("귀환 마차", "승차를 저장하지 못했습니다. 다시 선택해 주세요.");
                        return;
                    }
                    if (Current(Arrival) && !SceneTransitionService.TryLoad(StarterVillage, CarriageSpawn))
                        DialoguePresenter.Instance?.Show("귀환 마차", "마을로 이동하지 못했습니다. 다시 선택해 주세요.");
                });
            return true;
        }

        private IEnumerator Start()
        {
            // 일반 출입구로 시작 마을에 온 경우는 하차로 인정하지 않습니다.
            if (!Current(Arrival) || (GameSessionData.PendingSpawnPointId != CarriageSpawn &&
                GameSessionData.LastSpawnPointId != CarriageSpawn)) yield break;

            for (int frame = 0; frame < 60; frame++)
            {
                var player = FindAnyObjectByType<PlayerController>();
                if (player != null && player.gameObject.scene == gameObject.scene &&
                    string.IsNullOrEmpty(GameSessionData.PendingSpawnPointId) &&
                    GameSessionData.LastSpawnPointId == CarriageSpawn &&
                    ((Vector2)(player.transform.position - transform.position)).sqrMagnitude <= 1f)
                {
                    // SceneSpawnPoint가 하차 좌표를 기록한 뒤에만 완료와 보상을 같은 슬롯에 확정합니다.
                    if (QuestService.TryCommitChapter4Action(Main30, QuestObjectiveType.ReachLocation, Arrival))
                        yield break;
                    // 일시적인 저장 장애 이후에도 제자리에서 안전하게 재시도할 수 있습니다.
                    yield return new WaitForSecondsRealtime(1f);
                    continue;
                }
                yield return null;
            }
        }
    }
}
