# Issue #124 · 적 GoldenArrow 실사용 감사

기준 제품 `77af03605fc9889d449097270e240b57490193a1`. `codex/chapter3-integration-20261130`의 Chapter1~3 몬스터 정의, 조우 설정 및 특수 행동 분기 전수 대조. Unity 6000.6.5f1 격리 Battle에서 실제 사용자 두 종의 다섯 행동을 실행했습니다. 제품 변경 0건.

## GoldenArrow 실제 사용자

| 장 | 몬스터 | 행동과 속성 | 실제 경로 |
|---|---|---|---|
| 2 | 열풍매 `heatwind_hawk` | 기본 공격 100%, 불꽃 깃털 115% + 유효 명중 시 2회 행동 종료 화상(공격력 30%), 잿바람 급습 130%. 세 행동 모두 단일 물리 원거리, 독 0 | `BattleChapter2MonsterRuntime.TakeAction` → `EnemyAction` → 특수기는 `TryPlayChapter2MonsterAction` 경유 → `PlayBasicAttack` → `BattleProjectiles/GoldenArrow` |
| 3 | 서리올빼미 `frost_owl` | 기본 공격 100%; Main24 첫 서리 깃털은 예고 확인 뒤 90%, 살아 있는 대상에 유효 명중 시 한기(대상 자기 행동 2회 행동불가). 두 행동 모두 단일 물리 원거리, 독 0 | `EnemyAction` → 첫 기술만 `PlayOwlFirstChillAttack` 경유 → `PlayBasicAttack` → `BattleProjectiles/GoldenArrow` |

`BattlePrototypeEncounter.CreateMonster`에서 위 두 MonsterId만 `RangedPhysical`을 받습니다. 열풍매는 Field04 일반 스폰, Main15 및 Field07 편성에서도 같은 정의를 공유합니다. 서리올빼미의 한기 특수 분기는 F2 Main24 조우에서 활성화됩니다. 소스는 `Assets/_Project/Resources/BattleProjectiles/GoldenArrow/golden_arrow_00–07.png`.

- 실제 포맷은 32×32 PNG 8장, 원본 화살촉 오른쪽, 표시 UI 52×52. X 음수 비행 시 반전 후 기울기에 맞게 Z 회전합니다. 실제 다섯 발의 진행 프레임에서 화살촉과 이동 방향의 내적 > .99를 확인했습니다.
- 공용 프레임 간격 80ms(12.5fps), 비행 0.35초, 발사 준비 0.20초. 100Hz 검수 시 생성~소멸 약 0.360초로 프레임 0–4가 표시됐습니다. 도착 직후 공용 피해·상태 콜백을 호출하며 피해·독·상태·타격 시점은 변경하지 않았습니다.
- Field04 열풍매 3종과 F2 서리올빼미 2종에서 실물 Texture 이름 `golden_arrow_*`를 확인했습니다. `Temp/EnemyGoldenArrow1130/Verified/` 실제 화면·로그, 종료 0. 기존 #85 SearchDatabase 예외는 재현됐습니다.

## 나머지 Chapter1~3 몬스터

| 장 | 몬스터 | 실제 공격 표시 경로 |
|---|---|---|
| 1 | 초원 슬라임, 독침벌, 맹독뱀, 이끼갑충, 그늘박쥐, 묘지 망자, 봉인 수호체 | 공용 근접. 독침벌·맹독뱀은 기존 적중 독 처리 |
| 1 | 숲거미 | 독액 분사 직접 광역 `PlayMonsterDirectAreaAttack`, 화살 경로 미진입 |
| 1 | 침묵의 잔영, 침묵의 파수꾼 | B2 전용 침묵/보스 행동 및 근접. 마법 대상 선택과 GoldenArrow 투사체 표시는 별개 |
| 2 | 그을음들개, 균열도마뱀, 화열딱정벌레 | Chapter2 행동 분기와 공용 근접 |
| 2 | 불씨망령 | 기본·열핵 분출의 마법 투사체 `BattleProjectiles/Fireball`; 잿불 비산은 직접 광역 |
| 2 | 흑요석 갑충, 작열 감시자, 열맥 거신 | Main18/Main20 과열·보스 전용 행동 및 직접 피해/근접 |
| 3 | 서리들쥐, 얼음갑충, 빙각 수호체 | 공용 근접과 Main25/27 전용 행동. Main22의 이전 서리들쥐 시험 정의도 근접 |
| 3 | 눈보라 정령 `blizzard_wisp` | Main26 마법 분기의 런타임 냉기 구체. GoldenArrow 자산 미사용 |
| 3 | 설빙의 폭군 `frost_tyrant` | Main28 전용 숨결·피격 효과, 근접 얼음 발톱. GoldenArrow 자산 미사용 |

동일 ID의 폭군 표시용 정의와 QA 전용 올빼미 후보는 별도 정식 조우로 중복 집계하지 않았습니다.

## 사수와 적의 분리

| 사용자 | 리소스 | 표시 계약 |
|---|---|---|
| 사수 기본 | `BattleProjectiles/Sharpshooter_Arrow` | 80ms, 0.35초, 52×52 |
| 사수 정조준 | `BattleProjectiles/Sharpshooter_AimedShot` | 50ms, 0.42초, 52×52, 외곽선 |
| 사수 화살비 | `BattleProjectiles/Sharpshooter_Arrow` | 80ms, 52×52, +90° 상승/-90° 낙하 |
| 적 원거리 물리(위 두 종) | `BattleProjectiles/GoldenArrow` | 80ms, 0.35초, 52×52 |

## 재사용 및 신규 원화 필요 범위

- 현 기능 유지에 필수인 신규 원화는 0건입니다. 기존 GoldenArrow는 두 종의 현재 연출이나 후속 전용 외형 적용 시 폴백으로 유지할 수 있습니다. 이미 승인된 열풍매·서리올빼미 몸체 공격 모션은 유지할 수 있습니다. 승인 사수 화살은 직업 전용이며, 깃털 전리품 아이콘은 인벤토리 용도로만 연결돼 있습니다. 현재 승인본에서 같은 역할의 전용 비행 시트는 확인되지 않았습니다.
- 몬스터별 외형으로 교체하는 경우 제작 후보는 **열풍매 불꽃 깃털**과 **서리올빼미 서리 깃털** 두 종류의 비행 시트입니다. 각 32×32 RGBA 8장, 오른쪽 원본·중앙 정렬·52×52 화면 기준을 제안합니다. 기존 0.35초 비행과 적중 틀을 쓸 경우 먼저 표시되는 0–4장에 실루엣을 담아야 합니다. 열풍매 기본·급습 또는 서리올빼미 기본에 같은 종의 전용 시트를 공유할 수 있으므로 별도 세 번째 시트는 현재 필요하지 않습니다. 화염·한기의 실제 상태 처리는 기존 규칙을 그대로 사용합니다.

신규 원화 제작, 외부 원본 삭제, Save/UserData 변경, main 병합, Push 없음.
