using System;
using System.Collections;
using System.Linq;
using ProjectLimitless.Audio;
using ProjectLimitless.Battle;
using ProjectLimitless.Core;
using ProjectLimitless.Monster;
using ProjectLimitless.Player;
using ProjectLimitless.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ProjectLimitless.World
{
    /// <summary>동토의 균열에서 남쪽 체크포인트부터 북쪽 화로와 챕터 마무리까지 연결합니다.</summary>
    public static class Chapter3Main27Flow
    {
        public const string SceneId = "World_NorthF5";
        public const string EntrySpawn = "Spawn_NorthF5_FromF4";
        public const string ReturnSpawn = "Spawn_NorthF4_FromF5";
        public const string HearthSpawn = "Spawn_LastWarmth_Checkpoint";
        public const string QuestId = Chapter3Main28Flow.PrerequisiteId;
        public const string SentinelEncounter = "main27_rime_sentinel";
        public const string EndingQuest = "main_29_returning_warmth";
        const string Arrival = "main27_arrival";
        const string Trace = "main27_trace";
        const string Light = "main27_light";
        const string Rest = "main27_rest";
        const string CheckHearth = "main29_check_hearth";
        const string Finish = "main29_finish";

        static int Step(string id) => QuestService.ActiveMainQuest?.Definition.QuestId == id
            ? QuestService.ActiveMainQuest.CurrentObjectiveIndex : -1;

        static bool Completed(string id) => QuestService.GetState(id) == QuestState.Completed;
        public static bool EndingComplete => Completed(EndingQuest);
        static bool TyrantDefeated => Completed(Chapter3Main28Flow.QuestId);
        static bool PassageCleared => Completed(QuestId);

        internal static string Title => EndingComplete || TyrantDefeated ? "Main29 · 다시 피어나는 온기"
            : PassageCleared ? "Main28 · 설빙의 폭군" : "Main27 · 얼음 너머의 불빛";

        internal static string Hint => EndingComplete ? "Chapter3 완료 · 남쪽으로 돌아갈 수 있습니다."
            : QuestService.ActiveMainQuest?.CurrentObjective?.Description ?? "북쪽으로 진행해 다음 목표를 확인하세요.";

        internal static void InstallSpawns(Scene scene)
        {
            if (scene.name == Chapter3Main26Flow.SceneId) AddSpawn(ReturnSpawn, new Vector2(0,9));
            else if (scene.name == SceneId) AddSpawn(HearthSpawn, new Vector2(0,8));

            void AddSpawn(string id, Vector2 position)
            {
                var spawn = new GameObject(id, typeof(SceneSpawnPoint));
                SceneManager.MoveGameObjectToScene(spawn,scene);
                spawn.transform.position = position;
                spawn.GetComponent<SceneSpawnPoint>().Configure(id);
            }
        }

        internal static void InstallSites(Transform field, Action<Main23Site.Kind,Vector2,string> site)
        {
            site(Main23Site.Kind.F5South, new Vector2(0,-12), "남쪽 · 백색 침엽림");
            site(Main23Site.Kind.F5Trace, new Vector2(-1.2f,-5), "얼음 속 금빛과 옛 시설 흔적");
            site(Main23Site.Kind.F5Sentinel, new Vector2(1.15f,2), "빙각 수호체 · 단독 전투");
            site(Main23Site.Kind.F5Light, new Vector2(-1.15f,5), "금빛 방향 확인");
            site(Main23Site.Kind.F5Rest, new Vector2(1.2f,7), "결전 전 안전한 쉼");
            site(Main23Site.Kind.F5Tyrant, new Vector2(0,10.5f), "설빙의 폭군 · 마지막 온기의 화로");
            site(Main23Site.Kind.F5Ending, new Vector2(-1.1f,10.5f), "안전해진 화로 · Chapter3 마무리");

            var edge = Resources.Load<Sprite>("Main27F5/Edge");
            if (edge != null)
            {
                // 3 WU 외곽 장식의 안쪽 끝을 중앙 통행로 밖에 둡니다.
                var edgeRenderer = new GameObject("동토 균열 가장자리", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
                edgeRenderer.transform.SetParent(field, false);
                edgeRenderer.transform.position = new Vector2(4.2f, 3.4f);
                edgeRenderer.sprite = edge;
                edgeRenderer.sortingOrder = 1;
            }

            // 승인 화로는 보스 구역에 한 개만 보여 줍니다. 장식은 통과 경로와 별개입니다.
            var hearth = Resources.Load<Sprite>("Main28FrostTyrant/Hearth");
            if (hearth == null) return;
            var renderer = new GameObject("마지막 온기의 화로", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
            renderer.transform.SetParent(field, false);
            renderer.transform.position = new Vector2(-3.25f,10);
            renderer.sortingOrder = 2;
            renderer.sprite = hearth;
        }

        internal static bool Available(Main23Site.Kind kind) => kind switch
        {
            Main23Site.Kind.F5Trace => Step(QuestId) == 1,
            Main23Site.Kind.F5Sentinel => Step(QuestId) == 2,
            Main23Site.Kind.F5Light => Step(QuestId) == 3,
            Main23Site.Kind.F5Rest => Step(QuestId) == 4,
            Main23Site.Kind.F5Tyrant => PassageCleared && !TyrantDefeated,
            Main23Site.Kind.F5Ending => TyrantDefeated && (!EndingComplete || IsChapter4HearthObjective()),
            _ => true
        };

        internal static Main23Site CurrentSite()
        {
            var kind = EndingComplete ? (IsChapter4HearthObjective() ? Main23Site.Kind.F5Ending : Main23Site.Kind.F5South)
                : TyrantDefeated ? Main23Site.Kind.F5Ending
                : PassageCleared ? Main23Site.Kind.F5Tyrant
                : Step(QuestId) switch
                {
                    1 => Main23Site.Kind.F5Trace, 2 => Main23Site.Kind.F5Sentinel,
                    3 => Main23Site.Kind.F5Light, 4 => Main23Site.Kind.F5Rest,
                    _ => Main23Site.Kind.F5South
                };
            return Object.FindObjectsByType<Main23Site>().FirstOrDefault(site => site.SiteKind == kind);
        }

        internal static void UpdateArrival(PlayerController player)
        {
            if (player == null || SceneManager.GetActiveScene().name != SceneId || WorldModalState.IsOpen ||
                !string.IsNullOrEmpty(GameSessionData.PendingSpawnPointId) || !Chapter3Main26Flow.Completed) return;
            if (QuestService.GetState(QuestId) == QuestState.Available) QuestService.TryStart(QuestId);
            if (Step(QuestId) != 0) return;

            // 체크포인트는 복귀 표식과 떨어져 있고, 실제 위치가 비어 있을 때만 등록합니다.
            var spawn = Object.FindObjectsByType<SceneSpawnPoint>().FirstOrDefault(s => s.SpawnPointId == EntrySpawn);
            if (spawn == null || Physics2D.OverlapCircleAll(spawn.transform.position,.55f)
                .Any(c => !c.isTrigger && c.GetComponentInParent<PlayerController>() == null)) return;
            GameSessionData.ActivateSafeZone("safezone_north_f5",SceneId,EntrySpawn);
            QuestService.NotifyLocationReached(Arrival);
            Chapter3Main23Flow.Save();
        }

        static void Advance(string quest, int expectedStep, string objective)
        {
            if (Step(quest) != expectedStep) return;
            QuestService.NotifyInteraction(objective);
            Chapter3Main23Flow.Save();
        }

        internal static bool TryInteract(Main23Site site)
        {
            if (site.gameObject.scene.name != SceneId || !Available(site.SiteKind)) return false;
            switch (site.SiteKind)
            {
                case Main23Site.Kind.F5South:
                    Main21ChoicePanel.Show("백색 침엽림으로 돌아가기",new[] { "이동","머무른다" },choice =>
                    {
                        if (choice == 0 && !SceneTransitionService.TryLoad(Chapter3Main26Flow.SceneId,ReturnSpawn))
                            QuestHudPresenter.Notify("복귀 길을 확인할 수 없습니다.");
                    });
                    return true;
                case Main23Site.Kind.F5Trace:
                    Chapter3Main24Flow.ShowStory(() => Advance(QuestId,1,Trace),
                        new DialogueLine("companion_paul", "폴", "얼음 사이로 마력이 새어 나오고 있어요. 저 금빛이 온기의 근원인 것 같습니다.", "main27_paul_001"),
                        new DialogueLine("companion_serin", "세린", "그 앞에 움직이는 구조물이 있어요.", "main27_serin_001"),
                        new DialogueLine("companion_taeon", "태온", "먼저 주변을 확인하고 접근하죠.", "main27_taeon_001"));
                    return true;
                case Main23Site.Kind.F5Sentinel:
                    Main21ChoicePanel.Show("빙각 수호체",new[] { "전투 시작","머무른다" },choice =>
                    {
                        if (choice != 0 || Step(QuestId) != 2) return;
                        Chapter3Main24Flow.ShowStory(() =>
                        {
                            if (Step(QuestId) != 2) return;
                            // 승리 시 1개 확정 보상을 인벤토리 기본 스택 제한 안에서 받을 수 있어야 합니다.
                            if (!InventoryService.CanAddItem("material_rime_sentinel_magic_blocking_crystal",1))
                            {
                                QuestHudPresenter.Notify("마력차단 결정을 받을 공간을 비운 뒤 다시 시도하세요.");
                                return;
                            }
                            var spawn = Resources.Load<FieldMonsterSpawnDefinition>("Main27F5/Sentinel");
                            if (spawn == null || !BattleSceneFlow.EnterStoryBattle(SentinelEncounter,spawn.Monster,spawn,spawn.Position))
                                QuestHudPresenter.Notify("빙각 수호체 전투를 시작할 수 없습니다.");
                        }, new DialogueLine("story_haren", "하렌", "팔을 들었어. 큰 공격이 오겠군.", "main27_haren_001"),
                        new DialogueLine("companion_taeon", "태온", "방어할 준비를 하세요.", "main27_taeon_002"));
                    });
                    return true;
                case Main23Site.Kind.F5Light:
                    Chapter3Main24Flow.ShowStory(() => Advance(QuestId,3,Light),
                        new DialogueLine("story_haren", "하렌", "태온. 이 길, 네 생각은 어때?", "main27_haren_002"),
                        new DialogueLine("companion_taeon", "태온", "왼쪽으로 가는 게 낫겠어. 먼저 주변부터 확인하고 함께 들어가자.", "main27_taeon_003"),
                        new DialogueLine("story_haren", "하렌", "알았어. 네가 정한 대로 가자.", "main27_haren_003"));
                    return true;
                case Main23Site.Kind.F5Rest:
                    Chapter3Main24Flow.ShowStory(() => Advance(QuestId,4,Rest),
                        new DialogueLine("companion_miel", "미엘", "폴 씨, 오늘은 제 몫까지 휴식 시간을 챙겨 두었어요.", "main27_miel_001"),
                        new DialogueLine("companion_paul", "폴", "다행인데요. 제가 괜한 걱정을 한 건가요?", "main27_paul_002"),
                        new DialogueLine("companion_miel", "미엘", "아뇨. 걱정해 주시는 게… 싫지는 않아요.", "main27_miel_002"),
                        new DialogueLine("companion_paul", "폴", "그러면 저도 조금은 안심해도 되겠네요.", "main27_paul_003"),
                        new DialogueLine("companion_miel", "미엘", "이 일이 끝나면, 둘이서 따뜻한 차 한 잔 할까요?", "main27_miel_003"),
                        new DialogueLine("companion_paul", "폴", "좋습니다. 그 약속은 꼭 지키겠습니다.", "main27_paul_004"));
                    return true;
                case Main23Site.Kind.F5Tyrant:
                    return Chapter3Main28Flow.TryInteract(Resources.Load<FieldMonsterSpawnDefinition>("Main27F5/FrostTyrant"),HearthSpawn);
                case Main23Site.Kind.F5Ending:
                    if (EndingComplete && IsChapter4HearthObjective())
                    {
                        var progress = QuestService.ActiveMainQuest;
                        var objective = progress.CurrentObjective;
                        string key = objective.TargetId == "ch4_hearth_mark" ? "30-A" : "30-B";
                        return Chapter4StoryVoice.TryShow(key, () =>
                            QuestService.TryCommitChapter4Action(progress.Definition.QuestId,
                                objective.ObjectiveType, objective.TargetId));
                    }
                    ShowEnding(site);
                    return true;
                default:
                    return false;
            }
        }

        private static bool IsChapter4HearthObjective()
        {
            var quest = QuestService.ActiveMainQuest;
            return quest?.Definition.QuestId == "main_30_chapter4" &&
                (quest.CurrentObjective?.TargetId == "ch4_hearth_mark" ||
                 quest.CurrentObjective?.TargetId == "ch4_haren_visor");
        }

        static void ShowEnding(Main23Site site)
        {
            if (QuestService.GetState(EndingQuest) == QuestState.Available) QuestService.TryStart(EndingQuest);
            if (Step(EndingQuest) == 0)
                Chapter3Main24Flow.ShowStory(() => Advance(EndingQuest,0,CheckHearth),
                    new DialogueLine("companion_paul", "폴", "마력의 흐름이 돌아오고 있습니다. 아직 시간이 좀 필요하겠어요.", "main29_paul_001"),
                        new DialogueLine("companion_serin", "세린", "그래도 이제 마을에도 온기가 돌아가겠죠.", "main29_serin_001"),
                        new DialogueLine("companion_miel", "미엘", "모두 무사해서 다행이에요.", "main29_miel_001"),
                        new DialogueLine("companion_paul", "폴", "미엘 씨, 차 약속은 잊지 않았습니다.", "main29_paul_002"),
                        new DialogueLine("companion_miel", "미엘", "저도요.", "main29_miel_002"));
            else if (Step(EndingQuest) == 1)
                Chapter3Main24Flow.ShowStory(() => site.StartCoroutine(FinalBeat()),
                    new DialogueLine("companion_taeon", "태온", "형, 이제 돌아가도 되겠지?", "main29_taeon_001"),
                        new DialogueLine("story_haren", "하렌", "……그래.", "main29_haren_001"),
                        new DialogueLine("companion_taeon", "태온", "왜? 또 뭐라고 할 거 있어?", "main29_taeon_002"));
        }

        static IEnumerator FinalBeat()
        {
            // 마지막 인정만 별도 페이지로 열어 BGM 여백을 만들고 읽는 시간은 플레이어에게 맡깁니다.
            object pause = new object();
            if (!WorldModalState.TryAcquire(pause)) yield break;
            var bgm = BgmPlaybackService.Instance;
            if (bgm != null) bgm.SetFinaleDuck(true);
            yield return new WaitForSecondsRealtime(.55f);
            WorldModalState.Release(pause);
            if (SceneManager.GetActiveScene().name == SceneId && Step(EndingQuest) == 1)
            {
                Chapter3Main24Flow.ShowStory(() =>
                {
                    Advance(EndingQuest,1,Finish);
                    if (EndingComplete) QuestHudPresenter.Notify("Chapter3 · 다시 피어나는 온기 · 완료");
                }, new DialogueLine("story_haren", "하렌", "잘.했.어.", "main29_haren_002"));
                while (DialoguePresenter.Instance != null && DialoguePresenter.Instance.IsOpen) yield return null;
            }
            if (bgm != null) bgm.SetFinaleDuck(false);
        }
    }
}
