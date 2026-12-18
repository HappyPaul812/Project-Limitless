# Correction10 표적 9종 국소 작화 PARTIAL — 2026-12-18

## 발주 및 판정
- 기획 발주 `480e0fb3` 확인. 기존 Codex `7356325d`, PhotoCraft `7554c314`, 12/16 FOLLOWUP(`845e6026`)의 유효 v9/v7/v6 및 공식 Validated50 원화 사용.
- 총 9종 × ImageGen 부품 작화 1회(전신 재생성 없음). 7종은 동일 결함 5회 상한 도달, 2종은 4회. 지체 남성 치유사 제외, 0회. 추가 시도 없음.
- **8종 국소 작화 PARTIAL 검수 후보, 1종 반려. 신규 제품 Delta 0, 기존 PARTIAL10/HOLD40 유지. 대표 및 Codex 승인 전 적용 금지.**
- 단일 생성 부품을 기존 128×128 셀의 국소 ROI에 맞춰 합성. 배치 정정은 같은 단일 부품의 등록 조정이며 추가 생성 없음. 공식 장식의 완전 일치를 선언하지 않음.

| 캐릭터 | 횟수 | 보완 실물 | 미결 |
|---|---:|---|---|
| Physical_Fighter_Female | 4→5 | Attack01/04, Skill04 파랑·금색 휠 내부 허브 | 차체·캐스터·착석·VFX 가림 03 |
| Physical_Guardian_Male | 4→5 | Attack01~04 방패 문장 내부 | 정확한 방패 외곽·그립·차체·KO 정렬 |
| Intellectual_Mage_Female | 4→5 | Attack02~04 푸른 금장 장식 | Attack01 전환, 정확한 장식·그립 |
| Intellectual_Marksman_Male | 4→5 | KO01~03 파란 의상 장식 시험 | 반려 — 공식 의상·실루엣 미해결 |
| Hearing_Fighter_Male | 4→5 | Attack01~04 붉은 천/흰 파형 문장 | 방패형 외곽·망토·공격효과/포즈 |
| Hearing_Healer_Female | 4→5 | Attack01~04 붉은 성구 십자 발광 | 정확한 형상·길이·그립 |
| Hearing_Healer_Male | 4→5 | Attack01~04 붉은 성구 파형·리본 | 정확한 형상·길이·그립; Skill 보존 |
| Visual_Mage_Male | 3→4 | Skill04 푸른 지팡이 장식 | Skill01~03 전환·정확한 장식/그립 |
| Intellectual_Healer_Male | 3→4 | Attack01~04 청금색 성구 장식 | 정확한 장식·길이·그립; Skill 보존 |

## 원본 보호 및 검증
- 생성 부품 9개 / 변경 후보 30 PNG (반려 KO 3 포함) / RGBA 19,848픽셀. 모든 변경 후보 알파 채널 동일, 128px 셀 위치·alpha bbox·하단 4행 RGBA 동일. 후보 밖 비대상 114셀 RGBA 차이 0. 원본 파일 덮어쓰기 0. HOLD40 작업 0, 미승인 PhotoCraft 별도 보존 및 변경 0. Unity 실제 Pivot 메타/런타임 검증 미실시(적용 금지).
- 실제 기존 cleanup Before/Delta 차집합 513좌표 재검사: 기준0/후보0 재점유, 해당 좌표 RGBA 변경0.
- PNG 비교판 39장(13클립×128/64/40px), GIF 13개 (Attack/Skill 4×120ms; KO 3×250ms). ZIP 179 entries CRC/SHA256 검증 성공. 원본 비교용 바이트/생성 원본/의도적 국소 후보/반려 분리. Manifest.csv, SHA256SUMS.txt, ArtAttemptLedger.csv, SheetAudit.csv, ChangedFrames.csv, Protected513.csv, GIFAudit.csv, SourceProvenance.csv 포함.
- ZIP: `LIMITLESS_Player_CombatMotion_Correction10_TARGETED9_PARTIAL_REVIEW_20261218.zip` (18,150,528 bytes), SHA256 `8772518cfee93fb8e65c5720609e5b754f435ad91416784f8fe73fbadca53e31`.
- Library ZIP: https://chatgpt.com/library?file_id=libfile_70784577a3788191901b842d327a6a69&account_id=personal
- Library 128px 비교: https://chatgpt.com/library?file_id=libfile_fd028be876bc8191a9ed5992ab2abcc5&account_id=personal
- 다음 담당: 5회 도달 7종 동일 결함 추가 발주 금지. 미결은 별도 PhotoCraft 담당 및 대표 검수. 4회 도달 2종은 개별 추가 발주가 있을 경우에만 1회 이내. 지체 남성 치유사 제외 유지. Unity 및 main 적용 금지.
