using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ProjectLimitless.Battle;
using ProjectLimitless.Core;
using ProjectLimitless.NPC;
using ProjectLimitless.Player;
using ProjectLimitless.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectLimitless.EditorTools
{
    /// <summary>실제 세 마을에서 등장과 서비스 진입점을 읽고, 격리 저장 슬롯으로 거래와 복원을 검사합니다.</summary>
    [InitializeOnLoad]
    internal static class VillageServiceApplyAudit
    {
        private const string Key = "Limitless.VillageServiceApplyAudit";
        static VillageServiceApplyAudit()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Key, false)) return;
                SessionState.SetBool(Key, false);
                EditorApplication.update += Begin;
            };
        }

        public static void Run()
        {
            if (!Application.isBatchMode || !Application.dataPath.Contains("service-npc-apply-20261209"))
                throw new InvalidOperationException("서비스 NPC 격리 배치 전용입니다.");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            SessionState.SetBool(Key, true);
            EditorApplication.EnterPlaymode();
        }

        private static void Begin()
        {
            EditorApplication.update -= Begin;
            GameSaveService.AuditSaveDirectory = Path.GetFullPath("Temp/ServiceNpcAudit-" + Guid.NewGuid().ToString("N"));
            var runner = new GameObject("ServiceNpcFixture").AddComponent<BattleActionPresenter>();
            UnityEngine.Object.DontDestroyOnLoad(runner);
            runner.StartCoroutine(Step());
        }

        private static IEnumerator Step()
        {
            using var iterator = Checks().GetEnumerator();
            while (true)
            {
                bool more;
                try { more = iterator.MoveNext(); }
                catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); yield break; }
                if (!more) break;
                yield return iterator.Current;
            }
            Debug.Log("VILLAGE_SERVICE_APPLY_PASS");
            EditorApplication.Exit(0);
        }

        private static IEnumerable<object> Checks()
        {
            GameSessionData.Reset();
            GameSessionData.ConfigurePlayer(PlayerVisualType.Male, "서비스 격리 QA");
            GameSessionData.SelectPlayerPath("path.mobility");
            GameSessionData.SelectJob("guardian");
            GameSessionData.RecordLocation("World_StarterVillage", "Spawn_From_Field01");
            Require(GameSaveService.SelectSlot(1), "격리 슬롯");
            EconomyService.Import(100);
            foreach (var town in new[] { ("World_StarterVillage","starter-village"), ("Arbel","arbel"), ("World_FrostwayVillage","frostway") })
            {
                SetQuestState(false);
                yield return SceneManager.LoadSceneAsync(town.Item1, LoadSceneMode.Single);
                yield return null;
                var bank = Role(town.Item2 + "-bank");
                var shop = Role(town.Item2 + "-equipment-shop");
                Require(bank && shop && !Role(town.Item2 + "-crafting"), town.Item1 + " Main33 전 역할");
                Require(!bank.GetComponent<SpriteRenderer>().sprite.Equals(shop.GetComponent<SpriteRenderer>().sprite), "은행 및 장비 원화 분리");
                shop.Interact(shop.GetComponent<NpcController>());
                Require(ShopPresenter.Instance != null && ShopPresenter.Instance.IsOpen, "장비 상점 정상 역할 진입");
                var current = ShopPresenter.Instance;
                const string basic = "equip_armor_t0";
                Button stock = current.GetComponentsInChildren<Button>().Single(b => b.name == "Item_" + basic);
                stock.onClick.Invoke();
                int before = EconomyService.GetCurrency();
                current.GetComponentsInChildren<Button>().Single(b => b.name == "BuyButton").onClick.Invoke();
                Require(InventoryService.GetItemCount(basic) == 1 && EconomyService.GetCurrency() == before - 1, "기본 방호구 1T 구매");
                current.SelectTradeMode(false);
                current.GetComponentsInChildren<Button>().Single(b => b.name == "Item_" + basic).onClick.Invoke();
                current.GetComponentsInChildren<Button>().Single(b => b.name == "SellButton").onClick.Invoke();
                Require(InventoryService.GetItemCount(basic) == 0 && EconomyService.GetCurrency() == before, "기본 방호구 1T 판매");
                current.Close();
                bank.Interact(bank.GetComponent<NpcController>());
                var bankUi = GameObject.Find("SharedBank");
                Require(bankUi, "은행 정상 역할 진입");
                Require(InventoryService.TryAddItem(basic, 1) && SharedBankService.TryDeposit(basic, 1), "기본 방호구 은행 보관");
                int index = Array.FindIndex(SharedBankService.ExportSaveData().Stacks, x => x.ItemId == basic);
                Require(SharedBankService.TryWithdraw(index, 1) && InventoryService.TryRemoveItem(basic, 1), "기본 방호구 은행 출고");
                var close = bankUi.GetComponentsInChildren<Button>().FirstOrDefault(b => b.GetComponentInChildren<Text>()?.text == "닫기");
                if (close != null) close.onClick.Invoke();
                else UnityEngine.Object.Destroy(bankUi);
                yield return null;

                SetQuestState(true);
                yield return null;
                var artisan = Role(town.Item2 + "-crafting");
                Require(artisan && artisan.GetComponent<SpriteRenderer>().sprite && artisan.GetComponent<BoxCollider2D>(), "Main33 완료 제작 NPC 및 원화");
                artisan.Interact(artisan.GetComponent<NpcController>());
                var workshop = UnityEngine.Object.FindAnyObjectByType<WorkshopPresenter>();
                Require(workshop != null, "제작 화면 정상 역할 진입");
                const string gear = "material_insulation_gear";
                const string silk = "material_conductive_spider_silk";
                Require(InventoryService.TryAddItem(gear, 1) && InventoryService.TryAddItem(silk, 1), "강화 재료");
                const string player = PartyResourceService.PlayerCharacterId;
                var recipe = WorkshopRecipes.ForCharacter(player).Single(x => x.IsUpgrade);
                if (EquipmentService.PathUpgrade(player) == 0)
                    Require(WorkshopRecipes.TryCraft(player, recipe), "매개체 실제 거래 및 저장");
                Require(!WorkshopRecipes.TryCraft(player, recipe) && EquipmentService.PathUpgrade(player) == 1, "강화 중복 차단");
                Require(GameSaveService.SaveCurrentSession(town.Item1), "현재 마을과 Main33 상태를 격리 슬롯에 저장");
                Require(GameSaveService.TryLoadSlot(1, out var save), "실제 격리 Save 읽기");
                GameSaveService.RestoreSession(1, save);
                Require(EquipmentService.PathUpgrade(player) == 1 && Role(town.Item2 + "-crafting"), "저장 복원 후 강화 및 제작 NPC");
                UnityEngine.Object.Destroy(workshop.gameObject);
                yield return null;
                SetQuestState(false);
                yield return null;
                Require(!Role(town.Item2 + "-crafting"), "Main33 미완료 슬롯 전환 후 제작 NPC만 제거");
            }
        }

        private static void SetQuestState(bool completed)
        {
            QuestService.ImportSaveData(new QuestProgressSaveData
            {
                CompletedQuestIds = completed ? new[] { "main_33_chapter4" } : Array.Empty<string>()
            });
        }

        private static VillageNpcRole Role(string id) =>
            UnityEngine.Object.FindObjectsByType<VillageNpcRole>().SingleOrDefault(x => x.NpcId == id);

        private static void Require(bool ok, string label)
        {
            if (!ok) throw new InvalidOperationException(label);
            Debug.Log("SERVICE PASS " + label);
        }
    }
}
