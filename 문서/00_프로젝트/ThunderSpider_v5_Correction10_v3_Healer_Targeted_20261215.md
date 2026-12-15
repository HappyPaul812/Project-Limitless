# 뇌철거미 v5·치유사 4종 집중 표적 검수

기준 `04f311ab` 및 [Issue #135 직전 판정](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7722646238). 두 ZIP의 CRC와 SHA 목록이 일치했습니다. Manifest 이미지 수와 포함 파일의 SHA·크기를 대조했습니다.

| 납품 | ZIP SHA256 | 기술 판정 |
| --- | --- | --- |
| 뇌철거미 v5 | `e78ae465eb28da440a8c123357440bf77e94e81b3fc6a3b4f2bc4ab5bc89a4f0` | PASS. CRC 195, SHA 194, 활성 PNG 65/GIF 15, 변경 GIF 6종 각 100ms |
| 치유사 v3 | `73299344776f9fe2c622607f85a3aba01dbdca69732fdc1211da67a215b9edfe` | PASS. CRC 119, SHA 118, Manifest 117 파일, 변경 GIF 5종 각 4×120ms |

## 뇌철거미 v5 · PARTIAL

v4 대비 후보 PNG 31개가 실제 픽셀 변경됐고 GIF 6종의 디코딩 프레임도 변했습니다. 동일 공통 경로 147개, 기본 프레임 20, 북향 대기 4/이동 6, 피격·쓰러짐 각 4, 동봉 소스 3개 보존. 기존 북향 및 정상 범위는 재판정하지 않았습니다.

| 모션 | 판정과 정확한 잔여 |
| --- | --- |
| Move_East/West 각 00–03 | 방향 PASS, 프레임 외형 FAIL. 동·서 측면 실루엣이 다시 구분됩니다. 네 프레임 모두 핵·장갑·다리 사이에 흰색 또는 투명 세로 틈이 있어 공식 외형과 불일치합니다. East00 x275–286, West00 x223–236에 완전 투명 열이 확인됩니다. 00–03의 몸체를 한 덩어리로 복원하고 관절 굴곡·디딤발 교대 및 03→00 연속성을 재검수해야 합니다. |
| Web_Cast 00–04 | PARTIAL. 02–03 분사와 04 복귀가 읽힙니다. 01·03·04의 세로 이음선과 Electric 03의 본체 동작 차이를 보완합니다. |
| Electric_Web_Cast 00–05 | FAIL. 충전·전기 효과는 구분되나 00–05의 단절이 외형을 훼손합니다. 특히 03 분사 중 x275–292가 완전히 투명하며 거미줄만으로 일반 사출과 구분하는 구간을 남깁니다. |
| Charge_Warning 00–05 | FAIL. 동작 순서는 남았으나 00–05의 세로 이음선이 몸체를 가릅니다. 04→05의 복귀 연결은 연속 외곽을 복원한 뒤 확인합니다. |
| Pet_Assault 00–05 | PARTIAL. 01–02 및 04의 방향이 측면으로 정돈됐습니다. 01–02·04–05의 세로 이음선과 02→03→04의 접촉 시 본체 폭·크기 전환이 미결입니다. 접촉 인덱스 3은 기존 후보입니다. |

## 치유사 4종 · PARTIAL

v2 치유사 성구 델타, 픽셀 보완본, RECOVERY50 원 ZIP에서 52개 프레임의 기준 SHA를 독립 복원해 모두 일치시켰습니다. 실제 PNG 14개, 시트 4장, 디코딩 GIF 5종 변경. PNG 38개, GIF 11종 및 시트 비대상 셀 유지. 기존 제거 좌표 176개(청각 여성 Attack03 7, 지적 남성 Attack04 115, 지체 남성 Attack03/04 각 27) 재점유 0.

| 캐릭터 | 판정과 정확한 잔여 |
| --- | --- |
| Hearing_Healer_Male | PARTIAL. Attack02–04 붉은 구체와 금테가 일관되고 검처럼 보이던 형태를 줄였습니다. 공식 성구 머리 장식·자루 길이와 손 접점, 큰 성구를 든 Attack01→02의 크기·자세 전환을 보완합니다. |
| Hearing_Healer_Female | PARTIAL. Attack02–04 붉은 성구 형태가 연결되고 Attack03 기존 제거 픽셀을 보호했습니다. 금테 폭·자루 길이·손과 자루 접점, Attack01→02의 구체 크기와 캐릭터 폭 점프가 미결입니다. |
| Intellectual_Healer_Male | PARTIAL. Attack02–03 검 형태를 청색 성구로 교체했습니다. 유지된 Attack01·04의 다각형 구체와 02–03의 둥근 금테가 달라 01→02 및 03→04에서 무기가 바뀌어 보입니다. 02–03의 헤어·캐릭터 축척 및 손 접점도 보완합니다. |
| Physical_Healer_Male | PARTIAL. Attack02–04 및 Skill02–04는 청색 성구가 읽히나 손 접점·금테·리본 비율 확인이 남았습니다. Attack02–04 휠체어 바퀴·등받이·착석 높이가 Attack01 및 공식 원화에서 튑니다. Skill02–04 기존 차체를 기준으로 Attack의 구조를 맞추고, Skill01의 이전부터 있던 분리 색 선과 01→02의 성구 전환도 확인합니다. |

나머지 PARTIAL 6종 및 HOLD 40 판정 유지. 검수용 비교판은 ThunderSpider-v5-v4-delta.png, ThunderSpider-v5-official-reference.png, ThunderSpider-v5-v4-motion.gif, Correction10-v3-healers-comparison.png, Correction10-v3-healer-motion.gif입니다. Unity 실행·Import·제품 적용·main 병합 없음. 대표 승인 대기.
