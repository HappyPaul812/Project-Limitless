# 2026-12-15 뇌철거미 v4·Correction10 v2 표적 검수

[오전 인계](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7719785174), 직전 `957dcfe0`·`0fa56464` 기준입니다.

- 거미 v4 CRC 190 / SHA 189 일치. ZIP SHA256 `f3720ad635eb48d146c77f442860482d1d9f5336a85f127beaaf06d837a58c2b`. Manifest 활성 PNG 65·GIF 15 일치.
- Correction10 v2 CRC 15 / SHA 14 일치. ZIP SHA256 `d21c0b27355914247f81da20ba6fb0d6092be3ad88fa16131d21b7eaf73a989e`. Manifest 11행 및 변경 선언 2행의 전후 PNG 해시 일치.

## 뇌철거미 v4 · PARTIAL

후보 PNG 39개와 GIF 8개가 v3와 다릅니다. 변경 GIF 8종의 화면과 100ms 타이밍을 대조했습니다. 공통 경로 131개 및 기본 Frames 20장, 북향 대기 4·이동 6, 피격·쓰러짐 각 4가 바이트 동일합니다. 보호 원장 68개의 개별 경로는 제시되지 않아 68건 전수를 독립 집계하지 않았습니다. 실물 수정은 확인했으며 독립 신규 작화 여부는 파일만으로 확정할 수 없습니다.

| 모션·프레임(0부터) | 판정 및 남은 수정 |
| --- | --- |
| Idle_East/West 각 00–03 | PARTIAL. 좌우 방향과 핵·장갑의 주요 특징이 보입니다. 공식 측면과 관절·외곽선 정합은 미결입니다. |
| Move_East/West 각 00–03 | FAIL. 양쪽에서 v3 측면 포즈가 정면에 가까운 포즈로 바뀌었습니다. 측면 실루엣과 좌우 디딤발 교대 및 03→00 연결을 복구해야 합니다. |
| Idle_North 00–03·Move_North 00–05 | HOLD. v3와 동일합니다. 북향 핵·장갑 일치와 디딤발 교대 미결을 유지합니다. |
| Web_Cast 00–04·Electric_Web_Cast 00–05 | PARTIAL. 일반 02–03과 전기 03–04는 효과와 준비 자세 차이가 있으나 사출 본체의 구분이 약합니다. 전기 01–03의 세로 경계·외곽 조각과 본체 실루엣을 보완합니다. 후보 hit 일반 2·전기 3입니다. |
| Charge_Warning 00–05 | PARTIAL. 01–03에서 응집이 보이고 05는 중립에 가까워집니다. 01–04 하단 변동 및 04→05 복귀를 다듬어야 합니다. |
| Pet_Assault 00–05 | PARTIAL. 접근·접촉·이탈의 위치와 크기가 다릅니다. 00–02·04–05의 방향·크기 전환과 03 측면 사출로의 전환이 급합니다. 후보 접촉 3입니다. |

## Correction10 v2 · 기존 PARTIAL 10 / HOLD 40 유지

직전 STAFF_ART 대비 문서 3개만 바뀌었으며 PNG·GIF·시트·원화는 모두 바이트 동일합니다. v2 신규 작화는 0프레임입니다. 청각 남성 치유사 Attack02/03은 붉은 구형 성구 후보이지만 자루 길이와 장식 비율, 손 접점, 01→02·03→04 연결 확인이 남아 PARTIAL입니다. 기존 정상 프레임과 픽셀 정리 PASS는 유지합니다.

| 나머지 9종 | 이번 납품 HOLD 범위 |
| --- | --- |
| Hearing_Fighter_Male | Attack03, Skill 번호 미기록. 무기·방패·VFX |
| Hearing_Healer_Female | Attack02–04 성구·우측 연결 조각 |
| Intellectual_Healer_Male | Attack02–03 성구. Attack04 제거 픽셀은 기존 PASS |
| Intellectual_Mage_Female | Attack02–04 지팡이·잔여 조각 |
| Intellectual_Marksman_Male | KO01–03 공식 짧은 머리 |
| Physical_Fighter_Female | Attack02 무기, Attack01–02·Skill01–02 바퀴 축·색·착석 후보 범위. 기존 제거 픽셀 제외 |
| Physical_Guardian_Male | Attack04·Skill04 검, KO03 우측 경계. 방패 뒤 바퀴·착석 컷 번호 미기록 |
| Physical_Healer_Male | Attack02–04·Skill02–04 성구·착석, Attack02 무기처럼 보이는 조각. 기존 보완분 제외 |
| Visual_Mage_Male | Skill04 외곽 잔여 조각. Attack04 제거 픽셀은 기존 PASS |

비교판은 로컬 ThunderSpider-v4-v3-delta.png / ThunderSpider-v4-v3-motion.gif / ThunderSpider-v4-official-reference.png / Hearing-Healer-staff-targeted.png / Correction10-v2-staff-motion.gif입니다. Unity 실행·Import·제품 적용·main 병합 없음. 대표 승인 대기.
