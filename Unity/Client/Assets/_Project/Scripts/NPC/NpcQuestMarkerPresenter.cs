using ProjectLimitless.Core;
using ProjectLimitless.UI;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectLimitless.NPC
{
    /// <summary>stable NPC ID에 해당하는 퀘스트 상태를 머리 위에 표시합니다.</summary>
    [RequireComponent(typeof(NpcController), typeof(VillageNpcRole))]
    public sealed class NpcQuestMarkerPresenter : MonoBehaviour
    {
        private VillageNpcRole roleData;
        private GameObject markerRoot;
        private Text markerText;
        private Image markerFrame, markerIcon;

        public static NpcQuestMarkerPresenter GetOrAdd(NpcController npc, VillageNpcRole role)
        {
            NpcQuestMarkerPresenter presenter = npc.GetComponent<NpcQuestMarkerPresenter>()
                ?? npc.gameObject.AddComponent<NpcQuestMarkerPresenter>();
            presenter.roleData = role;
            presenter.EnsureView();
            presenter.Refresh();
            return presenter;
        }

        private void OnEnable()
        {
            QuestService.Changed += Refresh;
            EnsureView();
            Refresh();
        }

        private void OnDisable() => QuestService.Changed -= Refresh;

        private void Refresh()
        {
            roleData ??= GetComponent<VillageNpcRole>();
            EnsureView();
            NpcQuestMarkerState state = QuestService.GetNpcMarkerState(roleData.NpcId);
            markerRoot.SetActive(state != NpcQuestMarkerState.None);
            switch (state)
            {
                case NpcQuestMarkerState.Available:
                    Display("새 이야기", "quest_marker_frame_new", ListButtonArt.Get("WorldHudV2/Symbol_quest"));
                    break;
                case NpcQuestMarkerState.ActiveObjective:
                    Display("현재 목표", "quest_marker_frame_active", ListButtonArt.Get("ApprovedParts/quest_marker_active_icon"));
                    break;
                case NpcQuestMarkerState.ReadyToTurnIn:
                    Display("완료 보고", "quest_marker_frame_done", ListButtonArt.Get("ApprovedParts/quest_marker_done_icon"));
                    break;
            }
        }

        private void Display(string label, string frame, Sprite icon)
        {
            ApprovedPartView.Apply(markerFrame, frame);
            BootstrapLoader.ApplySprite(markerIcon, icon);
            markerIcon.enabled = icon != null;
            markerText.text = label;
        }

        private void EnsureView()
        {
            if (markerRoot != null) return;
            markerRoot = new GameObject("QuestMarker", typeof(Canvas), typeof(CanvasScaler));
            markerRoot.transform.SetParent(transform, false);
            // 이름표(1.02)와 상호작용 안내(1.48) 위에 충분한 간격을 둡니다.
            markerRoot.transform.localPosition = new Vector3(0f, 1.92f, 0f);
            markerRoot.transform.localScale = Vector3.one * 0.01f;
            Canvas canvas = markerRoot.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 21;
            markerRoot.GetComponent<RectTransform>().sizeDelta = new Vector2(250f, 50f);

            GameObject backgroundObject = new GameObject("Background", typeof(Image));
            backgroundObject.transform.SetParent(markerRoot.transform, false);
            Image background = backgroundObject.GetComponent<Image>();
            markerFrame = background;
            background.raycastTarget = false;
            markerIcon = ApprovedPartView.Add(background.transform, "QuestStateIcon", new Vector2(.5f, .5f), new Vector2(28, 28), new Vector2(-73, 0));
            background.color = new Color(0.025f, 0.04f, 0.07f, 0.88f);
            Stretch(background.rectTransform, Vector2.zero, Vector2.zero);

            GameObject textObject = new GameObject("MarkerText", typeof(Text));
            textObject.transform.SetParent(backgroundObject.transform, false);
            markerText = textObject.GetComponent<Text>();
            markerText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            markerText.fontSize = 27;
            markerText.fontStyle = FontStyle.Bold;
            markerText.alignment = TextAnchor.MiddleCenter;
            Stretch(markerText.rectTransform, new Vector2(49f, 3f), new Vector2(-8f, -3f));
        }

        private static void Stretch(RectTransform rect, Vector2 min, Vector2 max)
        { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = min; rect.offsetMax = max; }
    }
}
