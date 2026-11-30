# Issue #124 독·비마도사 화상 피해 틱 — 2026-11-30

제품 기준 `b7d571ae3e24937b9439b44f2aae7c3b9bfd600e`, 브랜치 `codex/chapter3-integration-20261130`, Unity 6000.6.5f1. [최신 외부 감사](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7276420934) · [기획 발주](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7276179395) · [리뉴얼 납품](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7276534047).

| 항목 | 판정 | 근거 |
|---|---|---|
| ZIP/Manifest | PASS | SHA256 d438412d328190fac27c89b4c818f40f2cdc30efb3f939663fc1279e5dc3ac01. CRC 46, Manifest 해시·크기 44, SHA256SUMS 45 일치. RGBA 개별 13장, 시트 슬롯 및 빈 셀, APNG 간격과 바이트 픽셀 대조. 참조 외부 Fireball 7장·승인 마도사 시트·독 상태 아이콘과 현행 제품 일치. |
| 독 피해 틱 | PASS | 96×96 RGBA 6장, 시트 480×288 슬롯 3–8. 52×52 UI, offset (0,8), 50ms. 배지와 별개로 몸 위에서 퍼진 후 소멸. 밝음·어두움의 접촉과 피해 프레임 판독. 일부 후반 옅은 잔상은 의도대로 빠르게 사라짐. |
| 비마도사 화상 틱 | PASS | 32×32 RGBA 7장, 128×64 시트. 46×46 UI, offset (0,12), 60ms. 기존·마도사 횡향 불덩이와 달리 대상 위치에 붙은 세로 불꽃. 밝음·어두움에서 독의 녹색 확산과 구분. |
| 피해·상태·종료 | PASS | 밝음·어두움 각각 기존/후보 동일. 100Hz 표본 화상 hit .210초·끝 .500초 / 독 hit .170초·끝 .360초, 각 효과 첫 표시 기준. 명목 계약 index 3, 화상 .18/.42초·독 .15/.30초. 표본 차이는 Unity 코루틴 프레임 경계이며 후보의 타이밍은 같음. 같은 대상에 화상 9 → 독 10, 기존과 후보 모두 1회씩. 같은 행동 토큰을 다시 요청해도 중복 피해 없음. 만료 표적 검수에서도 3번의 행동 종료에서 피해 횟수 2→2→1, 누적 감소 19→19→10, 화상 2회·독 3회 후 각각 0으로 기존과 동일. 만료 배치 종료 0. |
| 가림 및 별도 경로 | PASS | 실제 1280×720에서 목·어깨에 짧은 겹침이 있지만 얼굴 윤곽·휠체어·HUD의 독/화상 배지는 식별 가능. 같은 대상의 두 상태는 기존 순서로 표시. 마도사 화상은 승인 FireballProjectile 시트 참조 유지. |
| 제품 적용 | HOLD | 대표 최종 미술 승인 대기. 신규 시트는 격리 복제본에서만 시험. |

실제 코드 경로는 `BattleSceneController.PlayOpportunityEndEffects → BattleActionPresenter.PlayBurnTick`, `ContinueEndOfOpportunityEffects → BattlePoisonVisuals.LoadTickFrames → BattleActionPresenter.PlayPoisonTick`입니다. 격리 훅은 독과 비마도사 화상의 프레임 배열만 교체했습니다. 승인 마도사 분기, 피해 콜백과 취소·종료·상태 처리, 불씨망령 투사체·깃털·독 상태 아이콘은 현행을 사용했습니다.

증거 `Temp/DamageTick1241130/`. Unity 실제 비교판 `Poison_Actual_Frame_Comparison.png`, `Burn_Actual_Frame_Comparison.png`, `Light_Dark_Actual_Battle.png`, `NonMage_vs_Approved_Mage.png`. 기존 Unity Editor Search 초기화 예외가 로그에 기록됐고 대상 검증은 종료 코드 0. 제품·Save/UserData·main·#85·#131·#132 변경 및 병합·Push 없음. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
