# LIMITLESS / Chapter4 전투 배경 6종 통합 검수 — 2026-12-22
**OFFLINE_REVIEW_READY / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED**

## 제작 범위·기획 근거
- [Codex 최신 인계 b6afbf20](https://github.com/HappyPaul812/Project-Limitless/commit/b6afbf20494b6b2a2fb0701b15cf976bb0b45295): 승인 몬스터 8/8, 마도기신 v2 승인, 기존 원본 보호.
- [Chapter4 전체맵 통합 검수](https://github.com/HappyPaul812/Project-Limitless/blob/docs/planning/문서/00_프로젝트/Chapter4_전체맵6지역_통합검수_환경아트발주목록_20261203.md) 및 Main31·34·36·37·38, 서브1·3·4 상세 대사. 지정전투 메인 8회/9개체, 서브 3회/6개체 = 총 **11회/15개체**. 6배경 모두 사용, 미매핑0/검수키 중복0. 검수 키는 런타임 ID 아님. Main34-2와 Sub3은 동일 F3 몬스터 조합으로 같은 이미지 조립이므로 픽셀 동일이 정상이며, 서로 다른 퀘스트 분기 기록은 유지한다. 신규 배경은 6개의 고유 해시만 제공한다.
- F1 2회(기갑토끼 / 기갑토끼+전류살쾡이), F2 1회(뇌철거미), F3 3회(융합수호체 / 뇌철거미+융합수호체 ×2), B1 3회(마력감시기 / 태엽전투병 / 감시기+전투병), B2 1회(동력파괴자), B2 보스장 1회(마도기신). 도시·실내 지정전0; 서브2·5·6 지정전0. 보스 재도전은 동일 보스장 재사용. 실제 Scene/ID 연결 미실시.
- 기획상 F2 고정 조우는 수로변 평지, 다리 위가 아님. 지하 안전 서비스 거점 제작 없음. B2 보스 전투장은 중앙 동력실과 독립, 제어판은 후방 우측의 물리 장치로만 설계. 폭주/핵노출/동력차단 FX 및 UI는 독립 합성과 실제 행동 명령에 의존; 실시간 이동/물리 상호작용을 추가하지 않음.

## 납품 및 규격
- **독립 RGB PNG 6장 1672×941**, 완전 불투명. 캐릭터·몬스터·UI·전투 VFX 내장 0. 색·재질은 승인 환경 F1~F3/B1/B2 및 기존 전투 배경 실제 7종에서 확인. 생성한 독립 원화이며 승인 환경 PNG를 자르거나 합쳐서 전투 배경으로 대체하지 않음. F1 생성본 1672×940은 마지막 1픽셀 행 복제, F3 1602×981은 비율을 유지한 중앙 cover crop + 균등 리사이즈로 1672×941 규격화. 나머지4장은 크기 조정 없음. GenerationLineage.json 참조.
- F1 정상/고장 마력등, 흙길·석재 포장; F2 수로·펌프·도시 벽·평탄 수로변; F3 마도 공방·청동/청록 장치; B1 지하 석실·공급 파이프; B2 대형 발전기 및 동력 회로; 보스장 봉쇄된 창 없는 지하 핵문, 머리 뒤 영역에 통제 패널. 초기 B2/보스장의 외부처럼 보이는 구획은 수정 후 최종 사용. F1 부러진 등의 부유 하드웨어도 연결 수정. 재질 표현은 기존 Ch1/2 미세 색면과 Ch3 평탄한 전장에 근거하여 보강.
- 16:9=1280×720 / 16:10=1280×800. BG 중앙 cover(16:10 좌우 소폭 crop), 원화 비율 늘림 없음. 기존 배경 좌우 배치 / 승인 전투 UI 독립 부품의 9-slice 및 명령/상태 규칙을 재조립. 화면비별 지정 조우 11×2=22, 보스 상태 4×2=8 + 기믹 패널 폭 조정 제안 3×2=6, 128/64/40px 6×3=18, VFX 정적 대비 6×2=12. 총 개별 검수 PNG 66장 및 비교판.
- 기존 UI 기준 기믹 패널 578px 폭은 마도기신 조준 예고·차단·핵노출 때 휠체어 전열을 가림. 승인 원본은 유지하고 폭 356px 중앙 조정 **별도 제안판** 제공. UI 승인이나 제품 수정으로 결론내리지 않음. 사용 부품과 명령 상태의 원래 규칙은 유지.
- 아군 3인: 원래 복구된 지체길 남성 마도사/마음치유사 전투 원화의 Attack01을 휠체어 및 치유사 크기 표본으로, 세린 공식 UI 원화 1프레임 및 실제 기갑토끼 펫(세린 소유) 표본 사용. 앞두 캐릭터가 최종 폴·미엘 원화와 동일하다고 단정하지 않음. HP·MP 표시 수치는 검수 fixture. 몬스터 8/8은 승인본 archive의 프레임을 그대로 읽어 정적 합성, 원본 변경 없음. VFX는 독립 원본 대비 샘플이며 정확한 타격/타이밍/행동 재생은 검증하지 않음.
- 조합별 동작, 실제 배율·화면 UI 입력·가림·VFX·피벗·PPU·16:10 실기·Unity 카탈로그는 제품 연동 때 검수. 40px 이미지도 실제 최대 40px 경계상자 기준 정적 합성이지 Unity GameView 캡처 아님.

## 기존 원본 및 검증
- Ch1 공식 Forest·Grassland·Silent Catacombs 3장 Git main 읽기 전용 확보, SHA 일치. Ch2 승인 2장 [Issue #92](https://github.com/HappyPaul812/Project-Limitless/issues/92#issuecomment-6627894117); Ch3 승인 v2 2장 [Issue #91](https://github.com/HappyPaul812/Project-Limitless/issues/91#issuecomment-6783238184). 실제 파일 SHA 7/7 일치. 같은 256×256 지면 ROI를 원본 화소 1:1로 별도 비교. 화풍은 시각상 기존의 회화적 재질과 재질별 대비/원거리 디테일 감소를 반영했으나 완전 동등성 PASS를 선언하지 않음.
- 원본 ZIP 19건의 baseline 이후 SHA 일치, UI 패키지 SHA 목록 203/203 일치. 각 fixture의 정확한 ZIP 내부 경로·SHA는 FixtureLineage.json. 모든 배경 6/6 고유·RGB·치수 검증, 각 검수 PNG 열기/크기 및 66 레이아웃 경계 확인. 원본 승인 파일 재제작·변경·삭제0. BuildReview.py는 실행에 사용한 조립 스크립트 보존용 사본(동일 디렉터리 구조 및 보호 입력 ZIP/원본 UI 필요, 제품 코드 아님).
- 런타임 화면 표시, 캐릭터 프레임 연속재생, 전투 실제 입력, 보스 기믹, Save 및 Unity 적용 0. Git main 변경·병합 0. docs/art-new 보고 및 대표 최종 미술 승인 요청만.
## 실제 검수 ZIP 무결성
- `LIMITLESS_Chapter4_BattleBackground_COMPLETE_REVIEW_20261222.zip` — 104,076,603 bytes / ZIP 91 entries, CRC PASS / 내부 SHA256 90/90 PASS / Manifest 89/89 PASS.
- ZIP SHA256: `defcd05d2536e545beb38b13edb749267b570f44bfee2cd22dd317e2021ebcb5`
- 독립 배경:
- `C4_BattleBG_B1_UndergroundManaSupply_1672x941.png` — `4b2fe909919e9a3cb083daa5b1d7b98d02b31462d594e286b317a0b6a9aa2cf1`
- `C4_BattleBG_B2_ArcaneWarMachineArena_1672x941.png` — `4cde5ef33cbe4ebcc1393a2bbeee003306c5c5dca5ff7170410083fec26ce79c`
- `C4_BattleBG_B2_CentralPowerChamber_1672x941.png` — `f4adaa98ee5f99227439cf233f954740757a5d044394825a27ab7f9957e0697b`
- `C4_BattleBG_F1_LightTreeAvenue_1672x941.png` — `054550ac4699635b95fba981c5679d59a01b46190b733cab05e25e8e4b7afe5e`
- `C4_BattleBG_F2_ManaWaterway_1672x941.png` — `238965ec956037d63df109da96256d9de52c30bb35f03b907c78cb8361178c9d`
- `C4_BattleBG_F3_ArcaneIndustrialDistrict_1672x941.png` — `43db528c101f75cd4de821d57653eb356a3b1685d51bbdac45a2b861bb7e0d0e`
- 전체 납품은 ZIP 및 별도 시각 비교판으로 전달. GitHub에는 이 보고서만 작성하며 바이너리 업로드 또는 제품 경로 연결 없음.
