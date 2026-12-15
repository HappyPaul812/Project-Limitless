# LIMITLESS / Chapter4 B1 Beneath the Sunless Arch C안 최종 Master — 2026-12-15

- Issue #151. 원곡 승인 유지, 기존 B 청취 불합격, v2 C/D 중 사용자 “나도 c안” → C 최종 승인. B/D 최종 납품 제외, 비교 원본 보존.
- 원본 SHA256 49c77fda8880f7662de6733c67fa99d84c416bcbdb7101d5594873b01ac967d5 전후 일치. v2 ZIP SHA256 cd92be14cefb72bf1f1437ffd431b34e86223186bce7fd1f49c10ef0abd77303 CRC/내부 SHA PASS. 승인 C WAV SHA256 99e03a754f5446abec9c634356076d6340e242015fa512da57650a7a46c2d6ee.
- S906385 E exclusive2613175 X13230 @44100Hz, -1.5dB, 0.30s linear tail-to-head crossfade. Intro=source[:S+X], Loop=source[S+X:E-X]+crossfade; PCM16 round(x*32768) clip. 추정 48박 후보, 정확한 박자/공통5음 미확정. 추가 편곡/EQ/압축/템포 변경0.
- Beneath_the_Sunless_Arch_Intro_FINAL.wav 919615 frames/20.852947846s/3678504bytes/SHA256 d1d0538843943c310e5629c408c783b25883d922ee443464c0e7d68b6befad95/-18.3LUFS/-3.6dBTP.
- Beneath_the_Sunless_Arch_Loop_FINAL.wav 1693560 frames/38.402721088s/6774284bytes/SHA256 8608a0738973851ba518f590b2ffe3bbc7ae1327fae0556c80cc736c3f932c71/-13.4LUFS/-1.6dBTP.
- PCM16/44100 stereo, FFmpeg 전체 분석 2/2 PASS. 승인 C 12s/529200 frames 재구성 최대0LSB. crossfade entry/repeat/Intro handoff sample delta 0.02215576171875/0.0010986328125/0.0010986328125 < 내부 p99.9 0.0528564453125. 경계 주변 10ms RMS -50dBFS 미만 블록0(크로스페이드 진입 직전1초부터 loop 끝까지 및 반복/Intro handoff ±1초). 초기 검사 스크립트의 음수 슬라이스 오류 수정 후 재실행 PASS. 실제 게임 믹스 검증 아님.
- ZIP LIMITLESS_Chapter4_B1_FinalLoopMasters_20261215.zip /9727231bytes/SHA256 3bee78c282fc98c507ceaa58c01f34cc86bd9fbd8bef5bd627455f9a3e8a7170 /Manifest SHA256 58537c4fd6c749d039547683c915c8e9a8515c9bf1457f2583f4937c9f0a2152 /CRC·내부 SHA PASS. WAV2+MANIFEST+README+SHA256SUMS. ChatGPT 실물 납품, Windows 경로 미확인.
- Ch4 Master6/8 WAV12, Ch3 기존7곡/WAV14 보호. 직접 API/결제/Unity/main0. COMMERCIAL_USE_EXPLICIT_LICENSE_PENDING 유지. 후속 루프 후보는 정수 박/문맥 정합 우선, 사용자 청취 필수.
