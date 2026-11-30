# Chapter1~3 투사체 실제 Battle 방향 감사

기준 `77af03605fc9889d449097270e240b57490193a1`. 표시 수정 제품 `8e427d772cc86317fe5dc7ae6e771daaef8d55b5` · 브랜치 `codex/chapter3-integration-20261130` · Unity 6000.6.5f1 격리 배치 모드.

## 실제 사용 목록과 화면 판정

| 사용자·동작 | 실제 Sprite / 생성 경로 | 공유 범위 | 화면 판정 |
|---|---|---|---|
| 사수 기본 | `BattleProjectiles/Sharpshooter_Arrow` → `BattleProjectile` | 사수 기본·화살비 | PASS. 좌우 수평 및 상·하 대각선, 발사·중간·끝 표본 |
| 사수 정조준 | `BattleProjectiles/Sharpshooter_AimedShot` → `BattleProjectile` | 사수 정조준 전용 | PASS. 외곽선 50ms·0.42초·8장 유지 |
| 사수 화살비 | `Sharpshooter_Arrow` → `BattleVolleyProjectile` | 사수 기본과 공유, 적과 분리 | PASS. 화면상 상승 위쪽, 낙하 아래쪽 |
| 동료의 습격 | `CompanionAssaultValidation/{Wolf_Run6_v5,Bear_Run6_v4,Fox_Run6_v7}` 및 장착 몬스터 정의의 애니메이션 프레임 → `BeastCompanion_*` | 사수 전용 연출, 장착 몬스터는 몸체 원화 재사용 | 늑대·곰·여우·독침벌·맹독뱀·이끼갑충·그늘박쥐·그을음들개·열풍매·균열도마뱀 좌우 PASS. 숲거미·화열딱정벌레는 머리 방향이 화면에서 모호해 HOLD |
| 마도사 기본 불 | `BattleProjectiles/Mage_BasicFire` → `BattleProjectile` | 마도사 기본 전용 | 대각선 FAIL → 수정 후 PASS |
| 마도사 파이어볼 | `BattleProjectiles/Fireball` → `SkillFireballProjectile`; 발사 위치 SolarShrapnelCharge, 도착 위치 WarmExplosion | Fireball 시트는 적·화상 효과와 공유, 스킬 조립 경로는 전용 | 대각선 FAIL → 수정 후 PASS |
| 마도사 썬더볼트 | `BattleSkillEffects/ElectricImpact/electric_impact_sheet` | 썬더볼트 전용 | PASS, 각 목표 위치 고정 낙뢰 |
| 마도사 가이아 웰 | `BattleSkillEffects/ArcaneParry/arcane_parry_sheet` | 승인 공유 ArcaneParry | PASS, 시전자 위치 고정 |
| 치유사 기본 빛 | `BattleProjectiles/Healer_Light` → `BattleProjectile` | 치유사 기본 전용 | 대각선 FAIL → 수정 후 PASS |
| 치유의 빛 / 회복의 파동 | `BattleHealerVisuals`의 승인 HealingLight·HealingWave. 대상별 광채와 시전자 파동 | 회복광 공유 | PASS, 이동 없이 각 위치 재생 |
| 열풍매 / 서리올빼미 | `BattleProjectiles/GoldenArrow` → `BattleProjectile` | 두 적의 물리 원거리 공유. 사수 경로와 분리 | PASS. 두 종 수평·상하 대각선. 특수·기본 5행동의 별도 재생은 직전 감사 참조 |
| 불씨망령 | `BattleProjectiles/Fireball` → 공용 마법 `BattleProjectile` | 마도사 파이어볼·화상 표시와 시트 공유 | 대각선 FAIL → 수정 후 PASS |
| 눈보라 정령 | Main26 생성 원형 `BattleProjectileOrbTexture` | 생성 구체의 색상 변형 | PASS. 자체 선단이 없는 원형, 화면에서 위치가 목표로 이동 |
| 설빙의 폭군 | `Main28FrostTyrant/BreathCast` → `Main28ColdVfx` | 보스 전용 | PASS. 기본 조우 배치에서 입부터 대상 쪽으로 뻗는 고정형 숨결 |
| 숲거미 독액 분사 | `PlayMonsterDirectAreaAttack` → 대상별 `MonsterAreaImpact` | 생성 구체를 피격 위치에서 사용 | PASS, 화면상 이동체 없음 |
| 독침벌·맹독뱀, 기타 보스/직업 | 근접 피격, 대상 고정 상태 VFX, 수호 전이 연결선, 회오리 베기 로컬 회전 등 | 각 기존 경로 | 이동 투사체 분기 없음. 추가 실제 확인은 아래 참조 |

### 제품에서 미사용인 경로

`HealerMagicalProjectile`는 공용 분기의 비아군 치유사 폴백입니다. 현 편성상 적 치유사 호출이 없고 아군 치유사는 `Healer_Light`를 사용합니다. 따라서 리소스는 보존하고 실제 Battle PASS는 부여하지 않았습니다. 별도의 사수 후보 중복 경로는 격리 시험 환경에만 있었습니다.

## FAIL 원인과 수정

네 발동의 원화 선단은 오른쪽을 향했고, 수평 좌우 화면은 처음부터 올바랐습니다. 실패는 발사점, 목표점 또는 X 반전의 문제가 아니었습니다. 공용 마법 투사체는 화살에만 회전을 적용했고, 파이어볼 전용 경로는 X 반전만 수행해 비행 벡터가 대각선이어도 선단·꼬리가 수평으로 남았습니다. 기존 화살 각도 계산을 방향성 스프라이트가 있는 공용 마법 투사체와 파이어볼에 적용했습니다. 원형 폴백, 화살 각도, 좌표, 피해, 상태, 발사 수, 타이밍, 쿨타임, 범위 및 AI는 기존 그대로입니다.

## 검수 방법·증거·미결

실제 Battle GameView 1280×720에서 표적 조우와 합성 위치를 사용했습니다. 비교판은 승리 연출 합성이나 투사체 재렌더 없이 실제 GameView 화면을 확대 또는 축소한 것입니다. 수정 전후 좌우 상승 대각선, 수정 후 좌우 하강 대각선 및 발사·중간·마지막 표시를 눈으로 확인했습니다. 반전과 회전 수치는 화면 표본을 대조하기 위한 보조 기록입니다. 기본 실행·추가 조우·수정본·하강 확인 종료 코드는 각각 0입니다. 기존 #85 SearchDatabase 예외가 기록됐습니다.

`Temp/AllProjectiles1130/`에 원본 GameView, 로그, 아래 비교판이 있습니다.

- `Direction_fixes_before_and_after.png`
- `Downward_battle_frame_sequences.png`
- `Live_arrow_and_orb_directions.png`
- `Companion_assault_directions.png`
- `Rain_and_stationary_effects.png`

불씨망령 열핵 분출과 눈보라 정령 동상 부여도 별도 Battle에서 재생했습니다. 둘 다 목표까지 좌우 하강하며 Fireball의 선단 방향은 일치했고, 정령 구체는 원형입니다. 독침벌·맹독뱀은 실제 공격 시 피해가 발생하고 이동 투사체는 표시되지 않는 것을 확인했습니다. 추가 실행 두 건도 종료 0입니다. 비교판 Enemy_skill_variants.png와 EnemyVariants 및 Snake 폴더의 실제 화면·로그를 참조합니다.

HOLD는 숲거미·화열딱정벌레의 전용 돌진 실루엣과 제품 미사용 치유사 폴백입니다. 위치가 바뀌는 실험으로 폭군의 좌우 반전을 강제하지 않았습니다. 보스의 현재 고정 편성 화면을 판정했습니다. 기준 제품의 정상 사수와 적 GoldenArrow 원화는 그대로 유지했습니다. 표시 수정은 이번 지시 범위이며 추가 승인 없이 격리 로컬 커밋에 보존했습니다. HOLD 원화 변경 또는 적 GoldenArrow 오리지널 교체는 별도 승인 범위입니다. main 병합·Push와 실제 Save/UserData 변경은 없었습니다.
