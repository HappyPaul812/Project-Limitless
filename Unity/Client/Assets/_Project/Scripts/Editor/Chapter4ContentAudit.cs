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
    /// <summary>Chapter4 정의와 수로·보조 회로의 지급 및 저장 실패 복구를 별도 슬롯에서 검사합니다.</summary>
    [InitializeOnLoad]
    public static class Chapter4ContentAudit
    {
        private const string SessionKey = "Limitless.Chapter4.ContentAudit";
        static Chapter4ContentAudit()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(SessionKey, false)) return;
                SessionState.SetBool(SessionKey, false);
                EditorApplication.update += ExecutePlayCheck;
            };
        }

        private static void ExecutePlayCheck()
        {
            EditorApplication.update -= ExecutePlayCheck;
            try
            {
                if (SessionState.GetBool(SessionKey + ".UI", false))
                {
                    SessionState.SetBool(SessionKey + ".UI", false);
                    RunUiInPlay();
                }
                else RunInPlay();
                EditorApplication.Exit(0);
            }
            catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }

        public static void RunBatch()
        {
            if (!Application.isBatchMode || !Application.dataPath.Contains("chapter4-content-"))
                throw new InvalidOperationException("Chapter4 콘텐츠 격리 배치 전용입니다.");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SessionState.SetBool(SessionKey, true);
            EditorApplication.EnterPlaymode();
        }

        private static void RunInPlay()
        {
            if (!Application.isBatchMode || !Application.dataPath.Contains("chapter4-content-"))
                throw new InvalidOperationException("Chapter4 콘텐츠 격리 배치 전용입니다.");
            GameSaveService.AuditSaveDirectory = Path.GetFullPath("Chapter4ContentEvidence/Saves-" + Guid.NewGuid().ToString("N"));
            try
            {
                var quests = QuestCatalog.All.Where(q => q.QuestId.EndsWith("_chapter4", StringComparison.Ordinal)
                    || q.QuestId.StartsWith("side_ch4_", StringComparison.Ordinal)).ToArray();
                Require(quests.Length == 16 && quests.Sum(q => q.Reward.Experience) == 8200 &&
                        quests.Sum(q => q.Reward.Currency) == 1250, "16개 퀘스트와 보상 합계");
                Require(quests.Where(q => q.QuestType == QuestType.Main).Sum(CountEncounters) == 8 &&
                        quests.Where(q => q.QuestType == QuestType.Side).Sum(CountEncounters) == 3,
                    "지정 조우 목표 8+3");

                GameSessionData.Reset();
                GameSessionData.ConfigurePlayer(PlayerVisualType.Male, "Chapter4 격리 QA");
                GameSessionData.SelectPlayerPath("path.mobility");
                GameSessionData.SelectJob("fighter");
                GameSessionData.RecordLocation("World_Chapter4_F2", "Spawn_FromF1");
                Require(GameSaveService.SelectSlot(1), "격리 슬롯");
                const string canal = "side_ch4_canal_keeper";
                Require(Act(canal, QuestObjectiveType.TalkToNpc, "ch4_canal_keeper"), "수로 수락");
                Require(!Act(canal, QuestObjectiveType.Interact, "ch4_canal_c"), "잘못된 목표 순서 거부");
                Require(Act(canal, QuestObjectiveType.Interact, "ch4_canal_a"), "첫 조사");
                Require(GameSaveService.TryLoadSlot(1, out var data), "저장 재읽기");
                GameSaveService.RestoreSession(1, data);
                Require(Act(canal, QuestObjectiveType.Interact, "ch4_canal_b") &&
                        Act(canal, QuestObjectiveType.Interact, "ch4_canal_c"), "복원 후 나머지 조사");
                GameSaveService.BeforeSlotReplaceForAudit = () => throw new IOException("의도한 기록 실패");
                int currency = EconomyService.GetCurrency();
                Require(!Act(canal, QuestObjectiveType.TalkToNpc, "ch4_canal_keeper") &&
                        EconomyService.GetCurrency() == currency && QuestService.GetState(canal) == QuestState.Active,
                    "기록 실패 시 보상과 상태 복구");
                GameSaveService.BeforeSlotReplaceForAudit = null;
                Require(Act(canal, QuestObjectiveType.TalkToNpc, "ch4_canal_keeper") &&
                        !Act(canal, QuestObjectiveType.TalkToNpc, "ch4_canal_keeper") &&
                        EconomyService.GetCurrency() == currency + 70, "수로 보고 보상 한 번");
                const string auxiliary = "side_ch4_aux_guide";
                Require(Act(auxiliary, QuestObjectiveType.TalkToNpc, "ch4_aux_guide") &&
                        !Act(auxiliary, QuestObjectiveType.GenericSignal, "ch4_control_circuit") &&
                        Act(auxiliary, QuestObjectiveType.GenericSignal, "ch4_aux_circuit") &&
                        Act(auxiliary, QuestObjectiveType.TalkToNpc, "ch4_aux_guide") &&
                        EconomyService.GetCurrency() == currency + 160, "보조 회로 독립과 보상");
                var prior = QuestService.ExportSaveData();
                var definition = quests.Single(quest => quest.QuestId == "main_37_chapter4");
                QuestService.ImportSaveData(new QuestProgressSaveData
                {
                    ActiveQuests = new[]
                    {
                        new ActiveQuestSaveData
                        {
                            QuestId = definition.QuestId,
                            Objectives = definition.Objectives.Take(2).Select(step =>
                                new QuestObjectiveProgressData { ObjectiveId = step.ObjectiveId, CurrentCount = 1 }).ToArray()
                        }
                    }
                });
                Require(!Act(definition.QuestId, QuestObjectiveType.GenericSignal, "ch4_aux_circuit") &&
                        Act(definition.QuestId, QuestObjectiveType.GenericSignal, "ch4_control_circuit") &&
                        !Act(definition.QuestId, QuestObjectiveType.GenericSignal, "ch4_control_circuit") &&
                        QuestService.ActiveMainQuest.CurrentObjective.TargetId == "ch4_boss_revealed",
                    "제어 회로 독립 및 해결 목표 한 번");
                QuestService.ImportSaveData(prior);
                Debug.Log("CHAPTER4_CONTENT_QUEST_PASS");
                EconomyService.Import(500);
                const string potion = "item_healing_potion_small";
                Require(InventoryService.TryAddItem(potion, 45) && SharedBankService.TryDeposit(potion, 45),
                    "은행 입고 45개");
                var bank = SharedBankService.ExportSaveData().Stacks;
                Require(bank.Select(stack => stack.Count).SequenceEqual(new[] { 20, 20, 5 }),
                    "은행 스택 20+20+5");
                Require(SharedBankService.TrySplit(0, 4) && SharedBankService.TryMerge(3) &&
                        SharedBankService.TrySort() && SharedBankService.UsedSlots == 3, "은행 분할·병합·정렬");
                GameSaveService.BeforeSlotReplaceForAudit = () => throw new IOException("은행 저장 실패 주입");
                Require(!SharedBankService.TryWithdraw(0, 3) && InventoryService.GetItemCount(potion) == 0 &&
                        SharedBankService.ExportSaveData().Stacks.Sum(stack => stack.Count) == 45,
                    "은행 출고 저장 실패 후 수량 보존");
                GameSaveService.BeforeSlotReplaceForAudit = null;
                Require(SharedBankService.TryWithdraw(0, 3) && InventoryService.GetItemCount(potion) == 3,
                    "은행 출고 성공");
                Require(SharedBankService.TryExpand() && SharedBankService.TryExpand() && SharedBankService.TryExpand() &&
                        SharedBankService.TryExpand() && !SharedBankService.TryExpand() && SharedBankService.Capacity == 200 &&
                        EconomyService.GetCurrency() == 150, "은행 단계 가격·200칸 상한");
                Require(GameSaveService.TryLoadSlot(1, out var bankSaved), "은행 슬롯 재읽기");
                GameSessionData.Reset();
                Require(SharedBankService.Capacity == 100 && SharedBankService.UsedSlots == 0, "다른 세션으로 은행 상태 누출 방지");
                GameSaveService.RestoreSession(1, bankSaved);
                Require(SharedBankService.Capacity == 200 && SharedBankService.ExportSaveData().Stacks.Sum(stack => stack.Count) == 42,
                    "은행 상태 및 잔여 수량 복원");
                Debug.Log("CHAPTER4_CONTENT_BANK_PASS");
            }
            finally
            {
                GameSaveService.BeforeSlotReplaceForAudit = null;
                GameSaveService.FinishAudit();
            }
        }

        public static void RunUiBatch()
        {
            SessionState.SetBool(SessionKey + ".UI", true);
            RunBatch();
        }

        private static void RunUiInPlay()
        {
            GameSaveService.AuditSaveDirectory = Path.GetFullPath("Chapter4ContentEvidence/UiSaves-" + Guid.NewGuid().ToString("N"));
            try
            {
                GameSessionData.Reset();
                GameSessionData.ConfigurePlayer(PlayerVisualType.Male, "Chapter4 QA");
                GameSessionData.SelectPlayerPath("path.mobility");
                GameSessionData.SelectJob("fighter");
                GameSessionData.RecordLocation("World_Chapter4_Lumiterra", "Spawn_FromF2");
                GameSaveService.SelectSlot(1);
                EconomyService.Import(100);
                Require(InventoryService.TryAddItem("item_healing_potion_small", 45) &&
                        SharedBankService.TryDeposit("item_healing_potion_small", 22),
                    "UI용 격리 가방·은행 수량");
                var inventory = new GameObject("AuditInventory").AddComponent<ProjectLimitless.UI.InventoryPresenter>();
                inventory.Open();
                var consumable = GameObject.Find("Category_Consumable").GetComponent<UnityEngine.UI.Button>();
                var gear = GameObject.Find("Category_Equipment").GetComponent<UnityEngine.UI.Button>();
                gear.onClick.Invoke();
                Require(GameObject.Find("Item_item_healing_potion_small") == null, "장비 분류에서 소모품 제외");
                consumable.onClick.Invoke();
                Require(GameObject.Find("Item_item_healing_potion_small") != null, "소모품 분류 표시");
                CaptureCanvas(inventory.GetComponentInChildren<Canvas>(), "Bag");
                inventory.Close();
                var bankType = typeof(ProjectLimitless.UI.InventoryPresenter).Assembly.GetType("ProjectLimitless.UI.SharedBankPresenter");
                bankType.GetMethod("Open").Invoke(null, null);
                var bank = GameObject.Find("SharedBank");
                Require(bank != null && GameObject.Find("BankSummary").GetComponent<UnityEngine.UI.Text>().text.Contains("2/100"),
                    "은행 공용 용량 표시");
                CaptureCanvas(bank.GetComponentInChildren<Canvas>(), "Bank");
                Debug.Log("CHAPTER4_CONTENT_UI_PASS");
            }
            finally { GameSaveService.FinishAudit(); }
        }

        private static void CaptureCanvas(Canvas canvas, string label)
        {
            // 격리 카메라의 표적 크기를 바꾸어 같은 실제 UI를 두 화면비로 렌더링합니다.
            var camera = new GameObject("AuditUICamera").AddComponent<Camera>();
            camera.transform.position = new Vector3(0, 0, -10);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.05f, .08f, .13f);
            camera.orthographic = true;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 5;
            foreach (int height in new[] { 720, 800 })
            {
                var target = RenderTexture.GetTemporary(1280, height, 24);
                var before = RenderTexture.active;
                camera.targetTexture = target;
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = target;
                var pixels = new Texture2D(1280, height, TextureFormat.RGB24, false);
                pixels.ReadPixels(new Rect(0, 0, 1280, height), 0, 0);
                string evidence = Path.GetFullPath("Chapter4ContentEvidence");
                Directory.CreateDirectory(evidence);
                File.WriteAllBytes(Path.Combine(evidence, label + "_" + height + ".png"), pixels.EncodeToPNG());
                Require(pixels.GetPixel(640, height / 2) != pixels.GetPixel(5, 5), $"{label} 1280×{height} UI 렌더");
                UnityEngine.Object.Destroy(pixels);
                camera.targetTexture = null;
                RenderTexture.active = before;
                RenderTexture.ReleaseTemporary(target);
            }
            UnityEngine.Object.Destroy(camera.gameObject);
        }

        public static void RunItemsBatch()
        {
            var equipment = ItemCatalog.All.Where(item => item.ItemId.StartsWith("equip_", StringComparison.Ordinal)).ToArray();
            Require(equipment.Length == 44 && equipment.All(item => item.Category == ItemCategory.Equipment &&
                item.Icon != null && item.MaxStack == 1 && item.SellPrice == item.BuyPrice / 2),
                "장비 44종과 승인 Sprite 및 가격");
            string[] materials =
            {
                "material_insulation_gear", "material_conductive_claw", "material_conductive_spider_silk",
                "material_fusion_armor_plate", "material_mana_lens", "material_precision_clockwork",
                "material_high_density_power_core", "material_sealing_crystal", "material_searing_crystal",
                "material_eternal_frost_crystal", "material_arcane_power_crystal", "material_frost_vole_frosted_fur"
            };
            Require(materials.All(id => ItemCatalog.TryGet(id, out var item) &&
                item.Category == ItemCategory.Material && item.Icon != null), "잡템 12종과 기존 털뭉치 재사용");
            Require(ItemCatalog.TryGet("item_shock_insulation_potion", out var soda) &&
                soda.EffectType == ItemEffectType.RemoveShock && soda.BuyPrice == 20 && soda.SellPrice == 20,
                "기존 감전 아이템 Save ID와 현행 거래 보존");
            Debug.Log("CHAPTER4_CONTENT_CATALOG_PASS");
        }

        private static int CountEncounters(QuestDefinition quest) =>
            quest.Objectives.Count(step => step.ObjectiveType == QuestObjectiveType.DefeatEncounter);

        private static bool Act(string quest, QuestObjectiveType type, string target) =>
            QuestService.TryCommitChapter4Action(quest, type, target);

        private static void Require(bool passed, string check)
        {
            if (!passed) throw new InvalidOperationException(check);
            Debug.Log("PASS " + check);
        }
    }
}
