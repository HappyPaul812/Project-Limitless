# 2026-12-07 / Issue #135 — 퀘스트 목록 UI v2 표적 수정

- 대표 지적: 메인/서브 탭과 혼합 목록 불일치로 v1 반려. 재작업 지시로 메인 탭 ActiveMainQuest 0/1, 서브 탭 ActiveSideQuests 0/N만 표시하는 시안 제출. 탭 전환 시 상세/선택은 해당 분류 내에서 갱신, 전역 추적은 임의 변경 금지. 원격 main QuestLogPresenter.cs blob 7a1b3beccaab0a10577a66c96fbdbd178edd652e 직접 확인. 현행은 단일 목록 섹션 구조이며 탭은 신규 UI 분류 제안, 런타임 적용 전 검수 필요. 기존 진행 중 목록만 유지, 완료 이력/수락/보고 기능 추가 금지.
- 기존 남색·금색 계열 유지, v1 생성 시트는 Source 참조용으로 보존하고 제품 후보는 정밀 독립 RGBA 35종으로 정리. 탭·행 선택/포커스 구분, 상태별, 빈 목록, 스크롤 위치 표시 후보, 실제 Main24/Chapter3Side_Tea/SafeRoad 원문 기반 예시, 진행/재료 수치는 모의. 기존 54 높이 행, 320×48 닫기, 300×48 추적 클릭 영역 유지 명세. Q/View, Esc/B, 상하/패드, T/Y, Tab/Shift+Tab 포커스 유지. 탭 활성화 추가 입력은 Codex 검수 대상.
- 1280×720/800 기존 코드 재현 및 분리 시안 비교. 실제 GameView 캡처 미확보, 상세 장문/입력/스크롤 실제 검증 HOLD. 기존 HUD/대화/퀘스트/보상/Save/UserData/Unity/main 변경0.
- ZIP LIMITLESS_QuestList_UI_v2_TARGETED_REVIEW_20261207.zip, 3646828 bytes SHA256 05abe618800e396f0e8a520baf7181d41790840f24a0d945e3cc56e9a91ce472. CRC59/59 Manifest57/57 SUMS58/58 독립RGBA35/35 디코드 및 투명 영역 PASS. 기존 파일 v1 사용 금지. 대화 납품, 바이너리 원격 업로드 아님. OFFLINE_FILE_QA_PASS / ACTUAL_GAMEVIEW_HOLD / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED.

---

