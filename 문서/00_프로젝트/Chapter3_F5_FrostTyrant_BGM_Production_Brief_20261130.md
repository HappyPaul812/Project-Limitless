# LIMITLESS / Chapter3 F5 및 설빙의 폭군 BGM 제작 준비 — 2026-11-30

## 근거와 범위
- Issue #31 2026-11-30 기획 발주, 사용자 최신 지시, Chapter3_Main24_29_상세스토리_퀘스트_보상_20261118.md (Main27~29), Chapter2_BGM_정본.md, BGM_LATEST 및 #127/#129.
- 완료 보호: F1 Where the Grass Bends, 서릿길 Hearth in the Low Valley, F2 Beneath the Frozen Boughs, F3 Steps on Frozen Stone, F4 Breath Upon The Pass, 승인 Intro/Loop WAV10. 재생성/편집/기존 QA 반복0.
- 중복 조사: docs/bgm 최신 인계, Chapter2 정본, 관련 Issue 검색(#31/#127/#129/#126), Library/대화 파일 검색. F5 전용 및 폭군 전용 완성곡 확인되지 않음. Iron and Incantation은 미래 마법형 강적/중간보스 후보로 남아 있으며 폭군 전용으로 승인된 적 없음. The Weight of Crowns는 Chapter2 Main20 Boss 정식 배정. 기존 배정곡은 변경하지 않는다. 과거 #31 전체 폭군곡 제작 금지 이력 및 모티브 시안 계획은 완성 음원 증거가 아님. 로컬 Windows 미기록 음원 및 최신 실제 런타임 배정 전수 감사는 불가: LOCAL_UNRECORDED_AUDIO_NOT_VERIFIED / RUNTIME_ASSIGNMENT_NOT_VERIFIED. 추후 동일 역할의 기존 승인 음원 발견 시 신규 생성 중지 및 재사용 검토.
- 순서: F5 1곡 우선, 원곡 사용자 청취 승인 후 폭군 1곡. 프롬프트 2개 준비만, 실제 생성0. 기존 무료 Gemini UI 수동 실행, 유료 API/신규 결제 금지.
- 기획상 F5 빙각 수호체 단회 엘리트와 최종 보스는 별개. 전용 엘리트곡 및 Main29 엔딩곡 신규 발주 없음.

## F5 동토의 균열 (Main27 얼음 너머의 불빛)
- 얼어붙은 대지/깊은 균열/옛 시설 흔적/금빛/최종 결전 예감. F4의 눈보라 긴장과 달리 깊이·고대의 정적·희미한 온기.
- 68~78 BPM, 60~85초 권장(45~90초 허용). 낮은 현악, 낮은 목관, 여백 있는 피아노/하프, 고역 하모닉스, 아주 약한 타악. 새 작은 온기 동기(기존 모티브 복제 금지).
- 탐험 전용; 보스 전투, 엘리트 전투, 엔딩 음악으로 임의 배정 금지.

### Gemini 프롬프트 v1 (F5)
```text
Compose one completely original instrumental orchestral exploration cue for the fantasy turn-based JRPG LIMITLESS.

Working title: A Glimmer Beneath the Rift.
Scene: Chapter 3 F5, the Frozen Rift. Beyond the blizzard forest, a vast frozen landscape is split by deep fissures. Traces of ancient stone and magical infrastructure lie dormant in the ice. A faint golden light survives far ahead, pointing toward the Last Hearth of Warmth. The party investigates and prepares for the final confrontation. This is field exploration, not an elite battle, boss battle, victory cue, or ending scene.

Musical identity: colder, deeper and more mysterious than the previous blizzard field, Breath Upon The Pass. Shift from wind-swept anxiety to ancient stillness, immense depth and restrained anticipation. The faint gold light should feel fragile but real. Convey the scale of the rift without drowning the listener in sound. Keep an original melodic identity; do not reproduce earlier tracks.

Instrumentation: low cello and viola, restrained double-bass sustain, sparse felt piano, bass clarinet or low flute, delicate high string harmonics, occasional soft harp harmonics, minimal muted percussion. Introduce a small warm three- or four-note phrase with piano or gentle cello against the cold harmony. This is a newly composed phrase, not a quotation of an existing motif. Keep the pulse slow and steady, approximately 68–78 BPM, with open intervals and restrained unresolved harmonic tension.

Structure: a quiet, spacious opening; a recurring low motif suggesting deep frozen fissures; a brief mysterious high-register texture suggesting ancient traces; a restrained golden phrase suggesting the distant hearth; return to the low exploration texture without a triumphant cadence. Target 60–85 seconds, within 45–90 seconds. Instrumental only. Make the ending suitable for later seamless loop editing, with no long fade, silence or emphatic final chord.

Mix: leave ample midrange space for Korean dialogue, footsteps, UI cues, and combat warning sounds. Avoid harsh highs, heavy sub-bass, and dense layering.

Do not use vocals, choir, chants, Christmas bells, literal blizzard sound effects, horror stingers, heroic fanfare, driving battle rhythms, massive brass, or explosive cinematic drums. Do not imitate any existing composer, game OST, film score or recognizable copyrighted melody.

Final feeling: "Beneath the frozen silence, a small light is still alive. The final battle is close, but it has not begun."
```

## 설빙의 폭군 (Main28 마지막 온기의 화로)
- 냉기의 지배자 위압, 승인 2페이즈 전투, 마지막 화로의 작은 희망. 강한 현악/타악 중심, 제한적 브라스, 온기 대선율은 승리 아닌 저항.
- 112~128 BPM, 60~90초 권장(45~90초 허용). 한 곡 안에서 압박 강도를 높이는 두 구간. 실제 HP/페이즈 전환에 동기화하는 시스템은 미확정이며 Codex 별도 승인; 2곡이나 별도 페이즈 파일 자동 제작 금지.
- F5 원곡 승인 이후에만 실제 생성. F5 온기 동기를 참조할 경우 승인 원곡/음형을 실제 확인한 후 프롬프트 개정 기록. 임의로 동일 모티브 사용 주장 금지.

### Gemini 프롬프트 v1 (보스, 생성 대기)
```text
Compose one completely original instrumental orchestral boss battle cue for the fantasy turn-based JRPG LIMITLESS.

Working title: The Tyrant of the Last Frost.
Scene: Chapter 3 Main28, Frost Tyrant, a colossal beast ruling the cold near the Last Hearth of Warmth. The tyrant blocks the flow of warmth. The party must face a two-phase battle while relying on careful tactics and the surviving hearth. The foe must sound imposing, relentless and dangerous; hope remains a fragile spark, not a victory.

This is a dedicated final boss battle cue, clearly distinct from the restrained F5 Frozen Rift exploration theme. Do not make it a generic heroic trailer or a horror soundscape. Create a memorable original short rhythmic motif using forceful low strings and incisive upper strings, supported by disciplined orchestral percussion, timpani, low toms and restrained French horns. Use cold minor/modal harmony, ominous open intervals and tightly articulated ostinati. Keep a firm pulse around 112–128 BPM. Reserve controlled bright piano or lyrical strings for a short warm counterphrase representing the hearth. Do not quote any existing music. If an approved F5 hearth phrase is later supplied as a verified reference, a subtle original variation may be considered; otherwise create a new phrase without pretending to know the F5 melody.

Two-phase musical arc within one repeatable cue: open immediately with imposing low strings and measured rhythmic pressure; build a clear first-phase battle groove; intensify with denser string rhythm and more decisive percussion to suggest the second phase, without a tempo jump or uncontrolled loudness; allow a brief warm counterphrase to emerge against the threat; return to a stable, high-tension repeating texture. Target 60–90 seconds (45–90 acceptable). Avoid a decisive victory cadence, abrupt fade or extended ending silence; design a musically useful loop region. The music must remain usable across multiple turn-based rounds. Actual game phase synchronization, if desired, requires separate Codex implementation and approval; this is one cue, not two audio assets.

Mix: leave sufficient midrange and transient space for Korean TTS, attack warnings, impacts, UI and cold-status effects. Use strong strings and percussion without continuous cymbal wash, excessive sub-bass or wall-of-sound compression.

Instrumental only. No vocals, choir, chants, whispers, sleigh bells, literal roaring or wind effects, pop beat, heroic victory fanfare, or recognizable copyrighted melodies. Do not imitate an existing composer, game soundtrack or film score.

Final feeling: "The cold commands the battlefield, but the last flame refuses to die."
```

## 실행/검수/권리
- 무료 Gemini 앱 → 도구(파일 업로드 및 도구) → 음악 만들기 → 길이 짧게 → 보컬 없음(화면 표시 기준) → 프롬프트 → 생성 1회 → MP3 다운로드 및 BGM 세션 제출. 결제/업그레이드 요구 시 중단. BGM 세션에서 Gemini 직접 조작 연결 없음; 수동 조작만 요청.
- 파일 수령 후 원본 SHA256, bytes, decode, 길이, peak/true peak, 저레벨, 루프 후보, 기존곡과 역할/레벨 차이 기록. 원곡 청취 승인 후 루프 A/B, 승인 후 Master WAV PCM16 44.1kHz stereo, 실제 TTS/SFX/Unity 재생 검증은 Codex 별도. 원본 덮어쓰기 금지.
- 2026-11-30 공식 자료 재확인: https://policies.google.com/terms?hl=en-US (생성 원본 소유권 주장 없음), https://support.google.com/gemini/answer/16901237 (Lyria 생성/MP3 다운로드/워터마크/생성 한도). 소비자 Gemini 음악의 유료 게임 배포 명시적 권리 보장 문구는 확인 못함. COMMERCIAL_USE_EXPLICIT_LICENSE_PENDING 유지(금지 판정 아님). 생성 당시 서비스/계정/약관과 제3자 권리 및 출처 확인, 출시 전 별도 게이트. 생성물 워터마크 제거 지시 없음.
- Unity6000.6.5f1, 기존 BGM/TTS/Mixer/Save/UserData, 기존 HOLD/승인 자산, main 보호. 이 작업의 Unity/main 변경0, 유료 호출0, 실제 음원0.
- 상태: F5_PROMPT_READY_MANUAL_GENERATION_PENDING / BOSS_PROMPT_PREPARED_F5_APPROVAL_GATE / LOCAL_UNRECORDED_AUDIO_NOT_VERIFIED / UNITY_NOT_APPLIED.
