# Discord V2 운영 보호 저장소 전환 · 2026-12-05

기준 8a1af777. 이번 소스 0c0be6333518cebef1faac67e08e535e10d9fca8.

## 운영 ACL 및 제품 교체

기존 Store의 승인 관리자 토큰, 정확한 Admin/SYSTEM 및 Worker ACL, 디렉터리·파일 HANDLE과 SHA, CREATE_NEW 및 비덮어쓰기 rename을 재사용합니다. Supervisor는 Worker 읽기·실행, 새 계약과 완료 표식은 읽기 전용, DeploymentAdmin은 관리자 전용 경로로 제한합니다. 두 후보를 고정 보호 서명 폴더에서 읽고 승인 소스·두 매니페스트 항목과 SHA·크기·인증서·Authenticode를 확인하도록 준비했습니다.

공통 전환 정책을 위한 ProductionTrialRotation 어댑터는 기존 시작 승인 대기·설치 6개, 단발 소비, 시작 의도, 실패 HOLD, Probe 해시를 읽어 보존 조건과 대조합니다. 기존 Task 상태와 fingerprint·인자, 신규 후보를 검증하고 이전 head 소비를 기록한 뒤 대상만 교체합니다. 실패 시 사본을 보존하고 이전 해시와 일치하는 파일을 복귀합니다. 완료 표식은 코드 경로에 마지막에 게시합니다. 파일별 rename 원자성과 출시 게이트를 적용하며 거래 전체의 단일 NTFS 원자 연산을 전제로 하지 않습니다.

## 신규 검증

표적 4 PASS. 운영 ACL 마스크 및 파일 허용 범위, 두 후보 매니페스트/소스/해시/서명 오류, 비상승 토큰의 보호 저장소 진입 거부, 스테이징 변조 및 Task 조회 불일치 거부. 운영 어댑터 Add-Type 컴파일 및 PS 구문 통과. 이 세션에서 실제 운영 권한과 동일한 상승 관리자 교체·복귀는 실행하지 않았습니다. 이전 5 및 10/11/1 PASS 재실행 없음.

## 출시 미결

운영 전환의 독립 Task 관측 콜백·서명된 Trial 패키지 자료 공급을 연결하는 관리자 진입점과 실제 운영 권한 조건을 복제한 상승 격리 교체 시험이 남았습니다. 프로세스 단절 뒤 운영 journal을 열어 복구하는 관리자 경로도 미완료입니다. 완료 표식 이후의 발급·시작·Worker·sidecar 전체 경로는 아직 재검증되지 않았습니다. 전체 호환성 PASS 이전이므로 NativeAOT 후보와 일괄 명령 미발행. 운영 교체·추가 서명·승인 발급·AI·F 실행 0. 이전 서명 후보, Probe, Task 및 Worker 권한, 승인·소비·실패 기록과 Unity/Save·봇·아트 감시·OnBoot 보호. Unity 확인 사항 없음. FAKE_ONLY / NoAi / NoIpc, NO_GO / MANUAL / EXECUTION_HOLD. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
