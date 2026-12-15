# LIMITLESS / Chapter4 루미테라 도시 Courtyard of the Living Light 원곡 승인 및 Loop A/B — 2026-12-15

- Issue #148. 사용자 음원 첨부 “밝고 좋네..” → 원곡 청취 채택으로 기록. 가제 Lumitera, City of Living Light 대신 제출 제목 Courtyard of the Living Light 사용. 루미테라 야외 도시 전용.
- 원본 Courtyard_of_the_Living_Light.mp3 /1785767 bytes /SHA256 6683a1deaa0fa8dbd221d2d7f30331e389be8113f0d1e193e99ca6ed0cbf0ac6 전후 일치. ffprobe 74.083208s, MP3/44100Hz/stereo, 전체 float32 decode 3267072 frames PASS. EBU R128 -11.2 LUFS, LRA6.7 LU, true peak +0.2dBTP, decoded sample peak +0.237dBFS, abs(sample)>1 채널 샘플9. 생성 원본 clipping 여부 단정 금지. 10ms RMS -50dBFS 기준 시작0.21/끝2.07s 저레벨. 권장70~85s PASS.
- onset-flux 자기상관 후보 103.68/69.93/41.76/52.75 BPM 등. 103.68은 목표100~112 범위, 정확한 박자/공통 5음 실현 미확정. 음악적 판단은 사용자 청취 승인 근거.
- STFT chroma/대역별 에너지 주변 문맥 비교로 연결 후보 선정. S=421508 E exclusive=2775522 X=24255 samples @44100Hz (9.558004535→62.937006803s /0.55s linear tail-to-head crossfade). A/B 동일 -1.5dB linear gain. Intro=source[0:S+X], Loop=source[S+X:E-X]+crossfade. 예상 Intro10.108004535/Loop52.829002268s. PCM16 round(x*32768) clip. EQ/압축/재편곡 없음. 최종 Master 미제작.
- A Courtyard_of_the_Living_Light_A_OriginalBoundary.wav /14s /SHA256 84fa0be4d4ad7f5adc519d088f1915f4a6a69b1bdd0f0ff2f9d09f7b3bb4939c /true peak -1.3dBTP /저레벨2.70s.
- B Courtyard_of_the_Living_Light_B_LoopPlan_Review.wav /11.45s /SHA256 78e51b2396d95e918bef3ba4e6f4e3da3c37531f4857b741ea73991c8fe5e76d /true peak -1.7dBTP /저레벨0s. 반복 연결 시점5.45s.
- WAV2 PCM16/44100 stereo 전체 decode PASS. 가상 Master crossfade entry/repeat/Intro handoff 최대 sample delta 0.0198669434/0.0358886719/0.0358886719 < 내부 p99.9 0.1275024414. 경계 주변 10ms RMS -50dBFS 미만 연속0s, 클릭 proxy PASS. 실제 청취 연결 및 최종 전체 peak/게임 믹스 미검증.
- ZIP LIMITLESS_Chapter4_Lumitera_City_LoopReview_20261215.zip /3878264bytes /SHA256 f2646357e1bd4e3f6078b976c7fca93f7fdd765e134d4f16cbf0897dc6684810 /Manifest SHA256 612711e404e6e930bf4d7e30d37cd7a20a0ef664901c8cf5182e972d63f9007d /CRC 및 내부 SHA PASS. WAV2+MANIFEST.json+README.txt+SHA256SUMS.txt. 실제 ChatGPT 납품, Windows 저장 경로 미확인.
- Ch4 원곡3/8 Master2/8. Ch3 승인7/WAV14, Ch4 F1/F2 WAV4 KEEP. 담당 직접 Gemini/API/결제/Unity/main0. 생성 모델 및 계정 상세 미확인. COMMERCIAL_USE_EXPLICIT_LICENSE_PENDING 유지.
- CITY_ORIGINAL_USER_APPROVED / LOOP_AB_READY / LOOP_USER_APPROVAL_PENDING / MASTER_NOT_BUILT / OTHER_5_GENERATION_HOLD.
