# Chapter4 NPC v4 최종 검수 후보 — 2026-12-07
- [Codex 1f661ea9 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7474483405), [폴 어머니 v3 대표 승인](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7474590018) 확인.
- 원격 main 전체 tree 9,698개(truncated=false), NPC/마차 자산 경로 및 v3 조사 기록 대조. 전용 스킬 상인·Main30 북부 탑승 안내 원화 미발견. OGA02 훈련 안내인 대체 금지. 로컬 미등록 원화 전수 직접 조사 불가; Codex 최종 재확인 필요.
- 신규 독립 원화 2종: standing/LL_C4_NPC_SkillMerchant_512.png, standing/LL_C4_NPC_NorthBoardingGuide_512.png. 512×512 RGBA, 가시 높이410px, 발끝 y468. 비교판 실제 기존 4종과 신규 2종 및 128/40px. 기존보다 신규 인물 비례가 다소 길고 가늘어 미술 승인 대기.
- v1 실물 SHA256 37c32851c858505d56666f6d4df39129837a319ddf710930044ae55684a76341 및 v3 3c73dbbb4b0338a727353a53e0d800dfe0d3eca4c811818bca2a322a27912b13 확인. v1 payload54 vs v3: 48 byte KEEP/6 F2 관련 변경. v4 v3 payload70 중67 byte KEEP, 3 역할 메타데이터만 변경. F2 좌표·QA·환경 원본 유지. 어머니 v3, 엘디온, 기존 스탠딩8 보호. City skill 기존 좌표 유지, 북부 NPC 배치/실제 상호작용 미검증. B1 구조 대상만/B2 서비스0. 환경7/7 이전 Codex 승인 승계, 본 작업 수정0.
- ZIP LIMITLESS_Chapter4_NPC_Complete_v4_FINAL_REVIEW_20261207.zip, 34,866,328 bytes, SHA256 ebbbce14225bb6717e8c2ed52060874b4a9bb33cfebf9c4486bc727e02a502e0. CRC80/80, Manifest78/78, SUMS79/79, PNG62/62 PASS. 대화 첨부, 원격 바이너리 미업로드.
- V4_FINAL_REVIEW_CANDIDATE / USER_ART_REVIEW_PENDING / LOCAL_SOURCE_CONFIRMATION_PENDING / UNITY_NOT_APPLIED. 기존 승인 환경/Unity/main/Save 미변경.
