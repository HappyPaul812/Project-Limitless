# LIMITLESS 기본 스킬 효과음 검수·인계 (2026-12-14 KST)

**5직업·15스킬·16 WAV.** 대표 청취 결과는 전부 **‘일단 합격’**이다. 도발 남성/여성은 같은 스킬의 두 음원이다. 이 납품은 승인본과 기술 검수 결과이며, **Unity 적용·실전 믹스 검증·main 병합은 하지 않았다.** GitHub에는 이 문서 및 인계 링크만 올리고, WAV는 별도 전달한 `LIMITLESS_Basic_Skill_SFX_REVIEW_20261214.zip`에 보관한다.

## 검수 결론

- WAV 16/16 전체 디코딩, PCM 16-bit / 48 kHz / mono, 비어 있거나 동일한 파일 0개, 디지털 클리핑 0개. 시작·끝 샘플의 급격한 컷 여부를 수치로 1차 확인. 길이 **0.48–2.43초**, 최대 샘플 피크 **약 −0.50 dBFS(파이어 볼)**. 각 파일 SHA-256과 측정값은 ZIP의 `manifest.json`, `SHA256SUMS.txt`에 기록했다.
- 마도사 2개는 합격 메시지의 보관본에서 회수했고, 나머지 14개는 전달 당시 생성 파일의 해시 접두사와 대조했다. 이름과 오디오 바이트를 바꾸지 않았다. 이전 시안은 제외했다. 치유의 빛의 `_Pilot`은 이미 청취 통과한 파일의 원래 이름이다.
- **우선 보완 1: 파이어 볼 타이밍.** v7 WAV의 큰 폭발은 파일 시작 약 **1.68초**에 들어온다. 현재 main의 [연출 코드](https://github.com/HappyPaul812/Project-Limitless/blob/main/Unity/Client/Assets/_Project/Scripts/Battle/BattleActionPresenter.cs)는 충전 약 0.30초 → 비행 0.42초 → 폭발 peak index 4(약 0.20초)에서 피해를 처리한다. 이 코드상 시전부터 명중은 약 **0.92초**로, 승인 WAV를 시전 시작에 한 번 재생하면 큰 폭발이 약 **0.76초 늦을 수 있다.** 구현 시 시전/비행과 명중을 분리하고 명중 이벤트에 폭발을 연결한다. 분할본은 별도 사본으로 만들고 게임 안에서 다시 듣는다. 화상 틱에는 큰 폭발을 반복하지 않는다.
- **우선 보완 2: 도발·폭발 믹스.** WAV 피크만 같아도 체감은 다르다. 활성 구간의 220–2700 Hz RMS 비교에서 도발 남녀는 약 −12.0/−12.5 dBFS, 정화·정조준은 약 −25.5 dBFS였다. 이는 휴대폰에서 들릴 대역의 **보조 지표**이고 LUFS나 실제 기기 청취 판정은 아니다. 모두 같은 볼륨으로 정규화하지 말고, 도발은 클립별 gain을 낮춘 상태에서 시작해 반복 재생·BGM·TTS를 함께 듣는다. 파이어 볼은 한 파일 피크가 높으므로 피격/UI SFX와 합쳐지면 여유가 있는지 확인한다.
- **아직 확인할 것:** 실제 게임 화면에 맞춘 동기, 스피커/폰·이어폰에서의 체감 음량과 식별, 동시 재생 및 전투 종료/취소 시 중복·잔향 잘림. 이 문서의 통과는 대표 청취와 파일 검수이며 새 실기 청취나 Unity 테스트 결과가 아니다.

## 배정표

`WAV/<직업>/` 아래의 실제 파일명이다. 아래 ID는 main [BattleSkillSystem.cs](https://github.com/HappyPaul812/Project-Limitless/blob/main/Unity/Client/Assets/_Project/Scripts/Battle/BattleSkillSystem.cs)의 상수와 대조했다.

| 직업 | 스킬 ID | 스킬/버전 파일 | 초 | 피크 dBFS |
|---|---|---|---:|---:|
| Mage | `mage_fireball` | 파이어 볼 · `01_Fireball_Heavy_Impact_v7.wav` | 2.32 | -0.50 |
| Mage | `mage_thunderbolt` | 썬더볼트 · `02_Thunderbolt_v3.wav` | 2.43 | -1.83 |
| Mage | `mage_gaia_wall` | 가이아 웰 · `03_Gaia_Wall_Earth_v5.wav` | 1.98 | -2.27 |
| Fighter | `fighter_slash_stack` | 난도 · `01_Fighter_Nando_v2.wav` | 0.48 | -2.16 |
| Fighter | `fighter_finishing_strike` | 회심의 일격 · `02_Fighter_Finishing_Strike_v2.wav` | 0.76 | -0.82 |
| Fighter | `fighter_whirlwind` | 회오리 베기 · `03_Fighter_Whirlwind_v2.wav` | 0.91 | -1.62 |
| Sharpshooter | `sharpshooter_aim` | 정조준 · `01_Sharpshooter_Aim_v1.wav` | 0.95 | -0.92 |
| Sharpshooter | `sharpshooter_arrow_rain` | 화살비 · `02_Sharpshooter_Arrow_Rain_v2.wav` | 0.86 | -1.01 |
| Sharpshooter | `sharpshooter_companion_attack` | 동료의 습격 · `03_Sharpshooter_Companion_Attack_v1.wav` | 1.31 | -1.21 |
| Guardian | `guardian_taunt` | 도발 (남성) · `01_Guardian_Taunt_Male_v2.wav` | 0.74 | -0.82 |
| Guardian | `guardian_taunt` | 도발 (여성) · `01_Guardian_Taunt_Female_v2.wav` | 0.74 | -0.82 |
| Guardian | `guardian_iron_defense` | 철벽 · `02_Guardian_Iron_Defense_v1.wav` | 1.03 | -0.63 |
| Guardian | `guardian_intercept` | 수호의 맹세 · `03_Guardian_Guardians_Oath_v1.wav` | 0.94 | -3.48 |
| Healer | `healer_healing_light` | 치유의 빛 · `01_Healer_Healing_Light_v3_Pilot.wav` | 0.78 | -2.62 |
| Healer | `healer_healing_wave` | 회복의 파동 · `02_Healer_Recovery_Wave_v3.wav` | 1.12 | -2.73 |
| Healer | `healer_cleanse` | 정화 · `03_Healer_Cleanse_v3.wav` | 0.69 | -3.48 |

## Unity 연결 시 우선 확인할 이벤트

| 구분 | 확인할 동기 |
|---|---|
| 마도사 | 파이어 볼은 시전/비행/충돌 분리. 썬더볼트는 전체 피격에 한 번만 크게 울리고 적 수만큼 겹치지 않게 한다. 가이아 웰은 흙이 솟는 주요 구간을 자기 보호 적용 프레임에 맞춘다. |
| 투사 | 난도는 **단타**와 기세 증가 시점. 회심의 일격은 한 번의 타격이며 WAV로 기세 단계의 개별 게임 이벤트를 만들지 않는다. 회오리 베기는 휘두름과 전열의 공통 피격을 구분한다. |
| 사수 | 정조준은 실제 사격과 투사체 도착을 확인. 화살비의 여러 발은 연출 소리이며, 실제 피해는 대상당 한 번이다. 동료의 습격은 접근 → 접촉 → 이탈을 맞추고, 지금 WAV는 기본 늑대용이므로 다른 펫에 같은 발소리를 강제 배정하지 않는다. |
| 수호자 | 도발은 대상 수만큼 반복하지 말고, 해당 캐릭터의 음성을 남녀 두 테이크 중에서 고른다. 철벽은 자기 방어 적용, 수호의 맹세는 아군 보호 발동 소리이며 피격 전환용 별도 소리가 아니다. |
| 치유사 | 치유의 빛은 한 대상의 HP 갱신, 회복의 파동은 파티 동시 HP 갱신에 한 번만 울린다. 정화는 HP 회복음 없이 상태 아이콘이 제거되는 시점에 맞춘다. |

1. 전투에서 실제 효과가 적용되는 이벤트와 소리를 연결한다. 취소·대상 없음·실패에서는 성공음이 나지 않아야 한다. 연속 스킬과 동일 프레임 피해/회복은 중복 재생을 검사한다.
2. [오디오 설정 정책](https://github.com/HappyPaul812/Project-Limitless/blob/main/%EB%AC%B8%EC%84%9C/00_%ED%94%84%EB%A1%9C%EC%A0%9D%ED%8A%B8/Audio_%EC%84%A4%EC%A0%95_%EC%A0%95%EC%B1%85.md)의 SFX 그룹에 라우팅하고 Master Mute와 SFX 0, Voice/BGM 독립 제어를 실기에서 확인한다. 도발 음성이 섞인 파일도 **스킬 SFX**로 분류하고 실제 대사가 묻히지 않게 조정한다.
3. 기본 BGM 켠 상태에서 마도사·수호자 강한 소리와 치유사·사수 약한 소리를 번갈아 들어 본다. 초반 0.2초 정도가 작은 철벽은 VFX 기준으로 확인하고, 준비 구간을 임의로 잘라내지 않는다.
4. 원본 마스터는 교체하지 않는다. 이벤트별 편집이나 gain 수정으로 체감이 크게 달라지면 수정본을 따로 버전 관리하고 비교 청취 후 적용한다.

## 사용 소스·권리

아래 채택 소스는 각 링크 페이지에 CC0로 표시되어 있다. 일부는 편집본/합성본이다. 파일은 해당 소스를 편집·합성해 만든 LIMITLESS 시안이며, 상용 게임의 원본 효과음은 **납품 음원에 포함하지 않았다.**

- 파이어 볼: LordStirling [torch ambience loop](https://freesound.org/people/LordStirling/sounds/483692/), felix.blume [불꽃/장작](https://freesound.org/people/felix.blume/sounds/779877/), wjl [가스 불꽃](https://freesound.org/people/wjl/sounds/267887/) 및 자체 합성 명중음.
- 썬더볼트: Fission9 [Thunderclap](https://freesound.org/people/Fission9/sounds/534023/).
- 가이아 웰: NeoSpica [Soil Slide](https://freesound.org/people/NeoSpica/sounds/426174/), craigsmith [Falling rock & dirt debris](https://freesound.org/people/craigsmith/sounds/675728/).
- 투사: SamsterBirdies [Sword Swings](https://freesound.org/people/SamsterBirdies/sounds/353708/), GaussTheWizard [swing](https://freesound.org/people/GaussTheWizard/sounds/367182/), qubodup [Slash](https://freesound.org/people/qubodup/sounds/442903/), zapsplat.com [대나무 휘두름 1](https://freesound.org/people/zapsplat.com/sounds/719636/)·[2](https://freesound.org/people/zapsplat.com/sounds/719637/).
- 사수: Ali_6868 [Bow Release](https://freesound.org/people/Ali_6868/sounds/384915/)·[Arrow Impact 4](https://freesound.org/people/Ali_6868/sounds/384911/), zapsplat.com [대나무 휘두름 2](https://freesound.org/people/zapsplat.com/sounds/719637/), qubodup [Dog Running Past](https://freesound.org/people/qubodup/sounds/827320/). 정조준의 조준 신호는 자체 합성이며 스타크래프트 원본은 사용하지 않았다.
- 수호자: ale-batec [Male Fight Grunts](https://freesound.org/people/ale-batec/sounds/511023/), egomassive [GruntF](https://freesound.org/people/egomassive/sounds/536750/) (페이지에 원저작자 Caoimhe_s1 표기), qubodup [Clang](https://freesound.org/people/qubodup/sounds/812592/), craigsmith [Falling rock & dirt debris](https://freesound.org/people/craigsmith/sounds/675728/), NeoSpica [Soil Slide](https://freesound.org/people/NeoSpica/sounds/426174/). 수호의 맹세는 자체 합성.
- 치유사: 이번에 채택한 v3 세 소리는 자체 합성. 파판 VI·XIV 및 배틀 포 웨스노스는 회복/해제의 디자인 참고만 했다. 물 녹음이 들어간 구버전 회복의 파동은 제외했다.

## 압축 파일 확인

- `README.md`: 이 검수 및 적용 인계 문서.
- `WAV/`: 직업별 WAV 16개. 루프가 아닌 1회 재생용 마스터.
- `manifest.json`: 버전 식별, 실제 스킬 ID, 재생 길이/샘플 피크/음량 보조 지표/해시.
- `SHA256SUMS.txt`: 압축을 푼 폴더에서 `sha256sum -c SHA256SUMS.txt`로 WAV 동일성 확인.
