# LIMITLESS / Chapter4 실내 공용 The Spare Key 원곡 승인 및 Loop A/B — 2026-12-15

- Issue #149. 사용자 MP3 첨부와 “좋네” → 원곡 청취 채택. 가제 A Place to Call Home 대신 제출 제목 The Spare Key. 폴의 집·엘디온 공방 공용 1곡, 도시곡과 분리.
- 원본 The_Spare_Key.mp3 /1756301 bytes /SHA256 d112c536e6e0d537315b4c3eeb73e4fa514a15063d6a4beae36e97ce00c88170 렌더 전후 일치. ffprobe 72.855458s, MP3/44100 stereo, 전체 float32 decode 3212928 frames PASS. EBU R128 -11.7 LUFS, LRA7.5 LU, true peak -0.1dBTP, sample peak -0.069dBFS, abs(sample)>1 채널 샘플0. 길이65~85s 목표 PASS.
- STFT onset-flux 자기상관 후보167.05/83.52/54.67/41.19 BPM 등. 83.52 목표76~86에 근접, 최강 후보는167.05. 정확한 박자와 공통5음 실현 여부 미확정. 사용자 원곡 청취 판단과 자동 분석 구분.
- STFT chroma/대역 에너지/onset 주변 문맥 비교 기반 연결 후보. S=259600 E exclusive=2371215 X=24255 samples @44100Hz (5.886621315→53.769047619s, 0.55s linear tail-to-head crossfade). A/B 동일 -1.5dB linear gain. Intro=source[:S+X], Loop=source[S+X:E-X]+crossfade. 예상 Intro6.436621315/Loop47.332426304s. PCM16 round(x*32768) clip. 추가 EQ/압축/재편곡0. Master 실물 미제작.
- A The_Spare_Key_A_OriginalBoundary.wav /14s /2469644bytes /SHA256 e8b8b6409fb7b00902d8c5ac7ffb0f20bb08a18502d724f28547f4f317836044 /true peak -1.6dBTP /최장 연속 저레벨2.13s /연결8s.
- B The_Spare_Key_B_LoopPlan_Review.wav /12s /2116844bytes /SHA256 25255c4f418f80b3a022a14fcefb4d7afe6a165e56d2bed6e7932862a1b3b8f6 /true peak -1.6dBTP /저레벨0s /연결6s.
- 두 WAV PCM16/44100 stereo 전체 decode PASS. 가상 Master crossfade entry/repeat/Intro handoff 최대 sample delta 0.01776123046875/0.011474609375/0.011474609375 < 내부 p99.9 0.07733154296875. 각 경계 주변 ±1초 10ms RMS -50dBFS 미만 연속0초, 클릭 proxy PASS. 실제 음악적 연결은 대표 청취 대기, 최종 Master 전체 peak와 Unity/TTS/SFX 믹스 미검증.
- ZIP LIMITLESS_Chapter4_Lumitera_Interior_LoopReview_20261215.zip /4038534bytes /SHA256 6ffc9409f8eda5552ad774271428ce9e858de160b730d99a19337ce980e4cace /Manifest SHA256 d9635916edb08800a76f5ba7f0da0c5e0e017fe81445dab2327c4d933dad0f56 /CRC 및 내부 SHA 대조 PASS. WAV2+MANIFEST+README+SHA256SUMS. 실제 ChatGPT 납품, Windows 저장 경로 미확인.
- Ch4 원곡4/8, Master3/8. Ch3 7곡/WAV14 및 Ch4 F1/F2/도시 WAV6 KEEP. 담당 직접 Gemini/API/결제/Unity/main0. 생성 모델/계정 상세 미확인. COMMERCIAL_USE_EXPLICIT_LICENSE_PENDING 유지.
- INTERIOR_ORIGINAL_USER_APPROVED / LOOP_AB_READY / LOOP_USER_APPROVAL_PENDING / MASTER_NOT_BUILT / OTHER_4_GENERATION_HOLD.
