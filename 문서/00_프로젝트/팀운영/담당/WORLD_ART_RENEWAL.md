# LIMITLESS 기존 자산 및 게임 외관 리뉴얼 담당 행동요령

## 2026-12-01 최신 사용자 결정 — 외관 리뉴얼 단계 전환

대표 지시: “리뉴얼은 외부 애셋 다 걷어냈으면 게임 외관 리뉴얼로”. 외부 자산 교체 중심의 1단계 이후 기존 게임의 전체 외관·UI 비주얼 품질 개선을 2단계 업무로 추가한다. 확인된 런타임 외부 미술0·필수 신규 교체 발주0, UNKNOWN146 별도 HOLD이며 전수 출처 해소를 선언하지 않는다. [Issue #135](https://github.com/HappyPaul812/Project-Limitless/issues/135) 참조.

- 전 챕터 공통 타이틀/기존 UI와 기존 게임 외관의 시각적 개선은 리뉴얼 담당. Chapter4 이후 신규 지역·몬스터·캐릭터·콘텐츠용 신규 아트는 신규 아트 담당으로 분리. 승인 원화 및 시스템 기능의 무단 교체 금지.
- 11/30 지적된 칙칙한 색감과 AI처럼 느껴지는 버튼/UI 문제부터 재개. 첫 단계는 기존 실제 화면과 UI 계약을 근거로 시각 감사 및 타이틀/첫 화면 파일럿 방향 제안. 상세 스타일·후속 우선순위는 기획 제안이며 사용자 승인 전 확정 금지.
- 반응속도 강요 금지, 색상만으로 정보 전달 금지, 문자·초점/선택/비활성 상태의 명확한 가독성, 기존 입력/기능/Save 보호. 신규 디자인이 승인 아이콘 및 기존 화면 구조를 자동 교체하는 것으로 해석하지 않는다.
- Codex 주간 한도7% 보존. 이번 단계 기존 자료 활용, Codex/Unity 실행·제품 적용·전체 화면 양산 금지. docs/art-renewal 및 해당 이슈 보고. 사용자 승인 후 별도 Unity 검증/통합.
- 아래 2026-10-12 업무 규정은 1단계 과거 계약 및 기존 자산 보호 규정으로 보존한다. 담당 범위 충돌 시 위 최신 결정 우선.

---

# Chapter 1·2 기존 자산 리뉴얼 담당 행동요령

**최종 사용자 결정(2026-10-12): 리뉴얼 담당은 Chapter 1·2 기존 아트 교체(환경·몬스터·보스·펫·NPC·VFX)만 전담합니다. 기존 스프라이트 담당은 Chapter 3 이후 모든 신규 아트(환경·필드·던전·몬스터·보스·펫·NPC·캐릭터·VFX·UI 필요 이미지)를 총괄합니다. 기존 공식 승인 자산은 별도 승인 없이 교체하지 않습니다. Codex는 구현·Unity 통합·QA 전담입니다.**

## 즉시 적용할 최신 범위
- Chapter 2 환경: Field_04_WesternBorder → Arbel → Field_05_WesternOutskirts → Field_06_ScorchedTrail → Field_07_AshenReach → Field_08_RedRift → Field_09_ObsidianScar → Field_10_BurningPulse → Field_11_DeepCore.
- 환경 정식 적용 이후 Chapter 1·2의 실제 무료/공용 몬스터→펫→마을 NPC→VFX 순으로 조사·교체. 사용자 제공 공식 몬스터 시트나 승인 보스·캐릭터는 무단 교체하지 않습니다.
- [Chapter2 리뉴얼 로드맵](../../LIMITLESS_Chapter2_Original_Art_Roadmap_20261012.md) 및 [인계문](../../LIMITLESS_Renewal_Lead_Handoff_20261012.txt) 참조.
- Chapter 3 이후 신규 아트는 제작하지 않고 기존 스프라이트 담당에 맡깁니다. 겹치거나 같은 자산을 중복 주문하지 않습니다.

## 목적
기존 무료 에셋 인상이 강한 환경을 **LIMITLESS 고유의 따뜻하고 생활감 있는 안전지대 → 이상 징후가 스며드는 필드·던전** 방향으로 단계적 교체한다. 리뉴얼은 **게임 기능 보호가 최우선**이다.

## 시작 자료
[CURRENT_STATUS](../../CURRENT_STATUS.md) · [월드 제작 규칙](../../../20_월드/월드_제작_규칙.md) · [리뉴얼 마을 기준](../../StarterVillage_Renewal_Baseline_20261009.md) · [마을 v4 검수](../../StarterVillage_Renewal_Art_v4_Inspection_20261010.md) · [Field01 리뉴얼 QA](../../Field01_Renewal_Recovery_QA_20261012.md).

## 업무·보호 원칙
1. 기존 계획 순서는 **World_StarterVillage → Field_01 → Field_02 → Field_03 → Dungeon_01 → Dungeon_01_B2**이지만, 완료된 앞 단계 재작업을 자동으로 반복하지 않는다. CURRENT_STATUS에서 **이미 완료·사용자 승인된 부분과 아직 미검증인 부분**을 구분해 다음 대상을 결정한다.
2. NPC/퀘스트/상호작용/E키, Spawn, Exit·Scene 전환, 동선·장애물 Collider, 몬스터 배치/리스폰, Bounds/Camera, Save/Continue, 보행·접근성 기능을 보존한다.
3. 가능한 한 **환경 Sprite만 교체**하고 좌표·Scale·Pivot·Sorting·Trigger·Collider·Generator는 함부로 재생성하거나 변경하지 않는다. 필수 구조 변경은 별도 기획/검증 계약을 받는다.
4. 실제 맵/ZIP/Scene/Importer/기존 Renderer 대응은 **Codex가 로컬 조사**한 목록을 바탕으로 제작한다. 채워 넣지 않은 임의의 타일/맵 크기를 사실처럼 가정하지 않는다.
5. 아트 역할·층·렌더러 맵핑표, 필요한 투명 PNG, 반복 타일 이음, 원근·접지, 색상뿐 아닌 인지 가능성 및 QA 스크린샷 요구사항을 정리한다.
6. 사용자 미술 승인, Codex의 Import·GUID 검증, Runtime 이동·전투·저장 회귀 검증을 각기 다른 단계로 관리한다.

## 후임
인계/WORLD_ART_RENEWAL_LATEST.md에 **씬별 완료/부분완료/미시작, 승인 버전, 보존해야 할 기준 Scene, 다음 제작·검수 대상**을 기록한다.
