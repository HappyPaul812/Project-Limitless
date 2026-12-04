# Discord V2 F 보호 서명 준비 및 신규 TrialId 호환성 · 2026-12-05

## 관리자 실행 결과 · 서명 PASS

바울 대표 관리자 콘솔에서 e5e15205 Supervisor 보호 복사·SHA-256 서명 1회와 SignTool 검증 PASS를 확인했습니다. Attempted=true, Status=PASS, 타임스탬프 없음, RECOVERY_SUPERVISOR_SIGNED_VERIFIED. 서명 SHA-256은 2a3845fbbaece4c74fb29019645aaefe356b2ed9a7644765a4d2f29cff5df08a입니다. 보호 Manifest는 C:\ProgramData\LimitlessDiscordV2SupervisorFSigning20261205\ProductSigningManifest.json에 생성됐습니다. 현재 세션에서 Manifest 직접 읽기는 보호 ACL에 의해 거부되어 관리자 출력으로 확인했습니다.

## 초기 서명 준비와 비관리자 시도

후보 소스 e5e152052ad87834665e7624ca34567079d29547, 미서명 SHA-256 8c4f4a1b7db9886267249577f669a1ddb240fbcfaaf39ff1e21ba1cda98aec7c, 7894016 bytes. 기존 보호 작업공간 어댑터와 SignTool·인증서·서명 후 검증 절차를 재사용했습니다. 이전 보호 서명 작업공간을 보존하고 신규 경로 C:\ProgramData\LimitlessDiscordV2SupervisorFSigning20261205를 사용합니다. 후보·매니페스트·어댑터 해시를 기계적으로 결합했고, PowerShell 구문 및 보호 어댑터 컴파일을 통과했습니다. 관리자 토큰이 필요한 최초 관문 HOLD_SIGNER_TOKEN에서 멈췄습니다. 보호 복사와 실제 서명 호출 0회입니다.

승인된 windows 계정의 상승 PowerShell에서 다음 명령을 실행하고 프롬프트에 SIGN-F-DIAGNOSTICS-SUPERVISOR를 입력합니다. 보호 복사·단발 서명 뒤 SignTool과 Authenticode, 인증서, 보호 Manifest readback을 검사합니다. 성공 표식은 RECOVERY_SUPERVISOR_SIGNED_VERIFIED입니다. SignTool 호출 후 오류가 나면 결과와 보호 증거를 보존합니다.

~~~powershell
& 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File 'F:\study\codex\Project-Limitless\.discord-f-work\.qa\FSigning20261205\Signing\Invoke-FDiagnosticsSupervisorSigning.ps1'
~~~

## 관리자 읽기 전용 상태 확인

~~~powershell
& 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File 'F:\study\codex\Project-Limitless\.discord-f-work\Tools\DiscordV2\RecoverySource20261128\DV2Fix20261128\TaskPrep\Invoke-V2TaskPrepared.ps1' -Mode Inspect
~~~

## 새 TrialId 전환 차단점

- e5e15205의 관리자 진입(AdminWindows), Worker 실행 진입(ReleaseAdmission), 공통 실행 정책(NativeTrialPolicy)이 고정 CandidateTrialId를 요구합니다.
- 기존 DeploymentAdmin의 InstallOperationSidecars는 SIDECAR_TRIAL_ID에서 같은 ID를 먼저 요구합니다. 승인 파일의 서명 검사와 소비·복사보다 앞서는 조건입니다.
- 기존 서명 복구 계약은 Task fingerprint와 기존 실행 인자의 계약 SHA를 현재 계약에 연결합니다. 위의 고정 ID 진입 조건은 별도로 적용됩니다. 새 보호 파일과 새 서명 입력만으로 신규 TrialId를 통과할 수 없습니다.
- 새 TrialId를 유지하려면 Supervisor 변경 후보의 새 빌드·서명 승인과, DeploymentAdmin 재사용 조건을 충족할 별도 보호 승인 설치 경계의 범위 승인이 필요합니다. 고정 TrialId를 유지하는 방식은 신규 TrialId 요구 변경이 필요합니다. 어느 쪽도 현재 승인 범위에서 실행 가능하다고 판정하지 않았습니다.
- 전환 구현·전환 검증·보호 교체·시한부 승인 발급·F 실행은 미완료입니다. 11월 28일 실패 원인 UNKNOWN. 기존 소비·시작 의도·원장·증거, Task 및 Worker, 기존 Probe·DeploymentAdmin, Discord 봇·아트 감시·OnBoot·Unity·Save 보호. 기존 성공 시험 및 배치 로그온 재실행 0. FAKE_ONLY / NoAi / NoIpc 및 NO_GO / MANUAL / EXECUTION_HOLD 유지.
