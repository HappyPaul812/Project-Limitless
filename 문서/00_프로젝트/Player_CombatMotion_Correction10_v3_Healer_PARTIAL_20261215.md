# 2026-12-15 / Correction10 v3 치유사 집중 신규 작화 — 실제 게임 자산 PARTIAL

## 작업 근거와 범위
- 사용자 지시: 04f311ab v2 동일 납품 지적, 치유사4종 Attack 연속성 및 Physical_Healer_Male Skill 무기변형 해결. 04f311ab 원격 커밋 직접 조회 422; 제공 지시를 기준으로 진행. 기존 v2 ZIP 및 12/11 픽셀 보완 ZIP 실물 사용.
- 공식 main Validated50 PNG 4종 GitHub API 이미지 직접 시각 확인: Hearing_Healer_Male 0dc859a240c52b816c27649272551b496dce54b0, Hearing_Healer_Female 1d6018ed3be23619f4106f2ed6beb38bad423a89, Intellectual_Healer_Male d4cbbbd1281d953bc3e1dcfabe889f889fd6a0d8, Physical_Healer_Male bb92d84d2ecded532aa1dc37848e26701411e528. raw 다운로드 DNS/웹 접근 실패; 공식 원본 바이너리 오프라인 동봉 불가. Review/OfficialComparison.html 온라인 공식 링크/실물 전후 비교, OfficialSources.csv 기록.
- 신규 생성 작화 5장 실제 활용. 검수용 장식 UI 이미지 미사용. 나머지 PARTIAL6 및 HOLD40 제작 제외.

## 실제 변경
| 캐릭터 | 수정 프레임 | 변경 RGBA 픽셀 합계 |
|---|---|---:|
| Hearing_Healer_Male | Attack02/03/04 (04 납작해진 보주 추가 확인) | 17223 |
| Hearing_Healer_Female | Attack02/03/04 | 19974 |
| Intellectual_Healer_Male | Attack02/03 | 10309 |
| Physical_Healer_Male | Attack02/03/04, Skill02/03/04 | 22178 |

총 신규 변경 14 PNG, 실제 RGBA 차이 69,684픽셀(v2+기존 픽셀 보완 기준). 지정 Attack 후보 신규 작화 정규화, Physical Skill02–04는 새로 생성한 청색 보주/금색 성구 영역만 기존 원화에 국소 적용(새 몸체/휠체어 전체 포즈 채택하지 않음). 실제 게임용 128×128 RGBA 52 PNG(정상38 바이트 동일), 512×512 4x4 시트4(비대상50셀 RGBA 동일), GIF16(갱신5, 기존11 바이트 유지), 비수정 GIF 프레임 RGB diff0, 개별 duration 유지. 기존 기술 수정 대상 치유사4프레임의 제거176좌표 재등장0; 범위 외 기존 기술 수정337픽셀 및 기타 자산 변경0. ChangedFrames.csv, FrameAudit.csv, GIFAudit.csv, PriorCleanupProtection.csv, CharacterStatus.csv, 실제 전후 비교판8, 생성 원화5, Manifest/SHA256 포함.

## 실제 납품
LIMITLESS_Player_CombatMotion_Correction10_v3_HEALER_REVIEW_20261215.zip / 11,407,094 bytes / SHA256 73299344776f9fe2c622607f85a3aba01dbdca69732fdc1211da67a215b9edfe / 119 entries, CRC 및 SHA118/118 일치. 대화 ZIP 납품. GitHub 문서만 기록.

## 미결과 보호
공식 장식·성구 길이/손 접점, 치유사 원화 디테일 및 헤어(청각 여성 기존 묶음머리와 공식 긴 머리 차이), 지체 Attack 휠체어 세부 및 프레임 연속성 미술 승인 필요. Intellectual Skill 기존 VFX 등 비발주 범위 보호. PNG/시트 게임 규격 충족과 미술 승인 및 Unity 검증은 별개. PASS0/PARTIAL10/HOLD40/FAIL0 유지. 기존 513픽셀 수정분·기존 수호자/투사 보완·공식50/800 보호. Unity/main 변경0.
