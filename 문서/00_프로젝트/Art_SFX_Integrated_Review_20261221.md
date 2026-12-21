# 2026-12-21 미술·SFX 통합 실물 검수

기준 [태엽전투병 대표 미술 승인](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7898161589), 직전 [치유사·태엽전투병 표적 검수](Art_V5_Targeted_Review_20261218.md). 기존 완료 미술·효과음은 보존 여부만 확인했습니다.

## 최종 판정

| 대상 | 기술·표적 판정 | 대표 승인·런타임 |
|---|---|---|
| 지체 남성 치유사 Attack04 | 기술 PASS / 손잡이 연결 표적 미술 PASS | 전체 미술 승인 대기. 직전 01~03 그립 미결 보호, 이번 04만 검수 |
| 동력파괴자 | 기술 PASS / 외형·4방향·세 가지 공격 표적 미술 PASS | 대표 미술 승인 및 제품 HOLD |
| 5직업 후속 SFX 23 WAV | 파일 기술 PASS / 격리 Unity VFX+SFX 출력 PASS(17 비교 장면) | 청감 대표 확인 및 정상 전투 이벤트 연결 HOLD, 실제 실행 스킬 10/15 |

## 미술 실물

### 지체 남성 치유사 Attack04

- `Physical_Healer_Male_Connector_REVIEW.zip` SHA256 `e714c7279bca6cc25198476c4a3e4d3b24c63358f39e59809cb97c0e02c59aa3`, CRC 13/13, 동일 납품 폴더 파일별 SHA256 13/13. .pcraft 내부 CRC 정상, 내장 full composite와 PNG 픽셀 4/4 일치. 128×128 RGBA 및 y126 유지, 128/64/40px 실제 GIF 각각 4프레임×120ms.
- 직전 `PhysicalHealer_Targeted_REVIEW.zip` SHA256 `6546803271e3acc4044a2139f56e532d7f3d6b5d57f27c396ff32d9a87b98520`. 01~03 PNG 및 .pcraft 6/6 바이트 동일. 04 86픽셀 변화, alpha 변화 43픽셀, 변경 범위 (26,55)~(40,73), 원래 5개 레이어 완전 동일 및 신규 `Grip connector - local paint` 레이어 확인. 고정 차체 4/4 원본 유지. 확대 비교 및 40/64/128 GIF에서 금색 연결선이 구체 아래와 사선 손잡이 사이 빈 부분을 이어 주는 것을 확인. 04 지정 결함 PASS. 01~03은 직전 그립 PARTIAL 이후 실제 보완 파일이 없으므로 해당 종합 미술 승인까지 확대 판정하지 않습니다. 머리색·망토·복귀 PASS 승계.
- 직전 보호 파일 70/70 SHA256 일치. 납품 보고의 MCP 브러시 사용과 저장된 결과를 대조했으며 원시 호출 로그는 미포함. 승인 원화 및 Unity 적용 0.

### 동력파괴자 개별 표적 1회차

- `LIMITLESS_Chapter4_PowerDestroyer_TARGETED_REVIEW_20261221.zip` SHA256 `d54ca974084197bfb244c3e480d157b63fae24602b03afb9e2adcfdcca36a2b9`, CRC 155/155, 목록 SHA256 154/154. 공식 원장 v4 원본 27/27 직접 바이트 일치, 기본 후보 16/16 일치, 40/40 PNG RGBA512 및 y448. GIF 62개 실제 디코딩(61개 4×100ms, 행동 순서 12×100ms), 독립 전기 VFX 256×256 RGBA 1개 및 Charge03=Smash00 PNG 바이트 일치.
- 공식 은·청동 곡면 견갑과 청색 핵·등 실린더·원통형 양 주먹 유지. 북향에서 등 실린더와 뒷면 형태가 남향과 분리, 동·서향은 팔 스윙 및 지지발/스윙발 교대 확인. 실제 40px GIF의 alpha>127 인접 실루엣 차이 N 81/143/66/120, E 133/150/64/111, W 86/145/64/121픽셀. 동서 반대 위상은 분명하며 서향02/03 대칭 파생, 신규 후면 및 측면 부품 해석은 대표 확인 대상. 4방향 표적 PASS.
- 승인 정본 blob `92f2ca341ae9f3bfe5b68af3502514fb95200acf`: 압쇄 단일 근접120% → 동력 축적(예고) → 동력 강타 단일 근접150%+전류 교란 → 압쇄. 몸체에서는 압쇄의 양손 펼침/수렴과 단일 타격, 축적의 브레이싱/한쪽 주먹 준비, 강타의 높은 주먹→내려찍기 및 국소 독립 효과가 실제 40px에서도 구별됨. 투명 40px PNG 압쇄02 vs 강타02 RGBA 변화317·실루엣155픽셀, 축적02 vs 대기00 RGBA337·실루엣136픽셀. 세 공격 PASS. 1/5회차 완료, 동일 결함 추가 발주 불필요. 제안 PPU256/pivot(0.5,0.125)/200ms 타격과 물리 접지·카메라·상태연동은 실제 Unity 미검증.
- 기존 대표 승인 기갑토끼 v5·전류살쾡이 v2·뇌철거미 v9·융합수호체 v5·마력감시기 v2·태엽전투병 ZIP 6/6 SHA256 기존 기록과 일치. 승인 6/8 유지. 동력파괴자 대표 승인 후 다음 마도기신. 미승인 원화 제품 적용 금지.

## 후속 SFX 5직업 23 WAV 기술 검수

| 납품 | ZIP SHA256 | CRC/목록 SHA | WAV |
|---|---|---|---:|
| Fighter v3 | `12fed1542ccc09721fca7d95e2b4690cea7907c367e3f1d8f615b890b130c9df` | 7/7, 4/4 | 4 |
| Guardian v1 | `92df39dd9bc50940be35eab40e968a18f74cc8ec3a838989de6237499960afb4` | 6/6, 3/3 | 3 |
| Healer v1 | `8c0532d18c8086637592ca1d2b656fd5cd2f3f60e436ede1d723c6b7fc50046e` | 7/7, 4/4 | 4 |
| Mage v3 | `e7abfc19c96b28fc43e48c7c0626acd7c42c024ebb646f528d4b83306725a671` | 7/7, 4/4 | 4 |
| Sharpshooter v1 | `ec90f5702989e678783aebc6c24dd2d9f03565c7e45da2efa682f12445c2ac3e` | 11/11, 8/8 | 8 |

WAV 23/23 manifest SHA 및 PCM 헤더 48kHz·16bit·모노 일치. 길이 0.26~1.48초, peak -6.10~-1.65dBFS, RMS -26.23~-16.67dBFS, 클리핑 표본0. 길이·피크 납품값과 일치. 원본 라이선스는 납품 문서의 CC0/자체 제작 표기 근거이며 별도 권리 재감사는 이 시험 범위에 포함되지 않습니다. 개인 청감 도구가 오디오 입력을 전달하지 않아 청감 판정은 대표의 실제 영상 확인 대기입니다.

### 공식 스킬·Runtime ID

[Chapter4 최종 승인 정본 57ef57f4](https://github.com/HappyPaul812/Project-Limitless/commit/57ef57f476907ad7a22cd51633a2f32bf35c964c), 최신 blob `a5e39fb9ec27da6f8dc01978c1e9c91a3123071d`의 15개 후속 계열 대조. 10개 기존 기본 계열 런타임은 실물 Unity 카탈로그 및 실행기로 확인. Chapter4 II 강화 및 신규 5종 전투 로직은 이 제품에서 미등록; 신규 ID는 승인 아이콘 및 명세상 경로입니다.

| 직업 | 스킬 | 현재 ID 또는 등록 후보 | 실행/큐 |
|---|---|---|---|
| 투사 | 분쇄 베기 | fighter_fracture | 기존 단일 피해 |
| | 맹공 | fighter_onslaught | 기존 2타, 첫 타 KO시 2타 생략 |
| | 독칼 | fighter_poison_blade | 신규 전투 미등록, 준비 도포·단일 타격 후보 |
| 수호자 | 방패 강타 | guardian_shield_bash | 기존 단일 피해 |
| | 긴급 엄호 | guardian_emergency_cover | 기존 엄호 적용 |
| | 전열 방벽 | guardian_front_barrier | 신규 전투 미등록, 전열 적용 한번 |
| 치유사 | 부활 | healer_revive | 기존 KO 대상 소생 |
| | 생명의 씨앗 | healer_life_seed | 즉시 회복/자기 차례 시작2회 회복 |
| | 응급 치유 | healer_emergency_heal | 신규 전투 미등록, HP≤30% 조건 |
| 마도사 | 온기의 불꽃 | mage_warmth | 기존 한기 해제 |
| | 원소 공명 | mage_resonance | 기존 일반/강화 중 하나 |
| | 방전 | mage_discharge | 신규 전투 미등록, 감전·교란 해제 |
| 사수 | 마무리 사격 | sharpshooter_finisher | 기존 일반/HP≤50% 강화 중 하나 |
| | 협공 사격 | sharpshooter_coordination | 기존 단일 사격·표식 |
| | 관통 사격 | sharpshooter_piercing_shot | 신규 전투 미등록, 발사·전열·유효 후열 |

실제 Unity 실행기는 기본 계열 10개 12 조건 성공. 맹공 2타와 첫 타 KO 1타, 생명의 씨앗 즉시 500→600 후 750→900→900(정확히 두 틱), 마무리 사격 일반125/강화205 피해, 원소 공명 일반125/강화180 피해 확인. 정본의 II 강화 수치나 신규 5개의 미구현 기능을 임의로 구현하지 않음.

## 격리 Unity 실제 출력 및 대표 전투 영상

기존 격리 제품 `8a2cca4a`의 Unity 6000.6.5f1을 로컬 `Temp/ArtSfxReview20261221/IsolatedProduct/Unity/Client`에 별도 복제. 후보 23 WAV와 QA 검수 코드만 추가. 기존 제품의 미승인 Art ZIP을 Unity에 넣지 않았습니다. 배치 검증 중 기존 설정/Save 보호, 전면 포커스 조작 없음.

- 실제 Battle Scene에 기존 등록 VFX를 렌더링하고 실제 SFX mixer 경로를 통해 새 후보 WAV를 재생. 5개 신규 기술은 등록된 전용 VFX 시트, 기존 10개 계열은 공용 참고 효과의 격리 동시 출력 시험이며 정식 기술 전용 VFX와 자동 트리거 적용을 의미하지 않습니다. 영상에는 각 ID와 QA preview 표시가 있습니다. 실제 공식 전투 입력·실제 VFX 동작의 연결은 다음 제품 작업입니다.
- 비교 장면 17/17 PASS, 23종 WAV 전부 재생(마무리 사격 발사 두 분기 포함 24번). VFX 251프레임 중 SFX 및 BGM 동시 233프레임. Unity AudioRenderer PCM 스테레오 48kHz, peak -2.212dBFS, 클리핑0. 24/24 이벤트 원본 파형 상관분석 확인(상관 0.2484~0.9213, 검출 시각 차 -21~ -1.3ms). 실제 믹스에서 후보 SFX 신호 확인.
- 최종 Unity 배치 종료 코드0, C# 오류0. 초기 배치 라이선스 연결 지연과 온기의 불꽃에 한기 규칙 미주입 문제는 실제 제품 코드 변경 없이 검수 실행 환경/시험 대상 구성에서 수정했습니다.
- 기존 기본 SFX WAV18 및 meta18의 원래 격리 제품과 복제본 36/36 SHA256 동일. 검수 후 후보 WAV23/23 원본 SHA 동일. 원래 격리 브랜치 clean, main `65286c98` 유지.
- 대표 확인 영상 `Temp/ArtSfxReview20261221/SfxEvidence/LIMITLESS-Followup-SFX-VFX-Battle-Review.mp4`, SHA256 `e1d6ff5e97c269d2b2a10c7d17d251422cdf2a469e89d53becba73043a4a17ab`, 36.906초, 960×540 H.264 24fps/AAC 48kHz 스테레오, 영상 885프레임(원본 캡처886, mux 오디오 길이 기준). 실제 로컬 파일 확인. 영상의 대표 청감 확인 및 정식 이벤트/전용 이펙트 적용은 HOLD. 영상 바이너리는 로컬 납품.
- 검수 증빙 `SfxFileQA.json`, `RuntimeAudit.tsv`, `CaptureTimeline.tsv`, `WaveformCorrelation.json`, `BasicSfxProtected.json`, `UnityFollowupAuditFinal.log`, `BattlePreviewContactSheet.jpg`를 같은 로컬 증빙 폴더에 보관.

기존 승인 및 미승인 원화·사용자 Save·실제 main 변경 0, main 병합 0. 원격 Push 없이 GitHub 검수 문서를 작업브랜치에서 갱신합니다.


## 후속 2026-12-21 실물 검수

대표 승인 치유사 및 동력파괴자 승인 승계. [R9 9종 및 마도기신 통합 검수](Player_R9_ArcaneWarMachine_Review_20261221.md) — 플레이어 6 PARTIAL/3 HOLD, 보스 PARTIAL. 기존 승인 치유사 및 HOLD40, 몬스터 승인7종 SHA 보호. Unity 적용 없음.
