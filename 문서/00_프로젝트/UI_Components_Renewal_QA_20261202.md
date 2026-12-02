# UI 리뉴얼 분리 부품 표적 검수

**원화 PARTIAL / 실제 Unity 기능 미검증 / 제품 적용 HOLD.** Unity 6000.6.5f1 프로젝트를 읽기 전용으로 대조했습니다. 후보 임포트, 전체 빌드, 개인 Save 접근·변경 없음. Issue #85 HOLD.

## 원화 및 승인 기준

- **PASS**. ZIP 27,365,655바이트, SHA256 `6d2c8a45fe2fecb5fcb12b7cf51ea0442b11ccc8d1f1b8cc75ad76580840cfea`. CRC 89/89, Manifest 87/87의 크기·해시, SHA256 목록 88/88, Art 70/70 RGBA 디코드·크기 및 지정 9-slice 경계 범위 확인.
- GitHub #135의 [타이틀 승인](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7303451268), [스크롤형 목록 조건부 승인](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7310441345), [생성 단계 및 분리 부품 인계](https://github.com/HappyPaul812/Project-Limitless/commit/49ffebb730f9421e1edb81392ac5594cce2aceac) 대조. 승인 참고 6장의 SHA 일치. 3개 배경의 불투명 픽셀은 원본과 일치. 투명 컷아웃에는 지정 좌표 불투명 채움이 필요하고 로고 패치는 배경까지 포함한 완전 불투명 이미지입니다.
- **PARTIAL**. 6개 정적 합성판은 남색·황금 프레임과 밝은 풍경을 일관되게 적용합니다. 정적 예시의 주요 버튼·레이블 식별 가능. 승인 슬롯 시안의 발광 테두리·선택 화살표·캐릭터 정보 배치는 단순 재구성돼 별도 시각 확인이 필요합니다. 생성 1단계 기본 외형은 자리 표시이며, 작은 해상도·긴 한국어 문구·실데이터 가독성은 미검증입니다.
- 카드와 저장 행은 집중 테두리와 선택 상태의 별도 파일이 있고 합성판에 체크 또는 ‘선택됨’ 문자가 있어 비색상 단서가 있습니다. 완료/비활성 단계의 PNG는 바이트가 같아 진행 상태를 구분할 동적 문자 또는 체크가 필요합니다.
- **길 문장 참조 PASS**. 시각·청각·지적·지체·마음의 다섯 PathDefinition GUID가 승인 시안 인계의 PNG Git blob 5종과 일치. 합성판은 축소 참고용이며 납품 Art에 신규 길 문장 없음. 제품 연결 시 기존 PathSymbol과 별도 TraitIcon 참조를 사용해야 합니다.

## Unity 기능

- **기존 구현 정적 확인**. BootstrapLoader는 5행 고정 배치, 명시적 상하 탐색, InputSystemUIInputModule, 유효 슬롯 이어하기·빈 슬롯 신규·삭제 재확인·인트로 다시 보기를 구현합니다. 현행 화면에 ScrollRect가 없고 GameSaveService의 저장 범위는 1~5입니다. 승인된 리뉴얼은 스크롤 목록 방향을 유지하고 저장 범위는 별도 승인 전 유지해야 합니다.
- **HOLD**. 후보 합성판의 스크롤바는 작동 UI가 아닙니다. 실제 마우스 휠·드래그, 키보드 탐색, 게임패드 방향패드·스틱 및 이동 시 자동 스크롤, 확인·취소·삭제 후 포커스 복귀, 이름 입력/한글 IME, Save/Continue 회귀와 장면 전환은 실행 검증하지 않았습니다. 현재 생성 화면의 이름 입력은 uGUI InputField이며 별도 패드 문자 입력 경로는 해당 컨트롤러에서 확인하지 못했습니다.

로컬 검수 전용 합성판 축소본은 `Temp/Ch3Closeout20261202/UIComponentsQA/All6_Assembly_Review.png`에 보존했습니다.
