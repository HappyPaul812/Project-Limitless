# 2026-12-07 / 동료·파티·펫 관리 UI 독립 부품 검수 후보 — PARTIAL

## 기준
- 대표 직접 발주: 동료 조회 / 파티 편성 / 펫 조회 / 관리 / 분양 게임용 독립 RGBA, 두 화면비, 공식 원화 유지, Unity 적용 금지.
- [시안 납품 1540b216](https://github.com/HappyPaul812/Project-Limitless/commit/1540b216416938a80546aa6202b15034b5aa5658), [최신 인계 b5d6b2fd](https://github.com/HappyPaul812/Project-Limitless/commit/b5d6b2fd792e70bfc7ba7aef25e228d0406ac0d2), [Codex 검수 #135 댓글](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7477340955) 확인. 4cf3bcb8 로컬 커밋은 원격 직접 조회 422, 댓글 근거 사용.
- main efe943859cea4805222c28a5431428aa04021b1f의 PartyManagementPresenter 88ebce8f / PetFacilityPresenter db111eb6 / WorldHudMenuPresenter 1c3a225b / DialoguePortraitCatalog ef93cc5c / BeastCompanionService 7b46f91d / BeastCompanionSystem fc70a541 확인. 사수 확장 정본 blob 6d7775df400f7c08f0ca75c90616ff0d468e4906 확인.

## 실제 산출
- LIMITLESS_Companion_Party_Pet_UI_COMPLETE_REVIEW_20261207.zip, 3,225,533 bytes, SHA256 155dad2ccd238f30e0f251b0206ee40f44e49fd7fa86ab92af5c9fd475b4ef61. 대화 납품이며 GitHub 바이너리 업로드 아님.
- 새 독립 RGBA 후보 87개(9개 조작 그룹 × 7상태 = 63개, 기타 프레임/스크롤/표식 24개). 정상·호버·누름·선택·포커스·비활성·선택+포커스. 금색 선택과 청색 포커스 구별. 1280×720/800 조립 및 상태/종합판 43 PNG. 전체 CRC139 / Manifest137 / SHA256SUMS138 / PNG130 디코드 / RGBA alpha87 / 오프라인 배치경계448 / 원화참조 위치200 통과, 한 화면 포커스 최대1.
- 양 사수 편성·동일종 2마리·세린 미영입/대기·미래 하렌 영입 표본, 동료3인 편성 초안, 안전지대 NPC 펫 교체/분양, 종 해금100T, 개인 가방0, 독립 펫 HP/턴/파티슬롯0. 기존 무료 기본 3종과 사수별 장착 유지. 실제 수치/보유/이름은 동적 바인딩 대상이며 모의 표본을 확정 데이터로 쓰지 않음.
- ART_REFERENCES.json: 고정 GitHub 원본 경로 및 Git blob SHA1 18개. ART_PLACEMENTS.json, UI_LAYOUT.json, 적용 명세, 상태판, 로컬 원본 검증/합성 도구 포함. 레이아웃 외형 후보는 현행 Raycast/입력 영역 변경 허가 아님.

## 제한 / 다음 필수 검수
- 승인 시안 ZIP 실물(d14affb18074a8f80fe6a846759c3cf328cf2f80982dc792d3acf0748c6b29eb) 및 기존 승인 UI 26부품 원본을 현재 환경에서 확보하지 못함. 승인 시안 문서 기반 신규 후보 제작이며 정확한 바이트 재사용 0, 기존 디자인 일치 미검증. 신규 원화 87개가 기존 26개를 덮어쓰는 승인 아님.
- 공식 캐릭터·펫 PNG는 GitHub 경로와 blob 확인만 수행, 실물 합성 0. 자리표시자는 제품 사용 금지. 로컬 rebind_original_art.py는 정확한 원본과 승인 ZIP 검증 및 별도 조립을 위한 도구이며 실물 테스트 미실행, 일부 시트는 실제 sprite rect 필요.
- Codex는 승인 시안 ZIP 및 기존 26 UI 부품을 먼저 확보해 바이트 비교/재사용 매핑, 공식 원본 18개 및 Sprite rect 검증·합성, 양 화면비와 두 사수·동일종·대기·미영입·하렌·긴 목록 재검수. 모달/물리 입력/스크롤/저장/전투는 미검증. 이전 원화 및 시안 보호.
- 상태: PARTIAL / FILE_QA_PASS / APPROVED_CONCEPT_EXACT_REUSE_HOLD / ORIGINAL_ART_COMPOSITE_HOLD / NOT_UNITY_APPLIED. 신규 캐릭터·펫 원화0, Unity/main/Save/UserData/기획 변경0. 제품 적용 및 최종 미술 승인 금지.
