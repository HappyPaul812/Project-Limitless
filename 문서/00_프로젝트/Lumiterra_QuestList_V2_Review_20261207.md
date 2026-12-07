# Chapter4 루미테라 환경 및 퀘스트 목록 UI v2 검수

2026-12-07 · 현행 기준 `7842b38e`, 대화창 제품 `9f2241be` · Unity 6000.6.5f1.

## A. 루미테라 환경 — 제작 최종 PASS / Unity 적용 보류

- ZIP SHA256 `affae2d3e03c0b34aef32aab77f58c5b364984136a8edfc8b305126ccf67454b`. CRC 72/72·Manifest 70/70·SHA256SUMS 71/71·PNG 65/65. 신규 26종 및 기존 25종입니다. 재사용 25종은 승인 F2 ZIP 24개와 저장소 Arbel 관목 1개에 바이트 일치합니다. 원본 F1·F2를 보호했습니다. [신규 아트 납품 e9df11a0](https://github.com/HappyPaul812/Project-Limitless/commit/e9df11a0) · [승인 도시 기획 5c8a3c8d](https://github.com/HappyPaul812/Project-Limitless/commit/5c8a3c8d598290e66ee9b46e4e88048b598b9d2d).
- 128 PPU, 4,352×2,560px 타일과 212개 배치를 좌표·회전대로 독립 재조립했습니다. 제출 조립 RGBA 및 표시 장애물 마스크와 차이 0픽셀입니다. 서문→중앙 광장→동문의 본선 열별 최소·공통 폭 모두 **384px**입니다. 1.5 WU(192px) 연속 통행 띠를 포함한 보호 사각형 27개와 지름 2.5 WU(320px) 회전원 6개에서 장애물 침범 0픽셀입니다.
- 지름 192px 원형 모델로 서문과 목적지 18개가 같은 접근 성분에 속함을 확인했습니다. 북측 폴의 집·일반 주택, 북동 엘디온 공방·작업대·회로 교육, 남서 치유·잡화·파티/펫, 남중앙 은행·장비, 남동 스킬 상점은 지정 접근 띠가 열려 있습니다. 북서 고요한 정원과 남동 별빛 찻자리는 분리돼 있고 분수·포탈 접근도 별개입니다. 외관 문 앞까지의 접근을 판정했으며 실제 문 통과·실내 Scene·문턱·Collider는 구현 후 검증 항목입니다.
- 분수 정상/정지와 공방 외곽 등주 정상/고장의 대체 PNG를 동일 위치에 적용한 합집합 마스크에서도 보호 영역 27개·회전원 6개와 대상 18개 접근을 통과했습니다. 복구 후보는 정상 외형으로 되돌리는 계약입니다. 안전 도시의 전투·스폰 영역 배열은 모두 비어 있습니다. 실제 스폰·NPC·몬스터·Unity 맵 적용은 보류입니다.
- 납품 실측판 `City/review/02_Clearance_128PPU.png` SHA256 `97ee1aff56f611f252d760524699b079433cf8d7e93cd9ad0a002847aec128fb`, 독립 조립 `Lumiterra_Independent_Native.png` SHA256 `6a518c9e4b0874be7652bc228f83e5693e051a356d3c508604793763321d50cd`.

## B. 퀘스트 목록 UI v2 — 파일·시안 검수 PASS / 기술 검수 PARTIAL

- ZIP SHA256 `05abe618800e396f0e8a520baf7181d41790840f24a0d945e3cc56e9a91ce472`. CRC 59/59·Manifest 57/57·SHA256SUMS 58/58·PNG 54/54. 독립 RGBA 35종과 탭·행·추적·닫기 상태 이미지 24종을 확인했습니다. [리뉴얼 납품 46cf61ed](https://github.com/HappyPaul812/Project-Limitless/commit/46cf61ed).
- 남색·금색, 활성 탭과 포커스의 독립 표시, 이름·상세 가독성, 메인/서브 각 빈 상태가 두 화면비 시안에 있습니다. 현재 Unity의 목록은 혼합 섹션입니다. 합성 Main24와 실제 서브 정의 14종을 불러와 현행 54px 행, 닫기 320×48·추적 300×48, Q/View·Esc/B, 게임패드 행 선택, T/Y 추적, Tab 포커스를 확인했습니다. 현행 배치에서 긴 상세가 최대 44.53 Canvas px 넘친 표본이 있었고, 상세 패널에는 ScrollRect가 없습니다. 목록은 ScrollRect를 사용하나 행 포커스가 유지된 상태에서 설정한 스크롤 값이 다음 업데이트에 선택 행 기준으로 되돌아갔습니다.
- 두 화면비 비교판 왼쪽은 Unity 6000.6.5f1 현행 실행, 오른쪽은 납품 오프라인 시안입니다. 일부 서브 비교의 데이터 예시는 다릅니다. 새 탭, 상태 Sprite의 실제 전환, 개편본 입력 및 물리 장치는 적용 승인 후 검증 항목입니다. 현행 표적 14 PASS, 종료 0, C# 오류 0. 기존 Unity Search 초기화 예외 1건이 재현됐습니다.

### 데이터 연결 및 입력 계약

- 메인 탭은 `QuestService.ActiveMainQuest` 0/1건, 서브는 `ActiveSideQuests` 0/N건을 `DisplayName` 순으로 표시합니다. 탭의 목록 필터와 선택은 UI 상태입니다. 안정 QuestId를 탭별로 기억하고 같은 분류 안에서 복원하거나 첫 행을 표시합니다. 빈 탭은 빈 안내와 상세를 갱신하고 추적 버튼을 비활성화합니다. 완료 이력·수락·보고 UI 추가는 범위 외입니다.
- 탭을 바꾸거나 행을 탐색할 때 전역 추적은 유지합니다. `TryTrack`은 유효한 현재 선택에 대한 명시 추적 버튼·T/Y에서만 호출합니다. `BuildDetails`의 현재 목표·완료 보고 대기·보상을 재사용하고, `QuestService.Changed`에 맞춰 현재 탭에서만 다시 그립니다. 퀘스트 데이터·저장·진행·보상 구조는 기존 계약을 따릅니다.
- 마우스는 탭 클릭으로 활성화합니다. 키보드 Tab/Shift+Tab은 포커스 순환, 탭 포커스에서 Enter/A는 해당 탭 활성화입니다. 좌우는 탭 스트립 내부 포커스 이동을 제안합니다. 현행 상하/D-pad·왼쪽 스틱 행 이동은 행 포커스 문맥으로 제한해 EventSystem Submit·탭 포커스와 중복되지 않게 합니다. Q/View·Esc/B·T/Y는 유지합니다.
- 상세는 고정 버튼과 분리된 마스크+ScrollRect, 목록은 실제 행 경계를 기준으로 선택 변경 때만 자동 스크롤하도록 제안합니다. 마우스 휠은 포인터 영역에, 키보드 및 패드는 현재 포커스 영역에만 전달합니다. 목록·상세 스크롤과 탭을 동시에 처리하지 않도록 실장 후 합성 입력·물리 입력으로 확인해야 합니다.

## 증거 및 보호

로컬 `Temp/LumiterraQuestList20261207/`에 계측·현행 Unity 로그와 메인/서브/빈 상태의 두 화면비 비교 6장을 보관했습니다.

- `Quest_Main_16x9_Comparison.png` SHA256 `7deee1c34a8694874e7b8d35bfccea989c45b9da126ed39c1b1c861a86a16337`.
- `Quest_Side_16x10_Comparison.png` SHA256 `6592b49aba9f792eb1a10af54d2d87fc8b4364b5a3dfde4028cfdadf60c5ab51`.
- `Unity_Quest_Verified.log` SHA256 `b391507fd516c4836acf7d316ff4f33687f0947a37dd980d33e0ac70c03cad90`.

대표 미술 승인 전 퀘스트 UI 제품 적용 보류. 대화창 `9f2241be`·팝업 `72764c0a`·설정 `06a69a37`·Main08 `7b867393`, 개인 Save/UserData·Discord·#85 HOLD 보호. 전체 회귀·main 병합·원격 Push 미수행. `LOCAL_COMMITTED / REMOTE_NOT_PUSHED`.
