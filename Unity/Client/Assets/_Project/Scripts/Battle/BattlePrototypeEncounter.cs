using System;
using System.Collections.Generic;
using System.Linq;
using ProjectLimitless.Core;
using ProjectLimitless.Monster;

namespace ProjectLimitless.Battle
{
    /// <summary>전투 화면이 참가자의 출처와 무관하게 표시 방법을 선택할 수 있도록 하는 임시 Visual 구분입니다.</summary>
    public enum BattleParticipantVisualType
    {
        Player,
        PrototypeCompanion,
        EncounterMonster
    }

    /// <summary>
    /// 한 전투 참가자를 생성하는 데 필요한 값만 보관합니다.
    /// 향후 CompanionDefinition이나 필드 Encounter 데이터가 생기면 이 형식으로 변환해 같은 전투 생성 흐름을 재사용합니다.
    /// </summary>
    public sealed class BattleParticipantSetup
    {
        public BattleParticipantSetup(string id, string displayName, string jobId, BattleSide side, FormationSlot slot,
            int maxHp, int attack, int agility, int actionPriority, TargetRangeType basicRange,
            bool playerControlled, BattleParticipantVisualType visualType, string placeholderLabel = "",
            MonsterDefinition monsterDefinition = null, string pathId = "", bool isBoss = false)
        {
            Id = id;
            DisplayName = displayName;
            JobId = jobId ?? string.Empty;
            Side = side;
            Slot = slot;
            MaxHp = maxHp;
            Attack = attack;
            Agility = agility;
            ActionPriority = actionPriority;
            BasicRange = basicRange;
            IsPlayerControlled = playerControlled;
            VisualType = visualType;
            PlaceholderLabel = placeholderLabel ?? string.Empty;
            MonsterDefinition = monsterDefinition;
            PathId = pathId ?? string.Empty;
            IsBoss = isBoss;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public string JobId { get; }
        public BattleSide Side { get; }
        public FormationSlot Slot { get; }
        public int MaxHp { get; }
        public int Attack { get; }
        public int Agility { get; }
        public int ActionPriority { get; }
        public TargetRangeType BasicRange { get; }
        public bool IsPlayerControlled { get; }
        public BattleParticipantVisualType VisualType { get; }
        public string PlaceholderLabel { get; }
        public MonsterDefinition MonsterDefinition { get; }
        /// <summary>NPC 이름이 바뀌어도 고정 길이 유지되도록 참가자 데이터에 안정적인 ID를 보관합니다.</summary>
        public string PathId { get; }
        public bool IsBoss { get; }
    }

    /// <summary>아군과 적 참가자 목록을 함께 전달하는 Encounter 단위 데이터입니다.</summary>
    public sealed class BattleEncounterSetup
    {
        public BattleEncounterSetup(IReadOnlyList<BattleParticipantSetup> allies, IReadOnlyList<BattleParticipantSetup> enemies)
        {
            Allies = allies ?? Array.Empty<BattleParticipantSetup>();
            Enemies = enemies ?? Array.Empty<BattleParticipantSetup>();
        }

        public IReadOnlyList<BattleParticipantSetup> Allies { get; }
        public IReadOnlyList<BattleParticipantSetup> Enemies { get; }
    }

    /// <summary>
    /// 정식 동료·파티 편성·다중 필드 조우 데이터가 생기기 전 3대3 전투를 검증하기 위한 구성입니다.
    /// 전투 컨트롤러와 분리되어 있어 정식 데이터가 준비되면 이 Factory만 교체할 수 있습니다.
    /// </summary>
    public static class BattlePrototypeEncounterFactory
    {
        private const int SlimeBaseAttack = 10;
        /// <summary>북부 지정 조우는 기존 파티를 유지하면서 승인된 몬스터 한 마리만 배치합니다.</summary>
        public static BattleEncounterSetup CreateNorthStoryEncounter(string name,string job,string path,
            int hp,int attack,int agility,MonsterDefinition monster)
        {
            var party=CreateThreeVsThree(name,job,path,hp,attack,agility,null,null,monster);
            return new BattleEncounterSetup(party.Allies,new[]{CreateMonster(monster,monster.MonsterId,
                monster.DisplayName,(monster.MonsterId == "frost_owl" || monster.MonsterId == "blizzard_wisp") ? FormationRow.Rear : FormationRow.Front,0,monster.BattleAgility)});
        }
        // 일반 북부 조우는 필드 개체 하나가 가진 명시 편성을 읽습니다. 혼합전 참가자도 원래 정의를 사용합니다.
        internal static BattleEncounterSetup CreateChapter4Formation(string name, string job, string path,
            int hp, int attack, int agility, FieldMonsterSpawnDefinition spawn)
        {
            var party = CreateThreeVsThree(name, job, path, hp, attack, agility, null, null, spawn.Monster);
            var enemies = new List<BattleParticipantSetup>();
            foreach (var monster in new[] { spawn.Monster, spawn.FormationCompanion })
            {
                if (monster == null) continue;
                var row = monster.MonsterId == "lightning_spider" || monster.MonsterId == "mana_watcher"
                    ? FormationRow.Rear : FormationRow.Front;
                int column = enemies.Count(enemy => enemy.Slot.Row == row);
                var range = row == FormationRow.Rear ? TargetRangeType.RangedPhysical : TargetRangeType.MeleePhysical;
                enemies.Add(new BattleParticipantSetup(monster.MonsterId, monster.DisplayName, string.Empty,
                    BattleSide.Enemies, new FormationSlot(row, column), monster.MaxHp,
                    monster.BattleAttackPercent / 10, monster.BattleAgility, 0, range, false,
                    BattleParticipantVisualType.EncounterMonster, monsterDefinition: monster,
                    isBoss: monster.MonsterId == "arcane_war_machine"));
            }
            return new BattleEncounterSetup(party.Allies, enemies);
        }

        internal static BattleEncounterSetup CreateSpawnFormation(string name, string job, string path,
            int hp, int attack, int agility, FieldMonsterSpawnDefinition spawn)
        {
            var solo = CreateNorthStoryEncounter(name, job, path, hp, attack, agility, spawn.Monster);
            var companion = spawn.FormationCompanion;
            if (companion == null) return solo;
            FormationRow row = companion.MonsterId == "frost_owl" ? FormationRow.Rear : FormationRow.Front;
            int column = solo.Enemies[0].Slot.Row == row ? 1 : 0;
            return new BattleEncounterSetup(solo.Allies, new[]
            {
                solo.Enemies[0],
                CreateMonster(companion, companion.MonsterId, companion.DisplayName, row, column, companion.BattleAgility)
            });
        }

        internal static BattleEncounterSetup CreateMain28(string name, string job, string path,
            int hp, int attack, int agility, MonsterDefinition boss)
        {
            var party = CreateThreeVsThree(name, job, path, hp, attack, agility, null, null, boss);
            return new BattleEncounterSetup(party.Allies.Take(3).ToArray(), new[]
            {
                CreateMonster(boss, boss.MonsterId, boss.DisplayName, FormationRow.Front, 0, boss.BattleAgility, true)
            });
        }

        public const string GraveWightOneValidationId = "validation_grave_wight_one";
        public const string GraveWightTwoValidationId = "validation_grave_wight_two";

        public static BattleEncounterSetup CreateThreeVsThree(string playerName, string playerJobId,
            int playerMaxHp, int playerAttack, int playerAgility, MonsterDefinition slime, MonsterDefinition venomBee,
            MonsterDefinition encounteredMonster) =>
            CreateThreeVsThree(playerName, playerJobId, string.Empty, playerMaxHp, playerAttack, playerAgility,
                slime, venomBee, encounteredMonster);

        public static BattleEncounterSetup CreateThreeVsThree(string playerName, string playerJobId, string playerPathId,
            int playerMaxHp, int playerAttack, int playerAgility, MonsterDefinition slime, MonsterDefinition venomBee,
            MonsterDefinition encounteredMonster)
        {
            var allies = new List<BattleParticipantSetup>();
            allies.Add(new BattleParticipantSetup("player", playerName, playerJobId, BattleSide.Allies,
                    CompanionRosterService.GetSlot("player"), playerMaxHp, playerAttack, playerAgility, 0,
                    ResolveBasicRange(playerJobId), true, BattleParticipantVisualType.Player, pathId: playerPathId));
            // Main15 임시 동행은 저장된 편성을 바꾸지 않고 이 전투에서 두 번째 선택 동료 자리만 빌립니다.
            // 정식 해금 뒤에는 일반 명단 규칙으로 돌아가며 Player+동료 2명 제한을 유지합니다.
            bool main15Temporary = ProjectLimitless.World.Chapter2IntroFlow.SerinTemporarilyPresent &&
                QuestService.ActiveMainQuest?.Definition.QuestId == ProjectLimitless.World.Chapter2Main15Flow.QuestId;
            string[] selectedCompanions = CompanionRosterService.ActivePartyCharacterIds
                .Take(main15Temporary ? 1 : CompanionRosterService.SoloCompanionLimit).ToArray();
            foreach (string id in selectedCompanions)
            {
                CompanionDefinition definition = CompanionCatalog.Find(id);
                if (definition != null) allies.Add(definition.CreateParticipant(CompanionRosterService.GetSlot(id)));
            }
            if (ProjectLimitless.World.Chapter2IntroFlow.SerinTemporarilyPresent)
            {
                CompanionDefinition serin = CompanionCatalog.Find(ProjectLimitless.World.Chapter2IntroFlow.SerinId);
                if (serin != null)
                {
                    // 저장된 정식 파티는 그대로 두고 이 전투에서 빈 후열 칸에만 임시 참가시킵니다.
                    FormationRow row = Enumerable.Range(0, 3).Any(value =>
                        !allies.Any(ally => ally.Slot.Row == FormationRow.Rear && ally.Slot.Column == value))
                        ? FormationRow.Rear : FormationRow.Front;
                    int column = Enumerable.Range(0, 3).First(value =>
                        !allies.Any(ally => ally.Slot.Row == row && ally.Slot.Column == value));
                    allies.Add(serin.CreateParticipant(new FormationSlot(row, column)));
                }
            }

            MonsterDefinition leader = encounteredMonster ?? venomBee ?? slime;
            MonsterDefinition support = leader?.EncounterSupportMonster ?? leader;
            BattleParticipantSetup[] enemies;
            if (leader?.MonsterId == "snow_stoat")
                enemies = new[] { CreateMonster(leader, "snow_stoat", leader.DisplayName, FormationRow.Front, 0, 19) };
            else if (leader?.MonsterId == "monster_moss_beetle")
                enemies = new[] { CreateMonster(leader,"monster_moss_beetle_a","이끼갑충",FormationRow.Front,0,7), CreateMonster(leader,"monster_moss_beetle_b","이끼갑충",FormationRow.Front,1,7), CreateMonster(support,"forest_spider_1","숲거미",FormationRow.Rear,0,11) };
            else if (leader?.MonsterId == "monster_shade_bat")
                enemies = new[] { CreateMonster(support,"monster_moss_beetle_1","이끼갑충",FormationRow.Front,0,7), CreateMonster(leader,"monster_shade_bat_a","그늘박쥐",FormationRow.Rear,0,15), CreateMonster(leader,"monster_shade_bat_b","그늘박쥐",FormationRow.Rear,1,15) };
            else enemies = new[]
            {
                CreateMonster(support, $"{support?.MonsterId}_a", "몬스터", FormationRow.Front, 0, 11),
                CreateMonster(support, $"{support?.MonsterId}_b", "몬스터", FormationRow.Front, 1, 10),
                CreateMonster(leader, $"{leader?.MonsterId}_1", "몬스터", FormationRow.Rear, 0, 12)
            };
            return new BattleEncounterSetup(allies.ToArray(), enemies);
        }

        /// <summary>Field06 배치 ID별 실제 적 수와 전후열을 만듭니다. 아군은 기존 정식/임시 편성을 재사용합니다.</summary>
        public static BattleEncounterSetup CreateField06(string playerName, string jobId, string pathId,
            int maxHp, int attack, int agility, MonsterDefinition encountered, string spawnId,
            MonsterDefinition soot, MonsterDefinition hawk, MonsterDefinition lizard, MonsterDefinition beetle)
        {
            BattleEncounterSetup party = CreateThreeVsThree(playerName, jobId, pathId,
                maxHp, attack, agility, null, null, encountered);
            BattleParticipantSetup[] foes;
            switch (spawnId)
            {
                case "field06_m15_02":
                    foes = new[] { CreateMonster(soot, "m15_soot_hound", "그을음들개", FormationRow.Front, 0, 12),
                        CreateMonster(hawk, "m15_heatwind_hawk", "열풍매", FormationRow.Rear, 0, 16) }; break;
                case "field06_m15_03":
                    foes = new[] { CreateMonster(lizard, "m15_fissure_lizard", "균열도마뱀", FormationRow.Front, 0, 9) }; break;
                case "field06_m15_04":
                    foes = new[] { CreateMonster(beetle, "m15_ember_beetle", "화열딱정벌레", FormationRow.Front, 0, 7),
                        CreateMonster(hawk, "m15_heatwind_hawk", "열풍매", FormationRow.Rear, 0, 16) }; break;
                default:
                    foes = new[] { CreateMonster(soot, "m15_soot_hound", "그을음들개", FormationRow.Front, 0, 12) }; break;
            }
            return new BattleEncounterSetup(party.Allies, foes);
        }

        /// <summary>현재 저장 파티를 그대로 사용합니다. 첫 Story/일반 망령은 후열 한 개체이며 두 일반 조우만 명시된 조합입니다.</summary>
        public static BattleEncounterSetup CreateField07(string playerName, string jobId, string pathId,
            int maxHp, int attack, int agility, MonsterDefinition encountered, string spawnId,
            MonsterDefinition soot, MonsterDefinition hawk, MonsterDefinition lizard, MonsterDefinition beetle)
        {
            BattleEncounterSetup party = CreateThreeVsThree(playerName, jobId, pathId,
                maxHp, attack, agility, null, null, encountered);
            BattleParticipantSetup[] foes;
            if (spawnId == "field07_beasts_01") foes = new[]
            {
                CreateMonster(soot, "field07_soot_hound", "그을음들개", FormationRow.Front, 0, 16),
                CreateMonster(hawk, "field07_heatwind_hawk", "열풍매", FormationRow.Rear, 0, 18)
            };
            else if (spawnId == "field07_beasts_02") foes = new[]
            {
                CreateMonster(lizard, "field07_fissure_lizard", "균열도마뱀", FormationRow.Front, 0, 12),
                CreateMonster(beetle, "field07_ember_beetle", "화열딱정벌레", FormationRow.Front, 1, 9)
            };
            else foes = new[] { CreateMonster(encountered, "field07_ember_wraith", "불씨망령", FormationRow.Rear, 0, 13) };
            return new BattleEncounterSetup(party.Allies, foes);
        }

        /// <summary>Main17은 단독 균열도마뱀으로 기존 망령HP150에서 HP190의 기존 곡선만 사용합니다. 일반 갑충도 같은 원본 데이터를 씁니다.</summary>
        public static BattleEncounterSetup CreateField08(string playerName, string jobId, string pathId,
            int maxHp, int attack, int agility, MonsterDefinition encountered)
        {
            BattleEncounterSetup party = CreateThreeVsThree(playerName, jobId, pathId, maxHp, attack, agility, null, null, encountered);
            var enemy = CreateMonster(encountered, "field08_" + encountered.MonsterId, encountered.DisplayName,
                FormationRow.Front, 0, encountered.MonsterId == "fissure_lizard" ? 12 : 9);
            return new BattleEncounterSetup(party.Allies, new[] { enemy });
        }

        /// <summary>Field09의 일반/지정 단독 조우입니다. 저장 파티와 원본 몬스터 수치를 그대로 사용합니다.</summary>
        public static BattleEncounterSetup CreateField09(string playerName, string jobId, string pathId,
            int maxHp, int attack, int agility, MonsterDefinition encountered)
        {
            var party = CreateThreeVsThree(playerName, jobId, pathId, maxHp, attack, agility, null, null, encountered);
            var enemy = CreateMonster(encountered, "field09_" + encountered.MonsterId, encountered.DisplayName,
                encountered.MonsterId == "ember_wraith" ? FormationRow.Rear : FormationRow.Front, 0, encountered.BattleAgility);
            return new BattleEncounterSetup(party.Allies, new[] { enemy });
        }

        /// <summary>Main19만 승인된 기존 종을 조합합니다. 원본 HP/공격/민첩과 저장 Party·Formation은 그대로 사용합니다.</summary>
        public static BattleEncounterSetup CreateField10(string playerName,string jobId,string pathId,
            int maxHp,int attack,int agility,MonsterDefinition encountered,string encounterId,MonsterDefinition lizard,MonsterDefinition wraith)
        {
            var party=CreateThreeVsThree(playerName,jobId,pathId,maxHp,attack,agility,null,null,encountered);
            var foes=new List<BattleParticipantSetup>();
            foes.Add(CreateMonster(encountered,"field10_"+encountered.MonsterId,encountered.DisplayName,
                encountered.MonsterId=="ember_wraith"?FormationRow.Rear:FormationRow.Front,0,encountered.BattleAgility));
            if(encounterId==ProjectLimitless.World.Chapter2Main19Flow.PatrolA)
                foes.Add(CreateMonster(lizard,"field10_fissure_lizard",lizard.DisplayName,FormationRow.Front,1,lizard.BattleAgility));
            if(encounterId==ProjectLimitless.World.Chapter2Main19Flow.PatrolB)
                foes.Add(CreateMonster(wraith,"field10_ember_wraith",wraith.DisplayName,FormationRow.Rear,0,wraith.BattleAgility));
            return new BattleEncounterSetup(party.Allies,foes.ToArray());
        }

        /// <summary>Main22는 승인된 서리들쥐 한 기와 기존 저장 파티만 연결합니다. 수치는 기존 외형 시험 정의를 그대로 사용하며 정식 밸런스는 미확정입니다.</summary>
        public static BattleEncounterSetup CreateMain22(string playerName, string jobId, string pathId,
            int maxHp, int attack, int agility, MonsterDefinition mouse)
        {
            var party = CreateThreeVsThree(playerName, jobId, pathId, maxHp, attack, agility, null, null, mouse);
            return new BattleEncounterSetup(party.Allies, new[] {
                CreateMonster(mouse, "main22_frost_field_mouse", mouse.DisplayName, FormationRow.Front, 0, mouse.BattleAgility) });
        }

        /// <summary>Main21 두 지정 조우만 기존 몬스터와 자유 편성3인을 사용합니다. 새 AI/보상 규칙을 만들지 않습니다.</summary>
        public static BattleEncounterSetup CreateMain21(string playerName, string jobId, string pathId,
            int maxHp, int attack, int agility, string encounterId, MonsterDefinition first, MonsterDefinition second)
        {
            var party = CreateThreeVsThree(playerName, jobId, pathId, maxHp, attack, agility, null, null, first);
            bool a = encounterId == ProjectLimitless.World.Chapter2Main21Flow.EncounterA;
            return new BattleEncounterSetup(party.Allies, new[] {
                CreateMonster(first, "main21_"+first.MonsterId, first.DisplayName, FormationRow.Front, 0, first.BattleAgility),
                CreateMonster(second, "main21_"+second.MonsterId, second.DisplayName, a ? FormationRow.Rear : FormationRow.Front,
                    a ? 0 : 1, second.BattleAgility) });
        }

        /// <summary>정식 저장 파티를 유지하며 거신 한 마리만 Boss로 생성합니다. 임시 동행/일반 전리품은 추가하지 않습니다.</summary>
        public static BattleEncounterSetup CreateMain20(string playerName, string jobId, string pathId,
            int maxHp, int attack, int agility, MonsterDefinition boss)
        {
            var party = CreateThreeVsThree(playerName, jobId, pathId, maxHp, attack, agility, null, null, boss);
            return new BattleEncounterSetup(party.Allies, new[] {
                new BattleParticipantSetup(boss.MonsterId,boss.DisplayName,string.Empty,BattleSide.Enemies,
                    new FormationSlot(FormationRow.Front,1),boss.MaxHp,SlimeBaseAttack*boss.BattleAttackPercent/100,
                    boss.BattleAgility,0,TargetRangeType.MeleePhysical,false,BattleParticipantVisualType.EncounterMonster,
                    monsterDefinition:boss,isBoss:true) });
        }

        public static BattleEncounterSetup CreateField03MixedValidation(string playerName,string playerJobId,string playerPathId,
            int playerMaxHp,int playerAttack,int playerAgility,MonsterDefinition snake,MonsterDefinition beetle,MonsterDefinition bat)
        {
            BattleEncounterSetup baseSetup=CreateThreeVsThree(playerName,playerJobId,playerPathId,playerMaxHp,playerAttack,playerAgility,null,null,bat);
            return new BattleEncounterSetup(baseSetup.Allies,new[]{CreateMonster(snake,"venom_snake_1","맹독뱀",FormationRow.Front,0,12),CreateMonster(beetle,"monster_moss_beetle_1","이끼갑충",FormationRow.Front,1,7),CreateMonster(bat,"monster_shade_bat_1","그늘박쥐",FormationRow.Rear,0,15)});
        }

        /// <summary>Dungeon Scene 없이 묘지 망자 한 마리 또는 두 마리를 실제 Battle에서 검증합니다.</summary>
        public static BattleEncounterSetup CreateGraveWightValidation(string playerName, string playerJobId, string playerPathId,
            int playerMaxHp, int playerAttack, int playerAgility, MonsterDefinition graveWight, int count)
        {
            BattleEncounterSetup party = CreateThreeVsThree(playerName, playerJobId, playerPathId,
                playerMaxHp, playerAttack, playerAgility, null, null, graveWight);
            BattleParticipantSetup first = CreateMonster(graveWight, "monster_grave_wight_a", "묘지 망자", FormationRow.Front, 0, 8);
            if (count <= 1) return new BattleEncounterSetup(party.Allies, new[] { first });
            return new BattleEncounterSetup(party.Allies, new[]
            {
                first,
                CreateMonster(graveWight, "monster_grave_wight_b", "묘지 망자", FormationRow.Front, 1, 8)
            });
        }

        /// <summary>Chapter 2 Scene/Spawn을 만들기 전에 실제 참가자 수치와 전후열을 확인하는 격리 편성입니다.</summary>
        public static BattleEncounterSetup CreateChapter2MonsterValidation(string playerName, string playerJobId,
            string playerPathId, int playerMaxHp, int playerAttack, int playerAgility, MonsterDefinition monster)
        {
            BattleEncounterSetup party = CreateThreeVsThree(playerName, playerJobId, playerPathId,
                playerMaxHp, playerAttack, playerAgility, null, null, monster);
            bool rear = monster != null && (monster.MonsterId == "heatwind_hawk" || monster.MonsterId == "ember_wraith");
            return new BattleEncounterSetup(party.Allies, new[]
            {
                CreateMonster(monster, monster?.MonsterId ?? "chapter2_validation", "검증 몬스터",
                    rear ? FormationRow.Rear : FormationRow.Front, 0, monster?.BattleAgility ?? 10)
            });
        }

        /// <summary>
        /// 지하묘지의 일반 필드 스폰 ID만 보고 기존 적 정의로 전투 편성을 만듭니다.
        /// 접촉·승리 제거·도망·리스폰은 원래 필드 흐름이 계속 담당합니다.
        /// </summary>
        public static BattleEncounterSetup CreateDungeon01(string playerName, string jobId, string pathId,
            int maxHp, int attack, int agility, MonsterDefinition wight, MonsterDefinition bat, string spawnId)
        {
            BattleEncounterSetup party = CreateThreeVsThree(playerName, jobId, pathId, maxHp, attack, agility,
                null, null, wight);
            var enemies = new List<BattleParticipantSetup>();
            enemies.Add(CreateMonster(wight, "dungeon01_wight_a", "묘지 망자", FormationRow.Front, 0, 8));
            if (spawnId == "dungeon01_b1_03")
                enemies.Add(CreateMonster(wight, "dungeon01_wight_b", "묘지 망자", FormationRow.Front, 1, 8));
            if (spawnId == "dungeon01_b1_02" || spawnId == "dungeon01_b1_04")
                enemies.Add(CreateMonster(bat, "dungeon01_bat_a", "그늘박쥐", FormationRow.Rear, 0, 15));
            if (spawnId == "dungeon01_b1_04")
                enemies.Add(CreateMonster(bat, "dungeon01_bat_b", "그늘박쥐", FormationRow.Rear, 1, 15));
            return new BattleEncounterSetup(party.Allies, enemies.ToArray());
        }

        /// <summary>B2의 네 stable Spawn ID와 보스 ID를 기존 파티·Formation 구성으로 변환합니다.</summary>
        public static BattleEncounterSetup CreateDungeon01B2(string playerName, string jobId, string pathId,
            int maxHp, int attack, int agility, MonsterDefinition wight, MonsterDefinition bat,
            MonsterDefinition echo, MonsterDefinition guardian, MonsterDefinition warden, string spawnId)
        {
            BattleEncounterSetup party = CreateThreeVsThree(playerName, jobId, pathId, maxHp, attack, agility,
                null, null, wight);
            var enemies = new List<BattleParticipantSetup>();
            if (spawnId == "dungeon01_b2_boss")
                enemies.Add(CreateMonster(warden, "dungeon01_warden", "침묵의 파수꾼", FormationRow.Front, 0, 6, true));
            else
            {
                if (spawnId == "dungeon01_b2_01")
                    enemies.Add(CreateMonster(wight, "dungeon01_b2_wight", "묘지 망자", FormationRow.Front, 0, 8));
                if (spawnId == "dungeon01_b2_02")
                    enemies.Add(CreateMonster(bat, "dungeon01_b2_bat", "그늘박쥐", FormationRow.Rear, 0, 15));
                if (spawnId == "dungeon01_b2_03" || spawnId == "dungeon01_b2_04")
                    enemies.Add(CreateMonster(guardian, "dungeon01_b2_guardian", "봉인 수호체", FormationRow.Front, 0, 7));
                if (spawnId == "dungeon01_b2_04")
                    enemies.Add(CreateMonster(bat, "dungeon01_b2_bat", "그늘박쥐", FormationRow.Rear, 1, 15));
                enemies.Add(CreateMonster(echo, "dungeon01_b2_echo", "침묵의 잔영", FormationRow.Rear,
                    spawnId == "dungeon01_b2_02" ? 1 : 0, 14));
            }
            return new BattleEncounterSetup(party.Allies, enemies.ToArray());
        }

        /// <summary>2단계 수호체 둘은 보스의 빈 전열 칸에 새 실제 참가자로 들어옵니다.</summary>
        public static BattleParticipantSetup CreateSummonedGuardian(MonsterDefinition guardian, int column) =>
            CreateMonster(guardian, $"dungeon01_boss_guardian_{column}", $"봉인 수호체 {column}", FormationRow.Front,
                column, 7);

        /// <summary>
        /// Main 03에서만 사용하는 최초 2인 파티 구성입니다. 태온은 아직 정식 해금 동료가 아니므로
        /// 저장 파티를 바꾸지 않고, 이 Story Encounter의 참가자 목록에만 명시적으로 포함합니다.
        /// </summary>
        public static BattleEncounterSetup CreateMain03TwoVsTwo(string playerName, string playerJobId, string playerPathId,
            int playerMaxHp, int playerAttack, int playerAgility, MonsterDefinition slime, MonsterDefinition venomBee)
        {
            // 임시 Story 편성도 정식 동료 정의의 현재 레벨 계산을 공유합니다. 저장 명단·행은 변경하지 않습니다.
            BattleParticipantSetup[] allies =
            {
                CompanionCatalog.Find("companion_taeon").CreateParticipant(new FormationSlot(FormationRow.Front, 0)),
                new BattleParticipantSetup("player", playerName, playerJobId, BattleSide.Allies,
                    new FormationSlot(FormationRow.Rear, 0), playerMaxHp, playerAttack, playerAgility, 0,
                    ResolveBasicRange(playerJobId), true, BattleParticipantVisualType.Player, pathId: playerPathId)
            };
            BattleParticipantSetup[] enemies =
            {
                CreateMonster(slime, "main03_grass_slime", "초원 슬라임", FormationRow.Front, 0, 10),
                CreateMonster(venomBee, "main03_venom_bee", "독침벌", FormationRow.Rear, 0, 12)
            };
            return new BattleEncounterSetup(allies, enemies);
        }

        /// <summary>
        /// Main 04에서만 세 임시 동행자를 참가시킵니다. 정식 Party Unlock은 Main 05의 책임이므로
        /// 저장 파티를 변경하지 않고 이 Story Encounter의 참가자 목록만 완성합니다.
        /// </summary>
        public static BattleEncounterSetup CreateMain04ThreeVsThree(string playerName, string playerJobId, string playerPathId,
            int playerMaxHp, int playerAttack, int playerAgility, MonsterDefinition slime, MonsterDefinition venomBee)
        {
            // 임시 Story 편성도 정식 동료 정의의 현재 레벨 계산을 공유합니다. 저장 명단·행은 변경하지 않습니다.
            BattleParticipantSetup[] allies =
            {
                CompanionCatalog.Find("companion_taeon").CreateParticipant(new FormationSlot(FormationRow.Front, 0)),
                new BattleParticipantSetup("player", playerName, playerJobId, BattleSide.Allies,
                    new FormationSlot(FormationRow.Front, 1), playerMaxHp, playerAttack, playerAgility, 0,
                    ResolveBasicRange(playerJobId), true, BattleParticipantVisualType.Player, pathId: playerPathId),
                CompanionCatalog.Find("companion_miel").CreateParticipant(new FormationSlot(FormationRow.Rear, 0))
            };
            BattleParticipantSetup[] enemies =
            {
                CreateMonster(slime, "main04_grass_slime", "초원 슬라임", FormationRow.Front, 0, 10),
                CreateMonster(venomBee, "main04_venom_bee_a", "독침벌", FormationRow.Rear, 0, 12),
                CreateMonster(venomBee, "main04_venom_bee_b", "독침벌", FormationRow.Rear, 1, 11)
            };
            return new BattleEncounterSetup(allies, enemies);
        }

        /// <summary>Main 07에서 미엘을 제외하고 후열 마도사 Paul을 임시 참가시키는 Story Battle 구성입니다.</summary>
        public static BattleEncounterSetup CreateMain07ThreeVsThree(string playerName, string playerJobId, string playerPathId,
            int playerMaxHp, int playerAttack, int playerAgility, MonsterDefinition spider, MonsterDefinition snake)
        {
            // 임시 Story 편성도 정식 동료 정의의 현재 레벨 계산을 공유합니다. 저장 명단·행은 변경하지 않습니다.
            BattleParticipantSetup[] allies =
            {
                CompanionCatalog.Find("companion_taeon").CreateParticipant(new FormationSlot(FormationRow.Front, 0)),
                new BattleParticipantSetup("player", playerName, playerJobId, BattleSide.Allies,
                    new FormationSlot(FormationRow.Front, 1), playerMaxHp, playerAttack, playerAgility, 0,
                    ResolveBasicRange(playerJobId), true, BattleParticipantVisualType.Player, pathId: playerPathId),
                CompanionCatalog.Find("companion_paul").CreateParticipant(new FormationSlot(FormationRow.Rear, 0))
            };
            BattleParticipantSetup[] enemies =
            {
                CreateMonster(spider, "main07_forest_spider_a", "숲거미", FormationRow.Front, 0, 11),
                CreateMonster(spider, "main07_forest_spider_b", "숲거미", FormationRow.Front, 1, 10),
                CreateMonster(snake, "main07_venom_snake", "맹독뱀", FormationRow.Rear, 0, 12)
            };
            return new BattleEncounterSetup(allies, enemies);
        }

        private static BattleParticipantSetup CreateMonster(MonsterDefinition monster, string fallbackId,
            string fallbackName, FormationRow row, int column, int agility, bool isBoss = false)
        {
            // Field의 스폰은 위치·리스폰을 나타내고 Battle 참가자는 이번 전투의 Formation 칸을 나타냅니다.
            // 둘은 서로 다른 개념이지만 같은 MonsterDefinition을 참조하므로 이름과 외형은 한 데이터에서 공유합니다.
            string name = monster == null || string.IsNullOrWhiteSpace(monster.DisplayName) ? fallbackName : monster.DisplayName;
            if (fallbackId.EndsWith("_a", StringComparison.Ordinal)) name += " A";
            else if (fallbackId.EndsWith("_b", StringComparison.Ordinal)) name += " B";
            else if (fallbackId.EndsWith("_1", StringComparison.Ordinal)) name += " 1";
            int attackPercent = monster == null ? 100 : monster.BattleAttackPercent;
            int attack = (int)Math.Max(1L, ((long)SlimeBaseAttack * attackPercent + 99L) / 100L);
            return new BattleParticipantSetup(fallbackId, name, string.Empty, BattleSide.Enemies,
                new FormationSlot(row, column), monster?.MaxHp ?? 60, attack,
                monster != null && monster.UseDefinitionBattleAgility ? monster.BattleAgility : agility, 0,
                (monster?.MonsterId == "heatwind_hawk" || monster?.MonsterId == "frost_owl") ? TargetRangeType.RangedPhysical
                    : (monster?.MonsterId == "ember_wraith" || monster?.MonsterId == "blizzard_wisp") ? TargetRangeType.Magic
                    : TargetRangeType.MeleePhysical,
                false, BattleParticipantVisualType.EncounterMonster,
                monsterDefinition: monster, isBoss: isBoss);
        }

        private static TargetRangeType ResolveBasicRange(string jobId)
        {
            switch (jobId)
            {
                case "sharpshooter": return TargetRangeType.RangedPhysical;
                case "mage":
                case "healer": return TargetRangeType.Magic;
                default: return TargetRangeType.MeleePhysical;
            }
        }
    }
}
