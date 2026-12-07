# 2026-12-07 / 동료·파티·펫 통합 UI 시안 납품

- 기획 인계 [8b350356](https://github.com/HappyPaul812/Project-Limitless/commit/8b350356395665c2c59b22b141a512b2b29e543f), 승인 #135 7474928379, docs/planning 사수 BeastCompanion 확장 정본 blob 6d7775df400f7c08f0ca75c90616ff0d468e4906 및 동료 파티 편성 기획 확인. main PartyManagementPresenter 88ebce8f, PetFacilityPresenter db111eb6, CompanionRosterService 8975e003, BeastCompanionService 7b46f91d, WorldHudMenuPresenter 1c3a225b, DialoguePortraitCatalog ef93cc5c, SafeZonePetServiceRollout b8cb513c, BeastCompanionSystem fc70a541 직접 확인.
- 월드 메뉴 조회 전용, 파티 NPC 초안 선택·해제·전후열·확정/취소, 펫 관리 NPC 사수별 교체, 분양 NPC 발견 종 권한 해금100T 분리. 주인공 고정+영입 동료 최대2, 미영입 숨김, 개인 가방0. 사수 0/1/2, 동일 종 동시 장착, 세린 대기 시 독립 장착 유지 및 동행 수 제외, 미래 하렌 영입 6인 표본, 하렌 실제 영입 정의 미구현 및 능력치 미정 표시. 펫 별도 HP/턴/전후열/파티슬롯 없음. 기존 TryEquip에는 빈 종으로 해제 기능 없음(새 버튼 추가 금지), 교체만 표시. 기본 Wolf/세린 Fox 현행 코드 기준, 분양 중복 결제 금지, 사수 0 기존 안내 대사 유지. 장소/전투/저장/경고 정책 보존. 실제 Lv/HP/MP/보유/영입 상태는 모의 표본.
- 1280×720/800, 남색·금색, 금색 확정/청색 포커스, 6개 조작 상태 및 결합 상태, 긴 펫 목록 상하 스크롤·포커스 자동 노출 표본. 기존 승인 가방 UI 26개 부품 직접 읽어 합성 및 원본 SHA 일치, 장비/스킬/가방 승인 ZIP SHA 3/3 일치. Review64 PNG, 기존 비교는 코드 기반 모의 재현으로 실제 Unity 캡처 아님.
- 공식 초상화 5종 및 승인 Wolf/Bear/Fox Run 3종·독침벌 Idle 1종의 원본 데이터 유래 저해상도 감색 미리보기 연결. 실제 전체 원본 합성 HOLD. 기존 시설의 기본 펫 레거시 아이콘 3종은 Git blob 원본 바이트 일치 및 별도 보존. 나머지 몬스터9종은 연결 자리만 표시. 플레이어 고정 초상화 없음으로 P 표시. ART_REFERENCES/ART_PLACEMENTS/REUSED_UI 및 적용 명세 포함. 신규 캐릭터·펫 원화/독립 제품용 부품 제작0.
- ZIP LIMITLESS_Companion_Party_Pet_UI_CONCEPT_REVIEW_20261207.zip 7161670 bytes SHA256 d14affb18074a8f80fe6a846759c3cf328cf2f80982dc792d3acf0748c6b29eb. CRC83/83 Manifest81/81 SHA256SUMS82/82 PNG76/76 디코드, 재사용 출처26/26 PASS. 대화 납품, 원격 바이너리 업로드 아님.
- CONCEPT_ONLY / USER_ART_REVIEW_PENDING / ORIGINAL_FULL_COMPOSITE_HOLD / NOT_UNITY_APPLIED. 실제 입력/저장/전투/스크롤 동작 미검증. 기존 능력치·전투 규칙·제품·원화·Unity·main·Save 변경0. Codex 검수 및 대표 승인 전 독립 부품 제작 보류.

---

