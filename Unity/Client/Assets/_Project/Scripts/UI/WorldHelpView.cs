using System;
using System.Collections.Generic;
using ProjectLimitless.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ProjectLimitless.UI
{
    /// <summary>월드 메뉴의 모달을 유지하면서 승인 도움말의 목차와 본문을 표시합니다.</summary>
    internal sealed class WorldHelpView : MonoBehaviour
    {
        private const string Art = "SkillListV2/";
        private static readonly string[] PathIds = { "path.vision", "path.hearing", "path.intellectual", "path.mobility", "path.emotional-scar" };
        private static readonly Color Gold = new Color(.98f, .82f, .48f);

        [Serializable] private sealed class Article { public string heading, body; }
        [Serializable] private sealed class Section { public string id, title; public Article[] articles; }
        [Serializable] private sealed class Content { public Section[] sections; }

        private Section[] sections;
        private Button[] topics;
        private ListButtonArt[] topicArt;
        private Button closeButton, purposeButton, bodyControl;
        private Image bodyFocus;
        private ScrollRect scroll;
        private RectTransform articleBody;
        private Text articleTitle, purposeLabel;
        private Font font;
        private Action onClose;
        private int selection;

        internal bool IsOpen => gameObject.activeSelf;

        internal static WorldHelpView Create(Transform parent, Font font, Action onClose)
        {
            var source = Resources.Load<TextAsset>("ApprovedHelpContent");
            if (source == null) return null;
            var content = JsonUtility.FromJson<Content>(source.text);
            if (content?.sections == null || content.sections.Length < 2) return null;
            var root = new GameObject("WorldHelp", typeof(RectTransform), typeof(WorldHelpView));
            root.transform.SetParent(parent, false);
            var rect = (RectTransform)root.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(1, .5f);
            rect.pivot = new Vector2(1, .5f);
            rect.sizeDelta = new Vector2(1040, 650);
            rect.anchoredPosition = new Vector2(-16, 0);
            var view = root.GetComponent<WorldHelpView>();
            view.font = font;
            view.onClose = onClose;
            view.sections = content.sections;
            view.Build();
            root.SetActive(false);
            return view;
        }

        internal void Open()
        {
            gameObject.SetActive(true);
            Show(0);
            topics[0].Select();
        }

        internal void Back()
        {
            if (selection == sections.Length - 1)
            {
                Show(sections.Length - 2);
                purposeButton.Select();
                return;
            }
            onClose();
        }

        private void Update()
        {
            GameObject focused = EventSystem.current?.currentSelectedGameObject;
            bodyFocus.enabled = focused == bodyControl.gameObject && bodyFocus.sprite != null;
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.tabKey.wasPressedThisFrame)
            {
                var cycle = new List<Selectable>(topics) { bodyControl };
                if (purposeButton.gameObject.activeSelf) cycle.Add(purposeButton);
                cycle.Add(closeButton);
                int index = cycle.FindIndex(control => control.gameObject == focused);
                bool reverse = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
                cycle[(index < 0 ? (reverse ? cycle.Count - 1 : 0) :
                    (index + (reverse ? cycle.Count - 1 : 1)) % cycle.Count)].Select();
            }
            if (focused != bodyControl.gameObject) return;

            // 본문이 포커스를 보유할 때 상하는 스크롤만 움직이고 선택한 목차를 변경하지 않습니다.
            float vertical = Gamepad.current?.leftStick.ReadValue().y ?? 0;
            if (Gamepad.current?.dpad.up.isPressed == true || keyboard?.upArrowKey.isPressed == true) vertical = 1;
            if (Gamepad.current?.dpad.down.isPressed == true || keyboard?.downArrowKey.isPressed == true) vertical = -1;
            if (Mathf.Abs(vertical) > .3f && articleBody.rect.height > scroll.viewport.rect.height)
                scroll.verticalNormalizedPosition = Mathf.Clamp01(scroll.verticalNormalizedPosition + vertical * Time.unscaledDeltaTime);
        }

        private void Build()
        {
            var plate = gameObject.AddComponent<Image>();
            ListButtonArt.Surface(plate, Art + "Panel_Outer");
            Surface(transform, "HelpIcon", 26, 18, 42, 42, "WorldHudV2/Icon_Help");
            Label(transform, "Title", "도움말", 25, 78, 18, 742, 44, Gold);
            closeButton = ButtonAt(transform, "HelpClose", "닫기", 870, 21, 142, 42, "Close");
            closeButton.onClick.AddListener(Back);
            var divider = At(transform, "HelpHeaderDivider", 24, 81, 993, 3).gameObject.AddComponent<Image>();
            BootstrapLoader.ApplySprite(divider, ApprovedRenewalArt.Instance?.HelpHeaderDivider);
            divider.raycastTarget = false;
            Surface(transform, "HelpTocPanel", 24, 97, 245, 471, Art + "Panel_Library");
            Surface(transform, "HelpArticlePanel", 288, 97, 728, 471, Art + "Panel_Library");
            articleTitle = Label(transform, "HelpArticleTitle", "", 24, 306, 110, 670, 38, Gold);
            topics = new Button[sections.Length - 1];
            topicArt = new ListButtonArt[topics.Length];
            for (int index = 0; index < topics.Length; index++)
            {
                int selected = index;
                topics[index] = ButtonAt(transform, "HelpTopic_" + sections[index].id, sections[index].title,
                    38, 116 + 53 * index, 217, 45, "LibraryRow");
                topicArt[index] = topics[index].GetComponent<ListButtonArt>();
                topics[index].onClick.AddListener(() => Show(selected));
            }

            var body = At(transform, "HelpScroll", 306, 154, 704, 399);
            scroll = body.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 36;
            var viewport = At(body, "Viewport", 0, 0, 684, 399);
            viewport.gameObject.AddComponent<RectMask2D>();
            var viewportImage = viewport.gameObject.AddComponent<Image>();
            viewportImage.color = Color.clear;
            bodyControl = viewport.gameObject.AddComponent<Button>();
            bodyControl.targetGraphic = viewportImage;
            bodyControl.transition = Selectable.Transition.None;
            scroll.viewport = viewport;
            articleBody = At(viewport, "HelpArticles", 0, 0, 678, 0);
            var layout = articleBody.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 15;
            layout.childForceExpandHeight = false;
            var fit = articleBody.gameObject.AddComponent<ContentSizeFitter>();
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = articleBody;
            ListButtonArt.AddScrollbar(scroll, Art, -7);
            var scrollbar = (RectTransform)scroll.verticalScrollbar.transform;
            scrollbar.sizeDelta = new Vector2(12, 0);

            bodyFocus = At(transform, "HelpBodyFocus", 302, 150, 692, 407).gameObject.AddComponent<Image>();
            BootstrapLoader.ApplySprite(bodyFocus, ApprovedRenewalArt.Instance?.HelpBodyFocus);
            bodyFocus.raycastTarget = false;
            bodyFocus.enabled = false;

            purposeButton = ButtonAt(transform, "HelpPurpose", "제작 목적 읽기", 793, 581, 215, 43, "LibraryRow");
            purposeLabel = purposeButton.GetComponentInChildren<Text>();
            purposeButton.onClick.AddListener(() =>
            {
                Show(selection == sections.Length - 1 ? sections.Length - 2 : sections.Length - 1);
                purposeButton.Select();
            });
            Label(transform, "HelpControls", "선택: 클릭 / Enter / 패드 A   ·   본문: 휠 / 방향키   ·   뒤로: Esc / 패드 B",
                16, 32, 583, 748, 43, Color.white);
        }

        private void Show(int index)
        {
            selection = index;
            Section section = sections[index];
            articleTitle.text = section.title;
            foreach (Transform child in articleBody)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
            if (section.id == "world") AddWorldIllustration();
            for (int i = 0; i < section.articles.Length; i++)
            {
                Article article = section.articles[i];
                var row = new GameObject("Article", typeof(RectTransform), typeof(VerticalLayoutGroup)).GetComponent<RectTransform>();
                row.SetParent(articleBody, false);
                var vertical = row.GetComponent<VerticalLayoutGroup>();
                vertical.spacing = 5;
                vertical.childForceExpandHeight = false;
                var heading = Label(row, "Heading", article.heading, 21, 0, 0, 0, 0, Gold);
                Label(row, "Body", article.body, 18, 0, 0, 0, 0, Color.white);
                if (section.id == "paths" && i < PathIds.Length)
                {
                    var icon = heading.gameObject.AddComponent<LayoutElement>();
                    icon.minHeight = 28;
                    var symbol = At(heading.transform, "OfficialPathSymbol", 0, 0, 27, 27).gameObject.AddComponent<Image>();
                    BootstrapLoader.ApplySprite(symbol, PathPresentationResolver.Find(PathIds[i])?.PathSymbol);
                    symbol.preserveAspect = true;
                    symbol.raycastTarget = false;
                    heading.text = "      " + heading.text;
                }
            }
            if (section.id == "about") AddRatingReservation();
            for (int i = 0; i < topics.Length; i++)
            {
                topicArt[i].Mark(i == Mathf.Min(index, topics.Length - 1));
                topics[i].navigation = new Navigation
                {
                    mode = Navigation.Mode.Explicit,
                    selectOnUp = i == 0 ? closeButton : topics[i - 1],
                    selectOnDown = i == topics.Length - 1 ? topics[0] : topics[i + 1],
                    selectOnRight = bodyControl
                };
            }
            purposeButton.gameObject.SetActive(index >= sections.Length - 2);
            purposeLabel.text = index == sections.Length - 1 ? "소개로 돌아가기" : "제작 목적 읽기";
            bodyControl.navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnLeft = topics[Mathf.Min(index, topics.Length - 1)],
                selectOnRight = purposeButton.gameObject.activeSelf ? purposeButton : closeButton
            };
            closeButton.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnLeft = bodyControl, selectOnDown = bodyControl };
            purposeButton.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnLeft = bodyControl, selectOnUp = bodyControl };
            Canvas.ForceUpdateCanvases();
            scroll.StopMovement();
            scroll.verticalNormalizedPosition = 1;
        }

        private void AddRatingReservation()
        {
            // 정식 심의 전에는 목차·포커스·스크롤에 빈 개발용 프레임을 노출하지 않습니다.
            var panel = At(articleBody, "AboutRatingReservation", 0, 0, 670, 286);
            var layout = panel.gameObject.AddComponent<LayoutElement>();
            layout.preferredHeight = 286;
            ListButtonArt.Surface(panel.gameObject.AddComponent<Image>(), Art + "Panel_Detail");
            Label(panel, "RatingHeading", "게임물 등급분류 정보", 22, 16, 12, 638, 34, Gold);
            var age = At(panel, "OfficialAgeMark", 16, 74, 131, 81).gameObject.AddComponent<Image>();
            var contents = At(panel, "OfficialContentMarks", 158, 74, 497, 81).gameObject.AddComponent<Image>();
            BootstrapLoader.ApplySprite(age, ApprovedRenewalArt.Instance?.HelpRatingAgeSlot);
            BootstrapLoader.ApplySprite(contents, ApprovedRenewalArt.Instance?.HelpRatingContentSlot);
            age.raycastTarget = contents.raycastTarget = false;
            Label(panel, "ClassificationDetails", "게임명 · 제작/배급 · 등급분류번호 · 제작연월일 · 신고/등록번호",
                17, 16, 177, 638, 40, Color.white);
            panel.gameObject.SetActive(false);
        }

        private void AddWorldIllustration()
        {
            Sprite illustration = ApprovedRenewalArt.Instance?.HelpWorldIllustration;
            if (illustration == null) return;
            var frame = At(articleBody, "HelpWorldIllustration", 0, 0, 678, 142);
            frame.gameObject.AddComponent<RectMask2D>();
            frame.gameObject.AddComponent<LayoutElement>().preferredHeight = 142;
            var image = At(frame, "ApprovedGrassland", 0, 0, 678, 142).gameObject.AddComponent<Image>();
            image.sprite = illustration;
            image.raycastTarget = false;
            var fit = image.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = illustration.rect.width / illustration.rect.height;
        }

        private Button ButtonAt(Transform parent, string name, string label, int x, int y, int w, int h, string family)
        {
            var rect = At(parent, name, x, y, w, h);
            rect.gameObject.AddComponent<Image>();
            var button = rect.gameObject.AddComponent<Button>();
            ListButtonArt.Bind(button, Art + family);
            Label(rect, "Label", label, label.Length > 14 ? 15 : 17, 10, 0, w - 20, h, Color.white);
            return button;
        }

        private Text Label(Transform parent, string name, string text, int size, int x, int y, int w, int h, Color tint)
        {
            var label = At(parent, name, x, y, w, h).gameObject.AddComponent<Text>();
            label.font = font;
            label.fontSize = size;
            label.color = tint;
            label.text = text;
            label.alignment = h > 0 ? TextAnchor.MiddleLeft : TextAnchor.UpperLeft;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.raycastTarget = false;
            return label;
        }

        private static void Surface(Transform parent, string name, int x, int y, int w, int h, string path)
        {
            var image = At(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
            BootstrapLoader.ApplySprite(image, ListButtonArt.Get(path));
            image.raycastTarget = false;
        }

        private static RectTransform At(Transform parent, string name, int x, int y, int w, int h)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.sizeDelta = new Vector2(w, h);
            rect.anchoredPosition = new Vector2(x, -y);
            return rect;
        }
    }
}
