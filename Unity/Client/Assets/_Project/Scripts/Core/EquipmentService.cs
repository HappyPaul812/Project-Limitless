using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;

namespace ProjectLimitless.Core
{
    /// <summary>영입자별 장착 ID와 길 매개체 강화 단계를 저장합니다. 장착품은 가방에 중복 기록하지 않습니다.</summary>
    [Serializable]
    public sealed class CharacterEquipmentSaveData
    {
        public string CharacterId;
        public string Weapon;
        public string Armor;
        public string Core;
        public int PathUpgrade;
    }

    public static class EquipmentService
    {
        private static readonly Dictionary<string, CharacterEquipmentSaveData> Loadouts = new(StringComparer.Ordinal);
        private static readonly int[] TierBonuses = { 0, 5, 8, 12, 18 };
        private static bool committing;

        public static string[] GetOwners() => new[] { PartyResourceService.PlayerCharacterId }
            .Concat(CompanionRosterService.UnlockedCharacterIds.Where(id => CompanionCatalog.Find(id) != null)
                .OrderBy(id => id, StringComparer.Ordinal)).ToArray();

        private static string Job(string id) => id == PartyResourceService.PlayerCharacterId
            ? GameSessionData.SelectedJobId : CompanionCatalog.Find(id)?.JobId;

        private static string WeaponPrefix(string job) => job switch
        {
            "guardian" => "equip_guardian_sword_t",
            "healer" => "equip_healer_relic_t",
            "sharpshooter" => "equip_sharpshooter_bow_t",
            "fighter" => "equip_fighter_greatsword_t",
            "mage" => "equip_mage_staff_t",
            _ => null
        };

        private static bool IsWeapon(string id) => id.StartsWith("equip_", StringComparison.Ordinal) &&
            id.Length >= 3 && id[id.Length - 3] == '_' && id[id.Length - 2] == 't' &&
            !id.StartsWith("equip_armor_", StringComparison.Ordinal) && !id.StartsWith("equip_path_", StringComparison.Ordinal);

        public static bool IsBasicTradeItem(string id) => !string.IsNullOrEmpty(id) &&
            (id == "equip_armor_t0" || (IsWeapon(id) && id.EndsWith("_t0", StringComparison.Ordinal)));

        private static CharacterEquipmentSaveData Resolve(string id)
        {
            if (string.IsNullOrEmpty(id) || (id != PartyResourceService.PlayerCharacterId &&
                !CompanionRosterService.IsUnlocked(id))) return null;
            var weapon = WeaponPrefix(Job(id));
            if (weapon == null) return null;
            if (!Loadouts.TryGetValue(id, out var state))
            {
                // 기존 슬롯 또는 신규 영입의 첫 접근에서만 기본품을 장착합니다.
                // 빈 슬롯도 행을 유지하므로 판매 후 기본품을 다시 받지 않습니다.
                state = new CharacterEquipmentSaveData { CharacterId = id, Weapon = weapon + "0", Armor = "equip_armor_t0" };
                Loadouts.Add(id, state);
            }
            return state;
        }

        public static CharacterEquipmentSaveData GetLoadout(string id)
        {
            var state = Resolve(id);
            return state == null ? null : Copy(state);
        }

        private static CharacterEquipmentSaveData Copy(CharacterEquipmentSaveData state) => new()
        {
            CharacterId = state.CharacterId, Weapon = state.Weapon, Armor = state.Armor,
            Core = state.Core, PathUpgrade = state.PathUpgrade
        };

        internal static CharacterEquipmentSaveData[] Export()
        {
            foreach (string id in GetOwners()) Resolve(id);
            return Loadouts.Values.OrderBy(state => state.CharacterId, StringComparer.Ordinal).Select(Copy).ToArray();
        }

        internal static void Import(CharacterEquipmentSaveData[] data)
        {
            Loadouts.Clear();
            foreach (var state in data ?? Array.Empty<CharacterEquipmentSaveData>())
                if (state != null && !string.IsNullOrWhiteSpace(state.CharacterId)) Loadouts[state.CharacterId] = Copy(state);
        }

        internal static bool IsValidSave(CharacterEquipmentSaveData[] data)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            return data == null || data.All(state => state != null && !string.IsNullOrWhiteSpace(state.CharacterId)
                && seen.Add(state.CharacterId) && state.PathUpgrade >= 0 && state.PathUpgrade <= 1
                && ValidSlot(state.Weapon, IsWeapon)
                && ValidSlot(state.Armor, id => id.StartsWith("equip_armor_", StringComparison.Ordinal))
                && ValidSlot(state.Core, id => id.StartsWith("equip_core_", StringComparison.Ordinal)));
        }

        private static bool ValidSlot(string id, Func<string, bool> accepts) => string.IsNullOrEmpty(id) ||
            (accepts(id) && ItemCatalog.TryGet(id, out var item) && item.Category == ItemCategory.Equipment);

        private static int TierBonus(string id)
        {
            if (string.IsNullOrEmpty(id)) return 0;
            int tier = id[id.Length - 1] - '0';
            return tier >= 0 && tier < TierBonuses.Length ? TierBonuses[tier] : 0;
        }

        private static int ApplyBonus(int original, string item) =>
            (int)Math.Min(int.MaxValue, ((long)original * (100 + TierBonus(item)) + 50) / 100);

        public static int Attack(string id, int original) => ApplyBonus(original, Resolve(id)?.Weapon);
        public static int MaxHp(string id, int original) => ApplyBonus(original, Resolve(id)?.Armor);
        public static string Core(string id) => Resolve(id)?.Core;
        public static int PathUpgrade(string id) => Resolve(id)?.PathUpgrade ?? 0;

        public static string PathItem(string id)
        {
            var path = id == PartyResourceService.PlayerCharacterId
                ? GameSessionData.SelectedPlayerPathId : CompanionCatalog.Find(id)?.PathId;
            string name = path switch
            {
                "path.vision" => "vision", "path.hearing" => "hearing", "path.intellectual" => "intellectual",
                "path.mobility" => "mobility", "path.emotional-scar" => "emotional", _ => null
            };
            return name == null ? null : $"equip_path_{name}_t{(PathUpgrade(id) == 0 ? 0 : 4)}";
        }

        internal static bool CanUseItem(string owner, string itemId)
        {
            var state = Resolve(owner);
            if (state == null || !ItemCatalog.TryGet(itemId, out var item) || item.Category != ItemCategory.Equipment)
                return false;
            return itemId.StartsWith(WeaponPrefix(Job(owner)), StringComparison.Ordinal) ||
                itemId.StartsWith("equip_armor_", StringComparison.Ordinal) ||
                itemId.StartsWith("equip_core_", StringComparison.Ordinal);
        }

        internal static bool SetPathUpgrade(string owner, int stage)
        {
            var state = Resolve(owner);
            if (state == null || PathItem(owner) == null || stage < 0 || stage > 1) return false;
            state.PathUpgrade = stage;
            return true;
        }

        private static bool CanEdit => !committing && GameSaveService.CurrentSlotIndex > 0 &&
            SceneManager.GetActiveScene().name != "Battle";

        public static bool TryEquip(string id, string itemId)
        {
            if (!CanEdit || !ItemCatalog.TryGet(itemId, out var item) || item.Category != ItemCategory.Equipment ||
                !InventoryService.HasItem(itemId, 1)) return false;
            var state = Resolve(id);
            if (state == null) return false;
            var weapon = WeaponPrefix(Job(id));
            if (itemId.StartsWith(weapon, StringComparison.Ordinal))
                return Exchange(state, itemId, state.Weapon, value => state.Weapon = value);
            if (itemId.StartsWith("equip_armor_", StringComparison.Ordinal))
                return Exchange(state, itemId, state.Armor, value => state.Armor = value);
            if (itemId.StartsWith("equip_core_", StringComparison.Ordinal) && CraftingUnlocked)
                return Exchange(state, itemId, state.Core, value => state.Core = value);
            return false;
        }

        public static bool TryUnequip(string id, int slot)
        {
            if (!CanEdit) return false;
            var state = Resolve(id);
            if (state == null) return false;
            return slot switch
            {
                0 => Exchange(state, null, state.Weapon, value => state.Weapon = value),
                1 => Exchange(state, null, state.Armor, value => state.Armor = value),
                2 => Exchange(state, null, state.Core, value => state.Core = value),
                _ => false
            };
        }

        internal static bool CraftingUnlocked => QuestService.GetState("main_33_chapter4") == QuestState.Completed;

        private static bool Exchange(CharacterEquipmentSaveData owner, string incoming, string previous, Action<string> set)
        {
            if (string.Equals(incoming, previous, StringComparison.Ordinal)) return false;
            var bag = InventoryService.ExportSaveData();
            bool hasResources = PartyResourceService.TryGet(owner.CharacterId, out var resources);
            committing = true;
            try
            {
                // 먼저 장착할 장비의 칸을 비워 만석에서도 한 칸 맞교환이 가능합니다.
                if (!string.IsNullOrEmpty(incoming) && !InventoryService.TryRemoveItem(incoming, 1)) return false;
                if (!string.IsNullOrEmpty(previous) && !InventoryService.TryAddItem(previous, 1))
                {
                    InventoryService.ImportSaveData(bag);
                    return false;
                }
                set(incoming);
                ClampHp(owner.CharacterId);
                if (GameSaveService.SaveCurrentSession()) return true;
                set(previous);
                InventoryService.ImportSaveData(bag);
                if (hasResources) PartyResourceService.RestoreEquipmentHp(resources);
                return false;
            }
            finally { committing = false; }
        }

        private static void ClampHp(string id)
        {
            string job = Job(id);
            int level = id == PartyResourceService.PlayerCharacterId ? GameSessionData.Level : 1;
            var growth = CharacterGrowthCalculator.Calculate(job, level);
            int baseMaxHp = id == PartyResourceService.PlayerCharacterId
                ? CharacterGrowthCalculator.CalculateMaxHp(job, growth)
                : CompanionCatalog.Find(id).CreateParticipant(CompanionRosterService.GetSlot(id)).MaxHp;
            int maxHp = MaxHp(id, baseMaxHp);
            if (job == "sharpshooter")
                maxHp = BeastCompanionService.GetEffectiveMaxHp(maxHp, BeastCompanionService.GetEquippedId(id));
            PartyResourceService.ClampEquipmentMaxHp(id, maxHp);
        }
    }
}
