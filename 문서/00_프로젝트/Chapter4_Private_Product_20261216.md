# Chapter 4 비공개 제품 통합 · 2026-12-16

이 작업은 `0810ef89`에서 이어진 비공개 Unity 검수본입니다. 장기 음원 권리 확인은 출시 조건으로 유지합니다. 사용자 작업트리, 저장 데이터와 기존 승인 파일은 원래 위치에 보존했습니다.

| 단계 | 로컬 커밋 | 제품 반영 |
|---|---|---|
| 리뉴얼 및 스킬 효과음 | `118c486e` · `c8c69ddb` · `0c4c1c1a` · `6bc6817f` · `5b656e04` · `58640066` | 상인/공방 및 전투 UI, HP·MP 상태바와 선택 상세, 승인 기본 스킬 SFX |
| Chapter 4 BGM | `4deae1ea` | WAV 16개, 지역 8씬(두 실내 공용), 마도기신 안정 조우 ID 음악 매핑 |
| Chapter 4 TTS 및 공방 | `9116bc30` | 234개를 승인 대본의 33장면과 Catalog Runtime ID에 등록. Main33 A~E를 기존 조사지점에 연결 |
| 본편 연결 | `71611271` · `4680db44` | Main30 수락·화로·바이저·오르나, Main32 어머니·엘디온 재회, Chapter 4 씬의 대화 UI 초기화 |

## 검증

- 12월 16일 Unity 6000.6.5f1 배치 Play Mode에서 Catalog 234개와 화자 불일치 차단, 지역 8씬 인트로, F1 DSP 루프, 일반 전투 음악 재생, 보스 ID Intro/Loop 참조를 확인했습니다. 승인된 Chapter 4 일반 전투 전용곡이 없어 기존 공용곡을 연결했습니다.
- 기존 Story 음성은 `Assets/_Project/Audio/Voice`에서 확인했습니다. 기존 WAV 460개의 경로와 데이터는 Git 기준 변경 0, 새 234개와 SHA256 일치 0. Story 618 항목, Opening 18 항목의 AudioClip GUID와 ID 유일성을 확인했습니다. Stage/Runtime/장면/화자/SHA CSV는 로컬 검수 폴더에 보관합니다.
- Unity 패키지 해석 지연은 동일 버전 로컬 패키지를 격리 실행 중에만 참조해 우회했습니다. 원래 매니페스트와 잠금 파일을 복원합니다. Search 및 2D Tooling 편집기 자산 가져오기 예외는 기존 검수 환경에서도 확인된 증상입니다.

- 후속 배치에서 Main33 작업대와 석판의 실제 상호작용, 음성 자동 넘김, 동시 재생 소스 1개 이하, 석판 완료 이후 바이저 목표 저장을 확인했습니다. 완료된 앞선 검증은 이후 배치에서 생략했습니다.
- 1280×720, 24fps, 120프레임 검수 영상에 3인 전투의 파이어볼 실연출을 담았습니다. 대상 HP 60 → 0, VFX 52프레임, BGM·TTS·SFX·VFX 동시 출력 37프레임, 대사 수동 종료 시 음성 정지를 확인했습니다. 공방 TTS는 믹스를 관측하기 위해 검수 편성의 전투에 재생했습니다. 마도기신 ID 음악은 QA 적을 넣은 Battle 씬에서 별도로 재생했습니다.
- 로컬 영상은 `Temp/Integration20261216Private/UnityEvidenceFinal/LIMITLESS-Chapter4-Private-Audio-Mix.mp4`에 보관합니다. 대표 청취 승인과 자연 공략 플레이는 남았습니다.

## 남은 작업

- Main30 마차·도착 처리, Main31 및 Main34~39의 실제 진입·이벤트, Main33까지 자연 진행과 기존 서브 6종의 지정전투가 남았습니다. 새 대사 데이터에는 승인 발화가 들어 있습니다. 각 장면 진입은 구현된 Main30·32·33의 범위까지입니다.
- 지정 조우 11종, 신규 전기 상태·해제, 펫 3종, 마도기신 패턴은 미완료입니다. 기존 승인 기획과 후보 수치가 혼재하므로 최신 기획 승인과 몬스터별 승인 원화 범위에 따라 연결합니다. 실제 마도기신 전투 검증 전까지 보스 음악은 ID 매핑 단계로 기록합니다.
- 미승인 아트, 신규 생성 API, 결제, main 병합 및 원격 Push는 0입니다. 상태는 LOCAL_COMMITTED / REMOTE_NOT_PUSHED입니다.


검수 영상 SHA256 EA89EAE6BEAD7F184D34A0A7F884BE28000C974DD04F0F7636190EA6A70B09. Unity 원시 출력 48kHz stereo의 피크 -1.09 dBFS, RMS -16.35 dBFS, 클리핑 샘플 0. 로그는 UnityAudioAuditOffline.log, UnityAudioAuditV2.log, UnityAudioAuditFinal.log입니다.
