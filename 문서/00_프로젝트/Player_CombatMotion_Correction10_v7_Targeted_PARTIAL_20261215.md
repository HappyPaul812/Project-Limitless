# 2026-12-15 / Correction10 v7 잔여 작화 표적 보완 — PARTIAL

## 기준
대표 발주 및 공개 PARTIAL10 원장 직접 확인. 최신 Codex 67c49154 원격 조회 422, 상세 로컬 원장/좌표 미확보. 공식 Validated50 원화는 PARTIAL6종 이번 API 시각 확인, 치유사2종 이전 직접 시각 확인. 정확한 공식 Git blob 및 온라인 비교 HTML 제공, 오프라인 공식 원본 PNG 미동봉. 기존 RECOVERY50/12월11일 픽셀 보완 및 v3→v4 Skill→v5 Attack→v6 Attack 계층 적용본을 읽기 전용 기준으로 사용.

## 실제 변경
| ID | 변경 프레임 | RGBA 변경 픽셀 |
|---|---|---:|
| Hearing_Healer_Female | Attack02 | 101 |
| Physical_Healer_Male | Attack02–04 | 192 |
| Hearing_Fighter_Male | Attack03 | 559 |
| Intellectual_Mage_Female | Attack02–04 | 4355 |
| Intellectual_Marksman_Male | KO01–03 | 16102 |
| Physical_Fighter_Female | Attack02 | 180 |
| Physical_Guardian_Male | Attack04, Skill04, KO03 | 1301 |
| Visual_Mage_Male | 변경0 | 0 |

신규 생성 지적 남성 사수 KO3컷(공식 짧은 머리, 기존 착지 기준 정규화), 기타12 PNG는 국소 래스터 및 기존 동일 캐릭터 부품 기반 보완. 청각 여성 자루 하단 연장, 지체 치유사 청색 차체 국소 색상 및 좌석 접점 보정(완전한 공식 차체 복원 아님), 청각 투사 Attack03 밝은 타격 궤적 일부 제거 및 하체 기존 원화 복원, 지적 마도사 정상 Attack01 성구 머리 및 고정 자루 작화, 지체 투사 Attack02 바퀴 내부 팔레트 보정, 수호자 검 복원 및 KO03 우측 잘린 바퀴를 KO02 부품으로 보완. 시각 남성 Skill04에서 독립 알파 조각 미검출, Codex 정확 좌표 미확보로 정상 외곽 임의 삭제 금지. 청각 투사 Skill/방패, 지체 치유사·투사·수호자 정확 공식 차체/접점, 지팡이 장식·손 접점 및 새 KO 외형/비율 미술 검수 미결. 치유사 Skill 및 청각 남성·지적 남성 치유사 Attack 개선분 변경0.

## 기술 검수 및 납품
15 PNG / 22,790 RGBA 픽셀 / 7시트 / 9GIF, 128×128 RGBA 및 512×512 시트. 유효 130 PNG 중 비대상115 바이트 동일, 변경 시트 비대상97셀 RGBA 동일, GIF 비대상 RGB 동일 및 기존 시간 유지. 12월11일 제거513좌표 재등장0(치유사176 포함). HOLD40 변경0. Unity 및 main 변경0. 변경원장·Manifest·SHA256·Audit·실제 전후 비교7장 및 시각 남성 미수정 확대 검사판·공식 온라인 비교·KO 생성 원본 포함.
ZIP: LIMITLESS_Player_CombatMotion_Correction10_v7_TARGETED_REVIEW_20261215.zip / 4,800,531 bytes / SHA256 cc82fef0ebaec29e6a5936a3cb44457c1fd0d1247c89804abdb8d398b8829ee1 / CRC86 SHA85 PASS. 실제 델타, 승인 전 Unity 연결 금지. 적용 검수 순서: 기존 RECOVERY50+12월11일 보완, 치유사 v3→v4→v5→v6, 이후 v7 Delta/GameAssets. 기존 상태 PASS0/PARTIAL10/HOLD40/FAIL0 유지.