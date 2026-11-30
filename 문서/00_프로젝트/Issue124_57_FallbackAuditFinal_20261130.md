# 외부 애셋 최종 마감 감사 — 2026-11-30

브랜치 `codex/chapter3-integration-20261130`. [이전 감사](Issue124_57_ExternalFinal_20261130.md)의 정상 사용 외부 0건을 기준으로 후속 조사했습니다.

## 구형 지형과 폴백

`DungeonEnvironmentRenderer.OnDisable`이 기존 SpriteRenderer를 다시 활성화하며, 프로필 검증 실패 경로도 기존 앵커를 유지합니다. 이전 B1 63개·B2 54개 SpriteRenderer 블록이 참조하던 Kenney `rpgTile152.png`의 씬 GUID를 각 층의 기존 승인 Floor Stone A로만 바꿨습니다. 제품 `ad05382a6a57f8efa7cfaa2c0e797f72bce58d9e`.

Unity 6000.6.5f1 격리 씬에서 정상 렌더러를 꺼서 폴백을 확인하고 다시 켰습니다. 실제 폴백 117개의 표시와 이전 스프라이트 대비 월드 XY 크기·중심 일치, 기존 Collider bounds, 정상 표시 렌더러 30개/26개의 복귀를 확인했습니다. 프로필 오류 분기는 정적으로 확인했습니다. 정상 룰·보스·이동의 기존 PASS는 재시험하지 않았습니다. 종료 0. 기존 Unity Search 시작 예외는 로그에 남았습니다.

Kenney 파일명 참조는 Editor의 구형 던전 생성기 두 곳에 남고 현재 플레이어 빌드 씬과 런타임에서 제거됐습니다. Field08의 옛 잔디·나무는 이전 활성/비활성 비교 근거를 재사용했습니다. Main17 정상 표시 경로가 그 숨은 앵커를 다시 여는 소비자는 확인되지 않았습니다. 기존 씬 보관·외부 파일·라이선스는 유지했습니다.

## UNKNOWN 후속 분류

| 분류 | 전체 | 이전 대비 |
|---|---:|---:|
| ORIGINAL | 482 | +51 |
| EXTERNAL | 0 | 유지 |
| STORED_ONLY | 468 | +24 |
| UNKNOWN | 191 | −75 |

기존 UNKNOWN 266개를 승인 ZIP·Git 제품 바이트·승인 SHA 목록과 대조해 Main20, 북부 F1, 숲거미·올빼미·독침벌 등의 51개를 원화로 확정했습니다. 구형 숲거미 프레임 24개는 구 ZIP 바이트 일치와 빈 현행 Resources 경로를 근거로 보관 전용으로 분류했습니다. 해당 구 프레임의 권리 출처는 별도 미확정입니다.

실사용 외부 신규 확인 및 신규 제작 발주 대상 **0건**. UNKNOWN 191개는 출처 또는 실제 노출 근거 부족입니다. [최종 감사표 1,141행](ExternalAuditFinalFallback_20261130/Visual_Inventory_Final.csv) · [변경 75행](ExternalAuditFinalFallback_20261130/Unknown266_Delta.csv). 폴백 실제 화면은 로컬 `Temp/FallbackFinal1130/Fallback_Dungeon_01_GameView_1280x720.png` 및 `Fallback_Dungeon_01_B2_GameView_1280x720.png`.

탈롄트·B2 단서·기존 승인 원화와 Save/UserData 보호. 외부 파일/라이선스 삭제, 신규 제작, main 병합 및 Push 없음.
