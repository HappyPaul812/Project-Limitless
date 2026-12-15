# 2026-12-15 / Correction10 v5 — 치유사 Attack 11프레임 표적 보완 PARTIAL

## 기준
- 대표 발주 범위 및 v3 게임 자산 + v4 Skill 델타를 기준으로 진행. 최신 Codex a12221b0 직접 조회 422(원격 SHA 미확보). 대표 제공 지적을 기준으로 작업.
- v3 ZIP SHA256 73299344776f9fe2c622607f85a3aba01dbdca69732fdc1211da67a215b9edfe, v4 ZIP SHA256 e2ef7d3d5bd4d560d0f7f281d6f5b0a3246445db599056df46bb964d2bc285e0. 두 입력 원본 유지.
- 공식 Validated50 PNG 4종 GitHub API 시각 대조 완료. 원본 blob/path는 OfficialSources.csv에 기록. 컨테이너 raw 다운로드 HTTP000으로 오프라인 공식 PNG 미동봉; 온라인 공식 원화 비교 HTML 및 실제 전후 비교판 제공.

## 실제 Attack 변경
| ID | 프레임 | RGBA 변경 픽셀 |
|---|---|---:|
| Hearing_Healer_Male | Attack02/03/04 | 1408 / 1417 / 1521 |
| Hearing_Healer_Female | Attack02/03/04 | 2641 / 2685 / 2313 |
| Intellectual_Healer_Male | Attack02/03 | 5958 / 7058 |
| Physical_Healer_Male | Attack02/03/04 | 7218 / 7149 / 7316 |

총 11 PNG, 46,684 픽셀 변경. 신규 전체 캐릭터 생성 시안이 아닌 수작업 국소 래스터 보완. 청각 남녀는 정상 Attack01 성구 머리 및 공통 자루 작화 후 고정 크기·손 위치 기준 회전. 지적 남성은 Attack04 다각형 성구 고정, v3 키잉으로 손상된 머리·몸체는 이전 프레임에서 복원해 기존 검 제거 후 성구 연결. 지체 남성은 Attack01의 휠체어·착석 하부를 고정하고 상체 및 손 위치 맞춤; Attack04 성구 끝 경계 보완. 바퀴 영역(x76~117, y88~124) 3개 프레임 RGBA 차이 0. 공식 원화와 기존 전투 후보 자체의 세부 외형 차이 및 손 접점/동작 연속성은 추가 미술 검수 필요.

## 기술 검수
- 128x128 RGBA 실제 변경 PNG11, 512x512 시트4, Attack GIF4(각 4프레임/120ms), 비대상 PNG41/52 바이트 동일, 비대상 시트53셀 동일, GIF 비대상 프레임 디코딩 RGB 동일.
- v4 보완 포함 Skill PNG16 및 Skill GIF 전부 바이트 유지, 시트 Skill 행 RGBA diff0. 기존 투명화176픽셀 재등장0. 모든 변경 프레임 알파 경계 캔버스 내부.
- 기존 PARTIAL6/HOLD40, 공식50/800, 이전 보호 자산 변경0. Unity/main 변경0.
- 변경원장, FrameAudit, SheetAudit, GIFAudit, ChairAudit, PriorCleanupProtection, 공식 출처, Manifest, SHA256, 실제 전후 비교판4, 고정 부품4 포함.
- 최종 ZIP: LIMITLESS_Player_CombatMotion_Correction10_v5_HEALER_ATTACK_REVIEW_20261215.zip / 2,897,975 bytes / SHA256 59a081b55751d7d2d9562ce30fd17db65a378f732482f4588334b3289c584b7e / CRC59, SHA58 모두 검증. 대화 납품, GitHub 문서만 기록.
- 적용 순서(미술 승인 이후 Codex 검수용): v3 → v4 Skill 델타 → v5 Delta/GameAssets; Before는 비교 증거. v5는 델타 납품, 나머지 Skill 미결 후속 유지. PASS0/PARTIAL10/HOLD40/FAIL0 판정 유지. 미술 승인 및 Unity 적용 미실시.
