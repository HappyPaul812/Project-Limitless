# LIMITLESS / Chapter3 설빙의 폭군 전용 BGM — Embers On The Permafrost 1차 데모 QA / 2026-11-30

## 범위와 승인
- Issue #31 11/30 발주 및 Chapter3_F5_FrostTyrant_BGM_Production_Brief_20261130.md 기준. Main28 설빙의 폭군 전용 보스곡 후보.
- F5 원곡 및 B Loop 승인/최종 Master 납품 완료. 기존 승인 6곡/WAV12 KEEP.
- 사용자 제출 실제 MP3 Embers_On_The_Permafrost.mp3. 사용자 청취 채택 승인 전이며 담당 직접 생성/API/결제 0. 생성 모델/계정 상세 미확인.

## 실파일 QA
- 크기 2,067,210 bytes. SHA256 181ad72a0ac94ab77ea3871885e34e88edc267b982b71076bda9bf390e6dc0d4.
- ffprobe duration 85.812167s, MP3 44.1kHz stereo, audio stream 1, nominal audio bitrate 192kbps. 45~90s 허용/60~90s 권장 범위 PASS.
- ffmpeg float32 전체 decode PASS, decoded 3,784,320 stereo frames (85.812245s).
- EBU R128 integrated -12.3 LUFS, LRA 8.2 LU, true peak +0.5dBTP. decoded sample peak +0.411dBFS, abs(sample)>1 channel samples 90개. MP3 overshoot 확인, 생성 원본 단계 clipping 여부는 미확정.
- 10ms RMS -50dBFS 미만 기준 시작 저레벨 0.07s, 끝 2.31s(완전 무음으로 단정하지 않음).
- 10초 단위 RMS(dBFS): 0~10 -17.74, 10~20 -17.66, 20~30 -12.74, 30~40 -13.40, 40~50 -19.77, 50~60 -13.90, 60~70 -12.71, 70~80 -11.43. 중반 완급 및 후반 압력 상승. F5 원본 -13.0LUFS 대비 +0.7LU. 평균 음량 차이만으로 전투 적합성을 확정하지 않음.
- spectral-flux 자기상관 반복 주기 후보 약 130.4/65.2/87.0 BPM 등. 실제 박자 및 기준 박동 미확정; 112~128BPM 권장 목표 충족을 단정하지 않음.
- 보스곡 방향 KEEP_RECOMMENDED. 2페이즈에 맞는 완급 변화는 있으나 실제 HP 전환 동기화 미검증. F5 온기 선율 동일성, 실제 TTS/SFX 믹스 및 런타임 배정 미검증. 별도 페이즈 파일 생성 없음.
- 원곡 사용자 승인 후 루프 A/B 작성, 비교본 동일 -2dB 선형 감쇠 제안(예상 true peak 약 -1.5dBTP, 실제 렌더 재검증). 원본 덮어쓰기, EQ/압축/재편곡 금지. 원본 그대로 반복 비권장.
- 상업권 COMMERCIAL_USE_EXPLICIT_LICENSE_PENDING 유지. 기존 6곡/WAV12 보호. 원본 수정0/유료 API0/결제0/A-B0/Master0/Unity0/main0.
- 상태: BOSS_AUDIO_RECEIVED / DECODE_PASS / LENGTH_PASS / KEEP_RECOMMENDED / PEAK_HEADROOM_AND_LOOP_EDIT_REQUIRED / USER_LISTENING_PENDING.
