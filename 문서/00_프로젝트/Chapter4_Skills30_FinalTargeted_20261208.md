# Chapter4 스킬30종 최종 표적 보완 — 2026-12-08
**OFFLINE_TARGETED_QA_PASS / USER_ART_REVIEW_PENDING / RUNTIME_NOT_VALIDATED**
- [Codex a6257f39](https://github.com/HappyPaul812/Project-Limitless/commit/a6257f39068b0a722093b1b80f3856d3762db26e) 및 [기획 57ef57f4](https://github.com/HappyPaul812/Project-Limitless/commit/57ef57f476907ad7a22cd51633a2f32bf35c964c) 기준. 기존 검수 ZIP SHA256 1d4cfaa25128806b169524b468e18bd60136fa4f99618c42520fa2b09bfc1dd5 실물 일치. 아이콘30 및 VFX5 byte 동일(35/35). 전체 재제작 없음.
- 관통 사격 32 RGBA 8장만 수정. 기존 좌측 최대 alpha117~119, 우측2 → 양쪽 최소2px alpha0, 상하 외곽 alpha0, 전 프레임 bbox(2,9,30,24). 원본 36px 작업판 내 짧은 감쇠 알파 연장 후 균일 축소28px 및 32px 배치; 원본 밖 잘린 픽셀은 알 수 없으므로 감쇠 보정 후보. 오른쪽 진행/화살촉 유지. 실제 수정 전후·전체 프레임 비교판 포함. Before_Only 비교 전용.
- 도발 III 적별 다음3회 단일 적대 공격 대상 강제, 강제 불가 보스 기믹·광역 제외 유지 복원. 다른 효과/MP/기세/CD/가격/6슬롯/강화 승계 불변.
- VFX5 기존 96px/12f/5×3/20FPS/96PPU, 투사체32px/8f/20FPS/32PPU, 중심 피벗(0.5,0.5), 방향/배치 제안 명세. 제품37f6c5fc 원격 조회 불가, 491df250 BattleActionPresenter 기존 좌우 반전 및 GetDirectionalAngle 확인; 원화 +X, 런타임 목적지 좌측 X=-1 및 방향각 적용 제안. 이벤트/실제 FPS/PPU/피벗/배치 Unity 미검증.
- ZIP LIMITLESS_Chapter4_Skills30_FINAL_TARGETED_REVIEW_20261208.zip, 6681834 bytes, SHA256 8ef7b264e7d13974c511465a6c61f4a44d85cfdf4f1c65e17c9c613bfea1b345, CRC68/68 SHA256SUMS67/67 PNG57개(비교 전용 원본8 포함). Manifest, 경계 QA, 보호 해시 및 적용 명세 포함. 제품/main/Unity/Save/기존 승인 환경·NPC·장착템·잡템·소모품 변경0. 최종 미술/Codex 검수 대기.
