# LIMITLESS / Chapter4 마도기신 보스전 BGM 제작 준비 — 2026-12-15

- 순차 제작 8번째, Ch4 Master7곡/WAV14, Ch3 7곡/WAV14 KEEP.
- 승인 보스 상세 문서 Chapter4_펫3종_마도기신_전기상태_상세기획_20261202.md blob e3f74e7831177992c143013b890d5a335394484e 및 Main38~39 상세 대본 blob 3544a97fc55012198aa1e7e6003e25a141372f5e 재확인. 마도기신은 도시 마력 시설을 보호하던 수호 기계, 정상 동력 Phase1 및 HP1100 이하 최초 Phase2 동력 폭주. 과부하 예고 중 동력 차단→방출 무효 및 핵 노출. 원인 미확정, 승리 후 진동 잔존. 실제 수치/상태/턴큐 변경0.
- B2 탐험곡 Warden of the Chamber와 별도. 한 곡/Intro+Loop만 제작. 두 페이즈를 음악적 전개로 암시하되 HP/턴/예고/핵 노출과 실제 음악 동기화 없음, 신규 페이즈 트랙/승리 팬파르 발주 없음. Main39-D 잔잔한 피아노/현악 방향은 대본 후보, 추가곡 승인 아님. 기존곡 활용 여부 및 실제 연출 별도 검토.
- 재사용: /mnt/data MP3 31개 이름·기존 역할 검토, 실제 SHA256 The_Warden_s_Final_Stand ee713d8d278a89e4770dd939c4064bbce12095f2369c21b06926ff702c6ea314, The_Weight_of_Crowns 4f91dc087a57927a354dd28de5cc0fe2eddf47bf3c1103200bbe72d46260a9fc, Embers_On_The_Permafrost 181ad72a0ac94ab77ea3871885e34e88edc267b982b71076bda9bf390e6dc0d4, Iron_and_Incantation 7f4891d442aea6d93dbdaf435274f88683ac0da254369efe68c01562f834899f 확인. 기존 보스/강적 후보 역할 보호. 마도기신 전용 적합 미배정 승인곡 미확인. 전수 재청취/Windows 미기록 파일 감사 미실시.
- 가제 When the Guardian Overloads, 132~144BPM/4/4/75~90s 목표(60~110s 허용). 웅장한 심포니/금관·현악·팀파니·절제된 타악·첼레스타. 수호자의 위엄과 영웅의 결의/희망. B2보다 강한 전투곡, 악당/공포/기계 효과음 금지. 일정 박동/4·8마디/화성 문맥 정합, 공통5음 제안 및 기존 실현 미확정.
- 무료 Gemini 수동1회. 청취→박동/화성 기반 루프 비교→청취 승인→Master PCM16/44100 stereo/Manifest/SHA/ZIP. 직접 API/결제/Unity/main0. COMMERCIAL_USE_EXPLICIT_LICENSE_PENDING 유지.

## Gemini 전체 프롬프트 v1

```text
Compose one completely original instrumental symphonic boss battle theme for the fantasy turn-based JRPG LIMITLESS.

Working title: When the Guardian Overloads.

Scene:
Chapter 4 final boss, the Arcane Guardian (마도기신), a colossal magical machine originally built to protect Lumitera's civic mana infrastructure. Irregular incoming magical power has driven it into a dangerous malfunction. The heroes must stop its power core to protect the city, not defeat an inherently evil creature. The deeper source of the instability remains unknown.

The battle has two gameplay phases: first, the guardian fights with its normal power system; later, its overloaded core becomes more dangerous. The heroes can interrupt an overload using the restored control panel and briefly expose the core. Express both controlled mechanical strength and escalating danger within one coherent musical theme. Do not make separate phase tracks or imply synchronized phase changes; the entire loop must work at any battle state.

Musical identity:
Majestic, urgent, powerful, heroic and slightly tragic. A memorable original theme should convey the enormous guardian's dignity and the party's determination to save their home. This must be the orchestral climax of Chapter 4, clearly more intense than the underground exploration cues. Avoid sinister villain music and excessive horror.

Instrumentation:
Full symphonic strings, powerful French horns and restrained trombones, agile violins, low cello and double bass ostinato, bassoon, timpani, orchestral bass drum, snare and cymbals used purposefully, with occasional precise marimba or celesta accents evoking Lumitera's magical engineering.
Use tightly controlled interlocking acoustic rhythms, heavy but spaced accents and a strong melodic foreground. No literal machine, electric or alarm sounds.

Melody:
Create a distinctive original heroic theme in minor or modal harmony, with brief bright major-color responses suggesting hope. Optionally develop the proposed Lumitera contour 1–2–flat3–5–flat3 into a powerful rhythmic motif. This is a compositional seed, not a verified transcription of previous recordings. Do not claim to reproduce unavailable music.

Tempo:
Approximately 132–144 BPM, steady 4/4. Keep a consistent beat throughout, with clearly defined four- and eight-bar phrases.
Length: target 75–90 seconds, acceptable 60–110 seconds.

Structure:
1. Brief commanding opening: low brass and strings announce the guardian's tremendous scale.
2. Establish a relentless but controlled orchestral pulse and a memorable heroic battle theme.
3. Develop the theme with fuller brass, driving strings and sharper syncopated accents suggesting overload, while keeping the same tempo.
4. Briefly create harmonic tension and a hopeful melodic response, suggesting an opportunity to regain control, without a victory fanfare or extended quiet breakdown.
5. Return to a strong repeating passage with matching harmony, instrumentation, beat and bar alignment. Make a later full-bar seamless loop possible. No tempo changes, abrupt final cadence, extended silence or long fade.

Mix:
Preserve headroom and clear separation for Korean battle dialogue, UI notifications, attacks, magic VFX/SFX and important gameplay warnings. Avoid continuous cymbal wash, excessive sub-bass, relentless percussion and dense brass in every phrase. The music should remain energizing over repeated turns and boss retries.

Instrumental only. No vocals, choir, lyrics, chants, spoken words, EDM, metal guitars, industrial techno, literal machinery sounds, cinematic trailer booms or recognizable copyrighted melodies. Do not imitate an existing game soundtrack, composer or recording.

Final feeling:
"It was built to protect us. Now we must stop it before the city it once guarded is harmed. Stand together, hold your ground, and restore the light."
```
