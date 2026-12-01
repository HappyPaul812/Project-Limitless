# 외부 자산 재유입 방지 및 구버전 정리 조사 · 2026-12-01

제품 기준 `7f1587b83be3e6a3a214485f14c3b7bf42186f2e`. 수정 `764e76e2` · `codex/hold-closeout-20261201` 독립 로컬 저장소 · LOCAL_COMMITTED / REMOTE_NOT_PUSHED. 숲거미·화열딱정벌레 수정 `fd32f804`는 조상 이력으로 유지했습니다.

## 1. Editor 생성기

| 생성기 | 승인 석재 | 기준 씬에서 동일 GUID 참조 |
|---|---|---:|
| B1 | `Assets/_Project/Art/Environment/Dungeon01B1/V1/Ground/LL_C1_D01B1_Floor_Stone_A_128_v1.png` · `59950ae2f6dc7a04c96b2465e33c63a3` | 63 |
| B2 | `Assets/_Project/Resources/Art/Environment/Dungeon01B2/V1/Ground/LL_C1_D01B2_Floor_Stone_A_128_v1.png` · `de96bc8478606b74a818b7288a42dec8` | 54 |

두 `LoadAssetAtPath<Sprite>` 경로만 교체했습니다. 등록 메타의 중앙 Pivot·Full Rect·128 PPU를 확인했습니다. 생성기의 Transform 배율이 Sprite bounds를 실제 목표 폭·높이로 정규화하고 벽 Collider는 같은 bounds에 같은 배율을 사용합니다. 생성기 코드의 좌표·크기 산식·기존 씬 덮어쓰기 차단·퀘스트·씬 및 GUID 파일은 그대로입니다.

Unity 6000.6.5f1의 Roslyn과 기존 격리 Unity Editor 응답 파일로 Editor 어셈블리를 컴파일했습니다. 종료 0, C# 오류 0. 컴파일 로그 `Temp/AssetReentry1201/editor.log`. Unity Editor 및 씬 생성기는 실행하지 않았습니다. 제품 씬에 이전 Kenney GUID 참조가 없고 두 생성기에서도 해당 경로가 제거됐습니다. 변경 경로는 C# 두 파일입니다.

## 2. 구버전 및 중복 조사

GB는 10억 바이트입니다. 프로젝트의 미디어 작업 폴더, 로컬 Temp 및 F:/Downloads의 프로젝트 납품 영역에서 PNG·GIF·APNG·ZIP 26,413개 경로를 수집했습니다. 형식 수는 PNG 25,904, GIF 175, APNG 46, ZIP 288입니다. 크기가 같은 파일끼리 SHA256을 대조했습니다. 등록 worktree·격리 Unity 프로젝트, 도구 캐시 등은 이 수치에 전부 포함되지 않습니다. 보존 경로와 유일본을 우선 보호하고, 용량은 논리 파일 길이를 사용했습니다.

| 구분 | 경로와 검증 | 예상 확보 |
|---|---|---:|
| 삭제 가능 · 로컬 전용 3개 | `Temp/HoldCloseout1201/{Assembly-CSharp.dll,Assembly-CSharp.pdb,Assembly-CSharp.ref.dll}`. 게임 프로젝트 및 Git에 등록되지 않은 과거 Roslyn 출력입니다. 기존 커밋·소스·응답 파일·로그로 재생성 가능합니다. | **0.001393 GB** |
| 보존 필수 · 대표 파일 | 폭군 Defeat4 초판 ZIP 0.017444 GB, Attack4 v2 실패 ZIP 0.018344 GB, F2 v3·FULLREDRAW 시안 0.000229 GB. 구버전 QA에 인용되는 납품·비교 이력입니다. 승인 원본과 ZIP, 유일본, 라이선스, 복구/Discord/Save 자료를 보호합니다. | 0 GB |
| 보존 필수 · Git 추적 구판 | Eldiran OGA 구판 12개 0.000010 GB. 기준 main에서 정확 GUID와 Resources 키 참조가 없으며 승인 카탈로그 대체본을 확인했습니다. `7f1587b8`의 Git 객체로 복구 가능하며 현 조사에서는 원본 보관 결정을 유지합니다. Git 작업 디렉터리 삭제로 객체 DB 용량은 회수되지 않습니다. | 0 GB |
| 판단 보류 · 고유 검수 자료 | 실제 Battle GameView, 후보 비교 PNG, 시험 ZIP 등에서 검수 경로 또는 재생성 가능성이 미확정입니다. 주요 조사표의 보류 파일 523개의 논리 용량은 0.246498 GB이며, 이 중 중복은 아래 상한과 겹칠 수 있습니다. | 미확정 |
| 판단 보류 · SHA256 중복 | PNG·GIF·APNG·ZIP의 경로별 등가본을 확인했습니다. 보호 경로를 제외하고 해시당 최소 1개를 남겨 계산한 보류 중복의 논리 상한은 1.319438 GB입니다. 파일명·상대경로·임포트 GUID·증거 링크와 하드링크 여부까지 확인된 확보량은 아닙니다. | **확보량 산정에서 제외** |

개별 경로와 바이트, Git 추적 여부, 판정 이유는 `Temp/AssetReentry1201/cleanup_candidates.csv`에 있습니다. 전체 해시 중복은 `duplicate_disposition.csv`에 있습니다. `animation_exact_duplicates.csv`와 `zip_exact_duplicates.csv`는 애니메이션과 ZIP의 비교 위치를 추려 볼 수 있습니다. 예를 들어 독침벌 v1 다운로드 ZIP과 `Temp/ArtDeliveryInbox/Phase3_Bee_OriginalZip_COPY_f7db9d33.zip`은 각각 2,291,579바이트로 SHA256이 일치합니다. 별도 납품 경로와 승인·이력 증빙을 확인하기 전에는 보류합니다. 실제 삭제 0건입니다.

## 3. UNKNOWN 149 후속 분류

- **ORIGINAL 1건**. F2 자연형 그루터기 v4. 기준 main PNG가 승인 정본의 SHA256과 일치했습니다. 이름에 CANDIDATE가 남아 있으나 승인 근거가 있습니다.
- **STORED_ONLY 2건**. Chapter1 독성 늪·고대 지하 성소 전투 배경. 10/03 편입 Inventory와 바이트가 일치하고, 기존 미배정 기록 및 기준 main의 GUID·파일명 참조 부재를 확인했습니다.
- **UNKNOWN 146건**. 근거가 부족한 나머지 항목은 유지했습니다. [갱신 감사표](ExternalAuditFinalFallback_20261130/Visual_Inventory_Final.csv)

[GitHub Issue #57 보고](https://github.com/HappyPaul812/Project-Limitless/issues/57#issuecomment-7299149353). 작업은 로컬 브랜치에 기록했고 main 병합·Push는 없습니다.
