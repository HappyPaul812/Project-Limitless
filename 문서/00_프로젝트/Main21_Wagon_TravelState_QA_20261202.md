# Main21 접근 가능한 마차 이동 상태 검수

- **PASS · 무결성.** `F:/Downloads/LIMITLESS_Main21_Wagon_TravelState_Targeted_REVIEW_20261202.zip` 18,517,660바이트, SHA256 `e940095b8d5e97489df4b3d9aa97066c3821254f2339a54701149aefb5cdf8a1`. CRC 19/19, 체크섬 목록 18/18, 방향 PNG 4종의 Manifest 및 OfflineQA 해시 일치.
- **PASS · 방향·기존 요소.** 실물 East 오른쪽, West 왼쪽, North 위, South 아래. 각 방향에 말 2필. North/South는 직전 v4와 바이트 일치. East/West 주행 상태에는 천막과 닫힌 후면 패널이 보입니다. North는 내부 일부가 보여 천막 가림 범위가 달라집니다.
- **PASS · 제품 참조.** ZIP의 RampOpen, RampClosed 및 말 하네스는 현 제품과 각각 1254×1254 및 바이트 일치. SHA256은 순서대로 `dab25ee7b6c2ffa6f34e7e983048f5911a37212f09a8165ad0db27ba8808a837`, `43cdfd044ba2048e49836153df48b5bab113ae6c80a8cd41d0de5539c1148a9b`, `562dac94aebd10baea05e5fad6d0d3a9f186c15452c41ada83e41773d4d47d8e`. 내부·승하차 가이드도 저장소 기존 문서 이미지와 바이트 일치.
- **PASS · 도면상 수용.** East/West 전개 참조에 휠체어 2대와 고정점, 일반석 4개, 별도 운전석이 보입니다. 후방 전개 램프와 순차 진입·회전·고정 순서는 가이드에서 확인했습니다.
- **PARTIAL · 실제 승하차.** 전개 참조의 중앙 통로와 고정점은 보이지만, 첫 휠체어를 고정하고 좌석 4개를 펼친 상태의 유효 폭과 두 번째 휠체어 회전·접근 여유, 램프 기울기와 승하차 간섭은 치수나 동작 증거가 없어 확정할 수 없습니다. 제품은 램프 스프라이트를 교체하는 연출이며, 기존 안내문은 동료 좌석 3석으로 표기합니다. 이번 검수에서는 양쪽 모두 변경하지 않았습니다.
- **비교판.** `Temp/Ch3Closeout20261202/WagonTravelStateQA/Main21_430px_TravelState_QA.png`. 제품 Main21 UI의 1280×720 기준 800×430 영역과 종횡비 유지로 각 1254×1254 원화를 430×430에 표시한 오프라인 비교입니다. SHA256 `222bb200f1fec845cf9aa87a17fc94b42d51685ef8efad21736a1517021e5cdb`.

**HOLD — 실제 승하차 검증 미완료, Unity 적용 금지.** Unity 프로젝트 6000.6.5f1. 치유의 빛 II PASS 유지, Main28 간헐 정지 원인 OPEN(동일 체크포인트 완주 PASS 유지), Issue #85 HOLD. 승인 자산·개인 Save 미변경.
