# Chapter4 전류살쾡이 v2 표적 검수 — 2026-12-09
**PARTIAL / UNITY_NOT_APPLIED**
- [Codex a4654bee](https://github.com/HappyPaul812/Project-Limitless/commit/a4654bee947def36c62522ca929910f5d0a0b614), [Issue #135 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7540686045) 직접 확인.
- 기존 ZIP 실물 SHA256 d01db6998626d307afd3cf5a3a781a33e42c9b3c2bafdf6d0f3f75c0572e7413. 몬스터8 v4 공통28, 기본20, 기존 보호 파일 총75 바이트 KEEP. 다른 몬스터 변경0. 전기발톱/충전/피격/쓰러짐/펫 폼·습격/남향 KEEP. 이전 수정 대상/문서 별도 보관.
- 동/서 대기4+이동6 및 GIF 각2: 잘못 붙은 이름을 바이트 유지 교환. 우향 East, 좌향 West 비교판 확인. 기존 반전 파생과 공격 참조 이동은 기존 범위 보존.
- 신규 북향 후면 10 PNG: 대기4·이동6(신규 중립1+보행5); 마젠타 키 제거. 실제 후면 시트의 2×2 분할 GIF 재조립 후 분리. 꼬리 끝이 발보다 낮아 발점 추정 앵커 사용. 북/남 동일 오류 해소. 좌우 교대 발·기존 원화 디자인/카메라 정합 HOLD.
- 신규 돌진 8 PNG: 준비2/가속2/타격1/감속2/복귀1. 기존 발톱 포즈 재배열 없음. 생성 원본 체크무늬 배경 팔레트3색 분리, 먼지·전격·의도된 접지 그림자 보존. 원본 대비 눈/장갑/꼬리 세부와 배경 경계, 회복 자연스러움 HOLD. 실제 프레임 비교판 확인, 신규3 GIF 디코딩 4/6/8 프레임 및 모든 시간 검증. 활성15 GIF 재디코딩, 기존 일부 연속 중복 포즈는 긴 duration 합산(보호).
- 512 RGBA, PPU256/pivot(0.5,0.125) 후보, 128/64/40px 오프라인 축소판. 실제 제품 카메라/타격 이벤트 및 Unity 미검증.
- ZIP LIMITLESS_Chapter4_CurrentWildcat_v2_TARGETED_REVIEW_20261209.zip 27,424,184 bytes SHA256 2b30cd82bc1300bed4abdb440caef019fc145606d03da0978895b721e20adb51. CRC190/190 Manifest188/188 SHA189/189 PNG147 GIF30(활성77 PNG/15 GIF); SHA 자체 참조 없음. 대화 납품, GitHub 바이너리 등록 없음. 본편/main/Save 변경0.
