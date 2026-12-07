using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ProjectLimitless.Core;
using ProjectLimitless.Player;
using ProjectLimitless.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectLimitless.UI
{
    /// <summary>
    /// 월드에서 Q 또는 게임패드 View/Back 버튼으로 여는 퀘스트 목록입니다.
    /// 왼쪽에는 진행 중인 퀘스트 제목만, 오른쪽에는 선택한 데이터의 상세 내용을 표시합니다.
    /// </summary>
    public sealed class QuestLogPresenter : MonoBehaviour
    {
        private const string Art = "QuestListV2/";
        private readonly string[] tabSelection = new string[2];
        private readonly Button[] tabs = new Button[2];
        private int activeTab;
        private ScrollRect detailScroll;
        private Selectable detailFocus;
        private Text sectionTitle;
        private Image sectionBanner;

        public static QuestLogPresenter Instance { get; private set; }

        private readonly List<Button> questButtons = new List<Button>();
        private readonly List<QuestRuntimeState> displayedQuests = new List<QuestRuntimeState>();
        private readonly List<Selectable> focusOrder = new List<Selectable>();
        private GameObject panel;
        private ScrollRect listScroll;
        private RectTransform listContent;
        private Text detailsText;
        private Text emptyText;
        private Button closeButton;
        private Button trackButton;
        private QuestRuntimeState selectedQuest;
        private InputAction toggleAction;
        private InputAction cancelAction;
        private InputAction navigateAction;
        private InputAction trackAction;

        public bool IsOpen => panel != null && panel.activeSelf;
        public int VisibleQuestCount => displayedQuests.Count;
        public string SelectedQuestId => selectedQuest?.Definition.QuestId ?? string.Empty;
        public string Details => detailsText?.text ?? string.Empty;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!scene.name.StartsWith("World_", StringComparison.Ordinal)
                && !scene.name.StartsWith("Field_", StringComparison.Ordinal)
                && scene.name != "Arbel") return;
            if (Instance == null) new GameObject("QuestLogSystem").AddComponent<QuestLogPresenter>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            CreateUi();

            toggleAction = new InputAction("ToggleQuestLog", InputActionType.Button);
            toggleAction.AddBinding("<Keyboard>/q");
            // 현재 Input System Gamepad 레이아웃에서 View/Back 계열의 실제 control path는 select입니다.
            toggleAction.AddBinding("<Gamepad>/select");
            toggleAction.performed += _ => { if (IsOpen) Close(); else Open(); };

            cancelAction = new InputAction("CloseQuestLog", InputActionType.Button);
            cancelAction.AddBinding("<Keyboard>/escape");
            cancelAction.AddBinding("<Gamepad>/buttonEast");
            cancelAction.performed += _ => { if (IsOpen) Close(); };

            navigateAction = new InputAction("NavigateQuestList", InputActionType.Value);
            InputActionSetupExtensions.CompositeSyntax keys = navigateAction.AddCompositeBinding("2DVector");
            keys.With("Up", "<Keyboard>/upArrow"); keys.With("Down", "<Keyboard>/downArrow");
            keys.With("Left", "<Keyboard>/leftArrow"); keys.With("Right", "<Keyboard>/rightArrow");
            navigateAction.AddBinding("<Gamepad>/dpad");
            navigateAction.AddBinding("<Gamepad>/leftStick");
            navigateAction.performed += context =>
            {
                if (!IsOpen) return;
                Vector2 move = context.ReadValue<Vector2>();
                GameObject focused = EventSystem.current?.currentSelectedGameObject;
                if (Mathf.Abs(move.x) > 0.5f && Mathf.Abs(move.x) >= Mathf.Abs(move.y)
                    && (focused == tabs[0].gameObject || focused == tabs[1].gameObject))
                    tabs[move.x > 0f ? 1 : 0].Select();
                else if (Mathf.Abs(move.y) > 0.5f)
                {
                    int direction = move.y > 0f ? -1 : 1;
                    if (focused == detailFocus.gameObject)
                    {
                        if (direction < 0 && detailScroll.verticalNormalizedPosition >= .999f)
                            FocusSelectedOrTab();
                        else detailScroll.verticalNormalizedPosition = Mathf.Clamp01(detailScroll.verticalNormalizedPosition - direction * .15f);
                    }
                    else if (focused == tabs[0].gameObject || focused == tabs[1].gameObject)
                    {
                        if (direction > 0) FocusSelectedOrTab();
                    }
                    else if (direction < 0 && questButtons.Count > 0 && focused == questButtons[0].gameObject)
                        tabs[activeTab].Select();
                    else if (direction > 0 && questButtons.Count > 0 && focused == questButtons[^1].gameObject)
                        detailFocus.Select();
                    else MoveQuestSelection(direction);
                }
            };

            trackAction = new InputAction("TrackSelectedQuest", InputActionType.Button);
            trackAction.AddBinding("<Keyboard>/t");
            trackAction.AddBinding("<Gamepad>/buttonNorth");
            trackAction.performed += _ => { if (IsOpen) TrackSelectedQuest(); };
        }

        private void OnEnable()
        {
            // Editor 감사 뒤 Domain Reload가 생겨도 Scene에 남은 정상 인스턴스를 다시 공용 진입점으로 연결합니다.
            if (Instance == null) Instance = this;
            toggleAction?.Enable();
            cancelAction?.Enable();
            navigateAction?.Enable();
            trackAction?.Enable();
            QuestService.Changed += RefreshWhileOpen;
        }

        private void OnDisable()
        {
            toggleAction?.Disable();
            cancelAction?.Disable();
            navigateAction?.Disable();
            trackAction?.Disable();
            QuestService.Changed -= RefreshWhileOpen;
            ReleaseModal();
        }

        private void OnDestroy()
        {
            ReleaseModal();
            toggleAction?.Dispose();
            cancelAction?.Dispose();
            navigateAction?.Dispose();
            trackAction?.Dispose();
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (!IsOpen) return;
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.tabKey.wasPressedThisFrame)
                MoveFocus(keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed ? -1 : 1);
        }

        /// <summary>다른 월드 Modal이 없을 때만 열고 플레이어 이동과 월드 HUD를 잠급니다.</summary>
        public void Open()
        {
            if (!WorldModalState.TryAcquire(this)) return;
            panel.SetActive(true);
            RefreshList();
            panel.transform.parent.SetAsLastSibling();
            WorldExperienceHud.SetInteractionUiOpen(this, true);
            PlayerController.SetMovementLocked(this, true);
            if (selectedQuest != null) questButtons[displayedQuests.IndexOf(selectedQuest)].Select();
            else tabs[activeTab].Select();
        }

        public void Close()
        {
            if (EventSystem.current?.currentSelectedGameObject != null
                && EventSystem.current.currentSelectedGameObject.transform.IsChildOf(transform))
                EventSystem.current.SetSelectedGameObject(null);
            panel?.SetActive(false);
            selectedQuest = null;
            ReleaseModal();
        }

        private void ReleaseModal()
        {
            WorldExperienceHud.SetInteractionUiOpen(this, false);
            PlayerController.SetMovementLocked(this, false);
            WorldModalState.Release(this);
        }

        private void RefreshWhileOpen()
        {
            if (!IsOpen) return;
            var current = EventSystem.current?.currentSelectedGameObject;
            bool rowFocused = questButtons.Any(button => button.gameObject == current);
            float listPosition = listScroll.verticalNormalizedPosition;
            float detailPosition = detailScroll.verticalNormalizedPosition;
            string previous = SelectedQuestId;
            RefreshList();
            if (rowFocused && selectedQuest != null) questButtons[displayedQuests.IndexOf(selectedQuest)].Select();
            else if (rowFocused) tabs[activeTab].Select();
            listScroll.verticalNormalizedPosition = listPosition;
            if (previous == SelectedQuestId) detailScroll.verticalNormalizedPosition = detailPosition;
        }

        private void ActivateTab(int index)
        {
            tabs[index].Select();
            if (activeTab == index) return;
            activeTab = index;
            RefreshList();
            if (selectedQuest != null)
                ListButtonArt.Reveal(listScroll, (RectTransform)questButtons[displayedQuests.IndexOf(selectedQuest)].transform);
        }

        /// <summary>탭별 선택만 복원합니다. 전역 추적은 추적 명령에서만 변경됩니다.</summary>
        public void RefreshList()
        {
            foreach (Transform child in listContent) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
            questButtons.Clear();
            displayedQuests.Clear();
            focusOrder.Clear();
            focusOrder.AddRange(tabs);
            for (int i = 0; i < tabs.Length; i++) tabs[i].GetComponent<ListButtonArt>().Mark(i == activeTab);
            sectionTitle.text = activeTab == 0 ? "[메인 퀘스트]" : "[서브 퀘스트]";
            sectionBanner.sprite = ListButtonArt.Get(Art + (activeTab == 0 ? "Category_Main" : "Category_Side"));
            if (activeTab == 0)
            {
                if (QuestService.ActiveMainQuest != null) CreateQuestRow(QuestService.ActiveMainQuest);
            }
            else
                foreach (var side in QuestService.ActiveSideQuests.OrderBy(x => x.Definition.DisplayName)) CreateQuestRow(side);
            focusOrder.Add(detailFocus);
            focusOrder.Add(closeButton);
            if (displayedQuests.Count > 0) focusOrder.Add(trackButton);
            trackButton.interactable = displayedQuests.Count > 0;
            emptyText.gameObject.SetActive(displayedQuests.Count == 0);
            selectedQuest = null;
            detailsText.text = displayedQuests.Count == 0 ? "진행 중인 퀘스트가 없습니다." : string.Empty;
            Canvas.ForceUpdateCanvases();
            listScroll.StopMovement();
            listScroll.verticalNormalizedPosition = 1f;
            detailScroll.StopMovement();
            detailScroll.verticalNormalizedPosition = 1f;
            int saved = displayedQuests.FindIndex(x => x.Definition.QuestId == tabSelection[activeTab]);
            if (displayedQuests.Count > 0) SelectQuest(Mathf.Max(0, saved), false);
        }

        private void CreateQuestRow(QuestRuntimeState state)
        {
            int index = displayedQuests.Count;
            displayedQuests.Add(state);
            GameObject rowObject = new GameObject("Quest_" + state.Definition.QuestId,
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(LayoutElement));
            rowObject.transform.SetParent(listContent, false);
            Button button = rowObject.GetComponent<Button>();
            button.targetGraphic = rowObject.GetComponent<Image>();
            var art = ListButtonArt.Bind(button, Art + "Row");
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            LayoutElement layout = rowObject.GetComponent<LayoutElement>();
            layout.minHeight = 54f; layout.preferredHeight = 54f;

            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            labelObject.transform.SetParent(rowObject.transform, false);
            Text label = labelObject.GetComponent<Text>();
            ConfigureText(label, 25, Color.white, TextAnchor.MiddleLeft);
            label.text = state.Definition.DisplayName;
            label.raycastTarget = false;
            button.onClick.AddListener(() => SelectQuest(index));
            art.Focused = () => { SelectQuest(index, false); ListButtonArt.Reveal(listScroll, (RectTransform)button.transform); };
            AddIcon(rowObject.transform, "SelectionIcon", "Icon_Selected", 8, 19);
            AddIcon(rowObject.transform, "TrackingIcon", "Icon_Tracked", 29, 19);
            Stretch(label.rectTransform, 53f, 10f, -16f, -10f);
            questButtons.Add(button);
            focusOrder.Add(button);
        }

        private void SelectQuest(int index) => SelectQuest(index, true);

        private void SelectQuest(int index, bool moveFocus)
        {
            if (index < 0 || index >= displayedQuests.Count) return;
            bool changed = selectedQuest != displayedQuests[index];
            selectedQuest = displayedQuests[index];
            tabSelection[activeTab] = SelectedQuestId;
            for (int i = 0; i < questButtons.Count; i++)
            {
                var row = questButtons[i];
                row.GetComponent<ListButtonArt>().Mark(i == index);
                row.transform.Find("SelectionIcon").gameObject.SetActive(i == index);
                row.transform.Find("TrackingIcon").gameObject.SetActive(IsTracked(displayedQuests[i]));
                row.GetComponentInChildren<Text>().text = displayedQuests[i].Definition.DisplayName;
            }
            detailsText.text = BuildDetails(selectedQuest);
            if (changed)
            {
                Canvas.ForceUpdateCanvases();
                detailScroll.StopMovement();
                detailScroll.verticalNormalizedPosition = 1f;
            }
            if (moveFocus) questButtons[index].Select();
        }

        private static string BuildDetails(QuestRuntimeState state)
        {
            QuestDefinition definition = state.Definition;
            // Main09는 첫 탐색 안내이므로 행동과 조작을 먼저, 두 가지 보상까지 좁은 화면 안에 표시합니다.
            if (Main09QuestGuidance.Applies(state))
                return $"{definition.DisplayName}\n[메인 퀘스트 · 진행 단계 {state.CurrentObjectiveIndex + 1}/6]\n\n현재 목표\n"
                    + Main09QuestGuidance.Instruction(state.CurrentObjectiveIndex)
                    + "\n\n흰 바닥 링이 실제 조사·대화 위치입니다.\n"
                    + (IsTracked(state) ? "◆ 현재 위치 안내 중" : "[T / 게임패드 Y] 이 퀘스트 추적")
                    + "\n\n보상\n" + BuildReward(definition.Reward);
            var text = new StringBuilder();
            text.AppendLine(definition.DisplayName).AppendLine();
            text.AppendLine(definition.QuestType == QuestType.Main ? "[메인 퀘스트]" : "[서브 퀘스트]").AppendLine();
            text.AppendLine("설명");
            text.AppendLine(string.IsNullOrWhiteSpace(definition.Description) ? "등록된 설명이 없습니다." : definition.Description);
            text.AppendLine().AppendLine("현재 목표");
            text.AppendLine(definition.IsItemDelivery ? QuestService.BuildItemProgress(state)
                : state.CurrentObjectiveDescription ?? "완료 보고를 기다리고 있습니다.");
            text.AppendLine(IsTracked(state) ? "◆ 현재 위치 안내 중" : "[T / 게임패드 Y] 이 퀘스트 추적");
            if (definition.Objectives.Count > 1)
                text.AppendLine($"진행 단계  {Mathf.Min(state.CurrentObjectiveIndex + 1, definition.Objectives.Count)} / {definition.Objectives.Count}");
            text.AppendLine().AppendLine("보상");
            text.Append(BuildReward(definition.Reward));
            return text.ToString();
        }

        private static string BuildReward(RewardBundle reward)
        {
            if (reward == null) return "없음";
            var parts = new List<string>();
            if (reward.Experience > 0) parts.Add($"EXP {reward.Experience}");
            if (reward.Currency > 0) parts.Add(CurrencyPresentation.FormatAmount(reward.Currency));
            if (reward.Items != null)
            {
                foreach (ItemReward item in reward.Items)
                {
                    if (item == null || item.Count <= 0) continue;
                    string name = ItemCatalog.TryGet(item.ItemId, out ItemDefinition definition)
                        ? definition.DisplayName : item.ItemId;
                    parts.Add($"{name} × {item.Count}");
                }
            }
            return parts.Count == 0 ? "없음" : string.Join("\n", parts);
        }

        private static bool IsTracked(QuestRuntimeState state)
            => state != null && QuestService.GetTrackedQuest()?.Definition.QuestId == state.Definition.QuestId;

        private void MoveFocus(int direction)
        {
            if (focusOrder.Count == 0) return;
            int index = focusOrder.FindIndex(x => x.gameObject == EventSystem.current?.currentSelectedGameObject);
            index = (index + direction + focusOrder.Count) % focusOrder.Count;
            EventSystem.current?.SetSelectedGameObject(focusOrder[index].gameObject);
        }

        private void FocusSelectedOrTab()
        {
            int index = displayedQuests.IndexOf(selectedQuest);
            if (index >= 0) questButtons[index].Select();
            else tabs[activeTab].Select();
        }

        private void MoveQuestSelection(int direction)
        {
            if (questButtons.Count == 0) return;
            int index = questButtons.FindIndex(x => x.gameObject == EventSystem.current?.currentSelectedGameObject);
            if (index < 0) index = Mathf.Max(0, displayedQuests.IndexOf(selectedQuest));
            SelectQuest((index + direction + questButtons.Count) % questButtons.Count);
        }

        private void CreateUi()
        {
            EnsureEventSystem();
            GameObject canvasObject = new GameObject("QuestLogCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 20;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1280f, 720f); scaler.matchWidthOrHeight = 0.5f;

            panel = new GameObject("QuestLogPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            panel.transform.SetParent(canvasObject.transform, false);
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.08f, 0.08f); panelRect.anchorMax = new Vector2(0.92f, 0.92f);
            panelRect.offsetMin = Vector2.zero; panelRect.offsetMax = Vector2.zero;
            ListButtonArt.Surface(panel.GetComponent<Image>(), Art + "Panel_Outer");
            var plaque = ListButtonArt.Decorate(panel.transform, Art + "Title_Plaque");
            plaque.type = Image.Type.Sliced;
            SetRect(plaque.rectTransform, new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(.5f, .5f),
                new Vector2(0, -38), new Vector2(340, 58));
            Text title = CreateText(panel.transform, "Title", "퀘스트", 34, Color.white, TextAnchor.MiddleCenter);
            SetRect(title.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -38f), new Vector2(-48f, 54f));

            CreateList(panel.transform);
            CreateDetails(panel.transform);
            closeButton = CreateButton(panel.transform, "CloseButton", "닫기  [Q / Esc / 게임패드 B]", new Vector2(320f, 48f));
            ListButtonArt.Bind(closeButton, Art + "Close");
            closeButton.navigation = new Navigation { mode = Navigation.Mode.None };
            closeButton.onClick.AddListener(Close);
            SetRect(closeButton.GetComponent<RectTransform>(), new Vector2(0.18f, 0f), new Vector2(0.18f, 0f),
                new Vector2(0.5f, 0f), new Vector2(0f, 26f), new Vector2(320f, 48f));
            trackButton = CreateButton(panel.transform, "TrackButton", "추적  [T / 게임패드 Y]", new Vector2(300f, 48f));
            ListButtonArt.Bind(trackButton, Art + "Track");
            trackButton.navigation = new Navigation { mode = Navigation.Mode.None };
            trackButton.onClick.AddListener(TrackSelectedQuest);
            SetRect(trackButton.GetComponent<RectTransform>(), new Vector2(0.82f, 0f), new Vector2(0.82f, 0f),
                new Vector2(0.5f, 0f), new Vector2(0f, 26f), new Vector2(300f, 48f));
            panel.SetActive(false);
        }

        private void TrackSelectedQuest()
        {
            if (selectedQuest != null) QuestService.TryTrack(selectedQuest.Definition.QuestId);
        }

        private void CreateList(Transform parent)
        {
            GameObject listPanel = new GameObject("QuestList", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            listPanel.transform.SetParent(parent, false);
            RectTransform listRect = listPanel.GetComponent<RectTransform>();
            listRect.anchorMin = new Vector2(0f, 0f); listRect.anchorMax = new Vector2(0.36f, 1f);
            listRect.offsetMin = new Vector2(24f, 86f); listRect.offsetMax = new Vector2(-8f, -82f);
            ListButtonArt.Surface(listPanel.GetComponent<Image>(), Art + "Panel_List");
            for (int i = 0; i < tabs.Length; i++)
            {
                int index = i;
                var tab = tabs[i] = CreateButton(listPanel.transform, "Tab_" + i, i == 0 ? "메인" : "서브", Vector2.zero);
                SetRect((RectTransform)tab.transform, new Vector2(i * .5f, 1), new Vector2((i + 1) * .5f, 1),
                    new Vector2(.5f, 1), new Vector2(0, -8), new Vector2(-20, 44));
                ListButtonArt.Bind(tab, Art + "Tab");
                tab.navigation = new Navigation { mode = Navigation.Mode.None };
                tab.onClick.AddListener(() => ActivateTab(index));
                AddIcon(tab.transform, "Category", i == 0 ? "Category_Main" : "Category_Side", 18, 22);
            }
            sectionBanner = ListButtonArt.Decorate(listPanel.transform, Art + "Category_Main");
            SetRect(sectionBanner.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1),
                new Vector2(10, -56), new Vector2(148, 28));
            sectionTitle = CreateText(listPanel.transform, "Section", "", 20, Color.white, TextAnchor.MiddleLeft);
            SetRect(sectionTitle.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(.5f, 1),
                new Vector2(0, -51), new Vector2(-32, 38));
            var divider = ListButtonArt.Decorate(listPanel.transform, Art + "Divider");
            SetRect(divider.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(.5f, 1),
                new Vector2(0, -87), new Vector2(-28, 3));

            GameObject scrollObject = new GameObject("ScrollView", typeof(RectTransform), typeof(ScrollRect));
            scrollObject.transform.SetParent(listPanel.transform, false); Stretch(scrollObject.GetComponent<RectTransform>(), 12f, 12f, -12f, -94f);
            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Mask));
            viewport.transform.SetParent(scrollObject.transform, false); Stretch(viewport.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);
            viewport.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.01f); viewport.GetComponent<Mask>().showMaskGraphic = false;
            GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            listContent = content.GetComponent<RectTransform>();
            listContent.anchorMin = new Vector2(0f, 1f); listContent.anchorMax = new Vector2(1f, 1f); listContent.pivot = new Vector2(0.5f, 1f);
            listContent.offsetMin = Vector2.zero; listContent.offsetMax = Vector2.zero;
            VerticalLayoutGroup layout = content.GetComponent<VerticalLayoutGroup>();
            layout.spacing = 8f; layout.padding = new RectOffset(4, 4, 4, 4); layout.childControlHeight = true; layout.childControlWidth = true; layout.childForceExpandHeight = false;
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            listScroll = scrollObject.GetComponent<ScrollRect>();
            listScroll.viewport = viewport.GetComponent<RectTransform>(); listScroll.content = listContent; listScroll.horizontal = false; listScroll.vertical = true; listScroll.scrollSensitivity = 34f;

            listScroll.movementType = ScrollRect.MovementType.Clamped;
            ListButtonArt.AddScrollbar(listScroll, Art, 2);
            emptyText = CreateText(viewport.transform, "EmptyMessage", "진행 중인 퀘스트가 없습니다.", 24, Color.white, TextAnchor.MiddleCenter);
            Stretch(emptyText.rectTransform, 20f, 20f, -20f, -20f);
        }

        private void CreateDetails(Transform parent)
        {
            GameObject detailPanel = new GameObject("QuestDetails", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            detailPanel.transform.SetParent(parent, false);
            RectTransform rect = detailPanel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.36f, 0f); rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(8f, 86f); rect.offsetMax = new Vector2(-24f, -82f);
            ListButtonArt.Surface(detailPanel.GetComponent<Image>(), Art + "Panel_Detail");
            detailsText = CreateText(detailPanel.transform, "DetailsText", string.Empty, 25, Color.white, TextAnchor.UpperLeft);
            detailsText.horizontalOverflow = HorizontalWrapMode.Wrap; detailsText.verticalOverflow = VerticalWrapMode.Overflow;
            detailsText.lineSpacing = 1.15f; Stretch(detailsText.rectTransform, 28f, 24f, -22f, -24f);
            detailScroll = ListButtonArt.WrapText(detailsText, Art);
            detailFocus = detailScroll.gameObject.AddComponent<Selectable>();
            detailFocus.navigation = new Navigation { mode = Navigation.Mode.None };
            var frame = ListButtonArt.Decorate(detailScroll.transform, Art + "Row_Focus");
            Stretch(frame.rectTransform, -8, -8, 8, 8);
            frame.transform.SetAsFirstSibling();
            detailFocus.targetGraphic = frame;
            ColorBlock colors = detailFocus.colors;
            colors.normalColor = colors.highlightedColor = new Color(1, 1, 1, 0);
            detailFocus.colors = colors;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 size)
        {
            GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            if (size != Vector2.zero) buttonObject.GetComponent<RectTransform>().sizeDelta = size;
            buttonObject.GetComponent<Image>().color = Color.white;
            Text text = CreateText(buttonObject.transform, "Label", label, 22, Color.white, TextAnchor.MiddleCenter);
            Stretch(text.rectTransform, 8f, 4f, -8f, -4f); text.raycastTarget = false;
            return buttonObject.GetComponent<Button>();
        }

        private static void AddIcon(Transform parent, string name, string sprite, float left, float size)
        {
            var icon = ListButtonArt.Decorate(parent, Art + sprite);
            icon.name = name;
            icon.preserveAspect = true;
            SetRect(icon.rectTransform, new Vector2(0, .5f), new Vector2(0, .5f),
                new Vector2(0, .5f), new Vector2(left, 0), new Vector2(size, size));
        }

        private static Text CreateText(Transform parent, string name, string value, int size, Color color, TextAnchor anchor)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            textObject.transform.SetParent(parent, false);
            Text text = textObject.GetComponent<Text>(); ConfigureText(text, size, color, anchor); text.text = value; text.raycastTarget = false;
            return text;
        }

        private static void ConfigureText(Text text, int size, Color color, TextAnchor anchor)
        {
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); text.fontSize = size; text.color = color; text.alignment = anchor;
        }

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            InputSystemUIInputModule module = new GameObject("EventSystem", typeof(EventSystem)).AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }

        private static void Stretch(RectTransform rect, float left, float bottom, float right, float top)
        {
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = new Vector2(left, bottom); rect.offsetMax = new Vector2(right, top);
        }

        private static void SetRect(RectTransform rect, Vector2 min, Vector2 max, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rect.anchorMin = min; rect.anchorMax = max; rect.pivot = pivot; rect.anchoredPosition = position; rect.sizeDelta = size;
        }
    }
}
