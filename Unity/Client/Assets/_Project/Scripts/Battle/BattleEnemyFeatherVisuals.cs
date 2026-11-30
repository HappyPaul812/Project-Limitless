using UnityEngine;

namespace ProjectLimitless.Battle
{
    /// <summary>열풍매와 서리올빼미의 승인 투사체만 선택합니다. 행동마다 기존 타격 콜백을 사용합니다.</summary>
    internal static class BattleEnemyFeatherVisuals
    {
        private static Sprite[] hawk, owl;

        internal static Sprite[] Find(string monsterId) => monsterId switch
        {
            "heatwind_hawk" => hawk ??= Load("HeatwindHawk_FlameFeather"),
            "frost_owl" => owl ??= Load("FrostOwl_FrostFeather"),
            _ => null
        };

        private static Sprite[] Load(string name)
        {
            var sheet = Resources.Load<Texture2D>("BattleProjectiles/EnemyFeathers/" + name);
            return BattleFireballVisuals.SliceGrid(sheet, 8, name, 32, 4);
        }
    }
}
