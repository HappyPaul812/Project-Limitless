# 장착템 44종 및 동료·파티·펫 UI 통합 검수

2026-12-07 · 오프라인. [기획 8b350356](https://github.com/HappyPaul812/Project-Limitless/commit/8b350356), [장비 정본 037e2878](https://github.com/HappyPaul812/Project-Limitless/commit/037e2878), docs/art-new 및 docs/art-renewal 최신 인계 확인.

## 장착템 44종 · 실물 44/44, 미술 최종 판정 PARTIAL

- 1–8차 ZIP 모두 CRC·Manifest·SHA256·PNG 통과. 차수별 ZIP CRC는 20/32/47/60/10/70/72/74개. 8차의 42개 PNG와 GitHub에서 분리 납품한 후보 2종을 사용했습니다. 기본 6, 판매 24, 길 10, 마도핵 4의 ID 후보와 한글 명칭이 정본 44개와 일치합니다. 신규 제작 후보 42, 공식 원화에서 파생한 재사용 후보 2, 미확보 0, 중복 ID와 동일 파일 0. 44개 모두 128×128 투명 RGBA입니다.
- 8차 동봉 원화 42개는 6·7차부터 바이트 유지입니다. 이전 납품과 비교한 유일한 변경 ID는 6차에서 교체된 T1 마력 지팡이입니다(2/3/4차 기존형 보존). 기본/판매 무기 5직업과 공용 방호구가 실루엣으로 구별됩니다. 교체된 T1 지팡이는 T0보다 머리 형상이 다르지만 30px에서는 청색 결정과 가는 자루 위주로 읽혀 최종 미술 판단 대상으로 남겼습니다. 저항·전격·생명·가속핵은 30px에서도 방패형 링·번개형 대각선·심장·날개로 구분됩니다.
- 공식 길 PNG 5개를 GitHub 고정 커밋 efe94385와 로컬 실파일로 확인했습니다. 경로는 `Unity/Client/Assets/_Project/Art/Characters/PathVisuals/` 아래 `Symbols/PathSymbol_Vision.png`(c273d3da), `Symbols/PathSymbol_Hearing.png`(d8c21bd1), `Symbols/PathSymbol_Mobility.png`(5abf7be0), `Intellectual/Path_Intellectual_Companion_Emblem.png`(41177d9a), `EmotionalScar/Path_EmotionalScar_Heart.png`(60cf9024)입니다. 공식 PNG의 실제 SHA256·치수·모드는 verify.py 출력 및 통합 ZIP의 두 공식 원본 원장에 남습니다. 원본 지적 1306×1205 RGBA, 마음 1254×1254 RGB. 분리 납품 후보 2종도 Git blob과 SHA256, 규격을 직접 확인했습니다.
- 시각 바이저·청각 헤드폰·지체 전동 휠체어 6종은 각 공식 인물/플레이어 보조장치 형태를 대조했습니다. 기존 보조장치와 공식 문장의 역할은 구분합니다. 지적·마음의 상처 기본형 2종은 공식 원화 기반입니다. 마음 기본형의 배경 제거 후보는 밝은 바탕의 어두운 경계까지 최종 미술 판단이 남습니다. **지혜의 강화 문장과 회복의 강화 문장(T4)은 공식 문장의 별·외곽 고리·리본 구조를 재해석해 정확한 문장 일치 기준을 충족하지 못합니다.** 실물 44개 확보와 별개로 두 T4 문장 확정 전 전체 미술 PASS 보류입니다. 이번 작업에서 원화를 수정하지 않았습니다.
- 명칭·효과 5/8/12/18%·구매가 30/45/60/80T 및 마도핵/길 레시피는 승인 자료를 기준으로 확인했습니다. 제품 기획 데이터 변경 없음.
- 통합 ZIP `LIMITLESS_Chapter4_Equipment44_BATCH08_44_REVIEW_CANDIDATE_20261207.zip`, SHA256 `b101761552544e9eb6ec08a00dd33a40830638277992e2112d6e2b055cd5be5a`. CRC 81/81, Manifest 79/79, SHA256SUMS 80/80, PNG 69/69. 44종 비교판 `Batch08_Equipment44_128_50_40_30.png`, 길 보조장치와 문장 표 `Official_5_Path_Equipment_Comparison.png`, 기본 문장 배경 비교 `Batch08_Official_Emblem_Comparison.png`.

## 동료·파티·펫 · 오프라인 시안 PASS

- ZIP SHA256 `d14affb18074a8f80fe6a846759c3cf328cf2f80982dc792d3acf0748c6b29eb`. CRC 83/83, Manifest 81/81, SHA256SUMS 82/82, PNG 76/76. 기존 승인 가방 UI 26개 재사용 출처 해시 및 초상화·펫 원화 12개 참조의 로컬 Git blob 일치.
- 주인공과 실제 영입 동료 표시, 이름·레벨·길·직업·HP/MP, 파티 3인·대기 및 전후열 구분, 개인 가방 제외 확인. 하렌은 영입 조건이 충족된 미래 6인 표본에서만 나옵니다. 주인공은 시안에서 P이며 실제 외형 바인딩은 후속입니다. 공식 폴·미엘·세린·태온·하렌과 4종 펫 원화는 감색 미리보기로 조립되어 있으며 별도 비교판은 저장소 원본으로 구성했습니다. 미표시 종의 실제 원화 연결은 제품 검증 항목입니다.
- 플레이어 사수+세린 편성 시 두 펫, 같은 종 동시 장착, 사수별 장착 분리, 비사수는 영입 세린만 관리, 세린 미영입/대기와 실제 동행 수 구분을 확인했습니다. 펫은 파티 슬롯·독립 턴·독립 HP·전후열을 갖지 않습니다. Wolf 직접 피해 +5%, Bear 사수 최대 HP +10%, Fox 민첩 +2, 독침벌 습격 효과는 기획 정본 기준이며 분양은 발견/승리 이후 종 권한 100T입니다. Bear 수치는 적용 대상이 사수임을 최종 문구에서 명확히 표시합니다. 기본 종 복원은 기획의 구 Save Wolf 표기와 시안의 세린 현행 Fox 기본 설명을 구분해 적용 시 확인합니다.
- 월드 조회, 파티 NPC 편성, 관리 NPC 교체, 분양 NPC 해금 권한을 분리합니다. 긴 목록·금색 선택과 청색 포커스·비활성, 마우스/키보드/패드와 두 화면비를 확인했습니다. 비교는 정적 시안, 실제 게임 입력과 장착·저장은 후속입니다. 새 부품 제작과 Unity 적용은 별도 승인 사항입니다.

검수 산출물 `F:/study/codex/Project-Limitless/Temp/Equipment44Party20261207/`. Unity 6000.6.5f1 유지. 신규 원화 재제작·기능 구현·Unity 실행/적용·main 병합·원격 제품 Push 없음. 기존 승인 제품·Save/UserData·Discord·#85 HOLD 보호.
