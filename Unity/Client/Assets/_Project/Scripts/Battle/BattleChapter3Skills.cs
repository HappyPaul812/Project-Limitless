using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ProjectLimitless.Battle
{
    public sealed partial class BattleStatusEffectRuntime
    {
        private readonly Dictionary<Combatant, (Combatant Owner, int Remaining, int Reduction)> shieldBashes = new();
        private readonly Dictionary<Combatant, int> emergencyCovers = new();
        private readonly HashSet<Combatant> fractures = new();
        private readonly HashSet<(Combatant Source, Combatant Target)> huntingMarks = new();
        private readonly Dictionary<Combatant, int> lifeSeeds = new();
        internal System.Action LifeSeedTickCue;

        internal bool HasChapter3Cleansable(Combatant target) =>
            GetOverheatStacks(target) > 0 || GetChillRemaining(target) > 0 || GetFrostbiteRemaining(target) > 0;

        // 현재 사용 행동의 완료는 만료 횟수에서 제외합니다.
        internal void ApplyShieldBash(Combatant actor, Combatant target, int reduction) => shieldBashes[target] = (actor, 3, reduction);
        internal bool CanEmergencyCover(Combatant target) =>
            !guardianCovers.TryGetValue(target.Side, out var cover) || !cover.Guardian.IsAlive ||
            cover.Guardian == target || cover.RemainingTransferBudget <= 0;
        internal void ApplyEmergencyCover(Combatant target, int reduction) => emergencyCovers[target] = reduction;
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
                else shieldBashes[target] = (actor, remaining - 1, shieldBashes[target].Reduction);
            }
        }

        private void TickLifeSeed(Combatant actor)
        {
            if (!lifeSeeds.TryGetValue(actor, out int remaining)) return;
            if (!actor.IsAlive || remaining == 1) lifeSeeds.Remove(actor);
            else lifeSeeds[actor] = remaining - 1;
            if (actor.IsAlive && actor.RecoverHp(Mathf.CeilToInt(actor.MaxHp * .15f)) > 0)
                LifeSeedTickCue?.Invoke();
        }

        // 단일 직접 피해에서만 균열과 표식을 판정하며, 함께 소비될 때는 큰 증가율만 적용합니다.
        internal int ApplyChapter3DirectModifiers(Combatant actor, Combatant target, int damage, bool area, bool assault = false)
        {
            if (damage <= 0 || !target.IsAlive) return damage;
            bool conductive = actor != null && actor.Side != target.Side && ConsumeConductiveMark(target);
            bool exposed = actor != null && actor.Side != target.Side && ConsumeCoreExposure(target);
            if (area) return exposed ? Scale(damage, 125) : conductive ? Scale(damage, 110) : damage;
            bool marked = assault && huntingMarks.Remove((actor, target));
            bool fractured = fractures.Remove(target);
            return marked ? Scale(damage, 130) : exposed ? Scale(damage, 125) : fractured ? Scale(damage, 115) : conductive ? Scale(damage, 110) : damage;
        }

        internal void ClearChapter3DefeatState(Combatant target)
        {
            ClearChapter4DefeatState(target);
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
            if (shieldBashes.ContainsKey(target)) markers.Add(new BattleStatusMarker("chapter3.shield_bash", "방패 강타 약화"));
            if (emergencyCovers.ContainsKey(target)) markers.Add(new BattleStatusMarker("chapter3.emergency_cover", "긴급 엄호"));
            if (fractures.Contains(target)) markers.Add(new BattleStatusMarker("chapter3.fracture", "균열"));
            if (huntingMarks.Any(mark => mark.Target == target)) markers.Add(new BattleStatusMarker("chapter3.hunting_mark", "사냥 표식"));
            if (lifeSeeds.TryGetValue(target, out int ticks)) markers.Add(new BattleStatusMarker("chapter3.life_seed", "생명의 씨앗", ticks));
        }

        private static int Scale(int damage, int percent) => (int)(((long)damage * percent + 99) / 100);
    }

    public sealed partial class BattleSkillExecutor
    {
        // 승인 음향은 실제 효과가 발생한 지점에서 전달하며 취소·무효 요청에는 재생하지 않습니다.
        internal System.Action<string> FollowupCue;

        // 5개의 Chapter4 신규 스킬은 기존 피해/회복/상태 및 쿨타임 경계를 공통으로 사용합니다.
        internal bool ExecuteChapter4(Combatant actor, Combatant target, Combatant rearTarget,
            IReadOnlyList<Combatant> frontAllies, BattleSkillDefinition skill, out string message, bool playLaunchCue = true)
        {
            if (!CanUse(actor, skill, out message)) return false;
            int amount = 0;
            switch (skill.EffectType)
            {
                case BattleSkillEffectType.FrontlineBarrier:
                    if (frontAllies == null) return false;
                    var eligible = frontAllies.Where(t => t.Side == actor.Side && t.Slot.Row == FormationRow.Front &&
                        statusEffects.CanApplyFrontlineBarrier(t)).ToArray();
                    if (eligible.Length == 0) return false;
                    foreach (var ally in eligible) statusEffects.ApplyFrontlineBarrier(actor, ally);
                    FollowupCue?.Invoke("guardian_frontline_barrier");
                    break;
                case BattleSkillEffectType.EmergencyHeal:
                    if (target == null || !target.IsAlive || target.Side != actor.Side || (long)target.CurrentHp * 100 > (long)target.MaxHp * 30) return false;
                    int requested = Mathf.CeilToInt(target.MaxHp * .6f);
                    amount = target.RecoverHp(pathTraits?.ModifyDirectHealing(actor, target, requested) ?? requested);
                    if (amount <= 0) return false;
                    FollowupCue?.Invoke("healer_emergency_heal");
                    break;
                case BattleSkillEffectType.PiercingShot:
                    if (target == null || !target.IsAlive || target.Side == actor.Side || target.Slot.Row != FormationRow.Front) return false;
                    if (playLaunchCue) FollowupCue?.Invoke("piercing_shot_launch");
                    amount = ApplyDamage(actor, target, CalculateOutgoingAttackDamage(actor, 160));
                    if (amount > 0) FollowupCue?.Invoke("piercing_shot_front");
                    amount += ApplyPiercingRearHit(actor, rearTarget);
                    break;
                case BattleSkillEffectType.PoisonBlade:
                    if (target == null || !target.IsAlive || target.Side == actor.Side || !fighterResources.TrySpendMomentum(actor)) return false;
                    amount = ApplyDamage(actor, target, CalculateOutgoingAttackDamage(actor, 100));
                    if (amount > 0)
                    {
                        FollowupCue?.Invoke("fighter_poison_blade");
                        if (target.IsAlive) statusEffects.ApplyOrRefreshPoison(target, 3, source: actor);
                    }
                    break;
                case BattleSkillEffectType.Discharge:
                    if (target == null || !target.IsAlive || target.Side != actor.Side) return false;
                    bool removed = statusEffects.RemoveHarmfulStatus(target, HarmfulStatusType.Shock);
                    if (statusEffects.ClearElectricStatus(target, false)) removed = true;
                    if (!removed) return false;
                    FollowupCue?.Invoke("discharging");
                    break;
                default: return false;
            }
            actor.SpendMp(skill.MpCost);
            RegisterCooldownAfterSuccessfulUse(actor, skill);
            message = $"{actor.DisplayName}의 {skill.DisplayName}" + (amount > 0 ? $" ({amount})" : "");
            return true;
        }

        // 후열도 같은 직접 피해 경로를 지나지만 관통 화살이 실제로 도달할 때만 처리합니다.
        internal int ApplyPiercingRearHit(Combatant actor, Combatant rear)
        {
            if (rear == null || !rear.IsAlive || rear.Side == actor.Side || rear.Slot.Row != FormationRow.Rear) return 0;
            int damage = ApplyDamage(actor, rear, CalculateOutgoingAttackDamage(actor, 90));
            if (damage > 0) FollowupCue?.Invoke("piercing_shot_rear");
            return damage;
        }

        // 실제 피해는 길·방어·피해 이전의 공용 경로로 계산하고, 결과가 있는 경우에만 행동 비용을 부과합니다.
        // 맹공의 두 번째 명중은 같은 행동에 속합니다. 첫 타가 쓰러뜨린 대상에게는 적용하지 않습니다.
        internal int ApplyOnslaughtSecondHit(Combatant actor, Combatant target, BattleSkillDefinition skill)
        {
            if (!target.IsAlive) return 0;
            int damage = ApplyDamage(actor, target, CalculateOutgoingAttackDamage(actor, skill.AttackDamagePercent));
            if (damage > 0) FollowupCue?.Invoke("fighter_assault_hit2");
            return damage;
        }

        internal bool ExecuteChapter3(Combatant actor, Combatant target, BattleSkillDefinition skill, out string message, bool playLaunchCue = true, bool deferOnslaughtSecondHit = false)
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
                    FollowupCue?.Invoke("healer_revive");
                    break;
                case BattleSkillEffectType.LifeSeed:
                    if (!statusEffects.CanApplyLifeSeed(target)) return false;
                    amount = target.RecoverHp(Mathf.CeilToInt(target.MaxHp * skill.MaxHpHealRatio));
                    statusEffects.ApplyLifeSeed(target);
                    FollowupCue?.Invoke("healer_life_seed_plant");
                    break;
                case BattleSkillEffectType.Warmth:
                    if (!statusEffects.RemoveChill(target)) return false;
                    FollowupCue?.Invoke("warming_flame");
                    break;
                case BattleSkillEffectType.EmergencyCover:
                    if (!statusEffects.CanEmergencyCover(target)) return false;
                    statusEffects.ApplyEmergencyCover(target, skill.Strength == 0 ? 40 : skill.Strength);
                    FollowupCue?.Invoke("guardian_emergency_cover");
                    break;
                default:
                    int ratio = skill.AttackDamagePercent;
                    if (type == BattleSkillEffectType.Onslaught && !fighterResources.TrySpendMomentum(actor)) return false;
                    bool finisherBonus = type == BattleSkillEffectType.FinisherShot && target.CurrentHp <= target.MaxHp / 2;
                    bool resonanceBonus = type == BattleSkillEffectType.ElementalResonance &&
                        (statusEffects.GetHarmfulStatuses(target).Contains(HarmfulStatusType.Burn) || statusEffects.HasShock(target));
                    if (finisherBonus) ratio = skill.Strength == 0 ? 205 : skill.Strength;
                    if (resonanceBonus) ratio = skill.Strength == 0 ? 180 : skill.Strength;
                    if (playLaunchCue && type == BattleSkillEffectType.FinisherShot) FollowupCue?.Invoke("finishing_shot_launch");
                    if (playLaunchCue && type == BattleSkillEffectType.CoordinationShot) FollowupCue?.Invoke("coordinated_shot_launch");
                    amount = ApplyDamage(actor, target, CalculateOutgoingAttackDamage(actor, ratio));
                    if (amount > 0)
                    {
                        switch (type)
                        {
                            case BattleSkillEffectType.FinisherShot:
                                FollowupCue?.Invoke(finisherBonus ? "finishing_shot_impact_bonus" : "finishing_shot_impact");
                                break;
                            case BattleSkillEffectType.ElementalResonance:
                                FollowupCue?.Invoke(resonanceBonus ? "elemental_resonance_bonus" : "elemental_resonance");
                                break;
                            case BattleSkillEffectType.ShieldBash: FollowupCue?.Invoke("guardian_shield_bash"); break;
                            case BattleSkillEffectType.FractureSlash: FollowupCue?.Invoke("fighter_crushing_slash"); break;
                            case BattleSkillEffectType.Onslaught: FollowupCue?.Invoke("fighter_assault_hit1"); break;
                        }
                    }
                    if (target.IsAlive)
                    {
                        if (type == BattleSkillEffectType.Onslaught && !deferOnslaughtSecondHit)
                            amount += ApplyOnslaughtSecondHit(actor, target, skill);
                        if (type == BattleSkillEffectType.ShieldBash) statusEffects.ApplyShieldBash(actor, target, skill.Strength == 0 ? 20 : skill.Strength);
                        if (type == BattleSkillEffectType.FractureSlash) statusEffects.ApplyFracture(target);
                        if (type == BattleSkillEffectType.CoordinationShot)
                        {
                            statusEffects.ApplyHuntingMark(actor, target);
                            FollowupCue?.Invoke("coordinated_shot_mark");
                        }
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
