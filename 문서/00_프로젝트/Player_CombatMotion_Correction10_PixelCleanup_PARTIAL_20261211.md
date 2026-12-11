# 2026-12-11 / Correction10 부분 실물 수정 — PIXEL CLEANUP PARTIAL

## 기준 및 입력
- 기획 [21c3caeb](https://github.com/HappyPaul812/Project-Limitless/commit/21c3caeb540ac2ed28bd4098e835d857bfb66086), [PARTIAL10 원장 3cb30e2a](https://github.com/HappyPaul812/Project-Limitless/commit/3cb30e2a560b4b9b65d9bfc86c0fcf7439e62f57) 직접 조회. 대상 10종 ID 확정.
- Library RECOVERY50 Correction2 ZIP 62,618,352 bytes 실물 확보, SHA256 c33569e16f5c49cc8fa5cfee56babbe9f2eabd310ec47e7b6bb436d73071e621 일치. 3~5차 원본에서 대상 프레임 추출. 원본 ZIP 쓰기 없음.

## 실제 수정 (분리 픽셀 기술 보완만)
| ID | 수정 프레임 | 제거 픽셀 |
|---|---|---:|
| Physical_Fighter_Female | Attack01, Skill01/02 | 153 |
| Visual_Mage_Male | Attack04 | 79 |
| Intellectual_Healer_Male | Attack04 | 115 |
| Hearing_Healer_Female | Attack03 | 7 |
| Intellectual_Mage_Female | Attack02/03 | 105 |
| Physical_Healer_Male | Attack03/04 | 54 |

6종 10 PNG / 513 픽셀만 투명화, 6 시트 및 7 GIF 갱신. 실제 전후 이미지·제거 픽셀 비교판, Manifest, SheetAudit, GIFAudit, SHA256SUMS 포함. 수정 마스크 외 RGBA 동일 및 시트 외부 픽셀 동일 확인. GIF 원본 프레임수/개별 duration 및 마스크 외 디코딩 RGB 동일. ZIP CRC 및 SHA 38/38 확인.

## 미결 / 제한
현재 세션 이미지 생성 도구 미제공. 공식 Visual_Mage_Male 원화 GitHub 실제 시각 확인(351b7fdd3d9943ad05a34250655f61a78e904574); 컨테이너 raw.githubusercontent.com DNS 실패 및 공식 원화 바이너리 미확보로 공식 원화 합성 비교판 미제작. 무기·머리·휠체어 재작화 0. 임의 합성/포즈 복제로 완료 처리하지 않음.
- Hearing_Fighter_Male 무기/방패/VFX, Hearing_Healer_Male 성구, Intellectual_Marksman_Male KO 헤어, Physical_Guardian_Male 검/KO/휠체어: 미수정.
- Hearing_Healer_Female 성구 및 우측 연결 조각, Intellectual_Healer_Male 성구, Intellectual_Mage_Female 지팡이, Physical_Healer_Male 성구 및 Attack02 무기처럼 보이는 분리 부분, Physical_Fighter_Female Attack02 및 휠체어 구조, Visual_Mage_Male Skill04: 미결. 분리 픽셀 제거 외 품질 승인 없음.
- 전체 기존 판정 PASS0/PARTIAL10/HOLD40/FAIL0 유지. 기존 HOLD40, Hearing_Guardian_Female Attack02/03, Heartscar_Fighter_Male KO03, 공식50/800 및 main/Unity 변경0.

## 실제 납품
LIMITLESS_Player_CombatMotion_Correction10_PIXEL_CLEANUP_PARTIAL_REVIEW_20261211.zip
1,766,886 bytes / SHA256 7530bc3736c5caf12a3893309e3eb224ecdb3133a7124ffb77a50a41ae874b75 / 39 entries.
대화 다운로드용 실물 델타 ZIP. 요청된 최종 Correction10_REVIEW ZIP 미완성으로 구분. GitHub에는 문서만 기록.
CORRECTION10_PIXEL_CLEANUP_PARTIAL / TARGETS_IDENTIFIED_10 / TECHNICAL_FRAMES_CHANGED_10 / NEW_ART_0 / NOT_UNITY_APPLIED.
