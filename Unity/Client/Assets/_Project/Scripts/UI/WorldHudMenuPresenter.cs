using System;
using System.Text;
using System.Collections.Generic;
using ProjectLimitless.Battle;
using ProjectLimitless.Core;
using ProjectLimitless.NPC;
using ProjectLimitless.Player;
using ProjectLimitless.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace ProjectLimitless.UI
{
    /// <summary>월드 메뉴의 포커스와 이동 잠금을 관리하고 기존 Presenter로 연결합니다.</summary>
    public sealed class WorldHudMenuPresenter : MonoBehaviour
    {
        private static readonly Vector2 Center = Vector2.one * .5f;
        private static readonly Vector2 BottomRight = new Vector2(1, 0);
        private static readonly string[] Names = { "Quest", "Skill", "Equipment", "Bag", "Companion", "Help" };
        private static readonly string[] Labels = { "퀘스트", "스킬", "장비", "가방", "동료", "도움말" };
        private readonly Button[] items = new Button[6];
        private readonly Vector3[] corners = new Vector3[4];
        private readonly Rect[] protectedAreas = new Rect[5];
        private static readonly float[] TrayScales = { 1f, .94f, .88f, .82f, .76f };
        private RectTransform root, dock, tray, detail;
        private const int DockSortingOrder = 4;
        private const int DetailSortingOrder = 26;
        private Canvas menuCanvas;
        private CanvasGroup group;
        private Button toggle, back, detailOrigin;
        private Image arrow;
        private Text title, body, companionGuide;
        private WorldHelpView help;
        private Font font;
        private bool expanded;
        internal static bool IsInstalled => active != null;
        private static WorldHudMenuPresenter active;
        private InputAction toggleInput, cancelInput;
        private Action deferred;
        private GameObject previousFocus;
        private InteractionSystem interaction;
        private QuestNavigationPresenter navigation;
        private MainQuest10Interactable entrance;
        private SpriteRenderer[] stairs = Array.Empty<SpriteRenderer>();
        private readonly List<SpriteRenderer> npcSprites = new List<SpriteRenderer>();
        private readonly List<Rect> npcAreas = new List<Rect>();

        public static void EnsureOn(GameObject overlay, InteractionSystem interaction)
        {
            if (overlay.transform.Find("WorldHudMenu") != null) return;
            var go = new GameObject("WorldHudMenu", typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup), typeof(GraphicRaycaster));
            go.transform.SetParent(overlay.transform, false);
            go.AddComponent<WorldHudMenuPresenter>().interaction = interaction;
        }

        private void Awake()
        {
            if (EventSystem.current == null)
                new GameObject("EventSystem", typeof(EventSystem)).AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
            root = (RectTransform)transform;
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = root.offsetMax = Vector2.zero;
            menuCanvas = GetComponent<Canvas>();
            menuCanvas.overrideSorting = true;
            menuCanvas.sortingOrder = DockSortingOrder;
            group = GetComponent<CanvasGroup>();
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            dock = Place(root, "Dock", BottomRight, new Vector2(500, 130), new Vector2(-14, 0));
            dock.pivot = BottomRight;
            dock.anchoredPosition = new Vector2(-14, 0);
            // 안내와 겹쳐 트레이가 이동해도 열고 닫는 버튼은 같은 화면 위치를 유지합니다.
            toggle = MakeButton(root, "Toggle", "MenuToggle", BottomRight, new Vector2(150, 48), new Vector2(-89, 36));
            MakeText(toggle.transform, "메뉴", 19, Center, new Vector2(80, 40), Vector2.zero);
            MakeImage(Place(toggle.transform, "Icon", Center, new Vector2(28, 28), new Vector2(-50, 0)), "Symbol_menu");
            arrow = MakeImage(Place(toggle.transform, "Arrow", Center, new Vector2(26, 26), new Vector2(50, 0)), "Symbol_down");
            toggle.onClick.AddListener(RequestToggle);
            tray = Place(dock, "Tray", BottomRight, new Vector2(500, 66), new Vector2(-250, 97));
            MakeImage(tray, "WorldMenuBarFrame_Compact_v2").type = Image.Type.Sliced;
            for (int i = 0; i < items.Length; i++)
            {
                int index = i;
                var button = MakeButton(tray, Names[i], "MenuItem", Center, new Vector2(78, 58), new Vector2(-203 + 81 * i, 0));
                items[i] = button;
                MakeImage(Place(button.transform, "Icon", Center, new Vector2(32, 32), new Vector2(0, 11)), "Icon_" + Names[i]);
                MakeText(button.transform, Labels[i], 16, Center, new Vector2(76, 20), new Vector2(0, -17));
                button.onClick.AddListener(() => deferred = () => OpenItem(index));
            }
            Button[] selectable = items;
            for (int i = 0; i < selectable.Length; i++)
                selectable[i].navigation = new Navigation { mode = Navigation.Mode.Explicit,
                    selectOnLeft = selectable[(i + selectable.Length - 1) % selectable.Length],
                    selectOnRight = selectable[(i + 1) % selectable.Length], selectOnDown = toggle };
            toggle.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = items[0] };

            detail = Place(root, "Detail", Center, new Vector2(510, 355), Vector2.zero);
            var panel = detail.gameObject.AddComponent<Image>();
            panel.color = new Color(.045f, .073f, .12f);
            detail.gameObject.AddComponent<Outline>().effectColor = new Color(.82f, .66f, .25f);
            title = MakeText(detail, "", 24, Center, new Vector2(460, 35), new Vector2(0, 148));
            body = MakeText(detail, "", 18, Center, new Vector2(460, 250), Vector2.zero);
            body.alignment = TextAnchor.UpperLeft;
            back = MakeButton(detail, "Close", "MenuToggle", Center, new Vector2(134, 42), new Vector2(0, -149));
            MakeText(back.transform, "뒤로", 18, Center, new Vector2(110, 32), Vector2.zero);
            companionGuide = MakeText(detail, "뒤로 버튼: 클릭 · Enter · 패드 A  |  메뉴 복귀: Esc · 패드 B",
                12, Center, new Vector2(460, 16), new Vector2(0, -170));
            back.onClick.AddListener(() => deferred = Cancel);
            detail.gameObject.SetActive(false);
            help = WorldHelpView.Create(root, font, () => deferred = ReturnFromHelp);
            SetExpanded(false);
            // Tab과 오른쪽 스틱 누르기는 다른 월드 화면이 열려 있으면 기존 동작에 양보합니다.
            toggleInput = new InputAction("WorldMenuToggle", InputActionType.Button, "<Keyboard>/tab");
            toggleInput.AddBinding("<Gamepad>/rightStickPress");
            toggleInput.performed += _ => RequestToggle();
            cancelInput = new InputAction("WorldMenuCancel", InputActionType.Button, "<Keyboard>/escape");
            cancelInput.AddBinding("<Gamepad>/buttonEast");
            cancelInput.performed += _ => { if (expanded) deferred = Cancel; };
        }

        private void OnEnable()
        {
            active = this;
            toggleInput?.Enable();
            cancelInput?.Enable();
        }

        private void OnDisable()
        {
            if (active == this) active = null;
            toggleInput?.Disable();
            cancelInput?.Disable();
            deferred = null;
            if (expanded) Close();
        }

        private void OnDestroy() { toggleInput?.Dispose(); cancelInput?.Dispose(); }

        private void RequestToggle()
        {
            if (help != null && help.IsOpen) return;
            if (expanded || (!WorldModalState.IsOpen && !PlayerController.IsMovementLocked))
                deferred = Toggle;
        }

        private void LateUpdate()
        {
            // 확인 키가 기존 NPC 입력 콜백을 통과할 때까지 현재 메뉴가 모달을 소유합니다.
            Action action = deferred;
            deferred = null;
            action?.Invoke();
            bool visible = expanded || (!WorldModalState.IsOpen && !PlayerController.IsMovementLocked);
            group.alpha = visible ? 1f : 0f;
            group.interactable = group.blocksRaycasts = visible;
            if (expanded && EventSystem.current?.currentSelectedGameObject == null)
                (detail.gameObject.activeSelf ? back : items[0]).Select();
            if (expanded && !detail.gameObject.activeSelf && (help == null || !help.IsOpen)) PositionDock();
        }

        private void Toggle()
        {
            if (expanded) { Close(); return; }
            if (PlayerController.IsMovementLocked || !WorldModalState.TryAcquire(this, keepWorldGuidance: true)) return;
            previousFocus = EventSystem.current?.currentSelectedGameObject;
            npcSprites.Clear();
            foreach (var npc in FindObjectsByType<NpcController>())
            {
                var sprite = npc.GetComponentInChildren<SpriteRenderer>();
                if (sprite != null) npcSprites.Add(sprite);
            }
            PlayerController.SetMovementLocked(this, true);
            SetExpanded(true);
            items[0].Select();
        }

        private void SetExpanded(bool value)
        {
            expanded = value;
            tray.gameObject.SetActive(value);
            arrow.sprite = Load(value ? "Symbol_up" : "Symbol_down");
            if (!value)
            {
                dock.anchoredPosition = new Vector2(-14, 0);
                menuCanvas.sortingOrder = DockSortingOrder;
            }
        }

        private void Close()
        {
            if (help != null) help.gameObject.SetActive(false);
            detail.gameObject.SetActive(false);
            dock.gameObject.SetActive(true);
            toggle.gameObject.SetActive(true);
            SetExpanded(false);
            WorldModalState.Release(this);
            PlayerController.SetMovementLocked(this, false);
            EventSystem.current?.SetSelectedGameObject(previousFocus != null && previousFocus.activeInHierarchy ? previousFocus : null);
            previousFocus = null;
        }

        private void Cancel()
        {
            if (help != null && help.IsOpen) { help.Back(); return; }
            if (!detail.gameObject.activeSelf) { Close(); return; }
            detail.gameObject.SetActive(false);
            dock.gameObject.SetActive(true);
            toggle.gameObject.SetActive(true);
            WorldModalState.TryAcquire(this, keepWorldGuidance: true);
            menuCanvas.sortingOrder = DockSortingOrder;
            detailOrigin.Select();
        }

        private void OpenItem(int index)
        {
            if (!expanded || !WorldModalState.IsOwnedBy(this)) return;
            // 기존 Presenter는 자신의 이동 잠금과 모달 소유권을 직접 가져갑니다.
            switch (index)
            {
                case 0: Close(); QuestLogPresenter.Instance?.Open(); break;
                case 1: Close(); SkillManagementPresenter.Instance?.Open(); break;
                case 2:
                    var inventory = InventoryPresenter.Instance;
                    if (inventory != null) { Close(); inventory.OpenEquipment(); }
                    break;
                case 3: Close(); InventoryPresenter.Instance?.Open(); break;
                case 4: ShowDetail(index, CompanionList()); break;
                case 5 when help != null: OpenHelp(); break;
                case 5: ShowDetail(index, "이동 · WASD / 방향키 / 패드 왼쪽 스틱\n상호작용 · E / F / 패드 A\n"
                    + "월드 메뉴 · Tab / 패드 오른쪽 스틱 누르기\n메뉴 이동 · 방향키 / 패드 방향키·왼쪽 스틱\n"
                    + "선택 · Enter / 패드 A / 클릭\n뒤로 · Esc / 패드 B\n"
                    + "퀘스트 · Q / 패드 View   |   스킬 · K   |   가방 · I\n퀘스트 추적 · T / 패드 Y   |   설정 · F10"); break;
            }
        }

        private void OpenHelp()
        {
            // 도움말이 열려도 같은 월드 메뉴가 모달과 이동 잠금을 소유합니다.
            WorldModalState.TryAcquire(this);
            menuCanvas.sortingOrder = DetailSortingOrder;
            dock.gameObject.SetActive(false);
            toggle.gameObject.SetActive(false);
            help.Open();
        }

        private void ReturnFromHelp()
        {
            help.gameObject.SetActive(false);
            dock.gameObject.SetActive(true);
            toggle.gameObject.SetActive(true);
            WorldModalState.TryAcquire(this, keepWorldGuidance: true);
            menuCanvas.sortingOrder = DockSortingOrder;
            items[5].Select();
        }

        private static string CompanionList()
        {
            var text = new StringBuilder("동료 캐릭터\n");
            if (CompanionRosterService.UnlockedCharacterIds.Count == 0) text.AppendLine("합류한 동료가 없습니다.");
            foreach (var member in CompanionCatalog.All)
            {
                if (!CompanionRosterService.IsUnlocked(member.CharacterId)) continue;
                text.AppendLine($"{member.DisplayName} · {member.JobName} · {(CompanionRosterService.IsActivePartyMember(member.CharacterId) ? "파티 참가" : "대기")}");
            }
            text.AppendLine().AppendLine("동료 펫");
            string[] owners = BeastCompanionService.GetSharpshooterCharacterIds();
            if (owners.Length == 0) text.AppendLine("표시할 장착 펫이 없습니다.");
            foreach (string id in owners)
            {
                string name = id == PartyResourceService.PlayerCharacterId ? "내 펫" : CompanionCatalog.Find(id)?.DisplayName ?? id;
                text.AppendLine($"{name} · {BeastCompanionCatalog.Get(BeastCompanionService.GetEquippedId(id)).DisplayName}");
            }
            return text.ToString().TrimEnd();
        }

        private void ShowDetail(int index, string text)
        {
            detailOrigin = items[index];
            WorldModalState.TryAcquire(this);
            // 상세창은 NPC 이름표와 월드 Sprite보다 앞에 있어야 본문이 가려지지 않습니다.
            menuCanvas.sortingOrder = DetailSortingOrder;
            dock.gameObject.SetActive(false);
            toggle.gameObject.SetActive(false);
            title.text = Labels[index];
            // 동료·펫 상세는 텍스트 조회이며 선택 가능한 조작점은 뒤로 버튼입니다.
            bool companionDetail = index == 4;
            companionGuide.gameObject.SetActive(companionDetail);
            Image background = detail.GetComponent<Image>();
            if (companionDetail)
                SharedBagBankStyle.ApplyPanel(background);
            else
            {
                background.sprite = null;
                background.type = Image.Type.Simple;
                background.color = new Color(.045f, .073f, .12f);
            }
            if (companionDetail)
                SharedBagBankStyle.ApplyButton(back, "PrimaryButton", "CloseButton_Normal");
            else
            {
                var image = (Image)back.targetGraphic;
                image.sprite = Load("MenuToggle_Normal");
                image.type = Image.Type.Simple;
                back.spriteState = new SpriteState
                {
                    highlightedSprite = Load("MenuToggle_Focus"), selectedSprite = Load("MenuToggle_Focus"),
                    pressedSprite = Load("MenuToggle_Pressed"), disabledSprite = Load("MenuToggle_Disabled")
                };
            }
            body.text = text;
            detail.gameObject.SetActive(true);
            back.Select();
        }

        private void PositionDock()
        {
            var camera = Camera.main;
            if (camera == null) return;
            if (navigation == null) navigation = transform.parent.GetComponentInChildren<QuestNavigationPresenter>();
            if (entrance == null && gameObject.scene.name == "Field_03")
            {
                foreach (var site in FindObjectsByType<MainQuest10Interactable>(FindObjectsSortMode.None))
                {
                    if (site.TargetId != MainQuest10FieldFlow.EntranceId) continue;
                    entrance = site;
                    stairs = site.GetComponentsInChildren<SpriteRenderer>();
                    break;
                }
            }
            var rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
            Camera canvasCamera = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;
            int count = 0;
            var questHud = transform.parent.GetComponentInChildren<QuestHudPresenter>();
            if (questHud?.VisibleMini != null) protectedAreas[count++] = ScreenRect(questHud.VisibleMini, canvasCamera);
            if (navigation?.VisibleMarker != null) protectedAreas[count++] = ScreenRect(navigation.VisibleMarker, canvasCamera);
            if (interaction?.VisiblePrompt != null) protectedAreas[count++] = ScreenRect(interaction.VisiblePrompt, camera);
            if (entrance != null)
            {
                if (entrance.VisibleMarker != null) protectedAreas[count++] = ScreenRect(entrance.VisibleMarker, camera);
                Rect area = default;
                foreach (var sprite in stairs)
                {
                    Vector2 min = camera.WorldToScreenPoint(sprite.bounds.min);
                    Vector2 max = camera.WorldToScreenPoint(sprite.bounds.max);
                    Rect projected = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
                    area = area.width <= 0f ? projected : Rect.MinMaxRect(Mathf.Min(area.xMin, min.x),
                        Mathf.Min(area.yMin, min.y), Mathf.Max(area.xMax, max.x), Mathf.Max(area.yMax, max.y));
                }
                if (area.width > 0f) protectedAreas[count++] = area;
            }

            npcAreas.Clear();
            foreach (var sprite in npcSprites)
            {
                if (!sprite || !sprite.enabled || !sprite.gameObject.activeInHierarchy) continue;
                Vector2 min = camera.WorldToScreenPoint(sprite.bounds.min);
                Vector2 max = camera.WorldToScreenPoint(sprite.bounds.max);
                npcAreas.Add(Rect.MinMaxRect(min.x, min.y, max.x, max.y + 20));
            }

            // 버튼 위의 간격과 오른쪽 정렬을 유지합니다. 안내가 가까우면 트레이만 한 단계씩 줄입니다.
            float availableScale = Mathf.Clamp(root.rect.width * .56f / 500f, .2f, 1f);
            float best = availableScale;
            float least = float.PositiveInfinity;
            foreach (float candidate in TrayScales)
            {
                float scale = Mathf.Min(candidate, availableScale);
                SizeTray(scale);
                Rect trayArea = ScreenRect(tray, canvasCamera);
                float overlap = 0;
                for (int j = 0; j < count; j++)
                {
                    Rect other = protectedAreas[j];
                    other = Rect.MinMaxRect(other.xMin - 4, other.yMin - 4, other.xMax + 4, other.yMax + 4);
                    overlap += 10f * Overlap(trayArea, other);
                }
                foreach (Rect npcArea in npcAreas) overlap += Overlap(trayArea, npcArea);
                if (overlap < least) { least = overlap; best = scale; }
                if (overlap == 0) break;
            }
            SizeTray(best);
        }

        private void SizeTray(float scale)
        {
            tray.localScale = Vector3.one * scale;
            tray.anchoredPosition = new Vector2(-250f * scale, 64f + 33f * scale);
        }

        private static float Overlap(Rect a, Rect b) =>
            Mathf.Max(0, Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin)) *
            Mathf.Max(0, Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin));

        private Rect ScreenRect(RectTransform rect, Camera camera)
        {
            rect.GetWorldCorners(corners);
            Vector2 min = RectTransformUtility.WorldToScreenPoint(camera, corners[0]);
            Vector2 max = RectTransformUtility.WorldToScreenPoint(camera, corners[2]);
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        private Button MakeButton(Transform parent, string name, string art, Vector2 anchor, Vector2 size, Vector2 offset)
        {
            RectTransform rect = Place(parent, name, anchor, size, offset);
            Image image = MakeImage(rect, art + "_Normal");
            image.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState { highlightedSprite = Load(art + "_Focus"), selectedSprite = Load(art == "MenuItem" ? "MenuItem_Selected" : art + "_Focus"),
                pressedSprite = Load(art + "_Pressed"), disabledSprite = Load(art + "_Disabled") };
            return button;
        }

        private Text MakeText(Transform parent, string text, int size, Vector2 anchor, Vector2 bounds, Vector2 offset)
        {
            var label = Place(parent, "Label", anchor, bounds, offset).gameObject.AddComponent<Text>();
            label.font = font;
            label.fontSize = size;
            label.text = text;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color(1f, .94f, .79f);
            label.raycastTarget = false;
            return label;
        }

        internal static Sprite Load(string name) => Resources.Load<Sprite>("WorldHudV2/" + name);
        private static Image MakeImage(RectTransform rect, string art)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = Load(art);
            image.raycastTarget = false;
            return image;
        }

        private static RectTransform Place(Transform parent, string name, Vector2 anchor, Vector2 size, Vector2 offset)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = size;
            rect.anchoredPosition = offset;
            return rect;
        }
    }
}
