# 2026-12-07 / 공용 가방·은행 창고 신규 UI 설계 시안

- 대표 최신 직접 발주: 싱글플레이 파티 공용 가방, 같은 저장 슬롯 공용 은행, 소모품/장비/잡템(전리품·제작 재료) 동일 3분류, 전체 용량 공유. 개인 가방 및 캐릭터 소유자 탭 제외. 최신 지시를 이 시안에 적용하되 기존 장비 기획/제품 계약은 직접 변경하지 않음. 기존 개인 가방 계약과의 충돌 및 장비/구매/제작 소유권 변경은 별도 기획·기술 정리 필요.
- 장비 UI 제품 원화 최종 승인 #135 [7472827905](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7472827905), 스킬 최종 승인 [7470648448](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7470648448), 적용 보고7470846883 확인. 승인 장비 ZIP SHA256 a6afe929e3cabda2307413d6b0fc4cbf58e3ed378c9f328aa97c755283e9cee4, 스킬 ZIP b3c141c2e567f6b117e2ea1dbfb327c3fccb19602bd19077a4291495907a8d1b 일치. 장비 승인 UI 14종 실제 합성, REUSED_ART.tsv에 원본 경로/해시 기록. InventoryPresenter.cs main blob b1007b994f75dbd235bbb8fb494d502348b71154 확인. 기존 소모품 대상 선택은 가방 소유자 탭과 구분, 자동 대상 지정 금지.
- 1040×650 패널, 1280×720/800, 가방 아이템 슬롯/수량/상세/사용·장착·정렬·닫기/공용 탈렌트, 은행 좌우 배치/공통 분류/입출고·수량±/정렬/전체 사용량. 금색 확정 선택과 청색 모서리 포커스 분리, 정상/호버/누름/포커스/비활성/빈 상태/이동 제한 표본. 드래그 강제0. 가방11/은행6칸은 합성 보유 행 수 예시, 실제 용량 산정 단위/최대 용량/확장 비용 미확정. 240T는 모의 잔액. 기존 효과/가격/레시피 변경0. 아이템 데이터·원본 아이콘 경로와 Git blob 확인, 실물 바이너리 반입 없음으로 연결 위치 및 텍스트 placeholder, 실제 아이콘 합성 HOLD. 독립 제품 부품 제작0.
- ZIP LIMITLESS_Bag_Bank_UI_CONCEPT_REVIEW_20261207.zip 1476222 bytes SHA256 f3eadb81c64f2bf1c33886abb75132f68290270266336d617f0da2fd53052495. CRC25/25 Manifest23/23 SUMS24/24 PNG19/19, 두 화면×3분류×2화면비12장 및 상태/비교7장. 대화 납품, 바이너리 원격 업로드 아님.
- CONCEPT_ONLY / USER_REVIEW_PENDING / OFFICIAL_ICON_COMPOSITE_HOLD / NOT_IMPLEMENTED / NOT_UNITY_APPLIED. 실제 입력/스크롤/용량·확장/스택/저장/은행 이동/장비 소유권 계약 및 기능 후속 검증. 기존 승인 장비·스킬·HUD·Save/UserData·#85 HOLD 보호. Unity/main/제품 변경0.

---

