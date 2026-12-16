# LIMITLESS 12월 16일 오디오 권리와 통합 점검

기준 제품 이력은 `2d95ed48`, 작업 브랜치의 시작점은 12월 15일 안전 마감 원격 브랜치 `50384b58`입니다. 기존 사용자 작업트리와 음원, 승인 원화, 저장 데이터는 원래 위치에 보존했습니다. [12월 15일 마감](EOD_20261215_Safe_Closeout.md)

## 생성 당시 상업 이용 근거

| 범위 | 확인된 근거 | 출시 상태 |
|---|---|---|
| Chapter 1·2 BGM | 기존 사용 기록 확인. 이번 조사에서는 파일별 생성 시각, 서비스, 모델, 적용 지역과 플랜을 연결하는 원본 영수증을 확보하지 못했습니다. | 근거 미확보 |
| Chapter 3 BGM | 담당 QA는 Gemini Apps/Lyria로 기록합니다. 실제 모델 버전과 계정 플랜은 파일에서 확인할 수 없으며, 7쌍 전부의 생성 세션과 최종 WAV 사이 계보가 필요합니다. | 근거 미확보 |
| Chapter 4 BGM | 8곡 납품 문서와 ZIP 모두 상업 이용 근거 대기를 명시합니다. 제작 브리프는 Gemini/Lyria 사용을 가리킵니다. 원본 MP3와 실제 생성 세션은 통합 ZIP에 들어 있지 않습니다. | 근거 미확보. 로컬 비공개 격리 |
| Chapter 1~3 TTS | 일부 로컬 생성기는 Gemini API를 가리킵니다. 전체 음원을 생성 서비스·날짜·모델·계정 유형에 연결하는 영수증과 카탈로그 대조가 필요합니다. | 근거 미확보 |
| Chapter 4 TTS | 최종 WAV에 대응하는 메타데이터 234개 모두 GOOGLE_TTS 및 gemini-3.8-flash-tts. 생성 기록은 PT 12월 7일 36, 8일 33, 9일 39, 10일 32, 11일 34, 14일 40, 15일 20입니다. 승인 원장과 생성기는 무료 Gemini API 작업을 가리킵니다. Gemini Developer API 약관 날짜와 출력물 조항을 확인했습니다. 계정 계약 및 모델별 추가 조건, Runtime 연결을 마저 대조해야 합니다. | 약관 근거 일부 확보. 로컬 비공개 격리 |

- 소비자 Gemini의 약관 후보는 2026-07-30 발효 Google 일반 약관과 Gemini Apps 제품 조건입니다. Google은 생성한 원본 콘텐츠에 소유권을 주장하지 않으며, 제품 도움말은 Lyria 생성곡의 다운로드 및 공유를 설명합니다. 유료 게임에 번들할 권리를 명시적으로 보장하는 조항이나 이 프로젝트의 개별 생성 세션을 확인하지 못했습니다. [Google 약관 보관소](https://policies.google.com/terms/archive) · [Gemini Apps 음악 도움말](https://support.google.com/gemini/answer/16901237)
- Gemini Developer API 및 AI Studio의 공식 추가 약관은 2026-03-23 발효입니다. 개발자의 전문·사업 목적 사용과 생성 원본에 대한 Google의 소유권 비주장, 적용 법 준수와 출력물 이용자 책임을 명시합니다. 18세 미만 대상 또는 이용 가능성이 높은 API 클라이언트 제한 및 특정 지역에서의 유료 서비스 조건은 API 클라이언트 조항입니다. 오프라인 게임에 생성 파일을 포함하는 경우의 계약 적용을 별도로 확인합니다. [Gemini API 추가 약관](https://aistudio.google.com/docs/terms) · [이전 버전](https://aistudio.google.com/docs/terms-archive/index) · [Google APIs 약관](https://developers.google.com/terms)
- 별도의 Google Cloud 경로에는 Pre-GA 기본 제한이 있고, 대상 제품에는 상업·운영 사용을 허용하는 보충 약관이 적용될 수 있습니다. 소비자 Gemini, Developer API, Google Cloud의 조건은 서비스와 모델 증거가 확보된 후 각각 적용합니다. [Cloud 서비스별 약관](https://cloud.google.com/terms/service-terms) · [2026-04-17 Cloud 생성형 AI 미리보기 보충 약관](https://cloud.google.com/terms/genai-preview-products?ver=20260417)
- 이번에 파일 또는 생성 세션에 귀속시켜 확정한 상업 배포 금지 건은 0입니다. 근거 미확보 항목은 출시 보류입니다. 곡·음성별 해제에는 원본 또는 해시 연결, 생성 서비스·모델·일시·계정 국가와 플랜, 당시 약관과 제품별 제한, 제3자 권리 및 배포 범위가 필요합니다.

## 실물 및 Runtime

- BGM ZIP은 `F:/Downloads/bgm/`에서 확보했습니다. SHA256 `8956824e162b0e2277321c93bb64588e58bc843e5f98432984c82833fed4198c`. ZIP과 TTS 234 WAV/234 대응 JSON을 Git에서 제외된 `Temp/Integration20261216Private/backup`에 복사해 SHA256으로 원본과 대조했습니다. BGM의 Intro/Loop WAV 16개를 같은 격리 폴더에 추출했습니다. 파일은 제품에 등록하지 않았습니다. 기존 기술·청취 PASS를 재실행하지 않았습니다.
- 고정 234행 대본의 최종 승인 근거는 기획 인계에 있습니다. 통합 기준의 런타임 C#·Scene·Resources asset 581파일에서 최종 음성의 실제 Stage ID 리터럴은 0/234였습니다. 같은 격리 폴더의 `Chapter4_TTS_Runtime_ID_Audit.csv`에 해시와 매핑 결과를 기록했습니다. 실제로 발행되는 Runtime ID, 대사 순서 및 기존 원문 불명 590건 의미 중복 검토가 남았습니다. [기획 최신 인계](https://github.com/HappyPaul812/Project-Limitless/blob/7883c7b0/문서/00_프로젝트/팀운영/인계/PLANNING_LATEST.md) · [TTS 최신 인계](https://github.com/HappyPaul812/Project-Limitless/commit/fd594a03)
- 작업 기준의 Voice Resources에는 카탈로그 2개와 meta만 추적되어 있고 WAV는 0개입니다. 기존 제품 음원을 사용한 동시 출력을 재현하려면 12월 15일 실행본과 음원 참조를 복원해야 합니다. 신규 Chapter4 지역·전투·보스 전환, 자동재생·넘김·중복 재생 및 4채널 동시 출력·음량은 미검증입니다.
- 대표 검수 참고치는 12월 15일 실제 3인 전투에 기존 BGM·Main07 TTS·도발 SFX/VFX를 겹친 캡처입니다. 기본 믹스 peak -5.62 dBFS, 클리핑 0. 기존 테스트는 자연 진행과 Chapter4 믹스를 보증하지 않습니다. [어제 혼합 출력 근거](TTS_BGM_Integration_20261215.md) · [전투 UI·AV 검수](Battle_AV_Recovery_20261215.md)

## Chapter 4 및 리뉴얼

- Main30~39 최종 승인 음성과 런타임 대화 등록을 먼저 연결해야 합니다. 서브 6종의 앞선 배치 검증은 승계하고, 지정 조우 11종의 실제 ID와 승리 처리, 전기 상태, 펫 3종, 마도기신 보스 기믹은 승인 계약 기준으로 구현·실전 확인이 남습니다.
- 기갑토끼 v5·전류살쾡이 v2·뇌철거미 v9의 미술 승인은 승계합니다. 남은 제품 검수는 40px 필드 가독성, 타격 이벤트 및 지정 조우입니다. 융합수호체 북·동·서 및 잠금 HOLD, 방출 PARTIAL을 유지합니다. [신규 아트 담당](https://github.com/HappyPaul812/Project-Limitless/commit/9246fd5e)
- 상인·전투 UI와 상태바는 격리 기준 `491bb3fd`, `2dc97c74`, `694af6d3`, `c6fcd846`의 화면 및 승인 범위를 대조해야 합니다. 파이어 볼은 실제 동일 연출의 시전·비행·명중 대비 검수가 남았습니다. 리뉴얼 Correction10 v9는 PARTIAL10/HOLD40입니다. [리뉴얼 담당](https://github.com/HappyPaul812/Project-Limitless/commit/99f93913) · [SFX 담당](https://github.com/HappyPaul812/Project-Limitless/commit/1bcbbb5a)

이 단계는 권리 근거·격리 및 매핑 조사입니다. Unity 제품 파일 변경과 신규 생성 API 호출, 결제, 원격 Push, main 병합은 0입니다.
