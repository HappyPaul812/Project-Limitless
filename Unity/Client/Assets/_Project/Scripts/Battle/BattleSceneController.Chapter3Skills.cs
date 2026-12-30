using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ProjectLimitless.Battle
{
    public sealed partial class BattleSceneController
    {
        private bool BeginChapter4Skill(BattleSkillDefinition skill)
        {
            var type = skill.EffectType;
            if (type < BattleSkillEffectType.FrontlineBarrier || type > BattleSkillEffectType.Discharge) return false;
            var actor = currentActor;
            var friends = actor.Side == BattleSide.Allies ? allies : enemies;
            var opponents = actor.Side == BattleSide.Allies ? enemies : allies;
            var frontAllies = friends.LivingMembers.Where(t => t.Slot.Row == FormationRow.Front).ToArray();
            var rear = opponents.LivingMembers.Where(t => t.Slot.Row == FormationRow.Rear).OrderBy(t => t.Slot.Column).FirstOrDefault();
            const string invalid = "유효 대상 또는 필요한 자원이 없습니다.";
            void Execute(Combatant target)
            {
                bool piercing = type == BattleSkillEffectType.PiercingShot;
                bool Apply()
                {
                    if (!skillExecutor.ExecuteChapter4(actor, target, null, frontAllies, skill, out string message,
                            playLaunchCue: !piercing)) return false;
                    messageText.text = message;
                    return true;
                }

                if (piercing)
                    PlayChapter4FollowupArrow(actor, target, "piercing_shot_launch", Apply, invalid, rear);
                else
                    PlayChapter4FollowupSkill(actor, skill, Apply, invalid);
            }

            if (type == BattleSkillEffectType.FrontlineBarrier)
            {
                Execute(null);
                return true;
            }
            var targets = type switch
            {
                BattleSkillEffectType.EmergencyHeal => friends.LivingMembers.Where(t => (long)t.CurrentHp * 100 <= (long)t.MaxHp * 30).ToArray(),
                BattleSkillEffectType.Discharge => friends.LivingMembers.Where(t => statusEffects.HasShock(t) ||
                    statusEffects.GetElectricStatus(t) == Chapter4ElectricStatus.CurrentDisruption).ToArray(),
                BattleSkillEffectType.PiercingShot => TargetResolver.ResolveHostileTargets(actor, opponents, TargetRangeType.Magic)
                    .Where(t => t.Slot.Row == FormationRow.Front).ToArray(),
                _ => TargetResolver.ResolveHostileTargets(actor, opponents, TargetRangeType.MeleePhysical).ToArray()
            };
            if (targets.Length == 0 || type == BattleSkillEffectType.PoisonBlade && fighterResources.GetMomentum(actor) == 0)
            {
                RestoreSkillMenuAfterInvalidAction("유효 대상 또는 필요한 자원이 없습니다.");
                return true;
            }
            string prompt = type == BattleSkillEffectType.PiercingShot && rear != null ?
                $"{skill.DisplayName} · 후열 추가 대상: {rear.DisplayName}" : skill.DisplayName + " · 대상을 선택하세요.";
            BeginTargetSelection(targets, Execute, prompt, returnToSkillMenuOnCancel: true);
            return true;
        }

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
            const string invalid = "스킬을 사용할 수 없습니다.";
            BeginTargetSelection(targets, target =>
            {
                bool advanced = skill.Id.EndsWith("_ii", StringComparison.Ordinal);
                string launchCue = !advanced ? null : type switch
                {
                    BattleSkillEffectType.FinisherShot => "finishing_shot_launch",
                    BattleSkillEffectType.CoordinationShot => "coordinated_shot_launch",
                    _ => null
                };

                bool Apply()
                {
                    if (!skillExecutor.ExecuteChapter3(actor, target, skill, out string message,
                            playLaunchCue: launchCue == null)) return false;
                    messageText.text = message;
                    return true;
                }

                // Chapter4 강화에만 표시를 추가하고 앞 장의 전투 연출은 유지합니다.
                if (advanced && type == BattleSkillEffectType.Onslaught)
                    PlayChapter4Onslaught(actor, target, skill, invalid);
                else if (launchCue != null)
                    PlayChapter4FollowupArrow(actor, target, launchCue, Apply, invalid);
                else if (advanced)
                    PlayChapter4FollowupSkill(actor, skill, Apply, invalid);
                else if (Apply())
                {
                    combatantViews[actor].CharacterAnimation?.PlayPlayerSkill();
                    RefreshCombatantViews(null);
                    FinishCurrentAction();
                }
                else RestoreSkillMenuAfterInvalidAction(invalid);
            }, skill.DisplayName + " · 대상을 선택하세요.", returnToSkillMenuOnCancel: true, includeDefeated: type == BattleSkillEffectType.Revive);
            return true;
        }

        // 같은 대상에게 두 타격을 재생하지만 기세·쿨타임과 다음 행동 전환은 한 번만 처리합니다.
        private void PlayChapter4Onslaught(Combatant actor, Combatant target, BattleSkillDefinition skill, string invalid)
        {
            choosingSkill = false;
            skillMenuPanel.gameObject.SetActive(false);
            SetCancelButtonVisible(false);
            actionPlaying = true;
            SetCommandButtons(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView source = combatantViews[actor];
            CombatantView destination = combatantViews[target];
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            StartCoroutine(PerformHits());

            System.Collections.IEnumerator PerformHits()
            {
                int total = 0;
                bool executed = false;
                source.CharacterAnimation?.PlaySkill();
                yield return actionPresenter.PlayMeleeAttack(source.ActionRoot, destination.ActionRoot,
                    destination.SpriteImage, battleFont,
                    () =>
                    {
                        int before = target.CurrentHp;
                        executed = skillExecutor.ExecuteChapter3(actor, target, skill, out _, deferOnslaughtSecondHit: true);
                        total = before - target.CurrentHp;
                        return total;
                    }, _ => RefreshCombatantViews(null), null);
                if (executed && target.IsAlive)
                {
                    source.CharacterAnimation?.PlaySkill();
                    yield return actionPresenter.PlayMeleeAttack(source.ActionRoot, destination.ActionRoot,
                        destination.SpriteImage, battleFont,
                        () => skillExecutor.ApplyOnslaughtSecondHit(actor, target, skill),
                        damage =>
                        {
                            total += damage;
                            RefreshCombatantViews(null);
                        }, null);
                }

                RestoreBattleIdle(source);
                RestoreBattleIdle(destination);
                actionPlaying = false;
                if (executed)
                {
                    messageText.text = $"{actor.DisplayName}의 {skill.DisplayName} · {target.DisplayName} ({total})";
                    FinishCurrentAction();
                }
                else RestoreSkillMenuAfterInvalidAction(invalid);
            }
        }

        // 발사음은 승인 화살이 날기 시작할 때, 피해와 타격음은 대상에 도달했을 때 적용합니다.
        private void PlayChapter4FollowupArrow(Combatant actor, Combatant target, string launchCue,
            Func<bool> apply, string invalid, Combatant rear = null)
        {
            if (target == null || !target.IsAlive)
            {
                RestoreSkillMenuAfterInvalidAction(invalid);
                return;
            }

            choosingSkill = false;
            skillMenuPanel.gameObject.SetActive(false);
            SetCancelButtonVisible(false);
            actionPlaying = true;
            SetCommandButtons(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView source = combatantViews[actor];
            CombatantView destination = combatantViews[target];
            CombatantView rearView = rear != null ? combatantViews[rear] : null;
            source.CharacterAnimation?.PlaySkill();
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            bool executed = false;
            PlayFollowupSkillClip(launchCue);
            StartCoroutine(actionPresenter.PlayProjectileAttack(source.ActionRoot, destination.ActionRoot,
                destination.SpriteImage, battleFont, LoadProjectileFrames("BattleProjectiles/Sharpshooter_AimedShot"),
                .05f, .42f, new Vector2(52f, 52f), true, Color.white, BattleProjectileStyle.Arrow, 0f,
                () =>
                {
                    int before = target.CurrentHp;
                    executed = apply();
                    return before - target.CurrentHp;
                }, _ => RefreshCombatantViews(null),
                () =>
                {
                    RestoreBattleIdle(source);
                    RestoreBattleIdle(destination);
                    if (rearView != null) RestoreBattleIdle(rearView);
                    actionPlaying = false;
                    if (executed) FinishCurrentAction();
                    else RestoreSkillMenuAfterInvalidAction(invalid);
                }, addArrowContrast: true, holdLastProjectileFrame: true, rearTarget: rearView?.ActionRoot,
                rearSprite: rearView?.SpriteImage, applyRearImpact: rearView == null ? null : () =>
                {
                    if (!executed) return 0;
                    int damage = skillExecutor.ApplyPiercingRearHit(actor, rear);
                    if (damage > 0) messageText.text += $" · 후열 {damage}";
                    return damage;
                }));
        }

        // 기존 스킬 모션과 강조 효과를 재사용합니다. 효과·피해·타격음은 같은 연출 콜백에서 한 번만 적용합니다.
        private void PlayChapter4FollowupSkill(Combatant actor, BattleSkillDefinition skill, Func<bool> apply, string invalid)
        {
            choosingSkill = false;
            skillMenuPanel.gameObject.SetActive(false);
            SetCancelButtonVisible(false);
            actionPlaying = true;
            SetCommandButtons(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView view = combatantViews[actor];
            view.CharacterAnimation?.PlaySkill();
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            bool executed = false;
            StartCoroutine(actionPresenter.PlaySkillEmphasis(view.ActionRoot, view.SpriteImage, battleFont, skill.DisplayName,
                () =>
                {
                    executed = apply();
                    if (executed) RefreshCombatantViews(null);
                },
                () =>
                {
                    RestoreBattleIdle(view);
                    actionPlaying = false;
                    if (executed) FinishCurrentAction();
                    else RestoreSkillMenuAfterInvalidAction(invalid);
                }));
        }
    }
}
