# 2026-12-07 / Issue #135 — 설정 컨트롤러 UI v2 표적 보완 및 독립 부품 납품

- 대표 직접 발주, Codex [a1534d56](https://github.com/HappyPaul812/Project-Limitless/commit/a1534d565984864aa594ca06ff416b8ae70b577f) 원문 및 [검수 댓글](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7404247840) 확인. 기존 v1 ZIP 실물 SHA256 6cdf4e615fcf18345b8374995cb5878399b7bc48546a4c4ca8158c2994ded30d 일치. main AudioSettingsPresenter.cs blob f591fdba7d3d15fa621367ceb6eb930aab024961 확인.
- 기존 620×480 남색·금색 프레임 유지, v1 표적 시안에서 하단 안내 ROI 밖 픽셀 변경0. 기존 실제 캡처 WEBP/crop 및 v1 패널 원본 보존. 효과음 포커스/호버/누름/드래그/0·100 끝점/비활성/패드 A 선택 안내 추가, 상태 예시16개. Art/ 독립 RGBA PNG 36개(패널, 행 상태/포커스, 토글, 트랙/필/손잡이, 값칸, 닫기); 모든 부품 alpha min0 max255, 텍스트 없음. 독립 부품 조립 시안은 선·글자 배치 미세 차이 가능. 기존 F10 진입 버튼 원화 재제작0. OFF/100/100/11 기본, ON/0/52/disabled는 별도 합성 상태만.
- 시각 손잡이18×30, 기존 hit 최소22×36/slider300×42 유지 명세, 끝점 중심 x199/477, fill0/278. 포커스 별도 표식 유지, 비활성은 기존 interactable=false의 예비 외형이며 신규 기능/음소거 연동 금지. 기존 5개 조작점/입력/모달/환경설정 JSON/Audio Mixer/Start 우선순위 보호. 실제 Raycast/drag/값/폰트/공용 패널 및 물리 입력 검증은 Codex 승인 후.
- 실제 제공 캡처에 합성한 두 시안의 패널 외 변경 픽셀 각각0. 1280×720 및 1280×800 배치 비교판은 오프라인, 16:10은 16:9 배경 중앙 배치로 실제 Unity 캡처 아님. 실제 UI 기능 검수 미실행.
- ZIP LIMITLESS_SettingsController_UI_v2_TARGETED_REVIEW_20261207.zip, 3431088 bytes, SHA256 e7339054152aa9b1ff649a65635ea56042bc58c6d28f88c75f492497df5ca662. ZIP CRC55/55, Manifest53/53, SUMS54/54, Art36/36 RGBA 및 투명 영역 PASS. Manifest 자기 자신/SUMS 제외, SUMS 최종 Manifest 포함. 대화 납품, 바이너리 GitHub 업로드 아님.
- OFFLINE_QA_PASS / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. Unity 실행/제품 적용/main 변경0. 기존 승인 타이틀/슬롯/HUD/설정 버튼/Save/UserData/#85 HOLD 보호.

---

