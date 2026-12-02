using ProjectLimitless.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectLimitless.World
{
    /// <summary>향후 정식 안전거점은 서비스 범위를 이 컴포넌트로 등록합니다. 야영지의 체크포인트와 별개입니다.</summary>
    public sealed class Chapter3SkillShop : MonoBehaviour
    {
        [SerializeField, Min(.1f)] private float radius = 4f;

        public static bool IsAvailable
        {
            get
            {
                string scene = SceneManager.GetActiveScene().name;
                if (scene == Chapter3Main23Flow.Village) return Chapter3Main23Flow.Completed;
                if (scene == Chapter3Main26Flow.SceneId || !Chapter3Main27Flow.EndingComplete) return false;
                if (scene == "World_StarterVillage" || scene == "Arbel") return true;
                var player = FindAnyObjectByType<PlayerController>();
                if (player == null) return false;
                Vector2 position = player.transform.position;
                if (scene == "Field_03" && CatacombEntranceSafeZone.Contains(position)) return true;
                foreach (var site in FindObjectsByType<Chapter3SkillShop>())
                    if (site.gameObject.scene == player.gameObject.scene &&
                        ((Vector2)site.transform.position - position).sqrMagnitude <= site.radius * site.radius)
                        return true;
                return false;
            }
        }
    }
}
