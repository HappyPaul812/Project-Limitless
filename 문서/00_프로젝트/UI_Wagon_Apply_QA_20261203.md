# UI v2 및 Main21 마차 Clearance v4 적용 · 2026-12-03

승인 근거는 [UI #135](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7364029190)와 [마차 #130](https://github.com/HappyPaul812/Project-Limitless/issues/130#issuecomment-7364029965)입니다. 사용자 로컬 제품 파일에 적용했습니다. 제품 `6bee3b4baa89764d4b87fec1770fe590db71f242`, 로컬 브랜치 `codex/ui-wagon-apply-20261203`. 원격 제품 Push/병합 없음.

## UI v2

- 승인된 슬롯 배경·고정 로고·장식과 목록/버튼 부품, 생성 배경·카드, 공통 단계 상태를 연결했습니다. 기존 씬의 남녀 기본 프리뷰, 기존 외형 카탈로그 및 공식 길 문장을 참조합니다. 저장 목록이 마우스 휠·드래그를 받는 ScrollRect로 바뀌고, 선택 포커스의 행이 보이도록 자동 스크롤합니다. 원래 1~5 슬롯과 선택·생성·삭제·인트로·이어하기 경로를 유지합니다. 화면 하단 확인·삭제는 현행처럼 각 행의 버튼을 사용합니다. 생성 2~4단계는 기존 본문과 단계 상태 표시를 사용합니다.
- 격리 Unity 6000.6.5f1, 백그라운드 실행. 5개 행과 클리핑, 실제 ScrollRect의 휠·드래그 이벤트 전달, 아래/위 탐색 이벤트에 따른 포커스·자동 스크롤 PASS. 가상 게임패드 D-pad 위 입력 후 4번 행으로 이동했습니다. 가상 키보드에서 키 눌림은 검출됐으나 Navigate 액션은 발동하지 않아 Down UI 이벤트를 직접 전달해 행 이동을 검증했습니다. 물리 키보드·마우스·게임패드 및 실제 화면 품질은 미검증입니다.
- 구형 v1 형식의 합성 5번 슬롯에서 이름·레벨·월드 복원, 새 저장 후 실제 Bootstrap의 이어하기 버튼으로 다시 복귀 PASS. Save 서비스와 JSON 스키마 변경 없음.
- 합성 IME 조합 이벤트에서 Enter가 생성 완료를 호출하지 않고, InputField에 직접 전달한 한글 확정 문자와 이름 유효성 PASS. Windows 한글 IME 실물 조합/확정과 실제 입력 장치 검증은 남았습니다.

## Main21 마차 Clearance v4

- 열린 램프 화면에 West v4 Sprite만 연결했습니다. PNG SHA256 `5f3a9e75eeb510ab0e2d9ff344a06595a3715469640cfa77fd7b3a5e828817c9`. 기존 East/Keep·원본 램프, 닫힌 램프 및 이동 코드 유지.
- Unity에서 실제 리소스 로드와 128 PPU, 컨트롤러의 430 UI 단위 표시 및 1초 경과 시 기존 닫힌 Sprite 전환 PASS. 연출 표시와 전환을 표적 검사했습니다. 실제 램프 경사·높이·수평 길이·문턱 및 고정장치 체결은 미검증으로 유지합니다.

## 검증 및 보호

격리 QA 로그 `Temp/UIWagonTargeted20261203/runtime5.log`. 제품 컴파일 오류 없음. 기존 PASS 전수 및 전체 빌드 생략. 개인 Save/UserData 대신 매 실행마다 별도 합성 폴더 사용. Unity 버전 및 #85 HOLD 유지. 원본 Editor 포커스 조작 없음. GitHub에는 검증 문서와 댓글을 기록하며 제품 커밋은 로컬입니다.
