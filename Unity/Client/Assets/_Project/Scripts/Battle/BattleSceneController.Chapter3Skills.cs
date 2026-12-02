using System.Linq;

namespace ProjectLimitless.Battle
{
    public sealed partial class BattleSceneController
    {
        private bool BeginChapter3Skill(BattleSkillDefinition skill)
        {
            var type = skill.EffectType;
            if (type < BattleSkillEffectType.ShieldBash || type > BattleSkillEffectType.ElementalResonance) return false;
            var actor = currentActor;
            var friends = actor.Side == BattleSide.Allies ? allies : enemies;
            var opponents = actor.Side == BattleSide.Allies ? enemies : allies;
            var targets = type switch
            {
                BattleSkillEffectType.Revive => friends.Members.Where(t => !t.IsAlive).ToArray(),
                BattleSkillEffectType.LifeSeed => friends.LivingMembers.Where(statusEffects.CanApplyLifeSeed).ToArray(),
                BattleSkillEffectType.Warmth => friends.LivingMembers.Where(t => statusEffects.GetChillRemaining(t) > 0).ToArray(),
                BattleSkillEffectType.EmergencyCover => friends.LivingMembers.Where(t => t != actor && statusEffects.CanEmergencyCover(t)).ToArray(),
                _ => TargetResolver.ResolveHostileTargets(actor, opponents,
                    type == BattleSkillEffectType.ElementalResonance ? TargetRangeType.Magic :
                    type == BattleSkillEffectType.FinisherShot || type == BattleSkillEffectType.CoordinationShot
                        ? TargetRangeType.RangedPhysical : TargetRangeType.MeleePhysical).ToArray()
            };
            if (targets.Length == 0 || (type == BattleSkillEffectType.Onslaught && fighterResources.GetMomentum(actor) == 0))
            {
                RestoreSkillMenuAfterInvalidAction("유효 대상 또는 필요한 기세가 없습니다.");
                return true;
            }
            BeginTargetSelection(targets, target =>
            {
                if (!skillExecutor.ExecuteChapter3(actor, target, skill, out string message))
                {
                    RestoreSkillMenuAfterInvalidAction("스킬을 사용할 수 없습니다.");
                    return;
                }
                messageText.text = message;
                RefreshCombatantViews(null);
                FinishCurrentAction();
            }, skill.DisplayName + " · 대상을 선택하세요.", returnToSkillMenuOnCancel: true, includeDefeated: type == BattleSkillEffectType.Revive);
            return true;
        }
    }
}
