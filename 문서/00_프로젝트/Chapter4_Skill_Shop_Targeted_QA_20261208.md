# Chapter4 스킬·상점 최종 표적 검수 (2026-12-08)

기준은 기술 검수 `a6257f39`, 미술 승인 `4515b801`, 정정 인계 `0233859f`입니다. 제품 반영은 로컬 `codex/chapter4-content-20261208`의 `04662e6c755dd1dc383f1a2a7b0eef044ba3ad8c`입니다.

## 스킬30종 — ZIP PASS / Unity PARTIAL

- `F:/Downloads/LIMITLESS_Chapter4_Skills30_FINAL_TARGETED_REVIEW_20261208.zip` SHA256 `8ef7b264e7d13974c511465a6c61f4a44d85cfdf4f1c65e17c9c613bfea1b345`. CRC 68/68, Manifest 66/66, SHA256 67/67, PNG 구조 및 디코드 PASS. 직전 납품과 아이콘 30종·VFX 5종 바이트 일치.
- 관통 사격 투사체 00~07 각각 32×32 RGBA, 좌우 2px 완전 투명. 명세는 20FPS, 32PPU, 중심 피벗, Full Rect, +X 원화 및 왼쪽 진행 시 런타임 X 반전입니다. VFX 5종은 20FPS, 96PPU, 중심 피벗, Full Rect, 96px 셀입니다.
- 도발 III는 적별 다음 단일 적대 공격 3회에 적용합니다. 강제 불가 보스 기믹과 광역 공격은 예외입니다. 명세에 MP 없음·CD2·40T 유지.
- Unity에 신규 아이콘 15종 및 투사체 8프레임을 등록했습니다. 기존 Chapter3 기술 10종에 아이콘을 연결했고 Chapter4 전용 5종은 등록 상태입니다. VFX 5종 원본 시트도 바이트 그대로 등록했습니다. 투사체와 시트의 PPU·중심 피벗·Full Rect를 에디터에서 확인했습니다.
- Chapter4 기술 전투 발동, 도발 III 예외의 실전, 투사체의 20FPS 재생·방향 전환, VFX 셀 분할·재생은 런타임 검증 대기입니다.

## 잡화·스킬 상점 UI — ZIP 무결성 PASS / 최종 적용 PARTIAL

- `F:/Downloads/LIMITLESS_General_Skill_Shop_UI_FINAL_TARGETED_REVIEW_20261208.zip` SHA256 `26b3d20eab8de8e50a412faa6664acde24a60397ad55b7e0be93d6adb8cda404`. CRC 93/93, Manifest 91/91, SHA256 92/92, PNG 구조 및 디코드 PASS. 승인 원본 71종·파생 4종이 공식 재합성본의 바이트와 일치합니다. 공식 원화 26종은 SHA256, 추가 5종은 승인 Git blob과 일치합니다.
- 잡화·스킬 수정 문구는 기존 키보드·패드·휠 안내 앞에 `마우스 클릭 실행`만 추가합니다. Unity의 기존 두 상점 화면에도 클릭 문구와 승인 GuideStrip을 연결했습니다. 스킬 상점은 기존 휠 동작을 표시하고, 잡화 화면의 휠 안내는 ScrollRect 미연결 상태에 맞춰 제외했습니다.
- 공식 재합성본의 ZIP SHA256·렌더러 해시·원화 31종이 일치했습니다. 안내 영역의 적용 전 픽셀 해시는 0/54 일치했습니다. 동봉 스크립트가 `Review/General_Before_vs_Assembly_16x10.png`에서 중단했습니다. 최신 재합성본의 실제 픽셀을 기준으로 델타를 갱신해야 16:9·16:10 최종 비교판을 적용할 수 있습니다. 기존 UI 전체 적용 및 실입력 검증은 대기입니다.

## Unity와 보호 범위

- 6000.6.5f1 배치 컴파일 종료 코드 0, C# 오류 0. 배치 에디터 표적 검증에서 투사체 8개, VFX 시트 5개, 아이콘 15개, 기존 아이콘 연결 경로 10개, 상점 안내 2곳 PASS. Play Mode·실장치·해상도별 렌더링은 미검증입니다.
- 기존 제품 `37f6c5fc` 및 커밋의 씬·빌드 설정 대비 변경 없음. 개인 Save/UserData·Discord·#85 HOLD 보호. 제품은 LOCAL_COMMITTED / REMOTE_NOT_PUSHED이며 main 병합 없음.
