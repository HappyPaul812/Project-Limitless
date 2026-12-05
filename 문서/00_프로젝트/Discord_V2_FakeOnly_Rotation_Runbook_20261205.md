# Discord V2 보호 제품 전환 및 FAKE_ONLY 단발 실행

서명 제품 e2fa2fbc, 서명 증거 38e94adc. 운영 PowerShell 패키지 75464a9bc91d3af334da9d82daa6d1f665135527.

## 명령 및 승인

상승 관리자 Windows PowerShell에서 아래 명령을 실행할 수 있습니다. 네 단계는 대표의 실제 승인을 받은 후 각 입력을 제출합니다. 명령 시작만으로 작업 승인이나 실행 권한을 부여하지 않습니다. 충분한 시간이 확보된 직후 시행합니다.

~~~powershell
& 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File 'F:\study\codex\Project-Limitless\.discord-f-work\Tools\DiscordV2\TrialRotation\Invoke-FakeOnlyRotationSequence.ps1'
~~~

먼저 전용 Worker의 격리 신뢰 가정 검토 근거를 32~2000자로 입력합니다. 검토한 사실만 입력하며 비밀값은 입력하지 않습니다. 다음 입력은 프롬프트에 표시되는 순서입니다.

| 입력 문구 | 별도 승인 범위 |
| --- | --- |
| ISSUE-PROTECTED-TRIAL-INPUTS | 신규 Trial·신뢰·V2 복구·서명 전환 계획을 보호 입력 위치에 발급 |
| APPLY-PROTECTED-TRIAL-ROTATION | 읽기 전용 Review PASS 후 서명된 Supervisor 및 DeploymentAdmin과 활성 Trial 보호 교체 |
| ISSUE-V2-OPERATION-SIDECARS | 완료 표식 검증 후 신규 Trial의 시한부 시작 승인 발급 |
| START-ONE-FAKE-ONLY | 기존 Worker·Task를 사용하여 FAKE_ONLY 단발 시작 및 비활성 복귀 |

패키지가 신규 TrialId를 생성하고 출력합니다. 보호 전환·실행 게이트를 통과하지 못하면 후속 발급이나 시작을 진행하지 않습니다. HOLD 후 명령을 다시 실행하지 말고 TrialId를 포함한 전체 출력을 보존합니다.

## 검증과 실행 상태

신규 입력 표적에서 Trial·V2 복구·전환 계획 SHA, UTC 5분 복구/전환 및 15분 Trial, 서명, 발급 순서와 소비 ID 재사용 거부를 확인했습니다. 실행 순서 모의 검증에서 Review·Apply 및 발급 구분, Apply 실패 시 중단, F 단발 실패 시 최종 Inspect를 확인했습니다. PowerShell 구문, 소스 핀, 보호 쓰기 어댑터 컴파일 PASS. 기존 성공 시험 재실행 없음.

실제 성공은 Supervisor COM Run 호출과 HRESULT·인스턴스 반환 진단, 관리자 종료 0, Task Scheduler Supervisor 종료 0, 최종 Evidence로 입증되는 Probe 125와 Job drain, 잔류·경로 미확인 프로세스 0, Worker 및 Task 비활성 일치가 필요합니다. 성공·실패 모두 최종 Inspect를 출력합니다. 기존 실패 원인은 UNKNOWN으로 유지합니다.

기존 서명 제품만 사용. Probe 변경, 제품 재빌드·재서명, Task 재등록, Worker 권한 재부여, 이전 승인 소비 재사용 없음. 실제 운영 교체·새 승인 발급·F 실행은 아직 미실시. Discord 봇·아트 감시·OnBoot·Unity·Save 보호. FAKE_ONLY / NoAi / NoIpc 및 NO_GO / MANUAL / EXECUTION_HOLD 유지. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
