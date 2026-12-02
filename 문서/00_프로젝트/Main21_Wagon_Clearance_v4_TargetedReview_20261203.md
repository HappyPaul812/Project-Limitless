# Main21 마차 Clearance v4 최종 보완 후보 — 요청 파일 날짜 2026-12-03

사용자 전달 v3 고정점175px PASS/West 승하차 FAIL 기준. [확인 가능한 Codex #130 v2 결과](https://github.com/HappyPaul812/Project-Limitless/issues/130#issuecomment-7346009599) 대조. 최신 v3 실제 충돌 좌표·콜라이더 및 상세 로그는 원격/인계에서 미확보. 정확한 Codex 실패 원인은 단정하지 않는다.

- v3 West PNG 기반 후방 일반석 두 개만 벽/램프쪽으로 국소 축소. 원본 ROI [878,454,986,538), [879,693,986,780) → 좌석 후보 [908,454,986,522), [908,710,986,780). 원본 바닥 텍스처 및 좌석 프레임 재사용. 수동 추적 좌석 간격155→188px, 기존 통로154/개구부178px 축소 없음. 18,363픽셀 변경, ROI 외0, 전체 alpha 동일. 고정점/휠체어 영역 픽셀 동일, 기존175px 유지. East 원본 SHA 동일, Keep9개 동일. 128px/WU·430px·말2·휠체어2·일반석4·운전석 별도 유지. West SHA256 5f3a9e75eeb510ab0e2d9ff344a06595a3715469640cfa77fd7b3a5e828817c9.
- 자체 오프라인 모델: 실제 원화에서 수동 추적한 보수적 사각형 장애물/바닥 경계, 1.00WU 원형 충돌 반경64px, 고정된 휠체어/레일 외접 사각형 포함, 빈 고정 레일은 평탄하다고 가정. 동일 모델에서 v3 첫 탑승2/2 연결, 두 번째0/2 연결 → v4 첫2/2·두 번째2/2 연결. 두 번째 경로 최소 장애물 거리67/73px, 역순 하차는 동일 정적 모델의 역경로 성립. 실제 회전 애니메이션·Codex 원래 측벽/충돌모델은 미검증. 자체 병목 재현은 실제 실패 원인 확정 아님.
- 양방향 실제 PNG 중심선 투영 수평 픽셀 길이 East125/West127. 실제 3D 수평거리/높이/경사/문턱 단차 근거 없음. 정사영 1:1 및 저상 바닥 가정 시 1:12 조건부 제안은 높이10.42/10.58px, 8.33%/4.76도, 문턱0px 목표. 실제 측정값 또는 승인된 제품 구조 아님. East/West 램프 원화 변경0.
- ZIP LIMITLESS_Main21_Wagon_Clearance_v4_TARGETED_REVIEW_20261203.zip, 16,532,087 bytes, SHA256 4c681d199a71171786b9274ad0c89727888388c32ee7534a6d6c57a41bf7a507, CRC19/19 및 SUMS18/18 PASS. 원화/원본/Keep/430px 및 실제 원화 경로 비교/램프 투영과 조건부 단면/QA JSON/Manifest/SHA256.
- **PARTIAL / OFFLINE_APPROXIMATE_MODEL_PASS / CODEX_RECHECK_PENDING / PHYSICAL_RAMP_HOLD / UNITY_NOT_APPLIED**. 제품·Unity·Scene·Save·main 변경0. 사용자 지시에 따라 ZIP 제출 후 작업 중지.