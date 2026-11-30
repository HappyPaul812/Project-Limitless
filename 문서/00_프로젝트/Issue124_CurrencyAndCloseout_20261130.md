# Issue #124 탈롄트 화폐 검수 및 잔여 마감 — 2026-11-30

브랜치 `codex/chapter3-integration-20261130`. Unity 6000.6.5f1. 화폐 비교·피해 틱 연결 표적과 B1 해금 왕복 배치 모두 종료 코드 0.

| 항목 | 결과 |
|---|---|
| 화폐 납품 | SHA256 `73cbb4df9e253a47788621f863087d05e2ca00ab48c57afc45d2f5ad20a62ed8`. CRC 26, Manifest 24, SHA256SUMS 25. 128px RGBA 확인. |
| 화폐 실제 표시 | `CurrencyPresentation.Icon`의 제품 사용처는 인벤토리 42px, 상점 42px, 전투 승리 25px. 기존 외부 링과 후보 T 금화를 같은 실제 UI에서 비교. 25px에서 T 판독 가능, 42px의 123,456 탈렌트 및 승리 10 탈렌트와 겹침 없음. 상점 가격 표시, 각 초기 소지금과 승리 시 +10 일치. 후보는 흰 틴트로 납품 원색을 표시. 거래 코드 및 화폐 파일·참조 제품 변경 0. 최종 승인 대기. |
| Field03 Rock B v2 | 승인된 RockNorth 연결 작업 5파일을 `c99554af1b25d7dc73a65f181aae3e95ec8d8743`로 커밋. 이전 표시·좌표·기존 Collider 및 접지 증거 재사용. |
| B1 벽·단 | `b997aa345cfb8ebe352997f8d9fc16edc255af5e`. 잠금 표본 반복 없이 해금 후 B1 y6.10→7.78 물리 접근, 실제 하강 상호작용으로 B2 (0,-8.5), y-9.62까지 이동해 실제 귀환 확인 버튼, B1 (0,6.8) 복귀. 기존 Main11 도착 상태 유지. 배치에 한해 일반 몬스터 조우 차단. 승인 직선 벽·전이석 4.50×0.70 / 4.00×0.60, 렌더러 중심·열림 표식 유지. |
| 승인 피해 틱 | `e333e707d483f5e751e6c5320fc9d11118f8922f`. 독과 비마도사 화상 제품 프레임 로더만 전환. Battle 한 행동에서 두 승인 Texture, 기존 피해 9+10, 남은 화상 1·독 2, 승인 마도사 FireballProjectile 연결 확인. 이전 전체 프레임·만료 검수는 재사용. |

[최신 외부 감사](ApprovedEnvironment_20261130/Visual_Inventory_Updated.csv)의 분류는 ORIGINAL 400 / EXTERNAL 2 / STORED_ONLY 388 / UNKNOWN 350입니다. 기존 외부 RockNorth, HP·MP, Acid Splash 및 비마도사 화상 틱의 정상 사용 참조를 제거했습니다. 구 Fireball의 일반 마법 기본 공격 폴백은 보존했습니다. B1 Kenney 앵커는 정상 런타임에서 숨겨집니다. 같은 Kenney 파일은 별도 B2 보스 후 단서의 조건부 경로와 연결돼 EXTERNAL로 남겼습니다. B2 조건부 에셋 참조는 해금 왕복 중 확인했고 보스 후 장면은 재실행하지 않았습니다. 기존 화폐는 승인 전까지 EXTERNAL입니다.

화폐 [증거] 로컬 `Temp/CurrencyCloseout1130/Talent_Currency_Actual_UI_Comparison.png`. B1 접근·B2 진입·B1 복귀 화면 `Temp/ApprovedEnvironment1130`. 과열·공용 물약은 기존 완료 제품 보호. Save 시험은 합성 프로필을 사용했으며 승리 로그의 슬롯 미선택 저장 경고와 기존 Unity Search 예외는 별도 기록. 외부 원본 삭제·신규 원화 제작·전체 UI 리뉴얼·main 병합·Push 없음.
