using UnityEngine;

namespace ProjectLimitless.Battle
{
    /// <summary>마도사 발동 전용 시트입니다. 기존 아이콘과 적·치유사 공용 연출은 각 기존 로더를 사용합니다.</summary>
    internal static class BattleMageApprovedVisuals
    {
        private const string Root = "BattleSkillEffects/MageApproved/";
        private static Sprite[] charge, projectile, explosion, thunderbolt, gaia;

        internal static Sprite[] Charge => charge ??= Load("FireballCharge", 2);
        internal static Sprite[] Projectile => projectile ??= Load("FireballProjectile", 7, 32, 4);
        internal static Sprite[] Explosion => explosion ??= Load("FireballExplosion", 15);
        internal static Sprite[] Thunderbolt => thunderbolt ??= Load("Thunderbolt", 14);
        internal static Sprite[] Gaia => gaia ??= Load("GaiaWell", 16);

        private static Sprite[] Load(string name, int count, int cellSize = 96, int columns = 5) =>
            BattleFireballVisuals.SliceGrid(Resources.Load<Texture2D>(Root + name), count, name, cellSize, columns);
    }
}
