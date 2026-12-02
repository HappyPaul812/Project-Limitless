# Story 대사 및 지문 작성 규칙

Character 대사는 화자와 발화 본문을 기존 방식으로 표시한다. Player 대사는 Voice와 Portrait가 없다.

행동·상황을 설명하는 지문은 `<지문> 내용` 형식으로 명시한다. 예: `<지문> 상황을 살피고 있습니다.` 지문에는 Character Speaker Name, Character Portrait, Character Voice를 붙이지 않는다. DialogueLine이 prefix를 인식하면 화자 ID와 표시 이름을 비우고 IsDirection으로 분류한다. Presenter는 지문에 Clip을 Resolve하지 않고 이전 Voice를 정리한다. 지문 페이지는 Next 순서에는 포함하지만 Character 발화/Voice 수에는 포함하지 않는다. Story 식별용 ID가 있어도 Character 음성을 재생하지 않는다.

빈 화자만으로 지문을 추정하지 않는다. Player·System·선택 페이지와 기존 무음 대사는 유지한다. 행위 표현 자동 검색은 후보 수집에만 사용하고 Story 문서와 Runtime 분기 근거가 있는 문장만 전환한다. Narration 음성인 Intro18은 이 Character 지문 규칙으로 일괄 변경하지 않는다.

## Main04 확정 근거

`MainQuest04FieldFlow.CreateStoryActor`는 태온과 미엘에 같은 대기 문장을 설정한다. 이 문장은 정식 First/Encounter/AfterBattleConversation 밖에 있고 Manifest와 331 Matrix의 authored Dialogue에도 없다. [Main04 정식 설계](메인_스토리와_퀘스트_설계.md)의 현장 관찰 및 치료 상황에 대한 공통 상태 설명으로 분류한다. 독립 Sequence ID는 없으므로 새 Dialogue ID를 만들지 않는다. 정식 전투 후 미엘009는 실제 Character 대사이며 지문으로 바꾸지 않는다.

## 2026-12-02 사용자 확정 — 신규·미녹음 대사의 보스 공식 명칭

**최종 사용자 정정:** “아니, 목소리까지 뽑은걸 왜 찾아?ㅋㅋ 앞으로 잘하라고...ㅋㅋ” 기존 제작·승인 음성이 있는 대사는 그대로 보호한다. 과거 구현 대사 전수 감사, 재더빙, 소급 수정 발주 취소. 아직 음성을 제작하지 않은 기획 대본 및 향후 신규 대사에서 이미 정체가 알려진 보스를 처음 언급하거나 회상할 때 실제 게임 공식 표시명을 사용한다. 침묵의 파수꾼(Ch1), 열맥 거신(Ch2; 퀘스트명 심부의 거신과 구분), 설빙의 폭군(Ch3), 마도기신(Ch4 승인 기획명). 같은 장면 내 대상이 명확한 후속 대명사는 자연스럽게 유지하며 정체 미공개 전 이름을 미리 노출하지 않는다. 기존 승인 음성 234 및 기존 대사/Manifest 보호, 기존 대사 감사/재합성 불필요. Main33·36 미녹음 대본 수정 유지. [이전 소급안 철회 기록](Boss_OfficialName_Dialogue_Retrofit_20261202.md).
