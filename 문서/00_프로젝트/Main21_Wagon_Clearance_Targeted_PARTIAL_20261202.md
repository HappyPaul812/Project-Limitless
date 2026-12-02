# Main21 마차 후방 좌석 국소 보완 — 2026-12-02

사용자 전달 Codex c5e1621e 기준: 128px/WU·430px 표시·차체/말 크기 유지. 후방 일반석 2개 안쪽 끝만 국소 수정, East +56 / West +65px 및 연속 유효 폭 ≥154px, 실제 개구부 ≥172px, 램프 하단 약200px 유지, 고정점 가로 중심 -90/+85px 간격175px. 말2/휠체어2/일반석4/별도 운전석 및 기존 승인 자산 보호.

- 원격 c5e1621e 조회 422. 전달 치수 계약은 확인했으나 실제 최신 로컬 블록아웃/경첩·문턱·고정점 좌표 및 수직 프로파일 미확보.
- 기존 전개 East/West 원화의 후방 좌석 국소 편집 후보 확보. East 명목 좌표 간격156px(+58, 전달 기존98 기준), West158px(+69, 전달 기존89 기준). 기준보다 명목 +2/+4px 여유, 연속 유효 통로·충돌 검증 아님. 1254×1254 RGBA, 전체 알파 및 각 좌석 ROI 외부 픽셀 동일. East 변경13649px, West24400px. 기존 4방향 주행 후보 및 원본 별도 보존, 외형 전체 확대/재제작 없음.
- East 후보 SHA256 40ce670dc9bd9281113ff5695d1e4d5e515dc1ff380dbaf9068ebb89c6ec4b1f, West 90ce00d994b914509085fac181c96b30c3397cf07a91ea4612b6128cf4a47f9f.
- 램프 및 고정점 원화 편집0. 실제 고정점 이동 시 기존 수납함/침구 간섭 가능성, 입구의 개방 구조 및 경첩·문턱·손잡이 제외 치수 불확실. 계약 치수 154/172/175/약200px과 수직 프로파일(높이/수평거리/경사 미측정)은 검수도에 별도 표시. 실제 175px 적용 완료 또는 램프 실측 PASS 아님. 전체 통행 검증 HOLD.
- ZIP LIMITLESS_Main21_Wagon_Clearance_Targeted_PARTIAL_REVIEW_20261202.zip, 17727232 bytes, 21 entries, SHA256 a5fdd28d9d0df114f483c1ef82dcbb00429385e7b213d967c734296474e8e85c, CRC21/21 및 SUMS20/20 PASS. 430px 공통 캔버스 비교, 원화 좌표 비교판, 계약 치수 검수도, Manifest 및 SHA 목록.
- **PARTIAL_ART_CANDIDATE / USER_ART_REVIEW_PENDING / RAMP_AND_ANCHOR_HOLD / UNITY_NOT_APPLIED**. Unity/Scene/Save/main 변경0, Codex 호출0. 본편 적용 금지. 후속은 c5e1621e 실제 치수 블록아웃과 원화 좌표를 대조해 남은 고정점/경첩 국소 보완만 결정.
