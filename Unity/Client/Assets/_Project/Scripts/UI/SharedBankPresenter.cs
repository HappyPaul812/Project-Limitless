using System.Collections.Generic;
using ProjectLimitless.Core;
using ProjectLimitless.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static ProjectLimitless.UI.InventoryPresenter;

namespace ProjectLimitless.UI
{
    /// <summary>정식 마을 은행에서 공용 가방·은행을 한 화면에 표시하고 수량 확인 후 같은 슬롯에 기록합니다.</summary>
    internal sealed class SharedBankPresenter : MonoBehaviour
    {
        private readonly ItemCategory[] categories = { ItemCategory.Consumable, ItemCategory.Equipment, ItemCategory.Material };
        private readonly List<Button> tabs = new();
        private readonly List<Button> focus = new();
        private Transform bagList;
        private Transform bankList;
        private Text summary;
        private Text actionLabel;
        private Text feedback;
        private Button deposit;
        private Button withdraw;
        private Button split;
        private Button merge;
        private Button expand;
        private Button sort;
        private Button minus;
        private Button plus;
        private Button close;
        private string selectedItem;
        private int bankIndex = -1;
        private int category;
        private int quantity = 1;
        private int maximum;

        public static bool TryOpenAtLumiterra(Transform player)
        {
            if (player.gameObject.scene.name != "World_Chapter4_Lumiterra") return false;
            var marker = GameObject.Find("연결 예정 위치/은행 안내인");
            if (!marker || ((Vector2)(marker.transform.position - player.position)).sqrMagnitude > 1.25f * 1.25f)
                return false;
            Open();
            return true;
        }

        public static void Open()
        {
            if (GameSaveService.CurrentSlotIndex <= 0 || WorldModalState.IsOpen) return;
            var presenter = new GameObject("SharedBank").AddComponent<SharedBankPresenter>();
            if (!WorldModalState.TryAcquire(presenter)) { Destroy(presenter.gameObject); return; }
            PlayerController.SetMovementLocked(presenter, true);
            WorldExperienceHud.SetInteractionUiOpen(presenter, true);
            presenter.Create();
            presenter.RefreshLists();
            presenter.tabs[0].Select();
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if ((keyboard != null && keyboard.escapeKey.wasPressedThisFrame) ||
                (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame))
            {
                Close();
                return;
            }
            if (keyboard == null || !keyboard.tabKey.wasPressedThisFrame || focus.Count == 0 || EventSystem.current == null) return;
            var selected = EventSystem.current.currentSelectedGameObject;
            int direction = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed ? -1 : 1;
            int start = focus.FindIndex(button => button.gameObject == selected);
            if (start < 0 && direction < 0) start = 0;
            for (int step = 1; step <= focus.Count; step++)
            {
                int index = (start + step * direction + focus.Count) % focus.Count;
                if (focus[index].IsInteractable()) { focus[index].Select(); break; }
            }
        }

        private void Close()
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            WorldExperienceHud.SetInteractionUiOpen(this, false);
            PlayerController.SetMovementLocked(this, false);
            WorldModalState.Release(this);
        }

        private void Create()
        {
            EnsureEventSystem();
            var root = new GameObject("BankCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.transform.SetParent(transform, false);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var panel = CreatePanel(root.transform, "BankPanel", Vector2.one * .5f, Vector2.one * .5f);
            var panelRect = (RectTransform)panel.transform;
            panelRect.sizeDelta = new Vector2(1040, 650);
            SharedBagBankStyle.ApplyPanel(panel.GetComponent<Image>());
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Text Label(string name, string text, int size, Vector2 pos, Vector2 dimensions)
            {
                var label = CreateText(panel.transform, name, font, size, TextAnchor.MiddleLeft, pos, dimensions);
                label.text = text;
                return label;
            }
            Label("Title", "공용 은행", 32, new Vector2(30, -25), new Vector2(320, 50));
            summary = Label("BankSummary", "", 22, new Vector2(555, -30), new Vector2(490, 46));
            var names = new[] { "소모품", "장비", "잡템" };
            for (int i = 0; i < names.Length; i++)
            {
                int tab = i;
                var button = CreateButton(panel.transform, "Category" + i, names[i], new Vector2(30 + i * 135, -85), new Vector2(125, 42));
                button.onClick.AddListener(() => { category = tab; RefreshLists(); tabs[tab].Select(); });
                tabs.Add(button);
            }
            // 공용 가방과 창고를 독립 표면으로 나누고 수량/피드백은 별도 조작 행에 둡니다.
            PanelSurface("SkillListV2/Divider", 24, 135, 992, 3);
            PanelSurface("SkillListV2/Panel_Library", 24, 147, 482, 310);
            PanelSurface("SkillListV2/Panel_Library", 536, 147, 480, 310);
            PanelSurface("SharedBagBankUI/BagDetailPanel", 24, 468, 992, 57);
            void PanelSurface(string art, int x, int y, int w, int h)
            {
                var image = ListButtonArt.Decorate(panel.transform, art);
                var rect = image.rectTransform;
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
                rect.anchoredPosition = new Vector2(x, -y);
                rect.sizeDelta = new Vector2(w, h);
                ListButtonArt.Surface(image, art);
            }
            Label("BagTitle", "공용 가방", 24, new Vector2(38, -151), new Vector2(450, 40));
            Label("BankTitle", "은행 보관함", 24, new Vector2(550, -151), new Vector2(450, 40));
            bagList = MakeList(panel.transform, "Bag", 30);
            bankList = MakeList(panel.transform, "Bank", 555);
            actionLabel = Label("Selection", "", 20, new Vector2(38, -477), new Vector2(400, 40));
            feedback = Label("Feedback", "", 17, new Vector2(638, -477), new Vector2(364, 40));
            Button Action(string name, string text, int x, int width, System.Action callback, int y = 543)
            {
                var button = CreateButton(panel.transform, name, text, new Vector2(x, -y), new Vector2(width, 43));
                SharedBagBankStyle.ApplyButton(button, "PrimaryButton");
                button.onClick.AddListener(() => callback());
                return button;
            }
            minus = Action("Less", "−", 510, 45, () => ChangeQuantity(-1), 475);
            plus = Action("More", "+", 567, 45, () => ChangeQuantity(1), 475);
            deposit = Action("Deposit", "입고", 26, 122, () => Apply(() => SharedBankService.TryDeposit(selectedItem, quantity)));
            withdraw = Action("Withdraw", "출고", 160, 122, () => Apply(() => SharedBankService.TryWithdraw(bankIndex, quantity)));
            split = Action("Split", "분할", 324, 90, () => Apply(() => SharedBankService.TrySplit(bankIndex, quantity)));
            merge = Action("Merge", "병합", 418, 90, () => Apply(() => SharedBankService.TryMerge(bankIndex)));
            sort = Action("Sort", "정렬", 535, 90, () => Apply(SharedBankService.TrySort));
            expand = Action("Expand", "확장", 630, 250, () => Apply(SharedBankService.TryExpand));
            close = Action("Close", "닫기", 890, 140, Close);
            Label("Input", "클릭 · 방향키 / 패드 · Tab / Shift+Tab · Enter / A · 휠 · Esc / B",
                15, new Vector2(30, -609), new Vector2(990, 31));
        }

        private static Transform MakeList(Transform parent, string name, int left)
        {
            var viewport = (RectTransform)CreateContainer(parent, name + "Viewport", new Vector2(left + 8, -194), new Vector2(458, 252));
            viewport.gameObject.AddComponent<Image>().color = Color.clear;
            viewport.gameObject.AddComponent<RectMask2D>();
            var list = (RectTransform)CreateContainer(viewport, name + "List", Vector2.zero, new Vector2(445, 252));
            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = list;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 34;
            ListButtonArt.AddScrollbar(scroll, "SharedBagBankUI/", -4);
            return list;
        }

        private void RefreshLists()
        {
            selectedItem = null; bankIndex = -1; quantity = 1; maximum = 0;
            focus.Clear(); focus.AddRange(tabs);
            for (int i = 0; i < tabs.Count; i++)
                SharedBagBankStyle.ApplyButton(tabs[i], "CategoryTab", i == category ? "CategoryTab_Selected" : "CategoryTab_Normal");
            ClearRows(bagList);
            ClearRows(bankList);
            int row = 0;
            foreach (var entry in InventoryService.ExportSaveData())
                if (ItemCatalog.TryGet(entry.ItemId, out var item) && SharedBankService.IsEligible(item) && item.Category == categories[category])
                    AddRow(bagList, row++, item, entry.Count, -1);
            SetListHeight(bagList, row);
            row = 0;
            var bank = SharedBankService.ExportSaveData().Stacks;
            for (int i = 0; i < bank.Length; i++)
            {
                var entry = bank[i];
                if (ItemCatalog.TryGet(entry.ItemId, out var item) && item.Category == categories[category])
                    AddRow(bankList, row++, item, entry.Count, i);
            }
            SetListHeight(bankList, row);
            focus.AddRange(new[] { minus, plus, deposit, withdraw, split, merge, sort, expand, close });
            var price = SharedBankService.NextExpansionPrice;
            expand.interactable = price.HasValue && EconomyService.CanAfford(price.Value);
            expand.GetComponentInChildren<Text>().text = price.HasValue ? $"확장 +25칸 · {price}T" : "최대 용량";
            summary.text = $"은행 {SharedBankService.UsedSlots}/{SharedBankService.Capacity}칸    ·    {EconomyService.GetCurrency()}T";
            RefreshSelection();
        }

        private void AddRow(Transform list, int row, ItemDefinition item, int count, int index)
        {
            var button = CreateButton(list, "Item_" + item.ItemId, $"{item.DisplayName} × {count}",
                new Vector2(0, -row * 52), new Vector2(445, 48));
            SharedBagBankStyle.ApplyButton(button, "BagRowScroll");
            button.onClick.AddListener(() =>
            {
                selectedItem = item.ItemId; bankIndex = index; maximum = count; quantity = 1;
                feedback.text = string.Empty;
                RefreshSelection();
            });
            focus.Add(button);
        }

        private static void ClearRows(Transform list)
        {
            foreach (Transform row in list) { row.gameObject.SetActive(false); Destroy(row.gameObject); }
        }

        private static void SetListHeight(Transform list, int rowCount)
        {
            var rect = (RectTransform)list;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(445, Mathf.Max(252, rowCount * 52));
        }

        private void ChangeQuantity(int shift)
        {
            if (maximum < 1) return;
            quantity = Mathf.Clamp(quantity + shift, 1, maximum);
            RefreshSelection();
        }

        private void RefreshSelection()
        {
            bool selected = ItemCatalog.TryGet(selectedItem, out var item);
            actionLabel.text = selected ? $"{item.DisplayName} · {quantity}/{maximum}개" : "품목을 선택하세요.";
            minus.interactable = selected && quantity > 1;
            plus.interactable = selected && quantity < maximum;
            deposit.interactable = selected && bankIndex < 0;
            withdraw.interactable = selected && bankIndex >= 0;
            split.interactable = withdraw.interactable && quantity < maximum && SharedBankService.UsedSlots < SharedBankService.Capacity;
            merge.interactable = withdraw.interactable;
        }

        private void Apply(System.Func<bool> operation)
        {
            if (!operation())
            {
                feedback.text = "수량, 보관 공간 또는 저장 상태를 확인하세요.";
                return;
            }
            RefreshLists();
            feedback.text = "저장했습니다.";
            tabs[category].Select();
        }
    }
}
