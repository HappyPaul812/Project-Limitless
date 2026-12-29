# Chapter5 로웬 초상화·스탠딩 신규 아트 검수 후보 — 2026-12-29

상태: `USER_ART_REVIEW_PENDING / UNITY_NOT_APPLIED / MAIN_NOT_MERGED`

## 승인 근거
- 기획 커밋 `ae2516d1933f1eaab3cb519361b099fb7956efd4`, Chapter5 정본 §15, [Issue #154 승인 댓글](https://github.com/HappyPaul812/Project-Limitless/issues/154#issuecomment-8171965539).
- 로웬: 남성 28세, 사수 출신 유적 조사원. 밝은 갈색 머리·녹색 여행 망토, 매력적이고 능청스러운 미소와 살짝 얄미운 눈빛, 노골적 악역 표현 배제. 비전투 NPC.
- 세린 원화/헤드폰 설정 변경 없음. Chapter5 환경 및 기존 승인 자산 보호. 신규 범위 2개 원화만.

## 납품
| 원화 | 규격 | SHA256 |
|---|---|---|
| portrait/LL_C5_Portrait_Rowen_1254.png | 1254×1254 RGBA | `a0cd00b4a3f8d081e8433fa213c9a37c03269ea16be72c0bdfa23e1586a36c70` |
| standing/LL_C5_NPC_Rowen_512.png | 512×512 RGBA | `3a9d6dea38acbe61552b94783fd79bb8ade1b7179b0239325147cae82efd7c47` |

- `LIMITLESS_Chapter5_Rowen_PORTRAIT_STANDING_REVIEW_20261229.zip` (10,466,772 bytes)
- ZIP SHA256: `36091827e134c342c747265f8573f4c8ab8a76ce3b2c2285d949d0fdc269564f`
- ZIP CRC12/12, Manifest10/10, SHA256SUMS11/11 대조 완료. 원본 스탠딩, 신구 비교판, 128/40px 축소판, 밝고 어두운 배경 알파판, Metadata, QA, Reference_Proof, Manifest, SHA256 포함. 독립 원화 2종. ZIP·비교판 대표 Library 저장 성공.
- 비교판 `LIMITLESS_Chapter5_Rowen_Portrait_Standing_Comparison_20261229.png`.

## 스타일/기술 확인
- 현재 main의 공식 세린·태온·엘디온 초상화, 견습생/수로 관리인/정비 책임자 및 세린 스프라이트 시트 총7개 실물 바이트 확보, Git blob SHA1 및 SHA256 일치(Reference_Proof.json). 세린 초상화 blob `9a2534afac1d5469d1f3ed75e886271189b82f02`, 스프라이트 시트 blob `8dd31cb09944b3dba50bf56ed8225362ae410abd`, 원본 참조만. 기존 원화·헤드폰 수정0.
- 동형 브로치/망토/머리/화살통을 유지하여 새 초상화와 전신 후보 제작. 황동 나침반, 망토 금문양, 셔츠 및 가죽 조사원 복장, 두루마리는 이번 미술 해석/검수 대상. 초상화 상반신 크롭으로 가장자리 의상 및 상단 잔머리가 프레임에 닿음. 노골적 악역·추가 전투 모션 제외.
- 스탠딩은 1199×1312 RGBA 생성 원본 보존, 잔알파<4 억제, 541×1185 크롭 및 비율 유지 410px 높이 축소, 512×512 투명 캔버스에 x160 y59 배치. Alpha bbox [160,59,347,469) 및 마지막 가시 y468. 기존 공식 NPC 가시 높이410px 및 발점과 일치. 128 PPU 제안/센터 pivot 관례, 실제 런타임 foot anchor는 Codex 확인. 밝고 어두운 배경 시각 검토 및 오프라인 128/40px 비교. 실제 Unity 대사창/월드 배치 테스트는 미실시.

## 다음 작업
대표 미술 승인 후 Codex에서 ZIP SHA 확인, 두 신규 PNG의 등록 경로/대화 레이아웃/월드 배율 및 발 접지 검증. 세린/헤드폰 및 승인 환경 원화 재사용 보호. 이 문서 작업은 docs/art-new 한정, Unity 적용 및 main 병합 없음.
