# Chapter4 개발용 BGM 연결 검증

기준 통합 후보 `2206f758`. 이전 비공개 적용 `4deae1ea`의 승인 음원·GUID·지역 매핑을 가져왔고 현재 제품의 마도기신 조우 ID `ch4_arcane_deity`에 연결했습니다. 로컬 승인 ZIP `LIMITLESS_Chapter4_BGM_COMPLETE_FinalMasters_20261215.zip`의 CRC 및 카드 8곡의 Intro·Loop WAV 16개 SHA-256이 제품 파일과 모두 일치했습니다.

| 씬 또는 조우 | 곡 |
|---|---|
| F1 빛의 가로수길 | Morning At The City Gates |
| F2 마력 수로 | Currents of Lumitera |
| 루미테라 도시 | Courtyard of the Living Light |
| 폴의 집·엘디온 공방 | The Spare Key |
| F3 마도 산업지대 | Where the Brass Turns |
| B1 지하 마력 공급로 | Beneath the Sunless Arch |
| B2 중앙 동력실 | Warden of the Chamber |
| 마도기신 보스전 | The Guardian’s Weight |

Chapter4 일반전은 승인된 전용곡이 없으므로 이전 비공개 검증과 같은 기존 공용곡을 사용합니다. Chapter1~3 곡과 기존 맵·전투 매핑은 보호했습니다. 전 챕터 상업 출시 권리 HOLD, `COMMERCIAL_USE_EXPLICIT_LICENSE_PENDING`를 유지합니다. 이 브랜치는 개발용 검토 범위이며 상업 배포 빌드는 권리 확인 전 보류입니다. [권리 정본](https://github.com/HappyPaul812/Project-Limitless/commit/c1d3be00).

## 실재생 검증

제품 20ad414e. Unity 6000.6.5f1 격리 Play Mode에서 Intro→Loop와 각 곡의 실제 반복 경계 출력 8/8 확인. 반복은 각 Intro의 정상 재생이 끝난 뒤 Loop 종료 직전으로 이동해서 확인했습니다. 폴의 집→공방은 동일 예약을 유지했습니다. 믹서 BGM 80%(-1.94dB), Voice·SFX 0%, 페이드 후 소스 게인 1.00, 표본 믹스 피크 최대 약 0.695(-3.16dBFS).

B1 실제 일반전에서 공용곡 Steel and Sunlight 출력, 실제 도망 버튼 후 B1 Intro 복원. B2 마도기신 실제 전투에서 전용 Intro/Loop 출력, 기존 BattleSceneFlow.ReturnToField 경계에서 B2 Intro 복원. 보스 승리 플레이는 검증 범위 밖입니다. 기존 PASS·Chapter1~3 재생·전체 완주는 반복하지 않았습니다. 검증 로그 및 SHA-256은 로컬 Chapter4BgmEvidence 폴더에 있습니다. 대표 확인 전 원격 Push와 main 병합 없음.
