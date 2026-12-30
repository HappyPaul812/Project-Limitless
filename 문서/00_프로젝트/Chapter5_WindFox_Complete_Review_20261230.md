# Chapter5 바람여우 독립 원화 — COMPLETE REVIEW 후보 (2026-12-30 KST)

## 1. 승인 근거 / 범위
- 기획 정본 [4d5cabb1](https://github.com/HappyPaul812/Project-Limitless/commit/4d5cabb1ef40e25a6d3948cade1187cfe5350f82), [Issue #154 승인 댓글](https://github.com/HappyPaul812/Project-Limitless/issues/154#issuecomment-8206274634).
- 바람여우만 제작. 전열 근접 물리형, 자연·바람, 일반 할퀴기 100%, 경고 후 바람 돌진 150%; 원거리·독성·별도 펫 턴/HP 불가. 동료 펫 전용 습격 포즈와 승인 전투 규칙은 구분하며 밸런스/게임 구현은 없음.
- 로웬, 환경 8장, NPC12 등 기존 승인 자산 보호. 대표 확인 전 다음 몬스터 착수 금지. Unity 적용 및 main 병합 금지.

## 2. 실제 제출
`LIMITLESS_Chapter5_WindFox_COMPLETE_REVIEW_20261230.zip`
- 22,983,442 bytes / SHA256 `16fcc161d4abb62d6c8a679e85a5291526080fbdedf98d18eac65feba84dd8a7`
- ZIP CRC97/97 정상, Manifest95 파일, SHA256SUMS 96/96 대조.
- 독립 게임용 RGBA 512×512 60장 (프레임 SHA 각각 유일 60/60), 14 클립.
- 14 개별 128px 10fps GIF 및 12프레임 동시 반복 GIF 1개(총15), 각 디코딩 길이·100ms·무한 반복 확인.
- 실제 128·64·40px 캔버스 배율 비교판, 50% 전체 프레임 비교판, 공식 Current Wildcat·SnowStoat 실물 비교판, 키포즈. 원본 편집용 래스터 PNG 10개(기준 원화+9 atlas, 초안 보존 포함), 크롭 JSON, 독립 재조립 스크립트, Clips.json, Manifest, QA, SHA256.
- 별도 비교판 2장 및 동시 GIF 제출.

| 모션 | 클립 | 프레임 |
|---|---:|---:|
| 대기 S/N/E/W | 4 | 16 |
| 이동 S/N/E/W | 4 | 16 |
| Claw | 1 | 4 |
| Dash_Warning | 1 | 4 |
| Dash_Execute | 1 | 6 |
| Hit | 1 | 4 |
| Defeat | 1 | 4 |
| Pet_Assault | 1 | 6 |
| 합계 | 14 | 60 |

## 3. 정적 검수 / 미결
- 기존 current_wildcat(Idle E/S/N, Dash, Pet) 및 SnowStoat 기준 원화 총6개 실제 main Git blob SHA와 로컬 bytes 대조, Reference_Proof.json에 경로·SHA256 포함. 화풍/크기 비교용으로만 사용, 원본 수정0.
- 황갈색, 크림색, 짙은 갈색 발, 청록 바람 문양·한 개 큰 꼬리의 신규 미술 해석. 투명 512x512, 공통 중앙 pivot(.5,.5), y447 지면 참조, atlas 단위 단일 비율 보정, 지상 프레임 bbox 하단 대체로 y448~451(exclusive). 북방 꼬리의 지상 기준 아래 돌출(y502 이하) 및 공중 lift/전진 보정은 의도된 것. 실제 발점 및 게임 정렬은 Codex 확인 필요.
- 기존 공식 current_wildcat import meta는 PPU100/center pivot/filterMode0. 신규 참고값일 뿐 실제 Unity 확정 아님. 128·64·40은 픽셀 캔버스 비교, PPU와 혼동 금지.
- 동쪽에서 서쪽 8프레임 정확 대칭 파생 (외형 장비 좌우 차이 없는 디자인에 대한 미술 결정), 별도 서쪽 원화 아님. 남·북 이동 첫 제작에서 발 교대 가독성 문제를 발견, 각 별도 수정 4프레임으로 교체. 북향 꼬리로 일부 뒷발 가림 및 40px 세부 문양 가독성은 대표 미술 확인.
- 60/60 RGBA 512, alpha0/255 존재, 캔버스 테두리 alpha0, alpha>=16 면적>=32 연결요소 1개, 서로 다른 SHA. 밝은/어두운 바탕 및 비교판 시각 점검. 게임 내 발/피벗, 세계 배율, 이동 보행 및 타격 접점은 런타임 미검증.
- 10fps/100ms 임시, 전투는 동향 원화이며 방향 반전/배치 Codex 결정; 대기·이동만 gameplay loop, 그 외는 one-shot 제안(전투불능 마지막 pose hold). 접촉 이벤트 제안 0-index Claw2, Dash_Execute3, Pet_Assault3, 경고 피해 없음. 실제 발동·피해·펫 보호 로직은 미구현/미검증. GIF는 검수 편의상 전부 반복.
- 편집 원본은 레이어 PSD가 아닌 수정 가능한 래스터 PNG 원본과 좌표·재조립 코드. 원본 atlas에 초안 보존, 게임용 개별 frames만 사용.
- 기존 ZIP SHA256 보호 확인: 환경 `756c4604556ea1389fa5cd34c51c12cb84317436b70d1bf2ab2610c5d5674dce`, 로웬 `36091827e134c342c747265f8573f4c8ab8a76ce3b2c2285d949d0fdc269564f`, NPC12 `b5c4148951bffa2752cbe3011f0ea1c3db2fdf76435e8e1fea0db395e5aa56c4`. 기존 승인 로웬 #8176779777/환경 #8170910263/NPC13 #8177760464 확인.
- 상태: USER_ART_REVIEW_PENDING / OFFLINE_TECH_CHECKED. 대표 승인 아님, Codex 런타임 검증 전. 신규 몬스터 착수0, Unity 변경0, main 병합0.
