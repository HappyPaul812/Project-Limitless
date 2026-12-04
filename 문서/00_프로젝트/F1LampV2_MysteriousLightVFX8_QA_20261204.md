# F1 마력 가로등 v2 및 의문의 빛 VFX8 표적 검수

2026-12-04 · 작업 기준 `47cca102` · 가로등 이전 검수 `86f1de8b` · Unity 6000.6.5f1. 제품 `47fca3a356bcdf2bd36bf987992d085a72651ee5`.

## A. Chapter4 F1 마력 가로등 v2 — PASS, 제작 검수 종료

- ZIP SHA256 `779f8abc4fa2ca29bf1af11dd4370dfcd6a13d01d32a20532f68cf8613cb2bf8`. CRC 9/9, Manifest 파일별 크기·해시 7/7, SHA256SUMS 8/8, PNG 디코딩 6/6. Manifest 자신을 목록에서 제거해 불일치를 해소했습니다. SHA256SUMS는 최종 Manifest를 포함합니다.
- 정상형 `977b21335be3e4777e533adc52f69676841d48492c129b88eb879cb54445ed7c`, 고장형 `e32c460a89dbc1ca1b14ea56a9114e0f5b7fad28cb7a49d0c8b728279ec84568`. 두 원화와 비교판을 포함한 payload 전체 7개가 v1과 바이트 일치합니다. 기존 반복·혼합 배치의 미술 판정과 통행 1.5 WU·회전 지름 2.5 WU 기준을 승계합니다. 지면 v4 전환부 332px 실측 PARTIAL, 설치 시 피벗·Collider 확인, 전체 맵 제작·Unity 배치는 보류입니다.

## B. 의문의 빛 VFX8 — 원화 및 표적 런타임 PASS

- ZIP SHA256 `5d809a09618a270cb1ca4f9932b2edf7a82623564a4c6ab9aeca1a7dc0215099`. CRC 18/18, Manifest 16/16, SHA256SUMS 17/17, PNG 11/11. 256×256 RGBA 8장과 1024×512 4×2 원본 시트는 픽셀 일치합니다. 시트 SHA256 `352e6163fc9fdd3ab3b76d4e337959a16c0b22512d699d91590c4402fb95731b`.
- 8 FPS, 주기 1초. 알파 중심은 8장 모두 (127.5, 127.5)px, 합계 알파는 938,688–1,276,532이며 최대 불투명도는 253–254/255입니다. 프레임 8→1 전환에도 투명 테두리와 고정 중심이 유지됩니다. 128 PPU에서 셀 2×2 WU, 알파 영역 약 1.44–1.50 WU 너비 및 1.47–1.53 WU 높이. Chapter1 지하묘지 B1 횃불과 같은 배율에서 단단한 픽셀 실루엣과 달리 낮은 알파의 광륜·청색 코어를 사용해 마법 광원으로 구분됩니다.
- 납품 명칭은 Main11입니다. 제품의 기존 파란 Quad와 미엘 음성 ID `main08_miel_supp_008`가 나오는 장면은 Chapter1 Field_03의 Main08입니다. 해당 장면과 기존 안정 ID `field03_main08_deep_zone`를 사용했습니다. Main11 지하묘지 내부 연출은 그대로입니다.
- 기존 깊은 구역 발견 트리거 (0, −5.2)를 유지했습니다. 빛과 조사 목표를 (0.4, −3.55)로 옮겼습니다. 묘지 감시인 (2.85, −4.55)과 약 2.65 WU 떨어져 조사 0.55 WU와 NPC 대화 2 WU가 겹치지 않습니다. 빛에 Collider를 추가하지 않았습니다.
- 기존 다섯 대사 → 빛 표시 → 미엘의 “저쪽에서 빛이 났어요.”로 이어지는 세 대사 → 조사 입력 → 기존 완료 순서입니다. 중간 저장에는 선택 필드로 발견 상태를 기록하며, 옛 Version 1 저장에서는 기본값이 거짓입니다. 완료 기록을 복원하면 빛을 다시 생성하지 않습니다.

## 검증 증거

- 익명 합성 이동 경로와 슬롯으로 실제 Field_03 Play Mode를 실행했습니다. 표적 20 PASS, C# 컴파일 오류 0입니다. 기존 발견 트리거, 미엘 대사 이전 첫 스프라이트, 8프레임 재생, 새 목표 좌표와 HUD 안내, 감시인 대화, 새 위치에서 조사, 완료 및 재방문을 확인했습니다.
- 기존 Collider를 대상으로 중앙 2.5 WU 회전 영역과 조사 위치까지 1.5 WU 폭의 접근 경로를 검사했습니다. 감시인 대화는 기존 대화 반경에서 열렸고, 빛 조사 좌표에는 NPC 대화 프롬프트가 나타나지 않았습니다.
- 숨김 배치가 합성 E 입력을 전달하지 않아 최종 검증에서는 제품의 동일 상호작용 콜백을 직접 실행했습니다. 원본 GameView 창에서의 키보드·패드 물리 입력과 직접 주행은 미검증입니다. Unity Search 초기화에서 기존 범위 예외 1건을 기록했습니다.
- `Unity_Product.log`, `Unity_Before.log`, `Main08_Field03_BeforeAfter_16x9_16x10_UnityOffscreen.png`, `Main08_Field03_Runtime_8FPS.gif`, `After_Miel_16x9_UnityOffscreen.png`, `After_Miel_16x10_UnityOffscreen.png`, `After_Guard_16x9_UnityOffscreen.png`는 오프스크린 증거입니다. 수정 전 표본은 기준 코드의 원래 Quad를 실행해 캡처했습니다. GIF는 엔진에서 렌더한 8프레임을 납품 속도로 조립했습니다.
- 가로등 기존 반복·조합판 `Temp/SlotV4LampQA20261204/Lamp_F1V4_Repeat_And_Mix_128PPU.png`를 승계합니다. [GitHub #135 패키지 최종 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7403193921).


로컬 증거 폴더 `Temp/Main11LightLampV220261204/`에 패키지 로그, 원화 비교판, 오프스크린 화면 및 재생 샘플을 보관합니다. 원본 Editor 포커스, 개인 Save/UserData, #85 HOLD를 보호했습니다. 검증에는 합성 저장을 사용했습니다. 브랜치 `codex/integrated-art-loot-20261204`에서 로컬 커밋으로 제출합니다.

로컬 증거 SHA256

- `Main08_Field03_BeforeAfter_16x9_16x10_UnityOffscreen.png` · `628cbaef994172626dc775520331df920f560ec5848150d657fa36c69aa9f92a`
- `Main08_Field03_Runtime_8FPS.gif` · `ae42fe2736d16046c5e8e3d76bb585e1a2e074bff0372a0098c4e55c0fdaef98`
- `Unity_Product.log` · `4cdf8bde4c269a32d54dd9011f045c2ac555be692c976027996f174024abc7b7`
- `Unity_Before.log` · `e2bb2b4206d21db06b0cb856baf3bb53cda4ad62b7d9594bd6207f52a9f7a062`

`LOCAL_COMMITTED / REMOTE_NOT_PUSHED`. main 병합과 원격 Push 없이 제출합니다.
