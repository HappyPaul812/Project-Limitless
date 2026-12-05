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

## 독립 검증 주체 타당성 · 11015778 후속

기존 계약의 단위는 프로세스·스레드·토큰에 부여된 외부 위험 권한과 Job의 외부 참조 전체입니다. 신뢰 주체를 별도로 두면 Worker 권한을 올리지 않고 관측자를 분리할 수 있습니다. 그러나 공개 API로 접근 불가능한 출처까지 포함하는 완전한 관측은 입증되지 않았습니다. DuplicateHandle에는 원본 프로세스의 PROCESS_DUP_HANDLE과 유효한 원본 핸들 값이 필요합니다. 권한 거부·열거 누락·객체 미식별을 0건으로 해석할 수 없습니다. 내부 시스템 스냅샷은 검증 주체를 변경해도 누락 없는 지원 계약으로 바뀌지 않습니다. [DuplicateHandle](https://learn.microsoft.com/en-us/windows/win32/api/handleapi/nf-handleapi-duplicatehandle), [NtQuerySystemInformation](https://learn.microsoft.com/en-us/windows/win32/api/winternl/nf-winternl-ntquerysysteminformation)

검증용 주체가 Job을 복제하거나 열면 자기 자신이 외부 참조가 됩니다. 권한 0도 마지막 HANDLE 종료를 지연시킬 수 있으므로 허용할 수 없습니다. Job을 보유하지 않는 관측 방식이 전제입니다. 현재 JobMonitor는 Probe 재개 전·실행 중 주기적·종료 확인 직전 검증을 수행합니다. 독립 주체의 단발 승인에는 조회와 실행 사이의 추가 시간 간격이 생기며, 짧은 유효 기간이나 서명만으로 그 사이의 HANDLE 상태 변동을 증명할 수 없습니다. [Job Objects](https://learn.microsoft.com/en-us/windows/win32/procthread/job-objects)

기존 보호 구조에서 재사용할 수 있는 것은 Trial 계약·승인 식별자, 인스턴스 영수증, CREATE_NEW·보호 ACL·해시·서명, 소비 원장의 단발성입니다. 시작 전 검사에는 아직 인스턴스 GUID가 없으므로 계약 SHA와 미리 발급된 실행별 난수에 묶고, 반환 후 판정은 동일 실행의 보호 인스턴스 영수증에 연결해야 합니다. 별도 서명자가 단계, 관측 시각, 만료, 단조 순번, 관측 완전성, 판정 및 대상 수명 식별을 서명하고, 대상 변경·누락·만료·이전 순번·재사용·변조는 실패 조건으로 처리하는 형태가 적합합니다. 이 방식도 스냅샷의 관측 사각이나 검증 후 경쟁을 해결하지는 못합니다.

정적 서명 입력과 사후 보존 기록은 현재 방식으로 처리할 수 있습니다. 별도 프로세스가 매 단계 보호 파일을 써서 Supervisor가 실행 허가에 소비하는 것은 파일 기반 판정 전달입니다. 기존 보호 디렉터리와 비슷하다는 이유로 현재 NoIpc 계약에서 자동 허용된다고 볼 수 없습니다. 사후 증거만 보존하면 NoIpc 범위를 유지할 수 있지만 실시간 실행 허가를 대체할 수 없습니다.

필요한 결정은 (1) Worker 권한을 유지하면서 Job 비보유 및 전체 관측을 보장할 지원 가능한 신뢰 경계를 실제로 제공할 수 있는지, (2) 실시간 판정 전달을 현재 NoIpc에서 허용할지 또는 별도 계약의 대상으로 할지입니다. 두 가지 중 하나라도 불충족이면 설계를 채택하지 않습니다. 같은 격리 실험으로 답할 수 없는 구조적 조건이므로 이번에는 격리 실행안을 제출하지 않습니다.