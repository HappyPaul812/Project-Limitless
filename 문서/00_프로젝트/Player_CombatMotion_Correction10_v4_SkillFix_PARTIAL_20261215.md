# Correction10 v4 치유사 스킬 무기 표적 보완 — PARTIAL

## 범위
대표가 생성 시안에서 지적한 Hearing_Healer_Male Skill03/04 성구 소실 및 Intellectual_Healer_Male Skill02/03/04 무기 변형만 실제 v3 게임 자산 기준으로 수정. 80a93cec 조회 응답에서 유효한 커밋 내용 미확보, 대표 지시 기준 진행. 공식 main Validated50 원화 2종 API 시각 확인(Hearing blob 0dc859a240c52b816c27649272551b496dce54b0, Intellectual blob d4cbbbd1281d953bc3e1dcfabe889f889fd6a0d8); 오프라인 공식 PNG 미동봉, 온라인 비교 HTML 포함.

## 실제 게임용 수정
- 전체 생성 시안은 체형 차이로 미채택. 기존 Skill01 적색 성구 머리 및 Attack04 청색 다각형 성구 머리를 각각 고정 부품으로 분리, 고정 길이 자루 작화 후 손 위치 기준 회전/이동. 기존 몸체가 성구를 가리도록 합성. 지적 치유사 스킬의 검 유사 효과 부분만 제거, 하단 기존 VFX 유지. 정확 손 접점 및 공식 세부 장식은 미술 검수 필요.
- Hearing_Healer_Male Skill03/04 실제 RGBA 변경 1108/1030; Intellectual_Healer_Male Skill02/03/04 995/1025/996. 총 5 PNG 5154px, 시트2, GIF2(각4×120ms), 정상 v3 PNG47/52 바이트 동일, 두 시트 비대상27셀 동일, GIF 비대상 프레임 RGB 차이0. 이전 제거176좌표 재등장0. 범위 외 자산 변경0. v3 ZIP SHA256 73299344776f9fe2c622607f85a3aba01dbdca69732fdc1211da67a215b9edfe.
- 실제 델타 ZIP LIMITLESS_Player_CombatMotion_Correction10_v4_HEALER_SKILL_FIX_PARTIAL_REVIEW_20261215.zip, 1328372 bytes, SHA256 e2ef7d3d5bd4d560d0f7f281d6f5b0a3246445db599056df46bb964d2bc285e0, CRC32 entries/SHA31 entries 검증 완료. Before/Delta, 고정 성구 마스터2, 실제 전후 비교2, Manifest/SHA256/변경 원장 포함.
- 직전 v4 발주 14프레임의 Attack 장식/성구 비율/휠체어/Physical Skill 비율 보완은 아직 미완. 이번 5개 스킬 델타만 별도 미술 검수 요청. 전체 PASS0/PARTIAL10/HOLD40/FAIL0 유지. Unity 적용/main 변경0. 기존 원본 및 v3 납품 유지.
