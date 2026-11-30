using ProjectLimitless.Core;
using ProjectLimitless.Player;
using ProjectLimitless.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace ProjectLimitless.World
{
    /// <summary>심부 입구의 정비 지점입니다. 필드 위험, 체크포인트 및 퀘스트는 기존 흐름에서 관리합니다.</summary>
    internal sealed class DeepCorePreparation : MonoBehaviour
    {
        private enum Role { Supply, Healer, Party, Pets, Portal }
        private Role role;
        private GameObject hint;
        private InputAction interact;
        private PlayerController player;
        internal bool IsPartyFacility => role == Role.Party && isActiveAndEnabled && Chapter2Main20Flow.Unlocked;

        internal static void Install(Transform parent)
        {
            Add(Role.Supply, new Vector2(6.2f, -2f), "보급 상인", "VillageNpcSprites/Eldiran/OGA03_GeneralShop_Original_Approved");
            Add(Role.Healer, new Vector2(4.35f, -2f), "치유사", "VillageNpcSprites/Eldiran/OGA06_Healer_Original_Approved");
            Add(Role.Party, new Vector2(4.35f, -3.65f), "파티 관리인", "VillageNpcSprites/Eldiran/OGA10_PartyManager_HandFix_v2_Approved");
            Add(Role.Pets, new Vector2(6.2f, -3.65f), "펫 교체 담당", "VillageNpcSprites/Eldiran/Arbel_PetManagement");
            Add(Role.Portal, new Vector2(8.05f, -3.65f), "포탈 · 비활성", "Main25Environment/F3_FlushStone_EdgeMarker_v2_256x128_RGBA_CANDIDATE");

            void Add(Role kind, Vector2 position, string label, string path)
            {
                var site = new GameObject(label, typeof(SpriteRenderer), typeof(DeepCorePreparation));
                site.transform.SetParent(parent, false);
                site.transform.position = position;
                var renderer = site.GetComponent<SpriteRenderer>();
                renderer.sprite = Resources.Load<Sprite>(path);
                renderer.sortingOrder = 3;
                var service = site.GetComponent<DeepCorePreparation>();
                service.role = kind;
                var text = new GameObject("ServiceHint", typeof(TextMesh)).GetComponent<TextMesh>();
                text.transform.SetParent(site.transform, false);
                text.transform.localPosition = new Vector3(0, 1.28f);
                text.anchor = TextAnchor.MiddleCenter;
                text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                text.GetComponent<MeshRenderer>().sharedMaterial = text.font.material;
                text.GetComponent<MeshRenderer>().sortingOrder = 4;
                text.fontSize = 32;
                text.characterSize = .09f;
                text.text = label + " [E/F · A]";
                service.hint = text.gameObject;
                service.hint.SetActive(false);
            }
        }

        private void Awake()
        {
            interact = new InputAction("DeepCorePreparation", InputActionType.Button);
            interact.AddBinding("<Keyboard>/e");
            interact.AddBinding("<Keyboard>/f");
            interact.AddBinding("<Gamepad>/buttonSouth");
            interact.performed += _ => TryInteract();
        }

        private void OnEnable() => interact.Enable();
        private void OnDisable() => interact.Disable();
        private void OnDestroy() => interact.Dispose();

        private bool IsNear()
        {
            if (!Chapter2Main20Flow.Unlocked || WorldModalState.IsOpen) return false;
            if (player == null) player = FindAnyObjectByType<PlayerController>();
            return player != null && Vector2.Distance(player.transform.position, transform.position) < .78f;
        }

        private void Update()
        {
            bool near = IsNear();
            hint.SetActive(near);
            if (!near || Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame ||
                Camera.main == null || EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
            Vector2 click = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            if (Vector2.Distance(click, transform.position) < .65f) TryInteract();
        }

        internal bool TryInteract()
        {
            if (!IsNear() || Time.frameCount == Chapter2Main20Flow.BlockedFrame) return false;
            switch (role)
            {
                case Role.Supply:
                    ShopPresenter.OpenCatalog("ShopDefinitions/DeepCoreSupply", transform);
                    break;
                case Role.Healer:
                    Main21ChoicePanel.Show("파티의 HP와 MP를 회복하시겠습니까?", new[] { "회복", "취소" }, choice =>
                    {
                        if (choice != 0) return;
                        PartyResourceService.HealPartyFully();
                        Chapter2Main20Flow.Save();
                        QuestHudPresenter.Notify("파티의 HP와 MP를 회복했습니다.");
                    });
                    break;
                case Role.Party:
                    return PartyManagementPresenter.OpenAt(transform);
                case Role.Pets:
                    PetFacilityPresenter.OpenManagement(transform);
                    break;
                case Role.Portal:
                    QuestHudPresenter.Notify("포탈 장치는 비활성 상태입니다.");
                    break;
            }
            return true;
        }
    }
}
