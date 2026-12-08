# Chapter4 스킬 30종 재제작·검수 납품 — 2026-12-08
**ICON30_OFFLINE_FILE_QA_PASS / NEW15_ART_REVIEW_PENDING / VFX_CANDIDATES_NOT_RUNTIME_VALIDATED / UNITY_NOT_APPLIED**
- [최종 기획 57ef57f4](https://github.com/HappyPaul812/Project-Limitless/commit/57ef57f476907ad7a22cd51633a2f32bf35c964c), [Codex cdfb1087](https://github.com/HappyPaul812/Project-Limitless/commit/cdfb108778e7d4d2218c0b5da09207772a532c59) 직접 조회. 제품 고정 491df250. 이전 잘못된 5개 직업 시안 폐기. 기세는 투사 공격 자원, 화염 베기 및 전의 고양·폭풍 참격 폐기 후보, 스킬로 등록 금지.
|직업|강화 5종|신규 1종|
|---|---|---|
|수호자|방패 강타 II, 긴급 엄호 II, 도발 III, 철벽 III, 수호의 맹세 III|전열 방벽|
|치유사|부활 II, 생명의 씨앗 II, 치유의 빛 III, 회복의 파동 III, 정화 III|응급 치유|
|사수|마무리 사격 II, 협공 사격 II, 정조준 III, 화살비 III, 동료의 습격 III|관통 사격|
|투사|분쇄 베기 II, 맹공 II, 난도 III, 회심의 일격 III, 회오리 베기 III|독칼|
|마도사|온기의 불꽃 II, 원소 공명 II, 파이어 볼 III, 썬더볼트 III, 가이아 웰 III|방전|
- 기존 15 아이콘 Library 승인 ZIP 실제 원본 바이트와 제품 Git blob SHA1 15/15 일치. 기존 Ch3 추가 10종은 Chapter3SkillCatalog.New에서 IconId 없음, BattleUiIconCatalog 및 제품 경로 조회 전용 원화 미발견. 부족10+Ch4 신규5만 신규 원화 제작. 총 독립 128 RGBA 아이콘 30/30, 신규 원화15/KEEP15, SHA256 중복0. 128/50/40/30px 밝고 어두운 배경 실제 비교판과 원본 생성 시트 포함. 승인 효과·비용·CD·가격 30종 목록. 실제 신규 runtime ID 미확정, 아트 계열키만 제시.
- 신규5 VFX 절차적 검수 후보 각 96×96 / 12프레임 / 5×3 / 20FPS / 96PPU, 기존 BattleFireballVisuals/BattleIronWallVisuals 0.05s/96px 및 BattleHealerVisuals 96PPU 참고. 관통 사격 신규 오른쪽 투사체 32×32 8프레임 /20FPS/32PPU, 기존 정조준 32px/PPU32/.05s 대조. 기존 VFX/투사체 원격 경로·해시 참조표 및 30종 처리 계획 포함; 기존 VFX 실물 재포장 및 전체 기존10 런타임 연출 검증 미실시. 후보 FPS/PPU/프레임 수·적중 이벤트·실기 배치 최종 계약 승인 아님. 실제 연출 품질은 미술 검수 필요.
- 전열 방벽 생존 전열 개별 1회35%, 응급 치유 HP30% 이하 최대HP60%, 관통 전열160% 후열90%/CD3/50T, 독칼 단일100% 일반독 최대HP5%×3/기세1/CD4/50T, 방전 감전·전류 교란만 해제. 독칼 기존 PoisonTick/API 참조, 새 독 상태 금지. 기존 효과·가격·MP·CD·6슬롯·강화 승계 불변.
- ZIP LIMITLESS_Chapter4_Skills30_COMPLETE_REVIEW_20261208.zip, 6591548 bytes, SHA256 1d4cfaa25128806b169524b468e18bd60136fa4f99618c42520fa2b09bfc1dd5, CRC56/56 SHA256SUMS55/55 PNG48/48. 대화로 납품, GitHub 문서만 기록. 환경/NPC/장착템44/잡템12/소모품12/Unity/main/Save 변경0. 대표 미술 및 Codex 검수 대기.
