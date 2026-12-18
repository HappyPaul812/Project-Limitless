# LIMITLESS / 2026-12-18 대표 지시 — 아트 우선 및 반복 보완 분리 발주

대표 결정: 정식 몬스터·보스 원화가 완료되고 승인 제품에 연결된 이후에 Main29→39 단일 슬롯 최종 완주를 검수한다. 격리 기능 검증과 최종 제품 완주 PASS는 구분한다. 기존 진행·완료 증거는 보존한다. 기준: 12/16 제품 4ba6826e / 검증 8a2cca4a / 안전 마감 0ba63ac2 / 복구본 70af339d, 아트 검수 55166e07 및 리뉴얼 0ef79832.

## 1. 신규 아트 담당 (docs/art-new) — 최우선

기갑토끼 v5·전류살쾡이 v2·뇌철거미 v9 승인 원본 보호. 융합수호체 v3의 잔여 40px 지지발 교대·잠금·강타·방출·복귀 색 및 실루엣 연속성부터 해결한다. 이어 마력감시기 → 태엽전투병 → 동력파괴자 → 마도기신을 한 종씩 완성하며 검수·미술 승인 요청한다. 승인 상세 공격과 실제 모션, 접지·피벗·FPS·투명 RGBA·독립 VFX 일치. 보스는 실제 두 페이즈, 과부하, 판금 개방/핵 노출 및 복귀 동작을 포함한다. 기존 PASS 보호, 단순 이미지 평행 이동으로 관절 동작 대체 금지. 변경 대상·독립 PNG/GIF·128/64/40px 비교·Manifest/SHA256·검수 ZIP 제출. 문서 기록 후 Codex 검수 및 대표 승인 전 Unity 적용 금지. 이미 전달받은 동일 작업은 중복하지 않고 이어서 수행.

## 2. 리뉴얼 아트 담당 (docs/art-renewal) — 아래 9종만

12/16 FOLLOWUP ZIP 안 ArtAttemptLedger.csv의 실제 보완 기록에 따라 같은 방식의 다음 시도가 5 이하인 표적을 분리한다. 문서 수정·조회·무수정은 횟수 제외. 동일 결함별 최대 5회, 이번 실패 시 상한 도달 항목은 추가 발주 금지. 대상별 최대 1회씩, 정밀 국소 수정 우선.

| 캐릭터 | 결함 | 확인된 보완 횟수 | 이번 시도 |
|---|---|---:|---:|
| Physical_Fighter_Female | 차체·착석 및 고정 발점, Attack/Skill 연속성 | 4 (v7/v8/v9/후속) | 5 |
| Physical_Guardian_Male | 방패·그립·차체·KO 정렬 | 4 (v7/v8/v9/후속) | 5 |
| Intellectual_Mage_Female | 지팡이 장식·그립 및 발점 | 4 (v7/v8/v9/후속) | 5 |
| Visual_Mage_Male | Skill04 장식·그립 및 발점 | 3 (v8/v9/후속; v7 조회만) | 4 |
| Intellectual_Marksman_Male | KO 의상·실루엣·전환·발점 | 4 (v7/v8/v9/후속) | 5 |
| Hearing_Fighter_Male | 방패·망토·공격 효과/포즈 반복 | 4 (v7/v8/v9/후속) | 5 |
| Hearing_Healer_Female | Attack 성구 길이·그립·연속성 | 4 (v3/v5/v6/v7) | 5 |
| Hearing_Healer_Male | Attack 성구 형태·그립·연속성 | 4 (STAFF_ART/v3/v5/v6); Skill v4 별도 | 5 |
| Intellectual_Healer_Male | Attack 성구 형태·그립·연속성 | 3 (v3/v5/v6); Skill v4 별도 | 4 |

Physical_Healer_Male는 이번 리뉴얼 발주에서 제외한다. 신규 생성 전체 몸체를 기존 승인 원본에 덮어쓰기 금지. 128px 고정 셀 및 원래 발점·피봇 유지, 캐릭터별 고유 공식 원화 사용. 변경이 필요한 픽셀·부품만 수정. 기존 PARTIAL10/HOLD40와 정리된 513좌표 및 PASS 프레임 보호. 시도 이력에 자산·결함·변경 버전·실제 시도 수·판정·다음 담당 기록. 독립 PNG/GIF/비교판/Manifest/SHA256/검수 ZIP 제출, Unity 적용 금지.

## 3. Codex — PhotoCraft 전담 및 최종 완주 게이트

Physical_Healer_Male 전면 차체/착석 동일 결함은 v3/v5/v6/v7/v9 총 5회 완료. 다음 동일 수정은 PhotoCraft로만. 로컬에서 기존 PhotoCraft 파일럿 v3 (7554c314) 별도 후보와 v2 Attack02~04 및 승인 원본을 대조: 40px 하단 IoU 54.8→99.2%는 연속성 개선 증거이지 전체 미술 승인 아님. 기존 승인 Attack01과 후보, 나머지 교체 후보를 분리해 실제 40px 재생·공식 외형·착석/성구/발점 검수 및 대표 승인 요청. 필요 시 국소 레이어 보완만. 미승인 제품 적용 금지. 다른 역할에 로컬 PhotoCraft 결과 조사/작업을 전가하지 않는다.

최종 Main29→39 단일 슬롯 완주 및 보스 포함 최종 통합 판정은 8종 승인 원화 실물 연결 이후 진행. 이미 실행 중인 격리 기능 검증은 결과 보존하고 최종 완주로 확대하지 않음. 신규 납품은 변경분만 검수, 승인 후 제품 연결. 승인된 기능·전기 상태·펫·오디오·Save 원본 보호. 승인 없는 main 병합 및 공개 배포 금지. PhotoCraft/VectorCraft 평시 OFF, 필요 전용 세션과 제한 경로 사용, 종료 시 OFF/잔존 프로세스 확인. 커밋과 담당별 인계, 사용량 소진 전 안전 마감.

## 근거

- [12/16 안전 마감 및 담당 인계](https://github.com/HappyPaul812/Project-Limitless/tree/0ba63ac2498ea9141e83147b15fd9e40593cddf0)
- [12/16 Codex 표적 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7761006647)
- [리뉴얼 후속 보고](https://github.com/HappyPaul812/Project-Limitless/commit/0ef79832)
- FOLLOWUP 20261216 ZIP: ArtAttemptLedger.csv 직접 확인. 후속 이전 판정 및 동일 결함 범위에 근거한 횟수, 공격/스킬 별도.
- [PhotoCraft v3](https://github.com/HappyPaul812/Project-Limitless/commit/7554c314)

상태: 대표 발주 승인 / 담당 수신·실제 실행·산출물·미술 승인 별도 확인 필요. 이번에는 기획 문서 등록만, 제품/main/Unity 변경 없음.
