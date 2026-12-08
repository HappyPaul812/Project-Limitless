# 도움말 완성 부품·기갑토끼 v2·잔여 UI 검수 — 2026-12-08

기준은 로컬 `35c55704`, [기갑토끼 c7d00e96](https://github.com/HappyPaul812/Project-Limitless/commit/c7d00e96), [도움말 c23a3a13](https://github.com/HappyPaul812/Project-Limitless/commit/c23a3a13), [잔여 UI 감사 d7732aa3](https://github.com/HappyPaul812/Project-Limitless/commit/d7732aa3)입니다.

## 도움말 완성 부품 — 오프라인 PASS

- ZIP SHA256 `222aa8a5cc345498d465c886afd83d6e3638253b431343158be3f143d21c3c04`, CRC 182/182, Manifest 180/180, SHA256 181/181, PNG 163/163.
- 승인 v2 동봉 ZIP 및 기존 원본 56개 바이트 동일. 전체 구성 67개 중 신규 8·파생 3 및 재사용 54개가 RGBA입니다. 재사용 `Art/Reuse/Characters/Physical_Mage_Male.png`, `Art/Reuse/World/Grassland.png` 두 개는 승인 원본 형식인 RGB입니다. 원본 56종 보존을 우선하므로 두 파일을 변환하지 않았습니다.
- 납품의 조립/비교판 44개에서 왼쪽 승인판과 오른쪽 조립판이 각각 실제 원본과 픽셀 일치하고, 제출 조립판도 승인 v2와 일치합니다. 동봉 도구를 실행해 공식 문장 5개를 검증 후 별도 `Help_Complete_Rebound`로 재조립했습니다. 기존 `Help_Rebound_v2`의 공식 원본 5개와 바이트 동일, 길 화면 6개 픽셀 동일. 로컬 글꼴/렌더링 및 원본 문장 해상도가 달라 새 조립판과 납품 판 전체를 픽셀 일치로 판정하지 않았습니다.
- 제목 ‘LIMITLESS — 한계 없는 가능성’, 제작 목적 세 문단, 8개 분류, 은행 입출고·확장 및 가방 확장 준비 중 데이터가 승인 v2와 동일합니다. 16:9·16:10의 목차/본문/선택·포커스·스크롤 상태와 도움말·타이틀의 등급 예약 영역을 확인했습니다. 등급 데이터는 null, 실제 실기·공식 결과 반영은 별도입니다.

## 기갑토끼 v2 — PARTIAL

- ZIP SHA256 `325cf9a7be57ad4084c57cc92a50e7d4bd82003eff9d8312326cdaed8076a663`, CRC 156/156, Manifest 154/154, SHA256 155/155, PNG 113/113. v1 보호 원장 67개 바이트 일치에 기본 19장, 공격 후보 16장, 전리품 8이 포함됩니다.
- 신규 512×512 RGBA 46장과 GIF 9개 디코드·재생 간격 원장 일치. 북·동·서만 6×100ms로 고정 10FPS이며 공격 후보는 가변 재생 간격입니다. 동향 반전과 서향의 픽셀 동일 프레임은 0개입니다. 북향 역시 별도 후면 작화입니다. 독립 작화 확보 PASS. 재생 완료와 실제 전투 타격·접지 판정은 구분했습니다.

| 동작 | 품질 판정 | 유지·미결 |
| --- | --- | --- |
| 기존 기본 19장 | PASS | 바이트 보존 |
| 기존 뒷발 타격 본체 | PASS | `Frames/cyber_rabbit/Kick_Backward/`의 기존 4포즈 보호 |
| 뒷발 전체 연결 | PARTIAL | `GIF/V2/Kick_Backward_Link_Candidate.gif`는 우향 대기→남향 정면→반대 자세→타격→정면→대기를 잇는 8칸 증거이며 유일 포즈 7개입니다. 실제 연속 회전·복귀와 타격 프레임 이벤트는 남았습니다. |
| 앞발 타격 대안 | PARTIAL | `Candidates/V2/Kick_Forward_Alternate/` 8개 독립 포즈. 승인 뒷발 타격을 교체할 근거가 없으며 별도 디자인 선택과 타격 검증 대기. |
| 충전 | PARTIAL | `Candidates/V2/Charge/` 6장. 낮춤·발광의 흐름은 읽히고 v1 신규보다 기본 장갑색에 가깝습니다. 체형·윤곽 일관성 및 예고의 시작/최대 단계 계약 검증 필요. |
| 전격 도약 | PARTIAL | `Candidates/V2/Electric_Leap/` 8장. 이륙·공중·착지와 전격은 구분되나 공중 그림자 테두리, 유효 타격과 착지 접지 대기. |
| 펫 습격 | PARTIAL | `Candidates/V2/Pet_Assault/` 6장과 경로 GIF 확보. 등장·접촉·퇴장 이벤트와 실제 펫 배율을 확인해야 합니다. |
| 동쪽 보행 | PARTIAL | 독립 6장, 10FPS. 발 접지와 루프, 잔상 검증 필요. |
| 서쪽 보행 | PARTIAL | 독립 6장, 단순 반전 해소. `Candidates/V2/Move_West/` 프레임 01–05에서 보이는 지면 잔상과 좌우 비대칭 장갑 대조 필요. |
| 북쪽 보행 | PARTIAL | 독립 후면 6장으로 미제작 HOLD 해소. 남향 원본과 카메라 각도, 그림자 잔상과 접지 검증 필요. |

피벗 (0.5, 0.125), y448 및 256PPU는 이전 제안입니다. 프리뷰의 128/64/40px는 실제 게임 카메라 배율 검증으로 계산하지 않았습니다.

## 잔여 UI — 로컬 35c55704 코드 대조

| 실제 리뉴얼 대상 | 재사용 및 범위 |
| --- | --- |
| 시작 이야기 | `OpeningIntroController`의 내레이션 패널과 다음·일시정지·건너뛰기·다음부터 건너뛰기 체크 및 입력 안내. 공용 대화 프레임·다음 표시·가이드, 설정 체크 상태를 재사용할 수 있습니다. 도입 일러스트·음성·대사 보호. |
| NPC 의뢰/기존 업무 선택 | `SideQuestNpcPresenter`의 단색 패널/행/포커스. 공용 대화의 선택 상태 및 기존 목록 행 재사용. |
| 마차 탑승과 공용 분기 선택 | `Main21ChoicePanel`은 단색 버튼을 생성합니다. 공용 대화 Choice_Primary/Secondary 또는 일반 확인 패널 재사용. 마차, 루미테라 회로, Main24–26 등 동일 컴포넌트 경로를 한 번에 확인. `DialoguePresenter`의 내부 확인/취소는 이미 CommonDialogueV2를 로딩하므로 보호. |
| 월드 현장 안내·이름표·표식 | `NpcInteractionPrompt`, `PlayerNameplate` 및 NPC 머리 위 표시, `NpcQuestMarkerPresenter`, `QuestNavigationPresenter`. 공용 문장/이름표와 WorldHudV2 퀘스트 심볼·미니 프레임을 먼저 재사용하되 월드 앵커, 상단 HUD와의 겹침 및 표식 구분은 설계 확인 필요. |
| 전용 목표 HUD | `Main22GuidanceHud`·`Main23GuidanceHud`의 기존 이동/조사 및 Main24–26 분기 안내 패널. WorldHudV2 프레임/목표 표시 재사용, 전용 안내 위치만 리뉴얼. `QuestHudPresenter`의 Toast는 이미 `QuestMini_Updated`, 상시 미니는 Normal/Updated에 연결되어 신규 발주 제외. |

코드 대조이며 실제 GameView 레이아웃·물리 입력은 미검증입니다. Unity 적용·main 병합·원격 Push 없이 기존 승인 자산·Save/UserData·Discord·#85 HOLD를 보호했습니다.
