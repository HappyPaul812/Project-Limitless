# 공용 설정 컨트롤러 v2 검수 및 적용

2026-12-07 · 검수 기준 `a1534d56` · 제품 `06a69a3752ffe6d3ab90eea9da51c7c06eaa15d7` · 브랜치 `codex/f1-settings-v2-20261207`.

## 납품 검수

- `LIMITLESS_SettingsController_UI_v2_TARGETED_REVIEW_20261207.zip`, 3,431,088 bytes, SHA256 `e7339054152aa9b1ff649a65635ea56042bc58c6d28f88c75f492497df5ca662`. CRC 55/55, Manifest 경로·크기·SHA256 53/53, SHA256SUMS 54/54, PNG 50/50, WEBP 1/1. 독립 RGBA 36종의 파일별 크기·알파·내용을 확인했습니다. 기준 v1 ZIP과 기존 캡처 PNG·WEBP 및 v1 패널이 바이트 일치합니다.
- 기존 방향 승인과 [a1534d56 표적 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7404247840)를 승계했습니다. 신규 상태별 파일은 효과음 포커스, 호버·누름, 드래그, 끝점, 비활성, 패드 A 안내와 기술 적용 조건을 충족합니다.

## 제품 적용

- 36개 승인 PNG를 원본 바이트 그대로 Sprite로 등록했습니다. 프레임, 행 배경·외곽선·화살표, 음소거 상자·체크, 값 상자, 슬라이더 트랙·채움·손잡이·괄호·드래그 화살표, 닫기 버튼을 전부 연결했습니다. 승인 글자 없는 PNG 위에 기존 동적 한글과 값을 렌더링합니다.
- 타이틀·저장 슬롯·캐릭터 생성·월드가 같은 `AudioSettingsPresenter`를 공유합니다. F10, 기존 Scene 전환과 모달 소유권, 패드 Start 우선순위, 환경 설정 JSON과 Audio Mixer 경로를 유지합니다.
- 슬라이더 조작 300×42와 손잡이 조작 22×36을 유지하고, 시각 손잡이는 18×30입니다. 음소거 영역은 530×46이며 닫기 영역은 기존 160×42를 포함하는 198×48입니다. 호버·누름·드래그와 현재 포커스를 구분하고 장식은 입력을 받지 않습니다. 0에서는 채움이 숨고, 100에서는 278px 전체가 채워집니다.
- 초기 표적 실행에서 uGUI Slider가 수직 앵커를 늘려 손잡이 hit 크기가 커지는 것을 확인했습니다. HandleArea의 수직 앵커를 중앙 고정하고 최종 실행에서 손잡이·트랙 중심, 클릭 경계와 두 끝점을 재검증했습니다.

## Unity 증거

- Unity 6000.6.5f1 격리 숨김 배치 **42 PASS**, 종료 0, C# 오류 0. 네 화면 진입, 효과음 포커스와 포인터 상태, 패드 A·B·Start 및 F10, 슬라이더 밖 드래그·끝점·차단, 기존 Mixer의 Master·음성·효과음·배경음, 설정 디스크 재로드를 확인했습니다. 합성 키보드·게임패드, Unity Raycaster, 실제 포인터 콜백을 사용했습니다. 물리 입력 장치와 원본 Game View는 후속 수동 확인입니다. 기존 Unity Search 초기화 예외 1건이 재현됐습니다.
- 전후판 왼쪽은 a1534d56의 기존 월드 실측 캡처, 오른쪽은 v2를 적용한 월드의 실제 카메라·Canvas 오프스크린 캡처입니다. 두 실행의 카메라 프레이밍은 다릅니다. 두 비율과 네 진입점의 적용 후 캡처는 로컬 `Temp/F1Settings20261207/`에 있습니다.
- `Settings_Before_After_16x9_UnityOffscreen.png` SHA256 `05945429abacd7164c6352d60d9f211db3ab206fbc8951959b9baf0a88e07676`.
- `Settings_Before_After_16x10_UnityOffscreen.png` SHA256 `a8c5570660c7f10136a33ceab26f419b275d9c89bdf74408b54a8dd77c94b980`.
- `Unity_Settings_V2_Final.log` SHA256 `5582d2d5d6033b968bffde042afb10e5405af7d8a01add18f58ccfac6163c502`.

의문의 빛 조사 원 제품 `7b867393`과 기존 26 PASS를 승계합니다. 개인 Save/UserData·Discord·#85 HOLD와 F1 승인 원본을 보호했습니다. 전체 회귀는 실행하지 않았습니다. `LOCAL_COMMITTED / REMOTE_NOT_PUSHED`. main 병합·원격 Push 없음.
