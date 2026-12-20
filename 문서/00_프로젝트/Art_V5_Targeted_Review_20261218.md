# 2026-12-18 신규 납품 2건 Codex 검수
기준 480e0fb3 및 직전 v4/리뉴얼 4회차. 기존 통과 항목은 재판정하지 않고 바이트 보호만 확인.
## 판정
- 융합수호체 v5: 표적 미술 PASS / 대표 승인 및 제품 검증 HOLD. 128/64/40px 디코딩 비교에서 동서 앞발 교대와 지지 자세가 분명해졌고 방출 03의 넓은 지지 자세·반동이 v4보다 잘 구분된다. 02→03→04의 동작은 짧고 02→03 보행 변화는 작지만 40px에서 교대가 식별된다. 5회차 완료, 동일 결함 추가 발주 불필요. 북향·잠금·강타·복귀 재검수 제외. 다음 마력감시기 → 태엽전투병 → 동력파괴자 → 마도기신.
- Visual_Mage_Male: PARTIAL, 5/5. Skill04가 Skill03의 동일 장식을 사용해 프레임간 튐은 해결됐으나 공식 원화의 청색 매달린 장식과 장식/그립 형태는 여전히 불일치. PhotoCraft 전환.
- Intellectual_Healer_Male: PARTIAL, 5/5. Attack01~04 동일 성구 회전으로 크기·형태 연속성 개선, 공식 청금 구체에 접근. 40px에서 매달린 장식 판독이 약하고 Attack/Skill 성구 불일치 및 그립의 시각적 연결 미결. PhotoCraft 전환.
- 플레이어 PASS0/PARTIAL10/HOLD40 유지. 기존 PhotoCraft 8종 및 신규 전환 2종, 실행 환경 오류로 전체 HOLD; 실행 0.
## 실물 검증
- F:/Downloads/LIMITLESS_Chapter4_FusionGuardian_v5_TARGETED_REVIEW_20261218.zip SHA256 6d6dd4b35f41f81899db53827c5ad4c490b9f24ba8eb2ffe6543ef3e6eb8811d, CRC 정상, SHA 197/197. v4와 직접 비교 178개 중 161개 동일, 변경 PNG 9, GIF 3, 문서 5. 변경 기본 GIF 4/4/6프레임, 배율 GIF 12개 각각 100ms(10FPS). Manifest pivot (0.5,0.125), 512px, y448, PPU256, 타격 제안 03/300ms; 실제 Unity metadata 미검증. 다른 몬스터 납품 미포함.
- F:/Downloads/LIMITLESS_Player_CombatMotion_Correction10_FINAL2_v5_TARGETED_REVIEW_20261218.zip SHA256 f7da5b923ce32cd44c54e86b4e68d28a97a5ecfb22104ef4a41d967c68dc7303, CRC 정상, SHA 63/63. GIF 4개 각 4프레임 120ms(8.33FPS). 128/64/40px 기준·4회차·5회차·공식 비교판 및 디코딩 프레임 확인. 시트 감사의 비대상 셀 27개 및 그립 보호값은 납품 기록 근거. Unity pivot 미제공.
- 총 SHA 260/260. 기술 파일 검증과 Codex 표적 미술 판정 완료. 대표 미술 승인 전 Unity 적용 금지. 8종 승인 원화 및 제품 연결 전 Chapter4 최종 완주 보류. PhotoCraft/VectorCraft 미실행, main 변경/병합 없음.

## 2026-12-20 마력감시기 12/18 미완료 표적 검수 재개 및 최종 판정

**기술 PASS / 표적 미술 PARTIAL / 대표 승인 및 제품 적용 HOLD.** 개별 표적 1회차 완료. 기존 완료 검수는 승계.

- 지정 경로에는 파일이 없었으나 실제 실물은 `F:/Downloads/Limitless_Sprites/LIMITLESS_Chapter4_ManaWatcher_TARGETED_REVIEW_20261218.zip`에서 확인. SHA256 `125196aed48bf85858c1551cde225054ed11a05741d7642623fcd6545d1d561c`, ZIP CRC 142/142 정상, 내부 SHA 141/141 일치. v4 원본 ZIP과 직접 비교한 보존 27/27 일치. Idle/South/Hit/Defeat 후보 16/16 원본과 바이트 일치. 본체 40/40 RGBA 512×512, 알파 하단 경계 y448, VFX 2개 512×256. GIF 60개 디코딩, 본체 10·합성 3 각각 4프레임 100ms. 비교 GIF에서 실제 128/64/40px 확인.
- 동·서향 이동 PASS. 렌즈 방향과 추진 날개 각도 교대 분명. 서향 반전 룬은 대표 확인 사항. 북향 PARTIAL. 128px에서 후면 포트와 펼친 날개를 확인했으나 40px에서는 상단 청색 결정과 구형 실루엣이 남향과 유사하여 전후 방향 판독이 약함.
- 마력 광선 및 전격 광선 PASS. 본체 고정 캔버스에서 배럴 신전과 펼친 날개 반동, 직선/지그재그 독립 VFX가 40px에서도 구분됨. 조준03→전격00 동일 PNG 확인. 조준 PARTIAL. 날개를 모으는 동작은 확대판에서 보이나 실제 40px에서 대기와 구별이 작고 02→03 변화도 약함. 피해 없는 예고를 형상으로 더욱 명확히 표현할 필요. 다음 보완은 북향 후면 실루엣과 조준 예고 두 결함만 2회차로 진행. 통과 동서 이동 및 두 방출은 보호.
- 제안 PPU256, pivot (0.5,0.125), 광선02/200ms 타격 큐, 조준 피해 없음은 납품 명세. 실제 Unity 피벗·재생·타격 및 감전 연동 미검증. 미술 승인 4/8 유지. 8종 승인·연결 후 최종 완주 검수.
- 승인 실물 4종 읽기 전용 SHA256 확인: 기갑토끼 v5 `1f628fb9f895eb64709bd02060d50c6c0962838cbb6c0f12a5420d2f48a23850`, 전류살쾡이 v2 `2b30cd82bc1300bed4abdb440caef019fc145606d03da0978895b721e20adb51`, 뇌철거미 v9 `8cb399c125446182b3b5e27b24bd275588ac2794e6d65125cb57d7b5d6a31cce`, 융합수호체 v5 `6d6dd4b35f41f81899db53827c5ad4c490b9f24ba8eb2ffe6543ef3e6eb8811d`. 기존 승인 및 플레이어 PARTIAL10/HOLD40 승계. Unity/원본/저장 데이터 변경 0, main 병합 0.
