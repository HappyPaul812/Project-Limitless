using System;
using System.Collections.Generic;
using ProjectLimitless.Core;

namespace ProjectLimitless.Battle
{
    public sealed partial class BattleStatusEffectRuntime
    {
        // 감전은 기존 저장소에 유지하고, 상위 상태는 강도와 남은 자기 행동을 함께 기록합니다.
        private readonly Dictionary<Combatant, (bool ShortCircuit, int Turns)> advancedElectric =
            new(CombatantReferenceComparer.Instance);
        private readonly HashSet<Combatant> conductiveWebs = new(CombatantReferenceComparer.Instance);
        private readonly Dictionary<Combatant, int> exposedCores = new(CombatantReferenceComparer.Instance);

        public int GetAdvancedElectricTurns(Combatant target) =>
            target != null && target.IsAlive && advancedElectric.TryGetValue(target, out var state) ? state.Turns : 0;

        public bool HasManaShortCircuit(Combatant target) =>
            GetAdvancedElectricTurns(target) > 0 && advancedElectric[target].ShortCircuit;

        public bool ApplyAdvancedElectric(Combatant target, bool shortCircuit)
        {
            if (target == null || !target.IsAlive || (!shortCircuit && HasManaShortCircuit(target))
                || ResistWithEquipment(target)) return false;
            shockedTargets.Remove(target);
            advancedElectric[target] = (shortCircuit, 2);
            return true;
        }

        // 상태 피해는 행동을 마친 대상에게만 적용하며 직접 피해 보호와 공격 배율을 거치지 않습니다.
        internal int ApplyAdvancedElectricTick(Combatant target)
        {
            if (GetAdvancedElectricTurns(target) == 0) return 0;
            var (shortCircuit, turns) = advancedElectric[target];
            int damage = (int)Math.Max(1L, ((long)target.MaxHp * (shortCircuit ? 20L : 5L) + 99L) / 100L);
            if (target.Side == BattleSide.Allies && BeastCompanionService.IsSharpshooter(target.Id)
                && BeastCompanionService.GetEquippedId(target.Id) == "ch4_armored_rabbit")
                damage = (damage + 1) / 2;
            if (turns == 1) advancedElectric.Remove(target);
            else advancedElectric[target] = (shortCircuit, turns - 1);
            return target.TakeDamage(damage, applyDefending: false);
        }

        internal void MarkConductiveWeb(Combatant target) => conductiveWebs.Add(target);
        internal void ClearExposedCore(Combatant target) => exposedCores.Remove(target);
        internal void ExposeCore(Combatant target) => exposedCores[target] = 2;
    }
}
