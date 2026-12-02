using System.Linq;
using ProjectLimitless.Core;
using ProjectLimitless.UI;
using UnityEngine;

namespace ProjectLimitless.World
{
    /// <summary>서릿길의 기존 안내·서비스 표식에 의뢰를 연결하고, 승인된 조사 목표만 별도 표식에 배치합니다.</summary>
    internal static class Chapter3SideQuestFlow
    {
        internal static string GetNpcId(Main23Site.Kind kind) => kind switch
        {
            Main23Site.Kind.Guide => Chapter3Main23Flow.Guide,
            Main23Site.Kind.Supply => Chapter3Main24Flow.SupplyNpc,
            Main23Site.Kind.Skill => Chapter3Main24Flow.SkillNpc,
            Main23Site.Kind.Rest => "frostway-inn",
            _ => null
        };

        private static string GetNpcName(Main23Site.Kind kind) => kind switch
        {
            Main23Site.Kind.Guide => "오르나",
            Main23Site.Kind.Supply => "마레",
            Main23Site.Kind.Skill => "루덴",
            _ => "도아"
        };

        internal static bool TryOpen(Main23Site site, System.Action usualInteraction)
        {
            string npcId = GetNpcId(site.SiteKind);
            if (npcId == null || !Chapter3Main23Flow.Completed) return false;
            var quests = QuestCatalog.All
                .Where(q => q.QuestType == QuestType.Side && q.StartNpcId == npcId
                    && (QuestService.GetState(q.QuestId) is QuestState.Available or QuestState.Active))
                .OrderBy(q => q.QuestId).ToArray();
            if (quests.Length == 0) return false;

            var options = quests.Select(q =>
                (QuestService.GetState(q.QuestId) == QuestState.Available ? "수락 · " : "진행 확인 · ") + q.DisplayName)
                .Concat(new[] { "기존 대화 / 서비스", "닫기" }).ToArray();
            Main21ChoicePanel.Show(GetNpcName(site.SiteKind) + " · 의뢰와 서비스", options, choice =>
            {
                if (choice == quests.Length) usualInteraction();
                else if (choice >= 0 && choice < quests.Length) ShowQuest(quests[choice], npcId, GetNpcName(site.SiteKind));
            });
            return true;
        }

        private static void ShowQuest(QuestDefinition quest, string npcId, string npcName)
        {
            var dialogue = DialoguePresenter.Instance;
            if (dialogue == null) return;
            string reward = $"\n보상 EXP {quest.Reward.Experience} / 탈렌트 {quest.Reward.Currency}";
            if (QuestService.GetState(quest.QuestId) == QuestState.Available)
            {
                dialogue.ShowConfirmation(npcId, npcName, quest.AcceptanceDialogue + reward, "수락", "취소", () =>
                {
                    dialogue.Hide();
                    QuestService.TryStart(quest.QuestId);
                });
                return;
            }

            var state = QuestService.ActiveSideQuests.FirstOrDefault(q => q.Definition == quest);
            if (state == null) return;
            bool ready = quest.IsItemDelivery ? QuestService.CanDeliverItems(quest) : state.CurrentObjective == null;
            string progress = quest.IsItemDelivery ? QuestService.BuildItemProgress(state) : state.CurrentObjective?.Description;
            if (!ready)
            {
                dialogue.Show(npcId, npcName, quest.InsufficientDialogue + "\n\n" + progress);
                return;
            }
            dialogue.ShowConfirmation(npcId, npcName, "의뢰를 완료하시겠습니까?" + reward, "완료", "취소", () =>
            {
                dialogue.Hide();
                // 납품에서는 재료와 보상의 동시 처리를 공용 서비스에 맡깁니다.
                if (quest.IsItemDelivery) QuestService.TryDeliverSideQuest(quest.QuestId, npcId);
                else QuestService.TryTurnInInvestigation(quest.QuestId, npcId);
                if (QuestService.GetState(quest.QuestId) != QuestState.Completed) return;
                if (quest.QuestId != "side_chapter3_tea")
                {
                    dialogue.Show(npcId, npcName, quest.CompletionDialogue);
                    return;
                }
                dialogue.ShowSequence("따뜻한 한 잔", new[]
                {
                    npcName + ": " + quest.CompletionDialogue,
                    "세린: 여기선 장갑을 벗어도 손이 금세 차가워지네요.",
                    "미엘: 그래도 차가 따뜻하잖아요. 전 한 잔 더 마시고 싶어요.",
                    "세린: 그러다 잠 못 드시는 거 아니에요?",
                    "미엘: 내일 추우면 세린 씨가 먼저 깨워 주실 거죠?",
                    "세린: 그건 너무한 부탁인데요?"
                }, null);
            });
        }

        internal static void InstallInvestigationSites(Transform parent)
        {
            switch (parent.gameObject.scene.name)
            {
                case Chapter3Main23Flow.Field:
                    AddSite(parent, "northf1_side_road_south", "남쪽 · 안전 운반로", new Vector2(-2, 1));
                    AddSite(parent, "northf1_side_road_north", "북쪽 · 안전 운반로", new Vector2(2, 12));
                    AddSite(parent, "northf1_side_tracks", "남하한 발자국", new Vector2(0, 19));
                    break;
                case Main24F2Traversal.SceneId:
                    AddSite(parent, "northf2_side_food", "먹이 흔적", new Vector2(0, -7.5f));
                    break;
                case Chapter3Main27Flow.SceneId:
                    AddSite(parent, "northf5_side_sentinel_remains", "빙각 수호체의 흔적", new Vector2(1.15f, 2));
                    break;
            }
        }

        private static void AddSite(Transform parent, string targetId, string label, Vector2 position)
        {
            var obj = new GameObject(targetId, typeof(Main23Site));
            obj.transform.SetParent(parent, false);
            obj.transform.position = position;
            obj.GetComponent<Main23Site>().Configure(Main23Site.Kind.SideInvestigation, label, targetId);
        }

        internal static bool CanInvestigate(string target)
        {
            // 메인 전투 승리를 재사용합니다. 마력차단 결정의 소지·소비나 추가 전투를 요구하지 않습니다.
            if (target == "northf5_side_sentinel_remains" &&
                QuestService.GetState(Chapter3Main27Flow.QuestId) != QuestState.Completed &&
                (QuestService.ActiveMainQuest?.Definition.QuestId != Chapter3Main27Flow.QuestId ||
                 QuestService.ActiveMainQuest.CurrentObjectiveIndex < 3)) return false;
            return QuestService.ActiveSideQuests.Any(q => q.CurrentObjective?.TargetId == target);
        }

        internal static void Investigate(Main23Site site, string target)
        {
            DialoguePresenter.Instance.ShowSequence(site.Title, new[] { "흔적을 확인하고 의뢰에 기록했습니다." }, () =>
            {
                QuestService.NotifyInteraction(target);
                Chapter3Main23Flow.Save();
            });
        }
    }
}
