using UnityEngine;

namespace ProjectLimitless.Battle
{
    /// <summary>전투와 파티 미리보기가 같은 열 기준과 고정 슬롯 간격을 사용합니다.</summary>
    internal static class BattleFormationLayout
    {
        internal const float FieldWidth = 1228f;

        internal static Vector2 Anchor(BattleSide side, FormationRow row)
        {
            float x;
            if (side == BattleSide.Enemies) x = row == FormationRow.Rear ? .12f : .33f;
            else x = row == FormationRow.Front ? .67f : .88f;
            return new Vector2(x, 0f);
        }

        internal static Vector2 Offset(BattleSide side, FormationSlot slot)
        {
            float stagger = slot.Column == 1 ? 73f : -73f;
            return new Vector2(side == BattleSide.Enemies ? stagger : -stagger, 260f - slot.Column * 82f);
        }
    }
}
