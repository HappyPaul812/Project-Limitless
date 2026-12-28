using System.Linq;
using ProjectLimitless.Core;
using ProjectLimitless.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectLimitless.UI
{
    /// <summary>승인된 공방 화면의 부품과 배치를 하나의 목록에 연결합니다. 매개체 선택에도 같은 실행 버튼을 씁니다.</summary>
    public sealed class WorkshopPresenter : MonoBehaviour
    {
        private const string Art = "EquipmentIntegrated/";
        private const string Shared = "SkillListV2/";
        private Transform frame;
        private Transform ownerButtons;
        private RectTransform rows;
        private ScrollRect scroll;
        private Text details;
        private Text recipeCost;
        private Text status;
        private Text[] equipmentCards;
        private Text comparison;
        private Button craft;
        private string owner = PartyResourceService.PlayerCharacterId;
        private WorkshopRecipe selected;

        public static bool TryInteract(Transform player)
        {
            if (player.gameObject.scene.name != "World_Chapter4_Workshop") return false;
            var markers = GameObject.Find("연결 예정 위치");
            var station = markers != null ? markers.transform.Find("craft_station") : null;
            if (station == null || ((Vector2)(station.position - player.position)).sqrMagnitude > 1.25f * 1.25f)
                return false;
            return Open();
        }

        public static bool Open(string title = "엘디온 공방")
        {
            if (SceneManager.GetActiveScene().name == "Battle") return false;
            var presenter = new GameObject("WorkshopPresenter", typeof(RectTransform)).AddComponent<WorkshopPresenter>();
            if (!WorldModalState.TryAcquire(presenter))
            {
                Destroy(presenter.gameObject);
                return false;
            }
            PlayerController.SetMovementLocked(presenter, true);
            presenter.Build(title);
            return true;
        }

        private void OnDestroy()
        {
            PlayerController.SetMovementLocked(this, false);
            WorldModalState.Release(this);
        }

        private void Update()
        {
            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true ||
                Gamepad.current?.buttonEast.wasPressedThisFrame == true) Close();
        }

        private void Close()
        {
            if (EventSystem.current?.currentSelectedGameObject?.transform.IsChildOf(transform) == true)
                EventSystem.current.SetSelectedGameObject(null);
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        private static Font Font => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        private static Text Label(Transform parent, string label, int fontSize, Vector2 pos, Vector2 size)
        {
            var text = InventoryPresenter.CreateText(parent, "Text", Font, fontSize, TextAnchor.MiddleLeft, pos, size);
            text.text = label;
            text.raycastTarget = false;
            return text;
        }

        private static Button Button(Transform parent, string label, string art, Vector2 pos, Vector2 size)
        {
            var button = InventoryPresenter.CreateButton(parent, label, label, pos, size);
            button.GetComponentInChildren<Text>().raycastTarget = false;
            ListButtonArt.Bind(button, art);
            return button;
        }

        private void Build(string title)
        {
            InventoryPresenter.EnsureEventSystem();
            gameObject.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            GetComponent<Canvas>().sortingOrder = 32;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0;
            gameObject.AddComponent<GraphicRaycaster>();
            var fixedFrame = InventoryPresenter.CreateContainer(transform, "CraftReference", Vector2.zero, new Vector2(1280, 720));
            var reference = (RectTransform)fixedFrame;
            reference.anchorMin = reference.anchorMax = reference.pivot = new Vector2(.5f, .5f);
            reference.anchoredPosition = Vector2.zero;
            frame = InventoryPresenter.CreatePanel(fixedFrame, "Workshop", new Vector2(120f/1280f, 35f/720f),
                new Vector2(1160f/1280f, 685f/720f)).transform;
            ListButtonArt.Surface(frame.GetComponent<Image>(), Shared + "Panel_Outer");
            Label(frame, title, 33, new Vector2(28, -20), new Vector2(350, 56));
            Label(frame, "클릭 · 방향키 / 패드 · Enter / A · Esc / B", 15, new Vector2(24, -623), new Vector2(990, 22));
            var close = Button(frame, "닫기", Shared + "Close", new Vector2(714, -562), new Vector2(298, 54));
            close.onClick.AddListener(Close);
            if (!WorkshopRecipes.IsUnlocked)
            {
                Label(frame, "Main33 완료 후 제작을 이용할 수 있습니다.", 25, new Vector2(28, -205), new Vector2(900, 90));
                close.Select();
                return;
            }

            // 세 칸으로 현재 장비, 제작 대상·재료, 결과 비교를 나눠 기존 제작 계약을 읽기 쉽게 표시합니다.
            CreateColumn("CurrentEquipment", 24, 304);
            CreateColumn("RecipeColumn", 345, 342);
            CreateColumn("ComparisonColumn", 704, 312);
            Transform equipment = InventoryPresenter.CreateContainer(frame, "EquipmentSlots",
                new Vector2(42, -206), new Vector2(271, 280));
            equipmentCards = ShopPresenter.CreateEquipmentCards(equipment,
                Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"), 271, 0);
            comparison = Label(frame, string.Empty, 20, new Vector2(720, -210), new Vector2(280, 230));
            comparison.alignment = TextAnchor.UpperLeft;
            Label(frame, "현재 장비 · 4슬롯", 23, new Vector2(42, -159), new Vector2(275, 46));
            ownerButtons = InventoryPresenter.CreateContainer(frame, "Characters", new Vector2(24, -100), new Vector2(960, 38));
            Label(frame, "제작 목록", 23, new Vector2(359, -159), new Vector2(318, 46));
            Label(frame, "결과와 비교", 23, new Vector2(720, -159), new Vector2(276, 46));
            details = Label(frame, string.Empty, 17, new Vector2(359, -399), new Vector2(311, 105));
            recipeCost = Label(frame, string.Empty, 17, new Vector2(720, -450), new Vector2(280, 52));
            recipeCost.fontStyle = FontStyle.Bold;
            details.verticalOverflow = VerticalWrapMode.Truncate;
            details.alignment = TextAnchor.UpperLeft;
            status = Label(frame, string.Empty, 18, new Vector2(32, -514), new Vector2(960, 40));
            craft = Button(frame, "제작", Art + "PrimaryAction", new Vector2(32, -562), new Vector2(584, 54));
            craft.onClick.AddListener(ExecuteSelected);
            BuildList();
            BuildOwners();
            LoadRecipes();
        }

        private void BuildOwners()
        {
            var owners = EquipmentService.GetOwners();
            for (int i = 0; i < owners.Length; i++)
            {
                string id = owners[i];
                string name = id == PartyResourceService.PlayerCharacterId ? GameSessionData.PlayerName : CompanionCatalog.Find(id).DisplayName;
                var button = Button(ownerButtons, name, Shared + "Character", new Vector2(i * 154, 0), new Vector2(145, 38));
                button.onClick.AddListener(() =>
                {
                    owner = id;
                    foreach (Transform child in ownerButtons)
                        child.GetComponent<ListButtonArt>().Mark(child == button.transform);
                    LoadRecipes();
                });
                button.GetComponent<ListButtonArt>().Mark(id == owner);
            }
        }

        private void BuildList()
        {
            var holder = InventoryPresenter.CreateContainer(frame, "RecipeScroll", new Vector2(355, -208), new Vector2(319, 177));
            scroll = holder.gameObject.AddComponent<ScrollRect>();
            var viewport = InventoryPresenter.CreateContainer(holder, "Viewport", Vector2.zero, new Vector2(319, 177));
            viewport.gameObject.AddComponent<RectMask2D>();
            viewport.gameObject.AddComponent<Image>().color = Color.clear;
            rows = (RectTransform)InventoryPresenter.CreateContainer(viewport, "Rows", Vector2.zero, new Vector2(302, 177));
            scroll.viewport = (RectTransform)viewport;
            scroll.content = rows;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 48;
            ListButtonArt.AddScrollbar(scroll, Shared, -5);
        }

        private void LoadRecipes()
        {
            foreach (Transform child in rows)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
            var recipes = WorkshopRecipes.ForCharacter(owner).ToArray();
            rows.sizeDelta = new Vector2(302, Mathf.Max(177, 56 * recipes.Length));
            rows.anchoredPosition = Vector2.zero;
            selected = recipes.FirstOrDefault();
            for (int i = 0; i < recipes.Length; i++)
            {
                var recipe = recipes[i];
                int row = i;
                var button = Button(rows, Title(recipe), Art + "ItemRow", new Vector2(0, -56 * i), new Vector2(302, 48));
                var art = button.GetComponent<ListButtonArt>();
                art.Mark(recipe == selected);
                art.Focused = () =>
                {
                    float bottom = row * 56 + 48;
                    float y = Mathf.Clamp(rows.anchoredPosition.y, bottom - 177, row * 56);
                    rows.anchoredPosition = new Vector2(0, Mathf.Max(0, y));
                };
                button.onClick.AddListener(() =>
                {
                    selected = recipe;
                    foreach (Transform child in rows)
                        if (child.gameObject.activeSelf)
                            child.GetComponent<ListButtonArt>().Mark(child == button.transform);
                    status.text = string.Empty;
                    RefreshSelected();
                });
                if (i == 0) button.Select();
            }
            status.text = string.Empty;
            RefreshSelected();
        }

        private string Title(WorkshopRecipe recipe)
        {
            if (recipe.IsUpgrade) return "길의 매개체 강화";
            string name = ItemCatalog.TryGet(recipe.Result, out var item) ? item.DisplayName : recipe.Result;
            return recipe.Materials.Any(m => m.Id == "material_eternal_frost_crystal")
                ? $"{name} ({(recipe.Materials.Any(m => m.Id == "material_insulation_gear") ? "대체" : "기본")})" : name;
        }

        private void RefreshSelected()
        {
            craft.GetComponentInChildren<Text>().text = selected?.IsUpgrade == true ? "업그레이드" : "제작";
            craft.interactable = WorkshopRecipes.CanCraft(owner, selected);
            var loadout = EquipmentService.GetLoadout(owner);
            ShopPresenter.UpdateEquipmentCards(equipmentCards, owner);
            if (selected == null) { details.text = comparison.text = recipeCost.text = string.Empty; return; }
            string preview = string.Empty;
            if (selected.IsUpgrade)
            {
                string current = EquipmentService.PathItem(owner);
                bool upgraded = EquipmentService.PathUpgrade(owner) > 0;
                string advanced = upgraded ? current : current?.Replace("_t0", "_t4");
                if (ItemCatalog.TryGet(current, out var baseItem) && ItemCatalog.TryGet(advanced, out var upgradedItem))
                    preview = upgraded ? $"{upgradedItem.DisplayName} · 강화 완료" :
                        $"{baseItem.DisplayName} → {upgradedItem.DisplayName}\n{baseItem.EffectPreview} → {upgradedItem.EffectPreview}";
                if (upgraded) craft.GetComponentInChildren<Text>().text = "업그레이드 완료";
            }
            else if (ItemCatalog.TryGet(selected.Result, out var result))
            {
                bool core = result.ItemId.StartsWith("equip_core_", System.StringComparison.Ordinal);
                string currentId = core ? loadout?.Core : loadout?.Weapon;
                string currentEffect = ItemCatalog.TryGet(currentId, out var current) ? current.EffectPreview : string.Empty;
                string comparisonText = string.IsNullOrEmpty(currentEffect) ? result.EffectPreview
                    : $"{currentEffect} → {result.EffectPreview}";
                preview = $"현재 {(core ? "마도핵" : "무기")}: {EquipmentName(currentId)}\n제작 결과: {result.DisplayName}\n{comparisonText}";
            }
            var materials = selected.Materials.Select(material =>
            {
                string name = ItemCatalog.TryGet(material.Id, out var def) ? def.DisplayName : material.Id;
                return $"{name}  {InventoryService.GetItemCount(material.Id)}/{material.Count}";
            });
            details.text = $"필요 재료\n{string.Join("\n", materials)}";
            // 결과 비교와 비용을 다른 줄에 두어 긴 효과 설명도 재료·비용을 밀어내지 않습니다.
            recipeCost.text = $"비용 {selected.Price}T · 보유 {EconomyService.GetCurrency()}T";
            comparison.text = $"{Title(selected)}\n\n{preview}\n\n성공률 100%";
        }

        private void CreateColumn(string name, int x, int width)
        {
            var image = ListButtonArt.Decorate(frame, Shared + "Panel_Library");
            image.name = name;
            var rect = image.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, -154);
            rect.sizeDelta = new Vector2(width, 358);
            ListButtonArt.Surface(image, Shared + "Panel_Library");
        }

        private static string EquipmentName(string itemId) =>
            ItemCatalog.TryGet(itemId, out var item) ? item.DisplayName : "빈 슬롯";

        private void ExecuteSelected()
        {
            bool completed = WorkshopRecipes.TryCraft(owner, selected);
            RefreshSelected();
            status.text = completed ? (selected.IsUpgrade ? "선택한 캐릭터의 매개체를 강화했습니다." : "제작품을 공용 가방에 넣었습니다.")
                : "재료·탈렌트·가방 공간 또는 저장 상태를 확인하세요.";
        }
    }
}
