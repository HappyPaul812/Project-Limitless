# LIMITLESS / Chapter4 융합수호체 v4 표적 보완 (2026-12-18)

상태: TARGETED_REVIEW / 대표·Codex 재검수 후보 / Unity 미적용 / main 변경 없음

## 기준과 범위

- Codex 검수 `55166e071ecbfa8a49b67a5001feebe10bb940b0`는 LOCAL_COMMITTED / REMOTE_NOT_PUSHED로 GitHub commit API에서 조회되지 않음. 대신 동일 SHA 및 명시된 검수 사항을 Issue #135 원격 보고에서 확인: https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7761006647
- 입력: `LIMITLESS_Chapter4_FusionGuardian_v3_TARGETED_REVIEW_20261216.zip`
- 입력 ZIP SHA256: `2f25baefdbe9caab1d448d6445a7f4ce3b1f6b08c8f203b358ce038a9bf75590` (보고 일치)
- 이번 납품은 남은 Chapter4 몬스터 5종 중 1번(융합수호체)에만 한정. 검수 후 마력감시기 → 태엽전투병 → 동력파괴자 → 마도기신(2페이즈·과부하·핵 노출 전용 모션) 순서로 별도 제작·납품. 타 몬스터 승인 원본 변경 없음.

## 변경 내역

| 대상 | 변경 수 | 보완 |
|---|---:|---|
| Move_North 00–03 | 4 | 신규 관절 보행: 좌측 발 지지, 반대 발 들림, 교대 지지 및 통과. 핵/장갑/후방 실루엣 공식 참조. |
| Move_East 00–03 | 4 | 신규 관절 보행: 앞팔 지지/들림, 뒤쪽 지지와 굴곡, 보폭 변화. |
| Move_West 00–03 | 4 | 동향 신규 보행을 대칭 파생. |
| Armor_Lock 00–03 | 4 | 00–02 공식 원본 색/형태 참조 신규 관절·장갑 자세. 03은 보호된 Armor_Smash/00.png를 그대로 사용해 강타 시작 경계 동일. |
| Current_Discharge 02–04 | 3 | 공식 01·05 자세 참고 신규 중간 동작; 03 몸체 신전 피크, 04 수렴. 기존 VFX를 단일 레이어로 합성하며 변경하지 않음. |

실제 변경 본체 PNG 19장: 새 투명 작화 직접 분리 14장, 서향 대칭 파생 4장, 강타 시작 원본 참조 1장. 변경 GIF 5종. VFX 변경 0개. 독립 신규 투명 원화 시트 2종에 출처 보존(`Sources_New/FusionGuardian_v4_Walk_Atlas.png`, `FusionGuardian_v4_Attack_Atlas.png`). 기존 전체 포즈 이동·순서 재배치·혼합 합성을 보행으로 대체하지 않았음. 생성형 이미지 도구로 공식 Idle/Move_South 및 Smash/Discharge 원본 직접 참조, 신체 및 무게 이동 자세 별개 작화 후 동일 시트 공통 비율(걷기 0.85, 공격 0.88)로 투명 분리·정렬. 별개 프레임별 스케일 변환 없음.

## 보호와 실제 데이터 검수

- v4 보호 원본 28/28 SHA256 일치(기존 몬스터 8종 보호 원장 기준).
- v3 대비 비대상 원본·후보·VFX·GIF 74/74 SHA256 일치(보호 28개 포함).
- Current_Charge, Idle, Move_South, Armor_Smash, Hit, Defeat 전체 PNG/GIF와 모든 기존 VFX 파일 보호.
- Discharge 00/01/05 PNG 보호, 새 GIF의 해당 세 프레임 디코딩 가시 픽셀 차이 0.
- 본체 512×512 RGBA, Pivot (0.5,0.125), PPU 256(기존 제안), 지면 기준 캔버스 y=448, 대상 프레임별 100ms/10FPS.
- 대상 PNG 19장 알파 주요 연결요소 1개 확인. 실제 GIF 5종(4/4/4/4/6 프레임) 및 배율 검수 GIF 21종 모두 디코딩 프레임 수와 100ms 일치.
- 타격 피크 03(300ms)는 기존 제안 유지, 기획/Unity 적용·런타임 판정 없음.

## 40px 지지발 검증

512px 고정 캔버스 축소. 각 프레임 별도 크기 재조정 금지. 실제 40px GIF를 디코딩하여 관찰; 4배 nearest-neighbor 확대는 원픽셀 확인용으로만 별도 제공.
- 북향 00/02에서 좌/우 절반의 최하단 유효 알파 y값 (34,29) → (29,34): 교대 시 5픽셀 차이. 01/03은 통과 자세.
- 동향 00/02: (33,34) → (34,32), 서향 (34,33) → (32,34). 좌우 절반 값은 지지발 후보의 하단 윤곽 지표이며 실제 물리 접지 판정은 아님.
- 최대 평행이동 후에도 인접 프레임 실루엣 IoU 북 0.8055–0.8610, 동/서 0.7899–0.8704. 단순 전체 이미지 이동으로 동일하지 않음.
- 실제 40px GIF의 인접 프레임 유효 색/알파 차이 픽셀 수: 북 174–265, 동/서 165–242(최대 채널차 >35, 어느 한쪽 alpha >96). 변화량을 나타내며 PASS 자체는 아님.
- 북향 교대가 40px에서 이전보다 명확. 동/서 이동은 들린 앞팔과 지지 자세가 변하나 40px의 멀리 있는 다리/개별 발가락의 세부 판독은 제한적. 제품상 실제 시인성은 대표·Codex 재검수 사항.

## 공격 연속성

실루엣 IoU(동일 캔버스, alpha>127, 높을수록 겹침 증가), RGB MAE(공유 불투명 영역, 낮을수록 색·디테일 차이 감소). 수치 자체를 미술 승인으로 간주하지 않음.

| 경계 | v3 IoU / RGB MAE | v4 IoU / RGB MAE |
|---|---:|---:|
| Lock02→03 | .831 / 51.05 | .863 / 41.78 |
| Lock03→Smash00 | .800 / 50.66 | **1.000 / 0.00** |
| Discharge01→02 | .865 / 40.27 | .885 / 40.44 |
| Discharge02→03 | .667 / 61.83 | .867 / 46.21 |
| Discharge03→04 | .689 / 56.48 | .863 / 49.89 |
| Discharge04→05 | .792 / 53.94 | .929 / 28.13 |

Lock03→Smash00은 바이트 동일, 의도적 경계 동일 포즈(기존 각 클립의 100ms 유지). Discharge01→02 RGB MAE는 0.17 증가, 나머지는 개선. 신규 원화가 원본에 더 가까운 회청색/금장 톤으로 개선되었지만 공식 방향 원본이 없는 부분의 재해석과 미세한 질감 차이가 남아 있음. 실제 게임 시인성 및 전격 타격 판정은 Unity를 적용하지 않고 확인할 수 없으므로 최종 PASS 확정하지 않음.

## 패키지

- Candidate_Motions/ 독립 PNG, GIF_Review/ 실제 GIF, VFX/ 기존 독립 효과.
- Review_V4/Official_Comparison.png, V3_vs_V4_Comparison.png, Attack_Continuity.png, Actual_GIF_128_64_40.png, 40px_Foot_Phase_Detail.png 및 GIF_Scale/ 21종.
- Docs/Manifest.json, Motion_Spec.json, Frame_QA.json, Preserved.tsv, SHA256SUMS.txt.
- Review_New/ 및 Review_V3/는 이전 검수 역사 자료. 신규 검수 대상은 Review_V4/.
- `LIMITLESS_Chapter4_FusionGuardian_v4_TARGETED_REVIEW_20261218.zip`

## 검수 ZIP 해시

- SHA256: `ea9ebb0c3ca1a1eb4d3378d74ba79075ff1b9366872d5fd601d8959e54ccc82b`
- CRC 178/178, SHA256 목록 177/177 검증 완료.
