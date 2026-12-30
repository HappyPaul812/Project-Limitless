# 플레이어 전투 모션 50종 통합 검토

## PR 초안

- 제목 이슈 #135 플레이어 50종 전투 모션·고정 배치 및 승인 도망음 통합
- 대상 `main` 기준 `1b947c2d`. 검토 소스 `codex/player-combat-motion50-20261230`. 제품 작업 범위 `8cace616..HEAD`를 기준으로 선별합니다.
- `8cace616`과 원격 기준의 Unity 트리는 동일합니다. 두 기준의 차이는 로컬 도구와 문서 14개입니다. 기존 격리 브랜치에서 승인된 작업 범위를 원격 기준에 적용하는 3방향 사전 검사를 통과했습니다. 로컬 PR 후보 `codex/player-combat-motion50-pr-ready-20261230`는 원격 main을 부모로 하고, 검증 문서와 제품 범위를 포함합니다.
- 50종 게임 적용은 제품/근거 `0b15be5e`/`4ada7bd2`. 최초 보완 10종 미술 승인, 기존 후보 40종의 미술 HOLD 승계. 양 진영 고정 슬롯·공식 표시 배율 `39d283e6`, 파티 UI 일치 `f7797071`, 두 사수 장착 및 저장 복원 `c0d2d30b` 근거 승계. Chapter1~4 전체 연속 완주 추가 검증은 종료 지시대로 범위에서 제외했습니다. 실물 입력장치 조작은 이 브랜치에서 미검증입니다.
- 제품 브랜치 원격 공개 및 PR 개설은 대표 확인 후 진행합니다. GitHub 이슈·인계 문서로 이번 로컬 상태를 보고합니다.

## 기본 전투 SFX

`F:/Downloads/LIMITLESS_Basic_Battle_SFX_v2_REVIEW_20261230.zip`의 CRC, Manifest, SHA256SUMS와 PCM 16비트/48kHz/모노 16개를 대조했습니다. 이음 납품본 Manifest에서 대표 1번 선택이 표시된 도망 성공음만 원본 바이트 그대로 연결했습니다. 5직업의 휘두름·발사/명중 10개, 방어·방어 피격·아이템·일반 피격 대체·KO 5개는 개별 승인 대기입니다. 공격 모션·타격·피해·SFX 동기 PASS는 기록하지 않습니다. 개별 해시는 로컬 `BattleSfxCloseoutEvidence/Inventory.json`에 있습니다.

제품 6cca6fde. Unity 6000.6.5f1에서 실제 도망 버튼을 누른 5프레임에 SFX 출력이 시작했고, 0.001 초과 출력은 40프레임까지였습니다. Field_01 전이는 80프레임에 관측했습니다. BGM과 음성을 끈 60fps 재생 증거이며 피크는 0.4517171, 믹스 WAV SHA-256은 9A6814FA677489F87B5CFE55735A833D8F32DA634E05E696BD7706E547D7BCAB 입니다. 보스 거절 경계와 공격/타격 SFX는 신규 실행 미검증입니다.

## Chapter4 BGM 및 출시권

로컬 `F:/Downloads/bgm/LIMITLESS_Chapter4_BGM_COMPLETE_FinalMasters_20261215.zip`에서 승인 번호와 인트로/루프 매핑 8곡을 확인했습니다. 빛의 가로수길, 마력 수로, 루미테라 도시, 실내 공용, 마도 산업지대, 지하 마력 공급로, 중앙 동력실, 마도기신 보스전입니다. 별도 비공개 통합 `4680db44`에는 실제 재생 기록이 있습니다. 현 브랜치의 BgmSceneCatalog는 해당 8곡을 연결하지 않으며 이 분기에서 실제 재생은 미검증입니다. Chapter4 일반 전투 전용곡도 미확정입니다. 이번 작업은 음원 연결 현황 확인 범위입니다. 기존 Chapter1~3 개발용 연결을 유지하고 상업 출시 권리 HOLD를 승계합니다. [권리 관리 정본](https://github.com/HappyPaul812/Project-Limitless/commit/c1d3be00) · [비공개 실행 보고](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7760682862).

## Chapter5 후속 구현 자료

| 승인된 자료 | 구현 전에 필요한 근거 |
|---|---|
| 환경 7종·지도 8장, NPC 13역할 | Scene/출입구·Spawn·Collider와 실제 필드 접지·NPC 상호작용 계약. 로웬과 신규 4명, 서비스 8역할의 승인 원화 경로·GUID를 대조합니다. [스토리 정본](https://github.com/HappyPaul812/Project-Limitless/commit/e9775cbf) |
| Main40~49 및 서브 6, 퀘스트·전리품·T5 장비와 매개체 2차 제작 | 안정 ID, 씬 진입·복귀·저장 목표 전환, 기존 공방 서비스와 아이콘 승인, 보급 및 경제 검증. [승인 명세](https://github.com/HappyPaul812/Project-Limitless/commit/8fb22266) |
| 몬스터 8종·펫 4종·보스 독성핵 | 실제 원화 납품 및 승인, 조우/배경·공격 이벤트·펫 습격 매핑, 보스 2페이즈와 대응 턴 실측. 바람여우 REVIEW 후보는 별도 미술 확인. [승인 명세](https://github.com/HappyPaul812/Project-Limitless/commit/4d5cabb1) |
| 독·맹독·마비독·급살독 및 스킬 35종 | 기존 독과 신규 상태의 교체·갱신/해제·저항·KO, 보스 급살독 상한, 5직업 강화30+신규5·장착6·계열 덮어쓰기 검증. 메테오 최종 수치와 기본 화상 재사용 반영. [승인 스킬](https://github.com/HappyPaul812/Project-Limitless/commit/3274c431) |

일반 필드 조우, 전투 배경, 잡화상, 최종 대사/TTS와 BGM/SFX 구성은 기획 미결입니다. Chapter5 구현은 별도 작업입니다.
