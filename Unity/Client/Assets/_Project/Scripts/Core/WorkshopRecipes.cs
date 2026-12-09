using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ProjectLimitless.Core
{
    public sealed class WorkshopRecipe
    {
        public readonly string Result;
        public readonly int Price;
        public readonly (string Id, int Count)[] Materials;
        public bool IsUpgrade => Result == null;

        public WorkshopRecipe(string result, int price, params (string Id, int Count)[] materials)
        { Result = result; Price = price; Materials = materials; }
    }

    /// <summary>모든 제작 NPC가 같은 정본을 사용합니다. 공용 가방의 재료와 화폐를 슬롯 저장과 함께 확정합니다.</summary>
    public static class WorkshopRecipes
    {
        private static readonly WorkshopRecipe[] Recipes =
        {
            new("equip_guardian_sword_t4", 30, ("material_conductive_claw", 2), ("material_precision_clockwork", 1)),
            new("equip_healer_relic_t4", 30, ("material_conductive_claw", 2), ("material_precision_clockwork", 1)),
            new("equip_sharpshooter_bow_t4", 30, ("material_conductive_claw", 2), ("material_precision_clockwork", 1)),
            new("equip_fighter_greatsword_t4", 30, ("material_conductive_claw", 2), ("material_precision_clockwork", 1)),
            new("equip_mage_staff_t4", 30, ("material_conductive_claw", 2), ("material_precision_clockwork", 1)),
            new("equip_armor_t4", 30, ("material_fusion_armor_plate", 2), ("material_insulation_gear", 1)),
            new("equip_core_resistance", 20, ("material_sealing_crystal", 1), ("material_insulation_gear", 2)),
            new("equip_core_lightning", 20, ("material_searing_crystal", 1), ("material_conductive_claw", 1), ("material_mana_lens", 1)),
            new("equip_core_life", 20, ("material_eternal_frost_crystal", 1), ("material_frost_vole_frosted_fur", 1), ("material_conductive_spider_silk", 1)),
            new("equip_core_life", 20, ("material_eternal_frost_crystal", 1), ("material_conductive_spider_silk", 1), ("material_insulation_gear", 1)),
            new("equip_core_haste", 20, ("material_arcane_power_crystal", 1), ("material_conductive_claw", 1), ("material_precision_clockwork", 1)),
            new(null, 40, ("material_insulation_gear", 1), ("material_conductive_spider_silk", 1))
        };

        private static bool crafting;
        private static int lastClickFrame = -1;
        public static bool IsUnlocked => EquipmentService.CraftingUnlocked;
        public static IEnumerable<WorkshopRecipe> ForCharacter(string id) => Recipes.Where(recipe =>
            recipe.IsUpgrade ? EquipmentService.PathItem(id) != null : EquipmentService.CanUseItem(id, recipe.Result));

        public static bool CanCraft(string id, WorkshopRecipe recipe) =>
            IsUnlocked && recipe != null && ForCharacter(id).Contains(recipe) &&
            (!recipe.IsUpgrade || EquipmentService.PathUpgrade(id) == 0) &&
            EconomyService.CanAfford(recipe.Price) &&
            recipe.Materials.All(material => InventoryService.HasItem(material.Id, material.Count));

        public static bool TryCraft(string id, WorkshopRecipe recipe)
        {
            if (crafting || Time.frameCount == lastClickFrame || GameSaveService.CurrentSlotIndex <= 0 ||
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Battle" ||
                !CanCraft(id, recipe)) return false;

            var bag = InventoryService.ExportSaveData();
            int balance = EconomyService.GetCurrency();
            crafting = true;
            try
            {
                // 재료를 먼저 소비해 확보한 칸도 제작품 수용량에 반영합니다.
                foreach (var material in recipe.Materials) InventoryService.TryRemoveItem(material.Id, material.Count);
                EconomyService.TrySpendCurrency(recipe.Price);
                bool result = recipe.IsUpgrade ? EquipmentService.SetPathUpgrade(id, 1) :
                    InventoryService.TryAddItem(recipe.Result, 1);
                if (result && GameSaveService.SaveCurrentSession())
                {
                    lastClickFrame = Time.frameCount;
                    return true;
                }
                if (recipe.IsUpgrade && result) EquipmentService.SetPathUpgrade(id, 0);
                InventoryService.ImportSaveData(bag);
                EconomyService.Import(balance);
                return false;
            }
            finally { crafting = false; }
        }
    }
}
