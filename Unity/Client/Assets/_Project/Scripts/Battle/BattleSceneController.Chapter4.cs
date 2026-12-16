using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ProjectLimitless.World;
using UnityEngine;

namespace ProjectLimitless.Battle
{
    public sealed partial class BattleSceneController
    {
        private int arcaneStep;
        private bool arcanePhaseTwo;
        private Combatant arcaneTarget;
        private bool arcaneOpportunity;
        private bool arcaneCut;
        private bool IsArcaneDeity => BattleEncounterContext.StableEncounterId == Chapter4SideQuestFlow.ArcaneDeityEncounterId;
        private bool ArcaneOverload => arcanePhaseTwo && arcaneStep == 3;

        private void CutArcanePower()
        {
            if (!ArcaneOverload || !arcaneOpportunity || arcaneCut || battleEnded || actionPlaying ||
                currentActor?.IsPlayerControlled != true || choosingItem || choosingSkill || choosingTarget) return;
            arcaneCut = true;
            bossTelegraphText.text = "동력 차단 완료 · 다음 단락 방출을 막습니다.";
            messageText.text = $"{currentActor.DisplayName}이(가) 동력을 차단했습니다.";
            FinishCurrentAction();
        }

        private IEnumerator PlayArcaneDeityAction(Combatant actor)
        {
            // 예고한 방출은 기존 페이즈에서 먼저 처리하고 다음 자기 행동부터 폭주 순환을 시작합니다.
            if (!arcanePhaseTwo && actor.CurrentHp <= 1100 && arcaneStep != 2)
            {
                arcanePhaseTwo = true;
                arcaneStep = 0;
            }

            var target = ChooseEnemyTarget(actor, TargetResolver.ResolveHostileTargets(actor, allies, TargetRangeType.MeleePhysical));
            if ((!arcanePhaseTwo && arcaneStep == 1) || (arcanePhaseTwo && arcaneStep == 2))
            {
                arcaneTarget = ChooseEnemyTarget(actor, TargetResolver.ResolveHostileTargets(actor, allies, TargetRangeType.Magic));
                arcaneOpportunity = false;
                arcaneCut = false;
                if (arcanePhaseTwo) statusEffects.ClearExposedCore(actor);
                arcaneStep++;
                bossTelegraphText.text = arcanePhaseTwo
                    ? $"마력로 과부하 · 대상 {arcaneTarget?.DisplayName} · 동력 차단 가능"
                    : $"전격 조준 · 대상 {arcaneTarget?.DisplayName}";
                messageText.text = bossTelegraphText.text;
            }
            else if (!arcanePhaseTwo && arcaneStep == 2)
            {
                arcaneStep = 3;
                if (arcaneTarget?.IsAlive == true)
                {
                    int hit = ApplyChapter4EnemyDamage(actor, arcaneTarget, 90);
                    statusEffects.ApplyOrRefreshShock(arcaneTarget);
                    messageText.text = $"전격 방출 · {arcaneTarget.DisplayName} 피해 {hit}";
                }
                else messageText.text = "전격 방출 불발";
                arcaneTarget = null;
                bossTelegraphText.text = string.Empty;
            }
            else if (ArcaneOverload)
            {
                if (!arcaneOpportunity)
                    messageText.text = "조작 기회를 기다립니다. 단락 방출을 보류합니다.";
                else
                {
                    if (arcaneCut)
                    {
                        statusEffects.ExposeCore(actor);
                        messageText.text = "단락 방출 불발 · 다음 직접 타격 2회 마력핵 노출";
                    }
                    else if (arcaneTarget?.IsAlive == true && statusEffects.GetAdvancedElectricTurns(arcaneTarget) == 0 &&
                        statusEffects.ApplyAdvancedElectric(arcaneTarget, shortCircuit: true))
                        messageText.text = $"단락 방출 · {arcaneTarget.DisplayName} 마력 단락";
                    else messageText.text = "단락 방출 불발";
                    arcaneStep = 4;
                    arcaneTarget = null;
                    bossTelegraphText.text = string.Empty;
                }
            }
            else
            {
                bool wave = arcanePhaseTwo ? arcaneStep == 1 : arcaneStep == 3;
                if (wave)
                {
                    foreach (var ally in allies.LivingMembers.ToArray()) ApplyChapter4EnemyDamage(actor, ally, 65, true);
                    messageText.text = "충격파 · 생존 아군 전체 공격";
                }
                else if (target != null)
                {
                    string move = !arcanePhaseTwo ? "철권 강타" : arcaneStep == 4 ? "압쇄" : "중장갑 강타";
                    int hit = ApplyChapter4EnemyDamage(actor, target, arcanePhaseTwo && arcaneStep == 0 ? 130 : 120);
                    messageText.text = $"{move} · {target.DisplayName} 피해 {hit}";
                }
                arcaneStep = (arcaneStep + 1) % (arcanePhaseTwo ? 5 : 4);
            }

            RefreshCombatantViews(null);
            yield return new WaitForSeconds(.55f);
            FinishCurrentAction();
        }

        private readonly Dictionary<Combatant, (int Step, Combatant Target)> chapter4EnemyActions =
            new(CombatantReferenceComparer.Instance);

        private IEnumerator PlayChapter4EnemyAction(Combatant actor, string monsterId)
        {
            var (warning, attack, range, disruption) = monsterId switch
            {
                "ch4_armored_rabbit" => ("전력 충전", "전격 도약", TargetRangeType.MeleePhysical, false),
                "ch4_current_lynx" => ("몸 낮추기", "돌진", TargetRangeType.MeleePhysical, false),
                "ch4_current_spider" => ("전하 응집", "전기 거미줄", TargetRangeType.RangedPhysical, false),
                "ch4_fusion_guard" => ("전류 축적", "전류 방출", TargetRangeType.Magic, true),
                "ch4_mana_watcher" => ("조준", "전격 광선", TargetRangeType.RangedPhysical, false),
                "ch4_clockwork_soldier" => ("톱니 구동", "과전류 강타", TargetRangeType.MeleePhysical, true),
                _ => ("동력 축적", "동력 강타", TargetRangeType.MeleePhysical, true)
            };
            var (step, nextTarget) = chapter4EnemyActions.TryGetValue(actor, out var state) ? state : default;
            var candidates = TargetResolver.ResolveHostileTargets(actor, allies, range);
            var target = ChooseEnemyTarget(actor, candidates);
            if (step == 0)
            {
                chapter4EnemyActions[actor] = (1, null);
                if (target != null) PlayBasicAttack(actor, target);
                else FinishCurrentAction();
                yield break;
            }
            if (step == 1)
            {
                chapter4EnemyActions[actor] = (2, target);
                messageText.text = $"{actor.DisplayName} · {warning} · 대상 {target?.DisplayName ?? "없음"}";
            }
            else
            {
                chapter4EnemyActions.Remove(actor);
                if (nextTarget == null || !nextTarget.IsAlive || !candidates.Contains(nextTarget))
                {
                    if (target != null) PlayBasicAttack(actor, target);
                    else FinishCurrentAction();
                    yield break;
                }

                // 승인된 기본 공격력을 사용합니다. 일반 적 기술별 후보 배율은 제품 값으로 고정하지 않습니다.
                int damage = ApplyChapter4EnemyDamage(actor, nextTarget, 100);
                if (damage > 0 && nextTarget.IsAlive && monsterId != "ch4_current_lynx")
                {
                    if (disruption)
                    {
                        if (statusEffects.GetAdvancedElectricTurns(nextTarget) == 0)
                            statusEffects.ApplyAdvancedElectric(nextTarget, shortCircuit: false);
                    }
                    else statusEffects.ApplyOrRefreshShock(nextTarget);
                }
                messageText.text = $"{actor.DisplayName}의 {attack} · {nextTarget.DisplayName} 피해 {damage}";
            }
            RefreshCombatantViews(null);
            bossTelegraphText.text = step == 1 ? messageText.text : string.Empty;
            yield return new WaitForSeconds(.55f);
            FinishCurrentAction();
        }

        private int ApplyChapter4EnemyDamage(Combatant actor, Combatant target, int percent, bool area = false)
        {
            int raw = (actor.Attack * percent + 99) / 100;
            return pathTraits.ApplyDirectDamage(statusEffects, actor, target,
                statusEffects.ModifyOutgoingDamage(actor, raw, !area), areaAttack: area);
        }
    }
}
