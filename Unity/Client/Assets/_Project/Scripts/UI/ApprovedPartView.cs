using ProjectLimitless.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectLimitless.UI
{
    /// <summary>승인 독립 부품을 기존 UI에 비입력 장식으로 연결합니다.</summary>
    internal static class ApprovedPartView
    {
        internal static void Apply(Image image, string part) =>
            BootstrapLoader.ApplySprite(image, ListButtonArt.Get("ApprovedParts/" + part));

        internal static Image Add(Transform parent, string name, Vector2 anchor, Vector2 size, Vector2 position, bool behind = false)
        {
            var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(parent, false);
            var rect = image.rectTransform;
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            image.raycastTarget = false;
            image.color = Color.clear;
            Apply(image, name);
            if (behind) rect.SetAsFirstSibling();
            return image;
        }

        internal static void ApplyDialoguePanel(Image image) =>
            BootstrapLoader.ApplySprite(image, ListButtonArt.Get("CommonDialogueV2/Panel_Plain"));

        internal static void ApplyChoice(Button button, bool secondary = false) =>
            BootstrapLoader.ApplyButtonArt(button, "CommonDialogueV2/Choice_" + (secondary ? "Secondary" : "Primary"));
    }
}
