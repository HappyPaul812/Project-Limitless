# 2026-12-21 플레이어 구조 재작화 3종 실물 검수 및 마도기신 승인 반영

## 기준

검수 5f6f8e1b2a6c1878b8fba51b3717f41b8f3cffbd 및 인계 aa8bf26a2355d696933f668236792bce5e7371ef의 원격 보관 브랜치 codex/art-review-v5-20261218 확인. 검수 커밋 대비 ahead1/behind0, 인계 커밋과 당시 브랜치 HEAD 동일. 직전 미납품 3종 모두 현재 실제 존재. 기존 완료 항목은 보호 검증만 시행. AGENTS.md 제17조 준수, 읽기 전용 검수.

## 개별 최종 판정

| 대상 | 판정 | 실제 구조/가독성 및 잔여 미결 |
|---|---|---|
| 지적 남성 사수 | PARTIAL (기존 HOLD 해소) | KO01~03 전신 신규 작화. 초록 목도리, 청금색 망토, 금장 흑갈색 갑옷, 화살통과 동일 의상으로 무릎→손 짚기→엎드림 3단계 식별. 실제 128/64/40px 동작 및 KO 내부 의상 일관성 개선. 하지만 기존 Attack/Skill/Hit의 붉은 머리·단순 보라청색 장식/넓은 망토 및 큰 머리 비율 대비 KO의 갈색 머리·세밀하고 좁은 망토와 갑옷 화풍 차이가 컷 전환에 남음. 공식 장식 문양 완전 일치는 미확정. KO 표적 자세/의상 내부 개선 PASS, 전체 연속성 PARTIAL. |
| 지체 남성 수호자 | PARTIAL | Attack/Skill 8 및 KO3 재작화. 공식 청금 차체, 대형 휠과 방패의 독립 윤곽·발판·착석이 명확해짐. 128/64에서 구분, 40에서 방패/휠 구분 및 검 내밀기도 식별. 다만 공식 방패 장착 위치/외곽 및 후면 그립(손이 방패에 어떻게 연결되는지) 여전히 불명확. Attack/Skill 캐스터와 KO 캐스터/금장 차체 위치·크기 차이, 기존 Hit 차체와 전환 불연속. Skill03 청색 방패 점등은 확인되나 기존보다 약하고 04 복귀, 40에서 Attack 대비 예고/효과 차이 작음. KO는 앉은 상태를 유지하며 단계적으로 고개·상체 숙임, 기존 차체 유지라는 구조적 개선에도 40에서 최종 전투불능 실루엣 구별 약함. |
| 지체 여성 투사 | PARTIAL | Attack/Skill8 재작화. 둥근 휠·금장 등받이/팔걸이·발판에 앉은 자세, 앞 캐스터와 대형 후륜이 별개로 보임. 공식 청금 차체 및 망토 색상 반영, 준비→전방 베기→파란 검격→복귀 명확. 128/64에서 구조 개선, 40에서 앞바퀴 매우 작으나 표시됨. 기존 공격 높이99~105px→77~79px, Skill 이전91~94px→82px; Hit/KO 큰 머리·차륜의 이전 실루엣과 컷 전환 크기 차이. Attack/Skill 별도 작화 간 차체 금장, 팔걸이와 머리 비율 미세 차이. 공식 반대측 바퀴 노출은 측면 모션으로 직접 확인 제한. 구조 개선 확인, 전 모션 형태/축척 연결 미결. |

**실물 3종: PASS 0 / PARTIAL 3 / HOLD 0.** 기존 사수 HOLD는 이번 후보의 PARTIAL로 갱신. 이전 미납품 상태 종료. 기존 승인 플레이어 1종·미승인 9종·HOLD40의 대표 승인 수량은 유지.

## 기술 검증 및 SHA256

실제 경로 F:/Downloads의 다음 ZIP 3종 CRC 정상, 내부 SHA256 105/105 (22+43+40), 공식 원화 3/3 및 유효 기준 3/3이 TARGETED9 원본 ZIP 내 파일과 바이트 일치. 512×512 시트, 대상 128px PNG 22/22 대응 셀 RGBA 정확 일치. 변경 셀 3+11+8, 비대상 13+5+8=26셀 RGBA 동일. 후보 22개 알파 bbox 하단 exclusive125. 18개 GIF 실제 디코딩, 6개 모션×128/64/40px, Attack/Skill 4개 고유 프레임×120ms, KO 3개 고유 프레임×250ms. 18개 비교 PNG 모두 시각 검토 및 40px GIF 실제 디코딩 프레임 시각 확인. Unity pivot 및 런타임 검증 미실시.

| ZIP | SHA256 |
|---|---|
| LIMITLESS_Correction10_Intellectual_Marksman_Male_STRUCTURAL_REVIEW_20261221.zip | fcab6a8d157fe74b621d6671032e370dbc075730b6877560644bad005a45e4ad |
| LIMITLESS_Correction10_Physical_Guardian_Male_STRUCTURAL_REVIEW_20261221.zip | e426a3847f6d8f63f5feb53ce8d3c400a4331f0299cc7e867a90da9f4a66ac84 |
| LIMITLESS_Correction10_Physical_Fighter_Female_STRUCTURAL_REVIEW_20261221.zip | 49f22032c88134d96de5c26c52e30e096576b9a063042135e26c47726a3904f0 |

## 보호

승인 Physical_Healer_Male_Connector_REVIEW.zip SHA e714c7279bca6cc25198476c4a3e4d3b24c63358f39e59809cb97c0e02c59aa3 동일, 풀린 13/13 파일 일치. 이전 보호70/70 SHA 일치. PHASE1~6 원본 SHA956/956 및 50종 ID 유지, HOLD40 납품 대상 제외. 기존 513 정리 좌표 중 이번 지체 여성 투사 겹침153/153 보호, 재점유/변경0.

## 마도기신 v2 대표 미술 승인

대표의 이번 명시 승인 반영. 이전 표적 미술 PASS(5f6f8e1b) 승계, 실제 승인 ZIP LIMITLESS_Chapter4_ArcaneWarMachine_v2_TARGETED_REVIEW_20261221.zip SHA c0994a9ed5ede7ba7e5df3b87d405db4b3c3d8ce9fe0f1e97f44cdcdee5181e8 동일. 기존 7종 승인 승계로 **Chapter4 몬스터 미술 8/8 대표 승인 완료**. Unity 적용 및 main 병합 금지. 기존 원화/제품 변경0, 로컬 main HEAD 65286c9817ffff461db07886aa69579bb7a89b53. 보스 경고 지속·취소, 목표 표시, 패배 홀드 등의 실제 Runtime 연동은 별도 제품 작업 승인 후 확인.
