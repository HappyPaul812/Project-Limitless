# Discord V2 신규 TrialId 호환성 · 2026-12-05

## 제품 계약

- Supervisor 관리자 시작과 Worker 진입, DeploymentAdmin 시작 sidecar 설치 경계에 신규 Trial 시작 처리를 추가했습니다. 신규 ID는 서명된 실행 창과 RSA-PSS 복구 V2 계약을 함께 검사합니다. 기존 초기 배포와 등록의 고정 ID 경계를 유지합니다.
- 복구 V2는 새 Trial ID·SHA, 실제 Worker SID, 제품 SHA, 기존 Task의 Trial ID·실행 인자 SHA·fingerprint를 결합합니다. Worker는 기존 SHA로 호출된 경우에만 이 복구 경로를 사용합니다. 새 승인과 증거에 새 TrialId를 사용하고, 기존 파일명 및 단발 원장 경계를 유지합니다.
- Probe는 런타임에서 TrialId, 계약 파일, 시작 sidecar를 읽지 않습니다. 보존 빌드 입력의 Probe 소스는 고정 보호 경로, 인자 없음, Worker 신원 및 Job 소속을 확인합니다. Probe 소스 변경 및 빌드가 필요하지 않습니다.
- 서명 완료된 e5e15205 Supervisor를 보존했습니다. 신규 호환성 소스는 ba815388786fecc6580aaf20a4d06e9d06f8992d입니다.

## 격리 검증

신규 Trial 경계 10 PASS. 서명 정상, 이전 Trial·승인 재사용 거부, 서명 변조·만료·ID 및 Worker 불일치·이미지 및 승인 변조·Task fingerprint 변조 거부를 확인했습니다. 관리자 시작, Worker 진입 정책·영수증 연결, 모의 Job의 Probe 종료 125·drain 및 Task 비활성 복귀를 확인했습니다. 실패 시 최초 오류와 시작 의도를 보존하고 재시도가 차단됨을 확인했습니다. Supervisor 및 DeploymentAdmin 관리형 컴파일 0 경고·0 오류, PowerShell 발급 스크립트 구문·어댑터 컴파일·파일명 대조 PASS입니다. 실제 Windows COM, 계정, Worker·Probe 프로세스, 보호 파일 이동은 실행하지 않았습니다.

## 관리자 읽기 전용 상태 확인

대표 관리자 콘솔에서 WorkerDisabled=true, TaskDisabled=true, Instances=0, RemainingProductProcesses=0을 확인했습니다. 이전 시작 승인 파일은 대기 경로 3개, 설치 경로 3개입니다. StartApprovalConsumptionPresent=true, StartIntentPresent=true이고 서명 만료 오프셋은 00:00:00입니다. 조회는 파일 존재 여부를 확인했습니다. 운영 제품 교체, 승인 갱신, 실행은 없었습니다.

보호 전환에서는 이 여섯 파일과 기존 소모 원장·시작 의도를 보존하고, 신규 TrialId 전용 파일을 별도 경로에 생성해야 합니다. 기존 승인 파일을 비워야 하는 레거시 사전 조건을 새 경로에 그대로 적용하면 현재 상태에서 실패합니다. 전환 검증에서는 기존 파일이 남은 상태에서 새 파일만 허용하고, 신규 경로의 충돌이나 부분 적용이 활성 Trial 승격을 차단하는지 확인해야 합니다.

## 전체 전환 미결

기존 보호 전환 저장소의 Trial 문서 허용 경계와 해시 체인, 기존 Task 복구 읽기 도구는 여전히 이전 TrialId와 V1을 기준으로 합니다. 보호 교체와 새 head 커밋, V2 복구 조회 및 실제 발급의 통합 격리 검증이 필요합니다. 새 Supervisor 및 DeploymentAdmin NativeAOT 빌드는 전체 게이트 통과 후 실행합니다. 보호 교체·서명·승인 발급·F 명령은 통합 게이트가 완료될 때 확정합니다.

기존 Trial 상태 및 소비 기록은 아래 읽기 전용 명령으로 확인할 수 있습니다. 보호 항목의 존재 여부와 Task·Worker 상태를 출력합니다.

~~~powershell
& 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File 'F:\study\codex\Project-Limitless\Temp\DV2ExistingTask20261128\Read-FailedStartSidecarState.ps1'
~~~

기존 Task·Worker, 소비 의도·승인 원장·실패 증거, 기존 봇·아트 감시·OnBoot·Unity·Save 보호. 배치 토큰 재시험 없음. Unity 확인 사항 없음. FAKE_ONLY / NoAi / NoIpc, NO_GO / MANUAL / EXECUTION_HOLD. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
