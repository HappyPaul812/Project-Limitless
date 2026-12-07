# 2026-12-07 / Issue #135 — 스킬 목록 UI 리뉴얼 납품

- 월드 메뉴 스킬 OpenPanel(false)만 대상, 상점 OpenPanel(true) 제외. main SkillManagementPresenter.cs bf38e77fbe6875a5d9b7827210c598d15970e83f, SkillLoadoutService.cs e0684e09b95a0053cb69515dbfe08a8c800911e2, BattleSkillSystem.cs 4aafc6e4a610f8898a98af9e5bc77bf637c482d6, Chapter3SkillCatalog 및 Ch3 25종 승인 정본, Ch4 30종 최종 승인 57ef57f476907ad7a22cd51633a2f32bf35c964c 직접 확인. 대화창 최신 승인 7468481440 확인.
- 현행 전투 밖 무료 장착/해제, Battle/타 modal/이동 잠금 차단. 구매·강화에만 Chapter3SkillShop 장소/해금 제한 적용. 사용자의 장소 규칙 변경 금지 지시 준수: 새로운 장착 제한 또는 허용 범위 추가0. 안전지대 전용 장착 의도라면 별도 기획 승인 필요. 캐릭터+직업 키 분리, 영입 동료만, 강화 원본 대체 및 동일 슬롯 승계, 동일 기술 슬롯 중복 금지. Chapter4 미구현 6계열은 레이아웃 fixture만.
- 1040×650 패널, 145×38 캐릭터, 215×54 슬롯 6개, 522×340 보관함 viewport/506×54 실제 행, 장착·해제280×54/닫기298×54 유지 명세. 상태별 PNG 49개, 주인공 마도사/미엘 치유사 실제 스킬 정의 기반 합성 소유·장착 예시, 16:9/16:10 비교, 미장착 선택 및 6행 fixture. 기존 아이콘/공식 초상화 재제작0. 원본 경로·Git blob SHA 참조 TSV 포함. 실제 바이너리 미반입으로 빈 연결 프레임, 공식 원화 조립 검수 HOLD.
- 2026-10-13 실제 Unity management_1280x720.png GitHub blob 41fbf3986804b2c0f819510d2451b27148c1352f 직접 열람, 원본 ZIP 미반입. 최신 코드 기반 기존 화면 재현 및 오프라인 새 조립판이며 실제 최신 GameView 비교 아님. 실제 원화/장문/포커스/스크롤/물리 입력 검수 HOLD. 기존 스킬 수치/효과/구매/강화/장착 규칙, HUD, 대화창, Save/UserData, #85 HOLD 보호.
- ZIP LIMITLESS_SkillList_UI_REVIEW_20261207.zip 1202400 bytes SHA256 b3c141c2e567f6b117e2ea1dbfb327c3fccb19602bd19077a4291495907a8d1b. CRC68/68 Manifest66/66 SHA256SUMS67/67 Art49/49 RGBA/alpha 및 상태별 바이트 구분 PASS. 대화 납품, GitHub 바이너리 업로드 아님. OFFLINE_FILE_QA_PASS / OFFICIAL_ASSET_COMPOSITE_HOLD / ACTUAL_GAMEVIEW_HOLD / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. Unity 실행·제품/main 변경0.

---

