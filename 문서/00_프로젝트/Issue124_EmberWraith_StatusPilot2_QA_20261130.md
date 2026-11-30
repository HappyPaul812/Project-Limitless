# Issue #124 불씨망령 및 상태 HUD 격리 검수 — 2026-11-30

기획 2f70c345b641d56057a9ca92c4242c7d6d067464와 #124 납품을 대조했다. 제품 기준 b0c54d8fbc2a3ff84c4d4a0a8eaf8a80975c3968, 브랜치 codex/chapter3-integration-20261130. Unity 6000.6.5f1, 숨김 격리 Battle, 최종 종료 코드 0. 신규 원화의 제품 반영은 대표 승인 대기다.

| 항목 | 판정 | 근거 |
|---|---|---|
| 불씨망령 ZIP | PASS | SHA256 169e6c31602194f0fabd72dd89e602669cdb98d24395aed82926eeead057fe4e, CRC 39, Manifest 37, SHA256SUMS 38. 32×32 RGBA 7프레임 및 60ms 확인. |
| 불씨망령 표시 및 방향 | PASS | 실제 52×52 Battle. 밝음 Field_01 및 어두움 Dungeon_01, 각 기존과 후보에 정상 우향·좌상·우하 총 12회. 후보의 선단과 잔상이 첫·중간·마지막 촬영에서 각각 이동 앞·뒤 일치. 방향 수정 0. |
| 불씨망령 계약과 화풍 | PASS | 준비 0.26초·비행 0.35초 계약으로 비교했고 폴링 캡처는 약 0.280 / 0.360초. 표본 기존·후보 모두 비행 중 피해 0, 착탄 피해 26 한 번·화상 수치 0으로 동일. 진홍색 재·불씨가 몬스터와 어울리고 마도사 기본 불 및 승인 파이어볼의 밝고 둥근 불덩이와 구분된다. |
| 상태 아이콘 v2 ZIP | PASS | SHA256 dc32bd40c45193efd956c84a42978a7e173f9239c246a944597be66e06d5558f, CRC 77, Manifest 75, SHA256SUMS 76. |
| 도발 v2·독·감전 HUD | PASS | 밝고 어두운 실제 Battle 8장. 일반 12px와 한기 확장 14px. 도발 2·독 3·감전 1과 화상 2·한기 2회의 기존 문구 및 슬롯 유지. 겹침 없음. 실제 경로 pawn_right·VenomWard_06·power와 비교했다. 도발 스킬과 썬더볼트는 별도 Sprite이고 독 틱은 Acid Splash 참조를 유지했다. |
| 12px 무색 형태 | HOLD | 14px에서 도발의 뾰족한 윤곽과 감전의 사선이 보인다. 12px에서는 도발·독 내부가 뭉쳐 아이콘만으로 즉시 구별 가능한지 확신하기 어렵다. 상태명은 읽힌다. |
| 길 특성 5종 | 재사용 가능 / HUD 검증 HOLD | 집중→시각, 잔향→청각, 패턴 익히기→지적, 굳건한 자리→지체, 회복탄력→마음의 상처. 현재 HUD는 PathPresentationResolver의 각 PathDefinition.traitIcon을 사용하며 외부 eye-target/sound-waves/mesh-network/cog/heart-shield가 연결되어 있다. 승인 Trait5 리워크는 정식 재사용 후보이며 30/40px 기존 검수의 12/14px 가독성 재확인이 필요하다. 공식 길 문장은 별도다. |
| 과열 | 출처 PASS / 최종 미술 승인 HOLD | Main18 납품 UI/Status_Overheat.png → Resources/Main18/UI/Status_Overheat. 128×128 RGBA, SHA256 40c078dc7da032b8145fb3c3f6f17d8e90bb24d23434a2f7576e7175672ec1f4 일치, 최초 등록 543e82b3. Main18 최종 QA의 미술 승인 보류 이후 별도 최종 승인 근거 미확인. 신규 발주 대상에서 제외하고 승인 이력 확인. |

[길 능력 5종 대표 승인](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7091428274) · [Main18 원본 감사](Main18_Art_Source_Audit.json) · [Main18 최종 QA](Main18_Final_QA.md).

실제 화면 44장은 로컬 저장소의 Temp/StatusEmber1130에 있다. 비교판 Battle_Overview.png, Battle_Direction.png, Battle_HUD.png, Battle_HUD_Shape.png. 도발과 썬더볼트 스킬 그림은 제품 Sprite를 비교판에 병기했다. 25행 감사와 기존 마도사 Battle 화면 재사용. HUD는 게임의 표시 모델에 동시 상태를 공급해 검사했다. 검증 로그에는 배치 시작 시 Unity Editor Search 인덱스 예외가 한 건 있었으며 이후 Battle 실행과 캡처는 정상 완료했다. 침묵·전투불능·행동 중·재사용 대기 3단계는 변경하지 않았다. 제품 코드·자산·Save·UserData·main 변경 없음. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
