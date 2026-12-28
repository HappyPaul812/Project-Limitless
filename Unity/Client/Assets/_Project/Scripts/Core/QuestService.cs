using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectLimitless.Core
{
    public enum QuestState { Locked, Available, Active, Completed }
    public enum NpcQuestMarkerState { None, Available, ActiveObjective, ReadyToTurnIn }

    // 저장 파일에는 Scene 오브젝트 대신 안정적인 목표 ID와 진행 횟수만 남깁니다.
    // 불러올 때 QuestDefinition의 현재 목표 목록에 다시 맞춰 오래된 저장도 읽을 수 있습니다.
    [Serializable]
    public sealed class QuestObjectiveProgressData
    {
        public string ObjectiveId = string.Empty;
        public int CurrentCount;
    }

    // 진행 중인 퀘스트 한 개의 목표별 스냅샷입니다. 완료한 퀘스트는 아래 CompletedQuestIds로 옮깁니다.
    [Serializable]
    public sealed class ActiveQuestSaveData
    {
        public string QuestId = string.Empty;
        public QuestObjectiveProgressData[] Objectives = Array.Empty<QuestObjectiveProgressData>();
    }

    // 메인·서브 퀘스트의 진행 상태와 화면에서 추적할 퀘스트 ID를 함께 저장합니다.
    [Serializable]
    public sealed class QuestProgressSaveData
    {
        public ActiveQuestSaveData[] ActiveQuests = Array.Empty<ActiveQuestSaveData>();
        public string[] CompletedQuestIds = Array.Empty<string>();
        public string TrackedQuestId = string.Empty;
        // 구버전에는 없는 선택 필드입니다. 발견 대사를 끝냈으면 이어하기에서 빛 조사만 복원합니다.
        public bool Main08LightRevealed;
        // 선택 필드이므로 구버전 JSON은0. 목표13개와 SaveVersion1은 변경하지 않습니다.
        public int Main21Flags;
        // Main22의 서로 다른 두 흔적 기록입니다. 옛 Version1 저장에는 없으므로0으로 복원합니다.
        public int Main22ClueFlags;
        // Main23의 두 독립 흔적입니다. 이전 저장에서 빠져 있으면 0입니다.
        public int Main23ClueFlags;
    }

    /// <summary>실행 중인 한 퀘스트의 목표별 횟수를 보관합니다.</summary>
    public sealed class QuestRuntimeState
    {
        private readonly int[] objectiveCounts;
        public QuestRuntimeState(QuestDefinition definition, int[] counts = null)
        {
            Definition = definition;
            objectiveCounts = new int[definition.Objectives.Count];
            if (counts != null) Array.Copy(counts, objectiveCounts, Math.Min(counts.Length, objectiveCounts.Length));
        }
        public QuestDefinition Definition { get; }
        // 보유 재료는 누적 횟수가 아닙니다. 판매·납품·로드 후에도 현재 인벤토리가 정본입니다.
        public IReadOnlyList<int> ObjectiveCounts => Definition.IsItemDelivery
            ? Definition.Objectives.Select((x, i) => CountAt(i)).ToArray() : objectiveCounts;
        private int CountAt(int index)
        {
            var objective = Definition.Objectives[index];
            return objective.ObjectiveType == QuestObjectiveType.CollectItem
                ? Math.Min(objective.RequiredCount, InventoryService.GetItemCount(objective.TargetId)) : objectiveCounts[index];
        }
        public int CurrentObjectiveIndex
        {
            get
            {
                for (int i = 0; i < objectiveCounts.Length; i++)
                    if (CountAt(i) < Definition.Objectives[i].RequiredCount) return i;
                return objectiveCounts.Length;
            }
        }
        // 발견과 조사는 한 목표 ID를 공유하지만 HUD와 퀘스트 기록에는 현재 할 일을 표시합니다.
        public string CurrentObjectiveDescription =>
            QuestService.Main08LightRevealed && Definition.QuestId == World.MainQuest08FieldFlow.QuestId &&
            CurrentObjective?.TargetId == World.MainQuest08FieldFlow.DeepZone
                ? "가까이에서 의문의 빛을 조사하세요."
                : CurrentObjective?.Description;

        public QuestObjectiveDefinition CurrentObjective => CurrentObjectiveIndex < Definition.Objectives.Count
            ? Definition.Objectives[CurrentObjectiveIndex] : null;
        internal bool Notify(QuestObjectiveType type, string targetId)
        {
            // 이전 목표를 다시 조사해도 진행되지 않도록 현재 순서의 목표 하나만 비교합니다.
            // 대화가 끝나거나 전투 승리가 확정된 호출자가 사건을 알릴 때만 횟수를 올립니다.
            int index = CurrentObjectiveIndex;
            if (index >= Definition.Objectives.Count) return false;
            QuestObjectiveDefinition objective = Definition.Objectives[index];
            if (objective.ObjectiveType != type || !string.Equals(objective.TargetId, targetId, StringComparison.Ordinal)) return false;
            objectiveCounts[index] = Math.Min(objective.RequiredCount, objectiveCounts[index] + 1);
            return true;
        }
    }

    /// <summary>
    /// 퀘스트 상태와 사건 알림만 담당합니다. Scene을 검색하지 않으며 NPC·장소·전투 시스템이
    /// stable ID를 명시적으로 알려 줄 때만 현재 순차 목표를 진행합니다.
    /// </summary>
    public static class QuestService
    {
        private static readonly Dictionary<string, QuestRuntimeState> active = new Dictionary<string, QuestRuntimeState>(StringComparer.Ordinal);
        private static readonly HashSet<string> completed = new HashSet<string>(StringComparer.Ordinal);
        private static string trackedQuestId = string.Empty;
        public static event Action Changed;
        private static bool delivering;
        static QuestService() => InventoryService.Changed += () =>
        {
            // 납품 중간 상태는 숨기고 전체 확정 후 UI에 알립니다.
            if (!delivering && ActiveSideQuests.Any(x => x.Definition.IsItemDelivery)) Changed?.Invoke();
        };

        public static IReadOnlyCollection<QuestRuntimeState> ActiveQuests => active.Values;
        public static IEnumerable<QuestRuntimeState> ActiveSideQuests => active.Values.Where(x => x.Definition.QuestType == QuestType.Side);
        public static IEnumerable<string> CompletedQuestIds => completed;
        public static QuestRuntimeState ActiveMainQuest => active.Values.FirstOrDefault(x => x.Definition.QuestType == QuestType.Main);
        internal static bool Main08LightRevealed { get; private set; }

        internal static void RevealMain08Light()
        {
            Main08LightRevealed = true;
            Changed?.Invoke();
        }
        public static string TrackedQuestId => trackedQuestId;

        public static QuestState GetState(string questId)
        {
            if (completed.Contains(questId ?? string.Empty)) return QuestState.Completed;
            if (active.ContainsKey(questId ?? string.Empty)) return QuestState.Active;
            if (!QuestCatalog.TryGet(questId, out QuestDefinition definition)) return QuestState.Locked;
            return definition.PrerequisiteQuestIds.All(completed.Contains) ? QuestState.Available : QuestState.Locked;
        }

        public static bool TryStart(string questId)
        {
            if (GetState(questId) != QuestState.Available || !QuestCatalog.TryGet(questId, out QuestDefinition definition)
                || definition.Objectives.Count == 0) return false;
            if (definition.QuestType == QuestType.Main && ActiveMainQuest != null) return false;
            active.Add(definition.QuestId, new QuestRuntimeState(definition));
            if (string.IsNullOrEmpty(trackedQuestId) || definition.QuestType == QuestType.Main) trackedQuestId = definition.QuestId;
            if (definition.QuestType == QuestType.Side && GameSaveService.CurrentSlotIndex > 0) GameSaveService.SaveCurrentSession();
            Changed?.Invoke();
            return true;
        }

        public static bool TryTrack(string questId)
        {
            if (!active.ContainsKey(questId ?? string.Empty)) return false;
            trackedQuestId = questId;
            if (GameSaveService.CurrentSlotIndex > 0) GameSaveService.SaveCurrentSession();
            Changed?.Invoke();
            return true;
        }

        public static QuestRuntimeState GetTrackedQuest()
        {
            if (active.TryGetValue(trackedQuestId, out QuestRuntimeState selected)) return selected;
            QuestRuntimeState main = ActiveMainQuest;
            return main ?? active.Values.FirstOrDefault();
        }

        /// <summary>
        /// NPC 이름이나 GameObject 이름을 보지 않고 stable ID와 퀘스트 데이터만 비교합니다.
        /// Presenter가 상태 변경 이벤트 때만 호출하므로 매 프레임 Catalog 전체를 훑지 않습니다.
        /// </summary>
        public static NpcQuestMarkerState GetNpcMarkerState(string npcId)
        {
            if (string.IsNullOrWhiteSpace(npcId)) return NpcQuestMarkerState.None;
            if (active.Values.Any(x => (x.Definition.IsItemDelivery ? CanDeliverItems(x.Definition) : x.CurrentObjective == null)
                && string.Equals(x.Definition.TurnInNpcId, npcId, StringComparison.Ordinal)))
                return NpcQuestMarkerState.ReadyToTurnIn;
            if (active.Values.Any(x => x.CurrentObjective?.ObjectiveType == QuestObjectiveType.TalkToNpc
                && string.Equals(x.CurrentObjective.TargetId, npcId, StringComparison.Ordinal)))
                return NpcQuestMarkerState.ActiveObjective;
            if (active.Values.Any(x => x.Definition.IsItemDelivery && x.Definition.TurnInNpcId == npcId))
                return NpcQuestMarkerState.ActiveObjective;
            if (QuestCatalog.All.Any(x => GetState(x.QuestId) == QuestState.Available
                && string.Equals(x.StartNpcId, npcId, StringComparison.Ordinal)))
                return NpcQuestMarkerState.Available;
            return NpcQuestMarkerState.None;
        }

        public static void NotifyNpcTalked(string npcId) => Notify(QuestObjectiveType.TalkToNpc, npcId);
        public static void NotifyLocationReached(string locationId) => Notify(QuestObjectiveType.ReachLocation, locationId);
        public static void NotifyEncounterWon(string encounterId)
        {
            if (encounterId == null || !encounterId.StartsWith("ch4_", StringComparison.Ordinal))
            {
                Notify(QuestObjectiveType.DefeatEncounter, encounterId);
                return;
            }

            // 새 지정 조우는 승리 콜백이 현재 목표와 일치할 때만 저장합니다.
            // 이미 지나간 목표의 콜백은 재진입·중복 전투 결과를 진행에 반영하지 않습니다.
            foreach (var state in active.Values.ToArray())
                if (state.CurrentObjective?.TargetId == encounterId &&
                    state.CurrentObjective.ObjectiveType == QuestObjectiveType.DefeatEncounter)
                    TryCommitChapter4Action(state.Definition.QuestId, QuestObjectiveType.DefeatEncounter, encounterId);
        }
        public static void NotifyInteraction(string interactionId) => Notify(QuestObjectiveType.Interact, interactionId);
        public static void NotifySignal(string signalId) => Notify(QuestObjectiveType.GenericSignal, signalId);

        private static void Notify(QuestObjectiveType type, string targetId)
        {
            if (string.IsNullOrWhiteSpace(targetId)) return;
            foreach (QuestRuntimeState state in active.Values.ToArray())
            {
                // 재료 의뢰는 일반 대화/전투 알림으로 완료하지 않고 명시적인 납품만 허용합니다.
                if (state.Definition.IsItemDelivery) continue;
                if (state.CurrentObjective == null
                    && type == QuestObjectiveType.TalkToNpc
                    && string.Equals(state.Definition.TurnInNpcId, targetId, StringComparison.Ordinal))
                {
                    Complete(state);
                    continue;
                }
                if (!state.Notify(type, targetId)) continue;
                if (state.CurrentObjective == null && string.IsNullOrEmpty(state.Definition.TurnInNpcId))
                {
                    if (!Complete(state) && GameSaveService.CurrentSlotIndex > 0) GameSaveService.SaveCurrentSession();
                }
                else Changed?.Invoke();
            }
        }

        /// <summary>동일 아이템을 요구하는 목표도 합산해 서로 같은 재료를 두 번 인정하지 않습니다.</summary>
        private static Dictionary<string, int> DeliveryRequirements(QuestDefinition definition)
        {
            var result = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var objective in definition.Objectives)
            {
                result.TryGetValue(objective.TargetId, out int count);
                result[objective.TargetId] = checked(count + objective.RequiredCount);
            }
            return result;
        }

        public static bool CanDeliverItems(QuestDefinition definition) => definition != null && definition.IsItemDelivery
            && DeliveryRequirements(definition).All(x => ItemCatalog.TryGet(x.Key, out _) && InventoryService.HasItem(x.Key, x.Value));

        /// <summary>
        /// 납품 한 번의 재료 소비·보상·완료 기록을 동기 확정합니다. 먼저 전체 조건을 검사하고
        /// 처리 중 재진입을 막아 같은 클릭/대화 알림이 재료와 보상을 중복 처리하지 못하게 합니다.
        /// 메인 퀘스트의 Complete 경로는 그대로 유지합니다.
        /// </summary>
        public static bool TryDeliverSideQuest(string questId, string npcId)
        {
            if (delivering || !active.TryGetValue(questId ?? string.Empty, out QuestRuntimeState state)
                || !state.Definition.IsItemDelivery || state.Definition.TurnInNpcId != npcId
                || !CanDeliverItems(state.Definition)) return false;
            var reward = state.Definition.Reward;
            if (reward == null || reward.Experience < 0 || reward.Currency < 0
                || EconomyService.GetCurrency() > int.MaxValue - reward.Currency) return false;
            var requirements = DeliveryRequirements(state.Definition);
            // 재료를 소비한 뒤 확보된 칸까지 포함해 보상 전체를 검사하고, 부족하면 가방을 복구합니다.
            InventoryEntry[] before = InventoryService.ExportSaveData();
            var questBefore = ExportSaveData();
            var resourcesBefore = PartyResourceService.ExportSaveData();
            int levelBefore = GameSessionData.Level;
            int experienceBefore = GameSessionData.CurrentExperience;
            int currencyBefore = EconomyService.GetCurrency();
            delivering = true;
            try
            {
                foreach (var pair in requirements)
                    if (!InventoryService.TryRemoveItem(pair.Key, pair.Value)) { InventoryService.ImportSaveData(before); return false; }
                int previousLevel = GameSessionData.Level;
                if (!reward.TryApply()) { InventoryService.ImportSaveData(before); return false; }
                active.Remove(questId); completed.Add(questId);
                if (trackedQuestId == questId) trackedQuestId = ActiveMainQuest?.Definition.QuestId ?? string.Empty;
                if (GameSessionData.Level > previousLevel)
                {
                    CharacterGrowthStats growth = CharacterGrowthCalculator.Calculate(GameSessionData.SelectedJobId, GameSessionData.Level);
                    int hp = EquipmentService.MaxHp(PartyResourceService.PlayerCharacterId,
                        CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth));
                    if (GameSessionData.SelectedJobId == "sharpshooter") hp = BeastCompanionService.GetEffectiveMaxHp(hp,
                        BeastCompanionService.GetEquippedId(PartyResourceService.PlayerCharacterId));
                    PartyResourceService.HealFully(PartyResourceService.PlayerCharacterId, hp,
                        CharacterGrowthCalculator.CalculateMaxMp(GameSessionData.SelectedJobId, growth));
                }
                if (GameSaveService.CurrentSlotIndex > 0 && !GameSaveService.SaveCurrentSession())
                {
                    EconomyService.Import(currencyBefore);
                    GameSessionData.ConfigureProgress(levelBefore, experienceBefore);
                    PartyResourceService.ImportSaveData(resourcesBefore);
                    InventoryService.ImportSaveData(before);
                    ImportSaveData(questBefore);
                    return false;
                }
            }
            finally { delivering = false; }
            Changed?.Invoke();
            return true;
        }

        /// <summary>NPC/QuestLog/HUD가 동일한 수량과 납품 안내 문구를 사용합니다.</summary>
        public static string BuildItemProgress(QuestRuntimeState state)
        {
            if (state == null || !state.Definition.IsItemDelivery) return string.Empty;
            var lines = state.Definition.Objectives.Select(x =>
            {
                ItemCatalog.TryGet(x.TargetId, out ItemDefinition item);
                return $"{item?.DisplayName ?? x.TargetId} {Math.Min(x.RequiredCount, InventoryService.GetItemCount(x.TargetId))}/{x.RequiredCount}";
            });
            return string.Join("\n", lines) + (CanDeliverItems(state.Definition)
                ? "\n필요한 재료를 모두 모았습니다. 의뢰한 NPC에게 전달하세요." : "\n재료를 모아 의뢰한 NPC에게 전달하세요.");
        }

        /// <summary>의뢰 선택 창에서는 선택한 조사 의뢰만 마칩니다. 같은 NPC의 메인 대화 목표는 진행하지 않습니다.</summary>
        internal static bool TryTurnInInvestigation(string questId, string npcId)
        {
            if (!active.TryGetValue(questId, out var state) || state.Definition.QuestType != QuestType.Side ||
                state.Definition.IsItemDelivery || state.CurrentObjective != null ||
                string.IsNullOrEmpty(npcId) || state.Definition.TurnInNpcId != npcId) return false;
            Complete(state);
            return completed.Contains(questId);
        }

        private static bool IsAutomaticRewardPending(QuestRuntimeState state) =>
            !state.Definition.IsItemDelivery && state.CurrentObjective == null &&
            string.IsNullOrEmpty(state.Definition.TurnInNpcId);

        public static bool HasPendingAutomaticRewards => active.Values.Any(IsAutomaticRewardPending);

        public static bool TryClaimPendingAutomaticRewards()
        {
            bool claimed = false;
            foreach (var quest in active.Values.Where(IsAutomaticRewardPending).ToArray())
                claimed |= Complete(quest);
            return claimed;
        }

        private static bool Complete(QuestRuntimeState state, bool publish = true)
        {
            if (publish && GameSaveService.CurrentSlotIndex > 0)
            {
                if (delivering) return false;
                var quest = ExportSaveData();
                var inventory = InventoryService.ExportSaveData();
                var companions = CompanionRosterService.ExportSaveData();
                var resources = PartyResourceService.ExportSaveData();
                int currency = EconomyService.GetCurrency();
                int level = GameSessionData.Level;
                int experience = GameSessionData.CurrentExperience;
                delivering = true;
                try
                {
                    if (!Complete(state, publish: false)) return false;
                    if (GameSaveService.SaveCurrentSession())
                    {
                        Changed?.Invoke();
                        return true;
                    }
                    EconomyService.Import(currency);
                    InventoryService.ImportSaveData(inventory);
                    CompanionRosterService.ImportSaveData(companions);
                    PartyResourceService.ImportSaveData(resources);
                    GameSessionData.ConfigureProgress(level, experience);
                    ImportSaveData(quest);
                    return false;
                }
                finally { delivering = false; }
            }

            // 보상을 먼저 원자적으로 지급해야 인벤토리 부족 시 완료 기록만 남는 손실을 피할 수 있습니다.
            int previousLevel = GameSessionData.Level;
            if (!state.Definition.Reward.TryApply()) return false;
            if (GameSessionData.Level > previousLevel)
            {
                CharacterGrowthStats growth = CharacterGrowthCalculator.Calculate(GameSessionData.SelectedJobId, GameSessionData.Level);
                int maxHp = EquipmentService.MaxHp(PartyResourceService.PlayerCharacterId,
                    CharacterGrowthCalculator.CalculateMaxHp(GameSessionData.SelectedJobId, growth));
                if (GameSessionData.SelectedJobId == "sharpshooter")
                    maxHp = BeastCompanionService.GetEffectiveMaxHp(maxHp,
                        BeastCompanionService.GetEquippedId(PartyResourceService.PlayerCharacterId));
                PartyResourceService.HealFully(PartyResourceService.PlayerCharacterId,
                    maxHp,
                    CharacterGrowthCalculator.CalculateMaxMp(GameSessionData.SelectedJobId, growth));
            }
            active.Remove(state.Definition.QuestId);
            completed.Add(state.Definition.QuestId);
            // 완료 기록·영구 해금·자동 편성을 같은 저장 경계 안에서 확정합니다.
            if (state.Definition.QuestId == "main_09_reunion_in_silence")
                CompanionRosterService.UnlockPaul(GameSessionData.SelectedJobId);
            if (state.Definition.QuestId == "main_15_burning_traces")
                CompanionRosterService.UnlockSerin();
            if (trackedQuestId == state.Definition.QuestId) trackedQuestId = string.Empty;
            StartAvailableChapter4Main();
            if (publish)
            {
                if (GameSaveService.CurrentSlotIndex > 0) GameSaveService.SaveCurrentSession();
                Changed?.Invoke();
            }
            return true;
        }

        /// <summary>Chapter4의 의뢰 수락·조사·보고를 한 슬롯 저장으로 확정합니다. 기록에 실패하면 목표와 보상을 함께 복구합니다.</summary>
        public static bool TryCommitChapter4Action(string questId, QuestObjectiveType type, string targetId)
        {
            if (string.IsNullOrEmpty(questId) || (!questId.StartsWith("side_ch4_", StringComparison.Ordinal)
                    && !questId.EndsWith("_chapter4", StringComparison.Ordinal))
                || !QuestCatalog.TryGet(questId, out var definition)
                || delivering || GameSaveService.CurrentSlotIndex <= 0) return false;

            // 보급과 목표를 같은 슬롯에 저장해야 재시도나 이어하기로 중복 지급되지 않습니다.
            string supplyItemId = (questId, targetId) switch
            {
                ("main_31_chapter4", "ch4_soda_supplied") => "item_shock_insulation_potion",
                ("main_34_chapter4", "ch4_stabilizer_supplied") => "item_current_stabilizer",
                ("main_37_chapter4", "ch4_capsule_supplied") => "item_insulation_capsule",
                _ => null
            };
            const int supplyCount = 2;
            bool hasSupply = supplyItemId != null;
            var before = ExportSaveData();
            var state = GetState(questId);
            bool report = false;
            if (state == QuestState.Available && definition.QuestType == QuestType.Side && type == QuestObjectiveType.TalkToNpc && targetId == definition.StartNpcId)
            {
                active.Add(questId, new QuestRuntimeState(definition));
                if (string.IsNullOrEmpty(trackedQuestId)) trackedQuestId = questId;
            }
            else if (state == QuestState.Active)
            {
                var progress = active[questId];
                report = progress.CurrentObjective == null && type == QuestObjectiveType.TalkToNpc
                    && targetId == definition.TurnInNpcId;
                if (!report && !progress.Notify(type, targetId)) return false;
                // 보고 대상이 없는 마지막 조사·승리를 일반 퀘스트와 같은 완료 지점으로 연결합니다.
                report |= progress.CurrentObjective == null && string.IsNullOrEmpty(definition.TurnInNpcId);
            }
            else return false;

            int currency = EconomyService.GetCurrency();
            int level = GameSessionData.Level;
            int experience = GameSessionData.CurrentExperience;
            var resources = report ? PartyResourceService.ExportSaveData() : null;
            var inventory = report || hasSupply ? InventoryService.ExportSaveData() : null;
            delivering = true;
            try
            {
                if ((!hasSupply || InventoryService.TryAddItem(supplyItemId, supplyCount)) &&
                    (!report || Complete(active[questId], publish: false)) && GameSaveService.SaveCurrentSession())
                {
                    Changed?.Invoke();
                    return true;
                }
                if (report)
                {
                    EconomyService.Import(currency);
                    GameSessionData.ConfigureProgress(level, experience);
                    PartyResourceService.ImportSaveData(resources);
                }
                if (report || hasSupply) InventoryService.ImportSaveData(inventory);
                ImportSaveData(before);
                return false;
            }
            finally { delivering = false; }
        }

        // 선행 퀘스트 완료와 다음 Chapter4 목표의 개시를 같은 저장 기록에 넣습니다.
        // 구버전 슬롯도 이전 완료 기록만 있으면 같은 순서로 이어집니다.
        private static void StartAvailableChapter4Main()
        {
            if (ActiveMainQuest != null || !completed.Contains(World.Chapter3Main27Flow.EndingQuest)) return;
            var next = QuestCatalog.All.FirstOrDefault(quest => quest.QuestType == QuestType.Main &&
                quest.QuestId.EndsWith("_chapter4", StringComparison.Ordinal) && quest.Objectives.Count > 0 &&
                GetState(quest.QuestId) == QuestState.Available);
            if (next == null) return;
            active.Add(next.QuestId, new QuestRuntimeState(next));
            trackedQuestId = next.QuestId;
        }

        public static QuestProgressSaveData ExportSaveData()
        {
            return new QuestProgressSaveData
            {
                ActiveQuests = active.Values.Select(state => new ActiveQuestSaveData
                {
                    QuestId = state.Definition.QuestId,
                    Objectives = state.Definition.Objectives.Select((objective, index) => new QuestObjectiveProgressData
                    { ObjectiveId = objective.ObjectiveId, CurrentCount = state.ObjectiveCounts[index] }).ToArray()
                }).ToArray(),
                CompletedQuestIds = completed.ToArray(),
                TrackedQuestId = trackedQuestId,
                Main08LightRevealed = Main08LightRevealed &&
                    ActiveMainQuest?.CurrentObjective?.TargetId == World.MainQuest08FieldFlow.DeepZone,
                Main21Flags = Main21Progress.Flags,
                Main22ClueFlags = Main22Progress.Flags,
                Main23ClueFlags = Main23Progress.Flags
            };
        }

        public static void ImportSaveData(QuestProgressSaveData data)
        {
            active.Clear(); completed.Clear(); trackedQuestId = string.Empty;
            Main08LightRevealed = data?.Main08LightRevealed ?? false;
            Main21Progress.Restore(data?.Main21Flags ?? 0);
            Main22Progress.Restore(data?.Main22ClueFlags ?? 0);
            Main23Progress.Restore(data?.Main23ClueFlags ?? 0);
            if (data == null) { Changed?.Invoke(); return; }
            if (data.CompletedQuestIds != null)
                foreach (string questId in data.CompletedQuestIds)
                    if (!string.IsNullOrWhiteSpace(questId)) completed.Add(questId);
            if (data.ActiveQuests != null)
            {
                foreach (ActiveQuestSaveData saved in data.ActiveQuests)
                {
                    if (saved == null || completed.Contains(saved.QuestId) || !QuestCatalog.TryGet(saved.QuestId, out QuestDefinition definition)) continue;
                    int[] counts = new int[definition.Objectives.Count];
                    for (int i = 0; i < definition.Objectives.Count; i++)
                    {
                        QuestObjectiveProgressData progress = saved.Objectives?.FirstOrDefault(x => x != null
                            && string.Equals(x.ObjectiveId, definition.Objectives[i].ObjectiveId, StringComparison.Ordinal));
                        counts[i] = Math.Min(definition.Objectives[i].RequiredCount, Math.Max(0, progress?.CurrentCount ?? 0));
                    }
                    // Main23은 독립 흔적 비트가 정본입니다. 손상된 횟수로 조사나 뒤 단계를 건너뛰지 않도록 복원합니다.
                    if (definition.QuestId == "main_23_southbound_traces" && counts.Length == 5)
                    {
                        if (counts[0] == 0) Main23Progress.Restore(0);
                        counts[1] = (Main23Progress.HasClue(0) ? 1 : 0) + (Main23Progress.HasClue(1) ? 1 : 0);
                        if (counts[1] < 2) for (int j = 2; j < counts.Length; j++) counts[j] = 0;
                    }
                    if (definition.QuestType == QuestType.Main && active.Values.Any(x => x.Definition.QuestType == QuestType.Main)) continue;
                    active[definition.QuestId] = new QuestRuntimeState(definition, counts);
                }
            }
            StartAvailableChapter4Main();
            if (!string.IsNullOrEmpty(data.TrackedQuestId) && active.ContainsKey(data.TrackedQuestId)) trackedQuestId = data.TrackedQuestId;
            Changed?.Invoke();
        }

        public static void Reset()
        { active.Clear(); completed.Clear(); trackedQuestId = string.Empty; Main08LightRevealed = false; Main21Progress.Restore(0); Main22Progress.Restore(0); Main23Progress.Restore(0); Changed?.Invoke(); }
    }
}
