# 캐릭터 생성 및 시작 이야기 UI 긴급 수정 · 2026-12-10

- 기준 main 2e54e29836ecaee5795a273f12431b84a5f52cef. 제품 수정 04d36e62441971e259e742db980a801963a4b6d6, 브랜치 codex/creation-intro-renewal-20261210. 로컬 커밋만 생성했으며 기존 원본 인덱스와 main 참조는 유지했습니다.
- 1단계 이름 영역에 Panel_Main, 2~3단계 카드의 기본·선택 Sprite와 상세 패널, 4단계 요약 패널 및 2~4단계 버튼 상태에 현행 제품 UIRenewalV2를 연결했습니다. 4단계 직업명과 설명의 세로 영역을 분리했습니다. 기존 50종 조회, 길/직업 ID와 전환 콜백은 유지합니다.
- 시작 이야기에 기존 CommonDialogueV2 내레이션·조작 패널과 건너뛰기 버튼, SettingsControllerV2 체크박스·체크 Sprite를 연결했습니다. 승인 계약은 5a43bcb9, 검수는 aef72ee0입니다. 대사·음성·인트로 데이터는 수정하지 않았습니다. 기존 조작과 속성을 유지했고 인트로 한정 후보 일시정지 프레임은 미반입입니다.
- 마음의 상처 문장 공식 RGB PNG의 검정은 원본 픽셀입니다. 장비용 투명 아이콘은 별도 용도이므로 원래 문장 연결을 유지했습니다. 문장용 승인 투명 실물이 확인될 때까지 이 건은 남습니다.
- 수정 파일 6개는 BootstrapLoader, CharacterCreationController, PathSelectionController, JobSelectionController, FinalConfirmationController, OpeningIntroController입니다. 12월 촬영 원본에서 추출한 실제 전 화면 5장 (1280×720)은 Before에 있습니다. 신규 렌더 및 검증은 After/Status.txt 및 Retry.log를 따릅니다.
- 원본 프로젝트는 열린 상태였습니다. 사용자의 화면 포커스를 바꾸지 않았고, Unity 배치는 기존 서비스 검수 트리에서 격리 저장 경로로 실행했습니다. 첫 시도는 배치 측 임시 C#의 Key 이름 충돌로 중단했고 제품 코드 건은 아니었습니다. 수정한 감사 소스는 AuditSource.cs.txt에 있습니다.

## 검증 결과

- Unity 6000.6.5f1 격리 배치 Play Mode PASS. 가상 키보드로 타이틀을 넘긴 뒤 빈 슬롯·인트로·생성 1~4단계·시작 마을까지 실제 실행했습니다. 단계 선택은 실제 UI 콜백을 호출했습니다. 길 단계로 이전, 인트로 체크 저장과 건너뛰기를 확인했습니다.
- 같은 실제 Canvas를 1280×720 및 1280×800 격리 카메라로 렌더링한 10장, 수정 전 실제 녹화 프레임 5장과 비교판 Comparison.jpg를 저장했습니다. 실기 마우스·게임패드와 개별 화면비에서의 입력 전수는 미검증입니다. 16:10 최종 확인에서는 중앙 패널과 능력치 패널 외곽 여백이 좁습니다.
- 사용자의 Save/Settings 파일 경로와 SHA256이 동일합니다. 원본 화면 포커스를 전환하지 않았습니다. GitHub 쓰기·Push 없음.
