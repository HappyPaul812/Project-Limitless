using System;
using System.Collections;
using System.IO;
using System.Linq;
using ProjectLimitless.Core;
using ProjectLimitless.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ProjectLimitless.EditorTools
{
    /// <summary>가방·장착·공방의 거래/호환 계약을 빈 격리 슬롯에서 확인합니다. 조우 승리 이벤트는 주입하지 않습니다.</summary>
    [InitializeOnLoad]
    internal static class Chapter4IntegratedSystemsAudit
    {
        private const string SessionKey = "Limitless.Ch4IntegratedSystemsAudit";
        private const string Material = "material_conductive_spider_silk";
        private const string Gear = "material_insulation_gear";
        private const string Armor = "equip_armor_t1";

        static Chapter4IntegratedSystemsAudit()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(SessionKey, false)) return;
                SessionState.SetBool(SessionKey, false);
                EditorApplication.update += Begin;
            };
        }

        public static void Run()
        {
            if (!Application.isBatchMode || !Application.dataPath.Contains("ch4-integrated-systems-20261209"))
                throw new InvalidOperationException("격리 배치에서만 실행하세요.");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SessionState.SetBool(SessionKey, true);
            EditorApplication.EnterPlaymode();
        }

        private static void Begin()
        {
            EditorApplication.update -= Begin;
            var runner = new GameObject("IntegratedAuditRunner").AddComponent<ProjectLimitless.Battle.BattleActionPresenter>();
            runner.StartCoroutine(Step());
        }

        // 예외를 코루틴 안에서 잡아 실패한 배치가 대기 상태로 남지 않게 합니다.
        private static IEnumerator Step()
        {
            using var checks = RunChecks().GetEnumerator();
            while (true)
            {
                bool more;
                try { more = checks.MoveNext(); }
                catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); yield break; }
                if (!more) break;
                yield return checks.Current;
            }
            Debug.Log("CH4_INTEGRATED_SYSTEMS_PASS");
            EditorApplication.Exit(0);
        }

        private static System.Collections.Generic.IEnumerable<object> RunChecks()
        {
            GameSaveService.AuditSaveDirectory = Path.GetFullPath("Temp/IntegratedSystemsAudit-" + Guid.NewGuid().ToString("N"));
            Seed("path.vision");
            Require(InventoryService.Capacity == 60 && SharedBankService.Capacity == 100, "기본 가방·은행 용량");
            InventoryService.ImportSaveData(new[] { new InventoryEntry(Material, 1199) });
            Require(InventoryService.UsedSlots == 60 && InventoryService.GetAddableAmount(Material) == 1
                && !InventoryService.CanAddItem(Armor, 1), "만석에서 기존 스택만 추가");
            Require(GameSaveService.SaveCurrentSession(), "격리 원본 저장");
            var loot = new RewardBundle { Items = new[] { new ItemReward { ItemId = Material, Count = 4 } } };
            var received = loot.ApplyBestEffort(keepUnclaimedLoot: true);
            Require(received.AppliedReward.Items.Single().Count == 1 && InventoryService.HasPendingLoot,
                "전리품 일부 지급 및 나머지 보류");
            Require(InventoryService.TryBuyExpansionTicket() && !InventoryService.TryBuyExpansionTicket(),
                "만석 확장권 구매 및 중복 차단");
            Require(GameSaveService.TryLoadSlot(1, out var saved), "확장권과 전리품 저장");
            GameSaveService.RestoreSession(1, saved);
            Require(InventoryService.HasPendingLoot && InventoryService.HasExpansionTicket &&
                InventoryService.TryUseExpansionTicket() && !InventoryService.TryUseExpansionTicket()
                && InventoryService.Capacity == 70, "확장권과 미수령 전리품 재접속 및 1회 소비");
            Require(InventoryService.TryClaimPendingLoot() && !InventoryService.TryClaimPendingLoot()
                && InventoryService.GetItemCount(Material) == 1203, "전리품 재수령 및 중복 방지");

            InventoryService.Reset();
            InventoryService.ImportSaveData(new[] { new InventoryEntry(Material, 1221) });
            Require(InventoryService.GetItemCount(Material) == 1221 && !InventoryService.CanAddItem(Material, 1)
                && GameSaveService.SaveCurrentSession(), "초과 Save 수량 보존과 신규 획득 제한");

            InventoryService.Reset();
            Require(InventoryService.TryAddItem(Armor, 1), "장비 준비");
            const string player = PartyResourceService.PlayerCharacterId;
            PartyResourceService.ConfigureForAudit(player, 12, 0, 100, 0);
            Require(EquipmentService.TryEquip(player, Armor), "방호구 교체");
            Require(PartyResourceService.TryGet(player, out var resources) && resources.CurrentHp == 12, "교체로 HP 회복 금지");
            Require(InventoryService.GetItemCount("equip_armor_t0") == 1 &&
                ShopService.TrySell("equip_armor_t0", 1) == ShopTransactionResult.Success, "기본 방호구 1T 판매");
            Require(EquipmentService.TryUnequip(player, 1) && GameSaveService.TryLoadSlot(1, out saved), "방호구 해제 저장");
            GameSaveService.RestoreSession(1, saved);
            Require(string.IsNullOrEmpty(EquipmentService.GetLoadout(player).Armor) &&
                InventoryService.GetItemCount("equip_armor_t0") == 0, "판매 후 무료 재지급 금지");

            foreach (var path in new[] { "path.vision", "path.hearing", "path.intellectual", "path.mobility", "path.emotional-scar" })
            {
                yield return null;
                Seed(path);
                QuestService.ImportSaveData(new QuestProgressSaveData { CompletedQuestIds = new[] { "main_33_chapter4" } });
                Require(InventoryService.TryAddItem(Gear, 2) && InventoryService.TryAddItem(Material, 2), "강화 재료 준비");
                var upgrade = WorkshopRecipes.ForCharacter(player).Single(recipe => recipe.IsUpgrade);
                int before = EconomyService.GetCurrency();
                GameSaveService.BeforeSlotReplaceForAudit = () => throw new IOException("의도한 저장 실패");
                Require(!WorkshopRecipes.TryCraft(player, upgrade) && EquipmentService.PathUpgrade(player) == 0 &&
                    InventoryService.GetItemCount(Gear) == 2 && EconomyService.GetCurrency() == before, "제작 실패 원자적 복구");
                GameSaveService.BeforeSlotReplaceForAudit = null;
                Require(WorkshopRecipes.TryCraft(player, upgrade) && !WorkshopRecipes.TryCraft(player, upgrade)
                    && EquipmentService.PathUpgrade(player) == 1 && InventoryService.GetItemCount(Gear) == 1
                    && InventoryService.GetItemCount(EquipmentService.PathItem(player)) == 0 && EconomyService.GetCurrency() == before - 40,
                    "기존 매개체 영구 강화 " + path);
            }
        }

        private static void Seed(string path)
        {
            GameSessionData.Reset();
            GameSessionData.ConfigurePlayer(PlayerVisualType.Male, "Chapter4 통합 격리 QA");
            GameSessionData.SelectPlayerPath(path);
            GameSessionData.SelectJob("fighter");
            GameSessionData.RecordLocation("World_Chapter4_F1", "Spawn_FromLumiterra");
            Require(GameSaveService.SelectSlot(1), "격리 슬롯");
            EconomyService.Import(1000);
        }

        private static void Require(bool result, string check)
        {
            if (!result) throw new InvalidOperationException(check);
            Debug.Log("INTEGRATED PASS " + check);
        }


    }
}
