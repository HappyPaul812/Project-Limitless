using System;
using System.Collections.Generic;
using ProjectLimitless.Core;
using ProjectLimitless.Battle;
using ProjectLimitless.Monster;
using ProjectLimitless.NPC;
using ProjectLimitless.Player;
using ProjectLimitless.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectLimitless.World
{
    /// <summary>이미 배치된 수로와 보조 회로 표식에 승인된 서브 의뢰의 상호작용을 연결합니다.</summary>
    internal static class Chapter4SideQuestFlow
    {
        private const string Canal = "side_ch4_canal_keeper";
        private const string Auxiliary = "side_ch4_aux_guide";
        private const string CircuitTarget = "ch4_aux_circuit";
        private const float Radius = 1.25f;

        private sealed class Site
        {
            public Transform Marker;
            public string QuestId;
            public string Target;
            public QuestObjectiveType Type;
        }

        private static readonly List<Site> Sites = new();
        private static readonly List<(Transform Marker, string Id)> EncounterAnchors = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            Sites.Clear();
            SceneManager.sceneLoaded -= Bind;
            SceneManager.sceneLoaded += Bind;
        }

        private static void Bind(Scene scene, LoadSceneMode mode)
        {
            Sites.Clear();
            EncounterAnchors.Clear();
            if (!scene.name.StartsWith("World_Chapter4_", StringComparison.Ordinal)) return;
            Transform markers = null;
            foreach (var root in scene.GetRootGameObjects())
                if (root.name == "연결 예정 위치") { markers = root.transform; break; }
            if (markers == null) return;

            // Chapter4 맵은 대화 프리팹을 직접 배치하지 않습니다. 씬 전환에서 이전 대화 UI가 제거된 뒤
            // 현장 조사, 보급, 지정 조우가 사용할 출력 창을 이 씬에 한 번 설치합니다.
            if (DialoguePresenter.Instance == null)
            {
                var dialogue = new GameObject("DialogueSystem");
                SceneManager.MoveGameObjectToScene(dialogue, scene);
                dialogue.AddComponent<DialoguePresenter>();
            }
            RegisterEncounterAnchors(scene.name, markers);
            BindAdditionalSideSites(scene.name, markers);
            BindMainVoiceSites(scene.name, markers);
            if (scene.name == "World_Chapter4_F1")
                foreach (var root in scene.GetRootGameObjects())
                    if (root.TryGetComponent<SceneSpawnPoint>(out var spawn) &&
                        spawn.SpawnPointId == "Spawn_FromStarterVillage")
                    {
                        RegisterSite(root.transform, "찌릿찌릿 소다 보급", "main_31_chapter4",
                            "ch4_soda_supplied", QuestObjectiveType.GenericSignal);
                        break;
                    }
            if (scene.name == "World_Chapter4_Workshop")
                Add(markers, "trainer", "main_33_chapter4", "ch4_lamp_circuit", QuestObjectiveType.GenericSignal);
            if (scene.name == "World_Chapter4_F3")
            {
                BindExistingService(scene, "OGA06_Healer_Original_Approved", "ch4-shelter-healer",
                    "정비 쉼터 치유사", VillageNpcRoleType.Healer);
                BindExistingService(scene, "OGA10_PartyManager_HandFix_v2_Approved", "ch4-shelter-party",
                    "정비 쉼터 파티 관리인", VillageNpcRoleType.PartyManager);
                var shelter = markers.Find("shelter");
                if (shelter != null)
                {
                    shelter.gameObject.AddComponent<SceneSpawnPoint>().Configure("Spawn_Chapter4_MaintenanceShelter");
                    var area = shelter.gameObject.AddComponent<CircleCollider2D>();
                    area.isTrigger = true;
                    area.radius = Radius;
                    shelter.gameObject.AddComponent<Chapter4ShelterCheckpoint>();
                }

                Add(markers, "supply", "main_34_chapter4", "ch4_stabilizer_supplied", QuestObjectiveType.GenericSignal);
                Add(markers, "circuit", "main_34_chapter4", "ch4_industrial_circuit", QuestObjectiveType.GenericSignal);
            }
            if (scene.name == "World_Chapter4_Lumiterra")
            {
                BindExistingService(scene, "OGA06_Healer_Original_Approved", "ch4-city-healer",
                    "루미테라 치유사", VillageNpcRoleType.Healer);
                BindExistingService(scene, "OGA17_EquipmentShop_Original_Approved", "ch4-city-equipment-shop",
                    "루미테라 장비 상인", VillageNpcRoleType.EquipmentShop);
            }
            if (scene.name == "World_Chapter4_F2")
            {
                Add(markers, "CANAL_KEEPER_DIALOGUE", Canal, "ch4_canal_keeper", QuestObjectiveType.TalkToNpc);
                Add(markers, "SUB1", Canal, "ch4_canal_a", QuestObjectiveType.Interact);
                Add(markers, "SUB2", Canal, "ch4_canal_b", QuestObjectiveType.Interact);
                Add(markers, "SUB3", Canal, "ch4_canal_c", QuestObjectiveType.Interact);
            }
            else if (scene.name == "World_Chapter4_B2")
            {
                Add(markers, "guide", Auxiliary, "ch4_aux_guide", QuestObjectiveType.TalkToNpc);
                Add(markers, "aux", Auxiliary, CircuitTarget, QuestObjectiveType.GenericSignal);
                Add(markers, "supply", "main_37_chapter4", "ch4_capsule_supplied", QuestObjectiveType.GenericSignal);
                Add(markers, "supply_gauge", "main_37_chapter4", "ch4_supply_gauge", QuestObjectiveType.Interact);
                Add(markers, "boss_gate", "main_37_chapter4", "ch4_boss_ready", QuestObjectiveType.Interact);
                Add(markers, "A", "main_37_chapter4", "ch4_control_circuit", QuestObjectiveType.GenericSignal);
                Add(markers, "B", "main_37_chapter4", "ch4_control_circuit", QuestObjectiveType.GenericSignal);
            }
        }

        // 승인 씬에 이미 배치된 NPC 렌더러에 기능만 부착합니다. 원화·정렬·충돌 배치는 그대로 사용합니다.
        private static void BindExistingService(Scene scene, string objectName, string id, string label,
            VillageNpcRoleType roleType)
        {
            foreach (var root in scene.GetRootGameObjects())
                foreach (var renderer in root.GetComponentsInChildren<SpriteRenderer>())
                {
                    if (renderer.name != objectName) continue;
                    var existing = renderer.GetComponent<NpcController>();
                    var npc = existing != null ? existing : renderer.gameObject.AddComponent<NpcController>();
                    if (existing == null) npc.Configure(label, string.Empty);
                    var role = renderer.GetComponent<VillageNpcRole>();
                    if (role == null) renderer.gameObject.AddComponent<VillageNpcRole>().Configure(id, roleType);
                    return;
                }
        }

        // 승인 맵의 기존 조사·NPC·대화 위치와 퀘스트 정의의 실제 목표 ID를 연결합니다.
        // 보급이나 마차처럼 별도 기능이 먼저 필요할 때는 대사만으로 목표를 완료하지 않습니다.
        private static void BindMainVoiceSites(string scene, Transform markers)
        {
            void Arrival(string spawnId, int main, string target, string label)
            {
                // 관문 Collider 위에서 대화를 열면 뒤쪽 씬으로 되돌아갑니다. 도시 안쪽 실제 하차 지점을 사용합니다.
                foreach (var root in markers.gameObject.scene.GetRootGameObjects())
                    if (root.TryGetComponent<SceneSpawnPoint>(out var spawn) && spawn.SpawnPointId == spawnId)
                    {
                        RegisterSite(root.transform, label, $"main_{main}_chapter4", target, QuestObjectiveType.ReachLocation);
                        return;
                    }
            }

            void Site(string marker, int main, string id, QuestObjectiveType type) =>
                Add(markers, marker, $"main_{main}_chapter4", id, type);
            const QuestObjectiveType talk = QuestObjectiveType.TalkToNpc;
            const QuestObjectiveType inspect = QuestObjectiveType.Interact;
            switch (scene)
            {
                case "World_Chapter4_F1":
                    Site("Main31 · 정상 가로등 조사", 31, "ch4_normal_lamp", inspect);
                    break;
                case "World_Chapter4_F2":
                    Site("MAIN", 31, "ch4_canal_pump", inspect);
                    break;
                case "World_Chapter4_Lumiterra":
                    Arrival("Spawn_FromF2", 31, "ch4_city_arrival", "루미테라 도착");
                    Site("고요한 정원", 35, "ch4_haren_garden", talk);
                    Site("별빛 찻자리", 35, "ch4_miel_tea", talk);
                    Site("별빛 찻자리", 39, "ch4_party_farewell", talk);
                    Arrival("Spawn_FromF3", 34, "ch4_industrial_return", "루미테라 귀환");
                    break;
                case "World_Chapter4_PaulHome":
                    Site("family_reunion", 32, "ch4_mother_reunion", talk);
                    Site("family_table", 35, "ch4_mother_conflict", talk);
                    Site("family_table", 35, "ch4_mother_reconcile", talk);
                    Site("family_reunion", 39, "ch4_mother_farewell", talk);
                    break;
                case "World_Chapter4_Workshop":
                    Site("research_dialogue", 32, "ch4_eldion_hearth", talk);
                    Site("tablet", 33, "ch4_hearth_tablet", inspect);
                    Site("tablet", 33, "ch4_tablet_vibration", inspect);
                    Site("visor_repair", 33, "ch4_visor_repaired", talk);
                    Site("research_dialogue", 33, "ch4_headphone_consent", talk);
                    Site("research_dialogue", 33, "ch4_industrial_request", talk);
                    Site("research_dialogue", 36, "ch4_eldion_underground", talk);
                    Site("research_dialogue", 39, "ch4_eldion_farewell", talk);
                    break;
                case "World_Chapter4_F3":
                    Site("worker", 34, "ch4_injured_worker", talk);
                    Site("shelter", 36, "ch4_maintenance_shelter", QuestObjectiveType.ReachLocation);
                    break;
                case "World_Chapter4_B1":
                    Site("measurement", 36, "ch4_mana_measurement", inspect);
                    Site("story", 36, "ch4_underground_party", talk);
                    break;
                case "World_Chapter4_B2":
                    Site("boss_gate", 37, "ch4_boss_revealed", talk);
                    Site("arena", 38, "ch4_boss_victory", talk);
                    break;
            }
        }

        // 승인 몬스터가 연결되기 전에도 전투 목표마다 독립적인 위치를 등록합니다.
        // 위치 등록은 출현, 보상 지급, 승리 목표 처리와 분리합니다.
        private static void RegisterEncounterAnchors(string sceneName, Transform markers)
        {
            (string Marker, string Id)[] targets = sceneName switch
            {
                "World_Chapter4_F1" => new[]
                {
                    ("Main31 · 지정 기갑토끼 1", "ch4_armored_rabbit"),
                    ("서브 · 지정 기갑토끼와 전류살쾡이", "ch4_rabbit_lynx")
                },
                "World_Chapter4_F2" => new[] { ("Main31 지정 뇌철거미", "ch4_current_spider") },
                "World_Chapter4_F3" => new[]
                {
                    ("main_combat1", "ch4_fusion_guard"), ("main_combat2", "ch4_spider_fusion"),
                    ("sub_combat", "ch4_side_spider_fusion")
                },
                "World_Chapter4_B1" => new[]
                {
                    ("main1", "ch4_mana_watcher"), ("main2", "ch4_clockwork_soldier"),
                    ("side_quest", "ch4_watcher_soldier")
                },
                "World_Chapter4_B2" => new[] { ("elite", "ch4_power_destroyer"), ("arena", "ch4_arcane_deity") },
                _ => Array.Empty<(string, string)>()
            };
            foreach (var target in targets)
            {
                var anchor = markers.Find(target.Marker);
                if (anchor == null) continue;
                QuestNavigationTarget.Attach(anchor.gameObject, target.Id, "지정 전투 위치");
                EncounterAnchors.Add((anchor, target.Id));
            }
        }

        private static void BindAdditionalSideSites(string scene, Transform markers)
        {
            switch (scene)
            {
                case "World_Chapter4_F1":
                    Add(markers, "서브 · 관리인 수락 및 보고", "side_ch4_lamp_keeper", "ch4_lamp_keeper", QuestObjectiveType.TalkToNpc);
                    Add(markers, "서브 · 가로등 조사 A", "side_ch4_lamp_keeper", "ch4_side_lamp_a", QuestObjectiveType.Interact);
                    Add(markers, "서브 · 가로등 조사 B", "side_ch4_lamp_keeper", "ch4_side_lamp_b", QuestObjectiveType.Interact);
                    break;
                case "World_Chapter4_F3":
                    Add(markers, "공방 견습공", "side_ch4_apprentice", "ch4_apprentice", QuestObjectiveType.TalkToNpc);
                    Add(markers, "sub_chest", "side_ch4_apprentice", "ch4_fixed_parts_chest", QuestObjectiveType.Interact);
                    Add(markers, "정비 책임자", "side_ch4_maintenance_lead", "ch4_maintenance_lead", QuestObjectiveType.TalkToNpc);
                    break;
                case "World_Chapter4_B1":
                    Add(markers, "worker", "side_ch4_maintenance_lead", "ch4_isolated_worker", QuestObjectiveType.TalkToNpc);
                    break;
                case "World_Chapter4_Lumiterra":
                    Add(markers, "도시 주민", "side_ch4_city_resident", "ch4_city_resident", QuestObjectiveType.TalkToNpc);
                    Add(markers, "분수", "side_ch4_city_resident", "ch4_city_fountain", QuestObjectiveType.Interact);
                    // 승인 배치에서 공방에 가장 가까운 가로등의 남쪽 통행 지점을 사용합니다.
                    var lamp = new GameObject("공방 외곽 가로등 조사");
                    lamp.transform.SetParent(markers, false);
                    lamp.transform.position = new Vector2(5.375f, 5.25f);
                    Add(markers, lamp.name, "side_ch4_city_resident", "ch4_city_workshop_lamp", QuestObjectiveType.Interact);
                    break;
            }
        }

        private static void Add(Transform markers, string markerName, string questId, string target, QuestObjectiveType type)
        {
            var marker = markers.Find(markerName);
            if (marker == null) return;
            RegisterSite(marker, markerName, questId, target, type);
        }

        private static void RegisterSite(Transform marker, string markerName, string questId, string target,
            QuestObjectiveType type)
        {
            Sites.Add(new Site { Marker = marker, QuestId = questId, Target = target, Type = type });
            QuestNavigationTarget.Attach(marker.gameObject, target, markerName);
        }

        public static bool TryInteract(Transform player)
        {
            // 승인 전투 정의가 없는 현재 제품에서는 활성 조우에만 보류 안내를 내고 승리 상태를 쓰지 않습니다.
            foreach (var encounter in EncounterAnchors)
            {
                if (!encounter.Marker || encounter.Marker.gameObject.scene != player.gameObject.scene ||
                    ((Vector2)(encounter.Marker.position - player.position)).sqrMagnitude > Radius * Radius ||
                    DialoguePresenter.Instance == null) continue;
                foreach (var activeQuest in QuestService.ActiveQuests)
                {
                    if (activeQuest.CurrentObjective?.ObjectiveType != QuestObjectiveType.DefeatEncounter ||
                        activeQuest.CurrentObjective.TargetId != encounter.Id) continue;
                    var spawn = Resources.Load<FieldMonsterSpawnDefinition>("Chapter4Encounters/" + encounter.Id);
                    if (encounter.Id == "ch4_arcane_deity" && spawn != null &&
                        Chapter4StoryVoice.TryShow("38-A", () => BattleSceneFlow.EnterStoryBattle(encounter.Id,
                            spawn.Monster, spawn, encounter.Marker.position)))
                        return true;
                    if (spawn != null && BattleSceneFlow.EnterStoryBattle(encounter.Id, spawn.Monster, spawn, encounter.Marker.position))
                        return true;
                    DialoguePresenter.Instance.Show(activeQuest.Definition.DisplayName, "지정 전투 데이터를 불러오지 못했습니다.");
                    return true;
                }

                // Main38 완료 기록이 있는 슬롯에서만 같은 전투장으로 다시 들어갈 수 있습니다.
                // 최초 대사·퀘스트 완료 경로와 달리 재도전은 현재 편성으로 보스전만 시작합니다.
                if (encounter.Id == "ch4_arcane_deity" && QuestService.GetState("main_38_chapter4") == QuestState.Completed &&
                    QuestService.ActiveMainQuest?.CurrentObjective?.TargetId != "ch4_boss_victory")
                {
                    var spawn = Resources.Load<FieldMonsterSpawnDefinition>("Chapter4Encounters/" + encounter.Id);
                    if (spawn == null || spawn.Monster == null)
                    {
                        DialoguePresenter.Instance.Show("마도기신", "재도전 전투 데이터를 불러오지 못했습니다.");
                        return true;
                    }
                    Main21ChoicePanel.Show("마도기신 재도전", new[] { "전투 시작", "돌아가기" }, choice =>
                    {
                        if (choice == 0 && !BattleSceneFlow.EnterStoryBattle(encounter.Id, spawn.Monster, spawn, encounter.Marker.position))
                            DialoguePresenter.Instance?.Show("마도기신", "재도전 전투를 시작하지 못했습니다.");
                    });
                    return true;
                }
            }
            Site nearest = null;
            float distance = Radius * Radius;
            var currentMain = QuestService.ActiveMainQuest;
            bool nearestIsMain = false;
            foreach (var site in Sites)
            {
                if (!site.Marker || site.Marker.gameObject.scene != player.gameObject.scene) continue;
                float candidate = ((Vector2)(site.Marker.position - player.position)).sqrMagnitude;
                if (candidate > Radius * Radius) continue;
                bool isMain = site.QuestId.StartsWith("main_", StringComparison.Ordinal);
                bool activeMain = isMain && currentMain?.Definition.QuestId == site.QuestId &&
                    currentMain.CurrentObjective?.TargetId == site.Target;
                if (isMain && !activeMain) continue;
                if (nearestIsMain && !activeMain) continue;
                if (activeMain && !nearestIsMain) distance = Radius * Radius;
                if (candidate > distance) continue;
                nearest = site;
                distance = candidate;
                nearestIsMain = activeMain;
            }
            if (nearest == null || DialoguePresenter.Instance == null) return false;

            if (nearest.QuestId.StartsWith("main_", StringComparison.Ordinal))
            {
                switch (nearest.Target)
                {
                    case "ch4_soda_supplied":
                        InteractSupply(nearest, "31-A", "찌릿찌릿 소다", "감전");
                        return true;
                    case "ch4_stabilizer_supplied":
                        InteractSupply(nearest, "34-A", "전류 안정제", "전류 교란");
                        return true;
                    case "ch4_capsule_supplied":
                        InteractSupply(nearest, null, "절연 캡슐", "마력 단락");
                        return true;
                }
                if (nearest.Type == QuestObjectiveType.GenericSignal) InteractMainCircuit(nearest);
                else InspectMainObjective(nearest);
                return true;
            }
            if (!QuestCatalog.TryGet(nearest.QuestId, out var quest)) return false;
            var state = QuestService.GetState(nearest.QuestId);
            if (state == QuestState.Locked) return false;
            if (nearest.Type == QuestObjectiveType.TalkToNpc &&
                (nearest.Target == quest.StartNpcId || nearest.Target == quest.TurnInNpcId))
            {
                Talk(nearest, quest, state);
                return true;
            }
            if (state == QuestState.Completed)
            {
                DialoguePresenter.Instance.Show(quest.DisplayName, "이미 확인했습니다.");
                return true;
            }
            if (nearest.Type == QuestObjectiveType.GenericSignal)
            {
                bool isCurrent = false;
                foreach (var active in QuestService.ActiveSideQuests)
                    if (active.Definition.QuestId == Auxiliary && active.CurrentObjective?.TargetId == CircuitTarget)
                        isCurrent = true;
                if (isCurrent) ShowCircuit(nearest);
                else DialoguePresenter.Instance.Show(quest.DisplayName, "안내 장치에서 의뢰를 확인하세요.");
                return true;
            }
            bool saved = QuestService.TryCommitChapter4Action(nearest.QuestId, nearest.Type, nearest.Target);
            DialoguePresenter.Instance.Show(quest.DisplayName, saved ? "목표를 기록했습니다." : "현재 조사 목표를 확인하세요.");
            return true;
        }

        // 승인 대화가 끝나면 실제 보급을 시도합니다. 실패하면 같은 지점에서 재시도할 수 있습니다.
        private static void InteractSupply(Site site, string segment, string itemName, string statusName)
        {
            void CommitSupply()
            {
                bool saved = QuestService.TryCommitChapter4Action(site.QuestId, site.Type, site.Target);
                DialoguePresenter.Instance.Show("보급", saved
                    ? $"{itemName} 2개를 받았습니다. {statusName}만 해제합니다."
                    : "보급을 기록하지 못했습니다. 가방 공간과 저장 슬롯을 확인해 주세요.");
            }

            if (segment == null || !Chapter4StoryVoice.TryShow(segment, CommitSupply)) CommitSupply();
        }

        private static void InspectMainObjective(Site site)
        {
            var quest = QuestService.ActiveMainQuest;
            bool active = quest?.Definition.QuestId == site.QuestId && quest.CurrentObjective?.TargetId == site.Target;
            if (active)
            {
                string segment = site.Target switch
                {
                    "ch4_normal_lamp" => "31-B",
                    "ch4_canal_pump" => "31-C",
                    "ch4_city_arrival" => "31-D",
                    "ch4_mother_reunion" => "32-A",
                    "ch4_eldion_hearth" => "32-B",
                    "ch4_hearth_tablet" => "33-A",
                    "ch4_visor_repaired" => "33-B",
                    "ch4_headphone_consent" => "33-D",
                    "ch4_industrial_request" => "33-E",
                    "ch4_injured_worker" => "34-B",
                    "ch4_mother_conflict" => "35-A",
                    "ch4_haren_garden" => "35-B",
                    "ch4_mother_reconcile" => "35-C",
                    "ch4_miel_tea" => "35-D",
                    "ch4_eldion_underground" => "36-A",
                    "ch4_mana_measurement" => "36-C",
                    "ch4_underground_party" => "36-D",
                    "ch4_supply_gauge" => "37-A",
                    "ch4_boss_revealed" => "37-D",
                    "ch4_boss_ready" => "37-E",
                    "ch4_boss_victory" => "38-D",
                    "ch4_eldion_farewell" => "39-A|39-B",
                    "ch4_party_farewell" => "39-C",
                    "ch4_mother_farewell" => "39-D",
                    _ => null
                };
                if (segment != null && Chapter4StoryVoice.TryShow(segment,
                    () => QuestService.TryCommitChapter4Action(site.QuestId, site.Type, site.Target)))
                    return;
                bool saved = QuestService.TryCommitChapter4Action(site.QuestId, site.Type, site.Target);
                DialoguePresenter.Instance.Show(quest.Definition.DisplayName, saved
                    ? "확인한 내용을 기록했습니다." : "기록을 저장하지 못했습니다. 다시 확인해 주세요.");
                return;
            }
            if (site.Target == "ch4_boss_ready" && QuestService.GetState(site.QuestId) == QuestState.Completed)
                DialoguePresenter.Instance.Show("보스 구역", "동력 차단과 진입 준비를 마쳤습니다.");
            else
                DialoguePresenter.Instance.Show("설비", "앞선 목표를 먼저 확인하세요.");
        }

        private static void InteractMainCircuit(Site site)
        {
            var progress = QuestService.ActiveMainQuest;
            if (progress != null && progress.Definition.QuestId == site.QuestId &&
                progress.CurrentObjective?.TargetId == site.Target)
            {
                if (site.Target == "ch4_control_circuit") ShowMainControl(site, false, false);
                else if (site.Target == "ch4_lamp_circuit" &&
                    Chapter4StoryVoice.TryShow("33-C", () => ShowMainSwitch(site), 0, 2)) return;
                else ShowMainSwitch(site);
                return;
            }
            bool completed = QuestService.GetState(site.QuestId) == QuestState.Completed;
            if (progress != null && progress.Definition.QuestId == site.QuestId)
                for (int i = 0; i < progress.CurrentObjectiveIndex; i++)
                    if (progress.Definition.Objectives[i].TargetId == site.Target) completed = true;
            DialoguePresenter.Instance.Show("마력 회로",
                completed ? "공급 상태가 확정되었습니다." : "마력 회로를 조작하려면 앞선 조사 목표를 완료해야 합니다.");
        }

        private static void ShowMainSwitch(Site site)
        {
            bool lamp = site.Target == "ch4_lamp_circuit";
            string from = lamp ? "미연결 단자" : "고장 설비";
            string to = lamp ? "등불" : "안전 통로 · 고장 분기 차단";
            Main21ChoicePanel.Show("마력원 → 전환 장치 → " + from,
                new[] { to + "에 연결", "힌트", "초기화", "닫기" }, choice =>
                {
                    if (choice == 0) ResolveMainCircuit(site, "마력원 → " + to);
                    if (choice == 1) DialoguePresenter.Instance.Show("마력 회로", "목표 장치에 연결하세요. 조작 비용은 없습니다.");
                    if (choice == 2) ShowMainSwitch(site);
                });
        }

        // A는 폭주 분리를, B는 분리 후 공급 목적지를 결정합니다. 미완료 입력은 패널에서만 유지됩니다.
        private static void ShowMainControl(Site site, bool a, bool b)
        {
            string result = a ? (b ? "동력 차단 제어판" : "예비 회로") : "폭주 계통";
            string title = $"A {(a ? "분리" : "연결")} · B {(b ? "제어판" : "예비")} → {result}" + Environment.NewLine + "도시 공급 유지";
            Main21ChoicePanel.Show(title, new[] { "A 전환", "B 전환", "힌트", "초기화", "닫기" }, choice =>
            {
                if (choice == 4) return;
                if (choice == 3) { ShowMainControl(site, false, false); return; }
                if (choice == 2)
                {
                    Main21ChoicePanel.Show("폭주 분기를 분리하고 동력 차단 제어판에 공급하세요.",
                        new[] { "조작으로 돌아가기", "닫기" },
                        hint => { if (hint == 0) ShowMainControl(site, a, b); });
                    return;
                }
                if (choice == 0) a = !a;
                if (choice == 1) b = !b;
                if (a && b) ResolveMainCircuit(site, "폭주 분리 · 동력 차단 제어판 공급");
                else ShowMainControl(site, a, b);
            });
        }

        private static void ResolveMainCircuit(Site site, string status)
        {
            bool saved = QuestService.TryCommitChapter4Action(site.QuestId, site.Type, site.Target);
            if (saved && site.Target == "ch4_lamp_circuit" && Chapter4StoryVoice.TryShow("33-C", skip: 2)) return;
            if (saved && site.Target == "ch4_industrial_circuit" && Chapter4StoryVoice.TryShow("34-C")) return;
            DialoguePresenter.Instance.Show("마력 회로", saved ? status : "연결을 저장하지 못했습니다. 다시 시도해 주세요.");
        }

        private static void Talk(Site site, QuestDefinition quest, QuestState state)
        {
            var dialogue = DialoguePresenter.Instance;
            string speaker = site.QuestId switch
            {
                Canal => "수로 관리인",
                Auxiliary => "현장 안내 장치",
                "side_ch4_lamp_keeper" => "가로등 관리인",
                "side_ch4_apprentice" => "공방 견습공",
                "side_ch4_maintenance_lead" => "정비 책임자",
                _ => "도시 주민"
            };
            if (state == QuestState.Available)
            {
                dialogue.ShowConfirmation(speaker, quest.AcceptanceDialogue, "수락", "나중에", () =>
                {
                    dialogue.Hide();
                    if (!QuestService.TryCommitChapter4Action(site.QuestId, site.Type, site.Target))
                        dialogue.Show(speaker, "의뢰를 저장하지 못했습니다. 다시 시도해 주세요.");
                });
                return;
            }
            if (state == QuestState.Completed)
            {
                dialogue.Show(speaker, quest.CompletionDialogue);
                return;
            }

            bool ready = false;
            foreach (var progress in QuestService.ActiveSideQuests)
                if (progress.Definition.QuestId == site.QuestId && progress.CurrentObjective == null)
                    ready = true;
            bool completed = ready && QuestService.TryCommitChapter4Action(site.QuestId, site.Type, site.Target);
            dialogue.Show(speaker, completed ? quest.CompletionDialogue :
                ready ? "완료를 저장하지 못했습니다. 다시 시도해 주세요." :
                string.IsNullOrWhiteSpace(quest.InsufficientDialogue) ? "현재 의뢰 목표를 확인하세요." : quest.InsufficientDialogue);
        }

        // 메인 A/B나 보스 제어판에 손대지 않고 보조 회로의 성공만 독립 목표에 기록합니다.
        private static void ShowCircuit(Site site)
        {
            Main21ChoicePanel.Show("마력원 → 전환 장치 → 미연결", new[]
            {
                "보조 안전장치로 연결", "힌트", "초기화", "닫기"
            }, choice =>
            {
                if (choice == 0)
                {
                    bool saved = QuestService.TryCommitChapter4Action(site.QuestId, site.Type, site.Target);
                    DialoguePresenter.Instance.Show("보조 안전 회로",
                        saved ? "마력원 → 전환 장치 → 보조 안전장치" : "연결을 저장하지 못했습니다. 다시 시도해 주세요.");
                }
                if (choice == 1) DialoguePresenter.Instance.Show("보조 안전 회로", "전환 장치를 보조 안전장치 쪽으로 연결하세요.");
                if (choice == 2) ShowCircuit(site);
            });
        }
    }

    // 지하 전멸은 실제로 밟은 지상 정비 쉼터로 돌아옵니다. 던전 내부에 안전지대를 추가하지 않습니다.
    internal sealed class Chapter4ShelterCheckpoint : MonoBehaviour
    {
        private const string Id = "safezone_ch4_maintenance_shelter";

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent<PlayerController>(out var player) ||
                !string.IsNullOrEmpty(GameSessionData.PendingSpawnPointId) ||
                GameSessionData.LastSafeZoneId == Id) return;
            GameSessionData.ActivateSafeZone(Id, gameObject.scene.name, "Spawn_Chapter4_MaintenanceShelter");
            if (GameSaveService.CurrentSlotIndex > 0)
                GameSaveService.SaveCurrentWorldPosition(player.transform.position, gameObject.scene.name);
        }
    }
}
