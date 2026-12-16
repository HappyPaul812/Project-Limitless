using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ProjectLimitless.Battle
{
    public sealed partial class BattleStatusEffectRuntime
    {
        private readonly Dictionary<Combatant, (Combatant Owner, int Remaining)> shieldBashes = new();
        private readonly HashSet<Combatant> emergencyCovers = new();
        private readonly HashSet<Combatant> fractures = new();
        private readonly HashSet<(Combatant Source, Combatant Target)> huntingMarks = new();
        private readonly Dictionary<Combatant, int> lifeSeeds = new();

        internal bool HasChapter3Cleansable(Combatant target) =>
            GetOverheatStacks(target) > 0 || GetChillRemaining(target) > 0 || GetFrostbiteRemaining(target) > 0;

        // 현재 사용 행동의 완료는 만료 횟수에서 제외합니다.
        internal void ApplyShieldBash(Combatant actor, Combatant target) => shieldBashes[target] = (actor, 3);
        internal bool CanEmergencyCover(Combatant target) =>
            !guardianCovers.TryGetValue(target.Side, out var cover) || !cover.Guardian.IsAlive ||
            cover.Guardian == target || cover.RemainingTransferBudget <= 0;
        internal void ApplyEmergencyCover(Combatant target) => emergencyCovers.Add(target);
        internal void ApplyFracture(Combatant target) => fractures.Add(target);
        internal void ApplyHuntingMark(Combatant actor, Combatant target) => huntingMarks.Add((actor, target));
        internal bool CanApplyLifeSeed(Combatant target) => target.IsAlive &&
            (target.CurrentHp < target.MaxHp || lifeSeeds.ContainsKey(target));
        internal void ApplyLifeSeed(Combatant target) => lifeSeeds[target] = 2;

        private void CompleteChapter3Action(Combatant actor)
        {
            foreach (var target in shieldBashes.Where(x => x.Value.Owner == actor).Select(x => x.Key).ToArray())
            {
                int remaining = shieldBashes[target].Remaining;
                if (remaining <= 1) shieldBashes.Remove(target);
                else shieldBashes[target] = (actor, remaining - 1);
            }
        }

        private void TickLifeSeed(Combatant actor)
        {
            if (!lifeSeeds.TryGetValue(actor, out int remaining)) return;
            if (!actor.IsAlive || remaining == 1) lifeSeeds.Remove(actor);
            else lifeSeeds[actor] = remaining - 1;
            if (actor.IsAlive) actor.RecoverHp(Mathf.CeilToInt(actor.MaxHp * .15f));
        }

        // 단일 직접 피해에서만 균열과 표식을 판정하며, 함께 소비될 때는 큰 증가율만 적용합니다.
        internal int ApplyChapter3DirectModifiers(Combatant actor, Combatant target, int damage, bool area, bool assault = false, bool suppressWebBonus = false)
        {
            if (damage <= 0 || !target.IsAlive) return damage;
            bool marked = !area && assault && huntingMarks.Remove((actor, target));
            bool fractured = !area && fractures.Remove(target);
            bool web = actor != null && actor.Side != target.Side && conductiveWebs.Remove(target);
            int scaled = marked ? Scale(damage, 130) : fractured ? Scale(damage, 115) : web && !suppressWebBonus ? Scale(damage, 110) : damage;
            if (actor?.Side == BattleSide.Allies && exposedCores.TryGetValue(target, out int remaining))
            {
                if (remaining == 1) exposedCores.Remove(target);
                else exposedCores[target] = remaining - 1;
                scaled = Scale(scaled, 125);
            }
            return scaled;
        }

        internal void ClearChapter3DefeatState(Combatant target)
        {
            RemoveAllHarmfulStatuses(target);
            RemoveOverheat(target);
            RemoveChill(target);
            RemoveFrostbite(target);
            RemoveFrozenNecrosis(target);
            gaiaWalls.Remove(target);
            ironWalls.Remove(target);
            if (guardianCovers.TryGetValue(target.Side, out var cover) && cover.Guardian == target)
                guardianCovers.Remove(target.Side);
            shieldBashes.Remove(target);
            emergencyCovers.Remove(target);
            fractures.Remove(target);
            lifeSeeds.Remove(target);
            huntingMarks.RemoveWhere(mark => mark.Target == target || mark.Source == target);
        }

        internal void AddChapter3StatusMarkers(Combatant target, List<BattleStatusMarker> markers)
        {
            if (GetAdvancedElectricTurns(target) > 0)
                markers.Add(new BattleStatusMarker("shock", HasManaShortCircuit(target) ? "마력 단락" : "전류 교란", GetAdvancedElectricTurns(target)));
            if (conductiveWebs.Contains(target)) markers.Add(new BattleStatusMarker("chapter4.web", "전도성 거미줄"));
            if (exposedCores.TryGetValue(target, out int hits)) markers.Add(new BattleStatusMarker("chapter4.exposed", "마력핵 노출", hits));
            if (shieldBashes.ContainsKey(target)) markers.Add(new BattleStatusMarker("chapter3.shield_bash", "방패 강타 약화"));
            if (emergencyCovers.Contains(target)) markers.Add(new BattleStatusMarker("chapter3.emergency_cover", "긴급 엄호"));
            if (fractures.Contains(target)) markers.Add(new BattleStatusMarker("chapter3.fracture", "균열"));
            if (huntingMarks.Any(mark => mark.Target == target)) markers.Add(new BattleStatusMarker("chapter3.hunting_mark", "사냥 표식"));
            if (lifeSeeds.TryGetValue(target, out int ticks)) markers.Add(new BattleStatusMarker("chapter3.life_seed", "생명의 씨앗", ticks));
        }

        private static int Scale(int damage, int percent) => (int)(((long)damage * percent + 99) / 100);
    }

    public sealed partial class BattleSkillExecutor
    {
        // 실제 피해는 길·방어·피해 이전의 공용 경로로 계산하고, 결과가 있는 경우에만 행동 비용을 부과합니다.
        internal bool ExecuteChapter3(Combatant actor, Combatant target, BattleSkillDefinition skill, out string message)
        {
            if (!CanUse(actor, skill, out message)) return false;
            var type = skill.EffectType;
            int amount = 0;
            switch (type)
            {
                case BattleSkillEffectType.Revive:
                    if (!target.Revive(skill.MaxHpHealRatio)) return false;
                    statusEffects.ClearChapter3DefeatState(target);
                    amount = target.CurrentHp;
                    break;
                case BattleSkillEffectType.LifeSeed:
                    if (!statusEffects.CanApplyLifeSeed(target)) return false;
                    amount = target.RecoverHp(Mathf.CeilToInt(target.MaxHp * skill.MaxHpHealRatio));
                    statusEffects.ApplyLifeSeed(target);
                    break;
                case BattleSkillEffectType.Warmth:
                    if (!statusEffects.RemoveChill(target)) return false;
                    break;
                case BattleSkillEffectType.EmergencyCover:
                    if (!statusEffects.CanEmergencyCover(target)) return false;
                    statusEffects.ApplyEmergencyCover(target);
                    break;
                default:
                    int ratio = skill.AttackDamagePercent;
                    if (type == BattleSkillEffectType.Onslaught && !fighterResources.TrySpendMomentum(actor)) return false;
                    if (type == BattleSkillEffectType.FinisherShot && target.CurrentHp <= target.MaxHp / 2) ratio = 205;
                    if (type == BattleSkillEffectType.ElementalResonance &&
                        (statusEffects.GetHarmfulStatuses(target).Contains(HarmfulStatusType.Burn) || statusEffects.HasShock(target))) ratio = 180;
                    amount = ApplyDamage(actor, target, CalculateOutgoingAttackDamage(actor, ratio));
                    if (target.IsAlive)
                    {
                        if (type == BattleSkillEffectType.Onslaught) amount += ApplyDamage(actor, target, CalculateOutgoingAttackDamage(actor, ratio));
                        if (type == BattleSkillEffectType.ShieldBash) statusEffects.ApplyShieldBash(actor, target);
                        if (type == BattleSkillEffectType.FractureSlash) statusEffects.ApplyFracture(target);
                        if (type == BattleSkillEffectType.CoordinationShot) statusEffects.ApplyHuntingMark(actor, target);
                    }
                    break;
            }
            actor.SpendMp(skill.MpCost);
            RegisterCooldownAfterSuccessfulUse(actor, skill);
            message = $"{actor.DisplayName}의 {skill.DisplayName} · {target.DisplayName}" + (amount > 0 ? $" ({amount})" : "");
            return true;
        }
    }
}
