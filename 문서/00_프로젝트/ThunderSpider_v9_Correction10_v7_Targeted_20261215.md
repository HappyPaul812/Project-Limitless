# 뇌철거미 v9·Correction10 v7 표적 검수

기준 `67c49154` 및 [직전 Issue #135 보고](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7725011035). 변경 PNG를 공식 원화와 대조하고, 변경 모션 GIF를 디코딩해 순서·타이밍과 128/64/40px 축소 상태를 비교했습니다. 축소판은 Unity 카메라·입력·접지의 실제 검증을 대신하지 않습니다.

| 납품 | ZIP SHA256 | 기술 판정 |
| --- | --- | --- |
| 뇌철거미 v9 | `8cb399c125446182b3b5e27b24bd275588ac2794e6d65125cb57d7b5d6a31cce` | PASS. CRC 226, SHA 225, Manifest 활성 PNG 65/GIF 15 및 명시된 변경 목록 일치 |
| Correction10 v7 | `cc82fef0ebaec29e6a5936a3cb44457c1fd0d1247c89804abdb8d398b8829ee1` | PASS. CRC 86, SHA 85, Manifest 84행의 크기·해시 일치 |

## 뇌철거미 v9 · 제한 승인 가능 / 전체 PARTIAL

v8 대비 이동 동·서 각 00–03과 Charge_Warning 04의 PNG 9장, 변경 GIF 3종 100ms. 사출 일반·전기와 펫 습격은 PNG·GIF 바이트 동일. 기본 20장·북향 대기 4/이동 6·피격/쓰러짐 각 4 보존. 변경 9장 내부 완전 투명 열 0, 방향 및 측면 외곽 PASS 유지.

- **Charge_Warning 03→04→05, 표적 PASS / 승인 가능.** 03과 05는 바이트 유지. 효과 포함 위쪽 경계가 v8 y216→238→233에서 v9 y216→228→233으로 바뀌어 04가 중간에 놓입니다. 128px에서 하강이 한 번에 떨어지는 인상이 줄었고 64/40px에서 새 외곽 튐이 두드러지지 않습니다.
- **Move_East/West 00–03, 보행 PARTIAL.** 01·02 발끝의 굽힘과 뻗는 방향은 128px에서 보이고 64px에서도 일부 읽힙니다. 40px에서는 안쪽 다리가 겹쳐 00→01→02→03의 지지발 교대까지 안정적으로 구분하기 어렵습니다. 양방향의 01·02 지지 윤곽과 03→00 루프가 남았습니다. 기존 방향·외곽 승인 항목은 유지합니다.

## 플레이어 Correction10 v7 · 8종 표적, 전체 PARTIAL

실제 7종에서 PNG 15장·시트 7장·GIF 9종 변경. 변경 15장의 Before SHA는 이전 치유사 델타 또는 픽셀 보완·RECOVERY50 원본과 모두 일치. 변경 GIF 원본 기준도 모두 일치하며 Attack/Skill 120ms, KO 250ms를 유지했습니다. 시트 변경 셀은 선언된 15프레임과 일치합니다. 이전 투명화 좌표 513개(치유사 176 포함) 재점유 0. 치유사 Skill 변경 0이며 기존 미결을 별도로 유지합니다. HOLD40과 다른 정상 프레임은 변경 ZIP에 포함되지 않았습니다.

| 캐릭터 | 프레임·판정 및 잔여 |
| --- | --- |
| Hearing_Healer_Female | Attack02 **PARTIAL**. 아래 자루가 연장됐고 01→02에서 완전히 짧게 접히는 인상이 줄었습니다. 추가 부분은 128px에서 읽히고 64/40px에서는 약합니다. 02 손과 옷 앞을 지나는 자루의 가림 및 02→03 연결 미결. Attack01·03·04 보존. |
| Physical_Healer_Male | Attack02–04 **공식 차체 HOLD**. 각각 64 RGBA 색 픽셀 변경, 알파 외형 유지. 청색 패널·좌석 선은 확대에서 보이지만 공식 측면 바퀴·차체와 몸통/좌석 실루엣 차이는 축소에서도 남습니다. Attack01과 Skill 보호. |
| Hearing_Fighter_Male | Attack03 **PARTIAL**. 밝은 베기 호와 외곽 조각 감소는 64/40px에서도 읽힙니다. 남은 검 주변 효과와 방패·Skill 내장 VFX 분리는 이번 범위 밖이며 미결입니다. |
| Intellectual_Mage_Female | Attack02–04 **무기 식별 PASS / 미술 PARTIAL**. 검 형태가 청색 구체 지팡이로 읽히며 40px에서도 바뀐 실루엣이 뚜렷합니다. 공식 장식·자루 길이, 02–04 손 접점과 하단 잔조각은 확대 확인을 남깁니다. |
| Intellectual_Marksman_Male | KO01–03 **짧은 머리 복원 PASS / 새 KO PARTIAL**. 40px에서도 남성 짧은 머리와 넘어지는 자세가 읽힙니다. 공식 복식·등의 장비 실루엣과 덩치, 01→02→03 화면 폭 증가가 함께 바뀌어 동일 캐릭터 연속성은 승인 보류입니다. |
| Physical_Fighter_Female | Attack02 **PARTIAL**. 바퀴 내부 청색은 국소 보정이며 64/40px에서는 변화가 작습니다. 바퀴 축·차체·착석, 기존 Skill01–02 구조 미결을 유지합니다. |
| Physical_Guardian_Male | Attack04·Skill04 **검 식별 PASS / 미술 PARTIAL**. 곧은 검이 두 모션에서 축소해도 읽힙니다. 손 접점·방패 뒤 차체 미결. KO03 **우측 잘림 보완 PASS / 차체 정합 PARTIAL**. 원형 바퀴 외곽이 이어지지만 KO02와의 구조·접지는 추가 확인이 필요합니다. |
| Visual_Mage_Male | Skill04 **HOLD**. 변경 PNG/GIF 없음. 기존 미결을 유지합니다. |

로컬 비교판 ThunderSpider-v9-v8-targeted.png, ThunderSpider-v9-v8-scale-motion.gif, Correction10-v7-targeted-scale-comparison.png, Correction10-v7-action-native-motion.gif, Correction10-v7-ko-native-motion.gif. 제한 PASS는 대표의 항목별 승인 대상이며 전체 미술·제품 승인은 보류합니다. BGM 제외. Unity 실행·Import·제품 적용·원격 푸시·main 병합 없음.
