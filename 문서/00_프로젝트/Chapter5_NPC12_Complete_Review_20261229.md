# Chapter5 신규 NPC 12역할 제작·재사용 검수 — 2026-12-29

**USER_ART_REVIEW_PENDING / OFFLINE_FILE_QA_PASS / RUNTIME_NOT_IMPLEMENTED / UNITY_NOT_APPLIED / MAIN_NOT_MERGED**

## 승인 근거 및 범위
- [기획 정본 §18 `2842f928`](https://github.com/HappyPaul812/Project-Limitless/commit/2842f9282a7206341cedd2eb8b44708dcc3ad17f), [Issue #154 승인 댓글 8176910684](https://github.com/HappyPaul812/Project-Limitless/issues/154#issuecomment-8176910684).
- 스토리 신규 4명, 각 독립 투명 대화 초상화 1254×1254 및 게임 스탠딩 512×512: 신규 원화 총8장. 서비스 8역할은 전부 현재 main 기존 원화 실물 확보·재사용, 신규 서비스 아트 0. 총 12역할 / 독립 PNG16(신규8+기존8).

| 스토리 NPC | 승인 설정·신규 후보 |
|---|---|
| 베르트 Bert | 남성46, 정찰대장. 짧은 회갈색 머리, 가죽 갑옷, 듬직한 인상; 푸른 회색 목천과 뺨 작은 흉터는 이번 미술 해석, 원인·스토리 승인 아님. |
| 리시아 Lysia | 여성34, 정찰 기록관. 긴 흑갈색 머리, 낮게 묶은 머리, 남색 복장, 문서 가방 및 차분한 인상. |
| 에단 Ethan | 남성27, 청각의 길 주민. 갈색 머리, 소박한 적갈색 조끼·청록 목천, 작고 분명한 황동·청록 귀걸이형 청각 보조기(세린 헤드폰 복제0). |
| 루아 Lua | 여성26, 에단 연인. 밝은 밤색 머리, 크림 블라우스 및 차분한 세이지/올리브 녹색 복장(채도 낮춘 미술 해석), 따뜻한 표정. |

- 초상화 4장 네이티브 RGBA 원본 유지. 상반신 크롭, 머리 잔가닥/의상 일부 가장자리 접촉. 스탠딩 2개 1774×887 RGBA source atlas에서 각 좌우 독립 셀 분리, 알파<4 억제 및 비례 보존 410px 높이 축소/투명 512px 배치; 최하단 y468. 128 PPU 및 center pivot 제안, 기존 로웬/Chapter4 NPC 파일 기준. 실제 월드 크기/foot point/대사창 확인은 Codex 후속. 40px 장치·세부 표현 한계.
- 세린·태온·엘디온·Chapter4 NPC 공식 참조7개 실물 SHA256/Git blob 검증, 기존 로웬 및 환경8장 승인 ZIP hash/CRC 일치. 로웬 `36091827e134c342c747265f8573f4c8ab8a76ce3b2c2285d949d0fdc269564f`, 환경 v2 `756c4604556ea1389fa5cd34c51c12cb84317436b70d1bf2ab2610c5d5674dce`. 둘 다 수정·재작화·중복 포함0. 세린 헤드폰 유지.

## 서비스 8개 원본 BYTE KEEP
current main 자산의 실제 base64 원본을 디코드해 Git blob SHA1 및 SHA256 대조 8/8. 기존 제품 경로 연결 권장; 납품 reuse/의 원본은 검수용 정확한 복사본이며, 기존 경로에 중복 임포트 또는 일괄 PPU 변경 금지. 초기 치유사·잡화상 평면 화풍과 최근 세밀 화풍의 차이는 기존 승인 원화 재사용 지시상 유지.

| 역할 | 공식 원본 경로 | Git blob | 원본 PPU |
|---|---|---|---:|
| 치유사 | `Unity/Client/Assets/_Project/Resources/VillageNpcSprites/Eldiran/OGA06_Healer_Original_Approved.png` | `ab0ca71df5c9abb045720786163001b138160f45` | 329 |
| 잡화상 | `Unity/Client/Assets/_Project/Resources/VillageNpcSprites/Eldiran/OGA03_GeneralShop_Original_Approved.png` | `c63d6b8f8eb1d9158492b3a4407fcc0146ed4974` | 351.75 |
| 장비 상인 | `Unity/Client/Assets/_Project/Resources/VillageNpcSprites/ApprovedVillageServices/arbel-equipment-shop.png` | `61eac10907a574d74fbee538892f78796c83ad33` | 362.25 |
| 스킬 상인 | `Unity/Client/Assets/_Project/Art/Chapter4/NPC/LL_C4_NPC_SkillMerchant_512.png` | `47a7e8ed7a7948d07ecba698624b288da7903262` | 128 |
| 은행 관리인 | `Unity/Client/Assets/_Project/Resources/VillageNpcSprites/ApprovedVillageServices/arbel-bank.png` | `2462113b38e5bc7216ef06d6855a34756c43b02c` | 362.25 |
| 공방 장인 | `Unity/Client/Assets/_Project/Resources/VillageNpcSprites/ApprovedVillageServices/arbel-crafting.png` | `5afc7c887771b13c5c7b41968df7f71debe0a045` | 362.25 |
| 파티 관리인 | `Unity/Client/Assets/_Project/Resources/VillageNpcSprites/Eldiran/OGA10_PartyManager_HandFix_v2_Approved.png` | `8f1c15f4cba9629cd192bedaeff443d0557a2df6` | 360.5 |
| 펫 분양인 | `Unity/Client/Assets/_Project/Resources/VillageNpcSprites/Eldiran/Arbel_PetAdoption.png` | `1f8ccfe649cf72b02ddd6ed0581701f8a020984e` | 360.5 |

## 납품 및 검증
- `LIMITLESS_Chapter5_NPC12_COMPLETE_REVIEW_20261229.zip` (38,531,481 bytes) SHA256 `b5c4148951bffa2752cbe3011f0ea1c3db2fdf76435e8e1fea0db395e5aa56c4`.
- CRC38/38, Manifest36/36, SHA256SUMS37/37, PNG29/29 decode/verify, 독립 RGBA16/16. 신규 초상화4+스탠딩4, 기존 서비스8, 생성 source atlas2, 비교판11. 인물별·기존 스타일·128/64/40px·밝고 어두운 배경 등 비교판, Roster/Reference/Import/QA/Manifest/SHA 동봉.
- ZIP와 신규 스토리/서비스 재사용 비교판 2종 대표 Library 저장 성공.
- 대표 미술 승인 및 Codex 실게임 검수 전. 신규 인물/서비스 ID·세부 대사·가격·기능·실제 배치/통행은 미확정. 환경과 승인 로웬, 기존 자산은 보호. Unity·main·Save 변경0. VectorCraft 별도 담당/별도 지시이며 본 납품에 포함하지 않음.
