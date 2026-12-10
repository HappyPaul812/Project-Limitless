# UI 리뉴얼 적용 감사 및 통합 인계 · 2026-12-10

## 기준과 범위

- 기획 GitHub `cc5271f617f97a6b423545e4a1d08947089e18b5`, 리뉴얼 인계 `75ef44ce`, GitHub main `2e54e298`, 로컬 선행 생성·인트로 `56c9540a`. 제품 커밋 `aaec9431` · `7fc50ee6` · e4c989f82bb8a360e46931ffe9b6c5b16ba71219. 별도 로컬 브랜치 `codex/full-ui-renewal-20261210`.
- F:/Downloads/Limitless_remodeling의 ZIP 33개에서 멤버 2,790개 CRC로 읽고 PNG 2,526개를 구조 검증했습니다. 인식한 SHA256 2,888건 일치. Manifest 35개에서 자동 인식 경로 2,787개 중 동일 ZIP 내 2,768개를 찾았습니다. 나머지 19개는 세 납품 원장에 적힌 외부 원본 표시명입니다. ZIP별 SHA·원장과 파일별 모드·치수·로컬 동일 PNG 경로는 로컬 `Temp/FullUIRenewal20261210/{Packages,Entries,Manifests}.tsv`에 있습니다. 중첩 ZIP의 파일은 외부 멤버 단위로 읽어 CRC와 SHA를 대조했습니다.
- 동일 PNG의 제품 경로는 바이트 대조입니다. 등록은 `Approved_UI_Bindings_20261208.tsv` 및 Unity meta, 실제 연결은 아래 로드·실행 경로와 분리 판정했습니다. `KEEP`은 기존 제품 경로 및 선행 QA의 범위, `적용 확인`은 이번 실제 Unity 화면의 범위입니다. 본 감사 전체는 PARTIAL입니다.

## 적용 현황표

| UI | 납품·승인·등록 근거 | 실행 경로와 판정 |
|---|---|---|
| 타이틀 | Components v2, UIRenewalV2, PR138 | BootstrapLoader 독립 타이틀은 실제 12월 Raw 확인. KEEP. 등급 데이터 null이며 공식 표시 대기. |
| 저장 슬롯 | Components v2 및 슬롯 일러스트 v4, PR138/후속 75453842 | BootstrapLoader ScrollRect/저장 조회·삭제 및 일러스트 연결. KEEP. 휠체어 일러스트 조건·실기 장치 전수는 재검증하지 않았습니다. |
| 생성 1단계 | 49ffebb7 승인 방향, UIRenewalV2 기존 승인 자산 | CharacterCreationController 공용 고정 프레임과 하단 다음 버튼 적용 확인. 공식 기본 외형과 이름 경로 유지. |
| 생성 2단계 | 동일 승인 시안, Step 및 Card 부품, 공식 5문장 | PathSelectionController 공용 배경, 다섯 카드·별도 상세 영역 및 하단 배치 적용 확인. 마음의 상처 승인 투명본의 실제 표시 확인. |
| 생성 3단계 | 승인 가로 카드 및 별도 미리보기·상세·능력치 구성 | JobSelectionController 가로 카드, 좌우 입력, 데이터 기반 추천·스킬·미리보기·별도 스탯 패널 적용 확인. |
| 생성 4단계 | 승인 3분할 배치, 기존 공식 미리보기 | FinalConfirmationController 공용 프레임과 분리된 직업/특성 설명 영역 적용 확인. 두 화면비에서 각 패널 간격 24.0/25.3px. |
| 시작 이야기 | 5a43bcb9 시안 승인, aef72ee0 완성 부품은 미승인. 공용 대화·설정 원본은 제품 승인 | OpeningIntroController에 이미 승인된 대화 버튼을 재사용해 다음·일시정지·건너뛰기와 기존 체크를 연결. 실제 한 Enter로 한 문장 진행과 일시정지/재개 확인. 별도 새 일시정지 프레임은 HOLD. |
| 설정·조작 | SettingsController v2, 제품 06a69a37. 설정 키·패드·포인터 선행 QA | AudioSettingsPresenter SettingsControllerV2 로드. KEEP. 승격 근거는 기존 SettingsController_V2_Apply_QA_20261207, 이번 실기 재검증 없음. |
| 월드 HUD | WorldHUD v2, 제품 ebbd9362와 12월 Raw | WorldHudMenuPresenter 우하단 트레이와 오버레이 유지. 구형 장비 잠김을 실제 장착 패널 진입으로 교체. 도움말은 새 모달로 연결 확인. |
| 공용 확인·취소 | 공용 승인 부품29, 선행 33 PASS | BootstrapLoader 슬롯 삭제에서 CommonConfirmationPopup 사용. KEEP. 타 화면의 독립 확인창 전부 같은 Presenter를 쓴다고 볼 수 없어 범용 전환은 추가 점검. |
| 대화·자동 진행 | CommonDialogueV2, 9f2241be 기존 36 PASS | DialoguePresenter 아트·자동진행·초상화 및 승인 음성 경로. KEEP. 개인 Save와 원본 대사·음성 보존. |
| 퀘스트 목록 | v2 35부품 최종 승인, a9363a0e | QuestLogPresenter 실목록·탭·상세·추적. 12월 Raw 실행. KEEP. |
| 스킬 목록 | 49부품 승인, a9363a0e, 04662e6c | SkillManagementPresenter ScrollRect·영입자·6슬롯. 12월 Raw 및 선행 화면. KEEP. 실제 전투 스킬 조합은 별도. |
| 장비·상점·제작 | EquipmentIntegrated 시안/재사용 부품, 통합 스펙 22ea7070·Main33 f23d9f71 | 장비 UI가 가방에서 열리는데 HUD는 잠겨 있던 실행 누락 수정. 이번 실제 EquipmentOwner 화면 확인. ShopPresenter·WorkshopPresenter 기존 아트/서비스 KEEP. 최종 잡화·스킬 안내 델타는 공식 재합성 해시 차이가 확인된 범위를 HOLD. 제작 거래·해금은 기존 세 마을 격리 감사 범위임. |
| 가방·은행 | Bag Bank 완성 납품, SharedBagBankUI, fb6efe68/7cee3f7d | InventoryPresenter 및 SharedBankPresenter 연결. 가방 탭 12월 Raw, 은행 선행 세 마을 Play 감사. KEEP. |
| 동료·파티·펫 | v2 참조 PASS 일부, 완성 신규 상태 부품 최종 승인 미확인 | 월드 동료 조회, PartyManagementPresenter 및 PetFacilityPresenter 기존 UI 유지. 독립 완성 시안 전환 HOLD. 조회 행을 임의 활성화하거나 펫 슬롯/장착 규칙을 변경하지 않음. |
| 전투 | v2 및 완성94 최종 미술 승인. 20개 등록 경로는 일반 Resources 로드에서 도달 불가 | ApprovedRenewalArt로 기존 원화 GUID 직접 참조, BattleSceneController 실전 씬의 HP Track 및 Normal Fill, 공격 후 유효 대상 발판 및 포커스 화살표 확인. Low Fill은 기존 30% 이하 상태에 연결, 이번 동적 전환 미재현. 전장 프레임·추가 대상 표식·턴 큐·리소스 상세·결과 전체 개편, 미구현 지정전투는 미결. |
| 도움말 | 67종 최종 미술 승인. 신규/파생11 등록 및 공식 재사용 경로 | 기존 작은 조작 문구 실행을 WorldHelpView의 승인 8개 목차·본문·공식 초원·길 문장·선택형 제작 목적·스크롤로 교체. 가상 마우스 진입, 패드 본문 스크롤, Escape HUD 포커스 복귀 확인. 직업 예시 원화 카드 및 등급 표시 일부는 미연결. |
| NPC 의뢰·현장 표식 | 잔여 UI v2 시안 승인, 새 부품 7종 aef72ee0 미승인 | SideQuestNpcPresenter 및 NpcInteractionPrompt 기존 기능 유지. 별도 독립 부품·표식 경로는 HOLD. 승인 재조립에도 의뢰 제목/하단 안내 겹침이 있었습니다. |
| 마차·공용 분기 | Main21 마차 v4 실제 적용 6bee3b4b, 다른 분기 잔여 시안 | Main21ChoicePanel 기존 정식 동작 KEEP. 공용 분기 여백·취소 의미와 새 부품은 HOLD. 모든 분기 화면 승격 금지. |
| 전용 목표 HUD | 잔여 v2와 새 프레임·마름모·완료 표식 7종 검수 | Main22/23GuidanceHud 및 QuestHudPresenter의 현재 목표 안내 유지. 독립 신규 아트 미승인 범위 HOLD. |
| 기타 공개 리뉴얼 | 등급 예약, 등록 전투 아이콘, 상점 안내, 기존 챕터 보호 원화 | 신규 기능·후보/placeholder 활성화 없음. 장비 매개체 승인 연동, 대사/스토리/타이틀 원본과 개인 Save/UserData 유지. |

## 검증 범위

- Unity 6000.6.5f1 격리 배치 `RuntimeTargetReady`, 종료 0 및 감사 PASS. Bootstrap 정상 빈 슬롯 → 시작 이야기 → 생성1~4 → 가상 게임패드 제출 → 시작 마을 및 격리 저장. 인트로 가상 마우스 일시정지·재개·건너뛰기, 가상 키보드 Enter 단일 페이지. 도움말 가상 마우스, 패드 스크롤, Escape 복귀. 장비 메뉴 실제 장착 패널. 전투 공격 후 후보 발판·포커스 화살표를 승인 Sprite와 대조했습니다. 전투 테스트는 기존 Encounter 데이터를 준비한 Battle 씬 직접 검증으로, 정상 필드 조우 승리 검증과 구분합니다.
- 두 비율은 같은 실제 화면 Canvas를 각각 1280×720과 1280×800에 렌더링했습니다. 포커스·선택·인트로 일시정지 중 비활성·본문 스크롤 확인. 모든 화면에서 모든 입력과 물리 장치 검증은 미실시입니다.
- Creation_Intro_ThreeWay.jpg, Help_ThreeWay.jpg, Battle_HP_ThreeWay.jpg 및 RuntimeTargetReady 원본 캡처는 `Temp/FullUIRenewal20261210`에 있습니다. 전투 3자 비교는 상이한 조우이며 제품 게이지 확인 범위로만 사용합니다.
- 격리 복사 경로는 원복했습니다. 원본 Save·Settings 해시 일치. 50종 외형의 Resolve 및 GUID 연결 로직과 공식 다섯 문장 보존. 기존 Raw와 납품 ZIP을 읽기 전용으로 사용했고 사용자 화면 포커스는 전환하지 않았습니다. GitHub main과 원격 Push 변경 없음.


### 보존 화면의 실행 증거

- 슬롯/마차: UI_Wagon_Apply_QA_20261203.md와 DevJourney Raw. 설정: SettingsController_V2_Apply_QA_20261207.md 및 Temp/F1Settings20261207. 월드 HUD: World_HUD_Full_Renewal_QA_20261203.md 및 Temp/WorldHudFullRenewalQA20261203.
- 확인 팝업: Common_Confirmation_Popup_Apply_QA_20261207.md. 대화/자동진행: Common_Dialogue_V2_AutoPlay_Apply_QA_20261207.md 및 Temp/DialogueApply20261207. 목록: Quest_Skill_Lists_Apply_QA_20261207.md의 두 화면비 비교 기록.
- 가방/은행: Temp/BagBankNpc20261207 및 Chapter4_Integrated_Systems_20261209.md. 서비스/상점/제작: Service_NPC_Apply_Wildcat_v2_20261209.md의 세 마을 기존 Play 감사. 위 증거는 해당 검증 버전과 범위만 승계했습니다.
- ProductGuidMatches.tsv는 납품의 아트 경로와 바이트가 같은 제품 PNG 482경로 및 Unity .meta GUID를 기록합니다. 같은 파일이 여러 납품에 등장하므로 ZIP별 PNG 합계는 고유 원화 수와 다릅니다.
