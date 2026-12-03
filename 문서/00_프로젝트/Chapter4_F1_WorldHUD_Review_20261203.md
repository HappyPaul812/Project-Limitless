# Chapter4 F1 환경 및 월드 HUD 검수 · 2026-12-03

**F1 PARTIAL / 월드 HUD PARTIAL / 최종 승인 대기.** Unity 고정 버전 6000.6.5f1을 ProjectVersion에서 확인했습니다. 검수는 오프라인 자료와 현재 로컬 코드 기준입니다. Unity 실행·제품 에셋 변경·사용자 Save/UserData 접근·main 병합·원격 push 0, #85 HOLD 유지.

## 기준

GitHub의 [기획 최신 인계](https://github.com/HappyPaul812/Project-Limitless/blob/docs/planning/문서/00_프로젝트/팀운영/인계/PLANNING_LATEST.md), [신규 아트 인계](https://github.com/HappyPaul812/Project-Limitless/blob/docs/art-new/문서/00_프로젝트/팀운영/인계/SPRITE_ART_LATEST.md), [리뉴얼 인계](https://github.com/HappyPaul812/Project-Limitless/blob/docs/art-renewal/문서/00_프로젝트/팀운영/인계/WORLD_ART_RENEWAL_LATEST.md) 확인. F1 승인·동선 보완은 57e9c81b·9f4ba045, HUD 6종 결정은 987f564d 기준입니다. 제품 조사 기준은 로컬 main HEAD 207ff559 및 현행 작업 트리입니다.

## A. F1 환경 파일럿

- F:/Downloads의 지정 ZIP 실물 SHA256 ce5b983b7ac1fdd0d4f3920bb90ee8f3a264bce000b44ef9ae400103b8594e9e. CRC 11/11, SHA 목록 10/10, Manifest 9/9(파일 크기·해시·PNG 메타), PNG 검증 및 완전 디코드 8/8 PASS.
- 서쪽의 초록 풀과 흙길에서 동쪽의 작은 돌이 섞이는 접합을 거쳐 석재 포장으로 자연스럽게 이어집니다. 정상 가로등은 빛나는 온전한 코어, 고장 가로등은 꺾인 하우징과 파손된 코어로 형태가 구분됩니다. 동쪽 끝의 큰 장식 석조물은 분위기 참고로 표시하고 실배치에서는 도시 건축 규모를 피합니다.
- Ch1은 128px의 넓은 픽셀 색면, Ch2 Field04는 따뜻한 흙길과 수목 경계, Ch3 F3는 낮은 경계석 외곽이 비교 기준입니다. 파일럿의 수목·석재는 Ch1보다 고채도·고밀도이고 잎과 명암 디테일이 강합니다. Ch2 과거 검토판/Field09 합성 및 서릿길 과거 배치도는 오프라인 참고입니다. 동일 카메라와 캐릭터 기준자를 놓고 최근 Ch1~3 실제 GameView와 배율·픽셀 밀도를 재비교해야 합니다.
- 개념도에 서–동 공용 주동선, 관리인 측면 포켓, 북쪽 서브 조사 2곳과 별도 지정전투, 동쪽 메인 고장 가로등 전투 및 남동쪽 선택 조우가 표시됩니다. 화살표는 동향만 표시하므로 자유 역이동과 첫 Main31 완료 게이트 위치를 도면에도 표기해야 합니다. 서브 미완료로 출구 차단 금지. 관리인 앞과 조사점·입구의 스폰 제외 범위, 통행 1.5 WU 및 회전 2.5 WU를 기준으로 포켓 입구·회차·후진 여유와 실제 Collider/Sorting을 표적 검증해야 합니다.
- 로컬 Ch1 StarterVillage/V4 풀과 Ch3 Main25Environment F3 FlushStone v2 경계석의 SHA가 ZIP 참조와 일치합니다. V4 Path Left/Right, Tree Medium/Big, Wood Fence는 기존 재사용 후보입니다. F3 경계석은 설원 톤이므로 녹지에 바로 채택하기 전에 톤을 대조합니다. 신규 작업은 정상/고장 가로등과, 기존 연결로 해결되지 않는 경우에 한해 흙–돌 접합·기단·외측 배선을 검토합니다.
- 콘셉트 1장·별도 개념도·비교판으로 판정했습니다. 게임용 타일, 반복 경계, 동배율, 실제 보행·휠체어 통행은 미검증입니다.

## B. 월드 HUD

- F:/Downloads 지정 ZIP SHA256 d8e01e3ac9b1f3ba3480708502e3385f7a7fdb5c5620e4456e9b2b0aad47e927. CRC 40/40, SHA 목록 39/39, Manifest 33/33(크기·해시), PNG 검증·완전 디코드 37/37 PASS. Art 33개 모두 독립 RGBA이며 알파 0과 255가 있습니다. 6개 아이콘은 공용 버튼 프레임 위에 배치됩니다.
- 납품된 ActualCapture 두 장은 실제 묘지 입구 GameView를 바탕으로 한 1017×569 오프라인 합성입니다. 두 합성 이미지 차이 범위는 (370,415)~(1005,560), 우측·하단 좌표 제외입니다. 베이스 원본 대비 HUD 외 픽셀 동일 주장은 원본이 ZIP에 없어 독립 확인하지 못했습니다. 1280×720 오프라인 확대에서 한글 메뉴 6종·설정 F10 모두 판독 가능했습니다. 실제 TMP, Canvas Scaler, 9-slice는 미검증입니다.
- 접힘은 하단 토글만 남고 묘지 계단 및 목표 문구가 보입니다. 펼치면 계단 상부와 '지하묘지 계단 입구 / 입구 앞으로 이동' 문구가 가려집니다. 실제 배치에서 목표·NPC 상호작용 안내와 겹치지 않도록 수정하고, 퀘스트 미니 패널 활성 화면도 제출해야 합니다.
- 남색·금색 방향과 필드의 2D 탑다운 구도는 유지됩니다. 후보 프레임의 얇고 각진 장식, 작은 길 문장과 상단 상태바는 승인 참고판보다 단순합니다. 실제 공식 길 Sprite, 기존 상단 Lv/이름/EXP/설정과 퀘스트 표시를 제품 화면에서 대조해야 합니다. 합성의 크롭 문장은 검수용입니다.
- 정상·포커스·선택·눌림·비활성 시트가 있습니다. 포커스는 모서리 꺾쇠, 선택은 금색 바탕, 비활성은 저채도입니다. 실배치에는 비활성 사유/문구와 선택+포커스 동시 구분을 확인할 표본이 필요합니다. 장비 잠금 상태는 펼친 화면에서 구분되지 않습니다.

### 기존 기능 연결

| 메뉴 | 구현 근거와 재사용 범위 |
| --- | --- |
| 퀘스트 | QuestLogPresenter.Open(), QuestProgressService, GameSaveData.QuestProgress. Q/패드 Select와 T/패드 북쪽 추적 유지. 기존 기록을 사용해 전체 목록의 표시 범위 표적 확인. |
| 스킬 | SkillManagementPresenter.Open(), SkillLoadoutService의 캐릭터별 라이브러리·6슬롯, GameSaveData.SkillState. 무료 장착·해제·교체 경로를 사용하고 J/우측 숄더 유료 상점 진입과 구분. |
| 장비 | Chapter4 신규 시스템 연동 대기. 비활성 표현과 안내만 후속 검토. |
| 가방 | InventoryPresenter.Open(), InventoryService, GameSaveData.Inventory. 기존 I와 취소 동작 유지. |
| 동료 | CompanionRosterService/CompanionRoster, BeastCompanionService/BeastCompanions 재사용. PartyManagementPresenter.OpenAt 및 PetFacilityPresenter는 거점 관리이므로 월드 목록에서 복제하거나 호출해 제한을 우회하지 않음. 현행 펫 장착은 캐릭터당 단일 ID. 플레이어 제외 동료와 사수 플레이어 펫 2칸의 표시는 고려하되, 두 번째 펫의 저장·전투 규칙 확정 대기. |
| 도움말 | 기존 입력 코드와 문서 재사용. 확인한 월드 UI 소스에서 전용 도움말 Presenter는 찾지 못함. 하단 상시 키 설명 대신 도움말 내부에 실제 조작·시스템 안내 제공. |

### 입력 계약과 통합 전 수정

- 마우스 토글 클릭, 키보드와 패드 포커스 진입·좌우·확인·취소, 재선택 접힘, 닫은 뒤 포커스 복귀를 확인해야 합니다. 월드 이동은 스틱과 방향키 경로를 사용합니다. WorldModalState의 소유권과 PlayerController.SetMovementLocked를 사용하고 기존 Presenter로 넘어갈 때 잠금을 인계해야 합니다.
- 패드 Start는 SkillManagementPresenter와 AudioSettingsPresenter에 이미 연결되어 있습니다. Select는 퀘스트, 버튼 South는 NPC 상호작용, Escape/버튼 East는 기존 취소에 쓰입니다. 같은 프레임에 메뉴 확인과 상호작용, 또는 부모와 자식 취소가 중복 처리되지 않도록 해야 합니다. 잠금만으로 상호작용 억제를 가정하지 않습니다. F10 보호. 이번에는 새 단축키를 지정하지 않았습니다.
- 실제 마우스/키보드/패드, 씬 전환과 포커스 복귀, HUD와 NPC/목표 안내 공존은 Unity 통합 승인 뒤 표적 QA 대상입니다. 현재 본편 적용 대기입니다.
