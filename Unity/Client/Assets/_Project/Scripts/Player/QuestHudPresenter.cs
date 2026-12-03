using System.Collections.Generic;
using System.Linq;
using ProjectLimitless.Core;
using ProjectLimitless.UI;
using ProjectLimitless.World;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectLimitless.Player
{
    /// <summary>퀘스트 목록을 상시 표시하지 않고 시작·목표 갱신·완료만 잠깐 알리는 월드 Toast입니다.</summary>
    public sealed class QuestHudPresenter : MonoBehaviour
    {
        private const string ObjectName = "QuestHud";
        private const float ToastSeconds = 4f;
        private readonly Dictionary<string, int> knownObjectives = new Dictionary<string, int>();
        private readonly HashSet<string> knownActive = new HashSet<string>();
        private readonly Queue<string> pendingNotifications = new Queue<string>();
        private CanvasGroup canvasGroup;
        private Text questText;
        private RectTransform questMini;
        private Image miniFrame;
        private Text miniTitle, miniObjective;
        private Sprite miniNormal, miniUpdated;
        private bool hasMiniObjective;

        internal RectTransform VisibleMini => questMini != null && questMini.gameObject.activeInHierarchy ? questMini : null;
        private double hideAtRealtime;
        private bool toastActive;

        public bool IsToastActive => toastActive;

        public static QuestHudPresenter EnsureOn(GameObject overlayCanvasObject)
        {
            Transform existing = overlayCanvasObject.transform.Find(ObjectName);
            if (existing != null) return existing.GetComponent<QuestHudPresenter>() ?? existing.gameObject.AddComponent<QuestHudPresenter>();
            GameObject hud = new GameObject(ObjectName, typeof(RectTransform), typeof(CanvasGroup), typeof(CanvasRenderer),
                typeof(UnityEngine.UI.Image), typeof(Outline));
            hud.transform.SetParent(overlayCanvasObject.transform, false);
            return hud.AddComponent<QuestHudPresenter>();
        }

        private void Awake() { BuildIfNeeded(); CaptureSnapshot(); HideImmediately(); }

        private void OnEnable()
        {
            QuestService.Changed += OnQuestChanged;
            CaptureSnapshot();
            HideImmediately();
        }

        private void OnDisable()
        {
            QuestService.Changed -= OnQuestChanged;
            toastActive = false;
            pendingNotifications.Clear();
            if (questMini != null) questMini.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (questMini != null) Destroy(questMini.gameObject);
        }

        private void Update()
        {
            if (toastActive && Time.realtimeSinceStartupAsDouble >= hideAtRealtime)
            {
                HideImmediately();
                if (pendingNotifications.Count > 0) ShowToast(pendingNotifications.Dequeue());
            }
            RefreshVisibility();
        }

        /// <summary>Modal이 열린 동안 Toast가 입력이나 화면을 가리지 않도록 숨깁니다.</summary>
        public void RefreshVisibility()
        {
            UpdateToastPosition();
            if (canvasGroup != null) canvasGroup.alpha = toastActive && !WorldModalState.HidesWorldGuidance ? 1f : 0f;
            if (questMini == null) return;
            questMini.gameObject.SetActive(hasMiniObjective && !WorldModalState.HidesWorldGuidance);
            miniFrame.sprite = toastActive ? miniUpdated : miniNormal;
            if (questMini.parent is RectTransform parent)
                questMini.sizeDelta = new Vector2(Mathf.Min(350f, parent.rect.width * .37f), 80f);
        }

        private void UpdateToastPosition()
        {
            RectTransform root = GetComponent<RectTransform>();
            RectTransform canvasRect = transform.parent as RectTransform;
            if (canvasRect == null) return;

            // 넓은 화면에서는 중앙을 유지합니다. 좁아지면 Toast만 오른쪽으로 옮겨
            // 좌상단 EXP 패널과 가로 영역을 나누고, 아래로 밀어 월드 화면을 더 가리지 않습니다.
            float canvasWidth = canvasRect.rect.width;
            float toastWidth = Mathf.Min(560f, Mathf.Max(200f, canvasWidth - 384f));
            float centeredLeft = (canvasWidth - toastWidth) * 0.5f;
            float toastLeft = Mathf.Max(centeredLeft, 360f);
            root.sizeDelta = new Vector2(toastWidth, questText != null && questText.text.Count(c => c == '\n') > 1 ? 158f : 88f);
            root.anchoredPosition = new Vector2(toastLeft - centeredLeft, -24f);
        }

        /// <summary>기존 감사 코드와 호환되는 명시적 갱신 진입점입니다.</summary>
        public void Refresh() => RefreshVisibility();

        private void OnQuestChanged()
        {
            QuestRuntimeState[] current = QuestService.ActiveQuests.ToArray();
            HashSet<string> activeIds = current.Select(x => x.Definition.QuestId).ToHashSet();
            HashSet<string> completedIds = QuestService.CompletedQuestIds.ToHashSet();
            string completedId = knownActive.FirstOrDefault(id => !activeIds.Contains(id) && completedIds.Contains(id));

            if (!string.IsNullOrEmpty(completedId) && QuestCatalog.TryGet(completedId, out QuestDefinition completed))
                ShowToast($"[{TypeLabel(completed)} 퀘스트 완료]\n{completed.DisplayName}");
            else
            {
                QuestRuntimeState started = current.FirstOrDefault(x => !knownActive.Contains(x.Definition.QuestId));
                if (started != null) ShowToast($"[{TypeLabel(started.Definition)} 퀘스트 시작]\n{started.Definition.DisplayName}" + (started.Definition.IsItemDelivery ? "\n" + QuestService.BuildItemProgress(started) : ""));
                else
                {
                    QuestRuntimeState tracked = QuestService.GetTrackedQuest();
                    if (tracked?.Definition.IsItemDelivery == true) ShowToast(QuestService.BuildItemProgress(tracked));
                    QuestRuntimeState changed = current.FirstOrDefault(x => knownObjectives.TryGetValue(x.Definition.QuestId, out int index)
                        && index != x.CurrentObjectiveIndex);
                    if (Main09QuestGuidance.Applies(changed))
                        ShowToast($"[목표 {changed.CurrentObjectiveIndex + 1}/6] {Main09QuestGuidance.Title(changed.CurrentObjectiveIndex)}\n흰 바닥 링으로 이동 · E/F · 게임패드 A");
                    else if (changed?.CurrentObjective != null) ShowToast(changed.Definition.IsItemDelivery ? QuestService.BuildItemProgress(changed) : $"[목표 갱신]\n{changed.CurrentObjective.Description}");
                }
            }

            CaptureSnapshot();
        }

        private static string TypeLabel(QuestDefinition definition) => definition.QuestType == QuestType.Main ? "메인" : "서브";

        private void CaptureSnapshot()
        {
            knownActive.Clear(); knownObjectives.Clear();
            RefreshMiniObjective();
            foreach (QuestRuntimeState state in QuestService.ActiveQuests)
            {
                knownActive.Add(state.Definition.QuestId);
                knownObjectives[state.Definition.QuestId] = state.CurrentObjectiveIndex;
            }
        }

        private void RefreshMiniObjective()
        {
            if (questMini == null) return;
            var tracked = QuestService.GetTrackedQuest() ?? QuestService.ActiveMainQuest;
            string objective = tracked?.CurrentObjective?.Description;
            if (tracked?.Definition.IsItemDelivery == true) objective = QuestService.BuildItemProgress(tracked);
            hasMiniObjective = !string.IsNullOrWhiteSpace(objective);
            if (hasMiniObjective)
            {
                miniTitle.text = tracked.Definition.DisplayName;
                miniObjective.text = objective;
            }
            RefreshVisibility();
        }

        private void ShowToast(string message)
        {
            BuildIfNeeded();
            questText.text = message;
            toastActive = true;
            hideAtRealtime = Time.realtimeSinceStartupAsDouble + ToastSeconds;
            RefreshVisibility();
        }

        /// <summary>퀘스트 완료 Toast가 표시 중이면 접근 가능한 텍스트 알림을 다음 순서로 예약합니다.</summary>
        public static void Notify(string message)
        {
            QuestHudPresenter presenter = FindAnyObjectByType<QuestHudPresenter>();
            if (presenter == null || string.IsNullOrWhiteSpace(message)) return;
            if (presenter.toastActive) presenter.pendingNotifications.Enqueue(message);
            else presenter.ShowToast(message);
        }

        private void HideImmediately()
        {
            toastActive = false;
            if (canvasGroup != null) canvasGroup.alpha = 0f;
        }

        private void BuildIfNeeded()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            canvasGroup.interactable = false; canvasGroup.blocksRaycasts = false;
            if (questText != null) return;

            RectTransform root = GetComponent<RectTransform>();
            root.anchorMin = new Vector2(0.5f, 1f); root.anchorMax = new Vector2(0.5f, 1f);
            root.pivot = new Vector2(0.5f, 1f); root.anchoredPosition = new Vector2(0f, -24f); root.sizeDelta = new Vector2(560f, 88f);
            UpdateToastPosition();
            var panel = GetComponent<Image>();
            panel.sprite = WorldHudMenuPresenter.Load("QuestMini_Updated");
            panel.type = Image.Type.Sliced;
            panel.raycastTarget = false;
            GetComponent<Outline>().enabled = false;

            GameObject textObject = new GameObject("QuestText", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(Outline));
            textObject.transform.SetParent(transform, false);
            questText = textObject.GetComponent<Text>();
            questText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); questText.fontSize = 25;
            questText.color = Color.white; questText.alignment = TextAnchor.MiddleCenter; questText.raycastTarget = false;
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = new Vector2(18f, 10f); rect.offsetMax = new Vector2(-18f, -10f);
            Outline textOutline = textObject.GetComponent<Outline>(); textOutline.effectColor = Color.black; textOutline.effectDistance = new Vector2(1f, -1f);
            BuildMiniPanel();
        }

        private void BuildMiniPanel()
        {
            // 실제 진행 목표가 있는 동안만 기존 알림과 분리된 하단 요약을 표시합니다.
            miniFrame = new GameObject("WorldQuestMini", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            questMini = miniFrame.rectTransform;
            questMini.SetParent(transform.parent, false);
            questMini.anchorMin = questMini.anchorMax = questMini.pivot = Vector2.zero;
            questMini.anchoredPosition = new Vector2(16f, 14f);
            miniNormal = WorldHudMenuPresenter.Load("QuestMini_Normal");
            miniUpdated = WorldHudMenuPresenter.Load("QuestMini_Updated");
            miniFrame.sprite = miniNormal;
            miniFrame.type = Image.Type.Sliced;
            miniFrame.raycastTarget = false;

            var icon = new GameObject("QuestIcon", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            icon.transform.SetParent(questMini, false);
            icon.rectTransform.anchorMin = icon.rectTransform.anchorMax = new Vector2(0, 1);
            icon.rectTransform.anchoredPosition = new Vector2(30, -24);
            icon.rectTransform.sizeDelta = new Vector2(26, 26);
            icon.sprite = WorldHudMenuPresenter.Load("Symbol_quest");
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            miniTitle = MakeMiniText("Title", 17, new Vector2(50, 43), new Vector2(-14, -9));
            miniTitle.fontStyle = FontStyle.Bold;
            miniObjective = MakeMiniText("Objective", 16, new Vector2(18, 8), new Vector2(-14, -36));
            questMini.gameObject.SetActive(false);
        }

        private Text MakeMiniText(string name, int size, Vector2 min, Vector2 max)
        {
            var label = new GameObject(name, typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            RectTransform rect = label.rectTransform;
            rect.SetParent(questMini, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = min;
            rect.offsetMax = max;
            label.font = questText.font;
            label.fontSize = size;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 12;
            label.resizeTextMaxSize = size;
            label.color = Color.white;
            label.alignment = TextAnchor.MiddleLeft;
            label.raycastTarget = false;
            return label;
        }
    }
}
