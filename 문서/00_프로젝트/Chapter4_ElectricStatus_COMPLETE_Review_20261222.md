# LIMITLESS / Chapter4 전기 상태 잔여 미술 3+2 통합 검수 — 2026-12-22

**OFFLINE_REVIEW_READY / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED**

## 1. 정본·현행 원본 조사
- 기획 정본: [Chapter4 펫3종·마도기신·전기상태 상세기획 20261202](https://github.com/HappyPaul812/Project-Limitless/blob/docs/planning/문서/08_몬스터/Chapter4_펫3종_마도기신_전기상태_상세기획_20261202.md), Git blob `e3f74e7831177992c143013b890d5a335394484e`의 2026-12-02 사용자 상세 승인 기록 기준. 전투 시스템 구현·수치 변경 없음.
- [Issue #124 공용 승인 상태 원화](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7270083584), 승인 전투 UI `LIMITLESS_Battle_UI_COMPLETE_REVIEW_20261208.zip`의 REUSE.tsv 및 SHA256SUMS, Git main의 `Unity/Client/Assets/_Project/Resources/BattleStatusIcons`(PNG 14종) 대조. 기존 감전 아이콘의 Git blob `3bb2340cffbebd0f5d3882ecb20d50afd9a931de`, SHA256 `ca710347c0ddddf89ae4a72fed62e01afa2ce750f273ce3445ee4c2f4bb43fa1` 일치. 128×128 RGBA, 14/20/24px HUD 배율. 독·도발·침묵·행동·전투불능 승인 원화 비교용 그대로 포함.
- Git main의 BattleStatusEffects, Battle/Cold/VFX, BattleSkillEffects, Art/Chapter4, docs/art-new 자산 경로, Library 제목 검색, 기존 승인 몬스터 ZIP을 조사한 범위에서 신규 대상 5종의 **상태 전용 원본 0종 확인**. 미확보 5종만 신규 제작. 사용자 로컬 미공개 파일까지 부재라고 단정하지 않음. 기존 감전 재작화 0.
- 감전 전용 지속 VFX 파일은 조사 경로에서 별도 확인되지 않았다. 현행 감전 부여와 연관된 실제 전기 타격 `Resources/BattleSkillEffects/ElectricImpact/electric_impact_sheet.png`(96px 셀, 14프레임, 50ms, BattleThunderboltVisuals.cs)와 별도 승인 썬더볼트 타격 `Resources/BattleSkillEffects/MageApproved/Thunderbolt.png`(96px 셀 14프레임)를 읽기 전용 확보하여 비교. 후자도 검수판에서 동일 50ms 비교 재생 사용(해당 클립의 제품 내 재생시간 별도 보증하지 않음). 두 파일 모두 **새 상태 전용 VFX로 재사용하지 않음**. 기존 냉기 상태 VFX Chill/Frostbite/Necrosis는 화풍 참조만; 이번 신규 프레임과 달리 512px 단일 텍스처. 보스 Short_Circuit_Arc는 공격 연출, Chapter4 Discharge는 마도사 해제 스킬 원화이므로 상태 VFX와 구분.

## 2. 신규 범위 및 표현 규칙
| 상태 | 기획 의미 | 아이콘 형태 | 독립 VFX |
|---|---|---|---|
| 기존 감전 | 주는 직접피해 -15%, 자기 행동 1회, HP틱 없음 | 단일 번개 + 파편 고리 (KEEP) | 전기 타격·썬더볼트 원본 유지 |
| 전류 교란 | -30%, 자기 행동 2회, 각각 종료 시 최대HP5% 틱 | 좌우 어긋난 두 회로, 두 끊긴 단자 | 두 파형이 엇갈리고 꺾인 뒤 짧게 분절·소멸 |
| 마력 단락 | -50%, 자기 행동 2회, 각각 종료 시 최대HP20% 틱 | 네 단자의 사각 블록, 중앙 X 파열 | 네 코너가 안쪽으로 접혀 X 파열 및 짧은 파편 소멸 |
| 뇌철거미 전도성 표식 | 습격 적중 후 다음 유효 아군 직접타 ×1.10, 자기 적용타/DoT/0피해는 소비 제외, 비중첩·미소비 다음 대상 자기 행동 종료 만료 | 육각 거미줄+중앙 매듭 (독립 표식) | 이번 발주에서는 아이콘만, 추가 VFX 미제작 |

- 전기 상태는 동일 계열 1종만, 상위 교체/동급 갱신; 표식은 전기 DoT나 마도기신 핵 노출 기믹과 별개. 행동 봉쇄·MP 감소·추가 공격·피격 위치 이동·별도 피해를 암시하는 연출 없음. 신규 VFX는 대상 부착형, 투사체/신체/바닥/캐릭터 없음.
- 색상 외 모양과 모션: 감전은 단일 충격/수직 번개, 교란은 평행 파형, 단락은 코너 수축 및 X 파열, 표식은 육각망. 정상 128/40/24/20/14px 및 40/24/20/14px 흑백 실제 크기 비교. 14px에서는 단락의 X 및 거미줄의 내부 세부가 단순화되어 색이 없을 때 세부 구별성이 줄어든다. 20/24px 이상을 우선 검수하고 런타임에서 툴팁·상태명도 병행할 것. 대표 승인/실제 HUD UX 검수 대기, 14px 완전 식별 PASS로 과장하지 않음.

## 3. 납품 및 모션 명세
- `Icons/` 신규 3종, 각각 128×128 RGBA, 원본 고유 작화 후 독립 추출. 128px 원본의 중앙 및 안전 여백 준수. HUD 이름은 한국어 표의 승인 명칭, 파일 영문 이름은 검수용이며 실제 런타임 ID 미확정.
- `VFX/Current_Disruption/00~07.png`, `VFX/Mana_Short_Circuit/00~07.png` 각 8장 = **16 독립 96×96 RGBA 프레임**. 기존 전기 타격의 96px 셀에 맞춘 신규 후보 규격; 신규 런타임 PPU·스케일·블렌딩은 제품 연동 검수에서 확정. 두 클립 모두 고정 중앙 pivot (0.5,0.5), 같은 4×2 그리드에서 일정 크기·순서로 추출, 프레임별 임의 이동·정규화·색상 변경 없음. 프레임 각각 100ms, 10fps / 전체 800ms. 00~01 예고/발생, 02~04 핵심 동작(03 정점), 05~07 잔류/소멸. 상태 적용/틱 시 1회 재생 제안(지속 시간=턴 기획, GIF 루프는 검수용만). 공격 이벤트/타격·HP 감소 타이밍/피격판정 임의 적용 금지. 프레임 07 종료 후 VFX 제거 제안. 반복 점멸 또는 전체 화면 플래시 없음.
- `GIF/` 실제 PNG를 어두운 검수 배경에 합성한 2종 GIF(8프레임·100ms 검증). GIF의 256색 제한 및 반투명 알파 한계로 실물 투명 PNG를 제품 후보로 사용. `Review/`에는 공식 승인 화풍 및 감전 아이콘 대조, VFX 8프레임/실제 40px 및 흑백 대조, 실제 시간 비교 GIF(22×50ms, 1100ms, 신규 각 800ms/기존 700ms 내 표본, 이후 대기), 64·40px 승인 융합수호체 v5 Idle00 및 Ch3 Snowroad 원본 사용 합성 비교판. 비교 GIF는 실제 PNG 시퀀스의 동일 시간 기준 합성이며 제품 GameView 아님. `ArtSource/`에는 실제 신규 독립 원화 생성 atlas 3장 보존.
- 전류 교란 초안에서 광무가 격자 경계에 이어진 문제를 검출(경계 알파 최대 28). 해당 VFX만 재작화, 최종 원화 셀 경계 최대 alpha 2, 마력 단락 1. 모든 최종 프레임 및 아이콘 외곽 1px 알파0, 모든 PNG 고유 SHA256, 전후 16장 모두 실제 신규 완결 원화. 40px에서는 전류 교란의 이중 곡선과 단락 X의 형태를 확인했으나 소멸부 약화 및 밝은/복잡한 배경에서의 실제 가독성은 제품 연동 검수 항목.

## 4. 원본 보호 및 배포
- Reference/ 사본 모두 읽기 전용 원본 비교용; 제품 후보는 Icons/ 및 VFX/만. 승인 몬스터 8종, 기존 환경·UI·감전 원본 변경 0. 보호 소스 ZIP 19/19, 승인 UI ZIP 내부 203/203 SHA256 일치 재검증. 공식 상태 아이콘 6장의 출처/원본 Git blob 및 실제 파일 SHA는 Manifest/ReferenceLineage에 기록. 원본 3종 신규 atlas는 독립 생성 art source로 포함, 승인 원본 재작화 아님.
- 검수 ZIP 내부 Manifest.json, Docs/Frame_QA.json, Docs/ReferenceLineage.json, SHA256SUMS.txt. ZIP CRC 및 payload SHA256 재검증. 외부 ZIP SHA256 별도 납품 예정. Unity 적용 0, main 변경·병합 0, docs/art-new 검수 보고만. 실제 피격/턴 동작, 상태 UI 배치, PPU, 색각 다양성, 자동 접근성, 승인 여부는 런타임/대표 검수 후 확정.

## 5. 납품 ZIP 검증
- df3a2aac568c973449d0bb70353571901f0962355b50dfec602d83bfad93d6a2  LIMITLESS_Chapter4_ElectricStatus_COMPLETE_REVIEW_20261222.zip
- ZIP 46개 항목, 내부 SHA256 45/45 및 CRC 통과. 신규 독립 PNG 19개, 신규 8프레임 GIF 2개, 비교 GIF 1개. 문서 브랜치 기록만; main/Unity 변경 없음.
