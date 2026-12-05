# Discord V2 제한 FAKE_ONLY 예방 계약 V1

대표 기획 승인 기준 7e95597f, 제품 소스 736af915. 이 계약은 실제 AI 운영 승인과 별개입니다.

- 기본 A안은 주소 0 시 HOLD이며 기존 외부 검사 경로를 유지합니다. B안은 보호 전환에서 별도로 승인된 DISCORD_V2_FAKE_ONLY_PREVENTION_V1 근거만 선택합니다. 버전 헤더와 위험 수용 문구는 보호 근거 해시, 신뢰 문서, Trial SHA, 서명된 복구·전환 계획, 시작 승인과 실행 승인 창의 체인에 묶입니다. 일반 A안 발급 경로의 예약 헤더 삽입은 거부합니다. 운영 래퍼와 발급기도 명시적 B 선택이 다르면 HOLD합니다.
- B는 현재 최소 권한/보호 ACL, 비관리 Worker와 기존 자격 증명 비공유/별도 동일 SID 실행기 미사용의 대표 검토, 이미지 SHA·서명, 단발 소비·보호 증거를 유지합니다. 자체 프로세스·스레드 및 토큰 동일성, 반환된 자식의 PID/TID/토큰 결합, 필요한 권한 및 비상속 상태를 확인합니다. Job 생성 HANDLE은 별도 복제 없이 유지하며 원자 편입, 멤버십·제한·accounting·종료/드레인 확인을 기존 경로에서 검사합니다.
- B에서 주소 0은 외부 HANDLE 관측 범위 UNKNOWN입니다. 자체 레코드 누락·중복, 조회 실패, 필요한 권한 누락 및 상속 가능 HANDLE은 HOLD입니다. 주소가 확인된 대상의 외부 위험 HANDLE은 기존대로 거부합니다. 주소를 관측할 수 없는 외부 참조와 비정상 종료 시 즉시 정리 미보장 위험을 이 FAKE_ONLY 시험에 한해 수용합니다.
- B 성공은 독립 final 표식 TOKEN_PROBE_PREVENTION_V1_COMPLETE 및 예방 모드 증거를 사용합니다. COM Run, 관리자 0, Worker 통과 및 created-once, Probe 125, Job drain, 최종 Evidence, Worker/Task 비활성 및 제품 프로세스 0을 모두 요구합니다. 정리 증거가 없으면 HOLD. A안 동등 PASS나 외부 HANDLE 전수 부재를 주장하지 않습니다. NoAi / NoIpc 유지.

신규 4 PASS: C# 신규 3개(정확한 버전, A 주소 0 거부/B 중복·누락 거부, Windows 자기 HANDLE 권한·비상속), PowerShell 서명 전환 및 A/B 바인딩 1개. 관리자 1.5초와 기존 3 PASS는 변경하지 않았습니다. Supervisor만 NativeAOT AMD64 PASS. 미서명 SHA-256 7213d31af14df0ddbdcaa30ad009638ba565bf2a7da07b1f7bc418d194fbd91e. 기존 DeploymentAdmin과 Probe를 보존합니다. 운영 B 전체 F는 미검증입니다.

## 별도 대표 승인 후 관리자 실행 명령

~~~powershell
& 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File 'F:\study\codex\Project-Limitless\.discord-f-work\.qa\prevention-v1-supervisor-20261205\Invoke-PreventionV1F.ps1'
~~~

서명 승인 SIGN-PREVENTION-V1-SUPERVISOR, PREVENTION_V1_SUPERVISOR_SIGNED_VERIFIED 확인. 이후 별도 PREPARE-NEW-FAKE-ONLY-TRIAL, APPROVE-FAKE-ONLY-PREVENTION-V1, 실제 위험 승인 근거, ISSUE-PROTECTED-TRIAL-INPUTS, Review PASS 및 별도 APPLY-PROTECTED-TRIAL-ROTATION, ISSUE-PREVENTION-V1-START-SIDECARS, 별도 START-ONE-FAKE-ONLY-PREVENTION-V1. 실행본은 기존 ACL과 소비 파일을 읽기 전용으로 확인하고 실패 후 자동 재시도하지 않습니다. 실제 서명·전환·승인 발급·F 실행 없음. NO_GO / MANUAL / EXECUTION_HOLD.
