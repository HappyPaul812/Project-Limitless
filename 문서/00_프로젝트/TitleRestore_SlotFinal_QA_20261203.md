# 독립 타이틀 복구 및 캐릭터 선택 화면 보완 · 2026-12-03

## 변경

- 기준은 직전 제품 a0f97dd7과 검수 문서 a578b415입니다. 승인 제품 납품의 제목 화면 계약에 따라 Bootstrap 최초 진입에서 독립 타이틀을 표시합니다. 키보드 입력, 마우스 왼쪽 클릭, 패드 확인/Start를 받습니다. 입력이 풀리고 EventSystem 처리가 끝난 프레임 말에 슬롯을 처음 만들므로 전환 입력이 새 캐릭터나 이어하기를 실행하지 않습니다.
- 슬롯에서 Esc, 패드 취소, 화면의 타이틀로 버튼으로 복귀합니다. 삭제 확인 상태에서는 취소가 확인창을 먼저 닫고 기존 삭제 버튼에 포커스를 돌립니다. 시작 이야기 다시 보기 종료 시 이전처럼 슬롯 화면으로 복귀하도록 한 번만 소비하는 복귀 상태를 기록합니다.
- 슬롯 PNG는 좌측 그림이 y=827까지만 존재하고 그 아래 114px은 투명합니다. 기존 뷰가 투명 띠까지 화면에 배치하고 별도 가로 바가 덮는 구조였습니다. 원본에서 좌측 783×827 그림 영역을 UV로 읽고 로고 패치를 해당 좌표에 합성합니다. 화면 안에 비율을 유지해 하단에 맞추고, 우측은 슬롯 패널이 담당합니다. 가로 Footer 오브젝트를 제거하고 기존 남색·금색 버튼을 그림 하단, 조작 안내는 슬롯 패널 안에 배치합니다. 기존 ScrollRect·포커스·자동 스크롤·단일 행 라벨 및 슬롯 저장 구조를 유지했습니다.
- 승인 UI ZIP F:/Downloads/Limitless_remodeling/LIMITLESS_UI_Components_20261202_REVIEW.zip SHA256 6d2c8a45fe2fecb5fcb12b7cf51ea0442b11ccc8d1f1b8cc75ad76580840cfea. ZIP CRC 및 납품 체크섬으로 대조한 제목 부품 3개의 원본 바이트를 사용합니다.
  - title_Base.png b3def4e57c784e1a22bf5574a3a4495736819cbf32a13927244787ca91f76063
  - title_LogoRegion.png 9ecaa3ed71b710cd62ccdc0804e8c3e33324b088fdf6cd61e1ffd43de63aaad9
  - TitlePrompt_Opaque.png 5e7fc01d1359a1b49530742f6e1fcc28294285bca5211c7afa1a2c1ff8ef6562
- 신규 휠체어 슬롯 일러스트는 이전 Manifest 2건 불일치에 따라 HOLD를 유지합니다. 기존 슬롯 PNG·로고를 수정하지 않았으며, 승인 타이틀 부품 외 신규 원화 추가 0입니다. #85 HOLD, 개인 Save/UserData 보호, main 병합과 원격 Push 없음.

## 표적 검증

- 로컬 제품 87d73644c95c45ce9035009f0c6cdc3a128c3050, 브랜치 codex/restore-title-20261203.
- Unity 6000.6.5f1 D3D12 격리 숨김 배치 종료 0, C# 오류 0, 표적 21 PASS. 실제 Bootstrap 최초 독립 타이틀 및 승인 그림/로고, 가상 키보드 Enter/Esc·가상 마우스 왼쪽·가상 패드 확인/Start/취소, 눌림 동안 유지와 해제 후 전환, 동일 입력의 슬롯 실행 방지 확인. 마우스 뒤로 버튼은 포인터 클릭 UI 이벤트로 검증했습니다. 첫 실행의 GameView 포커스 라우팅으로 가상 키보드가 전달되지 않아, 재실행에서 격리 테스트 메모리 설정만 재정의했습니다. 제품 입력 설정은 그대로입니다.
- 슬롯 마지막 행 자동 스크롤 및 포커스, 휠 이벤트, 단일 행 버튼, 삭제 확인 취소, 인트로 다시 보기 후 슬롯 복귀, 합성 v1 슬롯 이어하기 확인. 생성 및 삭제 실행은 직전 제품 표적 결과를 유지하며, 이번 검증은 연결된 코드 변경 및 취소 경로를 중심으로 수행했습니다.
- 1280×720과 1440×1080 렌더에서 그림 종횡비를 확인했습니다. 슬롯 그림은 좌측 화면 하단까지 닿습니다. 1280×720 좌측 하단 590px의 최하단 행은 수정 전 1색, 수정 후 580색입니다. 4:3에서는 타이틀 위아래와 슬롯 그림 위에 여백을 두어 원화 구성과 인물 전신을 유지합니다.
- 증거는 Temp/TitleRestoreQA20261203에 있습니다. 타이틀 Title_16x9_UnityOffscreen.png·Title_4x3_UnityOffscreen.png, 슬롯 Slots_16x9_UnityOffscreen.png·Slots_4x3_UnityOffscreen.png·Slots_Last_16x9_UnityOffscreen.png, 실제 Bootstrap 플레이 렌더 전후 비교판 Slots_BeforeAfter_UnityOffscreen.png (SHA256 e86443bc4b0e8e74700cda9f3014831ded9dbae05092d154bcee95a08cf70daf), Unity_Routed.log. 비교판은 실제 Bootstrap 오프스크린 카메라 렌더이며 실제 GameView 창 캡처 및 물리 입력은 미확인입니다.
- 남은 확인은 실제 GameView와 물리 입력, 신규 휠체어 일러스트 수정 납품의 Manifest 재검수입니다. 개인 저장소에는 접근하지 않았고 QA의 제품 파일 임시 교체는 복구했습니다.
