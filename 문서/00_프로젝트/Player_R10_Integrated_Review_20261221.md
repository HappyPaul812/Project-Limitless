# 플레이어 R10 9종 통합 실물 검수

## 기준 및 최종 판정

R9 검수 커밋 70fa578b34a8cf24f9058439cb318a2b7f09caa0의 원격 보관 브랜치 `codex/art-review-v5-20261218` 확인. GitHub compare 결과 merge base가 정확히 해당 커밋, ahead 2/behind 0. 로컬에는 해당 객체 미존재. R9 실물 ZIP 9/9 SHA가 검수 문서와 동일. 최신 FINAL2 v5 ZIP SHA f7da5b923ce32cd44c54e86b4e68d28a97a5ecfb22104ef4a41d967c68dc7303, 내부 SHA 63/63 일치.

**0 PASS / 8 PARTIAL / 1 HOLD.** 기존 승인 치유사 1종 및 HOLD 40종 승인 상태 유지. 개별 후보 기술 검증 PASS, 미술은 아래 판정. 공식 512px 원화, R9/실제 R10/이전 기준 또는 v5 프레임 및 실제 40px GIF를 열어 비교했다.

| 대상 | R9 → R10 | 실물 결과 및 미결 |
|---|---|---|
| 지체 여성 투사 | PARTIAL → PARTIAL | Attack01/04·Skill04 앞바퀴/받침 금청색 연결 보강, 40px GIF 신규 3크기 제공. 공식 둥근 차체·착석·등받이/망토 구조 미복원. Attack02/03 차체 미수정. |
| 지체 남성 수호자 | PARTIAL → PARTIAL | Attack01–04 방패 테두리·차륜 금색 이중선 보강. 공식 전면 장착 방패·차체/착석·그립 실질 구조 미복원, KO 미납품. |
| 지적 여성 마도사 | PARTIAL → PARTIAL | Attack02–04 장식 주변과 손 연결에 금색 선 추가. 이중 자루 및 장식 위 분리된 가필선이 남음, 공식 장식/청색 매달림·그립 미해결. Attack01 미수정. |
| 지적 남성 사수 | HOLD → HOLD | KO01–03 청색 망토 위 금색 세부 보강, 무릎→손 짚기→엎드리기 읽힘. 공식 청금 망토와 갑옷의 형태/실루엣 미복원. 납품 자체가 earlier FOLLOWUP 기준 국소 작업 및 의상/실루엣 보완 미완 명시. |
| 청각 남성 투사 | PARTIAL → PARTIAL | Attack01–04 방패/망토 금색 윤곽 보강, 01 주먹 앞 떠 있는 금색 선 등 가필 잔여, 공식 외곽과 공격 자세 실질 미개선. Skill 미납품. |
| 청각 여성 치유사 | PARTIAL → PARTIAL | Attack01–04 성구 축/손 연결 보강. 여러 평행선·가림의 불연속, 공식 머리 장식 비율·길이와 그립 미완. |
| 청각 남성 치유사 | PARTIAL → PARTIAL | Attack01–04 성구 축의 가시성 보강. 02–04 이중 금색 선/손 연결, 공식 파형 장식·길이/그립 미완. Skill 미납품. |
| 시각 남성 마도사 | HOLD → PARTIAL | Skill04 v5 정확 복원, 원형 장식 Skill03/04 연속성 회복. 추가 개선 0픽셀. 공식 청색 매달림 장식/정확한 그립 미결. |
| 지적 남성 치유사 | HOLD → PARTIAL | Attack01–04 v5 정확 복원, 동일 원형 청색 성구·청록 장식/회전 연속성 회복. 추가 개선 0픽셀. Skill 미납품 및 Attack/Skill 공식 외형 연속성·정확한 그립 미결. |

v5 복원은 5/5 RGBA 완전 동일, R9 대비 퇴행 제거. 기존 미승인 v5 수준 회복으로 개별 최종 판정 PARTIAL. 일반 보완 상한 및 AGENTS.md 제17조에 따라 PhotoCraft 전용 프로젝트 납품 검수만 진행. 이번 작업은 읽기 전용 검수, MCP 설정/실편집/Unity 변경 없음.

## 실물 기술 검증 및 SHA256

F:/study/codex/LIMITLESS-ArtTools/PhotoCraft의 실제 *_R10_REVIEW.zip 9개 CRC 정상, 풀린 폴더 바이트 147/147 동일. PNG 30개 128×128, pcraft 30개 내부 CRC 정상 및 composite/preview PNG 30/30 픽셀 동일. 기존 R9 기반 6종 3층, 복원 및 사수 2층. GIF 30개(10모션×128/64/40px) 정상 디코딩, Attack/Skill 4 고유 프레임×120ms, KO 3 고유 프레임×250ms. 실제 40px 프레임 전부 육안 검토, 128px GIF 대응 내보낸 PNG 불투명 영역 RGB 평균 절대오차 2.61~5.70(팔레트 양자화). ZIP 내부 별도 SHA 목록 없음, 실제 ZIP SHA 및 대응 폴더 대조. 픽셀 수는 진단 보조로 기록.

| ZIP 공통 접미사 _R10_REVIEW.zip | SHA256 | R9 대비 RGBA 변경 픽셀 |
|---|---|---|
| Hearing_Fighter_Male | 3240752f5cd814b2e9ecfcc79821871ffa30890b0a178e0f6a2b4b9974d638d0 | 234/254/238/232 |
| Hearing_Healer_Female | 323c89d2e0d0f98dfd80cc605a86c91cb7f6581e97d5bdf6f50971ddc26769d1 | 142/137/134/137 |
| Hearing_Healer_Male | 13d265037b58b193186b39ac9737cf0e2153b249279824d87eea0178f33a5be6 | 133/98/97/100 |
| Intellectual_Healer_Male | 6b69b956a6a8ee6a85082b9b0539653dfd19e0c01fc0d1c5224f8f05ba2ad5e6 | 927/1042/1119/995 (v5 0/0/0/0) |
| Intellectual_Mage_Female | 5b5f13f0dc5d20541d0da99fd8cdf31fbd250a5cdaf882c46162dc496a32c395 | 231/233/234 |
| Intellectual_Marksman_Male | b8c3317fe1f9706094d67651f9cf4a766a79a43e56d2cc6e80329e2c405d2bca | 170/140/151 |
| Physical_Fighter_Female | eb11720adf2ff76247a3c03e3bc649af4c555b2bcbbc68ef1c4a4eff8a0e34c1 | 75/93/78 |
| Physical_Guardian_Male | 1689054cc1aebe6fb07b263383e5d066510183486d37b0195961695d2fc867de | 345/356/363/351 |
| Visual_Mage_Male | e3a05de24da61b71eed63a3f75da65f8bafcfa6911c67e375b6932bd0b8613d8 | 887 (v5 0) |

## 보호 및 적용 상태

- 승인 Physical_Healer_Male_Connector_REVIEW.zip SHA e714c7279bca6cc25198476c4a3e4d3b24c63358f39e59809cb97c0e02c59aa3 일치, CRC 및 풀린 13/13 일치. Protected_before.json 70/70 현재 SHA 일치.
- PHASE1~6 ZIP CRC 정상, 내부 SHA956/956, 50캐릭터 확인, R10 9개 및 승인 치유사를 제외한 HOLD40 대상에 포함되지 않음. 기존 513픽셀 정리 중 겹치는 283/283 보호.
- 기존 승인 원본, R9, v5 및 HOLD 원본 변경 없음. 로컬 main HEAD 65286c9817ffff461db07886aa69579bb7a89b53. Unity 적용 및 main 병합 없음. 대표 승인 대기.
