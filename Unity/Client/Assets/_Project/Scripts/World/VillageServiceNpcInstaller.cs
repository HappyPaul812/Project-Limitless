using System;
using ProjectLimitless.Core;
using ProjectLimitless.NPC;
using ProjectLimitless.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectLimitless.World
{
    /// <summary>승인 원화를 가진 서비스만 런타임에 배치해 기존 씬·퀘스트·통행로를 보존합니다.</summary>
    internal sealed class VillageServiceNpcInstaller : MonoBehaviour
    {
        private const string RootName = "ApprovedVillageServices";

        private readonly struct Site
        {
            public readonly string Id;
            public readonly VillageNpcRoleType Role;
            public readonly Vector2 Position;

            public Site(string id, VillageNpcRoleType role, float x, float y)
            { Id = id; Role = role; Position = new Vector2(x, y); }
        }

        private static readonly Site[] Starter =
        {
            new("starter-village-crafting", VillageNpcRoleType.Crafting, -3.4f, -4.6f)
        };
        private static readonly Site[] Arbel =
        {
            new("arbel-bank", VillageNpcRoleType.Bank, -8.3f, 3.2f),
            new("arbel-equipment-shop", VillageNpcRoleType.EquipmentShop, 4f, -5.8f),
            new("arbel-crafting", VillageNpcRoleType.Crafting, -4.1f, -5.5f)
        };
        private static readonly Site[] Frostway =
        {
            new("frostway-bank", VillageNpcRoleType.Bank, -10f, -5.5f),
            new("frostway-equipment-shop", VillageNpcRoleType.EquipmentShop, 10f, -5.5f),
            new("frostway-crafting", VillageNpcRoleType.Crafting, 4.5f, 5.5f)
        };

        private Site[] sites;
        private GameObject crafting;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            SceneManager.sceneLoaded -= Install;
            SceneManager.sceneLoaded += Install;
        }

        private static void Install(Scene scene, LoadSceneMode mode)
        {
            Site[] definitions = scene.name switch
            {
                "World_StarterVillage" => Starter,
                "Arbel" => Arbel,
                "World_FrostwayVillage" => Frostway,
                _ => null
            };
            if (definitions == null || Array.Exists(scene.GetRootGameObjects(), root => root.name == RootName)) return;
            var owner = new GameObject(RootName);
            SceneManager.MoveGameObjectToScene(owner, scene);
            var installer = owner.AddComponent<VillageServiceNpcInstaller>();
            installer.sites = definitions;
            foreach (var site in definitions)
                if (site.Role != VillageNpcRoleType.Crafting) installer.AddNpc(site);
            installer.RefreshCrafting();
        }

        private void OnEnable() => QuestService.Changed += RefreshCrafting;
        private void OnDisable() => QuestService.Changed -= RefreshCrafting;

        private void RefreshCrafting()
        {
            if (sites == null) return;
            // 저장 슬롯 전환·구 Save 복원에서도 같은 완료 상태로 등장 여부를 갱신합니다.
            if (!WorkshopRecipes.IsUnlocked)
            {
                if (crafting != null)
                {
                    crafting.SetActive(false);
                    Destroy(crafting);
                    crafting = null;
                }
                return;
            }
            if (crafting != null) return;
            foreach (var site in sites)
                if (site.Role == VillageNpcRoleType.Crafting) crafting = AddNpc(site);
        }

        private GameObject AddNpc(Site site)
        {
            foreach (var root in gameObject.scene.GetRootGameObjects())
                foreach (var existing in root.GetComponentsInChildren<VillageNpcRole>(true))
                    if (existing.NpcId == site.Id && existing.gameObject.activeSelf) return existing.gameObject;

            string displayName = site.Role switch
            {
                VillageNpcRoleType.Bank => "은행 안내인",
                VillageNpcRoleType.EquipmentShop => "장비 상인",
                _ => "제작 장인"
            };
            var npc = new GameObject(site.Id, typeof(SpriteRenderer), typeof(NpcController), typeof(VillageNpcRole));
            npc.SetActive(false);
            npc.transform.SetParent(transform, false);
            npc.transform.position = site.Position;
            new GameObject("Label", typeof(TextMesh)).transform.SetParent(npc.transform, false);
            var controller = npc.GetComponent<NpcController>();
            controller.Configure(displayName, string.Empty);
            var role = npc.GetComponent<VillageNpcRole>();
            role.Configure(site.Id, site.Role);
            if (!VillageNpcAppearanceCatalog.Apply(npc, site.Id, displayName, site.Role))
            {
                Destroy(npc);
                return null;
            }
            NpcQuestMarkerPresenter.GetOrAdd(controller, role);
            npc.SetActive(true);
            return npc;
        }

        internal static bool TryGetEquipmentCatalog(string sceneName, out string resourcePath)
        {
            resourcePath = sceneName switch
            {
                "World_StarterVillage" => "ShopDefinitions/StarterVillageEquipmentShop",
                "Arbel" => "ShopDefinitions/ArbelEquipmentShop",
                "World_FrostwayVillage" => "ShopDefinitions/FrostwayEquipmentShop",
                "World_Chapter4_Lumiterra" => "ShopDefinitions/LumiterraEquipmentShop",
                _ => null
            };
            return resourcePath != null;
        }
    }
}
