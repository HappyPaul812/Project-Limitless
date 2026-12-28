using System;
using System.Collections.Generic;
using System.Linq;
using ProjectLimitless.Battle;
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
    /// <summary>전투 밖의 무료 스킬 장착 화면입니다. 6칸과 보관함을 분리하고 저장 실패를 알립니다.</summary>
    public sealed class SkillManagementPresenter : MonoBehaviour
    {
        public static SkillManagementPresenter Instance { get; private set; }
        private const string Art = "SkillListV2/";
        private GameObject panel;
        private Text shopDetail, managementDetail;
        private ScrollRect shopDetailScroll;
        private Button shopDetailFocus;
        private ScrollRect detailScroll;
        private Button detailFocus;
        private readonly List<Image> managementDecorations = new();
        private Scrollbar libraryScrollbar;
        private Button closeButton;
        private string lastDetailSkill;
        private RectTransform libraryContent;
        private ScrollRect libraryScroll;
        private Text detail;
        private Button openButton, shopButton, equipButton, removeButton;
        private Text title, notice, libraryTitle;
        private bool shopping;
        private string pendingPurchase;
        private readonly List<Button> focus = new List<Button>();
        private readonly List<Button> slotButtons = new List<Button>();
        private readonly List<Button> libraryButtons = new List<Button>();
        private readonly List<Button> characterButtons = new List<Button>();
        private InputAction toggle, shopToggle;
        private string characterId;
        private JobDefinition job;
        private string selectedSkillId;
        private int selectedSlot;
        private Text slotHeading;
        public bool IsOpen => panel != null && panel.activeSelf;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!IsWorldScene(scene.name)) return;
            if (Instance == null) new GameObject("SkillManagementSystem").AddComponent<SkillManagementPresenter>();
        }
        private static bool IsWorldScene(string scene) => scene.StartsWith("World_", StringComparison.Ordinal)
            || scene.StartsWith("Field_", StringComparison.Ordinal) || scene.StartsWith("Dungeon_", StringComparison.Ordinal) || scene == "Arbel";
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            CreateUi();
            toggle = new InputAction("ToggleSkillManagement", InputActionType.Button, "<Keyboard>/k");
            // 패드 South는 NPC 상호작용과 공용이므로 열기에는 아직 사용되지 않는 Menu/Start를 별도로 씁니다.
            toggle.AddBinding("<Gamepad>/start");
            toggle.performed += _ => { if (IsOpen) Close(); else Open(); };
            shopToggle = new InputAction("ToggleChapter3SkillShop", InputActionType.Button, "<Keyboard>/j");
            shopToggle.AddBinding("<Gamepad>/rightShoulder");
            shopToggle.performed += _ =>
            {
                if (IsOpen && shopping) Close();
                else if (!IsOpen && ShowStandaloneShop) OpenShop();
            };
        }
        private void OnEnable() { toggle?.Enable(); shopToggle?.Enable(); }
        private void OnDisable() { toggle?.Disable(); shopToggle?.Disable(); Release(); }
        private void OnDestroy() { toggle?.Dispose(); shopToggle?.Dispose(); Release(); if (Instance == this) Instance = null; }
        private static bool ShowStandaloneShop => Chapter3Main27Flow.EndingComplete &&
            SceneManager.GetActiveScene().name != Chapter3Main23Flow.Village && Chapter3SkillShop.IsAvailable;
        private void Update()
        {
            // 월드 메뉴에서 같은 기능으로 진입할 수 있으므로 기존 중복 바로가기만 숨깁니다.
            bool shortcutVisible = !WorldHudMenuPresenter.IsInstalled;
            if (openButton.gameObject.activeSelf != shortcutVisible) openButton.gameObject.SetActive(shortcutVisible);
            openButton.interactable = !PlayerController.IsMovementLocked && !WorldModalState.IsOpen;
            shopButton.gameObject.SetActive(ShowStandaloneShop);
            shopButton.interactable = openButton.interactable;
            if (!IsOpen) return;
            if ((Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                || (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame)) { Close(); return; }
            if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
            {
                int current = focus.FindIndex(button => button.gameObject == EventSystem.current?.currentSelectedGameObject);
                int direction = Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed ? -1 : 1;
                if (focus.Count > 0) focus[(current + direction + focus.Count) % focus.Count].Select();
            }
            if (shopping)
            {
                int index = libraryButtons.FindIndex(button => button.gameObject == EventSystem.current?.currentSelectedGameObject);
                if (index >= 0 && libraryContent.rect.height > libraryScroll.viewport.rect.height)
                {
                    float rowTop = index * 58f;
                    float top = libraryContent.anchoredPosition.y;
                    float height = libraryScroll.viewport.rect.height;
                    if (rowTop < top) libraryContent.anchoredPosition = new Vector2(0, rowTop);
                    else if (rowTop + 54f > top + height)
                        libraryContent.anchoredPosition = new Vector2(0, rowTop + 54f - height);
                }
            }
            Button focusedDetail = shopping ? shopDetailFocus : detailFocus;
            if (EventSystem.current?.currentSelectedGameObject == focusedDetail.gameObject)
            {
                var keyboard = Keyboard.current;
                var pad = Gamepad.current;
                float direction = (keyboard?.upArrowKey.wasPressedThisFrame == true || pad?.dpad.up.wasPressedThisFrame == true) ? 1f
                    : (keyboard?.downArrowKey.wasPressedThisFrame == true || pad?.dpad.down.wasPressedThisFrame == true) ? -1f : 0f;
                if (direction != 0f)
                {
                    var scroll = shopping ? shopDetailScroll : detailScroll;
                    scroll.verticalNormalizedPosition = Mathf.Clamp01(scroll.verticalNormalizedPosition + direction * .15f);
                }
            }
        }
        public void Open() => OpenPanel(false);
        public void OpenShop() { if (Chapter3SkillShop.IsAvailable) OpenPanel(true); }
        private void OpenPanel(bool shop)
        {
            if (!IsWorldScene(SceneManager.GetActiveScene().name) || PlayerController.IsMovementLocked || !WorldModalState.TryAcquire(this)) return;
            shopping = shop;
            ApplyMode();
            pendingPurchase = null;
            title.text = shop ? "스킬 상점" : "스킬 관리 · 무료 (K / 패드 메뉴)";
            libraryTitle.text = shop ? "직업 상품 (상하 스크롤)" : "습득 스킬 보관함 (상하 스크롤)";
            equipButton.GetComponentInChildren<Text>().text = shop ? "구매 / 강화 선택" : "선택 슬롯에 장착";
            removeButton.GetComponentInChildren<Text>().text = shop ? "구매 선택 취소" : "선택 슬롯 해제";
            characterId = PartyResourceService.PlayerCharacterId;
            job = FindJob(GameSessionData.SelectedJobId);
            selectedSlot = 0; selectedSkillId = null;
            panel.SetActive(true);
            PlayerController.SetMovementLocked(this, true);
            WorldExperienceHud.SetInteractionUiOpen(this, true);
            BuildCharacters();
            Refresh();
            slotButtons[0].Select();
        }
        public void Close()
        {
            if (EventSystem.current?.currentSelectedGameObject != null && EventSystem.current.currentSelectedGameObject.transform.IsChildOf(transform))
                EventSystem.current.SetSelectedGameObject(null);
            panel?.SetActive(false); Release();
            // 월드로 돌아갈 때 UI 선택을 남기지 않아 패드 상호작용(South)이 메뉴를 다시 열지 않게 합니다.
        }
        private void Release()
        {
            PlayerController.SetMovementLocked(this, false);
            WorldExperienceHud.SetInteractionUiOpen(this, false);
            WorldModalState.Release(this);
        }
        private static JobDefinition FindJob(string id) => Resources.LoadAll<JobDefinition>("JobDefinitions").FirstOrDefault(value => value.JobId == id);
        private void ChooseCharacter(string id, string jobId)
        {
            pendingPurchase = null; characterId = id; job = FindJob(jobId); selectedSkillId = null; selectedSlot = 0; Refresh();
            if (shopping) slotButtons[0].Select();
            else characterButtons.Find(button => button.name == (id == PartyResourceService.PlayerCharacterId ? "Player" : id))?.Select();
        }
        // 화면 생성 이후 같은 지도에서 새 동료가 합류할 수 있어 열 때마다 최신 해금 명단을 다시 읽습니다.
        private void BuildCharacters()
        {
            foreach (Button old in characterButtons) { focus.Remove(old); old.gameObject.SetActive(false); Destroy(old.gameObject); }
            characterButtons.Clear();
            Button player = ButtonAt(panel.transform, "Player", "주인공", new Vector2(24, -100), new Vector2(145, 38));
            {
                var appearance = PlayerAppearanceCatalog.ForCombination(GameSessionData.SelectedPlayerVisual,
                    GameSessionData.SelectedPlayerPathId, GameSessionData.SelectedJobId);
                StyleCharacter(player, appearance?.frames?.FirstOrDefault());
            }
            player.onClick.AddListener(() => ChooseCharacter(PartyResourceService.PlayerCharacterId, GameSessionData.SelectedJobId)); characterButtons.Add(player);
            int memberIndex = 1;
            foreach (CompanionDefinition member in CompanionCatalog.All.Where(value => CompanionRosterService.IsUnlocked(value.CharacterId)))
            {
                Button memberButton = ButtonAt(panel.transform, member.CharacterId, member.DisplayName, new Vector2(24 + memberIndex++ * 154, -100), new Vector2(145, 38));
                StyleCharacter(memberButton, DialoguePortraitCatalog.GetPortrait(member.CharacterId)
                    ?? (member.CharacterId == "companion_haren" ? DialoguePortraitCatalog.GetPortrait("story_haren") : null));
                string id = member.CharacterId, jobId = member.JobId; memberButton.onClick.AddListener(() => ChooseCharacter(id, jobId)); characterButtons.Add(memberButton);
            }
            focus.InsertRange(0, characterButtons);
        }
        private void Refresh()
        {
            IReadOnlyList<BattleSkillDefinition> skills = SkillLoadoutService.GetLibrary(characterId, job);
            IReadOnlyList<string> slots = SkillLoadoutService.GetSlots(characterId, job);
            slotHeading.text = $"장착 슬롯 1~6 (선택: {selectedSlot + 1})";
            for (int i = 0; i < slotButtons.Count; i++)
            {
                var skill = skills.FirstOrDefault(value => value.Id == slots[i]);
                if (!shopping)
                {
                    var slot = slotButtons[i];
                    slot.GetComponent<ListButtonArt>().Mark(i == selectedSlot);
                    SetFramedIcon(slot.transform, "SlotIcon", "Icon_Frame", LoadIcon(skill), 12, 32);
                    SetTag(slot.transform, "Empty", "Status_Empty", skill == null, null);
                }
                slotButtons[i].GetComponentInChildren<Text>().text = $"{i + 1}. {skill?.DisplayName ?? "비어 있음"}";
            }
            foreach (var button in characterButtons)
                    button.GetComponent<ListButtonArt>().Mark(button.name == (characterId == PartyResourceService.PlayerCharacterId ? "Player" : characterId));
            // 이전 행은 즉시 비활성화하고 파괴 예약합니다. 같은 프레임의 레이아웃 중복을 방지합니다.
            foreach (Transform child in libraryContent) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
            foreach (Button old in libraryButtons) focus.Remove(old);
            libraryButtons.Clear();
            var offers = shopping ? Chapter3SkillCatalog.ForJob(job, Chapter3SkillCatalog.Chapter4OffersUnlocked) : Array.Empty<Chapter3SkillOffer>();
            var displayed = shopping ? offers.Select(x => x.Skill) : skills;
            foreach (BattleSkillDefinition skill in displayed)
            {
                bool owned = skills.Any(x => x.Id == skill.Id);
                string status = shopping ? owned ? "보유" : offers.First(x => x.Skill.Id == skill.Id).Price + "T"
                    : slots.Contains(skill.Id) ? "장착 중" : "보관함";
                Button row = ButtonAt(libraryContent, "Library_" + skill.Id, skill.DisplayName + " · " + status, Vector2.zero, new Vector2(500, 54));
                LayoutElement layout = row.gameObject.AddComponent<LayoutElement>(); layout.preferredHeight = 54; layout.minHeight = 54;
                string captured = skill.Id;
                row.onClick.AddListener(() => ChooseSkill(captured));
                if (shopping)
                {
                    var art = ListButtonArt.Bind(row, "EquipmentIntegrated/ItemRow");
                    art.Mark(captured == selectedSkillId);
                    art.Focused = () =>
                    {
                        ChooseSkill(captured);
                        ListButtonArt.Reveal(libraryScroll, (RectTransform)row.transform);
                    };
                    SetFramedIcon(row.transform, "ShopIcon", "Icon_Frame", LoadIcon(skill), 10, 34);
                    FormatLabel(row, 54, 12);
                }
                else
                {
                    var art = ListButtonArt.Bind(row, Art + "LibraryRow");
                    art.Mark(captured == selectedSkillId);
                    art.Focused = () =>
                    {
                        ChooseSkill(captured);
                        ListButtonArt.Reveal(libraryScroll, (RectTransform)row.transform);
                    };
                    SetFramedIcon(row.transform, "SkillIcon", "Icon_Frame", LoadIcon(skill), 12, 34);
                    FormatLabel(row, 57, 160);
                    row.GetComponentInChildren<Text>().text = skill.DisplayName;
                    SetTag(row.transform, "Status", slots.Contains(skill.Id) ? "Status_Equipped" : "Status_Stored", true, status);
                    string grade = skill.DisplayName.EndsWith(" III", StringComparison.Ordinal) ? "III" :
                        skill.DisplayName.EndsWith(" II", StringComparison.Ordinal) ? "II" : null;
                    if (grade != null)
                        SetTag(row.transform, "Grade", "Grade_Badge", true, grade, 112, 52);
                }
                libraryButtons.Add(row); focus.Add(row);
            }
            Canvas.ForceUpdateCanvases();
            libraryScroll.StopMovement();
            libraryScroll.verticalNormalizedPosition = 1f;
            ShowDetail();
        }
        private void ChooseSkill(string id)
        {
            if (selectedSkillId != id) pendingPurchase = null;
            selectedSkillId = id;
            foreach (var row in libraryButtons)
                    row.GetComponent<ListButtonArt>().Mark(row.name == "Library_" + id);
            ShowDetail();
        }

        private void ShowDetail()
        {
            if (shopping)
            {
                notice.text = $"잔액 {EconomyService.GetCurrency()}T · 구매는 선택한 캐릭터에게 저장됩니다.";
                var offer = Chapter3SkillCatalog.ForJob(job, Chapter3SkillCatalog.Chapter4OffersUnlocked).FirstOrDefault(x => x.Skill.Id == selectedSkillId);
                var before = BattleSkillCatalog.GetSkills(job).Concat(
                    Chapter3SkillCatalog.ForJob(job).Select(item => item.Skill)).FirstOrDefault(x => x.Id == offer?.Replaces);
                detail.text = offer == null ? "오른쪽 목록에서 상품을 선택하세요." :
                    $"{offer.Skill.DisplayName} · {offer.Price}T\n{offer.Skill.Description}\nMP {offer.Skill.MpCost} · 재사용 {offer.Skill.CooldownTurns}턴 · {offer.Skill.TargetDescription}" +
                    (before == null ? "" : $"\n강화 전: {before.DisplayName} · {before.EffectDescription}");
                if (pendingPurchase != null) detail.text += "\n구매 / 강화 버튼을 다시 눌러 확정하세요.";
                if (lastDetailSkill != selectedSkillId)
                {
                    lastDetailSkill = selectedSkillId;
                    Canvas.ForceUpdateCanvases();
                    shopDetailScroll.StopMovement();
                    shopDetailScroll.verticalNormalizedPosition = 1f;
                }
                return;
            }
            notice.text = "장착·해제는 현재 캐릭터 슬롯에 자동 저장됩니다.";
            BattleSkillDefinition skill = SkillLoadoutService.GetLibrary(characterId, job).FirstOrDefault(value => value.Id == selectedSkillId);
            detail.text = skill == null ? "왼쪽 슬롯을 선택한 뒤 보관함 스킬을 골라 장착하세요.\n해제는 선택한 슬롯을 비웁니다."
                : $"{skill.DisplayName}\n{skill.Description}\nMP {skill.MpCost} · 재사용 {skill.CooldownTurns}턴\n{skill.TargetDescription}";
            if (lastDetailSkill != selectedSkillId)
            {
                lastDetailSkill = selectedSkillId;
                Canvas.ForceUpdateCanvases();
                detailScroll.StopMovement();
                detailScroll.verticalNormalizedPosition = 1f;
            }
        }
        private void Equip()
        {
            if (string.IsNullOrEmpty(selectedSkillId)) return;
            if (shopping)
            {
                if (pendingPurchase != selectedSkillId)
                {
                    pendingPurchase = selectedSkillId;
                    ShowDetail();
                    return;
                }
                pendingPurchase = null;
                var result = SkillLoadoutService.TryPurchase(characterId, job, selectedSkillId, this);
                Refresh();
                detail.text = result switch
                {
                    SkillPurchaseResult.Success => "구매했습니다. 새 상품은 보관함에서 무료로 장착할 수 있습니다.",
                    SkillPurchaseResult.Owned => "이미 보유한 상품입니다.",
                    SkillPurchaseResult.InsufficientFunds => "탈렌트가 부족합니다.",
                    SkillPurchaseResult.SaveFailed => "저장에 실패했습니다. 잔액과 보유 스킬은 유지됩니다.",
                    _ => "현재 이 상품을 구매할 수 없습니다."
                };
                equipButton.Select();
                return;
            }
            if (SkillLoadoutService.TrySetSlot(characterId, job, selectedSlot, selectedSkillId, this)) { Refresh(); slotButtons[selectedSlot].Select(); }
            else detail.text = "장착을 변경하지 못했습니다. 전투·다른 창의 잠금 또는 저장 상태를 확인해주세요. 이전 구성은 유지됩니다.";
        }
        private void Unequip()
        {
            if (shopping) { pendingPurchase = null; ShowDetail(); return; }
            if (SkillLoadoutService.TrySetSlot(characterId, job, selectedSlot, null, this)) { Refresh(); slotButtons[selectedSlot].Select(); }
            else detail.text = "장착을 해제하지 못했습니다. 전투·다른 창의 잠금 또는 저장 상태를 확인해주세요. 이전 구성은 유지됩니다.";
        }
        private void CreateUi()
        {
            if (EventSystem.current == null) new GameObject("EventSystem", typeof(EventSystem)).AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
            GameObject canvasObject = new GameObject("SkillManagementCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 22;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720); scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            openButton = ButtonAt(canvasObject.transform, "OpenSkillManagement", "스킬 관리 (K)", new Vector2(1080, -18), new Vector2(182, 42));
            openButton.GetComponent<RectTransform>().anchorMin = openButton.GetComponent<RectTransform>().anchorMax = new Vector2(1, 1);
            openButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(-200, -18);
            openButton.onClick.AddListener(Open);
            shopButton = ButtonAt(canvasObject.transform, "OpenChapter3SkillShop", "스킬 상점 (J / RB)", new Vector2(18, -70), new Vector2(182, 42));
            shopButton.onClick.AddListener(OpenShop);
            shopButton.gameObject.SetActive(false);
            panel = new GameObject("SkillManagementPanel", typeof(Image)); panel.transform.SetParent(canvasObject.transform, false);
            panel.GetComponent<Image>().color = new Color(.035f, .055f, .09f, .98f);
            RectTransform rect = panel.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(1040, 650);
            title = Label(panel.transform, "Title", "스킬 관리 · 무료 (K / 패드 메뉴)", new Vector2(24, -16), new Vector2(550, 36), 26);
            notice = Label(panel.transform, "SessionNotice", "장착·해제는 현재 캐릭터 슬롯에 자동 저장됩니다. 스킬 상점·구매·강화는 아직 제공하지 않습니다.", new Vector2(24, -54), new Vector2(990, 36), 17);
            slotHeading = Label(panel.transform, "SlotsTitle", "장착 슬롯 1~6", new Vector2(24, -148), new Vector2(445, 32), 21);
            for (int i = 0; i < 6; i++)
            {
                int captured = i;
                Button slot = ButtonAt(panel.transform, "Slot_" + (i + 1), "비어 있음", new Vector2(24 + (i % 2) * 224, -192 - (i / 2) * 64), new Vector2(215, 54));
                slot.onClick.AddListener(() =>
                {
                    selectedSlot = captured;
                    slotHeading.text = $"장착 슬롯 1~6 (선택: {captured + 1})";
                    if (!shopping)
                        for (int j = 0; j < slotButtons.Count; j++)
                            slotButtons[j].GetComponent<ListButtonArt>().Mark(j == selectedSlot);
                });
                slotButtons.Add(slot); focus.Add(slot);
            }
            libraryTitle = Label(panel.transform, "LibraryTitle", "습득 스킬 보관함 (상하 스크롤)", new Vector2(494, -148), new Vector2(522, 32), 21);
            GameObject scrollObject = new GameObject("LibraryScroll", typeof(Image), typeof(ScrollRect)); scrollObject.transform.SetParent(panel.transform, false);
            SetRect(scrollObject.GetComponent<RectTransform>(), new Vector2(494, -192), new Vector2(522, 340));
            scrollObject.GetComponent<Image>().color = new Color(.06f, .1f, .15f);
            GameObject viewport = new GameObject("Viewport", typeof(Image), typeof(Mask)); viewport.transform.SetParent(scrollObject.transform, false);
            Stretch(viewport.GetComponent<RectTransform>()); viewport.GetComponent<Mask>().showMaskGraphic = false;
            GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter)); content.transform.SetParent(viewport.transform, false);
            libraryContent = content.GetComponent<RectTransform>(); libraryContent.anchorMin = new Vector2(0, 1); libraryContent.anchorMax = Vector2.one; libraryContent.pivot = new Vector2(.5f, 1);
            libraryContent.sizeDelta = Vector2.zero;
            VerticalLayoutGroup group = content.GetComponent<VerticalLayoutGroup>(); group.spacing = 4; group.childControlHeight = true; group.childControlWidth = true;
            group.childForceExpandHeight = false; group.childForceExpandWidth = true; group.padding = new RectOffset(8, 8, 4, 4);
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            libraryScroll = scrollObject.GetComponent<ScrollRect>(); libraryScroll.viewport = viewport.GetComponent<RectTransform>(); libraryScroll.content = libraryContent;
            libraryScroll.horizontal = false; libraryScroll.movementType = ScrollRect.MovementType.Clamped;
            shopDetail = Label(panel.transform, "ShopDetails", "", new Vector2(39, -344), new Vector2(426, 199), 17);
            shopDetail.verticalOverflow = VerticalWrapMode.Truncate;
            var shopDetailFrame = ListButtonArt.Decorate(panel.transform, Art + "Panel_Detail");
            shopDetailFrame.name = "ShopDetailFrame";
            SetRect(shopDetailFrame.rectTransform, new Vector2(24, -330), new Vector2(464, 225));
            shopDetailFrame.transform.SetSiblingIndex(shopDetail.transform.GetSiblingIndex());
            shopDetailScroll = ListButtonArt.WrapText(shopDetail, Art);
            shopDetailFocus = shopDetailScroll.gameObject.AddComponent<Button>();
            shopDetailFocus.targetGraphic = shopDetailFrame;
            shopDetailFocus.navigation = new Navigation { mode = Navigation.Mode.None };
            AddPanel("Panel_Detail", new Vector2(24, -388), new Vector2(440, 148));
            managementDetail = Label(panel.transform, "Details", "", new Vector2(37, -399), new Vector2(414, 126), 18);
            detailScroll = ListButtonArt.WrapText(managementDetail, Art);
            detailFocus = detailScroll.gameObject.AddComponent<Button>();
            detailFocus.navigation = new Navigation { mode = Navigation.Mode.None };
            var border = ListButtonArt.Decorate(detailScroll.transform, Art + "LibraryRow_Focus");
            Stretch(border.rectTransform);
            border.transform.SetAsFirstSibling();
            detailFocus.targetGraphic = border;
            var detailColors = detailFocus.colors;
            detailColors.normalColor = detailColors.highlightedColor = Color.clear;
            detailFocus.colors = detailColors;
            AddPanel("Title_Plaque", new Vector2(12, -12), new Vector2(565, 43)).transform.SetAsFirstSibling();
            AddPanel("Divider", new Vector2(24, -143), new Vector2(990, 3));
            ListButtonArt.AddScrollbar(libraryScroll, Art, 2);
            libraryScrollbar = libraryScroll.verticalScrollbar;
            equipButton = ButtonAt(panel.transform, "Equip", "선택 슬롯에 장착", new Vector2(24, -556), new Vector2(280, 54)); equipButton.onClick.AddListener(Equip); focus.Add(equipButton);
            removeButton = ButtonAt(panel.transform, "Unequip", "선택 슬롯 해제", new Vector2(326, -556), new Vector2(280, 54)); removeButton.onClick.AddListener(Unequip); focus.Add(removeButton);
            closeButton = ButtonAt(panel.transform, "Close", "닫기 / Esc · B", new Vector2(718, -556), new Vector2(298, 54));
            closeButton.onClick.AddListener(Close); focus.Add(closeButton);
            var controls = Label(panel.transform, "Controls", "Tab / Shift+Tab · 방향키 / 패드 이동 · Enter / A 선택", new Vector2(24, -619), new Vector2(990, 25), 17);
            controls.raycastTarget = false;
            var shopControls = Label(panel.transform, "ShopControls",
                "마우스 클릭 실행 · Tab / Shift+Tab · 방향 / 패드 · Enter / A · 휠 · Esc / B",
                new Vector2(24, -619), new Vector2(990, 25), 17);
            shopControls.raycastTarget = false;
            panel.SetActive(false);
        }
        // 상점과 장착 화면이 프레임을 공유하므로 상점에서는 기존 색·입력·상세 영역으로 복귀합니다.
        private void ApplyMode()
        {
            bool manage = !shopping;
            lastDetailSkill = null;
            focus.Remove(detailFocus);
            focus.Remove(shopDetailFocus);
            focus.Insert(focus.IndexOf(equipButton), manage ? detailFocus : shopDetailFocus);
            foreach (var art in managementDecorations) art.gameObject.SetActive(manage);
            panel.transform.Find("Controls").gameObject.SetActive(manage);
            panel.transform.Find("ShopControls").gameObject.SetActive(shopping);
            detailScroll.gameObject.SetActive(manage);
            shopDetailScroll.gameObject.SetActive(shopping);
            detail = manage ? managementDetail : shopDetail;
            Image frame = panel.GetComponent<Image>();
            Image library = libraryScroll.GetComponent<Image>();
            ListButtonArt.Surface(frame, Art + "Panel_Outer");
            ListButtonArt.Surface(library, Art + "Panel_Library");
            panel.transform.Find("ShopDetailFrame").gameObject.SetActive(shopping);
            SetRect(library.rectTransform, manage ? new Vector2(494, -192) : new Vector2(506, -175),
                manage ? new Vector2(522, 340) : new Vector2(510, 376));
            SetRect(libraryTitle.rectTransform, manage ? new Vector2(494, -148) : new Vector2(506, -143), new Vector2(510, 32));
            libraryScroll.verticalScrollbar = libraryScrollbar;
            libraryScrollbar.gameObject.SetActive(true);
            StyleModeButton(equipButton, "Equip");
            StyleModeButton(removeButton, "Remove");
            StyleModeButton(closeButton, "Close");
            // 상점의 장착 슬롯은 조회용입니다. 상점 선택은 구매 대기 상태만 변경합니다.
            for (int i = 0; i < slotButtons.Count; i++)
            {
                Button slot = slotButtons[i];
                SetRect((RectTransform)slot.transform,
                    new Vector2(24 + (i % 2) * 224, manage ? -192 - (i / 2) * 64 : -175 - (i / 2) * 49),
                    new Vector2(215, manage ? 54 : 42));
                StyleModeButton(slot, "Slot");
                if (manage) FormatLabel(slot, 49, 10);
                else
                {
                    var text = slot.GetComponentInChildren<Text>();
                    text.alignment = TextAnchor.MiddleCenter;
                    Stretch(text.rectTransform);
                }
                foreach (string name in new[] { "SlotIcon", "Empty" })
                    if (slot.transform.Find(name) is Transform child) child.gameObject.SetActive(manage);
            }
        }

        private void StyleModeButton(Button button, string key)
        {
            if (!shopping)
            {
                var art = ListButtonArt.Bind(button, Art + key);
                art.enabled = true;
            }
            else
            {
                string skin = key == "Slot" ? Art + "Slot" : key == "Equip"
                    ? "EquipmentIntegrated/PrimaryAction" : "EquipmentIntegrated/SecondaryAction";
                ListButtonArt.Bind(button, skin).enabled = true;
            }
        }

        private Image AddPanel(string key, Vector2 pos, Vector2 size)
        {
            var image = ListButtonArt.Decorate(panel.transform, Art + key);
            image.type = Image.Type.Sliced;
            SetRect(image.rectTransform, pos, size);
            managementDecorations.Add(image);
            return image;
        }

        private static void StyleCharacter(Button button, Sprite sprite)
        {
            ListButtonArt.Bind(button, Art + "Character");
            SetFramedIcon(button.transform, "Portrait", "Portrait_Frame", sprite, 8, 29);
            FormatLabel(button, 43, 4);
        }

        private static Sprite LoadIcon(BattleSkillDefinition skill) =>
            string.IsNullOrEmpty(skill?.IconId) ? null : BattleUiIconCatalog.LoadSkillButtonIcon(skill.IconId);

        private static void FormatLabel(Button button, float left, float right)
        {
            var label = button.GetComponentInChildren<Text>();
            label.alignment = TextAnchor.MiddleLeft;
            label.rectTransform.offsetMin = new Vector2(left, 1);
            label.rectTransform.offsetMax = new Vector2(-right, -1);
        }

        private static void SetFramedIcon(Transform parent, string name, string frame, Sprite sprite, float left, float size)
        {
            var child = parent.Find(name);
            if (child == null)
            {
                var art = ListButtonArt.Decorate(parent, Art + frame);
                art.name = name;
                var rect = art.rectTransform;
                rect.anchorMin = rect.anchorMax = new Vector2(0, .5f);
                rect.pivot = new Vector2(0, .5f);
                rect.anchoredPosition = new Vector2(left, 0);
                rect.sizeDelta = Vector2.one * size;
                var icon = ListButtonArt.Decorate(rect, Art + frame);
                icon.preserveAspect = true;
                Stretch(icon.rectTransform);
                icon.rectTransform.offsetMin = Vector2.one * 3;
                icon.rectTransform.offsetMax = -Vector2.one * 3;
                child = rect;
            }
            child.gameObject.SetActive(sprite != null);
            child.GetChild(0).GetComponent<Image>().sprite = sprite;
        }

        private static void SetTag(Transform parent, string name, string sprite, bool shown, string caption,
            float right = 10, float width = 94)
        {
            var child = parent.Find(name);
            if (child == null)
            {
                var tag = ListButtonArt.Decorate(parent, Art + sprite);
                tag.name = name;
                var rect = tag.rectTransform;
                rect.anchorMin = rect.anchorMax = new Vector2(1, .5f); rect.pivot = new Vector2(1, .5f);
                rect.sizeDelta = new Vector2(caption == null ? 24 : width, 24);
                rect.anchoredPosition = new Vector2(-right, 0);
                tag.type = Image.Type.Sliced;
                if (caption != null)
                {
                    var text = Label(rect, "TagText", caption, Vector2.zero, rect.sizeDelta, 15);
                    Stretch(text.rectTransform);
                    text.alignment = TextAnchor.MiddleCenter;
                }
                child = rect;
            }
            child.gameObject.SetActive(shown);
        }

        private static void SetRect(RectTransform rect, Vector2 position, Vector2 size)
        { rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1); rect.anchoredPosition = position; rect.sizeDelta = size; }
        private static void Stretch(RectTransform rect) { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero; }
        private static Text Label(Transform parent, string name, string text, Vector2 position, Vector2 size, int fontSize)
        {
            GameObject obj = new GameObject(name, typeof(Text)); obj.transform.SetParent(parent, false); Text value = obj.GetComponent<Text>();
            value.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); value.fontSize = fontSize; value.text = text; value.color = Color.white;
            value.alignment = TextAnchor.UpperLeft; value.raycastTarget = false; SetRect(value.rectTransform, position, size); return value;
        }
        private static Button ButtonAt(Transform parent, string name, string label, Vector2 position, Vector2 size)
        {
            GameObject obj = new GameObject(name, typeof(Image), typeof(Button)); obj.transform.SetParent(parent, false);
            obj.GetComponent<Image>().color = new Color(.12f, .25f, .38f); SetRect(obj.GetComponent<RectTransform>(), position, size);
            Text text = Label(obj.transform, "Label", label, Vector2.zero, size, 19); text.alignment = TextAnchor.MiddleCenter; Stretch(text.rectTransform);
            return obj.GetComponent<Button>();
        }
    }
}
