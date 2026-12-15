# Chapter4 BGM 8곡 통합 최종 납품 및 Codex 인계 — 2026-12-15
상태: 8/8 사용자 청취 승인 및 Intro/Loop Master 제작 완료. Unity 적용 전.
## 납품 정본
- `LIMITLESS_Chapter4_BGM_COMPLETE_FinalMasters_20261215.zip` / 95,113,449 bytes
- SHA256 `8956824e162b0e2277321c93bb64588e58bc843e5f98432984c82833fed4198c`
- MANIFEST.json SHA256 `67116ff506e5430af3d9d9c46399a377efc6e0d9f0370311968b59a2870c37e4`
- 44 entries: WAV 16, QA 24, root MANIFEST.json/README.txt/TRACK_MAPPING.csv/SHA256SUMS.txt. 8개 개별 승인 ZIP SHA 일치; CRC 및 SHA 검증 완료, 통합 SHA 목록 43/43, PCM16 stereo 44100Hz 16/16, FFmpeg full decode 16/16 PASS. 이전 14개 WAV byte 동일 보존. 원본 MP3, A/B 후보, Ch1~3 미포함.
## 매핑 (표시명이며 실제 Runtime ID는 별도 조사)
| 장소 | 곡 | WAV/ 하위 폴더 | Intro / Loop 초 | 승인 Issue |
|---|---|---|---|---|
| F1 빛의 가로수길 | Morning At The City Gates | 01_F1 | 8.711 / 66.797 | #146 |
| F2 마력 수로 | Currents of Lumitera | 02_F2 | 9.390 / 57.997 | #147 |
| 루미테라 도시 | Courtyard of the Living Light | 03_Lumitera_City | 10.108 / 52.829 | #148 |
| 폴의 집·엘디온 공방 공용 | The Spare Key | 04_Lumitera_Interior | 6.437 / 47.332 | #149 |
| F3 마도 산업지대 | Where the Brass Turns | 05_F3 | 13.301 / 100.571 | #150 |
| B1 지하 마력 공급로 | Beneath the Sunless Arch | 06_B1 | 20.853 / 38.403 | #151 |
| B2 중앙 동력실 | Warden of the Chamber | 07_B2 | 5.359 / 57.589 | #152 |
| 마도기신 보스전 | The Guardian’s Weight | 08_MadoGuardian_Boss | 23.960 / 49.410 | #153 |
각 폴더 Intro_FINAL.wav / Loop_FINAL.wav 쌍은 TRACK_MAPPING.csv 및 MANIFEST.json의 정확한 파일명 참조. B1 C안만, 나머지 B안. F3 길이 예외 승인 유지.
## 개별 원본 승인 ZIP SHA256
- F1: f898c6bdd249df07302030532d88539ab6c1934cb98a26b3aa7ad409c7337a66
- F2: 81d7f19799283dcc9d17dfa1d38e557ef2c3a5fcda2fffc604905c191e144ca3
- 도시: 2c37fc959b5eb7c293fff4a05db0318c483a641283d2cef9074a1f79407b0da0
- 실내: dbd377a688e418be8af9b2c0cd9ecbe746fc15e1cbfa6b7081a70ab2f7a7614c
- F3: a01c66d1247c6417d47f6a2538f6b587800571c953e13e1168b6c9f8e19d24e9
- B1: 3bee78c282fc98c507ceaa58c01f34cc86bd9fbd8bef5bd627455f9a3e8a7170
- B2: e74262f35c9c58c5d08bd38c162eb76e5a4fb8bd8e210d6cf8aad19b194cbb9e
- Boss: bea00fcf7be441dfcacbd1d476faf9df381413235bcd4dcc56af1f43b89df157
## Codex 인계
- 실제 다운로드 위치 확인 후 ZIP SHA, CRC 및 내부 SHA 확인. WAV/ 폴더만 게임 자산으로 import; QA/문서/후보 음원 미포함. Unity 6000.6.5f1 유지, main 직접 수정 금지, 승인된 작업 브랜치 사용.
- 기존 Scene/Runtime ID 및 BGM 재생 구현 실물 조사; 미구현이면 HOLD 보고, 추정 ID 사용 금지. Intro 1회 → 기존 DSP 기반 Loop 반복. 두 실내 공용, F3 길이 유지, B1 C안, B2와 보스 분리. 보스 2페이즈 동일 단일 BGM, 별도 동기화 기능 추가 금지.
- 기존 Ch1~3 BGM·TTS·SFX·믹서·세이브 보호. 필드/일반전/보스/승패/재도전/귀환 전환 및 반복 경계 검수, 실제 TTS와 VFX/SFX 동시 재생 청취, 볼륨·클리핑·중복 재생 확인. 적용 전후 증거·테스트 결과·커밋·미결 사항 보고.
- 기존 승인곡 외 Main39-D 피아노/현악은 방향 후보로만 유지, 9번째 승인곡 아님. 추가 제작·매핑 임의 금지.
## 제한
BGM 담당 Unity 적용 0, 실제 Runtime ID 및 게임 내 믹스 확인 전. 유료 API·결제·main 변경 0. COMMERCIAL_USE_EXPLICIT_LICENSE_PENDING 유지; 출시·상업 배포 전 별도 확인. ZIP 파일은 대화 납품, GitHub에는 문서 및 해시만 기록.
