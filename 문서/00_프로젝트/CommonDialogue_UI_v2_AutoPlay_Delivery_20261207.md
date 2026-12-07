# 2026-12-07 / Issue #135 — 공용 대화창 UI v2 자동 진행 통합 검수 납품

- 기존 대화창 및 자동 진행 생성 원천 4개 바이트 그대로 Source 보존. Art/Base32 및 Art/AutoPlay14 독립 RGBA 후보 총46종, 자동 ON/OFF 각각 일반·호버·누름·포커스·비활성 10종 및 보조 부품4. 기존 전체 디자인 재생성0. 일부 부품 크롭·정규화 및 독립 스크롤 thumb 파생. 생성 시안의 가상 캐릭터/대사/월드 및 Tab 자동진행 안내는 실제 게임 근거가 아니므로 제품 참조 금지.
- main DialoguePresenter.cs blob a76427b15768a7f8d078f65067bcc497779359c4 직접 확인. 패널 폭84%/하단5%/높이23~40%, 초상화150×150 내부6px PreserveAspect, 본문28~24pt, 선택지250×48 가로2개/간격20, ScrollRect 장문 유지. 진행 안내 E/F/Enter/Space 또는 A, Esc/B, 상하/패드/휠. 현행 자동 진행 구현 미확인. 버튼144×50 우상단 배치 후보, 실제 선택지/장문/TTS 자동진행 정책 및 신규 포커스 입력은 기획·Codex 검증 필요.
- 기존 코드 기반 재현 및 1280×720/800 중립 배경 비교판, 초상화 연결 자리·NPC·선택지·장문·자동 상태 비교판 포함. 공식 초상화 실물/실제 최신 GameView 미확보로 실제 화면 합성은 HOLD. 초상화·대사·TTS·스토리·퀘스트·Unity·main 변경0. 자동 버튼 추가 후보이며 작동 구현/입력 검증 아님.
- ZIP LIMITLESS_CommonDialogue_UI_v2_AutoPlay_REVIEW_20261207.zip 8198619 bytes SHA256 3d53052ee675bb4d1038e1fde8b4c24134f8e9eba4d30c29159f8d2c562a0670. CRC59/59 Manifest57/57 SUMS58/58 독립RGBA46개 디코드·투명 영역 PASS. Manifest 자기/SUMS 제외, SUMS 최종 Manifest 포함. 대화 납품, GitHub 바이너리 업로드 아님.
- OFFLINE_FILE_QA_PASS / ACTUAL_GAMEVIEW_HOLD / AUTO_RUNTIME_NOT_VERIFIED / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. 기존 승인 UI 및 개인 Save/UserData/#85 HOLD 보호.

---

