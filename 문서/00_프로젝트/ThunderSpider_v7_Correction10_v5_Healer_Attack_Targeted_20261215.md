# 뇌철거미 v7·치유사 Attack v5 표적 검수

기준 `a12221b0` 및 [Issue #135 직전 판정](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7723942778). 변경 PNG와 GIF 디코딩 프레임을 대조했습니다.

| 납품 | ZIP SHA256 | 기술 판정 |
| --- | --- | --- |
| 뇌철거미 v7 | `da1656682da23031c11eb5a02d45a5410532d492c2803c27980aa4a5d914af1a` | PASS. CRC 205, SHA 204, Manifest 활성 PNG 65·GIF 15, 변경 GIF 6종 100ms |
| 치유사 Attack v5 | `59a081b55751d7d2d9562ce30fd17db65a378f732482f4588334b3289c584b7e` | PASS. CRC 59, SHA 58, Manifest 57파일 크기·해시 일치, 변경 GIF 4종 4×120ms |

## 뇌철거미 v7 · PARTIAL / 전체 승인 보류

v6 대비 PNG 31장·GIF 6종의 디코딩 이미지가 변경됐습니다. 동일 공통 경로 159개, 기본 20장, 북향 대기 4·이동 6, 피격 4·쓰러짐 4, 동봉 소스 3개 바이트 유지. 이전 방향·외곽 PASS를 유지합니다. 알파 외접 상자의 좌우 24픽셀을 제외한 내부 완전 투명 열은 변경 31장 모두 0개입니다.

| 모션 | 판정과 남은 범위 |
| --- | --- |
| Move_East/West 00–03 | 방향·외곽 PASS 유지, 보행 PARTIAL. 01·02에서 앞발 및 아랫다리 변화가 보이지만 대부분 작은 높이·외곽 변화라 어느 발이 번갈아 체중을 받는지 00→01→02→03→00에서 읽기 어렵습니다. |
| Web_Cast 02→03 / Electric_Web_Cast 03 | PARTIAL. 일반 03에서 몸체가 높아지고 효과가 걷히는 반면 전기 03은 낮은 분사 자세입니다. 일반 02의 분사 본체와 전기 03을 맞대면 몸통·전지 실루엣이 여전히 유사하고, v6→v7 전기 03의 본체 변화는 미미합니다. |
| Charge_Warning 03→04, 05→00 | PARTIAL. 05의 외접 상자가 00으로 돌아오고 눈에 띄는 폭 점프는 줄었습니다. 03(윗경계 y216)→04(y231)의 하강은 여전히 한 프레임에서 발생합니다. 03·04 사이의 몸통·발 굴곡 연결을 다듬습니다. |
| Pet_Assault 00/02·02→03→04 | 00·02 투명 열 PASS(1/5→0/0). 전환 PARTIAL. 03의 전격·거미줄을 포함한 외접 폭이 02/03/04에서 256/372/234px로 뛰며, 육안상 몸체도 접촉 프레임에서 커졌다가 급히 작아집니다. 02 접근→03 접촉→04 회수에서 몸체 크기와 전지 자세를 연결합니다. |

## 치유사 Attack v5 · 4종 PARTIAL / 전체 승인 보류

v3와 v4 Skill 델타를 합성한 유효 기준 대비 Attack PNG 11장·시트 4장·GIF 4종 변경. PNG 41/52 유지, Skill PNG 16장·시트 Skill 행·Skill GIF 델타 0. 시트 53셀 유지. 이전 투명화 176좌표(청각 여성 Attack03 7, 지적 남성 Attack04 115, 지체 남성 Attack03/04 각 27) 재점유 0. 기타 PARTIAL 6종·HOLD 40 유지.

| 캐릭터 | 판정과 정확한 미결 |
| --- | --- |
| Hearing_Healer_Male | PARTIAL. Attack02–04 구체·장식이 01에 가까워지고 01→02의 구체 축소가 줄었습니다. 02–04 쥔 손과 자루 끝의 연결은 후보 상태입니다. 04에는 α≥32, 8방향 연결 기준 분리 조각 2개가 있습니다(0기준 포함 좌표 x20–30/y97–100, x32–35/y96–97). |
| Hearing_Healer_Female | PARTIAL. Attack02–04에 01과 유사한 큰 붉은 구체·금테가 적용됐습니다. 02–04의 짧아 보이는 자루와 두 손 앞쪽 접합부, 01의 기존 우측 외곽 잔재는 미결입니다. 01은 보호 프레임이라 바꾸지 않았습니다. |
| Intellectual_Healer_Male | PARTIAL. Attack02–03 청색 다각형 헤드가 복원되어 01·04와 이어집니다. 02 x43–45/y76–80, 03 x46–49/y57–61에 자루 아래/헤드 근처 분리 조각이 각각 있습니다. 02–03의 손 접점과 자루 경계를 정리합니다. |
| Physical_Healer_Male | PARTIAL. Attack02–04 바퀴·등받이·착석 높이가 Attack01에 가까워졌습니다. 01 기준의 차체와 공식 측면 차체의 바퀴 구조 및 02–04의 몸통-좌석 접점은 미결입니다. 04 x39–42/y109–113의 분리 조각을 점검합니다. |

검수 비교판은 ThunderSpider-v7-v6-delta.png·ThunderSpider-v7-v6-motion.gif·ThunderSpider-v7-official-reference.png와 Correction10-v5-attack-comparison.png·Correction10-v5-attack-motion.gif입니다. 정적 검수 범위에서 기술 PASS이며 전체 미술·제품 승인은 보류합니다. Unity 실행·Import·제품 변경·원격 푸시·main 병합 없음.
