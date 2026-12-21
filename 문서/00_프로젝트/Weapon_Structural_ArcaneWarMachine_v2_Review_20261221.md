# 2026-12-21 무기 보완·구조 재작화·마도기신 v2 실제 표적 검수

기준 R10 검수 89a02c83 및 마도기신 v1 검수 70fa578b. AGENTS.md 제17조 준수, 읽기 전용 검수. 기존 PASS 미술은 보호 검증만 실시. 대표 승인 전 원화 Unity 적용 금지.

## 플레이어 개별 판정

| 대상 | 판정 | 실제 개선 및 잔여 미결 |
|---|---|---|
| 청각 여성 치유사 | HOLD | Attack/Skill 8개 동일한 적색 원형 십자 장식으로 교체, 그립 방향 정렬 개선. Attack01–04 기존 금색 원호/이중 자루 잔상, Skill 손 연결/길이 불연속. 특히 기존 정리 Attack03의 투명 7픽셀이 알파247~252로 재점유. 보호 결함 수정 전 보류. |
| 청각 남성 치유사 | PARTIAL | Attack/Skill 8개 공식 적색 파형 장식과 붉은 매달림 구현, 전 모션 연속성 개선. Attack04 이중 선, Skill03 손과 자루 사이 불연속·길이 편차/그립 미해결. |
| 지적 여성 마도사 | PARTIAL | Attack/Skill 8개 공식 청금 별형·청색 매달림 장식 정합성 향상. Attack02–04 기존 자루와 신규 자루 이중선, 일부 손 접점 불명확. Skill02 머리 뒤 밝은 잔상, Attack01 외곽 잔점 확인. |
| 지적 남성 치유사 | PARTIAL | 보호 Attack01–04 v5 정확 유지, Skill01–04 유사 원형 청색 보석과 청록 매달림 부품으로 개선. Skill02/04에서 손과 자루 연결 중첩, Attack 대비 끝단/그립 및 길이 검수 미결. |
| 시각 남성 마도사 | PARTIAL | Attack01–04 및 Skill01–03 공식 청색 금속 장식·청색 매달림 적용, 보호 Skill04 v5 정확 유지. 단 Skill04의 금색 둥근 장식은 앞 7프레임의 청색 방사형 장식과 불일치; Attack01/Skill01 잔상·Attack02/03 자루 이중선/그립 미결. 기존 보호 프레임은 보존하고 나머지와의 외형 계약 확인 필요. |
| 청각 남성 투사 | PARTIAL | 실제 신규 4프레임. 공식 붉은 파형 천을 어깨 연결 망토로 재구성, 검 준비→당김→베기→복귀 동작 가독성 개선, 독립 방패 임의 추가 없음. 128px 본체 높이 기존 82~90px→65~67px, 40px에서 작아지고 기존 Skill/Hit 연결 시 축척 불일치. Skill 보존. |
| 지체 여성 투사 | 미납품 (기존 PARTIAL 승계) | 요청 구조 ZIP 실제 미존재. |
| 지체 남성 수호자 | 미납품 (기존 PARTIAL 승계) | 요청 구조 ZIP 실제 미존재. |
| 지적 남성 사수 | 미납품 (기존 HOLD 승계) | 요청 구조 ZIP 실제 미존재. |

실제 플레이어 납품 6종: 0 PASS / 5 PARTIAL / 1 HOLD. 미납품 3종 별도. 기존 승인 치유사 1 및 HOLD40 승계.

## 마도기신 v2 — 표적 미술 PASS / 대표 승인 대기

- 전기 조준: 신규 01의 팔 들어올림·지지 자세와 별도 청금 표적 링/방향 표식이 실제 40px GIF에서 대기와 구별됨. 02 및 Release00 동일 경계 유지. 01/02 경고 지속은 제품 연동 시 확인할 사항이며 오프라인 합성에서 확인. 무피해 예고와 발사 구별 PASS.
- P2 패배: 01~03 무릎 굽힘→상체 기울기→지면에 완전히 눕는 자세, 40px에서 대기와 실루엣 명확히 구별. 최종 정지 후보 PASS. 두 표적 미결 해소.
- 기존 25개 PASS 모션 GIF, 후보 PNG112/116, v1 ZIP 멤버231/243 바이트 동일. 변경 4개 본체 PNG, 2개 해당 GIF 및 6개 문서; 별도 신규 VFX 및 검수 파일. 6개 상태 경계 일치 유지. 기존 7개 승인 몬스터 ZIP SHA 재확인 전부 동일. 기존 PASS 재심사 없음.
- 제품 Runtime의 경고 지속/취소, 목표 표시·패배 홀드 및 실제 상태·턴 연동은 미검증. 대표 승인 후 별도 연동. 기존 몬스터 승인 7/8 유지(이번 신규 후보 PASS는 대표 승인과 별개).

## 실제 파일 및 SHA256

| 파일명 | SHA256 |
|---|---|
| Hearing_Healer_Female_WeaponConsistency_REVIEW.zip | 1c21e0c7fd3d6c4779f73b9ffdf1a059a53360bc6ad06c353dd7fa1e978b4e2b |
| Hearing_Healer_Male_WeaponConsistency_REVIEW.zip | 4d2eacffd3c4563a8458c464406b8bb6b57587fc5366357a7586add1656a3a54 |
| Intellectual_Healer_Male_WeaponConsistency_REVIEW.zip | dbc43b617a9bed38cb33b5b117fbbbec9ffb250f3feacc808c015730682a6162 |
| Intellectual_Mage_Female_WeaponConsistency_REVIEW.zip | a37178a543b61c4e6df265cc58efb4965cc4439e07a0645ab822499af304f019 |
| Visual_Mage_Male_WeaponConsistency_REVIEW.zip | 6448df074901f257818661b57e8c3718eb08037b2eeb09d0c0b74a51725810a9 |
| LIMITLESS_Correction10_Hearing_Fighter_Male_STRUCTURAL_REVIEW_20261221.zip | d10464451e9f871f9141deb2e58ab554a53236527b489f4851d1ac941d47013a |
| LIMITLESS_Chapter4_ArcaneWarMachine_v2_TARGETED_REVIEW_20261221.zip | c0994a9ed5ede7ba7e5df3b87d405db4b3c3d8ce9fe0f1e97f44cdcdee5181e8 |

무기 ZIP 5종 실제 경로 F:/study/codex/LIMITLESS-ArtTools/PhotoCraft, 구조·보스 F:/Downloads. ZIP7 CRC 전부 정상. 무기 풀린 파일165/165 바이트 일치, pcraft 40 CRC 정상 및 PNG composite 40/40 픽셀 일치, GIF30개 4 고유 프레임×120ms/128·64·40px. 구조 CRC24, 내부 SHA23/23, 비대상 12셀 RGBA 동일, GIF3개×4/120ms. 보스 CRC261, 내부 SHA260/260, GIF59개 디코딩(현행 보완 8개, 역사/보호 GIF의 기술 확인만). 실제 GIF 디코딩 총92개. 무기 ZIP 자체 내부 SHA 목록 없음, ZIP 자체 SHA 및 풀린 파일 대조.

## 원본 보호

- v5 보호 프레임 5/5 RGBA 동일(시각 남성 마도사 Skill04, 지적 남성 치유사 Attack01–04). 승인 치유사 SHA e714c7279bca6cc25198476c4a3e4d3b24c63358f39e59809cb97c0e02c59aa3 동일, 기존 보호70/70 해시 일치.
- PHASE1~6 원본 내부 SHA956/956, 50종 원본 유지, HOLD40 미납품 대상. 신규 무기 후보에서 이전 정리 좌표 겹침306 중299 보호, 청각 여성 치유사 Attack03 7개 재점유를 HOLD 사유로 기록. 원본 자체 변경 없음.
- Unity 적용 및 main 병합 없음. main HEAD 65286c9817ffff461db07886aa69579bb7a89b53. 대표 승인 대기.
