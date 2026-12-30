using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ProjectLimitless.Audio;
using ProjectLimitless.Core;
using ProjectLimitless.Monster;
using ProjectLimitless.UI;
using ProjectLimitless.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace ProjectLimitless.Battle
{
    /// <summary>
    /// Battle Scene의 사이드뷰 전장과 남색·금색 HUD를 구성합니다.
    /// 전투 규칙은 BattleCore에 그대로 두고 이 클래스는 Sprite, HUD, 대상 강조와 명령 입력만 담당합니다.
    /// </summary>
    public sealed partial class BattleSceneController : MonoBehaviour
    {
        private sealed class CombatantView
        {
            public Button HitArea;
            public RectTransform ActionRoot;
            public Image SpriteImage;
            public Vector2 PreferredSpriteSize;
            public Vector2 SlotOffset;
            public RectTransform NamePlate;
            public RectTransform StatusAnchor;
            public Sprite IdleSprite;
            public Image GroundMarker;
            public Image FocusCorners;
            public Image ActorGround;
            public Graphic TargetArrow;
            public Text TurnMarker;
            public bool UsesPlaceholderVisual;
            public MonsterSpriteSheetAnimation MonsterAnimation;
            public BattleCharacterSpriteAnimator CharacterAnimation;
            public int LastHp;
        }

        /// <summary>
        /// 상단 HP HUD에서 참가자 한 명을 표현합니다.
        /// 전장 위 Sprite와 목록 행을 Combatant 하나로 연결해 두므로, 피해를 받거나 키보드 포커스가
        /// 이동해도 별도의 전투 계산 없이 같은 참가자의 표시만 함께 갱신할 수 있습니다.
        /// </summary>
        private sealed class CombatantHpRow
        {
            public Image Background;
            public Image FocusArt;
            public Outline Border;
            public Text Name;
            public Text HpValue;
            public Image HpFill;
            public Image MpFill;
            public Text MpValue;
            public Text FallenStatus;
            public Image FallenIcon;
            public List<BattleHudStatusBadge> StatusBadges;
        }

        /// <summary>상단 HP 한 칸 안에서 작은 Sprite와 짧은 설명을 함께 보여 주는 고정 자리입니다.</summary>
        private sealed class BattleHudStatusBadge
        {
            public GameObject Root;
            public Image Icon;
            public Text Label;
        }

        private readonly List<Selectable> commandButtons = new List<Selectable>();
        private readonly Dictionary<Combatant, CombatantView> combatantViews = new Dictionary<Combatant, CombatantView>();
        private readonly Dictionary<Combatant, CombatantHpRow> combatantHpRows = new Dictionary<Combatant, CombatantHpRow>();
        private readonly Dictionary<Combatant, JobDefinition> combatantJobs = new Dictionary<Combatant, JobDefinition>();
        private readonly Dictionary<Combatant, BattleParticipantSetup> participantSetups = new Dictionary<Combatant, BattleParticipantSetup>();
        private readonly BattleSkillCooldowns skillCooldowns = new BattleSkillCooldowns();
        private readonly BattleFighterResourceRuntime fighterResources = new BattleFighterResourceRuntime();
        // 승인된 F2 Owl 전투만 B 정책을 사용합니다. 다른 전투에는 냉기 부여 정책을 켜지 않습니다.
        private readonly BattleStatusEffectRuntime statusEffects = new BattleStatusEffectRuntime(
            Main28Encounter ? new ColdStatusCandidateRules(ColdReapplicationRule.RejectWhileActive, null, false, true) :
            Main26WispEncounter ? new ColdStatusCandidateRules(ColdReapplicationRule.RejectWhileActive, null, false, frostbiteMaxHpPercent: 4) :
            IsOwlChillEncounter ? new ColdStatusCandidateRules(ColdReapplicationRule.RejectWhileActive, null, false, true) : null);
        private readonly BattleMonsterAbilityRuntime monsterAbilities = new BattleMonsterAbilityRuntime();
        private readonly BattleDungeonMonsterRuntime dungeonMonsters = new BattleDungeonMonsterRuntime();
        private readonly BattleChapter2MonsterRuntime chapter2Monsters = new BattleChapter2MonsterRuntime();
        private readonly BattleMain20BossRuntime main20Boss = new BattleMain20BossRuntime();
        private readonly Dictionary<Combatant, IReadOnlyList<BattleSkillDefinition>> equippedSkills = new Dictionary<Combatant, IReadOnlyList<BattleSkillDefinition>>();
        private readonly Dictionary<Combatant, Dictionary<string, int>> equippedSkillSlots = new Dictionary<Combatant, Dictionary<string, int>>();
        private readonly List<Button> skillMenuButtons = new List<Button>();
        private readonly Color navy = new Color(.018f, .03f, .06f, 1f);
        private readonly Color panel = new Color(.055f, .08f, .13f, .97f);
        private readonly Color gold = new Color(.88f, .7f, .32f, 1f);
        private readonly Color focusGold = new Color(1f, .86f, .48f, 1f);
        // 1280×720 기준으로 HP HUD 아래와 명령 패널 위에 확보한 상세 팝업 전용 세로 범위입니다.
        // CanvasScaler가 화면 비율에 맞춰 함께 확대·축소하므로 16:9 해상도에서도 같은 UI 관계를 유지합니다.
        private const float DetailAreaBottom = 171f;
        private const float DetailAreaTop = 491f;
        private Formation allies;
        private Formation enemies;
        private TurnOrderQueue turnOrder;
        private Combatant currentActor;
        private Text timelineText;
        private readonly List<Text> timelineUpcoming = new();
        private Text bossTelegraphText;
        private Text messageText;
        private Button attackButton;
        private Button skillButton;
        private Button itemButton;
        private Button defendButton;
        private Button fleeButton;
        private Button cancelButton;
        private Image skillMenuPanel;
        private Image itemMenuPanel;
        private readonly List<Button> itemMenuButtons = new List<Button>();
        private bool choosingItem;
        // 하위 메뉴에서 시작한 대상 선택·행동이 끝나기 전까지 기본 명령의 표시와 입력을 함께 막습니다.
        private bool commandMenuHidden;
        private bool targetSelectionReturnsToItemMenu;
        private bool choosingTarget;
        private bool canSelectDefeated;
        private bool choosingSkill;
        // 기본 공격 대상 취소는 명령으로, 정조준·치유처럼 스킬이 연 대상 취소는 스킬 목록으로 돌아갑니다.
        // 같은 대상 선택 UI를 쓰되 돌아갈 화면만 기억하면 향후 아군 버프·다른 단일 공격도 이 흐름을 재사용할 수 있습니다.
        private bool targetSelectionReturnsToSkillMenu;
        private bool battleEnded;
        private bool actionPlaying;
        private IReadOnlyList<Combatant> selectableTargets = Array.Empty<Combatant>();
        private Action<Combatant> targetSelectedAction;
        private BattleActionPresenter actionPresenter;
        private BattleSkillExecutor skillExecutor;
        private PathCombatTraitRuntime pathTraits;
        private string pendingPathFeedback = string.Empty;
        private Font battleFont;
        private RectTransform battleCanvasRect;
        private const float BattlefieldHeight = 374f;
        private Transform battlefieldTransform;
        private Transform hpHudTransform;
        private Image detailPopup;
        private Text detailPopupText;
        private Image detailFormation;
        private Image detailPetOwner;
        private Image detailHpTrack;
        private Image detailHpFill;
        private Text detailHpValue;
        private Text detailMpValue;
        private Image detailMpTrack;
        private Image detailMpFill;
        private Image detailPathIcon;
        private Image detailTraitIcon;
        private Image skillDetailPopup;
        private Image skillDetailIcon;
        private Text skillDetailText;
        private Combatant hoveredCombatant;
        private Combatant focusedCombatant;
        private Combatant detailCombatant;
        private BattleSkillDefinition hoveredSkill;
        private BattleSkillDefinition focusedSkill;

        private IEnumerable<Combatant> AllCombatants => allies.Members.Concat(enemies.Members);

        private void Awake()
        {
            CreateParticipants();
            pathTraits = new PathCombatTraitRuntime(participantSetups
                .Where(pair => !string.IsNullOrWhiteSpace(pair.Value.PathId))
                .Select(pair => new KeyValuePair<Combatant, string>(pair.Key, pair.Value.PathId)), AllCombatants);
            pathTraits.FeedbackOccurred += OnPathFeedbackOccurred;
            skillExecutor = new BattleSkillExecutor(skillCooldowns, statusEffects, fighterResources, pathTraits);
            skillExecutor.FollowupCue = PlayFollowupSkillClip;
            statusEffects.LifeSeedTickCue = () => PlayFollowupSkillClip("healer_life_seed_tick");
            statusEffects.DungeonBarrier = dungeonMonsters;
            statusEffects.Chapter2Monsters = chapter2Monsters;
            CreateEventSystem();
            CreateInterface();
            if (Main28Encounter) InitializeMain28();
            owlChillProductionEnabled = IsOwlChillEncounter;
            statusEffects.GuardianInterceptionOccurred += OnGuardianInterceptionOccurred;
            statusEffects.EquipmentResistanceOccurred += OnEquipmentResistance;
            turnOrder = new TurnOrderQueue();
            turnOrder.InitializeBattle(AllCombatants);
            turnOrder.Build(AllCombatants);
            if (turnOrder.HasAgilityTie) StartCoroutine(PlayTieBreakOpening());
            else AdvanceTurn();
        }

        private void OnDestroy()
        {
            if (Main28Encounter)
            {
                statusEffects.ColdStatusChanged -= HandleMain28ColdChange;
                DestroyMain28Frames();
            }
            statusEffects.ClearOverheat();
            statusEffects.ClearColdStatuses();
            ResetOwlFirstChillPattern();
            dungeonMonsters.Clear();
            statusEffects.GuardianInterceptionOccurred -= OnGuardianInterceptionOccurred;
            statusEffects.EquipmentResistanceOccurred -= OnEquipmentResistance;
            if (pathTraits != null) pathTraits.FeedbackOccurred -= OnPathFeedbackOccurred;
        }

        // sceneLoaded 기본곡 처리가 끝난 Start에서 실제 참가자의 Boss 여부로 최종 배정합니다.
        private void Start() => ProjectLimitless.Audio.BgmPlaybackService.Instance?.PlayBattleMusic(
            enemies.Members.Any(combatant => combatant.IsBoss));

        private void OnPathFeedbackOccurred(string message)
        {
            if (!string.IsNullOrWhiteSpace(message)) pendingPathFeedback = message;
        }

        /// <summary>
        /// 실제 민첩 동률이 있을 때만 전투 입력 전에 한 번 표시합니다. Tie Break는 이미 모든 실제
        /// Combatant 인스턴스에 배정되었으므로 연출 결과와 타임라인이 같은 순서를 읽습니다.
        /// </summary>
        private IEnumerator PlayTieBreakOpening()
        {
            actionPlaying = true;
            Image overlay = MakeImage(battleCanvasRect, "TieBreakOverlay", new Color(.02f, .035f, .07f, .94f));
            Stretch(overlay.rectTransform);
            Image panel = MakeImage(overlay.transform, "Panel", new Color(.07f, .13f, .22f, 1f));
            SetRect(panel.rectTransform, new Vector2(.5f, .5f), new Vector2(520, 300));
            ListButtonArt.Surface(panel, "SharedBagBankUI/Panel_Outer");
            Text title = MakeText(panel.transform, "Title", "우선순위 결정", battleFont, 28,
                new Vector2(.5f, .82f), new Vector2(440, 42));
            title.color = gold;
            title.fontStyle = FontStyle.Bold;
            Text body = MakeText(panel.transform, "Body", "민첩이 같습니다.\n먼저 행동할 대상을 결정합니다.",
                battleFont, 19, new Vector2(.5f, .63f), new Vector2(450, 62));
            Image dice = MakeImage(panel.transform, "DiceFace", new Color(.94f, .96f, 1f, 1f));
            SetRect(dice.rectTransform, new Vector2(.5f, .38f), new Vector2(76, 76));
            AddOutline(dice.gameObject, new Color(.25f, .32f, .42f, 1f), 2f);
            Text pips = MakeText(dice.transform, "Pips", "●", battleFont, 30,
                new Vector2(.5f, .5f), new Vector2(64, 64));
            pips.color = new Color(.07f, .1f, .16f, 1f);
            float elapsed = 0f;
            int shownFace = 0;
            float nextFaceChange = 0f;
            // System.Random은 UnityEngine.Random의 전투용 난수 상태를 소비하지 않는 별도 시각 RNG입니다.
            // 지역 변수이므로 Domain Reload를 끈 반복 Play에서도 이전 전투의 마지막 눈을 보관하지 않습니다.
            System.Random visualDiceRandom = new System.Random(Guid.NewGuid().GetHashCode());
            while (elapsed < 1.2f)
            {
                elapsed += Time.unscaledDeltaTime;
                // 화면의 1~6 눈은 짧은 대표 연출일 뿐입니다. 실제 우선순위는 이미 생성된 넓은 범위의
                // Tie Break 값을 계속 사용하므로, 표시 눈 때문에 판정 정밀도를 6단계로 낮추지 않습니다.
                if (elapsed >= nextFaceChange)
                {
                    shownFace = GetNextVisualDiceFace(visualDiceRandom, shownFace);
                    pips.text = GetDicePips(shownFace);
                    nextFaceChange += .09f;
                }
                dice.rectTransform.localScale = Vector3.one * (1f + Mathf.Sin(elapsed * 22f) * .06f);
                yield return null;
            }
            // 고정 순환의 시간 index를 마지막 눈으로 쓰면 매번 같은 값에서 끝납니다. 최종 눈도 별도로
            // 추첨하되 직전 눈만 피하고, 실제 Tie Break 값이나 행동 순서에는 전달하지 않습니다.
            shownFace = GetNextVisualDiceFace(visualDiceRandom, shownFace);
            pips.text = GetDicePips(shownFace);
            dice.rectTransform.localScale = Vector3.one;
            Combatant first = turnOrder.Upcoming.FirstOrDefault();
            body.text = first != null && first.Id == "player"
                ? $"{first.DisplayName}님이 먼저 시작합니다."
                : $"첫 행동: {first?.DisplayName}";
            yield return new WaitForSecondsRealtime(.8f);
            Destroy(overlay.gameObject);
            actionPlaying = false;
            AdvanceTurn();
        }

        private static string GetDicePips(int face)
        {
            // 별도 이미지 없이 기존 UI 요소를 조합해 1~6 눈을 확실히 구분합니다.
            switch (face)
            {
                case 1: return "    \n ● \n    ";
                case 2: return "●  \n   \n  ●";
                case 3: return "●  \n ● \n  ●";
                case 4: return "● ●\n   \n● ●";
                case 5: return "● ●\n ● \n● ●";
                default: return "● ●\n● ●\n● ●";
            }
        }

        private static int GetNextVisualDiceFace(System.Random random, int previousFace)
        {
            int face;
            do face = random.Next(1, 7);
            while (face == previousFace);
            return face;
        }

        private void Update()
        {
            PositionSkillDetailPopup();
            if (battleEnded || actionPlaying) return;
            // 같은 취소 흐름을 Esc와 패드 B가 사용합니다. 키보드가 없는 패드 환경도 취소할 수 있습니다.
            if (Keyboard.current?.escapeKey.wasPressedThisFrame != true && Gamepad.current?.buttonEast.wasPressedThisFrame != true) return;
            CancelCurrentSelection();
        }

        /// <summary>캐릭터 생성 정보와 전투 전용 3대3 Encounter 데이터를 실제 Formation 참가자로 변환합니다.</summary>
        private void CreateParticipants()
        {
            CharacterGrowthStats growth = CharacterGrowthCalculator.Calculate(GameSessionData.SelectedJobId, GameSessionData.Level);
            int agility = growth.Agility;
            string playerName = string.IsNullOrWhiteSpace(GameSessionData.PlayerName) ? "플레이어" : GameSessionData.PlayerName;
            int playerAttack = CharacterGrowthCalculator.CalculateAttack(GameSessionData.SelectedJobId, growth);

            allies = new Formation(BattleSide.Allies);
            enemies = new Formation(BattleSide.Enemies);
            MonsterDefinition[] monsterDefinitions = Resources.LoadAll<MonsterDefinition>("MonsterDefinitions");
            MonsterDefinition slime = monsterDefinitions.FirstOrDefault(item => item.MonsterId == "grass_slime");
            MonsterDefinition venomBee = monsterDefinitions.FirstOrDefault(item => item.MonsterId == "venom_bee");
            MonsterDefinition forestSpider = monsterDefinitions.FirstOrDefault(item => item.MonsterId == "forest_spider");
            MonsterDefinition venomSnake = monsterDefinitions.FirstOrDefault(item => item.MonsterId == "venom_snake");
            MonsterDefinition graveWight = monsterDefinitions.FirstOrDefault(item => item.MonsterId == "monster_grave_wight");
            MonsterDefinition echo = monsterDefinitions.FirstOrDefault(item => item.MonsterId == "monster_silent_echo");
            MonsterDefinition guardian = monsterDefinitions.FirstOrDefault(item => item.MonsterId == "monster_seal_guardian");
            MonsterDefinition warden = monsterDefinitions.FirstOrDefault(item => item.MonsterId == "monster_silent_warden");
            BattleEncounterSetup setup;
            if (Main28Encounter)
                setup = BattlePrototypeEncounterFactory.CreateMain28(playerName, GameSessionData.SelectedJobId,
                    GameSessionData.SelectedPlayerPathId, CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth),
                    playerAttack, agility, BattleEncounterContext.Monster);
            else if (Main27SentinelEncounter || Main26WispEncounter || Main24FrostOwlCandidate.IsEncounter || BattleEncounterContext.StableEncounterId == Chapter3Main25Flow.EncounterId)
                setup = BattlePrototypeEncounterFactory.CreateNorthStoryEncounter(playerName,
                    GameSessionData.SelectedJobId,GameSessionData.SelectedPlayerPathId,
                    CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId,growth),playerAttack,agility,
                    BattleEncounterContext.Monster);
            else if (BattleEncounterContext.StoryEncounterId?.StartsWith("ch4_", StringComparison.Ordinal) == true)
                setup = BattlePrototypeEncounterFactory.CreateChapter4Formation(playerName, GameSessionData.SelectedJobId,
                    GameSessionData.SelectedPlayerPathId, CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth),
                    playerAttack, agility, BattleEncounterContext.Spawn);
            else if (BattleEncounterContext.Spawn?.UseSpawnFormation == true)
                setup = BattlePrototypeEncounterFactory.CreateSpawnFormation(playerName, GameSessionData.SelectedJobId,
                    GameSessionData.SelectedPlayerPathId, CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth),
                    playerAttack, agility, BattleEncounterContext.Spawn);
            else if (BattleEncounterContext.StoryEncounterId == BattlePrototypeEncounterFactory.GraveWightOneValidationId
                || BattleEncounterContext.StoryEncounterId == BattlePrototypeEncounterFactory.GraveWightTwoValidationId)
                setup = BattlePrototypeEncounterFactory.CreateGraveWightValidation(
                    playerName, GameSessionData.SelectedJobId, GameSessionData.SelectedPlayerPathId,
                    CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth), playerAttack, agility,
                    graveWight, BattleEncounterContext.StoryEncounterId == BattlePrototypeEncounterFactory.GraveWightTwoValidationId ? 2 : 1);
            else if (BattleEncounterContext.StoryEncounterId == MainQuest03EncounterBridge.EncounterId)
                setup = BattlePrototypeEncounterFactory.CreateMain03TwoVsTwo(
                    playerName, GameSessionData.SelectedJobId, GameSessionData.SelectedPlayerPathId,
                    CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth), playerAttack, agility,
                    slime, venomBee);
            else if (BattleEncounterContext.StoryEncounterId == MainQuest04EncounterBridge.EncounterId)
                setup = BattlePrototypeEncounterFactory.CreateMain04ThreeVsThree(
                    playerName, GameSessionData.SelectedJobId, GameSessionData.SelectedPlayerPathId,
                    CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth), playerAttack, agility,
                    slime, venomBee);
            else if (BattleEncounterContext.StoryEncounterId == MainQuest07EncounterBridge.EncounterId)
                setup = BattlePrototypeEncounterFactory.CreateMain07ThreeVsThree(
                    playerName, GameSessionData.SelectedJobId, GameSessionData.SelectedPlayerPathId,
                    CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth), playerAttack, agility,
                    forestSpider, venomSnake);
            else if (BattleEncounterContext.Spawn != null && BattleEncounterContext.Spawn.SceneName == "Dungeon_01")
                setup = BattlePrototypeEncounterFactory.CreateDungeon01(
                    playerName, GameSessionData.SelectedJobId, GameSessionData.SelectedPlayerPathId,
                    CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth), playerAttack, agility,
                    graveWight, monsterDefinitions.FirstOrDefault(item => item.MonsterId == "monster_shade_bat"),
                    BattleEncounterContext.Spawn.SpawnId);
            else if (BattleEncounterContext.Spawn != null && BattleEncounterContext.Spawn.SceneName == "Dungeon_01_B2")
                setup = BattlePrototypeEncounterFactory.CreateDungeon01B2(
                    playerName, GameSessionData.SelectedJobId, GameSessionData.SelectedPlayerPathId,
                    CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth), playerAttack, agility,
                    graveWight, monsterDefinitions.FirstOrDefault(item => item.MonsterId == "monster_shade_bat"),
                    echo, guardian, warden, BattleEncounterContext.Spawn.SpawnId);
            else if (BattleEncounterContext.StoryEncounterId == ProjectLimitless.World.Chapter2Main20Flow.EncounterId)
                setup = BattlePrototypeEncounterFactory.CreateMain20(playerName, GameSessionData.SelectedJobId,
                    GameSessionData.SelectedPlayerPathId, CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth),
                    playerAttack, agility, BattleEncounterContext.Monster);
            // 고유 Main22 지정전투만 단독 서리들쥐로 연결합니다. 기존40PASS 프레임/행동 경로는 바꾸지 않습니다.
            else if (BattleEncounterContext.StoryEncounterId == ProjectLimitless.World.Chapter3Main22Flow.EncounterId)
                setup = BattlePrototypeEncounterFactory.CreateMain22(playerName, GameSessionData.SelectedJobId,
                    GameSessionData.SelectedPlayerPathId, CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth),
                    playerAttack, agility, BattleEncounterContext.Monster);
            // Main21의 고유 ID에만 승인된 두 기존 종을 사용합니다. 일반 Field10과 Main19는 아래 기존 분기로 유지합니다.
            else if (BattleEncounterContext.StoryEncounterId == ProjectLimitless.World.Chapter2Main21Flow.EncounterA
                || BattleEncounterContext.StoryEncounterId == ProjectLimitless.World.Chapter2Main21Flow.EncounterB)
                setup = BattlePrototypeEncounterFactory.CreateMain21(playerName, GameSessionData.SelectedJobId,
                    GameSessionData.SelectedPlayerPathId, CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth),
                    playerAttack, agility, BattleEncounterContext.StoryEncounterId, BattleEncounterContext.Monster,
                    monsterDefinitions.First(x => x.MonsterId == (BattleEncounterContext.StoryEncounterId ==
                        ProjectLimitless.World.Chapter2Main21Flow.EncounterA ? "ember_wraith" : "soot_hound")));
            // Main19는 지정 ID만 두 원본 종을 조합합니다. 일반 조우는 단독이며 이전 Field와 저장 파티는 보호합니다.
            else if (BattleEncounterContext.Spawn != null && BattleEncounterContext.Spawn.SceneName == ProjectLimitless.World.Chapter2Main19Flow.Field)
                setup = BattlePrototypeEncounterFactory.CreateField10(
                    playerName, GameSessionData.SelectedJobId, GameSessionData.SelectedPlayerPathId,
                    CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth), playerAttack, agility,
                    BattleEncounterContext.Monster, BattleEncounterContext.StoryEncounterId,
                    monsterDefinitions.First(x => x.MonsterId == "fissure_lizard"), monsterDefinitions.First(x => x.MonsterId == "ember_wraith"));
            // 새 Field09만 단독 편성을 연결하며 이전 Field 전투와 사용자의 저장 파티는 유지합니다.
            else if (BattleEncounterContext.Spawn != null && BattleEncounterContext.Spawn.SceneName == ProjectLimitless.World.Chapter2Main18Flow.Field)
                setup = BattlePrototypeEncounterFactory.CreateField09(
                    playerName, GameSessionData.SelectedJobId, GameSessionData.SelectedPlayerPathId,
                    CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth), playerAttack, agility,
                    BattleEncounterContext.Monster);
            // Main17 필수 전투는 기존 곡선의 단독 균열도마뱀입니다. 이전 Field07 조합과 사용자의 저장 파티를 보호합니다.
            else if (BattleEncounterContext.Spawn != null && BattleEncounterContext.Spawn.SceneName == ProjectLimitless.World.Chapter2Main17Flow.Field)
                setup = BattlePrototypeEncounterFactory.CreateField08(
                    playerName, GameSessionData.SelectedJobId, GameSessionData.SelectedPlayerPathId,
                    CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth), playerAttack, agility,
                    BattleEncounterContext.Monster);
            else if (BattleEncounterContext.Spawn != null && BattleEncounterContext.Spawn.SceneName == ProjectLimitless.World.Chapter2Main16Flow.Field)
                setup = BattlePrototypeEncounterFactory.CreateField07(
                    playerName, GameSessionData.SelectedJobId, GameSessionData.SelectedPlayerPathId,
                    CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth), playerAttack, agility,
                    BattleEncounterContext.Monster, BattleEncounterContext.Spawn.SpawnId,
                    monsterDefinitions.FirstOrDefault(item => item.MonsterId == "soot_hound"),
                    monsterDefinitions.FirstOrDefault(item => item.MonsterId == "heatwind_hawk"),
                    monsterDefinitions.FirstOrDefault(item => item.MonsterId == "fissure_lizard"),
                    monsterDefinitions.FirstOrDefault(item => item.MonsterId == "ember_beetle"));
            else if (BattleEncounterContext.Spawn != null && BattleEncounterContext.Spawn.SceneName == "Field_06_ScorchedTrail")
                setup = BattlePrototypeEncounterFactory.CreateField06(
                    playerName, GameSessionData.SelectedJobId, GameSessionData.SelectedPlayerPathId,
                    CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth), playerAttack, agility,
                    BattleEncounterContext.Monster, BattleEncounterContext.Spawn.SpawnId,
                    monsterDefinitions.FirstOrDefault(item => item.MonsterId == "soot_hound"),
                    monsterDefinitions.FirstOrDefault(item => item.MonsterId == "heatwind_hawk"),
                    monsterDefinitions.FirstOrDefault(item => item.MonsterId == "fissure_lizard"),
                    monsterDefinitions.FirstOrDefault(item => item.MonsterId == "ember_beetle"));
            else
                setup = BattlePrototypeEncounterFactory.CreateThreeVsThree(
                    playerName, GameSessionData.SelectedJobId, GameSessionData.SelectedPlayerPathId,
                    CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth), playerAttack, agility,
                    slime, venomBee, BattleEncounterContext.Monster);

            Dictionary<string, JobDefinition> jobs = Resources.LoadAll<JobDefinition>("JobDefinitions")
                .ToDictionary(item => item.JobId, StringComparer.Ordinal);
            foreach (BattleParticipantSetup participant in setup.Allies.Concat(setup.Enemies))
            {
                bool isSavedPlayer = participant.Id == PartyResourceService.PlayerCharacterId;
                CharacterGrowthStats participantGrowth = isSavedPlayer
                    ? growth : CharacterGrowthCalculator.Calculate(participant.JobId, 1);
                int maxMp = CharacterGrowthCalculator.CalculateMaxMp(participant.JobId, participantGrowth);
                bool sharpshooterBeast = participant.Side == BattleSide.Allies && participant.JobId == "sharpshooter";
                string beastId = sharpshooterBeast ? BeastCompanionService.GetEquippedId(participant.Id) : string.Empty;
                bool ally = participant.Side == BattleSide.Allies;
                int baseHp = ally ? EquipmentService.MaxHp(participant.Id, participant.MaxHp) : participant.MaxHp;
                int attack = ally ? EquipmentService.Attack(participant.Id, participant.Attack) : participant.Attack;
                int participantMaxHp = BeastCompanionService.GetEffectiveMaxHp(baseHp, beastId);
                int participantAgility = BeastCompanionService.GetEffectiveAgility(participant.Agility, beastId);
                if (ally && EquipmentService.Core(participant.Id) == "equip_core_haste") participantAgility += 2;
                // 기존 후보 정의의 ID/수치는 유지하고 승인된 실전 Owl 표시 이름만 정리합니다.
                string participantName = Main24FrostOwlCandidate.IsEncounter && Main24FrostOwlCandidate.IsDefinition(participant.MonsterDefinition)
                    ? "서리올빼미" : participant.DisplayName;
                Combatant combatant = new Combatant(participant.Id, participantName, participant.Side,
                    participant.Slot, participantMaxHp, attack, participantAgility,
                    participant.ActionPriority, participant.BasicRange, participant.IsPlayerControlled, participant.IsBoss,
                    CharacterGrowthCalculator.CalculateDefense(participant.JobId, participantGrowth),
                    CharacterGrowthCalculator.CalculateHealingPower(participant.JobId, participantGrowth),
                    maxMp,
                    CharacterGrowthCalculator.CalculateMpRecovery(participant.JobId, participantGrowth));
                if (participant.Side == BattleSide.Allies)
                {
                    // Combatant는 이번 Battle에서만 존재합니다. stable ID로 보존한 현재 HP/MP를 여기서
                    // 다시 적용해야 승리·도망·Scene 전환 뒤의 다음 전투가 무조건 풀피로 시작하지 않습니다.
                    PartyMemberResourceSnapshot resources = PartyResourceService.ResolveForBattle(
                        participant.Id, participantMaxHp, maxMp);
                    combatant.RestoreCurrentResources(resources.CurrentHp, resources.CurrentMp);
                }
                (participant.Side == BattleSide.Allies ? allies : enemies).Place(combatant);
                participantSetups.Add(combatant, participant);
                if (participant.MonsterDefinition?.MonsterId == BattleMain20BossRuntime.MonsterId)
                    main20Boss.Bind(combatant);
                else if (participant.IsBoss) dungeonMonsters.SetBoss(combatant);
                if (!string.IsNullOrEmpty(participant.JobId) && jobs.TryGetValue(participant.JobId, out JobDefinition participantJob))
                {
                    combatantJobs.Add(combatant, participantJob);
                    equippedSkills[combatant] = SkillLoadoutService.Snapshot(participant.Id, participantJob);
                    // 비어 있는 칸도 위치를 보존하여 관리 화면의6번칸이 전투에서도6번 위치에 나타납니다.
                    equippedSkillSlots[combatant] = SkillLoadoutService.GetSlots(participant.Id, participantJob)
                        .Select((id, slot) => new { id, slot }).Where(value => !string.IsNullOrEmpty(value.id))
                        .ToDictionary(value => value.id, value => value.slot, StringComparer.Ordinal);
                }
            }
        }
        private void CreateInterface()
        {
            CreateCameraIfMissing();
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            battleFont = font;
            GameObject canvasObject = new GameObject("BattleCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            battleCanvasRect = canvasObject.GetComponent<RectTransform>();
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1280, 720); scaler.matchWidthOrHeight = 0f;
            Image background = MakeImage(canvasObject.transform, "Background", navy); Stretch(background.rectTransform);

            Text title = MakeText(canvasObject.transform, "Title", "전투", font, 31, new Vector2(.075f, .941f), new Vector2(260, 42)); title.color = gold; title.fontStyle = FontStyle.Bold;
            if (ProjectLimitless.World.Main24FrostOwlCandidate.IsEncounter)
            {
                title.text="서리올빼미";
                title.rectTransform.anchorMin = title.rectTransform.anchorMax = new Vector2(.5f, .941f);
                title.fontSize=24;title.rectTransform.sizeDelta=new Vector2(1000,42);
            }
            CreateTimeline(canvasObject.transform, font);
            title.transform.SetAsLastSibling();
            Image battlefield = CreateBattlefield(canvasObject.transform);
            battlefieldTransform = battlefield.transform;
            bossTelegraphText = MakeText(battlefield.transform, "BossTelegraph", string.Empty, font, 20,
                new Vector2(.5f, .88f), new Vector2(680, 58));
            bossTelegraphText.color = focusGold;
            bossTelegraphText.fontStyle = FontStyle.Bold;
            bossTelegraphText.gameObject.SetActive(false);
            CreateFormationViews(battlefield.transform, canvasObject.transform, font, enemies);
            CreateFormationViews(battlefield.transform, canvasObject.transform, font, allies);
            CreateTopHpHud(canvasObject.transform, font);
            CreateDetailPopup(canvasObject.transform, font);
            CreateCommandPanel(canvasObject.transform, font);
            CreateSkillDetailPopup(canvasObject.transform, font);
        }

        private void CreateTimeline(Transform parent, Font font)
        {
            Image timelinePanel = MakeImage(parent, "TurnTimelinePanel", new Color(.035f, .055f, .09f, .98f)); SetRect(timelinePanel.rectTransform, new Vector2(.5f, .939f), new Vector2(1228, 60));
            BootstrapLoader.ApplySprite(timelinePanel, ListButtonArt.Get("SharedBagBankUI/Panel_Outer"));
            Sprite turnArrow = ApprovedRenewalArt.Instance?.BattleTurnArrow;
            if (turnArrow != null)
                MakeSpriteIcon(timelinePanel.transform, "CurrentTurnArtwork", turnArrow, new Vector2(.115f, .64f), new Vector2(27, 26));
            timelineText = MakeText(timelinePanel.transform, "Timeline", string.Empty, font, 18,
                new Vector2(.225f, .53f), new Vector2(205, 47));
            timelineText.alignment = TextAnchor.MiddleLeft;
            timelineText.supportRichText = true;
            var nextTitle = MakeText(timelinePanel.transform, "NextTurnTitle", "다음 행동 순서", font, 13,
                new Vector2(.405f, .78f), new Vector2(155, 18));
            nextTitle.alignment = TextAnchor.MiddleLeft;
            for (int i = 0; i < 7; i++)
            {
                var chip = MakeImage(timelinePanel.transform, "NextTurn_" + i, panel);
                SetRect(chip.rectTransform, new Vector2(.39f + i * .075f, .32f), new Vector2(84, 21));
                ListButtonArt.Surface(chip, "SkillListV2/Slot_Normal");
                chip.raycastTarget = false;
                var name = MakeText(chip.transform, "Name", string.Empty, font, 13,
                    Vector2.one * .5f, new Vector2(78, 20));
                name.resizeTextForBestFit = true;
                name.resizeTextMinSize = 9;
                name.resizeTextMaxSize = 13;
                timelineUpcoming.Add(name);
            }
        }

        /// <summary>확정 지역 배경을 전장 안에 표시하고, 미정 지역은 기존 임시 전장을 유지합니다.</summary>
        private Image CreateBattlefield(Transform parent)
        {
            // HP 정보는 바로 위의 전용 HUD가 맡습니다. 전장은 HUD 아래와 명령 패널 위에만 배치해
            // 참가자가 6명으로 늘어나도 HP 항목이 Sprite나 도발 표시 위에 그려지지 않게 합니다.
            Image battlefield = MakeImage(parent, "SideViewBattlefield", new Color(.045f, .08f, .12f, 1f)); SetRect(battlefield.rectTransform, new Vector2(.5f, .431f), new Vector2(BattleFormationLayout.FieldWidth, BattlefieldHeight)); AddOutline(battlefield.gameObject, new Color(.28f, .37f, .5f, 1f), 2);
            if (ProjectLimitless.World.Main24FrostOwlCandidate.IsEncounter)
            {
                // 새 후보의4:3 표시에서도 전장 테두리가 잘리지 않게 가로만 부모 폭에 맞춥니다.
                // 다른 전투의 배치·판정·Sprite 크기는 그대로 두고 이 후보 Canvas에만 적용합니다.
                battlefield.rectTransform.anchorMin=new Vector2(.04f,.46f);
                battlefield.rectTransform.anchorMax=new Vector2(.96f,.46f);
                battlefield.rectTransform.sizeDelta=new Vector2(0,320);
            }
            Image sky = MakeImage(battlefield.transform, "NightSky", new Color(.055f, .105f, .16f, 1f)); sky.rectTransform.anchorMin = new Vector2(0, .42f); sky.rectTransform.anchorMax = Vector2.one; sky.rectTransform.offsetMin = Vector2.zero; sky.rectTransform.offsetMax = Vector2.zero;
            Image distance = MakeImage(battlefield.transform, "DistantField", new Color(.075f, .13f, .16f, 1f)); distance.rectTransform.anchorMin = new Vector2(0, .3f); distance.rectTransform.anchorMax = new Vector2(1, .55f); distance.rectTransform.offsetMin = Vector2.zero; distance.rectTransform.offsetMax = Vector2.zero;
            Image ground = MakeImage(battlefield.transform, "BattleGround", new Color(.055f, .095f, .105f, 1f)); ground.rectTransform.anchorMin = Vector2.zero; ground.rectTransform.anchorMax = new Vector2(1, .42f); ground.rectTransform.offsetMin = Vector2.zero; ground.rectTransform.offsetMax = Vector2.zero;
            Image horizon = MakeImage(battlefield.transform, "GoldenHorizon", new Color(.65f, .5f, .22f, .7f)); horizon.rectTransform.anchorMin = new Vector2(0, .415f); horizon.rectTransform.anchorMax = new Vector2(1, .425f); horizon.rectTransform.offsetMin = Vector2.zero; horizon.rectTransform.offsetMax = Vector2.zero;
            // 승인 Chapter3만 독립 Catalog로 먼저 조회하고, 기존 Chapter1/2 우선순위는 그대로 유지합니다.
            BattleBackgroundCatalog chapter3 = Resources.Load<BattleBackgroundCatalog>("BattleBackgrounds/Chapter3");
            Sprite chapter3Backdrop = chapter3 != null ? chapter3.Find(BattleEncounterContext.FieldSceneName, BattleEncounterContext.StableEncounterId) : null;
            BattleBackgroundCatalog backgrounds = Resources.Load<BattleBackgroundCatalog>("BattleBackgrounds/Chapter1");
            BattleBackgroundCatalog chapter2 = Resources.Load<BattleBackgroundCatalog>("BattleBackgrounds/Chapter2");
            Sprite chapter2Backdrop = chapter2 != null ? chapter2.Find(BattleEncounterContext.FieldSceneName, BattleEncounterContext.StableEncounterId) : null;
            Sprite backdrop = chapter3Backdrop != null ? chapter3Backdrop : chapter2Backdrop != null ? chapter2Backdrop : backgrounds != null ? backgrounds.Find(BattleEncounterContext.FieldSceneName,
                BattleEncounterContext.StableEncounterId) : null;
            Sprite chapter4Backdrop = BattleBackgroundCatalog.FindChapter4(BattleEncounterContext.FieldSceneName,
                BattleEncounterContext.StableEncounterId);
            if (chapter4Backdrop != null) backdrop = chapter4Backdrop;
            if (Main28Encounter) backdrop = Resources.Load<Sprite>("Main28FrostTyrant/IceBackdrop");
            if (backdrop != null)
            {
                // 얕은 전장 패널에 Fit하면 배경이 중앙에만 좁게 보입니다. 기존 전체 화면 Background에
                // 원본 비율을 유지해 표시하고, HP·명령 패널은 기존 불투명 배경과 위치로 가독성을 유지합니다.
                sky.gameObject.SetActive(false); distance.gameObject.SetActive(false);
                ground.gameObject.SetActive(false); horizon.gameObject.SetActive(false);
                Image artwork = parent.Find("Background").GetComponent<Image>();
                artwork.color = Color.white;
                artwork.sprite = backdrop;
                artwork.preserveAspect = true;
                artwork.raycastTarget = false;
                battlefield.color = Color.clear;
                battlefield.GetComponent<Outline>().enabled = false;
            }
            Sprite frame = ApprovedRenewalArt.Instance?.BattleFrame;
            if (frame != null)
            {
                Image trim = MakeSpriteIcon(battlefield.transform, "ApprovedBattlefieldFrame", frame, Vector2.one * .5f, Vector2.zero);
                trim.preserveAspect = false;
                trim.color = Color.white;
                Stretch(trim.rectTransform);
            }
            MakeText(battlefield.transform, "EnemySide", "적군", Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"), 15, new Vector2(.06f, .94f), new Vector2(70, 24)).color = new Color(.78f, .82f, .88f, .8f);
            MakeText(battlefield.transform, "AllySide", "아군", Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"), 15, new Vector2(.94f, .94f), new Vector2(70, 24)).color = new Color(.78f, .82f, .88f, .8f);
            Font laneFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            for (int lane = 0; lane < 4; lane++)
            {
                float x = lane < 2 ? .12f + lane * .21f : .67f + (lane - 2) * .21f;
                Image badge = MakeImage(battlefield.transform, $"FormationLane_{lane}", new Color(.07f, .12f, .19f));
                Sprite badgeArt = ApprovedRenewalArt.Instance?.BattleFormationTag;
                if (badgeArt != null) BootstrapLoader.ApplySprite(badge, badgeArt);
                badge.raycastTarget = false;
                SetRect(badge.rectTransform, new Vector2(x, .94f), new Vector2(90, 23));
                MakeText(badge.transform, "Label", lane == 1 || lane == 2 ? "전열" : "후열",
                    laneFont, 13, Vector2.one * .5f, new Vector2(80, 21));
            }
            return battlefield;
        }

        private void CreateFormationViews(Transform battlefield, Transform canvas, Font font, Formation formation)
        {
            foreach (Combatant combatant in formation.Members)
            {
                Vector2 anchor = BattleFormationLayout.Anchor(combatant.Side, combatant.Slot.Row);
                CombatantView view = CreateCombatantView(battlefield, canvas, font, combatant, anchor);
                combatantViews.Add(combatant, view);
            }
            LayoutFormation(formation);
        }

        // 슬롯 번호가 같으면 양 진영과 전열/후열의 높이도 같습니다.
        // 가운데 슬롯만 가로로 엇갈리게 두어 원래 크기의 그림과 중앙 이름표가 겹치지 않게 합니다.
        private void LayoutFormation(Formation formation)
        {
            foreach (Combatant combatant in formation.Members)
            {
                CombatantView view = combatantViews[combatant];
                Vector2 actionOffset = view.ActionRoot.anchoredPosition;
                SetRect(view.ActionRoot, BattleFormationLayout.Anchor(combatant.Side, combatant.Slot.Row), new Vector2(110f, 144f));
                view.ActionRoot.anchoredPosition = BattleFormationLayout.Offset(combatant.Side, combatant.Slot) + actionOffset
                    - view.SlotOffset;
                view.SlotOffset = BattleFormationLayout.Offset(combatant.Side, combatant.Slot);

                Vector2 size = view.PreferredSpriteSize;
                // 일반 캐릭터는 승인 배율 그대로 표시합니다. 전장 높이를 초과하는 대형 원화만 별도 영역에 맞춥니다.
                const float largeArtHeight = 238f;
                bool oversized = size.y > largeArtHeight;
                if (oversized) size *= largeArtHeight / size.y;
                float fieldHeight = ((RectTransform)view.ActionRoot.parent).rect.height;
                float portraitY = oversized
                    ? Mathf.Min(0f, fieldHeight - 35f - view.SlotOffset.y - size.y * .5f)
                    : 0f;
                Vector2 middle = new Vector2(.5f, .5f);
                SetRect(view.SpriteImage.rectTransform, middle, size);
                SetRect(view.FocusCorners.rectTransform, middle, size);
                view.SpriteImage.rectTransform.anchoredPosition = new Vector2(0f, portraitY);
                view.FocusCorners.rectTransform.anchoredPosition = new Vector2(0f, portraitY);
                view.NamePlate.anchorMin = view.NamePlate.anchorMax = middle;
                view.NamePlate.anchoredPosition = new Vector2(0f, portraitY - size.y * .5f - 13f);
                view.StatusAnchor.anchorMin = view.StatusAnchor.anchorMax = middle;
                // 엇갈린 방향의 바깥쪽에 행동 표시를 붙여 바로 위/아래 슬롯 이름표와 분리합니다.
                float outward = Mathf.Sign(view.SlotOffset.x) * (size.x * .5f + 64f);
                bool outsideField = combatant.Slot.Row == FormationRow.Rear && combatant.Slot.Column != 1;
                view.StatusAnchor.anchoredPosition = new Vector2(outsideField ? -outward : outward,
                    portraitY + (outsideField ? 34f : 0f));
                view.GroundMarker.rectTransform.anchorMin = view.GroundMarker.rectTransform.anchorMax = middle;
                view.GroundMarker.rectTransform.anchoredPosition = new Vector2(0f, portraitY - size.y * .5f);
                view.ActorGround.rectTransform.anchorMin = view.ActorGround.rectTransform.anchorMax = middle;
                view.ActorGround.rectTransform.anchoredPosition = new Vector2(0f, portraitY - size.y * .5f);
                view.TargetArrow.rectTransform.anchoredPosition = new Vector2(-size.x * .5f - 10f, -size.y * .5f);
            }
        }

        private CombatantView CreateCombatantView(Transform battlefield, Transform canvas, Font font, Combatant combatant, Vector2 anchor)
        {
            GameObject hitObject = new GameObject($"Combatant_{combatant.Id}", typeof(Image), typeof(Button)); hitObject.transform.SetParent(battlefield, false); SetRect(hitObject.GetComponent<RectTransform>(), anchor, new Vector2(165, 150));
            Image hitImage = hitObject.GetComponent<Image>(); hitImage.color = new Color(1f, 1f, 1f, .001f);
            Button hitArea = hitObject.GetComponent<Button>(); hitArea.targetGraphic = hitImage; hitArea.interactable = false; hitArea.transition = Selectable.Transition.None; hitArea.onClick.AddListener(() => SelectTarget(combatant));

            // GroundMarker의 RectTransform은 대상 표시 기준으로 계속 보관하지만 평상시 Graphic은 숨깁니다.
            // 근거리 이동·Projectile·피격 연출은 ActionRoot/SpriteImage를 사용하므로 회색 발판을 없애도 좌표가 바뀌지 않습니다.
            Image marker = MakeImage(hitObject.transform, "GroundMarker", Color.clear);
            SetRect(marker.rectTransform, new Vector2(.5f, .12f), new Vector2(106, 8));
            BootstrapLoader.ApplySprite(marker, ApprovedRenewalArt.Instance?.BattleTargetGround);
            var actorGround = MakeSpriteIcon(hitObject.transform, "ActorGround",
                ApprovedRenewalArt.Instance?.BattleActorGround, new Vector2(.5f,.12f), new Vector2(90,6));
            actorGround.color = Color.white;
            actorGround.gameObject.SetActive(false);
            BattleParticipantSetup setup = participantSetups[combatant];
            MonsterDefinition visualDefinition = BattleVisualResolver.ResolveMonsterPresentation(setup.MonsterDefinition);
            Sprite sprite = setup.VisualType == BattleParticipantVisualType.Player ? BattleEncounterContext.PlayerBattleSprite
                : setup.VisualType == BattleParticipantVisualType.EncounterMonster
                    ? BattleVisualResolver.ResolveMonsterIdleSprite(visualDefinition, BattleEncounterContext.MonsterBattleSprite)
                    : null;
            bool placeholder = setup.VisualType == BattleParticipantVisualType.PrototypeCompanion;
            if (setup.Id == ProjectLimitless.World.Chapter2IntroFlow.SerinId)
            {
                // 임시 편성에도 공식 초상화를 보여 주며, 정식 동료 해금 상태는 바꾸지 않습니다.
                sprite = Resources.Load<Sprite>("Chapter2/Serin_Portrait");
                placeholder = sprite == null;
            }
            Image spriteImage = MakeImage(hitObject.transform, "CharacterSprite", placeholder ? new Color(.12f, .3f, .48f, 1f) : sprite == null ? Color.clear : Color.white);
            BattleCharacterSpriteAnimator characterAnimation = null;
            if (BattleCharacterSpriteAnimator.TryAttach(setup.Id, spriteImage, out characterAnimation, out Sprite characterIdleSprite))
            {
                sprite = characterIdleSprite;
                placeholder = false;
                spriteImage.color = Color.white;
            }
            if (setup.VisualType == BattleParticipantVisualType.Player)
                BattleCharacterSpriteAnimator.TryAttachPlayer(GameSessionData.SelectedAppearanceId, spriteImage, sprite, out characterAnimation);
            spriteImage.sprite = sprite;
            spriteImage.preserveAspect = true;
            // Sprite를 HitArea 중앙보다 조금 아래에 두어 위쪽 StatusAnchor와 시각적으로 분리합니다.
            Vector2 displaySize = characterAnimation != null && setup.VisualType != BattleParticipantVisualType.Player ? new Vector2(145, 145) : placeholder ? new Vector2(82, 104) : combatant.Side == BattleSide.Allies
                ? new Vector2(112, 126) : new Vector2(136, 112);
            if (visualDefinition != null && visualDefinition.UsesSpriteSheetAnimation)
                displaySize *= visualDefinition.VisualScale;
            SetRect(spriteImage.rectTransform, new Vector2(.5f, .45f), displaySize);
            MonsterSpriteSheetAnimation monsterAnimation = null;
            if (visualDefinition != null && visualDefinition.UsesSpriteSheetAnimation)
            {
                monsterAnimation = spriteImage.gameObject.AddComponent<MonsterSpriteSheetAnimation>();
                monsterAnimation.Configure(spriteImage, visualDefinition);
                // 적은 화면 왼쪽에서 오른쪽의 아군을 바라봅니다. Pilot Bee 원본이 우향이므로 그대로 두고,
                // 반대 방향 원본인 새 몬스터만 X축을 런타임에 뒤집어 별도 PNG를 만들지 않습니다.
                float direction = visualDefinition.SourceFacesRight ? 1f : -1f;
                spriteImage.rectTransform.localScale = new Vector3(direction, 1f, 1f);
            }
            if (placeholder)
            {
                AddOutline(spriteImage.gameObject, gold, 2);
                Text initial = MakeText(spriteImage.transform, "PrototypeInitial", setup.PlaceholderLabel, font, 34, Vector2.one * .5f, new Vector2(72, 72));
                initial.color = focusGold;
                initial.fontStyle = FontStyle.Bold;
            }
            // 대상 화살표는 넓은 HitArea나 상태 표시판이 아니라 SpriteImage의 자식입니다.
            // 부모 Sprite의 가로 중앙(anchor x = 0.5)과 위쪽(anchor y = 1)을 기준으로 삼기 때문에
            // 전열/후열이나 Sprite 크기가 달라도 선택 대상의 실제 표시 영역 중앙 위에 정확히 따라갑니다.
            Sprite arrowArt = ApprovedRenewalArt.Instance?.BattleTargetArrow;
            Graphic targetArrow = arrowArt != null
                ? MakeSpriteIcon(spriteImage.transform, "TargetArrow", arrowArt, new Vector2(.5f, 1f), new Vector2(34, 27))
                : MakeText(spriteImage.transform, "TargetArrow", "▼", font, 25, new Vector2(.5f, 1f), new Vector2(34, 30));
            targetArrow.rectTransform.anchoredPosition = new Vector2(0f, 13f);
            targetArrow.color = arrowArt != null ? Color.white : focusGold;
            targetArrow.gameObject.SetActive(false);

            // 전장 주변에는 꼭 필요한 행동 중 표시만 남깁니다. 도발·방어·재사용 정보는 상단 HP HUD가
            // 담당하므로 Sprite를 가리지 않고, 상세 수치는 Hover/포커스 팝업에서 다시 확인할 수 있습니다.
            GameObject statusAnchorObject = new GameObject("StatusAnchor", typeof(RectTransform));
            statusAnchorObject.transform.SetParent(hitObject.transform, false);
            RectTransform statusAnchor = statusAnchorObject.GetComponent<RectTransform>();
            SetRect(statusAnchor, new Vector2(.5f, .98f), new Vector2(150, 24));
            Text turnMarker = MakeText(statusAnchor, "TurnMarker", "◆ 행동 중", font, 13,
                new Vector2(.5f, .5f), new Vector2(126, 18));
            turnMarker.color = gold;
            turnMarker.fontStyle = FontStyle.Bold;
            turnMarker.gameObject.SetActive(false);

            var namePlate = MakeImage(hitObject.transform, "CombatantName", new Color(.05f, .09f, .15f));
            Sprite nameArt = ApprovedRenewalArt.Instance?.BattleNameTag;
            if (nameArt != null) BootstrapLoader.ApplySprite(namePlate, nameArt);
            namePlate.raycastTarget = false;
            SetRect(namePlate.rectTransform, new Vector2(.5f, .02f), new Vector2(138, 20));
            MakeText(namePlate.transform, "Label", combatant.DisplayName, font, 12,
                Vector2.one * .5f, new Vector2(132, 18));

            EventTrigger trigger = hitObject.AddComponent<EventTrigger>();
            AddTrigger(trigger, EventTriggerType.PointerEnter, _ => OnCombatantPointerEnter(combatant));
            AddTrigger(trigger, EventTriggerType.PointerExit, _ => OnCombatantPointerExit(combatant));
            AddTrigger(trigger, EventTriggerType.Select, _ => OnCombatantFocused(combatant));
            AddTrigger(trigger, EventTriggerType.Deselect, _ => OnCombatantFocusLost(combatant));

            // 공용 시트 재생기는 Configure 시점에 첫 Idle 프레임을 넣으므로, 최초 지역 변수보다
            // 실제 Image에 표시된 프레임을 복귀 기준으로 보관해야 Attack 뒤 그림이 비지 않습니다.
            var corners = MakeSpriteIcon(hitObject.transform, "TargetFocusCorners",
                ApprovedRenewalArt.Instance?.BattleFocusCorners, new Vector2(.5f,.45f), displaySize);
            corners.color = Color.white;
            corners.gameObject.SetActive(false);
            CombatantView view = new CombatantView { HitArea = hitArea, ActionRoot = hitObject.GetComponent<RectTransform>(), SpriteImage = spriteImage, PreferredSpriteSize = displaySize, NamePlate = namePlate.rectTransform, StatusAnchor = statusAnchor, IdleSprite = spriteImage.sprite, GroundMarker = marker, FocusCorners = corners, ActorGround = actorGround, TargetArrow = targetArrow, TurnMarker = turnMarker, UsesPlaceholderVisual = placeholder, MonsterAnimation = monsterAnimation, CharacterAnimation = characterAnimation, LastHp = combatant.CurrentHp };
            if (combatant == main20Boss.Boss && monsterAnimation != null)
            {
                var overlay = spriteImage.gameObject.AddComponent<Main20PhaseOverlay>();
                overlay.Configure(monsterAnimation, spriteImage);
                main20Boss.PhaseChanged += () => {
                    overlay.PhaseTwo = true;
                    // 피해 메시지가 이어져도 전환 지문은 Boss HUD에 남습니다. 턴/입력/Queue를 멈추지 않습니다.
                    main20PhaseDirection = ProjectLimitless.World.Main20DialogueCatalog.PhaseDirection.Message;
                    RefreshCombatantViews(null);
                    messageText.text = ProjectLimitless.World.Main20DialogueCatalog.PhaseDirection.Message;
                };
            }
            return view;
        }

        /// <summary>
        /// 타임라인과 전장 사이에 HP만 담당하는 상단 HUD를 만듭니다.
        /// HP HUD와 전장의 부모를 분리하면 어느 진영의 참가자가 늘어나도 목록이 캐릭터 상태표시를 침범하지 않습니다.
        /// </summary>
        private void CreateTopHpHud(Transform canvas, Font font)
        {
            Image hpHud = MakeImage(canvas, "TopHpHud", new Color(.025f, .045f, .075f, .97f));
            hpHudTransform = hpHud.transform;
            SetRect(hpHud.rectTransform, new Vector2(.5f, .785f), new Vector2(1228, 125));
            ListButtonArt.Surface(hpHud, "SharedBagBankUI/Panel_Outer");

            CreateHpRoster(hpHud.transform, font, enemies, 6, 2, "적군 · HP");
            CreateHpRoster(hpHud.transform, font, allies, 3, 1, "아군 · HP / MP");
        }

        /// <summary>
        /// 한 진영의 참가자를 상단 HUD의 가로 격자에 배치합니다.
        /// index를 열 수(3)로 나눈 나머지는 가로 위치, 몫은 세로 줄이 됩니다.
        /// 적군은 두 열, 아군은 한 열에 최대 세 줄로 배치합니다.
        /// Formation은 읽기만 하므로 이 표시 순서와 크기는 N대N 전투 판정에 영향을 주지 않습니다.
        /// </summary>
        private void CreateHpRoster(Transform hpHud, Font font, Formation formation, int maximumItems,
            int columnsPerRow, string title)
        {
            List<Combatant> members = formation.Members.Take(maximumItems).ToList();
            if (members.Count == 0) return;

            bool enemy = formation.Side == BattleSide.Enemies;
            const float firstRowY = .72f;
            const float rowStep = .245f;
            if (hpHud.Find($"{formation.Side}Title") == null)
            {
                Text rosterTitle = MakeText(hpHud, $"{formation.Side}Title", title, font, 13,
                    new Vector2(enemy ? .127f : .628f, .932f), new Vector2(275, 19));
                rosterTitle.fontStyle = FontStyle.Bold;
                rosterTitle.alignment = TextAnchor.MiddleLeft;
            }

            for (int index = 0; index < members.Count; index++)
            {
                Combatant combatant = members[index];
                if (combatantHpRows.ContainsKey(combatant)) continue;
                int column = index % columnsPerRow;
                int rowIndex = index / columnsPerRow;
                float x = enemy ? .122f + column * .228f : .755f;
                float width = enemy ? 272 : 562;
                float y = firstRowY - rowIndex * rowStep;
                Image row = MakeImage(hpHud, $"HpRow_{combatant.Id}", new Color(.055f, .08f, .13f, .96f));
                SetRect(row.rectTransform, new Vector2(x, y), new Vector2(width, 29));
                ListButtonArt.Surface(row, "SkillListV2/Slot_Normal");
                Outline border = AddOutline(row.gameObject, new Color(.39f, .44f, .52f, 1f), 1);
                var art = ApprovedRenewalArt.Instance;
                var focusArt = MakeSpriteIcon(row.transform, "ApprovedSlotFocus", art?.BattleSlotFocus, Vector2.one * .5f, new Vector2(width, 29));
                focusArt.preserveAspect = false;
                focusArt.color = Color.white;
                focusArt.enabled = false;
                bool showMp = !enemy && combatant.UsesMp;
                float nameX = showMp ? .165f : .27f;
                var nameTag = MakeSpriteIcon(row.transform, "ApprovedNameTag", art?.BattleNameTag, new Vector2(nameX,.68f), new Vector2(142,17));
                nameTag.preserveAspect = false;
                nameTag.color = Color.white;
                Text name = MakeText(row.transform, "Name", combatant.DisplayName, font, 13,
                    new Vector2(nameX, .68f), new Vector2(140, 17));
                name.fontStyle = FontStyle.Bold;
                Image hpBackground = MakeImage(row.transform, "HpBarBackground", new Color(.08f, .1f, .13f, 1f));
                SetRect(hpBackground.rectTransform, new Vector2(showMp ? .405f : .64f, .68f), new Vector2(enemy ? 88 : showMp ? 86 : 176, 8));
                BootstrapLoader.ApplySprite(hpBackground, ApprovedRenewalArt.Instance?.BattleResourceTrack);
                AddOutline(hpBackground.gameObject, new Color(.25f, .3f, .38f, 1f), 1);
                Image hpFill = MakeImage(hpBackground.transform, "HpFill", new Color(.25f, .72f, .46f, 1f));
                BootstrapLoader.ApplySprite(hpFill, ApprovedRenewalArt.Instance?.BattleHpNormal);
                Stretch(hpFill.rectTransform);
                // 자원을 색으로만 구분하지 않도록 두 게이지 옆에 이름과 현재/최대 수치를 표시합니다.
                Text hpValue = MakeText(row.transform, "HpValue", string.Empty, font, 12,
                    new Vector2(showMp ? .565f : .88f, .68f), new Vector2(showMp ? 84 : 62, 16));
                hpValue.alignment = TextAnchor.MiddleRight;
                Image mpFill = null;
                Text mpValue = null;
                if (showMp)
                {
                    Image mpTrack = MakeImage(row.transform, "MpBarBackground", new Color(.08f, .1f, .13f));
                    SetRect(mpTrack.rectTransform, new Vector2(.735f, .68f), new Vector2(72, 8));
                    if (art?.BattleResourceTrack != null) BootstrapLoader.ApplySprite(mpTrack, art.BattleResourceTrack);
                    mpFill = MakeImage(mpTrack.transform, "MpFill", new Color(.4f, .66f, 1f));
                    if (art?.BattleMpFill != null) BootstrapLoader.ApplySprite(mpFill, art.BattleMpFill);
                    Stretch(mpFill.rectTransform);
                    mpValue = MakeText(row.transform, "MpValue", string.Empty, font, 12,
                        new Vector2(.897f, .68f), new Vector2(88, 16));
                    mpValue.alignment = TextAnchor.MiddleRight;
                }
                Text fallenStatus = MakeText(row.transform, "FallenStatus", string.Empty, font, 10,
                     new Vector2(.5f, .19f), new Vector2(274, 13));
                fallenStatus.color = focusGold;
                fallenStatus.fontStyle = FontStyle.Bold;
                var fallenIcon = MakeSpriteIcon(fallenStatus.transform, "FallenIcon",
                    BattleUiIconCatalog.Load(BattleUiIconCatalog.Incapacitated), Vector2.one * .5f, Vector2.one * 12);
                fallenIcon.color = Color.white;
                fallenStatus.gameObject.SetActive(false);
                combatantHpRows.Add(combatant, new CombatantHpRow
                {
                    Background = row,
                    FocusArt = focusArt,
                    Border = border,
                    Name = name,
                    HpFill = hpFill,
                    MpFill = mpFill,
                    MpValue = mpValue,
                    HpValue = hpValue,
                    FallenStatus = fallenStatus,
                    FallenIcon = fallenIcon,
                    StatusBadges = CreateStatusBadgeSlots(row.transform, font)
                });
            }
            if (statusHudExpanded) ReflowExpandedStatusHud();
        }

        /// <summary>
        /// 상태는 최대 다섯 칸을 미리 만들어 두고 필요한 칸만 켭니다. 매 갱신마다 오브젝트를 만들고 지우지 않아
        /// 화면 깜박임을 피하며, 도발·방어·행동·재사용이 한 줄 안에서 서로 밀어내지 않게 합니다.
        /// 상단 HUD는 즉시 판단할 요약이고 상세 팝업은 정확한 수치와 설명을 담당하므로 둘의 역할도 유지됩니다.
        /// </summary>
        private List<BattleHudStatusBadge> CreateStatusBadgeSlots(Transform parent, Font font)
        {
            List<BattleHudStatusBadge> badges = new List<BattleHudStatusBadge>();
            for (int index = 0; index < 5; index++)
            {
                GameObject root = new GameObject($"StatusBadge_{index}", typeof(RectTransform));
                root.transform.SetParent(parent, false);
                SetRect(root.GetComponent<RectTransform>(), new Vector2(.12f + index * .19f, .19f), new Vector2(56, 13));
                Image icon = MakeSpriteIcon(root.transform, "Icon", null, new Vector2(.11f, .5f), new Vector2(12, 12));
                Text label = MakeText(root.transform, "Label", string.Empty, font, 10,
                    new Vector2(.62f, .5f), new Vector2(50, 13));
                label.color = focusGold;
                label.fontStyle = FontStyle.Bold;
                label.alignment = TextAnchor.MiddleLeft;
                label.resizeTextForBestFit = true;
                label.resizeTextMinSize = 8;
                label.resizeTextMaxSize = 10;
                root.SetActive(false);
                badges.Add(new BattleHudStatusBadge { Root = root, Icon = icon, Label = label });
            }
            return badges;
        }

        /// <summary>모든 참가자가 공유하는 상세 상태 팝업을 하나만 생성합니다.</summary>
        private void CreateDetailPopup(Transform canvas, Font font)
        {
            detailPopup = MakeImage(canvas, "CombatantDetailPopup", new Color(.035f, .06f, .1f, .98f));
            SetRect(detailPopup.rectTransform, Vector2.one * .5f, new Vector2(310, 140));
            ListButtonArt.Surface(detailPopup, "SkillListV2/Panel_Detail");
            var art = ApprovedRenewalArt.Instance;
            detailFormation = MakeSpriteIcon(detailPopup.transform, "FormationTag", art?.BattleFormationTag, new Vector2(.23f,.88f), new Vector2(94,25));
            detailPetOwner = MakeSpriteIcon(detailPopup.transform, "PetOwnerTag", art?.BattlePetOwnerTag, new Vector2(.47f,.11f), new Vector2(182,23));
            (detailHpTrack, detailHpFill, detailHpValue) = CreateDetailResource(font, "Hp",
                art?.BattleResourceTrack, art?.BattleHpNormal, -56f);
            (detailMpTrack, detailMpFill, detailMpValue) = CreateDetailResource(font, "Mp",
                art?.BattleResourceTrack, art?.BattleMpFill, -90f);
            SetRect(detailFormation.rectTransform, new Vector2(.22f, 1f), new Vector2(94, 25));
            detailFormation.rectTransform.anchoredPosition = new Vector2(0f, -19f);
            detailFormation.color = detailPetOwner.color = Color.white;
            MakeText(detailFormation.transform, "FormationText", string.Empty, font, 13, Vector2.one * .5f, new Vector2(94,25));
            MakeText(detailPetOwner.transform, "PetOwnerText", string.Empty, font, 12, Vector2.one * .5f, new Vector2(176,23));
            detailPopupText = MakeText(detailPopup.transform, "DetailText", string.Empty, font, 16,
                new Vector2(.44f, .5f), new Vector2(238, 118));
            detailPopupText.alignment = TextAnchor.MiddleLeft;
            detailPopupText.lineSpacing = 1.15f;
            detailPathIcon = MakeImage(detailPopup.transform, "PathSymbol", Color.clear);
            SetRect(detailPathIcon.rectTransform, new Vector2(.84f, .82f), new Vector2(42, 42));
            detailPathIcon.preserveAspect = true;
            detailTraitIcon = MakeImage(detailPopup.transform, "TraitIcon", Color.clear);
            SetRect(detailTraitIcon.rectTransform, new Vector2(.84f, .52f), new Vector2(30, 30));
            detailTraitIcon.preserveAspect = true;
            detailPopup.gameObject.SetActive(false);
        }

        private void OnCombatantPointerEnter(Combatant combatant)
        {
            hoveredCombatant = combatant;
            RefreshDetailPopupPreference();
        }

        private void OnCombatantPointerExit(Combatant combatant)
        {
            if (hoveredCombatant == combatant) hoveredCombatant = null;
            RefreshDetailPopupPreference();
        }

        private void OnCombatantFocused(Combatant combatant)
        {
            focusedCombatant = combatant;
            if (combatantViews.TryGetValue(combatant, out CombatantView view))
            {
                bool target = choosingTarget && view.HitArea.interactable;
                view.TargetArrow.gameObject.SetActive(target);
                view.FocusCorners.gameObject.SetActive(target && view.FocusCorners.sprite != null);
            }
            RefreshDetailPopupPreference();
        }

        private void OnCombatantFocusLost(Combatant combatant)
        {
            if (focusedCombatant == combatant) focusedCombatant = null;
            if (combatantViews.TryGetValue(combatant, out CombatantView view))
            {
                view.TargetArrow.gameObject.SetActive(false);
                view.FocusCorners.gameObject.SetActive(false);
            }
            RefreshDetailPopupPreference();
        }

        /// <summary>키보드 포커스를 Hover보다 우선하여 동시에 하나의 팝업만 표시합니다.</summary>
        private void RefreshDetailPopupPreference()
        {
            // Hover 이벤트는 마우스가 HUD 위에 남아 있으면 연출 중에도 다시 전달될 수 있습니다. 이때 단순히
            // 팝업만 숨기면 다음 화면 갱신에서 이전 대상을 다시 열 수 있으므로 포커스 정보까지 함께 비웁니다.
            if (actionPlaying)
            {
                HideCombatantDetailPopupForAction();
                return;
            }

            Combatant preferred = focusedCombatant ?? hoveredCombatant;
            RefreshHpRowHighlights(preferred);
            if (preferred == null)
            {
                detailCombatant = null;
                if (detailPopup != null) detailPopup.gameObject.SetActive(false);
                return;
            }
            ShowDetailPopup(preferred);
        }

        /// <summary>
        /// 캐릭터 Hover보다 키보드/대상 선택 포커스를 우선하는 기존 규칙을 HP 목록에도 적용합니다.
        /// 색상만 바꾸지 않고 밝은 테두리와 배경을 함께 바꿔 현재 행을 알아보기 쉽게 합니다.
        /// </summary>
        private void RefreshHpRowHighlights(Combatant preferred)
        {
            foreach (KeyValuePair<Combatant, CombatantHpRow> pair in combatantHpRows)
            {
                bool highlighted = pair.Key == preferred;
                // 대상 입력 중과 일반 정보 조회의 포커스 모양을 구분합니다.
                var art = ApprovedRenewalArt.Instance;
                pair.Value.FocusArt.sprite = combatantViews.TryGetValue(pair.Key, out CombatantView view) && view.FocusCorners.gameObject.activeSelf
                    ? art?.BattleSlotSelectedFocus : art?.BattleSlotFocus;
                pair.Value.FocusArt.gameObject.SetActive(highlighted && pair.Value.FocusArt.sprite != null);
                pair.Value.FocusArt.enabled = true;
                pair.Value.Background.color = highlighted
                    ? new Color(.14f, .23f, .34f, 1f)
                    : new Color(.055f, .08f, .13f, .96f);
                pair.Value.Border.effectColor = highlighted ? focusGold : new Color(.2f, .27f, .36f, 1f);
                pair.Value.Border.effectDistance = highlighted ? new Vector2(2f, -2f) : new Vector2(1f, -1f);
            }
        }

        // 상세창이 상태 설명 길이에 따라 늘어나도 두 자원 줄의 위치는 상단에 고정합니다.
        private (Image Track, Image Fill, Text Value) CreateDetailResource(Font font, string resource,
            Sprite trackSprite, Sprite fillSprite, float topOffset)
        {
            Image track = MakeImage(detailPopup.transform, resource + "Track", new Color(.08f, .12f, .18f, 1f));
            // 오른쪽 길·특성 아이콘 열은 자원 막대가 침범하지 않도록 여백을 확보합니다.
            SetRect(track.rectTransform, new Vector2(.455f, 1f), new Vector2(208, 7));
            track.rectTransform.anchoredPosition = new Vector2(0f, topOffset);
            track.raycastTarget = false;
            if (trackSprite != null) BootstrapLoader.ApplySprite(track, trackSprite);
            Image fill = MakeImage(track.transform, resource + "Fill",
                resource == "Hp" ? new Color(.36f, .82f, .46f) : new Color(.4f, .66f, 1f));
            if (fillSprite != null) BootstrapLoader.ApplySprite(fill, fillSprite);
            fill.raycastTarget = false;
            fill.rectTransform.anchorMin = Vector2.zero;
            fill.rectTransform.anchorMax = Vector2.one;
            fill.rectTransform.offsetMin = fill.rectTransform.offsetMax = Vector2.zero;
            Text value = MakeText(track.transform, resource + "Value", string.Empty, font, 13,
                new Vector2(0f, .5f), new Vector2(122, 19));
            value.rectTransform.anchoredPosition = new Vector2(61f, 13f);
            value.alignment = TextAnchor.MiddleLeft;
            value.raycastTarget = false;
            return (track, fill, value);
        }

        private void ShowDetailPopup(Combatant combatant)
        {
            // 실제 공격·회복·Projectile·VFX를 보는 동안에는 정보창이 연출을 덮지 않게 합니다.
            // 이벤트 경로를 놓치더라도 마지막 표시 함수에서 한 번 더 막아 연출 중 재오픈을 방지합니다.
            if (actionPlaying || detailPopup == null || detailPopupText == null ||
                !combatantViews.TryGetValue(combatant, out CombatantView view)) return;
            combatantJobs.TryGetValue(combatant, out JobDefinition job);
            participantSetups.TryGetValue(combatant, out BattleParticipantSetup setup);
            PlayerPathDefinition path = PathPresentationResolver.Find(setup?.PathId);
            BattleCombatantStatusViewModel model = BattleCombatantStatusViewModelFactory.Create(
                combatant, job, setup, skillCooldowns, fighterResources, statusEffects, pathTraits);
            detailCombatant = combatant;
            List<string> detailLines = model.DetailText.Split('\n').ToList();
            // HP와 MP는 게이지 옆에 숫자로도 표시하고, MP를 쓰지 않는 전투원은 HP만 표시합니다.
            detailLines.RemoveAt(1);
            detailPopupText.text = string.Join("\n", detailLines);
            detailFormation.GetComponentInChildren<Text>(true).text = combatant.Slot.Row == FormationRow.Front ? "전열" : "후열";
            detailHpValue.text = $"HP {combatant.CurrentHp}/{combatant.MaxHp}";
            detailHpFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01((float)combatant.CurrentHp / combatant.MaxHp), 1f);
            detailMpTrack.gameObject.SetActive(combatant.UsesMp);
            if (combatant.UsesMp)
            {
                detailMpValue.text = $"MP {combatant.CurrentMp}/{combatant.MaxMp}";
                detailMpFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01((float)combatant.CurrentMp / combatant.MaxMp), 1f);
            }
            bool hasBeast = combatant.Side == BattleSide.Allies && BeastCompanionService.IsSharpshooter(combatant.Id);
            detailPetOwner.gameObject.SetActive(hasBeast && detailPetOwner.sprite != null);
            if (hasBeast)
                detailPetOwner.GetComponentInChildren<Text>(true).text = "야수 · " + BeastCompanionCatalog.GetEquippedOrDefault(combatant).DisplayName;
            if (detailPathIcon != null)
            {
                // 큰 공식 문장은 캐릭터의 고정 Path 정체성을, 작은 아이콘은 전투 특성을 나타냅니다.
                // 전투 중 변하는 Marker와 고정 Path 정보가 같은 그림을 공유하지 않도록 분리합니다.
                detailPathIcon.sprite = path?.PathSymbol;
                detailPathIcon.color = detailPathIcon.sprite == null ? Color.clear : Color.white;
            }
            if (detailTraitIcon != null)
            {
                detailTraitIcon.sprite = path?.TraitIcon;
                detailTraitIcon.color = detailTraitIcon.sprite == null ? Color.clear : Color.white;
            }
            int lineCount = detailLines.Count;
            float headingSpace = combatant.UsesMp ? 107f : 73f;
            float footerSpace = hasBeast ? 30f : 12f;
            detailPopup.rectTransform.sizeDelta = new Vector2(310, headingSpace + footerSpace + lineCount * 23);
            detailPopupText.rectTransform.anchoredPosition = new Vector2(0, (footerSpace - headingSpace) * .5f);
            detailPopupText.rectTransform.sizeDelta = new Vector2(238, lineCount * 23);
            detailPopup.gameObject.SetActive(true);
            detailPopup.rectTransform.SetAsLastSibling();
            PositionDetailPopup(view.ActionRoot);
        }

        /// <summary>
        /// 화면 좌우 가장자리에서는 캐릭터 반대쪽에 팝업을 놓습니다.
        /// 세로 위치는 HP HUD 아래와 명령 패널 위로 제한해 상세 정보가 항상 전장 내부에서만 열리게 합니다.
        /// </summary>
        private void PositionDetailPopup(RectTransform source)
        {
            if (battleCanvasRect == null || detailPopup == null || source == null) return;
            Vector2 localPoint = battleCanvasRect.InverseTransformPoint(source.position);
            RectTransform popupRect = detailPopup.rectTransform;
            float direction = localPoint.x < battleCanvasRect.rect.center.x ? 1f : -1f;
            localPoint.x += direction * (source.rect.width * .5f + popupRect.rect.width * .5f + 14f);

            float halfWidth = popupRect.rect.width * .5f;
            float halfHeight = popupRect.rect.height * .5f;
            Rect canvasBounds = battleCanvasRect.rect;
            localPoint.x = Mathf.Clamp(localPoint.x, canvasBounds.xMin + halfWidth + 12f, canvasBounds.xMax - halfWidth - 12f);
            float safeBottom = canvasBounds.yMin + DetailAreaBottom;
            float safeTop = canvasBounds.yMin + DetailAreaTop;
            if (hpHudTransform is RectTransform hudRect)
            {
                var hudBottom = hudRect.TransformPoint(new Vector3(0f, hudRect.rect.yMin));
                safeTop = Mathf.Min(safeTop, battleCanvasRect.InverseTransformPoint(hudBottom).y);
            }
            localPoint.y = Mathf.Clamp(localPoint.y, safeBottom + halfHeight + 10f, safeTop - halfHeight - 10f);
            // 전투원 그림과 휠체어가 상세창에 가려지면 같은 높이에서 비어 있는 위치를 찾습니다.
            var portraitBounds = new List<Rect>();
            var corners = new Vector3[4];
            foreach (var view in combatantViews.Values)
            {
                if (view.SpriteImage == null || !view.SpriteImage.gameObject.activeInHierarchy) continue;
                view.SpriteImage.rectTransform.GetWorldCorners(corners);
                Vector2 lower = battleCanvasRect.InverseTransformPoint(corners[0]);
                Vector2 upper = battleCanvasRect.InverseTransformPoint(corners[2]);
                if (upper.y > localPoint.y - halfHeight && lower.y < localPoint.y + halfHeight)
                    portraitBounds.Add(Rect.MinMaxRect(lower.x, lower.y, upper.x, upper.y));
            }
            float preferredX = localPoint.x;
            float OverlapAt(float x) => portraitBounds.Sum(bounds =>
                Mathf.Max(0f, Mathf.Min(x + halfWidth, bounds.xMax) - Mathf.Max(x - halfWidth, bounds.xMin)));
            float bestOverlap = OverlapAt(preferredX);
            if (bestOverlap > 0f)
            {
                foreach (var bounds in portraitBounds)
                {
                    Consider(bounds.xMin - halfWidth - 8f);
                    Consider(bounds.xMax + halfWidth + 8f);
                }
            }
            void Consider(float x)
            {
                x = Mathf.Clamp(x, canvasBounds.xMin + halfWidth + 12f, canvasBounds.xMax - halfWidth - 12f);
                float overlap = OverlapAt(x);
                if (overlap > bestOverlap ||
                    (overlap == bestOverlap && Mathf.Abs(x - preferredX) >= Mathf.Abs(localPoint.x - preferredX))) return;
                bestOverlap = overlap;
                localPoint.x = x;
            }
            popupRect.anchoredPosition = localPoint;
        }
        private void CreateCommandPanel(Transform parent, Font font)
        {
            Image commandPanel = MakeImage(parent, "CommandPanel", panel); SetRect(commandPanel.rectTransform, new Vector2(.5f, .088f), new Vector2(1228, 112));
            ListButtonArt.Surface(commandPanel, "SharedBagBankUI/Panel_Outer");
            messageText = MakeText(commandPanel.transform, "Message", "행동을 선택하세요.", font, 16, new Vector2(.5f, .86f), new Vector2(1030, 24)); messageText.fontStyle = FontStyle.Bold;
            // 기존 205×48 버튼에서 가로·세로를 약 17% 줄였습니다. 글자는 18px을 유지하고
            // 네 버튼 간 중심 간격을 다시 맞춰 클릭 영역은 충분하면서 패널이 덜 답답하게 보이게 합니다.
            attackButton = MakeCommandButton(commandPanel.transform, "AttackButton", BattleUiIconCatalog.Attack, "공격", font, new Vector2(.10f, .42f), BeginAttack);
            skillButton = MakeCommandButton(commandPanel.transform, "SkillButton", BattleUiIconCatalog.Skill, "스킬", font, new Vector2(.30f, .42f), ShowSkillMenu);
            itemButton = MakeCommandButton(commandPanel.transform, "ItemButton", BattleUiIconCatalog.Item, "아이템", font, new Vector2(.50f, .42f), ShowItemMenu);
            defendButton = MakeCommandButton(commandPanel.transform, "DefendButton", BattleUiIconCatalog.Defend, "방어", font, new Vector2(.70f, .42f), Defend);
            fleeButton = MakeCommandButton(commandPanel.transform, "FleeButton", BattleUiIconCatalog.Flee,
                Main28Encounter ? "화로 사용" : Chapter4BossEncounter ? "동력 차단" : "도망", font, new Vector2(.90f, .42f),
                Main28Encounter ? (Action)BeginMain28Hearth : Chapter4BossEncounter ? BeginChapter4Cutoff : Flee);
            cancelButton = MakeAuxiliaryButton(commandPanel.transform, "CancelButton", "취소", font,
                new Vector2(.92f, .42f), BattleUiIconCatalog.Cancel, CancelCurrentSelection);
            ListButtonArt.Bind(cancelButton, "EquipmentIntegrated/PrimaryAction");
            cancelButton.gameObject.SetActive(false);
            MakeText(commandPanel.transform, "Help", "마우스/방향키: 이동   캐릭터 Hover/포커스: 상세   Esc/취소: 이전   시간제한 없음", font, 13, new Vector2(.5f, .1f), new Vector2(1030, 20)).color = new Color(.68f, .75f, .84f, 1f);
            skillMenuPanel = MakeImage(commandPanel.transform, "SkillMenu", new Color(.045f, .075f, .12f, 1f));
            SetRect(skillMenuPanel.rectTransform, new Vector2(.5f, .38f), new Vector2(1190, 76));
            skillMenuPanel.color = Color.clear;
            skillMenuPanel.raycastTarget = false;
            skillMenuPanel.gameObject.SetActive(false);
            itemMenuPanel = MakeImage(parent, "ItemMenu", new Color(.045f, .075f, .12f, .99f));
            SetRect(itemMenuPanel.rectTransform, new Vector2(.5f, .45f), new Vector2(476, 275));
            ListButtonArt.Surface(itemMenuPanel, "SharedBagBankUI/Panel_Outer");
            itemMenuPanel.gameObject.SetActive(false);
        }

        /// <summary>
        /// 스킬 버튼은 빠른 선택을 위해 이름만 보여 주고, 긴 설명은 이 공용 팝업 한 개가 담당합니다.
        /// 전장 중앙의 안전 영역에 고정해 하단 명령 패널과 상단 HP HUD를 가리지 않으며, 여러 스킬을
        /// 오갈 때 오브젝트를 새로 만들지 않고 내용만 교체합니다.
        /// </summary>
        private void CreateSkillDetailPopup(Transform canvas, Font font)
        {
            skillDetailPopup = MakeImage(canvas, "SkillDetailPopup", new Color(.035f, .06f, .1f, .98f));
            SetRect(skillDetailPopup.rectTransform, new Vector2(.5f, .49f), new Vector2(348, 166));
            ListButtonArt.Surface(skillDetailPopup, "SkillListV2/Panel_Detail");
            skillDetailIcon = MakeSpriteIcon(skillDetailPopup.transform, "SkillIcon", null,
                new Vector2(.08f, .86f), new Vector2(30, 30));
            skillDetailText = MakeText(skillDetailPopup.transform, "SkillDetailText", string.Empty, font, 14,
                new Vector2(.56f, .48f), new Vector2(285, 142));
            skillDetailText.alignment = TextAnchor.UpperLeft;
            skillDetailText.lineSpacing = 1.08f;
            skillDetailPopup.gameObject.SetActive(false);
        }

        private void AdvanceTurn()
        {
            // 같은 기회에서 취소/재진입으로 큐·쿨다운을 다시 소비하지 않습니다.
            if (battleEnded || opportunityOpen) return;
            if (enemies.IsDefeated) { EndBattle("승리! 적을 모두 쓰러뜨렸습니다.", true); return; }
            if (allies.IsDefeated) { EndBattle("전투불능. 최근 안전지대로 복귀합니다.", false); return; }

            currentActor = turnOrder.TakeNext(AllCombatants);
            if (currentActor == null) return;
            statusEffects.ExpireIceShell(currentActor);
            opportunityOpen = true; activeOpportunityId++; activeOpportunityBlocked = false;
            currentActor.BeginTurn();
            skillCooldowns.BeginActorTurn(currentActor);
            // 수호의 맹세는 수호자가 새 행동을 시작하기 직전에 끝납니다. 사용 행동 종료나 다른 참가자의
            // 차례에는 제거하지 않아 적과 동료가 여러 번 행동해도 약속한 보호 시간을 온전히 보장합니다.
            statusEffects.BeginActorAction(currentActor);
            if (TrySkipOwlChillOpportunity()) return; // 방어/맹세/CD는 차단 때도 이미 경과했습니다.
            if (!currentActor.IsPlayerControlled) chapter2Monsters.BeginActorAction(currentActor);
            pathTraits.BeginActorAction(currentActor);
            UpdateTimeline();
            RefreshCombatantViews(null);
            if (currentActor.IsPlayerControlled)
            {
                if (Main28Encounter) RecordMain28HearthOpportunity();
                SetCancelButtonVisible(false);
                messageText.text = $"{currentActor.DisplayName}의 행동을 선택하세요.";
                SetCommandButtons(true);
                EventSystem.current.SetSelectedGameObject(attackButton.gameObject);
            }
            else
            {
                SetCommandButtons(false);
                messageText.text = $"{currentActor.DisplayName}의 행동입니다.";
                StartCoroutine(EnemyAction());
            }
        }

        private void BeginAttack()
        {
            if (statusEffects.IsColdActionBlocked(currentActor)) return;
            if (actionPlaying || currentActor == null || !currentActor.IsPlayerControlled) return;
            Formation opponents = currentActor.Side == BattleSide.Allies ? enemies : allies;
            IReadOnlyList<Combatant> targets = TargetResolver.ResolveHostileTargets(currentActor, opponents, currentActor.BasicRange);
            BeginTargetSelection(targets, target => PlayBasicAttack(currentActor, target),
                "공격할 대상을 선택하세요. 금색으로 밝게 표시된 적을 선택할 수 있습니다.");
        }

        /// <summary>
        /// 적 공격과 향후 아군 치유가 같은 마우스·키보드 대상 선택 흐름을 공유하도록 후보와 완료 동작을 받습니다.
        /// 사거리나 스킬 대상 규칙은 호출자가 계산하며 이 메서드는 UI 선택만 담당합니다.
        /// </summary>
        private void BeginTargetSelection(IReadOnlyList<Combatant> targets, Action<Combatant> onSelected, string prompt,
            bool returnToSkillMenuOnCancel = false, bool returnToItemMenuOnCancel = false, bool includeDefeated = false)
        {
            if (targets == null || targets.Count == 0)
            {
                messageText.text = "현재 지정할 수 있는 대상이 없습니다.";
                return;
            }
            // 대상 선택은 스킬 정보를 읽는 단계가 아니라 실제 전장을 보며 목표를 정하는 단계입니다.
            // 어떤 스킬이 이 메서드를 호출하더라도 상세 팝업을 다시 닫아, 전장과 대상 표시를 가리지 않게 합니다.
            HideSkillDetailPopup();
            choosingTarget = true;
            canSelectDefeated = includeDefeated;
            targetSelectionReturnsToSkillMenu = returnToSkillMenuOnCancel;
            targetSelectionReturnsToItemMenu = returnToItemMenuOnCancel;
            selectableTargets = targets;
            targetSelectedAction = onSelected;
            SetCommandButtons(false);
            SetCancelButtonVisible(true);
            RefreshCombatantViews(targets);
            messageText.text = prompt;
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(combatantViews[targets[0]].HitArea.gameObject);
        }

        private void SelectTarget(Combatant target)
        {
            if (actionPlaying || !choosingTarget || target == null || (!target.IsAlive && !canSelectDefeated) || !selectableTargets.Contains(target)) return;
            Action<Combatant> selectedAction = targetSelectedAction;
            choosingTarget = false;
            targetSelectionReturnsToSkillMenu = false;
            targetSelectionReturnsToItemMenu = false;
            selectableTargets = Array.Empty<Combatant>();
            targetSelectedAction = null;
            SetCancelButtonVisible(false);
            selectedAction?.Invoke(target);
        }

        private void ShowSkillMenu()
        {
            if (statusEffects.IsColdActionBlocked(currentActor)) return;
            if (actionPlaying || currentActor == null || !currentActor.IsPlayerControlled) return;
            // 버튼은 포커스와 클릭을 유지해 차단 이유를 읽을 수 있게 합니다. 실제 행동을 시작하기 전에
            // 여기서 거절하므로 침묵 1회, 턴, MP, 스킬 쿨타임 어느 것도 소비하지 않습니다.
            if (statusEffects.HasSilence(currentActor))
            {
                messageText.text = "침묵 상태에서는 스킬을 사용할 수 없습니다.";
                return;
            }
            choosingSkill = true;
            SetCommandButtons(false);
            // 별도 돌아가기 버튼과 Esc/B가 취소를 담당합니다. 겹친 공용 취소 버튼의 숨은 포커스를 막습니다.
            SetCancelButtonVisible(false);
            RefreshCombatantViews(null);
            RebuildSkillMenu();
            skillMenuPanel.gameObject.SetActive(true);
            messageText.text = "사용할 스킬을 선택하세요. Esc 또는 취소로 이전 명령 메뉴로 돌아갑니다.";

            Button focus = skillMenuButtons.FirstOrDefault(button => button.interactable) ?? skillMenuButtons.LastOrDefault();
            if (EventSystem.current != null && focus != null) EventSystem.current.SetSelectedGameObject(focus.gameObject);
        }

        /// <summary>공용 Inventory의 현재 수량만 목록에 표시합니다. 선택 단계에서는 아직 행동과 수량을 바꾸지 않습니다.</summary>
        private void ShowItemMenu()
        {
            if (statusEffects.IsColdActionBlocked(currentActor)) return;
            if (battleEnded || actionPlaying || currentActor == null || !currentActor.IsPlayerControlled) return;
            choosingItem = true;
            SetCommandButtons(false);
            SetCancelButtonVisible(true);
            foreach (Transform child in itemMenuPanel.transform) Destroy(child.gameObject);
            itemMenuButtons.Clear();
            ItemDefinition[] available = ItemCatalog.All
                .Where(item => item.Category == ItemCategory.Consumable
                    && (item.UseType == ItemUseType.Battle || item.UseType == ItemUseType.WorldAndBattle)
                    && InventoryService.GetItemCount(item.ItemId) > 0)
                .OrderBy(item => item.DisplayName).ToArray();
            Text title = MakeText(itemMenuPanel.transform, "Title", "전투 아이템", battleFont, 20,
                new Vector2(.5f, .91f), new Vector2(440, 28));
            title.alignment = TextAnchor.MiddleLeft;
            title.color = gold;
            Text subtitle = MakeText(itemMenuPanel.transform, "Subtitle", "공용 가방 · 보유한 전투용 소모품", battleFont, 14,
                new Vector2(.5f, .81f), new Vector2(440, 23));
            subtitle.alignment = TextAnchor.MiddleLeft;
            float spacing = Mathf.Min(49f, 170f / Mathf.Max(1, available.Length));
            for (int index = 0; index < available.Length; index++)
            {
                ItemDefinition item = available[index];
                Vector2 rowAnchor = new Vector2(.5f, .69f - index * spacing / 275f);
                Button button = MakeSkillMenuButton(itemMenuPanel.transform, $"Item_{item.ItemId}",
                    $"{item.DisplayName} ×{InventoryService.GetItemCount(item.ItemId)}  {item.EffectPreview}", null,
                    rowAnchor, () => SelectItem(item));
                SetRect((RectTransform)button.transform, rowAnchor, new Vector2(442, spacing - 4f));
                MakeSpriteIcon(button.transform, "ItemIcon", item.Icon, new Vector2(.058f, .5f),
                    Vector2.one * Mathf.Min(28f, spacing - 6f)).color = item.IconTint;
                Text label = button.transform.Find("Label").GetComponent<Text>();
                SetRect(label.rectTransform, new Vector2(.54f, .5f), new Vector2(380, spacing - 4f));
                label.alignment = TextAnchor.MiddleLeft;
                itemMenuButtons.Add(button);
            }
            Button back = MakeSkillMenuButton(itemMenuPanel.transform, "ItemBack",
                available.Length == 0 ? "보유한 전투 아이템이 없습니다.  돌아가기" : "돌아가기", null,
                new Vector2(.5f, .10f), CloseItemMenu);
            SetRect(back.GetComponent<RectTransform>(), new Vector2(.5f, .10f), new Vector2(442, 34));
            SetRect(back.transform.Find("Label").GetComponent<RectTransform>(), Vector2.one * .5f, new Vector2(420, 32));
            itemMenuButtons.Add(back);
            itemMenuPanel.gameObject.SetActive(true);
            messageText.text = "사용할 아이템을 선택하세요. Esc 또는 취소로 명령으로 돌아갑니다.";
            EventSystem.current?.SetSelectedGameObject(itemMenuButtons[0].gameObject);
        }

        private void CloseItemMenu()
        {
            choosingItem = false;
            itemMenuPanel.gameObject.SetActive(false);
            SetCancelButtonVisible(false);
            SetCommandButtons(true);
            messageText.text = $"{currentActor.DisplayName}의 행동을 선택하세요.";
            EventSystem.current?.SetSelectedGameObject(itemButton.gameObject);
        }

        private void SelectItem(ItemDefinition item)
        {
            if (!choosingItem || item == null) return;
            // 현재 구현된 대상 유형은 생존 아군 단일이다. 나머지 유형은 데이터 확장 자리만 마련하고 실행을 막는다.
            if (item.TargetType != ItemTargetType.LivingAllySingle)
            { messageText.text = "이 아이템의 대상 방식은 아직 사용할 수 없습니다."; return; }
            choosingItem = false;
            itemMenuPanel.gameObject.SetActive(false);
            BeginTargetSelection(allies.LivingMembers.ToArray(), target => UseBattleItem(item, target),
                $"{item.DisplayName}을 사용할 아군을 선택하세요. 자신과 전열·후열 모두 가능합니다.", false, true);
        }

        /// <summary>효과를 낼 수 있는 대상인지 먼저 확인하고, 실제 효과가 성공한 뒤에만 공용 수량을 차감합니다.</summary>
        private void UseBattleItem(ItemDefinition item, Combatant target)
        {
            if (!BattleItemUseService.TryUse(item, target, statusEffects, out string result))
            { ShowItemMenu(); messageText.text = result; return; }
            if (GameSaveService.CurrentSlotIndex > 0) GameSaveService.SaveCurrentSession();
            messageText.text = $"{currentActor.DisplayName}: {result}";
            RefreshCombatantViews(null);
            FinishCurrentAction();
        }

        private void RebuildSkillMenu()
        {
            HideSkillDetailPopup();
            foreach (Transform child in skillMenuPanel.transform) Destroy(child.gameObject);
            skillMenuButtons.Clear();

            IReadOnlyList<BattleSkillDefinition> skills = equippedSkills.TryGetValue(currentActor, out var equipped) ? equipped : Array.Empty<BattleSkillDefinition>();
            var occupiedSlots = new bool[6];
            // 장착 스냅샷만 2행×3열에 표시합니다. 돌아가기는 오른쪽 별도 영역입니다.
            for (int index = 0; index < skills.Count; index++)
            {
                BattleSkillDefinition skill = skills[index];
                int displaySlot = equippedSkillSlots.TryGetValue(currentActor, out var positions) && positions.TryGetValue(skill.Id, out int slot) ? slot : index;
                if (displaySlot >= 0 && displaySlot < occupiedSlots.Length) occupiedSlots[displaySlot] = true;
                int remaining = skillCooldowns.GetRemaining(currentActor, skill.Id);
                // 버튼은 빠르게 훑는 선택 목록이므로 이름만 기본 표시합니다. 재사용 중일 때만 현재 조작
                // 가능 여부를 즉시 알 수 있도록 짧은 남은 턴을 붙이고, 나머지 설명은 공용 팝업으로 옮깁니다.
                string label = remaining > 0 ? $"{skill.DisplayName}\n재사용 대기시간 {remaining}턴" : skill.DisplayName;
                BattleSkillDefinition selectedSkill = skill;
                Button button = MakeSkillMenuButton(skillMenuPanel.transform, $"Skill_{skill.Id}", label, skill.IconId,
                    new Vector2(.12f + (displaySlot % 3) * .245f, displaySlot < 3 ? .75f : .25f), () => UseSkill(selectedSkill), selectedSkill);
                SetRect((RectTransform)button.transform, new Vector2(.12f + (displaySlot % 3) * .245f,
                    displaySlot < 3 ? .75f : .25f), new Vector2(270, 34));
                bool canExecute = skill.IsImplemented && remaining == 0;
                // Unity의 interactable=false 버튼은 키보드 포커스도 받을 수 없어 설명을 읽을 수 없습니다.
                // 버튼 자체는 포커스 가능하게 두되 어둡게 표시하고, 실행 시 기존 CanUse가 미구현·쿨타임을
                // 차단합니다. 즉 접근 가능한 설명과 실제 사용 가능 여부를 서로 분리한 것입니다.
                if (!canExecute)
                {
                    button.targetGraphic.color = new Color(.055f, .1f, .15f, 1f);
                    button.GetComponent<Outline>().effectColor = new Color(.28f, .3f, .34f, 1f);
                }
                skillMenuButtons.Add(button);
            }

            // 빈 슬롯도 조립판처럼 보이지만 포커스와 실행 대상에는 포함하지 않습니다.
            for (int slot = 0; slot < 6; slot++)
            {
                if (occupiedSlots[slot]) continue;
                Image empty = MakeImage(skillMenuPanel.transform, $"EmptySkillSlot_{slot}", panel);
                SetRect(empty.rectTransform, new Vector2(.12f + (slot % 3) * .245f, slot < 3 ? .75f : .25f),
                    new Vector2(270, 34));
                ListButtonArt.Surface(empty, "SkillListV2/Slot_Disabled");
                empty.raycastTarget = false;
                MakeText(empty.transform, "Label", $"{slot + 1} · 비어 있음", battleFont, 14,
                    Vector2.one * .5f, new Vector2(248, 29)).color = new Color(.67f, .73f, .81f);
            }

            Button back = MakeSkillMenuButton(skillMenuPanel.transform, "Back", "돌아가기", null,
                new Vector2(.89f, .5f), CloseSkillMenu);
            SetRect((RectTransform)back.transform, new Vector2(.89f, .5f), new Vector2(246, 36));
            skillMenuButtons.Add(back);
        }

        private void CloseSkillMenu()
        {
            choosingSkill = false;
            skillMenuPanel.gameObject.SetActive(false);
            HideSkillDetailPopup();
            SetCancelButtonVisible(false);
            SetCommandButtons(true);
            messageText.text = $"{currentActor.DisplayName}의 행동을 선택하세요.";
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(skillButton.gameObject);
        }

        /// <summary>
        /// Esc 키와 화면의 취소 버튼이 함께 사용하는 단 하나의 복귀 흐름입니다.
        /// 스킬 메뉴에서는 기존 CloseSkillMenu를 재사용하고, 대상 선택에서는 후보와 완료 함수를 비운 뒤
        /// 기본 명령으로 돌아갑니다. 두 입력이 같은 메서드를 호출하므로 마우스와 키보드 결과가 달라지지 않습니다.
        /// </summary>
        private void CancelCurrentSelection()
        {
            if (battleEnded || actionPlaying) return;
            if (choosingSkill)
            {
                CloseSkillMenu();
                return;
            }
            if (choosingItem) { CloseItemMenu(); return; }
            if (!choosingTarget) return;

            bool returnToSkillMenu = targetSelectionReturnsToSkillMenu;
            bool returnToItemMenu = targetSelectionReturnsToItemMenu;
            choosingTarget = false;
            targetSelectionReturnsToSkillMenu = false;
            targetSelectionReturnsToItemMenu = false;
            selectableTargets = Array.Empty<Combatant>();
            targetSelectedAction = null;
            SetCancelButtonVisible(false);
            // 치유의 빛에서 대상을 고르던 중이면 스킬 자체를 취소한 것이 아니므로 스킬 목록으로 돌아갑니다.
            // Esc와 화면 취소 버튼 모두 이 메서드를 호출해 키보드와 마우스의 복귀 단계가 동일합니다.
            if (returnToSkillMenu)
            {
                ShowSkillMenu();
                return;
            }
            if (returnToItemMenu) { ShowItemMenu(); return; }
            SetCommandButtons(true);
            RefreshCombatantViews(null);
            messageText.text = $"{currentActor.DisplayName}의 행동을 선택하세요.";
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(attackButton.gameObject);
        }

        /// <summary>취소할 수 있는 하위 UI 단계에서만 보조 버튼을 보여 기본 명령 화면의 복잡도를 줄입니다.</summary>
        private void SetCancelButtonVisible(bool visible)
        {
            if (cancelButton != null) cancelButton.gameObject.SetActive(visible);
        }

        private void OnSkillPointerEnter(BattleSkillDefinition skill)
        {
            hoveredSkill = skill;
            RefreshSkillDetailPopupPreference();
        }

        private void OnSkillPointerExit(BattleSkillDefinition skill)
        {
            if (hoveredSkill == skill) hoveredSkill = null;
            RefreshSkillDetailPopupPreference();
        }

        private void OnSkillFocused(BattleSkillDefinition skill)
        {
            focusedSkill = skill;
            RefreshSkillDetailPopupPreference();
        }

        private void OnSkillFocusLost(BattleSkillDefinition skill)
        {
            if (focusedSkill == skill) focusedSkill = null;
            RefreshSkillDetailPopupPreference();
        }

        /// <summary>
        /// 키보드 포커스를 마우스 Hover보다 우선합니다. 두 입력이 같은 표시 메서드를 사용하므로
        /// 마우스를 쓸 수 없는 사용자도 방향키로 동일한 설명을 읽을 수 있고, 팝업은 항상 하나만 열립니다.
        /// </summary>
        private void RefreshSkillDetailPopupPreference()
        {
            BattleSkillDefinition preferred = focusedSkill ?? hoveredSkill;
            if (actionPlaying || !choosingSkill || preferred == null)
            {
                if (skillDetailPopup != null) skillDetailPopup.gameObject.SetActive(false);
                return;
            }

            ShowSkillDetailPopup(preferred);
        }

        private void ShowSkillDetailPopup(BattleSkillDefinition skill)
        {
            if (actionPlaying || skillDetailPopup == null || skillDetailText == null || skill == null) return;

            List<string> lines = new List<string> { skill.DisplayName, skill.Description };
            if (!string.IsNullOrWhiteSpace(skill.TypeDescription)) lines.Add(skill.TypeDescription);
            if (!string.IsNullOrWhiteSpace(skill.TargetDescription)) lines.Add(skill.TargetDescription);
            if (!string.IsNullOrWhiteSpace(skill.EffectDescription)) lines.Add(skill.EffectDescription);
            if (!string.IsNullOrWhiteSpace(skill.DurationDescription))
            {
                // 예전 데이터의 `재사용`, `쿨타임` 줄은 공통 표기와 중복되므로 표시 경계에서 제외합니다.
                // 플레이어용 문구는 내부 Cooldown 변수명과 무관하게 아래 한 형식만 사용합니다.
                lines.AddRange(skill.DurationDescription.Split('\n')
                    .Select(line => line.Replace("재사용:", "재사용 대기시간:")
                        .Replace("쿨타임:", "재사용 대기시간:"))
                    .Where(line => !line.TrimStart().StartsWith("재사용 대기시간", StringComparison.Ordinal)));
            }
            // 기세별 피해 데이터가 있는 스킬만 현재값을 덧붙입니다. 스킬 이름을 비교하지 않으므로 같은 데이터
            // 구조를 쓰는 후속 기술도 자동으로 현재 기세와 예상 배율을 표시할 수 있습니다.
            if (skill.MomentumDamagePercents.Count == BattleFighterResourceRuntime.MaxMomentum + 1 && currentActor != null)
            {
                int momentum = fighterResources.GetMomentum(currentActor);
                lines.Add($"현재 기세: {momentum}");
                lines.Add($"현재 예상 피해: 일반 공격의 {skill.MomentumDamagePercents[momentum]}%");
            }
            if (skill.MpCost > 0) lines.Add($"MP: {skill.MpCost}");
            lines.Add(skill.CooldownTurns > 0
                ? $"재사용 대기시간: {skill.CooldownTurns}턴"
                : "재사용 대기시간: 없음");
            // 구현 여부는 버튼 활성 상태를 정하는 개발 데이터일 뿐 게임 효과가 아닙니다. 따라서
            // 플레이어 Tooltip에는 `구현: 사용 가능/미구현` 같은 내부 개발 상태를 노출하지 않습니다.

            skillDetailText.text = string.Join("\n", lines.Where(line => !string.IsNullOrWhiteSpace(line)));
            Sprite sprite = BattleUiIconCatalog.Load(skill.IconId);
            skillDetailIcon.sprite = sprite;
            skillDetailIcon.gameObject.SetActive(sprite != null);
            skillDetailPopup.gameObject.SetActive(true);
            skillDetailPopup.rectTransform.SetAsLastSibling();
            PositionSkillDetailPopup();
        }

        /// <summary>21:9처럼 논리 화면 높이가 낮아도 안내/실패 이유가 상세팝업에 가려지지 않게 최소 간격만 보정합니다.</summary>
        private void PositionSkillDetailPopup()
        {
            if (skillDetailPopup == null || !skillDetailPopup.gameObject.activeSelf || messageText == null || battleCanvasRect == null) return;
            RectTransform popup = skillDetailPopup.rectTransform;
            RectTransform message = messageText.rectTransform;
            float messageTop = battleCanvasRect.InverseTransformPoint(message.TransformPoint(new Vector3(0, message.rect.yMax, 0))).y;
            float originalCenter = battleCanvasRect.rect.yMin + battleCanvasRect.rect.height * .49f;
            float requiredCenter = messageTop + 8f + popup.rect.height * .5f;
            // 원래 위치로도 읽히면 그대로 두며, 필요한 만큼만 위로 올립니다. 전장/HP/Timeline 크기는 바꾸지 않습니다.
            popup.anchoredPosition = new Vector2(0, Mathf.Max(0, requiredCenter - originalCenter));
        }
        private void HideSkillDetailPopup()
        {
            hoveredSkill = null;
            focusedSkill = null;
            if (skillDetailPopup != null) skillDetailPopup.gameObject.SetActive(false);
        }

        /// <summary>
        /// 행동 연출은 피해·회복 시점과 캐릭터 움직임을 읽어야 하는 화면이므로 Hover 정보창과 동시에
        /// 보여 주지 않습니다. 팝업만 끄지 않고 기존 Hover·키보드 포커스 대상도 비워야, 마우스가 HUD 위에
        /// 계속 머물러 있어도 화면 갱신이 과거 대상을 사용해 팝업을 다시 여는 일을 막을 수 있습니다.
        /// 연출 종료 뒤에는 사용자가 새로 Hover하거나 포커스할 때 이벤트가 다시 대상을 설정합니다.
        /// </summary>
        private void HideCombatantDetailPopupForAction()
        {
            hoveredCombatant = null;
            focusedCombatant = null;
            detailCombatant = null;
            if (detailPopup != null) detailPopup.gameObject.SetActive(false);
            RefreshHpRowHighlights(null);
        }

        /// <summary>
        /// 스킬 설명과 캐릭터 상태 설명은 내용은 다르지만 둘 다 전장 위에 뜨는 정보 팝업입니다.
        /// 공용 actionPlaying 상태에서 한 메서드로 닫아 기본 공격·회복·모든 스킬 Presenter가 같은 규칙을 따릅니다.
        /// </summary>
        private void SuppressInformationPopupsDuringAction()
        {
            HideSkillDetailPopup();
            HideCombatantDetailPopupForAction();
        }

        /// <summary>
        /// 스킬 설명은 선택하기 전에 판단을 돕는 정보 UI이고, 대상 선택과 행동 연출은 전장을 보여 주는 실행 UI입니다.
        /// 두 역할을 분리하기 위해 스킬을 확정한 순간 메뉴·Hover·키보드 포커스·상세 팝업을 한 번에 정리합니다.
        /// 이 공통 경계를 사용하면 동료의 습격뿐 아니라 도발·치유·단일기·광역기 모두 같은 규칙을 따릅니다.
        /// </summary>
        private void CloseSkillInspectionForAction()
        {
            choosingSkill = false;
            if (skillMenuPanel != null) skillMenuPanel.gameObject.SetActive(false);
            HideSkillDetailPopup();
        }

        private void UseSkill(BattleSkillDefinition skill)
        {
            if (actionPlaying || !choosingSkill) return;
            if (!skillExecutor.CanUse(currentActor, skill, out string reason))
            {
                messageText.text = reason;
                RebuildSkillMenu();
                return;
            }
            if (skill.EffectType == BattleSkillEffectType.AreaAllyHeal)
            {
                Formation friendlyFormation = currentActor.Side == BattleSide.Allies ? allies : enemies;
                bool hasRecoverableAlly = friendlyFormation.LivingMembers
                    .Any(ally => ally.CurrentHp < ally.MaxHp);
                if (!hasRecoverableAlly)
                {
                    // 메뉴를 닫기 전에 거절하므로 행동·턴·쿨타임을 전혀 소비하지 않고, 사용자는 다른
                    // 스킬을 바로 고를 수 있습니다. 전투불능자는 LivingMembers에 들어오지 않습니다.
                    messageText.text = "HP를 회복할 수 있는 살아 있는 아군이 없습니다. 행동은 소비되지 않았습니다.";
                    RebuildSkillMenu();
                    return;
                }
            }
            if (IsHostileAreaSkill(skill))
            {
                Formation areaOpponents = currentActor.Side == BattleSide.Allies ? enemies : allies;
                IReadOnlyList<Combatant> areaTargets =
                    BattleSkillTargetResolver.ResolveHostileAreaTargets(skill, areaOpponents);
                if (areaTargets.Count == 0)
                {
                    // 유효 대상 검사는 메뉴를 닫거나 actionPlaying을 켜기 전에 끝내야 합니다. 먼저 UI 상태를
                    // 바꾸면 거절된 행동인데도 Targeting과 Skill Menu 사이의 조작 불가능한 상태가 남습니다.
                    RestoreSkillMenuAfterInvalidAction(GetNoAreaTargetMessage(skill));
                    return;
                }
            }

            // 여기부터는 정보를 살펴보는 단계가 끝났습니다. 이후 스킬 종류와 관계없이 대상 선택과 연출이
            // 같은 넓은 전장 화면을 사용하도록 메뉴와 상세 팝업을 공통으로 닫습니다.
            CloseSkillInspectionForAction();
            if (BeginChapter4Skill(skill) || BeginChapter3Skill(skill)) return;
            if (skill.EffectType == BattleSkillEffectType.SingleAllyHeal)
            {
                BeginSingleAllyHealSelection(skill);
                return;
            }
            if (skill.EffectType == BattleSkillEffectType.RemoveAllHarmfulStatuses)
            {
                BeginSingleAllyCleanseSelection(skill);
                return;
            }
            if (skill.EffectType == BattleSkillEffectType.AreaAllyHeal)
            {
                PlayHealingWave(skill);
                return;
            }
            if (skill.EffectType == BattleSkillEffectType.SingleRangedPhysicalAttack)
            {
                BeginSingleRangedAttackSelection(skill);
                return;
            }
            if (skill.EffectType == BattleSkillEffectType.SingleBeastPhysicalAttack)
            {
                BeginCompanionAssaultSelection(skill);
                return;
            }
            if (skill.EffectType == BattleSkillEffectType.SingleMagicAttackWithBurn)
            {
                BeginFireballSelection(skill);
                return;
            }
            if (skill.EffectType == BattleSkillEffectType.SingleMeleePhysicalAttackWithMomentumGain ||
                skill.EffectType == BattleSkillEffectType.SingleMeleePhysicalAttackConsumingMomentum)
            {
                BeginFighterMeleeSkillSelection(skill);
                return;
            }
            if (skill.EffectType == BattleSkillEffectType.AreaMeleePhysicalAttackWithMomentumGain)
            {
                PlayFighterWhirlwind(skill);
                return;
            }
            if (skill.EffectType == BattleSkillEffectType.AreaRangedPhysicalAttack)
            {
                PlaySharpshooterArrowRain(skill);
                return;
            }
            if (skill.EffectType == BattleSkillEffectType.AreaMagicAttackWithShock)
            {
                PlayMageThunderbolt(skill);
                return;
            }
            if (skill.EffectType == BattleSkillEffectType.SelfDamageReduction)
            {
                PlayMageGaiaWall(skill);
                return;
            }
            if (skill.EffectType == BattleSkillEffectType.GuardianIronWall)
            {
                PlayGuardianIronWall(skill);
                return;
            }
            if (skill.EffectType == BattleSkillEffectType.GuardianCoverAllies)
            {
                PlayGuardianCover(skill);
                return;
            }

            choosingSkill = false;
            skillMenuPanel.gameObject.SetActive(false);
            SetCancelButtonVisible(false);
            actionPlaying = true;
            SetCommandButtons(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            Combatant actor = currentActor;
            Formation opponents = actor.Side == BattleSide.Allies ? enemies : allies;
            CombatantView actorView = combatantViews[actor];
            actorView.CharacterAnimation?.PlaySkill();
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            bool executed = false;
            StartCoroutine(actionPresenter.PlaySkillEmphasis(
                actorView.ActionRoot,
                actorView.SpriteImage,
                battleFont,
                skill.EffectType == BattleSkillEffectType.Taunt ? "도발!" : skill.DisplayName,
                () =>
                {
                    executed = skillExecutor.Execute(actor, skill, opponents, out string result);
                    if (executed) PlaySuccessfulSkillSfx(actor, skill);
                    messageText.text = result;
                    RefreshCombatantViews(null);
                },
                () =>
                {
                    RestoreBattleIdle(actorView);
                    actionPlaying = false;
                    if (executed) FinishCurrentAction();
                    else
                    {
                        SetCommandButtons(true);
                        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(skillButton.gameObject);
                    }
                }));
        }

        /// <summary>
        /// 공격은 TargetResolver가 적 진형·사거리·도발을 계산하지만, 단일 회복은 같은 편의 살아 있는
        /// 참가자 전체가 후보입니다. 따라서 공격 규칙을 억지로 바꾸지 않고 Formation.LivingMembers를
        /// 공용 대상 선택 UI에 전달합니다. 자신도 같은 Formation 구성원이므로 자연스럽게 포함됩니다.
        /// </summary>
        private void BeginSingleAllyHealSelection(BattleSkillDefinition skill)
        {
            Combatant actor = currentActor;
            Formation friendlyFormation = actor.Side == BattleSide.Allies ? allies : enemies;
            IReadOnlyList<Combatant> livingAllies = friendlyFormation.LivingMembers.ToArray();
            choosingSkill = false;
            skillMenuPanel.gameObject.SetActive(false);
            BeginTargetSelection(livingAllies, target => PlayHealingLight(actor, target, skill),
                "치유의 빛 대상을 선택하세요. 자신을 포함한 살아 있는 아군을 선택할 수 있습니다.", true);
        }

        /// <summary>
        /// 정화 대상은 공격 사거리와 무관한 같은 편 생존자입니다. Formation의 LivingMembers를 그대로 사용해
        /// 자신을 포함하고 전투불능자는 제외하며, 파티가 3명에서 6명 이상으로 늘어나도 슬롯 수를 고정하지 않습니다.
        /// </summary>
        private void BeginSingleAllyCleanseSelection(BattleSkillDefinition skill)
        {
            Combatant actor = currentActor;
            Formation friendlyFormation = actor.Side == BattleSide.Allies ? allies : enemies;
            IReadOnlyList<Combatant> livingAllies = friendlyFormation.LivingMembers.ToArray();
            BeginTargetSelection(livingAllies, target => PlayCleanse(actor, target, skill),
                "정화할 아군을 선택하세요. 자신을 포함한 살아 있는 아군을 선택할 수 있습니다.", true);
        }

        /// <summary>
        /// 대상에게 해로운 상태가 없으면 연출 전에 스킬 메뉴로 복귀합니다. 아무 효과도 없는 선택에 행동·턴·
        /// 쿨타임을 쓰지 않아 사용자가 다른 행동을 다시 고를 수 있게 하기 위함입니다. 정상 대상만 입력을 잠그고,
        /// spectral-bloom release에서 공통 상태 API를 실행한 뒤 HUD를 즉시 갱신합니다.
        /// </summary>
        private void PlayCleanse(Combatant actor, Combatant target, BattleSkillDefinition skill)
        {
            if (battleEnded || actionPlaying || actor == null || !actor.IsAlive || target == null ||
                !target.IsAlive || target.Side != actor.Side)
            {
                ShowSkillMenu();
                messageText.text = "살아 있는 아군만 정화할 수 있습니다.";
                return;
            }
            if (statusEffects.GetHarmfulStatuses(target).Count == 0 &&
                !(skill.Strength > 0 && statusEffects.HasChapter3Cleansable(target)) &&
                !(skill.Strength >= 2 && statusEffects.GetElectricStatus(target) != Chapter4ElectricStatus.None))
            {
                ShowSkillMenu();
                messageText.text = "정화할 해로운 상태가 없습니다.";
                return;
            }

            actionPlaying = true;
            SetCommandButtons(false);
            SetCancelButtonVisible(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView actorView = combatantViews[actor];
            CombatantView targetView = combatantViews[target];
            actorView.CharacterAnimation?.PlaySkill();
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            bool executed = false;
            StartCoroutine(actionPresenter.PlayCleanse(
                targetView.ActionRoot,
                battleFont,
                BattleHealerVisuals.LoadCleanse(),
                () =>
                {
                    executed = skillExecutor.ExecuteSingleAllyCleanse(
                        actor, target, skill, out _, out string result);
                    if (executed) PlaySuccessfulSkillSfx(actor, skill);
                    messageText.text = result;
                },
                () => RefreshCombatantViews(null),
                () =>
                {
                    RestoreBattleIdle(actorView);
                    actionPlaying = false;
                    if (executed)
                    {
                        // 성공한 연출이 끝난 뒤에만 2턴 쿨타임을 등록합니다. 공용 쿨타임 저장소는 치유사
                        // 자신의 다음 행동 시작에만 감소하므로 다른 아군과 적의 행동에는 영향을 받지 않습니다.
                        skillExecutor.RegisterCooldownAfterSuccessfulUse(actor, skill);
                        FinishCurrentAction();
                    }
                    else
                    {
                        string failureMessage = messageText.text;
                        ShowSkillMenu();
                        messageText.text = string.IsNullOrEmpty(failureMessage)
                            ? "정화를 사용할 수 없습니다." : failureMessage;
                    }
                }));
        }

        /// <summary>
        /// 대상이 가득 찬 경우에는 안내 후 스킬 메뉴로 돌아가 행동을 소비하지 않습니다. 실제 회복은
        /// Radiant Heal의 peak 프레임 콜백에서 실행되고, 곧바로 RefreshCombatantViews를 호출하므로
        /// Combatant HP를 읽는 상단 Bar와 상세 팝업 숫자가 같은 프레임에 갱신됩니다.
        /// </summary>
        private void PlayHealingLight(Combatant actor, Combatant target, BattleSkillDefinition skill)
        {
            if (battleEnded || actionPlaying || actor == null || !actor.IsAlive || target == null || !target.IsAlive || target.Side != actor.Side)
            {
                ShowSkillMenu();
                messageText.text = "살아 있는 아군만 치유할 수 있습니다.";
                return;
            }
            if (target.CurrentHp >= target.MaxHp)
            {
                ShowSkillMenu();
                messageText.text = $"{target.DisplayName}은(는) 이미 HP가 가득 찼습니다. 행동은 소비되지 않았습니다.";
                return;
            }

            actionPlaying = true;
            SetCommandButtons(false);
            SetCancelButtonVisible(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView actorView = combatantViews[actor];
            CombatantView targetView = combatantViews[target];
            actorView.CharacterAnimation?.PlaySkill();
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            bool executed = false;
            StartCoroutine(actionPresenter.PlayHealingEffect(
                targetView.ActionRoot,
                battleFont,
                BattleHealerVisuals.LoadHealingLight(),
                .05f,
                7,
                new Vector2(96f, 96f),
                () =>
                {
                    executed = skillExecutor.ExecuteSingleAllyHeal(actor, target, skill, out int recoveredHp, out string result);
                    if (executed) PlaySuccessfulSkillSfx(actor, skill);
                    messageText.text = result;
                    return recoveredHp;
                },
                recoveredHp => RefreshCombatantViews(null),
                () =>
                {
                    RestoreBattleIdle(actorView);
                    actionPlaying = false;
                    if (executed) FinishCurrentAction();
                    else
                    {
                        string failureMessage = messageText.text;
                        ShowSkillMenu();
                        messageText.text = string.IsNullOrEmpty(failureMessage) ? "치유의 빛을 사용할 수 없습니다." : failureMessage;
                    }
                }));
        }

        /// <summary>
        /// 같은 편 Formation의 살아 있는 구성원을 배열로 고정한 뒤 중앙 파동 1회와 대상별 회복 이펙트를
        /// 함께 재생합니다. 특정 파티 슬롯이나 3명이라는 숫자를 사용하지 않으므로 Formation이 수용하는
        /// 인원이 늘어나도 대상 수만 자연스럽게 증가하며, 연출 시간은 대상 수와 관계없이 동일합니다.
        /// </summary>
        private void PlayHealingWave(BattleSkillDefinition skill)
        {
            Combatant actor = currentActor;
            Formation friendlyFormation = actor.Side == BattleSide.Allies ? allies : enemies;
            Combatant[] targets = friendlyFormation.LivingMembers.ToArray();
            if (!targets.Any(target => target.CurrentHp < target.MaxHp))
            {
                ShowSkillMenu();
                messageText.text = "HP를 회복할 수 있는 살아 있는 아군이 없습니다. 행동은 소비되지 않았습니다.";
                return;
            }

            actionPlaying = true;
            SetCommandButtons(false);
            SetCancelButtonVisible(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView actorView = combatantViews[actor];
            RectTransform[] targetRects = targets.Select(target => combatantViews[target].ActionRoot).ToArray();
            actorView.CharacterAnimation?.PlaySkill();
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            bool executed = false;
            StartCoroutine(actionPresenter.PlayHealingWave(
                actorView.ActionRoot,
                targetRects,
                battleFont,
                BattleHealerVisuals.LoadHealingWave(),
                BattleHealerVisuals.LoadHealingLight(),
                () =>
                {
                    executed = skillExecutor.ExecuteAreaAllyHeal(
                        actor, targets, skill, out IReadOnlyList<int> recovered, out string result);
                    if (executed) PlaySuccessfulSkillSfx(actor, skill);
                    messageText.text = result;
                    return recovered;
                },
                recovered => RefreshCombatantViews(null),
                () =>
                {
                    RestoreBattleIdle(actorView);
                    actionPlaying = false;
                    if (executed)
                    {
                        // 성공한 광역 회복이 모두 끝난 뒤에만 쿨타임을 등록합니다. 공용 저장소가 참가자와
                        // Skill ID를 함께 키로 삼고 자신의 행동 시작에만 감소시키는 기존 규칙을 그대로 씁니다.
                        skillExecutor.RegisterCooldownAfterSuccessfulUse(actor, skill);
                        FinishCurrentAction();
                    }
                    else
                    {
                        string failureMessage = messageText.text;
                        ShowSkillMenu();
                        messageText.text = string.IsNullOrEmpty(failureMessage)
                            ? "회복의 파동을 사용할 수 없습니다." : failureMessage;
                    }
                }));
        }

        /// <summary>
        /// 정조준 후보는 기존 원거리 물리 TargetResolver에 맡깁니다. Resolver는 후열 생존자가 하나라도
        /// 있으면 후열 목록만 반환하고, 후열이 모두 전투불능일 때만 전열을 반환합니다. 따라서 3명이나
        /// 향후 최대 6명 적 모두 같은 Formation 규칙을 사용하며 정조준 전용 열 판정을 중복 작성하지 않습니다.
        /// </summary>
        private void BeginSingleRangedAttackSelection(BattleSkillDefinition skill)
        {
            Combatant actor = currentActor;
            Formation opponents = actor.Side == BattleSide.Allies ? enemies : allies;
            IReadOnlyList<Combatant> targets = TargetResolver.ResolveHostileTargets(
                actor, opponents, TargetRangeType.RangedPhysical);
            choosingSkill = false;
            skillMenuPanel.gameObject.SetActive(false);
            BeginTargetSelection(targets, target => PlayAimedShot(actor, target, skill),
                "정조준 대상을 선택하세요. 후열이 살아 있으면 후열만 선택할 수 있습니다.", true);
        }

        /// <summary>
        /// 짧은 "정조준!" 강조 뒤 기존 golden_arrow Projectile을 발사합니다. 실제 피해 함수는 화살이
        /// 도착할 때 Presenter가 호출하므로 선택 순간에는 HP가 줄지 않습니다. 도착 콜백에서 전투 데이터를
        /// 갱신한 뒤 HUD와 상세 팝업이 같은 Combatant.CurrentHp를 다시 읽어 즉시 같은 값을 보여 줍니다.
        /// </summary>
        private void PlayAimedShot(Combatant actor, Combatant target, BattleSkillDefinition skill)
        {
            if (battleEnded || actionPlaying || actor == null || !actor.IsAlive || target == null || !target.IsAlive || target.Side == actor.Side)
            {
                ShowSkillMenu();
                messageText.text = "공격할 수 있는 살아 있는 적이 아닙니다.";
                return;
            }

            actionPlaying = true;
            SetCommandButtons(false);
            SetCancelButtonVisible(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView actorView = combatantViews[actor];
            // 사수 동료의 공식 Skill 외형만 재생하며 피해·쿨타임·화살은 기존 경로를 유지합니다.
            actorView.CharacterAnimation?.PlaySkill();
            CombatantView targetView = combatantViews[target];
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            bool executed = false;
            StartCoroutine(actionPresenter.PlaySkillEmphasis(
                actorView.ActionRoot,
                actorView.SpriteImage,
                battleFont,
                "정조준!",
                null,
                () => StartCoroutine(actionPresenter.PlayProjectileAttack(
                    actorView.ActionRoot,
                    targetView.ActionRoot,
                    targetView.SpriteImage,
                    battleFont,
                    LoadProjectileFrames("BattleProjectiles/Sharpshooter_AimedShot"),
                    .05f,
                    .42f,
                    new Vector2(52f, 52f),
                    true,
                    Color.white,
                    BattleProjectileStyle.Arrow,
                    .08f,
                    () =>
                    {
                        executed = skillExecutor.ExecuteSingleRangedPhysicalAttack(
                            actor, target, skill, out int damage, out string result);
                        if (executed) PlaySuccessfulSkillSfx(actor, skill);
                        messageText.text = result;
                        return damage;
                    },
                    damage => RefreshCombatantViews(null),
                    () =>
                    {
                        RestoreBattleIdle(actorView);
                        RestoreBattleIdle(targetView);
                        actionPlaying = false;
                        if (executed) FinishCurrentAction();
                        else
                        {
                            string failureMessage = messageText.text;
                            ShowSkillMenu();
                            messageText.text = string.IsNullOrEmpty(failureMessage) ? "정조준을 사용할 수 없습니다." : failureMessage;
                        }
                    }, addArrowContrast: true, holdLastProjectileFrame: true))));
        }

        /// <summary>
        /// 동료의 습격은 전열/후열을 자유롭게 고르므로 Magic의 자유 대상 범위만 재사용합니다. 다만 이 호출도
        /// 공용 TargetResolver를 통과하므로 사수에게 유효한 도발 강제 대상이 있으면 그 한 명만 반환됩니다.
        /// Wolf 자체는 대상 목록이나 Formation에 넣지 않습니다.
        /// </summary>
        private void BeginCompanionAssaultSelection(BattleSkillDefinition skill)
        {
            Combatant actor = currentActor;
            Formation opponents = actor.Side == BattleSide.Allies ? enemies : allies;
            IReadOnlyList<Combatant> targets = TargetResolver.ResolveHostileTargets(
                actor, opponents, TargetRangeType.Magic);
            // Main20 계약: 야수 동료 습격은 거신을 대상으로 삼지 않습니다. 다른 전투의 대상 규칙은 유지합니다.
            targets = targets.Where(target => target != main20Boss.Boss).ToArray();
            if (targets.Count == 0) { messageText.text = "열맥 거신에게는 야수 동료의 습격을 사용할 수 없습니다."; return; }
            choosingSkill = false;
            skillMenuPanel.gameObject.SetActive(false);
            BeginTargetSelection(targets, target => PlayCompanionAssault(actor, target, skill),
                "동료의 습격 대상을 선택하세요. 전열과 후열 모두 선택할 수 있으며 도발은 우선 적용됩니다.", true);
        }

        /// <summary>
        /// 파이어 볼은 전열과 후열을 자유롭게 고르는 단일 마법입니다. 공용 TargetResolver의 Magic 범위를
        /// 사용하면 자유 대상 규칙을 복사하지 않으면서도, 단일 적대 행동에 적용되는 기존 도발이 먼저 처리됩니다.
        /// </summary>
        private void BeginFireballSelection(BattleSkillDefinition skill)
        {
            Combatant actor = currentActor;
            Formation opponents = actor.Side == BattleSide.Allies ? enemies : allies;
            IReadOnlyList<Combatant> targets = TargetResolver.ResolveHostileTargets(
                actor, opponents, TargetRangeType.Magic);
            BeginTargetSelection(targets, target => PlayFireball(actor, target, skill),
                "파이어 볼 대상을 선택하세요. 전열과 후열 모두 선택할 수 있으며 도발은 우선 적용됩니다.", true);
        }

        /// <summary>
        /// 충전과 Projectile은 화면 연출만 담당하고, Warm Explosion index 4 콜백에서만 Executor를 호출합니다.
        /// 따라서 대상 선택이나 비행 중에는 HP·화상·쿨타임이 바뀌지 않으며 성공한 명중만 행동을 소비합니다.
        /// </summary>
        private void PlayFireball(Combatant actor, Combatant target, BattleSkillDefinition skill)
        {
            if (battleEnded || actionPlaying || actor == null || !actor.IsAlive || target == null ||
                !target.IsAlive || target.Side == actor.Side)
            {
                ShowSkillMenu();
                messageText.text = "공격할 수 있는 살아 있는 적이 아닙니다.";
                return;
            }

            actionPlaying = true;
            SetCommandButtons(false);
            SetCancelButtonVisible(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView actorView = combatantViews[actor];
            actorView.CharacterAnimation?.PlayPlayerSkill();
            CombatantView targetView = combatantViews[target];
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            bool executed = false;
            StartCoroutine(actionPresenter.PlayFireballSkill(
                actorView.ActionRoot,
                targetView.ActionRoot,
                targetView.SpriteImage,
                battleFont,
                BattleMageApprovedVisuals.Projectile,
                BattleMageApprovedVisuals.Charge,
                BattleMageApprovedVisuals.Explosion,
                () =>
                {
                    executed = skillExecutor.ExecuteSingleMagicAttackWithBurn(
                        actor, target, skill, out int damage, out string result);
                    if (executed) PlaySuccessfulSkillSfx(actor, skill);
                    messageText.text = result;
                    return damage;
                },
                damage => RefreshCombatantViews(null),
                () =>
                {
                    RestoreBattleIdle(actorView);
                    RestoreBattleIdle(targetView);
                    actionPlaying = false;
                    if (executed) FinishCurrentAction();
                    else
                    {
                        string failureMessage = messageText.text;
                        ShowSkillMenu();
                        messageText.text = string.IsNullOrEmpty(failureMessage)
                            ? "파이어 볼을 사용할 수 없습니다." : failureMessage;
                    }
                },
                () => PlayBasicSkillClip("mage_fireball_cast", .7f),
                () => PlayBasicSkillClip("mage_fireball_flight", .7f)));
        }

        /// <summary>
        /// 사수는 제자리에 남고, 장착 야수 데이터가 제공한 Run SpriteSheet만 별도 UI 오브젝트로 재생합니다.
        /// 야수가 대상에 닿은 순간 Executor가 180% 피해를 한 번 적용하고, 야수가 전장에서 퇴장하고
        /// 퇴장하고 피격 반응도 끝난 뒤에만 입력 잠금을 풀고 다음 턴으로 진행합니다.
        /// </summary>
        private void PlayCompanionAssault(Combatant actor, Combatant target, BattleSkillDefinition skill)
        {
            // UI 선택을 우회하는 호출도 피해/쿨타임/턴 소비 전에 동일한 Boss 제한을 확인합니다.
            if (main20Boss.Boss != null && target == main20Boss.Boss) { messageText.text = "열맥 거신에게는 야수 동료의 습격을 사용할 수 없습니다."; return; }
            if (battleEnded || actionPlaying || actor == null || !actor.IsAlive || target == null || !target.IsAlive || target.Side == actor.Side)
            {
                ShowSkillMenu();
                messageText.text = "공격할 수 있는 살아 있는 적이 아닙니다.";
                return;
            }

            choosingSkill = false;
            skillMenuPanel.gameObject.SetActive(false);
            actionPlaying = true;
            SetCommandButtons(false);
            SetCancelButtonVisible(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView actorView = combatantViews[actor];
            // 사수 동료의 공식 Skill 외형만 재생하며 피해·쿨타임·화살은 기존 경로를 유지합니다.
            actorView.CharacterAnimation?.PlaySkill();
            CombatantView targetView = combatantViews[target];
            BeastCompanionDefinition beast = BeastCompanionCatalog.GetEquippedOrDefault(actor);
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            bool executed = false;
            StartCoroutine(actionPresenter.PlayBeastCompanionAssault(
                actorView.ActionRoot, targetView.ActionRoot, targetView.SpriteImage, battleFont, beast,
                () =>
                {
                    executed = skillExecutor.ExecuteSingleBeastPhysicalAttack(
                        actor, target, skill, out int damage, out string result);
                    if (executed) PlaySuccessfulSkillSfx(actor, skill, beast);
                    messageText.text = result;
                    return damage;
                },
                damage => RefreshCombatantViews(null),
                () =>
                {
                    RestoreBattleIdle(actorView);
                    RestoreBattleIdle(targetView);
                    actionPlaying = false;
                    if (executed) FinishCurrentAction();
                    else
                    {
                        string failureMessage = messageText.text;
                        ShowSkillMenu();
                        messageText.text = string.IsNullOrEmpty(failureMessage)
                            ? "동료의 습격을 사용할 수 없습니다." : failureMessage;
                    }
                }));
        }

        /// <summary>
        /// 난도는 투사의 기본 근거리 사거리와 같은 TargetResolver 결과를 사용합니다. 따라서 전열 보호와
        /// 같은 열의 후열 개방 규칙을 스킬 코드에 복제하지 않고, Formation 변경도 기존 공격과 똑같이 반영됩니다.
        /// </summary>
        private void BeginFighterMeleeSkillSelection(BattleSkillDefinition skill)
        {
            Combatant actor = currentActor;
            Formation opponents = actor.Side == BattleSide.Allies ? enemies : allies;
            IReadOnlyList<Combatant> targets = TargetResolver.ResolveHostileTargets(
                actor, opponents, TargetRangeType.MeleePhysical);
            choosingSkill = false;
            skillMenuPanel.gameObject.SetActive(false);
            BeginTargetSelection(targets, target => PlayFighterMeleeSkill(actor, target, skill),
                $"{skill.DisplayName}(으)로 공격할 적을 선택하세요. 기존 근거리 공격 범위를 따릅니다.", true);
        }

        /// <summary>
        /// 기존 근거리 기본 공격 Presenter를 그대로 사용해 전진, 타격, 피격, 복귀 순서를 유지합니다.
        /// Executor는 타격 콜백에서만 피해와 기세 변경을 적용하므로 대상 선택 순간에는 HP와 자원이
        /// 바뀌지 않으며, 실패하면 행동을 소비하지 않고 스킬 메뉴로 돌아갑니다.
        /// </summary>
        private void PlayFighterMeleeSkill(Combatant actor, Combatant target, BattleSkillDefinition skill)
        {
            if (battleEnded || actionPlaying || actor == null || !actor.IsAlive || target == null ||
                !target.IsAlive || target.Side == actor.Side)
            {
                ShowSkillMenu();
                messageText.text = "공격할 수 있는 살아 있는 적이 아닙니다.";
                return;
            }

            actionPlaying = true;
            SetCommandButtons(false);
            SetCancelButtonVisible(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView actorView = combatantViews[actor];
            actorView.CharacterAnimation?.PlayPlayerSkill();
            CombatantView targetView = combatantViews[target];
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            bool executed = false;
            StartCoroutine(actionPresenter.PlayMeleeAttack(
                actorView.ActionRoot,
                targetView.ActionRoot,
                targetView.SpriteImage,
                battleFont,
                () =>
                {
                    int damage;
                    string result;
                    if (skill.EffectType == BattleSkillEffectType.SingleMeleePhysicalAttackWithMomentumGain)
                    {
                        executed = skillExecutor.ExecuteSingleMeleePhysicalAttackWithMomentumGain(
                            actor, target, skill, out damage, out result);
                        if (executed) PlaySuccessfulSkillSfx(actor, skill);
                    }
                    else if (skill.EffectType == BattleSkillEffectType.SingleMeleePhysicalAttackConsumingMomentum)
                    {
                        executed = skillExecutor.ExecuteSingleMeleePhysicalAttackConsumingMomentum(
                            actor, target, skill, out damage, out _, out result);
                        if (executed) PlaySuccessfulSkillSfx(actor, skill);
                    }
                    else
                    {
                        damage = 0;
                        result = "아직 사용할 수 없습니다.";
                    }
                    messageText.text = result;
                    return damage;
                },
                damage => RefreshCombatantViews(null),
                () =>
                {
                    RestoreBattleIdle(actorView);
                    RestoreBattleIdle(targetView);
                    actionPlaying = false;
                    if (executed) FinishCurrentAction();
                    else
                    {
                        string failureMessage = messageText.text;
                        ShowSkillMenu();
                        messageText.text = string.IsNullOrEmpty(failureMessage)
                            ? $"{skill.DisplayName}을(를) 사용할 수 없습니다." : failureMessage;
                    }
                }));
        }

        private static bool IsHostileAreaSkill(BattleSkillDefinition skill)
        {
            if (skill == null) return false;
            return skill.EffectType == BattleSkillEffectType.AreaMeleePhysicalAttackWithMomentumGain ||
                skill.EffectType == BattleSkillEffectType.AreaRangedPhysicalAttack ||
                skill.EffectType == BattleSkillEffectType.AreaMagicAttackWithShock;
        }

        private static string GetNoAreaTargetMessage(BattleSkillDefinition skill)
        {
            if (skill == null) return "공격할 수 있는 대상이 없습니다.";
            switch (skill.TargetRange)
            {
                case BattleSkillTargetRange.EnemyRearRowAll:
                    return $"{skill.DisplayName}로 공격할 후열 적이 없습니다.";
                case BattleSkillTargetRange.EnemyFrontRowAll:
                    return $"{skill.DisplayName}로 공격할 전열 적이 없습니다.";
                default:
                    return $"{skill.DisplayName}로 공격할 살아 있는 적이 없습니다.";
            }
        }

        private void RestoreSkillMenuAfterInvalidAction(string message)
        {
            // Invalid Action은 정상 행동과 달리 행동·턴·자원·쿨타임·VFX를 전혀 시작하지 않습니다. 취소 버튼만
            // 억지로 켜면 어떤 메뉴를 취소하는지 나타내는 choosingSkill 상태가 false라 근본 해결이 아니므로,
            // 스킬 메뉴 상태와 키보드 포커스를 함께 복원한 뒤 거절 이유를 다시 표시합니다.
            actionPlaying = false;
            choosingTarget = false;
            targetSelectionReturnsToSkillMenu = false;
            selectableTargets = Array.Empty<Combatant>();
            targetSelectedAction = null;
            ShowSkillMenu();
            messageText.text = message;
        }

        /// <summary>
        /// 광역기는 기본 공격용 TargetResolver가 아니라 스킬 정의의 TargetRange를 공용 스킬 대상 해석기에
        /// 전달합니다. 따라서 Controller가 "회오리 베기"라는 이름을 비교하지 않으며, 향후 화살비와
        /// 썬더볼트도 같은 흐름에서 후열 전체·적 전체 범위를 데이터로 선택할 수 있습니다.
        /// 목록은 연출 시작 전에 고정하여 계산 대상과 화면 대상의 순서가 일치하게 유지합니다.
        /// </summary>
        private void PlayFighterWhirlwind(BattleSkillDefinition skill)
        {
            Combatant actor = currentActor;
            Formation opponents = actor.Side == BattleSide.Allies ? enemies : allies;
            Combatant[] targets = BattleSkillTargetResolver.ResolveHostileAreaTargets(skill, opponents).ToArray();
            if (targets.Length == 0)
            {
                // 기본 근거리 공격은 전열이 비면 일부 후열을 공격할 수 있지만 회오리 베기의 공간은 전열로
                // 고정됩니다. 실행 직전 대상이 사라져도 공용 Invalid Action 복구로 메뉴와 포커스를 되돌립니다.
                RestoreSkillMenuAfterInvalidAction(GetNoAreaTargetMessage(skill));
                return;
            }

            choosingSkill = false;
            skillMenuPanel.gameObject.SetActive(false);
            actionPlaying = true;
            SetCommandButtons(false);
            SetCancelButtonVisible(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView actorView = combatantViews[actor];
            actorView.CharacterAnimation?.PlayPlayerSkill();
            CombatantView[] targetViews = targets.Select(target => combatantViews[target]).ToArray();
            RectTransform[] targetRects = targetViews.Select(view => view.ActionRoot).ToArray();
            Image[] targetSprites = targetViews.Select(view => view.SpriteImage).ToArray();
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            bool executed = false;

            StartCoroutine(actionPresenter.PlayWhirlwindAttack(
                actorView.ActionRoot,
                actorView.SpriteImage,
                targetRects,
                targetSprites,
                battleFont,
                () =>
                {
                    executed = skillExecutor.ExecuteAreaMeleePhysicalAttackWithMomentumGain(
                        actor, targets, skill, out IReadOnlyList<int> damages, out _, out string result);
                    if (executed) PlaySuccessfulSkillSfx(actor, skill);
                    messageText.text = result;
                    return damages;
                },
                damages => RefreshCombatantViews(null),
                () =>
                {
                    RestoreBattleIdle(actorView);
                    foreach (CombatantView targetView in targetViews) RestoreBattleIdle(targetView);
                    actionPlaying = false;
                    if (executed) FinishCurrentAction();
                    else
                    {
                        string failureMessage = messageText.text;
                        ShowSkillMenu();
                        messageText.text = string.IsNullOrEmpty(failureMessage)
                            ? "회오리 베기를 사용할 수 없습니다." : failureMessage;
                    }
                }));
        }

        /// <summary>
        /// 화살비는 기본 사수 공격의 TargetResolver를 호출하지 않고 스킬 데이터의 EnemyRearRowAll을
        /// 해석합니다. 기본 원거리 공격은 후열이 없으면 전열로 전환되지만, 화살비는 "후열이라는 공간"을
        /// 공격하는 기술이므로 후열이 비었다고 다른 행을 대신 공격하지 않습니다.
        /// </summary>
        private void PlaySharpshooterArrowRain(BattleSkillDefinition skill)
        {
            Combatant actor = currentActor;
            Formation opponents = actor.Side == BattleSide.Allies ? enemies : allies;
            Combatant[] targets = BattleSkillTargetResolver.ResolveHostileAreaTargets(skill, opponents).ToArray();
            if (targets.Length == 0)
            {
                RestoreSkillMenuAfterInvalidAction(GetNoAreaTargetMessage(skill));
                return;
            }

            choosingSkill = false;
            skillMenuPanel.gameObject.SetActive(false);
            actionPlaying = true;
            SetCommandButtons(false);
            SetCancelButtonVisible(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView actorView = combatantViews[actor];
            // 사수 동료의 공식 Skill 외형만 재생하며 피해·쿨타임·화살은 기존 경로를 유지합니다.
            actorView.CharacterAnimation?.PlaySkill();
            CombatantView[] targetViews = targets.Select(target => combatantViews[target]).ToArray();
            RectTransform[] targetRects = targetViews.Select(view => view.ActionRoot).ToArray();
            Image[] targetSprites = targetViews.Select(view => view.SpriteImage).ToArray();
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            bool executed = false;

            StartCoroutine(actionPresenter.PlayProjectileVolleyAttack(
                actorView.ActionRoot,
                actorView.SpriteImage,
                targetRects,
                targetSprites,
                battleFont,
                LoadProjectileFrames("BattleProjectiles/Sharpshooter_Arrow"),
                .08f,
                () =>
                {
                    // 여러 화살 인스턴스는 시각 효과일 뿐입니다. Executor를 공유 타격 시점에 한 번만 호출해
                    // 각 후열 대상이 화살 개수와 관계없이 정확히 120% 피해를 한 번 받게 합니다.
                    executed = skillExecutor.ExecuteAreaRangedPhysicalAttack(
                        actor, targets, skill, out IReadOnlyList<int> damages, out string result);
                    if (executed) PlaySuccessfulSkillSfx(actor, skill);
                    messageText.text = result;
                    return damages;
                },
                damages => RefreshCombatantViews(null),
                () =>
                {
                    RestoreBattleIdle(actorView);
                    foreach (CombatantView targetView in targetViews) RestoreBattleIdle(targetView);
                    actionPlaying = false;
                    if (executed)
                    {
                        // 낙하·피해·모든 피격 반응이 끝난 이 시점이 화살비 사용 성공의 경계입니다.
                        // 여기서만 2턴을 등록하므로 후열 0명 거절에는 쿨타임이 없고, HUD도 실제 계산을
                        // 직접 만들지 않고 BattleSkillCooldowns에 저장된 결과를 다음 갱신에서 읽습니다.
                        skillExecutor.RegisterCooldownAfterSuccessfulUse(actor, skill);
                        FinishCurrentAction();
                    }
                    else
                    {
                        string failureMessage = messageText.text;
                        ShowSkillMenu();
                        messageText.text = string.IsNullOrEmpty(failureMessage)
                            ? "화살비를 사용할 수 없습니다." : failureMessage;
                    }
                }));
        }

        /// <summary>
        /// EnemyAll 데이터를 공용 광역 해석기에 전달하여 살아 있는 전열·후열 적을 한 목록으로 고정합니다.
        /// 단일 적대 행동용 TargetResolver를 거치지 않으므로 도발자가 있어도 전체 범위를 그대로 공격합니다.
        /// 이는 도발을 예외 처리한 것이 아니라 "한 명을 고르는 기술만 강제 대상 적용"이라는 기존 규칙입니다.
        /// </summary>
        private void PlayMageThunderbolt(BattleSkillDefinition skill)
        {
            Combatant actor = currentActor;
            Formation opponents = actor.Side == BattleSide.Allies ? enemies : allies;
            Combatant[] targets = BattleSkillTargetResolver.ResolveHostileAreaTargets(skill, opponents).ToArray();
            if (targets.Length == 0)
            {
                RestoreSkillMenuAfterInvalidAction(GetNoAreaTargetMessage(skill));
                return;
            }

            choosingSkill = false;
            skillMenuPanel.gameObject.SetActive(false);
            actionPlaying = true;
            SetCommandButtons(false);
            SetCancelButtonVisible(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView actorView = combatantViews[actor];
            actorView.CharacterAnimation?.PlayPlayerSkill();
            CombatantView[] targetViews = targets.Select(target => combatantViews[target]).ToArray();
            RectTransform[] targetRects = targetViews.Select(view => view.ActionRoot).ToArray();
            Image[] targetSprites = targetViews.Select(view => view.SpriteImage).ToArray();
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            bool executed = false;

            StartCoroutine(actionPresenter.PlayThunderboltAttack(
                actorView.ActionRoot, targetRects, targetSprites, battleFont,
                BattleMageApprovedVisuals.Thunderbolt,
                () =>
                {
                    // electric-impact가 가장 강한 index 1에 도달한 한 순간에 Executor를 한 번만 호출합니다.
                    // 모든 대상의 HP와 감전이 같은 콜백에서 바뀌므로 순차 타격처럼 턴 상태가 끼어들지 않습니다.
                    executed = skillExecutor.ExecuteAreaMagicAttackWithShock(
                        actor, targets, skill, out IReadOnlyList<int> damages, out string result);
                    if (executed) PlaySuccessfulSkillSfx(actor, skill);
                    messageText.text = result;
                    return damages;
                },
                damages => RefreshCombatantViews(null),
                () =>
                {
                    RestoreBattleIdle(actorView);
                    foreach (CombatantView targetView in targetViews) RestoreBattleIdle(targetView);
                    actionPlaying = false;
                    if (executed)
                    {
                        skillExecutor.RegisterCooldownAfterSuccessfulUse(actor, skill);
                        FinishCurrentAction();
                    }
                    else
                    {
                        string failureMessage = messageText.text;
                        ShowSkillMenu();
                        messageText.text = string.IsNullOrEmpty(failureMessage)
                            ? "썬더볼트를 사용할 수 없습니다." : failureMessage;
                    }
                }));
        }

        /// <summary>
        /// 자기 보호 스킬은 대상 선택 화면이나 TargetResolver가 필요하지 않습니다. 따라서 도발·Formation을
        /// 건드리지 않고 현재 행동 중인 마도사에게만 상태를 적용하며, VFX가 끝날 때까지 입력을 잠급니다.
        /// </summary>
        private void PlayMageGaiaWall(BattleSkillDefinition skill)
        {
            Combatant actor = currentActor;
            if (battleEnded || actionPlaying || actor == null || !actor.IsAlive) return;

            choosingSkill = false;
            skillMenuPanel.gameObject.SetActive(false);
            actionPlaying = true;
            SetCommandButtons(false);
            SetCancelButtonVisible(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView actorView = combatantViews[actor];
            actorView.CharacterAnimation?.PlayPlayerSkill();
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            bool executed = false;
            StartCoroutine(actionPresenter.PlayGaiaWall(
                actorView.ActionRoot, battleFont, BattleMageApprovedVisuals.Gaia,
                () =>
                {
                    executed = skillExecutor.ExecuteSelfDamageReduction(actor, skill, out string result);
                    if (executed) PlaySuccessfulSkillSfx(actor, skill);
                    messageText.text = result;
                    RefreshCombatantViews(null);
                },
                () =>
                {
                    RestoreBattleIdle(actorView);
                    actionPlaying = false;
                    if (executed)
                    {
                        // 성공한 연출 완료 뒤에만 4턴 쿨타임을 등록합니다. 현재 행동 종료는 상태 저장소가
                        // 건너뛰므로 가이아 2가 즉시 1로 줄지 않고 다음 두 행동을 온전히 보호합니다.
                        skillExecutor.RegisterCooldownAfterSuccessfulUse(actor, skill);
                        FinishCurrentAction();
                    }
                    else
                    {
                        string failureMessage = messageText.text;
                        ShowSkillMenu();
                        messageText.text = string.IsNullOrEmpty(failureMessage)
                            ? "가이아 웰을 사용할 수 없습니다." : failureMessage;
                    }
                }));
        }

        /// <summary>
        /// 철벽은 적이나 아군을 고르는 기술이 아니라 현재 수호자 자신을 보호하므로 대상 선택 단계를 만들지
        /// 않습니다. VFX가 사라진 뒤에도 실제 상태는 남습니다. 그림은 효과 적용을 알리는 짧은 신호이고,
        /// 2회 행동 지속은 전투 규칙이 담당해야 프레임 속도가 달라져도 방어 시간이 바뀌지 않기 때문입니다.
        /// </summary>
        private void PlayGuardianIronWall(BattleSkillDefinition skill)
        {
            Combatant actor = currentActor;
            if (battleEnded || actionPlaying || actor == null || !actor.IsAlive) return;

            choosingSkill = false;
            skillMenuPanel.gameObject.SetActive(false);
            actionPlaying = true;
            SetCommandButtons(false);
            SetCancelButtonVisible(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView actorView = combatantViews[actor];
            actorView.CharacterAnimation?.PlaySkill();
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            bool executed = false;
            StartCoroutine(actionPresenter.PlayIronWall(
                actorView.ActionRoot, battleFont, BattleIronWallVisuals.LoadFrames(),
                () =>
                {
                    executed = skillExecutor.ExecuteGuardianIronWall(actor, skill, out string result);
                    if (executed) PlaySuccessfulSkillSfx(actor, skill);
                    messageText.text = result;
                    RefreshCombatantViews(null);
                },
                () =>
                {
                    RestoreBattleIdle(actorView);
                    actionPlaying = false;
                    if (executed)
                    {
                        skillExecutor.RegisterCooldownAfterSuccessfulUse(actor, skill);
                        FinishCurrentAction();
                    }
                    else
                    {
                        string failureMessage = messageText.text;
                        ShowSkillMenu();
                        messageText.text = string.IsNullOrEmpty(failureMessage)
                            ? "철벽을 사용할 수 없습니다." : failureMessage;
                    }
                }));
        }

        /// <summary>
        /// 대상 선택 없이 현재 수호자에게 광역 보호 상태를 시작합니다. VFX는 파티 범위를 한 번 보여 줄 뿐이고
        /// 실제 대상은 각 피격 순간 같은 진영의 살아 있는 참가자를 판정하므로 현재 3인 슬롯에 묶이지 않습니다.
        /// </summary>
        private void PlayGuardianCover(BattleSkillDefinition skill)
        {
            Combatant actor = currentActor;
            if (battleEnded || actionPlaying || actor == null || !actor.IsAlive) return;

            choosingSkill = false;
            skillMenuPanel.gameObject.SetActive(false);
            actionPlaying = true;
            SetCommandButtons(false);
            SetCancelButtonVisible(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView actorView = combatantViews[actor];
            actorView.CharacterAnimation?.PlaySkill();
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            bool executed = false;
            RectTransform[] protectedAllyRoots = combatantViews
                .Where(pair => pair.Key != actor && pair.Key.Side == actor.Side && pair.Key.IsAlive)
                .Select(pair => pair.Value.ActionRoot).ToArray();
            StartCoroutine(actionPresenter.PlayGuardianCover(
                actorView.ActionRoot, protectedAllyRoots, battleFont, BattleGuardianCoverVisuals.LoadProtectionFrames(),
                () =>
                {
                    executed = skillExecutor.ExecuteGuardianCover(actor, skill, out string result);
                    if (executed) PlaySuccessfulSkillSfx(actor, skill);
                    messageText.text = result;
                    RefreshCombatantViews(null);
                },
                () =>
                {
                    RestoreBattleIdle(actorView);
                    actionPlaying = false;
                    if (executed)
                    {
                        skillExecutor.RegisterCooldownAfterSuccessfulUse(actor, skill);
                        FinishCurrentAction();
                    }
                    else
                    {
                        string failureMessage = messageText.text;
                        ShowSkillMenu();
                        messageText.text = string.IsNullOrEmpty(failureMessage)
                            ? $"{BattleSkillCatalog.GuardianOathDisplayName}를 사용할 수 없습니다." : failureMessage;
                    }
                }));
        }

        /// <summary>공통 직접 피해 경계가 알려 준 실제 이전에만 짧은 금색 연결 연출을 재생합니다.</summary>
        private AudioSource basicSkillAudioSource;
        private AudioSource impactSkillAudioSource;

        // 연출이 효과를 적용하는 콜백에서 성공한 행동당 한 번 재생합니다.
        // 광역 스킬은 대상별 HP 갱신과 관계없이 같은 콜백을 한 번만 사용합니다.
        private void PlaySuccessfulSkillSfx(Combatant actor, BattleSkillDefinition skill,
            BeastCompanionDefinition beast = null)
        {
            // 강화 등급은 저장 ID만 다르므로 기존 승인 계열의 타격음을 그대로 사용합니다.
            string cueId = skill.Id;
            if (cueId.EndsWith("_iii", StringComparison.Ordinal)) cueId = cueId.Substring(0, cueId.Length - 4);
            else if (cueId.EndsWith("_ii", StringComparison.Ordinal)) cueId = cueId.Substring(0, cueId.Length - 3);
            switch (cueId)
            {
                case BattleSkillCatalog.MageFireballId:
                    PlayBasicSkillClip("mage_fireball_impact", .65f);
                    return;
                case BattleSkillCatalog.GuardianTauntId:
                    string take = actor.Id switch
                    {
                        PartyResourceService.PlayerCharacterId =>
                            GameSessionData.SelectedPlayerVisual == ProjectLimitless.Player.PlayerVisualType.Female
                                ? "female" : "male",
                        "companion_serin" => "female",
                        "companion_taeon" => "male",
                        _ => null
                    };
                    if (take != null) PlayBasicSkillClip(cueId + "_" + take, .42f);
                    return;
                case BattleSkillCatalog.SharpshooterCompanionAssaultId:
                    // 이 녹음은 기본 늑대의 발소리이므로 다른 장착 펫에는 공유하지 않습니다.
                    if (beast?.Id != "wolf") return;
                    break;
            }

            PlayBasicSkillClip(cueId, .8f);
        }

        private void PlayFollowupSkillClip(string clipId)
        {
            PlaySkillClip("Audio/FollowupSkillSfx/" + clipId, .8f);
        }

        private void PlayBasicSkillClip(string clipId, float gain)
        {
            PlaySkillClip("Audio/BasicSkillSfx/" + clipId, gain);
        }

        private void PlaySkillClip(string resourcePath, float gain)
        {
            AudioClip clip = Resources.Load<AudioClip>(resourcePath);
            if (clip == null) return;
            // 두 승인 원음의 시작 무음만 건너뛰어 효과가 적용되는 프레임에 타격음이 가깝게 들리게 합니다.
            float silentIntro = resourcePath switch
            {
                "Audio/BasicSkillSfx/guardian_iron_defense" => .18f,
                "Audio/FollowupSkillSfx/healer_revive" => .16f,
                _ => 0f
            };
            if (silentIntro > 0f)
            {
                if (impactSkillAudioSource == null) impactSkillAudioSource = CreateSkillAudioSource();
                if (!AudioSettingsService.Route(impactSkillAudioSource, GameAudioChannel.SFX)) return;
                impactSkillAudioSource.Stop();
                impactSkillAudioSource.clip = clip;
                impactSkillAudioSource.volume = gain;
                impactSkillAudioSource.timeSamples = Mathf.Min(clip.samples - 1,
                    Mathf.RoundToInt(silentIntro * clip.frequency));
                impactSkillAudioSource.Play();
                return;
            }

            if (basicSkillAudioSource == null) basicSkillAudioSource = CreateSkillAudioSource();
            if (AudioSettingsService.Route(basicSkillAudioSource, GameAudioChannel.SFX))
                basicSkillAudioSource.PlayOneShot(clip, gain);
        }

        private AudioSource CreateSkillAudioSource()
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }

        private void OnEquipmentResistance(Combatant target)
        {
            OnPathFeedbackOccurred($"{target.DisplayName}의 저항핵이 해로운 상태를 막았습니다.");
        }

        private void OnGuardianInterceptionOccurred(GuardianInterceptionResult result)
        {
            if (battleEnded || actionPresenter == null ||
                !combatantViews.TryGetValue(result.ProtectedAlly, out CombatantView allyView) ||
                !combatantViews.TryGetValue(result.Guardian, out CombatantView guardianView)) return;

            StartCoroutine(actionPresenter.PlayGuardianTransfer(allyView.ActionRoot, guardianView.ActionRoot,
                battleFont, result.ReducedDamage));
        }

        private void Defend()
        {
            if (statusEffects.IsColdActionBlocked(currentActor)) return;
            if (actionPlaying) return;
            if (statusEffects.HasStrongerSelfDefense(currentActor))
            {
                // 가이아 웰과 철벽은 공용 방어보다 강한 직업 전용 생존기입니다. 두 효과를 겹치면 생존력이
                // 의도보다 커지고 규칙도 읽기 어려워지므로 입력만 거절하고 행동·턴은 그대로 남깁니다.
                messageText.text = "더 강한 방어 효과가 이미 적용 중이라 방어를 사용할 수 없습니다.";
                return;
            }
            if (combatantViews.TryGetValue(currentActor, out CombatantView defenderView))
                defenderView.CharacterAnimation?.PlayGuard();
            currentActor.Defend();
            messageText.text = $"{currentActor.DisplayName}이(가) 방어합니다. 다음 행동 차례까지 받는 피해가 50% 감소합니다.";
            FinishCurrentAction();
        }

        private void Flee()
        {
            if (statusEffects.IsColdActionBlocked(currentActor)) return;
            if (actionPlaying || battleEnded) return;
            if (enemies.Members.Any(item => item.IsBoss)) { messageText.text = "보스전에서는 도망칠 수 없습니다."; return; }
            RecordAllyResources();
            battleEnded = true;
            statusEffects.ClearOverheat();
            statusEffects.ClearColdStatuses();
            ResetOwlFirstChillPattern();
            SetCommandButtons(false);
            messageText.text = "도망에 성공했습니다. 조우했던 필드로 복귀합니다.";
            // 성공음 0.64초는 기존 1.2초 복귀 대기 동안 재생합니다.
            PlaySkillClip("Audio/BasicBattleSfx/common_flee", 1f);
            StartCoroutine(ReturnAfterDelay(false));
        }

        private bool Main27SentinelEncounter =>
            BattleEncounterContext.StableEncounterId == Chapter3Main27Flow.SentinelEncounter;
        private int sentinelAction;
        private Combatant sentinelMarkedTarget;

        private IEnumerator PlayMain27SentinelAction(Combatant actor)
        {
            var targets = TargetResolver.ResolveHostileTargets(actor, allies, TargetRangeType.MeleePhysical);
            int phase = sentinelAction++ % 3;
            if (phase == 1)
            {
                // 예고 행동은 피해 없이 끝나며, 표시된 대상에게만 다음 강타가 닿습니다.
                sentinelMarkedTarget = ChooseEnemyTarget(actor, targets);
                if (sentinelMarkedTarget != null)
                {
                    bossTelegraphText.text = $"{sentinelMarkedTarget.DisplayName} 대상 · 다음 행동: 균열 강타";
                    bossTelegraphText.gameObject.SetActive(true);
                    messageText.text = $"빙각 수호체가 팔을 들어 올렸습니다. {sentinelMarkedTarget.DisplayName}이(가) 대상입니다.";
                    yield return new WaitForSeconds(.65f);
                }
                FinishCurrentAction();
                yield break;
            }

            if (phase == 2)
            {
                var marked = sentinelMarkedTarget;
                sentinelMarkedTarget = null;
                bossTelegraphText.gameObject.SetActive(false);
                if (marked != null && marked.IsAlive)
                    PlayBasicAttack(actor, marked, 180, "균열 강타");
                else
                    FinishCurrentAction();
                yield break;
            }

            var target = ChooseEnemyTarget(actor, targets);
            if (target != null) PlayBasicAttack(actor, target, 110, "얼음 주먹");
            else FinishCurrentAction();
        }

        private int iceBeetleAction;
        private int snowStoatAction;
        private Combatant snowStoatMarkedTarget;

        private IEnumerator PlaySnowStoatAction(Combatant actor)
        {
            var targets = TargetResolver.ResolveHostileTargets(actor, allies, actor.BasicRange);
            int phase = snowStoatAction++ % 3;
            if (phase == 1)
            {
                // 피해 없는 예고에서 대상 한 명을 저장하고 다음 설원족제비 행동까지 보여 줍니다.
                snowStoatMarkedTarget = ChooseEnemyTarget(actor, targets);
                if (snowStoatMarkedTarget != null)
                {
                    RefreshCombatantViews(null);
                    messageText.text = $"설원족제비가 자세를 낮췄습니다. {snowStoatMarkedTarget.DisplayName}에게 달려듭니다.";
                    yield return new WaitForSeconds(.65f);
                }
                FinishCurrentAction();
                yield break;
            }

            var marked = snowStoatMarkedTarget;
            snowStoatMarkedTarget = null;
            if (phase == 2 && marked != null && marked.IsAlive)
            {
                PlayBasicAttack(actor, marked, 160, "달려들기");
                yield break;
            }

            // 예고 대상이 전투불능이면 다른 대상에게 강공을 넘기지 않고 기본 행동으로 돌아갑니다.
            var target = ChooseEnemyTarget(actor, targets);
            if (target != null) PlayBasicAttack(actor, target, 110, "날카로운 물기");
            else FinishCurrentAction();
        }

        private IEnumerator EnemyAction()
        {
            yield return new WaitForSeconds(.55f);
            if (participantSetups.TryGetValue(currentActor, out var stoatSetup) &&
                stoatSetup.MonsterDefinition?.MonsterId == "snow_stoat")
            {
                yield return PlaySnowStoatAction(currentActor);
                yield break;
            }
            if (Main27SentinelEncounter)
            {
                yield return PlayMain27SentinelAction(currentActor);
                yield break;
            }
            if (Main26WispEncounter)
            {
                PlayMain26WispAction(currentActor);
                yield break;
            }
            if (Main28Encounter)
            {
                yield return PlayMain28Action(currentActor);
                yield break;
            }
            if (BattleEncounterContext.StableEncounterId == Chapter3Main25Flow.EncounterId)
            {
                if (iceBeetleAction++ % 4 == 1)
                {
                    statusEffects.CloseIceShell(currentActor);
                    messageText.text = "얼음갑충이 갑각을 닫았습니다. 다음 직접 피해를 한 번 줄입니다.";
                    RefreshCombatantViews(null);
                    yield return new WaitForSeconds(.65f);
                    FinishCurrentAction();
                    yield break;
                }
                var victim = ChooseEnemyTarget(currentActor,
                    TargetResolver.ResolveHostileTargets(currentActor, allies, currentActor.BasicRange));
                if (victim != null) PlayBasicAttack(currentActor, victim, 110, "갑각 밀치기");
                else FinishCurrentAction();
                yield break;
            }
            if (currentActor == main20Boss.Boss)
            { yield return PlayMain20Action(currentActor, main20Boss.TakeAction()); yield break; }
            if (participantSetups.TryGetValue(currentActor, out BattleParticipantSetup chapter2Setup)
                && chapter2Setup.MonsterDefinition != null
                && TryPlayChapter2MonsterAction(currentActor, chapter2Setup.MonsterDefinition))
                yield break;
            if (participantSetups.TryGetValue(currentActor, out BattleParticipantSetup dungeonSetup) &&
                dungeonSetup.MonsterDefinition != null && TryPlayDungeonMonsterAction(currentActor, dungeonSetup.MonsterDefinition))
                yield break;
            if (participantSetups.TryGetValue(currentActor, out BattleParticipantSetup chapter4Setup) &&
                chapter4Setup.MonsterDefinition != null && TryPlayChapter4MonsterAction(currentActor, chapter4Setup.MonsterDefinition))
                yield break;
            if (participantSetups.TryGetValue(currentActor, out BattleParticipantSetup setup)
                && setup.MonsterDefinition != null && setup.MonsterDefinition.HasDirectAreaAttack)
            {
                PlayMonsterDirectAreaAttack(currentActor, setup.MonsterDefinition);
                yield break;
            }
            IReadOnlyList<Combatant> targets = TargetResolver.ResolveHostileTargets(currentActor, allies, currentActor.BasicRange);
            Combatant target = ChooseEnemyTarget(currentActor, targets);
            if (target != null)
            {
                if (CanUseOwlFirstChill(currentActor))
                { yield return PlayOwlFirstChillAttack(currentActor, target); yield break; }
                PlayBasicAttack(currentActor, target);
                yield break;
            }
            FinishCurrentAction();
        }

        /// <summary>
        /// Chapter 2 일반 몬스터는 개체별 행동 순서만 별도 Runtime에 두고, 대상 선택·직접 피해·화상은
        /// 기존 전투 경로를 사용합니다. 예고 행동은 피해 없이 끝나며 다음 자신의 실제 행동에 소비됩니다.
        /// </summary>
        private bool TryPlayChapter2MonsterAction(Combatant actor, MonsterDefinition monster)
        {
            string action = chapter2Monsters.TakeAction(actor, monster.MonsterId);
            if (action == null || action == "basic") return false;
            if (monster.MonsterId == "obsidian_beetle" || monster.MonsterId == "scorching_watcher")
            {
                StartCoroutine(PlayMain18HeatAction(actor, action));
                return true;
            }
            if (action == "rumble" || action == "concentrate" || action == "shell")
            {
                messageText.text = action == "rumble" ? $"{actor.DisplayName}의 지면 울림! 다음 행동에 균열 돌진을 준비합니다."
                    : action == "concentrate" ? $"{actor.DisplayName}의 불씨 응축! 다음 행동에 열핵 분출을 준비합니다."
                    : $"{actor.DisplayName}의 갑각 수축! 다음 자기 행동 전까지 직접 피해가 40% 감소합니다.";
                RefreshCombatantViews(null);
                FinishCurrentAction();
                return true;
            }
            if (action == "scatter")
            {
                StartCoroutine(PlayChapter2Scatter(actor));
                return true;
            }

            TargetRangeType range = monster.MonsterId == "heatwind_hawk" ? TargetRangeType.RangedPhysical
                : monster.MonsterId == "ember_wraith" ? TargetRangeType.Magic : TargetRangeType.MeleePhysical;
            IReadOnlyList<Combatant> choices = TargetResolver.ResolveHostileTargets(actor, allies, range);
            if (action == "bite")
            {
                Combatant[] unburned = choices.Where(target => !statusEffects.HasActiveBurn(target)).ToArray();
                if (unburned.Length > 0) choices = unburned;
            }
            Combatant targetChoice = ChooseEnemyTarget(actor, choices);
            if (targetChoice == null) { FinishCurrentAction(); return true; }
            int percent = action == "bite" ? 120 : action == "charge" ? 145
                : action == "feather" ? 115 : action == "dive" ? 130
                : action == "scratch" ? 110 : action == "fissure_charge" ? 170
                : action == "secretion" ? 100 : 180;
            string label = action == "bite" ? "불씨 물기" : action == "charge" ? "사나운 돌진"
                : action == "feather" ? "불꽃 깃털" : action == "dive" ? "잿바람 급습"
                : action == "scratch" ? "지열 긁기" : action == "fissure_charge" ? "균열 돌진"
                : action == "secretion" ? "뜨거운 분비액" : "열핵 분출";
            bool burn = action == "bite" || action == "feather" || action == "fissure_charge" || action == "secretion";
            PlayBasicAttack(actor, targetChoice, percent, label, burn, action == "charge"
                || action == "dive" || action == "fissure_charge" || action == "core");
            return true;
        }

        // 최초 튜토리얼 안내는 이 전투 Controller 안에서만 한 번 표시합니다. 재도전의 새 전투에서는 다시 학습할 수 있습니다.
        private bool overheatTutorialShown;
        /// <summary>단일 행동은 기존 도발·안정 선택을 사용합니다. 감시자만 생존 아군 최고 과열을 우선하고
        /// 광역은 각 대상을 한 번 때립니다. 직접 피해 뒤 과열 특수 피해는 별도 경계로 처리합니다.</summary>
        private IEnumerator PlayMain18HeatAction(Combatant actor, string action)
        {
            actionPlaying = true;
            SetCommandButtons(false);
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            var actorView = combatantViews[actor];
            actorView.MonsterAnimation?.PlaySkill();
            bool wave = action == "heat_wave";
            int percent = wave ? 55 : action == "heat_pressure" ? 105 : action == "heat_spray" ? 80 : 85;
            string label = wave ? "열기 파동" : action == "heat_pressure" ? "작열 압박" : action == "heat_spray" ? "열압 분사" : "열압 주입";
            Combatant[] targets;
            if (wave) targets = allies.LivingMembers.ToArray();
            else
            {
                IReadOnlyList<Combatant> choices = TargetResolver.ResolveHostileTargets(actor, allies,
                    action == "heat_spray" ? actor.BasicRange : TargetRangeType.Magic);
                // 도발 강제 대상을 포함한 공용 대상 규칙을 먼저 보존하고, 감시자는 허용 대상 중 최고 열을 고릅니다.
                if (action != "heat_spray" && choices.Count > 0)
                {
                    int high = choices.Max(statusEffects.GetOverheatStacks);
                    choices = choices.Where(x => statusEffects.GetOverheatStacks(x) == high).ToArray();
                }
                Combatant chosen = ChooseEnemyTarget(actor, choices);
                targets = chosen == null ? Array.Empty<Combatant>() : new[] { chosen };
            }
            messageText.text = $"{actor.DisplayName}의 {label}!";
            yield return new WaitForSeconds(.35f);
            int raw = statusEffects.ModifyOutgoingDamage(actor,
                (int)Math.Max(1L, ((long)actor.Attack * percent + 99L) / 100L), singleDirect: !wave);
            foreach (Combatant target in targets)
            {
                int damage = pathTraits.ApplyDirectDamage(statusEffects, actor, target, raw, areaAttack: wave);
                messageText.text = $"{actor.DisplayName}의 {label}! {target.DisplayName}에게 {damage} 피해.";
                if (!wave && target.IsAlive)
                {
                    int before = statusEffects.GetOverheatStacks(target);
                    int burst = statusEffects.ApplyOverheat(target);
                    RefreshCombatantViews(null);
                    yield return actionPresenter.PlayOverheatPulse(combatantViews[target].ActionRoot,
                        before == 2 ? "Burst" : "Apply");
                    if (statusEffects.GetOverheatStacks(target) == 2)
                        yield return actionPresenter.PlayOverheatPulse(combatantViews[target].ActionRoot, "High");
                    if (burst > 0) messageText.text = $"{target.DisplayName}의 과열 폭발! {burst} 피해, 과열 해제.";
                    if (!overheatTutorialShown && BattleEncounterContext.Spawn?.SpawnId == ProjectLimitless.World.Chapter2Main18Flow.BeetleEncounter)
                    {
                        overheatTutorialShown = true;
                        messageText.text = "과열은 최대 3중첩입니다. 3중첩 시 최대 HP의 8% 피해를 받고 초기화됩니다. 냉각약으로 제거할 수 있습니다.";
                        yield return new WaitForSeconds(1.6f);
                    }
                }
            }
            actorView.MonsterAnimation?.StopAttackAndReturnToIdle();
            RefreshCombatantViews(null);
            actionPlaying = false;
            FinishCurrentAction();
        }

        /// <summary>잿불 비산은 생존 대상을 각각 한 번만 때리고, 살아남은 대상에만 공용 화상을 저장합니다.</summary>
        private IEnumerator PlayChapter2Scatter(Combatant actor)
        {
            actionPlaying = true;
            SetCommandButtons(false);
            combatantViews[actor].MonsterAnimation?.PlaySkill();
            messageText.text = $"{actor.DisplayName}의 잿불 비산! 생존 아군 전체를 공격합니다.";
            yield return new WaitForSeconds(.45f);
            int raw = statusEffects.ModifyOutgoingDamage(actor,
                (int)Math.Max(1L, ((long)actor.Attack * 70L + 99L) / 100L));
            int burnRaw = (int)Math.Max(1L, ((long)actor.Attack * 30L + 99L) / 100L);
            foreach (Combatant target in allies.LivingMembers.ToArray())
            {
                int damage = pathTraits.ApplyDirectDamage(statusEffects, actor, target, raw, areaAttack: true);
                if (damage > 0 && target.IsAlive) statusEffects.ApplyOrRefreshBurn(target, burnRaw, 2);
            }
            combatantViews[actor].MonsterAnimation?.StopAttackAndReturnToIdle();
            RefreshCombatantViews(null);
            actionPlaying = false;
            FinishCurrentAction();
        }

        /// <summary>
        /// B2 전용 행동만 이곳에서 가로채고, 그 외 적은 기존 기본 공격·광역 공격 경로로 돌려보냅니다.
        /// 행동 종료는 공용 FinishCurrentAction을 거쳐 침묵·DoT·턴 순서가 기존 전투와 같게 흐릅니다.
        /// </summary>
        private bool TryPlayDungeonMonsterAction(Combatant actor, MonsterDefinition monster)
        {
            if (monster.MonsterId == "monster_silent_echo" && dungeonMonsters.CanEchoWhisper(actor))
            {
                Combatant target = ChooseEnemyTarget(actor,
                    TargetResolver.ResolveHostileTargets(actor, allies, TargetRangeType.Magic));
                if (target == null) return false;
                statusEffects.ApplyOrRefreshSilence(target);
                dungeonMonsters.StartEchoWhisperCooldown(actor);
                messageText.text = statusEffects.HasSilence(target)
                    ? $"{actor.DisplayName}의 침묵의 속삭임! {target.DisplayName}에게 침묵 1."
                    : $"{actor.DisplayName}의 침묵의 속삭임! {target.DisplayName}의 야수가 침묵을 막았습니다.";
                RefreshCombatantViews(null);
                FinishCurrentAction();
                return true;
            }
            if (monster.MonsterId == "monster_seal_guardian")
            {
                Combatant target = enemies.LivingMembers.FirstOrDefault(item => item != actor && !item.IsBoss &&
                    !dungeonMonsters.IsProtected(item));
                if (target == null) return false;
                if (!dungeonMonsters.TryProtect(actor, target)) return false;
                messageText.text = $"{actor.DisplayName}의 봉인의 장막! {target.DisplayName}이(가) 직접 피해 30%를 덜 받습니다.";
                RefreshCombatantViews(null);
                FinishCurrentAction();
                return true;
            }
            if (monster.MonsterId != "monster_silent_warden") return false;
            // 예고를 먼저 처리해야 60% 경계에 걸린 순간에도 약속한 '다음 보스 행동'에 충격이 옵니다.
            if (dungeonMonsters.IsShockPrepared)
            {
                StartCoroutine(PlayWardenShock(actor));
                return true;
            }
            if (dungeonMonsters.ShouldEnterPhaseTwo)
            {
                SummonWardenGuardians();
                messageText.text = "침묵의 파수꾼이 수호체 둘을 불러냈습니다. 파수의 장막이 펼쳐집니다.";
                RefreshCombatantViews(null);
                FinishCurrentAction();
                return true;
            }
            int pattern = dungeonMonsters.TakeBossPattern();
            if (pattern == 1)
            {
                Combatant target = ChooseEnemyTarget(actor,
                    TargetResolver.ResolveHostileTargets(actor, allies, TargetRangeType.Magic));
                if (target == null) return false;
                statusEffects.ApplyOrRefreshSilence(target);
                messageText.text = statusEffects.HasSilence(target)
                    ? $"{actor.DisplayName}의 침묵의 표식! {target.DisplayName}에게 침묵 1."
                    : $"{actor.DisplayName}의 침묵의 표식! {target.DisplayName}의 야수가 침묵을 막았습니다.";
                RefreshCombatantViews(null);
                FinishCurrentAction();
                return true;
            }
            if (pattern == 2)
            {
                dungeonMonsters.PrepareShock();
                messageText.text = "울림 없는 충격 준비! 다음 파수꾼 행동 전에 방어하거나 회복하세요.";
                RefreshCombatantViews(null);
                FinishCurrentAction();
                return true;
            }
            Combatant strikeTarget = ChooseEnemyTarget(actor,
                TargetResolver.ResolveHostileTargets(actor, allies, TargetRangeType.MeleePhysical));
            if (strikeTarget == null) return false;
            PlayBasicAttack(actor, strikeTarget, 110, "파수의 일격");
            return true;
        }

        /// <summary>기존 Formation 빈 전열 두 칸에 참가자를 더하고 전장·HP 목록을 같은 참조로 늘립니다.</summary>
        private void SummonWardenGuardians()
        {
            MonsterDefinition guardian = Resources.LoadAll<MonsterDefinition>("MonsterDefinitions")
                .FirstOrDefault(item => item.MonsterId == "monster_seal_guardian");
            var summoned = new List<Combatant>();
            for (int column = 1; column <= 2; column++)
            {
                BattleParticipantSetup setup = BattlePrototypeEncounterFactory.CreateSummonedGuardian(guardian, column);
                Combatant combatant = new Combatant(setup.Id, setup.DisplayName, BattleSide.Enemies, setup.Slot,
                    setup.MaxHp, setup.Attack, setup.Agility, setup.ActionPriority, setup.BasicRange, false);
                enemies.Place(combatant);
                participantSetups.Add(combatant, setup);
                CombatantView view = CreateCombatantView(battlefieldTransform, battleCanvasRect, battleFont,
                    combatant, BattleFormationLayout.Anchor(BattleSide.Enemies, setup.Slot.Row));
                combatantViews.Add(combatant, view);
                summoned.Add(combatant);
            }
            LayoutFormation(enemies);
            dungeonMonsters.EnterPhaseTwo(summoned);
            CreateHpRoster(hpHudTransform, battleFont, enemies, 6, 2, "적군 · HP");
        }

        /// <summary>예고 뒤 보스 자신의 다음 행동에서만 생존 아군 전체에 직접 피해를 한 번씩 줍니다.</summary>
        private IEnumerator PlayWardenShock(Combatant actor)
        {
            actionPlaying = true;
            SetCommandButtons(false);
            combatantViews[actor].MonsterAnimation?.PlayAttack();
            messageText.text = "울림 없는 충격! 생존 아군 전체가 공격받습니다.";
            yield return new WaitForSeconds(.45f);
            foreach (Combatant target in allies.LivingMembers.ToArray())
                pathTraits.ApplyDirectDamage(statusEffects, actor, target,
                    statusEffects.ModifyOutgoingDamage(actor,
                        (int)Math.Max(1L, ((long)actor.Attack * 130L + 99L) / 100L)), areaAttack: true);
            dungeonMonsters.CompleteShock();
            combatantViews[actor].MonsterAnimation?.StopAttackAndReturnToIdle();
            RefreshCombatantViews(null);
            actionPlaying = false;
            FinishCurrentAction();
        }

        private void PlayMonsterDirectAreaAttack(Combatant actor, MonsterDefinition monster)
        {
            actionPlaying = true;
            SetCommandButtons(false);
            RefreshCombatantViews(null);
            CombatantView actorView = combatantViews[actor];
            Combatant[] targets = allies.LivingMembers
                .Distinct(CombatantReferenceComparer.Instance)
                .ToArray();
            // 파티가 3명이라는 현재 화면 구성은 임시일 뿐입니다. 살아 있는 참가자를 매번 수집해야
            // 향후 6명 이상 편성에서도 누락 없이 같은 광역 공격 규칙이 적용됩니다. 독액 분사도 실제
            // Combatant 참조를 한 번만 남겨 같은 대상에게 직접 피해가 중복 적용되지 않게 합니다.
            RectTransform[] targetRects = targets.Select(item => combatantViews[item].ActionRoot).ToArray();
            Image[] targetImages = targets.Select(item => combatantViews[item].SpriteImage).ToArray();
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();

            Func<IReadOnlyList<int>> applyImpacts = () => targets.Select(target =>
                // 독·화상 틱은 상태이상 경로를 사용하지만 독액 분사는 전투 행동이 직접 HP를 깎는 공격입니다.
                // Origin을 명시해 수호의 맹세가 직접 공격만 보호하고 DoT는 보호하지 않는 경계를 검증합니다.
                pathTraits.ApplyDirectDamage(statusEffects, actor, target,
                    statusEffects.ModifyOutgoingDamage(actor, monster.DirectAreaAttackDamage), areaAttack: true)).ToArray();
            Action<IReadOnlyList<int>> onImpact = damages =>
            {
                messageText.text = $"{actor.DisplayName}의 {monster.DirectAreaAttackName}! 생존 아군 전체가 공격받았습니다.";
                RefreshCombatantViews(null);
            };
            Action onComplete = () =>
            {
                actorView.MonsterAnimation?.StopAttackAndReturnToIdle();
                foreach (Combatant target in targets) RestoreBattleIdle(combatantViews[target]);
                RestoreBattleIdle(actorView);
                actionPlaying = false;
                FinishCurrentAction();
            };

            actorView.MonsterAnimation?.PlayShoot();
            StartCoroutine(actionPresenter.PlayMonsterAreaAttack(actorView.ActionRoot, targetRects, targetImages,
                battleFont, monster.DirectAreaAttackName, applyImpacts, onImpact, onComplete));
        }

        /// <summary>
        /// 도발로 후보가 한 명이면 그 대상을 그대로 사용합니다.
        /// 평상시에는 적의 진형 열을 이용해 여러 유효 아군에게 공격이 분산되어 강제 타깃 여부를 확인할 수 있게 합니다.
        /// </summary>
        private static Combatant ChooseEnemyTarget(Combatant actor, IReadOnlyList<Combatant> targets)
        {
            if (targets == null || targets.Count == 0) return null;
            if (targets.Count == 1) return targets[0];
            int targetIndex = Mathf.Abs(actor.Slot.Column) % targets.Count;
            return targets[targetIndex];
        }
        /// <summary>
        /// 기본 공격 계산은 기존 Combatant에 맡기고, 공용 Presenter에는 표시 대상과 타격 시점만 전달합니다.
        /// 현재 1단계 범위에서는 플레이어와 초원 슬라임의 근거리 기본 공격에 같은 연출을 사용합니다.
        /// </summary>
        private void PlayBasicAttack(Combatant actor, Combatant target, int damagePercent = 100,
            string abilityName = null, bool inflictBurn = false, bool strongVisual = false)
        {
            actionPlaying = true;
            SetCommandButtons(false);
            RefreshCombatantViews(null);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            CombatantView actorView = combatantViews[actor];
            CombatantView targetView = combatantViews[target];
            actorView.CharacterAnimation?.PlayAttack();
            if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
            // 감전은 행동자의 "주는 피해"를 줄입니다. 기본 공격도 스킬과 같은 상태 저장소를 통과해야
            // 다음 행동 1회 감소가 공격 종류와 관계없이 일관되게 적용됩니다.
            Func<int> applyImpact = () => pathTraits.ApplyDirectDamage(statusEffects, actor, target,
                statusEffects.ModifyOutgoingDamage(actor,
                    (int)Math.Max(1L, ((long)actor.Attack * damagePercent + 99L) / 100L), singleDirect: true));
            Action<int> onImpact = damage =>
            {
                // 기본 공격 피해는 매 행동 그대로 적용하고, 독 부여만 공격자 자신의 별도 대기시간을 확인합니다.
                // 독 대상의 지속시간을 정화해도 공격자인 벌의 저장소는 건드리지 않으므로 정화 직후 재독을 막습니다.
                if (damage > 0 && target.IsAlive && participantSetups.TryGetValue(actor, out BattleParticipantSetup attackerSetup))
                {
                    int poisonActions = attackerSetup.MonsterDefinition?.BasicAttackPoisonActions ?? 0;
                    int poisonCooldown = attackerSetup.MonsterDefinition?.BasicAttackPoisonCooldownActions ?? 0;
                    if (poisonActions > 0 && monsterAbilities.CanInflictPoison(actor))
                    {
                        // 강한 독 때문에 부여가 거부되면 성공 쿨타임도 시작하지 않습니다.
                        if (statusEffects.ApplyOrRefreshPoison(target, poisonActions,
                            attackerSetup.MonsterDefinition.BasicAttackPoison, actor))
                            monsterAbilities.StartPoisonInflictionCooldown(actor, poisonCooldown);
                    }
                }
                ApplyOwlFirstChillAtImpact(actor, target, damage);
                if (Main26WispEncounter) ApplyMain26FrostbiteAtImpact(actor, target);
                if (Main28Encounter && actor.IsBoss && abilityName == "얼음 발톱" && damage > 0)
                    ShowMain28DamageVfx(target);
                if (inflictBurn && damage > 0 && target.IsAlive)
                    statusEffects.ApplyOrRefreshBurn(target,
                        (int)Math.Max(1L, ((long)actor.Attack * 30L + 99L) / 100L), 2);
                messageText.text = $"{actor.DisplayName}의 {abilityName ?? "공격"}! {target.DisplayName}에게 {damage} 피해.";
                RefreshCombatantViews(null);
            };
            Action onComplete = () =>
            {
                actorView.MonsterAnimation?.StopAttackAndReturnToIdle();
                RestoreBattleIdle(actorView);
                RestoreBattleIdle(targetView);
                actionPlaying = false;
                FinishCurrentAction();
            };

            // 독침벌처럼 Attack 시트를 가진 몬스터만 실제 공격 프레임으로 전환합니다.
            // 피해 계산과 이동 연출은 기존 Presenter가 그대로 담당하므로 독 효과를 미리 만들지 않습니다.
            if (strongVisual) actorView.MonsterAnimation?.PlaySkill();
            else if (actorView.MonsterAnimation != null) actorView.MonsterAnimation.PlayAttack(actorView.MonsterAnimation.UsesApprovedAttackTiming);

            // 직업 기본 공격만 고유 원화를 읽습니다. 적과 스킬의 공용 투사체 경로는 계속 사용합니다.
            combatantJobs.TryGetValue(actor, out JobDefinition actorJob);
            string allyJobId = actor.Side == BattleSide.Allies ? actorJob?.JobId : null;
            if (actor.BasicRange == TargetRangeType.RangedPhysical)
            {
                Sprite[] enemyFeather = actor.Side == BattleSide.Enemies && participantSetups.TryGetValue(actor, out var featherSetup)
                    ? BattleEnemyFeatherVisuals.Find(featherSetup.MonsterDefinition?.MonsterId)
                    : null;
                var frames = enemyFeather is { Length: > 0 } ? enemyFeather : LoadProjectileFrames(
                    allyJobId == "sharpshooter" ? "BattleProjectiles/Sharpshooter_Arrow" : "BattleProjectiles/GoldenArrow");
                StartCoroutine(actionPresenter.PlayProjectileAttack(
                    actorView.ActionRoot,
                    targetView.ActionRoot,
                    targetView.SpriteImage,
                    battleFont,
                    frames,
                    .08f,
                    .35f,
                    new Vector2(52f, 52f),
                    true,
                    Color.white,
                    BattleProjectileStyle.Arrow,
                    .2f,
                    applyImpact,
                    onImpact,
                    onComplete));
                return;
            }

            if (actor.BasicRange == TargetRangeType.Magic)
            {
                bool wispAttack = Main26WispEncounter && actor.Side == BattleSide.Enemies;
                bool healerAttack = actorJob?.JobId == "healer";
                string projectilePath = allyJobId == "healer" ? "BattleProjectiles/Healer_Light"
                    : allyJobId == "mage" ? "BattleProjectiles/Mage_BasicFire"
                    : healerAttack ? "BattleProjectiles/HealerMagicalProjectile" : "BattleProjectiles/Fireball";
                Sprite[] frames = null;
                if (!wispAttack && actor.Side == BattleSide.Enemies
                    && participantSetups.TryGetValue(actor, out var magicSetup)
                    && magicSetup.MonsterDefinition?.MonsterId == "ember_wraith")
                {
                    frames = BattleEnemyProjectileVisuals.LoadEmberWraithFireball();
                }

                StartCoroutine(actionPresenter.PlayProjectileAttack(
                    actorView.ActionRoot,
                    targetView.ActionRoot,
                    targetView.SpriteImage,
                    battleFont,
                    wispAttack ? Array.Empty<Sprite>() : frames is { Length: > 0 } ? frames : LoadProjectileFrames(projectilePath),
                    healerAttack ? .05f : .06f,
                    healerAttack ? .24f : .35f,
                    healerAttack ? new Vector2(72f, 72f) : new Vector2(52f, 52f),
                    true,
                    wispAttack ? new Color(.62f, .82f, 1f, .92f) : Color.white,
                    BattleProjectileStyle.Orb,
                    .26f,
                    applyImpact,
                    onImpact,
                    onComplete));
                return;
            }

            // 타격 시점은 외형과 맞추고, 애니메이터가 없으면 기존 조우 설정을 사용합니다.
            float impactSeconds = actorView.MonsterAnimation?.MeleeImpactSeconds
                ?? (participantSetups.TryGetValue(actor, out BattleParticipantSetup meleeSetup)
                    ? meleeSetup.MonsterDefinition?.MeleeImpactSeconds ?? 0f : 0f);
            StartCoroutine(actionPresenter.PlayMeleeAttack(
                actorView.ActionRoot,
                targetView.ActionRoot,
                targetView.SpriteImage,
                battleFont,
                applyImpact,
                onImpact,
                onComplete,
                actorView.MonsterAnimation == null || !actorView.MonsterAnimation.UsesApprovedAttackTiming ? null : (Func<bool>)(() => actorView.MonsterAnimation.IsAttackPlaying),
                strongVisual ? 0f : impactSeconds));
        }
        /// <summary>파일명 순서로 추출된 Projectile 프레임을 불러와 공용 Presenter에 전달합니다.</summary>
        private static Sprite[] LoadProjectileFrames(string resourcesPath)
        {
            return Resources.LoadAll<Sprite>(resourcesPath).OrderBy(sprite => sprite.name).ToArray();
        }
        /// <summary>공격 연출 뒤 필드 프레임이 아닌 진영별 전투 Idle Sprite를 다시 적용합니다.</summary>
        private static void RestoreBattleIdle(CombatantView view)
        {
            // 치명타 HUD 갱신에서 시작한 몬스터 전투불능 프레임을 공격 종료 시 덮지 않습니다.
            if (view?.MonsterAnimation != null && (view.LastHp <= 0 || view.MonsterAnimation.IsTimedHitPlaying)) return;

            if (view?.CharacterAnimation != null)
            {
                if (!view.CharacterAnimation.IsPlayerMotionPlaying) view.CharacterAnimation.PlayIdle();
                return;
            }
            if (view?.SpriteImage != null && !view.UsesPlaceholderVisual) view.SpriteImage.sprite = view.IdleSprite;
        }

        private void FinishCurrentAction()
        {
            if (activeOpportunityBlocked) return;
            if (!TryStartOpportunityEnd(currentActor)) return;
            int token = activeOpportunityId;
            // 행동 완료 뒤 기본 명령으로 돌아갈 때 이전 스킬의 Hover/포커스 정보가 되살아나지 않게 합니다.
            // 다음에 사용자가 스킬 메뉴를 다시 열고 버튼에 새로 포커스할 때만 설명이 표시됩니다.
            HideSkillDetailPopup();
            Combatant completedActor = currentActor;
            completedActor?.CompleteAction();
            // 감전과 침묵은 성공한 실제 행동을 마친 여기서만 소비합니다. 취소 입력은 이 메서드에
            // 도달하지 않으며, 감전은 광역 타격이 모두 끝날 때까지 피해 감소를 유지합니다.
            statusEffects.CompleteActorAction(completedActor);
            pathTraits.CompleteActorAction(completedActor);
            statusEffects.RemoveInvalidPersistentEffects(AllCombatants);
            // 독침 대기시간은 독 상태와 달리 공격자인 벌의 행동 종료에만 감소합니다. 다른 참가자 행동에서는
            // completedActor가 다른 Combatant이므로 해당 벌의 Dictionary 값에 접근하지 않습니다.
            monsterAbilities.CompleteActorAction(completedActor);
            monsterAbilities.RemoveInvalidCombatants(AllCombatants);
            chapter2Monsters.RemoveInvalidCombatants(AllCombatants);
            dungeonMonsters.CompleteActorAction(completedActor);
            dungeonMonsters.RemoveInvalidCombatants(AllCombatants);
            SetCommandButtons(false);
            if (completedActor != null && statusEffects.GetElectricRemaining(completedActor) > 0 &&
                combatantViews.TryGetValue(completedActor, out CombatantView electricView))
            {
                var electricStatus = statusEffects.GetElectricStatus(completedActor);
                string clipName = electricStatus == Chapter4ElectricStatus.ManaShortCircuit ? "Mana_Short_Circuit" : "Current_Disruption";
                string displayName = electricStatus == Chapter4ElectricStatus.ManaShortCircuit ? "마력 단락" : "전류 교란";
                Sprite[] frames = Resources.LoadAll<Sprite>("BattleStatusEffects/Chapter4/" + clipName)
                    .OrderBy(frame => frame.name, StringComparer.Ordinal).ToArray();
                actionPlaying = true;
                if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
                StartCoroutine(actionPresenter.PlayPoisonTick(electricView.ActionRoot, electricView.SpriteImage,
                    battleFont, frames, () => pathTraits.ObserveHealthChange(completedActor,
                        () => statusEffects.TickElectricStatus(completedActor)), damage =>
                    {
                        messageText.text = $"{completedActor.DisplayName}의 {displayName} 피해 {damage} · 남은 {statusEffects.GetElectricRemaining(completedActor)}회";
                        statusEffects.RemoveInvalidPersistentEffects(AllCombatants);
                        RefreshCombatantViews(null);
                    }, () =>
                    {
                        RestoreBattleIdle(electricView);
                        PlayOpportunityEndEffects(completedActor, false, token);
                    }, .1f, new Vector2(96f, 96f)));
                return;
            }
            PlayOpportunityEndEffects(completedActor, false, token);
        }

        // 정상/차단이 기존 화상→독→KO 꼬리를 공유하되 행동 성공 부수효과는 위에서만 호출합니다.
        private void PlayOpportunityEndEffects(Combatant completedActor, bool blocked, int token)
        {
            if (battleEnded || token != activeOpportunityId || completedOpportunityId == token || burnOpportunityId == token) return;
            burnOpportunityId = token;
            // 화상은 "대상 행동 종료 시" 피해이므로 CompleteAction 직후 확인합니다. 작은 불꽃과 피격이
            // 끝나기 전에는 actionPlaying을 유지해 입력과 정보 팝업이 다음 턴보다 먼저 열리지 않게 합니다.
            if (completedActor != null && statusEffects.HasActiveBurn(completedActor) && combatantViews.TryGetValue(completedActor, out CombatantView burnedView))
            {
                actionPlaying = true;
                RefreshCombatantViews(null);
                if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
                StartCoroutine(actionPresenter.PlayBurnTick(
                    burnedView.ActionRoot,
                    burnedView.SpriteImage,
                    battleFont,
                    statusEffects.UsesMageFireballVisual(completedActor) ? BattleMageApprovedVisuals.Projectile
                        : BattleFireballVisuals.LoadNonMageBurnTickFrames(),
                    () => pathTraits.ObserveHealthChange(completedActor,
                        () => statusEffects.ApplyBurnTickAtActionEnd(completedActor, out _)),
                    damage =>
                    {
                        int remaining = statusEffects.GetBurnRemaining(completedActor);
                        messageText.text = $"{completedActor.DisplayName}의 화상 피해 {damage}. 남은 화상 {remaining}회.";
                        statusEffects.RemoveInvalidPersistentEffects(AllCombatants);
                        RefreshCombatantViews(null);
                    },
                    () =>
                    {
                        RestoreBattleIdle(burnedView);
                        ContinueEndOfOpportunityEffects(completedActor, blocked, token);
                    }));
                return;
            }

            ContinueEndOfOpportunityEffects(completedActor, blocked, token);
        }

        /// <summary>
        /// 한 참가자에게 화상과 독이 함께 있어도 각각 정확히 한 번씩 순서대로 처리한 뒤 다음 턴으로 갑니다.
        /// 화상 처리 뒤 이 메서드를 다시 호출하므로 독을 건너뛰지 않으며, 어느 틱에서 전투불능이 되면
        /// RemoveInvalidPersistentEffects가 남은 해로운 상태와 UI를 즉시 지웁니다.
        /// </summary>
        private void ContinueEndOfOpportunityEffects(Combatant completedActor, bool blocked, int token)
        {
            if (battleEnded || token != activeOpportunityId || completedOpportunityId == token || poisonOpportunityId == token) return;
            poisonOpportunityId = token;
            statusEffects.RemoveInvalidPersistentEffects(AllCombatants);
            if (completedActor != null && statusEffects.HasActivePoison(completedActor) &&
                combatantViews.TryGetValue(completedActor, out CombatantView poisonedView))
            {
                actionPlaying = true;
                RefreshCombatantViews(null);
                if (actionPresenter == null) actionPresenter = gameObject.AddComponent<BattleActionPresenter>();
                string poisonName = statusEffects.GetPoisonDefinition(completedActor)?.DisplayName ?? "독";
                StartCoroutine(actionPresenter.PlayPoisonTick(
                    poisonedView.ActionRoot,
                    poisonedView.SpriteImage,
                    battleFont,
                    BattlePoisonVisuals.LoadTickFrames(),
                    () => pathTraits.ObserveHealthChange(completedActor,
                        () => statusEffects.ApplyPoisonTickAtActionEnd(completedActor, out _)),
                    damage =>
                    {
                        int remaining = statusEffects.GetPoisonRemaining(completedActor);
                        messageText.text = $"{completedActor.DisplayName}의 {poisonName} 피해 {damage}. 남은 {poisonName} {remaining}회.";
                        statusEffects.RemoveInvalidPersistentEffects(AllCombatants);
                        RefreshCombatantViews(null);
                    },
                    () =>
                    {
                        RestoreBattleIdle(poisonedView);
                        actionPlaying = false;
                        RefreshCombatantViews(null);
                        CompleteOpportunityEnd(completedActor, blocked, token);
                    }));
                return;
            }

            actionPlaying = false;
            RefreshCombatantViews(null);
            CompleteOpportunityEnd(completedActor, blocked, token);
        }

        private IEnumerator AdvanceAfterDelay() { yield return new WaitForSeconds(.65f); AdvanceTurn(); }

        private void EndBattle(string message, bool defeatedEncounteredMonster)
        {
            if (battleEnded) return;
            battleEnded = true;
            statusEffects.ClearOverheat();
            statusEffects.ClearColdStatuses();
            ResetOwlFirstChillPattern();
            dungeonMonsters.Clear();
            SetCommandButtons(false);
            if (defeatedEncounteredMonster)
            {
                // Scene 전환 뒤 ScriptableObject 참조가 달라져도 진입 시 보존한 stable ID로 정확한 조우만 진행합니다.
                if (!string.IsNullOrEmpty(BattleEncounterContext.StableEncounterId))
                    QuestService.NotifyEncounterWon(BattleEncounterContext.StableEncounterId);
                // 아무 전투가 아니라 지정된 조사 조우를 이겼을 때만 Main 02가 진행됩니다.
                MainQuest03EncounterBridge.NotifyVictory(BattleEncounterContext.StoryEncounterId);
                MainQuest04EncounterBridge.NotifyVictory(BattleEncounterContext.StoryEncounterId);
                MainQuest07EncounterBridge.NotifyVictory(BattleEncounterContext.StoryEncounterId);
                // 도망·패배 분기는 여기에 들어오지 않습니다. Chapter 2 검증 편성도 실제 출현한 종의
                // MonsterDefinition ID를 승리 후에만 기록하며, 분양 목록은 등록된 네 종만 보여 줍니다.
                if (!ProjectLimitless.World.Main24FrostOwlCandidate.IsEncounter)
                    BeastCompanionService.RecordVictory(participantSetups
                    .Where(pair => pair.Key.Side == BattleSide.Enemies && pair.Value.MonsterDefinition != null)
                    .Select(pair => pair.Value.MonsterDefinition.MonsterId));
                RecordAllyResources();
                // 실제 전투불능 몬스터를 stable MonsterDefinition으로 한 번 집계한 결과만 적용·표시·저장합니다.
                // 이름 문자열은 번역이나 개명으로 바뀔 수 있어 보상 판정 키로 사용하지 않습니다.
                RewardBundle rolledReward = BattleVictoryReward.Calculate(
                    true, GameSessionData.Level, enemies.Members, participantSetups);
                // 기존 완료 슬롯의 마도기신 재도전은 전용 결정만 지급합니다. 기존 첫 승리와 다른 전투 보상은 유지합니다.
                if (Chapter4BossEncounter && QuestService.GetState("main_38_chapter4") == QuestState.Completed)
                {
                    rolledReward.Experience = 0;
                    rolledReward.Currency = 0;
                }
                RewardApplicationResult application = rolledReward.ApplyBestEffort(keepUnclaimedLoot: true);
                RewardBundle appliedReward = application.AppliedReward;
                ExperienceGain gain = application.ExperienceGain;
                if (gain.LeveledUp)
                {
                    // 먼저 최종 Level을 확정한 뒤 새 능력치에서 MaxHP/MaxMP를 다시 계산하고, 실제로 성장한
                    // 플레이어 한 명만 그 새 최대치까지 회복합니다. 여러 레벨이 올라도 최종값으로 한 번 처리합니다.
                    CharacterGrowthStats newGrowth = CharacterGrowthCalculator.Calculate(GameSessionData.SelectedJobId, gain.Level);
                    int leveledMaxHp = EquipmentService.MaxHp(PartyResourceService.PlayerCharacterId,
                        CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, newGrowth));
                    if (GameSessionData.SelectedJobId == "sharpshooter")
                        leveledMaxHp = BeastCompanionService.GetEffectiveMaxHp(leveledMaxHp,
                            BeastCompanionService.GetEquippedId(PartyResourceService.PlayerCharacterId));
                    PartyResourceService.HealFully(PartyResourceService.PlayerCharacterId,
                        leveledMaxHp,
                        CharacterGrowthCalculator.CalculateMaxMp(GameSessionData.SelectedJobId, newGrowth));
                }
                // 승리 직후 EXP와 현재 HP/MP를 같은 슬롯에 저장합니다. 독·화상·도발·쿨타임 등은
                // Battle Runtime 객체와 함께 폐기되어 다음 전투나 SaveData로 넘어가지 않습니다.
                GameSaveService.SaveCurrentSession();
                Image shade = MakeImage(battleCanvasRect, "ResultShade", new Color(.015f, .025f, .045f, .64f));
                Stretch(shade.rectTransform);
                Image resultPanel = MakeImage(shade.transform, "VictoryResult", panel);
                ListButtonArt.Surface(resultPanel, "SharedBagBankUI/Panel_Outer");
                SetRect(resultPanel.rectTransform, Vector2.one * .5f, new Vector2(650, 378));
                Text title = MakeText(resultPanel.transform, "Title", "전투 승리!", battleFont, 29,
                    new Vector2(.5f, .91f), new Vector2(600, 38));
                title.color = gold;
                Image totals = MakeImage(resultPanel.transform, "RewardSummary", panel);
                ListButtonArt.Surface(totals, "SkillListV2/Panel_Detail");
                SetRect(totals.rectTransform, new Vector2(.5f, .71f), new Vector2(602, 61));
                MakeText(totals.transform, "Experience", $"획득 EXP   {appliedReward.Experience}", battleFont, 19,
                    new Vector2(.25f, .5f), new Vector2(270, 30));
                Image currencyIcon = MakeSpriteIcon(totals.transform, "CurrencyIcon", CurrencyPresentation.Icon,
                    new Vector2(.57f, .5f), new Vector2(30, 30));
                currencyIcon.color = CurrencyPresentation.IconTint;
                MakeText(totals.transform, "Currency", CurrencyPresentation.FormatAmount(appliedReward.Currency),
                    battleFont, 19, new Vector2(.75f, .5f), new Vector2(190, 30));
                var lootLines = new List<string> { "획득 아이템" };
                if (appliedReward.Items == null || appliedReward.Items.Length == 0)
                {
                    lootLines.Add(appliedReward.Experience == 0 && appliedReward.Currency == 0
                        ? "이번 전투에서 획득한 보상이 없습니다." : "없음");
                }
                else foreach (ItemReward item in appliedReward.Items)
                {
                    string name = ItemCatalog.TryGet(item.ItemId, out ItemDefinition definition) ? definition.DisplayName : item.ItemId;
                    lootLines.Add($"{name} ×{item.Count}");
                }
                if (InventoryService.HasPendingLoot) lootLines.Add("미수령 전리품은 소지품에서 받을 수 있습니다.");
                Text loot = MakeText(resultPanel.transform, "Loot", string.Join("\n", lootLines), battleFont, 17,
                    new Vector2(.5f, .455f), new Vector2(580, 105));
                loot.alignment = TextAnchor.UpperLeft;
                ListButtonArt.WrapText(loot, "SharedBagBankUI/");
                string experience = gain.Level >= CharacterGrowthCalculator.MaxLevel ? "최고 레벨" :
                    $"EXP {gain.CurrentExperience} / {ExperienceProgression.RequiredExp(gain.Level)}";
                if (gain.LeveledUp) experience += $"   ·   Lv.{gain.PreviousLevel} → Lv.{gain.Level}";
                Text growth = MakeText(resultPanel.transform, "Growth", experience, battleFont, 16,
                    new Vector2(.5f, .26f), new Vector2(580, 23));
                growth.alignment = TextAnchor.MiddleLeft;
                // 보상 표시는 이미 적용된 성장 결과에서 읽고 전투 보상과 저장 시점은 그대로 둡니다.
                var renewalArt = ApprovedRenewalArt.Instance;
                if (renewalArt?.BattleExperienceFill != null && gain.Level < CharacterGrowthCalculator.MaxLevel)
                {
                    float progress = Mathf.Clamp01((float)gain.CurrentExperience / ExperienceProgression.RequiredExp(gain.Level));
                    Image track = MakeImage(resultPanel.transform, "VictoryExperienceTrack", new Color(.08f, .1f, .13f));
                    BootstrapLoader.ApplySprite(track, renewalArt.BattleResourceTrack);
                    SetRect(track.rectTransform, new Vector2(.5f, .20f), new Vector2(580, 9));
                    Image fill = MakeImage(track.transform, "VictoryExperienceFill", Color.white);
                    BootstrapLoader.ApplySprite(fill, renewalArt.BattleExperienceFill);
                    fill.rectTransform.anchorMin = Vector2.zero;
                    fill.rectTransform.anchorMax = new Vector2(progress, 1);
                    fill.rectTransform.offsetMin = fill.rectTransform.offsetMax = Vector2.zero;
                }
                Button returnButton = MakeAuxiliaryButton(resultPanel.transform, "VictoryReturn", "필드로", battleFont,
                    new Vector2(.5f, .08f), BattleUiIconCatalog.Cancel,
                    () => BattleSceneFlow.ReturnToField(true));
                SetRect((RectTransform)returnButton.transform, new Vector2(.5f, .085f), new Vector2(320, 39));
                ListButtonArt.Bind(returnButton, "EquipmentIntegrated/PrimaryAction");
                if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(returnButton.gameObject);
                message = "승리! 결과를 확인한 뒤 필드로 돌아가세요.";
            }
            else
            {
                RecordAllyResources();
                // 전멸 뒤 0 HP 상태로 필드에 복귀하지 않도록 현재 파티 전체를 등록된 최대치로 회복합니다.
                // 이미 쓴 소모품은 공용 Inventory에 남고 몬스터 처치 알림은 승리 분기에서만 발생합니다.
                PartyResourceService.HealPartyFully();
                GameSessionData.ClearWorldPosition();
                if (GameSaveService.CurrentSlotIndex > 0)
                    GameSaveService.SaveCurrentSession(GameSessionData.LastSafeZoneSceneId,
                        GameSessionData.LastSafeZoneSpawnPointId);
                ShowDefeatResult();
            }
            messageText.text = message;
            if (Main28Encounter) RefreshMain28Presentation();
            if (Main26WispEncounter) RefreshMain26WispDisplay();
        }

        private void RecordAllyResources()
        {
            foreach (Combatant ally in allies.Members)
            {
                if (!participantSetups.TryGetValue(ally, out BattleParticipantSetup setup)) continue;
                // 표시 이름은 번역·개명될 수 있으므로 저장 키로 쓰지 않고 Encounter의 stable ID를 사용합니다.
                PartyResourceService.RecordBattleResult(setup.Id, ally.CurrentHp, ally.CurrentMp, ally.MaxHp, ally.MaxMp);
            }
        }

        private IEnumerator ReturnAfterDelay(bool defeatedEncounteredMonster)
        {
            yield return new WaitForSeconds(1.2f);
            BattleSceneFlow.ReturnToField(defeatedEncounteredMonster);
        }

        // 패배 뒤 기존 체크포인트로 돌아가기 전에 결과를 읽을 시간을 제공합니다.
        private void ShowDefeatResult()
        {
            Image shade = MakeImage(battleCanvasRect, "ResultShade", new Color(.015f, .025f, .045f, .64f));
            Stretch(shade.rectTransform);
            Image result = MakeImage(shade.transform, "DefeatResult", panel);
            ListButtonArt.Surface(result, "SharedBagBankUI/Panel_Outer");
            SetRect(result.rectTransform, Vector2.one * .5f, new Vector2(650, 265));
            MakeText(result.transform, "Title", "전투 패배", battleFont, 29,
                new Vector2(.5f, .81f), new Vector2(600, 38)).color = gold;
            MakeText(result.transform, "Rewards", "획득 보상 없음", battleFont, 19,
                new Vector2(.5f, .54f), new Vector2(580, 35));
            Button returnButton = MakeAuxiliaryButton(result.transform, "DefeatReturn", "돌아가기", battleFont,
                new Vector2(.5f, .22f), BattleUiIconCatalog.Cancel, BattleSceneFlow.ReturnAfterDefeat);
            SetRect((RectTransform)returnButton.transform, new Vector2(.5f, .22f), new Vector2(320, 39));
            ListButtonArt.Bind(returnButton, "EquipmentIntegrated/PrimaryAction");
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(returnButton.gameObject);
        }

        private void RefreshCombatantViews(IReadOnlyList<Combatant> attackable)
        {
            // 모든 Battle Action은 actionPlaying을 켠 뒤 전투 화면을 갱신합니다. 따라서 이 한 경계에서
            // 두 종류 정보 팝업을 함께 닫으면 Wolf뿐 아니라 기본 공격·치유·Projectile·광역 VFX도 보호됩니다.
            if (actionPlaying) SuppressInformationPopupsDuringAction();
            statusEffects.RemoveInvalidPersistentEffects(AllCombatants);
            attackable = ReconcileTargetSelection(attackable);
            foreach (KeyValuePair<Combatant, CombatantView> pair in combatantViews)
            {
                Combatant combatant = pair.Key;
                CombatantView view = pair.Value;
                bool targetSelection = attackable != null;
                bool canAttack = targetSelection && attackable.Contains(combatant) && (combatant.IsAlive || canSelectDefeated);
                bool canInspect = !battleEnded && !actionPlaying && currentActor != null && currentActor.IsPlayerControlled && !choosingSkill;
                if (view.CharacterAnimation != null)
                {
                    if (!combatant.IsAlive) view.CharacterAnimation.PlayDefeat();
                    else if (view.LastHp == 0) view.CharacterAnimation.PlayRevive();
                    else if (combatant.CurrentHp < view.LastHp) view.CharacterAnimation.PlayHit();
                }
                if (view.MonsterAnimation != null)
                {
                    if (!combatant.IsAlive && view.LastHp > 0) view.MonsterAnimation.PlayDefeat();
                    else if (combatant.CurrentHp < view.LastHp) view.MonsterAnimation.PlayHit();
                }
                view.LastHp = combatant.CurrentHp;
                view.HitArea.interactable = targetSelection ? canAttack : combatant.IsAlive && canInspect;
                Color normalVisual = view.UsesPlaceholderVisual ? new Color(.12f, .3f, .48f, 1f) : view.SpriteImage.sprite == null ? Color.clear : Color.white;
                view.SpriteImage.color = !combatant.IsAlive ? new Color(.35f, .35f, .4f, .45f) : targetSelection && !canAttack ? new Color(.42f, .45f, .5f, .42f) : normalVisual;
                // 평상시 회색 발판은 완전히 숨기고, 대상 선택 중 공격 가능한 참가자에게만 얇은 금색 선을 보여 줍니다.
                view.GroundMarker.gameObject.SetActive(canAttack);
                view.ActorGround.gameObject.SetActive(!canAttack && combatant == currentActor && combatant.IsAlive && view.ActorGround.sprite != null);
                view.FocusCorners.gameObject.SetActive(canAttack && combatant == focusedCombatant && view.FocusCorners.sprite != null);
                view.GroundMarker.color = view.GroundMarker.sprite != null ? Color.white : new Color(1f, .78f, .28f, .92f);
                view.TargetArrow.gameObject.SetActive(false);
                view.TurnMarker.gameObject.SetActive(combatant == currentActor && combatant.IsAlive);
                combatantJobs.TryGetValue(combatant, out JobDefinition statusJob);
                participantSetups.TryGetValue(combatant, out BattleParticipantSetup statusSetup);
                BattleCombatantStatusViewModel statusModel = BattleCombatantStatusViewModelFactory.Create(
                    combatant, statusJob, statusSetup, skillCooldowns, fighterResources, statusEffects, pathTraits);
                RefreshHpRow(combatant, statusModel);
            }
            if (Main28Encounter) RefreshMain28Presentation();
            else if (Chapter4BossEncounter) RefreshChapter4BossPresentation();
            else if (Main26WispEncounter) RefreshMain26WispDisplay();
            else if (bossTelegraphText != null)
            {
                string protectedNames = string.Join(", ", enemies.LivingMembers
                    .Where(item => !item.IsBoss && dungeonMonsters.IsProtected(item))
                    .Select(item => item.DisplayName));
                bossTelegraphText.text = dungeonMonsters.IsShockPrepared
                    ? "울림 없는 충격 준비 — 다음 파수꾼 행동 전에 방어·회복하세요" : string.Empty;
                if (dungeonMonsters.HasWardenBarrier)
                    bossTelegraphText.text += (bossTelegraphText.text.Length > 0 ? "\n" : "") +
                        "파수의 장막 — 보스가 받는 직접 피해 30% 감소";
                if (protectedNames.Length > 0)
                    bossTelegraphText.text += (bossTelegraphText.text.Length > 0 ? "\n" : "") +
                        $"봉인의 장막 — {protectedNames}: 직접 피해 30% 감소";
                if (snowStoatMarkedTarget != null && !snowStoatMarkedTarget.IsAlive)
                    snowStoatMarkedTarget = null;
                if (snowStoatMarkedTarget != null && enemies.LivingMembers.Any(
                    enemy => participantSetups.TryGetValue(enemy, out var setup) && setup.MonsterDefinition?.MonsterId == "snow_stoat"))
                    bossTelegraphText.text = $"달려들기 예고 · {snowStoatMarkedTarget.DisplayName}";
                bossTelegraphText.gameObject.SetActive(!string.IsNullOrEmpty(bossTelegraphText.text));
                if (main20Boss.Boss != null && main20Boss.Boss.IsAlive)
                {
                    bossTelegraphText.rectTransform.sizeDelta = new Vector2(930, 85);
                    bossTelegraphText.text = (main20Boss.PhaseTwo ? "열핵 폭주 / Phase2\n" : "Phase1\n") + main20Boss.Telegraph
                        + (string.IsNullOrEmpty(main20PhaseDirection) ? string.Empty : "\n" + main20PhaseDirection);
                    bossTelegraphText.gameObject.SetActive(true);
                }
            }
            SyncOwlChillVfx();
            RefreshHpRowHighlights(focusedCombatant ?? hoveredCombatant);
            if (!actionPlaying && detailCombatant != null) ShowDetailPopup(detailCombatant);
            if (messageText != null && !string.IsNullOrEmpty(pendingPathFeedback))
            {
                messageText.text = string.IsNullOrWhiteSpace(messageText.text)
                    ? pendingPathFeedback : $"{messageText.text}\n{pendingPathFeedback}";
                pendingPathFeedback = string.Empty;
            }
        }

        /// <summary>
        /// 일반 선택은 전투불능 후보를 제외하고, 부활 선택은 전투불능 후보만 유지합니다.
        /// 살아 있는 다음 후보가 있으면 키보드 포커스를 옮기고, 없으면 선택 단계만 종료합니다.
        /// 이는 유효 대상 판정을 새로 계산하는 기능이 아니라 이미 계산된 후보에서 전투불능 표시를 정리하는 UI 안전장치입니다.
        /// </summary>
        private IReadOnlyList<Combatant> ReconcileTargetSelection(IReadOnlyList<Combatant> attackable)
        {
            if (!choosingTarget || attackable == null) return attackable;

            List<Combatant> validTargets = attackable.Where(combatant => combatant != null && (canSelectDefeated ? !combatant.IsAlive : combatant.IsAlive)).ToList();
            selectableTargets = validTargets;
            if (validTargets.Count == 0)
            {
                bool returnToSkillMenu = targetSelectionReturnsToSkillMenu;
                choosingTarget = false;
                targetSelectionReturnsToSkillMenu = false;
                targetSelectedAction = null;
                SetCancelButtonVisible(false);
                if (returnToSkillMenu)
                {
                    ShowSkillMenu();
                    messageText.text = "현재 치유할 수 있는 살아 있는 아군이 없습니다.";
                    return null;
                }
                SetCommandButtons(true);
                messageText.text = "현재 지정할 수 있는 대상이 없습니다.";
                if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(attackButton.gameObject);
                return null;
            }

            if (focusedCombatant != null && !validTargets.Contains(focusedCombatant))
            {
                focusedCombatant = null;
                if (EventSystem.current != null)
                    EventSystem.current.SetSelectedGameObject(combatantViews[validTargets[0]].HitArea.gameObject);
            }
            return validTargets;
        }

        /// <summary>
        /// Combatant의 현재 HP를 고정 목록 행에 반영합니다. 전투 로직은 CurrentHp만 변경하고,
        /// 이 UI 메서드가 실제 비율을 0~1 범위로 바꿔 Bar의 가로 길이를 줄입니다.
        /// </summary>
        private void RefreshHpRow(Combatant combatant, BattleCombatantStatusViewModel statusModel)
        {
            if (!combatantHpRows.TryGetValue(combatant, out CombatantHpRow row)) return;
            row.Name.text = combatant.DisplayName + (combatant.IsAlive ? string.Empty : " [전투불능]");
            row.HpValue.text = row.MpValue == null
                ? $"{combatant.CurrentHp}/{combatant.MaxHp}" : $"HP {combatant.CurrentHp}/{combatant.MaxHp}";
            if (row.MpValue != null)
            {
                row.MpValue.text = $"MP {combatant.CurrentMp}/{combatant.MaxMp}";
                RectTransform mpRect = row.MpFill.rectTransform;
                mpRect.anchorMax = new Vector2(Mathf.Clamp01((float)combatant.CurrentMp / combatant.MaxMp), 1);
                mpRect.offsetMin = mpRect.offsetMax = Vector2.zero;
            }
            float healthRatio = combatant.MaxHp <= 0 ? 0f : Mathf.Clamp01((float)combatant.CurrentHp / combatant.MaxHp);
            RectTransform hpFillRect = row.HpFill.rectTransform;
            hpFillRect.anchorMin = Vector2.zero;
            hpFillRect.anchorMax = new Vector2(healthRatio, 1f);
            hpFillRect.offsetMin = Vector2.zero;
            hpFillRect.offsetMax = Vector2.zero;
            bool low = healthRatio <= .3f;
            var art = ApprovedRenewalArt.Instance;
            Sprite fill = low ? art?.BattleHpLow : art?.BattleHpNormal;
            row.HpFill.sprite = fill;
            row.HpFill.type = Image.Type.Simple;
            row.HpFill.color = fill != null ? Color.white :
                low ? new Color(.82f, .28f, .24f, 1f) : new Color(.25f, .72f, .46f, 1f);

            if (!combatant.IsAlive)
            {
                // 전투불능은 하나의 결과 상태이므로 도발·방어·행동 중·재사용 아이콘을 모두 끕니다.
                // 별도 결과 문구와 비입력 아이콘만 표시합니다. 확장 행에서는 아래 행의 가림을 피합니다.
                HideStatusBadges(row);
                row.FallenStatus.text = "전투불능";
                row.FallenStatus.color = new Color(.62f, .65f, .7f, 1f);
                bool expanded = row.Background.rectTransform.sizeDelta.y >= 80;
                RectTransform label = row.FallenStatus.rectTransform;
                label.anchorMin = label.anchorMax = new Vector2(.5f, expanded ? .29f : .19f);
                float size = expanded ? 14f : 12f;
                RectTransform icon = row.FallenIcon.rectTransform;
                icon.sizeDelta = Vector2.one * size;
                icon.anchoredPosition = new Vector2(-row.FallenStatus.preferredWidth * .5f - size * .5f - 3f, 0);
                row.FallenStatus.gameObject.SetActive(true);
                return;
            }

            row.FallenStatus.gameObject.SetActive(false);
            // HUD는 전투 값을 변경하지 않고 읽기 전용 ViewModel의 결과에 Sprite와 짧은 글자를 붙입니다.
            // 아이콘만으로 뜻을 전달하지 않도록 한글을 함께 두며, 상세 팝업은 기존 텍스트 중심 설명을 유지합니다.
            List<(string IconId, Sprite DirectIcon, string Label)> summaries = new List<(string, Sprite, string)>();
            if (statusEffects.HasIceShell(combatant)) summaries.Add((BattleUiIconCatalog.Defend, null, "갑각 닫힘"));
            if (combatant == currentActor) summaries.Add((BattleUiIconCatalog.Acting, null, "행동 중"));
            foreach (BattleStatusMarker marker in statusModel.Markers)
            {
                string iconId = marker.Id == "defend" ? BattleUiIconCatalog.Defend
                    : marker.Id == "taunt" ? BattleUiIconCatalog.Taunt
                    : marker.Id == "fighter.momentum" ? BattleUiIconCatalog.FighterMomentum
                    : marker.Id == "burn" ? BattleUiIconCatalog.Burn
                    : marker.Id == "poison" ? BattleUiIconCatalog.Poison
                    : marker.Id == "electric.current_disruption" ? BattleUiIconCatalog.CurrentDisruption
                    : marker.Id == "electric.mana_short_circuit" ? BattleUiIconCatalog.ManaShortCircuit
                    : marker.Id == "electric.conductive_mark" ? BattleUiIconCatalog.ConductiveMark
                    : marker.Id == "shock" ? BattleUiIconCatalog.Shock
                    : marker.Id == "silence" ? BattleUiIconCatalog.Silence
                    : marker.Id == "gaia" ? BattleUiIconCatalog.GaiaWall
                    : marker.Id == "iron_wall" ? BattleUiIconCatalog.IronWall
                    : marker.Id == "guardian_cover" ? BattleUiIconCatalog.GuardianCover : null;
                // path.* 상태에는 길 정의가 참조하는 승인 능력 원화를 씁니다. 아이콘이 없어도 한글 상태명은 남아
                // 색상이나 그림만으로 전투 정보를 판단하지 않게 합니다.
                Sprite traitIcon = marker.Id == "overheat" ? Resources.Load<Sprite>("Main18/UI/Status_Overheat")
                    : BattleApprovedColdAssets.IsCold(marker.Id) ? BattleApprovedColdAssets.Icon(marker.Id)
                    : marker.Id.StartsWith("path.", StringComparison.Ordinal) ? PathPresentationResolver.FindTraitIcon(marker.Id) : null;
                summaries.Add((iconId, traitIcon, marker.DisplayText));
            }
            // ViewModel이 계산된 남은 턴과 총 턴을 함께 주므로 HUD는 숫자를 바꾸지 않고 그림만 고릅니다.
            // Sprite 파일이 빠진 경우 RefreshStatusBadges가 아이콘만 숨기고 같은 재사용 텍스트를 유지합니다.
            summaries.AddRange(statusModel.Cooldowns.Select(cooldown =>
                (BattleUiIconCatalog.GetCooldownIconId(cooldown.RemainingTurns, cooldown.TotalTurns),
                    (Sprite)null, $"{cooldown.SkillName} {cooldown.RemainingTurns}턴")));
            RefreshStatusBadges(row, summaries);
            // 상세 팝업은 기존 전체 문구를 유지합니다. 배지는 스킬명과 남은 턴으로 폭을 줄이고
            // 냉기·길 특성·재사용 대기는 14px 두 줄을 사용합니다.
            bool hasExpandedStatus = statusModel.Cooldowns.Count > 0 || statusModel.Markers.Any(marker =>
                BattleApprovedColdAssets.IsCold(marker.Id) || marker.Id.StartsWith("path.", StringComparison.Ordinal)
                || marker.Id.StartsWith("electric.", StringComparison.Ordinal));
            if (hasExpandedStatus || row.Background.rectTransform.sizeDelta.y >= 80) ApplyExpandedStatusRow(row);
        }

        /// <summary>
        /// 상태 자료와 미리 만든 배지 자리를 순서대로 연결합니다. Sprite가 없으면 해당 Image만 숨기고
        /// 텍스트 폭을 넓혀 표시하므로, 외부 에셋 누락이 전투 입력이나 상태 판정에 영향을 주지 않습니다.
        /// </summary>
        private void RefreshStatusBadges(CombatantHpRow row, IReadOnlyList<(string IconId, Sprite DirectIcon, string Label)> summaries)
        {
            for (int index = 0; index < row.StatusBadges.Count; index++)
            {
                BattleHudStatusBadge badge = row.StatusBadges[index];
                if (index >= summaries.Count)
                {
                    badge.Root.SetActive(false);
                    continue;
                }

                (string iconId, Sprite directIcon, string label) = summaries[index];
                Sprite sprite = directIcon != null ? directIcon : BattleUiIconCatalog.Load(iconId);
                badge.Icon.sprite = sprite;
                badge.Icon.gameObject.SetActive(sprite != null);
                badge.Label.text = label;
                SetRect(badge.Label.rectTransform, sprite == null ? new Vector2(.5f, .5f) : new Vector2(.62f, .5f),
                    sprite == null ? new Vector2(64, 13) : new Vector2(50, 13));
                badge.Root.SetActive(true);
            }
        }

        private static void HideStatusBadges(CombatantHpRow row)
        {
            foreach (BattleHudStatusBadge badge in row.StatusBadges) badge.Root.SetActive(false);
        }

        private void UpdateTimeline()
        {
            var upcoming = turnOrder.Upcoming.Take(timelineUpcoming.Count).ToArray();
            timelineText.text = $"<color=#FFD66F><b>현재 행동</b></color>\n{currentActor.DisplayName}";
            for (int i = 0; i < timelineUpcoming.Count; i++)
            {
                Text label = timelineUpcoming[i];
                label.transform.parent.gameObject.SetActive(i < upcoming.Length);
                if (i < upcoming.Length) label.text = upcoming[i].DisplayName;
            }
            if (upcoming.Length == 0)
            {
                Text first = timelineUpcoming[0];
                first.transform.parent.gameObject.SetActive(true);
                first.text = "다음 라운드";
            }
        }

        private void SetCommandButtons(bool enabled)
        {
            enabled = enabled && !statusEffects.IsColdActionBlocked(currentActor);
            // 두 줄 메뉴가 안내/실패 이유를 가리지 않도록 스킬 선택 중에는 안내를 패널 위로 올립니다.
            if (messageText != null)
            {
                SetRect(messageText.rectTransform, new Vector2(.5f, .85f), new Vector2(1030, 26));
                messageText.alignment = choosingTarget || choosingSkill || choosingItem ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter;
                messageText.transform.SetAsLastSibling();
            }
            if (enabled) commandMenuHidden = false;
            else if (choosingSkill || choosingItem || choosingTarget) commandMenuHidden = true;
            foreach (Selectable selectable in commandButtons)
            {
                // 명령 패널 전체에는 취소·스킬 목록도 있으므로 기본 버튼만 끕니다. 비활성 GameObject는
                // 렌더링·Raycast·자동 Navigation에서 제외되며 OnDisable이 이전 선택 강조도 정리합니다.
                if (commandMenuHidden && EventSystem.current?.currentSelectedGameObject == selectable.gameObject)
                    EventSystem.current.SetSelectedGameObject(null);
                selectable.interactable = enabled && !commandMenuHidden;
                selectable.gameObject.SetActive(!commandMenuHidden);
            }
            if (!enabled) return;

            if (Chapter4BossEncounter && fleeButton != null)
            {
                if (currentActor?.Side == BattleSide.Allies && chapter4Overload) chapter4AllyOpportunity = true;
                fleeButton.interactable = chapter4Overload && !chapter4Cutoff;
            }

            // 방어의 기존 Invalid Action UX처럼 스킬도 누를 수 있는 상태로 두고 흐린 색과 안내를
            // 함께 제공합니다. 단순 비활성 버튼은 키보드 포커스가 사라져 이유를 알 수 없습니다.
            if (skillButton != null)
            {
                bool silenceBlocksSkill = statusEffects.HasSilence(currentActor);
                ColorBlock skillColors = ColorBlock.defaultColorBlock;
                if (silenceBlocksSkill)
                {
                    Color unavailable = new Color(.42f, .45f, .5f, 1f);
                    skillColors.normalColor = unavailable;
                    skillColors.highlightedColor = unavailable;
                    skillColors.selectedColor = unavailable;
                    skillColors.pressedColor = new Color(.36f, .38f, .42f, 1f);
                }
                skillButton.colors = skillColors;
            }
            if (defendButton == null) return;

            bool strongerDefenseBlocksDefend = statusEffects.HasStrongerSelfDefense(currentActor);
            // interactable=false로 만들면 마우스 클릭과 키보드 Submit이 모두 사라져 차단 이유를 안내할 수
            // 없습니다. 입력은 Defend()까지 전달하되 색상을 비활성처럼 바꿔 "사용 불가"를 미리 보여 줍니다.
            ColorBlock colors = ColorBlock.defaultColorBlock;
            if (strongerDefenseBlocksDefend)
            {
                Color unavailable = new Color(.42f, .45f, .5f, 1f);
                colors.normalColor = unavailable;
                colors.highlightedColor = unavailable;
                colors.selectedColor = unavailable;
                colors.pressedColor = new Color(.36f, .38f, .42f, 1f);
            }
            defendButton.colors = colors;
        }

        private Button MakeCommandButton(Transform parent, string name, string iconId, string label, Font font, Vector2 anchor, Action action)
        {
            GameObject obj = new GameObject(name, typeof(Image), typeof(Button), typeof(Outline)); obj.transform.SetParent(parent, false); SetRect(obj.GetComponent<RectTransform>(), anchor, new Vector2(224, 42));
            Image image = obj.GetComponent<Image>(); image.color = new Color(.12f, .32f, .5f, 1f);
            Button button = obj.GetComponent<Button>(); button.targetGraphic = image; button.onClick.AddListener(() => action()); button.colors = ColorBlock.defaultColorBlock;
            obj.GetComponent<Outline>().enabled = false;
            ListButtonArt.Bind(button, "EquipmentIntegrated/PrimaryAction");
            // 실제 Kenney Sprite를 텍스트보다 작은 18px 보조 요소로 왼쪽에 둡니다. preserveAspect를 켜서
            // 검이나 방패의 원본 비율을 유지하고, 기존 170×40 클릭 영역은 키우지 않습니다.
            MakeSpriteIcon(obj.transform, "Icon", BattleUiIconCatalog.Load(iconId), new Vector2(.22f, .5f), new Vector2(18, 18));
            Text text = MakeText(obj.transform, "Label", label, font, 18, new Vector2(.62f, .5f), new Vector2(112, 34)); text.fontStyle = FontStyle.Bold;
            commandButtons.Add(button); return button;
        }

        /// <summary>메인 명령과 구분되는 작은 보조 버튼을 만듭니다. 취소는 전투 행동이 아니라 UI 단계만 되돌립니다.</summary>
        private Button MakeAuxiliaryButton(Transform parent, string name, string label, Font font, Vector2 anchor, string iconId, Action action)
        {
            GameObject obj = new GameObject(name, typeof(Image), typeof(Button), typeof(Outline));
            obj.transform.SetParent(parent, false);
            SetRect(obj.GetComponent<RectTransform>(), anchor, new Vector2(118, 36));
            Image image = obj.GetComponent<Image>();
            image.color = new Color(.22f, .25f, .3f, 1f);
            Button button = obj.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => action());
            Outline outline = obj.GetComponent<Outline>();
            outline.effectColor = new Color(.65f, .72f, .8f, 1f);
            outline.effectDistance = new Vector2(1, -1);
            MakeSpriteIcon(obj.transform, "Icon", BattleUiIconCatalog.Load(iconId), new Vector2(.2f, .5f), new Vector2(16, 16));
            Text text = MakeText(obj.transform, "Label", label, font, 16, new Vector2(.62f, .5f), new Vector2(76, 30));
            text.fontStyle = FontStyle.Bold;
            return button;
        }

        /// <summary>
        /// Unity UI Image에 외부 Sprite를 연결하는 공통 도우미입니다. Sprite가 없으면 빈 사각형을 보여 주지
        /// 않도록 Image만 숨기며, 한글 Label은 별도 오브젝트라 그대로 남습니다.
        /// </summary>
        private Image MakeSpriteIcon(Transform parent, string name, Sprite sprite, Vector2 anchor, Vector2 size)
        {
            GameObject obj = new GameObject(name, typeof(Image));
            obj.transform.SetParent(parent, false);
            Image image = obj.GetComponent<Image>();
            image.sprite = sprite;
            image.color = focusGold;
            image.preserveAspect = true;
            image.raycastTarget = false;
            SetRect(image.rectTransform, anchor, size);
            image.gameObject.SetActive(sprite != null);
            return image;
        }

        /// <summary>
        /// BattleSkillDefinition이 가진 아이콘 ID를 실제 Sprite로 바꾸어 스킬 이름 왼쪽에 놓습니다.
        /// 이 메서드는 "도발인지 정조준인지"를 판단하지 않습니다. 데이터가 전달한 ID만 읽기 때문에
        /// 새 직업 스킬이 늘어나도 메뉴 배치 코드를 계속 수정하지 않아도 됩니다.
        /// Sprite를 찾지 못하면 아이콘만 숨기고 한글 이름을 가운데 표시해 조작 기능은 유지합니다.
        /// </summary>
        private Button MakeSkillMenuButton(Transform parent, string name, string label, string iconId,
            Vector2 anchor, Action action, BattleSkillDefinition skill = null)
        {
            GameObject obj = new GameObject(name, typeof(Image), typeof(Button), typeof(Outline));
            obj.transform.SetParent(parent, false);
            SetRect(obj.GetComponent<RectTransform>(), anchor, new Vector2(225, 48));
            Image image = obj.GetComponent<Image>();
            image.color = new Color(.1f, .27f, .43f, 1f);
            Button button = obj.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => action());
            Outline outline = obj.GetComponent<Outline>();
            outline.effectColor = gold;
            outline.effectDistance = new Vector2(1, -1);
            ListButtonArt.Bind(button, "SkillListV2/Slot");
            outline.enabled = false;
            Sprite iconSprite = BattleUiIconCatalog.LoadSkillButtonIcon(iconId);
            bool hasIcon = iconSprite != null;
            if (hasIcon)
            {
                // 18px 아이콘은 현재 225x48 버튼 안에서 보조 정보로 읽히면서도 버튼 크기를 늘리지 않습니다.
                MakeSpriteIcon(obj.transform, "SkillIcon", iconSprite, new Vector2(.14f, .5f), new Vector2(18, 18));
            }
            Text text = MakeText(obj.transform, "Label", label, battleFont, 15,
                hasIcon ? new Vector2(.6f, .5f) : Vector2.one * .5f,
                hasIcon ? new Vector2(174, 44) : new Vector2(215, 44));
            text.fontStyle = FontStyle.Bold;
            if (skill != null)
            {
                // PointerEnter/Exit은 마우스, Select/Deselect는 키보드·게임패드 포커스입니다.
                // 어느 입력이든 같은 BattleSkillDefinition을 전달하므로 UI에 스킬 이름 비교가 생기지 않습니다.
                EventTrigger trigger = obj.AddComponent<EventTrigger>();
                AddTrigger(trigger, EventTriggerType.PointerEnter, _ => OnSkillPointerEnter(skill));
                AddTrigger(trigger, EventTriggerType.PointerExit, _ => OnSkillPointerExit(skill));
                AddTrigger(trigger, EventTriggerType.Select, _ => OnSkillFocused(skill));
                AddTrigger(trigger, EventTriggerType.Deselect, _ => OnSkillFocusLost(skill));
            }
            return button;
        }
        private static void CreateEventSystem() { if (EventSystem.current != null) return; InputSystemUIInputModule module = new GameObject("EventSystem", typeof(EventSystem)).AddComponent<InputSystemUIInputModule>(); module.AssignDefaultActions(); }
        private static void CreateCameraIfMissing()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                var root = new GameObject("Main Camera");
                root.tag = "MainCamera";
                root.transform.position = new Vector3(0, 0, -10);
                camera = root.AddComponent<Camera>();
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.orthographic = true;
            }
            camera.backgroundColor = new Color(.018f, .03f, .06f, 1f);
            // 전투 씬 또는 예비 카메라에서 활성 리스너가 없을 때만 추가합니다.
            if (!FindObjectsByType<AudioListener>().Any(listener => listener.isActiveAndEnabled))
            {
                AudioListener listener = camera.GetComponent<AudioListener>();
                if (listener == null) camera.gameObject.AddComponent<AudioListener>();
                else listener.enabled = true;
            }
        }
        private static void AddTrigger(EventTrigger trigger, EventTriggerType type, Action<BaseEventData> action) { EventTrigger.Entry entry = new EventTrigger.Entry { eventID = type }; entry.callback.AddListener(data => action(data)); trigger.triggers.Add(entry); }
        private static Text MakeText(Transform parent, string name, string value, Font font, int size, Vector2 anchor, Vector2 dimensions) { GameObject obj = new GameObject(name, typeof(Text)); obj.transform.SetParent(parent, false); Text text = obj.GetComponent<Text>(); text.font = font; text.fontSize = size; text.color = Color.white; text.alignment = TextAnchor.MiddleCenter; text.text = value; text.raycastTarget = false; SetRect(text.rectTransform, anchor, dimensions); return text; }
        private static Image MakeImage(Transform parent, string name, Color color) { GameObject obj = new GameObject(name, typeof(Image)); obj.transform.SetParent(parent, false); Image image = obj.GetComponent<Image>(); image.color = color; image.raycastTarget = false; return image; }
        private static Outline AddOutline(GameObject target, Color color, float distance) { Outline outline = target.AddComponent<Outline>(); outline.effectColor = color; outline.effectDistance = new Vector2(distance, -distance); return outline; }
        private static void SetRect(RectTransform rect, Vector2 anchor, Vector2 size) { rect.anchorMin = anchor; rect.anchorMax = anchor; rect.pivot = Vector2.one * .5f; rect.anchoredPosition = Vector2.zero; rect.sizeDelta = size; }
        private static void Stretch(RectTransform rect) { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero; }
    }
}
