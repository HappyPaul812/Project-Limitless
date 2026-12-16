using ProjectLimitless.Core;
using ProjectLimitless.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
using ProjectLimitless.UI;

namespace ProjectLimitless.World
{
    /// <summary>Main29 이후 원정 쉼터, 화로, 서릿길 마을의 기존 상호작용을 Main30에 연결합니다.</summary>
    internal static class Chapter4OpeningFlow
    {
        private const string Quest = "main_30_chapter4";
        private static string Target
        {
            get
            {
                var main = QuestService.ActiveMainQuest;
                return main?.Definition.QuestId == Quest ? main.CurrentObjective?.TargetId : null;
            }
        }

        internal static bool TryConfirmArrival(Transform player)
        {
            if (Target != "ch4_starter_arrival" || player.gameObject.scene.name != "World_StarterVillage") return false;
            var spawn = GameObject.Find(ReturnSpawn);
            if (spawn == null || Vector2.Distance(player.position, spawn.transform.position) > 1.25f) return false;
            Save(QuestObjectiveType.ReachLocation, "ch4_starter_arrival");
            return true;
        }

        private const string ReturnSpawn = "Spawn_StarterVillage_FromChapter4";

        internal static bool CanInspectHearth => Target is "ch4_hearth_mark" or "ch4_haren_visor";

        internal static bool TryInteract(Main23Site site)
        {
            if (site.SiteKind == Main23Site.Kind.F4Shelter && QuestService.GetState(Quest) == QuestState.Available)
            {
                DialoguePresenter.Instance.ShowConfirmation("원정 쉼터", "마지막 온기의 화로에 남은 제작 표식을 조사하시겠습니까?",
                    "조사 수락", "나중에", StartQuest);
                return true;
            }

            if (site.SiteKind == Main23Site.Kind.F5Ending && CanInspectHearth)
            {
                if (Target == "ch4_hearth_mark")
                    ShowAndSave("30-A", QuestObjectiveType.Interact, "ch4_hearth_mark");
                else
                    ShowAndSave("30-B", QuestObjectiveType.TalkToNpc, "ch4_haren_visor");
                return true;
            }

            if (site.SiteKind == Main23Site.Kind.Guide && Target == "ch4_orna_report")
            {
                DialoguePresenter.Instance.ShowSequence(new[]
                {
                    new DialogueLine(Chapter3Main23Flow.Guide, "오르나", "이제 마을에도 온기가 돌아오고 있어요. 정말 고맙습니다.")
                }, () => Save(QuestObjectiveType.TalkToNpc, "ch4_orna_report"));
                return true;
            }

            if (site.SiteKind == Main23Site.Kind.Guide && Target is "ch4_carriage_consent" or "ch4_starter_arrival")
            {
                Main21ChoicePanel.Show("시작 마을로 돌아가시겠습니까?", new[] { "탑승", "탑승하고 대화 건너뛰기", "나중에" }, choice =>
                {
                    if (choice > 1 || (Target == "ch4_carriage_consent" &&
                        !QuestService.TryCommitChapter4Action(Quest, QuestObjectiveType.GenericSignal, "ch4_carriage_consent"))) return;
                    void Travel() => SceneTransitionService.Load("World_StarterVillage", ReturnSpawn);
                    if (choice == 1 || !Chapter4Dialogue.TryShow("30-C", Travel)) Travel();
                });
                return true;
            }

            return false;
        }

        private static void StartQuest()
        {
            DialoguePresenter.Instance.Hide();
            var before = QuestService.ExportSaveData();
            if (!QuestService.TryStart(Quest)) return;
            if (GameSaveService.SaveCurrentSession()) return;
            // 체크포인트 저장 실패 시 수락 이전 목표로 복구해 사용자가 다시 선택할 수 있게 합니다.
            QuestService.ImportSaveData(before);
            DialoguePresenter.Instance.Show("원정 쉼터", "조사를 저장하지 못했습니다. 다시 선택해 주세요.");
        }

        private static void ShowAndSave(string scene, QuestObjectiveType type, string target)
            => Chapter4Dialogue.TryShow(scene, () => Save(type, target));

        private static void Save(QuestObjectiveType type, string target)
        {
            if (!QuestService.TryCommitChapter4Action(Quest, type, target))
                DialoguePresenter.Instance.Show("화로에 남겨진 이름", "조사를 저장하지 못했습니다. 다시 선택해 주세요.");
        }
    }
}
