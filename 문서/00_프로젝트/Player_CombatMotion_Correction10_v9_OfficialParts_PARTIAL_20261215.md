# 2026-12-15 / Correction10 v9 공식 부품 기반 국소 보완 — PARTIAL

## 기준 및 방식
- 대표 발주 및 v8 실물 델타 적용 기준. 1f00591d 원격 조회 422로 최신 상세 검수 내용 미확보. 이번 v9 전체 생성 시안은 무기 변형으로 불합격, 전량 미사용. 기존 시트의 지정 셀만 국소 래스터 수정.
- 공식 Mobility/Physical_Healer_Male.png Git blob bb92d84d2ecded532aa1dc37848e26701411e528을 GitHub API base64로 실제 조회, PNG IDAT 해제 후 좌향 측면 바퀴 영역 (48,200)-(98,252) 추출. 63색 팔레트+투명으로 전송하여 실제 원화 유래 청색 원판/금색 십자 허브를 고정 부품화. 공식 원본 전체 PNG 및 무손실 원본 크롭은 아님. 수작업 차체 지지대, 앞바퀴/포크/좌석 연결부와 결합. 지체 여성 투사에도 동일한 공식 계열 허브 후보 사용(각 캐릭터별 정확한 공식 부품 동일성은 미확정).
- 기존 성구와 검의 형태는 유지, v8의 무기 개선분 보호 우선.

## 실제 변경
| ID | 프레임 | RGBA 변경 픽셀 |
|---|---|---:|
| Physical_Healer_Male | Attack02–04 | 3177 |
| Hearing_Fighter_Male | Attack03/04, Skill01–04 | 506 |
| Intellectual_Mage_Female | Attack02–04 | 210 |
| Intellectual_Marksman_Male | KO03 | 613 |
| Physical_Fighter_Female | Attack02, Skill01/02 | 2603 |
| Physical_Guardian_Male | KO03 | 4303 |
| Visual_Mage_Male | Skill04 | 149 |

18 PNG / 11561 RGBA pixels / 7 sheets / 9 GIF. 치유사3컷의 동일 허브·차축 지지부 실제 구조 변경, 청각 투사 Attack04 중복 하단 칼날 제거(Attack03은 2px 망토 수정만), Skill01–04 기존 검을 건드리지 않고 망토 접합 뒤쪽 보완. 지적 마도사 및 시각 마도사 자루 연장, 손 영역 유지. 지적 사수 KO03 뒤쪽 8px 폭 축소(앞쪽 머리 보존), 지체 수호자 KO03 x=-14px 강체 이동, y 및 바퀴 크기 유지. 기존 비대상 시트 94셀 RGBA 동일. 변경된 GIF 9개 기존 프레임 수/시간 유지, 비수정 프레임 디코딩 RGBA 차이0. 이전 제거513픽셀(치유사176 포함)의 변경 대상 좌표 재점유0; 그 외 프레임은 델타 미포함. 치유사 Skill 전체와 청각/지적 치유사 미수정, HOLD40 미변경.

## 납품
LIMITLESS_Player_CombatMotion_Correction10_v9_TARGETED_REVIEW_20261215.zip / 4743197 bytes / SHA256 bc0cb957f9d600b4f19f923a6f0519d98797d5099b2fbe2f85ece6993380135c / CRC111 / SHA110 검증. Before/Delta, 128/64/40px 실크기 비교, 실제 원화 유래 바퀴 크롭 및 마스터, 전후 비교, Manifest/SHA256/원장/제작 스크립트 포함. v8 누적 적용 후 v9 Delta/GameAssets를 별도 검수, Unity 반영 전 미술 승인 필수.

## 미결
기존 공식 측면 차체 전체/착석 자세 완전 일치 미확정. 청각 투사 방패(Attack/KO) 및 VFX 전부 분리 미결. 지적 마도사/시각 마도사 공식 장식 완전 일치 미확정. 지적 사수 KO01/02 의상, 지체 수호자 그립·방패·차체 미결. v9는 전체 완성본 아님. PASS0/PARTIAL10/HOLD40/FAIL0 유지. Unity/main 변경0.
