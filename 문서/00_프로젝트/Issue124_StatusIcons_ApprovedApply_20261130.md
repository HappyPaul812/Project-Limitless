# Issue #124 승인 상태 HUD 적용 — 2026-11-30

브랜치 `codex/chapter3-integration-20261130`, 제품 `3b77026f0d863ffa872f380370312a67bf298349`. 승인 도발 v3·독 v2·감전 및 기술 통과 침묵·행동 중·전투불능을 제품에 연결했다. Unity 6000.6.5f1에서 신규 Resources의 실제 HUD 연결만 표적 스모크로 확인했다. 종료 코드 0. 기존 PASS 반복 없음.

- **HOLD · 재사용 대기 시작·진행·마지막.** 14px에서 구분되지만 12px 흑백 원배율에서는 내부 강조 차이가 작다. 신규 3종은 적용 보류하고 현행 아이콘 및 단계 판정을 유지했다.
- **FAIL · 12px 긴 재사용 대기 문구 잘림.** [이전 비교](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7273810731)에서 신규 후보와 기존 HUD 모두에 재현된 표시 제약이다. 이번 승인 적용에 배치 수정은 포함하지 않았다.

독 피해 VFX, 스킬 원화, 상태/쿨타임 규칙과 Save/UserData 보호. LOCAL_COMMITTED / REMOTE_NOT_PUSHED. main 병합 없음.
