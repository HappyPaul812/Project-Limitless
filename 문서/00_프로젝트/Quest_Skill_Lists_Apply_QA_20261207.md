# 퀘스트 목록 v2와 스킬 목록 적용 및 표적 검증

2026-12-07 · 제품 `a9363a0e0965e5fc50f6992de7fdf856b089cef4` · `codex/f1-v2-popup-review-20261207` · LOCAL_COMMITTED / REMOTE_NOT_PUSHED.

## 퀘스트 목록 v2

- [최종 승인](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7470555639) 및 검수 `ad3ccdf5` 기준. 승인 PNG 35개 원본 바이트 그대로 Sprite 등록. ZIP SHA256 `05abe618800e396f0e8a520baf7181d41790840f24a0d945e3cc56e9a91ce472`.
- 메인은 ActiveMainQuest 0/1, 서브는 ActiveSideQuests만 표시합니다. 탭별 선택을 복원하고 빈 탭은 상세와 추적 가능 상태를 초기화합니다. 탭 전환은 전역 추적에 영향을 주지 않습니다. T/Y와 기존 추적 버튼은 명시적 추적 명령으로 남겼습니다.
- 본문은 별도 클리핑 영역에서 필요한 높이만큼 늘어나므로 긴 보상과 목표 문구까지 스크롤합니다. 행을 새로 포커스할 때만 가시 영역으로 가져오므로 휠과 드래그에 의한 수동 탐색이 지속됩니다. Tab/Shift+Tab, Enter/A, 패드 좌우 탭 포커스, 상하 행 탐색과 상세 스크롤을 연결했습니다.
- 54px 목록 행과 기존 클릭 폭, 닫기 320×48, 추적 300×48을 유지했습니다. 진행·보상·저장 데이터 및 QuestService를 수정하지 않았습니다.

## 스킬 목록

- [최종 승인](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7470648448) 및 검수 `5ee7afe6` 기준. 승인 PNG 49개 원본 바이트 그대로 Sprite 등록. ZIP SHA256 `b3c141c2e567f6b117e2ea1dbfb327c3fccb19602bd19077a4291495907a8d1b`.
- 영입 명단과 공식 CompanionDefinition을 기준으로 주인공·태온·미엘·폴·세린을 각각 확인했습니다. 주인공은 실제 성별·길·직업으로 선택된 외형, 동료는 공식 초상화, 스킬은 기존 IconId 카탈로그로 연결했습니다. 하렌은 공식 대화 초상화 `story_haren`을 보유하지만 현행 카탈로그에 영입 가능한 동료 정의가 없어 목록에 표시되지 않습니다. 향후 정식 하렌 정의가 영입 명단에 들어오면 공식 초상화를 조회하도록 연결했습니다.
- 캐릭터별 데이터와 장착 6슬롯의 분리, 전투 밖 무료 장착·해제, 강화 ID의 기존 슬롯 승계를 확인했습니다. 상점 화면은 기존 UI·상점 진입·구매 장소 판정을 유지합니다. 검증에서는 실제 거래를 생성하지 않고 기존 ApplyOffer 경로를 합성 데이터에 호출했습니다.
- 행·설명은 각각 스크롤합니다. 승인된 Chapter4 확장과 같이 보관함이 늘어나도 행을 동적으로 생성하며 장착 슬롯 수는 6개입니다. 새 스킬 수치·효과 또는 구매 정의는 추가하지 않았습니다.

## Unity 검증과 증거

- Unity 6000.6.5f1 격리 Play Mode 합성 저장과 가상 키보드·패드, 포인터 이벤트 주입으로 47 PASS, C# 컴파일 오류 0. 기존 Editor Search 초기화 예외 1건이 재현됐으며 표적 결과는 통과했습니다. 물리 입력기와 사용자 원본 Game View는 미검증입니다.
- 적용 전후판은 격리 Unity 카메라 RenderTexture 캡처입니다. 16:9·16:10에서 메인·서브 및 미엘 비교판 6장. `F:/study/codex/Project-Limitless/Temp/ListsApply20261207/` 아래 `Quest_Main_Unity_Comparison_16x9.png`, `Quest_Main_Unity_Comparison_16x10.png`, `Quest_Side_Unity_Comparison_16x9.png`, `Quest_Side_Unity_Comparison_16x10.png`, `Skill_Miel_Unity_Comparison_16x9.png`, `Skill_Miel_Unity_Comparison_16x10.png`, 검증 로그 `Unity_Target_Final.log`.
- 대화창·자동 진행 9f2241be, 팝업 72764c0a, 설정 06a69a37, Main08 7b867393을 유지했습니다. 개인 Save/UserData, Discord, #85 HOLD 건드리지 않았습니다. 전체 회귀, main 병합, 원격 Push는 실행하지 않았습니다.
