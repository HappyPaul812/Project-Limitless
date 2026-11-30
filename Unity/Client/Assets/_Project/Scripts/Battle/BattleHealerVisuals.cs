using System;
using UnityEngine;

namespace ProjectLimitless.Battle
{
    /// <summary>승인 치유사 원화의 프레임만 제공합니다. 기술별 판정과 가이아 웰 공유 시트는 기존 경로에 둡니다.</summary>
    internal static class BattleHealerVisuals
    {
        private static Sprite[] healingLight;
        private static Sprite[] healingWave;
        private static Sprite[] cleanse;

        public static Sprite[] LoadHealingLight() => healingLight ??= Load("HealingLight", 14);
        public static Sprite[] LoadHealingWave() => healingWave ??= Load("HealingWave", 16);
        public static Sprite[] LoadCleanse() => cleanse ??= Load("Cleanse", 16);

        private static Sprite[] Load(string name, int count)
        {
            const int cell = 96;
            const int columns = 5;
            var sheet = Resources.Load<Texture2D>($"BattleSkillEffects/HealerApproved/{name}");
            if (sheet == null || sheet.width != columns * cell || sheet.height != (count + columns - 1) / columns * cell)
            {
                Debug.LogError($"승인 치유사 VFX 시트 크기 또는 참조를 확인하세요: {name}");
                return Array.Empty<Sprite>();
            }

            // 납품 순서는 왼쪽 위부터입니다. Unity의 텍스처 좌표에서는 행 방향만 뒤집습니다.
            var frames = new Sprite[count];
            for (int index = 0; index < count; index++)
            {
                int x = index % columns * cell;
                int y = sheet.height - (index / columns + 1) * cell;
                frames[index] = Sprite.Create(sheet, new Rect(x, y, cell, cell), Vector2.one * .5f,
                    cell, 0, SpriteMeshType.FullRect);
                frames[index].name = $"{name}_{index:00}";
            }
            return frames;
        }
    }
}
