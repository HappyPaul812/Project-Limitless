# 최종 승인 F4 바람막이 및 치유사 VFX 적용 · 2026-11-30

작업 브랜치 `codex/chapter3-integration-20261130`, 적용 전 기준 `9df38561276c6bfa872b6e79e131327c3cd8a5b2`. Unity 6000.6.5f1. 제품 코드를 실제 씬 및 기존 전투 실행 경로에서 숨김 Batch로 표적 검증했습니다. 제품은 worktree에 보존했습니다.

## Issue #130 F4 원정 쉼터

- 제품 `88974527218d5ee3cba9de19e5dd829c2b889cc3`. 승인 v1 384×256 RGBA SHA256 `6f31b976de12d1572daf642cf10f8499cb01b69aa0c4679d732553afeebfb640` 바이트 일치. 기존 F4 런타임 환경 설치에서 (-4, -3.65), 128 PPU·하단 중앙·정렬 2를 사용합니다.
- 검수한 좌우·뒤 3벽과 남향 1.34 WU 입구를 적용했습니다. 기존 F3→F4 진입, 적용된 렌더러와 충돌체, 남북 휠체어 왕복, 전면 접근, 내부 (-4.00,-3.48) 진입과 후진 이탈 (-4.00,-4.52)을 실제 제품 경로에서 확인했습니다. 입구 내부는 기존 물리 이동에 방향을 공급했습니다. 표적 23개 확인, 종료 0.
- OGA07은 동일 외형 재사용이 가능한 경우 입구 옆 후보입니다. 기존 야외 모닥불은 나뭇가지와 겹친 시험 위치가 보류 상태입니다. 두 소품의 최종 위치·주민 정체성은 미정이라 이번 제품에 배치하지 않았습니다. 더 넓은 내부 회전 검증은 남아 있습니다. 앞서 촬영한 8장 및 이번 화면은 로컬 보존했습니다.

## Issue #124 치유사 스킬 VFX

- 제품 `05bd1e394a2e5e6ac23beded269a1cc2adb61453`. 승인 ZIP의 3 PNG를 그대로 가져와 전용 Resources 경로에 연결했습니다. 가이아 웰의 ArcaneParry, 기존 외부 원본, 기존 아이콘과 기본 공격 투사체는 유지합니다.
- 치유의 빛 96px·y−66·alpha .72, 파동 180px·y−4·청록 대비 그림자와 아군별 78px·y−64·alpha .68, 정화 116px·y−24·alpha .76·대비 그림자. 캐릭터 뒤 정렬로 앞선 검수값을 재현했습니다.
- 실제 밝은 초원과 어두운 지하묘지 Battle에서 기존 Controller를 통해 3종씩 총 6개 발동을 시험했습니다. 승인 시트와 정렬·배율·offset을 확인했습니다. 14/16/16장 및 파동 아군별 14장, 50ms 설정, index 7, 아군 동시 회복·짧은 배열 마지막 프레임 유지 확인. 시험 HP/MP 결과와 이전 표시 검수값이 일치하고, 정화는 독 1건을 지우며 HP는 그대로였습니다. 종료 0. 정화의 작은 파편은 밝은 배경에서 여전히 약하고 기존 회복 숫자·스킬명 겹침은 남아 있습니다.
- 실제 1280×720 GameView 18장과 비교판은 로컬 `Temp/ApprovedF4Healer1130/VFX/`, F4 화면은 `Temp/ApprovedF4Healer1130/F4/`에 있습니다. [로그 및 캡처 SHA256](../../Evidence/ApprovedF4Healer_20261130)

## 다음 작업 · 사수 스킬 외부 VFX 경로

| 실제 스킬 경로 | 확인한 참조와 유지할 계약 |
|---|---|
| 정조준 `PlayAimedShot` → `PlayProjectileAttack` | 외부 Polar_34 CC0 `Resources/BattleProjectiles/GoldenArrow/golden_arrow_00..07.png`, 32×32 8장, 80ms, 52×52 UI, 0.42초 이동. 단일 원거리 판정과 기존 선택/피격 유지. |
| 화살비 `PlaySharpshooterArrowRain` → `PlayProjectileVolleyAttack` | 위와 같은 GoldenArrow. 상승 0.13초·간격 0.16초·낙하 0.18초, 80ms와 52×52 UI. 장식 화살과 실제 후열별 1회 피해 호출을 분리. |
| 동료의 습격 `PlayCompanionAssault` → `PlayBeastCompanionAssault` | `Wolf_Run6_v5`, `Bear_Run6_v4`, `Fox_Run6_v7` 승인 시트와 장착 몬스터의 기존 걷기/대기 외형. 별도 외부 투사체 호출 없음. |
| 사수 기본 공격 및 공용 호출 | 사수 기본 공격은 승인 `BattleProjectiles/Sharpshooter_Arrow` 32×32 8장. 다른 원거리 기본 공격 분기는 GoldenArrow를 계속 참조할 수 있어 공유 외부 폴더를 덮어쓰면 안 됩니다. |

사수는 읽기 전용 경로와 실물만 확인했습니다. 외부 GoldenArrow 원본 출처 기록은 `Assets/_Project/Art/Effects/ThirdParty/Polar34_Projectiles/LICENSE.md`에 있습니다. 스킬 전용 원화 착수 시 정조준과 화살비의 호출자 범위에서만 교체를 검토합니다.

기존 Editor Search 시작 예외 재현. 기존 PASS 전수 반복 없음. 승인 외부/내부 원본, Save/UserData, #85/#131/#132, 원본 main 보호. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
