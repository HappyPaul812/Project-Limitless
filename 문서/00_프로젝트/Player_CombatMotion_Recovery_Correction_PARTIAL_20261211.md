# 2026-12-11 플레이어 전투 모션 — 기존 납품 복구 및 표적 기술 보완 PARTIAL

기획 [1ba776ac](https://github.com/HappyPaul812/Project-Limitless/commit/1ba776ac3f29903b5d165f14c5826e95ce5161a0) 및 [Issue135 Codex 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7613705093), [기획 수신](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7613773681) 확인. 99baae02 직접 조회 422: LOCAL_COMMITTED/REMOTE_NOT_PUSHED. 로컬 원장 미확보로 정확한 미납품15 ID 및 PARTIAL 나머지3 ID 미확정, 임의 추정/신규 제작 금지. 기존 검수 정본 35 확보/15 미납품, PASS0/PARTIAL7/HOLD28/FAIL15 유지.

## 기존 후보 복구
이 대화 작업환경에서 이전 6개 ZIP 실물 모두 확보. CRC 검사, 50종 중복0, 650개 128×128 RGBA 디코딩 확인. 여섯 원본 ZIP 바이트 그대로 별도 RecoveryOriginals에 보존하고 ArchiveInventory.csv SHA256 및 All50_ArchiveInventory.csv 50행 작성. IdentifyMissing.py는 실제 감사 대상 4 ZIP 해시를 대조하여 35/15 조건과 일치할 때만 미납품15 ID를 출력하는 읽기 전용 도구. Codex 로컬 archives.csv 및 실제 상태표 대조 전 미납품 해소/품질 승인 선언 금지. 회수한 기존 후보이지 신규 제작15종이 아님.

## 표적 보완
공식 main Validated50의 Hearing_Guardian_Female(4fc37c0624aa348a7d4e09e763a28470240cdabb), Heartscar_Fighter_Male(40a8af06819ea8b829fc92c5c1877f91b8066606) PNG 직접 시각 재확인. 기존 생성판에서 Hearing_Guardian_Female Attack02·03 및 Heartscar_Fighter_Male KO03 실제 온전한 자세를 다시 추출/키잉/128 RGBA 정렬. 기존 잘림과 이웃 조각 명백한 문제 개선. 전후3 PNG, 파생 시트2(변경 셀 외 픽셀 동일 검증), GIF2(4/3 프레임, 기존 시간 유지), 실물 전후 비교판, 해시 원장 제공. 원화 세부 외형과 분홍색 경계 잔상은 ART_REVIEW_REQUIRED. 공식 원본 PNG 미동봉, 공식 원화 합성 비교판 미제작. 기술적 재분리 후보 2종/3프레임, PARTIAL 7 전체 보완 아님.

Hearing_Healer_Male/Intellectual_Healer_Male Attack 무기 변화 미해결. 나머지 PARTIAL3 미확정. 현재 세션 신규 이미지 생성 기능 사용 불가. 신규 미납품15 미제작, 기존 HOLD28 변경0. 기존 6 ZIP, 기존 공식50/800, 동료, Unity/main 변경0.

## 실제 납품
LIMITLESS_Player_CombatMotion_RECOVERY50_Correction2_PARTIAL_REVIEW_20261211.zip / 62618352 bytes / SHA256 c33569e16f5c49cc8fa5cfee56babbe9f2eabd310ec47e7b6bb436d73071e621 / 24 entries, CRC 및 내부 SHA256 검증 PASS. 대화 납품이며 GitHub 바이너리 업로드 아님. 요청된 Missing15_Correction7 최종 ZIP 미완성으로 별도 파일명 사용.
RECOVERY_CANDIDATES_50 / TARGETED_RECROP_2_REVIEW_REQUIRED / CODEX_LEDGER_PENDING / NOT_UNITY_APPLIED.
