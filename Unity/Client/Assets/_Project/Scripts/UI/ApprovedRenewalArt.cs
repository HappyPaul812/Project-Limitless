using UnityEngine;

namespace ProjectLimitless.UI
{
    /// <summary>승인 원본 경로와 GUID를 보존하면서 런타임에서 필요한 스프라이트를 참조합니다.</summary>
    internal sealed class ApprovedRenewalArt : ScriptableObject
    {
        public Sprite HelpHeaderDivider;
        public Sprite HelpBodyFocus;
        public Sprite HelpWorldIllustration;
        public Sprite BattleResourceTrack;
        public Sprite BattleHpNormal;
        public Sprite BattleHpLow;
        public Sprite BattleTargetGround;
        public Sprite BattleTargetArrow;
        public Sprite BattleTurnArrow;
        public Sprite BattleExperienceFill;
        public Sprite BattleFrame;
        public Sprite BattleNameTag;
        public Sprite BattleSlotFocus;
        public Sprite BattleSlotSelectedFocus;
        public Sprite BattleFocusCorners;
        public Sprite BattleActorGround;
        public Sprite BattleFormationTag;
        public Sprite BattleMpFill;
        public Sprite BattlePetOwnerTag;
        public Sprite TitleRatingReservation;
        public Sprite HelpRatingAgeSlot;
        public Sprite HelpRatingContentSlot;

        private static ApprovedRenewalArt instance;
        internal static ApprovedRenewalArt Instance =>
            instance != null ? instance : instance = Resources.Load<ApprovedRenewalArt>(nameof(ApprovedRenewalArt));
    }
}
