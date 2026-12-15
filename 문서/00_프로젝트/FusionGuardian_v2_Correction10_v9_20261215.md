# 융합수호체 v2 · Correction10 v9 표적 검수

기준 `1f00591d` 및 [Issue #135 직전 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7726979128). 전체 미술 승인 보류.

| ZIP | SHA256 | 기술 판정 |
|---|---|---|
| LIMITLESS_Chapter4_FusionGuardian_v2_TARGETED_REVIEW_20261215.zip | 42c8f6623f8abe031b83ecfb475044a01f7169064d90ed1c43e3506386912d79 | CRC 123 / SHA 목록 122 PASS, Manifest 실변경 대조 FAIL |
| LIMITLESS_Player_CombatMotion_Correction10_v9_TARGETED_REVIEW_20261215.zip | bc0cb957f9d600b4f19f923a6f0519d98797d5099b2fbe2f85ece6993380135c | CRC 111 / SHA 목록 110 / Manifest 109 PASS |

## 융합수호체 v2

- Manifest FAIL. 표기 후보 PNG 23장 중 Armor_Lock 00~02 무수정, 실제 20장 변경. GIF_Review는 명시한 6종 외 Idle/Move_South/Armor_Smash/Hit/Defeat를 포함해 11종 모두 재인코딩되어 디코딩 픽셀도 달라짐. 11종의 프레임 수 및 장당 100ms는 일치. v4 보호 파일 28개와 보호 동작의 후보 PNG 20장 및 방출05 PNG는 바이트 일치.
- Move_North/East/West 00~03 HOLD. 전후 RGBA를 좌표 보정해 비교하면 12장 전부 세로 +1/-1픽셀 번갈아 평행이동한 것과 동일. 새 관절 포즈 없음. 공식 핵/장갑/다리 실루엣 차이는 40px에도 남고 기존 지지발 교대 부족 유지.
- Armor_Lock 00~03 HOLD. 00~02는 무수정. 03에서 공식 강타 쪽 외형을 넣어 마지막→강타00은 가까워졌지만 02→03에 공식/후보 외형 교체가 드러남. 이는 40px에서도 읽히는 구조 변경.
- Current_Charge 01~04 예고 가독성 개별 PASS. 후보 PNG에 추가된 고리가 40px에서도 선명. 방출 02~04 PARTIAL. 03의 타격 하이라이트는 64px에서 보이고 40px에서는 짧고 약함. 본체 동작·타격 강조 보완. 전류 효과가 본체 PNG에도 들어갔고 기존 VFX 12장은 그대로이므로 제품 연결 전 레이어 명세 확인 필요. 실제 접지·이벤트는 정적 검수 범위 밖.

## Correction10 v9

7종의 18 PNG·7시트·9 GIF 실변경. Before 34개 유효 v8 체인 바이트 일치. 18 시트 셀만 바뀌고 PNG와 일치. GIF는 대상 인덱스만 바뀌고 Attack/Skill 120ms 및 KO 250ms 유지. Validated50 참조 7종 Git blob 일치. 치유사 무기·Skill 개선 및 기존 검/짧은머리 부분 PASS 보호, 원장 투명화 513개 중 재점유 0(치유사176 포함), HOLD40 미포함.

| 대상 | 판정 및 미결 |
|---|---|
| Physical_Healer_Male | Attack02~04 PARTIAL. 파랑 허브·앞 캐스터·레일 수정이 64/40px에서 보임. 공식 차체 전체와 등받이·몸통·좌석 접점, Attack01→02 연속성 미결. |
| Hearing_Fighter_Male | Attack04 두 번째 칼날 제거 개별 PASS. Attack03 2픽셀, Skill01~04 48~101픽셀 망토 보정은 주로 확대에서 보임. Attack04 방패가 계속 크게 읽히며 Attack/KO 방패 일치 및 무기 효과 PARTIAL. |
| Intellectual_Mage_Female | Attack02~04 PARTIAL. 자루 끝·접점 소폭 수정. 공식 장식·자루 비율은 확대에서 차이가 남고 40px 무기 식별은 기존 PASS 유지. |
| Intellectual_Marksman_Male | KO03 PARTIAL. 폭 114→107px(02는 89px)로 좁아졌으나 02→03 폭 증가와 공식 의상 구조 차이가 남음. 01~02 미수정. |
| Physical_Fighter_Female | Attack02/Skill01~02 PARTIAL. 허브·캐스터·레일은 축소판에서도 읽힘. 원본 차축·차체 전체와 착석 자세 미결. Skill02 기존 직검 보호. |
| Physical_Guardian_Male | KO03 PARTIAL. 전체 그림을 x=-14px 평행이동하며 우측 바퀴 끝은 KO02에 가까워졌지만 몸통도 같이 밀림. KO02→03 몸통·바퀴 동시 정렬, 기존 그립/방패/차체 미결. |
| Visual_Mage_Male | Skill04 PARTIAL. 자루 아래쪽 149픽셀 변경은 확대에서 주로 보임. 공식 머리 장식/그립 일치 미결. |

128/64/40px는 정적 캔버스 축소. 원본 시간 기준 비교 GIF와 대표 비교판은 대화 산출물. Unity 실행·Import·제품 적용·main 병합 및 기존 PASS 반복 없음. 대표 승인 대기.
