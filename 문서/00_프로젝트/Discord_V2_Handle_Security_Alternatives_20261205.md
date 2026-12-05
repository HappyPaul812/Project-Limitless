# Discord V2 Worker HANDLE 보호 구조 비교

기준 커밋 `ed848acb`. 운영 Scheduler 결과 109는 자체 프로세스 HANDLE 레코드 하나의 객체 주소가 0인 분기에 해당합니다. 동일 인스턴스 종료 이벤트는 없었습니다. 비상승 격리에서는 프로세스·스레드·토큰 모두 같은 조건을 실측했습니다. 운영 Worker의 정확한 Windows 내부 조건은 미확정입니다.

현재 계약은 Supervisor 및 Probe의 프로세스·스레드·토큰과 Job을 확인합니다. 외부 프로세스의 위험 권한 HANDLE은 거부하고 Job은 외부 권한 0 HANDLE도 거부합니다. 기존 외부 HANDLE은 객체 DACL을 좁혀도 회수되지 않습니다. 기존 초기 검사, 보호 변경 후 검사, Probe 재개 전, 실행 중 반복, 종료 확인 직전 검사의 경계를 비교 기준으로 삼습니다. 운영 검증 대상의 식별·범위가 불명확하면 HOLD합니다.

| 대안 | 계약 충족 여부 | 구현 난이도와 변경 범위 | 추가 권한 | 검증 가능성 |
|---|---|---|---|---|
| 공식 Win32 API로 대체 | CompareObjectHandles는 보유한 두 HANDLE의 동일성만 확인합니다. 전체 외부 HANDLE 열거, 접근 불가 출처, 원본 권한과 외부 Job 보유 여부까지 보장하는 공식 조합은 확인하지 못했습니다. | 자체 확인만 적용하면 Supervisor 한 제품으로 작습니다. 계약 전체 대체는 미설계입니다. | 자체 비교는 객체별 추가 권한이 필요 없습니다. 외부 복제는 원본/대상 프로세스 접근이 필요할 수 있고, 권한 확대를 해도 전체 접근을 보장할 근거는 없습니다. | 동일·상이 객체 비교 실측 재사용. 접근 거부 외부 프로세스에서 위험 HANDLE의 부재는 입증 불가. |
| 신뢰된 별도 검증 주체 | 기존 정책 전체를 독립 주체가 완전하고 최신인 증거로 확인할 수 있을 때만 후보입니다. 기존 내부 스냅샷 기반은 완전성과 OS 지원 보장이 남습니다. 검사 주체가 Job HANDLE을 가지는 순간도 현재 계약상 외부 보유입니다. | 높음. Supervisor와 별도 검증 구성요소, 실행 전 승인·중단 연결과 관측 위변조 방지가 필요합니다. Probe/DeploymentAdmin 변경 필요 여부는 설계 확정 전 미정입니다. | Worker 추가 권한은 없어야 합니다. 검증 주체에는 별도 신뢰 경계 및 충분한 관측 권한이 필요합니다. Worker 권한 승격은 제외합니다. | 대상과 Trial·인스턴스 결합, 초기/반복 검사, 늦거나 누락된 판정·재사용·관측 불가 시 HOLD, Job 핸들 수명 비개입을 각각 입증해야 합니다. 현재 NoIpc 계약에서 승인된 전달 경계가 없습니다. |
| 획득 예방 중심 격리 | 초기 보안 설명자, 비상속 HANDLE, 명시적 상속 목록, Job 보호는 발생 가능성을 낮춥니다. 기존/생성자 HANDLE과 토큰·Job의 모든 생성·복제를 차단했다는 증거는 아닙니다. 공식 ObRegisterCallbacks 범위는 프로세스·스레드·데스크톱입니다. | 매우 높음. 신뢰된 생성·실행 주체와 Supervisor 변경, 선택에 따라 시스템 배포 또는 새 격리 환경이 필요합니다. | Worker 권한은 그대로 둘 수 있습니다. 커널 콜백 경로에는 별도 신뢰된 드라이버 운영이 필요합니다. | 상속·복제·기존 보유·권한 0 Job과 생성부터 종료까지 검증 필요. 현 구성의 격리 증거만으로 동등성 입증 불가. |

공식 자료
- [CompareObjectHandles](https://learn.microsoft.com/en-us/windows/win32/api/handleapi/nf-handleapi-compareobjecthandles), [HANDLE 상속과 복제](https://learn.microsoft.com/en-us/windows/win32/sysinfo/handle-inheritance)
- [Job Objects와 마지막 HANDLE 수명](https://learn.microsoft.com/en-us/windows/win32/procthread/job-objects), [ObRegisterCallbacks 대상 범위](https://learn.microsoft.com/en-us/windows-hardware/drivers/ddi/wdm/ns-wdm-_ob_operation_registration)
- [NtQuerySystemInformation의 내부 계약](https://learn.microsoft.com/en-us/windows/win32/api/winternl/nf-winternl-ntquerysysteminformation)

## 결론

동등성을 입증한 변경안이 없어 기존 109 HOLD와 외부 검사 유지가 권장됩니다. 후속 설계 우선순위가 필요하다면 두 번째 대안에서 **관측 완전성 및 현재 NoIpc 계약과 양립 가능한 전달 경계가 존재하는지** 먼저 판단합니다. 정책 적용 위치만 바꿀 수 있다면 기존 보호 정의를 가장 많이 재사용할 수 있지만, 이 두 선결 조건이 증명되기 전에는 채택 가능한 변경안이 아닙니다.

관리자 1.5초 보완 및 모의 3 PASS 유지. 운영 ACL·Task·제품은 변경하지 않았고, 동일 시험·NativeAOT 빌드·서명·F 실행은 하지 않았습니다. NO_GO / MANUAL / EXECUTION_HOLD.
