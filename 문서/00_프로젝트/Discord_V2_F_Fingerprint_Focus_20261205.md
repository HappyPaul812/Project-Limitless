# Discord V2 F 시작 경계 집중 진단 · 2026-12-05

기준 실제 시험 5d209c56. 원인 UNKNOWN. 운영 Task·Worker 비활성 유지, 승인·소비·실패 증거 보존.

## 공통 분기

PRIMARY_RUN은 Enable(true) 성공 뒤, COM Run 표식 이전에 발생했습니다. 복귀도 COM Enabled=false 속성 설정 전에 승인된 Task를 다시 조회해 등록 지문을 검사합니다. 두 경로가 공유하는 예상 위치는 GetTask 및 XML·Enabled·State·SDDL·인스턴스 조회와 등록 지문입니다. Run 전용 승인·시간·Worker 입력 검사는 비활성 복귀가 수행하지 않습니다. 실제 운영 출력에서 CLR InvalidOperationException 0x80131509와 Scheduler 최종 결과 0x00041303만 확인했습니다. COM Run 반환 HRESULT는 미관측입니다.

## 최소 격리 비교

제품 TaskPolicy 소스만 임시 하네스에서 검사했습니다. 제품 빌드 및 기존 성공 시험 반복 없음.

| 합성 관측 | 결과 |
| --- | --- |
| Enabled=false, state 1 | 지문 A |
| 같은 위치에 Enabled=true, state 3 | 동일 지문 A |
| Enabled 노드 생략, COM Enabled=true | TASK_XML_CARDINALITY / 0x80131509 |
| Enabled=true 노드 위치만 이동 | 지문 B, 등록 지문 일치 검사에서 거부 가능 |

위 두 불일치 후보는 소스의 SafeStatus 허용 목록에 없는 예외 태그가 일반 InvalidOperationException으로 출력되는 관측과 맞습니다. 어느 후보도 실제 운영 활성화 직후 XML을 관측했다는 근거는 없습니다. Windows 공식 Settings 스키마는 Enabled 생략과 기본 true를 허용합니다. 기존 비활성 전용 Task의 직접 COM 읽기는 비상승 세션에서 0x80070005로 차단됐으며 실제 값은 앞선 관리자 읽기 결과만 사용했습니다.

다음은 운영 Task 대신 분리된 시험 Task의 Disabled→Enabled 직후 XML 노드 존재·위치, COM 조회 HRESULT, 지문을 한 번 비교하고 비활성으로 복귀하는 것입니다. 원인 확인 후에만 최소 정규화를 적용합니다. 생략/순서 문제로 확인되면 COM Enabled 일치 검사를 유지하면서 관측된 Enabled 표현만 등록 시 위치에 정규화하고 나머지 XML·SDDL·인자·권한 차이는 계속 거부합니다. 검증 태그는 허용 목록에 추가해 민감 데이터 없이 표시할 수 있습니다.

[Windows Task Scheduler XML 스키마](https://learn.microsoft.com/en-us/windows/win32/taskschd/task-scheduler-schema)

운영 변경·활성화·재실행·재승인·제품 빌드·서명 없음. Unity 확인 사항 없음. NO_GO / MANUAL / EXECUTION_HOLD, LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
