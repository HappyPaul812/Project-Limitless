# 2026-12-15 / Correction10 v6 치유사 Attack 국소 정밀 보완 PARTIAL

## 기준 및 제한
대표 발주 범위와 기존 v3+v4 Skill+v5 Attack 실물 ZIP을 계층 적용한 후보를 입력으로 사용. Codex 58f069f6 원격 조회 422로 상세 프레임 좌표 미확보. v5 실제 RGBA를 확대 시각 점검하고 알파 연결 성분 및 국소 영역을 자체 실측. RemovedPixelCoordinates.csv는 자체 좌표이며 Codex 원장으로 주장하지 않음. 공식 원화 비교는 기존 v5에서 API 시각 확인한 4종 공식 GitHub 링크 및 blob 참조(공식 원본 바이너리 미동봉).

## 실제 변경(v5 대비)
| ID | Attack 프레임별 RGBA 차이 | 합계 |
|---|---|---:|
| Hearing_Healer_Male | 02:3, 03:4, 04:48 | 55 |
| Hearing_Healer_Female | 01:109, 02:12, 03:11, 04:8 | 140 |
| Intellectual_Healer_Male | 02:43, 03:26 | 69 |
| Physical_Healer_Male | 02:6, 03:7, 04:24 | 37 |

12 PNG, RGBA 변경301px(알파 제거235px, 신규 불투명0). 기존 성구 머리 및 전체 몸체 재생성 없음. 청각 남성 손 국소 음영 및 Attack04 분리 잔재, 청각 여성 Attack01 우측 잔재 및 나머지 손 접점/이전 가로 자루 잔상 부분 음영, 지적 남성 기존 다각형 성구 유지 및 손·잔재, 지체 남성 Attack01 기준 몸통-좌석 연결부 색상 보정 및 Attack04 잔재 제거. 신규 전체 작화 아님. 4시트/4Attack GIF 및 원본·전후 비교판4/접점5배 확대판4, 고정 부품4, 변경/자체 좌표/검수 원장 및 방법 코드 동봉.
기존 정상40 PNG 바이트 동일, 비대상 시트52셀 RGBA 동일, Skill 전체 PNG/GIF 및 시트 행 변경0, 비수정 Attack GIF 프레임 RGB 차이0, duration 유지. 지정 바퀴 및 등받이 영역 RGBA 동일, 접지 유지. 기존 제거176좌표 재등장0. 범위 외 PARTIAL6/HOLD40/공식50/800 변경0. Unity/main 변경0.

## 납품
LIMITLESS_Player_CombatMotion_Correction10_v6_HEALER_ATTACK_REVIEW_20261215.zip / 3,147,934 bytes / SHA256 8ba8370af41190a2268e8b55663125ac352ce51732ee5473d0011b665095981e / 66 entries. CRC66/SHA65 검증. 실제 델타이며 승인 전 적용 금지. 검수 순서 v3→v4 Skill→v5 Attack→v6 Delta.
## 미결
정확한 공식 측면 휠체어 차체 디자인 일치 HOLD(기존 바퀴·등받이·착석 높이 보호와 구분). 국소 음영 보정으로 손 접점 및 자루 길이/가림 연속성 최종 PASS 주장하지 않음. 미술 검수 및 상세 Codex 원장 대조 필요. PASS0/PARTIAL10/HOLD40/FAIL0 유지.
