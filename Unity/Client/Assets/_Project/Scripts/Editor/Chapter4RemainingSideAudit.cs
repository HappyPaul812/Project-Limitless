using System;
using System.IO;
using System.Linq;
using ProjectLimitless.Core;
using ProjectLimitless.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ProjectLimitless.EditorTools
{
    /// <summary>추가 연결한 서브 의뢰의 전투 알림, 선행, 단회 보상과 복원을 격리 슬롯에서 검사합니다.</summary>
    [InitializeOnLoad]
    public static class Chapter4RemainingSideAudit
    {
        private const string Flag = "Limitless.Chapter4.RemainingSideAudit";

        static Chapter4RemainingSideAudit()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Flag, false)) return;
                SessionState.SetBool(Flag, false);
                EditorApplication.update += Run;
            };
        }

        public static void RunBatch()
        {
            if (!Application.isBatchMode || !Application.dataPath.Contains("chapter4-content-"))
                throw new InvalidOperationException("Chapter4 콘텐츠 격리 배치 전용입니다.");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SessionState.SetBool(Flag, true);
            EditorApplication.EnterPlaymode();
        }

        private static void Run()
        {
            EditorApplication.update -= Run;
            GameSaveService.AuditSaveDirectory = Path.GetFullPath("Chapter4ContentEvidence/Side-" + Guid.NewGuid().ToString("N"));
            int result = 1;
            try
            {
                GameSessionData.Reset();
                GameSessionData.ConfigurePlayer(PlayerVisualType.Male, "Chapter4 격리 QA");
                GameSessionData.SelectPlayerPath("path.mobility");
                GameSessionData.SelectJob("fighter");
                GameSessionData.RecordLocation("World_Chapter4_Lumiterra", "Spawn_FromF2");
                Require(GameSaveService.SelectSlot(1), "격리 슬롯");
                Require(!Talk("city_resident"), "도시 의뢰 선행");
                Require(!Talk("maintenance_lead"), "정비 의뢰 선행");
                QuestService.ImportSaveData(new QuestProgressSaveData
                {
                    CompletedQuestIds = new[] { "main_35_chapter4", "main_38_chapter4" }
                });

                Require(Talk("lamp_keeper") && Talk("apprentice") && Talk("maintenance_lead") && Talk("city_resident"),
                    "남은 서브 네 개 동시 진행");
                QuestService.NotifyEncounterWon("ch4_rabbit_lynx");
                Require(Current("lamp_keeper") == "ch4_side_lamp_a", "앞선 목표 생략 방지");
                Require(Inspect("lamp_keeper", "side_lamp_a") && Inspect("lamp_keeper", "side_lamp_b"), "가로등 조사");
                QuestService.NotifyEncounterWon("ch4_rabbit_lynx");
                QuestService.NotifyEncounterWon("ch4_rabbit_lynx");
                Require(Current("lamp_keeper") == null && Talk("lamp_keeper") && !Talk("lamp_keeper"), "가로등 승리·보고 멱등");
                QuestService.NotifyEncounterWon("ch4_side_spider_fusion");
                Require(Inspect("apprentice", "fixed_parts_chest") && Talk("apprentice"), "견습공 전투 이후 상자 보고");

                Require(QuestService.TryCommitChapter4Action(Id("maintenance_lead"), QuestObjectiveType.TalkToNpc,
                    "ch4_isolated_worker"), "정비병 발견");
                GameSaveService.BeforeSlotReplaceForAudit = () => throw new IOException("전투 목표 기록 실패 주입");
                QuestService.NotifyEncounterWon("ch4_watcher_soldier");
                Require(Current("maintenance_lead") == "ch4_watcher_soldier", "승리 저장 실패 시 진행 복구");
                GameSaveService.BeforeSlotReplaceForAudit = null;
                QuestService.NotifyEncounterWon("ch4_watcher_soldier");
                Require(Talk("maintenance_lead"), "지상에서 구조 보고");

                Require(Inspect("city_resident", "city_fountain") && GameSaveService.TryLoadSlot(1, out _), "도시 조사 중 저장");
                Require(GameSaveService.TryLoadSlot(1, out var saved), "도시 진행 재읽기");
                GameSaveService.RestoreSession(1, saved);
                Require(Current("city_resident") == "ch4_city_workshop_lamp" &&
                    Inspect("city_resident", "city_workshop_lamp") && Talk("city_resident"),
                    "도시 조사 복원과 보고");
                Require(EconomyService.GetCurrency() == 290 &&
                    QuestService.CompletedQuestIds.Count(id => id.StartsWith("side_ch4_", StringComparison.Ordinal)) == 4,
                    "네 의뢰 보상 단회 290T");
                Debug.Log("CHAPTER4_REMAINING_SIDE_PASS");
                result = 0;
            }
            catch (Exception e) { Debug.LogException(e); }
            finally
            {
                GameSaveService.BeforeSlotReplaceForAudit = null;
                GameSaveService.FinishAudit();
                EditorApplication.Exit(result);
            }
        }

        private static string Id(string npc) => "side_ch4_" + npc;
        private static bool Talk(string npc) => QuestService.TryCommitChapter4Action(Id(npc), QuestObjectiveType.TalkToNpc, "ch4_" + npc);
        private static bool Inspect(string npc, string target) => QuestService.TryCommitChapter4Action(Id(npc), QuestObjectiveType.Interact, "ch4_" + target);
        private static string Current(string npc) => QuestService.ActiveSideQuests.Single(quest => quest.Definition.QuestId == Id(npc)).CurrentObjective?.TargetId;

        private static void Require(bool passed, string label)
        {
            if (!passed) throw new InvalidOperationException(label);
            Debug.Log("PASS " + label);
        }
    }
}
