using System;
using System.Collections.Generic;
using System.Linq;

using ProjectLimitless.Core;
using UnityEngine.SceneManagement;

namespace ProjectLimitless.Battle
{
    internal enum SkillPurchaseResult { Success, Owned, Unavailable, InsufficientFunds, SaveFailed }

    [Serializable]
    public sealed class SkillLoadoutSaveData
    {
        public int SchemaVersion = 1;
        public CharacterSkillLoadoutSaveData[] Characters;
    }
    [Serializable]
    public sealed class CharacterSkillLoadoutSaveData
    {
        public string CharacterId;
        public string JobId;
        public string[] OwnedSkillIds;
        public string[] PurchasedSkillIds;
        public string[] EquippedSlots;
    }

    /// <summary>캐릭터·직업별 보관함과 6칸을 관리하고 안정적인 ID만 Save에 전달합니다.</summary>
    public static class SkillLoadoutService
    {
        public const int SlotCount = 6;
        private sealed class State
        {
            public string CharacterId;
            public string JobId;
            public readonly List<BattleSkillDefinition> Library = new List<BattleSkillDefinition>();
            public readonly List<string> Purchases = new();
            public readonly string[] Slots = new string[SlotCount];
        }
        private static readonly Dictionary<string, State> states = new Dictionary<string, State>(StringComparer.Ordinal);
        private static State Resolve(string characterId, JobDefinition job)
        {
            if (job == null || string.IsNullOrEmpty(characterId)) return null;
            string key = characterId + ":" + job.JobId;
            if (states.TryGetValue(key, out State state)) return state;
            state = new State { CharacterId = characterId, JobId = job.JobId };
            state.Library.AddRange(BattleSkillCatalog.GetSkills(job));
            for (int i = 0; i < Math.Min(SlotCount, state.Library.Count); i++) state.Slots[i] = state.Library[i].Id;
            states.Add(key, state);
            return state;
        }
        public static IReadOnlyList<BattleSkillDefinition> GetLibrary(string characterId, JobDefinition job) =>
            Resolve(characterId, job)?.Library.ToArray() ?? Array.Empty<BattleSkillDefinition>();
        public static IReadOnlyList<string> GetSlots(string characterId, JobDefinition job) =>
            Resolve(characterId, job)?.Slots.ToArray() ?? new string[SlotCount];
        // 전투 시작 시 복사본을 고정합니다. 메뉴 재개나 대상 취소로 장착 상태를 다시 읽지 않습니다.
        public static IReadOnlyList<BattleSkillDefinition> Snapshot(string characterId, JobDefinition job)
        {
            State state = Resolve(characterId, job);
            return state == null ? Array.Empty<BattleSkillDefinition>() : state.Slots.Where(id => !string.IsNullOrEmpty(id))
                .Select(id => state.Library.FirstOrDefault(skill => skill.Id == id)).Where(skill => skill != null).ToArray();
        }
        // UI 소유자만 자신의 잠금을 통과할 수 있고 전투 Scene에서는 어떤 소유자도 변경할 수 없습니다.
        public static bool CanManage(object modalOwner = null) =>
            !SceneManager.GetActiveScene().name.StartsWith("Battle", StringComparison.Ordinal)
            && (!WorldModalState.IsOpen || WorldModalState.IsOwnedBy(modalOwner))
            && (!ProjectLimitless.Player.PlayerController.IsMovementLocked || WorldModalState.IsOwnedBy(modalOwner));
        public static bool TrySetSlot(string characterId, JobDefinition job, int slot, string skillId, object modalOwner = null)
        {
            if (!CanManage(modalOwner) || slot < 0 || slot >= SlotCount) return false;
            State state = Resolve(characterId, job);
            if (state == null || (!string.IsNullOrEmpty(skillId) && !state.Library.Any(skill => skill.Id == skillId))) return false;
            string[] before = (string[])state.Slots.Clone();
            // 같은 스킬을 다른 칸에 다시 장착하면 이전 칸을 비웁니다. 액티브 중복 표시를 막습니다.
            for (int i = 0; i < SlotCount; i++) if (state.Slots[i] == skillId && !string.IsNullOrEmpty(skillId)) state.Slots[i] = null;
            state.Slots[slot] = string.IsNullOrEmpty(skillId) ? null : skillId;
            // 실제 슬롯을 선택한 게임에서는 변경 직후 저장합니다. 실패하면 화면/전투도 이전 구성입니다.
            // Export는 상태를 읽기만 하므로 이 저장이 장착 변경을 다시 호출하지 않습니다.
            if (GameSaveService.CurrentSlotIndex > 0 && !GameSaveService.SaveCurrentSession())
            {
                Array.Copy(before, state.Slots, SlotCount);
                return false;
            }
            return true;
        }
        /// <summary>비활성 동료/직업도 보존합니다. 키 문자열을 다시 분해하거나 Unity Object를 저장하지 않습니다.</summary>
        public static SkillLoadoutSaveData ExportSaveData() => new SkillLoadoutSaveData
        {
            Characters = states.Values.OrderBy(s => s.CharacterId, StringComparer.Ordinal).ThenBy(s => s.JobId, StringComparer.Ordinal)
                .Select(s => new CharacterSkillLoadoutSaveData { CharacterId = s.CharacterId, JobId = s.JobId,
                    PurchasedSkillIds = s.Purchases.ToArray(), OwnedSkillIds = s.Library.Select(skill => skill.Id).Distinct(StringComparer.Ordinal).ToArray(),
                    EquippedSlots = (string[])s.Slots.Clone() }).ToArray()
        };
        /// <summary>구버전 누락은 기본 3개, 명시적인 빈 칸은 해제 상태입니다. 손상은 해당 기록에만 제한합니다.</summary>
        public static void ImportSaveData(SkillLoadoutSaveData data)
        {
            Reset();
            if (data == null || data.SchemaVersion != 1 || data.Characters == null) return;
            var jobs = UnityEngine.Resources.LoadAll<JobDefinition>("JobDefinitions");
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var row in data.Characters)
            {
                if (row == null || string.IsNullOrEmpty(row.CharacterId) || string.IsNullOrEmpty(row.JobId)) continue;
                JobDefinition job = jobs.FirstOrDefault(j => j.JobId == row.JobId);
                var companion = CompanionCatalog.Find(row.CharacterId);
                if (job == null || (row.CharacterId != PartyResourceService.PlayerCharacterId &&
                    (companion == null || companion.JobId != row.JobId))) continue;
                if (!seen.Add(row.CharacterId + ":" + row.JobId)) continue;
                State state = Resolve(row.CharacterId, job);
                // 구매 ID는 해당 직업의 승인 상품과 일치할 때만 복원합니다. 옛 Save의 누락 필드는 무료 기본 상태입니다.
                foreach (var offer in Chapter3SkillCatalog.ForJob(job, includeChapter4: true))
                    if (row.PurchasedSkillIds?.Contains(offer.Skill.Id) == true)
                        ApplyOffer(state, offer);
                var owned = new HashSet<string>(state.Library.Where(s => s.IsImplemented).Select(s => s.Id), StringComparer.Ordinal);
                if (row.EquippedSlots == null) continue;
                Array.Clear(state.Slots, 0, SlotCount);
                var equipped = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < Math.Min(SlotCount, row.EquippedSlots.Length); i++)
                {
                    string id = row.EquippedSlots[i];
                    if (!string.IsNullOrEmpty(id) && owned.Contains(id) && equipped.Add(id)) state.Slots[i] = id;
                }
            }
        }
        internal static SkillPurchaseResult TryPurchase(string characterId, JobDefinition job, string skillId, object modalOwner)
        {
            if (!CanManage(modalOwner) || job == null || GameSaveService.CurrentSlotIndex < 1 ||
                !ProjectLimitless.World.Chapter3SkillShop.IsAvailable)
                return SkillPurchaseResult.Unavailable;
            if (characterId == PartyResourceService.PlayerCharacterId ? GameSessionData.SelectedJobId != job.JobId :
                (!CompanionRosterService.IsUnlocked(characterId) || CompanionCatalog.Find(characterId)?.JobId != job.JobId))
                return SkillPurchaseResult.Unavailable;

            var offer = Chapter3SkillCatalog.ForJob(job, Chapter3SkillCatalog.Chapter4OffersUnlocked).FirstOrDefault(x => x.Skill.Id == skillId);
            var state = Resolve(characterId, job);
            if (offer == null || state == null) return SkillPurchaseResult.Unavailable;
            if (state.Purchases.Contains(skillId)) return SkillPurchaseResult.Owned;
            if (offer.Replaces != null && !state.Library.Any(skill => skill.Id == offer.Replaces))
                return SkillPurchaseResult.Unavailable;
            if (!EconomyService.CanAfford(offer.Price)) return SkillPurchaseResult.InsufficientFunds;

            // 메모리의 지갑·보관함은 변경하지 않고, 독립된 스냅샷 전체를 먼저 확정합니다.
            var candidate = ExportSaveData();
            var row = candidate.Characters.Single(x => x.CharacterId == characterId && x.JobId == job.JobId);
            row.PurchasedSkillIds = row.PurchasedSkillIds.Append(skillId).ToArray();
            row.OwnedSkillIds = row.OwnedSkillIds.Where(s => s != offer.Replaces).Append(skillId).ToArray();
            if (offer.Replaces != null)
                for (int i = 0; i < SlotCount; i++)
                    if (row.EquippedSlots[i] == offer.Replaces) row.EquippedSlots[i] = skillId;
            int balance = EconomyService.GetCurrency() - offer.Price;
            if (!GameSaveService.CommitSkillPurchase(candidate, balance))
                return SkillPurchaseResult.SaveFailed;
            EconomyService.Import(balance);
            ApplyOffer(state, offer);
            return SkillPurchaseResult.Success;
        }

        private static void ApplyOffer(State state, Chapter3SkillOffer offer)
        {
            if (offer.Replaces == null) state.Library.Add(offer.Skill);
            else
            {
                int index = state.Library.FindIndex(x => x.Id == offer.Replaces);
                if (index < 0) return;
                state.Library[index] = offer.Skill;
                for (int i = 0; i < SlotCount; i++)
                    if (state.Slots[i] == offer.Replaces) state.Slots[i] = offer.Skill.Id;
            }
            state.Purchases.Add(offer.Skill.Id);
        }

        // 유료 파일이 손상되어도 빠진 소유권을 정상 구매로 간주하지 않습니다.
        internal static bool ValidatePaidState(SkillLoadoutSaveData data, bool includeChapter4 = false)
        {
            if (data?.SchemaVersion != 1 || data.Characters == null) return false;
            var jobs = UnityEngine.Resources.LoadAll<JobDefinition>("JobDefinitions");
            var keys = new HashSet<(string, string)>();
            foreach (var row in data.Characters)
            {
                if (row == null || string.IsNullOrEmpty(row.CharacterId) || !keys.Add((row.CharacterId, row.JobId)))
                    return false;
                var job = jobs.FirstOrDefault(x => x.JobId == row.JobId);
                if (job == null || row.CharacterId != PartyResourceService.PlayerCharacterId &&
                    CompanionCatalog.Find(row.CharacterId)?.JobId != row.JobId) return false;
                var approved = Chapter3SkillCatalog.ForJob(job, includeChapter4);
                var bought = row.PurchasedSkillIds ?? Array.Empty<string>();
                if (bought.Distinct().Count() != bought.Length || bought.Any(id => !approved.Any(x => x.Skill.Id == id)))
                    return false;
                var applicable = approved.Where(x => bought.Contains(x.Skill.Id)).ToArray();
                // 구버전 단일 강화와 III 연쇄 강화를 같은 순서로 재현합니다. 이전 단계가 없는 소유권은 거부합니다.
                var expected = BattleSkillCatalog.GetSkills(job).Select(x => x.Id).ToHashSet();
                foreach (var offer in applicable)
                {
                    if (offer.Replaces != null && !expected.Remove(offer.Replaces)) return false;
                    if (!expected.Add(offer.Skill.Id)) return false;
                }
                if (row.OwnedSkillIds?.Length != expected.Count || !expected.SetEquals(row.OwnedSkillIds) ||
                    row.EquippedSlots?.Length != SlotCount) return false;
                var equipped = row.EquippedSlots.Where(id => !string.IsNullOrEmpty(id)).ToArray();
                if (equipped.Distinct().Count() != equipped.Length || equipped.Any(id => !expected.Contains(id))) return false;
            }
            return data.Characters.Any(x => x.PurchasedSkillIds?.Length > 0);
        }

        /// <summary>새 게임/다른 슬롯 로드 전에 호출하여 이전 캐릭터의 장착이 섞이지 않게 합니다.</summary>
        public static void Reset() => states.Clear();
    }
}
