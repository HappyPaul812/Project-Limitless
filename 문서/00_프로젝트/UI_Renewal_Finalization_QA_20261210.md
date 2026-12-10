# UI 통합 후속 · 확인 및 촬영 인계

## 승인 원본

- 전투 UI 94종의 대표 최종 승인을 [Issue #135 승인 댓글](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7509802607)과 `babee578`에서 재확인했습니다. 제품 전투에서 사용하는 턴 표시, 기존 승인 패널, 승리 EXP 게이지를 정상 결과에 연결했습니다. 기존 HP/대상 표시, 판정, 공격/아이템/스킬 수치 및 보상 계약은 유지했습니다.
- 동료·파티·펫 v2의 [Codex 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7480805682)는 승인 실물 26종과 논리 매핑 67건, v1 후보 20종을 구분합니다. 참조된 승인 댓글 7474928379는 가방·은행 및 NPC 승인으로, UI 후보 20종에 대한 최종 승인 기록이 아닙니다. 승인 26종의 SHA를 현재 SharedBagBankUI와 대조해 26/26 일치를 확인했습니다. 실제 파티 편성과 펫 관리에 승인된 선택·선택+포커스 상태를 연결했습니다.
- 후보 원화만 골라 `Temp/UIRenewalFinalization20261210/Companion_Pending_Approval.png`(20종)와 `Remaining_Pending_Approval.png`(잔여 UI 완성 7종)를 만들었습니다. 원본 재제작 0. 미승인 전투 배경·마도기신 원화는 전투 UI 94종 승인과 별개입니다.
- 국내 등급분류는 Help 완성 납품의 RATING_RESERVATION.json 기준 미확정입니다. 타이틀 우측 상단 설정 버튼 아래와 도움말 소개 하단에 승인된 예약 프레임을 연결했습니다. 실제 공식 정보가 없는 상태에서 출시 화면에는 예약 프레임이나 가짜 등급 마크가 보이지 않도록 비활성화했습니다.

## 비교 및 영상 준비

- 생성 1~4/인트로, 도움말, 전투의 전·승인·실제 현재 비교는 `Temp/FullUIRenewal20261210`의 Creation_Intro_ThreeWay.jpg, Help_ThreeWay.jpg, Battle_HP_ThreeWay.jpg입니다. 재시험 없이 기존 정상 화면 캡처를 승계했습니다.
- 기존 개발 기록 #4 Raw에서 00:21–00:35는 생성 기본 정보/길, 00:35–00:51은 직업/최종 확인 및 시작 마을 진입입니다. 인트로는 그 Raw에 포함되지 않아 슬롯 뒤 정상 시작 이야기에서 발화가 끝나는 새 컷을 별도로 확보해야 합니다. 시작 마을이 이미 보이는 꼬리는 중복 사용하지 않습니다.
- 전체 승인 대기 및 제품 미연결 범위를 검토한 뒤 통합합니다. 이 요청에서는 영상 MP4 재촬영 및 원격 Push·병합을 실행하지 않았습니다. 기존 Raw, 사용자 Save/Settings, 프로젝트 원화, OS 포커스 보호.

## 최종 실측

- Unity 6000.6.5f1 격리 배치 RuntimeArbel PASS. 새 게임 검수 슬롯에 기존 Intro 동료 합류 상태를 구성했습니다. 시작 마을 파티 안내인과 아르벨 펫 관리에서 선택 상태를 확인했습니다. Field_01 씬을 연 뒤 플레이어 시작 위치를 실물 슬라임 Collider에 맞췄습니다. 이후 실제 접촉과 조우 Context → 턴제 일반 공격 9회 → Victory/EXP 표시 → 필드로 버튼 → Field_01 복귀를 확인했습니다. 캐릭터/몬스터 피해량, 전투 수치, 강제 승리 변경은 없었습니다. 정상 스토리 해금까지 재생한 경로는 아닙니다.
- 공식 등급이 없는 경우 타이틀/소개 슬롯 Sprite 참조와 비노출을 실제 UI에서 확인했습니다. 새 전투 캡처 Battle_Encounter_Victory_Return.jpg 및 RuntimeArbel의 1280×720/800 원본을 보존했습니다. 94종 전체에 대해 개별 런타임 표시를 검증한 것으로 확대하지 않습니다. 챕터 4 전용 상태와 별도 후보 원화 HOLD는 유지합니다.
- 로컬 브랜치 codex/full-ui-renewal-20261210, 후속 제품 9dacc1f3 및 f982acac. 바이트 보호와 차이 검증은 기존 Save/Settings 원장 기준입니다.
