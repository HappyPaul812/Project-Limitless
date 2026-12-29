# VectorCraft 플레이어 잔여 2종 최종 검수 후보 및 인계

2026-12-29 · 바울 대표 검수 대기. [Issue #135 최신 독립 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-8177945719) 및 [이전 안전 인계](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-8177796579) 확인.

- **청각 남성 투사.** 구조 v2를 기준으로 Attack01–04 머리 폭과 몸통 비율을 국소 보완했습니다. 망토 끝을 최대 3px 좁히고, 공식 Validated50과 보호 Skill에서 참고한 색으로 검·망토·갑옷의 명암을 보정했습니다. v2의 칼날 길이와 Attack03 베기 궤적을 유지했습니다. 118–127행과 기존 포즈·발점 유지, Skill·Hit·KO PNG 9/9 바이트 일치. 보호 Skill과 Attack의 시점·명암 차이는 일부 남아 미술 추가 판정이 필요합니다.
- **청각 여성 치유사.** 기존 FINAL_TARGET 원본 외부에 별도 후보를 작성했습니다. 분리된 원호와 겹자루를 제거하고 기존 붉은 핵·금장 성구 머리를 사용했습니다. 새 자루를 기존 손 위치로 연결했고 Skill02–04 성구 머리를 위·왼쪽으로 옮겨 시전 길이 편차를 줄였습니다. 상단 자루 투영 길이는 약 22.8–27.0px. 40px에서 손가락과 손잡이 세부는 제한적입니다. 대표 검토까지 HOLD 승계.
- **보호 픽셀.** Pixel Cleanup Before/Delta 비교에서 Attack03 (18,60), (18,61), (19,61), (18,62), (19,62), (18,63), (19,63)의 7개 전 좌표를 찾았습니다. WeaponConsistency의 재점유 알파 247–252를 확인했습니다. FINAL_TARGET에서 이미 복원돼 있었고 이번 별도 후보에서도 7/7 RGBA (0,0,0,0)입니다. Protected_Pixels.csv에 전체 좌표와 원화·정리본·재점유본·후보의 각 RGBA를 수록했습니다.
- **검증.** VectorCraft MCP 편집 원본과 변경 마스크, 128·64·40px 비교판, Manifest와 SHA256을 납품했습니다. 격리 Edge에서 6.25초씩 실제 재생해 투사 24개 GIF/34회 화면 캡처, 치유사 12개 GIF/37회 화면 캡처를 확보했습니다. 36개 모두 기존 포즈 수와 반복을 확인했습니다. Attack/Skill 120ms, Hit 160ms, KO 250ms 및 무한 반복 보존. ZIP CRC, Manifest, 내부 및 납품 위치 SHA256 일치.
- **보호 및 후임.** 기존 완료 7종 ZIP과 승인 치유사/HOLD40을 포함한 기존 원본 ZIP 66개의 SHA256이 기록과 일치했습니다. Unity 적용 및 main 병합 없음. 후임은 청각 남성 투사의 남은 채색·시점 차이와 청각 여성 치유사 HOLD 해제 여부를 개별 재검수하세요. 두 ZIP의 HANDOFF, PlaybackProof 및 대조표 참조.

- `F:/Downloads/LIMITLESS_Player_CombatMotion/VectorCraft/LIMITLESS_Hearing_Fighter_Male_VectorCraft_FINAL_REVIEW.zip` · `5127cc05e7653eec0262dd3f9529406f4a0d7982509fea0476c998762e5b5b54`
- `F:/Downloads/LIMITLESS_Player_CombatMotion/VectorCraft/LIMITLESS_Hearing_Healer_Female_VectorCraft_FINAL_REVIEW.zip` · `e7aebc2fa5c9118df705bcfce5284cb99fc6723d0c17d98f91c85354d3fde145`

## 독립 최종 검수 · 2026-12-29

| 대상 | 판정 | 근거 |
|---|---|---|
| 청각 남성 투사 | PARTIAL | Attack01–04의 머리·몸통과 망토 폭, 검·갑옷 명암이 이전보다 Skill에 가까워졌습니다. 옆으로 베고 정면에 가깝게 시전하는 방향 변화, 공격 잔광은 정상 동작 표현입니다. 두 시퀀스에서 머리가 몸통을 차지하는 비율과 망토 조직·갑옷 대비는 128·64px에서도 다르게 읽힙니다. 시점이나 조명 변화만으로 설명하기 어려운 외형 연속성 문제입니다. 40px에서는 동작 방향과 붉은 검·망토가 식별됩니다. Skill·Hit·KO PNG 9/9 및 Attack 바닥 118–127행 보호. |
| 청각 여성 치유사 | HOLD 유지 | 기존 큰 금색 원호와 주된 겹자루가 제거됐고, 붉은 핵과 금색 장식이 일관됩니다. 8프레임 성구-그립 양 끝이 불투명하며, 투영 자루 길이는 22.85–27.02px 범위입니다. 40px 손 세부 약화는 정상입니다. 다만 원본 128px 확대에서 Attack01의 자루 옆 금색 조각(예: x41, y66–67)과 Skill03 자루 주변 분리 픽셀이 남습니다. 보호 픽셀 문제는 해소됐으나 성구 잔상까지 마감되기 전에는 HOLD 해제를 권하지 않습니다. |

**보호 좌표** — Pixel Cleanup Before/Delta에서 독립 계산한 청각 여성 치유사 보호 전 좌표는 Attack03의 7개입니다. WeaponConsistency에서 7/7이 알파 247–252로 재점유됐으며 FINAL_TARGET과 이번 후보에서 7/7 모두 RGBA (0,0,0,0)으로 정리본과 일치했습니다. 두 ZIP의 모든 변경 마스크는 기준 PNG와의 실제 RGBA 차이와 일치합니다. 기존 기준/보호 ZIP 66/66을 파일럿 해시 목록과 재대조했고, 완료 후보 7/7 및 별도 승인 지체 남성 치유사 Connector ZIP도 기존 SHA와 일치했습니다.

**실제 재생·무결성** — 격리 Edge에서 128·64·40px 전후 GIF 36개(투사 24, 치유사 12)를 반복 재생했습니다. 각 38회 캡처로 투사 약 11.5초, 치유사 약 7.2초를 기록했으며 모든 GIF에서 반복 포즈를 관측했습니다. ZIP CRC 95개 오류 0, Manifest 91/91, SHA 목록 93/93. ZIP SHA는 납품 기록과 일치합니다.

### 최초 보완 10종 최종 현황

| 대상 | 현황 |
|---|---|
| 지체 남성 치유사 | 대표 미술 승인 PASS 승계 |
| 시각 남성 마도사 | v2 파일럿 PASS 승계 |
| 지적 여성 마도사 | 후속 1차 PASS 승계 |
| 지적 남성 치유사 | Skill04 접점 정상 가림 확인, 완료 상태 승계 |
| 청각 남성 치유사 | 후속 1차 PASS 승계 |
| 지체 남성 수호자 | 구조 보완 PASS 승계 |
| 지적 남성 사수 | 구조 v2 PASS 승계 |
| 지체 여성 투사 | 구조 v2 PASS 승계 |
| 청각 남성 투사 | PARTIAL |
| 청각 여성 치유사 | HOLD 유지 |

집계 **완료 8 / PARTIAL 1 / HOLD 1**. 완료 8종은 대표 승인 1종과 기존 검수 통과 7종입니다. 이번 두 납품은 대표 최종 미술 승인 대기입니다. 원화 수정·Unity 제품 적용·main 병합 없음.

로컬 증거 `Temp/CombatMotionFinal2Review20261229/Audit.json`, `SourceProtection.json`, `Staff_Closeup.png`, 후보별 `PlaybackProof_Independent.json`.

## 2026-12-29 최종 표적 보완 후보

[Issue #135 독립 최종 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-8183423414)의 미결 2종에 한정했습니다. 직전 FINAL_REVIEW 2개 ZIP 전체 SHA 일치. 기존 PASS 7종, 승인 치유사 및 HOLD40 포함 원본 ZIP 66개 SHA 일치.

- **청각 남성 투사.** Attack01–04만 편집. 정상 Skill 팔레트를 참고해 목깃·앞가슴 갑옷의 경계와 명암을 국소 보정하고 망토와 은발 중간톤을 가까이 맞췄습니다. 목깃과 흉갑 앞면의 일부 픽셀은 기존 원화에서 옮겨 구조를 보완했습니다. 포즈 방향과 검격, 발점 및 Attack 118–127행 유지. Skill·Hit·KO 9/9 PNG 바이트 동일. 옆모습과 정면에 가까운 Skill의 실루엣 차이가 남아 독립 미술 판정 대기.
- **청각 여성 치유사.** Attack01 5픽셀과 Skill03 8픽셀, 총 13개의 분리 픽셀만 제거했습니다. 전부 성구·손·본체에서 분리된 알파 연결 성분이었습니다. Attack03 보호 좌표 7/7은 RGBA (0,0,0,0). 다른 6개 프레임 및 기존 성구 길이·장식·그립은 유지했습니다. 기존 HOLD는 대표 검수 전 유지.
- **검증.** VectorCraft MCP 경로, 마스크, 128·64·40px 전후 비교판, Manifest, SHA256 동봉. 격리 Edge 실제 재생 투사 24종/23회 화면 캡처(6.187초), 치유사 12종/31회(6.282초). 네 모션의 기존 표시 프레임 수와 각 GIF 두 차례 이상 반복을 관측했습니다. 비대상 15개 PNG 바이트 일치. CRC·Manifest·내부 SHA 및 납품 경로 SHA 일치.
- **후임.** 새 ZIP을 기존 후보와 대조해 표적 독립 미술 판정을 기록하세요. 치유사의 Removed_Isolated_Pixels 및 Protected_Pixels, 투사의 128·64px 전후판과 각 PlaybackProof를 확인하세요. Unity 적용·main 병합 없음.

- `F:/Downloads/LIMITLESS_Player_CombatMotion/VectorCraft/LIMITLESS_Hearing_Fighter_Male_VectorCraft_FINAL_TARGET_V2_REVIEW.zip` · `6820bd97f773cb61d70afea64e440c3c7ed148a6fe264155ffc23c91f478b416`
- `F:/Downloads/LIMITLESS_Player_CombatMotion/VectorCraft/LIMITLESS_Hearing_Healer_Female_VectorCraft_FINAL_TARGET_V2_REVIEW.zip` · `f07e01075d2662fe6e3b5c42ffbfc71a2155f4337ab79dbea5cb28148cce89bf`

## FINAL TARGET V2 독립 검수

[직전 독립 판정](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-8183423414) 및 [v2 제작 인계](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-8183637746)의 두 대상만 재검수했습니다.

| 대상 | 최종 판정 | 확인 결과 |
|---|---|---|
| 청각 여성 치유사 | **HOLD 유지** | Attack01 5픽셀, Skill03 8픽셀의 제거가 실물 RGBA 및 좌표표와 일치합니다. 두 수정 모두 기존 원화의 분리 알파 성분만 투명화했습니다. Attack03 보호 7/7은 Pixel Cleanup Delta와 RGBA (0,0,0,0)으로 일치합니다. 붉은 핵과 성구 그립은 유지됐지만 Attack01 자루 오른쪽에 두 번째 금색 선처럼 읽히는 흔적이 남습니다. x41–46, y70–75에 불투명 픽셀이 있고 128px 원화 확대에서 확인됩니다. 40px에서 안 보이는 것은 축소 효과이므로 원화 잔상 해소로 판정하지 않았습니다. |
| 청각 남성 투사 | **PARTIAL** | 목깃과 흉갑 윤곽, 망토 명암이 Skill에 가까워졌습니다. 옆으로 내딛는 공격, 정면에 가까운 시전, 검의 투영 길이 및 잔광 차이는 정상 동작 표현으로 제외했습니다. 그래도 128·64px에서 Attack의 머리·몸통 비례와 어두운 갑옷·망토, Skill의 밝은 금색 테두리와 자홍색 외곽 대비가 전환 시 남습니다. 시점 차이를 감안해도 체형과 장비 채색의 연속성은 미결입니다. 40px에서도 검과 공격 방향은 구분됩니다. |

**보호 및 실재생.** 비대상 PNG 15/15 바이트 일치(투사 9, 치유사 6). 투사 Attack 4장의 바닥 118–127행도 RGBA 동일. 수정 6장 차이는 동봉 마스크와 일치했습니다. 이전 승인 Connector와 통과 후보 7종, 기준·보호 ZIP 66개는 해시만 대조했습니다. 격리 Edge에서 128·64·40px 전후 GIF 36개를 다시 반복 재생해 후보별 38회 화면을 캡처했고 각 GIF의 기존 포즈가 반복되는 것을 확인했습니다.

ZIP CRC 90개 오류 0, Manifest 86/86, SHA 목록 88/88. 두 납품 SHA는 Issue #135 제작 기록과 일치합니다.

**보완 대상 10종 집계 — 완료 8 / PARTIAL 1 / HOLD 1.** 기존 완료 승계 8종은 지체 남성 치유사(대표 미술 승인), 시각 남성 마도사, 지적 여성 마도사, 지적 남성 치유사, 청각 남성 치유사, 지체 남성 수호자, 지적 남성 사수, 지체 여성 투사입니다. 이번 두 후보는 대표 최종 미술 승인 대기입니다. 원화 수정·Unity 적용·main 병합 없음.

로컬 인계 `Temp/CombatMotionFinalV2Review20261229/Review.md`, `Audit.json`, `Isolation.json`, `Focused.png`, 후보별 `PlaybackProof_Independent.json`.

## PhotoCraft 잔여 2종 독립 최종 검수

[최신 제작 기록](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-8183981738)과 직전 VectorCraft FINAL TARGET V2 두 ZIP을 기준으로 판정했습니다.

| 대상 | 최종 판정 | 근거 |
|---|---|---|
| 청각 여성 치유사 | **PASS · HOLD 해제 권고** | Attack01의 자루 옆 금색 잔상에서 정확히 16 RGBA 픽셀이 투명화되어 128px 재생에서 이중 자루처럼 읽히던 금색 선이 사라졌습니다. 성구의 붉은 핵·금장 외형·자루와 손 접점은 유지됐습니다. 확대 시 x42, y71–72의 2px와 x48, y77의 1px 점이 남지만 연속된 자루 윤곽을 만들지 않습니다. Attack03 보호 7/7은 Pixel Cleanup 정리본과 RGBA (0,0,0,0) 동일합니다. 최종 해제 및 미술 승인은 대표 판단 대기입니다. |
| 청각 남성 투사 | **PARTIAL** | Attack 4프레임의 머리·목과 장비 명암이 개선됐습니다. 옆으로 내딛는 공격과 정면에 가까운 시전의 자세 차이, 검의 원근 및 붉은 검격은 정상 표현으로 제외했습니다. 128·64px 재생에서 보호 Skill의 머리·몸통 비례와 밝은 금장·자홍색 외곽이 Attack의 어두운 테두리와 여전히 다르게 읽힙니다. 검 자체는 세 배율에서 이어지지만 검 가장자리의 발광·외곽 처리도 시퀀스 간 차이가 남습니다. |

- **보호 및 무결성 PASS.** 비대상 PNG **16/16** 바이트 동일(투사 9, 치유사 7). 투사 Attack 4장 하단 118–127행은 RGBA 동일. 수정 5장의 차이는 동봉 흑백 마스크와 일치합니다. 치유사 `Removed_Isolated_Pixels.csv`는 직전 VectorCraft의 13좌표를 담고 있으므로 이번 16좌표는 실물 차분으로 확인했습니다. CRC 59개 오류 0, Manifest 55/55, SHA 목록 57/57. 투사 ZIP SHA-256 `40e99f9667118b26673a0f0c42a1d8cc07e65285068bf212f755fdedbae2c2da`, 치유사 `30eefc3999b426cf13a7b0bb3eed77e40d4bce3335b26b0e8481f440f055ca7b`.
- **실재생 PASS.** 격리 Edge에서 ZIP에 포함된 Attack 전후 GIF 12개와 직전부터 보호된 Skill 참조 GIF 6개를 128·64·40px로 동시 반복 재생했습니다. 캐릭터별 38회 캡처에서 네 자세가 반복됐습니다.
- **최초 보완 대상 10종 집계.** 검수 기준 **완료·PASS 9 / PARTIAL 1**. 기존 완료 승계 8종은 지체 남성 치유사(대표 승인), 시각 남성 마도사, 지적 여성 마도사, 지적 남성 치유사, 청각 남성 치유사, 지체 남성 수호자, 지적 남성 사수, 지체 여성 투사입니다. 청각 여성 치유사는 이번 검수 PASS이며 HOLD 해제 권고 단계입니다. 청각 남성 투사는 PARTIAL입니다. 기존 완료 8종과 별도 HOLD 40종은 재검수하지 않았습니다.

로컬 검수 자료 `Temp/PhotoCraftFinalTwoReview20261229/Review.md`, `Audit.json`, `Evidence.json` 및 캐릭터별 재생 캡처. 원화 수정·Unity 적용·main 병합 없음.
