# Main21 마차 국소 수정 v2 — 2026-12-02
대표 지시: Codex a1720c34 기준 미반영 세 항목. 원격 SHA 조회 422, 전달 계약 기준. 이전 PARTIAL PNG를 원본으로 확보.
- 실제 East/West 1254×1254 RGBA 국소 편집. 후방 통로 적재물 제거·재배치, 천막 입구 및 중앙 경첩 그림 제거/바닥 연속화, 평면 바닥 밴드154px 및 개구부 보수적178px. 이는 실제 수정된 PNG상의 평면 치수이며 충돌·수직 문턱·경사 실측은 아님.
- 휠체어/고정구 묶음 실제 평행 이동 East -34/+22px, West -29/+24px, 기존 앞뒤 위치 유지. 황색 고정점 픽셀 중심 반올림 좌표 East 537/712, West 535/710, 간격175px. QA JSON에 이동 전후 실제 centroid. 간섭 적재물 일부 제거, 원본 보존.
- East SHA256 974c65e23794b6a97a418eab9aab39f9c8015b5f6d97e4ff4a7d8dfdda67919a, West 0bc975f66368130d911bf00741b70599953594f9f0dae42e8be00009b8898b50. 전체 alpha 동일, 선언 ROI 외 변경0. 말2/휠체어2/일반석4/운전석 별도 유지. 128px/WU 및 430px 계약 보존. 주행4방향 원본 KEEP. 새 생성 시안 미채택.
- ZIP LIMITLESS_Main21_Wagon_Clearance_v2_TARGETED_REVIEW_20261202.zip, 18893645 bytes, SHA256 db6ddcc0c376e42a635549b30eae50f40be39dbeb118875c91e0581f2aa527a4, CRC22/22, SUMS21/21. 실제 수정 PNG/430px 비교/평면 치수 실측 비교/Manifest/QA JSON.
- **LOCAL_ART_CANDIDATE / PLAN_PIXEL_EDIT_COMPLETE / PHYSICAL_GEOMETRY_HOLD / UNITY_NOT_APPLIED**. 문턱 높이·실제 램프 기울기·통행·기존 PASS 검수 좌표 미확보, 최종 PASS 아님. 바닥/천막 접합 및 레일 끝 미술 검토 필요. Unity/Scene/Save/main 변경0.