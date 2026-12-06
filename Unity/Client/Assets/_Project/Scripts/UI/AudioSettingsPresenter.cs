using System.Collections.Generic;
using ProjectLimitless.Audio;
using ProjectLimitless.Core;
using ProjectLimitless.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

namespace ProjectLimitless.UI
{
    /// <summary>
    /// 모든 Scene이 공유하는 환경 설정 화면입니다. 사용자 채널값과 실제 Mixer 적용은 서비스에
    /// 맡기고, 화면은 정수 표시·접근 가능한 조작·모달 소유권과 선택 포커스만 관리합니다.
    /// </summary>
    // 첫 음성의 Start보다 먼저 저장된 Mixer 음량을 적용해 시작 순간의 음소거도 보호합니다.
    [DefaultExecutionOrder(-1000)]
    public sealed class AudioSettingsPresenter : MonoBehaviour
    {
        public static AudioSettingsPresenter Instance { get; private set; }
        private static int inputClosedFrame = -1;
        public static bool BlocksSceneInput => Instance != null && (Instance.IsOpen || inputClosedFrame == Time.frameCount);
        public bool IsOpen => overlay != null && overlay.activeSelf;
        private GameObject overlay;
        private GameObject previousSelection;
        private UnityEngine.UI.Button entryButton;
        private UnityEngine.UI.Toggle muteToggle;
        private UnityEngine.UI.Text muteValue;
        private readonly UnityEngine.UI.Slider[] sliders = new UnityEngine.UI.Slider[3];
        private readonly UnityEngine.UI.Text[] values = new UnityEngine.UI.Text[3];
        private readonly List<UnityEngine.UI.Selectable> controls = new List<UnityEngine.UI.Selectable>();
        private Font font;
        private Dictionary<string, Sprite> panelSprites;
        private Sprite worldEntryNormal, worldEntrySelected;

        internal bool IsOverEntry(Vector2 position) =>
            entryButton != null && RectTransformUtility.RectangleContainsScreenPoint(
                (RectTransform)entryButton.transform, position);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetRuntime() { Instance = null; inputClosedFrame = -1; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += SceneLoaded;
        }

        private void Start()
        {
            CreateUi();
            UserSettingsService.Changed += Refresh;
            // Mixer.SetFloat는 Awake/OnEnable 대신 Start 이후 호출해야 런타임 값이 덮이지 않습니다.
            AudioSettingsService.Apply();
            Refresh();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            Gamepad pad = Gamepad.current;
            // 월드에서 Start는 기존 스킬 진입이 우선입니다. 열린 설정의 닫기와 F10은 유지합니다.
            bool startPressed = pad != null && pad.startButton.wasPressedThisFrame;
            bool settingsOwnStart = startPressed && (IsOpen || SkillManagementPresenter.Instance == null &&
                FindAnyObjectByType<BootstrapLoader>()?.IsTitleVisible != true);
            if ((keyboard != null && keyboard.f10Key.wasPressedThisFrame)
                || settingsOwnStart)
            {
                if (IsOpen) Close(); else Open();
                return;
            }
            if (!IsOpen) return;
            if ((keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                || (pad != null && pad.buttonEast.wasPressedThisFrame)) { Close(); return; }
            if (keyboard != null && keyboard.tabKey.wasPressedThisFrame)
            {
                GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
                int index = controls.FindIndex(item => item.gameObject == selected);
                int direction = keyboard.shiftKey.isPressed ? -1 : 1;
                Select(controls[(index + direction + controls.Count) % controls.Count].gameObject);
            }
        }

        private void LateUpdate()
        {
            if (entryButton == null) return;
            entryButton.image.sprite = IsOpen ? worldEntrySelected : worldEntryNormal;
            // 전면 월드 모달 동안에는 납품 Disabled 외형을 표시하되 기존 F10 처리 경로는 유지합니다.
            entryButton.interactable = !WorldHudMenuPresenter.IsInstalled || IsOpen || !WorldModalState.IsOpen;
        }

        public void Open()
        {
            if (overlay == null || IsOpen || !WorldModalState.TryAcquire(this)) return;
            EnsureEventSystem();
            previousSelection = EventSystem.current.currentSelectedGameObject;
            Refresh();
            overlay.SetActive(true);
            PlayerController.SetMovementLocked(this, true);
            Select(muteToggle.gameObject);
        }

        public void Close()
        {
            if (!IsOpen) return;
            overlay.SetActive(false);
            WorldModalState.Release(this);
            PlayerController.SetMovementLocked(this, false);
            // 같은 프레임의 Esc가 Intro Skip에도 쓰이지 않게 닫은 프레임까지 입력을 보호합니다.
            inputClosedFrame = Time.frameCount;
            GameObject restoredSelection = previousSelection != null && previousSelection.activeInHierarchy ? previousSelection : null;
            // 타이틀에 원래 포커스가 없었다면 Enter가 다시 타이틀 진행 입력이 되도록 복원합니다.
            if (restoredSelection == null && FindAnyObjectByType<BootstrapLoader>()?.IsTitleVisible != true)
                restoredSelection = entryButton.gameObject;
            Select(restoredSelection);
            previousSelection = null;
        }

        private void SceneLoaded(Scene scene, LoadSceneMode mode) => Close();
        private void OnDisable() => Close();
        private void OnDestroy()
        {
            WorldModalState.Release(this);
            PlayerController.SetMovementLocked(this, false);
            UserSettingsService.Changed -= Refresh;
            SceneManager.sceneLoaded -= SceneLoaded;
            if (Instance == this) Instance = null;
        }

        private void Refresh()
        {
            if (muteToggle == null) return;
            muteToggle.SetIsOnWithoutNotify(UserSettingsService.MuteAll);
            muteValue.text = UserSettingsService.MuteAll ? "ON" : "OFF";
            int[] current = { UserSettingsService.VoiceVolume, UserSettingsService.SfxVolume, UserSettingsService.BgmVolume };
            for (int i = 0; i < sliders.Length; i++)
            {
                // 화면 동기화는 저장 callback을 호출하지 않고 실제 사용자 조작만 저장합니다.
                sliders[i].SetValueWithoutNotify(current[i]);
                values[i].text = current[i].ToString();
            }
        }

        private void ChangeVolume(int index, float value)
        {
            int voice = UserSettingsService.VoiceVolume, sfx = UserSettingsService.SfxVolume, bgm = UserSettingsService.BgmVolume;
            int number = Mathf.RoundToInt(value);
            if (index == 0) voice = number; else if (index == 1) sfx = number; else bgm = number;
            UserSettingsService.SetAudioVolumes(voice, sfx, bgm);
        }

        private void CreateUi()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject canvasObject = new GameObject("AudioSettingsCanvas", typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 1000;
            UnityEngine.UI.CanvasScaler scaler = canvasObject.GetComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1280, 720);
            entryButton = Button(canvasObject.transform, "Settings", "설정 · F10", new Vector2(1110, 660), new Vector2(150, 42));
            RectTransform entryRect = entryButton.GetComponent<RectTransform>();
            entryRect.anchorMin = entryRect.anchorMax = Vector2.one; entryRect.anchoredPosition = new Vector2(-90, -30);
            entryButton.onClick.AddListener(Open);
            // 타이틀부터 월드까지 하나의 설정 버튼이 승인 HUD 부품을 공유합니다.
            var entryLabel = entryButton.GetComponentInChildren<UnityEngine.UI.Text>();
            entryLabel.text = "설정 · F10";
            Rect(entryLabel.rectTransform, new Vector2(91f, 21), new Vector2(108f, 38));
            worldEntryNormal = WorldHudMenuPresenter.Load("Settings_Normal");
            worldEntrySelected = WorldHudMenuPresenter.Load("Settings_Selected");
            entryButton.image.sprite = worldEntryNormal;
            entryButton.image.color = Color.white;
            entryButton.transition = UnityEngine.UI.Selectable.Transition.SpriteSwap;
            entryButton.spriteState = new UnityEngine.UI.SpriteState
            {
                highlightedSprite = WorldHudMenuPresenter.Load("Settings_Focus"),
                selectedSprite = WorldHudMenuPresenter.Load("Settings_Focus"),
                pressedSprite = WorldHudMenuPresenter.Load("Settings_Pressed"),
                disabledSprite = WorldHudMenuPresenter.Load("Settings_Disabled")
            };
            var worldGear = Image(entryRect, "WorldSettingsGear", Color.white);
            worldGear.sprite = WorldHudMenuPresenter.Load("Symbol_gear");
            worldGear.preserveAspect = true;
            Rect(worldGear.rectTransform, new Vector2(27, 21), new Vector2(30, 30));
            UnityEngine.UI.Image shade = Image(canvasObject.transform, "SettingsOverlay", new Color(0, 0, 0, .82f));
            overlay = shade.gameObject; Stretch(shade.rectTransform); shade.raycastTarget = true;
            panelSprites = new Dictionary<string, Sprite>();
            foreach (Sprite sprite in Resources.LoadAll<Sprite>("SettingsControllerV2"))
                panelSprites.Add(sprite.name, sprite);
            UnityEngine.UI.Image panel = Art(overlay.transform, "AudioPanel", "Panel_Frame", Vector2.zero, new Vector2(620, 480));
            panel.raycastTarget = true;
            panel.rectTransform.anchorMin = panel.rectTransform.anchorMax = Vector2.one * .5f;
            panel.rectTransform.anchoredPosition = Vector2.zero;
            Text(panel.transform, "Title", "설정 · 오디오", new Vector2(310, 436), new Vector2(560, 40), 28);
            CreateMuteRow(panel.transform);
            string[] labels = { "음성", "효과음", "배경음" };
            float[] rowCenters = { 300f, 234f, 168f };
            for (int i = 0; i < sliders.Length; i++)
                CreateSliderRow(panel.transform, i, labels[i], rowCenters[i]);

            var closeImage = Art(panel.transform, "Close", "Close_Normal", new Vector2(310, 90), new Vector2(198, 48));
            closeImage.raycastTarget = true;
            var close = closeImage.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeImage.gameObject.AddComponent<AudioSettingsControlArt>().Configure(close, panelSprites, null, null,
                Art(close.transform, "FocusArrow", "FocusArrow", new Vector2(-7.5f, 24), new Vector2(9, 14)),
                closeImage, "Close", Text(close.transform, "Label", "닫기", new Vector2(99, 24), new Vector2(160, 40), 21));
            close.onClick.AddListener(Close);
            controls.Add(close);
            Text(panel.transform, "MoveControls", "Tab / 위·아래: 이동   좌·우: 음량", new Vector2(310, 45), new Vector2(564, 18), 14);
            Text(panel.transform, "Controls", "Enter / 패드 A: 선택   Esc / 패드 B: 닫기", new Vector2(310, 25), new Vector2(564, 18), 14);
            for (int i = 0; i < controls.Count; i++)
                controls[i].navigation = new UnityEngine.UI.Navigation { mode = UnityEngine.UI.Navigation.Mode.Explicit,
                    selectOnUp = controls[(i + controls.Count - 1) % controls.Count], selectOnDown = controls[(i + 1) % controls.Count] };
            overlay.SetActive(false);
        }

        private void CreateMuteRow(Transform panel)
        {
            Transform row = CreateRow(panel, "MuteRow", 367, out var background, out var outline, out var arrow);
            var hit = Image(row, "MuteAll", Color.clear);
            Rect(hit.rectTransform, new Vector2(282, 26), new Vector2(530, 46));
            hit.raycastTarget = true;
            muteToggle = hit.gameObject.AddComponent<UnityEngine.UI.Toggle>();
            var box = Art(row, "ToggleBox", "ToggleBox_Normal", new Vector2(51, 26), new Vector2(32, 32));
            var check = Art(box.transform, "Checkmark", "ToggleCheck_Normal", new Vector2(16, 16), new Vector2(22, 22));
            muteToggle.graphic = check;
            var label = Text(row, "Label", "전체 음소거", new Vector2(155, 26), new Vector2(146, 40), 21);
            label.alignment = TextAnchor.MiddleLeft;
            var valueBox = Art(row, "ValueBox", "ValueBox_Off", new Vector2(510, 26), new Vector2(58, 36));
            muteValue = Text(valueBox.transform, "Value", "OFF", new Vector2(29, 18), new Vector2(58, 36), 21);
            hit.gameObject.AddComponent<AudioSettingsControlArt>().Configure(muteToggle, panelSprites, background, outline,
                arrow, box, "ToggleBox", label, valueBox, muteValue, checkImage: check);
            muteToggle.onValueChanged.AddListener(UserSettingsService.SetMuteAll);
            controls.Add(muteToggle);
        }

        private void CreateSliderRow(Transform panel, int index, string title, float y)
        {
            Transform row = CreateRow(panel, "ChannelRow" + index, y, out var background, out var outline, out var arrow);
            var label = Text(row, "Channel" + index, title, new Vector2(132, 26), new Vector2(100, 42), 21);
            label.alignment = TextAnchor.MiddleLeft;
            var hit = Image(row, "Volume" + index, Color.clear);
            Rect(hit.rectTransform, new Vector2(310, 26), new Vector2(300, 42));
            hit.raycastTarget = true;
            var slider = hit.gameObject.AddComponent<UnityEngine.UI.Slider>();
            sliders[index] = slider;

            // 전체 행 안에서 기존 300×42 입력 영역을 유지합니다. 손잡이의 조작·그리기 기준은 같은 11px 인셋입니다.
            var track = Art(hit.transform, "Track", "SliderTrack_Normal", new Vector2(151, 21), new Vector2(284, 14));
            var fillArea = new GameObject("FillArea", typeof(RectTransform));
            fillArea.transform.SetParent(hit.transform, false);
            Rect(fillArea.GetComponent<RectTransform>(), new Vector2(150, 21), new Vector2(278, 8));
            var fill = Art(fillArea.transform, "Fill", "SliderFill_Normal", Vector2.zero, Vector2.zero);
            Stretch(fill.rectTransform);
            var handleArea = new GameObject("HandleArea", typeof(RectTransform));
            handleArea.transform.SetParent(hit.transform, false);
            Stretch(handleArea.GetComponent<RectTransform>());
            var area = handleArea.GetComponent<RectTransform>();
            area.anchorMin = new Vector2(0, .5f);
            area.anchorMax = new Vector2(1, .5f);
            area.offsetMin = new Vector2(11, 0);
            area.offsetMax = new Vector2(-11, 0);
            var handleHit = Image(area, "Handle", Color.clear);
            Rect(handleHit.rectTransform, Vector2.zero, new Vector2(22, 36));
            handleHit.rectTransform.anchorMin = handleHit.rectTransform.anchorMax = new Vector2(0, .5f);
            handleHit.raycastTarget = true;
            var handle = Art(handleHit.transform, "HandleArt", "SliderHandle_Normal", new Vector2(11, 18), new Vector2(18, 30));
            var brackets = Art(handleHit.transform, "FocusBrackets", "SliderFocusBrackets", new Vector2(11, 18), new Vector2(28, 38));
            var drag = Art(handleHit.transform, "DragArrows", "SliderDragArrows", new Vector2(11, 18), new Vector2(38, 38));
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handleHit.rectTransform;
            slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            slider.minValue = 0;
            slider.maxValue = 100;
            slider.wholeNumbers = true;
            var valueBox = Art(row, "ValueBox", "ValueBox_Number", new Vector2(510, 26), new Vector2(58, 36));
            values[index] = Text(valueBox.transform, "VolumeValue" + index, "100", new Vector2(29, 18), new Vector2(58, 36), 21);
            hit.gameObject.AddComponent<AudioSettingsControlArt>().Configure(slider, panelSprites, background, outline,
                arrow, handle, "SliderHandle", label, valueBox, values[index], track, fill, brackets, drag);
            slider.onValueChanged.AddListener(value => ChangeVolume(index, value));
            controls.Add(slider);
        }

        private Transform CreateRow(Transform panel, string name, float y, out UnityEngine.UI.Image background,
            out UnityEngine.UI.Image outline, out UnityEngine.UI.Image arrow)
        {
            var row = new GameObject(name, typeof(RectTransform));
            row.transform.SetParent(panel, false);
            Rect(row.GetComponent<RectTransform>(), new Vector2(310, y), new Vector2(564, 52));
            background = Art(row.transform, "RowState", "Row_Focus", new Vector2(282, 26), new Vector2(564, 52));
            outline = Art(row.transform, "FocusOutline", "Row_FocusOutline", new Vector2(282, 26), new Vector2(564, 52));
            arrow = Art(row.transform, "FocusArrow", "FocusArrow", new Vector2(14.5f, 26), new Vector2(9, 14));
            return row.transform;
        }

        private UnityEngine.UI.Image Art(Transform parent, string name, string sprite, Vector2 center, Vector2 size)
        {
            var graphic = Image(parent, name, Color.white);
            graphic.sprite = panelSprites[sprite];
            Rect(graphic.rectTransform, center, size);
            return graphic;
        }

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            InputSystemUIInputModule module = new GameObject("EventSystem", typeof(EventSystem)).AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }
        private static void Select(GameObject target) { if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(target); }
        private UnityEngine.UI.Button Button(Transform parent, string name, string text, Vector2 center, Vector2 size)
        {
            UnityEngine.UI.Image image = Image(parent, name, new Color(.12f, .32f, .5f)); image.raycastTarget = true;
            Rect(image.rectTransform, center, size);
            UnityEngine.UI.Button button = image.gameObject.AddComponent<UnityEngine.UI.Button>(); button.targetGraphic = image;
            Text(image.transform, "Label", "[ " + text + " ]", size * .5f, size - new Vector2(8, 4), 19);
            return button;
        }
        private UnityEngine.UI.Text Text(Transform parent, string name, string value, Vector2 center, Vector2 size, int fontSize)
        {
            GameObject obj = new GameObject(name, typeof(UnityEngine.UI.Text)); obj.transform.SetParent(parent, false);
            UnityEngine.UI.Text text = obj.GetComponent<UnityEngine.UI.Text>(); text.font = font; text.fontSize = fontSize;
            text.text = value; text.alignment = TextAnchor.MiddleCenter; text.color = Color.white; text.raycastTarget = false;
            Rect(text.rectTransform, center, size); return text;
        }
        private static UnityEngine.UI.Image Image(Transform parent, string name, Color color)
        {
            GameObject obj = new GameObject(name, typeof(UnityEngine.UI.Image)); obj.transform.SetParent(parent, false);
            UnityEngine.UI.Image image = obj.GetComponent<UnityEngine.UI.Image>(); image.color = color; image.raycastTarget = false; return image;
        }
        // 패널 내부는 왼쪽 아래를 기준으로 배치하고 CanvasScaler로 화면 크기에 맞춥니다.
        private static void Rect(RectTransform rect, Vector2 center, Vector2 size)
        { rect.anchorMin = rect.anchorMax = Vector2.zero; rect.pivot = Vector2.one * .5f; rect.anchoredPosition = center; rect.sizeDelta = size; }
        private static void Stretch(RectTransform rect)
        { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero; }
    }
    /// <summary>기존 Selectable의 입력은 그대로 두고 승인된 상태별 그림만 고릅니다.</summary>
    internal sealed class AudioSettingsControlArt : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IEndDragHandler
    {
        private UnityEngine.UI.Selectable control;
        private IReadOnlyDictionary<string, Sprite> sprites;
        private UnityEngine.UI.Image row, outline, arrow, part, valueBox, track, fill, brackets, dragArrows, check;
        private UnityEngine.UI.Text label, value;
        private string partName;
        private bool hovered, pressed, dragging;
        private int pointerId = int.MinValue;
        private string lastState;
        private bool lastFocus, lastOn;

        internal void Configure(UnityEngine.UI.Selectable selectable, IReadOnlyDictionary<string, Sprite> art,
            UnityEngine.UI.Image rowImage, UnityEngine.UI.Image focusOutline, UnityEngine.UI.Image focusArrow,
            UnityEngine.UI.Image statePart, string statePartName, UnityEngine.UI.Text labelText,
            UnityEngine.UI.Image valueImage = null, UnityEngine.UI.Text valueText = null,
            UnityEngine.UI.Image trackImage = null, UnityEngine.UI.Image fillImage = null,
            UnityEngine.UI.Image focusBrackets = null, UnityEngine.UI.Image dragImage = null, UnityEngine.UI.Image checkImage = null)
        {
            control = selectable;
            control.transition = UnityEngine.UI.Selectable.Transition.None;
            sprites = art;
            row = rowImage;
            outline = focusOutline;
            arrow = focusArrow;
            part = statePart;
            partName = statePartName;
            label = labelText;
            valueBox = valueImage;
            value = valueText;
            track = trackImage;
            fill = fillImage;
            brackets = focusBrackets;
            dragArrows = dragImage;
            check = checkImage;
            Refresh();
        }

        private void LateUpdate() => Refresh();

        private void Refresh()
        {
            if (control == null) return;
            bool enabled = control.IsInteractable();
            if (!enabled) ReleasePointer();
            bool focus = enabled && EventSystem.current?.currentSelectedGameObject == gameObject;
            var toggle = control as UnityEngine.UI.Toggle;
            bool on = toggle != null && toggle.isOn;
            if (fill != null) fill.enabled = ((UnityEngine.UI.Slider)control).normalizedValue > 0;
            string state = !enabled ? "Disabled" : dragging ? "Drag" : pressed ? "Pressed" :
                hovered ? "Hover" : focus ? "Focus" : "Normal";
            if (lastState == state && lastFocus == focus && lastOn == on) return;
            lastState = state;
            lastFocus = focus;
            lastOn = on;

            // 포인터 상태 배경이 바뀌어도 키보드·패드의 현재 위치 표시는 별도 레이어에 남깁니다.
            part.sprite = sprites[partName + "_" + state];
            arrow.enabled = focus;
            if (row != null)
            {
                row.enabled = state != "Normal";
                if (row.enabled) row.sprite = sprites["Row_" + state];
                outline.enabled = focus;
            }
            if (valueBox != null)
            {
                string box = !enabled ? "Disabled" : toggle == null ? "Number" : on ? "On" : "Off";
                valueBox.sprite = sprites["ValueBox_" + box];
                value.color = enabled ? Color.white : new Color(.65f, .67f, .69f);
            }
            label.color = enabled ? Color.white : new Color(.65f, .67f, .69f);
            string availability = enabled ? "Normal" : "Disabled";
            if (check != null) check.sprite = sprites["ToggleCheck_" + availability];
            if (track != null)
            {
                track.sprite = sprites["SliderTrack_" + availability];
                fill.sprite = sprites["SliderFill_" + availability];
                brackets.enabled = focus;
                dragArrows.enabled = dragging;
            }
        }

        public void OnPointerEnter(PointerEventData eventData) => hovered = true;
        public void OnPointerExit(PointerEventData eventData) => hovered = false;
        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || !control.IsInteractable() || pressed) return;
            pointerId = eventData.pointerId;
            pressed = true;
        }
        public void OnBeginDrag(PointerEventData eventData)
        {
            if (pressed && pointerId == eventData.pointerId && track != null) dragging = true;
        }
        public void OnPointerUp(PointerEventData eventData)
        {
            if (pointerId == eventData.pointerId) ReleasePointer();
        }
        public void OnEndDrag(PointerEventData eventData)
        {
            if (pointerId == eventData.pointerId) ReleasePointer();
        }
        private void ReleasePointer()
        {
            pointerId = int.MinValue;
            pressed = false;
            dragging = false;
        }
        private void OnDisable()
        {
            hovered = false;
            ReleasePointer();
        }
    }

}
