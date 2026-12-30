using System.Collections.Generic;
using System.Linq;
using ProjectLimitless.Battle;
using ProjectLimitless.Core;
using ProjectLimitless.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectLimitless.UI
{
    /// <summary>안전지역 NPC에서만 여는 편성 초안 화면입니다. 취소 시 저장된 명단·진형은 바뀌지 않습니다.</summary>
    public sealed class PartyManagementPresenter : MonoBehaviour
    {
        public static PartyManagementPresenter Instance { get; private set; }
        private readonly List<string> draft = new List<string>();
        private readonly Dictionary<string, FormationRow> rows = new Dictionary<string, FormationRow>();
        private readonly List<Button> focus = new List<Button>();
        private readonly Dictionary<string, Text> memberLabels = new Dictionary<string, Text>();
        private GameObject panel;
        private RectTransform content;
        private ScrollRect scroll;
        private Text summary, message;
        private readonly Dictionary<FormationSlot, (Image Frame, Image Portrait, Text Label)> previewSlots = new();
        private Button confirm, cancel;
        private InputAction closeAction;
        private Transform source;
        private bool warning;
        private GameObject previousFocus;
        public bool IsOpen => panel != null && panel.activeSelf;
        public bool IsWarningVisible => IsOpen && warning;
        public IReadOnlyList<string> DraftIds => draft;
        public string Summary => summary == null ? "" : summary.text;

        public static bool OpenAt(Transform safeAreaSource)
        {
            // 향후 캠프는 같은 진입점의 안전지역 정책을 확장합니다. 필드 단축키는 제공하지 않습니다.
            if (safeAreaSource == null) return false;
            if (!IsAllowedSource(safeAreaSource)) return false;
            if (Instance == null) new GameObject("PartyManagementSystem").AddComponent<PartyManagementPresenter>();
            return Instance.Open(safeAreaSource);
        }

        // 열기·유지·확정에 같은 안전지역 정책을 적용하여 허용 지역에서 화면이 닫히거나 확정이 막히지 않게 합니다.
        private static bool IsAllowedSource(Transform facility)
        {
            if (facility == null || facility.gameObject.scene.name != SceneManager.GetActiveScene().name) return false;
            string scene = facility.gameObject.scene.name;
            if (scene == "World_StarterVillage" || scene == "Field_03" || scene == "Arbel" || scene == "World_FrostwayVillage")
                return true;

            if (scene == ProjectLimitless.World.Chapter2Main20Flow.Field)
                return facility.GetComponent<ProjectLimitless.World.DeepCorePreparation>() is { IsPartyFacility: true };

            // F4 전체가 아니라 피난 이후에 열린 원정대 관리 표식에서만 편성을 허용합니다.
            var site = facility.GetComponent<ProjectLimitless.World.Main23Site>();
            return scene == ProjectLimitless.World.Chapter3Main26Flow.SceneId &&
                site != null && site.SiteKind == ProjectLimitless.World.Main23Site.Kind.F4Party && site.Available;
        }

        private void Awake()
        {
            Instance = this; CreateUi();
            closeAction = new InputAction("ClosePartyManagement", InputActionType.Button);
            closeAction.AddBinding("<Keyboard>/escape"); closeAction.AddBinding("<Gamepad>/buttonEast");
            closeAction.performed += _ => { if (IsOpen) Cancel(); };
        }
        private void OnEnable() => closeAction?.Enable();
        private void OnDisable() { closeAction?.Disable(); Close(); }
        private void OnDestroy() { Close(); closeAction?.Dispose(); if (Instance == this) Instance = null; }

        private bool Open(Transform safeAreaSource)
        {
            if (!WorldModalState.TryAcquire(this)) return false;
            source = safeAreaSource; warning = false;
            draft.Clear(); draft.AddRange(CompanionRosterService.ActivePartyCharacterIds);
            rows.Clear(); rows["player"] = CompanionRosterService.GetRow("player");
            foreach (CompanionDefinition member in CompanionCatalog.All.Where(x => CompanionRosterService.IsUnlocked(x.CharacterId)))
                rows[member.CharacterId] = CompanionRosterService.GetRow(member.CharacterId);
            BuildRows(); panel.SetActive(true); Refresh();
            PlayerController.SetMovementLocked(this, true); WorldExperienceHud.SetInteractionUiOpen(this, true);
            EventSystem.current?.SetSelectedGameObject(focus[0].gameObject);
            return true;
        }

        public void Close()
        {
            if (EventSystem.current?.currentSelectedGameObject != null
                && EventSystem.current.currentSelectedGameObject.transform.IsChildOf(transform)) EventSystem.current.SetSelectedGameObject(null);
            panel?.SetActive(false); warning = false; source = null;
            WorldModalState.Release(this); PlayerController.SetMovementLocked(this, false);
            WorldExperienceHud.SetInteractionUiOpen(this, false);
        }

        private void Update()
        {
            if (!IsOpen) return;
            // 허용 안전지역에서는 화면을 유지하고, source가 없는 Scene으로 이동하면 잠금도 해제합니다.
            if (!IsAllowedSource(source)) { Close(); return; }
            if (Keyboard.current?.tabKey.wasPressedThisFrame == true)
            {
                var usable = focus.Where(x => x.interactable).ToArray();
                int index = System.Array.FindIndex(usable, x => x.gameObject == EventSystem.current?.currentSelectedGameObject);
                int direction = Keyboard.current.shiftKey.isPressed ? -1 : 1;
                EventSystem.current?.SetSelectedGameObject(usable[(index + direction + usable.Length) % usable.Length].gameObject);
            }
            var selected = EventSystem.current?.currentSelectedGameObject;
            if (selected != null && selected != previousFocus && selected.transform.IsChildOf(content))
            {
                int index = selected.transform.GetSiblingIndex();
                if (content.childCount > 1) scroll.verticalNormalizedPosition = 1f - (float)index / (content.childCount - 1);
            }
            previousFocus = selected;
        }

        public void ToggleCompanion(string id)
        {
            if (!IsOpen || warning || !rows.ContainsKey(id) || id == "player") return;
            if (draft.Contains(id)) draft.Remove(id);
            else if (draft.Count < CompanionRosterService.SoloCompanionLimit) draft.Add(id);
            else { message.text = "동료는 최대 2명입니다. 먼저 선택한 동료를 해제해주세요."; return; }
            Refresh();
        }

        public void ToggleRow(string id)
        {
            if (!IsOpen || warning || !rows.ContainsKey(id)) return;
            rows[id] = rows[id] == FormationRow.Front ? FormationRow.Rear : FormationRow.Front;
            Refresh();
        }

        public void Confirm()
        {
            if (!IsOpen || !IsAllowedSource(source)) return;
            if (!warning && !CompanionRosterService.HasOffensiveRole(GameSessionData.SelectedJobId, draft))
            {
                warning = true; message.text = "공격 역할의 동료가 없습니다.\n전투 시간이 길어질 수 있습니다.";
                foreach (Button button in focus) button.interactable = button == confirm || button == cancel;
                confirm.GetComponentInChildren<Text>().text = "그래도 편성";
                cancel.GetComponentInChildren<Text>().text = "돌아가기";
                EventSystem.current?.SetSelectedGameObject(cancel.gameObject); return;
            }
            if (!CompanionRosterService.TrySetComposition(draft, rows)) { message.text = "편성 정보를 다시 확인해주세요."; return; }
            if (GameSaveService.CurrentSlotIndex > 0 && !GameSaveService.SaveCurrentSession())
            { message.text = "현재 편성은 적용되었지만 저장에 실패했습니다. 다시 확정해 저장을 시도해주세요."; return; }
            Close(); QuestHudPresenter.Notify("파티 편성을 적용했습니다.");
        }

        public void Cancel()
        {
            if (warning) { warning = false; Refresh(); EventSystem.current?.SetSelectedGameObject(confirm.gameObject); }
            else Close();
        }

        private readonly Dictionary<string, (Image selected, Image formation, Image front)> memberArt = new();

        private void Refresh()
        {
            summary.text = $"편성 미리보기   {draft.Count + 1}/3";
            RefreshFormationPreview();
            foreach (var pair in memberLabels)
            {
                var definition = CompanionCatalog.Find(pair.Key);
                bool player = pair.Key == "player";
                bool selected = player || draft.Contains(pair.Key);
                pair.Value.GetComponentInParent<ListButtonArt>()?.Mark(selected);
                var art = memberArt[pair.Key];
                art.selected.enabled = selected;
                bool front = rows[pair.Key] == FormationRow.Front;
                ApprovedPartView.Apply(art.formation, front ? "ArrowUp" : "ArrowDown");
                art.front.enabled = front;
                pair.Value.text = player ? "[고정] " + GameSessionData.PlayerName + " · Player · " + RowLabel(rows[pair.Key]) + BeastLabel(pair.Key)
                    : (draft.Contains(pair.Key) ? "[✓ 선택] " : "[미선택] ") + definition.DisplayName + " · "
                        + definition.JobName + " · " + definition.PathName + " · " + RowLabel(rows[pair.Key]) + BeastLabel(pair.Key);
            }
            foreach (Button button in focus) button.interactable = true;
            confirm.GetComponentInChildren<Text>().text = "편성 확정"; cancel.GetComponentInChildren<Text>().text = "취소";
            message.text = "동료 이름: 선택/해제    배치 버튼: 전열/후열\n확정 전 변경은 저장되지 않습니다. Tab·방향키 / 게임패드 이동·확인·취소";
        }
        private void RefreshFormationPreview()
        {
            var members = new[] { PartyResourceService.PlayerCharacterId }.Concat(draft);
            var occupants = members.ToDictionary(id => CompanionRosterService.GetSlot(id, draft, member => rows[member]));
            foreach (var (slot, preview) in previewSlots)
            {
                bool occupied = occupants.TryGetValue(slot, out string id);
                preview.Frame.color = occupied ? new Color(.32f, .47f, .64f) : new Color(.13f, .17f, .24f);
                preview.Portrait.sprite = occupied ? ResolvePortrait(id) : null;
                preview.Portrait.enabled = preview.Portrait.sprite != null;
                preview.Label.text = !occupied ? "빈 슬롯" :
                    id == PartyResourceService.PlayerCharacterId ? GameSessionData.PlayerName : CompanionCatalog.Find(id).DisplayName;
                preview.Label.color = occupied ? Color.white : new Color(.81f, .85f, .91f);
            }
        }

        private static Sprite ResolvePortrait(string id)
        {
            if (id == PartyResourceService.PlayerCharacterId)
            {
                var appearance = PlayerAppearanceCatalog.Resolve(GameSessionData.SelectedAppearanceId);
                return appearance?.frames[4] ?? FindAnyObjectByType<PlayerVisualController>()?.ActiveDefaultSprite;
            }

            return DialoguePortraitCatalog.GetPortrait(id)
                ?? (id == CompanionRosterService.SerinId ? Resources.Load<Sprite>("Chapter2/Serin_Portrait") : null)
                ?? (id == "companion_haren" ? DialoguePortraitCatalog.GetPortrait("story_haren") : null);
        }

        private void CreateFormationPreview(RectTransform board)
        {
            // 화면 크기에 맞춘 동일 비율의 미니어처입니다. 열 기준점과 중간 슬롯의 엇갈림을 함께 투영합니다.
            const float scale = .62f;
            float front = BattleFormationLayout.Anchor(BattleSide.Allies, FormationRow.Front).x;
            float rear = BattleFormationLayout.Anchor(BattleSide.Allies, FormationRow.Rear).x;
            float centerX = (front + rear) * .5f * BattleFormationLayout.FieldWidth;
            float centerY = BattleFormationLayout.Offset(BattleSide.Allies, new FormationSlot(FormationRow.Front, 1)).y;
            foreach (FormationRow row in new[] { FormationRow.Front, FormationRow.Rear })
            {
                float columnX = BattleFormationLayout.Anchor(BattleSide.Allies, row).x * BattleFormationLayout.FieldWidth;
                var heading = MakeText(board, RowLabel(row), 18);
                heading.alignment = TextAnchor.MiddleCenter;
                PlacePreview(heading.rectTransform, new Vector2((columnX - centerX) * scale, 102f), new Vector2(110f, 24f));
                for (int index = 0; index < 3; index++)
                {
                    var slot = new FormationSlot(row, index);
                    Vector2 offset = BattleFormationLayout.Offset(BattleSide.Allies, slot);
                    Vector2 position = new Vector2(columnX + offset.x - centerX, offset.y - centerY) * scale;
                    var frame = new GameObject($"{row}Slot{index + 1}", typeof(Image)).GetComponent<Image>();
                    frame.transform.SetParent(board, false);
                    frame.raycastTarget = false;
                    ListButtonArt.Surface(frame, "SkillListV2/Slot_Normal");
                    PlacePreview(frame.rectTransform, position, new Vector2(83f, 49f));

                    var portrait = new GameObject("Portrait", typeof(Image)).GetComponent<Image>();
                    portrait.transform.SetParent(frame.transform, false);
                    portrait.preserveAspect = true;
                    portrait.raycastTarget = false;
                    Rect(portrait.rectTransform, .12f, .28f, .88f, .98f);
                    var label = MakeText(frame.transform, "빈 슬롯", 14);
                    label.alignment = TextAnchor.MiddleCenter;
                    label.resizeTextForBestFit = true;
                    label.resizeTextMinSize = 11;
                    label.resizeTextMaxSize = 14;
                    Rect(label.rectTransform, .03f, 0f, .97f, .31f);
                    previewSlots.Add(slot, (frame, portrait, label));
                }
            }
        }

        private static void PlacePreview(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = Vector2.one * .5f;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }

        private static string RowLabel(FormationRow row) => row == FormationRow.Front ? "전열" : "후열";
        private static string BeastLabel(string characterId) => BeastCompanionService.IsSharpshooter(characterId)
            ? " · 야수 " + BeastCompanionCatalog.Get(BeastCompanionService.GetEquippedId(characterId)).DisplayName : string.Empty;

        private void BuildRows()
        {
            foreach (Transform child in content) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
            focus.Clear(); memberLabels.Clear(); memberArt.Clear();
            AddMember("player");
            foreach (CompanionDefinition definition in CompanionCatalog.All.Where(x => CompanionRosterService.IsUnlocked(x.CharacterId))) AddMember(definition.CharacterId);
            focus.Add(confirm); focus.Add(cancel);
        }

        private void AddMember(string id)
        {
            Button select = MakeButton(content, id, "", () => { if (id == "player") ToggleRow(id); else ToggleCompanion(id); });
            ListButtonArt.Bind(select, "SharedBagBankUI/BagRowScroll");
            select.gameObject.AddComponent<LayoutElement>().preferredHeight = 60;
            memberLabels[id] = select.GetComponentInChildren<Text>(); focus.Add(select);
            Sprite portrait = ResolvePortrait(id);
            if (portrait != null)
            {
                ApprovedPartView.Add(select.transform, "PortraitFrame", new Vector2(.06f,.5f), new Vector2(54,54), Vector2.zero);
                var imageObject = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
                imageObject.transform.SetParent(select.transform, false);
                Image image = imageObject.GetComponent<Image>(); image.sprite = portrait; image.preserveAspect = true; image.raycastTarget = false;
                Rect(image.rectTransform,0,0,.12f,1); Rect(memberLabels[id].rectTransform,.13f,0,.99f,1);
            }
            if (PartyResourceService.TryGet(id, out var resources))
            {
                AddResourceBar(select.transform, "HP", -8, resources.CurrentHp, resources.MaxHp);
                AddResourceBar(select.transform, "MP", -18, resources.CurrentMp, resources.MaxMp);
            }
            var right = new Vector2(1,.5f);
            var chip = ApprovedPartView.Add(select.transform, "StatusChip", right, new Vector2(36,28), new Vector2(-22,0));
            var check = ApprovedPartView.Add(chip.transform, "Check", new Vector2(.5f,.5f), new Vector2(20,20), Vector2.zero);
            memberLabels[id].rectTransform.anchorMax = new Vector2(.88f,1);
            Button row = MakeButton(content, id + "_Row", "↔ 전열 / 후열 변경", () => ToggleRow(id));
            SharedBagBankStyle.ApplyButton(row, "PrimaryButton");
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 40; focus.Add(row);
            var direction = ApprovedPartView.Add(row.transform, "ArrowUp", right, new Vector2(24,24), new Vector2(-26,0));
            var front = ApprovedPartView.Add(row.transform, "Front", new Vector2(0,.5f), new Vector2(24,24), new Vector2(24,0));
            memberArt[id] = (check, direction, front);
        }

        // 자원 서비스에 값이 있는 캐릭터만 실제 HP와 MP 비율을 표시합니다.
        private static void AddResourceBar(Transform parent, string resource, float offset, int current, int maximum)
        {
            if (maximum <= 0) return;
            var center = new Vector2(.5f,.5f);
            var track = ApprovedPartView.Add(parent, resource + "Track", new Vector2(.77f,.5f), new Vector2(68,8), new Vector2(0,offset));
            var fill = ApprovedPartView.Add(track.transform, resource + "Fill", center, new Vector2(68,8), Vector2.zero);
            if (fill.sprite == null) return;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            fill.fillAmount = Mathf.Clamp01((float)current / maximum);
        }

        private void CreateUi()
        {
            if (EventSystem.current == null)
                new GameObject("EventSystem", typeof(EventSystem)).AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
            var canvasObject = new GameObject("PartyCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.GetComponent<Canvas>().sortingOrder = 22;
            var scaler = canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280,720); scaler.matchWidthOrHeight = .5f;
            panel = new GameObject("PartyPanel", typeof(RectTransform), typeof(Image)); panel.transform.SetParent(canvasObject.transform, false);
            panel.GetComponent<Image>().color = new Color(.055f,.065f,.09f,.98f);
            SharedBagBankStyle.ApplyPanel(panel.GetComponent<Image>());
            Rect(panel.GetComponent<RectTransform>(), .07f,.07f,.93f,.93f);
            Text title = MakeText(panel.transform, "파티 편성", 32); Rect(title.rectTransform,.03f,.87f,.97f,.98f);
            var slot = ApprovedPartView.Add(panel.transform, "PartySlot", new Vector2(.19f,.65f), Vector2.zero, Vector2.zero);
            Rect(slot.rectTransform,.025f,.32f,.365f,.85f);
            CreateFormationPreview(slot.rectTransform);
            summary = MakeText(panel.transform, "", 18);
            summary.alignment = TextAnchor.MiddleCenter;
            Rect(summary.rectTransform,.03f,.325f,.36f,.39f);
            message = MakeText(panel.transform, "", 20); Rect(message.rectTransform,.03f,.12f,.97f,.3f);
            var root = new GameObject("RosterScroll", typeof(RectTransform), typeof(ScrollRect)); root.transform.SetParent(panel.transform,false);
            Rect(root.GetComponent<RectTransform>(),.38f,.32f,.97f,.85f); scroll = root.GetComponent<ScrollRect>();
            var roster = ApprovedPartView.Add(root.transform, "RosterPanel", new Vector2(.5f,.5f), Vector2.zero, Vector2.zero);
            Rect(roster.rectTransform,0,0,1,1);
            var viewport = new GameObject("Viewport", typeof(RectTransform),typeof(Image),typeof(Mask)); viewport.transform.SetParent(root.transform,false);
            Rect(viewport.GetComponent<RectTransform>(),0,0,1,1); viewport.GetComponent<Image>().color = new Color(.1f,.12f,.16f);
            viewport.GetComponent<Mask>().showMaskGraphic = false;
            var list = new GameObject("Content",typeof(RectTransform),typeof(VerticalLayoutGroup),typeof(ContentSizeFitter)); list.transform.SetParent(viewport.transform,false);
            content = list.GetComponent<RectTransform>(); content.anchorMin = new Vector2(0,1); content.anchorMax = Vector2.one;
            content.pivot = new Vector2(.5f,1); content.sizeDelta = Vector2.zero;
            var layout = list.GetComponent<VerticalLayoutGroup>(); layout.spacing = 6; layout.padding = new RectOffset(8,8,8,8);
            layout.childControlHeight = true; layout.childForceExpandHeight = false; layout.childControlWidth = true;
            list.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.viewport = viewport.GetComponent<RectTransform>(); scroll.content = content; scroll.horizontal = false; scroll.scrollSensitivity = 28;
            confirm = MakeButton(panel.transform,"Confirm","편성 확정",Confirm); Rect(confirm.GetComponent<RectTransform>(),.53f,.025f,.74f,.11f);
            cancel = MakeButton(panel.transform,"Cancel","취소",Cancel); Rect(cancel.GetComponent<RectTransform>(),.76f,.025f,.97f,.11f);
            SharedBagBankStyle.ApplyButton(confirm, "PrimaryButton");
            SharedBagBankStyle.ApplyButton(cancel, "PrimaryButton", "CloseButton_Normal");
            panel.SetActive(false);
        }

        private static Text MakeText(Transform parent, string value, int size)
        {
            var go = new GameObject("Label",typeof(RectTransform),typeof(Text)); go.transform.SetParent(parent,false);
            var text = go.GetComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size; text.color = Color.white; text.text = value; text.raycastTarget = false;
            return text;
        }
        private static Button MakeButton(Transform parent, string name, string value, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(name,typeof(RectTransform),typeof(Image),typeof(Button)); go.transform.SetParent(parent,false);
            go.GetComponent<Image>().color = new Color(.18f,.22f,.29f);
            Text text = MakeText(go.transform,value,22); text.alignment = TextAnchor.MiddleCenter; Rect(text.rectTransform,.01f,0,.99f,1);
            Button button = go.GetComponent<Button>(); button.onClick.AddListener(action);
            ColorBlock colors = button.colors; colors.selectedColor = new Color(1f,.8f,.35f); colors.highlightedColor = colors.selectedColor; button.colors = colors;
            return button;
        }
        private static void Rect(RectTransform rect, float left,float bottom,float right,float top)
        { rect.anchorMin = new Vector2(left,bottom); rect.anchorMax = new Vector2(right,top); rect.offsetMin = rect.offsetMax = Vector2.zero; }
    }
}
