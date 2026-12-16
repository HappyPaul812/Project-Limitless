# LIMITLESS / Chapter4 융합수호체 v3 표적 보완 (2026-12-16)

- 상태: TARGETED_REVIEW / 미술 검수 후보 / Unity 미적용 / main 변경 금지
- Codex 검수: `7356325db5d84cb4a8863dc761ee54b5f58887e3`
- Issue #135: https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7729665884
- 기준본: `LIMITLESS_Chapter4_FusionGuardian_v2_TARGETED_REVIEW_20261215.zip`
- 기준 ZIP SHA256: `42c8f6623f8abe031b83ecfb475044a01f7169064d90ed1c43e3506386912d79`

## 제작 및 수정 범위

| 모션 | 변경 | 작화·검수 근거 |
|---|---:|---|
| Move_North | 00–03 (4) | 공식 남향/대기 참조 후 등쪽 반원형 핵, 쌍 장갑, 앞·뒤 다리 분절을 직접 신규 작화. 좌/우 후방 지지 자세와 발바닥 노출을 교대. |
| Move_East | 00–03 (4) | 공식 대기/강타 참조. 우향 투영에서 앞팔·후방 다리가 각각 전진/들림/지지 자세를 변경. |
| Move_West | 00–03 (4) | 새 동향 관절 보행을 좌우 대칭 구조에 맞춰 반전 파생. 기존 v2 포즈는 사용하지 않음. |
| Armor_Lock | 00–03 (4) | 동일 신규 원화 시트에서 방어 자세의 장갑·팔꿈치 굴곡 및 복귀 자세를 작화. 02→03에서 v2의 이중 노출/합성 외형 제거. 기존 강타00은 보호. |
| Current_Discharge | 02–04 (3) | 몸체 자체를 신규 작화, 03 상체/앞팔 신전 및 방출 피크, 04 자세 복귀. 방출 전격 3장은 독립 VFX 레이어로 제작. |

19개 독립 본체 PNG 교체, 3개 독립 VFX PNG 교체, 5개 대상 GIF만 재인코딩. 기존 v2 파일 경로 및 SHA 대조로 집계함. 신규 생성 원화 시트는 `Sources_New/FusionGuardian_v3_Original_Redraw_Atlas.png`에 보존. 공식 원본 3장(Idle 00, Move_South 00, Attack_Reference 00)을 직접 참조해 신규 그린 시트이며, 전체 이미지 이동, 기존 포즈 재배열, 다른 외형 혼합 합성으로 보행을 대체하지 않았음. 동일 행의 고정 비율로 투명 분리/정렬했으며, 좌향은 신규 우향의 대칭 파생임. 원본과 동일한 512×512 RGBA, PPU 256(기존 제안값), Pivot (0.5, 0.125), 화면상 바닥 y=448, 프레임별 100ms(10FPS).

## 보호 검수

- v4 보호 원본 28/28 SHA256 일치.
- v2와 비교한 기존 원본·후보·VFX·GIF 등 비대상 payload 71개 SHA256 일치(28개 원본 포함).
- 축적 Current_Charge, 대기, 남향 이동, 강타, 피격, 쓰러짐의 PNG/GIF는 변경하지 않음.
- 방출 00·01·05 PNG 및 해당 VFX는 byte-identical. 방출 GIF 00·01·05는 디코딩 후 불투명/투명 가시 픽셀 차이 0.
- 다른 승인 몬스터(기갑토끼 v5 / 전류살쾡이 v2 / 뇌철거미 v9)는 패키지에 포함하지 않고 변경하지 않음.
- 기존 Review_New는 v2의 역사적 비교 자료임. 신규 검수는 Review_V3만 사용.

## 실제 GIF / 축소 검증

5개 대상 GIF의 실 디코딩 프레임 수 4/4/4/4/6, 모두 정확히 100ms. 128/64/40px 비교판 및 동시 재생 GIF는 디코딩된 GIF를 512px 고정 캔버스 기준으로 축소했으며 프레임별 개별 확대 없음. 40px 비교는 Unity 실행 검수가 아닌 실제 픽셀 배율 오프라인 모사.
- 이동 프레임 인접 쌍의 **최적 전체 평행이동 후에도** 실루엣 IoU: 북 0.869–0.926, 동/서 0.784–0.896. 전체 이미지 평행이동만으로 같은 실루엣이 되지 않음.
- 40px RGBA에서 인접 프레임의 유효 픽셀 색/알파 차이(최대 채널차 >35, 어느 한쪽 alpha >96): 북 92–199px, 동/서 188–311px. 이는 변별량을 보여주는 수치이며 사용자 시인성의 합격 판정 자체는 아님.
- 신규 본체 19장 모두 주요 알파 연결요소 1개(5픽셀 초과), 접지 기준선 y=448.
- Lock 02→03 동일 모델로 연결. 기존 강타 00과 별도 비교 제공.
- 방출 02/03/04 신규 본체 셋 + 분리 전격 효과 1회 합성, 타격 피크 03 (300ms, 기획/런타임 검수 필요). 05 복귀 보존. VFX 00/01은 보호하되 v3 리뷰에서는 기존 v2 GIF와 동일하게 유지.
- 축적 PASS 원본에 효과가 포함되어 있으므로 런타임에서 분리 효과 이중 합성 금지.

## 남은 검수 사항 / 제한

공식 원화의 구조에 가까워졌으나 신규 작화는 공식 원본보다 보라색 계열이 조금 강하고 표면 디테일이 부드럽다. 공식 방향 원본 전체가 존재하지 않아 신규 북향 및 좌우 외형은 공식 대기/남향/강타를 기반으로 해석한 후보이다. 128/64px에서 관절 및 지지발 변화가 뚜렷하고, 40px에서 자세 변화/방출 피크는 구별되지만 발가락 및 특정 지지발의 세부 판단은 제한된다. 40px 식별성과 프레임 간 몸체 체적/색감 연속성은 Codex 및 대표의 실제 재생 검수 필요. Unity 게임 적용 및 런타임 판정은 시행하지 않았으며 PASS/미술 승인 확정은 하지 않는다.

## 납품 구성

- `Candidate_Motions/` 독립 PNG, `GIF_Review/` 11개 실제 애니메이션.
- `VFX/Current_Discharge/` 분리 효과 PNG.
- `Review_V3/Official_Comparison.png`, `V2_vs_V3_Comparison.png`, `Attack_Comparison.png`, `Actual_GIF_128_64_40.png`, `GIF_Scale/` (실제 크기 단독 GIF 15개 / v2-v3 동시 GIF 5개).
- `Docs/Manifest.json`, `Docs/Motion_Spec.json`, `Docs/Frame_QA.json`, `Docs/Preserved.tsv`, `Docs/SHA256SUMS.txt`.
- `LIMITLESS_Chapter4_FusionGuardian_v3_TARGETED_REVIEW_20261216.zip`

## 납품 검증

- ZIP SHA256: `2f25baefdbe9caab1d448d6445a7f4ce3b1f6b08c8f203b358ce038a9bf75590`
- CRC 149/149, SHA256 148/148 검증 완료.
