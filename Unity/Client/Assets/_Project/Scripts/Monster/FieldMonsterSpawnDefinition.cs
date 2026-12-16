using UnityEngine;

namespace ProjectLimitless.Monster
{
    /// <summary>
    /// 특정 World/Field Scene에 몬스터 한 마리를 어디에 배치할지 정의하는 데이터 Asset입니다.
    /// 같은 MonsterDefinition을 여러 배치 데이터에서 재사용하여 몬스터 종류와 Scene 배치를 분리합니다.
    /// </summary>
    [CreateAssetMenu(fileName = "FieldMonsterSpawn", menuName = "Project Limitless/Field Monster Spawn")]
    public sealed class FieldMonsterSpawnDefinition : ScriptableObject
    {
        // 이 배치가 적용될 Scene 이름입니다.
        [SerializeField] private string sceneName;
        // Scene 안에서 배치 한 곳을 구분하는 고유 ID입니다.
        [SerializeField] private string spawnId;
        // 이 위치에 생성할 몬스터 종류 데이터입니다.
        [SerializeField] private MonsterDefinition monster;
        // 몬스터가 처음 나타나는 위치와 그 위치를 중심으로 허용할 배회 반경입니다.
        [SerializeField] private Vector2 position;
        [SerializeField, Min(.5f)] private float activityRadius = 2.5f;
        // 처치된 뒤 같은 배치 위치에서 다시 나타날 때까지의 시간입니다.
        [SerializeField, Min(0f)] private float respawnSeconds = 30f;
        // 일반 몬스터와 달리 보스는 같은 실행 중 자동 리스폰하지 않습니다.
        [SerializeField] private bool nonRespawningBoss;

        // 배치별 개방과 전투 편성입니다. 기존 에셋은 빈 조건과 기존 편성 경로를 사용합니다.
        [SerializeField] private string requiredCompletedQuestId;
        [SerializeField] private bool useSpawnFormation;
        [SerializeField] private MonsterDefinition formationCompanion;

        public string RequiredCompletedQuestId => requiredCompletedQuestId;
        public bool UseSpawnFormation => useSpawnFormation;
        public MonsterDefinition FormationCompanion => formationCompanion;

        // Quest 전용 배치는 월드 앵커에서 생성하며 자동 리스폰 목록에 들어가지 않습니다.
        internal static FieldMonsterSpawnDefinition CreateStoryReturn(string scene, string encounterId, MonsterDefinition definition, Vector2 position)
        {
            var spawn = CreateInstance<FieldMonsterSpawnDefinition>();
            spawn.sceneName = scene;
            spawn.spawnId = encounterId;
            spawn.monster = definition;
            spawn.position = position;
            return spawn;
        }
        public string SceneName => sceneName;
        public string SpawnId => spawnId;
        public MonsterDefinition Monster => monster;
        public Vector2 Position => position;
        public float ActivityRadius => activityRadius;
        public float RespawnSeconds => respawnSeconds;
        public bool NonRespawningBoss => nonRespawningBoss;
#if UNITY_EDITOR
        public void Configure(string scene, string id, MonsterDefinition definition, Vector2 at, float radius, float respawn)
        { sceneName=scene; spawnId=id; monster=definition; position=at; activityRadius=radius; respawnSeconds=respawn; }
        public void SetNonRespawningBoss(bool value) => nonRespawningBoss = value;
#endif
    }
}
