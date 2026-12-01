# 2026-12-01 전일 HOLD 표적 마감

기준 main `7f1587b83be3e6a3a214485f14c3b7bf42186f2e`, Unity 6000.6.5f1. 수정 커밋 `fd32f804e9c38946c8ea89984001134f4a74938c`, 독립 로컬 저장소의 `codex/hold-closeout-20261201`, LOCAL_COMMITTED / REMOTE_NOT_PUSHED.

## 1. 동료의 습격

11/30 실제 Battle GameView 및 좌표 로그를 재사용했습니다. 숲거미는 `Approved20261104/Spider/Walk/00~03.png`의 눈과 입, 화열딱정벌레는 `Ember_Beetle_Sprite_Sheet.png`의 Idle 00~03 셀 앞턱을 기준으로 판정했습니다. 두 원본 모두 머리가 왼쪽입니다.

| 몬스터 | 기존 왼쪽 이동 | 기존 오른쪽 이동 | 표시 원인 |
|---|---|---|---|
| 숲거미 | x 707→605, 머리는 오른쪽 | x 573→670, 머리는 왼쪽 | 습격에 사용한 걷기 프레임은 왼쪽 원본이나 기존 공유 정의가 오른쪽으로 지정 |
| 화열딱정벌레 | x 707→610, 머리는 오른쪽 | x 573→670, 머리는 왼쪽 | 습격에 사용한 대기 프레임은 왼쪽 원본이나 기존 공유 정의가 오른쪽으로 지정 |

습격 프레젠터에서 두 ID에만 원본 방향을 왼쪽으로 해석합니다. 좌측 이동 시 X +1, 우측 이동 시 X −1입니다. 기존 승인 원화, 몬스터 정의, 이동·타격 처리, 다른 Battle 및 World 렌더링을 보호했습니다. 기존 PASS 10종 재검수 0건입니다.

- 실제 수정 전 확대판 `Temp/HoldCloseout1201/Assault_Battle_before.png`, SHA256 `d0e6004e2fe5daba1a5f726b857e07c6d0ad9e99e1e8214ee829c76ec39752f2`. Start 칸은 표시 직전 샘플이며 머리 판정은 Mid/End에서 했습니다.
- 미반전 원본 비교판 `Temp/HoldCloseout1201/Assault_source_frames.png`, SHA256 `b880d68a6213f2896762f7acaa467ab61c713ebc6c4a59a4e97f17d61078c405`.
- Unity 6000.6.5f1 제공 Roslyn과 기존 Unity 컴파일 인자로 Assembly-CSharp를 격리 컴파일했습니다. 종료 0, 오류 0. Editor 배치는 라이선스 IPC 실패로 중단되어 수정 후 Battle 캡처는 미확인입니다. 로그는 `Temp/HoldCloseout1201/{roslyn,compile,after}.log`에 보존했습니다. 검수 복제본 임시 입력 3개는 백업 해시와 일치하도록 복구했습니다.

## 2. 기존 후보 마감

Main18 과열은 2026-11-30 바울 대표 최종 승인입니다. 현행 `Resources/Main18/UI/Status_Overheat.png`의 SHA256 `40c078dc7da032b8145fb3c3f6f17d8e90bb24d23434a2f7576e7175672ec1f4`이 기존 납품 및 감사표와 일치합니다. [승인 기록](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7276814951) · [적용 진행 기록](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7278968991)

F4 주민·모닥불 현행 배치와 폭군의 공용 한기·동상 VFX를 유지합니다. 시험 배치 및 전용 VFX와 나머지 구버전은 보관합니다. 아래 표는 11/30에 보존된 후보의 검수 이력입니다.

`Temp/FinalSync1130/NonIntegratingReports.bundle`의 보존 6개 브랜치, 최종 통합 인계 및 적용 커밋, 아래 표의 주요 ZIP과 제품 파일을 대조했습니다. 같은 파일명이라도 승인·적용 여부는 제품 경로와 바이트로 판단했습니다.

| 후보·버전 | 파일 | 미승인·미적용 사유 | 현재 승인 대체 자산 / 추가 승인 |
|---|---|---|---|
| 설빙의 폭군 Defeat4 v1 초판 | `LIMITLESS_Issue30_FrostTyrant_Defeat4_v1_20261127.zip` → `Art/FrostTyrant_B_Defeat4_2048x512_RGBA_CANDIDATE.png` | 납품 일치성 PARTIAL. FINAL에서 승인 참조 및 RGBA·알파 정리 | 승인 FINAL `FrostTyrantPresentation/Defeat4.png`. 구버전 보관, 추가 승인 불필요 |
| 설빙의 폭군 Attack4 v1 | `LIMITLESS_Issue30_FrostTyrant_Attack4_v1_CANDIDATE_20261127.zip` | Idle 대비 체급·자세 복귀 불연속 | 승인 v3 `FrostTyrantPresentation/Attack4.png`. 구버전 보관, 추가 승인 불필요 |
| 설빙의 폭군 Attack4 v2 | `LIMITLESS_Issue30_FrostTyrant_Attack4_v2_CANDIDATE_20261127.zip` | 잔류 알파 및 Idle 복귀 PARTIAL | 승인 v3 동일. 구버전 보관, 추가 승인 불필요 |
| 마도사 아이콘 가이아 웰 v1/v2·썬더볼트 v1 | `Mage_GaiaWell_Original_128_RGBA.png`, `Mage_GaiaWell_v2_128_RGBA.png`, `Mage_Thunderbolt_Original_128_RGBA.png` | v1 번개·가이아 30px 구분, v2 가이아 단일 인물·자기 보호 표현 PARTIAL | 승인 `Mage_GaiaWell_v3_128_RGBA.png`, `Mage_Thunderbolt_v2_128_RGBA.png`. 구버전 보관, 추가 승인 불필요 |
| 투사·사수 아이콘 v1 | `Fighter_Nando_Original_128_RGBA.png`, `Fighter_CriticalStrike_Original_128_RGBA.png`, `Sharpshooter_CompanionAssault_Original_128_RGBA.png` | 난도·회심 구분 PARTIAL, 동료 v1의 독립 원화 채택 보류 | 세 v2 승인 PNG 적용. 구버전 보관, 추가 승인 불필요 |
| 치유사 아이콘 v1 | `Healer_Cleanse_Original_128_RGBA.png`, `Healer_HealingLight_Original_128_RGBA.png` | 30px 무색 도상 구분 보완 전 버전 | `Healer_Cleanse_v2_128_RGBA.png`, `Healer_HealingLight_v2_128_RGBA.png` 적용. 구버전 보관, 추가 승인 불필요 |
| F4 입구 옆 피난 주민 시험 배치 | `05_wheelchair_approach_GameView_1280x720.png`와 소품 시험 `07_reuse_resident_only_GameView_1280x720.png`, 실제 내부 후속 배치 기록 | 기존 OGA07의 동일 외형 재사용과 정식 배치 결정 필요 | 승인 OGA07 원화, 현재 주민 대화·안내판. 전용 신규 자산 필요 미확정, 정식 배치 시 결정 필요 |
| F4 난로·모닥불 시험 배치 | `06_reuse_both_GameView_1280x720.png`, `08_reuse_fire_only_GameView_1280x720.png` | 시험 위치에서 천막 입구 또는 침엽수와 겹침. 닫힌 일반 난로 자산 확인 못함 | 승인 Arbel V3 / StarterVillage V4 모닥불은 야외 조건부 재사용. 닫힌 난로·배치는 기획 확인 후 승인 필요 |
| 폭군 전용 한기·동상 VFX v1 | `LIMITLESS_FrostTyrant_ColdVFX5_v1_REVIEW_20261127.zip` → `Art/Chill/Chill_8_4x2_RGBA.png`, `Art/Frostbite/Frostbite_8_4x2_RGBA.png` | ZIP의 두 전용 시트는 현행 공용 원화와 해시가 다르며 전용 적용·승인 기록 미확인 | `Battle/Cold/VFX/Chill.png`, `Frostbite.png`. 별도 전용 표현이 필요할 때만 승인·적용 검토 |
| 상태 아이콘 파일럿 v2 중 도발 v2·독 v1 | `LIMITLESS_Issue124_StatusIcons_Pilot1_v2_20261130.zip` → `Art/Status_Taunt_v2_128_RGBA.png`, `Art/Status_Poison_Original_128_RGBA.png` | 12px 무색 형태 판독 HOLD | 승인 도발 v3·독 v2 적용. 구버전 보관, 추가 승인 불필요 |

비아군 치유사 폴백 `HealerMagicalProjectile`은 제품 호출 미확인 경로입니다. 현재 아군 치유사는 `BattleProjectiles/Healer_Light`를 사용합니다. 별도 범위 메모. F4 전용 북쪽 이정표·피난 주민 원화, F5 P2 암반·온기 오버레이는 제안 또는 발주 HOLD입니다. 신규 납품 파일 근거는 확인되지 않았습니다. Chapter3 주요 통합 보고의 태온 새 표정·클로징 영상 역시 당시 미포함이 확인되며 해당 보고에 채택 대상 파일명이 명시되지 않았습니다. UNKNOWN 191건은 출처 또는 노출 근거 미확정으로 분류된 감사 항목입니다.

### 보존 브랜치 6개 대조

| 보존 ref | 기준 최종 main 대조 |
|---|---|
| `codex/f4-visual-audit-20261130` · `2fb8999e` | 배치 및 발주 검수. F4 바람막이 자체는 승인·적용, 시험 소품만 후보 유지 |
| `codex/issue130-f4-windbreak-audit-20261130` · `fd8ac877` | 바람막이 v1 승인 제품 `88974527`과 동일 SHA256. 미승인 목록 제외 |
| `codex/issue124-healer-vfx3-audit-20261130` · `6ec69948` | 치유의 빛·회복의 파동·정화 승인 제품 `05bd1e39`. 미승인 목록 제외 |
| `codex/issue124-basic-projectiles-20261127` · `1522a65e` | 기본 투사체 승인 제품과 철벽·수호의 맹세 적용 확인. 수호의 맹세 시트 SHA256 `a1593cd43d9d41f092192f9ddb52425b1ba09a0a36a4d398e444596f9dafda04` 일치. 격리 배치 자체는 별도 원화가 아님 |
| `codex/issue124-healer-skill3-review-20261127` · `32ff5267` | 승인 스킬 아이콘과 폭군 Attack4 v3·Hit4 v1·Defeat4 FINAL 적용 확인. FINAL 시트 SHA256 `feedd43f2f79486433f9e75b47ac5bc6af8f6626031178b3924e401b221adf16` 일치. 위 표에는 교체된 구버전만 기록 |
| `codex/issue132-local-sync-20261127` · `e2257a25` | 동기화·복구 독립 검증 증거. 미승인 아트 납품 없음 |

당시 공통 상태 HUD 기록의 재사용 대기 시작·진행·마지막 HOLD는 최신 `b7d571ae`에서 적용됐습니다. ZIP과 제품 PNG 3/3 SHA256 일치, 코드의 3단계 참조 확인. 폭군 VFX ZIP의 숨결 발사·피격·동결괴사 시트는 제품 `Main28FrostTyrant/{BreathCast,BreathHit,Cryonecrosis}.png`와 3/3 SHA256 일치하여 제외했습니다. 같은 이유로 최종 main에 적용된 F5 균열·화로 불꽃, Rock B v2, 적 깃털, 피해 틱, 탈롄트 및 기타 승인 적용 원화는 목록에서 제외했습니다.

[PR #134 최종 마감](https://github.com/HappyPaul812/Project-Limitless/pull/134#issuecomment-7280504726)과 병합 SHA를 확인했습니다. 해당 마감은 후보별 파일명을 명시하지 않아 로컬 보존 6개 브랜치와 11/30 통합·제외 문서로 목록을 작성했습니다. [GitHub 보고 댓글](https://github.com/HappyPaul812/Project-Limitless/pull/134#issuecomment-7298646783)에 검증 상태와 증거 SHA를 기록했습니다. 후보 적용·삭제·재제작 및 브랜치 병합·Push는 없었습니다.

## 후속 확인 · Unity 라이선스

Unity 6000.6.5f1 격리 Editor의 백그라운드 배치 1회에서 `LicenseClient-windows` 연결 거절과 라이선스 초기화 실패가 재현됐습니다. 재시도 없이 종료했고 두 몬스터 실제 Battle 재검증은 HOLD입니다. 수정 커밋 `fd32f804`를 유지했습니다. 격리 복제본의 프레젠터와 검수기는 이전 바이트로 복원했습니다. 로그 `Temp/HoldResidual1201/unity.log` 및 결과 `unity.result`.

## 3. UNKNOWN 191 파일 감사

[갱신 감사표](ExternalAuditFinalFallback_20261130/Visual_Inventory_Final.csv)는 기존 1,141행을 유지합니다. 기준 main의 파일과 로컬 파일이 일치하고 프로젝트 납품 SHA256에 대응하는 30건은 ORIGINAL로, 활성 GUID와 정확 Resources 키 참조가 없고 승인 카탈로그 대체본이 있는 Eldiran 구판 12건은 STORED_ONLY로 분류했습니다. ORIGINAL 분류는 원화 출처 기준입니다. Chapter2 전리품 아이콘의 과거 미술 승인 기록은 그대로입니다. 근거가 부족한 149건은 UNKNOWN으로 유지했습니다.

| 분류 | 이전 | 현재 |
|---|---:|---:|
| ORIGINAL | 482 | 512 |
| STORED_ONLY | 468 | 480 |
| UNKNOWN | 191 | 149 |
| EXTERNAL | 0 | 0 |

Kenney `rpgTile152.png`의 GUID는 기준 main 제품 씬·데이터에 없습니다. 두 Editor 메뉴 생성기 `Dungeon01B1Builder.Build()`와 `Dungeon01B2Builder.Build()`는 대상 씬이 이미 있으면 덮어쓰기를 막습니다. 대상 씬이 없는 상태에서 메뉴를 실행하면 Kenney Sprite를 배치하고 같은 씬 경로에 저장하므로 재유입 경로가 남아 있습니다. `KenneyRpgBaseImportSettings`는 해당 폴더의 임포트 설정만 담당합니다. 생성기는 실행하지 않았습니다.

[Issue #124 정정 및 검증 상태 보고](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7298901173). 제품 코드·씬·원화 및 Save 변경 없이 로컬 문서와 감사표만 갱신했습니다.
