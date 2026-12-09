# 2026-12-09 플레이어 전투 모션 PILOT5 — 원본 확인 / 제작 HOLD

기획 인계 [104a5edd](https://github.com/HappyPaul812/Project-Limitless/commit/104a5edd21fa151a3e275f8675b8d29d31a0eebb) 확인. 대표 발주: 매개체 강화 외형 취소, 좌향 Attack4/Skill4/Hit2/KO3 × 5 = 65 신규 프레임, Hit 과다 시 기존 연출 재사용안 별도. 45종 확대는 파일럿 승인 이후. 기존 50시트/800프레임/Stable ID, 4방향, 동료, Unity, main 보호.

## 공식 원본 실제 확인

main의 `Unity/Client/Assets/_Project/Art/Characters/Player/Validated50/` 기준. GitHub fetch_file base64로 5개 실제 PNG를 조회하고 모두 직접 시각 확인했다. 원본 바이트를 디코딩해 SHA256 계산(abc 표준 테스트 벡터 일치), PNG signature/IHDR 512×512, bit depth 8, color type 6(RGBA) 확인. 원본 파일의 로컬 저장/전체 PNG CRC 검증 및 신규 시각 QA는 미수행.

| 상대 경로 | Git blob | SHA256 | bytes |
|---|---|---|---:|
| [Vision/Visual_Fighter_Male.png](https://github.com/HappyPaul812/Project-Limitless/blob/main/Unity/Client/Assets/_Project/Art/Characters/Player/Validated50/Vision/Visual_Fighter_Male.png) | `438d7e901e201d3bfbf82a195955e2a882e4d472` | `bf92045fd5de085eebeccb054a42821dcad5a5b65d676ea319ecffb38bc8a7e4` | 371262 |
| [Hearing/Hearing_Marksman_Female.png](https://github.com/HappyPaul812/Project-Limitless/blob/main/Unity/Client/Assets/_Project/Art/Characters/Player/Validated50/Hearing/Hearing_Marksman_Female.png) | `dfafc6756029442a4e0bb52ca1cfe1f9ea719181` | `9c622bce6db73dab699bbbcb51c55f92167040ad5fa20ce9c7815c1e0c3365fb` | 474903 |
| [Intellectual/Intellectual_Healer_Female.png](https://github.com/HappyPaul812/Project-Limitless/blob/main/Unity/Client/Assets/_Project/Art/Characters/Player/Validated50/Intellectual/Intellectual_Healer_Female.png) | `6dd37d73c910e474f5b377d6dc19a277d50c8afd` | `ef224dc3f255ade20224f757ecec1bb65043602ca6afe8f118d4c43758db1fe0` | 483294 |
| [Mobility/Physical_Mage_Male.png](https://github.com/HappyPaul812/Project-Limitless/blob/main/Unity/Client/Assets/_Project/Art/Characters/Player/Validated50/Mobility/Physical_Mage_Male.png) | `c8b4ff8a9cb7b8632dbe23e19c65bba7d7d4a6a2` | `890a72e051ae99522f3eb1c9dd482a01c40dad7a2dd252b717c34f18aef820dc` | 502024 |
| [EmotionalScar/Heartscar_Guardian_Male.png](https://github.com/HappyPaul812/Project-Limitless/blob/main/Unity/Client/Assets/_Project/Art/Characters/Player/Validated50/EmotionalScar/Heartscar_Guardian_Male.png) | `d636214c9a5bf9a04a4f51d677f87be6f3565e25` | `e15be2b72b7582914afd8c1f3ab2090154b33ab2084b3f16f393a9ad20070c70` | 411312 |

## 실제 원화 관찰 및 모션 설계 후보

| 캐릭터 | 보존할 관찰 특징 | 제작 방향(아직 원화 없음) |
|---|---|---|
| Vision/Visual_Fighter_Male.png | 은백색 머리·청색 바이저·청백금 갑옷/망토·청색 검 | 검 준비→베기→후속→복귀; 스킬은 별도 강한 베기 자세 |
| Hearing/Hearing_Marksman_Female.png | 밝은 포니테일·적색 헤드폰·적흑백 복장·활/화살통 | 활 들어 조준→당김→발사→복귀; 스킬은 집중 조준/발사 |
| Intellectual/Intellectual_Healer_Female.png | 갈색 포니테일·푸른 리본·청백금 로브·푸른 보석 지팡이 | 지팡이 준비→타격→후속→복귀; 스킬은 지팡이 들어 치유 시전 |
| Mobility/Physical_Mage_Male.png | 갈색 머리·청금 지팡이·청금 휠체어 대형 바퀴/발판·망토 | 앉은 자세에서 지팡이 공격/시전, Hit/KO는 휠체어 탑승 유지 |
| EmotionalScar/Heartscar_Guardian_Male.png | 적갈색 머리·적흑금 갑옷·심장 장식 방패·검·망토 | 검 공격 4; 스킬은 방패 들어 방어/수호 자세 |

기존 좌향 4셀(프레임4–7) 비교. 신규 프레임 128×128 RGBA/128PPU/하단 중앙 pivot, VFX 분리. Hit2는 움츠림/회복; KO3는 자세 무너짐/낮아짐/정지(휠체어 캐릭터는 탑승 유지). 실제 애니메이션 타이밍/FPS는 기존 전투 연결 조사 및 파일럿 검수로 확정한다. 이동 프레임 재배열/전체 이미지 기울이기만으로 신규 동작 완료 처리 금지.

## 현재 납품 게이트

- SOURCE_VISUAL_CHECK_5_OF_5 / SOURCE_HEADER_AND_SHA256_CHECK_5_OF_5.
- NEW_MOTION_ART_HOLD: 현재 세션에서 신규 포즈 이미지 생성 기능 없음. 작업 컨테이너의 raw.githubusercontent.com DNS 접근 실패. GitHub 조회 원본은 확인했으나 컨테이너에 원본 PNG 저장하지 못함.
- 신규 PNG 0/65, GIF 0/20, 실제 비교판 0, 공식 검수 ZIP 미생성. 파일럿 미술 승인/Unity 적용 없음. 기존 연출 Hit 재사용 여부 미확정.
- 다음: 원본 5종을 파일 제작 환경에서 확보해 위 해시 일치 확인 → 독립 포즈 실제 제작 → PNG/GIF/비교판/Manifest/SHA256/CRC → `LIMITLESS_Player_CombatMotion_PILOT5_REVIEW_20261209.zip` → Codex 검수·대표 승인.
- docs/art-renewal 문서만 기록. Unity/main/기존 아트/동료 변경 0.
