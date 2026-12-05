# Discord V2 활성 Task XML 실측 및 Supervisor 수정 · 2026-12-05

## 관리자 실측

운영 읽기 전용 및 격리 비활성→활성→비활성 모두 COM 조회 HRESULT 0, 인스턴스 0. 격리 Settings.Enabled는 비활성에 위치 3의 false, 활성에 생략, 원복에 같은 위치 3의 false입니다. 격리 전후 파일 XML SHA와 SDDL SHA가 원복됐고 시험 Task를 제거했습니다. 기존 운영 Task는 비활성 조회만 했습니다.

활성 XML 투영에서 Run과 SafetyDisable 모두 TASK_XML_CARDINALITY:0x80131509를 재현했습니다. 실제 F의 공통 실패와 일치하는 재현이며, 실제 운영 F 당시 활성 상태 XML 원본은 없습니다. 격리 Task의 SDDL은 운영과 달라 기존 정책에서 비활성 비교의 지문은 TASK_SECURITY로 차단됐습니다. 수정 시험은 서명 지문과 일치하는 별도 합성 SDDL을 사용했습니다.

## 수정과 후보

소스 566d1667faf9c3a59b4e871ace0bbc19c05cd166. 승인된 비활성·idle Task의 지문이 서명 지문과 같을 때만 Enabled 위치를 캡처합니다. COM Enabled=true이고 XML Enabled가 생략된 경우에만 그 위치에서 기본값을 보완합니다. 일반 Run 상태 검사와 임시 상태의 SafetyDisable 분리를 유지하고, 나머지 XML·SDDL·인자에 대해 기존 검증 및 지문 대조를 적용합니다.

신규 4 PASS. 정상 활성·복귀, 전환 중 Run 거부/비활성 허용, 앵커·COM 상태 요구 및 Action·시간 제한·ACL 변조 거부. Supervisor만 오프라인 NativeAOT 빌드 PASS. AMD64 PE32+, CLR 헤더 없음, 미서명. 7918080 bytes, SHA-256 4afd16d5c0fd9e48fd9815ba3a6be3fd37703fe902e37322c3f091908759ccca. Probe 및 DeploymentAdmin 빌드·서명 없음.

## 후속 단계

추가 서명 승인 후 아래 보호 서명 명령을 사용합니다. 안내 입력 문구는 SIGN-XML-FIX-SUPERVISOR입니다. 예상 완료 표식 XML_FIX_SUPERVISOR_SIGNED_VERIFIED. 신규 보호 경로 C:\ProgramData\LimitlessDiscordV2SupervisorEnabledXmlSigning20261205. 이번에는 실행하지 않았습니다.

~~~powershell
& 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File 'F:\study\codex\Project-Limitless\.discord-f-work\.qa\enabled-xml-supervisor-20261205\Signing\Invoke-XmlFixSupervisorSigning.ps1'
~~~

현재 설치된 Trial 787da7dae3c94bcd85747031b2ddc3b4의 F 승인·시작 의도는 이미 소비됐습니다. 기존 실행본은 레거시 Trial에서 최초 전환만 허용합니다. 다음 교체에 앞서 신규→신규 protected head 전환, 기존 승인·원장 보존, Supervisor만 교체하고 DeploymentAdmin SHA 재사용, 기존 Task 실행 인자/지문 V2 연결, 새 Trial 발급과 F 단발 경계를 검증해야 합니다. 운영 교체·발급·F 명령은 아직 확정되지 않았습니다. 운영 변경·실제 F 재시도 없음. NO_GO / MANUAL / EXECUTION_HOLD, FAKE_ONLY / NoAi / NoIpc. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
