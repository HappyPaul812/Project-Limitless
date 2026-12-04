# Discord V2 NTFS 보호 전환 검증 · 2026-12-05

기준 7124d4de, 이번 소스 8a1af777f81bdce46970c11a16fbcb4cc1b91423.

## 실제 Windows 격리 검증

Windows NTFS 격리 쓰기 전용 폴더에서 기존 보호 코드의 HANDLE, 최종 경로, NTFS ID, ACL 읽기, 대상 비덮어쓰기 rename을 재사용했습니다. 명시적 보호 DACL의 현재 테스트 계정과 SYSTEM, SHA-256 및 같은 HANDLE에서 이름·파일 ID를 검사했습니다. CREATE_NEW로 이전 head 경쟁을 차단하고 계획·서명과 완료 표식을 flush합니다. 승인 파일 6개·소비 원장·시작 의도·실패 증거·Probe를 나타내는 합성 파일 10개는 각 시나리오에서 SHA를 대조했습니다.

실제 NTFS 5 PASS. 정상 승격, 기존 파일 보관 직후 실패 복귀, 새 계약 배치 직후 실패 복귀, 신규 경로 충돌 전 소비 거부, 저장소 객체를 다시 연 뒤 서명 기록 재검증과 복귀입니다. 실패 경우 소비 기록은 남고 완료 표식은 생성되지 않았습니다. 프로세스 강제 종료나 전원 손실 시험은 하지 않았습니다.

## 완료 게이트

새 Trial의 V2 관리자 읽기·시작, Supervisor Worker 진입, DeploymentAdmin sidecar 설치가 동일 TrialId 전용 서명 계획과 완료 표식을 검증합니다. 계획 SHA 및 UTC 전환 시각, 기존 Task 지문·인자 해시, 현재 Trial·Supervisor 해시와 DeploymentAdmin 자체 해시를 연결합니다. 발급기와 F 래퍼는 V2 판독을 요구하며 발급 직전에 현재 Trial SHA를 다시 확인합니다. 완료 표식 경계 1 PASS, 두 제품 관리형 컴파일 및 스크립트 구문 PASS. 이전 합성 10/11/1 테스트 반복 없음.

## 출시 미결

실제 검증에 사용한 어댑터는 .qa 전용이며 현재 테스트 계정·SYSTEM ACL을 사용합니다. 운영 Admin/SYSTEM·Worker ACL, 제품 디렉터리·저널과 전환 실행본, 서명 후보 공급을 연결하는 운영용 쓰기 어댑터는 미완료입니다. 이 때문에 전체 계약 호환성 PASS를 선언할 수 없으며 NativeAOT와 관리자 일괄 명령을 발행하지 않았습니다. 기존 서명 후보·Probe 및 운영 파일 보존. 운영 변이, 신규 서명, 발급, F·AI 실행 0. Unity 확인 사항 없음. NO_GO / MANUAL / EXECUTION_HOLD. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
