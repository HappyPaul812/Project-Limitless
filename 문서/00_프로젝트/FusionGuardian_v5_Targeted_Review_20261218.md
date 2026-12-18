# LIMITLESS / Chapter4 융합수호체 v5 표적 보완 (2026-12-18)

상태: TARGETED_REVIEW / 기술 검증 완료, 대표·Codex 미술 재검수 대기 / Unity 미적용 / main 변경 없음.

## 기준 및 범위

- 2026-12-18 대표 지시: v4의 북향 지지발·관절, 장갑 잠금·강타·복귀 보호. 동·서향 40px 접지와 방출 타격 피크만 보완.
- 기존 v4 제출 ZIP: `LIMITLESS_Chapter4_FusionGuardian_v4_TARGETED_REVIEW_20261218.zip` (SHA256 `ea9ebb0c3ca1a1eb4d3378d74ba79075ff1b9366872d5fd601d8959e54ccc82b`).
- Codex 검수 55166e07의 원격 공지: https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7761006647 ; v4 보고 커밋 caf44f30. 이번 수정 범위는 최신 대표 지시 우선.
- 기갑토끼 v5·전류살쾡이 v2·뇌철거미 v9 및 타 몬스터 작업/원본을 변경하지 않음. 이번 ZIP은 융합수호체만.

## 변경 및 보호

| 자산 | 변경 |
|---|---|
| Move_East 00–03 | 신규 4포즈: 00·01 가까운 앞발 접지/먼 앞발 스윙, 02·03 먼 앞발 접지/가까운 앞발 스윙. 장갑과 핵, 4개 다리 및 관절 구조 유지. |
| Move_West 00–03 | 신규 동향 자세의 좌우 대칭 파생 (서향 유지). |
| Current_Discharge 03 | 새 원화: 앞발 넓게 벌려 지지, 팔 관절 신전, 가슴·머리 들고 방출 반동. 02/04 및 05 복귀, 독립 VFX는 기존 파일 그대로. |
| 나머지 | 미변경. |

본체 PNG: 9개 변경(독립 생성형 신규 포즈 5개 + 좌우 대칭 파생 4개). GIF: 3개 변경. VFX: 0개 변경. 전체 이미지 이동·색 변경·프레임 순서 변경만으로 보행을 대체하지 않았음. 신규 원화 2종은 `Sources_New/FusionGuardian_v5_Walk_Atlas.png`, `Sources_New/FusionGuardian_v5_Discharge_Peak.png` 에 보존. 알파 연결요소로 분리하고 동향 4장에 동일 배율 0.60, 방출 피크 단독 원화에 0.36 사용, 고정 캔버스 y448 기반 정렬.

- 기존 28개 보호 원본 SHA256 전부 일치. v4 ZIP의 178개 파일 중 본체9+GIF3만 실제 미술/모션 변경. 메타데이터 5개(README, Manifest, Motion_Spec, Frame_QA, SHA256SUMS)를 갱신하므로 최종 기존 파일 161개 byte 동일; 기존 검수판 및 원화도 유지.
- Move_North, Armor_Lock, Armor_Smash, Current_Charge, Idle, Move_South, Hit, Defeat 및 기존 VFX의 모든 본체/스크립트 대상 GIF SHA256 일치. Lock03 = Smash00 원본 SHA256 동일.
- 방출 00/01/02/04/05 독립 PNG 및 GIF 디코딩 가시 픽셀 차이 0. 방출 03만 원래 독립 VFX를 합성.
- 모든 신규 본체 512x512 RGBA, 접지 기준 y448, PPU 256(기존 제안), Pivot (0.5, 0.125), 주요 알파 연결요소 1개. 본체 GIF 4/4/6 프레임 + 배율 비교 GIF 12개 모두 디코딩 프레임별 100ms(10FPS) 일치. 타격 03/300ms 기존 제안 유지.

## 실제 40px 검수 (512 고정 캔버스 축소, 런타임 검수 아님)

실제 GIF 디코딩 결과를 128/64/40px 고정 캔버스에서 비교. 40px 4배 nearest-neighbor 확대는 디테일 검수용으로만 사용.

- 동향 앞발을 그림상 수동 식별한 ROI (x 좌표 양끝 포함)에 대해 alpha >127인 유효 하단 픽셀 y값:
  - 00 가까운 발 x16–21: y34, 먼 발 x27–32: y30 (차이 4px).
  - 01 가까운 발 x12–16: y34, 먼 발 x27–32: y31 (차이 3px).
  - 02·03 가까운 발 x13–17: y31, 먼 발 x27–32: y34 (차이 3px).
  - 서향은 좌우 대칭. 전체 좌우 반쪽만 집계하면 뒷발이 포함되어 동일한 지지발 수치가 아님. ROI는 평면 이미지의 관절·접지 가독성 지표이지 물리 접지 판정이 아님.
- 동향 인접 4쌍 최적 전체 평행이동 후 mask IoU 0.8233/0.7814/0.9284/0.7423. 각 인접 유효 RGBA 변동 196/256/102/277px (최대 채널차 >35, alpha >96). v4 238/242/165/193px 대비 01→02 및 03→00 교대 경계에서 변화 증가. 02→03 스윙 변화는 작아 추가 제품 확인 필요.
- 방출 몸체만 40px 02→03, 03→04 유효 픽셀 변화 v4 284/313 → v5 320/328. 03은 몸체 너비 342→363px, 자세 외곽 높이 298→268px (가슴·머리 들고 앞발 넓게 뻗는 피크, 전체 스케일 확대가 아님). 몸체와 어깨 외형 유사성은 비교판에서 확인; 다만 02/04 대비 폭과 윤곽 변화는 자연스러움의 제품 검수 대상.
- 자체 시각 검수: 디코딩한 프레임과 고정 크기 비교판에서 접지 교대 및 피크 자세 차이는 확인. 제품 내 실제 카메라·타격 시점·40px 체감 판정은 미검증. 대표·Codex PASS 임의 선언 금지.

## 동일 결함 보완 횟수 및 전환 기준

동·서향 관절/접지 가독성과 방출 타격 본체 가독성의 공통 결함을 기준으로 개별 버전 단위의 보수적 집계. Monster8 공통 v4 검사에서도 해당 결함이 이미 열린 상태였으므로 독립 FusionGuardian v1 제작을 1차, v2=2차, v3=3차, v4=4차, **이번 v5=5차**로 기록. 40px를 정확히 명시한 v1 검수 *이후*의 보완만 센다면 후속 4회이나, 반복 방지 규칙에는 더 엄격한 5회차를 채택. 버전 번호만으로 자동 FAIL 판정하지 않음.

| 차수 | 보고 근거 | 상태 |
|---|---|---|
| 사전 공통 | Issue #135 [2026-12-08](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7511366028) | 방향별 보행/접지, 잠금·축적·방출·강타 차별 검수 미결 |
| 1 | [v1 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7726979128) | 40px 접지 및 방출 본체 PARTIAL |
| 2 | [v2 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7729665884) | 단순 이동 및 방출 본체 가독성 미결 |
| 3 | [v3 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7761006647) | 40px 접지 및 강타·방출·복귀 외형 미결 |
| 4 | v4 보고 caf44f30 및 대표의 v5 지시 | 북향·잠금·강타·복귀 보호, 동서/방출 피크만 미결 |
| 5 | 2026-12-18 본 납품 | 40px 실제 프레임 개선 확인, 최종 재검수 대기 |

**전환 조건:** 이번 v5도 같은 항목 FAIL 또는 PARTIAL 판정 시 동일 제작 방식의 v6 생성 금지, PhotoCraft 관절/포즈 편집 방식으로 이관. PhotoCraft는 이번 환경에서 실행하지 않았음; 실행 가능 환경에서 원본, 실패 클립, 40px 비교판, 정확한 프레임 목록, SHA256을 인계하고 해당 항목만 편집. 북향 등 기존 PASS 보호. PhotoCraft 전환 후에도 승인 전 Unity 적용 금지. 

## 납품

- 독립 PNG, GIF_Review, Review_V5 공식 대비/변경 전후/40px 디테일/실제 GIF 비교 및 배율별 GIF
- Docs/Manifest.json, Motion_Spec.json, Preserved.tsv, Frame_QA.json, SHA256SUMS.txt
- `LIMITLESS_Chapter4_FusionGuardian_v5_TARGETED_REVIEW_20261218.zip` 및 외부 .sha256
6d6dd4b35f41f81899db53827c5ad4c490b9f24ba8eb2ffe6543ef3e6eb8811d  LIMITLESS_Chapter4_FusionGuardian_v5_TARGETED_REVIEW_20261218.zip
