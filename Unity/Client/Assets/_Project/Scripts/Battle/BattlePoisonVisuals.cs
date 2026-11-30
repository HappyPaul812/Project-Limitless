using System;
using System.Linq;
using UnityEngine;

namespace ProjectLimitless.Battle
{
    /// <summary>
    /// 기존 Venom Ward 보관 경로와 현행 승인 독 피해 틱의 Sprite를 관리합니다.
    /// 원본 시트는 유지하고 표시할 셀만 Sprite로 나눕니다.
    /// </summary>
    public static class BattlePoisonVisuals
    {
        public const int VenomWardIconFrame = 6;
        public const float TickFrameDuration = .05f;
        public static readonly Vector2 TickEffectSize = new Vector2(52f, 52f);

        private const int CellSize = 96;
        private const int Columns = 5;
        private const string VenomWardPath = "BattleStatusEffects/Poison/venom_ward_sheet";
        private const string PoisonTickPath = "BattleStatusEffects/Poison/PoisonTick_Original";
        private static Sprite[] venomWardFrames;
        private static Sprite[] poisonTickFrames;

        public static Sprite LoadStatusIcon()
        {
            venomWardFrames ??= SliceGrid(Resources.Load<Texture2D>(VenomWardPath), 16, "VenomWard");
            return venomWardFrames.Length > VenomWardIconFrame ? venomWardFrames[VenomWardIconFrame] : null;
        }

        public static Sprite[] LoadTickFrames()
        {
            if (poisonTickFrames != null) return poisonTickFrames;
            Sprite[] allFrames = SliceGrid(Resources.Load<Texture2D>(PoisonTickPath), 9, "PoisonTick");
            // 승인 시트의 슬롯 3~8을 순서대로 사용합니다. 피해 위치는 Presenter의 재생 index 3입니다.
            poisonTickFrames = allFrames.Skip(3).Take(6).ToArray();
            return poisonTickFrames;
        }

        private static Sprite[] SliceGrid(Texture2D sheet, int frameCount, string prefix)
        {
            if (sheet == null || frameCount <= 0) return Array.Empty<Sprite>();
            Sprite[] frames = new Sprite[frameCount];
            for (int index = 0; index < frameCount; index++)
            {
                int column = index % Columns;
                int rowFromTop = index / Columns;
                float y = sheet.height - ((rowFromTop + 1) * CellSize);
                frames[index] = Sprite.Create(sheet,
                    new Rect(column * CellSize, y, CellSize, CellSize), Vector2.one * .5f,
                    CellSize, 0, SpriteMeshType.FullRect);
                frames[index].name = $"{prefix}_{index:00}";
            }
            return frames;
        }
    }
}
