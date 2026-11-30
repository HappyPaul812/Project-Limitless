# Issue #124 · 사수 VFX 방향 검증 및 승인 적용

제품 `77af03605fc9889d449097270e240b57490193a1` · `codex/chapter3-integration-20261130` · LOCAL_COMMITTED / REMOTE_NOT_PUSHED.

- 원본 정조준 32×32 PNG 8장(0–7)의 화살촉 방향은 오른쪽입니다. 승인 ZIP에서 검증한 프레임과 제품 파일 8/8 SHA256 일치. 회전이나 반전을 위해 원본 픽셀을 수정할 필요가 없었습니다.
- 격리 Unity 6000.6.5f1 Battle에서 왼쪽 위·오른쪽 위 비행을 각각 표적 검증했습니다. 왼쪽은 X 스케일 -1, 오른쪽은 +1이고 실제 이동 벡터와 회전·반전된 화살촉의 정규화 내적은 양쪽 최소 1.000000입니다. 양쪽 모두 8장과 비행 종료 후 타격 1회 확인. 정조준 외곽선(1.25 UI px), 50ms, 0.42초, 52×52 UI 유지.
- 화살비는 승인 기본 화살을 연결했습니다. 실제 상승 +90°/위쪽 및 낙하 -90°/아래쪽을 확인했습니다. 움직인 화살 6개에서 화살촉과 이동 방향의 내적 최소 1.000000. 이전 다수 후열·후열 없음 검수는 `DeepCore_BGM_Shooter_Followup_20261130.md`를 재사용했습니다.
- 실제 1280×720 GameView 4장, 비교판과 원화 프레임 확인표는 `Temp/ShooterFinal1130/`에 있습니다. 방향 실행 종료 0. 기존 #85 SearchDatabase 예외만 별도 재현.
- 기존 동료의 습격 코드·원화 보호. 적용 전후 공유 GoldenArrow와 사수 기본 화살 리소스 트리 동일. 기존 피해·타이밍, 승인 음성, Save/UserData, main, 원본 프로젝트 보호.

## 투사 3종 외부 VFX 참조 조사

| 기술 | 실제 제품 발동 경로 | 외부 발동 VFX |
|---|---|---|
| 난도 | BattleSceneController.PlayFighterMeleeSkill → BattleActionPresenter.PlayMeleeAttack. 공용 근접 이동·피격 반응과 피해 숫자 | 미참조 |
| 회심의 일격 | 같은 공용 근접 연출. 기세 소모와 피해 계산만 별도 | 미참조 |
| 회오리 베기 | BattleSceneController.PlayFighterWhirlwind → BattleActionPresenter.PlayWhirlwindAttack. GetOrbSprite에서 생성한 텍스처를 회전하는 표시 | 미참조 |

세 기술의 승인 UI 아이콘은 별도로 BattleUiIconCatalog에서 연결됩니다. 회심의 일격 아이콘은 기세 HUD와 공유합니다. 투사 조사에서 코드·원화 변경은 없었습니다.
