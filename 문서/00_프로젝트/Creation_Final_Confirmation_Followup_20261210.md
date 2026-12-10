# 최종 확인 패널 여백 및 입력 후속 검증

- 제품 593378df60f1bf8da08064a1869ec6e053d63efd, codex/creation-intro-renewal-20261210. 세 패널의 폭은 유지하고 공통 중심 기준으로 두 간격을 24 논리 픽셀로 고정했습니다. 배치 렌더에서 1280×720은 24.0px, 1280×800은 25.3px씩 실측했습니다.
- 16:10 전후 실화면 비교 FinalConfirmation_Spacing_Comparison.png. 기존 16:10 캡처는 After, 변경 후 두 화면비 원본은 SpacingAfter 아래에 있습니다.
- 마음의 상처 공식 문장 파일과 Equipment44Party20261207/OfficialPathSources 보관본 SHA256 일치(32A7A3640AC035A8EE713D4AEEDA818EC195D5DA5BB92C8DC879E1A3AA7F057F), 불투명 RGB. 장비 승인 투명본은 별도 슬롯 용도, 리뉴얼 시안에서 마스킹한 문장은 시안 전용. 문장 용도로 승인된 투명 실물을 확인하지 못해 제품 스프라이트 참조와 원본을 보존했습니다.
- 가상 마우스 클릭으로 인트로 건너뛰기 및 최종 확인 이전 버튼을 실제 Input System/EventSystem을 통해 확인했습니다. 실제 OS 포커스나 사용자의 장치 입력을 사용하지 않았습니다.
- 가상 게임패드 A 제출은 배치 재시도 SpacingRetry.log에서 InputSystemUIInputModule → Button.OnSubmit → StartConfirmedGame과 격리 슬롯 저장까지 확인했습니다. 감사 스크립트의 2초 대기 동안 시작 마을 로딩 완료를 관찰하지 못했으므로 이 실행의 전체 게임 시작은 PASS로 집계하지 않습니다. 별도의 앞선 4단계 적용 감사에서는 시작 마을까지 PASS였습니다.
- 원본 Save/Settings는 기존 해시와 일치합니다. Push 또는 원격 보고 없음.
