# 뇌철거미 v6·치유사 v4 표적 검수

기준 `80a93cec` 및 [Issue #135 직전 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7723370613). 변경 이미지 위주로 v5/v6 및 v3/v4 PNG와 디코딩 GIF를 대조했습니다.

| 납품 | ZIP SHA256 | 기술 판정 |
| --- | --- | --- |
| 뇌철거미 v6 | `e649219409a99bf50c77379c083d4e039e53a97de2bf0e8d31983172a4e16b69` | PASS. CRC 200, SHA 199, Manifest PNG 65/GIF 15, 변경 GIF 6종 100ms |
| 치유사 v4 | `e2ef7d3d5bd4d560d0f7f281d6f5b0a3246445db599056df46bb964d2bc285e0` | PASS. CRC 32, SHA 31, Manifest 30행의 크기·해시 일치 |

## 뇌철거미 v6 · PARTIAL

후보 PNG 31장과 디코딩 GIF 6종에서 변경을 확인했습니다. 공통 경로 154개, 기본 프레임 20장, 북향 대기 4/이동 6, 피격·쓰러짐 각 4, 공식 참조 Source 3개 바이트 동일. 이전 정상 부위는 보호 확인만 했습니다. 내부 완전 투명 열 검사는 알파 외접 상자의 좌우 24픽셀을 제외한 수직 열 기준입니다.

| 모션 | 판정 및 잔여 |
| --- | --- |
| Move_East/West 각 00–03 | 방향 PASS 유지, 수직 단절 FAIL 해소. 8프레임 내부 완전 투명 열 **84→0**. 핵·장갑·다리의 옆모습 외곽이 이어집니다. 00↔01과 02↔03의 발끝·높이 차이에 비해 관절 접힘과 체중을 받는 발의 교대가 약해 보행은 PARTIAL. 03→00 루프까지 디딤발을 명확히 보완합니다. |
| Electric_Web_Cast 00–05 | 수직 단절 FAIL 해소. 내부 완전 투명 열 **88→0**. 01–02 준비와 03 전기 사출, 04–05 복귀가 읽힙니다. 일반 02와 대조할 때 자세 차이는 남아도 밝은 효과의 차이가 본체 동작보다 커서 본체 포즈 차별화 PARTIAL. |
| Charge_Warning 00–05 | 수직 단절 FAIL 해소. 내부 완전 투명 열 **43→0**. 응집 후 04→05 휴지 자세가 이어지며, 03→04 하강과 05→00 연결의 관절 동작은 정적 비교에서 PARTIAL. |
| Web_Cast 00–04 | 수직 단절 해소. 02 사출이 보이고 03에서 바로 거미줄이 걷힙니다. 02→03 전환과 Electric 03과의 몸통·전지 구분은 PARTIAL. |
| Pet_Assault 00–05 | PARTIAL. 02→03→04가 측면으로 연결되지만 02에서 03으로 넘어갈 때 크기와 자세가 튑니다. 00에 내부 완전 투명 열 1개, 02에 5개가 남습니다. 02 접근, 03 접촉, 04 이탈의 중심과 다리 위치를 잇는 보완이 필요합니다. |

## 치유사 v4 · Skill만 변경, 기존 PARTIAL 유지

v3 대비 남성 2종의 변경 PNG 5장(5,154 RGBA 픽셀), 시트 2장, 4×120ms GIF 2개를 확인했습니다. 전체 52장에 델타를 가상 적용하면 47장이 v3와 바이트 동일합니다. v3 기준으로 유지됐던 38장 가운데 이번 표적 5장이 바뀌고 **33장**은 보존됐으며, v3에서 수정된 14장은 모두 그대로입니다. 두 시트의 변경 셀은 각각 6·7과 5·6·7(0부터)로 선언된 프레임과 일치합니다. 기존 제거 좌표 176개(청각 여성 Attack03 7, 지적 남성 Attack04 115, 지체 남성 Attack03/04 각 27)는 이전 정리 PNG와 직접 대조했고 재점유 0개입니다.

| 캐릭터 | 판정 및 잔여 |
| --- | --- |
| Hearing_Healer_Male | PARTIAL. Skill03–04에 붉은 성구 복원, GIF에서도 03·04만 변경. Skill03의 곧게 내려가는 자루와 손바닥, Skill04의 비스듬한 자루 끝과 쥔 손 경계가 선명하게 이어지는지 확인합니다. 공식 머리 장식과 Skill01–02 대비 자루 비율도 미결. Attack02–04 및 Attack01→02는 무수정. |
| Intellectual_Healer_Male | PARTIAL. Skill02–04에 청색 다각형 성구 복원, GIF에서도 02–04만 변경. 공식 금테와 자루 비율, Skill02 손 앞 접점과 Skill03–04 자루·손 겹침 미결. Attack02–03의 둥근 성구 및 Attack01/04 연속성은 무수정. |
| Hearing_Healer_Female | 이번 델타 HOLD. Attack02–04 금테·자루·구체 크기·손 접점 및 Attack01→02 미수정. 기존 PARTIAL 유지. |
| Physical_Healer_Male | 이번 델타 HOLD. Attack02–04 바퀴·등받이·착석 높이 및 Skill02–04 성구 비율·손 접점 미수정. 기존 PARTIAL 유지. |

나머지 PARTIAL 6종과 HOLD 40은 기존 판정을 유지합니다. 비교판은 로컬 ThunderSpider-v6-v5-delta.png, ThunderSpider-v6-v5-motion.gif, ThunderSpider-v6-official-reference.png, Correction10-v4-skill-comparison.png, Correction10-v4-skill-gif.gif입니다. Unity 실행·Import·제품 적용·main 병합 없이 대표 승인 대기입니다.
