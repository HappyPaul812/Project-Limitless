# LIMITLESS / Chapter4 F1 최종 Master — 2026-12-15

- Issue #146. 사용자 “좋구만.” 원곡 승인, B 연결 검수 요청 직후 “좋아.” 최종 B 및 동일 -1.5dB 승인.
- 원본 Morning_At_The_City_Gates.mp3 SHA256 4107f6df72ef8d1b93c947a0e3a04e3d6a9ab94c2742a8af698bbeff43916f56 렌더 전후 일치. 승인 리뷰 ZIP SHA256 794248426d19116d1ff5de007856a852a8f2c00ba2dfe12cbeef7aabdf609a27 CRC/내부 SHA 일치. 승인 B WAV SHA256 4cafca7d4f7ebc3d933c2bc4f02831376354081af042451aeed17bfbc423e2fd.
- S=359920, E exclusive=3329920, X=24255 samples @44100Hz. float64 선형 -1.5dB 및 linear tail-to-head crossfade, Intro=source[0:S+X], Loop=source[S+X:E-X]+crossfade. PCM16 양자화 round(x*32768) 후 int16 범위 clip. 초기 32767 스케일 시 승인 B와 최대1 LSB 차이를 검출하여 승인 비교본의 실제 양자화 방식에 정합, 최종 0 LSB. 신규 편곡/EQ/압축 없음.
- Morning_At_The_City_Gates_Intro_FINAL.wav: 384175 frames / 8.711451247s /1536744bytes / SHA256 7388b937c4bc29c58518f0ce8ffb279d3473f3dec24efe936abbf6375a5f7994 / -14.4LUFS / -1.8dBTP.
- Morning_At_The_City_Gates_Loop_FINAL.wav: 2945745 frames /66.796938776s /11783024bytes / SHA256 f40d54b6eac4a403f952c334f863dc262de9c5f209edd948637df5016bfd3bde / -12.4LUFS / -1.4dBTP.
- WAV PCM16/44.1kHz/stereo 2/2 전체 decode PASS. 승인 B 12초(529200 frames)과 최종 반복 경계 전 샘플 비교 0 LSB. crossfade entry/repeat/intro handoff 최대 sample delta 0.0122680664/0.0076904297/0.0077209473 < 내부 p99.9 0.1103210449. 세 경계 각각 1초 이내 10ms RMS -50dBFS 미만 연속0초, 클릭 proxy PASS.
- ZIP LIMITLESS_Chapter4_F1_FinalLoopMasters_20261215.zip /12677406bytes / SHA256 f898c6bdd249df07302030532d88539ab6c1934cb98a26b3aa7ad409c7337a66 / Manifest SHA256 c3c839303fb5b529e47a19e5448594eb6ca67d0393a838f4eb296897b9b8b697. ZIP CRC 및 내부 SHA256SUMS PASS. 실제 ChatGPT 납품, Windows 저장 경로 미확인.
- Chapter4 1/8 Master 완료. Ch3 7곡/WAV14 및 이번 F1 WAV2 보호. 실제 TTS/SFX 동시 믹스/Unity 연결 미검증. 루미테라 공통5음 모티브 구현 여부 미확정. COMMERCIAL_USE_EXPLICIT_LICENSE_PENDING 유지. 원본 수정0/유료 API0/결제0/Unity0/main0.
