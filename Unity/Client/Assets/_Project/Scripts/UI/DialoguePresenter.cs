using System;
using System.Globalization;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine.SceneManagement;
using ProjectLimitless.Audio;
using ProjectLimitless.Core;
using ProjectLimitless.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace ProjectLimitless.UI
{
    /// <summary>연속 대화 한 쪽의 화자 ID·표시 이름·본문을 함께 보관합니다.</summary>
    public sealed class DialogueLine
    {
        public const string PlayerSpeakerId = "player";
        public const string DirectionPrefix = "<지문>";

        public DialogueLine(string speakerId, string speakerName, string message, string dialogueId = null)
        {
            speakerId = speakerId ?? string.Empty;
            speakerName = speakerName ?? string.Empty;
            message = message ?? string.Empty;
            // Main03의 구형 페이지는 화자를 본문 첫 줄에 넣고 모든 ID를 태온으로 전달했습니다.
            // 이 호환 처리는 한 곳에서 실제 화자를 복원하며 발화 본문이나 페이지 순서는 바꾸지 않습니다.
            if (speakerName == "대화" && message.StartsWith("플레이어\n", StringComparison.Ordinal))
            {
                speakerId = PlayerSpeakerId;
                speakerName = "플레이어";
                message = message.Substring("플레이어\n".Length);
            }
            else if (speakerName == "대화" && message.StartsWith("태온\n", StringComparison.Ordinal))
            {
                speakerId = DialoguePortraitCatalog.TaeonId;
                speakerName = "태온";
                message = message.Substring("태온\n".Length);
            }
            // 명시적인 지문은 Character 발화가 아닙니다. 기본 NPC 대화나 연속 페이지에서
            // 화자 ID가 잘못 전달되어도 같은 규칙으로 이름·초상화·음성 연결을 차단합니다.
            if (message.StartsWith(DirectionPrefix, StringComparison.Ordinal))
            {
                speakerId = string.Empty;
                speakerName = string.Empty;
            }
            // 이름이 바뀌는 기존 무음 Player 페이지도 같은 stable 화자 규칙을 사용합니다.
            // 정식 NPC ID가 있으면 Player가 NPC와 같은 이름을 골랐더라도 NPC 화자는 보존합니다.
            bool playerName = speakerName == "플레이어" ||
                (!string.IsNullOrWhiteSpace(GameSessionData.PlayerName) && speakerName == GameSessionData.PlayerName);
            if (speakerId == PlayerSpeakerId || (string.IsNullOrWhiteSpace(speakerId) && playerName))
            {
                speakerId = PlayerSpeakerId;
                speakerName = string.IsNullOrWhiteSpace(GameSessionData.PlayerName) ? "플레이어" : GameSessionData.PlayerName;
            }
            SpeakerId = speakerId;
            SpeakerName = speakerName;
            Message = message;
            DialogueId = dialogueId ?? string.Empty;
        }

        public string SpeakerId { get; }
        public string SpeakerName { get; }
        public string Message { get; }
        public bool IsPlayer => SpeakerId == PlayerSpeakerId;
        public bool IsDirection => Message.StartsWith(DirectionPrefix, StringComparison.Ordinal);
        // 제작 manifest의 안정 ID입니다. 음성이 없는 기존 대사는 빈 값이며 Save에는 기록하지 않습니다.
        public string DialogueId { get; }
    }

    /// <summary>
    /// DialogueSystem GameObject에 붙어 화자 이름과 대사를 화면 아래쪽 패널에 표시합니다.
    /// Scene 어디서든 하나의 Instance를 통해 같은 대화 UI를 사용하도록 관리합니다.
    /// </summary>
    public sealed class DialoguePresenter : MonoBehaviour
    {
        public static DialoguePresenter Instance { get; private set; }

        // 대화에 사용할 글꼴입니다. 비어 있으면 Unity 기본 글꼴을 사용합니다.
        [SerializeField] private Font dialogueFont;
        private GameObject panel;
        private Text dialogueText;
        private RectTransform dialogueTextRect;
        private RectTransform bodyViewport;
        private UnityEngine.UI.ScrollRect bodyScroll;
        private UnityEngine.UI.Text speakerText;
        private UnityEngine.UI.Text footerText;
        private RectTransform panelRect;
        private RectTransform canvasRect;
        private bool layoutDirty;
        private Vector2 lastCanvasSize;
        private GameObject portraitRoot;
        private Image portraitImage;
        private GameObject choiceRow;
        private Button confirmButton;
        private Button cancelButton;
        private Transform dialogueViewer;
        private Transform dialogueOwner;
        private float dialogueBreakDistance;
        private bool isDistanceTracked;
        private InputAction advanceAction;
        private GameObject inputShield;
        private GameObject previousSelection;
        private Button advanceButton;
        private Button autoButton;
        private Image autoFocusLeft, autoFocusRight, scrollTrack, scrollThumb;
        private Image speakerPlate;
        private bool autoEnabled;
        private bool hasFocus = true;
        private AudioClip pageClip;
        private bool voiceStarted, voiceFinished;
        private float pageStartedAt;
        private float autoReadyAt = -1f;
        private float readingSeconds;
        private string autoArtState;
        private readonly Dictionary<string, Sprite> dialogueArt = new Dictionary<string, Sprite>();
        private DialogueLine[] sequenceLines = Array.Empty<DialogueLine>();
        private int sequencePageIndex;
        private Action onSequenceCompleted;
        private VoicePlaybackSource voicePlayback;
        private VoiceClipCatalog voiceCatalog;
        // 같은 입력 갱신에서 Enter/Space/A가 여러 경로로 전달돼도 한 페이지만 넘깁니다.
        // 시간 지연 대신 현재 프레임만 막으므로 다음 프레임의 의도적인 입력은 바로 받습니다.
        private int inputBlockedFrame = -1;
        public bool IsOpen => panel != null && panel.activeSelf;
        public bool CanBeginInteractionThisFrame => Time.frameCount > inputBlockedFrame;

        /// <summary>중복 대화 UI를 제거하고, 이 객체를 공용 Instance로 등록한 뒤 패널을 만듭니다.</summary>
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            voicePlayback = gameObject.AddComponent<VoicePlaybackSource>();
            voiceCatalog = Resources.Load<VoiceClipCatalog>("Audio/Voice/Story/StoryVoiceCatalog");
            foreach (Sprite sprite in Resources.LoadAll<Sprite>("CommonDialogueV2")) dialogueArt.Add(sprite.name, sprite);
            CreatePanel();
            advanceAction = new InputAction("AdvanceDialogue", InputActionType.Button);
            advanceAction.AddBinding("<Keyboard>/enter");
            advanceAction.AddBinding("<Keyboard>/space");
            advanceAction.performed += context =>
            {
                // Enter는 선택된 Button의 EventSystem Submit만 사용합니다. Space는 기존 진행 키입니다.
                if (context.control != Keyboard.current?.enterKey || !HasFocusedControl)
                    AdvanceFromInput();
            };
            SceneManager.activeSceneChanged += OnActiveSceneChanged;
        }

        /// <summary>현재 공용 Instance가 제거되는 객체라면 참조를 비웁니다.</summary>
        private void OnDestroy()
        {
            voicePlayback?.Stop();
            WorldExperienceHud.SetInteractionUiOpen(this, false);
            WorldModalState.Release(this);
            PlayerController.SetMovementLocked(this, false);
            SceneManager.activeSceneChanged -= OnActiveSceneChanged;
            advanceAction?.Dispose();
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>화자와 대사를 넣고 대화 패널을 화면에 표시합니다.</summary>
        public void Show(string speaker, string message)
            => Show(string.Empty, speaker, message);

        /// <summary>stable ID에 연결된 초상화와 함께 대사를 표시합니다. Sprite가 없으면 기존 글자 전용 배치를 사용합니다.</summary>
        public void Show(string speakerId, string speaker, string message)
        {
            if (!WorldModalState.TryAcquire(this)) return;
            ClearSequence();
            var line = new DialogueLine(speakerId, speaker, message);
            ApplyPortrait(line.SpeakerId);
            SetContent(line, "[Esc 또는 게임패드 B: 닫기]");
            choiceRow.SetActive(false);
            OpenPanel();
            SelectControl(null);
        }

        /// <summary>긴 대사를 읽기 쉬운 여러 쪽으로 보여 주며, 마지막 쪽을 넘겼을 때만 완료 사건을 알립니다.</summary>
        public void ShowSequence(string speaker, string[] pages, Action onCompleted)
            => ShowSequence(string.Empty, speaker, pages, onCompleted);

        public void ShowSequence(string speakerId, string speaker, string[] pages, Action onCompleted)
        {
            if (pages == null || pages.Length == 0) return;
            DialogueLine[] lines = new DialogueLine[pages.Length];
            for (int i = 0; i < pages.Length; i++) lines[i] = new DialogueLine(speakerId, speaker, pages[i]);
            ShowSequence(lines, onCompleted);
        }

        /// <summary>페이지마다 화자와 초상화를 바꿀 수 있는 범용 연속 대화입니다.</summary>
        public void ShowSequence(DialogueLine[] lines, Action onCompleted)
        {
            if (lines == null || lines.Length == 0 || !WorldModalState.TryAcquire(this)) return;
            ClearSequence();
            sequenceLines = lines;
            sequencePageIndex = 0;
            onSequenceCompleted = onCompleted;
            choiceRow.SetActive(false);
            OpenPanel();
            RefreshSequenceText();
            RefreshLayout();
            RefreshControls();
            SelectControl(advanceButton);
        }

        /// <summary>실제 입력에만 프레임 경계를 적용합니다. 대화를 연 입력이 첫 페이지까지 넘기지 않게 합니다.</summary>
        private bool HasFocusedControl
        {
            get
            {
                GameObject selected = EventSystem.current?.currentSelectedGameObject;
                return IsOpen && selected != null && selected.transform.IsChildOf(panel.transform);
            }
        }

        internal void SubmitFromGamepad()
        {
            if (!HasFocusedControl) AdvanceFromInput();
        }

        public void AdvanceFromInput()
        {
            if (!IsOpen || sequenceLines.Length == 0 || !CanBeginInteractionThisFrame) return;
            inputBlockedFrame = Time.frameCount;
            Advance();
        }

        public void Advance()
        {
            if (!IsOpen || sequenceLines.Length == 0) return;
            if (sequencePageIndex + 1 < sequenceLines.Length)
            {
                sequencePageIndex++;
                RefreshSequenceText();
                return;
            }

            Action completed = onSequenceCompleted;
            Hide();
            completed?.Invoke();
        }

        /// <summary>시간 제한 없이 마우스·키보드·게임패드로 고를 수 있는 두 선택지를 표시합니다.</summary>
        public void ShowConfirmation(
            string speaker,
            string message,
            string confirmText,
            string cancelText,
            Action onConfirmed)
            => ShowConfirmation(string.Empty, speaker, message, confirmText, cancelText, onConfirmed);

        public void ShowConfirmation(
            string speakerId,
            string speaker,
            string message,
            string confirmText,
            string cancelText,
            Action onConfirmed)
        {
            if (!WorldModalState.TryAcquire(this)) return;
            // 선택창을 연 E/F/A가 같은 프레임에 확인 버튼까지 누르지 않도록 합니다.
            inputBlockedFrame = Time.frameCount;
            ClearSequence();
            var line = new DialogueLine(speakerId, speaker, message);
            ApplyPortrait(line.SpeakerId);
            SetContent(line, string.Empty);
            choiceRow.SetActive(true);
            ConfigureButton(confirmButton, confirmText, () =>
            {
                choiceRow.SetActive(false);
                onConfirmed?.Invoke();
            });
            ConfigureButton(cancelButton, cancelText, Hide);
            OpenPanel();
            SelectControl(confirmButton);
        }

        /// <summary>대화 내용을 유지한 채 패널을 화면에서 숨깁니다.</summary>
        public void BlockInteractionThisFrame() => inputBlockedFrame = Time.frameCount;

        public void Hide()
        {
            // 마지막 Next 뒤 같은 A 입력이 새 NPC 상호작용으로 다시 해석되는 것을 막습니다.
            inputBlockedFrame = Time.frameCount;
            bool wasOpen = IsOpen;
            panel.SetActive(false);
            inputShield.SetActive(false);
            PlayerController.SetMovementLocked(this, false);
            if (wasOpen && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(previousSelection != null && previousSelection.activeInHierarchy
                    ? previousSelection : null);
            previousSelection = null;
            ApplyPortrait(string.Empty);
            ClearDistanceTracking();
            ClearSequence();
            WorldExperienceHud.SetInteractionUiOpen(this, false);
            WorldModalState.Release(this);
        }

        private void RefreshSequenceText()
        {
            DialogueLine line = sequenceLines[sequencePageIndex];
            // 무음/Player도 Play(null)로 이전 Clip을 즉시 정리합니다. 잘못 등록된 Player ID나
            // 직전 NPC의 음성을 fallback으로 쓰지 않으며 자막은 기존 수동 Next로 진행합니다.
            pageClip = !line.IsPlayer && !line.IsDirection && voiceCatalog != null ? voiceCatalog.Find(line.DialogueId, line.SpeakerId) : null;
            voiceStarted = voicePlayback.Play(pageClip);
            voiceFinished = false;
            pageStartedAt = Time.unscaledTime;
            autoReadyAt = -1f;
            // 읽기 시간은 서식 태그를 제외한 문자소 수를 기준으로 계산하고 짧은 줄도 최소 시간을 확보합니다.
            string visible = Regex.Replace(line.Message, "<[^>]+>", string.Empty);
            readingSeconds = Mathf.Max(2.5f, 1f + new StringInfo(visible).LengthInTextElements * .12f);
            ApplyPortrait(line.SpeakerId);
            SetContent(line, "[E/F/Enter/Space 또는 A: 계속] [Esc/B: 닫기] [↑↓/패드/휠: 장문 읽기]");
        }

        /// <summary>본문은 Voice/Story 원문 그대로 표시하며 화자·조작 안내와 별도 영역으로 나눕니다.</summary>
        private void SetContent(DialogueLine line, string hint)
        {
            speakerText.text = line.SpeakerName;
            speakerPlate.enabled = !string.IsNullOrEmpty(line.SpeakerName);
            // 지문 prefix는 서식 태그가 아닌 본문입니다. 다음 Character 페이지는 기존 Rich Text 정책으로 복원합니다.
            dialogueText.supportRichText = !line.IsDirection;
            dialogueText.text = line.Message;
            footerText.text = hint;
            bodyScroll.verticalNormalizedPosition = 1f;
            layoutDirty = true;
        }

        private void LateUpdate()
        {
            if (!IsOpen) return;
            if (layoutDirty || canvasRect.rect.size != lastCanvasSize) RefreshLayout();
            RefreshControls();
            // 최대 패널 높이를 넘는 본문은 잘라 버리지 않고 키보드/패드/마우스로 끝까지 읽습니다.
            if (bodyScroll.enabled)
            {
                float direction = 0f;
                if (Keyboard.current != null)
                {
                    if (Keyboard.current.upArrowKey.isPressed) direction += 1f;
                    if (Keyboard.current.downArrowKey.isPressed) direction -= 1f;
                }
                if (Gamepad.current != null) direction += Gamepad.current.dpad.ReadValue().y;
                float range = Mathf.Max(1f, dialogueTextRect.rect.height - bodyViewport.rect.height);
                bodyScroll.verticalNormalizedPosition = Mathf.Clamp01(bodyScroll.verticalNormalizedPosition + direction * 160f * Time.unscaledDeltaTime / range);
                scrollThumb.rectTransform.anchoredPosition = new Vector2(0, -(scrollTrack.rectTransform.rect.height - 28f)
                    * (1f - bodyScroll.verticalNormalizedPosition));
            }
            TickAutoAdvance();
        }

        private void OpenPanel()
        {
            if (!IsOpen) previousSelection = EventSystem.current?.currentSelectedGameObject;
            inputShield.SetActive(true);
            panel.SetActive(true);
            panel.transform.SetAsLastSibling();
            inputBlockedFrame = Time.frameCount;
            PlayerController.SetMovementLocked(this, true);
            WorldExperienceHud.SetInteractionUiOpen(this, true);
            if (layoutDirty) RefreshLayout();
            RefreshControls();
        }

        private static void SelectControl(Button button)
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(button != null ? button.gameObject : null);
        }

        private void RefreshControls()
        {
            bool sequence = sequenceLines.Length > 0 && !choiceRow.activeSelf;
            advanceButton.gameObject.SetActive(sequence);
            autoButton.gameObject.SetActive(sequence);
            autoButton.interactable = sequence && !bodyScroll.enabled;
            scrollTrack.gameObject.SetActive(bodyScroll.enabled);
            string state = autoEnabled ? "Auto_ON" : "Auto_OFF";
            if (autoArtState != state)
            {
                SetButtonArt(autoButton, state);
                autoArtState = state;
            }
            if (EventSystem.current == null) return;
            GameObject selection = EventSystem.current.currentSelectedGameObject;
            if (!HasFocusedControl || !selection.activeInHierarchy || (selection == autoButton.gameObject && !autoButton.interactable))
                SelectControl(choiceRow.activeSelf ? confirmButton : sequence ? advanceButton : null);
            if (sequence && autoButton.interactable && Keyboard.current?.tabKey.wasPressedThisFrame == true)
                SelectControl(EventSystem.current.currentSelectedGameObject == autoButton.gameObject ? advanceButton : autoButton);
            bool autoFocus = autoButton.interactable && EventSystem.current.currentSelectedGameObject == autoButton.gameObject;
            autoFocusLeft.enabled = autoFocus;
            autoFocusRight.enabled = autoFocus;
        }

        private void ToggleAuto()
        {
            if (!CanBeginInteractionThisFrame || !autoButton.IsInteractable()) return;
            inputBlockedFrame = Time.frameCount;
            autoEnabled = !autoEnabled;
            autoReadyAt = -1f;
        }

        private void TickAutoAdvance()
        {
            // 프레임 끝에서만 자동 진행을 평가하므로 같은 프레임의 수동 입력이 먼저 처리됩니다.
            if (sequenceLines.Length == 0 || choiceRow.activeSelf || !hasFocus ||
                !WorldModalState.IsOwnedBy(this) || voicePlayback.IsPaused || AudioListener.pause)
            {
                autoReadyAt = -1f;
                return;
            }

            float now = Time.unscaledTime;
            if (pageClip != null && !voiceFinished)
            {
                if (voicePlayback.Clip != pageClip)
                {
                    autoReadyAt = -1f;
                    return;
                }
                voiceStarted |= voicePlayback.IsPlaying;
                if (!voicePlayback.IsPlaying && voiceStarted) voiceFinished = true;
                else if (voiceStarted || now - pageStartedAt < .5f) return;
                else pageClip = null; // 장치에서 재생을 시작하지 못하면 무음 읽기 시간을 사용합니다.
            }
            if (!autoEnabled || bodyScroll.enabled)
            {
                autoReadyAt = -1f;
                return;
            }
            if (autoReadyAt < 0f) autoReadyAt = now + (voiceFinished ? 1f : readingSeconds);
            if (now >= autoReadyAt) AdvanceFromInput();
        }

        private static float PreferredHeight(UnityEngine.UI.Text text, float width)
        {
            return text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,
                text.GetGenerationSettings(new Vector2(width, 0f))) / text.pixelsPerUnit;
        }

        /// <summary>실제 줄바꿈 높이를 측정해 Portrait·본문·Footer를 분리하고 화면 높이40% 안에 배치합니다.</summary>
        private void RefreshLayout()
        {
            lastCanvasSize = canvasRect.rect.size;
            if (lastCanvasSize.x <= 0f || lastCanvasSize.y <= 0f) return;
            const float padding = 16f, gap = 8f;
            float panelWidth = lastCanvasSize.x * .84f;
            float left = portraitRoot.activeSelf ? 190f : 28f;
            float textWidth = Mathf.Max(1f, panelWidth - left - 28f);
            bool sequence = sequenceLines.Length > 0 && !choiceRow.activeSelf;
            const float footerLeft = 70f;
            float footerInset = sequence ? 128f : 28f;
            float footerHeight = choiceRow.activeSelf ? 52f : PreferredHeight(footerText, panelWidth - footerLeft - footerInset);
            float nameInset = sequence ? 188f : 28f;
            float maxNameWidth = Mathf.Max(72f, panelWidth - left - nameInset);
            float nameTextWidth = speakerText.cachedTextGeneratorForLayout.GetPreferredWidth(speakerText.text,
                speakerText.GetGenerationSettings(Vector2.zero)) / speakerText.pixelsPerUnit;
            float plateWidth = Mathf.Min(maxNameWidth, Mathf.Max(164f, nameTextWidth + 64f));
            float speakerHeight = PreferredHeight(speakerText, Mathf.Max(1f, plateWidth - 54f));
            speakerHeight = Mathf.Max(speakerHeight, sequence ? 50f : 42f);
            const float footerPadding = 26f;
            float fixedHeight = padding + footerPadding + gap * 2f + speakerHeight + footerHeight;
            float maxHeight = lastCanvasSize.y * .4f;
            dialogueText.fontSize = 28;
            float bodyHeight = PreferredHeight(dialogueText, textWidth);
            // 제한 없는 AutoSize 대신 작은 범위만 사용해 장문에서도 읽을 수 있는 기본 크기를 보호합니다.
            while (bodyHeight + fixedHeight > maxHeight && dialogueText.fontSize > 24)
            {
                dialogueText.fontSize--;
                bodyHeight = PreferredHeight(dialogueText, textWidth);
            }
            float minimum = lastCanvasSize.y * .23f;
            if (portraitRoot.activeSelf)
                minimum = Mathf.Max(minimum, padding * 2f + 150f + gap + footerHeight);
            float height = Mathf.Clamp(bodyHeight + fixedHeight, minimum, maxHeight);
            panelRect.sizeDelta = new Vector2(0f, height);
            float plateRight = panelWidth - left - plateWidth;
            PlaceText(speakerText.rectTransform, left + 27f, padding, speakerHeight, plateRight + 27f);
            PlaceText(speakerPlate.rectTransform, left, padding, speakerHeight, plateRight);
            float availableBody = height - fixedHeight;
            PlaceText(bodyViewport, left, padding + speakerHeight + gap, availableBody);
            dialogueTextRect.anchorMin = new Vector2(0f, 1f);
            dialogueTextRect.anchorMax = Vector2.one;
            dialogueTextRect.pivot = new Vector2(.5f, 1f);
            dialogueTextRect.offsetMin = new Vector2(0f, -Mathf.Max(bodyHeight, availableBody));
            dialogueTextRect.offsetMax = Vector2.zero;
            bodyScroll.enabled = bodyHeight > availableBody + .5f;
            PlaceText(footerText.rectTransform, footerLeft, height - footerPadding - footerHeight, footerHeight, footerInset);
            scrollTrack.rectTransform.sizeDelta = new Vector2(12f, availableBody);
            scrollTrack.rectTransform.anchoredPosition = new Vector2(-14f, -padding - speakerHeight - gap);
            footerText.gameObject.SetActive(!choiceRow.activeSelf);
            layoutDirty = false;
        }

        private static void PlaceText(RectTransform rect, float left, float top, float height, float right = 28f)
        {
            rect.anchorMin = new Vector2(0f, 1f); rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(.5f, 1f);
            rect.offsetMin = new Vector2(left, -top - height);
            rect.offsetMax = new Vector2(-right, -top);
        }

        private void ClearSequence()
        {
            voicePlayback?.Stop();
            pageClip = null;
            voiceStarted = false;
            voiceFinished = false;
            autoEnabled = false;
            autoReadyAt = -1f;
            sequenceLines = Array.Empty<DialogueLine>();
            sequencePageIndex = 0;
            onSequenceCompleted = null;
        }

        /// <summary>현재 대화의 실제 참여자 참조와 공통 종료 거리를 등록합니다.</summary>
        public void TrackDistance(Transform viewer, Transform owner, float breakDistance)
        {
            dialogueViewer = viewer;
            dialogueOwner = owner;
            dialogueBreakDistance = Mathf.Max(0.1f, breakDistance);
            isDistanceTracked = true;
        }

        /// <summary>대화 중 상대가 사라지거나 종료 거리를 벗어나면 공통 종료 경로로 닫습니다.</summary>
        private void Update()
        {
            if (panel == null || !panel.activeSelf || !isDistanceTracked)
            {
                return;
            }

            if (dialogueOwner == null || dialogueViewer == null)
            {
                Hide();
                return;
            }

            if (!dialogueOwner.gameObject.activeInHierarchy
                || !dialogueViewer.gameObject.activeInHierarchy
                || (dialogueOwner.position - dialogueViewer.position).sqrMagnitude
                    > dialogueBreakDistance * dialogueBreakDistance)
            {
                Hide();
            }
        }

        private void ClearDistanceTracking()
        {
            dialogueViewer = null;
            dialogueOwner = null;
            dialogueBreakDistance = 0f;
            isDistanceTracked = false;
        }

        /// <summary>Scene 전환이나 객체 비활성화 중에도 HUD 억제 상태가 남지 않게 해제합니다.</summary>
        private void OnDisable()
        {
            advanceAction?.Disable();
            if (IsOpen) Hide();
            else ClearSequence();
            WorldExperienceHud.SetInteractionUiOpen(this, false);
            WorldModalState.Release(this);
        }

        private void OnEnable() => advanceAction?.Enable();

        private void OnApplicationFocus(bool hasFocus)
        {
            this.hasFocus = hasFocus;
            autoReadyAt = -1f;
            if (hasFocus) advanceAction?.Enable();
        }

        private void OnActiveSceneChanged(Scene previous, Scene current)
        {
            if (IsOpen) Hide();
        }

        /// <summary>해상도에 맞춰 크기가 조절되는 Canvas와 대화 배경·글자를 코드로 구성합니다.</summary>
        private void CreatePanel()
        {
            if (EventSystem.current == null)
            {
                InputSystemUIInputModule inputModule = new GameObject("EventSystem", typeof(EventSystem))
                    .AddComponent<InputSystemUIInputModule>();
                inputModule.AssignDefaultActions();
            }

            GameObject canvasObject = new GameObject("DialogueCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            canvasRect = canvasObject.GetComponent<RectTransform>();
            // Screen Space Overlay는 카메라 위치와 관계없이 UI를 화면 위에 고정해 표시합니다.
            Canvas dialogueCanvas = canvasObject.GetComponent<Canvas>();
            dialogueCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            // World HUD(5)보다 높게 두어 표시 억제가 실패해도 상호작용 UI가 앞에 남습니다.
            dialogueCanvas.sortingOrder = 1001;
            canvasObject.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1280, 720);

            // 별도 HUD Canvas까지 대화 뒤에서 클릭되지 않게 화면 전체 투명 입력판을 둡니다.
            var shield = new GameObject("DialogueInputShield", typeof(Image)).GetComponent<Image>();
            shield.transform.SetParent(canvasObject.transform, false);
            shield.color = Color.clear;
            shield.rectTransform.anchorMin = Vector2.zero;
            shield.rectTransform.anchorMax = Vector2.one;
            shield.rectTransform.offsetMin = shield.rectTransform.offsetMax = Vector2.zero;
            inputShield = shield.gameObject;
            inputShield.SetActive(false);

            panel = new GameObject("DialoguePanel", typeof(Image));
            panel.transform.SetParent(canvasObject.transform, false);
            Image panelImage = panel.GetComponent<Image>();
            panelImage.sprite = LoadArt("Panel_Plain");
            panelImage.type = Image.Type.Sliced;
            panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.08f, 0.05f);
            panelRect.anchorMax = new Vector2(0.92f, 0.05f);
            panelRect.pivot = new Vector2(.5f, 0f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            // 단일 본문은 측정한 높이를 직접 적용하여 ContentSizeFitter와 수동 배치의 충돌을 피합니다.
            var scrollObject = new GameObject("BodyScroll", typeof(RectTransform), typeof(UnityEngine.UI.ScrollRect));
            scrollObject.transform.SetParent(panel.transform, false);
            var viewportObject = new GameObject("BodyViewport", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Mask));
            viewportObject.transform.SetParent(scrollObject.transform, false);
            var viewportRect = viewportObject.GetComponent<RectTransform>();
            viewportRect.anchorMin = Vector2.zero; viewportRect.anchorMax = Vector2.one;
            viewportRect.offsetMin = Vector2.zero; viewportRect.offsetMax = Vector2.zero;
            viewportObject.GetComponent<UnityEngine.UI.Mask>().showMaskGraphic = false;
            bodyViewport = scrollObject.GetComponent<RectTransform>();
            bodyScroll = scrollObject.GetComponent<UnityEngine.UI.ScrollRect>();
            bodyScroll.viewport = viewportRect;
            bodyScroll.horizontal = false;
            bodyScroll.vertical = true;
            bodyScroll.movementType = UnityEngine.UI.ScrollRect.MovementType.Clamped;
            bodyScroll.inertia = false;
            bodyScroll.scrollSensitivity = 30f;
            GameObject textObject = new GameObject("DialogueText", typeof(Text));
            textObject.transform.SetParent(viewportObject.transform, false);
            dialogueText = textObject.GetComponent<Text>();
            dialogueText.font = dialogueFont != null
                ? dialogueFont
                : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            dialogueText.fontSize = 28;
            dialogueText.color = Color.white;
            dialogueText.alignment = TextAnchor.UpperLeft;
            dialogueText.horizontalOverflow = HorizontalWrapMode.Wrap;
            dialogueText.verticalOverflow = VerticalWrapMode.Truncate;
            dialogueTextRect = textObject.GetComponent<RectTransform>();
            bodyScroll.content = dialogueTextRect;
            dialogueTextRect.anchorMin = Vector2.zero;
            dialogueTextRect.anchorMax = Vector2.one;
            dialogueTextRect.offsetMin = new Vector2(28f, 20f);
            dialogueTextRect.offsetMax = new Vector2(-28f, -62f);

            speakerPlate = CreateArt(panel.transform, "SpeakerPlate", "Nameplate");
            speakerPlate.type = Image.Type.Sliced;
            speakerText = CreateTextRegion("SpeakerName", 26);
            speakerText.alignment = TextAnchor.MiddleCenter;
            speakerText.color = new Color(1f, .88f, .65f);
            footerText = CreateTextRegion("ContinueHint", 18);

            scrollTrack = CreateArt(panel.transform, "ScrollTrack", "Scroll_Track");
            PositionArt(scrollTrack.rectTransform, Vector2.one, Vector2.one, Vector2.zero, new Vector2(12, 1));
            scrollThumb = CreateArt(scrollTrack.transform, "ScrollThumb", "Scroll_Thumb");
            PositionArt(scrollThumb.rectTransform, new Vector2(.5f, 1f), new Vector2(.5f, 1f), Vector2.zero, new Vector2(12, 28));

            CreatePortraitSlot();

            choiceRow = new GameObject("ChoiceRow", typeof(RectTransform));
            choiceRow.transform.SetParent(panel.transform, false);
            RectTransform choiceRect = choiceRow.GetComponent<RectTransform>();
            choiceRect.anchorMin = new Vector2(1f, 0f);
            choiceRect.anchorMax = new Vector2(1f, 0f);
            choiceRect.pivot = new Vector2(1f, 0f);
            choiceRect.anchoredPosition = new Vector2(-28f, 24f);
            choiceRect.sizeDelta = new Vector2(520f, 52f);

            confirmButton = CreateChoiceButton(choiceRow.transform, "ConfirmButton", new Vector2(-270f, 0f));
            cancelButton = CreateChoiceButton(choiceRow.transform, "CancelButton", Vector2.zero);
            SetButtonArt(confirmButton, "Choice_Primary");
            SetButtonArt(cancelButton, "Choice_Secondary");
            confirmButton.navigation = HorizontalChoice(cancelButton);
            cancelButton.navigation = HorizontalChoice(confirmButton);

            advanceButton = CreateControl("AdvanceDialogue", "Advance_Cue", new Vector2(1f, 0f),
                new Vector2(1f, 0f), new Vector2(-26f, 22f), new Vector2(92, 36), AdvanceFromInput);
            autoButton = CreateControl("AutoDialogue", "Auto_OFF_Normal", Vector2.one,
                Vector2.one, new Vector2(-30f, -16f), new Vector2(144, 50), ToggleAuto);
            advanceButton.navigation = HorizontalChoice(autoButton);
            autoButton.navigation = HorizontalChoice(advanceButton);
            autoFocusLeft = CreateArt(autoButton.transform, "FocusLeft", "Focus_Bracket_Left");
            PositionArt(autoFocusLeft.rectTransform, new Vector2(0, .5f), new Vector2(1, .5f), Vector2.zero, new Vector2(15, 46));
            autoFocusRight = CreateArt(autoButton.transform, "FocusRight", "Focus_Bracket_Right");
            PositionArt(autoFocusRight.rectTransform, new Vector2(1, .5f), new Vector2(0, .5f), Vector2.zero, new Vector2(15, 46));
            autoFocusLeft.enabled = autoFocusRight.enabled = false;

            panel.SetActive(false);
        }

        private Sprite LoadArt(string name) => dialogueArt[name];

        private Image CreateArt(Transform parent, string objectName, string asset)
        {
            var image = new GameObject(objectName, typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(parent, false);
            image.sprite = LoadArt(asset);
            image.raycastTarget = false;
            return image;
        }

        private static void PositionArt(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private Button CreateControl(string name, string asset, Vector2 anchor, Vector2 pivot,
            Vector2 position, Vector2 size, UnityEngine.Events.UnityAction action)
        {
            Image image = CreateArt(panel.transform, name, asset);
            PositionArt(image.rectTransform, anchor, pivot, position, size);
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);
            return button;
        }

        private static Navigation HorizontalChoice(Button other) => new Navigation
        {
            mode = Navigation.Mode.Explicit,
            selectOnLeft = other,
            selectOnRight = other
        };

        private void SetButtonArt(Button button, string state)
        {
            button.image.sprite = LoadArt(state + "_Normal");
            button.image.color = Color.white;
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState
            {
                highlightedSprite = LoadArt(state + "_Hover"),
                pressedSprite = LoadArt(state + "_Pressed"),
                selectedSprite = LoadArt(state + "_Focused"),
                disabledSprite = LoadArt(state + "_Disabled")
            };
        }

        private UnityEngine.UI.Text CreateTextRegion(string name, int size)
        {
            var text = new GameObject(name, typeof(UnityEngine.UI.Text)).GetComponent<UnityEngine.UI.Text>();
            text.transform.SetParent(panel.transform, false);
            text.font = dialogueText.font; text.fontSize = size; text.color = Color.white;
            text.alignment = TextAnchor.UpperLeft; text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        /// <summary>초상화 영역은 Sprite가 있을 때만 활성화하며, 없을 때에는 빈 여백도 남기지 않습니다.</summary>
        private void CreatePortraitSlot()
        {
            portraitRoot = new GameObject("PortraitSlot", typeof(Image));
            portraitRoot.transform.SetParent(panel.transform, false);
            Image frame = portraitRoot.GetComponent<Image>();
            frame.color = new Color(0.14f, 0.19f, 0.28f, 1f);
            frame.raycastTarget = false;
            RectTransform frameRect = portraitRoot.GetComponent<RectTransform>();
            frameRect.anchorMin = new Vector2(0f, 1f);
            frameRect.anchorMax = new Vector2(0f, 1f);
            frameRect.pivot = new Vector2(0f, 1f);
            frameRect.anchoredPosition = new Vector2(20f, -16f);
            frameRect.sizeDelta = new Vector2(150f, 150f);

            GameObject imageObject = new GameObject("PortraitImage", typeof(Image));
            imageObject.transform.SetParent(portraitRoot.transform, false);
            portraitImage = imageObject.GetComponent<Image>();
            portraitImage.preserveAspect = true;
            portraitImage.raycastTarget = false;
            RectTransform imageRect = imageObject.GetComponent<RectTransform>();
            imageRect.anchorMin = Vector2.zero;
            imageRect.anchorMax = Vector2.one;
            imageRect.offsetMin = new Vector2(6f, 6f);
            imageRect.offsetMax = new Vector2(-6f, -6f);
            var ornament = CreateArt(portraitRoot.transform, "PortraitFrame", "Portrait_Frame");
            ornament.rectTransform.anchorMin = Vector2.zero;
            ornament.rectTransform.anchorMax = Vector2.one;
            ornament.rectTransform.offsetMin = ornament.rectTransform.offsetMax = Vector2.zero;
            portraitRoot.SetActive(false);
        }

        private void ApplyPortrait(string speakerId)
        {
            Sprite portrait = DialoguePortraitCatalog.GetPortrait(speakerId);
            bool hasPortrait = portrait != null;
            portraitImage.sprite = portrait;
            portraitRoot.SetActive(hasPortrait);
            bodyViewport.offsetMin = new Vector2(hasPortrait ? 190f : 28f, 20f);
            layoutDirty = true;
        }

        /// <summary>선택지 버튼의 공통 크기와 읽기 쉬운 글자 스타일을 구성합니다.</summary>
        private Button CreateChoiceButton(Transform parent, string objectName, Vector2 position)
        {
            GameObject buttonObject = new GameObject(objectName, typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(1f, 0f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(250f, 48f);
            buttonObject.GetComponent<Image>().color = new Color(0.18f, 0.24f, 0.34f, 1f);

            GameObject labelObject = new GameObject("Label", typeof(Text));
            labelObject.transform.SetParent(buttonObject.transform, false);
            Text label = labelObject.GetComponent<Text>();
            label.font = dialogueFont != null ? dialogueFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 22;
            label.color = Color.white;
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            return buttonObject.GetComponent<Button>();
        }

        /// <summary>이전 상호작용의 Listener가 다음 선택에서 다시 실행되지 않도록 교체합니다.</summary>
        private void ConfigureButton(Button button, string label, UnityEngine.Events.UnityAction action)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                if (!IsOpen || !choiceRow.activeSelf || !CanBeginInteractionThisFrame) return;
                inputBlockedFrame = Time.frameCount;
                action();
            });
            button.GetComponentInChildren<Text>().text = label;
        }
    }
}
