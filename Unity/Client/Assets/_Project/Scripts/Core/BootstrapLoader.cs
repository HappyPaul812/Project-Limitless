using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ProjectLimitless.Player;
using UnityEngine.EventSystems;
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

        public void ConfigureStartScene(string sceneName) { characterCreationSceneName = sceneName; }

        private void Start()
        {
            GameSessionData.Reset();
            GameSaveService.TryMigrateLegacySaveToSlotOne();
            CreateStartInterface();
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
            CreateCameraAndEventSystem();
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject canvasObject = new GameObject("StartMenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            startMenuCanvas = canvasObject;
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1280, 720);
            Stretch(MakeImage(canvasObject.transform, "Background", new Color(.018f, .03f, .06f, 1)).rectTransform);
            ApplyArt(MakeImage(canvasObject.transform, "Landscape", Color.white), "slots_Base");
            Stretch(canvasObject.transform.Find("Landscape").GetComponent<RectTransform>());
            Image logo = MakeImage(canvasObject.transform, "Logo", Color.white);
            ApplyArt(logo, "slots_LogoRegion");
            SetNormalizedRect(logo.rectTransform, 213, 34, 457, 226);
            Image frame = MakeImage(canvasObject.transform, "SlotPanel", new Color(.055f, .08f, .13f, 1));
            SetNormalizedRect(frame.rectTransform, 783, 12, 889, 844);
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
            Image footer = MakeImage(canvasObject.transform, "Footer", new Color(.04f, .065f, .11f, 1));
            SetNormalizedRect(footer.rectTransform, 0, 861, 1672, 80);
            // 버튼과 조작 안내를 같은 바에 놓고 바의 중앙선에 맞춥니다.
            Button replay = MakeButton(footer.transform, "ReplayOpening", "시작 이야기 다시 보기", font, new Vector2(.17f, .5f), 244);
            ((RectTransform)replay.transform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 40f);
            SetSingleLineLabel(replay, "시작 이야기 다시 보기");
            replay.onClick.AddListener(() => { OpeningIntroLaunchContext.BeginReplay(); SceneManager.LoadSceneAsync(openingIntroSceneName, LoadSceneMode.Single); });
            slotButtons.Add(replay);
            LinkVerticalNavigation();
            Canvas.ForceUpdateCanvases();
            Button slotFocus = content.Find($"Slot{focusedSlot:00}/Action")?.GetComponent<Button>();
            if (slotFocus == null || !slotFocus.interactable) slotFocus = slotButtons[0];
            EventSystem.current.SetSelectedGameObject(slotFocus.gameObject);
            Text help = MakeText(footer.transform, "Help", "방향키 / 패드 방향: 이동   Enter / Space / 패드 확인: 선택",
                font, 15, new Vector2(.68f, .5f), new Vector2(650, 28));
            help.color = new Color(.78f, .84f, .91f, 1f);
        }

        private RectTransform CreateSlotScroll(Transform frame)
        {
            // 목록의 높이와 저장 슬롯 수를 분리해 1~5번 저장 계약을 그대로 사용합니다.
            Image surface = MakeImage(frame, "SlotScroll", new Color(.035f, .055f, .085f, 1));
            // 제목과 프레임 안쪽 여백을 빼고 남은 높이를 목록에 사용합니다.
            surface.rectTransform.anchorMin = new Vector2(.048f, .10f);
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
                var appearance = PlayerAppearanceCatalog.Resolve(info.Data.AppearanceId);
                if (appearance == null && System.Enum.TryParse(info.Data.PlayerVisualId, true, out PlayerVisualType visual))
                    appearance = PlayerAppearanceCatalog.ForCombination(visual, info.Data.PathId, info.Data.JobId);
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
            // 삭제 버튼 즉시 파일을 지우지 않고 한 번 더 캐릭터 정보를 보여 실수로 잃는 일을 막습니다.
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject overlay = new GameObject("DeleteConfirmation", typeof(Image)); overlay.transform.SetParent(startMenuCanvas.transform, false);
            Image shade = overlay.GetComponent<Image>(); shade.color = new Color(0, 0, 0, .82f); Stretch(shade.rectTransform);
            Image panel = MakeImage(overlay.transform, "Panel", new Color(.06f, .08f, .13f, 1)); SetRect(panel.rectTransform, Vector2.one * .5f, new Vector2(560, 300)); panel.raycastTarget = true;
            MakeText(panel.transform, "Title", "이 캐릭터를 삭제하시겠습니까?", font, 24, new Vector2(.5f, .8f), new Vector2(500, 42)).fontStyle = FontStyle.Bold;
            MakeText(panel.transform, "Character", $"{info.Data.PlayerName}\n{GetJobName(info.Data.JobId)} · Lv.{info.Data.Level}\n\n삭제한 저장 데이터는 복구할 수 없습니다.", font, 19, new Vector2(.5f, .53f), new Vector2(500, 125));
            Button cancel = MakeButton(panel.transform, "Cancel", "취소", font, new Vector2(.32f, .17f), 170);
            Button delete = MakeButton(panel.transform, "ConfirmDelete", "삭제", font, new Vector2(.68f, .17f), 170); delete.GetComponent<Image>().color = new Color(.55f, .12f, .15f, 1);
            cancel.onClick.AddListener(() => { Destroy(overlay); EventSystem.current.SetSelectedGameObject(origin.gameObject); });
            delete.onClick.AddListener(() => DeleteSlot(info.SlotIndex, overlay));
            EventSystem.current.SetSelectedGameObject(cancel.gameObject);
        }

        private void DeleteSlot(int slotIndex, GameObject confirmation)
        {
            if (!GameSaveService.DeleteSlot(slotIndex, out string error))
            {
                Debug.LogError($"캐릭터 삭제 실패: {error}");
                Destroy(confirmation);
                return;
            }
            // 해당 JSON만 삭제한 뒤 전체 슬롯을 다시 조사하면 삭제된 행은 즉시 빈 슬롯으로 바뀌고 나머지는 유지됩니다.
            slotButtons.Clear();
            Destroy(startMenuCanvas);
            CreateStartInterface(slotIndex);
        }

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
            Sprite sprite = LoadArt(name);
            if (sprite == null) return;
            image.sprite = sprite;
            image.type = sprite.border == Vector4.zero ? Image.Type.Simple : Image.Type.Sliced;
            image.color = Color.white;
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
