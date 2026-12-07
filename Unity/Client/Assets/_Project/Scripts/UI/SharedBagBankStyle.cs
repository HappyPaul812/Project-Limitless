using UnityEngine;
using UnityEngine.UI;

namespace ProjectLimitless.UI
{
    /// <summary>가방·파티 등에서 같은 승인 원화를 공유하며 기존 입력 영역과 이벤트를 유지합니다.</summary>
    internal static class SharedBagBankStyle
    {
        internal static void ApplyPanel(Image image)
        {
            Sprite sprite = Load("Panel_Outer");
            if (sprite == null)
                return;

            ApplyImage(image, sprite);
        }

        internal static void ApplyButton(Button button, string family, string normalName = null)
        {
            Sprite normal = Load(normalName ?? family + "_Normal");
            if (normal == null || !button.TryGetComponent(out Image image))
                return;

            ApplyImage(image, normal);
            button.targetGraphic = image;
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState
            {
                highlightedSprite = Load(family + "_Hover"),
                selectedSprite = Load(family + "_Focus"),
                pressedSprite = Load(family + "_Pressed"),
                disabledSprite = Load(family + "_Disabled")
            };
        }

        private static void ApplyImage(Image image, Sprite sprite)
        {
            image.sprite = sprite;
            image.color = Color.white;
            image.type = sprite.border == Vector4.zero ? Image.Type.Simple : Image.Type.Sliced;
        }

        private static Sprite Load(string name) => Resources.Load<Sprite>("SharedBagBankUI/" + name);
    }
}
