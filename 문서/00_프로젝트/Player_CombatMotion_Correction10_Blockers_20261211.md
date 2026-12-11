# 2026-12-11 플레이어 전투 모션 Correction10 — 작업 게이트 HOLD

## 정본 확인
- [기획 0afe545a](https://github.com/HappyPaul812/Project-Limitless/commit/0afe545a537a047b55bd0494b90b80bab5abed0e), [Codex RECOVERY50 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7615178555), [기획 확인](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7615235895) 직접 확인.
- 50종 확보 / 미납품0 / 중복0 / PASS0 / PARTIAL10 / HOLD40 / FAIL0. 기존 수호자 Attack02/03, 투사 KO03 수정본 보호.
- e558c139 원격 조회 422, LOCAL_COMMITTED/REMOTE_NOT_PUSHED. 실제 미결 ID 및 프레임 CSV는 로컬 Temp/PlayerCombatMotionRecovery20261211/에만 존재한다고 보고됨. 대화 및 Library 검색에서 해당 원장 미확보. 나머지 8종 ID 추정 금지.

## 명시된 두 치유사 실제 확인
기존 3·4차 ZIP에서 Attack/Skill 실제 PNG 확인. 공식 main PNG 직접 시각 확인 및 blob 기존 SourceRegister 일치.
- Hearing_Healer_Male: [공식 PNG](https://github.com/HappyPaul812/Project-Limitless/blob/main/Unity/Client/Assets/_Project/Art/Characters/Player/Validated50/Hearing/Hearing_Healer_Male.png), blob 0dc859a240c52b816c27649272551b496dce54b0. 원형 적색 지팡이, 은백색 머리, 적색 헤드폰 및 적흑백 복장. Attack02/03 검 형태, Attack04 지팡이 머리/축 불일치 후보. Skill03/04 지팡이 소실도 관찰했으나 발주 범위 추가 승인/원장 대조 필요.
- Intellectual_Healer_Male: [공식 PNG](https://github.com/HappyPaul812/Project-Limitless/blob/main/Unity/Client/Assets/_Project/Art/Characters/Player/Validated50/Intellectual/Intellectual_Healer_Male.png), blob d4cbbbd1281d953bc3e1dcfabe889f889fd6a0d8. 금발, 청색 보석 지팡이, 녹·백·금 로브. Attack02 검, Attack03 무기 형태/소실, Attack04 좌측 분리 조각 후보. Skill02–04 VFX 합성 및 무기 형태 차이도 관찰했으나 별도 원장 대조 필요.

## 납품 상태
현재 신규 이미지 생성 기능 사용 불가로 실제 무기 작화 수정0. 단순 기존 자세 복사/무기 대체 합성을 정식 신규 미술로 처리하지 않음. 수정 전후 비교판 및 최종 LIMITLESS_Player_CombatMotion_Correction10_REVIEW_20261211.zip 미제작. 검수 원장 확보 및 이미지 제작 기능 필요. 기존 6 ZIP/RECOVERY50/수정3프레임/HOLD40/공식50/800/동료/Unity/main 변경0. 기존 50종 확보 상태 유지.
CORRECTION10_BLOCKED / TARGET_IDS_CONFIRMED_2_OF_10 / MODIFIED_FRAMES_0 / NOT_UNITY_APPLIED.
