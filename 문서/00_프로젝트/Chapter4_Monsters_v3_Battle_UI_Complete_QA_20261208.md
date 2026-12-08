# Chapter4 몬스터 v3·전투 UI 완성 부품 통합 검수 — 2026-12-08

검수 기준은 로컬 `c2071d5e`, [납품 07d8f243](https://github.com/HappyPaul812/Project-Limitless/commit/07d8f243)의 대표 v2 디자인 승인 기록과 납품에 포함된 승인 v2 ZIP 실물입니다. 이번 검수는 Unity 미적용입니다.

## 몬스터 8종 v3 — PARTIAL / 무결성 PASS / 게임용 품질 HOLD

- `LIMITLESS_Chapter4_Monsters8_v3_TARGETED_REVIEW_20261208.zip` SHA256 `f64aaf93038a68fabf5bd5c4ac03b406f6eb64e6295f82b307f32c1370ee799c`. CRC 249/249, Manifest 247/247, SHA256 248/248(README 포함), PNG 197/197.
- 512×512 RGBA 독립 프레임 159장과 40개 모션을 확인했습니다. 각 클립 내 동일 픽셀 중복은 없고 캔버스 외곽은 전부 투명합니다. 8종 실제 프레임 비교에서 v2의 큰 이웃 포즈 조각과 적·청 키잉 잔상이 개선됐고, `Frames/power_destroyer/` 20장의 회색 사각 배경은 시각 검수에서 제거를 확인했습니다. 출발점인 `Source/*_v1.png` 8장은 v1 납품과 디코드한 RGBA 픽셀은 같고 PNG 파일 바이트는 다릅니다. README의 byte KEEP 표기를 픽셀 KEEP으로 정정하거나 실제 바이트 기준 원본을 명시해야 합니다.
- 기본 GIF 40개 모두 100ms/프레임(10FPS)으로 명세 일치. 별도 보스 GIF 2개도 100ms, 펫 경로 GIF 3개는 80/90ms입니다. 기갑토끼 `Frames/cyber_rabbit/Hit/00–02.png` 및 `GIF/cyber_rabbit/Hit.gif`는 원본 피격 포즈가 3개라 총 19장입니다. 단순 복제로 20장을 맞추지 않았습니다. 프레임 분리·재생 결과는 예고·접촉·피격 타이밍까지 완성된 애니메이션의 근거로 쓰지 않았습니다.
- `Reference/Spider_v3_Archive_Original.png`의 SHA256 `d7ad4062eea84d6520e672b46630a26cfa92f54e55d587d1da936ac33bc50fc4`는 로컬 보관 ZIP의 `Spider/ForestSpider_v3_REPAINT_CANDIDATE_512_RGBA.png`와 바이트 일치합니다. 보관 후보의 파생 PNG `Candidates/Spider_v3_ArcanePalette_STATIC_ONLY.png`는 같은 알파에 색만 변경했습니다. 공식 제품 승인 증거는 없습니다. README에 적힌 아카이브 SHA256 `4cb28799…`는 발견 ZIP의 `779da207c79be9193e5d23f88901b6b9f863b4ebbc53b30e82eb1c7392a12439`와 달라 아카이브 식별 기록 보완 필요. `Frames/lightning_spider/`는 둥근 청색 동력부의 별도 디자인으로, 보관 v3의 복부 표식과 관절 배치가 유지되는 파생 모션이 아닙니다.
- `Candidates/Boss_Special/Phase2_Overload/00–03.png`·`Core_Exposure/00–03.png`는 발광과 가슴 핵을 구분하지만 기존 굽은 체형·손발 비례를 바꿉니다. 대표 02번의 알파 높이는 기본 Idle 270px, 과부하 382px, 노출 397px입니다. 기존 체형을 유지하는 특수 모션은 HOLD입니다.
- `Frames/*/Attack_Reference/`는 승인 행동별 클립이 아닙니다. 토끼 발차기·충전, 살쾡이의 낮춤과 돌진 전환, 거미의 거미줄/전하, 수호체 장갑 잠금·축적·방출, 감시기의 광선 분기, 전투병 주먹·톱니 구동, 동력파괴자 축적, 마도기신의 페이즈별 행동은 `Docs/AttackPatternAudit.tsv`에 따라 보완합니다. 특히 태엽전투병 창·토끼 참격은 승인 주먹·발차기를 대신할 수 없습니다.
- 이동은 남향만, 전투 원화는 우향 표본. 512px 기준 y448 정렬과 Unity bottom-origin 피벗 (0.5, 0.125)은 수치상 일치하며 256PPU는 제안입니다. 발 기준과 북·동·서 이동, 실제 표시 배율은 미검증입니다. 펫 3종의 `GIF/{cyber_rabbit,current_wildcat,lightning_spider}/Pet_Assault_PATH_ONLY_12fps.gif`는 동일 몬스터 원화를 이동시킨 경로 시안입니다. 질주·접촉·퇴장, 실제 64px 배율은 미확정입니다. `Reference/material_*.png` 전리품 8개는 제품 Git 바이트 일치.

## 전투 UI 완성 부품 — 오프라인 부품·조립 PASS / Chapter4 원화 HOLD

- `LIMITLESS_Battle_UI_COMPLETE_REVIEW_20261208.zip` SHA256 `78e8bf3d6e2ef31d384031ee46247451defb520d223476e99b8e789d85d8f3cc`. CRC 204/204, Manifest 202/202, SHA256 203/203, PNG 192/192.
- 승인 v2 ZIP 바이트 일치. 기존 승인 70종은 검증된 v2 참조와 동일하고 추가 공식 4종은 `491df250` Git 원본과 동일합니다. 신규 18·파생 2는 독립 RGBA로 투명 영역을 확인했습니다. 조립 24×2, 비교판 48개에서 승인판과 조립본이 각각 실제 이미지와 픽셀 일치, 배치 원장 2,167행은 경계 안입니다. 신규 독립 부품의 전체 재제작 사유는 발견되지 않았습니다.
- 재조립 스크립트의 검수 복사본으로 공식 주인공 투사·사수 표본, 미엘 Idle, 아이템 명령 아틀라스를 연결한 별도 조립 48장과 비교 48장을 생성했습니다. Main28은 납품의 공식 Idle4와 화로 명령을 유지했고 KeyPose·IceBackdrop은 별도 공식 원본으로 보존했습니다. 직전 Codex 공식 원화 비교판, 납품 ZIP, 제품에는 변경이 없습니다. 주인공 전 외형은 표본 범위 밖입니다.
- 두 화면비에서 동일 종 늑대 2마리와 주인공·세린 매핑, 독립 HP·턴·파티 슬롯 없음, Main28 화로와 Chapter4 동력 차단 6상태, 핵 노출의 유효 직접 공격 +25%·2→1회, 마우스 클릭·키보드·패드 안내를 정적 조립으로 확인했습니다. 실제 입력·전투·저장·펫·동력 차단 연동은 이번 검수의 제품 판정에 포함되지 않습니다.
- `Review/Assembly/Mado_*_{16x9,16x10}.png`의 실제 마도기신 및 Chapter4 전투 배경 자리만 원화 HOLD입니다. 승인 원화가 준비되면 그 자리를 교체합니다. 기존 원본·부품에는 수정 요청이 없습니다.

증거는 로컬 `Chapter4-Monster-Battle-QA/V3`의 `MonsterFrames_All8.png`, `Review/SpiderV3_Archive_Comparison.png`, `Review/arcane_war_machine_Frames.png`, `OfficialReassembly/Comparison/`에 보관했습니다. 기존 제품·Save/UserData·Discord·#85 HOLD 보호. Unity 적용·main 병합·원격 Push 없음.
