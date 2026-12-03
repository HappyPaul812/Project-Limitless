# Chapter4 F1 지면 모듈 v3 최종 재검수

2026-12-03 · 이전 검수 b45307d1 · 종합 **PARTIAL** · 최종 승인 대기

| 항목 | 판정 | 근거 |
| --- | --- | --- |
| 풀 변주 | PASS | 큰 면의 점묘 밀도 차가 줄고, 원본 남쪽→VarB 북쪽 접합 평균 RGB 차가 13.22에서 8.19로 내려갔습니다. 같은 조합을 주기적으로 놓으면 무늬가 반복됩니다. |
| 석재 변주 | PASS | 원본과 VarA/B를 섞은 반복판에서 이전 128px 사각형 경계가 사라졌습니다. 석재 줄눈은 이어집니다. |
| 흙→석재 전환 | PARTIAL | 수직 경계가 부드러워졌으며 남북으로 이어지는 점묘 띠는 남습니다. 전환 중심을 구간별로 좌우 분산하고 Soft 북·중·남 접합을 이어서 재확인해야 합니다. |
| 회전 도식 | PASS | 납품 표기가 (384,320)으로 수정됐습니다. 위치는 재조립 원점 기준이며, 그림의 상단 머리글은 80px입니다. 지름 320px 원 안 풀 침범은 0px입니다. |
| SHA256 자기 참조 | PASS | SHA256SUMS.txt가 자기 자신을 제외하며 나머지 32개가 모두 일치합니다. |

## 실물 및 배치 근거

- ZIP F:/Downloads/LIMITLESS_Chapter4_F1_GroundModules_v3_TARGETED_REVIEW_20261203.zip, 380,055 bytes, SHA256 b050f2056b0b65b5dfb94a9b04c5944e1fae1e705a793de252563faf678ca093.
- ZIP CRC 33/33, Manifest 크기·해시 31/31, PNG 검증·디코딩 30/30 PASS. 풀·흙길·석재·전환·경계 타일 25개는 128×128 RGBA이며 알파 공백 0입니다. v1 유지 타일 18개와 참조 2개는 바이트가 같습니다.
- 납품 도식의 10×5 타일 순서를 원본 PNG로 재조립했습니다. 외곽 풀 경계를 기준으로 계산한 최소 폭은 336px = 2.625 WU이며, 192px = 1.5 WU 연속 통행 띠와 320px = 2.5 WU 회전 원에 풀 침범 0px입니다. 128PPU에서 타일 한 변은 1 WU이며 서쪽 흙길에서 동쪽 석재 길로 이어집니다.
- Chapter1의 초록 풀과 흙길보다 v3의 풀은 점묘 대비가 남습니다. Chapter2 DryGrass보다 녹색 채도가 높고, Chapter2 SmallCobble 및 Chapter3 FlushStone보다 석재의 판형과 줄눈이 규칙적으로 읽힙니다. Chapter3 Frostway Earth와 비교하면 흙길의 따뜻한 색과 뭉친 픽셀 질감을 유지합니다.
- 실물 비교판: F:/study/codex/Project-Limitless/Temp/F1GroundV3QA20261203/F1_Ground_v2_v3_128PPU_Offline.png
- 승인 환경 비교판: F:/study/codex/Project-Limitless/Temp/HudV2GroundReview20261203/F1_Ch1_3_Repeat_128PPU_Offline.png
- 비교판과 폭 측정은 오프라인 PNG 재조립입니다. 실제 Unity GameView, Collider, 이동은 검증 범위에서 제외했습니다.

## 보호 상태

Unity 6000.6.5f1, HUD ebbd9362, 개인 Save/UserData, #85 HOLD 보호. Unity 본편 적용·main 병합·원격 Push 없음. GitHub #135 기록 대상.
