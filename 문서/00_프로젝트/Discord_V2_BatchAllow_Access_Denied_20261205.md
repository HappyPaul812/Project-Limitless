# Discord V2 BatchAllow ACCESS_DENIED 검토

기준 789c639c · Issue #66 · NO_GO / MANUAL / EXECUTION_HOLD

제품은 LsaOpenPolicy에 POLICY_LOOKUP_NAMES(0x800)와 POLICY_VIEW_LOCAL_INFORMATION(0x1)을 합친 0x801을 요청합니다. 두 플래그는 LsaEnumerateAccountsWithUserRight의 공개 요구 권한입니다. 실제 Worker의 새 배치 토큰 취득과 정책 HANDLE 열기, 선행 SID/계정/그룹 조회는 통과했으나 BatchAllow 열거가 Win32 5로 실패했습니다. 이는 비트 요청 누락으로 설명되지 않으며 해당 호스트의 내부 거부 사유와 이전 인스턴스의 직접 귀속은 미확정입니다. BatchDeny 열거는 이 실측에서 도달하지 않았습니다.

[LSA 권리 열거 요구 권한](https://learn.microsoft.com/en-us/windows/win32/api/ntsecapi/nf-ntsecapi-lsaenumerateaccountswithuserright) · [정책 접근 마스크](https://learn.microsoft.com/en-us/openspecs/windows_protocols/ms-lsad/b61b7268-987a-420b-84f9-6c75f8dc8558)

## 관리자 사전 검증 + Worker 실제 토큰

관리자 측은 현재도 활성화/Run 경계에서 계정·허용·거부 권리를 다시 확인합니다. Worker 측 Native.Identity는 실제 process token의 AuthenticationId로 LsaGetLogonSessionData를 읽고 SID·Batch(4)·Session0을 비교합니다. 이 검사의 성공은 해당 로그온 시점에 세션이 생성됐다는 뜻입니다. 현재 제품이 실행 직전 다시 읽는 배치 허용·거부 목록, 계정 상태 또는 정책 변경을 입증하는 값은 토큰에 담겨 있지 않습니다. 배치 로그온 성공과 후속 정책 열거 접근 거부가 함께 발생할 수 있습니다.

기존 보호 계약/승인 SHA, 실행 창의 서명, TrialId·Worker SID·Task 지문과 인스턴스 영수증, 소비 원장은 관리자 사전 관측의 무결성·단발성 결합에 재사용 가능합니다. 별도 관리자 관측을 추가한다면 서명 대상은 실제 allow/deny 그룹 판정, 관측 시각 및 적용된 정책의 검증 가능한 세대 증표를 포함해야 합니다. Worker는 현재 토큰의 SID·AuthenticationId·Batch·Session 및 관측의 신선성/동일 대상을 검증해야 합니다. 기존 서명 창·비교 해시만으로 사전 확인 이후의 정책 변경이나 계정 상태 변화를 발견할 수 없습니다. 사후 해시의 같음이나 TTL 역시 그 사이의 변경이 없었다는 증거가 아닙니다.

[LsaGetLogonSessionData](https://learn.microsoft.com/en-us/windows/win32/api/ntsecapi/nf-ntsecapi-lsagetlogonsessiondata) · [로그온 세션 필드](https://learn.microsoft.com/en-us/windows/win32/api/ntsecapi/ns-ntsecapi-security_logon_session_data)

## 최소 후보의 채택 여부

- 단일 SID에 대한 LsaEnumerateAccountRights는 그 계정의 직접 권리만 보여 줍니다. 사용자·확보된 그룹을 개별 조회하는 것으로는 현행 전체 deny 목록에 있는 미확정 SID를 발견하는 조건을 보존하지 못합니다. 모든 유효 그룹/deny-only/제한 문맥 평가와 미확정 SID 처리까지 동등하다는 증명이 없습니다.
- 정책 변경 알림의 공식 분류에서 두 배치 권리 할당과 그룹·계정 상태를 커버하는 지원 세대 증표를 확인하지 못했습니다. 알림이 없는 것을 정책 불변으로 인정하지 않습니다.
- 실행 시점에 관리자 관측을 동기화하려면 별도 신뢰·전달 경계 검토가 필요하며, 현 NoIpc에서 허용된 방식은 입증되지 않았습니다. 변경을 관측할 수 없는 사전 스냅샷으로 Worker의 런타임 거부 검사를 대체하지 않습니다.

[LsaEnumerateAccountRights](https://learn.microsoft.com/en-us/windows/win32/api/ntsecapi/nf-ntsecapi-lsaenumerateaccountrights) · [LSA 정책 변경 알림 분류](https://learn.microsoft.com/en-us/windows/win32/api/ntsecapi/nf-ntsecapi-lsaregisterpolicychangenotification)

결론: 동일한 보안 계약을 만족하는 구현은 확인하지 못했습니다. 현 BatchKnown/BatchAllowed 판정과 런타임 거부를 유지합니다. 현재 제약에서 진행하려면 지원되는 정책 변경 관측·결합 방법을 입증하거나, 검증 시점을 변경하는 별도 계약을 대표가 판단해야 합니다. 기존 PASS 반복, 코드/권한/ACL 변경, 빌드·서명·F 실행 없음.
