# Chapter4 마도기신 최종 Loop Master QA — 2026-12-15
## 승인
- 원곡 사용자 승인: “좋구만.” / B 비교 청취 승인: “좋아.”
- The Guardian’s Weight — B안 확정. 단일 보스곡, 실제 페이즈 동기화 추가 없음.
- 원본 The_Guardian’s_Weight.mp3 (2,068,516 bytes), SHA256 `4fe1add171e539fa69b4d29882a1f5e3eb65699473524aca4b3298fce8cc110c`, 원본 변경 없음.
## 렌더링 및 QA
- PCM16 / stereo / 44100 Hz, gain -1.5 dB, S=1043406 E=3235617 X=13230 samples (0.30초 linear tail-to-head crossfade).
- Intro=source[:S+X]; Loop=source[S+X:E-X]+crossfade; round(x*32768), PCM16 clipping.
- Intro 1,056,636 frames, 23.960초, 4,226,588 bytes, -15.8 LUFS/-1.3 dBTP, SHA256 `38e702e90bb8decbf7eb87ba2adefac34a574b407c6c59e058fd0956e9b0d90f`.
- Loop 2,178,981 frames, 49.410초, 8,715,968 bytes, -13.4 LUFS/-1.2 dBTP, SHA256 `8d13a1d79b255bda607d7bd4ea193fe74506e3b998ab1731a0d9fbe96dc93467`.
- 승인 B 12초 전 구간 529200 frames 비교 max 0 LSB.
- 경계 sample delta 0.0326538 / 0.0105591 / 0.0105591, p99.9 0.1259460 이하. 경계 주변 10ms RMS -50dBFS 이하 블록 없음.
- FFmpeg full decode 2/2, ZIP CRC 및 SHA PASS.
- 비교 ZIP SHA256 `992ffa72cf0c1e554c7d66794a9277f83dc705cee5009c4aacb60c9844e97de5`; B WAV SHA256 `aa6df9b405c8e9df4930d983a4b87f660deb6665dcb0be814a356e8a900e8265`.
## 납품
`LIMITLESS_Chapter4_MadoGuardian_Boss_FinalLoopMasters_20261215.zip`, 12,208,875 bytes, SHA256 `bea00fcf7be441dfcacbd1d476faf9df381413235bcd4dcc56af1f43b89df157`.
- Unity 적용/게임 내 청취 및 상업 사용권 미확인. COMMERCIAL_USE_EXPLICIT_LICENSE_PENDING. API·결제·main 변경 없음.
- Issue #153.
