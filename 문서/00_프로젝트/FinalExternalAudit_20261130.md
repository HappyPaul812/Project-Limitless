# Chapter 1~3 외부 미술 참조 감사 및 상태 HUD 마감 — 2026-11-30

제품 `b7d571ae3e24937b9439b44f2aae7c3b9bfd600e`, 브랜치 `codex/chapter3-integration-20261130`, Unity 6000.6.5f1. [#57 NPC 감사](https://github.com/HappyPaul812/Project-Limitless/issues/57), [#124 전투 감사](https://github.com/HappyPaul812/Project-Limitless/issues/124), 기존 교체 제품·증거를 재사용했습니다.

## 적용과 과열

재사용 대기 시작·진행·마지막과 승인 길 능력 5종을 제품에 연결했습니다. 실제 Battle에서 14px 모래시계 3단계의 상·중·하 강조가 회색조에서도 구분됐습니다. 배지는 스킬명과 남은 턴을 표시하고 상세 팝업에는 기존 전체 문구를 유지합니다. 긴 표본 3개가 실제 슬롯 안에 들어갔고, 길 능력 5종은 동일 원화로 3+2 두 줄에 표시됐습니다. 두 확장 행을 동시 적용한 Battle에서 참가자 패널 겹침은 없었습니다. Unity 표적 Battle 및 월드 참조 배치 종료 코드 0. 전체 전투 회귀를 반복하지 않았습니다.

과열은 Main18 납품 ZIP의 `UI/Status_Overheat.png`와 제품 `Resources/Main18/UI/Status_Overheat.png`가 바이트 동일합니다. PNG SHA256 `40c078dc7da032b8145fb3c3f6f17d8e90bb24d23434a2f7576e7175672ec1f4`. [Main18 최종 QA](Main18_Final_QA.md)는 미술 승인 보류로 기록했고 후속 최종 승인을 확인하지 못했습니다. 과열 원본과 표시를 보존했습니다.

## 분류 결과 및 한계

추적 이미지·영상 1,137개와 빌드 설정의 활성 씬 29개를 조사했습니다. Unity AssetDatabase 씬 종속성, 직렬화 GUID, 코드·Resources 키, 패키지 원본 바이트, 기존 승인·적용 증거를 대조했습니다. 정적 참조로 헷갈리는 던전 B1/B2와 Field03/08은 실제 활성 SpriteRenderer까지 확인했습니다.

| 분류 | 파일 | 의미 |
|---|---:|---|
| ORIGINAL | 222 | 승인 제품, 출처 문서 또는 해당 원본군으로 식별된 참조 |
| EXTERNAL | 10 | 실제 경로가 확인된 외부 파일. 7개 프레임을 포함해 용도 4종 |
| STORED_ONLY | 345 | 원본 보관, 비활성 렌더러 또는 현재 정상 Chapter 1~3 사용자 없는 폴백 |
| UNKNOWN | 560 | 출처 또는 노출을 확정하지 못함. 동적 키, 분기, 옛 후보·Scene이 섞여 있어 발주 수에 포함하지 않음 |

[파일별 전체 분류와 참조](FinalExternalAudit_20261130/Chapter1-3_Visual_Inventory.csv) · [확인된 외부 참조](FinalExternalAudit_20261130/Chapter1-3_External_References.csv). 씬 종속성은 빌드 연결을 증명하며 개별 조건의 화면 노출까지 보장하지 않습니다. 파일 전수는 마쳤고 UNKNOWN의 출처·동적 노출 확정은 잔여입니다.

## 확인된 외부 사용과 대체본

| 처리 | 외부 원화 및 실제 연결 | 기존 대체본 |
|---|---|---|
| 신규 발주 후보 | **독 피해 틱**. `BattleSceneController.PlayOpportunityEndEffects → BattlePoisonVisuals.LoadTickFrames → Resources/BattleStatusEffects/Poison/acid_splash_sheet`, PVFX Foundry. 96px 셀 index 3~8, 표시 52×52, 50ms. | 승인 독 v2는 HUD 아이콘 전용. 틱 대체본 미확인. |
| 신규 발주 후보 | **비마도사 화상 틱**. `PlayOpportunityEndEffects → PlayBurnTick → Resources/BattleProjectiles/Fireball/fireball_00–06`, Polar_34. 적 화상 및 Main20 용암이 기본 시각 분기를 사용. 32px 7프레임, 표시 46×46, 60ms, 타격 index 3. | 승인 마도사 VFX5의 화상은 전용 분기로 제품에 연결됨. 공용 비마도사 화상용 승인 대체본 미확인. |
| 기존 후보 사용 · 승인 HOLD | **Field03 RockNorth**. `Field_03.unity → FieldEnvironment/RockNorth → Schwarnhild/BasicHandDrawn/assets/rock_02.png`, 실제 활성. | [정확한 Rock B v2](Field03_RockB_v2_Inspection_20261013.md) 실물 ZIP 및 기술 PASS 있음. 최종 미술 승인 미확인. 중복 발주 제외. |
| 승인 원화 재사용 설계 HOLD | **던전 B1 봉인 하강로 벽·단**. `SealedDescent`·`SealedDescent_Step → Kenney/RPGBase/PNG/rpgTile152.png`. 런타임에서 B1 2개만 활성, B1 61개/B2 61개 숨김. | [승인 B1 아트와 상태 표식](Dungeon01_B1_SealGate_Visual_Followup_QA_20261012.md)을 재사용할 여지가 있습니다. 같은 크기·접지·통행 의미로 대체할 두 앵커 검증은 남았습니다. 맵 전체 발주에서 제외. |

### 주요 범위 대조

- **투사체·스킬 VFX** · 사수·마도사·치유사 원화, 열풍매·서리올빼미·불씨망령의 제품 분기를 확인했습니다. GoldenArrow는 예전 실제 사용자 두 종이 전용 깃털로 전환했고 치유사 이전 탄도 현행 Chapter 1~3의 정상 사용자가 없는 폴백입니다. 마도사 구 Fireball은 비마도사 틱에서 여전히 활성입니다. 구 PVFX Solar Shrapnel·Warm Explosion·Arcane Parry·Electric Impact·Spectral Bloom 및 Venom Ward는 승인 연결 이력과 호출 대조로 보관 분류했습니다.
- **전투·아이템 UI** · 새 상태·길 아이콘과 기존 스킬 아이콘 참조를 분리했습니다. 기존 Chapter1 잡템 4종의 외부 Game-icons 파일은 인벤토리 대체 이후 보관입니다. 타이틀의 LIMITLESS 로고는 `BootstrapLoader.CreateStartInterface`에서 Text로 그립니다. 출처 미확인 공용 UI·인벤토리 그림은 CSV에서 추적합니다.
- **캐릭터·환경** · #57과 아르벨 종료 근거의 승인 독립 NPC는 Eldiran 이름의 폴더를 공유하지만 실제 승인 원화입니다. F4 펫 관리인, Field11 같은 참조도 해당 승인 원화입니다. Field08의 옛 Schwarnhild 잔디·나무 렌더러 368개는 숨겨져 있으며 Main17 공식 환경이 사용됩니다. 승인 F4 바람막이·F5 균열·화로는 제품에 있습니다. NPC·플레이어·몬스터·펫 및 공식 지역 미술은 이번에 교체하거나 재제작하지 않았습니다.

## 폰트·오디오·권리 목록

- **폰트** · 추적 TTF/OTF 0개. 타이틀·인벤토리·대사·전투는 Unity 내장 `LegacyRuntime.ttf`를 사용하는 경로가 확인됐습니다. 대상 플랫폼의 한글 폴백 폰트와 배포 조건은 해당 플랫폼에서 확인이 필요합니다.
- **오디오** · [별도 오디오 참조표](FinalExternalAudit_20261130/Fonts_Audio.csv)는 WAV 474·MP3 14와 씬·카탈로그·코드 단서를 포함합니다. BGM은 `BgmSceneCatalog`, Chapter3 승인 루프, 적 전용 전환 경로를 유지합니다. [Chapter3 BGM 상업 사용 권리 보류](DeepCore_BGM_Shooter_Followup_20261130.md)를 유지합니다. 음성은 `StoryVoiceCatalog`·`OpeningNarrationCatalog`를 보존했습니다. 파일 수는 음성 승인 개수나 실제 재생 곡 수와 다릅니다.
- **라이선스** · [저장소 라이선스 파일 9건](FinalExternalAudit_20261130/Licenses.csv). Polar_34의 로컬 CC0 기록은 원 배포 URL 미제공, PVFX CC0는 배포 문서가 지정한 시트 범위입니다. Schwarnhild는 제작자 크레딧 및 에셋 재배포 금지, Game-icons.net은 CC BY 3.0 저작자 표기 기록을 보존합니다. Kenney·Eldiran 등 패키지 문서는 현행 위치에 유지했습니다. 누락된 권리 근거를 승인으로 추정하지 않았습니다.

비교 화면과 로그는 로컬 `Temp/FinalExternalAudit1130`. 신규 원화 제작·외부 파일 삭제·전체 UI 리뉴얼·Save/UserData 변경·main 병합·Push 없음. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
