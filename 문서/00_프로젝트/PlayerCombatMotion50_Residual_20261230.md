# 플레이어 전투 모션 50종 잔여 미결 검수

제품 `0b15be5e`와 검증 `4ada7bd2` 이후의 Issue #135 후속입니다. 기존 `codex/player-combat-motion50-20261230` 브랜치에서 진행했습니다. 승인 원화와 전투 모션 50종 전수 검증은 이번 범위에서 제외했습니다.

## 전투 이름표 · PASS

같은 전열 또는 후열의 아래 슬롯이 차 있는 경우에만 위 참가자의 이름표를 전장 중앙 쪽 여백으로 이동합니다. 기존 Sprite와 발판, 대상 선택 영역, 이름표 그래픽·글꼴을 그대로 사용합니다. 수호체 소환으로 편성이 바뀌면 이름표 위치를 다시 계산합니다. 제품 커밋 `c8d822dc261351b384fcd4cd9b15227d7be71ecb`.

Unity 6000.6.5f1에서 겹침이 있던 초원 슬라임 편성을 열어 다른 참가자의 Sprite 사각형과 이름표 사각형이 분리되는 것을 확인했습니다. 같은 Battle Canvas를 1280×720과 1280×800으로 실제 렌더링해 이름표가 캐릭터에 가려지지 않는지 확인했습니다. 증거 `MotionResidualEvidence/Battle_16x9.png`, `Battle_16x10.png`.

## 실제 전투 SFX · PARTIAL

격리 설정의 BGM·Voice를 0으로 두고 Unity AudioRenderer에서 60fps 프레임별 실제 믹스 피크를 측정했습니다. 각 행동 120프레임입니다. VFX·피해·Sprite 샘플을 같은 표에 기록했습니다. BGM 권리 HOLD 및 제품 음원은 그대로 유지했습니다.

| 대표 행동 | 실제 피해 시점 | 실제 출력 |
|---|---|---|
| 투사 기본 공격 | 0.267초, Attack03 | 120프레임 모두 무음 |
| 투사 난도 | 0.267초, Skill03 | 첫 타격음 0.283초, 피크 0.441234 |
| 마도사 기본 공격 | 0.617초, 투사체 도달 | 120프레임 모두 무음 |
| 마도사 파이어볼 | 1.100초, 명중 | 시전 소리 시작 0.017초, 투사체 첫 표시 0.400초, 명중 믹스 1.100초, 피크 0.4339229 |

난도와 파이어볼은 기존 스킬 경로의 출력과 타격 시점이 각각 한 프레임 이내였습니다. 기본 공격은 기존 제품 경로에 SFX 호출 및 승인 기본 공격 큐 지정이 없어 무음이 재현됐습니다. 스킬 전용 음원의 기본 공격 재매핑이나 새 음원 제작 없이 미결로 기록했습니다. 미검사 직업·스킬 전체의 중복 여부와 청감 품질은 미검증입니다. 증거 `MotionResidualEvidence/SfxTiming.png`, `SfxSummary.json`, 행동별 원본 CSV, `MotionResidualVerified-Run.log`(종료 0).

## Unity Search · EDITOR_ONLY / REPRODUCED

기존 기준 검수와 이번 배치에서 `Start Indexing on Editor startup` 직후 같은 `ArgumentOutOfRangeException`이 재현됐습니다. 스택은 `UnityEditor.Search.SearchInit.IndexationOnStartup → SearchDatabase.GetDefaultSearchDatabase → EnumerateAll → List.get_Item`입니다. 기본 인덱스 후보를 열거하는 Editor 코드의 범위 오류까지 확인했습니다. 특정 인덱스 데이터 또는 패키지가 조건을 만든 근본 원인은 미확정입니다. 오류 이후에도 동일 배치에서 실제 Battle, 화면 캡처와 SFX CSV를 생성해 종료 0을 확인했습니다. 캐시 삭제와 프로젝트 초기화는 수행하지 않았습니다.

## 신규 슬롯 Chapter1~4 연속 완주 · NOT_VERIFIED

매 실행마다 별도의 감사 디렉터리에서 빈 슬롯 01을 사용했습니다. 마지막 배치는 슬롯 선택·캐릭터 생성 UI를 거쳐 신규 저장을 만들고 같은 슬롯으로 진행했습니다. 시작 이야기 건너뛰기는 격리 설정에서 사용했습니다. 가상 입력과 기존 길 안내 이동을 사용했고 저장 진척·전투 수치를 주입하지 않았습니다.

Main01 주민 대표와 남문 경비 대화로 Main01을 완료했습니다. 실제 남문 트리거로 Field_01에 들어가 조사 구역 진입과 몬스터 접촉으로 Main02 지정 조우 `field01_main02_investigation_encounter`에 진입했습니다. 기본 공격 위주 재시도에서는 패배했습니다. 최종 시도에서는 실제 스킬 메뉴와 대상 선택으로 승리했고, 플레이어 Attack 표시와 승리 버튼을 통한 Field_01 복귀를 확인했습니다. 마지막 목표는 `field01_main02_tracks`입니다. Main02 완료 및 Chapter1~4 연속 완주를 판정할 근거는 확보하지 못했습니다.

증거 `MotionResidualEvidence/FreshSlot.txt`, `FreshSlot_Field01_Attack.png`, `MotionResidualFreshTactical.log`. 개인 저장 슬롯은 사용하지 않았습니다. 물리 입력 장치는 검증 범위에 포함하지 않았습니다.

## 기록과 통합 상태

- 16:9 PNG SHA-256 `abd666dc27ce6aad340ebf14aa08d58ee144ae4a567e33d699ee6ee3b292c359`
- 16:10 PNG SHA-256 `6e7cb6981e5ed1bd6ae35a11b82aa8b6572b2ca44f6b8e7ae820e0c5b2a6dde3`
- SFX 타이밍 그래프 SHA-256 `3cbf8a9fd119293b332e0efcc07e562adec637d2515bd349540bc94953f80ad1`
- 실행 검증의 바이너리·로그는 격리 작업트리의 로컬 증거입니다. 바울 대표 통합 확인 대기. 제품 브랜치 `LOCAL_COMMITTED / REMOTE_NOT_PUSHED`.
