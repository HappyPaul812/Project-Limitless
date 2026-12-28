# Chapter5 환경 7종 전체 제작 — COMPLETE REVIEW (2026-12-29)

- 승인 기획: `c584d66aa4e8c0757477fd4ffff67b706edc3d9e`, [Issue #154](https://github.com/HappyPaul812/Project-Limitless/issues/154)
- 상태: **USER_ART_REVIEW_PENDING / OFFLINE_GEOMETRY_PASS / UNITY_NOT_APPLIED**
- 환경 7종, 실제 지도 후보 8장 (바람나루 실내 여관/기록실 분리).
- 납품 ZIP: `LIMITLESS_Chapter5_Environment7_COMPLETE_REVIEW_20261229.zip` (27,670,578 bytes)
- ZIP SHA256: `b8e4cb0f96a35b657a2563f7d4eec30686cd44c3ed7b0e37981e5dd921964ad4`
- 전체 배치도: `LIMITLESS_Chapter5_Environment7_Overview_20261229.png`; SHA256 `aa8ce9a2db15349fbe041b97792a6a7c78939f838d67c287cdbde70075bf2e09`
- 검수 ZIP 및 전체 배치도는 대표의 파일 라이브러리에 저장 완료. GitHub에는 기록만, 바이너리 및 Unity 프로젝트 미반영.
- ZIP CRC 211/211, Manifest 209개 payload 및 SHA256SUMS 210개 대상 대조 PASS. 독립 PNG 83종 (45 신규 후보, 38 기존 승인 ZIP 원본 바이트 복사). 75종 실제 배치/타일 참조, 8종 미배치 참고 원본 분리. 전체 426개 소품 배치.
- 기존 원화 수정 0. 재사용 38종 전부 해당 ZIP entry 바이트 일치. main `1b947c2d7b8d733d19318b9cc1f1808893732163` Git blob 일치 30종, 승인 이력 `8f63a3ed9af83e1919e343cb17996febc9f8019f` 일치 6종, 기본 잔디 `grass`와 올리브 `olive` 2종 기존 납품 ZIP 일치만 확인(현재 main 경로 미확인; Unity 연결 전 별도 확인). `Asset_Reuse.tsv`, `asset_registry.json`에 출처·SHA·실사용·원격 확인 상태 상세 기록.

## 지도 독립 검수
| 환경 | 지도 크기 px | 소품 | 본선 표본 여유 지름 px | 접근 | 회전 | 출입구 |
|---|---:|---:|---:|---:|---:|---:|
| F1 바람의 초원 | 3072×2304 | 88 | 455.60 | 9/9 | 3 | 2 |
| F2 속삭임의 숲 | 3072×2304 | 76 | 464.33 | 9/9 | 3 | 2 |
| 바람나루 마을 외부 | 3328×2560 | 31 | 461.20 | 12/12 | 3 | 2 |
| 바람나루 여관 | 1792×1408 | 21 | 490.00 | 8/8 | 3 | 1 |
| 바람나루 기록실 | 1792×1408 | 23 | 516.62 | 8/8 | 3 | 1 |
| F3 메아리 협곡 | 3328×2560 | 76 | 463.21 | 9/9 | 3 | 2 |
| F4 잊힌 감시탑 | 3072×2560 | 53 | 454.76 | 10/10 | 3 | 2 |
| 고대 바람의 신전 | 2816×2304 | 58 | 466.00 | 8/8 | 3 | 1 |
| 합계 | 8 지도 | 426 | 최소 454.76 | 73/73 | 24 | 13 |

- 128 PPU. 본선 보호 폭 설계 448px / 최소 요구 336px / 권장 384px; 시각적 본선 폭 544px. 320×320px 회전 공간 24곳에 충돌 0px. 개구 512px 출입구 13곳 충돌 0px. 보호 영역-충돌 픽셀 교차 0/8 지도.
- 192px 지름(반경 96px) 원형 오프라인 접근 모델. 본선 표본 여유 지름은 안쪽 중심선 표본의 장애물 거리×2이며 실제 Unity 연속 충돌 및 이동 보장 아님.
- F4 신전 앞 지상 안전 쉼터 896×560px. 엘리트 예약 구역과 분리. 신전 내부 안전쉼터 없음. F2 고장 난 바람 표지 후보 포함.
- 지면·경계/길 우선 배치 후 소품; 신규 자연/바람/궁술/독성 식물 컨셉 소품과 기존 원화 조합. 신규 소품 질감은 기존 승인 원화와 다소 차이 있으므로 대표 미술 승인 필요.
- 각 지도 Ground/Props/Assembly.png (알파 합성 픽셀 일치 8/8), Path/Protected/Boundary/Collision mask, 필요 Feature mask, Layout.json, QA.json, Clearance review, 16:9·16:10 1:1 crop+128px 눈금. 별도 128px 독립 PNG 비교판 포함.
- Layout 좌표·pivot·배치·출입구는 시안 후보. 실제 아르벨 기존 출구 방향/연결, Unity Scene ID·좌표·카메라·Collider·PPU 통합은 다음 Codex 검수에서 확인.
- NPC·몬스터·아이템 신규 제작 제외. 예약 영역만 표시. 기존 승인 원화 보호. Unity 적용 및 main 병합 금지.

## 다음 단계
1. 대표가 전체 배치도·독립 원화·실제 배율 검수 및 승인/보완 지정.
2. Codex가 저장 ZIP의 SHA256, Manifest, 재사용 원화 실제 경로, 출입구/씬 연결과 실제 휠체어 이동 및 카메라 검증.
3. 승인 전 프로젝트 원본 교체/씬 적용 금지.
