# 저장 슬롯 UI 및 휠체어 일러스트 검수 · 2026-12-03

## 신규 일러스트 ZIP — 기술 검수 FAIL, 적용 HOLD

- 실물 F:/Downloads/LIMITLESS_SaveSlot_Wheelchair_Art_20261203_REVIEW.zip, 3,715,222 bytes, SHA256 90b66c8d89037ef42be58e8abb2ce89ab7aa8ba1c961ec031ed61c7ddd07f824. CRC 7/7, SHA256SUMS 6/6, PNG 디코드·규격 4/4.
- 제품 후보 Art/SaveSlot_LeftIllustration_Wheelchair.png는 777×807 RGBA, 알파 255, SHA256 c435079deb1bb426ac0b614c0e9ce26b31847880828ec9a1576b24046c5c369f. 후보는 로고가 포함된 불투명 패널입니다. 승인 LogoRegion과의 실제 중복 및 화면비별 전체 표시는 재납품 후 검수해야 합니다.
- Manifest 5/7 일치. Manifest에 기록된 자기 파일은 1,881 bytes·SHA256 0fef87dfb4b5fa07478ca951b111c4e2d4809ca23111d1047a31e7b9d2ea01ff이나 실물은 2,182 bytes·e89b4409e0e3dba9ff505cc7cbb3d3585fd595388c946081241fc81db5832b37입니다. SHA256SUMS.txt는 568 bytes가 일치하지만 기록값 a7e396598d51cac9abc78f12e61c95b1ddd650b6b8bafc1bec10ab939451b04f와 실물 SHA256 37a8ab2d7be5cbf8b61a39e6db098db4ce23a4b6554f1d25e4922408655c595f가 다릅니다. 재납품에서는 매니페스트의 파일 목록을 그 자체와 체크섬 파일을 제외한 내용물로 구성하고, 최종 Manifest 해시는 SHA256SUMS에 기록하면 순환 참조가 없습니다.
- 신규 PNG를 제품에 가져오지 않았습니다. 기존 좌측 원화와 LIMITLESS 로고의 코드·파일, 다른 화면 원화는 그대로입니다. 납품된 Before_After는 오프라인 합성입니다.

## 저장 슬롯 UI

- 기준 6bee3b4baa89764d4b87fec1770fe590db71f242. 제품 a0f97dd7265a4733f0015aa09af4a36d7b74c091, 브랜치 codex/save-slot-ui-20261203.
- BootstrapLoader에서 슬롯 프레임 하단과 목록 뷰포트를 확장하고 하단 바를 축소했습니다. 행의 높이·간격과 콘텐츠 높이를 같은 상수로 계산합니다. ScrollRect/RectMask2D, 휠·드래그 전달, 포커스 행 자동 스크롤을 계속 사용합니다.
- 새 캐릭터/이어하기/사용 불가의 단일 행 라벨을 사용합니다. 시작 이야기 다시 보기와 조작 안내를 하단 바 중앙선에 정렬했습니다. 배경 클릭 시 탐색 포커스를 유지하고 삭제 확인 후 다시 만든 목록에서 해당 슬롯으로 포커스를 돌립니다.
- 기존 생성·삭제·이어하기 콜백, Save 형식, 원화 파일을 보호했습니다. Unity 6000.6.5f1 고정. 개인 Save/UserData 보호, #85 HOLD, main 병합·원격 Push 없음.

## 표적 검증과 비교 근거

- Unity 6000.6.5f1 숨김 배치, D3D12, 실제 Bootstrap 씬과 별도 합성 v1 슬롯. 수정 후 종료 코드 0, C# 컴파일 오류 0. 오른쪽 5개 행과 양의 스크롤 범위, 단일 행 버튼, 마우스 휠·드래그 UI 이벤트, 가상 패드 D-pad 이동, 마지막 행 자동 스크롤·포커스, 삭제 취소 포커스 복귀, 기존 이어하기 및 삭제 실행, 새 캐릭터 생성 화면 진입 확인.
- 가상 키보드의 방향키 입력으로 Navigate가 발동하지 않아 방향 UI 이벤트로 동일 선택·스크롤 경로를 검증했습니다. 물리 입력 및 확인 버튼별 장치 실물 검증은 남았습니다.
- 배치 Editor의 ScreenCapture는 출력하지 않았습니다. 비교판은 Unity에서 실제 Bootstrap UI를 Play Mode로 실행해 카메라 타깃으로 렌더한 결과입니다. GameView 창 캡처는 미확보입니다. 승인 기존 좌측 영역과 로고를 포함한 597×630 비교 범위에서 변경 픽셀 0.
- 1280×720 최초 위치와 마지막 행 포커스, 1440×1080에서 기존 원화와 5개 행·하단 바를 확인했습니다. 4:3에서는 기존 원화의 늘어나는 배치와 목록 하단 여유가 보입니다. 보류한 신규 휠체어 원화의 화면비별 잘림·왜곡 검증은 재납품 후 진행해야 합니다.
- 증거 폴더 Temp/SaveSlotQA20261203. 전후 비교판 SaveSlots_BeforeAfter_UnityOffscreen.png (SHA256 b885486f50bca82b3d88aa2bbf501b9248743b597265e496ffdd0de931ec35f9), 마지막 위치 After_Bottom_UnityOffscreen.png, 4:3 After_4x3_UnityOffscreen.png, 로그 After_offscreen.log.
- 다음 작업은 Manifest 수정본 재검수, 승인 LogoRegion 중복 없이 후보 원화 배치, 실제 GameView와 물리 장치 표적 확인입니다.
