using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ProjectLimitless.Monster;
using UnityEngine;

namespace ProjectLimitless.Battle
{
    public sealed partial class BattleSceneController
    {
        private enum C4ActionKind { Attack, Warning, Discharge, Armor, Area, Overload, ShortCircuit }
        private readonly struct C4Pattern
        {
            public C4Pattern(string name, string clip, int ratio, C4ActionKind kind = C4ActionKind.Attack, bool shock = false)
            { Name = name; Clip = clip; Ratio = ratio; Kind = kind; Shock = shock; }
            public string Name { get; }
            public string Clip { get; }
            public int Ratio { get; }
            public C4ActionKind Kind { get; }
            public bool Shock { get; }
        }

        private readonly Dictionary<Combatant, int> chapter4PatternIndex = new();
        private readonly Dictionary<Combatant, Combatant> chapter4WarnedTarget = new();
        private bool chapter4PhaseTwo;
        private bool chapter4Overload;
        private bool chapter4Cutoff;
        private bool chapter4AllyOpportunity;
        private bool Chapter4BossEncounter => BattleEncounterContext.StableEncounterId == "ch4_arcane_deity";

        // 일반전과 보스전은 승인 순환을 공유하며, 예고 후 대상이 사라지면 임의로 재지정하지 않습니다.
        private static readonly Dictionary<string, C4Pattern[]> Chapter4Patterns = new()
        {
            ["cyber_rabbit"] = new[] { new C4Pattern("기계 발차기", "Kick_Forward_Approved", 100),
                new C4Pattern("전력 충전", "Charge_Approved", 0, C4ActionKind.Warning),
                new C4Pattern("전격 도약", "Electric_Leap_Approved", 90, C4ActionKind.Discharge, true) },
            ["current_wildcat"] = new[] { new C4Pattern("전기 발톱", "Electric_Claw", 110),
                new C4Pattern("몸 낮추기", "Charge_Warning", 0, C4ActionKind.Warning),
                new C4Pattern("돌진", "Dash_Attack_Return", 150, C4ActionKind.Discharge) },
            ["lightning_spider"] = new[] { new C4Pattern("거미줄 발사", "Web_Cast", 100),
                new C4Pattern("전하 응집", "Charge_Warning", 0, C4ActionKind.Warning),
                new C4Pattern("전기 거미줄", "Electric_Web_Cast", 90, C4ActionKind.Discharge, true) },
            ["fusion_guardian"] = new[] { new C4Pattern("장갑 강타", "Armor_Smash", 110),
                new C4Pattern("장갑 잠금", "Armor_Lock", 0, C4ActionKind.Armor),
                new C4Pattern("장갑 강타", "Armor_Smash", 110),
                new C4Pattern("전류 축적", "Current_Charge", 0, C4ActionKind.Warning),
                new C4Pattern("전류 방출", "Current_Discharge", 80, C4ActionKind.Discharge) },
            ["mana_watcher"] = new[] { new C4Pattern("마력 광선", "Mana_Beam", 110),
                new C4Pattern("조준", "Aim", 0, C4ActionKind.Warning),
                new C4Pattern("전격 광선", "Electric_Beam", 90, C4ActionKind.Discharge, true) },
            ["clockwork_soldier"] = new[] { new C4Pattern("기계 주먹", "Mechanical_Punch", 110),
                new C4Pattern("톱니 구동", "Gear_Drive", 0, C4ActionKind.Warning),
                new C4Pattern("과전류 강타", "Overcurrent_Smash", 100, C4ActionKind.Discharge) },
            ["power_destroyer"] = new[] { new C4Pattern("압쇄", "Crush", 120),
                new C4Pattern("동력 축적", "Power_Charge", 0, C4ActionKind.Warning),
                new C4Pattern("동력 강타", "Power_Smash", 150, C4ActionKind.Discharge) },
            ["arcane_war_machine"] = new[] { new C4Pattern("철권 강타", "Iron_Fist", 120),
                new C4Pattern("전격 조준", "Electric_Aim", 0, C4ActionKind.Warning),
                new C4Pattern("전격 방출", "Electric_Release", 90, C4ActionKind.Discharge, true),
                new C4Pattern("충격파", "Shockwave", 65, C4ActionKind.Area) }
        };

        private static readonly C4Pattern[] Chapter4BossPhaseTwo =
        {
            new C4Pattern("중장갑 강타", "Heavy_Smash", 130),
            new C4Pattern("충격파", "Phase2_Shockwave", 65, C4ActionKind.Area),
            new C4Pattern("마력로 과부하", "Phase2_Overload", 0, C4ActionKind.Overload),
            new C4Pattern("단락 방출", "Short_Circuit", 0, C4ActionKind.ShortCircuit),
            new C4Pattern("압쇄", "Crush", 120)
        };

        private static Sprite[] Chapter4Motion(string id, string clip) =>
            Resources.LoadAll<Sprite>("Chapter4Monsters/" + id + "/" + clip)
                .OrderBy(frame => frame.name, StringComparer.Ordinal).ToArray();

        private bool TryPlayChapter4MonsterAction(Combatant actor, MonsterDefinition monster)
        {
            if (!Chapter4Patterns.TryGetValue(monster.MonsterId, out var patterns)) return false;
            StartCoroutine(PlayChapter4MonsterAction(actor, monster.MonsterId, patterns));
            return true;
        }

        private IEnumerator PlayChapter4MonsterAction(Combatant actor, string id, C4Pattern[] patterns)
        {
            actionPlaying = true;
            SetCommandButtons(false);
            chapter4PatternIndex.TryGetValue(actor, out int index);
            var view = combatantViews[actor];
            if (id == "arcane_war_machine" && !chapter4PhaseTwo && actor.CurrentHp <= 1100 &&
                !chapter4WarnedTarget.ContainsKey(actor))
            {
                chapter4PhaseTwo = true;
                index = 0;
                view.MonsterAnimation?.PlayApprovedPattern(Chapter4Motion(id, "Phase2_Transition"));
                view.MonsterAnimation?.SetApprovedPhase(Chapter4Motion(id, "Phase2_Idle"), Chapter4Motion(id, "Phase2_Defeat"));
                messageText.text = "마도기신 · 동력 폭주 2페이즈";
                yield return new WaitForSeconds(.4f);
            }
            if (id == "arcane_war_machine" && chapter4PhaseTwo) patterns = Chapter4BossPhaseTwo;
            var pattern = patterns[index % patterns.Length];
            if (pattern.Kind == C4ActionKind.ShortCircuit && !chapter4AllyOpportunity)
            {
                messageText.text = "동력 차단 기회가 올 때까지 단락 방출을 보류합니다.";
                yield return new WaitForSeconds(.4f);
                FinishCurrentAction();
                yield break;
            }
            chapter4PatternIndex[actor] = (index + 1) % patterns.Length;
            var range = id == "lightning_spider" || id == "mana_watcher" || id == "arcane_war_machine" ||
                id == "fusion_guardian" && pattern.Kind == C4ActionKind.Discharge
                ? TargetRangeType.Magic : actor.BasicRange;
            var targets = TargetResolver.ResolveHostileTargets(actor, allies, range);
            Combatant target = null;
            if (pattern.Kind == C4ActionKind.Discharge || pattern.Kind == C4ActionKind.ShortCircuit)
                chapter4WarnedTarget.Remove(actor, out target);
            else if (targets.Count > 0) target = ChooseEnemyTarget(actor, targets);
            if (pattern.Kind == C4ActionKind.Warning || pattern.Kind == C4ActionKind.Overload)
            {
                if (target != null) chapter4WarnedTarget[actor] = target;
                if (pattern.Kind == C4ActionKind.Overload)
                {
                    statusEffects.ClearCoreExposure(actor);
                    chapter4Overload = true; chapter4Cutoff = false; chapter4AllyOpportunity = false;
                }
                messageText.text = $"{actor.DisplayName} · {pattern.Name} 예고 · {target?.DisplayName ?? "대상 없음"}";
            }
            else if (pattern.Kind == C4ActionKind.Armor)
            {
                statusEffects.LockArmor(actor);
                messageText.text = $"{actor.DisplayName} · 다음 직접 피해 40% 감소";
            }
            string clip = pattern.Clip;
            if (pattern.Kind == C4ActionKind.ShortCircuit && chapter4Cutoff) clip = "Power_Cutoff";
            Sprite[] frames = Chapter4Motion(id, clip);
            view.MonsterAnimation?.PlayApprovedPattern(frames);
            RefreshCombatantViews(null);
            yield return new WaitForSeconds(Mathf.Max(.1f, frames.Length * .05f));
            if (pattern.Kind == C4ActionKind.ShortCircuit)
            {
                chapter4Overload = false;
                if (chapter4Cutoff)
                {
                    statusEffects.ExposeCore(actor);
                    view.MonsterAnimation?.PlayApprovedPattern(Chapter4Motion(id, "Core_Exposure"));
                    messageText.text = "동력 차단 완료 · 마력핵 노출, 다음 직접 공격 2회 +25%";
                }
                else if (target != null && target.IsAlive && statusEffects.GetElectricStatus(target) == Chapter4ElectricStatus.None)
                {
                    statusEffects.ApplyElectricStatus(target, Chapter4ElectricStatus.ManaShortCircuit);
                    messageText.text = $"{target.DisplayName} · 마력 단락";
                }
                else messageText.text = "마력 단락 방출 불발";
                chapter4Cutoff = false;
            }
            else if (pattern.Kind == C4ActionKind.Area)
            {
                foreach (var ally in allies.LivingMembers.ToArray())
                    pathTraits.ApplyDirectDamage(statusEffects, actor, ally,
                        statusEffects.ModifyOutgoingDamage(actor, (int)Math.Max(1L, ((long)actor.Attack * pattern.Ratio + 99) / 100)), areaAttack: true);
                messageText.text = $"{actor.DisplayName}의 {pattern.Name}!";
            }
            else if (pattern.Ratio > 0)
            {
                if (target != null && target.IsAlive)
                {
                    int damage = pathTraits.ApplyDirectDamage(statusEffects, actor, target,
                        statusEffects.ModifyOutgoingDamage(actor, (int)Math.Max(1L, ((long)actor.Attack * pattern.Ratio + 99) / 100), singleDirect: true));
                    if (damage > 0 && target.IsAlive && pattern.Kind == C4ActionKind.Discharge)
                    {
                        if (pattern.Shock) statusEffects.ApplyOrRefreshShock(target);
                        else if (id == "fusion_guardian" || id == "clockwork_soldier" || id == "power_destroyer")
                            if (statusEffects.GetElectricStatus(target) == Chapter4ElectricStatus.None)
                                statusEffects.ApplyElectricStatus(target, Chapter4ElectricStatus.CurrentDisruption);
                    }
                    messageText.text = $"{actor.DisplayName}의 {pattern.Name}! {target.DisplayName} 피해 {damage}";
                }
                else messageText.text = $"{actor.DisplayName}의 {pattern.Name} 불발";
            }
            RefreshCombatantViews(null);
            yield return new WaitForSeconds(Mathf.Max(.1f, frames.Length * .05f));
            view.MonsterAnimation?.StopAttackAndReturnToIdle();
            actionPlaying = false;
            FinishCurrentAction();
        }

        private void BeginChapter4Cutoff()
        {
            if (!chapter4Overload || chapter4Cutoff || actionPlaying || currentActor == null || currentActor.Side != BattleSide.Allies)
                return;
            chapter4Cutoff = true;
            messageText.text = "동력 차단 완료 · 다음 마력 단락 방출 취소";
            RefreshCombatantViews(null);
            FinishCurrentAction();
        }

        private void RefreshChapter4BossPresentation()
        {
            if (bossTelegraphText == null) return;
            var boss = enemies.LivingMembers.FirstOrDefault(unit => unit.IsBoss);
            int exposure = boss == null ? 0 : statusEffects.CoreExposureRemaining(boss);
            string text = chapter4Overload
                ? chapter4Cutoff ? "동력 차단 완료" : "마력로 과부하 · 동력 차단 가능"
                : exposure > 0 ? $"마력핵 노출 · 직접 공격 +25% · {exposure}회"
                : chapter4PhaseTwo ? "마도기신 · 2페이즈" : "마도기신 · 1페이즈";
            bossTelegraphText.text = text;
            SetRect(bossTelegraphText.rectTransform, new Vector2(.5f, .94f), new Vector2(356, 30));
            bossTelegraphText.fontSize = 15;
            bossTelegraphText.gameObject.SetActive(boss != null);
        }
    }
}
