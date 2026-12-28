using System;
using System.Collections.Generic;
using ProjectLimitless.Core;

namespace ProjectLimitless.Battle
{
    public enum Chapter4ElectricStatus { None, CurrentDisruption, ManaShortCircuit }

    public sealed partial class BattleStatusEffectRuntime
    {
        // 전기 상태는 대상마다 하나만 유지하고 강한 상태가 남았을 때 약한 상태가 덮지 못하게 합니다.
        private readonly Dictionary<Combatant, (Chapter4ElectricStatus Status, int Remaining)> electricStatuses = new();
        private readonly HashSet<Combatant> conductiveMarks = new();
        private readonly Dictionary<Combatant, Combatant> frontlineBarriers = new();
        private readonly HashSet<Combatant> armorLocks = new();
        private readonly Dictionary<Combatant, int> exposedCores = new();

        public Chapter4ElectricStatus GetElectricStatus(Combatant target) =>
            target != null && target.IsAlive && electricStatuses.TryGetValue(target, out var state)
                ? state.Status : Chapter4ElectricStatus.None;

        public int GetElectricRemaining(Combatant target) => GetElectricStatus(target) != Chapter4ElectricStatus.None
            ? electricStatuses[target].Remaining : 0;

        public bool ApplyElectricStatus(Combatant target, Chapter4ElectricStatus status)
        {
            if (target == null || !target.IsAlive || status == Chapter4ElectricStatus.None ||
                (int)GetElectricStatus(target) > (int)status || ResistWithEquipment(target)) return false;
            shockedTargets.Remove(target);
            electricStatuses[target] = (status, 2);
            return true;
        }

        internal bool ClearElectricStatus(Combatant target, bool includeShortCircuit)
        {
            var status = GetElectricStatus(target);
            if (status == Chapter4ElectricStatus.None ||
                status == Chapter4ElectricStatus.ManaShortCircuit && !includeShortCircuit) return false;
            return electricStatuses.Remove(target);
        }

        internal int ElectricDamageRetainedPercent(Combatant target) => GetElectricStatus(target) switch
        {
            Chapter4ElectricStatus.CurrentDisruption => 70,
            Chapter4ElectricStatus.ManaShortCircuit => 50,
            _ => HasShock(target) ? 85 : 100
        };

        // 상태 피해는 자기 정상 행동 종료 때만 발생하며 직접 공격 방어 및 피해 이전을 거치지 않습니다.
        internal int TickElectricStatus(Combatant target)
        {
            var status = GetElectricStatus(target);
            if (status == Chapter4ElectricStatus.None) return 0;
            int percent = status == Chapter4ElectricStatus.ManaShortCircuit ? 20 : 5;
            int damage = (int)Math.Max(1L, ((long)target.MaxHp * percent + 99) / 100);
            if (target.Side == BattleSide.Allies && BeastCompanionService.IsSharpshooter(target.Id) &&
                BeastCompanionService.GetEquippedId(target.Id) == "cyber_rabbit") damage = (damage + 1) / 2;
            int applied = target.TakeDamage(damage, applyDefending: false);
            int remaining = electricStatuses[target].Remaining - 1;
            if (remaining == 0 || !target.IsAlive) electricStatuses.Remove(target);
            else electricStatuses[target] = (status, remaining);
            return applied;
        }

        public void ApplyConductiveMark(Combatant target)
        {
            if (target != null && target.IsAlive) conductiveMarks.Add(target);
        }

        internal bool ConsumeConductiveMark(Combatant target) => conductiveMarks.Remove(target);
        internal void ExpireConductiveMark(Combatant actor) => conductiveMarks.Remove(actor);
        internal bool CanApplyFrontlineBarrier(Combatant target) => target != null && target.IsAlive && !frontlineBarriers.ContainsKey(target);
        internal void ApplyFrontlineBarrier(Combatant owner, Combatant target) => frontlineBarriers[target] = owner;
        internal void ExpireFrontlineBarriers(Combatant owner)
        {
            foreach (var target in new List<Combatant>(frontlineBarriers.Keys))
                if (frontlineBarriers[target] == owner) frontlineBarriers.Remove(target);
        }
        internal bool ConsumeFrontlineBarrier(Combatant target) => frontlineBarriers.Remove(target);

        internal void ClearChapter4DefeatState(Combatant target)
        {
            electricStatuses.Remove(target);
            conductiveMarks.Remove(target);
            frontlineBarriers.Remove(target);
            ExpireFrontlineBarriers(target);
            armorLocks.Remove(target);
            exposedCores.Remove(target);
        }

        internal void LockArmor(Combatant target) => armorLocks.Add(target);
        internal void ExpireArmorLock(Combatant target) => armorLocks.Remove(target);
        internal bool ConsumeArmorLock(Combatant target) => armorLocks.Remove(target);
        internal void ExposeCore(Combatant target) => exposedCores[target] = 2;
        internal void ClearCoreExposure(Combatant target) => exposedCores.Remove(target);
        internal int CoreExposureRemaining(Combatant target) => exposedCores.TryGetValue(target, out int remaining) ? remaining : 0;
        internal bool ConsumeCoreExposure(Combatant target)
        {
            int remaining = CoreExposureRemaining(target);
            if (remaining == 0) return false;
            if (remaining == 1) exposedCores.Remove(target);
            else exposedCores[target] = remaining - 1;
            return true;
        }

        internal void AddChapter4StatusMarkers(Combatant target, List<BattleStatusMarker> markers)
        {
            var status = GetElectricStatus(target);
            if (status != Chapter4ElectricStatus.None)
                markers.Add(new BattleStatusMarker(status == Chapter4ElectricStatus.CurrentDisruption
                    ? "electric.current_disruption" : "electric.mana_short_circuit",
                    status == Chapter4ElectricStatus.CurrentDisruption ? "전류 교란" : "마력 단락",
                    GetElectricRemaining(target)));
            if (conductiveMarks.Contains(target)) markers.Add(new BattleStatusMarker("electric.conductive_mark", "전도성 표식", 1));
            if (frontlineBarriers.ContainsKey(target)) markers.Add(new BattleStatusMarker("chapter4.frontline_barrier", "전열 방벽", 1));
            if (armorLocks.Contains(target)) markers.Add(new BattleStatusMarker("chapter4.armor_lock", "장갑 잠금", 1));
            if (CoreExposureRemaining(target) > 0) markers.Add(new BattleStatusMarker("chapter4.core_exposed", "핵 노출", CoreExposureRemaining(target)));
        }
    }
}
