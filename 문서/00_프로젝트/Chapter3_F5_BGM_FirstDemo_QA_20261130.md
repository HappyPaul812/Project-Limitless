# LIMITLESS / Chapter3 F5 Where the Ice Rests — 1차 데모 수령 및 QA / 2026-11-30

- 근거: Issue #31 11/30 발주, Chapter3_F5_FrostTyrant_BGM_Production_Brief_20261130.md.
- 사용자 제출 원본: Where_the_Ice_Rests.mp3. F5 동토의 균열 탐험곡 후보. 실제 런타임 배정 미검증.
- 크기 1,915,491 bytes; SHA256 368f34a28288ddf6dd947da1d36adfc1f3eae3ce1b8d156f531e07d771c198be.
- ffprobe 79.490542초, MP3/44.1kHz/stereo. ffmpeg float32 전체 디코딩 PASS. 45~90초 허용 및 60~85초 권장 범위 PASS.
- EBU R128 integrated -13.0 LUFS, LRA 7.3 LU, true peak -0.1 dBTP. decoded sample peak -0.138 dBFS, abs(sample)>1 채널 샘플 0.
- -50dBFS RMS/10ms block 기준 시작 저레벨 약0.15초, 끝 약1.11초(완전 무음으로 단정하지 않음).
- 구간 평균 RMS: 0~10s -19.3, 20~30s -14.8, 40~50s -13.1, 60~70s -18.8dBFS. 중반 상승 후 다시 절제되는 다이내믹. 기존 F4 기록 -11.5 LUFS보다 1.5 LU 낮음(실제 게임 믹스와 구별).
- 탐험곡 후보 유지 추천. 원본 그대로 반복은 비권장, 원곡 사용자 청취 승인 후 루프 후보/피크 헤드룸 검토 및 A/B 제작. 실제 BPM/온기 동기 음정/실제 TTS 동시 재생 및 런타임 전환 미검증. 보스곡에 F5 선율 변주를 적용한다고 아직 확정하지 않음.
- 사용자 제출 1곡, 담당 직접 Gemini/API 호출0/결제0. 실제 생성 계정 티어/모델 세부 버전은 미확인. COMMERCIAL_USE_EXPLICIT_LICENSE_PENDING 유지.
- 기존 승인 5곡/WAV10 KEEP. 원본 변경0, A/B0, Master0, Unity0, main0. 설빙의 폭군 프롬프트 준비 상태 유지, F5 원곡 청취 승인 전 보스 생성 금지.
- 상태: F5_AUDIO_RECEIVED / TECH_QA_PASS / KEEP_RECOMMENDED / USER_LISTENING_PENDING / LOOP_EDIT_PENDING / BOSS_GENERATION_WAIT_F5_APPROVAL.
