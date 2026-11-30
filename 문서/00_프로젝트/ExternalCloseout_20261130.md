# 잔여 외부 미술 마감 검수 — 2026-11-30

기준 제품 `b7d571ae3e24937b9439b44f2aae7c3b9bfd600e`, 브랜치 `codex/chapter3-integration-20261130`. Unity 6000.6.5f1 숨김 격리 배치 종료 0. 변경은 로컬 보고 문서뿐이다.

| 항목 | 판정 | 근거 |
|---|---|---|
| Field03 RockNorth | 실물 및 이전 기술 PASS, 미술 승인 HOLD | 실제 Unity 기존·v1·v2 [비교판](Evidence/ArtInspection_20261013/rock_unity_comparison_contact_sheet.png)을 재사용. v2 접지 차 0.001875 world 결과 재사용. F:/Downloads/Limitless_Sprites의 Rock B v2 ZIP SHA256 44d8f99bafe5eefc753c18c1ee179da491e935fdf415c60605e60b040e4f53dc. Git 및 GitHub에서 최종 승인 근거를 찾지 못했다. 외부 RockNorth는 제품에서 활성 유지. |
| 던전 B1 벽·단 | 격리 대체 가능 | 기존 승인 `LL_C1_D01B1_Wall_Straight_128_v1`과 `LL_C1_D01B1_B2_Transition_Stone_128_v1`를 같은 실제 씬에 반복 표시. 벽 4.50×0.70, 단 4.00×0.60의 월드 폭·높이와 중심이 일치. 기존 봉인 판·어두운 단·막힌 통로의 시각 의미가 남았다. 벽 Collider bounds와 봉인벽·접근점·기존 상호작용 좌표 표본의 충돌 판정이 유지됐다. 검수는 잠긴 상태에 한하며 해금 이후 진입·왕복은 이번에 재실행하지 않았다. 제품의 Kenney 벽·단은 활성 유지. |
| 과열 | 현행 표시 PASS, 최종 미술 승인 HOLD | 납품 ZIP과 제품 PNG가 바이트 동일. PNG SHA256 40c078dc7da032b8145fb3c3f6f17d8e90bb24d23434a2f7576e7175672ec1f4. 실제 Battle 현행 0배지·`과열 1/3`·`과열 2/3 위험`을 같은 조건에서 촬영했다. [Main18 최종 QA](Main18_Final_QA.md)의 미술 승인 보류를 변경할 이후 승인 근거는 확인되지 않았다. |

B1 및 과열 원배율 캡처와 비교판은 로컬 `Temp/ExternalCloseout1130`의 `B1_Wall_Step_Comparison.png`, `Overheat_Current_Comparison.png`. 이전과 같은 Unity Editor Search 시작 예외가 로그에 한 건 기록됐고, 대상 검수는 모두 완료했다.

## UNKNOWN 560개 후속 분류

[이전 감사](FinalExternalAudit_20261130.md)를 기준으로, 승인 기록이 특정하는 ZIP 및 외부 패키지의 실물과 SHA256 또는 동일 파일명·전체 RGBA를 대조했다. 씬·데이터·런타임 참조가 없는 기존 외부 세트는 보관으로 판정했다. 제품 표시 근거는 기존 현장 증거와 현재 씬·코드·직렬화 참조를 함께 사용했다.

| 분류 | 이번 이동 | 전체 |
|---|---:|---:|
| ORIGINAL | 172 | 394 |
| EXTERNAL | 3 | 13 |
| STORED_ONLY | 32 | 377 |
| UNKNOWN | −207 | 353 |

- **실사용 추가 3개** · Kenney 화폐 토큰은 `CurrencyPresentation.Icon`을 인벤토리·상점·전투 보상이 사용한다. 기존 소형 HP·MP 물약 외부 Sprite는 공용 ItemDefinition GUID를 통해 인벤토리 및 다른 상점에서 쓰인다. 시작 마을 상점의 승인 원화는 `ShopPresenter.ResolveShopItemIcon`의 해당 씬·상점에만 적용되어 있다. 물약은 기존 원화 재사용 후보이며 공용 화면 적용 여부는 별도다. 화폐 전용 승인 대체본은 확인되지 않았다.
- **보관 추가 32개** · 이전 복구/등록 외부 소품, 현행 카탈로그의 참조 없는 Kenney 아이콘, 이전 EarthRupture·FrostNova 시트. 철벽 Presenter의 `EarthRupture` 오브젝트명에는 승인 철벽 프레임이 전달된다.
- **UNKNOWN 353개** · 승인 출처가 남지 않은 프레임 및 런타임 선택을 확정할 수 없는 자산은 유지했다. 파일명이나 폴더 이름만으로 판정하지 않았다.

[전체 1,137행](ExternalCloseout_20261130/Visual_Inventory_Refined.csv) · [분류가 바뀐 207행](ExternalCloseout_20261130/Unknown560_Delta.csv) · [실사용 외부 13행](ExternalCloseout_20261130/External_References.csv).

제품 적용·기존 승인 원화 재제작·외부 파일 삭제·전체 UI 리뉴얼·main 병합·Push 없음. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
