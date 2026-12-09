using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectLimitless.Core
{
    [Serializable] public sealed class InventoryEntry
    {
        public string ItemId = string.Empty;
        public int Count;
        public InventoryEntry() { }
        public InventoryEntry(string itemId, int count) { ItemId = itemId; Count = count; }
    }

    /// <summary>ItemDefinition 전체 대신 stable ItemId와 수량만 저장해 이름·설명 변경과 JSON을 분리합니다.</summary>
    public static class InventoryService
    {
        public static event Action Changed;
        private static readonly int[] ExpansionPrices = { 30, 40, 50, 60, 70, 80 };
        private static int expansionLevel;
        private static bool ownsExpansionTicket;
        private static bool editingBag;
        private static readonly List<InventoryEntry> PendingLoot = new();
        public static bool HasPendingLoot => PendingLoot.Count > 0;

        internal static InventoryEntry[] ExportPendingLoot() =>
            PendingLoot.Select(item => new InventoryEntry(item.ItemId, item.Count)).ToArray();

        internal static void ImportPendingLoot(InventoryEntry[] saved)
        {
            PendingLoot.Clear();
            if (saved != null) PendingLoot.AddRange(saved.Select(item => new InventoryEntry(item.ItemId, item.Count)));
        }

        internal static void KeepUnclaimedLoot(string itemId, int amount)
        {
            if (amount > 0 && ItemCatalog.TryGet(itemId, out _))
                PendingLoot.Add(new InventoryEntry(itemId, amount));
        }

        // 이미 확정한 전투 승리·EXP·화폐는 건드리지 않고, 미수령 전리품만 다시 받습니다.
        public static bool TryClaimPendingLoot()
        {
            if (editingBag || !HasPendingLoot || GameSaveService.CurrentSlotIndex <= 0) return false;
            var itemsBefore = ExportSaveData();
            var lootBefore = ExportPendingLoot();
            editingBag = true;
            try
            {
                bool received = false;
                foreach (var pending in PendingLoot)
                {
                    int amount = Math.Min(pending.Count, GetAddableAmount(pending.ItemId));
                    if (amount <= 0 || !TryAddItem(pending.ItemId, amount)) continue;
                    pending.Count -= amount;
                    received = true;
                }
                if (!received) return false;
                PendingLoot.RemoveAll(item => item.Count == 0);
                if (GameSaveService.SaveCurrentSession()) return true;
                ImportPendingLoot(lootBefore);
                ImportSaveData(itemsBefore);
                return false;
            }
            finally { editingBag = false; }
        }
        public static int Capacity => 60 + expansionLevel * 10;
        public static long UsedSlots => Counts.Sum(entry => Slots(entry.Key, entry.Value));
        public static bool HasExpansionTicket => ownsExpansionTicket;
        public static int? NextExpansionPrice => expansionLevel < ExpansionPrices.Length
            ? ExpansionPrices[expansionLevel] : null;

        private static int UnitsPerSlot(ItemDefinition item) => item.Category == ItemCategory.Equipment ? 1 : 20;
        private static bool UsesCapacity(ItemDefinition item) =>
            item.Category == ItemCategory.Consumable || item.Category == ItemCategory.Material ||
            (item.Category == ItemCategory.Equipment && (!item.ItemId.EndsWith("_t0", StringComparison.Ordinal) || EquipmentService.IsBasicTradeItem(item.ItemId)));

        private static long Slots(string itemId, int count) =>
            ItemCatalog.TryGet(itemId, out var item) && UsesCapacity(item)
                ? ((long)count + UnitsPerSlot(item) - 1) / UnitsPerSlot(item) : 0;

        // 확장권은 가방 스택과 별개인 슬롯별 권리입니다. 구매·사용은 저장 성공 후 확정합니다.
        public static bool TryBuyExpansionTicket()
        {
            if (ownsExpansionTicket || NextExpansionPrice is not int price || !EconomyService.CanAfford(price))
                return false;
            return CommitExpansion(() => { EconomyService.TrySpendCurrency(price); ownsExpansionTicket = true; });
        }

        public static bool TryUseExpansionTicket()
        {
            if (!ownsExpansionTicket || NextExpansionPrice == null) return false;
            return CommitExpansion(() => { ownsExpansionTicket = false; expansionLevel++; });
        }

        private static bool CommitExpansion(Action change)
        {
            if (editingBag || GameSaveService.CurrentSlotIndex <= 0) return false;
            int priorLevel = expansionLevel;
            bool priorTicket = ownsExpansionTicket;
            int priorBalance = EconomyService.GetCurrency();
            editingBag = true;
            try
            {
                change();
                if (GameSaveService.SaveCurrentSession())
                {
                    Changed?.Invoke();
                    return true;
                }
                ImportExpansion(priorLevel, priorTicket);
                EconomyService.Import(priorBalance);
                return false;
            }
            finally { editingBag = false; }
        }

        internal static int ExportExpansionLevel() => expansionLevel;
        internal static bool IsValidExpansion(int level, bool ticket) =>
            level >= 0 && level <= ExpansionPrices.Length && (!ticket || level < ExpansionPrices.Length);

        internal static void ImportExpansion(int level, bool ticket)
        {
            expansionLevel = level;
            ownsExpansionTicket = ticket;
        }
        private static readonly Dictionary<string, int> Counts = new Dictionary<string, int>(StringComparer.Ordinal);
        public static int GetItemCount(string itemId) => itemId != null && Counts.TryGetValue(itemId, out int count) ? count : 0;
        public static bool HasItem(string itemId, int amount) => amount >= 0 && GetItemCount(itemId) >= amount;
        public static bool CanAddItem(string itemId, int amount)
        {
            return amount > 0 && amount <= GetAddableAmount(itemId);
        }
        public static int GetAddableAmount(string itemId)
        {
            if (!ItemCatalog.TryGet(itemId, out ItemDefinition item)) return 0;
            int current = GetItemCount(itemId);
            if (!UsesCapacity(item))
                return item.Category == ItemCategory.Equipment ? int.MaxValue - current : Math.Max(0, item.MaxStack - current);

            // 기존 초과 보유는 건드리지 않고, 가방이 정상 범위로 돌아온 뒤 신규 획득을 허용합니다.
            long free = Capacity - UsedSlots;
            if (free < 0) return 0;
            long available = (free + Slots(itemId, current)) * UnitsPerSlot(item) - current;
            return (int)Math.Min(available, int.MaxValue - current);
        }
        public static bool TryAddItem(string itemId, int amount)
        {
            if (!CanAddItem(itemId, amount)) return false;
            Counts[itemId] = GetItemCount(itemId) + amount;
            Changed?.Invoke();
            return true;
        }
        public static bool TryRemoveItem(string itemId, int amount)
        {
            if (amount <= 0 || !HasItem(itemId, amount)) return false;
            int remaining = Counts[itemId] - amount;
            if (remaining == 0) Counts.Remove(itemId); else Counts[itemId] = remaining;
            Changed?.Invoke();
            return true;
        }
        public static InventoryEntry[] ExportSaveData() => Counts.OrderBy(x => x.Key).Select(x => new InventoryEntry(x.Key, x.Value)).ToArray();
        public static void ImportSaveData(InventoryEntry[] entries)
        {
            Counts.Clear();
            if (entries == null) { Changed?.Invoke(); return; }
            foreach (InventoryEntry entry in entries)
                if (entry != null && entry.Count > 0 && ItemCatalog.TryGet(entry.ItemId, out _))
                    Counts[entry.ItemId] = entry.Count;
            Changed?.Invoke();
        }
        public static void Reset()
        {
            Counts.Clear();
            ImportExpansion(0, false);
            PendingLoot.Clear();
            Changed?.Invoke();
        }

        // 보상 전체를 한 번에 가늠해 서로 다른 품목이나 같은 품목 여러 줄의 부분 지급을 막습니다.
        internal static bool CanReceive(IEnumerable<ItemReward> rewards)
        {
            long used = UsedSlots;
            long projected = used;
            foreach (var group in rewards.GroupBy(reward => reward.ItemId, StringComparer.Ordinal))
            {
                int before = GetItemCount(group.Key);
                long amount = group.Sum(reward => (long)reward.Count);
                if (amount > GetAddableAmount(group.Key)) return false;
                projected += Slots(group.Key, before + (int)amount) - Slots(group.Key, before);
            }
            return projected <= Capacity || projected == used;
        }
    }
}
