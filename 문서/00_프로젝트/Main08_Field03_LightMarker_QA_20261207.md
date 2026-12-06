# Main08 Field_03 의문의 빛 조사 위치 수정

2026-12-07 · 기준 `efe94385` · 브랜치 `codex/main08-light-marker-20261207` · 제품 `7b867393d641daf3ebb4b04d0ae27c3c96e3046d` · `LOCAL_COMMITTED / REMOTE_NOT_PUSHED`.

기존 VFX 적용 제품 `47fca3a3`는 빛과 Main08 목표 좌표를 (0.4, −3.55)로 옮겼지만 Main08 조사 원을 그리지 않았습니다. Main08 완료 후 자동으로 시작되는 Main09 첫 목표의 흰 조사 원은 옛 좌표 (2.4, −4.1)에 남아 감시인 (2.85, −4.55)과 겹쳤습니다. [Issue #124 실제 플레이 보고](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7404989110).

- Main08 발견 트리거 (0, −5.2)와 대사 순서, 안정 ID, 저장 구조를 유지했습니다. 조사 단계의 흰 원, 문구·거리, 0.55 WU 입력 범위는 VFX Transform을 기준으로 합니다.
- 조사 완료 시 Main08 표시와 목표 등록을 내립니다. 이어지는 Main09 첫 목표는 VFX와 공통 좌표를 사용합니다. 감시인 위치와 대화, 이후 Main09 단계, 기존 지형·Collider, #85 HOLD 및 승인 VFX 원화를 보존했습니다.
- VFX PNG SHA256 `352e6163fc9fdd3ab3b76d4e337959a16c0b22512d699d91590c4402fb95731b`. 개인 Save/UserData·Discord, 원본 Editor 포커스, 원격 및 main을 보호했습니다. 전체 회귀는 실행하지 않았습니다.

## 표적 검증

격리된 Unity 6000.6.5f1 Field_03 Play Mode에서 표적 26 PASS, C# 오류 0건. 합성 슬롯을 사용했습니다.

- existing objective stable ID
- real Field_03 player/camera
- enter original deep trigger starts discovery
- visible first frame before Miel
- original Miel subtitle after VFX
- discovery alone does not complete objective
- discovery saved to synthetic slot
- navigation and HUD use current investigate goal
- unchanged grave guard and disjoint radii
- 2.5-WU centre turning footprint free of solid colliders
- 1.5-WU approach width clear
- VFX does not occupy collision space
- visible ring, VFX and navigation share one transform
- white ring matches input radius with no active duplicate
- presenter distance uses light center
- all 8 product frames and 2x2 WU bounds
- restored revealed scene without replay
- nearest target is grave guard
- input callback near grave guard opens only NPC dialogue
- no NPC prompt at investigate position
- outside white ring does not inspect
- input callback investigates, completes existing quest and removes VFX
- completed Main08 ring and target are cleared
- next Main09 trace is at light, not grave guard
- completion and no stale reveal in saved data
- completed revisit no VFX or duplicate

배치 종료 코드는 0입니다. 이전 적용에서도 기록된 Unity Search 초기화 범위 예외가 1건 있었고, 표적 검사는 모두 종료됐습니다.

숨김 배치에서는 실제 카메라와 Canvas를 오프스크린 렌더링하고 제품 상호작용 콜백을 호출합니다. 물리 키보드·게임패드 입력, 휠체어 직접 주행 및 원본 Game View 육안 검증은 후속 수동 확인 항목입니다.

## 로컬 증거

`Temp/Main08LightMarker20261207/`에 보관했습니다.

- `After_Miel_16x9_UnityOffscreen.png` · SHA256 `a3e09c8b84ecaef1dee56a775936336d71bd9f1d63971c3e4632096dfd4e1c19`
- `After_Field03_16x9_UnityOffscreen.png` · SHA256 `077a2ec0b38123390b4dc8c2824436cff4977c804d13098096043c13675a74bf`
- `After_Field03_16x10_UnityOffscreen.png` · SHA256 `94acbd2fadf3f1989be34096bee7e4d12e02cdcd5a57c8299037f8d110198b5d`
- `After_Guard_16x9_UnityOffscreen.png` · SHA256 `0c93a68ed3b9f41856e015fe401b4a789122fe9c74602a4947b74a0e7ae0a8f8`
- `Main08_InsideRing.png` · SHA256 `2398e29c975afed249d4bde4dac9bf39aeb83d7147be79ef0fec77edf022e114`
- `Main09_Handoff.png` · SHA256 `7840c2271331eda0fc19deb77bdf2b6e607eea22d5b95a5a8cb24fd748d9dd9f`
- `Unity_Targeted.log` · SHA256 `f898bce8e8b453d514c1bb4fa16dbdcb17cc7027f02c38ca9d8faac175a14e22`
