# LIMITLESS / Chapter4 B1 Beneath the Sunless Arch 원곡 승인 및 Loop A/B — 2026-12-15

- Issue #151. 사용자 MP3 첨부와 “좋네.” → 원곡 청취 채택. 가제 The Pulse Beneath Lumitera 대신 실제 제출 제목 Beneath the Sunless Arch. B1 탐험용.
- 원본 Beneath_the_Sunless_Arch.mp3 /1911155bytes /SHA256 49c77fda8880f7662de6733c67fa99d84c416bcbdb7101d5594873b01ac967d5 렌더 전후 일치. ffprobe 79.307708s, MP3/44100 stereo, 전체 float32 decode 3497472 frames PASS. EBU R128 -11.6LUFS, LRA11.8LU, true peak -0.1dBTP, sample peak -0.08170dBFS, abs(sample)>1 채널 샘플0. 길이65~85초 목표 PASS.
- STFT onset-flux 자기상관 최고 후보 약75.03BPM, 다른 배수/분수 후보 18.76/37.52/25.01/15.01/150.07. 70~80 목표 범위 근접, 실제 박자 및 공통5음 미확정. 사용자 원곡 청취 판단과 자동 분석 구분.
- STFT chroma/대역 에너지 문맥 비교 기반 연결 후보 S=877192 E exclusive=3136292 X=24255 samples @44100Hz (19.890975056689342→71.11773242630386s, 0.55s linear tail-to-head crossfade). A/B 동일 -1.5dB linear gain, Intro=source[:S+X], Loop=source[S+X:E-X]+crossfade, 예상 Intro901447 frames/20.440975056689343s /Loop2234845 frames/50.67675736961451s. PCM16 round(x*32768) clip. 추가 EQ/압축/재편곡0. 최종 Master 실물 미제작.
- A Beneath_the_Sunless_Arch_A_OriginalBoundary.wav /14s/2469644bytes/SHA256 74f2123251404287c41fb7c80b9d22278ee7083ba6d0afa609ed3b81c44bff6a/true peak -1.6dBTP/10ms RMS -50dBFS 미만 최장 연속2.67s/연결8s.
- B Beneath_the_Sunless_Arch_B_LoopPlan_Review.wav /12s/2116844bytes/SHA256 6f0651d71ff677e96463680a3b38c2e012d17b62251fa8c58f4be6ebf9b70841/true peak -1.6dBTP/저레벨0s/연결6s.
- WAV2 PCM16/44100 stereo 전체 ffmpeg 분석 PASS. 가상 Master crossfade entry/repeat/Intro handoff 최대 sample delta 0.028289794921875/0.005859375/0.005859375 < Loop 내부 p99.9 0.062713623046875, 클릭 proxy PASS. 실제 음악적 연결은 대표 청취 대기. 최종 Master 전체 peak 및 Unity/TTS/SFX 믹스 미검증.
- ZIP LIMITLESS_Chapter4_B1_LoopReview_20261215.zip /3833745bytes/SHA256 077238a582cf366928e97eda80b27093f867cb942e6c217aa9b466e62a7bf58e /CRC 및 내부 SHA PASS. WAV2+MANIFEST.json+README.txt+SHA256SUMS.txt. ChatGPT 실물 납품, Windows 저장 경로 미확인.
- Ch4 원곡6/8 Master5/8, Ch3 7곡/WAV14 및 Ch4 기존 WAV10 KEEP. 기존곡 수정0. 직접 Gemini/API/결제/Unity/main0. 생성 모델 및 계정 상세 미확인. COMMERCIAL_USE_EXPLICIT_LICENSE_PENDING 유지.
- B1_ORIGINAL_USER_APPROVED / LOOP_AB_READY / LOOP_USER_APPROVAL_PENDING / MASTER_NOT_BUILT / OTHER_2_GENERATION_HOLD.
