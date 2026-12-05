# Discord V2 최종 마감 및 후임 인계 · 2026-12-05

기준 6ed96ed3. Discord 전용 개발 브랜치 codex/discord-v2-f-diagnostics-20261205. 원격 복구 대상 backup/2026-12-05-discord-v2-b2-hold. 기존 소스와 문서 커밋은 한 로컬 브랜치에 통합되어 있으며 마감 전 로컬과 실제 원격 기준 SHA가 일치했습니다.

## 판정 및 실측

B2 F HOLD. 격리 실측에서 호출별 난수의 action 명령줄 노출을 확인했습니다. 이벤트 129의 action PID와 이벤트 200·201의 인스턴스 GUID 사이 독립 상관 키가 관측되지 않았습니다. CandidateLink=false. 실행 귀속과 B2 전체 실행 경로는 미검증입니다. 운영 F는 실행하지 않았습니다.

마감 읽기 전용 조회에서 전용 Worker 계정은 비활성, Supervisor·Probe·DeploymentAdmin 프로세스는 이름 기준 0개였습니다. 운영 Task COM 조회는 0x80070005로 거부되어 비활성·유휴 상태와 인스턴스 수의 신규 확인은 미결입니다. 기존 기록을 오늘 마감 시점의 조회 결과로 대체하지 않습니다.

## 미게시 Issue #66 보고 원본

B2 사전 정책·서명 증거 발급 및 보호 설치·단발 원장 결합·실행 귀속과 사후 판정의 검증 코드를 보존했습니다. 실제 Worker 귀속은 미입증이며 B2 COM Run 이전 HOLD입니다. 제품 최종 후보·SHA·F 명령 미발급. 기존 A·B, 운영 ACL, 승인 원장 및 실패 증거를 보존합니다. Issue #66 댓글은 미게시입니다. 이전 자동 검토가 대상을 PR로 해석해 거부한 호출은 반복하지 않았습니다.

## 다음 세션 재개 지시문

최신 로컬 인계 및 전용 복구 브랜치를 확인하고 NO_GO / MANUAL / EXECUTION_HOLD에서 재개하세요. 먼저 상승 관리자 읽기 전용 Task 조회로 Enabled=false, State=1, Instances=0을 확인하세요. 실제 action 프로세스 귀속을 독립적으로 검증할 수 있는 관측 경계가 확보된 경우에만 B2 검증을 이어가세요. 기존 난수 및 ETW 시험, 기존 PASS를 반복하지 마세요. 관측 경계가 확보되지 않으면 HOLD를 유지하고 대표의 별도 설계 결정을 받으세요. 제품 빌드·서명·교체·F 실행은 이번 최종 마감 범위 밖입니다. 실제 AI·IPC 금지, main 변경 금지.

상승 관리자 PowerShell 읽기 전용 확인

```powershell
$ErrorActionPreference = 'Stop'
$service = New-Object -ComObject 'Schedule.Service'
$service.Connect()
$task = $service.GetFolder('\').GetTask('LIMITLESS-V2-FAKE-ONLY')
[pscustomobject]@{ TaskDisabled = !$task.Enabled; State = [int]$task.State; Instances = $task.GetInstances(0).Count } | ConvertTo-Json -Compress
```
