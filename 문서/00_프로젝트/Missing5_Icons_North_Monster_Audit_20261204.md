# 누락 아이콘 5종 및 Chapter3 북부 몬스터 구현 감사

2026-12-04 · 기준 `e19ff88c` · `codex/integrated-art-loot-20261204` · 서리들쥐 제품 `295e2816` 보호.

## A. 누락 아이콘 5종

`F:/Downloads/LIMITLESS_ItemIcons_Missing5_Original_20261204.zip`. SHA256 `98395ba9c3558ee669579636b18d309ae2757f800010d8349c4dcf82c42d59ad`. CRC 10/10, Manifest 크기·해시 8/8, SHA256SUMS 9/9, PNG Verify 및 디코딩 7/7. Art 5종의 128×128 RGBA, 투명 외곽·Manifest 알파 영역·PNG 해시, 파일명과 기존 ItemDefinition ID 5/5 일치. 납품 문서에 기록된 생성 소스 시트는 ZIP payload에 들어 있지 않아 실물 해시는 대조 범위 밖입니다.

공식 몬스터 원화 세 개의 Git blob이 납품 Manifest와 일치합니다. 각 원화 첫 Idle 셀과 승인 맹독뱀 비늘·빙갑 조각·회복약·화상 연고를 같은 크기에서 대조했습니다. 128px는 원본, 50·40·30px는 실제 픽셀 크기 축소입니다.

| 품목 / ID | 원화 및 128px 대조 | 50px / 40px | 30px |
| --- | --- | --- | --- |
| 이끼갑충의 등껍질 · `material_moss_beetle_shell` | 공식 겹갑각·녹색 이끼·흰 꽃이 이어집니다. | 갑각 겹과 녹색 덩어리가 구분됩니다. | 실루엣은 유지됩니다. 꽃·이끼 세부는 약해집니다. |
| 그늘박쥐의 날개막 · `material_shade_bat_wing` | 공식 자주색 막과 오목한 날개 윤곽이 이어집니다. | 막과 뼈대가 구분됩니다. | 어두운 바탕에서는 끝과 뼈대 대비가 낮으나 오목한 날개는 식별됩니다. |
| 망자의 파편 · `material_grave_wight_fragment` | 공식 낡은 갑옷·천·뼈에 대응합니다. | 밝은 뼈와 어두운 천이 분리됩니다. | 뼈 실루엣은 유지되고 갑옷 디테일은 약해집니다. |
| 해빙 연고 · `thaw_ointment` | 남색 단지와 분리된 뚜껑이 기존 밝은 화상 연고와 구분됩니다. | 열린 용기와 뚜껑이 보입니다. | 단지 형태는 보이고 문양은 약해집니다. |
| 따끈 어묵탕 · `warm_fish_cake_soup` | 그릇·꼬치·수증기로 소비품이 구분됩니다. | 그릇과 수증기가 남습니다. | 그릇과 따뜻한 내용물은 보이고 수증기는 밝은 배경에서 약해집니다. |

파일 QA PASS, 미술 승인 대기. 비교는 오프라인이며 후보를 Unity 제품에 Import하거나 연결하지 않았습니다. ITEM ID, 가격·드롭 및 상태 해제 수치 변경 0.

## B. 설원족제비와 Chapter3 구현 범위

설원족제비 승인 기록은 `16e9eb71`, `f1c39e0f`와 [Defeat4 승인 정정](https://github.com/HappyPaul812/Project-Limitless/issues/100#issuecomment-6977474496)입니다. 이전 납품 문서의 Defeat4 승인 대기 표기는 정정 전 기록입니다. F:/Downloads/Limitless_Sprites의 실물 ZIP 5개 CRC PASS. 아래 PNG는 전부 RGBA로 디코딩됐고 동작 4종은 2048×512에서 512px 셀 4개가 모두 유효합니다.

| 원본 | 로컬 ZIP | PNG SHA256 |
| --- | --- | --- |
| KeyPose · 512×512 | `SnowStoat_Issue100_Pilot.zip` | `fd25ef50528a5f630e44382e3fc40a3df607a267176f758706962a2cbc41e778` |
| Idle4 | `Limitless_SnowStoat_Idle4_REDELIVERY.zip` | `ee6951b0333ba6586b4009ccf51cfd3a397d69f839552fe88a709f9c34bf0633` |
| Attack4 v2 | `SnowStoat_Attack4_MetadataFix_20261116.zip` | `5175483e486889736f4f89402ec8a04595491c5c587e51a3f6bbd1365391364a` |
| Hit4 | `SnowStoat_Issue100_Hit4_20261116.zip` | `dc2c2588b4ec3d06766ab042c4297898aebca4f907593a5820ce8cbad2f6aab5` |
| Defeat4 | `SnowStoat_Issue100_Defeat4_20261117.zip` | `8bc97ce0af5d4896d2259df39972ea018ea1a6e494883349cc3b3065926bfe4f` |

아래 표는 [11월 18일 승인 정본](../08_몬스터/Chapter3_북부몬스터7종_전투밸런스_20261118.md)과 제품 에셋 참조 및 코드의 정적 대조입니다. 정본의 일반전 조합과 일반 리스폰 35초는 현재 고정 스토리 조우와 별도입니다. F1–F5 빌드 등록을 확인했으며 이번에 전투 전 종을 재실행하지 않았습니다.

| 몬스터 | 정의 및 조우 | 리스폰·기획 차이 |
| --- | --- | --- |
| 서리들쥐 | `19_FrostVole` 정식 정의. F1 Main22는 별도 `Main22_MousePrototype`을 참조합니다. 두 정의에 털뭉치 50%·1개가 각 한 번 연결되어 있습니다. | Main22는 단독 지정전투. 정식 정의를 이용한 별도 일반 스폰은 확인되지 않았습니다. Main22의 임시 Lv1/HP60은 11/18 일반 정의의 Lv17/HP200과 다릅니다. |
| 설원족제비 | 승인 아트는 로컬 ZIP에 있습니다. 제품은 솜털 ItemDefinition과 수집 목표만 보유합니다. `snow_stoat` 및 별칭 검색에서 몬스터 정의·씬·프리팹·전투 분기·조우 스폰이 발견되지 않았습니다. | F1 단독/들쥐 혼합·F2 단독/올빼미 혼합, 일반 리스폰, 물기→예고→돌진, 솜털 지급이 모두 제품에 연결되지 않았습니다. |
| 서리올빼미 | `18_FrostOwl` 정의, 빌드에 포함된 F2 `World_NorthF2_CANDIDATE`의 `Main24_FirstFrostOwl`이 정식 정의를 참조. 첫 한기 전투와 서리깃 45%. | Main24 Step 5로 제한됩니다. 명칭에 repeatable이 있는 별도 QA 자산은 제품 엔트리가 사용하지 않습니다. 정본 반복 단독/혼합 구성과 구분됩니다. |
| 얼음갑충 | `20_IceBeetle` 정의, F3 `main25_first_ice_beetle`가 Main25 Step 3에서 실제 전투 서비스로 연결. 빙갑 조각 45%. | 단독 지정전투. F3·F4의 반복/혼합 스폰과 전용 갑각 닫기 행동 패턴은 이 제품 경로에서 확인되지 않았습니다. |
| 눈보라 정령 | `Main26F4/BlizzardWisp` 정의 및 F4 `main26_first_blizzard_wisp` 지정전투. 이벤트 전용 동상 행동 분기와 눈폭풍 결정 45%. | Main26 Step 3 조건. F4 혼합이나 F5 일반 스폰은 확인되지 않았습니다. |
| 빙각 수호체 | `RimeSentinelPresentation/VisualDefinition`이 F5 `main27_rime_sentinel`의 실전 정의입니다. 지정전투·전용 행동·마력차단 결정 100%. | 퀘스트 단계로 재진입을 제어합니다. 일반 반복 스폰 없이 단회 엘리트 경로가 연결되어 있습니다. |
| 설빙의 폭군 | `Main28FrostTyrant/FrostTyrant` 정의, F5 `main28_frost_tyrant`와 Main28 보스 경로. 일반 전리품 없음. | 동명 `FrostTyrantPresentation/VisualDefinition`은 BattleVisualResolver에서 외형을 공급합니다. 추가 맵 조우나 두 번째 지급원은 아닙니다. |

복구 작업 범위는 승인 PNG의 바이트 보존 Import 및 셀·방향·피벗 설정, 유일한 정식 MonsterDefinition과 행동 분기 등록, 확정된 배치에만 단독·혼합 Spawn 작성, 일반 리스폰·퇴각·승리 재진입 확인, 기존 솜털 Sprite와 50%·1개 및 9T 연결입니다. Lv18/HP220/공격34/민첩19/EXP68/18T는 기획 기준으로 보존하며 정식 ID와 정확한 배치는 기존 계약을 확인한 뒤 정합니다. 타깃 KO 시 예고된 강공 취소, 드롭·가방·판매·Save/Continue, 펫 발견 조건을 좁게 검증합니다. 일반 소환과 전투 스탯을 별도로 확정하지 않았습니다.

## C. 화면 비율 및 보호

Unity 6000.6.5f1 격리 숨김 배치 9 PASS, 종료 0, C# 오류 0. 기존 독립 타이틀·슬롯 화면을 1280×720(16:9)과 1440×900(16:10)에서 캡처했습니다. 승인 보존 원화 비율, 하단 버튼 간격, 마지막 행, 공용 설정 Sprite를 확인했습니다. 16:10의 타이틀은 원화 비율에 따른 상하 여백이 있습니다. 1440×1080(4:3)은 동일 항목의 최소 호환 확인만 수행했습니다. GameView 창·물리 입력 미검증. 기존 Unity Search 시작 예외 한 건은 로그에 기록했습니다.

- 로컬 증거 `Temp/Missing5Chapter3QA20261204/`
- `Missing5_Icons_OfficialRefs_128_50_40_30.png` · `57843f89143946e8d45f1fd744b5ac1a6a9f66c32e605c62a93ad061fc9ee948`
- `SnowStoat_Approved_Art_Frames.png` · `1c6572d35b94f48b4234c9bcccf6316e45582732eeed372049324798d616431f`
- `Title_Slots_16x9_16x10_UnityOffscreen.png` · `fa605c2e00afd9587a9be695654054109f7a5e39de2c7d6c50f3fc92ba93f27f`
- `Unity_Aspect.log` · `2ba417cfedba0db56c95a349d82332bc42b0c8b1fed318329b7f6032295c74d0`
- 승인 원화·제품 에셋·`295e2816`·개인 Save/UserData·#85 HOLD 보존. 로컬 문서 커밋. 원본 Editor 화면 접근·main 병합·원격 Push 없음.
