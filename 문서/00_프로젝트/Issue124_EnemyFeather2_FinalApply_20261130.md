# Issue #124 · 적 깃털 최종 방향 확인 및 적용

제품 `b0c54d8fbc2a3ff84c4d4a0a8eaf8a80975c3968` · `codex/chapter3-integration-20261130`.

기존 [실제 Battle 검수](Issue124_EnemyFeather2_Review_20261130.md)의 정상 배치 및 확대·연속 화면을 다시 확인했습니다. 두 후보 모두 왼쪽 적군에서 오른쪽 아군으로 진행하며 선단은 오른쪽, 불꽃·서리 잔상은 왼쪽입니다. 좌상향·우하향의 실제 이동 방향과 선단 및 뒤쪽 잔상이 일치했습니다. 기존 비교판에서 승인 조건을 충족해 방향 보정 및 추가 승인 없이 적용했습니다.

승인 ZIP SHA256 `eb66dc17b5d4dfc3d6ae920e046f37fabb103908f8f3fc59bee7813786d30622`. 납품 시트 두 장을 같은 SHA256으로 연결했습니다. 열풍매의 기본·불꽃 깃털·잿바람 급습과 올빼미 기본·Main24 첫 서리 깃털이 각 전용 외형을 사용합니다. 적 MonsterId 두 개에만 적용했고, 기존 GoldenArrow와 사수 화살은 보존했습니다.

Unity 6000.6.5f1 실제 제품 경로에서 정상 배치 2건만 추가 확인했습니다. Field04 불꽃 깃털은 피해 26 및 화상 2회, Main24 첫 서리 깃털은 피해 27 및 한기 2회로 기존 동일 배치와 같았습니다. 둘 다 비행 중 피해 0회, 도착 피해 1회. 52×52 UI, 80ms 간격, 준비 0.20초와 비행 0.35초의 기존 설정 유지. 화면과 로그는 `Temp/EnemyFeatherFinal1130/`의 1280×720 원본 및 Product_normal_battle.png. 검수 종료 0, #85 Editor Search 예외 재현.

기존 후보 20개 배치 전수 반복 없음. 피해·상태·타이밍·사수·Save/UserData 보호. main 병합 및 Push 없음. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
