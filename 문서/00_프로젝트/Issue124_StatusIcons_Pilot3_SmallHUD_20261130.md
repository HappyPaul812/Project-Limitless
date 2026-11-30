# Issue #124 상태 아이콘 v3 소형 HUD 검수 — 2026-11-30

Unity 6000.6.5f1 숨김 격리 Battle. 브랜치 codex/chapter3-integration-20261130, 승인 불씨망령 제품 커밋 3622a12aa6c5a772355646595bfbdd0d72118406. 상태 파일럿과 길 능력은 비교용 복제본에서만 표시했다.

| 항목 | 판정 | 근거 |
|---|---|---|
| 파일럿 v3 납품 | PASS | SHA256 e21cdf50a07ea572bbd442e461f90d65445923c623ca91f5e75593e7229e0129. ZIP CRC 102, Manifest 100, SHA256SUMS 101 검증. |
| 도발 v3 / 독 v2 | PASS | 실제 12px 일반·14px 한기 HUD, 밝음·어두움 각각 컬러 및 회색조. 도발 v3은 뾰족한 중심과 좌우 돌기, 독 v2는 기울어진 목과 둥근 하단으로 구분된다. 도발 v2·독 v1 대비 12px 무색 판독 HOLD 해소. 도발 2·독 3과 감전·화상, 확장 시 한기가 함께 표시되며 기존 상태명·숫자·좌표 유지. |
| 감전 | PASS | v2 납품과 바이트 동일, SHA256 ca710347c0ddddf89ae4a72fed62e01afa2ce750f273ce3445ee4c2f4bb43fa1. 감전 아트 재검수 생략. |
| 길 능력 14px | PASS · 상태명 포함 | 집중·잔향·패턴 익히기·굳건한 자리·회복탄력 모두 라벨과 함께 판독 가능. 한기가 한 슬롯을 쓰므로 두 조합으로 촬영. |
| 길 능력 12px | HOLD · 형태 / FAIL · 5종 밀집 배치 | 집중·잔향은 초점/파형이 남는다. 패턴 익히기·굳건한 자리·회복탄력의 세부가 줄고, 다섯 시험 상태를 한 줄에 넣으면 양쪽 원화 모두에서 긴 상태명과 다음 배지가 맞닿는다. 다섯 동시 사용 가능성을 입증한 게임플레이 시험은 아니며 HUD의 밀집 조합이다. 배치/기능 변경 없음. |
| 길 능력 출처 | 확인 범위 제한 | 대표가 원 Trait5 리워크를 승인했고 v3의 KEEP 5장이 납품 출처 표의 원 ZIP 엔트리명 및 납품 SHA256과 일치했다. 원 승인 ZIP 실물은 이 검수에서 확보되지 않아 두 ZIP 사이 바이트 동일성은 독립 대조하지 못했다. |
| 불씨망령 제품 연결 | PASS | 미적용 상태를 확인해 승인 시트를 불씨망령의 마법 기본 공격에만 연결. 대표 실제 Battle에서 52px, 우향, 피해 26 한 번, 화상 0과 타격 타이밍 유지. 캡처 샘플 준비 0.280초 / 비행 0.360초, 계약 0.26 / 0.35초 및 60ms 그대로. 일반 Fireball·적 깃털·마도사·사수 참조 변경 없음. 기존 방향 증거 재사용. |
| 상태 파일럿 제품 적용 | HOLD | 대표 미술 승인 대기. 과열·Save/UserData·main·#85·#131·#132 보호, 병합과 Push 없음. |

[길 능력 원화 승인](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7091428274) · [이전 12px HOLD 및 불씨망령 방향 증거](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7272777309).

실제 HUD는 런타임 슬롯에 동일 상태 모델을 주입해 촬영했으며 색상 비교판과 검사 편의를 위한 실제 캡처의 회색조 변환을 별도 저장했다. 상태 8장, 길 능력 12장, 불씨망령 제품 3장. 로컬 Temp/StatusSmallHUD1130의 Pilot_HUD_Color.png, Pilot_HUD_Gray.png, Trait_HUD_Color.png, Trait_HUD_Gray.png, Trait_14_Second_Group_Color.png, Trait_14_Second_Group_Gray.png. HUD 최종 통합 배치 종료 0. 초기 격리 검증기는 한기 포함 6개를 다섯 슬롯에 요청해 실패했으며 시험 조합을 나눠 완료했다. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
