# Discord V2 신규 TrialId 보호 전환 정책 · 2026-12-05

기준 제품 ba815388 및 관리자 조회 ad2dc7a6. 보호 전환 정책과 V2 읽기 전용 복구 제품 소스 7124d4deebc904374a773ec66bd800f5e67261c7.

## 전환 정책 구현 및 격리 검증

서명된 전환 의도가 이전·신규 TrialId, 세 고정 대상의 이전·신규 SHA, 신규 네 전용 파일의 SHA, 기존 승인 6개·소비·시작 의도·실패 증거·Probe SHA를 결합합니다. 실제 Task 조회값의 Worker SID, Task 경로·fingerprint·실행 인자 SHA와 서명 의도를 대조합니다. 이전 head 경쟁, 신규 경로 충돌, 이전 증거 또는 후보 변조를 소비 전에 차단합니다. 신규 경로 및 고정 파일 readback을 검증한 뒤에만 완료 표식을 씁니다. 실패 시 기록된 작업에 따른 복귀를 요청하고 첫 실패와 복귀 실패를 구분합니다.

격리 PowerShell 메모리 저장소 11 PASS. 정상 적용, 신규 경로 충돌, 후보·이전 소비 변조, 서명 변조·정확 만료, 단계별 실패 복귀 및 소비 보존, 복귀 실패 HOLD, 동작 중 만료, Task 활성, 인자 불일치, 동일 이전 head 경쟁을 검증했습니다. 이 시험의 복귀·저장·경로는 모의 구현입니다.

## V2 관리자 복구 판독

Supervisor의 읽기 전용 진입점 --inspect-recovery 및 래퍼 분기 구현. 현재 Trial·제품 SHA, 이미지 Authenticode, 신규 Trial 전용 RSA-PSS 복구 서명·만료, 실제 기존 Task의 지문 및 인자·비활성·인스턴스 0 조건을 확인하도록 연결했습니다. PowerShell은 승인 인증서와 Supervisor SHA를 검증하는 동안 파일 핸들을 유지합니다. C# 신규 판독 경계 1 PASS, 관리형 컴파일 경고 0·오류 0, PowerShell 구문 PASS. 기존 10건 재실행 없음. 실제 관리자 단말 COM·서명 확인은 미검증입니다.

## 출시 게이트

Windows 보호 저장소의 전환 어댑터, 내구성 있는 승격/복귀 연결, 커밋된 V2 head를 발급기 및 실제 시작에 연결하는 구현은 남았습니다. 현재 V2 실제 시작 래퍼는 커밋 판독 미연결 상태를 HOLD합니다. 전체 계약 호환성 미확정으로 두 제품의 NativeAOT 빌드와 보호 복사·서명·교체·Trial 발급·F 명령 패키지는 보류합니다. Probe와 서명 완료 e5e15205 후보, 승인·원장·실패 증거 및 기존 운영 경로를 보존했습니다. 운영 파일 쓰기, 비활성 변경, 실제 AI, F 실행 0. Unity 확인 사항 없음. FAKE_ONLY / NoAi / NoIpc 및 NO_GO / MANUAL / EXECUTION_HOLD 유지. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
