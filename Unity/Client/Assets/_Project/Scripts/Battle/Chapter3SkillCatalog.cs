using System;
using System.Collections.Generic;
using System.Linq;
using ProjectLimitless.Core;
using static ProjectLimitless.Battle.BattleSkillCatalog;

namespace ProjectLimitless.Battle
{
    public sealed class Chapter3SkillOffer
    {
        public Chapter3SkillOffer(BattleSkillDefinition skill, int price, string replaces = null)
        { Skill = skill; Price = price; Replaces = replaces; }
        public BattleSkillDefinition Skill { get; }
        public int Price { get; }
        public string Replaces { get; }
    }

    /// <summary>승인된 직업별 상품을 시작 스킬과 분리합니다. 강화는 기존 실행 효과·대상·아이콘을 계승합니다.</summary>
    public static class Chapter3SkillCatalog
    {
        public static bool Chapter4OffersUnlocked => QuestService.GetState("main_33_chapter4") == QuestState.Completed;

        public static IReadOnlyList<Chapter3SkillOffer> ForJob(JobDefinition job, bool includeChapter4 = false)
        {
            if (job == null) return Array.Empty<Chapter3SkillOffer>();
            var starters = GetSkills(job);
            Chapter3SkillOffer Upgrade(string id, int cooldown, string effect, int? damage = null, float? healing = null,
                int? duration = null, int[] momentum = null, int strength = 0, int exactHealPercent = 0)
            {
                var s = starters.First(x => x.Id == id);
                return new Chapter3SkillOffer(new BattleSkillDefinition(id + "_ii", s.DisplayName + " II", effect,
                    true, s.EffectType, cooldown, duration ?? s.EffectDuration, healing ?? s.MaxHpHealRatio,
                    damage ?? s.AttackDamagePercent, s.IconId, s.TargetDescription, effect, s.TypeDescription,
                    s.DurationDescription, momentum ?? s.MomentumDamagePercents, s.TargetRange,
                    s.BurnDamagePercent, s.MpCost, strength, exactHealPercent), 30, id);
            }
            Chapter3SkillOffer New(string id, string name, BattleSkillEffectType type, int cooldown, int price,
                string target, string effect, int damage = 0, int mp = 0, float heal = 0) =>
                new Chapter3SkillOffer(new BattleSkillDefinition(id, name, effect, true, type, cooldown, 0, heal,
                    damage, iconId: BattleUiIconCatalog.ApprovedSkillPrefix + id, targetDescription: target, effectDescription: effect, mpCost: mp), price);

            Chapter3SkillOffer[] previous = job.JobId switch
            {
                "guardian" => new[] {
                    New("guardian_shield_bash", "방패 강타", BattleSkillEffectType.ShieldBash, 2, 40, "근접 적 하나", "110% 피해, 다음 단일 직접 공격 피해 20% 감소", 110),
                    New("guardian_emergency_cover", "긴급 엄호", BattleSkillEffectType.EmergencyCover, 3, 40, "자신 외 생존 아군 하나", "다음 직접 피해 40% 감소"),
                    Upgrade(GuardianTauntId, 2, "적별 다음 2회 단일 적대 대상 강제", duration: 2),
                    Upgrade(GuardianIronWallId, 4, "자기 2행동 동안 직접 피해 75% 감소", strength: 75),
                    Upgrade(GuardianCoverAlliesId, 4, "기존 보호와 이전율, 자신의 최대 HP 50% 이전 예산", strength: 50)
                },
                "healer" => new[] {
                    New("healer_revive", "부활", BattleSkillEffectType.Revive, 4, 50, "전투불능 아군 하나", "최대 HP 25%로 소생", mp: 12, heal: .25f),
                    New("healer_life_seed", "생명의 씨앗", BattleSkillEffectType.LifeSeed, 3, 40, "생존 아군 하나", "즉시 10%, 다음 자기 차례 시작 2회 각 15% 회복", mp: 8, heal: .10f),
                    Upgrade(HealerHealingLightId, 0, "최대 HP의 40% 회복", healing: .40f, exactHealPercent: 40),
                    Upgrade(HealerHealingWaveId, 3, "각 최대 HP의 25% 회복", healing: .25f),
                    Upgrade(HealerCleanseId, 2, "독·화상·감전·침묵·과열·한기·동상 해제", strength: 1)
                },
                "sharpshooter" => new[] {
                    New("sharpshooter_finisher", "마무리 사격", BattleSkillEffectType.FinisherShot, 3, 40, "적 하나", "125% 피해, HP 절반 이하 205%", 125),
                    New("sharpshooter_coordination", "협공 사격", BattleSkillEffectType.CoordinationShot, 3, 40, "적 하나", "130% 피해, 같은 사수의 다음 습격 피해 30% 증가", 130),
                    Upgrade(SharpshooterAimId, 2, "단일 185% 피해", damage: 185),
                    Upgrade(SharpshooterArrowRainId, 2, "후열 전체 각 135% 피해", damage: 135),
                    Upgrade(SharpshooterCompanionAssaultId, 3, "단일 200% 피해", damage: 200)
                },
                "fighter" => new[] {
                    New("fighter_fracture", "분쇄 베기", BattleSkillEffectType.FractureSlash, 2, 40, "근접 적 하나", "130% 피해, 다음 단일 직접 피해 15% 증가", 130),
                    New("fighter_onslaught", "맹공", BattleSkillEffectType.Onslaught, 3, 40, "근접 적 하나", "기세 1, 같은 적에게 85%씩 최대 2타", 85),
                    Upgrade(FighterNandoId, 2, "165% 피해와 기세 1, 성공한 직접 사용 세 번째에만 쿨타임", damage: 165),
                    Upgrade(FighterCriticalStrikeId, 0, "기세 전부 소모, 110/145/180/220% 피해", momentum: new[] {110,145,180,220}),
                    Upgrade(FighterWhirlwindId, 0, "전열 각 95% 피해, 적중마다 기세 1", damage: 95)
                },
                "mage" => new[] {
                    New("mage_warmth", "온기의 불꽃", BattleSkillEffectType.Warmth, 2, 20, "생존 아군 하나", "한기만 해제"),
                    New("mage_resonance", "원소 공명", BattleSkillEffectType.ElementalResonance, 2, 40, "적 하나", "125% 피해, 화상 또는 감전 상태에서 180%", 125),
                    Upgrade(MageFireballId, 3, "직접 185% 피해, 화상 2회 각 30%", damage: 185),
                    Upgrade(MageThunderboltId, 3, "전체 각 105% 피해, 감전 15%", damage: 105, strength: 15),
                    Upgrade(MageGaiaWallId, 4, "자기 2행동 동안 직접 피해 65% 감소", strength: 65)
                },
                _ => Array.Empty<Chapter3SkillOffer>()
            };
            if (!includeChapter4) return previous;
            Chapter3SkillOffer additional = job.JobId switch
            {
                "guardian" => New("guardian_front_barrier", "전열 방벽", BattleSkillEffectType.FrontlineBarrier, 4, 50,
                    "아군 전열 전체", "다음 직접 피해 1회 35% 감소"),
                "healer" => New("healer_emergency_heal", "응급 치유", BattleSkillEffectType.EmergencyHeal, 3, 60,
                    "HP 30% 이하 생존 아군 하나", "최대 HP 60% 회복", mp: 10, heal: .6f),
                "sharpshooter" => New("sharpshooter_piercing_shot", "관통 사격", BattleSkillEffectType.PiercingShot, 3, 50,
                    "적 전열 하나 및 후열 하나", "전열 160%, 후열 90% 피해", 160),
                "fighter" => New("fighter_poison_blade", "독칼", BattleSkillEffectType.PoisonBlade, 4, 50,
                    "근접 적 하나", "기세 1, 100% 피해 및 일반 독 3회", 100),
                "mage" => New("mage_discharge", "방전", BattleSkillEffectType.Discharge, 3, 25,
                    "생존 아군 하나", "감전 또는 전류 교란 해제"),
                _ => null
            };
            if (additional == null) return previous;

            // 강화는 직전 단계의 저장 ID를 승계하고 동일 계열의 기존 승인 아이콘과 공격 경로를 사용합니다.
            Chapter3SkillOffer Advance(int index, string effect, int? damage = null, float? heal = null,
                int? cooldown = null, int? duration = null, int? strength = null, int[] momentum = null,
                int? exactHeal = null)
            {
                var source = previous[index].Skill;
                bool thirdRank = source.Id.EndsWith("_ii", StringComparison.Ordinal);
                string id = thirdRank ? source.Id.Substring(0, source.Id.Length - 3) + "_iii" : source.Id + "_ii";
                string name = thirdRank ? source.DisplayName.Substring(0, source.DisplayName.Length - 3) + " III"
                    : source.DisplayName + " II";
                var skill = new BattleSkillDefinition(id, name, effect, source.IsImplemented, source.EffectType,
                    cooldown ?? source.CooldownTurns, duration ?? source.EffectDuration, heal ?? source.MaxHpHealRatio,
                    damage ?? source.AttackDamagePercent, source.IconId, source.TargetDescription, effect,
                    source.TypeDescription, momentumDamagePercents: momentum ?? source.MomentumDamagePercents,
                    targetRange: source.TargetRange, burnDamagePercent: source.BurnDamagePercent, mpCost: source.MpCost,
                    strength: strength ?? source.Strength, exactMaxHpHealPercent: exactHeal ?? source.ExactMaxHpHealPercent);
                return new Chapter3SkillOffer(skill, 40, source.Id);
            }

            Chapter3SkillOffer[] advanced = job.JobId switch
            {
                "guardian" => new[] {
                    Advance(0, "120% 피해, 다음 단일 직접 공격 피해 25% 감소", damage: 120, strength: 25),
                    Advance(1, "다음 직접 피해 45% 감소", strength: 45),
                    Advance(2, "적별 다음 3회 단일 적대 대상 강제", duration: 3),
                    Advance(3, "자신의 다음 2회 행동 동안 직접 피해 80% 감소", strength: 80),
                    Advance(4, "보호 예산은 자신의 최대 HP 60%, 보호와 이전 비율 유지", strength: 60)
                },
                "healer" => new[] {
                    Advance(0, "전투불능 아군을 최대 HP 35%로 소생", heal: .35f),
                    Advance(1, "즉시 최대 HP 15%, 다음 자기 차례 시작 2회마다 15% 회복", heal: .15f),
                    Advance(2, "대상 최대 HP의 45% 회복", heal: .45f, exactHeal: 45),
                    Advance(3, "살아 있는 아군 전체 최대 HP의 30% 회복", heal: .30f),
                    Advance(4, "정화 II 효과와 전류 교란·마력 단락 해제", strength: 2)
                },
                "sharpshooter" => new[] {
                    Advance(0, "140% 피해, HP 절반 이하에 225%", damage: 140, strength: 225),
                    Advance(1, "145% 피해, 자신의 다음 습격 피해 30% 증가", damage: 145),
                    Advance(2, "단일 205% 피해", damage: 205),
                    Advance(3, "후열 전체 각 150% 피해", damage: 150),
                    Advance(4, "단일 220% 피해, 장착한 펫 효과 유지", damage: 220)
                },
                "fighter" => new[] {
                    Advance(0, "145% 피해, 균열로 다음 유효 직접 피해 15% 증가", damage: 145),
                    Advance(1, "기세 1, 같은 생존 적에게 95%씩 최대 2타", damage: 95),
                    Advance(2, "180% 피해, 기세 1, 직접 사용 세 번째 성공 시 재사용 대기", damage: 180),
                    Advance(3, "기세 전부 소모, 120/155/195/240% 피해", momentum: new[] {120,155,195,240}),
                    Advance(4, "전열 전체 각 105% 피해, 적중 대상마다 기세 1", damage: 105)
                },
                "mage" => new[] {
                    Advance(0, "한기만 제거, 재사용 대기 1턴", cooldown: 1),
                    Advance(1, "140% 피해, 화상 또는 감전 대상에게 200%", damage: 140, strength: 200),
                    Advance(2, "직접 200% 피해, 화상 2회 각 공격력의 30%", damage: 200),
                    Advance(3, "적 전체 각각 115% 피해, 감전 15%", damage: 115),
                    Advance(4, "자신의 다음 2회 행동 동안 직접 피해 70% 감소", strength: 70)
                },
                _ => Array.Empty<Chapter3SkillOffer>()
            };
            return previous.Concat(advanced).Append(additional).ToArray();
        }
    }
}
