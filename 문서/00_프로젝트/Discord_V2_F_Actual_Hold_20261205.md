# Discord V2 보호 전환 및 실제 F HOLD · 2026-12-05

근거는 바울 대표의 관리자 콘솔입니다. 제품 e2fa2fbc, 보호 서명 38e94adc, 실행 패키지 75464a9b.

## 확인된 작업

신규 TrialId 787da7dae3c94bcd85747031b2ddc3b4. 보호 Trial 입력 발급, 읽기 전용 Review, 두 서명 제품과 신규 Trial의 보호 전환 완료, 새 시작 승인 발급·설치 PASS. Trial 및 신뢰는 2026-12-05 01:13:50.4584252 UTC, 복구와 시작 승인은 01:03:50.4584252 UTC 만료. 시작 의도는 기록됐습니다. 이전 소비 및 신규 소비·증거를 보존합니다.

## F 결과와 복귀

F 한 번 시도, Supervisor 관리자 컨트롤러 exit 70. PRIMARY_RUN과 RECOVERY_DISABLE 모두 InvalidOperationException HRESULT 0x80131509입니다. COM Run 호출 표식과 반환 표식이 없고 인스턴스/생성/최종 증거도 없습니다. SchedulerLastTaskResult 267011은 0x00041303 SCHED_S_TASK_HAS_NOT_RUN입니다. 관리자 시작 컨트롤러는 실행됐고, Task가 시작한 Worker Supervisor의 종료 코드, Probe 125, Job drain은 확인되지 않았습니다.

독립 비활성 복귀 F_TASK_AND_WORKER_DISABLED_READBACK_NO_START, WorkerDisabled=true, Task.Disabled=true, 인스턴스 0, 잔류 제품 및 경로 미확인 프로세스 0. 마지막 기본 Inspect에서 ProtectedActionMatch=false는 기본 비교가 현재 SHA를 사용한 결과이며 원래 Task 인자 변경 증거가 아닙니다. 복구 옵션을 사용한 앞선 Review·발급 사전 확인은 통과했습니다. 재시도 금지.

## 원인 범위

원인은 UNKNOWN입니다. 소스상 Run은 TaskMutationBoundary 검사 후에만 START_COM_RUN_CALL을 출력합니다. Run 및 안전 비활성의 공통 구간은 Task 조회 및 등록 지문 검증입니다. 예외 코드 0x80131509는 InvalidOperationException의 일반 코드이며 COM Run 반환값을 뜻하지 않습니다. 예를 들어 Scheduler XML Settings.Enabled 기본 true 생략 형태가 입력되면 현재 필수 노드 검사에서 두 구간 모두 실패할 수 있습니다. 실제 활성 직후 XML은 채집되지 않아 원인으로 확정할 수 없습니다. 운영 Task 활성화·시험 반복 없이 별도 격리에서 공통 경계와 구체적 실패 태그를 확인하는 것이 다음 작업입니다.

- [Microsoft Scheduler 결과 코드](https://learn.microsoft.com/en-us/windows/win32/taskschd/task-scheduler-error-and-success-constants)
- [Microsoft Scheduler 전체 XML 스키마](https://learn.microsoft.com/en-us/windows/win32/taskschd/task-scheduler-schema)

추가 제품 빌드·서명·보호 교체·재발급·F 재시도 없음. Probe·기존 Task·Worker 권한·봇·아트 감시·OnBoot·Unity·Save 보호. Unity 확인 사항 없음. NO_GO / MANUAL / EXECUTION_HOLD 및 FAKE_ONLY / NoAi / NoIpc 유지.
