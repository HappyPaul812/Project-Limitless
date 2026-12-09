using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectLimitless.Core
{
    [Serializable]
    public sealed class SharedBankSaveData
    {
        public int ExpansionLevel;
        public InventoryEntry[] Stacks = Array.Empty<InventoryEntry>();
    }

    /// <summary>선택 슬롯의 공용 은행입니다. 은행 스택만 새 형식으로 저장하며 기존 가방 배열의 형식은 유지합니다.</summary>
    public static class SharedBankService
    {
        private static readonly int[] ExpansionPrices = { 50, 75, 100, 125 };
        private static SharedBankSaveData data = new();
        private static bool saving;
        public static int Capacity => 100 + data.ExpansionLevel * 25;
        public static int UsedSlots => data.Stacks.Length;
        public static int? NextExpansionPrice =>
            data.ExpansionLevel < ExpansionPrices.Length ? ExpansionPrices[data.ExpansionLevel] : null;

        public static bool IsEligible(ItemDefinition item) => item != null &&
            (item.Category == ItemCategory.Consumable || item.Category == ItemCategory.Material ||
             (item.Category == ItemCategory.Equipment && (!item.ItemId.EndsWith("_t0", StringComparison.Ordinal) || EquipmentService.IsBasicTradeItem(item.ItemId))));

        private static int Limit(ItemDefinition item) => item.Category == ItemCategory.Equipment ? 1 : 20;

        public static SharedBankSaveData ExportSaveData() => Copy(data);
        internal static void ImportSaveData(SharedBankSaveData saved) => data = Copy(saved);
        internal static void Reset() => data = new SharedBankSaveData();

        internal static bool IsValid(SharedBankSaveData saved)
        {
            if (saved == null) return true;
            return saved.ExpansionLevel >= 0 && saved.ExpansionLevel <= ExpansionPrices.Length
                && saved.Stacks != null && saved.Stacks.Length <= 100 + saved.ExpansionLevel * 25
                && saved.Stacks.All(entry => entry != null && ItemCatalog.TryGet(entry.ItemId, out var item)
                    && IsEligible(item) && entry.Count > 0 && entry.Count <= Limit(item));
        }

        public static bool TryExpand()
        {
            if (NextExpansionPrice is not int price || !EconomyService.CanAfford(price)) return false;
            return Commit(() => { EconomyService.TrySpendCurrency(price); data.ExpansionLevel++; return true; });
        }

        public static bool TryDeposit(string itemId, int quantity)
        {
            if (quantity <= 0 || !ItemCatalog.TryGet(itemId, out var item) || !IsEligible(item) ||
                !InventoryService.HasItem(itemId, quantity)) return false;
            var stacks = Copy(data).Stacks.ToList();
            int remaining = quantity;
            foreach (var stack in stacks.Where(stack => stack.ItemId == itemId))
            {
                int add = Math.Min(remaining, Limit(item) - stack.Count);
                stack.Count += add;
                remaining -= add;
                if (remaining == 0) break;
            }
            while (remaining > 0 && stacks.Count < Capacity)
            {
                int add = Math.Min(remaining, Limit(item));
                stacks.Add(new InventoryEntry(itemId, add));
                remaining -= add;
            }
            if (remaining > 0) return false;
            return Commit(() =>
            {
                if (!InventoryService.TryRemoveItem(itemId, quantity)) return false;
                data.Stacks = stacks.ToArray();
                return true;
            });
        }

        public static bool TryWithdraw(int index, int quantity)
        {
            if (index < 0 || index >= UsedSlots || quantity <= 0) return false;
            var stack = data.Stacks[index];
            if (quantity > stack.Count || !InventoryService.CanAddItem(stack.ItemId, quantity)) return false;
            return Commit(() =>
            {
                if (!InventoryService.TryAddItem(stack.ItemId, quantity)) return false;
                if (stack.Count == quantity) data.Stacks = data.Stacks.Where((_, i) => i != index).ToArray();
                else stack.Count -= quantity;
                return true;
            });
        }

        public static bool TrySplit(int index, int quantity)
        {
            if (index < 0 || index >= UsedSlots || UsedSlots >= Capacity || quantity <= 0 ||
                quantity >= data.Stacks[index].Count) return false;
            return Commit(() =>
            {
                var stack = data.Stacks[index];
                stack.Count -= quantity;
                data.Stacks = data.Stacks.Append(new InventoryEntry(stack.ItemId, quantity)).ToArray();
                return true;
            });
        }

        public static bool TryMerge(int index)
        {
            if (index < 0 || index >= UsedSlots) return false;
            var source = data.Stacks[index];
            if (!ItemCatalog.TryGet(source.ItemId, out var item)) return false;
            var target = data.Stacks.FirstOrDefault(stack => stack != source && stack.ItemId == source.ItemId
                && stack.Count < Limit(item));
            if (target == null) return false;
            return Commit(() =>
            {
                int amount = Math.Min(source.Count, Limit(item) - target.Count);
                target.Count += amount;
                source.Count -= amount;
                if (source.Count == 0) data.Stacks = data.Stacks.Where(stack => stack != source).ToArray();
                return true;
            });
        }

        public static bool TrySort() => Commit(() =>
        {
            data.Stacks = data.Stacks.OrderBy(stack => stack.ItemId, StringComparer.Ordinal)
                .ThenByDescending(stack => stack.Count).ToArray();
            return true;
        });

        private static SharedBankSaveData Copy(SharedBankSaveData source) => new()
        {
            ExpansionLevel = source?.ExpansionLevel ?? 0,
            Stacks = source?.Stacks?.Select(entry => new InventoryEntry(entry.ItemId, entry.Count)).ToArray()
                ?? Array.Empty<InventoryEntry>()
        };

        // 가방·은행·지갑을 같은 원자적 슬롯 저장으로 확정하고 실패하면 세 자원을 함께 복원합니다.
        private static bool Commit(Func<bool> change)
        {
            if (saving || GameSaveService.CurrentSlotIndex <= 0) return false;
            var before = Copy(data);
            var bag = InventoryService.ExportSaveData();
            int currency = EconomyService.GetCurrency();
            saving = true;
            try
            {
                if (change() && GameSaveService.SaveCurrentSession()) return true;
                data = before;
                EconomyService.Import(currency);
                InventoryService.ImportSaveData(bag);
                return false;
            }
            finally { saving = false; }
        }
    }
}
