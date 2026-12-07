using System.Collections;
using ProjectLimitless.Core;
using ProjectLimitless.Player;
using ProjectLimitless.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectLimitless.World
{
    /// <summary>Field 02의 회피 흔적과 Field 03의 조사·푸른 빛을 stable ID 기반으로 연결합니다.</summary>
    public static class MainQuest08FieldFlow
    {
        public const string QuestId = "main_08_what_they_avoid";
        public const string Trace01 = "field02_main08_avoid_trace_01";
        public const string Trace02 = "field02_main08_avoid_trace_02";
        public const string Trace03 = "field02_main08_avoid_trace_03";
        public const string WheelTracks = "field02_main08_paul_wheel_tracks";
        public const string Field03Entry = "field03_main08_entry";
        public const string Investigation = "field03_main08_investigation_trace";
        public const string DeepZone = "field03_main08_deep_zone";
        internal static readonly Vector2 LightPosition = new Vector2(.4f, -3.55f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize() { SceneManager.sceneLoaded -= Install; SceneManager.sceneLoaded += Install; }

        private static void Install(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "Field_02" && scene.name != "Field_03") return;
            if (QuestService.GetState(QuestId) == QuestState.Available) QuestService.TryStart(QuestId);
            if (DialoguePresenter.Instance == null) new GameObject("DialogueSystem").AddComponent<DialoguePresenter>();
            GameObject root = new GameObject("MainQuest08FieldFlow"); SceneManager.MoveGameObjectToScene(root, scene);
            if (scene.name == "Field_02")
            {
                Site(root.transform, "AvoidTrace01", Trace01, new Vector2(4.7f,-2.8f), "◇ 옆으로 꺾인 거미 흔적");
                Site(root.transform, "AvoidTrace02", Trace02, new Vector2(6.1f,-3.7f), "◇ 되돌아간 뱀의 흔적");
                Site(root.transform, "AvoidTrace03", Trace03, new Vector2(7.4f,-4.6f), "◇ 비어 있는 둥근 구역");
                Site(root.transform, "PaulWheelTracks", WheelTracks, new Vector2(8.3f,-5.25f), "◇ 일정한 두 줄의 바퀴 자국");
                DrawTracks(root.transform, new Vector2(8.3f,-5.25f));
            }
            else
            {
                QuestRuntimeState active = QuestService.ActiveMainQuest;
                if (active?.Definition.QuestId == QuestId && active.CurrentObjective?.TargetId == Field03Entry)
                    QuestService.NotifyLocationReached(Field03Entry);
                Site(root.transform, "InvestigationTrace", Investigation, new Vector2(0f,-1.5f), "◇ 가지와 돌이 놓인 흔적");
                Location(root.transform, "DeepQuietZone", DeepZone, new Vector2(0f,-5.2f));
            }
            root.AddComponent<MainQuest08Visibility>();
        }

        private static void Site(Transform parent,string name,string id,Vector2 at,string label)
        { var go=new GameObject(name,typeof(CircleCollider2D),typeof(MainQuest08Interactable)); go.transform.SetParent(parent,false); go.transform.position=at;
          go.GetComponent<CircleCollider2D>().isTrigger=true; go.GetComponent<CircleCollider2D>().radius=1.15f; go.GetComponent<MainQuest08Interactable>().Configure(id,label); QuestNavigationTarget.Attach(go,id,label.TrimStart('◆','◇',' '),new Vector3(0,1.45f,0)); }
        private static void Location(Transform parent,string name,string id,Vector2 at)
        { var go=new GameObject(name,typeof(CircleCollider2D),typeof(MainQuest08Location)); go.transform.SetParent(parent,false); go.transform.position=at;
          go.GetComponent<CircleCollider2D>().isTrigger=true; go.GetComponent<CircleCollider2D>().radius=1.4f; go.GetComponent<MainQuest08Location>().Configure(id); }
        private static void DrawTracks(Transform parent,Vector2 at)
        { foreach(float x in new[]{-.28f,.28f}) { var q=GameObject.CreatePrimitive(PrimitiveType.Quad); q.name="StableWheelTrack"; q.transform.SetParent(parent,false); q.transform.position=at+new Vector2(x,0);
            q.transform.localScale=new Vector3(.12f,1.5f,1); Object.Destroy(q.GetComponent<MeshCollider>()); var r=q.GetComponent<Renderer>(); r.material=new Material(Shader.Find("Sprites/Default")); r.material.color=new Color(.13f,.09f,.05f,.55f); r.sortingOrder=4; } }

        internal static DialogueLine[] Lines(string id)
        {
            string player=string.IsNullOrWhiteSpace(GameSessionData.PlayerName)?"플레이어":GameSessionData.PlayerName;
            DialogueLine L(string who,string name,string text,string dialogueId=null)=>new DialogueLine(who,name,text,dialogueId);
            if(id==Trace01) return new[]{L(CompanionRosterService.TaeonId,"태온","잠깐만요.", "main08_taeon_supp_001"),L(CompanionRosterService.TaeonId,"태온","여기부터 흔적이 거의 없습니다.", "main08_taeon_supp_002"),L(CompanionRosterService.MielId,"미엘","몬스터가 적다는 건 좋은 일 아닌가요?", "main08_miel_supp_001")};
            if(id==Trace02) return new[]{L(CompanionRosterService.TaeonId,"태온","평소라면 그렇겠죠.", "main08_taeon_supp_003"),L(CompanionRosterService.TaeonId,"태온","그런데 조금 전까지 이쪽으로 이어지던 흔적들이 전부 방향을 바꾸고 있습니다.", "main08_taeon_supp_004")};
            if(id==Trace03) return new[]{L(CompanionRosterService.MielId,"미엘","없어진 게 아니네요.", "main08_miel_supp_002"),L(CompanionRosterService.MielId,"미엘","다들 이쪽을 피해서 지나가고 있어요.", "main08_miel_supp_003"),L(CompanionRosterService.TaeonId,"태온","초원에서는 무언가를 피해 밀려오는 것처럼 보였습니다.", "main08_taeon_supp_005"),L(CompanionRosterService.TaeonId,"태온","여기서는 그 방향이 조금 더 분명합니다.", "main08_taeon_supp_006"),L("",player,"그러면 우리가 찾던 방향은 맞는 것 같습니다.")};
            if(id==WheelTracks) return new[]{L(CompanionRosterService.MielId,"미엘","이 흔적… 폴 씨 것 아닐까요?", "main08_miel_supp_004"),L(CompanionRosterService.TaeonId,"태온","폭이 같습니다. 아마 맞을 겁니다.", "main08_taeon_supp_007")};
            if(id==Investigation) return new[]{L(CompanionRosterService.TaeonId,"태온","누군가 이곳을 조사한 흔적입니다.", "main08_taeon_supp_008"),L(CompanionRosterService.MielId,"미엘","폴 씨일까요?", "main08_miel_supp_005"),L("",player,"아마 먼저 안쪽으로 간 것 같습니다.")};
            return new[]{L(CompanionRosterService.MielId,"미엘","조용하네요.", "main08_miel_supp_006"),L(CompanionRosterService.TaeonId,"태온","너무 조용합니다.", "main08_taeon_supp_009"),L(CompanionRosterService.MielId,"미엘","몬스터들이 여기를 피하는 이유가 있는 거겠죠?", "main08_miel_supp_007"),L(CompanionRosterService.TaeonId,"태온","그 이유가 무엇인지는 아직 모르겠습니다.", "main08_taeon_supp_010"),L("",player,"안쪽을 확인해보죠."),L(CompanionRosterService.MielId,"미엘","…저쪽에서 빛이 났어요.", "main08_miel_supp_008"),L(CompanionRosterService.TaeonId,"태온","마법 같습니다.", "main08_taeon_supp_011"),L("",player,"가보죠.")};
        }
    }

    public sealed class MainQuest08Visibility:MonoBehaviour
    { private void OnEnable(){QuestService.Changed+=Refresh;Refresh();} private void OnDisable()=>QuestService.Changed-=Refresh;
      private void Refresh(){bool active=QuestService.ActiveMainQuest?.Definition.QuestId==MainQuest08FieldFlow.QuestId; foreach(Transform c in transform)c.gameObject.SetActive(active);} }

    public sealed class MainQuest08Interactable:MonoBehaviour
    { string id,label; PlayerController nearby; InputAction action; GameObject marker;
      public void Configure(string stableId,string text){id=stableId;label=text;}
      private void Start(){marker=MakeLabel(label+"\n[E/F] 확인"); action=new InputAction("Main08Interact",InputActionType.Button); action.AddBinding("<Keyboard>/e");action.AddBinding("<Keyboard>/f");action.AddBinding("<Gamepad>/buttonSouth");action.performed+=_=>Interact();action.Enable();QuestService.Changed+=Refresh;Refresh();}
      private void OnDestroy(){QuestService.Changed-=Refresh;action?.Dispose();} private void OnTriggerEnter2D(Collider2D c){nearby=c.GetComponent<PlayerController>()??nearby;Refresh();} private void OnTriggerExit2D(Collider2D c){if(c.GetComponent<PlayerController>()==nearby)nearby=null;Refresh();}
      bool Current()=>QuestService.ActiveMainQuest?.Definition.QuestId==MainQuest08FieldFlow.QuestId&&QuestService.ActiveMainQuest.CurrentObjective?.TargetId==id;
      void Refresh(){if(marker!=null)marker.SetActive(Current());} void Interact(){if(nearby==null||!Current()||WorldModalState.IsOpen)return;DialoguePresenter.Instance.ShowSequence(MainQuest08FieldFlow.Lines(id),()=>{QuestService.NotifyInteraction(id);if(GameSaveService.CurrentSlotIndex>0)GameSaveService.SaveCurrentSession();});DialoguePresenter.Instance.TrackDistance(nearby.transform,transform,3f);}
      GameObject MakeLabel(string text){var root=new GameObject("QuestMarker",typeof(Canvas),typeof(CanvasScaler));root.transform.SetParent(transform,false);root.transform.localPosition=new Vector3(0,1.5f,0);root.transform.localScale=Vector3.one*.01f;var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.WorldSpace;canvas.sortingOrder=22;root.GetComponent<RectTransform>().sizeDelta=new Vector2(340,70);var t=new GameObject("Text",typeof(Text)).GetComponent<Text>();t.transform.SetParent(root.transform,false);t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=23;t.alignment=TextAnchor.MiddleCenter;t.color=new Color(.4f,.82f,1f);t.text=text;t.rectTransform.anchorMin=Vector2.zero;t.rectTransform.anchorMax=Vector2.one;t.rectTransform.offsetMin=Vector2.zero;t.rectTransform.offsetMax=Vector2.zero;return root;}
    }

    public sealed class MainQuest08Location : MonoBehaviour
    {
        // 네 안전지대 NPC 사이의 열린 길입니다. 이 반경에는 물리 Collider를 추가하지 않습니다.
        private const float InspectRadius = .55f;
        private const float FramesPerSecond = 8f;
        private const string LightResource = "StoryVFX/Main11_MysteriousLight_VFX8_1024x512";
        private string id;
        private SpriteRenderer lightRenderer;
        private Sprite[] frames;
        private QuestNavigationTarget navigation;
        private GameObject investigationRing;
        private bool stagingDialogue;
        private float lightStart;

        public void Configure(string value) => id = value;
        internal bool IsLightRevealed => IsCurrent && QuestService.Main08LightRevealed;
        private bool IsCurrent => QuestService.ActiveMainQuest?.Definition.QuestId == MainQuest08FieldFlow.QuestId &&
            QuestService.ActiveMainQuest.CurrentObjective?.TargetId == id;

        private void Start()
        {
            frames = Resources.LoadAll<Sprite>(LightResource);
            System.Array.Sort(frames, (a, b) => string.CompareOrdinal(a.name, b.name));
            lightRenderer = new GameObject("Main08MysteriousLight", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
            lightRenderer.transform.SetParent(transform, false);
            lightRenderer.transform.position = MainQuest08FieldFlow.LightPosition;
            lightRenderer.sortingOrder = 20;
            lightRenderer.enabled = false;
            CreateInvestigationRing();
            navigation = QuestNavigationTarget.Attach(gameObject, id, "깊은 구역");
            QuestService.Changed += Refresh;
            Refresh();
        }

        private void CreateInvestigationRing()
        {
            // 빛과 같은 Transform 아래의 링으로 실제 입력 반경을 표시합니다.
            investigationRing = new GameObject("Main08InvestigationRing");
            investigationRing.transform.SetParent(lightRenderer.transform, false);

            var material = new Material(Shader.Find("Sprites/Default"));
            investigationRing.AddComponent<MainQuest09MarkerMaterial>().OwnedMaterial = material;
            DrawRing("Outline", Color.black, .10f, 18, material);
            DrawRing("White", Color.white, .045f, 19, material);
        }

        private void DrawRing(string name, Color color, float width, int order, Material material)
        {
            var line = new GameObject(name).AddComponent<LineRenderer>();
            line.transform.SetParent(investigationRing.transform, false);
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = 32;
            line.widthMultiplier = width;
            line.startColor = line.endColor = color;
            line.sharedMaterial = material;
            line.sortingOrder = order;
            for (int i = 0; i < line.positionCount; i++)
            {
                float angle = i * Mathf.PI * 2f / line.positionCount;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * InspectRadius);
            }
        }

        private void OnDestroy()
        {
            QuestService.Changed -= Refresh;
            WorldModalState.Release(this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<PlayerController>() == null) return;
            TryStartDiscovery();
        }

        private void TryStartDiscovery()
        {
            if (!IsCurrent || stagingDialogue || QuestService.Main08LightRevealed || WorldModalState.IsOpen) return;
            DialogueLine[] lines = MainQuest08FieldFlow.Lines(id);
            DialoguePresenter.Instance.ShowSequence(lines[..5], () => StartCoroutine(RevealThenSpeak(lines[5..])));
        }

        private IEnumerator RevealThenSpeak(DialogueLine[] lines)
        {
            if (!IsCurrent || !WorldModalState.TryAcquire(this)) yield break;
            stagingDialogue = true;
            ShowLight();
            // 렌더될 시간을 준 뒤 승인된 미엘 대사와 음성을 기존 순서대로 재생합니다.
            yield return new WaitForSecondsRealtime(1f / FramesPerSecond);
            WorldModalState.Release(this);
            if (!IsCurrent) { stagingDialogue = false; Refresh(); yield break; }
            DialoguePresenter.Instance.ShowSequence(lines, () =>
            {
                stagingDialogue = false;
                QuestService.RevealMain08Light();
                if (GameSaveService.CurrentSlotIndex > 0) GameSaveService.SaveCurrentSession();
            });
        }

        private void ShowLight()
        {
            if (frames.Length == 0 || lightRenderer.enabled) return;
            lightRenderer.sprite = frames[0];
            lightRenderer.enabled = true;
            lightStart = Time.unscaledTime;
        }

        private void Refresh()
        {
            bool inspectReady = IsLightRevealed;
            // 발견 전에는 기존 트리거를 가리키고, 조사 단계부터 빛을 기준으로 거리와 문구를 계산합니다.
            navigation.transform.SetParent(inspectReady ? lightRenderer.transform : transform, false);
            navigation.transform.localPosition = Vector3.zero;
            navigation.enabled = IsCurrent;
            navigation.Configure(id, inspectReady ? "의문의 빛 · E/F/A 조사" : "깊은 구역");
            if (!inspectReady) investigationRing.SetActive(false);
            if (inspectReady) ShowLight();
            else if (!stagingDialogue || !IsCurrent) lightRenderer.enabled = false;
        }

        private void Update()
        {
            investigationRing.SetActive(IsLightRevealed && !WorldModalState.HidesWorldGuidance);
            if (lightRenderer.enabled)
            {
                int frame = Mathf.FloorToInt((Time.unscaledTime - lightStart) * FramesPerSecond) % frames.Length;
                lightRenderer.sprite = frames[frame];
            }
            // 대화 도중 Esc 등으로 닫은 경우에는 빛과 발견 단계를 되돌립니다.
            if (stagingDialogue && !WorldModalState.IsOwnedBy(this) && !DialoguePresenter.Instance.IsOpen)
            {
                stagingDialogue = false;
                Refresh();
            }
        }

        internal bool TryInspect(Transform player)
        {
            if (!IsCurrent || !QuestService.Main08LightRevealed || player == null ||
                WorldModalState.IsOpen || !DialoguePresenter.Instance.CanBeginInteractionThisFrame ||
                Vector2.Distance(player.position, lightRenderer.transform.position) > InspectRadius) return false;
            DialoguePresenter.Instance.BlockInteractionThisFrame();
            QuestService.NotifyLocationReached(id);
            if (GameSaveService.CurrentSlotIndex > 0) GameSaveService.SaveCurrentSession();
            return true;
        }
    }
}
