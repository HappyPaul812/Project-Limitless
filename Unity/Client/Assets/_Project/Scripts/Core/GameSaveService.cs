using System;
using System.IO;
using System.Linq;
using System.Text;
using ProjectLimitless.Player;
using UnityEngine;

namespace ProjectLimitless.Core
{
    /// <summary>JSON은 값만 저장합니다. Unity Object 대신 기존 데이터 Asset을 다시 찾을 안정적인 ID를 기록합니다.</summary>
    [Serializable]
    public sealed class GameSaveData
    {
        public int Version = GameSaveService.CurrentVersion;
        public string PlayerName = string.Empty;
        public string PlayerVisualId = string.Empty;
        // 기존 Version1 JSON에는 없습니다. 빈 값·알 수 없는 ID는 기존 성별/Path 외형으로 복원합니다.
        public string AppearanceId = string.Empty;
        public string PathId = string.Empty;
        public string JobId = string.Empty;
        public int Level = 1;
        public int CurrentExperience;
        public string CurrentSceneId = string.Empty;
        public string SpawnPointId = string.Empty;
        public string LastSafeZoneId = string.Empty;
        public string LastSafeZoneSceneId = string.Empty;
        public string LastSafeZoneSpawnPointId = string.Empty;
        // Version 1 파일에 이 필드가 없어도 JsonUtility는 false/0으로 채우므로 기존 저장은 SpawnPoint fallback을 사용합니다.
        public bool HasSavedWorldPosition;
        public float SavedPositionX;
        public float SavedPositionY;
        // Version 1의 옛 JSON에는 이 배열이 없어 null이 됩니다. 복원 시 null을 "아직 자원 기록 없음"으로
        // 해석하고 첫 전투 최대치로 초기화하므로 기존 슬롯을 강제로 삭제하지 않습니다.
        public PartyMemberResourceSaveData[] PartyResources;
        public int Currency;
        // ItemDefinition Asset 자체가 아니라 읽기 쉬운 ItemId/Count 배열만 JSON에 기록합니다.
        public InventoryEntry[] Inventory;
        public int BagExpansionLevel;
        public bool BagExpansionTicket;
        public InventoryEntry[] PendingLoot;
        public CharacterEquipmentSaveData[] Equipment;
        public SharedBankSaveData SharedBank;
        // Version 1의 기존 저장에는 이 필드가 없으며, null은 아직 퀘스트를 시작하지 않은 상태로 복원합니다.
        public QuestProgressSaveData QuestProgress;
        // 기존 Version 1 Save에서 null이면 Main 05 이전의 미해금 상태로 안전하게 복원합니다.
        public CompanionRosterSaveData CompanionRoster;
        // Version 1의 옛 JSON에는 없으며 null이면 승리/해금 기록 없이 Wolf를 장착합니다.
        public BeastCompanionSaveData BeastCompanions;
        // 기존 Version1 JSON에 이 정보가 없으면 무료 기본 3스킬입니다. 빈 6칸은 명시적 해제입니다.
        public ProjectLimitless.Battle.SkillLoadoutSaveData SkillState;
    }

    public enum SaveSlotState { Empty, Valid, Invalid }

    public sealed class SaveSlotInfo
    {
        public int SlotIndex { get; }
        public SaveSlotState State { get; }
        public GameSaveData Data { get; }
        public string Error { get; }
        public SaveSlotInfo(int slotIndex, SaveSlotState state, GameSaveData data = null, string error = "")
        { SlotIndex = slotIndex; State = state; Data = data; Error = error; }
    }

    /// <summary>
    /// GameSessionData는 지금 실행 중인 메모리이고 GameSaveData는 게임을 꺼도 남는 디스크 기록입니다.
    /// 둘을 분리하면 기존 Scene은 Session을 그대로 쓰면서 저장 형식만 안전하게 버전 관리할 수 있습니다.
    /// </summary>
    public static class GameSaveService
    {
        public const int CurrentVersion = 1;
        public const int DefaultSaveSlotCount = 5;
        public const string LegacySaveFileName = "project_limitless_save.json";
        private const string SlotFilePattern = "save_slot_{0:D2}.json";
        private const string PaidSlotFilePattern = "save_slot_{0:D2}.writer2.json";
        private const int PaidVersion = 2;
        private static string selectedDiskRecord;

        /// <summary>0은 아직 Bootstrap에서 슬롯을 고르지 않았다는 뜻입니다.</summary>
        public static int CurrentSlotIndex { get; private set; }
#if UNITY_EDITOR
        // Play Mode 감사는 사용자 슬롯과 분리된 폴더에서 실제 Save/Continue 경로를 실행합니다.
        public static string AuditSaveDirectory { get; set; }

        /// <summary>Editor 감사 뒤 선택 슬롯과 격리 폴더를 함께 해제해 실제 게임 세션으로 새지 않게 합니다.</summary>
        public static void FinishAudit()
        {
            CurrentSlotIndex = 0;
            AuditSaveDirectory = null;
        }
#endif

        public static string SaveDirectoryPath
        {
            get
            {
#if UNITY_EDITOR
                if (!string.IsNullOrEmpty(AuditSaveDirectory)) return AuditSaveDirectory;
                // dataPath는 .../Unity/Client/Assets입니다. 부모에서 계산하므로 PC의 드라이브 경로를 하드코딩하지 않습니다.
                string clientRoot = Directory.GetParent(Application.dataPath)?.FullName ?? Application.dataPath;
                return Path.Combine(clientRoot, "UserData", "Saves");
#else
                // Standalone 최종 정책은 미확정이며, 현재 빌드는 OS가 보장하는 사용자 저장 위치를 사용합니다.
                return Path.Combine(Application.persistentDataPath, "Saves");
#endif
            }
        }

        public static string LegacySaveFilePath => Path.Combine(Application.persistentDataPath, LegacySaveFileName);

        public static bool SelectSlot(int slotIndex)
        {
            if (!IsValidSlotIndex(slotIndex)) { Debug.LogWarning($"존재하지 않는 저장 슬롯입니다: {slotIndex}"); return false; }
            try
            {
                selectedDiskRecord = ReadDiskRecord(GetSaveFilePath(slotIndex));
                CurrentSlotIndex = slotIndex;
                return true;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        public static string GetSaveFilePath(int slotIndex)
        {
            if (!IsValidSlotIndex(slotIndex)) throw new ArgumentOutOfRangeException(nameof(slotIndex));
            var paid = SlotPath(slotIndex, PaidSlotFilePattern);
            return File.Exists(paid) ? paid : SlotPath(slotIndex, SlotFilePattern);
        }

        private static string SlotPath(int slot, string pattern) => Path.Combine(SaveDirectoryPath, string.Format(pattern, slot));
        private static string ReadDiskRecord(string path) => File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : null;

        public static SaveSlotInfo InspectSlot(int slotIndex)
        {
            string path = GetSaveFilePath(slotIndex);
            if (!File.Exists(path)) return new SaveSlotInfo(slotIndex, SaveSlotState.Empty);
            return TryRead(path, out GameSaveData data, out string error)
                ? new SaveSlotInfo(slotIndex, SaveSlotState.Valid, data)
                : new SaveSlotInfo(slotIndex, SaveSlotState.Invalid, null, error);
        }

        /// <summary>
        /// 현재 실행 중인 Session과 각 시스템의 진행값을 안정적인 ID 중심 JSON으로 모읍니다.
        /// 임시 파일 쓰기를 마친 뒤 선택 슬롯 전체를 원자 교체합니다. 교체 전 실패하면 기존 슬롯을 보존합니다.
        /// 슬롯을 선택하지 않은 Editor 직접 진입에서는 사용자 슬롯을 임의로 만들지 않고 저장을 건너뜁니다.
        /// </summary>
        public static bool SaveCurrentSession(string sceneId = null, string spawnPointId = null) =>
            SaveSession(sceneId, spawnPointId, null, null);

        internal static bool CommitSkillPurchase(ProjectLimitless.Battle.SkillLoadoutSaveData skills, int balance) =>
            SaveSession(null, null, skills, balance);

        private static bool SaveSession(string sceneId, string spawnPointId,
            ProjectLimitless.Battle.SkillLoadoutSaveData skills, int? balance)
        {
            if (!IsValidSlotIndex(CurrentSlotIndex))
            {
                Debug.LogWarning("선택된 저장 슬롯이 없어 자동 저장을 건너뜁니다. Bootstrap 슬롯에서 게임을 시작해주세요.");
                return false;
            }
            string resolvedScene = sceneId ?? GameSessionData.CurrentSceneId;
            string resolvedSpawn = spawnPointId ?? GameSessionData.LastSpawnPointId;
            if (skills == null) GameSessionData.RecordLocation(resolvedScene, resolvedSpawn);
            GameSaveData data = new GameSaveData
            {
                PlayerName = GameSessionData.PlayerName,
                PlayerVisualId = GameSessionData.SelectedPlayerVisual.ToString(),
                AppearanceId = GameSessionData.SelectedAppearanceId,
                PathId = GameSessionData.SelectedPlayerPathId,
                JobId = GameSessionData.SelectedJobId,
                Level = GameSessionData.Level,
                CurrentExperience = GameSessionData.CurrentExperience,
                CurrentSceneId = resolvedScene,
                SpawnPointId = resolvedSpawn,
                LastSafeZoneId = GameSessionData.LastSafeZoneId,
                LastSafeZoneSceneId = GameSessionData.LastSafeZoneSceneId,
                LastSafeZoneSpawnPointId = GameSessionData.LastSafeZoneSpawnPointId,
                HasSavedWorldPosition = GameSessionData.HasSavedWorldPosition,
                SavedPositionX = GameSessionData.SavedPositionX,
                SavedPositionY = GameSessionData.SavedPositionY,
                PartyResources = PartyResourceService.ExportSaveData()
                ,Currency = balance ?? EconomyService.GetCurrency()
                ,Inventory = InventoryService.ExportSaveData()
                ,BagExpansionLevel = InventoryService.ExportExpansionLevel()
                ,BagExpansionTicket = InventoryService.HasExpansionTicket
                ,PendingLoot = InventoryService.ExportPendingLoot()
                ,Equipment = EquipmentService.Export()
                ,SharedBank = SharedBankService.ExportSaveData()
                ,QuestProgress = QuestService.ExportSaveData()
                ,CompanionRoster = CompanionRosterService.ExportSaveData()
                ,BeastCompanions = BeastCompanionService.ExportSaveData()
                ,SkillState = skills ?? ProjectLimitless.Battle.SkillLoadoutService.ExportSaveData()
            };
            string path = GetSaveFilePath(CurrentSlotIndex);
            if (skills != null || path.EndsWith(".writer2.json", StringComparison.Ordinal))
            {
                // 이전 빌드는 원래 v1 파일만 기록하므로 유료 소유권이 있는 새 파일에는 덮어쓸 수 없습니다.
                path = SlotPath(CurrentSlotIndex, PaidSlotFilePattern);
                data.Version = PaidVersion;
            }
            if (!Validate(data, out string validationError)) { Debug.LogError($"슬롯 {CurrentSlotIndex}을 저장하지 못했습니다: {validationError}"); return false; }

            try
            {
                Directory.CreateDirectory(SaveDirectoryPath);
                if (!AtomicReplaceSlot(CurrentSlotIndex, path, JsonUtility.ToJson(data, true)))
                    return false;
                Debug.Log($"슬롯 {CurrentSlotIndex} 자동 저장 완료: {path}");
                return true;
            }
            catch (Exception exception)
            { Debug.LogError($"슬롯 {CurrentSlotIndex}을 쓰지 못했습니다. 기존 파일은 삭제하지 않습니다: {exception.Message}"); return false; }
        }

#if UNITY_EDITOR
        public static Action BeforeSlotReplaceForAudit;
#endif
        // 같은 슬롯을 쓰는 동안 파일 잠금을 유지합니다. 한 파일에 보유권·장착·잔액을 함께 교체합니다.
        private static bool AtomicReplaceSlot(int slot, string path, string json)
        {
            using var writer = new FileStream(SlotPath(slot, SlotFilePattern) + ".writer.lock",
                FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
            if (!string.Equals(ReadDiskRecord(GetSaveFilePath(slot)), selectedDiskRecord, StringComparison.Ordinal))
            {
                Debug.LogWarning("외부에서 저장 파일이 변경되었습니다. 이어하기 후 다시 시도하세요.");
                return false;
            }
            string candidate = path + ".pending-" + Guid.NewGuid().ToString("N");
            try
            {
                using (var stream = new FileStream(candidate, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(json);
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(true);
                }
#if UNITY_EDITOR
                if (!string.IsNullOrEmpty(AuditSaveDirectory)) BeforeSlotReplaceForAudit?.Invoke();
#endif
                if (File.Exists(path)) File.Replace(candidate, path, null);
                else File.Move(candidate, path);
                selectedDiskRecord = json;
                return true;
            }
            finally
            {
                if (File.Exists(candidate))
                {
                    try { File.Delete(candidate); }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
            }
        }

        public static bool TryLoadSlot(int slotIndex, out GameSaveData data)
        {
            SaveSlotInfo info = InspectSlot(slotIndex);
            data = info.Data;
            if (info.State == SaveSlotState.Invalid) Debug.LogWarning($"슬롯 {slotIndex}은 불러올 수 없습니다. 다른 슬롯은 계속 사용할 수 있습니다: {info.Error}");
            return info.State == SaveSlotState.Valid;
        }

        public static void RestoreSession(int slotIndex, GameSaveData data)
        {
            // 기본 캐릭터와 성장값을 먼저 복원한 뒤, 각 서비스가 자기 저장 부분을 해석합니다.
            // 마지막의 Quest 완료 확인은 예전 Save에 동료 명단 필드가 없어도 Main05/09 해금 결과를
            // 재구성하기 위한 호환 경로이며, 수동 편성은 CompanionRosterService가 보존합니다.
            if (!Validate(data, out string error)) throw new InvalidOperationException(error);
            if (!SelectSlot(slotIndex)) throw new InvalidOperationException($"존재하지 않는 저장 슬롯입니다: {slotIndex}");
            Enum.TryParse(data.PlayerVisualId, true, out PlayerVisualType visual);
            GameSessionData.Reset();
            GameSessionData.ConfigurePlayer(visual, data.PlayerName);
            // 이전 수동 ID는 호환 데이터입니다. 아래 정본 길·직업으로 올바른 ID를 다시 계산합니다.
            GameSessionData.SelectPlayerPath(data.PathId);
            GameSessionData.SelectJob(data.JobId);
            GameSessionData.ConfigureProgress(data.Level, data.CurrentExperience);
            PartyResourceService.ImportSaveData(data.PartyResources);
            EconomyService.Import(data.Currency);
            InventoryService.ImportExpansion(data.BagExpansionLevel, data.BagExpansionTicket);
            InventoryService.ImportPendingLoot(data.PendingLoot);
            InventoryService.ImportSaveData(data.Inventory);
            SharedBankService.ImportSaveData(data.SharedBank);
            QuestService.ImportSaveData(data.QuestProgress);
            CompanionRosterService.ImportSaveData(data.CompanionRoster);
            EquipmentService.Import(data.Equipment);
            BeastCompanionService.ImportSaveData(data.BeastCompanions);
            if (QuestService.GetState("main_05_return_of_three") == QuestState.Completed)
                CompanionRosterService.UnlockIntroCompanions();
            if (QuestService.GetState("main_09_reunion_in_silence") == QuestState.Completed)
                CompanionRosterService.UnlockPaul(GameSessionData.SelectedJobId);
            if (QuestService.GetState("main_15_burning_traces") == QuestState.Completed)
                CompanionRosterService.UnlockSerin();
            GameSessionData.RecordLocation(data.CurrentSceneId, data.SpawnPointId);
            // Version 1의 이전 JSON에는 세 필드가 없습니다. 그 경우 Reset의 시작 마을 fallback을 유지합니다.
            GameSessionData.ActivateSafeZone(data.LastSafeZoneId, data.LastSafeZoneSceneId, data.LastSafeZoneSpawnPointId);
            // 캐릭터 본체가 유효하면 좌표 하나가 손상됐다는 이유로 슬롯 전체를 막지 않습니다.
            // 좌표만 무효화하면 다음 Scene에서 기존 SpawnPoint가 안전 fallback으로 동작합니다.
            if (data.HasSavedWorldPosition && IsFinite(data.SavedPositionX) && IsFinite(data.SavedPositionY))
                GameSessionData.RecordWorldPosition(data.SavedPositionX, data.SavedPositionY);
            else GameSessionData.ClearWorldPosition();
            GameSessionData.SetPendingSpawnPoint(data.SpawnPointId);
            // 캐릭터/직업/동료와 구버전 해금을 복원한 뒤 UI·첫 전투가 읽기 전에 장착을 복원합니다.
            ProjectLimitless.Battle.SkillLoadoutService.ImportSaveData(data.SkillState);
        }

        /// <summary>현재 월드 좌표를 Session에 기록한 뒤 현재 슬롯에 저장합니다.</summary>
        public static bool SaveCurrentWorldPosition(Vector2 position, string sceneId, string spawnPointId = null)
        {
            if (!IsFinite(position.x) || !IsFinite(position.y)) { Debug.LogWarning("NaN 또는 Infinity 월드 좌표는 저장하지 않습니다."); return false; }
            GameSessionData.RecordWorldPosition(position.x, position.y);
            return SaveCurrentSession(sceneId, spawnPointId);
        }

        /// <summary>
        /// 캐릭터 삭제는 선택한 JSON 하나만 지웁니다. 다른 슬롯까지 함께 지우면 서로 독립적인 캐릭터 진행이 훼손됩니다.
        /// </summary>
        public static bool DeleteSlot(int slotIndex, out string error)
        {
            error = string.Empty;
            try
            {
                if (!IsValidSlotIndex(slotIndex)) throw new ArgumentOutOfRangeException(nameof(slotIndex));
                string legacy = SlotPath(slotIndex, SlotFilePattern);
                string paid = SlotPath(slotIndex, PaidSlotFilePattern);
                // 두 파일이 있으면 v1부터 지워야 실패 후 이미 삭제한 캐릭터가 옛 기록으로 되살아나지 않습니다.
                if (File.Exists(legacy)) File.Delete(legacy);
                if (File.Exists(paid)) File.Delete(paid);
                if (CurrentSlotIndex == slotIndex) CurrentSlotIndex = 0;
                return true;
            }
            catch (Exception exception)
            {
                error = exception.Message;
                Debug.LogError($"슬롯 {slotIndex} 저장을 삭제하지 못했습니다: {exception.Message}");
                return false;
            }
        }

        /// <summary>
        /// 옛 단일 저장이 유효하고 슬롯 1이 비어 있을 때만 복사합니다. 원본을 삭제하지 않고 기존 슬롯도
        /// 덮어쓰지 않아 마이그레이션 실패가 사용자 진행을 훼손하지 않게 합니다.
        /// </summary>
        public static void TryMigrateLegacySaveToSlotOne()
        {
#if UNITY_EDITOR
            if (!string.IsNullOrEmpty(AuditSaveDirectory)) return;
#endif
            string slotOnePath = GetSaveFilePath(1);
            if (File.Exists(slotOnePath) || !File.Exists(LegacySaveFilePath)) return;
            if (!TryRead(LegacySaveFilePath, out _, out string error)) { Debug.LogWarning($"기존 단일 저장을 슬롯 1로 옮기지 않았습니다: {error}"); return; }
            try
            {
                Directory.CreateDirectory(SaveDirectoryPath);
                File.Copy(LegacySaveFilePath, slotOnePath, false);
                Debug.Log($"기존 단일 저장을 슬롯 1로 복사했습니다. 원본은 유지합니다: {slotOnePath}");
            }
            catch (Exception exception) { Debug.LogWarning($"기존 단일 저장 마이그레이션에 실패했습니다. 원본은 유지합니다: {exception.Message}"); }
        }

        private static bool TryRead(string path, out GameSaveData data, out string error)
        {
            data = null; error = string.Empty;
            try
            {
                data = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(path, Encoding.UTF8));
                if (path.EndsWith(".writer2.json", StringComparison.Ordinal) && data?.Version != PaidVersion)
                    error = "유료 스킬 저장 형식이 손상되었습니다.";
                else if (Validate(data, out error)) return true;
            }
            catch (Exception exception) { error = $"JSON이 손상되었거나 읽을 수 없습니다: {exception.Message}"; }
            data = null; return false;
        }

        private static bool IsValidSlotIndex(int slotIndex) => slotIndex >= 1 && slotIndex <= DefaultSaveSlotCount;

        private static bool Validate(GameSaveData data, out string error)
        {
            if (data == null) { error = "저장 내용이 비어 있습니다."; return false; }
            // Version은 옛 JSON을 잘못 해석하지 않고 향후 명시적인 형식 변환을 할 기준입니다.
            if (data.Version != CurrentVersion && data.Version != PaidVersion) { error = $"지원하지 않는 저장 버전입니다. 파일 {data.Version}, 현재 {CurrentVersion}"; return false; }
            // Before restoring session state, use the quest history carried by this slot.
            bool chapter4SkillsUnlocked = data.QuestProgress?.CompletedQuestIds?.Contains("main_33_chapter4") == true;
            if (data.Version == PaidVersion && !ProjectLimitless.Battle.SkillLoadoutService.ValidatePaidState(data.SkillState, chapter4SkillsUnlocked))
            { error = "유료 스킬 저장의 보유권 또는 장착 상태가 올바르지 않습니다."; return false; }
            if (string.IsNullOrWhiteSpace(data.PlayerName)) { error = "캐릭터 이름이 없습니다."; return false; }
            if (!Enum.TryParse(data.PlayerVisualId, true, out PlayerVisualType visual) || !Enum.IsDefined(typeof(PlayerVisualType), visual)) { error = $"알 수 없는 Player Visual ID입니다: {data.PlayerVisualId}"; return false; }
            // 매우 오래된 Save의 미선택 값은 성별 기본 Sprite로 복원하되, 잘못된 비어 있지 않은 ID는 거부합니다.
            if (!string.IsNullOrEmpty(data.PathId) && !Resources.LoadAll<PlayerPathDefinition>("PathDefinitions").Any(item => item.Id == data.PathId)) { error = $"알 수 없는 Path ID입니다: {data.PathId}"; return false; }
            if (!string.IsNullOrEmpty(data.JobId) && !Resources.LoadAll<JobDefinition>("JobDefinitions").Any(item => item.JobId == data.JobId)) { error = $"알 수 없는 Job ID입니다: {data.JobId}"; return false; }
            if (string.IsNullOrWhiteSpace(data.CurrentSceneId) || IsNonWorldSaveScene(data.CurrentSceneId) || !Application.CanStreamedLevelBeLoaded(data.CurrentSceneId)) { error = $"이어갈 수 없는 Scene ID입니다: {data.CurrentSceneId}"; return false; }
            if (data.Level < 1 || data.Level > CharacterGrowthCalculator.MaxLevel || data.CurrentExperience < 0)
            { error = $"레벨은 1~{CharacterGrowthCalculator.MaxLevel} 범위이고 경험치는 0 이상이어야 합니다."; return false; }
            if (data.PartyResources != null)
            {
                var ids = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
                foreach (PartyMemberResourceSaveData resource in data.PartyResources)
                {
                    if (resource == null || string.IsNullOrWhiteSpace(resource.CharacterId) || !ids.Add(resource.CharacterId)
                        || resource.CurrentHp < 1 || resource.CurrentMp < 0)
                    { error = "파티 HP/MP 저장값이 올바르지 않습니다."; return false; }
                }
            }
            if (data.Currency < 0) { error = "화폐는 음수일 수 없습니다."; return false; }
            if (!SharedBankService.IsValid(data.SharedBank)) { error = "은행 저장값이 올바르지 않습니다."; return false; }
            if (!EquipmentService.IsValidSave(data.Equipment))
            { error = "장착 저장값이 올바르지 않습니다."; return false; }
            if (data.PendingLoot != null)
                foreach (var item in data.PendingLoot)
                    if (item == null || item.Count <= 0 || !ItemCatalog.TryGet(item.ItemId, out _))
                    { error = "미수령 전리품 저장값이 올바르지 않습니다."; return false; }
            if (!InventoryService.IsValidExpansion(data.BagExpansionLevel, data.BagExpansionTicket))
            { error = "가방 확장 저장값이 올바르지 않습니다."; return false; }
            if (data.Inventory != null)
            {
                var itemIds = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
                foreach (InventoryEntry entry in data.Inventory)
                    if (entry == null || string.IsNullOrWhiteSpace(entry.ItemId) || entry.Count <= 0
                        || !itemIds.Add(entry.ItemId) || !ItemCatalog.TryGet(entry.ItemId, out _))
                    { error = "인벤토리 저장값이 올바르지 않습니다."; return false; }
            }
            if (data.CompanionRoster != null)
            {
                var unlockedIds = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
                foreach (string id in data.CompanionRoster.UnlockedCharacterIds ?? Array.Empty<string>())
                    if (string.IsNullOrWhiteSpace(id) || !unlockedIds.Add(id))
                    { error = "동료 해금 저장값이 올바르지 않습니다."; return false; }
                var partyIds = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
                foreach (string id in data.CompanionRoster.ActivePartyCharacterIds ?? Array.Empty<string>())
                    if (string.IsNullOrWhiteSpace(id) || !unlockedIds.Contains(id) || !partyIds.Add(id) || partyIds.Count > 2)
                    { error = "기본 파티 저장값이 올바르지 않습니다."; return false; }
            }
            if (data.SpawnPointId != null && (data.SpawnPointId.Length > 128 || data.SpawnPointId.Contains("/") || data.SpawnPointId.Contains("\\"))) { error = "SpawnPoint ID 형식이 올바르지 않습니다."; return false; }
            error = string.Empty; return true;
        }

        private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);

        private static bool IsNonWorldSaveScene(string sceneId)
        {
            // 생성 중간이나 Battle을 저장하면 미완성 선택·전투 상태까지 복원해야 하므로 자동 저장 시점을 제한합니다.
            return sceneId == "Bootstrap" || sceneId == "OpeningIntro" || sceneId == "CharacterCreation" || sceneId == "PathSelection" || sceneId == "JobSelection" || sceneId == "FinalConfirmation" || sceneId == "Battle" || sceneId == "SampleScene";
        }
    }
}
