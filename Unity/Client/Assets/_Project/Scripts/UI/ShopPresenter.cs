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
        private RectMask2D equipmentMask;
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

            equipmentScroll.enabled = IsEquipmentShop;
            equipmentMask.enabled = IsEquipmentShop;
            var itemRect = (RectTransform)itemList;
            itemRect.sizeDelta = new Vector2(430f, Mathf.Max(352f, displayedItems.Count * 92f));
            itemRect.anchoredPosition = Vector2.zero;
            messageLabel.rectTransform.anchoredPosition = new Vector2(30f, IsEquipmentShop ? -470f : -380f);
            messageLabel.rectTransform.sizeDelta = new Vector2(430f, IsEquipmentShop ? 48f : 90f);
            for (int i = 0; i < displayedItems.Count; i++)
            {
                ItemDefinition item = displayedItems[i];
                int index = itemButtons.Count;
                string rowLabel = tradeMode == TradeMode.Sell
                    ? $"{item.DisplayName}  ×{InventoryService.GetItemCount(item.ItemId)}"
                    : item.DisplayName;
                Button row = CreateButton(itemList, "Item_" + item.ItemId, rowLabel, new Vector2(0f, -index * 92f), new Vector2(430f, 82f));
                Sprite itemIcon = item.Icon;
                Color iconTint = item.IconTint;
                Image icon = CreateImage(row.transform, "Icon", itemIcon, iconTint, new Vector2(18f, 9f), new Vector2(64f, 64f));
                icon.raycastTarget = false;
                Text label = row.GetComponentInChildren<Text>();
                RectTransform labelRect = label.rectTransform;
                labelRect.anchorMin = Vector2.zero;
                labelRect.anchorMax = Vector2.one;
                labelRect.offsetMin = new Vector2(96f, 8f);
                labelRect.offsetMax = new Vector2(-12f, -8f);
                label.alignment = TextAnchor.MiddleLeft;
                int captured = index;
                row.onClick.AddListener(() => SelectItem(captured));
                itemButtons.Add(row);
                focusOrder.Add(row);
            }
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
            currencyLabel.text = CurrencyPresentation.FormatAmount(EconomyService.GetCurrency());
            bool buying = tradeMode == TradeMode.Buy;
            buyModeButton.GetComponentInChildren<Text>().text = buying ? "[구매]" : "구매";
            sellModeButton.GetComponentInChildren<Text>().text = buying ? "판매" : "[판매]";
            buyButton.gameObject.SetActive(buying);
            sellButton.gameObject.SetActive(!buying);
            if (selectedItem == null)
            {
                detailsLabel.text = buying ? "구매할 상품이 없습니다." : "판매할 수 있는 아이템이 없습니다.";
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
            detailsLabel.text = buying
                ? $"{selectedItem.DisplayName}\n{selectedItem.Description}{effect}\n\n보유: {count}\n구매 단가: {CurrencyPresentation.FormatAmount(selectedItem.BuyPrice)}\n선택 수량: {tradeQuantity}\n총 구매가:\n{CurrencyPresentation.FormatAmount(totalBuy)} ({(canBuy ? "가능" : "불가")})"
                : $"{selectedItem.DisplayName}\n{selectedItem.Description}\n\n보유: {count}\n판매 단가: {CurrencyPresentation.FormatAmount(ShopService.SellPrice(selectedItem))}\n선택 수량: {tradeQuantity}\n총 판매가:\n{CurrencyPresentation.FormatAmount(totalSell)} ({(canSell ? "가능" : "불가")})";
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
            if (!IsEquipmentShop || equipmentScroll == null) return;
            var selected = EventSystem.current?.currentSelectedGameObject;
            int index = itemButtons.FindIndex(button => button != null && button.gameObject == selected);
            if (index < 0 || selected == lastShownEquipmentItem) return;
            lastShownEquipmentItem = selected;
            // 키보드·패드 포커스가 화면 밖으로 이동해도 해당 품목을 바로 확인할 수 있게 합니다.
            float top = index * 92f;
            RectTransform content = (RectTransform)itemList;
            float y = content.anchoredPosition.y;
            float viewport = equipmentScroll.viewport.rect.height;
            if (top < y) y = top;
            if (top + 82f > y + viewport) y = top + 82f - viewport;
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
            Canvas canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 20;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1280, 720);
            panel = CreatePanel(canvasObject.transform, "ShopPanel", new Vector2(0.15f, 0.1f), new Vector2(0.85f, 0.9f));
            titleLabel = CreateText(panel.transform, "Title", font, 32, TextAnchor.MiddleLeft, new Vector2(30f, -72f), new Vector2(430f, 58f));
            currencyIcon = CreateImage(panel.transform, "CurrencyIcon", null, Color.white, new Vector2(585f, -62f), new Vector2(42f, 42f));
            currencyLabel = CreateText(panel.transform, "Currency", font, 25, TextAnchor.MiddleLeft, new Vector2(638f, -68f), new Vector2(220f, 52f));
            var holder = InventoryPresenter.CreateContainer(panel.transform, "ItemListViewport", new Vector2(30f, -115f), new Vector2(430f, 352f));
            holder.gameObject.AddComponent<Image>().color = Color.clear;
            equipmentMask = holder.gameObject.AddComponent<RectMask2D>();
            equipmentScroll = holder.gameObject.AddComponent<ScrollRect>();
            equipmentScroll.viewport = (RectTransform)holder;
            equipmentScroll.horizontal = false;
            equipmentScroll.movementType = ScrollRect.MovementType.Clamped;
            equipmentScroll.scrollSensitivity = 48f;
            itemList = InventoryPresenter.CreateContainer(holder, "ItemList", Vector2.zero, new Vector2(430f, 352f));
            equipmentScroll.content = (RectTransform)itemList;
            detailsLabel = CreateText(panel.transform, "Details", font, 21, TextAnchor.UpperLeft, new Vector2(490f, -125f), new Vector2(370f, 285f));
            buyModeButton = CreateButton(panel.transform, "BuyModeButton", "[구매]", new Vector2(490f, -390f), new Vector2(170f, 48f)); buyModeButton.onClick.AddListener(() => SelectTradeMode(true));
            sellModeButton = CreateButton(panel.transform, "SellModeButton", "판매", new Vector2(680f, -390f), new Vector2(170f, 48f)); sellModeButton.onClick.AddListener(() => SelectTradeMode(false));
            quantityLabel = CreateText(panel.transform, "Quantity", font, 27, TextAnchor.MiddleCenter, new Vector2(490f, -446f), new Vector2(170f, 54f));
            decreaseButton = CreateButton(panel.transform, "DecreaseQuantityButton", "−", new Vector2(680f, -446f), new Vector2(54f, 54f)); decreaseButton.onClick.AddListener(() => AdjustQuantity(-1));
            increaseButton = CreateButton(panel.transform, "IncreaseQuantityButton", "+", new Vector2(744f, -446f), new Vector2(54f, 54f)); increaseButton.onClick.AddListener(() => AdjustQuantity(1));
            maxButton = CreateButton(panel.transform, "MaxQuantityButton", "최대", new Vector2(808f, -446f), new Vector2(54f, 54f)); maxButton.onClick.AddListener(SetMaximumQuantity);
            messageLabel = CreateText(panel.transform, "Message", font, 21, TextAnchor.MiddleCenter, new Vector2(30f, -380f), new Vector2(430f, 90f)); messageLabel.color = new Color(1f, .85f, .35f);
            buyButton = CreateButton(panel.transform, "BuyButton", "구매", new Vector2(220f, -520f), new Vector2(180f, 58f)); buyButton.onClick.AddListener(Buy);
            sellButton = CreateButton(panel.transform, "SellButton", "판매", new Vector2(220f, -520f), new Vector2(180f, 58f)); sellButton.onClick.AddListener(Sell);
            closeButton = CreateButton(panel.transform, "CloseButton", "닫기", new Vector2(620f, -520f), new Vector2(180f, 58f)); closeButton.onClick.AddListener(Close);
            expansionTicket = CreateButton(panel.transform, "BuyBagExpansionTicket", "가방 확장권",
                new Vector2(407f, -520f), new Vector2(206f, 58f));
            expansionTicket.onClick.AddListener(BuyExpansionTicket);
            Image guideStrip = ListButtonArt.Decorate(panel.transform, "Chapter4Shop/GuideStrip");
            RectTransform strip = guideStrip.rectTransform;
            strip.anchorMin = new Vector2(0f, 1f);
            strip.anchorMax = new Vector2(1f, 1f);
            strip.pivot = new Vector2(.5f, 1f);
            strip.sizeDelta = new Vector2(-60f, 32f);
            strip.anchoredPosition = new Vector2(0f, -28f);
            Text guide = CreateText(strip, "Controls", font, 16, TextAnchor.MiddleCenter, Vector2.zero, Vector2.zero);
            guide.rectTransform.anchorMax = Vector2.one;
            guide.rectTransform.offsetMin = guide.rectTransform.offsetMax = Vector2.zero;
            guide.text = "마우스 클릭 실행 · Tab / Shift+Tab · 방향 / 패드 · Enter / A · Esc / B";
            guide.raycastTarget = false;
            panel.SetActive(false);
        }

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            InputSystemUIInputModule module = new GameObject("EventSystem", typeof(EventSystem)).AddComponent<InputSystemUIInputModule>(); module.AssignDefaultActions();
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 min, Vector2 max)
        {
            GameObject obj = new GameObject(name, typeof(Image)); obj.transform.SetParent(parent, false); obj.GetComponent<Image>().color = new Color(.035f, .055f, .09f, .98f);
            RectTransform rect = obj.GetComponent<RectTransform>(); rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero; return obj;
        }

        private static Text CreateText(Transform parent, string name, Font font, int size, TextAnchor alignment, Vector2 position, Vector2 dimensions)
        {
            GameObject obj = new GameObject(name, typeof(Text)); obj.transform.SetParent(parent, false); Text text = obj.GetComponent<Text>(); text.font = font; text.fontSize = size; text.color = Color.white; text.alignment = alignment; text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Overflow;
            RectTransform rect = text.rectTransform; rect.anchorMin = new Vector2(0f, 1f); rect.anchorMax = new Vector2(0f, 1f); rect.pivot = new Vector2(0f, 1f); rect.anchoredPosition = position; rect.sizeDelta = dimensions; return text;
        }

        private static Button CreateButton(Transform parent, string name, string labelText, Vector2 position, Vector2 dimensions)
        {
            GameObject obj = new GameObject(name, typeof(Image), typeof(Button), typeof(Outline)); obj.transform.SetParent(parent, false); obj.GetComponent<Image>().color = new Color(.15f, .23f, .34f, 1f); Outline outline = obj.GetComponent<Outline>(); outline.effectColor = new Color(.85f, .68f, .28f, .8f); outline.effectDistance = new Vector2(2f, -2f);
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
