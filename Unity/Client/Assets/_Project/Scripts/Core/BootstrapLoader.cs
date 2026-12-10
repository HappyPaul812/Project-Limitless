using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ProjectLimitless.Player;
using ProjectLimitless.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectLimitless.Core
{
    /// <summary>Bootstrap에서 다섯 캐릭터 슬롯을 독립적으로 조사하고 새 게임 또는 이어하기를 시작합니다.</summary>
    public sealed class BootstrapLoader : MonoBehaviour
    {
        [SerializeField] private string characterCreationSceneName = "CharacterCreation";
        [SerializeField] private string openingIntroSceneName = "OpeningIntro";
        private const float SlotRowPitch = 96f;
        private const float SlotRowHeight = 88f;
        private readonly List<Button> slotButtons = new List<Button>();
        private GameObject startMenuCanvas;
        private ScrollRect slotScroll;
        private GameObject titleCanvas;
        private Button deleteCancel;
        private Button deleteConfirm;
        private Button deletionOrigin;
        private GameObject deleteOverlay;
        private int deleteClosedFrame = -1;
        private int refreshDeletedSlot;
        private readonly List<CanvasGroup> deleteBackground = new List<CanvasGroup>();
        private InputAction titleAdvance;
        private InputAction slotCancel;
        private bool titleAdvancePending;
        private bool slotCancelPending;

        public void ConfigureStartScene(string sceneName) { characterCreationSceneName = sceneName; }
        internal bool IsTitleVisible => titleCanvas != null && titleCanvas.activeSelf;

        private void Start()
        {
            GameSessionData.Reset();
            GameSaveService.TryMigrateLegacySaveToSlotOne();
            CreateCameraAndEventSystem();
            titleAdvance = new InputAction("TitleAdvance", InputActionType.Button);
            titleAdvance.AddBinding("<Keyboard>/anyKey");
            titleAdvance.AddBinding("<Mouse>/leftButton");
            titleAdvance.AddBinding("<Gamepad>/buttonSouth");
            titleAdvance.AddBinding("<Gamepad>/start");
            titleAdvance.performed += context =>
            {
                // 설정 버튼을 누른 마우스 입력은 드래그로 버튼을 벗어나도 타이틀 진행에 쓰지 않습니다.
                if (AudioSettingsPresenter.BlocksSceneInput ||
                    context.control.device is Mouse mouse &&
                    AudioSettingsPresenter.Instance != null &&
                    AudioSettingsPresenter.Instance.IsOverEntry(mouse.position.ReadValue())) return;
                titleAdvancePending = true;
            };
            slotCancel = new InputAction("SlotCancel", InputActionType.Button);
            slotCancel.AddBinding("<Keyboard>/escape");
            slotCancel.AddBinding("<Gamepad>/buttonEast");
            slotCancel.performed += _ => slotCancelPending = true;

            if (OpeningIntroLaunchContext.ConsumeReplayReturn())
            {
                // 시작 이야기 다시 보기를 마치면 원래 목록으로 돌아옵니다.
                CreateStartInterface();
            }
            else ShowTitle();
        }

        private void LateUpdate()
        {
            if (deleteClosedFrame >= 0)
            {
                if (Time.frameCount == deleteClosedFrame) return;
                RestoreDeleteBackground();
                return;
            }
            if (deleteOverlay != null) UpdateDeleteFocus();
            if (AudioSettingsPresenter.BlocksSceneInput)
            {
                titleAdvancePending = false;
                slotCancelPending = false;
                return;
            }
            // 누른 입력을 뗀 뒤 EventSystem 처리까지 끝나야 새 화면에 첫 포커스를 줍니다.
            if (titleAdvancePending && !titleAdvance.IsPressed())
            {
                titleAdvancePending = false;
                titleAdvance.Disable();
                titleCanvas.SetActive(false);
                Destroy(titleCanvas);
                CreateStartInterface();
            }
            if (slotCancelPending && !slotCancel.IsPressed())
            {
                slotCancelPending = false;
                if (deleteCancel != null) deleteCancel.onClick.Invoke();
                else ShowTitle();
            }
        }

        private void OnDestroy()
        {
            WorldModalState.Release(this);
            titleAdvance?.Dispose();
            slotCancel?.Dispose();
        }

        private void ShowTitle()
        {
            slotCancelPending = false;
            slotCancel.Disable();
            EventSystem.current.SetSelectedGameObject(null);
            if (startMenuCanvas != null)
            {
                startMenuCanvas.SetActive(false);
                Destroy(startMenuCanvas);
                startMenuCanvas = null;
            }
            slotButtons.Clear();
            titleCanvas = CreateCanvas("TitleCanvas");
            RectTransform art = CreateArtRegion(titleCanvas.transform, "TitleArt", Vector2.zero, Vector2.one, 1672f / 941f, Vector2.one * .5f);
            Image landscape = MakeImage(art, "Landscape", Color.white);
            ApplyArt(landscape, "title_Base");
            Stretch(landscape.rectTransform);
            Image logo = MakeImage(art, "Logo", Color.white);
            ApplyArt(logo, "title_LogoRegion");
            SetNormalizedRect(logo.rectTransform, 431, 15, 802, 360);

            Image prompt = MakeImage(art, "TitlePrompt", new Color(.04f, .065f, .11f, 1f));
            ApplyArt(prompt, "TitlePrompt_Opaque");
            SetNormalizedRect(prompt.rectTransform, 386, 838, 882, 69);
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Text hint = MakeText(prompt.transform, "Label", "아무 키나 누르거나 화면을 클릭하세요 · 패드 확인",
                font, 22, Vector2.one * .5f, Vector2.zero);
            Stretch(hint.rectTransform);
            // 공식 데이터가 비어 있는 동안에는 출시 화면에 예약용 마크를 표시하지 않습니다.
            // 상단 우측 F10 버튼 바로 아래에 배치해 두 영역의 입력과 표시가 겹치지 않습니다.
            Image rating = MakeImage(art, "TitleRatingReservation", Color.clear);
            ApplySprite(rating, ApprovedRenewalArt.Instance?.TitleRatingReservation);
            RectTransform ratingRect = rating.rectTransform;
            ratingRect.anchorMin = ratingRect.anchorMax = ratingRect.pivot = Vector2.one;
            ratingRect.sizeDelta = new Vector2(146, 90);
            ratingRect.anchoredPosition = new Vector2(-24, -64);
            rating.raycastTarget = false;
            rating.gameObject.SetActive(false);
            titleAdvance.Enable();
        }

        private static GameObject CreateCanvas(string name)
        {
            GameObject root = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            Stretch(MakeImage(root.transform, "Background", new Color(.035f, .055f, .085f, 1f)).rectTransform);
            return root;
        }

        private static RectTransform CreateArtRegion(Transform parent, string name, Vector2 min, Vector2 max, float ratio, Vector2 pivot)
        {
            RectTransform area = new GameObject(name + "Area", typeof(RectTransform)).GetComponent<RectTransform>();
            area.SetParent(parent, false);
            area.anchorMin = min;
            area.anchorMax = max;
            area.offsetMin = area.offsetMax = Vector2.zero;
            RectTransform art = new GameObject(name, typeof(RectTransform), typeof(AspectRatioFitter)).GetComponent<RectTransform>();
            art.SetParent(area, false);
            art.pivot = pivot;
            art.anchoredPosition = Vector2.zero;
            AspectRatioFitter fitter = art.GetComponent<AspectRatioFitter>();
            fitter.aspectRatio = ratio;
            fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            return art;
        }

        private static RectTransform CreateSlotLandscape(Transform canvas)
        {
            const float leftColumn = 783f / 1672f;
            RectTransform art = CreateArtRegion(canvas, "SlotArt", Vector2.zero, new Vector2(leftColumn, 1f),
                1f, new Vector2(.5f, 1f));
            // 정사각 원화를 상단에 맞추고 버튼과 투명 로고를 위한 하단 공간을 분리합니다.
            RectTransform area = (RectTransform)art.parent;
            area.offsetMin = new Vector2(8f, 54f);
            area.offsetMax = new Vector2(-8f, -10f);

            Image landscape = MakeImage(art, "Landscape", Color.white);
            ApplyArt(landscape, "SaveSlot_LeftIllustration_V4");
            Stretch(landscape.rectTransform);

            Image wordmark = MakeImage(art, "SlotWordmark", Color.white);
            ApplyArt(wordmark, "SaveSlot_Transparent_Wordmark");
            SetRect(wordmark.rectTransform, new Vector2(.5f, 0f), new Vector2(108f, 47f));
            wordmark.rectTransform.anchoredPosition = new Vector2(0f, -72f);
            return art;
        }

        private void StartNewGame(int slotIndex)
        {
            // Intro보다 먼저 빈 슬롯을 선택해 두면 Scene을 하나 더 거쳐도 FinalConfirmation이 정확한 슬롯에 저장합니다.
            if (!GameSaveService.SelectSlot(slotIndex)) return;
            GameSessionData.Reset();
            if (UserSettingsService.SkipOpeningIntro)
                SceneManager.LoadSceneAsync(characterCreationSceneName, LoadSceneMode.Single);
            else
            {
                OpeningIntroLaunchContext.BeginNewCharacter();
                SceneManager.LoadSceneAsync(openingIntroSceneName, LoadSceneMode.Single);
            }
        }

        private void ContinueGame(int slotIndex)
        {
            if (!GameSaveService.TryLoadSlot(slotIndex, out GameSaveData data)) return;
            try
            {
                // 문자열 ID를 Session에 복원하면 기존 Resolver가 실제 ScriptableObject와 Sprite를 다시 찾습니다.
                GameSaveService.RestoreSession(slotIndex, data);
                SceneManager.LoadSceneAsync(data.CurrentSceneId, LoadSceneMode.Single);
            }
            catch (System.Exception exception) { Debug.LogWarning($"슬롯 {slotIndex} 이어하기 준비에 실패했습니다: {exception.Message}"); }
        }

        private void CreateStartInterface(int focusedSlot = 1)
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject canvasObject = CreateCanvas("StartMenuCanvas");
            startMenuCanvas = canvasObject;
            RectTransform art = CreateSlotLandscape(canvasObject.transform);
            Image frame = MakeImage(canvasObject.transform, "SlotPanel", new Color(.055f, .08f, .13f, 1));
            frame.rectTransform.anchorMin = new Vector2(783f / 1672f, 0f);
            frame.rectTransform.anchorMax = Vector2.one;
            frame.rectTransform.offsetMin = new Vector2(6f, 10f);
            frame.rectTransform.offsetMax = new Vector2(-10f, -10f);
            Image ornamentFrame = MakeImage(frame.transform, "OrnateFrame", Color.white);
            Stretch(ornamentFrame.rectTransform);
            ApplyArt(ornamentFrame, "SlotPanel_Ornate");
            Text title = MakeText(frame.transform, "Title", "캐릭터 선택", font, 30, new Vector2(.5f, .92f), new Vector2(400, 48));
            title.fontStyle = FontStyle.Bold;
            for (int side = 0; side < 2; side++)
            {
                Image ornament = MakeImage(frame.transform, "HeaderOrnament", Color.white);
                SetRect(ornament.rectTransform, new Vector2(side == 0 ? .16f : .84f, .92f), new Vector2(88, 12));
                ApplyArt(ornament, "SlotHeader_Ornament");
            }
            RectTransform content = CreateSlotScroll(frame.transform);
            for (int slot = 1; slot <= GameSaveService.DefaultSaveSlotCount; slot++)
                CreateSlotRow(content, font, GameSaveService.InspectSlot(slot));
            Image footer = MakeImage(art, "SlotActions", new Color(.055f, .08f, .13f, 1f));
            footer.rectTransform.anchorMin = Vector2.zero;
            footer.rectTransform.anchorMax = Vector2.right;
            footer.rectTransform.offsetMin = new Vector2(0f, -44f);
            footer.rectTransform.offsetMax = new Vector2(0f, -4f);
            // 버튼의 기존 스타일과 동작을 유지하며, 휠체어 바퀴 앞의 여유를 확보합니다.
            Button replay = MakeButton(footer.transform, "ReplayOpening", "시작 이야기 다시 보기", font, new Vector2(.29f, .5f), 214);
            ((RectTransform)replay.transform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 40f);
            SetSingleLineLabel(replay, "시작 이야기 다시 보기");
            replay.onClick.AddListener(() => { OpeningIntroLaunchContext.BeginReplay(); SceneManager.LoadSceneAsync(openingIntroSceneName, LoadSceneMode.Single); });
            slotButtons.Add(replay);

            Button back = MakeButton(footer.transform, "BackToTitle", "타이틀로", font, new Vector2(.75f, .5f), 144);
            ((RectTransform)back.transform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 40f);
            SetSingleLineLabel(back, "타이틀로");
            back.onClick.AddListener(ShowTitle);
            slotButtons.Add(back);
            LinkVerticalNavigation();
            Canvas.ForceUpdateCanvases();
            Button slotFocus = content.Find($"Slot{focusedSlot:00}/Action")?.GetComponent<Button>();
            if (slotFocus == null || !slotFocus.interactable) slotFocus = slotButtons[0];
            EventSystem.current.SetSelectedGameObject(slotFocus.gameObject);
            Text help = MakeText(frame.transform, "Help", "방향키 / 패드 방향: 이동   Enter / 패드 확인: 선택   Esc / 패드 취소: 뒤로",
                font, 15, new Vector2(.5f, .051f), new Vector2(600, 28));
            slotCancel.Enable();
            help.color = new Color(.78f, .84f, .91f, 1f);
        }

        private RectTransform CreateSlotScroll(Transform frame)
        {
            // 목록의 높이와 저장 슬롯 수를 분리해 1~5번 저장 계약을 그대로 사용합니다.
            Image surface = MakeImage(frame, "SlotScroll", Color.clear);
            // 제목과 프레임 안쪽 여백을 빼고 남은 높이를 목록에 사용합니다.
            surface.rectTransform.anchorMin = new Vector2(.048f, .15f);
            surface.rectTransform.anchorMax = new Vector2(.952f, .81f);
            surface.rectTransform.offsetMin = surface.rectTransform.offsetMax = Vector2.zero;
            surface.raycastTarget = true;
            slotScroll = surface.gameObject.AddComponent<ScrollRect>();
            slotScroll.horizontal = false;
            slotScroll.movementType = ScrollRect.MovementType.Clamped;
            slotScroll.scrollSensitivity = 42f;
            Image viewport = MakeImage(surface.transform, "Viewport", Color.clear);
            Stretch(viewport.rectTransform);
            viewport.rectTransform.offsetMax = new Vector2(-20f, 0f);
            viewport.raycastTarget = true;
            viewport.gameObject.AddComponent<RectMask2D>();
            RectTransform content = new GameObject("Content", typeof(RectTransform)).GetComponent<RectTransform>();
            content.SetParent(viewport.transform, false);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = Vector2.one;
            content.pivot = new Vector2(.5f, 1f);
            content.sizeDelta = new Vector2(0f, GameSaveService.DefaultSaveSlotCount * SlotRowPitch);
            content.anchoredPosition = Vector2.zero;
            slotScroll.viewport = viewport.rectTransform;
            slotScroll.content = content;

            Image track = MakeImage(surface.transform, "ScrollTrack", new Color(.12f, .18f, .25f, 1));
            track.rectTransform.anchorMin = new Vector2(1f, 0f);
            track.rectTransform.anchorMax = Vector2.one;
            track.rectTransform.offsetMin = new Vector2(-16f, 0f);
            track.rectTransform.offsetMax = Vector2.zero;
            track.raycastTarget = true;
            ApplyArt(track, "ScrollTrack_Normal");
            Image slide = MakeImage(track.transform, "SlidingArea", Color.clear);
            Stretch(slide.rectTransform);
            Image thumb = MakeImage(slide.transform, "Handle", Color.white);
            Stretch(thumb.rectTransform);
            thumb.raycastTarget = true;
            ApplyArt(thumb, "ScrollThumb_Normal");
            Scrollbar scrollbar = track.gameObject.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            scrollbar.handleRect = thumb.rectTransform;
            scrollbar.targetGraphic = thumb;
            scrollbar.navigation = new Navigation { mode = Navigation.Mode.None };
            slotScroll.verticalScrollbar = scrollbar;
            slotScroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            slotScroll.verticalNormalizedPosition = 1f;
            return content;
        }

        private void CreateSlotRow(RectTransform parent, Font font, SaveSlotInfo info)
        {
            Image panel = MakeImage(parent, $"Slot{info.SlotIndex:00}", new Color(.055f, .08f, .13f, 1));
            panel.rectTransform.anchorMin = new Vector2(0f, 1f);
            panel.rectTransform.anchorMax = Vector2.one;
            panel.rectTransform.sizeDelta = new Vector2(-12f, SlotRowHeight);
            panel.rectTransform.anchoredPosition = new Vector2(0f, (.5f - info.SlotIndex) * SlotRowPitch);
            bool valid = info.State == SaveSlotState.Valid;
            bool invalid = info.State == SaveSlotState.Invalid;
            ApplyArt(panel, invalid ? "SlotRow_Disabled" : "SlotRow_Normal");
            string title = valid ? $"Lv.{info.Data.Level}   {info.Data.PlayerName}" : invalid
                ? $"!  손상된 저장 {info.SlotIndex}" : $"+  빈 슬롯 {info.SlotIndex}";
            var path = valid ? PathPresentationResolver.Find(info.Data.PathId) : null;
            string details = valid ? $"{GetSceneName(info.Data.CurrentSceneId)}  ·  {GetJobName(info.Data.JobId)}"
                + (path == null ? "" : $"  ·  {path.DisplayName}") : invalid
                ? "저장 파일을 읽을 수 없습니다" : "새 캐릭터를 만들 수 있습니다";
            MakeText(panel.transform, "Name", title, font, 20, new Vector2(.42f, .66f), new Vector2(314, 32)).alignment = TextAnchor.MiddleLeft;
            MakeText(panel.transform, "Summary", details, font, 15, new Vector2(.365f, .32f), new Vector2(252, 27)).alignment = TextAnchor.MiddleLeft;
            if (valid)
            {
                // 구버전 또는 이전 조합의 AppearanceId보다 저장된 성별·길·직업을 기준으로 표시합니다.
                var appearance = System.Enum.TryParse(info.Data.PlayerVisualId, true, out PlayerVisualType visual)
                    ? PlayerAppearanceCatalog.ForCombination(visual, info.Data.PathId, info.Data.JobId) : null;
                if (appearance != null && appearance.RuntimeReady)
                {
                    Image portrait = MakeImage(panel.transform, "Portrait", Color.white);
                    SetRect(portrait.rectTransform, new Vector2(.075f, .5f), new Vector2(66f, 66f));
                    portrait.sprite = appearance.frames[0];
                    portrait.preserveAspect = true;
                }
                if (path?.PathSymbol != null)
                {
                    Image symbol = MakeImage(panel.transform, "PathSymbol", Color.white);
                    SetRect(symbol.rectTransform, new Vector2(.61f, .5f), new Vector2(44f, 44f));
                    symbol.sprite = path.PathSymbol;
                    symbol.preserveAspect = true;
                }
            }
            Button button = MakeButton(panel.transform, "Action", valid ? "이어하기" : invalid ? "사용 불가" : "새 캐릭터", font, new Vector2(valid ? .765f : .81f, .48f), 108, "Primary");
            SetSingleLineLabel(button, valid ? "이어하기" : invalid ? "사용 불가" : "새 캐릭터");
            button.interactable = !invalid;
            if (valid) button.onClick.AddListener(() => ContinueGame(info.SlotIndex));
            else if (!invalid) button.onClick.AddListener(() => StartNewGame(info.SlotIndex));
            Text selected = MakeText(panel.transform, "Selected", "✓ 선택됨", font, 13, new Vector2(.87f, .88f), new Vector2(110, 20));
            selected.enabled = false;
            if (!invalid) RegisterRowControl(button, panel, selected);
            if (valid)
            {
                Button delete = MakeButton(panel.transform, "Delete", "삭제", font, new Vector2(.92f, .48f), 74, "Danger");
                delete.onClick.AddListener(() => ShowDeleteConfirmation(info, delete));
                RegisterRowControl(delete, panel, selected);
            }
        }

        private void RegisterRowControl(Button button, Image row, Text selected)
        {
            slotButtons.Add(button);
            EventTrigger trigger = button.gameObject.AddComponent<EventTrigger>();
            var select = new EventTrigger.Entry { eventID = EventTriggerType.Select };
            select.callback.AddListener(_ =>
            {
                ApplyArt(row, "SlotRow_SelectedFocused");
                selected.enabled = true;
                // 마우스 이동으로 선택이 바뀌지 않고, 탐색으로 선택된 행만 보이는 범위로 이동합니다.
                Canvas.ForceUpdateCanvases();
                Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(slotScroll.viewport, row.rectTransform);
                Rect view = slotScroll.viewport.rect;
                float offset = bounds.min.y < view.yMin ? view.yMin - bounds.min.y
                    : bounds.max.y > view.yMax ? view.yMax - bounds.max.y : 0f;
                if (Mathf.Approximately(offset, 0f)) return;
                slotScroll.StopMovement();
                float travel = slotScroll.content.rect.height - view.height;
                if (travel > 0f) slotScroll.verticalNormalizedPosition =
                    Mathf.Clamp01(slotScroll.verticalNormalizedPosition - offset / travel);
            });
            var deselect = new EventTrigger.Entry { eventID = EventTriggerType.Deselect };
            deselect.callback.AddListener(_ => { ApplyArt(row, "SlotRow_Normal"); selected.enabled = false; });
            trigger.triggers.Add(select);
            trigger.triggers.Add(deselect);
            // EventTrigger가 스크롤/드래그 이벤트를 가로채므로 부모 ScrollRect로 전달합니다.
            ForwardScrollEvent(trigger, EventTriggerType.Scroll, data => slotScroll.OnScroll(data));
            ForwardScrollEvent(trigger, EventTriggerType.InitializePotentialDrag, data => slotScroll.OnInitializePotentialDrag(data));
            ForwardScrollEvent(trigger, EventTriggerType.BeginDrag, data => slotScroll.OnBeginDrag(data));
            ForwardScrollEvent(trigger, EventTriggerType.Drag, data => slotScroll.OnDrag(data));
            ForwardScrollEvent(trigger, EventTriggerType.EndDrag, data => slotScroll.OnEndDrag(data));
        }

        private static void ForwardScrollEvent(EventTrigger trigger, EventTriggerType type, System.Action<PointerEventData> forward)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(data => forward((PointerEventData)data));
            trigger.triggers.Add(entry);
        }

        private void ShowDeleteConfirmation(SaveSlotInfo info, Button origin)
        {
            if (deleteOverlay != null || deleteClosedFrame >= 0 || !WorldModalState.TryAcquire(this)) return;
            deletionOrigin = origin;
            slotCancelPending = false;
            // 모달이 열린 동안 기존 목록의 탐색, 제출, 포인터 입력을 모두 잠급니다.
            foreach (Transform child in startMenuCanvas.transform)
            {
                CanvasGroup group = child.gameObject.AddComponent<CanvasGroup>();
                group.interactable = false;
                group.blocksRaycasts = false;
                deleteBackground.Add(group);
            }

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            deleteOverlay = new GameObject("DeleteConfirmation", typeof(Image), typeof(Canvas), typeof(GraphicRaycaster));
            deleteOverlay.transform.SetParent(startMenuCanvas.transform, false);
            // 설정 진입 버튼은 별도 Canvas에 있으므로 암막을 그 위에서 입력받게 합니다.
            Canvas modalCanvas = deleteOverlay.GetComponent<Canvas>();
            modalCanvas.overrideSorting = true;
            modalCanvas.sortingOrder = 1001;
            Image shade = deleteOverlay.GetComponent<Image>();
            shade.color = new Color(0, 0, 0, .82f);
            Stretch(shade.rectTransform);

            Transform panel = MakeConfirmationArt(deleteOverlay.transform, "Panel", "Panel_Danger",
                Vector2.one * .5f, new Vector2(560, 300)).transform;
            var title = MakeText(panel, "Title", "이 캐릭터를 삭제하시겠습니까?", font, 24,
                new Vector2(.5f, .83f), new Vector2(500, 42));
            title.fontStyle = FontStyle.Bold;
            title.color = new Color(1f, .88f, .64f);
            MakeConfirmationArt(panel, "TitleDivider", "TitleDivider", new Vector2(.5f, .747f), new Vector2(450, 14));
            MakeText(panel, "Character", $"{info.Data.PlayerName}\n{GetJobName(info.Data.JobId)} · Lv.{info.Data.Level}", font, 19,
                new Vector2(.5f, .623f), new Vector2(500, 62));
            MakeConfirmationArt(panel, "WarningStrip", "WarningStrip", new Vector2(.5f, .437f), new Vector2(500, 36));
            MakeText(panel, "Warning", "삭제한 저장 데이터는 복구할 수 없습니다.", font, 17,
                new Vector2(.54f, .437f), new Vector2(422, 34));
            MakeText(panel, "Guide", "Esc / 패드 B: 취소", font, 14, new Vector2(.5f, .32f), new Vector2(500, 18));

            deleteCancel = MakeConfirmationButton(panel, "Cancel", "취소", "Cancel", new Vector2(.32f, .17f), font);
            deleteConfirm = MakeConfirmationButton(panel, "ConfirmDelete", "삭제", "DangerConfirm", new Vector2(.68f, .17f), font);
            // 자동 탐색은 암막 뒤의 버튼을 찾을 수 있으므로 모든 방향을 팝업의 두 버튼에만 연결합니다.
            deleteCancel.navigation = ConfirmationNavigation(deleteConfirm);
            deleteConfirm.navigation = ConfirmationNavigation(deleteCancel);
            deleteCancel.onClick.AddListener(() => CloseDeleteConfirmation(false, info.SlotIndex));
            deleteConfirm.onClick.AddListener(() => CloseDeleteConfirmation(true, info.SlotIndex));
            EventSystem.current.SetSelectedGameObject(deleteCancel.gameObject);
            RefreshDeleteFocusArt();
        }

        private void UpdateDeleteFocus()
        {
            EventSystem events = EventSystem.current;
            if (events == null) return;
            GameObject selected = events.currentSelectedGameObject;
            if (selected != deleteCancel.gameObject && selected != deleteConfirm.gameObject)
                events.SetSelectedGameObject(deleteCancel.gameObject);
            if (Keyboard.current?.tabKey.wasPressedThisFrame == true)
                events.SetSelectedGameObject(events.currentSelectedGameObject == deleteCancel.gameObject
                    ? deleteConfirm.gameObject : deleteCancel.gameObject);
            RefreshDeleteFocusArt();
        }

        private void RefreshDeleteFocusArt()
        {
            GameObject selected = EventSystem.current.currentSelectedGameObject;
            deleteCancel.transform.Find("FocusBrackets").gameObject.SetActive(deleteCancel.IsInteractable() && selected == deleteCancel.gameObject);
            deleteConfirm.transform.Find("FocusBrackets").gameObject.SetActive(deleteConfirm.IsInteractable() && selected == deleteConfirm.gameObject);
        }

        private void CloseDeleteConfirmation(bool confirm, int slotIndex)
        {
            if (deleteOverlay == null || deleteClosedFrame >= 0 || (confirm && slotCancelPending)) return;
            // 먼저 입력을 끊어 같은 프레임의 중복 Submit/Click이 슬롯에 두 번 전달되지 않게 합니다.
            deleteClosedFrame = Time.frameCount;
            slotCancelPending = false;
            deleteOverlay.SetActive(false);
            Destroy(deleteOverlay);
            deleteOverlay = null;
            deleteCancel = null;
            deleteConfirm = null;
            if (!confirm) return;
            if (GameSaveService.DeleteSlot(slotIndex, out string error))
                refreshDeletedSlot = slotIndex;
            else
                Debug.LogError($"캐릭터 삭제 실패: {error}");
        }

        private void RestoreDeleteBackground()
        {
            // 닫은 프레임이 끝난 뒤에만 목록 입력과 설정창의 모달 소유권을 되돌립니다.
            foreach (CanvasGroup group in deleteBackground)
            {
                group.interactable = true;
                group.blocksRaycasts = true;
                Destroy(group);
            }
            deleteBackground.Clear();
            WorldModalState.Release(this);
            deleteClosedFrame = -1;
            slotCancelPending = false;
            if (refreshDeletedSlot > 0)
            {
                int slotIndex = refreshDeletedSlot;
                refreshDeletedSlot = 0;
                slotButtons.Clear();
                startMenuCanvas.SetActive(false);
                Destroy(startMenuCanvas);
                CreateStartInterface(slotIndex);
            }
            else if (deletionOrigin != null)
                EventSystem.current.SetSelectedGameObject(deletionOrigin.gameObject);
            deletionOrigin = null;
        }

        private static Navigation ConfirmationNavigation(Button other) => new Navigation
        {
            mode = Navigation.Mode.Explicit,
            selectOnLeft = other, selectOnRight = other, selectOnUp = other, selectOnDown = other
        };

        private static Button MakeConfirmationButton(Transform parent, string name, string label, string art, Vector2 anchor, Font font)
        {
            Image image = MakeConfirmationArt(parent, name, art + "_Normal", anchor, new Vector2(170, 50));
            image.raycastTarget = true;
            Button button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState
            {
                highlightedSprite = LoadConfirmationArt(art + "_Hover"),
                pressedSprite = LoadConfirmationArt(art + "_Pressed"),
                selectedSprite = LoadConfirmationArt(art + "_Focus"),
                disabledSprite = LoadConfirmationArt(art + "_Disabled")
            };
            MakeText(image.transform, "Label", $"[ {label} ]", font, 19, Vector2.one * .5f, new Vector2(160, 44)).fontStyle = FontStyle.Bold;
            MakeConfirmationArt(image.transform, "FocusBrackets", "FocusBrackets", Vector2.one * .5f, new Vector2(178, 58));
            return button;
        }

        private static Image MakeConfirmationArt(Transform parent, string name, string art, Vector2 anchor, Vector2 size)
        {
            Image image = MakeImage(parent, name, Color.white);
            image.sprite = LoadConfirmationArt(art);
            SetRect(image.rectTransform, anchor, size);
            return image;
        }

        private static Sprite LoadConfirmationArt(string name) => Resources.Load<Sprite>("CommonConfirmationPopup/" + name);

        private void LinkVerticalNavigation()
        {
            for (int i = 0; i < slotButtons.Count; i++) { int previous = (i - 1 + slotButtons.Count) % slotButtons.Count; int next = (i + 1) % slotButtons.Count; slotButtons[i].navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = slotButtons[previous], selectOnDown = slotButtons[next] }; }
        }

        private static string GetJobName(string id) { JobDefinition item = Resources.LoadAll<JobDefinition>("JobDefinitions").FirstOrDefault(value => value.JobId == id); return item == null ? id : item.DisplayName; }
        private static string GetSceneName(string id) { if (id == "World_StarterVillage") return "시작 마을"; if (id == "Field_01") return "초원"; if (id == "Field_02") return "그늘진 숲길"; if (id == "Field_03") return "침묵의 숲길"; return id; }
        private static void CreateCameraAndEventSystem() { if (Camera.main == null) { GameObject obj = new GameObject("Main Camera"); obj.tag = "MainCamera"; obj.transform.position = new Vector3(0, 0, -10); Camera camera = obj.AddComponent<Camera>(); camera.orthographic = true; camera.backgroundColor = new Color(.018f, .03f, .06f, 1); } if (EventSystem.current == null) { InputSystemUIInputModule module = new GameObject("EventSystem", typeof(EventSystem)).AddComponent<InputSystemUIInputModule>(); module.AssignDefaultActions(); module.deselectOnBackgroundClick = false; } }
        private static Button MakeButton(Transform parent, string name, string label, Font font, Vector2 anchor, float width = 190, string art = "Secondary") { GameObject obj = new GameObject(name, typeof(Image), typeof(Button), typeof(Outline)); obj.transform.SetParent(parent, false); SetRect(obj.GetComponent<RectTransform>(), anchor, new Vector2(width, 50)); Image image = obj.GetComponent<Image>(); image.color = new Color(.12f, .32f, .5f, 1); Button button = obj.GetComponent<Button>(); button.targetGraphic = image; ApplyArt(image, $"Button_{art}_Normal"); button.transition = Selectable.Transition.SpriteSwap; button.spriteState = new SpriteState { highlightedSprite = LoadArt($"Button_{art}_Hover"), pressedSprite = LoadArt($"Button_{art}_Pressed"), selectedSprite = LoadArt($"Button_{art}_Focused"), disabledSprite = LoadArt($"Button_{art}_Disabled") }; Outline outline = obj.GetComponent<Outline>(); outline.effectColor = new Color(.88f, .7f, .32f, 1); outline.effectDistance = new Vector2(2, -2); MakeText(obj.transform, "Label", $"[ {label} ]", font, 19, Vector2.one * .5f, new Vector2(width - 10, 44)).fontStyle = FontStyle.Bold; return button; }
        private static void SetSingleLineLabel(Button button, string value)
        {
            Text label = button.transform.Find("Label").GetComponent<Text>();
            label.text = value;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
        }

        private static Image MakeImage(Transform parent, string name, Color color) { GameObject obj = new GameObject(name, typeof(Image)); obj.transform.SetParent(parent, false); Image image = obj.GetComponent<Image>(); image.color = color; image.raycastTarget = false; return image; }
        private static Text MakeText(Transform parent, string name, string value, Font font, int fontSize, Vector2 anchor, Vector2 dimensions) { GameObject obj = new GameObject(name, typeof(Text)); obj.transform.SetParent(parent, false); Text text = obj.GetComponent<Text>(); text.font = font; text.fontSize = fontSize; text.color = Color.white; text.alignment = TextAnchor.MiddleCenter; text.text = value; text.raycastTarget = false; SetRect(text.rectTransform, anchor, dimensions); return text; }
        private static void SetRect(RectTransform rect, Vector2 anchor, Vector2 size) { rect.anchorMin = anchor; rect.anchorMax = anchor; rect.pivot = Vector2.one * .5f; rect.anchoredPosition = Vector2.zero; rect.sizeDelta = size; }
        internal static Sprite LoadArt(string name) => Resources.Load<Sprite>("UIRenewalV2/" + name);

        internal static void ApplyArt(Image image, string name)
        {
            ApplySprite(image, LoadArt(name));
        }

        internal static void ApplySprite(Image image, Sprite sprite)
        {
            if (sprite == null) return;
            image.sprite = sprite;
            image.type = sprite.border == Vector4.zero ? Image.Type.Simple : Image.Type.Sliced;
            image.color = Color.white;
        }

        // 같은 승인 부품을 사용하는 화면에서 포인터와 키보드 포커스 상태를 함께 연결합니다.
        internal static void ApplyButtonArt(Button button, string normalPath)
        {
            Sprite normal = Resources.Load<Sprite>(normalPath + "_Normal");
            if (normal == null) return;
            var image = button.GetComponent<Image>();
            ApplySprite(image, normal);
            button.targetGraphic = image;
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState
            {
                highlightedSprite = Resources.Load<Sprite>(normalPath + "_Hover"),
                pressedSprite = Resources.Load<Sprite>(normalPath + "_Pressed"),
                selectedSprite = Resources.Load<Sprite>(normalPath + "_Focused"),
                disabledSprite = Resources.Load<Sprite>(normalPath + "_Disabled")
            };
        }

        internal static void SetNormalizedRect(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = new Vector2(x / 1672f, 1f - (y + height) / 941f);
            rect.anchorMax = new Vector2((x + width) / 1672f, 1f - y / 941f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static void Stretch(RectTransform rect) { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero; }
    }
}
