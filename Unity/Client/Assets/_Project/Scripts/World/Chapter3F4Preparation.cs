using System;
using ProjectLimitless.Core;
using ProjectLimitless.Player;
using ProjectLimitless.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectLimitless.World
{
    /// <summary>피난이 끝난 원정 쉼터에서 보스전 전 준비에 필요한 네 곳만 제공합니다.</summary>
    internal static class Chapter3F4Preparation
    {
        internal static void InstallSites(Action<Main23Site.Kind, Vector2, string> site)
        {
            // 폭 4.5 WU인 중앙 동선과 서쪽 바람막이 입구를 비워 두고, 갈라진 길 가장자리에 둡니다.
            site(Main23Site.Kind.F4Healer, new Vector2(-3.1f, -6.25f), "원정 치유사 · HP/MP 회복");
            site(Main23Site.Kind.F4Party, new Vector2(3.2f, -7.8f), "파티 관리인");
            site(Main23Site.Kind.F4Pets, new Vector2(3.2f, -.3f), "펫 교체 담당");
            site(Main23Site.Kind.F4Supply, new Vector2(3.2f, -2.75f), "간이 보급 상인");
            site(Main23Site.Kind.F4Portal, new Vector2(-3.35f, -1.8f), "포탈 장치 · 비활성");
        }

        internal static bool Available(Main23Site.Kind kind) => VisualPath(kind) == null || Chapter3Main26Flow.Completed;

        internal static SpriteRenderer AttachVisual(Main23Site site)
        {
            string path = VisualPath(site.SiteKind);
            if (path == null) return null;
            var sprite = Resources.Load<Sprite>(path);
            if (sprite == null) return null;
            var marker = new GameObject("원정 서비스 외형", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
            marker.transform.SetParent(site.transform, false);
            marker.sprite = sprite;
            marker.sortingOrder = 3;
            marker.enabled = Available(site.SiteKind);
            return marker;
        }

        static string VisualPath(Main23Site.Kind kind) => kind switch
        {
            Main23Site.Kind.F4Healer => "VillageNpcSprites/Eldiran/OGA06_Healer_Original_Approved",
            Main23Site.Kind.F4Party => "VillageNpcSprites/Eldiran/OGA10_PartyManager_HandFix_v2_Approved",
            Main23Site.Kind.F4Pets => "VillageNpcSprites/Eldiran/Arbel_PetManagement",
            Main23Site.Kind.F4Supply => "VillageNpcSprites/Eldiran/OGA03_GeneralShop_Original_Approved",
            Main23Site.Kind.F4Portal => "Main25Environment/F3_FlushStone_EdgeMarker_v2_256x128_RGBA_CANDIDATE",
            _ => null
        };

        internal static void AttachCampProps(Transform parent)
        {
            var props = new GameObject("원정 쉼터 주민과 야외 모닥불", typeof(F4CampProps));
            props.transform.SetParent(parent, false);
        }

        internal static bool TryInteract(Main23Site site)
        {
            if (!Chapter3Main26Flow.Completed || SceneManager.GetActiveScene().name != Chapter3Main26Flow.SceneId)
                return false;

            switch (site.SiteKind)
            {
                case Main23Site.Kind.F4Healer:
                    Main21ChoicePanel.Show("파티의 HP와 MP를 회복하시겠습니까?", new[] { "회복", "취소" }, choice =>
                    {
                        if (choice != 0) return;
                        PartyResourceService.HealPartyFully();
                        Chapter3Main23Flow.Save();
                        QuestHudPresenter.Notify("파티의 HP와 MP를 회복했습니다.");
                    });
                    return true;
                case Main23Site.Kind.F4Party:
                    PartyManagementPresenter.OpenAt(site.transform);
                    return true;
                case Main23Site.Kind.F4Pets:
                    PetFacilityPresenter.OpenManagement(site.transform);
                    return true;
                case Main23Site.Kind.F4Supply:
                    ShopPresenter.OpenCatalog("ShopDefinitions/F4ExpeditionSupply", site.transform);
                    return true;
                case Main23Site.Kind.F4Portal:
                    QuestHudPresenter.Notify("포탈 장치는 비활성 상태입니다.");
                    return true;
                default:
                    return false;
            }
        }
    }

    // 승인 외형은 기존 마을 역할과 별개의 무명 원정 주민으로 쓰고, 동선에 충돌체를 두지 않습니다.
    internal sealed class F4CampProps : MonoBehaviour
    {
        private void Start()
        {
            Place("VillageNpcSprites/Eldiran/OGA07_Resident01_HandFix_v2_Approved", new Vector2(-3.02f,-3.95f), "원정 주민");
            Place("Main26F4/Campfire", new Vector2(4.15f,-5.5f), "야외 모닥불");
            Update();
        }

        private void Update()
        {
            bool ready = Chapter3Main26Flow.Completed;
            for (int i = 0; i < transform.childCount; i++)
                if (transform.GetChild(i).gameObject.activeSelf != ready)
                    transform.GetChild(i).gameObject.SetActive(ready);
        }

        private void Place(string path, Vector2 position, string label)
        {
            var sprite = Resources.Load<Sprite>(path);
            if (sprite == null) return;
            var renderer = new GameObject(label,typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
            renderer.transform.SetParent(transform,false);
            renderer.transform.position = position;
            renderer.sprite = sprite;
            renderer.sortingOrder = 3;
        }
    }
}
