# Discord V2 Enabled 수정 후 실제 F HOLD · 2026-12-05

운영 근거는 대표 관리자 출력입니다. Supervisor 제품 566d1667, 신규 Trial 4fe6548d3e2649a89647205ace5ea3d2, 실행 경계 968076b8. 시작 승인 설치 PASS, 새 시작 의도 있음. Trial/신뢰 만료 2026-12-05 03:41:06.3638902 UTC. F 1회 시도, 관리자 컨트롤러 종료 70.

PRIMARY_RUN과 RECOVERY_DISABLE 공통 MUTATION_TASK_CHANGED / 0x80131509. 해당 코드 위치는 TaskPolicy 검증 완료 후 서명된 등록 지문과 계산 지문을 비교하는 공통 Owned()입니다. 복구 영수증의 상태는 고정 REGISTERED_DISABLED이므로 출력은 활성화 이후 지문 불일치로 좁혀집니다. 앞선 TASK_XML_CARDINALITY 단계는 넘었습니다. 지문 입력은 정규화된 전체 XML과 owner/DACL SDDL입니다. 실제 활성 시 계산 지문 또는 XML/SDDL 분리 증거는 출력에 없어 어떤 필드가 달랐는지는 UNKNOWN입니다. COM Run 호출·반환 표식 없음, 인스턴스/생성/최종 증거 없음. Scheduler 267011(0x41303), Probe 125 및 Job drain 미검증.

독립 원복 F_TASK_AND_WORKER_DISABLED_READBACK_NO_START, Worker 및 Task 비활성, 인스턴스·잔류·경로 미해결 모두 0. 기존 기본 Inspect의 인자 비교 false는 후기 현재 SHA와 기존 등록 SHA가 다른 경로의 관측입니다. 이번 활성 지문 불일치 원인으로 해석하지 않습니다.

다음 격리 진단은 비활성·활성의 정규화 XML 지문과 owner/DACL 지문을 각각 분리하고, 값 노출 없이 알려진 필드의 위치 및 경계별 변경을 대조하는 것입니다. 전체 지문 거부를 유지합니다. 운영 Task의 추가 활성화·승인 재발급·F 재실행은 하지 않았습니다. 소비 승인과 시작 의도, 실패 증거 보존. NO_GO / MANUAL / EXECUTION_HOLD, FAKE_ONLY / NoAi / NoIpc. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
