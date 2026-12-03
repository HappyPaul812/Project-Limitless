# 월드 HUD v2 전체 리뉴얼 및 오른쪽 배치 · 2026-12-03

## 승인 부품 대조표

v1과 v2 ZIP의 CRC·SHA 목록을 검증했습니다. v1의 Art 33개가 v2와 바이트 일치하고, v2에는 Compact 1개가 추가됩니다. v2 아트 34개는 승인 원본 바이트와 제품 파일을 각각 대조했습니다. 31개 연결, 3개는 원본 보존용으로 구분합니다.

| 번호 | 승인 PNG | 제품 연결 및 상태 |
| --- | --- | --- |
| 1 | `MenuItem_Normal.png` | 메뉴 6종 공용 버튼 · 기본. |
| 2 | `MenuItem_Focus.png` | 메뉴 6종 공용 버튼 · 포인터 호버 및 키보드·패드 포커스. |
| 3 | `MenuItem_Selected.png` | 메뉴 6종 공용 버튼 · EventSystem 키보드·패드 선택 상태. |
| 4 | `MenuItem_Pressed.png` | 메뉴 6종 공용 버튼 · 누르는 중. |
| 5 | `MenuItem_Disabled.png` | 메뉴 6종 공용 버튼 · 비활성. |
| 6 | `MenuToggle_Normal.png` | 메뉴 토글·동료/도움말 뒤로 버튼 · 기본. |
| 7 | `MenuToggle_Focus.png` | 메뉴 토글·동료/도움말 뒤로 버튼 · 포인터 호버 및 키보드·패드 포커스. |
| 8 | `MenuToggle_Selected.png` | 미사용. 접힘·펼침은 화살표로만 구분합니다. EventSystem 선택은 Focus 외형을 씁니다. |
| 9 | `MenuToggle_Pressed.png` | 메뉴 토글·동료/도움말 뒤로 버튼 · 누르는 중. |
| 10 | `MenuToggle_Disabled.png` | 메뉴 토글·동료/도움말 뒤로 버튼 · 비활성. |
| 11 | `Settings_Normal.png` | 상단 우측 설정 버튼 · 기본. |
| 12 | `Settings_Focus.png` | 상단 우측 설정 버튼 · 포인터 호버 및 키보드·패드 포커스. |
| 13 | `Settings_Selected.png` | 상단 우측 설정 버튼 · 설정 화면 열림. |
| 14 | `Settings_Pressed.png` | 상단 우측 설정 버튼 · 누르는 중. |
| 15 | `Settings_Disabled.png` | 상단 우측 설정 버튼 · 비활성. |
| 16 | `QuestMini_Normal.png` | 하단 좌측 진행 퀘스트 기본 프레임. |
| 17 | `QuestMini_Updated.png` | 퀘스트 갱신 알림 및 알림이 표시되는 동안 하단 퀘스트 프레임. |
| 18 | `QuestMini_Disabled.png` | 미사용. 추적할 실제 목표가 없을 때 패널을 숨기는 승인 계약을 따릅니다. |
| 19 | `WorldMenuBarFrame.png` | 미사용. 원본 9-slice 보존용. 실제 6종 트레이는 승인 v2 Compact로 교체했습니다. |
| 20 | `PlayerStatusFrame.png` | 상단 좌측 레벨·이름·경험치 및 공식 길 문장 프레임. 문장 그림은 기존 PathSymbol을 사용합니다. |
| 21 | `EXP_Track.png` | 상단 좌측 경험치 게이지 바탕. |
| 22 | `EXP_Fill.png` | 상단 좌측 경험치 게이지. 기존 진행 비율에 따라 왼쪽부터 채웁니다. |
| 23 | `Symbol_menu.png` | 오른쪽 아래 메뉴 토글 왼쪽. |
| 24 | `Symbol_up.png` | 메뉴 토글 펼침 화살표. |
| 25 | `Symbol_down.png` | 메뉴 토글 접힘 화살표. |
| 26 | `Symbol_gear.png` | 오른쪽 위 설정 버튼 왼쪽. |
| 27 | `Symbol_quest.png` | 하단 진행 퀘스트 제목 왼쪽. |
| 28 | `Icon_Quest.png` | 퀘스트 메뉴. |
| 29 | `Icon_Skill.png` | 스킬 메뉴. |
| 30 | `Icon_Equipment.png` | 장비 메뉴. 비활성 아이콘으로 낮은 채도를 적용합니다. |
| 31 | `Icon_Bag.png` | 가방 메뉴. |
| 32 | `Icon_Companion.png` | 동료 메뉴. |
| 33 | `Icon_Help.png` | 도움말 메뉴. |
| 34 | `WorldMenuBarFrame_Compact_v2.png` | 오른쪽 아래 펼침 트레이, 9-slice LBRT 24. |

## 배치 및 검증

- b0d7d3cf 기준 제품 ebbd93628f20c4c52d41dd5a8f3adaab665a2103. 트레이 오른쪽 끝과 토글의 오른쪽 끝을 고정하고 트레이의 아래를 버튼 바로 위 4px에 둡니다. 계단과 목표·NPC 안내 또는 인접 NPC가 겹치는 표본에서는 트레이만 비율 축소합니다. 우측 중앙 또는 왼쪽으로 옮기지 않습니다.
- Unity 좌하단 기준 1280×720 토글은 (1116,12), 150×48. Field_03 트레이는 (856,64), 410×54.12. 시작 마을 트레이는 (886,64), 380×50.16. 960×720 Field_01은 토글 (796,12), 150×48 및 트레이 (446,64), 500×66. 오른쪽 끝은 각각 1266과 946입니다.
- Unity 6000.6.5f1 격리 숨김 배치 종료 0, 기존 29건 포함 46 PASS. 세 월드에서 상단 프레임·공식 길 문장 및 실제 진행률 EXP 77/280, 납품 설정과 아이콘, 하단 추적 목표를 검증했습니다. Field_03 계단·현재 목표·활성 알림·하단 미니 영역에서 접힘/펼침 차이 픽셀 0. 치유사 근접 문구도 유지됐습니다.
- 1280×720과 960×720 실제 월드 Unity 오프스크린 렌더입니다. 실제 GameView 창과 물리 입력은 미확인입니다. 마을 오프스크린 표본에서 상단 상태 HUD 위로 기존 NPC 이름표가 일부 겹쳐 보입니다. 근접 치유사 조작 안내는 Field_03에서 따로 확인했습니다.
- Temp/WorldHudFullRenewalQA20261203/FullHudRelease.log 및 비교판. Field03_Layout_BeforeAfter.png SHA256 ce64cb5e21e98ffb902212c740a685f91cd392bc6b142545fae64a9f2b6469ac. Field03_FullHUD_Comparison.png, Field03_Npc_FullHUD_Comparison.png, World_StarterVillage_FullHUD_Comparison.png, Field_01_FullHUD_Comparison.png.
- 개인 Save/UserData, 417778a9, #85 HOLD 보호. 장비와 두 번째 펫 신규 구현 없음. main 병합·원격 Push 없음.
