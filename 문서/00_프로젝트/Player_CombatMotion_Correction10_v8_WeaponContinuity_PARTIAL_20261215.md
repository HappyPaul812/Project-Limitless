# 2026-12-15 / Correction10 v8 무기 연속성 표적 보완 — PARTIAL

## 기준
Codex 2297a2cc 원격 조회 422. 대표 발주 및 공개 PARTIAL10 원장, 기존 v7 실물과 이전 공식 API 시각 대조 기록 기준. 이번 전체 생성 시안의 무기 변형/여성 KO 회귀는 불합격으로 전량 제외. 기존 공식 원화 바이너리 미동봉(온라인 비교 참조). 실제 v7 기준 래스터 국소 작화 및 동일 캐릭터 장비 부품 회전/합성.

| 캐릭터 | 수정 | 변경 RGBA 픽셀 |
|---|---|---:|
| Hearing_Fighter_Male | Attack03, Skill01–04; 동일 검 고정 및 기존 망토 부품 적용 | 6877 |
| Intellectual_Mage_Female | Attack02–04 그립 국소 음영 | 39 |
| Intellectual_Marksman_Male | KO01–03 화살통 깃 색 보정 | 127 |
| Physical_Fighter_Female | Skill01–02 허브, Skill02 동일 검 | 1159 |
| Physical_Guardian_Male | Skill03 기존 활형 무기 → v7 Skill04 검 고정 | 604 |
| Visual_Mage_Male | Skill04 성구 상단/그립 실제 수정 | 26 |
| Physical_Healer_Male | 변경0, 기존 Attack/Skill 보호 | 0 |

총 15 PNG / 8832 RGBA 픽셀 / 6시트 / 7GIF. 130 PNG 중 비대상115 바이트 동일, 변경 시트 비대상81셀 RGBA 동일, GIF 비대상 프레임 RGB 동일 및 재생 시간 유지. 기존 투명화513 좌표 모두 보존(치유사176 포함). 모든 치유사 PNG·GIF·시트 변경0. HOLD40 제외, Unity/main 변경0.

## 미결
Physical_Healer_Male 공식 측면 차체·좌석 완전 일치 HOLD. Hearing_Fighter_Male 망토 접합과 남은 Attack/KO 방패·VFX는 미결. Intellectual_Mage_Female 세부 공식 장식/자루 길이, Marksman 공식 의상·폭 전환, Physical_Fighter_Female 공식 차축/차체·착석 및 Skill03/04, Physical_Guardian_Male 그립·방패/차체/KO 바퀴 정렬 미결. Visual_Mage_Male Skill04 실제 변경은 완료했으나 Codex 정확 잔재 좌표 미확보 및 미술 검수 대기. 기존 PARTIAL10/HOLD40 유지. 전체 신규 생성 시안 미채택, 실제 국소 래스터 수정으로 납품.

## 실제 ZIP
LIMITLESS_Player_CombatMotion_Correction10_v8_TARGETED_REVIEW_20261215.zip / 3,764,211 bytes / SHA256 cfc4f681bdd35337b6645370f662b6473764d3a8a0f87cd12b2fa00d90cb0b35 / CRC97 SHA96 검증. 변경 원장, Before/Delta, 128·64·40px 실제 크기 비교판, 고정 장비 부품, Manifest 및 SHA256 포함. v7 이후 델타, 승인 전 적용 금지.
