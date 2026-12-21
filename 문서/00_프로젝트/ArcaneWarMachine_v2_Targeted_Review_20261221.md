# LIMITLESS Chapter4 마도기신 v2 — 표적 보완 검수 (2026-12-21)
## 근거 및 범위
- Codex 검수 `70fa578b`, Issue #135 https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7906070791
- v1 잔여 PARTIAL 2개만 보완: 40px 전격 조준 예고, 2페이즈 패배 자세.
- 부모 ZIP SHA256: `be5cae69e7582fa141e43cc6eaf9c6517359709b79b4472b81215e160f7752de`. 기존 PASS 25개 모션 GIF, 후보 PNG 112/116장 및 보호 원본 40개 바이트 일치; 기존 ZIP 중 비수정 파일 231개 SHA256 동일. 6개 상태 경계 프레임 일치 모두 보존. 기존 승인 몬스터 7종 파일 미변경.
## 실제 신규 작화
- Electric_Aim/01: 사격 팔을 들고 체중을 지지하는 신규 관절 자세. 조준 00, 02 및 방출 00은 원본 해시 유지. 마지막 조준/방출 첫 프레임 경계 일치.
- Electric_Aim_Warning 독립 투명 RGBA: 조준 01·02에 청색/금색 열린 표적 링 및 방향 표식. 최종 조준 상태 동안 지속, 방출 시작/취소 시 제거하는 연출 제안. 목표 고정, 피해 0, 기존 이벤트 유지. 궤적이나 공격 타격 효과 아님. 런타임 위치와 지속 여부는 실제 연동 검수.
- Phase2_Defeat/01~03: 실제 신규 3개 자세. 무릎 굽힘 → 호형 후광과 상체 전방 기울기 → 장갑 및 팔을 지면에 눕혀 완전 전투불능. 00 보존. 최종 정지 상태 유지.
- 전체 이동/단순 암전/기존 프레임의 재배치로 대체하지 않았음. 신규 원화 3파일(조준 1, 패배 3포즈 아틀라스 1, 경고 1)은 Source/Generated_V2. 본체 4장 및 독립 VFX 1장 신규.
## 실제 GIF 및 픽셀 자체 검수
- 본체 512×512 / 256PPU / 하단 좌표 normalized pivot (0.5, 0.125) / 위 기준 y448 / 10FPS 100ms 유지.
- Electric_Aim 3장 300ms, Phase2_Defeat 4장 400ms. GIF 반복은 검수 편의용; 실제 게임은 마지막 자세 홀드. 기존 방출 타격 이벤트/시간 변경 없음. 비교 GIF는 짧은 클립의 마지막 프레임을 최대 4프레임까지 홀드하여 나란히 비교.
- 실제 디코딩된 40px GIF 기준(알파>127): P2 대기 높이 23px, 최종 패배 기존 21px → 신규 11px, 붕괴 각 프레임 높이 [23, 21, 17, 11]. 512px 최종 자세 높이 267 → 145px.
- 조준 01→02 40px 알파 변화 기존 40 → 166 픽셀, 02 경고 합성으로 변화 39 픽셀(RGBA 차이 기준). 마지막 조준의 본체 자체는 PASS 경계 보호 때문에 이전과 동일; 새로운 독립 경고와 중간 자세에 가독성을 의존함.
- 비교판은 128/64/40px 전체 캔버스 축소(개별 포즈 맞춤 확대 없음). 실제 40px 가시 영역은 40px보다 작음. 40px에서 미세 판금 디테일/표적 링 디테일에 한계가 있으며 최종 제품 배치 및 미술 승인 필요. 자체 검사와 독립 승인 구분.
## 보호/납품
- Review_v2/가 이번 변경의 현행 비교판. Review_New/, Review/ 및 기존 v1 보고는 바이트 보호된 역사 자료(v2 현행 비교 아님).
- Docs/ArtAttemptLedger.tsv: 각 결함 확인 1회, 이번 2번째 제출. 동일 확정 실패 5회차 아님. 이번 결과는 독립 검수 대기.
- Docs/Manifest.tsv, MotionManifest.json, MotionSpecs.tsv, FrameQA.json, Targeted_40px_QA.json, Exact_Delta.tsv, Protected_V1_SHA256.tsv, SHA256SUMS.txt. 본체와 별도 VFX 유지.
- Unity 적용 없음. main 변경 없음. 기존 7종 수정 없음.

## ZIP 검증
- `LIMITLESS_Chapter4_ArcaneWarMachine_v2_TARGETED_REVIEW_20261221.zip`
- SHA256: `c0994a9ed5ede7ba7e5df3b87d405db4b3c3d8ce9fe0f1e97f44cdcdee5181e8`
- 261개 ZIP CRC 및 내부 SHA 검증 완료. 기존 243개 중 231개 그대로 보호.
