# 전투 세로 배치 및 잔여 검수

Issue #135의 `c8d822dc`, `4b38bfb9` 이후 작업입니다. 제품 수정 `aa0714fc86f53aee9e4e456c25cf1afea62b3e51`은 기존 격리 브랜치에서 커밋했습니다.

## 전투 배치 · 표본 PASS

전열·후열 표시는 각 열 상단에 유지합니다. 한 열의 슬롯이 많으면 세로 공간을 나누고 스프라이트를 비례 축소합니다. 이름표는 모든 슬롯에서 캐릭터 바로 아래 중앙으로 고정했습니다. HP HUD가 확장되면 전장 상단과 열 표시가 가려지지 않도록 공간을 다시 계산합니다. 기존 이름표·글꼴·체력 HUD 그래픽, 전열 판정, 공격·대상 선택 규칙을 유지했습니다.

Unity 6000.6.5f1 실제 Battle에서 아군 세 명을 같은 전열에 놓은 3대3, 휠체어 사수, 대형 보스 설빙의 폭군을 검증했습니다. 동일 Battle의 늑대·여우는 각각 기존 펫 공격 연출에서 확인했습니다. 펫 둘이 동시에 상주하는 연출은 현행 게임 규칙에 없습니다. 정상 배치에서 참가자 이름표가 다른 참가자의 Sprite 및 이름표 사각형과 겹치지 않는지 검사했습니다. 1280×720과 1280×800 실제 렌더 캡처에서 열 머리글과 이름표를 확인했습니다. 펫 화면은 기존 공격 시작 문구가 HUD 경계에 닿는 모습도 기록했습니다. 이름표 수정 범위는 승인 전투 연출의 문구 배치까지 확장하지 않았습니다.

## 기본 공격 SFX · 제작 명세 확정 / 음원 미확보

기존 승인 음원과 기본 공격 Presenter 경로를 대조했습니다. 기본 공격에 지정된 승인 큐가 없었습니다. 기존 스킬 SFX와 BGM 권리 HOLD를 유지했습니다. [직업별 필수 음원, 파일 규격, 타격 연결, 검수 기준](PlayerBasicAttackSfx_Spec_20261230.md)을 기록했습니다. 기본 공격의 실제 청감 동기는 음원이 적용되기 전까지 미검증입니다.

## 검증 증거

격리 작업트리 `BattleFormationEvidence/`에 `MaxParty_{16x9,16x10}.png`, `LargeBoss_{16x9,16x10}.png`, `Pet_{wolf,fox}_{16x9,16x10}.png`, `Layout.txt`, `SearchStartupProof.txt`를 보관했습니다. 승인 원화 및 이전 통과 50종 전수 검증은 이번 작업 범위에서 제외했습니다.

## Chapter1~4 연속 완주 · Main03까지 / Main39 미검증

이전 Main02 승리 슬롯을 바이트 복제하여 제품의 슬롯 이어하기로 들어갔습니다. 처음부터 진행하거나 완료한 Main01을 재검사하지 않았습니다. 같은 진행 계보에서 Main02 흔적 조사, Main03 태온 만남·대화, 지정 전투 승리와 현장 복귀, 전투 후 대화와 마지막 단서를 완료했습니다. 월드 이동은 물리 충돌을 거치는 기존 길 안내를 사용했고 NPC 상호작용에는 가상 입력, 전투에는 실제 명령·대상 UI를 사용했습니다. 저장 진척이나 전투 수치를 주입하지 않았습니다.

현재 보존 슬롯은 `BattleFormationEvidence/Main03AfterBattleDirectory.txt`가 가리키며 Main04 미엘 첫 대화 직전입니다. 검증 슬롯 SHA-256 `ebdc12a0cda6224e6c70e5fd89f8d904eece19827c6860e83fd598b33f458db8`. `Main02Continuation.txt`, `Main03Continuation.txt`, `Main03AfterBattle.txt`와 Battle 캡처를 남겼습니다. Main04 이후 Main39까지의 진행·회귀는 아직 검증하지 못했습니다.

## Search 예외 · 격리 Editor 해결

설치된 6000.6.5f1 Editor의 QuickSearchModule을 조사했습니다. 기본 인덱스가 없는 상태로 Play Mode 진입을 예약하면 초기화가 기본 인덱스 생성을 건너뜁니다. 이어 SearchDatabase 열거가 빈 목록의 첫 요소에 접근해 범위 예외가 납니다. 예외 스택과 해당 분기의 설치본 구현을 대조했습니다.

격리 프로젝트에서만 자동 시작 인덱싱을 잠시 끄고 검증을 이어갔습니다. 이후 자동 인덱싱을 다시 켠 정상 Editor 시작에서 Unity가 로컬 `UserSettings/Search.index`를 생성하도록 했습니다. 기본 인덱스 생성 검사가 종료 0이었고, 같은 설정을 그대로 둔 후속 Main03 Play Mode 배치도 예외 재현 없이 종료 0이었습니다. 원본 프로젝트 설정, 캐시와 사용자 데이터는 보호했습니다. 영향은 배치 Editor의 초기화 순서에서 확인됐으며 제품 전투·퀘스트 실행에는 영향이 관찰되지 않았습니다. 제품 빌드는 이 검증의 대상에서 제외했습니다.

## 실행 증거 해시

| 파일 | SHA-256 |
|---|---|
| MaxParty_16x9.png | `c401c4a96b9a816f9694f50b84be0cabbc97f9185535f2ae30076e15ae1fd264` |
| MaxParty_16x10.png | `e0ccae1b2eabb9614de2a3697fdc4a86aa6eb77c1cb00813145e7b2ac15421c5` |
| LargeBoss_16x9.png | `217dd43df03d5f710fa9d1afddbaf01b865fd07263c8211b976f7444e3c7adf0` |
| LargeBoss_16x10.png | `efde0f503ba2a6c5e7707ee0ea2d3d96297529fb5b5ef15b2bfb4bbfcdc57880` |
| Pet_wolf_16x9.png | `cadc3214ef5974f882da9c84e3611d3ea72397e351d64d35f8fc54f05f237ad6` |
| Pet_fox_16x10.png | `8af166a21cb0e068c3ff77f79d9859f8d46424eea59bc3ca495594363f7de1e3` |

제품 상태 `LOCAL_COMMITTED / REMOTE_NOT_PUSHED`. 바울 대표 통합 확인 대기입니다.
