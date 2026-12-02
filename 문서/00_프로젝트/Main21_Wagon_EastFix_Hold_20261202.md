# 접근 가능한 마차 East 방향 수정 및 원본 대조 — 2026-12-02
[최신 Codex 검수](https://github.com/HappyPaul812/Project-Limitless/issues/130#issuecomment-7342008443) 확인. 이전 검사 ZIP SHA256 6cdeff59c1664ed3fd7b92ec359ca04e64c54666a4a74b5d093daffde60430ee 실물 일치. East만 신규 우향 PNG로 교체, North/South/West 원본 바이트 보존. 1254×1254 RGBA 4종, 두 필, East SHA256 e7b8d68270e00694705f20f6adf66547f114159263d75699559962cb112f6927. 방향 육안 PASS. 외곽 최대 alpha1.
## 원본 대조
기존 12-01 v4 ZIP Reference의 650×650 축소 PNG 및 650×488 내부도 확인. 실제 원본 1254×1254/1448×1086과 다른 참고 이미지 사용이 불일치 원인, 축소 발생 경위는 미확정. 기존 Art v1 ZIP 실제 바이트를 현재 원격 main Git blob과 대조3/3 일치:
- Unity/Client/Assets/_Project/Art/Story/Main21Carriage/V1/Wagon/Accessible_Wagon_RampClosed.png, SHA256 43cdfd044ba2048e49836153df48b5bab113ae6c80a8cd41d0de5539c1148a9b, blob 047b56c8117b85e643bb1761808e31ab13e9bc9b.
- 동일 경로 RampOpen.png(Accessible_Wagon_RampOpen.png), SHA256 dab25ee7b6c2ffa6f34e7e983048f5911a37212f09a8165ad0db27ba8808a837, blob 731a6346990cad637c8c8ca8a2e38c9e40d4799c.
- V1/Reference/Horse_Harness_Walk_3Frame.png, SHA256 562dac94aebd10baea05e5fad6d0d3a9f186c15452c41ada83e41773d4d47d8e, blob a365f169dc1f023ef4d2e51fd01d733a6ceaa6a8.
모두 1254×1254 RGBA. 최신 Codex 제품 651ac5944dc1c6fb734c39bdade4eee27c192bc7 원격 조회 404, LOCAL_COMMITTED/REMOTE_NOT_PUSHED. 최신 로컬 실제 제품 바이트 확보 실패, 동일성 HOLD. 원격 main과 최신 로컬을 구분.
## 남은 미술 문제
East/West 지붕이 없는 내부 도해처럼 보이고 램프가 전개된 외형이라 북남의 천막 및 닫힌 주행 상태와 불일치. 기존 승인 부분 보호, 무단 수정 금지. 신규 승하차 개념도에 휠체어2/접이식 일반석4/별도 운전석 표시, 실제 여유 폭/회전/램프 경사/고정 동선 미실측. 실제 파일의 430/128px 공통 캔버스 비교판 제작, 실제 게임 월드 배율 미검증. 생성형 제품 비교판 제외.
## 보관용 HOLD ZIP
LIMITLESS_Main21_Wagon_EastFix_HOLD_20261202.zip, 16874443 bytes, SHA256 375fe97d93658ac62400896c6d8faf1e4655a9641e6f0334a351bf78169bce98. CRC17/17, SUMS16/16. 실제 후보4/원격 main 참조 및 과거 도해/개념도/비교판/QA/Manifest 포함. 정식 합격 검수용 또는 Import용 아님.
**DIRECTION_FIX_PASS / TRAVEL_ART_HOLD / LOCAL_PRODUCT_REFERENCE_HOLD / UNITY_NOT_APPLIED**. 기존 승인 자산, Main21, Unity/Scene/코드/main 변경0. 최신 로컬 원화 독립 PNG/경로/SHA 및 실제 배율 확인 필요. 추가 Codex 호출0.