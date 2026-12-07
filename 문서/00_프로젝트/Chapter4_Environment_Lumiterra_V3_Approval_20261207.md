# Chapter4 환경 진행 및 루미테라 v3 최종 승인

2026-12-07 바울 대표가 루미테라 외부 환경 v3를 최종 미술 승인했습니다. 빛과 마법공학 도시의 정체성 보강을 수용했으며, 기존 통행·회전의 PASS 판정을 유지합니다.

| 환경 | 제작 상태 | Unity 맵 적용 |
| --- | --- | --- |
| F1 | 완료 · [제작 검수 PASS](F1_Environment_V2_Final_QA_20261207.md) | 보류 |
| F2 마력 수로 | 완료 · [제작 검수 PASS](F2_Environment_CommonDialogue_V2_Review_20261207.md) | 보류 |
| 루미테라 외부 | 완료 · v3 최종 미술 승인 | 보류 |
| 루미테라 실내 | 완료 · [제작 최종 PASS](Chapter4_Lumiterra_Interior_Final_QA_20261207.md) | 별도 |
| F3 마도 산업지대 | 다음 환경 제작 | 별도 |

## 루미테라 승인본

- 원본 보관 위치는 `F:/Downloads/LIMITLESS_Chapter4_Lumiterra_Environment_v3_TARGETED_REVIEW_20261207.zip`입니다. 파일 SHA256 `9c4e3a59e5f5601b59d07b136399ebd1cb460d4ecb879e3c67ab95c6b393874a`가 검수본과 일치합니다. 이 해시의 원본을 승인 환경 버전으로 등록합니다.
- 128 PPU 기준 본선 최소 유효폭 384px, 1.5 WU 연속 통행 및 2.5 WU 회전 PASS를 인계합니다. 근거는 로컬 검수 `5ee7afe6`와 [Issue #135 검수 기록](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7470220615)에 있습니다.
- 원본 승인 ZIP은 보존했습니다. 별도 정정본에서 Manifest의 자기 참조 항목 1건을 제거하고 SHA256SUMS의 Manifest 해시만 갱신했습니다. CRC 112개, Manifest 110개, SHA256SUMS 111개 검증 통과. PNG 98개와 나머지 모든 ZIP 멤버의 바이트 일치 확인.
- 이번 작업은 기록과 Manifest 정정입니다. 실내 환경 제작의 후속 검수는 위 표를 참고하고, NPC·몬스터 제작, 실내 입장 방식, Unity 맵 적용은 별도입니다. 폴의 집과 엘디온 공방은 핵심 스토리 공간의 실내 후보입니다. 나머지 서비스 NPC는 기존 시설 앞 야외 배치를 우선 검토합니다. 시설별 실제 출입 방식은 개별 설계 시 결정합니다.

## 루미테라 실내와 F3 진행 순서

- [최신 기획 f12bad3b0](https://github.com/HappyPaul812/Project-Limitless/commit/f12bad3b0aa5376181088ab4cab28139b90dbe6f)에 따라 F1 → F2 → 루미테라 외부 → 루미테라 실내 → F3 → B1 → B2 순서로 진행합니다. 폴의 집과 엘디온 공방이 우선 실내 후보이며, F3 환경 제작은 루미테라 실내 환경 완료 이후 착수합니다.
- F1·F2·루미테라 승인 원화를 읽기 전용 기준으로 삼습니다. 재사용 항목은 원본 경로·버전·해시를 명세에 남깁니다. 신규 원화와 재사용 원화를 독립 파일로 구분합니다.
- 128 PPU 조립판에서 F3 기획이 지정한 주동선·시설 접근을 검토하고, 1.5 WU 연속 통행과 2.5 WU 회전 공간을 실측합니다. F3 배치·지명·연결부는 해당 맵 기획을 따릅니다.
- Unity 6000.6.5f1 기준을 유지했습니다. 승인 원본, 제품 코드·씬, 개인 Save/UserData, Discord 및 #85 HOLD는 건드리지 않았습니다.

## Manifest 정정본

- 경로 `F:/study/codex/Project-Limitless/Temp/LumiterraV3SkillList20261207/LIMITLESS_Chapter4_Lumiterra_Environment_v3_MANIFEST_CORRECTED_20261207.zip`
- ZIP SHA256 `d3f2fd8926d533ff9bbca59d8ee2710e34253b13b912eb1021b4497c710cbe8a`
- Manifest SHA256 `efc377d8fccab5ac30fe4b09e852f4721d3d0cd6431b96bf74c4748cd98bb11f`
- 이전 승인 인계 `e1bdf382`의 외부 환경 미술 승인은 유지하며, 제작 순서는 이 기록으로 정정합니다.