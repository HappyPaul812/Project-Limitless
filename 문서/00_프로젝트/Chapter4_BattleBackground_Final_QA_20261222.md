# Chapter4 전투 배경 6종 납품 검수 — 2026-12-22

**BACKGROUND_ART_QA_PASS / OFFLINE_COMPOSITION_PARTIAL / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED**

## 실물 및 무결성

- 로컬 실물 `F:/Downloads/LIMITLESS_Chapter4_BattleBackground_COMPLETE_REVIEW_20261222.zip`, 104,076,603 bytes, SHA256 `defcd05d2536e545beb38b13edb749267b570f44bfee2cd22dd317e2021ebcb5`.
- 독립 검사 CRC 91/91, SHA256SUMS 90/90(자기 자신 제외), Manifest 89/89(Manifest 및 SHA 목록 제외), PNG 디코딩·치수·모드 81/81, 중복 ZIP 경로0. 배경 6개 고유 SHA, RGB 1672×941, 이미지 내 캐릭터/UI/VFX 없음.
- 승인 환경 대조판 및 기존 Chapter1~3 전투 배경 7종의 실제 Unity PNG SHA 대조 7/7. F1 정상/고장 가로등, F2 수로·펌프·평지, F3 산업 설비, B1 석실 공급관, B2 발전기, 보스 별도 봉쇄 석실·우측 제어판 확인. 신규 원화는 중간 명도의 회화적 석재와 색면 표현으로 통일되며 바닥에 전투 공간이 충분하다. 각 지역 식별 가능. 기존 원화 재작화 사유 없음.
- 원본 ZIP 19건 중 파일명·용량·SHA 정확 일치 18건. Chapter3 `Limitless_Chapter3_BattleBG_Issue91_v2_TARGETED_20261104.zip` 정확 일치 실물 미확보, 해당 승인 배경 두 장은 Unity 원본 SHA 일치. 승인 UI ZIP 내부 SHA203/203. 납품 fixture 24건 중 23건 독립 SHA/치수 일치(승인 몬스터8, 보스 특수 프레임 및 VFX, 회수 플레이어 표본 포함). 세린 시트 crop 파생 SHA는 독립 재인코딩으로 일치하지 않아 출처 파생 바이트 확인 미결. 이 결과를 원본 손상으로 판정하지 않음.

## 지정 조우 11건 매핑

| 검수키 | 런타임 목표 ID (현행 정적 코드) | 지역 배경 | 구성 |
|---|---|---|---|
| M31-1 | ch4_armored_rabbit | F1 | 기갑토끼 |
| S1 | ch4_rabbit_lynx | F1 | 기갑토끼+전류살쾡이 |
| M31-2 | ch4_current_spider | F2 | 뇌철거미 |
| M34-1 | ch4_fusion_guard | F3 | 융합수호체 |
| M34-2 | ch4_spider_fusion | F3 | 뇌철거미+융합수호체 |
| S3 | ch4_side_spider_fusion | F3 | 뇌철거미+융합수호체 |
| M36-1 | ch4_mana_watcher | B1 | 마력감시기 |
| M36-2 | ch4_clockwork_soldier | B1 | 태엽전투병 |
| S4 | ch4_watcher_soldier | B1 | 마력감시기+태엽전투병 |
| M37-1 | ch4_power_destroyer | B2 | 동력파괴자 |
| M38-1 | ch4_arcane_deity | 보스 전용 | 마도기신 |

11/11, 메인8·서브3, 총15개 적 개체, 배경6/6 사용, 누락0. 현행 Chapter4SideQuestFlow.RegisterEncounterAnchors와 비교. M34-2/S3의 동일 배경·편성은 정상. Unity 전투 카탈로그 실제 연결 별도.

## 시각·접근성

- 납품 비교판의 두 화면비 1280×720/800, 조우22판·보스14판·스케일18판·VFX12판 총66판. 독립 원장 검사 66개 레이아웃 Sprite 경계 밖0, Sprite 상호 직사각형 중첩0. 일반 조우에서 전/후열 라벨, 아군3인 및 기갑토끼 펫의 분리, 휠체어 위치 확인. 펫은 기갑토끼 단일 표본이며 살쾡이/거미 펫 배치 및 실제 동작 미검증.
- 128px 표본은 우수, 64px는 형상 구분 가능하나 작고, 40px는 특히 금속 몬스터·휠체어·펫 상세 식별성이 약함. 실제 제품 배율 및 접근성은 별도 QA. VFX 6장×두 비율 대비 확인, F1·F2의 얇은 청색 효과는 다른 지역의 굵은 효과보다 약하지만 중앙 바닥에서 보임. 실제 타격·시간·상태 아이콘은 미검증.
- 마도기신 Phase2, 과부하 예고·차단 가능, 차단 완료·비활성, 핵 노출 2회 및 +25% 문구/핵 발광 확인. 원안 578px 패널에서 두 비율의 과부하·완료·노출 총6판 모두 휠체어 전열 가림, 예고 FX 일부 가림. 356px 중앙 폭 제안판 6장에서는 휠체어와 FX가 드러남. 제안 UI 별도 승인 및 실기 검증 필요. 물리 제어판은 우측 후방에 있음, 상태 변화는 독립 모션/UI/FX 담당. 핵 잔여 2→1, 미차단 단락, 실제 행동·턴큐 및 입력은 이 납품에서 검증되지 않음.
- 종합: 배경 원화 6종·정적 매핑 PASS. 조립 PARTIAL(보스 UI 가림 및 축소 가독성). 대표 최종 미술 승인 대기. 기존 승인 UI 원본과 몬스터 원화 수정 없이 가림만 제품 연결 단계에서 표적 해결. 전류 교란·마력 단락 전용 상태 원화/전도성 표식 별도 미확보 감사 항목은 이번 배경 납품에서 해소되지 않음.

## 보호 및 기록

기준 인계 b6afbf20, 기획 통합 승인 계약 및 펫/보스 상세 정본. 원본 ZIP 읽기 전용, 검수 비교판은 로컬 Temp/Chapter4BattleBackgroundQA20261222에 축소 복사 보관. Unity 실행·적용, Save 수정, main 병합, 로컬 git push 없음. 전용 GitHub 문서 브랜치에 검수 결과만 게시. 실물 ZIP 미업로드.
