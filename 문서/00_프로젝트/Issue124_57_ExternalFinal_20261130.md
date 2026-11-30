# Issue #124·#57 탈롄트와 B2 외부 참조 마감 — 2026-11-30

브랜치 `codex/chapter3-integration-20261130`, Unity 6000.6.5f1 표적 배치 종료 0. 기존 PASS는 재사용했습니다.

| 작업 | 결과 |
|---|---|
| 승인 T 금화 | `87b44d07eda7824df68a2260e9e3ee09c43c83cb`. 검수 원본 PNG를 공용 `CurrencyPresentation`에 연결. 인벤토리·상점·승리 보상이 같은 경로를 사용합니다. 기존 42/42/25px 비교를 재사용했고 제품 인벤토리의 Sprite, 원색과 소지금 123,456을 확인했습니다. 경제 로직 변경 없음. |
| B2 단서 | `8f85d7a30b6195c8c509603139c04ccfb41dbf1a`. MainQuest11DungeonFlow.Stone의 구형 첫 렌더러 추적을 제거하고 승인 `LL_C1_D01B2_Floor_Stone_A_128_v1`를 명시해 단서 7개에 재사용. 보스 전 숨김·장벽 활성, 보스 후 단서·석판 표시 및 장벽 해제 확인. 합성 Main11 목표 9→11에서 확인했으며 보스 재전투를 하지 않았습니다. 단서 크기·색·위치·정렬, 퀘스트 처리와 석판 지급은 기존 유지. 신규 발주 없음. |

실제 근거는 로컬 `Temp/ExternalFinal1130/Currency_Product_GameView_1280x720.png`, `B2_PostBoss_Clues_Comparison.png`. 금화 전 사용처 비교는 이전 `Temp/CurrencyCloseout1130/Talent_Currency_Actual_UI_Comparison.png` 재사용.

## 감사표

UNKNOWN 350개 가운데 84개를 추가 분류했습니다. 승인 ZIP과 정확한 파일/픽셀 대조로 자체 원화 30개, 구 External50·PVFX RadiantHeal 등 출처와 참조 부재가 확인된 보관 54개입니다. 266개는 근거 부족으로 UNKNOWN 유지입니다. 전체 1,141개는 ORIGINAL 431 / EXTERNAL 0 / STORED_ONLY 444 / UNKNOWN 266입니다. EXTERNAL 0은 확인된 정상 사용 경로 기준이며 UNKNOWN의 외부 사용 여부는 아직 미확정입니다.

이전 외부 화폐 원본과 Kenney 타일은 보관합니다. Kenney는 직렬화된 구형 지형 앵커와 실패 시 폴백에 남으며 정상 B1/B2 렌더러가 숨깁니다. 보스 후 단서의 현행 참조는 승인 Sprite로 전환됐습니다. [전체 감사표](ExternalFinal_20261130/Visual_Inventory_Updated.csv) · [변경 84행](ExternalFinal_20261130/Unknown350_Delta.csv).

기존 Field03, B1, 피해 틱, 과열, 공용 HP·MP 원화 및 Save/UserData 보호. 원본 삭제·main 병합·Push 없음. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
