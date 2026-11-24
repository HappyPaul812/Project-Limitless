using System.Collections.Generic;
using UnityEngine;

namespace ProjectLimitless.Battle
{
    /// <summary>
    /// 전투 UI에서 사용하는 아이콘 이름과 실제 Kenney Sprite 경로를 한곳에서 연결합니다.
    ///
    /// BattleSceneController가 PNG 파일명을 직접 알게 만들면 아이콘을 교체할 때 화면 구성 코드까지
    /// 찾아 고쳐야 합니다. 이 카탈로그를 사이에 두면 버튼과 HUD는 "공격", "방어" 같은 역할만 요청하고,
    /// 어떤 원본 Sprite를 보여 줄지는 이 파일에서 바꿀 수 있습니다. 향후 BattleSkillDefinition에 아이콘
    /// 식별자를 추가할 때도 같은 Load 흐름을 재사용할 수 있습니다.
    /// </summary>
    public static class BattleUiIconCatalog
    {
        public const string Attack = "command.attack";
        public const string Skill = "command.skill";
        public const string Item = "command.item";
        public const string Defend = "command.defend";
        public const string Flee = "command.flee";
        public const string Cancel = "command.cancel";
        public const string Acting = "status.acting";
        public const string Taunt = "status.taunt";
        public const string CooldownStart = "status.cooldown.start";
        public const string CooldownProgress = "status.cooldown.progress";
        public const string CooldownEnd = "status.cooldown.end";
        public const string GuardianTauntSkill = "skill.guardian.taunt";
        public const string GuardianIronWallSkill = "skill.guardian.iron_wall";
        public const string IronWall = "status.guardian.iron_wall";
        public const string GuardianCoverAlliesSkill = "skill.guardian.cover_allies";
        public const string GuardianCover = "status.guardian.cover_allies";
        public const string HealerHealingLightSkill = "skill.healer.healing_light";
        public const string HealerHealingWaveSkill = "skill.healer.healing_wave";
        public const string HealerCleanseSkill = "skill.healer.cleanse";
        public const string SharpshooterAimSkill = "skill.sharpshooter.aim";
        public const string SharpshooterArrowRainSkill = "skill.sharpshooter.arrow_rain";
        public const string SharpshooterCompanionAssaultSkill = "skill.sharpshooter.companion_assault";
        public const string FighterNandoSkill = "skill.fighter.nando";
        public const string FighterMomentum = "status.fighter.momentum";
        public const string FighterCriticalStrikeSkill = "skill.fighter.critical_strike";
        public const string FighterWhirlwindSkill = "skill.fighter.whirlwind";
        public const string MageFireballSkill = "skill.mage.fireball";
        public const string Burn = "status.burn";
        public const string MageThunderboltSkill = "skill.mage.thunderbolt";
        public const string Shock = "status.shock";
        public const string MageGaiaWallSkill = "skill.mage.gaia_wall";
        public const string GaiaWall = "status.gaia_wall";
        public const string Poison = "status.poison";

        // Resources 폴더 아래의 상대 경로만 보관합니다. 원본 압축과 라이선스는 ThirdParty에 그대로
        // 보존하고, 런타임에 필요한 PNG만 Resources에서 Sprite로 불러오는 구조입니다.
        private static readonly Dictionary<string, string> ResourcePaths = new Dictionary<string, string>
        {
            { Attack, "BattleItemIcons/AttackButton_Original_128_RGBA" },
            { Skill, "BattleItemIcons/SkillButton_Original_128_RGBA" },
            { Item, "BattleItemIcons/Battle_Item_Icons_128x128_Sheet" },
            { Defend, "BattleItemIcons/DefendButton_Original_128_RGBA" },
            { Flee, "BattleItemIcons/FleeButton_v2_128_RGBA" },
            // 취소는 X보다 "한 단계 뒤로 이동" 의미가 분명한 왼쪽 화살표를 사용합니다.
            // cross.png는 투사의 공격 스킬 '난도'에만 사용하고, 전투 자원 기세와 회심의 일격은 skull로 구분합니다.
            { Cancel, "BattleItemIcons/CancelButton_Original_128_RGBA" },
            { Acting, "KenneyBattleIcons/arrowRight" },
            // 도발은 조준점보다 "한 참가자가 특정 방향을 향하게 됨"을 보여 주는 pawn_right를 사용합니다.
            // 실제 강제 대상 판정은 Combatant가 담당하고, 이 경로는 그 결과를 읽어 보여 주기만 합니다.
            { Taunt, "KenneyBattleIcons/pawn_right" },
            { CooldownStart, "KenneyBattleIcons/hourglass_top" },
            { CooldownProgress, "KenneyBattleIcons/hourglass" },
            { CooldownEnd, "KenneyBattleIcons/hourglass_bottom" },
            // 아래 세 항목은 스킬 버튼 전용입니다. 같은 도발이라도 적에게 남은 상태는 pawn_right,
            // 수호자가 누르는 스킬은 pawn_left를 사용해 서로 다른 화면 역할을 구분합니다.
            { GuardianTauntSkill, "KenneyBattleIcons/pawn_left" },
            // 철벽 버튼과 상태 HUD는 같은 실제 성벽 아이콘을 사용해 두 화면의 의미를 일치시킵니다.
            // 공용 방어 shield와 가이아 웰 dice_shield는 기존 경로를 그대로 유지합니다.
            { GuardianIronWallSkill, "KenneyBattleIcons/structure_wall" },
            { IronWall, "KenneyBattleIcons/structure_wall" },
            // 세 개의 말을 함께 보여 주는 pawns는 방패 하나가 아니라 수호자와 여러 동료의 관계를 표현합니다.
            { GuardianCoverAlliesSkill, "KenneyBattleIcons/pawns" },
            { GuardianCover, "KenneyBattleIcons/pawns" },
            { HealerHealingLightSkill, "KenneyBattleIcons/suit_hearts" },
            // 버튼은 Radiant Heal의 가장 밝은 peak 한 장을 고정 그림으로 사용하고, 실제 전투에서는
            // 같은 계열의 전체 프레임을 별도로 재생합니다.
            { HealerHealingWaveSkill, string.Empty },
            // spectral-bloom Peak index 5는 버튼용 고정 그림입니다. 실제 정화는 별도의 16프레임 배열을 재생합니다.
            { HealerCleanseSkill, string.Empty },
            { SharpshooterAimSkill, "KenneyBattleIcons/target" },
            { SharpshooterArrowRainSkill, "KenneyBattleIcons/bow" },
            // 이 ID는 아래 Load에서 현재 기본 야수 정의가 고른 Run 프레임을 아이콘용 Sprite로 잘라 사용합니다.
            // 정조준은 계속 Kenney target.png 경로를 사용하므로 두 스킬의 그림이 서로 영향을 주지 않습니다.
            { SharpshooterCompanionAssaultSkill, string.Empty },
            { FighterNandoSkill, "KenneyBattleIcons/cross" },
            { FighterMomentum, "KenneyBattleIcons/skull" },
            { FighterCriticalStrikeSkill, "KenneyBattleIcons/skull" },
            { FighterWhirlwindSkill, "KenneyBattleIcons/spinner" },
            // 파이어 볼 버튼과 화상 상태는 Warm Explosion의 가장 큰 index 4를 함께 사용합니다.
            // 불꽃 그림과 한글 상태명을 같이 보여 주므로 색상만으로 화상을 구분하지 않습니다.
            { MageFireballSkill, string.Empty },
            { Burn, string.Empty },
            // 스킬 그림은 electric-impact의 Peak를 런타임에 자른 고정 Sprite이고, 감전 상태는
            // Kenney power.png를 사용합니다. 같은 번개 계열이라도 전투 Animation과 UI 표식을 분리합니다.
            { MageThunderboltSkill, string.Empty },
            { Shock, "KenneyBattleIcons/power" },
            // 기본 방어의 큰 외곽선 shield.png와 구분되는 실제 Board Game Icons의 dice_shield.png입니다.
            { MageGaiaWallSkill, "KenneyBattleIcons/dice_shield" },
            { GaiaWall, "KenneyBattleIcons/dice_shield" },
            { Poison, string.Empty }
        };

        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        private static readonly Dictionary<string, Sprite> SkillButtonCache = new Dictionary<string, Sprite>();

        /// <summary>
        /// 세 Grid 아이콘은 버튼 전용 고정 Sprite로 만듭니다. 정적 배열에 남은 파괴된 프레임이나
        /// 첫 로드 실패가 메뉴 재생성까지 전파되지 않도록 살아 있는 Sprite만 재사용합니다.
        /// 나머지 버튼의 확정 매핑과 기존 상세/상태/VFX 로더는 그대로 유지합니다.
        /// </summary>
        public static Sprite LoadSkillButtonIcon(string iconId)
        {
            string path;
            int index;
            switch (iconId)
            {
                case MageFireballSkill:
                    path = "BattleSkillEffects/WarmExplosion/warm_explosion_sheet";
                    index = 4;
                    break;
                case MageThunderboltSkill:
                    path = "BattleSkillEffects/ElectricImpact/electric_impact_sheet";
                    index = 1;
                    break;
                case HealerCleanseSkill:
                    path = "BattleSkillEffects/SpectralBloom/spectral_bloom_sheet";
                    index = 5;
                    break;
                default:
                    // Wolf처럼 기존 로더에서 만든 런타임 Sprite도 Play 전환 후 파괴될 수 있습니다.
                    // 정상 항목은 유지하고 무효 캐시만 지워 기존 매핑으로 다시 읽습니다.
                    if (!string.IsNullOrEmpty(iconId) && Cache.TryGetValue(iconId, out Sprite existing) &&
                        (existing == null || existing.texture == null)) Cache.Remove(iconId);
                    return Load(iconId);
            }

            if (SkillButtonCache.TryGetValue(iconId, out Sprite cached) && cached != null && cached.texture != null)
                return cached;
            SkillButtonCache.Remove(iconId);

            Texture2D sheet = Resources.Load<Texture2D>(path);
            const int cellSize = 96;
            const int columns = 5;
            int x = index % columns * cellSize;
            int y = sheet == null ? -1 : sheet.height - (index / columns + 1) * cellSize;
            // 실패를 캐시하지 않아 Import가 끝난 뒤 다음 메뉴 생성에서 다시 시도할 수 있습니다.
            if (sheet == null || y < 0 || x + cellSize > sheet.width) return null;

            Sprite sprite = Sprite.Create(sheet, new Rect(x, y, cellSize, cellSize),
                Vector2.one * .5f, cellSize, 0, SpriteMeshType.FullRect);
            if (sprite != null)
            {
                sprite.name = $"{iconId}_Button_{index:00}";
                SkillButtonCache[iconId] = sprite;
            }
            return sprite;
        }

        /// <summary>
        /// 역할 식별자에 맞는 Sprite를 한 번만 읽고 재사용합니다.
        /// 에셋이 빠졌거나 Import가 아직 끝나지 않았으면 null을 반환합니다. 호출 쪽은 유니코드 기호를
        /// 대신 만들지 않고 한글 텍스트만 남기므로, 아이콘 문제 때문에 명령 자체가 사라지지 않습니다.
        /// </summary>
        public static Sprite Load(string iconId)
        {
            if (iconId == Item)
            {
                Sprite[] itemIcons = Resources.LoadAll<Sprite>("BattleItemIcons/Battle_Item_Icons_128x128_Sheet");
                for (int index = 0; index < itemIcons.Length; index++)
                    if (itemIcons[index].name == "Battle_Item_Icon") return itemIcons[index];
                return null;
            }
            if (string.IsNullOrEmpty(iconId) || !ResourcePaths.TryGetValue(iconId, out string resourcePath))
                return null;
            if (Cache.TryGetValue(iconId, out Sprite cached)) return cached;

            Sprite sprite;
            if (iconId == SharpshooterCompanionAssaultSkill)
            {
                // ThirdParty 원본을 수정하거나 별도 PNG로 재생성하지 않습니다. 야수 정의가 제공하는 경로와
                // 아이콘 프레임 번호를 읽어 런타임에 한 칸만 잘라 쓰므로 Bear/Fox도 같은 코드를 재사용합니다.
                BeastCompanionDefinition beast = BeastCompanionCatalog.GetDefaultDefinition();
                Texture2D runSheet = Resources.Load<Texture2D>(beast.IconResourcePath);
                int frameCount = runSheet == null ? 0 : runSheet.width / beast.IconFrameWidth;
                int frameIndex = Mathf.Clamp(beast.IconFrameIndex, 0, Mathf.Max(0, frameCount - 1));
                sprite = runSheet == null || frameCount == 0 ? null : Sprite.Create(runSheet,
                    new Rect(frameIndex * beast.IconFrameWidth, 0f, beast.IconFrameWidth, runSheet.height),
                    new Vector2(.5f, .5f), beast.IconFrameWidth, 0, SpriteMeshType.FullRect);
                if (sprite != null) sprite.name = $"{beast.DisplayName}_CompanionAssault_Icon";
            }
            else if (iconId == HealerHealingWaveSkill)
            {
                Sprite[] radiantFrames = Resources.LoadAll<Sprite>("BattleSkillEffects/RadiantHeal");
                System.Array.Sort(radiantFrames, (left, right) => string.CompareOrdinal(left.name, right.name));
                sprite = radiantFrames.Length == 0 ? null : radiantFrames[Mathf.Min(7, radiantFrames.Length - 1)];
            }
            else if (iconId == HealerCleanseSkill)
            {
                sprite = BattleCleanseVisuals.LoadSkillIcon();
            }
            else if (iconId == MageFireballSkill || iconId == Burn)
            {
                // 전체 15프레임 중 폭발이 가장 큰 한 장만 UI 아이콘으로 사용합니다. 전투 VFX는 별도로
                // 15장을 순서대로 재생하므로 고정 버튼 그림과 실제 폭발 Animation이 서로 섞이지 않습니다.
                sprite = BattleFireballVisuals.LoadSkillIcon();
            }
            else if (iconId == MageThunderboltSkill)
            {
                // 14장 전투 VFX 가운데 Peak index 1 한 장만 버튼에 고정합니다. 버튼 Sprite가 애니메이션
                // 프레임 배열과 섞이지 않아 메뉴를 열었다고 전투용 프레임 재생 상태가 변하지 않습니다.
                sprite = BattleThunderboltVisuals.LoadSkillIcon();
            }
            else if (iconId == Poison)
            {
                // Venom Ward 16장 중 녹색 고리가 가장 조밀한 index 6을 고정 아이콘으로 사용합니다.
                // 독 틱의 Acid Splash 재생과 분리해 HUD가 애니메이션처럼 깜박이지 않게 합니다.
                sprite = BattlePoisonVisuals.LoadStatusIcon();
            }
            else
            {
                sprite = Resources.Load<Sprite>(resourcePath);
            }
            Cache[iconId] = sprite;
            return sprite;
        }

        /// <summary>
        /// 화면에 표시되는 남은 턴 값만 보고 모래시계 단계를 고릅니다.
        /// 예를 들어 총 3턴이면 3은 막 시작한 top, 2는 진행 중인 기본 모양, 1은 다음 감소 때
        /// 사라지는 bottom입니다. 여기서는 쿨타임을 감소시키지 않으므로 전투 계산과 UI 표현이 분리됩니다.
        /// </summary>
        public static string GetCooldownIconId(int remainingTurns, int totalTurns)
        {
            if (remainingTurns <= 1) return CooldownEnd;
            if (totalTurns > 0 && remainingTurns >= totalTurns) return CooldownStart;
            return CooldownProgress;
        }
    }
}
