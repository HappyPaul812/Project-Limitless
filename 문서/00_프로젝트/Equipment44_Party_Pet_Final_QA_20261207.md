# 장착템 44종 및 동료·파티·펫 UI 최종 검수

2026-12-07 · 이전 검수 `4cf3bcb8` · 장비 정본 `037e2878` · 신규 아트 교체 원본 `eb15e3cde8541a059cbbe936b3844bd4c2b9f669` · UI 승인 시안 `1540b216` / 인계 `b5d6b2fd`.

## 장착템 44종 — PASS

- 인계 ZIP은 스크립트·안내·표본 3개로 CRC 및 표본 PNG 검증을 통과했다. 인계 ZIP 자체에는 Manifest와 SHA256 목록이 없다. 전체 SHA256은 `bd8e0db467b2d8e302c3279fa4ca9e7d72ed827040724e9aac8ff25db4bb82ce`.
- 8차 로컬 통합본과 고정 GitHub 커밋의 실물 PNG 2종을 사용해 `LIMITLESS_Chapter4_Equipment44_FINAL_TARGETED_REVIEW_20261207.zip`을 조립했다. SHA256은 `9ac660c0edf04d2f4b036b6ee6074654a9b8827a15995ca3476c16ce6286af84`. CRC 57파일, Manifest·SHA256SUMS, PNG 50개 무결성 통과.
- 승인 정본의 ID·명칭 44쌍 일치. 기본 6·판매 24·길 10·마도핵 4. 아이템 PNG 44개 모두 128×128 투명 RGBA, 고유 바이트. 누락·중복 0. 이전 통합본 42개 바이트 보존, 지적·마음의 상처 T4만 교체. 스탯·가격·레시피 데이터 변경 없음.
- 지적 T4는 공식 동행의 문장의 겹고리·중앙 별·외곽을, 마음의 상처 T4는 공식 이어진 심장석의 균열·연결 장식·하단 실루엣을 유지한다. 두 T4의 알파가 각 공식 T0 장비판과 16,384픽셀 모두 동일하다. T0 금색과 T4 은색·청색 강조는 어두운 배경과 밝은 배경에서 구별된다. 마음 T0의 사각 배경 제거 및 외곽 투명성을 밝은 배경에서 확인했다. T1 지팡이의 길고 가는 축과 뾰족한 청색 헤드는 30px에서 T0 원형 헤드 및 T2 장식과 구별된다. 작은 장식의 세부는 큰 크기에서 확인한다.
- 다섯 길 대조 출처는 GitHub `efe94385`과 일치하는 로컬 승인 PNG. 아래 파일은 모두 `Art/Characters/PathVisuals/` 기준이며 대조판에 각각 공식 원본·T0·T4를 나란히 배치했다.

| 길 | 공식 원본 | Git blob SHA-1 |
| --- | --- | --- |
| 시각 | Symbols/PathSymbol_Vision.png | c273d3dae605bca85edde7eaba8747ed530fdbed |
| 청각 | Symbols/PathSymbol_Hearing.png | d8c21bd15e34c24874e32942b15e984a1d740809 |
| 지적 | Intellectual/Path_Intellectual_Companion_Emblem.png | 41177d9a44df784718029dfa1b31bf51b046fa48 |
| 지체 | Symbols/PathSymbol_Mobility.png | 5abf7be0dc4f5d9a58738e975da55dc2a7484d23 |
| 마음의 상처 | EmotionalScar/Path_EmotionalScar_Heart.png | 60cf9024c5cb769962fe72ec0ecabb9a7b3f38ef |

## 동료·파티·펫 관리 UI — PARTIAL

- 납품 ZIP SHA256 `155dad2ccd238f30e0f251b0206ee40f44e49fd7fa86ab92af5c9fd475b4ef61`. CRC 139파일, Manifest 137행, SHA256SUMS 및 PNG 130개 검증 통과. 게임용 독립 투명 RGBA 87개, 오프라인 화면·상태 비교판 43개. 9그룹 × 7상태의 금색 선택 표식, 청색 포커스 모서리, 정상·호버·누름·비활성 구분 확인.
- 16:9 및 16:10에서 동료 조회·파티 편성·펫 조회·관리·분양 5화면 검수. 두 사수의 펫 2마리와 동일종, 사수별 독립 선택, 세린 미영입·대기, 하렌 영입, 파티 3인과 전열·후열, 목록 하단 스크롤 및 잔액 부족·보유 상태를 표본에서 확인했다. 펫 효과는 소유 사수에 귀속되며 펫 전용 HP·독립 턴·파티 슬롯과 개인 가방은 화면에 없다. 월드 조회와 NPC 편성·장착·분양 영역이 구분된다.
- 공식 원화 18경로를 검수용 체크아웃에서 Git blob과 대조해 별도 조립했다. 폴·미엘은 사용자 작업본에 로컬 수정이 있어 승인 체크아웃의 파일로 비교했다. 7개 시트의 검수용 크롭은 importer 또는 스프라이트 정의에서, 늑대는 승인 시안 프레임에서 가져왔다. 납품의 하렌 참조는 `Haren_Portrait.png`이고 승인 시안·현행 초상화 경로는 `Haren_Portrait_Transparent.png`다. 비교판에서만 투명본으로 합성했다. 플레이어의 P는 가변 캐릭터 예시용 표식이다.
- 승인 공용 UI 26종의 원본 SHA를 확인했으며 납품 부품에서 일치한 것은 0종이다. 원본 재사용 매핑 또는 대체안 승인이 필요하다. 납품 ZIP에는 공식 초상화·펫 PNG와 완성된 원화 합성 화면이 없다. 하렌 참조를 정정하고 승인 시안에 있던 Enter/A·Esc/B·탐색 안내를 가독성 있게 복원해야 한다. 비교판에만 적용한 원화 합성을 납품 수정으로 간주하지 않는다.
- 입력 명세의 마우스 호버·누름, Tab/Shift+Tab·방향키, Enter/Esc, 패드 A/B, 목록 스크롤·포커스 분리를 읽고 정적 예시와 대조했다. 실제 입력·포커스 복귀·스크롤 및 거래/저장 동작은 런타임 미검증이다.

## 증빙 및 보호

로컬 증빙 디렉터리 `F:/study/codex/Project-Limitless/Temp/EquipmentPartyFinal20261207/`

- `Equipment44_128_50_40_30.png` · SHA256 `a0925e79fa1f23f73fc2b98e57fa4d82c47b5635c64ffd9c0901d8024d911fb5`
- `Five_Path_Final.png` · SHA256 `382a9057c00ba851a78ead9ae06c34271bcccc21ace710b26fac71e018a8b089`
- `Official_Original_Before_After.png` · 두 T4 전후, 밝고 어두운 배경, T1 30px
- `Party_Pet_Final_720.png` · SHA256 `c55d748e801e2e9cfbb32a3617fa6aaa35feb65676c61da0a0aa5505bf56b4c7`
- `Party_Pet_Final_800.png` · SHA256 `894d557a4ade101f3ce8331cd08d143308df7f7cd49d19f72997d3ba210268eb`
- `UI_Fixtures.png` · 영입·대기·동일종·긴 목록·분양 비활성

오프라인 검수 전용. 장착템 PASS는 검수 판정이며 대표 미술 승인/제품 적용은 별도. Unity 6000.6.5f1 실행·적용, 기능 구현, 기획·승인 원화 변경, Save/UserData·Discord·#85 HOLD 변경, 원격 제품 Push 및 main 병합 없음.
