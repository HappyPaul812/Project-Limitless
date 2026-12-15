# Chapter4 TTS와 BGM 통합 검수 · 2026-12-15

**신규 제품 적용 0 / Chapter4 BGM·TTS HOLD / 기존 제품 오디오 실동작 검증 완료.** [BGM 중간 검수](BGM_Integration_Gates_20261215.md) `86469d57`. Chapter4 BGM 8곡은 최종 청취 승인·WAV 검증을 통과했으며 상용권 원장 상태가 미결입니다. 마도기신 실제 조우 ID와 Chapter4 일반 전투 BGM 배정도 미확정입니다.

## Chapter4 TTS

- [TTS 최신 인계](https://github.com/HappyPaul812/Project-Limitless/blob/docs/tts/문서/00_프로젝트/팀운영/인계/TTS_LATEST.md) 12/15 KST 20:27 전체234 최종 청취 승인. `F:/Downloads/Voice/Chapter4_StageOnly_234` 실물 234 WAV·234 JSON을 `Chapter4_ListenRepair4_20261215_BACKUP/APPLIED.json`의 468해시와 대조해 일치. PCM16/24kHz mono 전체 읽기, 고유 Stage ID, 화자·Voice·본문·해시 일치. 동일 화자+본문과 WAV 해시 중복 0.
- Main30~39 순서로 13/16/20/36/12/38/28/22/13/36. 제작 원장의 Runtime ID는 234개 모두 비어 있고 현재 제품 실행 코드·씬·등록 데이터에서 해당 Stage ID/후보 ID 일치가 0건입니다. 지역 씬과 퀘스트 정의 존재만으로 대사 플레이 경로를 확정할 수 없습니다. 234개 모두 HOLD. 가짜 ID·대사 시퀀스·조우를 추가하지 않았습니다.
- 제품 Voice의 WAV 460개와 다운로드 담당 폴더 266개를 바이트 해시 대조해 Chapter4 WAV 중복 0. 기존 Story 384개·Opening 18개 카탈로그 ID 고유 및 AudioClip GUID 해석 확인. 기존 승인162의 제품 SHA·화자·ID 전량 일치. 인계의 원문 불명 590개 전체 의미 대조는 미결입니다. API·원장·잠금·기존 제품 파일 변경 없음.

## Unity 6000.6.5f1 실제 기존 콘텐츠 검수

- 격리 Editor 배치 플레이. 기존 필드 `Field_01`의 Morning_Over_the_Ridge → 실제 기존 조우 Battle의 Steel_and_Sunlight → 기존 지역 `World_NorthF1`의 Where_the_Grass_Bends Intro → DSP 예약 Loop 활성(`isPlaying`·`loop`) 확인. 루프 한 바퀴 완주 및 신규 Chapter4 전환은 미검증입니다.
- 기존 Main07 태온 대사 두 줄을 제품 DialoguePresenter에 연결. 실제 Auto 버튼 경로로 다음 음성이 재생되고 수동 진행/닫기에서 음성이 정지됨을 확인. 숨김 Editor의 테스트에서는 Presenter의 포커스 분기 값을 지정했으며 OS 포커스를 바꾸지 않았습니다.
- 실제 3인 Battle의 승인 도발 SFX·VFX, 기존 Steel_and_Sunlight, 실제 Main07 태온 자막·음성 동시 녹화. 기존 대사와 전투를 겹친 검수 장면이며 자연 스토리 주행에서는 자동으로 발생하지 않습니다. 기본·BGM 0·Voice 0·BGM 단독 4개, 104프레임, 실제 Unity AudioRenderer 출력 48kHz stereo. 기본 믹스 peak -5.62dBFS, 클리핑 0. 소스 파형 일치 지표에서 태온 대사 상관 0.782(Voice 0에서 0.089), 도발 0.603, BGM 단독 1.000(BGM 0에서 0.222). 대사 구간의 신호 대 나머지 믹스는 약 +2dB이며 정량 결과와 비교 영상으로 보고합니다. 최종 대표 청취 및 Chapter4 실제 믹스 판정은 대기입니다.
- 실제 검수 자료는 데스크톱 AudioIntegration-20261215-VerifiedMix와 RuntimeVerified 산출물에 있습니다. 녹화 대상 및 배치 보조 변경은 임시이며 검수 후 복구했습니다. 원본 프로젝트·개인 저장/설정을 사용하지 않았습니다. main 병합 및 원격 푸시 없음. PhotoCraft 비활성 유지.
