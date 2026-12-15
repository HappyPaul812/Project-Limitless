# 융합수호체 FINAL · Correction10 v8 정적 검수

기준 `2297a2cc`, [Issue #135 직전 판정](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7726019581). 두 납품 미술 PARTIAL, 전체 승인 보류.

| ZIP | SHA256 | CRC / SHA 목록 / Manifest |
|---|---|---|
| LIMITLESS_Chapter4_FusionGuardian_FINAL_REVIEW_20261215.zip | 9a48cf8ffee28513738048af2e39fbdf951b7dab286e8b60cf2532675f707205 | 121 / 120 / 119 PASS |
| LIMITLESS_Player_CombatMotion_Correction10_v8_TARGETED_REVIEW_20261215.zip | cfc4f681bdd35337b6645370f662b6473764d3a8a0f87cd12b2fa00d90cb0b35 | 97 / 96 / 95 PASS |

## 융합수호체

- 승인 기획 `0494ad52`의 장갑 강타 → 잠금 → 강타 → 축적 예고 → 방출/교란과 v4 원본 Source를 대조. 신규 공격·펫 모션 요구 없음. 원본 ZIP SHA256 4023c6514eaf21c4843f6284d97f90916a1821b5a87d1a79b784ad2ca49783e6. 보호 28개 바이트 일치. 활성 48 PNG, 본체 11 GIF와 축소 11 GIF 시간은 사양과 일치(4장 또는 전류 각6장, 100ms/장). 기존 20장 재사용, 새 16장(북·동·서·잠금), 전류 본체 12장 및 별도 VFX 12장.
- PASS/보호 유지. Idle, Move_South, Hit, Defeat, Armor_Smash 00~03은 원본과 동일. 강타 01 준비, 02 타격 궤적은 40px에서도 보이고 03 잔광 후 대기로 연결 가능. 후보 이벤트 02의 실제 런타임 연결은 미검증.
- HOLD. Move_North/East/West 00~03 및 Armor_Lock 00~03에서 원본과 다른 머리/핵·장갑·다리 구조가 40px까지 보임. 북향 01↔03은 디딤 자세 변화가 보이고 측면 01은 발이 움직이나 00/02/03의 지지발 교대가 약함. 좌우 방향은 식별됨. 잠금 00~03의 장갑 접힘은 보이고 03→강타00에서 외형이 바뀜. 네 클립 전체 원본 구조로 수정 필요.
- PARTIAL. Current_Charge 00~05, Current_Discharge 00~05는 기존 대기 본체 변형과 별도 효과. 축적 01~04 아크와 방출 02~04 방향은 128/64px에서 구분. 40px에서 축적 예고와 방출 순간이 약하고, 02의 타격 후보에서 본체의 방향성 있는 동작이 흐림. 05는 Idle00 복귀. 예고 01~04, 방출 02~04 본체 및 효과 가독성 보완.
- 48장 캔버스 바닥 알파 y448 동일(배타 좌표), 내부 완전 투명 열/캔버스 가장자리 알파 0. 시각상 이웃 프레임 실루엣 혼입 없음. 분리 알파 성분은 존재하며 신규 북·동·서/잠금은 본체 외 최대 21px 성분, 축소에서 구조적 결함 미식별. 실제 접지는 런타임 미검증.

## Correction10 v8

Validated50 원본 7종 Git blob 일치. 직전 유효 체인 기준 Before 28개 바이트 일치. 실제 6종 15 PNG·6시트·7 GIF 변경. 시트 15셀만 변경되고 원본/수정 PNG와 각각 픽셀 일치. GIF 변경 인덱스는 해당 범위만, Attack/Skill 120ms 및 KO 250ms 유지. 기존 정리 좌표 513개(치유사176 포함) 재점유 0, 치유사와 HOLD40은 델타 미포함. 기존 부분 PASS 보호.

| 대상 | 판정 |
|---|---|
| Physical_Healer_Male | HOLD. Attack02~04 미수정, 공식 측면 차체·착석 접점 미결. |
| Hearing_Fighter_Male | Attack03 및 Skill01~04 PARTIAL. Skill02~04 검 복원·무기 종류 유지 개별 PASS(40px 식별), Skill01~04 방패처럼 보이던 면적 감소. Attack03/Skill01~04 칼날과 붉은 효과 경계, 망토 접합, 비대상 Attack/KO 방패 미결. 런타임 VFX 중복 확인은 별도. |
| Intellectual_Mage_Female | Attack02~04 PARTIAL. 각 13픽셀 그립 수정으로 축소에서 변화 미미. 지팡이 식별 PASS 유지, 장식·자루 비율·접점 미결. |
| Intellectual_Marksman_Male | KO01~03 PARTIAL. 43/39/45픽셀 장식·화살통 명암 변화만 확인, 의상 구조와 02→03 가로 폭 증가 미결. |
| Physical_Fighter_Female | Skill01~02 PARTIAL. Skill02 검끝/칼날 복원 개별 PASS, 40px 식별. 바퀴 색·허브 개선이 있으나 Skill01~02 차축·차체·착석 외형 미결. Attack02 미수정. |
| Physical_Guardian_Male | Skill03 무기 활형→직검으로 교체해 03→04 무기 종류 유지 개별 PASS. 공식 그립·방패·차체 PARTIAL. KO02→03 바퀴 정렬과 Attack04 미수정. |
| Visual_Mage_Male | Skill04 PARTIAL. 26픽셀 꼭지·손 접점 실변경 확인, 확대에서 주로 식별. 공식 장식·그립 최종 승인 보류. |

비교판과 원본 시간 GIF는 이 대화의 Desktop 검수 산출물 경로에 제출. 기존 세 몬스터 재검수, Unity 실행·Import·제품 적용·main 병합 없음. 대표 승인 대기.
