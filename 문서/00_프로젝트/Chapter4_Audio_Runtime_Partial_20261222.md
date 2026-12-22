# Chapter4 BGM·TTS 잔여 통합 안전 인계 (2026-12-22)

기존 격리 브랜치 codex/chapter4-full-integration-20261222 / 기준 4881e181, 4451c7e0. 5시간 잔량 5% 도달(사용95%, 주간 사용88%)로 안전 마감.

- 기존 Unity 6000.6.5f1 실제 스모크 후속 결과 **CH4 SMOKE PASS 38**, 로그 Temp/Chapter4FullIntegration20261222/Chapter4_Unity_Smoke.log. 이는 기존 자산·조우·상태 범위이며 신규 음향 Play 확인 아님.
- 승인 TTS234 WAV의 개별 원본 SHA/메타 화자·발화 일치 대조, 모두 바이트 그대로 등록. 기존 StoryVoiceCatalog에 후보 ID를 안정적인 Runtime ID로 추가, 승인 대본 33장면과 객관적인 목표 매핑 원장 작성. 확인된 기존 목표 5개(33-C 등불 회로 전후, 34-C 산업 회로, 37-A 계기판 조사, 37-E 보스 준비, 38-A 보스 진입) 28개 대사를 실제 DialoguePresenter 경로에 연결. 나머지 206개는 데이터·ID 등록, 해당 장면의 실제 실행 진입점 연결 미완. 후보 ID를 임의 대사로 대체하지 않았음. 신규 C# 독립 컴파일 exit0. Unity 신규 음향 실재생·모달/저장 및 타이밍 미검증.
- TTS 원장 문서/00_프로젝트/Chapter4_TTS_Runtime_Mapping_20261222.tsv, 제품 Resources/Audio/Voice/Chapter4Dialogue.json 및 StoryVoiceCatalog 등록. 로컬 커밋 e92f5d3e (제품 원격 push 없음).
- BGM 최신 docs/bgm 인계 및 실물 최종 납품 확인. 8곡 청취 승인, COMMERCIAL_USE_EXPLICIT_LICENSE_PENDING 여전히 명시. 권리 확인 적용가능분0, HOLD8 유지. 일반 전투곡 배정 미확정. 기존 BGM/SFX/음성 유지, 신규 BGM 적용0.
- 원본 재제작0, TTS API0, main 병합0. 다음: 나머지 206 대사의 실제 스토리 목표/시점·NPC/전이 경로 구현, 신규 TTS 표적 Unity Import/실재생 및 BGM 권리 근거 확보 후 적용. 기존 PASS 반복 금지.
