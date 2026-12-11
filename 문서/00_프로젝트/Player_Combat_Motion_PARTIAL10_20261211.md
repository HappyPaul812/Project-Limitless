# 플레이어 전투 모션 PARTIAL 10종 보완 인계

기존 Codex 로컬 검수 커밋 `e558c139` 및 갱신된 50종 현황표에서 PARTIAL 10행을 발췌했습니다. 원장의 판정은 PASS 0 / PARTIAL 10 / HOLD 40 / FAIL 0입니다. 이 문서는 기존 관찰을 전달합니다. [기존 GitHub 검수 보고](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7615178555)

| 캐릭터 ID | 차수 | 모션·프레임 | 기존 관찰 | 보완 내용 |
|---|---:|---|---|---|
| `Hearing_Fighter_Male` | 4 | Attack 03, Skill 개별 번호 미기록 | 타격·스킬 효과가 캐릭터에 포함됨. 공식 투사 원화 대비 방패 추가 의심. 무기·길 매개체 재대조 필요. | 원화의 무기와 기본 매개체를 기준으로 맞추고 방패 여부를 확인. 몸체와 별도 VFX의 중복을 정리. |
| `Hearing_Healer_Female` | 5 | Attack 02–04 | 성구 형태 변화와 우측 이웃 이미지 픽셀. | 성구 형태를 통일하고 우측 이웃 픽셀 제거. |
| `Hearing_Healer_Male` | 3 | Attack 02–03 | 지팡이·성구가 붉은 검처럼 바뀜. | 공식 치유사 지팡이·성구 형태 유지. |
| `Intellectual_Healer_Male` | 4 | Attack 02–03, 04 (01 비교 기준) | 01·04는 성구, 02–03은 검 형태. 04에는 분리 픽셀. | 02–03의 성구 복원, 04의 분리 픽셀 제거. |
| `Intellectual_Mage_Female` | 5 | Attack 02–04 | 지팡이가 검처럼 바뀜. 일부 프레임 주변 색 조각의 개별 번호는 미기록. | 지팡이 형태를 유지하고 해당 구간 주변의 분리 색 조각 제거. |
| `Intellectual_Marksman_Male` | 5 | KO 01–03 | 공식 남성 캐릭터의 짧은 머리가 긴 묶음머리로 바뀜. | 세 프레임에서 공식 캐릭터의 짧은 머리 실루엣을 복원. |
| `Physical_Fighter_Female` | 4 | Attack 01–02, Skill 01–02 | 우측 분리 픽셀. 바퀴 축·휠체어 색 재대조 필요. 해당 구조 차이의 개별 프레임 번호는 미기록. | 우측 분리 픽셀을 제거하고 원화의 바퀴 축, 휠체어 색과 착석 자세 유지. |
| `Physical_Guardian_Male` | 4 | Attack 04, Skill 04, KO 03 | Attack·Skill 04의 검이 활처럼 휨. KO 03 우측 잘림 점검 필요. 방패가 큰 바퀴를 가리는 컷의 번호는 미기록. | 정상 검 실루엣 복원. KO 03 우측 경계와 방패 뒤 휠체어 구조·착석 자세 확인. |
| `Physical_Healer_Male` | 5 | Attack 02–04, Skill 02–04 | 성구가 검·활처럼 바뀌고 분리 픽셀이 보임. | 성구 형태를 통일하고 분리 픽셀 제거. 휠체어·착석 자세 유지. |
| `Visual_Mage_Male` | 5 | Attack 04, Skill 04 | 주변의 가는 색 조각. | 해당 프레임의 분리 색 조각을 제거하고 몸체·무기 외곽 보존. |

프레임 번호는 각 납품 모션의 01부터 시작합니다. 개별 번호가 없는 관찰은 기존 원장에 적힌 범위까지만 표기했습니다. 수정된 두 캐릭터 `Hearing_Guardian_Female`과 `Heartscar_Fighter_Male`은 현재 HOLD입니다. 피격 모션 생략 허용과 길 매개체 강화 외형 제작 취소 결정을 유지합니다. 기존 정상 프레임 및 공식 캐릭터 원화 보존을 전제로 합니다.
