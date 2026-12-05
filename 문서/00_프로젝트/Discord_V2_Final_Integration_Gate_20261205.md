# Discord V2 운영 전환 통합 게이트 · 2026-12-05

기준 0c0be633. 이번 소스 e2fa2fbcceb725698cf6cba6e555d11dd8391a3e.

## 관리자 전환 및 복구

운영 관리자 진입점 Invoke-ProductionTrialRotation.ps1에 Review, Apply, Restore를 연결했습니다. 승인된 호스트와 토큰, 소스 핀, 보호된 전환·Trial·복구 입력, 서명 제품 두 종을 확인합니다. 독립 Scheduler COM 읽기에서 기존 Task fingerprint·실행 인자·비활성·SID와 잔류 프로세스를 대조합니다. 전환 전후 및 별도 복구 전에 상태를 읽습니다. 복구는 현재 Trial 파일 유실 상태에서도 기존 Task를 관측합니다.

재개 시 보호 저널의 원본 서명과 이전 head claim을 검증하고 배타적 HANDLE을 확보합니다. 완료된 시도는 복구를 거부합니다. 서명 의도의 유효시간이 지나면 신규 적용은 거부하며, 기존 미완료 저널 판독과 복구는 별도 승인 후 허용합니다. 실제 교체 및 복귀는 이번 세션에서 호출하지 않았습니다.

## 통합 검증

신규 완료 head → 발급 전 판독 → DeploymentAdmin 승인 검증 및 별도 단발 원장 → 관리자 시작/Worker 계약 → 모의 Probe 125·Job drain·Task 비활성 복귀 일관성 1 PASS. 현재 시작 의도, 이전 소비 보존 및 동일 승인 재사용 거부를 확인했습니다. 기간 만료 후 읽기 전용 복구와 재승격 차단 표적 1 PASS. 관리형 컴파일 0 오류·0 경고, PowerShell 구문 및 보호 어댑터 컴파일 PASS. 실제 Scheduler 실행과 제품 프로세스는 시험하지 않았습니다.

F 래퍼와 보관 Evidence 점검, 실패 복귀는 실제 이전 관리자 조회에서 검증한 Temp의 핀된 스크립트를 사용하도록 연결했습니다. 작업트리의 바이너리 미포함 상대경로로는 입장하지 않습니다.

## 상승 관리자 격리 시험

~~~powershell
& 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File 'F:\study\codex\Project-Limitless\.discord-f-work\Tools\DiscordV2\TrialRotation\Test-TrialRotationWindows.ps1' -ElevatedAcl
~~~

정상 전환, 신규 Trial 배치 실패 복귀, 저장소를 다시 연 복구, Worker 쓰기 ACE 변조 거부를 Admin/SYSTEM·합성 Worker SID ACL로 검증하는 한 명령입니다. .qa 밖을 쓰지 않습니다. 비상승 Codex 세션에서는 HOLD_SIGNER_TOKEN, 실제 관리자 결과 대기. 기존 성공 시험 반복 없음.

## 출시 조건

상승 격리 검증 결과 및 실제 서명 후보 전달·Trial 입력 발급 명령 패키지 검증이 남아 있습니다. 추가 NativeAOT 후보·서명·운영 교체·시한부 승인·F·AI 실행 0. Probe 및 기존 서명 Supervisor, Task·Worker 권한, 승인·원장·증거 보존. Unity 확인 사항 없음. FAKE_ONLY / NoAi / NoIpc, NO_GO / MANUAL / EXECUTION_HOLD. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
