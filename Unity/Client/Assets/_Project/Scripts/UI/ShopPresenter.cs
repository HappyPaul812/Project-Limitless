using System.Collections.Generic;
using ProjectLimitless.Core;
using ProjectLimitless.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace ProjectLimitless.UI
{
    /// <summary>
    /// ShopDefinition의 품목을 공통 화면으로 보여주는 Modal UI입니다. 판매 데이터와 화면을 분리해
    /// 이후 다른 마을 상점은 새 ShopDefinition만 연결해 같은 구매·판매 흐름을 재사용합니다.
    /// </summary>
    public sealed class ShopPresenter : MonoBehaviour
    {
        private enum TradeMode { Buy, Sell }
        private const string StarterShopPath = "ShopDefinitions/StarterVillageGeneralShop";
        public static ShopPresenter Instance { get; private set; }

        private readonly List<Button> itemButtons = new List<Button>();
        private readonly List<ItemDefinition> displayedItems = new List<ItemDefinition>();
        private readonly List<Selectable> focusOrder = new List<Selectable>();
        private GameObject panel;
        private Text titleLabel;
        private Text currencyLabel;
        private Image currencyIcon;
        private Text detailsLabel;
        private Text messageLabel;
        private Transform itemList;
        private ScrollRect equipmentScroll;
        private GameObject lastShownEquipmentItem;
        private Text capacityLabel;
        private Transform equipmentSummary;
        private Text[] equipmentCards;
        private RectTransform listFrame, detailFrame, equipmentFrame;
        private readonly List<Button> equipmentOwners = new();
        private readonly List<Button> categoryButtons = new();
        private static readonly ItemCategory[] Categories = { ItemCategory.Consumable, ItemCategory.Equipment, ItemCategory.Material };
        private ItemCategory? category;
        private string comparedOwner;
        private bool IsEquipmentShop => shop != null && shop.ShopId.StartsWith("shop_equipment_", System.StringComparison.Ordinal);
        private Button buyButton;
        private Button sellButton;
        private Button closeButton;
        private Button expansionTicket;
        private Button buyModeButton;
        private Button sellModeButton;
        private Button decreaseButton;
        private Button increaseButton;
        private Button maxButton;
        private Text quantityLabel;
        private Text tradePriceLabel;
        private ShopDefinition shop;
        private ItemDefinition selectedItem;
        private Transform owner;
        private TradeMode tradeMode = TradeMode.Buy;
        private int tradeQuantity = 1;

        public bool IsOpen => panel != null && panel.activeSelf;
        public int TradeQuantity => tradeQuantity;

        /// <summary>Scene에 상점 UI가 없으면 한 번만 만들고 시작 마을 잡화상 데이터를 엽니다.</summary>
        public static void OpenStarterGeneralShop(Transform shopOwner)
        {
            ShopDefinition definition = Resources.Load<ShopDefinition>(StarterShopPath);
            if (definition == null) { Debug.LogError("시작 마을 잡화상 데이터를 찾지 못했습니다."); return; }
            if (Instance == null) new GameObject("ShopSystem").AddComponent<ShopPresenter>();
            Instance.Open(definition, shopOwner);
        }

        /// <summary>지역별 판매 목록만 바꾸고 기존 구매·판매 UI와 거래 검증은 그대로 공유합니다.</summary>
        public static void OpenCatalog(string resourcePath, Transform shopOwner)
        {
            ShopDefinition definition = Resources.Load<ShopDefinition>(resourcePath);
            if (definition == null) { Debug.LogError($"상점 데이터를 찾지 못했습니다: {resourcePath}"); return; }
            if (Instance == null) new GameObject("ShopSystem").AddComponent<ShopPresenter>();
            Instance.Open(definition, shopOwner);
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            CreateUi();
        }

        private void Update()
        {
            if (!IsOpen) return;
            if (owner == null || !owner.gameObject.activeInHierarchy) { Close(); return; }

            KeepFocusedEquipmentVisible();
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.tabKey.wasPressedThisFrame)
                MoveFocus(keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed ? -1 : 1);
            if ((keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                || (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame)) Close();
        }

        private void OnDisable() => ReleaseModalState();
        private void OnDestroy()
        {
            ReleaseModalState();
            if (Instance == this) Instance = null;
        }

        public void Open(ShopDefinition definition, Transform shopOwner)
        {
            if (definition == null || shopOwner == null) return;
            DialoguePresenter.Instance?.Hide();
            if (!WorldModalState.TryAcquire(this)) return;
            shop = definition;
            owner = shopOwner;
            titleLabel.text = definition.DisplayName;
            panel.SetActive(true);
            panel.transform.SetAsLastSibling();
            // CurrencyPresentation을 공용으로 써 화면마다 화폐명과 아이콘이 달라지는 일을 막습니다.
            currencyIcon.sprite = CurrencyPresentation.Icon;
            currencyIcon.color = CurrencyPresentation.IconTint;
            WorldExperienceHud.SetInteractionUiOpen(this, true);
            // 메뉴 방향키가 캐릭터 이동까지 일으키지 않도록 상점이 소유한 잠금을 겁니다.
            PlayerController.SetMovementLocked(this, true);
            ConfigureLayout();
            SelectTradeMode(true);
        }

        public void Close()
        {
            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null
                && EventSystem.current.currentSelectedGameObject.transform.IsChildOf(transform))
                EventSystem.current.SetSelectedGameObject(null);
            if (panel != null) panel.SetActive(false);
            shop = null; selectedItem = null; owner = null;
            ReleaseModalState();
        }

        private void ReleaseModalState()
        {
            WorldExperienceHud.SetInteractionUiOpen(this, false);
            PlayerController.SetMovementLocked(this, false);
            WorldModalState.Release(this);
        }

        private void BuildItemRows()
        {
            foreach (Transform child in itemList)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
            lastShownEquipmentItem = null;
            itemButtons.Clear();
            displayedItems.Clear();
            focusOrder.Clear();

            if (tradeMode == TradeMode.Buy)
            {
                for (int i = 0; i < shop.ItemIds.Count; i++)
                    if (ItemCatalog.TryGet(shop.ItemIds[i], out ItemDefinition item)) displayedItems.Add(item);
            }
            else
            {
                foreach (InventoryEntry entry in InventoryService.ExportSaveData())
                    if (entry != null && entry.Count > 0 && ItemCatalog.TryGet(entry.ItemId, out ItemDefinition item)
                        && ShopService.IsSellable(item)
                        && (!IsEquipmentShop || item.Category == ItemCategory.Equipment)) displayedItems.Add(item);
            }

            // 분류는 표시 목록만 거릅니다. 거래 권한·가격·저장은 기존 ShopService가 검사합니다.
            for (int i = 0; i < categoryButtons.Count; i++)
            {
                Button button = categoryButtons[i];
                button.interactable = displayedItems.Exists(item => item.Category == Categories[i]);
                button.GetComponent<ListButtonArt>().Mark(category == Categories[i]);
            }
            if (!IsEquipmentShop && category.HasValue)
                displayedItems.RemoveAll(item => item.Category != category.Value);
            int rowWidth = IsEquipmentShop ? 289 : 476;
            var itemRect = (RectTransform)itemList;
            itemRect.sizeDelta = new Vector2(rowWidth, Mathf.Max(350f, displayedItems.Count * 62f));
            itemRect.anchoredPosition = Vector2.zero;
            for (int i = 0; i < displayedItems.Count; i++)
            {
                ItemDefinition item = displayedItems[i];
                int index = itemButtons.Count;
                string rowLabel = tradeMode == TradeMode.Sell
                    ? $"{item.DisplayName}  ×{InventoryService.GetItemCount(item.ItemId)}"
                    : item.DisplayName;
                Button row = CreateButton(itemList, "Item_" + item.ItemId, rowLabel, new Vector2(0f, -index * 62f), new Vector2(rowWidth, 54f));
                ListButtonArt.Bind(row, "EquipmentIntegrated/ItemRow");
                Sprite itemIcon = item.Icon;
                Color iconTint = item.IconTint;
                Image icon = CreateImage(row.transform, "Icon", itemIcon, iconTint, new Vector2(8f, -5f), new Vector2(44f, 44f));
                icon.raycastTarget = false;
                Text label = row.GetComponentInChildren<Text>();
                RectTransform labelRect = label.rectTransform;
                labelRect.anchorMin = Vector2.zero;
                labelRect.anchorMax = Vector2.one;
                labelRect.offsetMin = new Vector2(64f, 4f);
                labelRect.offsetMax = new Vector2(-12f, -8f);
                label.alignment = TextAnchor.MiddleLeft;
                if (!IsEquipmentShop)
                {
                    labelRect.offsetMax = new Vector2(-120f, -8f);
                    int price = tradeMode == TradeMode.Buy ? item.BuyPrice : ShopService.SellPrice(item);
                    Text rowPrice = CreateText(row.transform, "Price", label.font, 17, TextAnchor.MiddleRight,
                        new Vector2(rowWidth - 116, -5), new Vector2(101, 42));
                    rowPrice.text = $"{price:N0} T";
                    rowPrice.color = new Color(.92f, .81f, .54f);
                    rowPrice.raycastTarget = false;
                }
                int captured = index;
                row.onClick.AddListener(() => SelectItem(captured));
                itemButtons.Add(row);
                focusOrder.Add(row);
            }
            focusOrder.AddRange(categoryButtons);
            focusOrder.AddRange(equipmentOwners);
            focusOrder.Add(buyModeButton); focusOrder.Add(sellModeButton);
            focusOrder.Add(decreaseButton); focusOrder.Add(increaseButton); focusOrder.Add(maxButton);
            focusOrder.Add(tradeMode == TradeMode.Buy ? buyButton : sellButton);
            focusOrder.Add(expansionTicket);
            focusOrder.Add(closeButton);
        }

        private void SelectItem(int index)
        {
            if (shop == null || index < 0 || index >= displayedItems.Count) return;
            selectedItem = displayedItems[index];
            // 수량을 UI 문구에 고정하지 않고 선택 상태로 관리하며, 아이템이 바뀌면 이전 수량이 새 품목으로 새지 않게 1로 되돌립니다.
            tradeQuantity = 1;
            messageLabel.text = string.Empty;
            Refresh();
            SetLimitMessageIfUnavailable();
            if (index < itemButtons.Count) itemButtons[index].Select();
            KeepFocusedEquipmentVisible();
        }

        private void Refresh()
        {
            RefreshExpansionTicket();
            if (IsEquipmentShop) RefreshEquipmentSummary();
            currencyLabel.text = CurrencyPresentation.FormatAmount(EconomyService.GetCurrency());
            capacityLabel.text = $"공용 가방 {InventoryService.UsedSlots}/{InventoryService.Capacity}칸";
            for (int i = 0; i < itemButtons.Count; i++)
                itemButtons[i].GetComponent<ListButtonArt>().Mark(displayedItems[i] == selectedItem);
            buyModeButton.GetComponent<ListButtonArt>().Mark(tradeMode == TradeMode.Buy);
            sellModeButton.GetComponent<ListButtonArt>().Mark(tradeMode == TradeMode.Sell);
            bool buying = tradeMode == TradeMode.Buy;
            buyModeButton.GetComponentInChildren<Text>().text = buying ? "[구매]" : "구매";
            sellModeButton.GetComponentInChildren<Text>().text = buying ? "판매" : "[판매]";
            buyButton.gameObject.SetActive(buying);
            sellButton.gameObject.SetActive(!buying);
            if (selectedItem == null)
            {
                detailsLabel.text = buying ? "구매할 상품이 없습니다." : "판매할 수 있는 아이템이 없습니다.";
                tradePriceLabel.text = string.Empty;
                quantityLabel.text = "수량: 1";
                decreaseButton.interactable = increaseButton.interactable = maxButton.interactable = false;
                buyButton.interactable = sellButton.interactable = false;
                return;
            }
            int count = InventoryService.GetItemCount(selectedItem.ItemId);
            string effect = string.IsNullOrWhiteSpace(selectedItem.EffectPreview) ? string.Empty : $"\n예정 효과: {selectedItem.EffectPreview}";
            ShopService.TryCalculateTotal(selectedItem.BuyPrice, tradeQuantity, out int totalBuy);
            ShopService.TryCalculateTotal(ShopService.SellPrice(selectedItem), tradeQuantity, out int totalSell);
            int maximumBuy = ShopService.GetMaximumBuyQuantity(shop, selectedItem.ItemId);
            int maximumSell = ShopService.GetMaximumSellQuantity(selectedItem.ItemId);
            bool canBuy = tradeQuantity <= maximumBuy;
            bool canSell = tradeQuantity <= maximumSell;
            // 총액은 설명과 떨어진 고정 위치에 두어 긴 설명에도 결제 금액이 가려지지 않습니다.
            detailsLabel.text = $"{selectedItem.DisplayName}\n{selectedItem.Description}{(buying ? effect : string.Empty)}";
            int unitPrice = buying ? selectedItem.BuyPrice : ShopService.SellPrice(selectedItem);
            int total = buying ? totalBuy : totalSell;
            bool allowed = buying ? canBuy : canSell;
            tradePriceLabel.text = $"보유 {count}개 · 단가 {CurrencyPresentation.FormatAmount(unitPrice)}\n"
                + $"총액 {CurrencyPresentation.FormatAmount(total)} · {(allowed ? "거래 가능" : "거래 불가")}";
            if (IsEquipmentShop && buying)
            {
                string id = selectedItem.ItemId;
                var loadout = EquipmentService.GetLoadout(comparedOwner);
                string equipped = id.StartsWith("equip_armor_", System.StringComparison.Ordinal) ? loadout?.Armor
                    : id.StartsWith("equip_core_", System.StringComparison.Ordinal) ? loadout?.Core : loadout?.Weapon;
                string currentEffect = ItemCatalog.TryGet(equipped, out var current) ? current.EffectPreview : string.Empty;
                string comparison = string.IsNullOrEmpty(currentEffect) ? selectedItem.EffectPreview
                    : $"{currentEffect} → {selectedItem.EffectPreview}";
                string compatibility = EquipmentService.CanUseItem(comparedOwner, id) ? "장착 가능" : "장착 조건 불일치";
                detailsLabel.text = $"장비 비교 · {compatibility}\n현재: {ItemName(equipped)}\n상품: {selectedItem.DisplayName}"
                    + $"\n{comparison}";
            }
            quantityLabel.text = $"수량: {tradeQuantity}";
            decreaseButton.interactable = tradeQuantity > 1;
            increaseButton.interactable = tradeQuantity < GetCurrentMaximum();
            maxButton.interactable = GetCurrentMaximum() > 0;
            // 불가 사유를 색상에만 맡기지 않고 텍스트로 알리며, 버튼을 누르면 짧은 원인 메시지도 제공합니다.
            buyButton.interactable = canBuy;
            sellButton.interactable = canSell;
        }

        private void Buy()
        {
            ShopTransactionResult result = selectedItem == null ? ShopTransactionResult.InvalidItem : ShopService.TryBuy(shop, selectedItem.ItemId, tradeQuantity);
            messageLabel.text = ResultMessage(result, true);
            ClampQuantity();
            Refresh();
        }

        private void Sell()
        {
            ShopTransactionResult result = selectedItem == null ? ShopTransactionResult.InvalidItem : ShopService.TrySell(selectedItem.ItemId, tradeQuantity);
            messageLabel.text = ResultMessage(result, false);
            if (result == ShopTransactionResult.Success)
            {
                string soldItemId = selectedItem.ItemId;
                int previousIndex = displayedItems.FindIndex(item => item.ItemId == soldItemId);
                BuildItemRows();
                int remainingIndex = displayedItems.FindIndex(item => item.ItemId == soldItemId);
                if (displayedItems.Count > 0)
                    SelectItem(remainingIndex >= 0 ? remainingIndex : Mathf.Clamp(previousIndex, 0, displayedItems.Count - 1));
                else
                {
                    selectedItem = null;
                    tradeQuantity = 1;
                    Refresh();
                }
                messageLabel.text = "선택한 수량을 판매했습니다.";
            }
            else
            {
                ClampQuantity();
                Refresh();
            }
        }

        private static string ResultMessage(ShopTransactionResult result, bool buying)
        {
            if (result == ShopTransactionResult.Success) return buying ? "선택한 수량을 구매했습니다." : "선택한 수량을 판매했습니다.";
            if (result == ShopTransactionResult.InsufficientCurrency) return "탈렌트가 부족합니다.";
            if (result == ShopTransactionResult.NoItem) return "판매할 아이템이 없습니다.";
            if (result == ShopTransactionResult.SaveFailed) return "저장하지 못해 거래를 취소했습니다.";
            if (result == ShopTransactionResult.InventoryFull) return "아이템을 더 보유할 수 없습니다.";
            return "거래를 완료할 수 없습니다.";
        }

        /// <summary>구매와 판매는 가능한 최대 수량이 다르므로 수량 조절의 기준 모드를 명시합니다.</summary>
        public void SelectTradeMode(bool buying)
        {
            tradeMode = buying ? TradeMode.Buy : TradeMode.Sell;
            category = null;
            tradeQuantity = 1;
            selectedItem = null;
            BuildItemRows();
            if (displayedItems.Count > 0) SelectItem(0);
            else
            {
                messageLabel.text = buying ? "구매할 상품이 없습니다." : "판매할 수 있는 아이템이 없습니다.";
                Refresh();
                if (buying) buyModeButton.Select(); else sellModeButton.Select();
            }
        }

        public void SetTradeQuantity(int quantity)
        {
            int maximum = GetCurrentMaximum();
            tradeQuantity = maximum > 0 ? Mathf.Clamp(quantity, 1, maximum) : 1;
            messageLabel.text = string.Empty;
            Refresh();
        }

        public void SetMaximumQuantity() => SetTradeQuantity(GetCurrentMaximum());

        private void AdjustQuantity(int delta) => SetTradeQuantity(tradeQuantity + delta);

        private int GetCurrentMaximum()
        {
            if (selectedItem == null) return 0;
            return tradeMode == TradeMode.Buy
                ? ShopService.GetMaximumBuyQuantity(shop, selectedItem.ItemId)
                : ShopService.GetMaximumSellQuantity(selectedItem.ItemId);
        }

        private void ClampQuantity()
        {
            int maximum = GetCurrentMaximum();
            tradeQuantity = maximum > 0 ? Mathf.Clamp(tradeQuantity, 1, maximum) : 1;
        }

        private void SetLimitMessageIfUnavailable()
        {
            if (GetCurrentMaximum() > 0) return;
            messageLabel.text = tradeMode == TradeMode.Buy ? "탈렌트가 부족하거나 최대 보유 수량에 도달했습니다." : "판매할 아이템이 없습니다.";
        }

        private void MoveFocus(int direction)
        {
            if (focusOrder.Count == 0 || EventSystem.current == null) return;
            int current = focusOrder.FindIndex(x => x != null && x.gameObject == EventSystem.current.currentSelectedGameObject);
            for (int step = 1; step <= focusOrder.Count; step++)
            {
                int next = (current + direction * step + focusOrder.Count) % focusOrder.Count;
                if (focusOrder[next] != null && focusOrder[next].gameObject.activeInHierarchy && focusOrder[next].IsInteractable())
                {
                    focusOrder[next].Select();
                    return;
                }
            }
        }

        private void KeepFocusedEquipmentVisible()
        {
            if (equipmentScroll == null) return;
            var selected = EventSystem.current?.currentSelectedGameObject;
            int index = itemButtons.FindIndex(button => button != null && button.gameObject == selected);
            if (index < 0 || selected == lastShownEquipmentItem) return;
            lastShownEquipmentItem = selected;
            // 키보드·패드 포커스가 화면 밖으로 이동해도 해당 품목을 바로 확인할 수 있게 합니다.
            float top = index * 62f;
            RectTransform content = (RectTransform)itemList;
            float y = content.anchoredPosition.y;
            float viewport = equipmentScroll.viewport.rect.height;
            if (top < y) y = top;
            if (top + 54f > y + viewport) y = top + 54f - viewport;
            content.anchoredPosition = new Vector2(0f, Mathf.Max(0f, y));
        }

        private void RefreshExpansionTicket()
        {
            bool generalStore = shop != null && shop.ShopId.StartsWith("shop_general_", System.StringComparison.Ordinal);
            int? price = InventoryService.NextExpansionPrice;
            expansionTicket.gameObject.SetActive(generalStore);
            expansionTicket.interactable = price.HasValue && !InventoryService.HasExpansionTicket &&
                EconomyService.CanAfford(price.GetValueOrDefault());
            expansionTicket.GetComponentInChildren<Text>().text = InventoryService.HasExpansionTicket
                ? "확장권 보유 중" : price.HasValue ? $"가방 확장권 {price}T" : "가방 최대 확장";
        }

        private void BuyExpansionTicket()
        {
            bool bought = InventoryService.TryBuyExpansionTicket();
            Refresh();
            messageLabel.text = bought ? "소지품에서 확장권을 사용하세요." : "확장권을 구매하지 못했습니다.";
            if (!expansionTicket.interactable) buyModeButton.Select();
        }

        private void CreateUi()
        {
            EnsureEventSystem();
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject canvasObject = new GameObject("ShopCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 32;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1280, 720);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            // 승인 조립판의 1040×650 기준을 중앙에 고정해 화면비가 달라져도 거래 영역이 겹치지 않습니다.
            panel = new GameObject("ShopPanel", typeof(Image));
            panel.transform.SetParent(canvasObject.transform, false);
            var panelRect = (RectTransform)panel.transform;
            panelRect.anchorMin = panelRect.anchorMax = panelRect.pivot = Vector2.one * .5f;
            panelRect.sizeDelta = new Vector2(1040, 650);
            ListButtonArt.Surface(panel.GetComponent<Image>(), "SharedBagBankUI/Panel_Outer");
            titleLabel = CreateText(panel.transform, "Title", font, 30, TextAnchor.MiddleLeft, new Vector2(24, -14), new Vector2(510, 40));
            currencyIcon = CreateImage(panel.transform, "CurrencyIcon", null, Color.white, new Vector2(796, -18), new Vector2(28, 28));
            currencyLabel = CreateText(panel.transform, "Currency", font, 22, TextAnchor.MiddleRight, new Vector2(830, -16), new Vector2(184, 32));
            capacityLabel = CreateText(panel.transform, "Capacity", font, 18, TextAnchor.MiddleLeft, new Vector2(558, -96), new Vector2(455, 42));
            AddSurface(panel.transform, "SkillListV2/Divider", new Vector2(24, -79), new Vector2(992, 3));
            listFrame = AddSurface(panel.transform, "SkillListV2/Panel_Library", new Vector2(24, -182), new Vector2(500, 373));
            detailFrame = AddSurface(panel.transform, "SharedBagBankUI/BagDetailPanel", new Vector2(540, -182), new Vector2(476, 373));
            equipmentFrame = AddSurface(panel.transform, "SkillListV2/Panel_Library", new Vector2(24, -182), new Vector2(283, 373));
            equipmentSummary = InventoryPresenter.CreateContainer(panel.transform, "CurrentEquipment",
                new Vector2(40, -198), new Vector2(250, 330));
            CreateText(equipmentSummary, "Heading", font, 20, TextAnchor.MiddleLeft, Vector2.zero,
                new Vector2(250, 30)).text = "현재 장비 · 4슬롯";
            equipmentCards = CreateEquipmentCards(equipmentSummary, font, 250, 42);
            var holder = InventoryPresenter.CreateContainer(panel.transform, "ItemListViewport", new Vector2(36, -194), new Vector2(488, 350));
            holder.gameObject.AddComponent<Image>().color = Color.clear;
            holder.gameObject.AddComponent<RectMask2D>();
            equipmentScroll = holder.gameObject.AddComponent<ScrollRect>();
            equipmentScroll.viewport = (RectTransform)holder;
            equipmentScroll.horizontal = false;
            equipmentScroll.movementType = ScrollRect.MovementType.Clamped;
            equipmentScroll.scrollSensitivity = 48f;
            itemList = InventoryPresenter.CreateContainer(holder, "ItemList", Vector2.zero, new Vector2(476, 350));
            equipmentScroll.content = (RectTransform)itemList;
            ListButtonArt.AddScrollbar(equipmentScroll, "SharedBagBankUI/", -7);
            detailsLabel = CreateText(panel.transform, "Details", font, 20, TextAnchor.UpperLeft, new Vector2(555, -200), new Vector2(440, 239));
            detailsLabel.verticalOverflow = VerticalWrapMode.Truncate;
            tradePriceLabel = CreateText(panel.transform, "TradePrice", font, 18, TextAnchor.MiddleLeft,
                new Vector2(555, -377), new Vector2(440, 65));
            tradePriceLabel.fontStyle = FontStyle.Bold;
            buyModeButton = TradeButton("BuyModeButton", "구매", 24, 96, 145, "SharedBagBankUI/CategoryTab", () => SelectTradeMode(true));
            sellModeButton = TradeButton("SellModeButton", "판매", 178, 96, 145, "SharedBagBankUI/CategoryTab", () => SelectTradeMode(false));
            quantityLabel = CreateText(panel.transform, "Quantity", font, 19, TextAnchor.MiddleCenter, new Vector2(611, -451), new Vector2(102, 44));
            decreaseButton = TradeButton("DecreaseQuantityButton", "−", 555, 451, 48, "EquipmentIntegrated/SecondaryAction", () => AdjustQuantity(-1));
            increaseButton = TradeButton("IncreaseQuantityButton", "+", 721, 451, 48, "EquipmentIntegrated/SecondaryAction", () => AdjustQuantity(1));
            maxButton = TradeButton("MaxQuantityButton", "최대", 779, 451, 132, "EquipmentIntegrated/SecondaryAction", SetMaximumQuantity);
            messageLabel = CreateText(panel.transform, "Message", font, 18, TextAnchor.MiddleLeft, new Vector2(555, -504), new Vector2(440, 42));
            messageLabel.color = new Color(1f, .85f, .35f);
            buyButton = TradeButton("BuyButton", "구매", 24, 565, 316, "EquipmentIntegrated/PrimaryAction", Buy);
            sellButton = TradeButton("SellButton", "판매", 24, 565, 316, "EquipmentIntegrated/PrimaryAction", Sell);
            closeButton = TradeButton("CloseButton", "닫기 / Esc · B", 720, 565, 296, "EquipmentIntegrated/SecondaryAction", Close);
            expansionTicket = TradeButton("BuyBagExpansionTicket", "가방 확장권", 364, 565, 324, "EquipmentIntegrated/SecondaryAction", BuyExpansionTicket);
            string[] categoryNames = { "소모품", "장비", "잡템" };
            for (int i = 0; i < categoryNames.Length; i++)
            {
                ItemCategory captured = Categories[i];
                categoryButtons.Add(TradeButton("Category_" + captured, categoryNames[i], 24 + i * 152, 142, 143,
                    "SharedBagBankUI/CategoryTab", () =>
                    {
                        category = category == captured ? (ItemCategory?)null : captured;
                        BuildItemRows();
                        selectedItem = null;
                        if (displayedItems.Count > 0) SelectItem(0);
                        else Refresh();
                    }));
            }
            Text guide = CreateText(panel.transform, "Controls", font, 15, TextAnchor.MiddleLeft,
                new Vector2(24, -620), new Vector2(992, 22));
            guide.text = "클릭 · 방향키 / 패드 · Tab / Shift+Tab · Enter / A · 휠 · Esc / B";
            guide.raycastTarget = false;
            panel.SetActive(false);
        }

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            InputSystemUIInputModule module = new GameObject("EventSystem", typeof(EventSystem)).AddComponent<InputSystemUIInputModule>(); module.AssignDefaultActions();
        }

        private Button TradeButton(string name, string label, int x, int y, int width, string art, UnityEngine.Events.UnityAction action)
        {
            Button button = CreateButton(panel.transform, name, label, new Vector2(x, -y), new Vector2(width, 44));
            ListButtonArt.Bind(button, art);
            button.onClick.AddListener(action);
            return button;
        }

        private static RectTransform AddSurface(Transform parent, string art, Vector2 position, Vector2 size)
        {
            var image = CreateImage(parent, "Surface", null, Color.white, position, size);
            ListButtonArt.Surface(image, art);
            image.preserveAspect = false;
            image.raycastTarget = false;
            return image.rectTransform;
        }

        private void ConfigureLayout()
        {
            bool equipment = IsEquipmentShop;
            equipmentFrame.gameObject.SetActive(equipment);
            equipmentSummary.gameObject.SetActive(equipment);
            foreach (Button button in categoryButtons) button.gameObject.SetActive(!equipment);
            foreach (Button button in equipmentOwners)
            {
                button.gameObject.SetActive(false);
                Destroy(button.gameObject);
            }
            equipmentOwners.Clear();
            comparedOwner = PartyResourceService.PlayerCharacterId;
            if (equipment)
            {
                foreach (string id in EquipmentService.GetOwners())
                {
                    string name = id == PartyResourceService.PlayerCharacterId ? "주인공" : CompanionCatalog.Find(id)?.DisplayName;
                    if (string.IsNullOrEmpty(name)) continue;
                    var selector = TradeButton("Compare_" + id, name, 24 + 154 * equipmentOwners.Count, 91, 145,
                        "SharedBagBankUI/CategoryTab", () => { comparedOwner = id; Refresh(); });
                    equipmentOwners.Add(selector);
                }
            }
            Place(listFrame, equipment ? 322 : 24, 182, equipment ? 310 : 500, 373);
            Place(detailFrame, equipment ? 647 : 540, 182, equipment ? 369 : 476, 373);
            Place(equipmentScroll.viewport, equipment ? 334 : 36, 194, equipment ? 301 : 488, 350);
            Place(detailsLabel.rectTransform, equipment ? 662 : 555, 200, equipment ? 337 : 440, 168);
            Place(tradePriceLabel.rectTransform, equipment ? 662 : 555, 377, equipment ? 337 : 440, 65);
            Place(messageLabel.rectTransform, equipment ? 662 : 555, 504, equipment ? 337 : 440, 42);
            Place((RectTransform)buyModeButton.transform, 24, equipment ? 139 : 96, 145, 40);
            Place((RectTransform)sellModeButton.transform, 178, equipment ? 139 : 96, 145, 40);
            Place(capacityLabel.rectTransform, 558, equipment ? 139 : 96, 455, 40);
            Place((RectTransform)decreaseButton.transform, equipment ? 662 : 555, 451, 48, 44);
            Place(quantityLabel.rectTransform, equipment ? 716 : 611, 451, 102, 44);
            Place((RectTransform)increaseButton.transform, equipment ? 826 : 721, 451, 48, 44);
            Place((RectTransform)maxButton.transform, equipment ? 882 : 779, 451, 132, 44);
        }

        private static void Place(RectTransform rect, int x, int y, int width, int height)
        {
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
        }

        private void RefreshEquipmentSummary()
        {
            foreach (Button button in equipmentOwners)
                button.GetComponent<ListButtonArt>().Mark(button.name == "Compare_" + comparedOwner);
            UpdateEquipmentCards(equipmentCards, comparedOwner);
        }

        // 장비 상점과 공방의 슬롯 표시는 동일한 순서를 사용하며 장착·구매를 실행하지 않습니다.
        internal static Text[] CreateEquipmentCards(Transform parent, Font font, int width, int top)
        {
            string[] slots = { "무기", "방호구", "마도핵", "길 매개체" };
            var labels = new Text[slots.Length];
            for (int index = 0; index < slots.Length; index++)
            {
                var card = AddSurface(parent, "EquipmentIntegrated/ItemRow_Normal",
                    new Vector2(0, -top - index * 62), new Vector2(width, 55));
                card.name = "EquipmentSlot_" + index;
                var caption = CreateText(card, "Slot", font, 14, TextAnchor.MiddleLeft,
                    new Vector2(13, -5), new Vector2(width - 26, 18));
                caption.text = slots[index];
                caption.color = new Color(.86f, .76f, .53f);
                labels[index] = CreateText(card, "Item", font, 18, TextAnchor.MiddleLeft,
                    new Vector2(13, -23), new Vector2(width - 26, 26));
                labels[index].resizeTextForBestFit = true;
                labels[index].resizeTextMinSize = 12;
                labels[index].resizeTextMaxSize = 18;
            }
            return labels;
        }

        internal static void UpdateEquipmentCards(Text[] cards, string owner)
        {
            var loadout = EquipmentService.GetLoadout(owner);
            cards[0].text = ItemName(loadout?.Weapon);
            cards[1].text = ItemName(loadout?.Armor);
            cards[2].text = ItemName(loadout?.Core);
            cards[3].text = ItemName(EquipmentService.PathItem(owner));
        }

        private static string ItemName(string id) => ItemCatalog.TryGet(id, out var item) ? item.DisplayName : "빈 슬롯";

        private static Text CreateText(Transform parent, string name, Font font, int size, TextAnchor alignment, Vector2 position, Vector2 dimensions)
        {
            GameObject obj = new GameObject(name, typeof(Text)); obj.transform.SetParent(parent, false); Text text = obj.GetComponent<Text>(); text.font = font; text.fontSize = size; text.color = Color.white; text.alignment = alignment; text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Overflow;
            RectTransform rect = text.rectTransform; rect.anchorMin = new Vector2(0f, 1f); rect.anchorMax = new Vector2(0f, 1f); rect.pivot = new Vector2(0f, 1f); rect.anchoredPosition = position; rect.sizeDelta = dimensions; return text;
        }

        private static Button CreateButton(Transform parent, string name, string labelText, Vector2 position, Vector2 dimensions)
        {
            GameObject obj = new GameObject(name, typeof(Image), typeof(Button)); obj.transform.SetParent(parent, false); obj.GetComponent<Image>().color = new Color(.15f, .23f, .34f, 1f);
            RectTransform rect = obj.GetComponent<RectTransform>(); rect.anchorMin = new Vector2(0f, 1f); rect.anchorMax = new Vector2(0f, 1f); rect.pivot = new Vector2(0f, 1f); rect.anchoredPosition = position; rect.sizeDelta = dimensions;
            Text label = CreateText(obj.transform, "Label", Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"), 22, TextAnchor.MiddleCenter, Vector2.zero, dimensions); label.text = labelText; RectTransform lr = label.rectTransform; lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one; lr.pivot = new Vector2(.5f, .5f); lr.offsetMin = Vector2.zero; lr.offsetMax = Vector2.zero; return obj.GetComponent<Button>();
        }

        private static Image CreateImage(Transform parent, string name, Sprite sprite, Color color, Vector2 position, Vector2 dimensions)
        {
            GameObject obj = new GameObject(name, typeof(Image)); obj.transform.SetParent(parent, false); Image image = obj.GetComponent<Image>(); image.sprite = sprite; image.color = color; image.preserveAspect = true;
            RectTransform rect = image.rectTransform; rect.anchorMin = new Vector2(0f, 1f); rect.anchorMax = new Vector2(0f, 1f); rect.pivot = new Vector2(0f, 1f); rect.anchoredPosition = position; rect.sizeDelta = dimensions; return image;
        }
    }
}
