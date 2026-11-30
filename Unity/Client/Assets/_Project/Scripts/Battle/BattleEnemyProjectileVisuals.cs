using UnityEngine;

namespace ProjectLimitless.Battle
{
    /// <summary>불씨망령의 승인 원화만 읽습니다. 다른 적과 기존 Fireball은 원래 참조를 유지합니다.</summary>
    internal static class BattleEnemyProjectileVisuals
    {
        private static Sprite[] emberWraithFireball;

        internal static Sprite[] LoadEmberWraithFireball() => emberWraithFireball ??= BattleFireballVisuals.SliceGrid(
            Resources.Load<Texture2D>("BattleProjectiles/EnemyFeathers/EmberWraith_Fireball"),
            7, "EmberWraith_Fireball", 32, 4);
    }
}
