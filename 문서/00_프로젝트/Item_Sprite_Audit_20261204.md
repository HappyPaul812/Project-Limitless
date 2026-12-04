# Chapter 1–3 아이템 스프라이트 감사 · 2026-12-04

기준 b30b2f38. ItemCatalog가 불러오는 ItemDefinition 30종과 탈렌트 1종을 확인했습니다. 전리품 ID 18종과 상점 카탈로그 5개를 대조했습니다. 인벤토리·구매·판매는 공통 ItemDefinition.Icon과 IconTint를 사용합니다.

VictoryResult에서 전리품은 이름과 수량으로 표시됩니다. 탈렌트만 25px Sprite를 표시합니다. 표는 제품 데이터와 표시 코드를 대조한 결과입니다. 인벤토리는 소지품 한정이며 판매는 소지품과 판매 가능 조건을 모두 적용합니다. 표의 ‘아이콘 없음’은 Sprite가 비어 기존 uGUI Image가 흰 사각형을 표시하는 경우입니다. 이 사각형에는 별도 임시 또는 외부 에셋 참조가 없습니다.

| 아이템 | ID | 승인 원화 | Sprite 참조 (파일명 및 GUID:fileID) | 인벤토리 | 상점 구매 | 상점 판매 | 전투 보상 | 임시·외부 사용 |
|---|---|---|---|---|---|---|---|---|
| 눈폭풍 결정 | material_blizzard_wisp_blizzard_crystal | 확인 | Loot_BlizzardWisp_BlizzardCrystal.png (a20c985f44ca38045ae4932dd9658f09:21300000) | Sprite | 미취급 | Sprite | 이름·수량 (BlizzardWisp) | 프로젝트 원화 |
| 부서진 석판 조각 | quest_broken_catacomb_tablet | 확인 | LL_C1_D01B2_AfterBoss_BrokenTablet_128_v1.png (8d39a4ec96d6b1140b1fce627825ca3f:21300000) | Sprite | 미취급 | 판매 불가 | 대상 아님 | 프로젝트 원화 |
| 화상 연고 | item_burn_ointment | 확인 | Battle_Item_Icons_128x128_Sheet.png / Burn_Ointment_Icon (40887135a3b85b24caa0f9312e9ab435:1225007237) | Sprite | 미취급 | Sprite | 대상 아님 | 프로젝트 원화 |
| 냉각약 | item_cooling_remedy | 원화 있음 / 최종 미술 승인 미확인 | Item_Cooling_Remedy.png (048457731636f2241af25f443daf253b:21300000) | Sprite | ArbelGeneralShop / Sprite | Sprite | 대상 아님 | 프로젝트 원화 |
| 화열 갑각 | material_ember_beetle_carapace | 원화 있음 / 최종 미술 승인 미확인 | Loot_EmberBeetle_Carapace.png (29e4d1d220db0f840a6bda46a4688c56:21300000) | Sprite | 미취급 | Sprite | 이름·수량 (14_EmberBeetle) | 프로젝트 원화 |
| 잔불 파편 | material_ember_wraith_ember_shard | 원화 있음 / 최종 미술 승인 미확인 | Loot_EmberWraith_EmberShard.png (8070f8741086a414c9a58902edaf97ca:21300000) | Sprite | 미취급 | Sprite | 이름·수량 (15_EmberWraith) | 프로젝트 원화 |
| 균열 비늘 | material_fissure_lizard_scale | 원화 있음 / 최종 미술 승인 미확인 | Loot_FissureLizard_Scale.png (20ec6c0e155aa3e428b19d874a4b798c:21300000) | Sprite | 미취급 | Sprite | 이름·수량 (13_FissureLizard) | 프로젝트 원화 |
| 질긴 거미줄 | material_forest_spider_silk | 확인 | ForestSpiderSilk_Original_128_RGBA.png (b0410626bd47426faa2e737db50aa959:21300000) | Sprite | 미취급 | Sprite | 이름·수량 (03_ForestSpider) | 프로젝트 원화 |
| 서리깃 | material_frost_owl_frost_feather | 확인 | Loot_FrostOwl_FrostFeather.png (c2d0300562d012c4cb3877f3f8af77da:21300000) | Sprite | 미취급 | Sprite | 이름·수량 (18_FrostOwl) | 프로젝트 원화 |
| 서리 묻은 털뭉치 | material_frost_vole_frosted_fur | 확인 | Loot_FrostVole_FrostedFur.png (9c67905f3112169438069e3b3f9d4eff:21300000) | Sprite | 미취급 | Sprite | 대상 아님 | 프로젝트 원화 |
| 슬라임 점액 | material_grass_slime_gel | 확인 | GrassSlimeGel_Original_128_RGBA.png (81df6646910a4ac4ad8c10605e3bc322:21300000) | Sprite | 미취급 | Sprite | 이름·수량 (01_GrassSlime) | 프로젝트 원화 |
| 망자의 파편 | material_grave_wight_fragment | 승인 원화 미발견 | fileID: 0 | 아이콘 없음 | 미취급 | 아이콘 없음 | 이름·수량 (07_GraveWight) | 미연결 |
| 회복약 | item_healing_potion_small | 확인 | StarterVillageShop_HP_Original128.png (b9934fac8bf6472992f57b8b1be5944d:21300000) | Sprite | ArbelGeneralShop, CatacombEntranceSupply, DeepCoreSupply, F4ExpeditionSupply, StarterVillageGeneralShop / Sprite | Sprite | 대상 아님 | 프로젝트 원화 |
| 열풍 깃털 | material_heatwind_hawk_feather | 원화 있음 / 최종 미술 승인 미확인 | Loot_HeatwindHawk_Feather.png (64c4f16524e616940ae93a94585bc59f:21300000) | Sprite | 미취급 | Sprite | 이름·수량 (12_HeatwindHawk) | 프로젝트 원화 |
| 빙갑 조각 | material_ice_beetle_ice_carapace | 확인 | Loot_IceBeetle_IceCarapace.png (87bc1e9aa2611e7448a9781013685f76:21300000) | Sprite | 미취급 | Sprite | 이름·수량 (20_IceBeetle) | 프로젝트 원화 |
| 마력 회복약 | item_mana_potion_small | 확인 | StarterVillageShop_MP_Original128.png (b3bd31231d94467cac840a284036859a:21300000) | Sprite | ArbelGeneralShop, CatacombEntranceSupply, DeepCoreSupply, F4ExpeditionSupply, StarterVillageGeneralShop / Sprite | Sprite | 대상 아님 | 프로젝트 원화 |
| 이끼갑충의 등껍질 | material_moss_beetle_shell | 승인 원화 미발견 | fileID: 0 | 아이콘 없음 | 미취급 | 아이콘 없음 | 이름·수량 (05_MossBeetle) | 미연결 |
| 흑요석 갑각 | material_obsidian_beetle_shell | 원화 있음 / 최종 미술 승인 미확인 | Loot_ObsidianBeetle_Shell.png (90ae1d540aee65240b9cdd726ed06e6c:21300000) | Sprite | 미취급 | Sprite | 이름·수량 (16_ObsidianBeetle) | 프로젝트 원화 |
| 해독제 | item_poison_antidote | 확인 | Battle_Item_Icons_128x128_Sheet.png / Antidote_Icon (40887135a3b85b24caa0f9312e9ab435:1939589574) | Sprite | 미취급 | Sprite | 대상 아님 | 프로젝트 원화 |
| 마력차단 결정 | material_rime_sentinel_magic_blocking_crystal | 확인 | Loot_RimeSentinel_MagicBlockingCrystal.png (5094091de8bbd5d49b10f17c81143d40:21300000) | Sprite | 미취급 | Sprite | 이름·수량 (VisualDefinition) | 프로젝트 원화 |
| 감시자의 열핵 조각 | material_scorching_watcher_core_fragment | 원화 있음 / 최종 미술 승인 미확인 | Loot_ScorchingWatcher_CoreFragment.png (007c05b1c75cc044d83625109f48d059:21300000) | Sprite | 미취급 | Sprite | 이름·수량 (17_ScorchingWatcher) | 프로젝트 원화 |
| 그늘박쥐의 날개막 | material_shade_bat_wing | 승인 원화 미발견 | fileID: 0 | 아이콘 없음 | 미취급 | 아이콘 없음 | 이름·수량 (06_ShadeBat) | 미연결 |
| 절연 물약 | item_shock_insulation_potion | 확인 | Battle_Item_Icons_128x128_Sheet.png / Insulation_Potion_Icon (40887135a3b85b24caa0f9312e9ab435:524055428) | Sprite | 미취급 | Sprite | 대상 아님 | 프로젝트 원화 |
| 침묵 해제 물약 | item_silence_remedy_potion | 확인 | Battle_Item_Icons_128x128_Sheet.png / Silence_Cure_Potion_Icon (40887135a3b85b24caa0f9312e9ab435:-308050481) | Sprite | CatacombEntranceSupply / Sprite | Sprite | 대상 아님 | 프로젝트 원화 |
| 설원 솜털 | material_snow_stoat_snow_down | 확인 | Loot_SnowStoat_SnowDown.png (4a2540a4af3cdf94092b1b8929f5275f:21300000) | Sprite | 미취급 | Sprite | 대상 아님 | 프로젝트 원화 |
| 그을음 송곳니 | material_soot_hound_fang | 원화 있음 / 최종 미술 승인 미확인 | Loot_SootHound_Fang.png (230ecac0b9148d249b894e0f8375f611:21300000) | Sprite | 미취급 | Sprite | 이름·수량 (11_SootHound) | 프로젝트 원화 |
| 해빙 연고 | thaw_ointment | 승인 원화 미발견 | fileID: 0 | 아이콘 없음 | F4ExpeditionSupply / 아이콘 없음 | 아이콘 없음 | 대상 아님 | 미연결 |
| 독침벌의 침 | material_venom_bee_stinger | 확인 | VenomBeeStinger_Original_v2_128_RGBA.png (c19b35e07fb24b9f850eedf4227e67fb:21300000) | Sprite | 미취급 | Sprite | 이름·수량 (02_VenomBee) | 프로젝트 원화 |
| 맹독뱀 비늘 | material_venom_snake_scale | 확인 | VenomSnakeScale_Original_128_RGBA.png (81796e6b1432453ea0abea5b1b322c51:21300000) | Sprite | 미취급 | Sprite | 이름·수량 (04_VenomSnake) | 프로젝트 원화 |
| 따끈 어묵탕 | warm_fish_cake_soup | 승인 원화 미발견 | fileID: 0 | 아이콘 없음 | 미취급 | 아이콘 없음 | 대상 아님 | 미연결 |
| 탈렌트 | 화폐 잔액 (ItemDefinition 없음) | 확인 / 87b44d07 | TalentCurrency_Original_128_RGBA.png | Sprite + 잔액 | Sprite + 잔액 | Sprite + 잔액 | Sprite + 획득량 | 프로젝트 원화 |

## 리뉴얼 발주 대상

기준 트리에서 아래 품목에 대응하는 기존 승인 아이콘을 찾지 못했습니다. 개별 이름·ID에 맞는 투명 배경 128×128 PNG를 요청합니다. 표시 크기 50px와 64px에서 실루엣을 확인하고 파일명·ID 매핑 및 SHA256을 납품에 포함합니다.

- 망자의 파편 (material_grave_wight_fragment)
- 이끼갑충의 등껍질 (material_moss_beetle_shell)
- 그늘박쥐의 날개막 (material_shade_bat_wing)
- 해빙 연고 (thaw_ointment)
- 따끈 어묵탕 (warm_fish_cake_soup)

## 승인 근거와 표시 비교

- 기준에는 6종의 Sprite 참조가 비어 있었습니다. Main11이 회수 장면에서 사용하는 [승인 B2 석판](Dungeon01_B2_Renewal_Art_v1_Inspection_20261012.md#2026-10-12-사용자-최종-승인정식-통합)을 같은 아이템에 연결했습니다. 원화 SHA256 d7a9b75802d37c197a391b705f2981b0bb14ea4720630b7b23c437b263d9cac6. 발주 대상은 나머지 5종입니다.
- Chapter 1 전리품은 Issue #124 적용 기록과 Resources 연결을 확인했습니다. Chapter 2 전리품 7종은 [기술 검수 문서](Chapter2_Loot_Items_20261009.md)에 최종 미술 승인 대기로 기록되어 있습니다. 냉각약도 [Main18 미술 QA](Main18_Art_Import_QA.md)에 최종 검토가 남아 있습니다. 해당 원화는 이미 연결되어 있습니다.
- Chapter 3 전리품은 [Issue #116](Chapter3_Loot_Icons_Issue116_20261119.md) 및 [Issue #122](Issue122_Ch3_Loot6_Followup_20261123.md)를 대조했습니다. 서리 묻은 털뭉치와 설원 솜털은 수집 퀘스트 목표와 Sprite가 있으나 기준 Resources에 해당 아이템 ID의 몬스터 드롭 항목이 없습니다. 따끈 어묵탕은 퀘스트 진행 중 스크립트로 지급됩니다.
- HP·MP는 [승인 물약 공용 연결](Issue124_SharedPotionIcons_20261130.md), 상태 해제약 4종은 [사용자 최종 시트](../10_전투/전투_UI_아이콘_에셋.md)입니다.
- 탈렌트는 제품 공용 리소스에 연결된 T 각인 금화입니다. PNG SHA256 8420e4cab7dcc5b29591278b9b1412b2e1e9f01ab212e8b5ea5288ff2344e1e8.
- 비교판 Item_Sprites_Data_Comparison.png는 연결 Sprite 영역과 UI 표시 크기를 사용한 데이터 비교판입니다.
