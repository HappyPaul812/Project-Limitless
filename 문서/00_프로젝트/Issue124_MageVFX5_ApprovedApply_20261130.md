# Issue #124 · 승인 마도사 VFX5 제품 적용

제품 `7f43256b7abac32a099cda6df4e320df3221418e` · `codex/chapter3-integration-20261130` · Unity 6000.6.5f1.

승인 ZIP의 신규 PNG 시트 5개를 제품 마도사 전용 경로에 연결했습니다. 기존 외부 효과와 스킬 아이콘 로더는 유지했습니다. 파이어볼이 마지막으로 부여한 화상만 전용 시트를 표시하며, 적과 다른 원인의 화상 틱은 기존 공유 Fireball을 사용합니다. 화상 분류는 Battle 상태의 표시값이고 계산이나 저장 포맷에 영향을 주지 않습니다.

| 발동 | 실제 연결 확인 |
|---|---|
| 충전 | 승인 2프레임을 3회 반복. 50ms, 128 UI px |
| 비행 및 화상 | 승인 화염구 7장, 60ms. 0.42초, 80 UI px 비행에서 선단·잔상과 이동 방향 일치. 화상 틱 46 UI px, 기존 한 번의 피해 |
| 폭발 | 승인 15장, 192 UI px. 실제 피해 1회, 기존 index 4 |
| 썬더볼트 | 승인 14장, 144 UI px, 예고 유지. 밝고 어두운 배경 각각 적 3명에 피해 1회 |
| 가이아 웰 | 승인 16장, 150 UI px. GroundMarker 기준 표시 위치가 +12에서 -7 UI px로 내려가 발밑 암벽 상승. 프레임 0/8/15 실제 확인 |

초원·지하묘지 제품 경로에서 변경된 발동만 14배치로 확인했습니다. 배치 종료 0, 기존 #85 SearchDatabase 예외 재현. `Temp/ApprovedMageEnemy1130/Mage_product_Light.png`, `Mage_product_Dark.png`, `MageProduct/`에 실제 1280×720 GameView·동배율 비교판·로그를 보관했습니다.

적 깃털 두 종은 [별도 보고](Issue124_EnemyFeather2_Review_20261130.md)에서 검수했고 승인 대기 상태입니다. 사수 정조준 마지막 그림 수정, 숲거미·화열딱정벌레 돌진 판독 HOLD, 적 GoldenArrow·Fireball, 기존 ArcaneParry·치유사·수호자·투사·승인 아이콘을 보존했습니다. 원본 프로젝트 및 실제 Save/UserData, #85/#131/#132 보호. main 병합 및 Push 없음. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
