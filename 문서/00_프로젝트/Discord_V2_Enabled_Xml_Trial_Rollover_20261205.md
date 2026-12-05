# Discord V2 수정 Supervisor 서명과 신규 Trial 재전환

제품 566d1667 및 오전 인계 47376195. Issue #66 결과 댓글에서 미서명 SHA를 직접 추출하고 로컬 파일과 대조했습니다. 대표 관리자 출력으로 수정 Supervisor 한 종의 보호 복사·SignTool 서명 1회 및 검증 PASS를 확인했습니다. XML_FIX_SUPERVISOR_SIGNED_VERIFIED, 타임스탬프 없음. 서명 SHA-256 4a7f9727fe81b6196a59528e72ef563ba08e2f8288f7276f2f0b30aee9ce0890. 보호 Manifest C:\ProgramData\LimitlessDiscordV2SupervisorEnabledXmlSigning20261205\ProductSigningManifest.json.

재전환 소스 31f3f343b55757c107a0998d93c768e4f8d905ca. 만료된 활성 신규 Trial의 서명 계획·완료 표식·고정 제품 및 입력 해시와 V2 복구 연결을 검증합니다. 이전 승인 대기/설치·소비 원장·시작 의도·HOLD 증거를 이전 TrialId로 조회하고 보존합니다. 원래 Task ID/인자 SHA/fingerprint를 신규 복구에 연결하고 현재 DeploymentAdmin의 기존 SHA를 두 상태에 유지합니다. 같은 DeploymentAdmin은 스테이징·이동·복귀 작업에서 생략합니다. Probe 유지.

신규 표적 3 PASS. 만료된 커밋의 이력 확인 및 변조된 완료 표식 거부, 원래 Task 바인딩과 새 복구 ID, Supervisor 단독 적용 후 DeploymentAdmin 및 이전 Trial 증거 보존. PowerShell 파싱/소스 핀/보호 어댑터 컴파일 PASS. 기존 4 PASS 및 NativeAOT 빌드 재사용. 운영 재전환 실기 미실시.

## 별도 운영 승인 후 관리자 복붙 명령

~~~powershell
& 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File 'F:\study\codex\Project-Limitless\.discord-f-work\Tools\DiscordV2\TrialRotation\Invoke-FakeOnlyRotationSequence.ps1'
~~~

첫 안내에는 실제 Worker 격리 검토 근거를 입력합니다. 각각의 안내에서 별도 승인 범위에 해당하는 문구를 입력합니다.

- ISSUE-PROTECTED-TRIAL-INPUTS · 신규 Trial·V2 복구 계약 발급.
- APPLY-PROTECTED-TRIAL-ROTATION · Review 이후 Supervisor 단독 보호 교체와 새 Trial 활성.
- ISSUE-V2-OPERATION-SIDECARS · 완료 표식 조회 이후 시한부 시작 승인 발급.
- START-ONE-FAKE-ONLY · 기존 Task·Worker에서 단발 FAKE_ONLY 및 비활성 복귀.

HOLD 발생 시 재실행 없이 전체 출력과 TrialId를 보존. 성공 판정은 COM Run 호출/반환 HRESULT 및 인스턴스, 관리자 및 Worker Supervisor 종료 0, Probe 125·Job drain의 완료 증거, Worker/Task 비활성 및 잔류 0입니다. 첫 오류와 복귀 오류를 구분합니다. 실제 재전환·발급·F·AI 실행 0. NO_GO / MANUAL / EXECUTION_HOLD, FAKE_ONLY / NoAi / NoIpc. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.

## 첫 PREPARE 진입 오류 및 수정

대표 관리자 출력의 임시 ID d9456bd2556045009b045dcad6c8be64에서 호출 이름 Read-CommittedRotationHead가 실제 정의인 Read-CommittedHead와 달라 PREPARE가 중단됐습니다. 이 호출은 보호 입력 발급 승인 프롬프트와 PublishRotationIncoming보다 앞섭니다. 입력 발급, 제품 교체, 시작 승인 및 F 호출에 도달하지 않았습니다. 이전 운영 Trial의 승인·소비·증거는 보존 대상입니다.

Prepare와 Apply의 두 호출 이름을 맞추고 상위 실행본 소스 핀을 갱신했습니다. 관리자 호출 AST의 명령 해석 및 두 지점의 committed-head 사용 신규 표적 PASS. 기존 3건 반복 및 운영 실행 없음. 새 임시 ID로 명령을 다시 실행하면 각 단계에서 여전히 명시 승인을 요구합니다.
