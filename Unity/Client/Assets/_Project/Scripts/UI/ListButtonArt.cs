using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectLimitless.UI
{
    /// <summary>두 목록의 장식은 기존 버튼과 스크롤 영역의 입력 경계를 바꾸지 않습니다.</summary>
    internal sealed class ListButtonArt : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
    {
        private static readonly Dictionary<string, Sprite> sprites = new();
        private Button button;
        private string prefix;
        private bool active, hover, pressed;
        private string renderedState;
        public Action Focused;

        internal static Sprite Get(string path)
        {
            if (!sprites.TryGetValue(path, out Sprite sprite))
                sprites[path] = sprite = Resources.Load<Sprite>(path);
            return sprite;
        }

        internal static Image Decorate(Transform parent, string path)
        {
            var art = new GameObject("Art", typeof(Image)).GetComponent<Image>();
            art.transform.SetParent(parent, false);
            art.sprite = Get(path);
            art.raycastTarget = false;
            return art;
        }

        internal static void Surface(Image image, string path)
        {
            image.sprite = Get(path);
            image.type = Image.Type.Sliced;
            image.color = Color.white;
        }

        internal static ListButtonArt Bind(Button target, string path)
        {
            var art = target.GetComponent<ListButtonArt>() ?? target.gameObject.AddComponent<ListButtonArt>();
            art.button = target;
            art.prefix = path;
            art.renderedState = null;
            target.transition = Selectable.Transition.None;
            art.Refresh();
            return art;
        }

        internal void Mark(bool selected) { active = selected; Refresh(); }
        private void LateUpdate() => Refresh();
        private void OnDisable() { hover = false; pressed = false; }
        private void Refresh()
        {
            if (button == null) return;
            bool focused = EventSystem.current?.currentSelectedGameObject == gameObject;
            string state = !button.IsInteractable() ? "Disabled" : pressed ? "Pressed" :
                active && focused ? "SelectedFocus" : focused ? "Focus" : active ? "Selected" : hover ? "Hover" : "Normal";
            if (state == renderedState) return;
            renderedState = state;
            Sprite sprite = Get(prefix + "_" + state) ?? Get(prefix + "_Normal");
            if (button.image.sprite != sprite) button.image.sprite = sprite;
            button.image.type = Image.Type.Sliced;
            button.image.color = Color.white;
        }
        public void OnPointerEnter(PointerEventData e) => hover = true;
        public void OnPointerExit(PointerEventData e) { hover = false; pressed = false; }
        public void OnPointerDown(PointerEventData e) { if (e.button == PointerEventData.InputButton.Left) pressed = true; }
        public void OnPointerUp(PointerEventData e) => pressed = false;
        public void OnSelect(BaseEventData e) => Focused?.Invoke();
        public void OnDeselect(BaseEventData e) => pressed = false;

        internal static ScrollRect WrapText(Text text, string prefix)
        {
            var rect = text.rectTransform;
            var holder = new GameObject("DetailScroll", typeof(RectTransform), typeof(ScrollRect));
            holder.transform.SetParent(rect.parent, false);
            var bounds = (RectTransform)holder.transform;
            bounds.anchorMin = rect.anchorMin; bounds.anchorMax = rect.anchorMax;
            bounds.pivot = rect.pivot; bounds.sizeDelta = rect.sizeDelta; bounds.anchoredPosition = rect.anchoredPosition;
            var viewport = new GameObject("Viewport", typeof(Image), typeof(RectMask2D)).GetComponent<Image>();
            viewport.transform.SetParent(bounds, false);
            viewport.color = Color.clear;
            var view = viewport.rectTransform;
            view.anchorMin = Vector2.zero; view.anchorMax = Vector2.one; view.offsetMin = Vector2.zero; view.offsetMax = new Vector2(-11, 0);
            rect.SetParent(view, false);
            rect.anchorMin = new Vector2(0, 1); rect.anchorMax = Vector2.one; rect.pivot = new Vector2(0.5f, 1);
            rect.sizeDelta = Vector2.zero; rect.anchoredPosition = Vector2.zero;
            text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Overflow;
            text.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = holder.GetComponent<ScrollRect>();
            scroll.viewport = view; scroll.content = rect; scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped; scroll.scrollSensitivity = 34;
            AddScrollbar(scroll, prefix, -7);
            return scroll;
        }

        internal static void AddScrollbar(ScrollRect scroll, string prefix, float offset)
        {
            var rail = Decorate(scroll.transform, prefix + "Scroll_Track");
            var rect = rail.rectTransform;
            rect.anchorMin = new Vector2(1, 0); rect.anchorMax = Vector2.one;
            rect.pivot = Vector2.one; rect.sizeDelta = new Vector2(7, 0);
            rect.anchoredPosition = new Vector2(offset + 7, 0);
            rail.raycastTarget = true;
            rail.type = Image.Type.Sliced;
            var slide = new GameObject("SlidingArea", typeof(RectTransform)).GetComponent<RectTransform>();
            slide.SetParent(rect, false);
            slide.anchorMax = Vector2.one; slide.offsetMin = Vector2.zero; slide.offsetMax = Vector2.zero;
            var thumb = Decorate(slide, prefix + "Scroll_Thumb");
            thumb.type = Image.Type.Sliced;
            thumb.rectTransform.anchorMax = Vector2.one; thumb.rectTransform.offsetMin = Vector2.zero;
            thumb.rectTransform.offsetMax = Vector2.zero;
            var bar = rail.gameObject.AddComponent<Scrollbar>();
            bar.direction = Scrollbar.Direction.BottomToTop;
            bar.handleRect = thumb.rectTransform;
            bar.targetGraphic = thumb;
            bar.navigation = new Navigation { mode = Navigation.Mode.None };
            scroll.verticalScrollbar = bar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        }

        internal static void Reveal(ScrollRect scroll, RectTransform row)
        {
            Canvas.ForceUpdateCanvases();
            var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(scroll.viewport, row);
            Rect view = scroll.viewport.rect;
            float delta = Mathf.Max(0, view.yMin - bounds.min.y) + Mathf.Min(0, view.yMax - bounds.max.y);
            if (scroll.content.rect.height <= view.height || Mathf.Abs(delta) < 0.01f) return;
            scroll.StopMovement();
            scroll.content.anchoredPosition += new Vector2(0, delta);
        }
    }
}
