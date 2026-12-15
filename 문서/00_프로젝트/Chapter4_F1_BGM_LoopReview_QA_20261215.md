# LIMITLESS / Chapter4 F1 Morning At The City Gates 원곡 승인 및 Loop A/B — 2026-12-15

- Issue #146, 사용자 음원 첨부와 함께 “좋구만.” → F1 원곡 청취 채택으로 기록. 가제 Where the Light Leads를 제출 음원 제목 Morning At The City Gates로 대체. 곡명과 달리 배정 대상은 F1 탐험이며 루미테라 도시 전용곡 아님.
- 실제 원본 Morning_At_The_City_Gates.mp3 / 1953787 bytes / SHA256 4107f6df72ef8d1b93c947a0e3a04e3d6a9ab94c2742a8af698bbeff43916f56 렌더 전후 일치. ffprobe 81.084042s, MP3 44100Hz stereo, ffmpeg 전체 float32 decode PASS (3575808 frames).
- EBU R128 -11.1 LUFS, LRA6.9 LU, true peak +0.1dBTP, decoded sample peak +0.096dBFS, abs(sample)>1 채널 샘플4. MP3 decode overshoot이며 생성 원본 clipping 여부 단정 금지. 10ms RMS -50dBFS 기준 시작0.07/끝2.51초 저레벨. 65~85초 권장 범위 PASS.
- onset-flux 자기상관 주기 약96.56 BPM 후보(다른 배수 후보 존재), 92~100BPM 목표와 근접. 실제 정확한 박자/공통 5음 1–2–3–5–3 선율 실현 여부 미확정. 후속곡에 정확히 같은 동기를 썼다고 주장하지 않음. 사용자 원곡 청취 승인과 자동 분석 구분.
- 루프 후보 선정: spectral chroma/대역별 음량/onset 주변 문맥 유사도, 긴 반복구간 및 박주기 근사 고려. S=359920 E exclusive=3329920 X=24255 samples @44100Hz (8.161451247→75.508390023초, 0.55s linear tail-to-head crossfade). Intro=source[0:S+X], Loop=source[S+X:E-X]+crossfade. 가상 Intro8.711451247 / Loop66.796938776초. A/B 동일 -1.5dB 감쇠, EQ/compression/재편곡0. Master 파일은 아직 제작하지 않음.
- A Morning_At_The_City_Gates_A_OriginalBoundary.wav /14s/2469644bytes/SHA256 39320fd1feac472d925c5c731a4c23a391e2c2a6cf2202faa4f4e626c8112960 / true peak -1.8dBTP / 저레벨2.63s.
- B Morning_At_The_City_Gates_B_LoopPlan_Review.wav /12s/2116844bytes/SHA256 4cafca7d4f7ebc3d933c2bc4f02831376354081af042451aeed17bfbc423e2fd / true peak -3.2dBTP / 저레벨0s.
- WAV2 PCM16/44100 stereo 전체 decode PASS. 가상 PCM16 경계 crossfade entry / Loop repeat / Intro handoff 최대 sample delta 0.0122680664/0.0076904297/0.0077209473 < Loop 내부 p99.9 0.1103210449. 경계 주변 저레벨0초, 클릭 proxy PASS. 실제 음악적 연결은 대표 청취 승인 대기. 최종 Master 전체 true peak, Unity/TTS/SFX 동시 재생 미검증.
- ZIP LIMITLESS_Chapter4_F1_LoopReview_20261215.zip /3937410bytes / SHA256 794248426d19116d1ff5de007856a852a8f2c00ba2dfe12cbeef7aabdf609a27 / CRC 및 내부 SHA256SUMS PASS. WAV2+MANIFEST.json+README.txt+SHA256SUMS.txt. ChatGPT 납품, Windows 저장 경로 미확인.
- 기존 Chapter3 승인7/WAV14 KEEP. 사용자 제출1/직접 Gemini 호출0/유료 API0/결제0/Unity0/main0. 생성 모델/계정 상세 미확인. COMMERCIAL_USE_EXPLICIT_LICENSE_PENDING 유지.
- 상태 F1_ORIGINAL_USER_APPROVED / LOOP_AB_READY / LOOP_USER_APPROVAL_PENDING / MASTER_NOT_BUILT / OTHER_7_GENERATION_HOLD. B 승인 후 Master, F2 이후 한 곡씩 재사용 조사 및 제작.
