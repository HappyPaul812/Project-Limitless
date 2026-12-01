# 2026-12-01 후속 대표 피드백 — 타이틀과 저장 슬롯 분리

대표 지적: 첫 화면은 제목이 먼저 등장하고, 일정 시간 또는 사용자 입력 후 슬롯/로그인 화면으로 넘어가는 것이 일반적이라고 지적함. 기존 A안의 제목+5슬롯 동시 배치는 첫 화면 후보에서 제외하고 슬롯 화면의 색감·패널 참고자료로만 보존. 아래 기존 보고는 역사 기록. 상태 REVISION_REQUIRED / USER_DIRECTION_REVIEW_PENDING.

수정 제안: ① 독립 타이틀(게임 로고·세계관 배경·BGM·시작 안내만, 저장 정보 없음) → ② 사용자 클릭/Enter/Space/게임패드 확인 입력 또는 검토된 자동 전환 → ③ 기존 5개 캐릭터 슬롯(이어하기/새 캐릭터/삭제/시작 이야기 다시 보기 유지). 중간 메뉴·로그인 추가는 제안하지 않음. 접근성상 강제 대기·시간 제한 없는 명시 입력 우선, 자동 전환은 대표 결정 전 미확정. 타이틀 진입 입력이 슬롯 선택으로 중복 전달되지 않게 하는 것은 후속 구현 검증 항목. 슬롯 상태·저장·인트로 계약 및 기존 접근성 유지. 예시 참고: [Final Fantasy IX 공식 지원](https://support.eu.square-enix.com/faqarticle.php?id=520&kid=74522&la=2&ret=main), [Dragon Quest XI S 흐름](https://gamefaqs.gamespot.com/pc/296431-dragon-quest-xi-echoes-of-an-elusive-age-definitive/faqs/76716/game-play). 모든 게임에 동일한 관행이라고 주장하지 않음.

이번은 피드백 접수 및 방향 수정 기록만. 새 타이틀 원화·시안·구현0, 최종 스타일/전환 방식 승인 대기, Codex/Unity 호출0/main 변경0.

---

# Issue #135 / 게임 외관 리뉴얼 2단계 — 타이틀·첫 화면 시각 감사 및 파일럿 A (2026-12-01)

**상태: SOURCE_CODE_AUDIT_PASS / HISTORICAL_CAPTURE_CONFIRMED / LATEST_GAMEVIEW_NOT_VERIFIED / OFFLINE_VISUAL_PILOT / USER_DIRECTION_REVIEW_PENDING / NOT_UNITY_APPLIED.** 본 문서는 제안이며 최종 디자인 승인 또는 제품 적용이 아니다.

## 기준 및 역할
- 기획 인계 [149b84389e19713028d41369a41d49c94628e954](https://github.com/HappyPaul812/Project-Limitless/commit/149b84389e19713028d41369a41d49c94628e954), 갱신된 역할 [37df9b674583b8286802e91ee1eb7d5461e75c7b](https://github.com/HappyPaul812/Project-Limitless/commit/37df9b674583b8286802e91ee1eb7d5461e75c7b), [#135 발주](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7300070093) 확인.
- 기준 main e750e4548bc402c5336caccfe94f0905caff2254. 확인된 런타임 외부 미술 0, 필수 신규 교체 발주 0; UNKNOWN146/상업권 별도 HOLD. 1단계 신규 제작 종료, 2단계 전 챕터 공용 외관 개선. Chapter4 신규 콘텐츠는 신규 아트 담당.
- 주간 Codex 7% 보호: 기존 자료만 읽고 정적 시안 1종. Unity/Codex 실행·호출·제품 연결·main 병합·원격 제품 Push·전체 화면 양산 0.

## 실제 자료 및 현행 UI 계약
- 기준 커밋의 [BootstrapLoader.cs](https://github.com/HappyPaul812/Project-Limitless/blob/e750e4548bc402c5336caccfe94f0905caff2254/Unity/Client/Assets/_Project/Scripts/Core/BootstrapLoader.cs) blob 2a04fb13aaf1390f9ff3d08898778149cb7f0fb2 직접 읽음. 시작 화면은 별도 타이틀 메뉴 없이 5개 저장 슬롯을 직접 표시. CanvasScaler 1280×720, 제목 LIMITLESS 36px bold, 금색 (.1이 아닌 1,.82,.4), 어두운 배경 (.018,.03,.06), 패널 (.055,.08,.13,.97) 1020×82, 슬롯마다 170×50 동작 버튼, 유효 슬롯에만 100×50 삭제. 버튼 파랑 (.12,.32,.5), 금색 outline, 대괄호 라벨, LegacyRuntime.ttf. 첫 선택 및 상하 명시 navigation, 방향키/Enter/Space 안내. 빈 슬롯 새 캐릭터, 유효 슬롯 이어하기·삭제, 손상 슬롯 사용 불가; 삭제 확인 취소 기본 선택. 다시 보기 버튼, SkipOpeningIntro, 저장 복원·마이그레이션 계약 보호.
- [OpeningIntroController.cs](https://github.com/HappyPaul812/Project-Limitless/blob/e750e4548bc402c5336caccfe94f0905caff2254/Unity/Client/Assets/_Project/Scripts/UI/OpeningIntroController.cs) blob 5bce4017bea054d24e608c2b7af91ebac4f2acd0 및 문서/11_UI/시작_이야기.md, 문서/12_접근성/접근성.md 확인. 인트로 동작/자막·길 문양·음성·설정 변경 없음.
- main recursive tree 9437항목 조회. 타이틀 최신 실캡처 전용 이름은 발견하지 못함. Library의 사용자 기존 공모전 PPTX ProjectLimitless_AI활용사례_요약_완성본.pptx 내 ppt/media/image4.png (1564×868) 직접 추출 및 시각 확인: PROJECT LIMITLESS 구표기, 어두운 패널 5행, 금색 제목/번호, 파랑 동작 및 적색 삭제, 하단 키 안내. 같은 PPT의 캐릭터 최종 확인·전투 캡처도 비교. 과거 실제 화면이며 최신 플레이 캡처 아님. 최신 코드는 LIMITLESS 표기와 다시 보기 존재. 최신 실제 GameView 미확보, 표시 색/폰트·포커스의 실제 픽셀은 미검증. 코드 재구성은 근사 모식도이지 Unity 렌더가 아님. 개인 저장 이름이 포함된 역사 캡처는 GitHub에 신규 업로드하지 않음.
- 판단: 기존 화면은 기능적 명료함은 있으나 짙은 단색·반복 직사각/금색 테두리·대괄호·기본 글꼴로 정보 계층 및 세계관이 약하고 관리 UI처럼 보임. 과거 실캡처와 최신 코드 양쪽에서 확인된 구조에 근거한 미술 판단; AI 생성 여부 추정은 하지 않음.

## 파일럿 A — 따뜻한 여정 (제안 1종)
- 1280×720 정적 레이아웃. 좌 500px 타이틀/원근 있는 새벽 풍경 모식(기하 벡터 직접 구성, 기존 게임 지형·캐릭터 재작화 아님), 우 780px 아이보리 슬롯. 5행 684×78, 슬롯 01~05/이름/직업·레벨·지역 분리, 이어하기 122×52, 삭제 66×46, 빈 슬롯 새 캐릭터 200×52, 다시 보기 244×48, 입력 도움말 유지. 색과 형태·방향 표식·외곽선 중복 신호. 삭제는 보조 위험 동작; 실제 삭제 확인/취소 기본 focus 보호. 실제 레이아웃 치수 변경은 승인 후 긴 이름·지역/좁은 화면·UI 확대 검증 전제. 손상 슬롯 사용 불가는 비활성 문자와 명확한 안내 유지(이번 전체화면에는 예시 4유효+1빈 슬롯만 표시). 예시 저장명은 가상 모험가 A~D, 원본 데이터 아님.
- 타이틀 serif/한글 본문 sans 후보; 실제 시안 DejaVu Serif / Noto Sans CJK KR 및 시스템 폴백. 프로젝트 폰트 도입/상업권/한글 글리프·가독성 검증은 별도. 폰트 파일 배포 없음. 로고타입, 영문/한글 임시 카피(A JOURNEY BEYOND / 서로 다른 길, 함께 걷는 여정), 산/길 모식 및 장식은 모두 승인 전 제안, 제품 확정 문구·정식 배경 원화 아님.
- 색상: 바탕 #F6F1E5, 패널 #FFFDF6, 기본 텍스트 #193D38, 보조 #526A61, 주요 버튼 #315E50/문자 #FFF9ED, 선택 외곽 #AB7430 + 방향 표식, 위험 #833C36, 구분선 #CBBE9F. 밝은 UI가 모든 전투/던전에 강제되는 것은 아님. 어두운 화면용 대응 토큰은 후속 파일럿에서 결정. 타이틀·패널·버튼·서체·장식·여백 통일, 과도한 보석/금속/광택 배제.
- 공통 상태: 기본/호버/포커스/눌림/비활성/위험을 구분. 색만으로 상태 전달 금지, 충분한 클릭 영역 및 기존 키 순환/기본 선택/취소 동작 보존. 대비 목표 일반 텍스트 4.5:1, 큰 글자·UI 경계·포커스 3:1 이상은 후속 검증 목표이며 실제 게임 PASS 아님. 표시 문구/글자 크기 및 UI 확대·다른 비율·긴 지역명·모든 유효/빈/손상 슬롯 및 삭제 다이얼로그·인트로 다시 보기 후 복귀는 후속 검증.
- 후속 제안 순서: 타이틀 승인 → 캐릭터 생성/길/직업/확인 → 공통 버튼·패널 → 월드 HUD/메뉴·상점 → 전투 HUD/명령/결과 → 대화/퀘스트. 승인된 PathSymbol/아이콘·캐릭터·몬스터·환경·VFX 보호. 밝은 화면과 어두운 화면 각각 검증 후 공통화. 전체 양산 및 변경 금지.

## 납품/검증
대화 다운로드용 정적 PNG 3개 및 편집 가능한 SVG 1개. GitHub에는 본 정본/인계/Issue만 기록, 바이너리 또는 로컬 F: 자동 복사 없음. 현재 세션에서 실제 PNG 렌더/열람 및 비교판 생성, SHA256 계산. Unity GameView·Runtime·입력·폰트 상업권 미검증.
| 파일 | SHA256 |
|---|---|
| Title_Comparison.png (1968×800) | 00bdf119a7a22cc9491f9c7638d071a239c51aaa38ab94ef9560a430aef009a6 |
| Title_Current_Code_Reconstruction.png (1280×720) | 8fc6cf4a35d408f9b9fe69768d5c48da1fd0663ed95de6b12b33c82c4bf3e9a2 |
| Title_Pilot_A.png (1280×720) | b6e1a1091b0c1ba0893650b3e46917e1a9ec7c7013a8d690e9c3da63c9696404 |
| Title_Pilot_A.svg (1280×720) | 2432c6ab6818b649f42baae2d160d05cc0311132a38ba800f7a80a9be0a3b169 |
| Limitless_Title_Historical.png (1564×868, 기존 추출) | e42ac63a22ed6c9a1b6682caa8494496944e82fe93da3e46e530a55763bce17f |

**승인 요청:** 대표의 시각 방향 A 승인/보완 의견 필요. 승인 전 정식 아트/구현/전 화면 양산 없음. 최신 실제 GameView와 긴 문자열/다양한 입력·해상도 검수는 Codex 한도 여유 시 별도 발주. main/Save/UserData/GUID/meta/기존 승인 원화/기능/접근성 보호.
