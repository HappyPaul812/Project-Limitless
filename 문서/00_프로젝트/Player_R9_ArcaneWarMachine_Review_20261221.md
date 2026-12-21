# 2026-12-21 플레이어 R9 9종 및 마도기신 실물 통합 검수

대표 승인 전 Unity 적용 금지. 검수 판정은 후보 단위이며 기존 승인 수량을 변경하지 않는다. 기존 승인 치유사 1종, 미승인 9종, HOLD 40종 및 챕터4 몬스터 7/8 승인 상태 유지.

## 플레이어 후보 판정 (0 PASS / 6 PARTIAL / 3 HOLD)

| 후보 | 판정 | 실물 확인 및 잔여 결함 |
|---|---|---|
| Physical_Fighter_Female | PARTIAL | Attack01/04·Skill04 251/198/196px 변경. 차체와 착석부·앞바퀴 일부 보강. 공식 둥근 차체·등받이·착석 일관성 및 Attack02/03 미해결. 납품 GIF는 128px 2개(40px 독립 축소 검토). |
| Physical_Guardian_Male | PARTIAL | Attack01–04 66/45/61/71px 변경. 방패·그립 하이라이트 일부 개선. 공식 방패 외곽·차체·착석 불일치, KO 미납품. |
| Intellectual_Mage_Female | PARTIAL | Attack02–04 109/109/107px 변경. 금색 지팡이 축과 연결 보강. 공식 머리 장식·청색 매달림 장식·손 그립 미완, Attack01 미수정. |
| Intellectual_Marksman_Male | HOLD | KO 106/78/89px 변경. 이전 반려 후보 기반, 금색 장식 가필에도 공식 청색·금색 망토/의상·실루엣 불일치 지속. |
| Hearing_Fighter_Male | PARTIAL | Attack01–04 125/142/126/142px 변경, 알파 동일. 적색 방패 금색 윤곽 보강, 공식 방패 외곽과 공격 자세 미해결. Skill 미납품. |
| Hearing_Healer_Female | PARTIAL | Attack01–04 73/90/83/82px 변경. 성구 연결 일부 개선, 길이/원형 적색 십자 장식/그립 일관성 미완. |
| Hearing_Healer_Male | PARTIAL | Attack01–04 85/82/83/88px 변경. 금색 축 연결 보강, 공식 장식 형태·길이·손잡기 미완. Skill 미납품. |
| Visual_Mage_Male | HOLD | Skill04의 이전 TARGETED9 대비 84px 변경(알파45), 최신 FINAL2 v5 대비 887px 차이. 기존 원형 장식 연속성 퇴행, 새 타원 장식과 공식 청색 매달림 장식·그립 미일치. 최신 v5 후보 보호. |
| Intellectual_Healer_Male | HOLD | Attack01–04 이전 TARGETED9 대비 86/87/96/99px 변경, 최신 FINAL2 v5 대비 927/1042/1119/995px 차이. 이전 v4 기반으로 최신 원형 성구 일관성 퇴행, 공식 장식·그립 미완, Skill 미납품. |

실제 R9 ZIP 9개 CRC 정상, 112/112 항목 각각 대응 풀린 폴더 바이트 일치. 30개 128×128 PNG 및 30개 pcraft 내부 CRC 정상, 원본 raster + 국소 brush raster 2층, composite/preview.png와 내보낸 PNG 30/30 픽셀 일치. GIF 26개 디코딩 정상(Attack/Skill 4프레임×120ms, KO 3프레임×250ms, 각 고유 프레임 확인). 공식 512px 원화, 실제 전후 PNG, GIF 및 40px 축소 대조. R9 내부 별도 SHA 목록 미포함으로 실제 ZIP 자체 SHA 및 풀린 파일 대조 사용. 이전 기준 TARGETED9 SHA 8772518cfee93fb8e65c5720609e5b754f435ad91416784f8fe73fbadca53e31, 최신 FINAL2 v5 SHA f7da5b923ce32cd44c54e86b4e68d28a97a5ecfb22104ef4a41d967c68dc7303.

### 실제 파일 SHA256

| 파일명 (PhotoCraft 폴더, _R9_REVIEW.zip 공통) | SHA256 |
|---|---|
| Hearing_Fighter_Male | e9fefeb23f1188f5c57c8f1967bc9752b5ddcaa92564f73f5b1bca7bf50aecfb |
| Hearing_Healer_Female | 8013105c5ff0307fc2018e72ca4dd3db0c04b59df11b2a6fc63ee8777d382053 |
| Hearing_Healer_Male | cec1983a7de2407a488f6e918cfb5ec7b412742771b36f6def84f10b60becbca |
| Intellectual_Healer_Male | 2f6c944e1c8e1acd894cf6dbfc1aaf240b5a032ae46354cdf1a7491f6c467943 |
| Intellectual_Mage_Female | bf758d0ec4d6502e6ba1c647db6f48f865af27c53c02c247a505e02d210e9ac5 |
| Intellectual_Marksman_Male | b6fe7816e18eff888e0490a8897ccfa57c3da7f5e639fb1ea17b1d79d7a11284 |
| Physical_Fighter_Female | 1f9c86b490ec1f376a163343484ab6c4a4c3586c1864c30d00d477f45c3b7cd3 |
| Physical_Guardian_Male | 7dbdd1dfe56741eb14ae5a9e32e11e3ec8a4d4726732985e2fbcf20ae5238820 |
| Visual_Mage_Male | 6dc115e726ab028a1f3a06ad9fca0c9944fe6dc66fe3a7d6d2338f4665207f65 |

## 마도기신 — PARTIAL

실물 LIMITLESS_Chapter4_ArcaneWarMachine_TARGETED_REVIEW_20261221.zip SHA256 be5cae69e7582fa141e43cc6eaf9c6517359709b79b4472b81215e160f7752de. CRC 243/243, 내부 SHA 242/242, 후보 프레임 manifest SHA 116/116, 512 RGBA y448 기준, GIF 51개 디코딩 정상. 27 본체 모션 3~6프레임×100ms, 분리 VFX 6종. v4 보호 파일 40/40, 기본 후보 프레임 16/16 일치.

- PASS: 공식 갑주·거대 주먹·청금 망토·후광/갈라진 뿔 유지. 4방향 이동(북향 후면 링, 남향 전면 마스크, 동서 측면 및 보행), 대기, 피격, 1페이즈 쓰러짐.
- PASS: Iron_Fist, Electric_Release, Shockwave의 공격 동작 및 분리 VFX. 기획상 Electric_Aim은 무피해 고정 대상 예고인데 40px에서 대기와 차이가 작고 01/02 주먹 자세 유사, 발사 예고 가독성 PARTIAL.
- PASS: Phase2_Transition, Phase2_Idle — 주황 발광뿐 아니라 후광 초승달의 형상/폭 변화. Heavy_Smash, Phase2_Shockwave, Phase2_Overload(양손 모음 및 후광 확대), Short_Circuit(분홍 방전), Crush, Phase2_Hit.
- PASS: Power_Cutoff, Core_Exposure, Core_Exposed_Hit, Core_Exposed_Heavy_Smash/Crush/Shockwave, Core_Recovery 등 개폐와 노출 유지. 기획상 1100 이하 전환, 과부하/단락 분기와 차단 이후 다음 직접타 2회 노출을 시각적으로 표현. 실제 Runtime 턴·상태 기능은 미검증.
- PARTIAL: Phase2_Defeat 마지막 암전 및 양 주먹 내려놓기 표현은 확인되나 40px에서 여전히 대기와 가까운 높이·외곽. 쓰러짐의 실루엣 구별 강화 필요.
- 연결부 PNG 동일 6/6: 전환03→P2 Idle00, Aim02→Release00, Overload03→Short_Circuit00 및 Power_Cutoff00, Cutoff03→Exposure00, Recovery04→P2 Idle00. 별도 Core_Exposed_Defeat 미납품; 사망 분기 런타임 연결 확인은 대표 승인 이후. 전용 후보를 임의 요구하지 않음.
- 실제 GIF 및 공식 비교 128/64/40, VFX 합성 시트를 열어 검수. 두 미결 사항만 보완 대상으로 남김.

## 원본 보호

- 승인 Physical_Healer_Male_Connector_REVIEW.zip SHA e714c7279bca6cc25198476c4a3e4d3b24c63358f39e59809cb97c0e02c59aa3 승인본과 동일. CRC 정상, 풀린 13/13 바이트 일치. 이전 Protected_before.json의 70/70 파일 현재 SHA 일치.
- PHASE1~6 원본 ZIP CRC 정상, 내부 SHA 총 956/956, All50_HoldRegister 50개 ID 확인. 승인 치유사 및 R9 대상 9개를 제외한 40개 HOLD는 납품 대상에 없고 원본 변경 없음. 기존 513픽셀 정리 중 R9 겹치는 5개 프레임 283픽셀 전부 보존(변경 0).
- 기존 승인 몬스터 7개 ZIP SHA 재계산 모두 승인 기록과 동일. 기존 PASS 재판정/재작업 없음.
- 10개 후보 실물과 공식 원화, GIF 검수 완료. Unity/원화 변경, main 병합/직접 변경 없음. 대표 승인 대기. 로컬 main 65286c9817ffff461db07886aa69579bb7a89b53.
