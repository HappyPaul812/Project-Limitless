# 리뉴얼 잔여 기술 작업 최종 통합 후보 · 2026-12-01

기준 main과 11/30 복구 지점 `7f1587b83be3e6a3a214485f14c3b7bf42186f2e`. 후보 `codex/renewal-final-candidate-20261201`, Unity 6000.6.5f1. LOCAL_COMMITTED / REMOTE_NOT_PUSHED. 일일 마감 승인 대기.

| 포함 기준 | 통합 후보 내용 |
|---|---|
| `fd32f804` | 숲거미·화열딱정벌레 동료의 습격 방향. 실제 Battle 좌우 4/4, 종료 0. |
| `764e76e2` | B1·B2 구형 생성기의 각 층 승인 석재 경로. 격리 재생성 B1 63개·B2 54개 참조, 충돌·동선 기하 및 연결 데이터 일치, 종료 0. |
| `91b9807b` | [최종 Unity 검증 보고와 실제 비교판 경로](Unity_HOLD_RuntimeVerification_20261201.md). Main11 전체 플레이는 이번 검증 범위에서 제외. |
| `bd5ee703`, `0d2f6f81` | [HOLD·과열 승인 정정](HOLD_Closeout_20261201.md), [최신 감사표](ExternalAuditFinalFallback_20261130/Visual_Inventory_Final.csv), [재유입·구버전 조사 기록](ExternalAssetReentry_CleanupAudit_20261201.md). UNKNOWN 146. |

제품 코드 세 파일의 Git blob은 각각 실제 표적 검증 대상 커밋과 동일합니다. ProjectVersion, 원본 씬, GUID, Save/UserData 및 승인 원본을 후보 변경에 포함하지 않았습니다. 기존 PASS 재실행, UNKNOWN146 추가 감사, 구버전 정리, main 병합 및 Push는 수행하지 않았습니다.

## 관련 기획 기록

- [11/30 최종 기획 인계 스냅샷](FinalSync_20261130/PLANNING_LATEST.md) · 기획 `f27151d1`. 기존 승인 적용 및 폴백 감사 이력을 따릅니다.
- Main18 과열은 11/30 대표 최종 승인으로 현행 원화를 유지합니다. F4 현행 주민·모닥불과 폭군 공용 한기·동상 VFX를 유지하고 구판은 보관합니다. [기획 승인 댓글](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7276814951) · [기획 인계 커밋 eea7a158](https://github.com/HappyPaul812/Project-Limitless/commit/eea7a158882a101e6a99723082b404b6b752de5f) · [승인 적용 기록](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7278968991)
- [실제 Battle 검증 보고](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7299557740) · [격리 생성 검증 보고](https://github.com/HappyPaul812/Project-Limitless/issues/57#issuecomment-7299653986)

일일 마감 승인 전에는 후보 상태로 보존합니다.
