# Discord V2 활성 지문 불일치 분리 진단 · 2026-12-05

기준 912c0984 및 Issue #66. 기존 실제 격리 출력에서 활성화 시 Enabled만 Settings 이름 목록에서 빠졌고, 나머지 Settings 항목 순서와 원시 SDDL SHA는 동일했습니다. 운영 F 직전 활성 XML/SDDL은 채집되지 않았으므로 실제 차이 필드는 아직 UNKNOWN입니다. 기존 격리 Task와 F를 다시 실행하지 않았습니다.

## 구성요소 표적

현 TaskPolicy에서 사용한 전체 해시와 독립적으로 정규화한 XML + LF + owner/DACL SDDL의 해시가 일치하는지 확인한 뒤 각각 출력합니다. 섹션별 해시와 Settings 항목 이름 순서만 공개합니다.

- 승인 지문에 맞는 합성 비활성 기준에 Enabled 생략만 입력하면 XML, SDDL, 결합 지문 모두 유지.
- 일반 Settings 요소 순서만 변경하면 XML 지문만 달라지고 전체 승인 지문 불일치.
- 동일한 두 허용 ACE 순서만 변경하면 owner/DACL 지문만 달라지고 전체 승인 지문 불일치.
- 순서 변형은 가능한 재현이며 실제 Windows나 운영 F에서 관측한 변환이 아닙니다. 동작·보안 정책 및 전체 지문 거부 조건을 변경하지 않았습니다.

진단 컴파일 및 신규 합성 구성요소 비교 PASS. 기존 성공 사례 반복·제품 빌드·서명 없음.

## 관리자 읽기 전용 비교

~~~powershell
& 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File 'F:\study\codex\Project-Limitless\.discord-f-work\Tools\DiscordV2\TaskXmlProbe\Read-TaskFingerprintComponents.ps1'
~~~

운영 비활성 Task와 활성 Trial에 묶인 역사적 복구 서명은 읽기만 합니다. 원시 HRESULT, 서명 지문 일치 여부, XML/SDDL 해시와 섹션별 비교를 출력합니다. 합성 활성·순서 입력은 읽은 XML의 메모리 복사본으로 만들며 실제 Task를 활성화하지 않습니다. 이 결과로 활성 상태를 직접 실측할 수는 없습니다. 기준에 대한 Enabled 단독 설명이 배제되면 승인된 별도 격리 Task에서 같은 구성요소를 실제 활성 상태와 비교해야 최소 수정 방향을 결정할 수 있습니다.

운영 Task 변경·F 실행·신규 승인·실제 AI/IPC 호출 없음. 소비 승인 및 실패 증거 보존. NO_GO / MANUAL / EXECUTION_HOLD. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.

## 첫 관리자 읽기와 진단 수정

대표 관리자 조회는 COM 및 서명 입력 검사를 통과해 지문 비교에 도달했습니다. 진단이 XML을 별도로 재구성한 결과와 제품 해시가 달라 DIAGNOSTIC_CANONICAL_DIVERGED로 중단됐습니다. 이 출력에는 XML/SDDL 구분 결과가 없으며 실제 F 지문 원인을 판정할 수 없습니다.

진단용 메모리 컴파일에서만 핀된 제품 TaskPolicy의 SHA 계산 직전 입력을 관측합니다. 별도 정규화 복제는 제거했고 결합 지문은 실제 제품 계산값과 다시 대조합니다. 도구 자체 검증 4개 경우 통과. 제품 소스·운영 Task·복구·증거에 대한 쓰기 없음. 동일 관리자 읽기 전용 명령으로 다시 확인할 수 있습니다.
