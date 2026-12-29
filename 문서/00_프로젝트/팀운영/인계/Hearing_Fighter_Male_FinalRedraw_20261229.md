# 2026-12-29 — 청각 남성 투사 Attack 4프레임 최종 부분 재작화 후보 및 후임 인계

**ART_CANDIDATE_DELIVERED / PARTIAL 유지 / USER_FINAL_ART_APPROVAL_PENDING / UNITY_NOT_APPLIED**  
기준: [Issue #135 최신 PhotoCraft 독립 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-8184149591) 및 [대표 결정 9종 승인·1종 재작화](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-8184257343), 검수 b409142d, 기획 인계 351478ba.

## 납품
- [LIMITLESS_Hearing_Fighter_Male_FINAL_REDRAW_REVIEW.zip](https://chatgpt.com/library?file_id=libfile_1933990e8c3c819191fe90fe141daa4a&account_id=personal) — 4,277,207 bytes, SHA256 `e3e5dcb95bdaf7a49c7395cd5055d5e9687261c9bc0af589b4b9f8c8257b9f00`.
- 정확한 입력: `LIMITLESS_Hearing_Fighter_Male_PhotoCraft_FINAL_REVIEW.zip`, SHA256 `40e99f9667118b26673a0f0c42a1d8cc07e65285068bf212f755fdedbae2c2da` (최신 검수 기록과 일치), ZIP CRC·기준 Manifest 32/32·SHA 목록 확인. 기준 ZIP 별도 바이트 동일 보존.
- Attack01~04 신규 ImageGen 부분 재작화 1회. 공식 정상 참조 Skill 4장으로 머리·목·금장 흉갑·적색 망토/검 날 명암 정합 개선. 기존 내려베기 준비→뒤쪽 검 준비→좌향 베기→상향 회수의 4자세 및 공격 방향 유지. 신규 얼굴은 기존보다 약간 사선 정면, 검 날 폭/잔광과 금장 형태에 작화 차이가 남음. 하단 118–127행 보존, Attack01 원래 날 끝·망토 끝 연결용 두 원본 경계 영역 유지. 반복 국소 보정 재개 없음.
- PNG 13개 중 Attack 4 변경(20,864 RGBA 픽셀), Skill4+Hit2+KO3 **9/9 바이트 동일**. 4장 하단 5,120 픽셀 동일, alpha bbox 하단 exclusive 125, Alpha≥32 연결 성분 각각 1개. 변경 마스크 4/4 실물 RGBA 차분 일치. 승인 9종 및 별도 HOLD40 범위 밖 무수정(그 ZIP 전체 재해시 검증은 미수행).
- 128/64/40px 전후 비교판 3장, GIF 12개(Attack Before/Candidate, 보호 Skill, Attack→Skill 비교 각 3배율). 각각 120ms/frame 및 무한 루프. FFmpeg 실제 GIF 반복 디코딩 12/12, 2.88초/25fps, 단일 4프레임 6주기, 연결 8프레임 3주기 정확 반복 검증, 디코딩 MP4·캡처 동봉. Chromium 바이너리 미설치로 브라우저 실재생 미검증. 새 후보 투명 PNG/편집 원본 OpenRaster 4개 및 raw atlas, 기존 PhotoCraft pcraft 포함 원본 ZIP 별도 제공. 새 .pcraft 파일은 제작하지 않음.
- CRC 62, Manifest 60/60, SHA256 61/61 확인. Unity 제품 적용/피벗 metadata 변경/원본 덮어쓰기/main 병합 없음. Runtime pivot 실제 검증 미수행.

## 후임 검수
1. ZIP SHA·Source ZIP SHA 및 Evidence/Preservation.csv 확인. 보호 9종/HOLD40·Skill·Hit·KO 재작업 금지.
2. `Review/Attack_Skill_128_Continuity.gif` 및 64/40 재생. 머리·몸통 비례, 금장/망토 조직, 검 날 및 손 접점의 외형 연속성 판단. 40px 손 세부 한계, 보호 Skill의 기존 자홍색 외곽 흔적과 Attack의 자연스러운 시점·원근 차이, 후보 검격 발광 폭은 별개로 평가.
3. 대표 최종 미술 승인과 독립 판정 기록 전까지 PARTIAL 유지. 승인 후에만 별도 Codex 적용 발주. Unity 적용 및 main 병합 금지.

후임 시작 문구: “너는 LIMITLESS 리뉴얼 아트 담당이다. GitHub Issue #135 및 Hearing_Fighter_Male_FinalRedraw_20261229.md와 WORLD_ART_RENEWAL_LATEST.md를 확인하고, 대표 승인 또는 독립 검수 결과에 따라 잔여 1종만 이어받아.”
