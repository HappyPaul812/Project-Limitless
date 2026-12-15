# LIMITLESS / Chapter4 신규 BGM 8곡 계획 및 F1 빛의 가로수길 제작 프롬프트 — 2026-12-15

## 1. 근거 및 보호
- 사용자 2026-12-15 발주: 신규 8곡 기본계획, 재사용 조사 우선, 이번 F1 1곡만 생성 준비. 한 곡씩 사용자 승인. 실제 음악 생성/유료 API/결제/Unity/main 변경0.
- docs/planning 최신 PLANNING_LATEST.md blob 331f1a4695e46605a8ee4332a8fe17aa898c23d5, Main30~39 스토리 초안 blob b20d39aefe23c686cf95fb67bb57c1baa52c017e, Main30~31 상세대본 blob a78a1a1e8732d5ccf1a2c5ca83f83682f90f8cfe (상세 초안의 미승인 문구를 확정 대사로 승격하지 않음), F1 승인 맵 정본 blob 86d7f205f3b7ce6eec09a0220a9e5455863c2b4e (승인 commit 57e9c81bef9eefad7dae8e96436c04f83393c46c), 전체 6지역 통합 정본 c64af7d433c6bd51944a22fe05550be8e8c9dc56.
- docs/art-new SPRITE_ART_LATEST.md blob 3dd7c4d03c963689cf59904c809a9e4ffd80160c, F1 환경 파일럿 d6ab7f598854a1804998fd71004d3e3df8efa9c9, 최종 배치 v2 보고 95427a403fb1f69674f384770241ad5d520f8c0a. F1 초록 풀·가로수·흙→석재·낮은 기단·정상/고장 마력 가로등 기록 확인. 최신 기획 환경7 미술 승인 및 이후 등록/씬 연결 보고 구분. ZIP LIMITLESS_Chapter4_F1_EnvironmentComplete_v2_TARGETED_REVIEW_20261207.zip SHA256 1787ad2936d39112496231f064939e5a881914c2ec826d486ecee861ff874285는 제작 보고의 값이며 Library 검색에서 실제 ZIP 미확보, PNG 원화 직접 열람/바이트 독립 검증0. 디자인 판단은 승인 문서/아트 보고 근거.
- docs/bgm BGM_LATEST blob 27dabbaa25bc8c2500158f911aecabdac75a16f8. Ch3 F1/마을/F2/F3/F4/F5/설빙의 폭군 7곡/WAV14 KEEP. main CURRENT_STATUS 및 DeepCore_BGM_Shooter_Followup_20261130.md 확인: 기존 4곡 24 PASS 및 후속3곡 23 PASS 보고, 2페이즈 연속 재생 확인 기록 존재. 출력장치 실제 TTS/SFX 동시 청취와 상업권 보류. 과거 BGM 담당의 Unity 미적용 기록을 현재 상태로 오인하지 않음. 이번 기존 파일 재편집/QA 반복0.

## 2. 재사용 검토 및 기본계획
Chapter2 BGM 정본, BGM_LATEST, main CURRENT_STATUS/후속 BGM 보고, 관련 Issue 검색 기준 기존 배정곡 보호. Iron and Incantation은 미래 마법형 강적/중간보스 후보로 남겨두며 F1 탐험곡으로 적합하지 않음. The Weight of Crowns는 Ch2 Main20 배정 보호. F1의 신규 동부 마법공학 탐험 역할에 맞는 승인 미배정곡은 확인 못함. Windows 로컬 미기록 음원/현재 전수 파일·런타임 미확인; 기존 적합곡 발견 시 해당 순서 생성 전 재사용 재평가. 나머지 7곡 신규 확정 또는 생성 금지.
| 순서 | 지역 | 방향 | 상태 |
|---|---|---|---|
|1|F1 빛의 가로수길|밝은 신비와 귀향의 설렘|프롬프트 v1 준비|
|2|F2 마력 수로|물 흐름과 마력|대기|
|3|루미테라 도시|마법·과학 공존, 활기|대기|
|4|폴 집·엘디온 공방|가족의 따스함, 스승의 유쾌함|대기|
|5|F3 마도 산업지대|절제된 규칙적 음형과 긴장|대기|
|6|B1 지하 마력 공급로|어둠, 불안, 미지|대기|
|7|B2 중앙 동력실|결전 직전 압박|대기|
|8|마도기신|마법과 기계, 2페이즈 전투|대기|
신규곡 계획 8은 환경7+보스전1의 음악 역할 구분이며 신규 Scene/별도 페이즈 음원 수를 확정하지 않는다.

## 3. 음악 설계 제안
F1부터 루미테라 공통 5음 모티브 후보: 장조 또는 Lydian 색채, scale degree 1–2–3–5–3, 4/4에서 8분음표2+4분음표3의 간단한 리듬. 플루트/피아노의 선명한 제시 후 첼레스타/하프 응답. 이것은 신규 작곡 제안이지 기존 승인 모티브 또는 생성 보장 아님. F1 실제 음원 수령/청취 후 실현된 음형을 확인·기록한 뒤 도시·실내·주요 지역·보스에 필요한 만큼만 변주. 생성 결과의 실제 음형이 다른 경우 임의로 동일 주장 금지. 과도한 EDM/기계 SFX 금지. 도시의 완전한 편곡과 F1 탐험 기능 구별.
F1 가제 Where the Light Leads. 92~100BPM, 65~85s 권장(45~90s 허용), 밝은 목관·현악·피아노·하프·첼레스타/피치카토. 고장 가로등의 짧은 화성 그림자만, 실제 전투곡으로 변하지 않음.

## 4. Gemini/Lyria F1 전체 프롬프트 v1
```text
Compose one completely original instrumental orchestral field exploration theme for the fantasy turn-based JRPG LIMITLESS.

Working title: Where the Light Leads.

Scene:
Chapter 4 F1, the Avenue of Light. After the long, difficult journey through the frozen north, the party leaves the familiar starting village and travels east toward Lumitera, Paul's hometown, a city where magic and science coexist.
Green grass, leafy avenues, earth paths gradually becoming smooth stone roads, low stone foundations and small magical street lamps suggest a civilization ahead. This is still an outdoor field, not the city itself, an industrial facility, or a battlefield.
Paul is looking forward to returning home and meeting his old mentor. The party feels renewed curiosity and anticipation. A malfunctioning magical lamp hints that something is not quite right, but the adventure remains hopeful.

Musical identity:
Warm daylight, fresh air, forward motion, gentle wonder, and the excitement of a new journey. Keep the established orchestral fantasy JRPG identity, with a subtle new magical-engineering color. The melody should be memorable yet comfortable during extended exploration. Do not make it a town festival, a victory fanfare, a battle cue, or a modern electronic track.

Introduce a short, original five-note Lumitera motif with a bright rising-and-returning contour, suggested scale degrees 1–2–3–5–3 in a major or gently Lydian-flavored mode. A simple suggested rhythm is two eighth notes followed by three quarter notes in 4/4. Let flute or soft piano state it clearly once early, then allow a delicate celesta or harp response. Keep the phrase recognizable without repeating it constantly. This is a newly proposed motif; do not quote any existing song. Save the fuller, busier arrangement for a later city theme.

Instrumentation:
Lyrical flute and warm woodwinds, light legato strings, gentle piano, harp arpeggios, delicate celesta highlights, restrained pizzicato strings and soft acoustic percussion. Use subtle regular acoustic plucks to suggest magical craftsmanship, not literal machinery. Avoid dense brass, heavy drums, dominant synths, robotic sounds and industrial noise.

Tempo: approximately 92–100 BPM, a relaxed forward-moving 4/4 pulse.
Length: target 65–85 seconds, within 45–90 seconds.

Structure:
1. A gentle luminous opening, a sense of leaving the cold behind.
2. Establish a clear, original Lumitera five-note motif.
3. Develop an airy traveling melody with light acoustic rhythm and warm harmonies.
4. Briefly introduce a subtle harmonic shadow suggesting an unusual magical device, without turning the cue into battle or horror music.
5. Restore the hopeful traveling character and settle into a stable phrase suitable for seamless loop editing.

Mix and loop:
Leave generous midrange and dynamic space for Korean spoken dialogue, footsteps, magical devices, UI cues and combat transitions. Keep transients controlled and the accompaniment uncluttered. Avoid long ending silence, a dramatic final chord, or a long fade; create compatible repeating harmony and rhythm for later Intro and Loop editing.

Instrumental only. No vocals, lyrics, choir, chants, spoken words, literal sound effects, EDM, modern electronic dance beats, cinematic trailer percussion, or recognizable copyrighted melodies. Do not imitate any existing game soundtrack, composer or recording.

Final feeling:
"The cold is behind us. Along this road, familiar trees and unfamiliar lights lead toward home, and a new world is waiting."
```

## 5. 절차 및 권리
기존 무료 Gemini UI 수동 1회 생성만. 직접 생성기 연결 없음. 신규 결제/API 호출/대량 생성 금지. 사용자 생성 MP3 수령→원본 SHA/길이/decode/음량/피크/저레벨/역할 확인→대표 청취 승인→루프 A/B→승인→Intro/Loop 독립 WAV PCM16/44.1kHz stereo 및 Manifest/SHA256/검수 ZIP. 생성 모델·계정·일자 등 실제 확인 가능한 것만 기록. 실제 게임 TTS/SFX 동시 믹스와 Scene/연결 검증은 별도 Codex 승인 단계. 기존 COMMERCIAL_USE_EXPLICIT_LICENSE_PENDING 유지(상업 사용 금지 판정 아님; 이번 법적 재확인0). 기존 승인 BGM/Voice/SFX/Mixer/Save/UserData/Unity6000.6.5f1/#85 HOLD 보호.
상태 F1_PROMPT_READY / F1_MANUAL_FREE_GENERATION_PENDING / OTHER_7_NOT_AUTHORIZED_FOR_GENERATION / ART_REPORT_VERIFIED_BINARY_NOT_ACCESSED / UNITY_NOT_APPLIED.
