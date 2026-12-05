# Discord V2 Task XML 활성화 전후 실측 · 승인 대기

기준 4caaae59. 읽기 전용 IRegisteredTask 조회 도구가 QueryInterface, Xml, Enabled, State, SDDL, GetInstances, Count의 원래 HRESULT를 기록합니다. 운영 전용 Task의 현재 읽기 전용 기준을 확인한 다음, 무작위 이름의 무트리거·수동 시작 금지·존재하지 않는 실행 경로의 격리 Task만 CREATE_NEW로 생성합니다. 이전 운영 Task의 관측 Settings를 바탕으로 Disabled→Enabled→Disabled를 비교합니다. 소유 표식·경로·무트리거·무인스턴스 대조 뒤 생성한 객체만 삭제합니다. Task Run 호출이 없습니다.

각 단계에서 Enabled 노드 값·위치·전체 Settings 이름 순서, XML·SDDL SHA와 운영 TaskPolicy의 합성 ID/실행 인자 투영을 기록합니다. 시험 Task의 수동 시작 금지는 XML 투영에서만 허용 설정으로 바꿉니다. 실제 시험 등록은 수동 시작 금지를 유지합니다. 이 시험은 운영 Worker 배치·실행을 검증하지 않습니다.

## 별도 승인 후 실행

~~~powershell
& 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File 'F:\study\codex\Project-Limitless\.discord-f-work\Tools\DiscordV2\TaskXmlProbe\Invoke-TaskXmlProbe.ps1' -ExecuteAfterExplicitApproval
~~~

안내가 뜨면 DIAGNOSE-ISOLATED-TASK-XML을 입력합니다. OPERATING_DISABLED_READ_ONLY, ISOLATED_DISABLED_BEFORE, ISOLATED_ENABLED, ISOLATED_DISABLED_AFTER와 ISOLATED_TASK_REMOVED_NO_RUN 또는 HOLD 전부를 보존합니다.

현재 소스 핀·Add-Type 컴파일 PASS. Windows SDK IRegisteredTask VTable을 제품 슬롯과 대조했습니다. 별도 승인 전이므로 시험 Task 생성·수정·삭제와 운영 Task 조회를 실행하지 않았습니다. 원인 UNKNOWN, 제품 수정·빌드·서명·교체·F 재실행 없음. NO_GO / MANUAL / EXECUTION_HOLD.

## 첫 관리자 실행과 시험 템플릿 수정

운영 Task 비활성/State 1/인스턴스 0. QueryInterface 및 Xml/Enabled/State/SDDL/Instances/Count HRESULT 모두 0. Settings.Enabled는 0부터 세어 위치 2에 false로 존재했고 제품 정책 투영에서 Run·Safety 지문이 일치했습니다.

시험 Task 등록에서 UseUnifiedSchedulingEngine XML 요소가 거부됐으며 활성 상태 표본은 없습니다. 운영에서 읽은 XML Settings와 같은 원본 스키마 버전을 시험 등록에 지정하도록 수정했습니다. 통합 엔진 설정과 시험 Task 수동 실행 차단은 유지합니다. 합성 1.2→1.4 템플릿 검증과 진단 컴파일 PASS. 실제 시험 재등록 및 활성 표본 확인 전에는 등록 오류의 정확한 원인과 원래 F 원인 모두 확정하지 않습니다.
