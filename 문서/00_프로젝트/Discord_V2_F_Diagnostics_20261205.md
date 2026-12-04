# Discord V2 F 토요일 재개 · 2026-12-05

## F 시작 진단

11월 28일 F 실패 원인은 UNKNOWN입니다. Issue #66 최종 인계와 복구 소스 ce6cd626을 기준으로 작업했습니다. Supervisor는 COM Run 진입과 반환 HRESULT, 인스턴스 포인터 유무를 기록합니다. 최초 시작 실패와 Task 비활성 복귀 실패를 별도로 기록하고, PowerShell은 제품 진단과 종료 코드를 HOLD에 보존합니다. 안전 비활성화는 등록 지문에 묶고 전환 중의 상태 표시를 허용합니다. Run과 최종 readback에는 기존 상태 검증을 적용합니다.

## 격리 검증 및 후보

- F 신규 표적 3 PASS. COM 반환 해석, 최초 오류 보존, 전환 중 Run 거부와 비활성 복귀 및 재시도 차단을 확인했습니다.
- Task 변경 경계 31 PASS. 만료·취소 후 복귀, 승인 소비 및 반복 차단을 확인했습니다. 모의 네이티브 명령을 사용한 PowerShell 표적은 종료 코드 70, 샘플 HRESULT와 Worker·Task 비활성 readback을 확인했습니다. 실제 COM 호출과 보호 파일 갱신은 미검증입니다.
- 변경된 Supervisor 한 종만 SDK 10.0.403 오프라인 NativeAOT 빌드에 성공했습니다. AMD64 PE32+, CLR 헤더 없음. 미서명 후보 7894016 bytes, SHA-256 8c4f4a1b7db9886267249577f669a1ddb240fbcfaaf39ff1e21ba1cda98aec7c. 바이너리와 실제 입력은 로컬 격리 폴더에 보존합니다.
- 제품 소스 e5e152052ad87834665e7624ca34567079d29547, 작업 브랜치 codex/discord-v2-f-diagnostics-20261205. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.

## 실제 시험 차단점

11월 28일 마지막 F가 단발 시작을 이미 소비했고, 시작 의도는 고정 TrialId 경로에 남았습니다. 기존 갱신은 동일 Supervisor와 TrialId를 유지합니다. 첫 교체용 마이그레이션은 이전 후보와 빈 복구 위치를 전제로 합니다. 현재 보호 head, 기존 시작 승인·원장·의도 및 증거를 보존하면서 새 Supervisor와 Trial·복구·시작 승인을 결합하는 전환은 준비되지 않았습니다. 수정 래퍼는 기존 시작 의도가 보이면 승인 설치 전에 멈춥니다.

현재 세션의 관리자 읽기 전용 조회는 HOLD_ADMIN_TOKEN으로 차단됐습니다. 승인된 상승 관리자 PowerShell에서 보호 상태를 읽는 명령은 다음과 같습니다.

~~~powershell
& 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File 'F:\study\codex\Project-Limitless\.discord-f-work\Tools\DiscordV2\RecoverySource20261128\DV2Fix20261128\TaskPrep\Invoke-V2TaskPrepared.ps1' -Mode Inspect
~~~

기존 배치 로그온 PASS와 기존 Task·Worker를 재사용합니다. 보호 전환과 실제 사전 상태 검증이 완료된 뒤 시한부 승인을 발급하고 별도 승인으로 단발 실행해야 합니다. 실제 Supervisor 0, Probe 125, Job drain, 최종 Evidence 및 Worker·Task 비활성은 미확인입니다. 새 서명·보호 교체·승인 발급·실행은 0회입니다. Discord 봇·아트 감시·OnBoot·Unity 및 Save 경로 변경은 없습니다. Unity 확인 사항은 없습니다.

FAKE_ONLY / NoAi / NoIpc 및 NO_GO / MANUAL / EXECUTION_HOLD 유지.
