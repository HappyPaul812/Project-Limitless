# Correction10 잔여 2종 5회차 표적 보완 — 2026-12-18

기준: 480e0fb3 및 직전 표적 9종 검수 보고 1643ec93, 인수인계 2cf39617. 대표의 잔여 2종 5회차 발주. 이전 4차 후보는 미승인으로 분리하고, 유효 v9/v6 시트에서 작업.

## 결과
| 대상 | 누적 | 실제 표적 보완 | 판정 |
|---|---:|---|---|
| Visual_Mage_Male | 4→5 | Skill03의 네이티브 장식을 분리, Skill04의 기존 지팡이 자루와 등록. Skill01~03, Attack/Hit/KO 보호. 생성 신규 장식은 연속성 기준 불충족으로 반려·분리. | 미승인 검수 후보 |
| Intellectual_Healer_Male | 4→5 | 공식 원화 참고 청금 성구 29×71px 단일 원형. Attack01~04 동일 원형 강체 회전/이동, 기준 장식 중심→그립 36px, 그립→끝 19px. 기존 손 비투명 영역 RGBA 보호. Skill/Hit/KO 변경 없음. | 미승인 검수 후보 |

- 대상별 1회 생성, 총 2회. 생성 후 국소 등록/잔상 정리 과정 외 추가 생성 없음. 전신 재생성 없음. 5회 상한 도달 후 동일 결함 재시도 금지.
- 성구의 실제 보이는 길이는 가림과 정수 픽셀 회전에 따라 달라짐. 공식 장식의 완전한 일치·Attack↔Skill 장식 연속성(기존 Skill 보존)은 대표/Codex 검수 필요. 마도사는 공식 원화의 장식 재설계보다 기존 Skill01~03에 대한 연속성을 우선. 미술 PASS 및 제품 적용 Delta로 선언하지 않음.

## 검수 및 보호
- 5개 실제 후보 PNG, RGBA 변경 4,625픽셀, 알파 변경 4,063픽셀(의도적 무기 윤곽 변경). ROI 바깥 RGBA 차이 0, 하단 4행 차이 0 및 발점 y 동일. 27개 비대상 셀 RGBA 차이0.
- 치유사 4개 그립 지정 영역의 기존 비투명 픽셀 RGBA 변경0. 기존 정리 513좌표 실측 재점유0/RGBA 변화0. 기존 공식 원화, v9/v6 기준 파일 및 4차 미승인 후보 별도 보존. PhotoCraft 전환 대상 8종은 원본 해시 읽기 점검만, 편집·생성·후보납품 0. HOLD40 파일 미포함·미수정. Unity/Main 변경0. 실제 Unity Pivot/런타임 검증은 미실시.
- 비교판 12개(128/64/40px 4클립: 대상2, 변경 없는 문맥 2), GIF 4개(4×120ms), 독립 후보 5 PNG, 후보 시트 2, 생성 원본 2(반려 장식 별도), Manifest/SHA256/시도 횟수·그립·보호 좌표 검수표.
- ZIP: `LIMITLESS_Player_CombatMotion_Correction10_FINAL2_v5_TARGETED_REVIEW_20261218.zip` (4,990,774 bytes), SHA256 `f7da5b923ce32cd44c54e86b4e68d28a97a5ecfb22104ef4a41d967c68dc7303`. CRC 64 entries, SHA 63개 검증.
- ZIP: https://chatgpt.com/library?file_id=libfile_d2c2cad0da348191841a53eb1615e277&account_id=personal
- 비교판: https://chatgpt.com/library?file_id=libfile_3862e8e5b17881918b3cbcbae3c7cf5b&account_id=personal

## 다음 단계
잔여 2종도 5회 상한 도달. 전체 기존 PARTIAL10/HOLD40 유지, 미술 최종 판정 대기. 실패한 동일 결함은 PhotoCraft 별도 담당으로 인계, 기존 전환 대상 8종은 변경하지 않는다. Unity 적용 금지.
