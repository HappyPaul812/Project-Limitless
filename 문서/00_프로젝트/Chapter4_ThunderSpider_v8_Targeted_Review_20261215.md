# Chapter4 뇌철거미 v8 표적 동작 검수 — 2026-12-15

**PARTIAL / UNITY_NOT_APPLIED / MAIN_UNCHANGED**

- Codex 58f069f6 원격 조회 422. [Issue #135 최종 검수 원문](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7724560304) 확인. v7 입력 SHA256 da1656682da23031c11eb5a02d45a5410532d492c2803c27980aa4a5d914af1a.
- 지정 범위만 수정: 동·서 이동 각4, 일반 사출02/03 및 전기사출03, 충전04, 펫02/03/04 = PNG15 및 활성 GIF6. 기존 공식 측면 원화의 연속 역 TPS 변형(보이는 다리4개의 힙·무릎·발점과 핵/장갑 고정 제어점), 사각 영역 절단 방식 미사용. 신규 손작화 아님. 서향은 동향 반전. 가려진 다리와 실제 접지 검증은 HOLD.
- 일반 사출 상체 상승/앞다리 뻗기, 전기 사출 낮은 자세/다리 지지, 별도 거미줄 VFX. 충전04 중간 자세, 05/00 원본 바이트 유지. 펫02/03/04 동일 0.78 배율, 경로와 관절 자세 및 접촉 스파크 분리. 00/01/05 비변경이므로 진입/퇴장 구간 기존 배율 차이 유지.
- 지정 외 기존 바이너리170 byte KEEP, 기본20 포함, 북향/Hit/Defeat 및 기존 PASS 프레임 유지. 기존 최초 검수 ZIP과 동일한 바이너리105개 확인. 변경 PNG15의 전체 알파 경계 내부 완전 투명 열0; 이 지표가 모든 국소 틈/해부 품질을 보증하지는 않음.
- 6 GIF 재디코딩 4/4/5/6/6/6 frames, 각100ms, 전후 동기 GIF 및 디코딩 비교판 제공. 실시간 시각 재생 관찰 및 실제 Unity 접지/카메라/이벤트 검증은 미수행. PPU256, pivot(0.5,0.125) 기존 후보 유지. 최종 미술 PASS 아님.
- ZIP LIMITLESS_Chapter4_ThunderSpider_v8_TARGETED_REVIEW_20261215.zip SHA256 7b83534a832e70db48178b701401ab346916b1bdbd747e72fa524270c0f7f41c. CRC222/222, SHA221/221, Manifest220개 payload 및 자체 문서2 일치, 활성65 PNG/15 GIF. ZIP 대화 납품. Unity/main/Save 및 다른 몬스터 변경0.
