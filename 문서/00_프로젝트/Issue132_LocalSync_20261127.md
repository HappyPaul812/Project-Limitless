# Issue #132 · 원본 로컬 동기화 HOLD 해소 · 2026-11-27

**PASS.** 원본 local main `65cceb2d6c3283d18abec6e27d8a6f1296411f17` → `dcc0a90ff037480a11f89a4ac73f08b3baceb864`. 격리 설정 후보 `ee59a869bb9d6a89c8b17ff56f639ed6622b686f`. 통합 제품 `6d232addede55d249f7ea1856c89f19db462aa5b`와 [기존 복구본](https://github.com/HappyPaul812/Project-Limitless/tree/backup/2026-11-27-safe-checkpoint) SHA `451277700a96c7a10447ed321a8b9f791e24f850` 보존.

- 원본 manifest와 lock을 그대로 사용했습니다. Resolve 후 원본과 바이트 일치를 확인했습니다. AI Inference 2.6.1, App UI 2.2.4, #85의 Animation 16.0.1·PSD Importer 15.0.1·2D Tooling 4.0.1이 함께 등록됐습니다.
- 원본 App UI 설정 GUID를 유지했습니다. Unity에서 Settings 에셋이 실제 Inference 패키지 경로로 해석되고 BuildSettings에 바인딩됐습니다. 기존 씬 26개와 F3·F4, 총 28개의 경로·GUID가 일치했습니다. F3·F4는 활성 등록입니다.
- Unity 6000.6.5f1 격리 Resolve·컴파일·등록 확인, 종료 0. 기존 PASS 전수 및 본편 플레이 반복 없음. [배치 로그](../../Evidence/Issue132_LocalSync_20261127/unity-summary.txt)
- 원본 백업 ZIP과 853개 경로를 적용 전에 대조했습니다. 원본의 겹침 8개 경로를 보존 커밋 `b000689d7c7fc781d989565d7ca2a194dd180cf9`에 담고 임시 인덱스로 fast-forward를 먼저 모의했습니다. 이 가운데 manifest·lock 및 줄바꿈만 달랐던 기존 투사체 meta 5개는 바이트를 유지했습니다. 변경 대상 BuildSettings는 사용자 App UI 설정과 기존 씬을 유지한 채 F3·F4만 추가했습니다. 원본 852개 경로 바이트 그대로, 나머지 기존 수정·미추적 상태 845건 유지, staged 변경 없음. [로컬 동기화 로그](../../Evidence/Issue132_LocalSync_20261127/local-fast-forward.txt)
- 강제 reset·clean·자동 stash·Push 없이 완료했습니다. 원격 main과 복구 ref 및 Save/UserData 보호. Main27·아트·TTS 변경 없음. 사후 보고 커밋은 격리 브랜치에 기록합니다.

## 최종 원격 복구 PASS

원격 `backup/2026-11-27-final-sync` SHA `e8aa097415bda2a0727ee701b2cffb837a1ddbaa`. 로컬 main `dcc0a90ff037480a11f89a4ac73f08b3baceb864`의 트리와 일치하며 직전 검증 복구본을 부모로 사용합니다. 독립 저장소 GitHub fetch·전체 checkout·git fsck, 차이 파일 SHA256 7/7 및 씬 GUID 28/28 통과. 원격 main과 기존 복구 ref 유지, 원본 수정·미추적 845경로 바이트 및 상태 그대로. Unity 재실행 없음. [원격 복구 브랜치](https://github.com/HappyPaul812/Project-Limitless/tree/backup/2026-11-27-final-sync) · [검증 결과](../../Evidence/Issue132_LocalSync_20261127/final-recovery.txt)
