# LIMITLESS Chapter4 마도기신 — 2026-12-21 검수 납품 (후속 재개)

## 범위 / 근거
- 대표 지시: 공식 원화와 기획에 따른 최종 보스 제작, 기존 승인 7종 보호, Unity 및 main 미변경.
- Issue #135: 7/8 승인, 남은 몬스터 마도기신. https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7900867421
- Codex 통합 검수 e6b940ec. 기존 Chapter4 Monsters8 v4 원본 ZIP SHA256: `4023c6514eaf21c4843f6284d97f90916a1821b5a87d1a79b784ad2ca49783e6`.
- 기획 정본: docs/planning / 문서/08_몬스터/Chapter4_펫3종_마도기신_전기상태_상세기획_20261202.md (blob e3f74e7831177992c143013b890d5a335394484e).
- 기존 v4 본체20 PNG, GIF7, 기존 HOLD 후보8, 관련 원본/증거/QA 포함 40개 byte 동일. 신규 후보는 별도 경로. 과거 생성된 북향/철권/전환/VFX 아틀라스를 재사용해 중단 지점부터 재개.
- 로컬에 존재하는 승인 납품 ZIP 4종(융합수호체 v5, 마력감시기 v2, 태엽전투병, 동력파괴자)은 기존 sidecar SHA 일치. 나머지 기갑토끼 v5·전류살쾡이 v2·뇌철거미 v9는 최신 승인 ZIP 직접 대조 미실시(미수정). v4 내 다른 몬스터 아카이브 원본은 변경 없음; SHA 목록 첨부.

## 산출물
- 후보 본체 독립 RGBA PNG 116장 / 모션 GIF 27개. 신규 작화 기반 정규화 프레임 63장(재사용/경계 프레임 별도 Manifest 기록). VFX 독립 PNG 6장. 기존 256px 배경 포함 원본 GIF는 보호 경로에 그대로 두고, 새 검수용 GIF_Review는 보호 PNG에서 512px 투명 GIF로 다시 인코딩(신규 작화 아님). 기존 v4 Attack_Reference는 외부 이펙트 포함 역사 원본이므로 실행 후보로 사용하지 않음.
- 512×512, 256 PPU, bottom-left normalized Pivot (0.5, 0.125), 발 기준 y448 (top origin). 10FPS, PNG 1장당 100ms. 표시용 128/64/40px는 전체 캔버스 축소 기준이며 40px에서 실제 보스 가시 영역은 이보다 작음.
- Review_New의 모든 비교 GIF·정지판은 실제 디코딩된 GIF 프레임으로 제작. 합성 GIF는 연출만 확인하는 오프라인 검수본이며, 제품에서 사용할 본체 PNG/GIF에는 외부 이펙트 합성하지 않음. 합성 미리보기는 768×512로 확장하여 방출이 잘리지 않도록 했으며 128/64/40px는 512px 본체 캔버스의 배율 기준. VFX는 6개 개별 효과 PNG로 분리; 효과 표시는 이벤트 슬롯의 후보로 한 프레임 점등. 전체 방출 이펙트의 목표/길이·게임 좌표는 제품 연동에서 결정(미검수).
- 접지선, GIF duration, 보호 SHA, frame-to-GIF alpha IoU 검증. 신규 도형의 연결 성분 검사(12px 이상 주 본체 1개). 목표 앵커는 비교용이며 실제 타격 판정으로 사용 금지.

## 공식 기획 대응
| 단계 | 전용 모션 / 기획 이벤트 |
|---|---|
| P1 | Iron_Fist 철권 강타 단일 근접 물리 120% → Electric_Aim 조준(0 피해, 목표 고정) → Electric_Release 단일 원거리 마법 90% + 감전 → Shockwave 전원 마법 65% |
| P2 진입 | HP ≤1100 (최대 HP 2200). 1회만 Phase2_Transition. 회복/추가 턴 없음. 이미 예약된 예고 행동 먼저 처리한 뒤 전환. |
| P2 | Heavy_Smash 중장갑 강타 단일 근접 130% → Phase2_Shockwave 전원 마법 65% → Phase2_Overload 과부하 예고(0 피해) → 단락 방출/동력 차단 분기 → Crush 압쇄 단일 근접 120%. |
| 미차단 | Short_Circuit 고정 대상 마력 단락만. 직접 피해 0. |
| 동력 차단 | 예고 중 적격 아군 행동 1회 소비, MP·소모품 소비 없음. 다음 단락 방출 취소(보스 행동 소비), Power_Cutoff로 흉부 판금 개방 후 Core_Exposure 지속. 직접 피해 0. |
| 핵 노출 | 다음 유효 직접 피해 2회 +25%; DoT/0 피해 제외; 2회 소비 또는 다음 과부하 개시 시 종료, Core_Recovery. 노출 상태 중 공격은 개방 판금을 유지하는 전용 3종 변형 우선. |
| 피격/전투불능 | 기존 P1 Hit / Defeat 보호, Phase2_Hit / Phase2_Defeat 별도. 노출 중 Core_Exposed_Hit. 치명타 직후 노출 상태의 개별 전투불능 연결/제품 전환은 연동 검수. |

## 아트 자체 평가 (대표/Codex 승인 아님)
- 공식 원화의 대형 곡면 견갑·원형 거대 주먹·짧은 장갑 다리·뒤쪽 원형 장치 및 양 갈래 뿔·청색 금장 천을 유지한 신규 자세 제작. 새 아틀라스는 전체 이동 또는 단순 색상 교체가 아닌 관절과 판금 자세 변화.
- 동·서 방향 및 보행의 지지/이동 발 구분, 북향 후면 원형 기구 / 발바닥, 전후방의 차이. 40px에서는 북향/남향의 장식 판별 및 발 교대의 작은 자세 차이, 서향의 먼 발 식별에 한계가 있음. 제품 스케일에서 최종 판단 필요.
- 2페이즈는 주황 발광뿐 아니라 방열 크레센트 기구 전개, 경고시 양 주먹을 몸에 모아 올리는 실루엣. 핵 노출은 흉부 장갑을 벌려 원형 대형 내부 핵과 어두운 빈 공간을 보여주는 실제 신규 그림. 노출-복귀는 새 개방 동작 역순의 기계적 닫힘(독립 신규 회수 그림으로 오인 금지).
- 공격 예고, 타격 프레임, 복귀 정확한 참조는 MotionSpecs.tsv 및 MotionManifest.json. 조준·과부하 마지막 프레임은 게임 턴 상태를 따라 정지. GIF 반복은 시각 검토 편의에 불과하며 실제 반복/상태 지속은 기획대로 연결.
- 외형 일관성/강타·방출·복귀/40px 가독성은 미술 검수 후보. 캐릭터 원화 생성 간 장갑 디테일의 작은 차이, 40px 배율에서 핵의 미세한 힌지 디테일, 독립 VFX 목표 배치, 노출 중 전투불능 연결은 제품 검수 사항. 제품 적용·씬·전투 로직·main 변경 없음.

## 보호 및 재현
- Docs/Protected_Source_SHA256.tsv: 원본40개. Docs/Other_Monsters_V4_Archive_SHA256.tsv 및 Approved_Local_Package_SHA256.json. 새 후보/역사 자료를 폴더로 분리.
- Docs/Manifest.tsv / MotionManifest.json / MotionSpecs.tsv / FrameQA.json / ArtAttemptLedger.tsv, SHA256SUMS.txt. ZIP 외부 SHA256 별도.
- 동일 결함 누적은 실제 확인된 기록만 기입, 추정으로 5회차 판정하지 않음. 동일 확정 결함 5회 실패 시 PhotoCraft로 전환. 이번 검수 요청 전에 대표/Codex 최종 승인이라고 표기하지 않음.

## 납품 검증
VALIDATED 243 files; 116 body PNG; 27 GIF; 63 new art frames; ZIP bytes 86908462 SHA256 be5cae69e7582fa141e43cc6eaf9c6517359709b79b4472b81215e160f7752de
be5cae69e7582fa141e43cc6eaf9c6517359709b79b4472b81215e160f7752de  LIMITLESS_Chapter4_ArcaneWarMachine_TARGETED_REVIEW_20261221.zip
