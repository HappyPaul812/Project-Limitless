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
