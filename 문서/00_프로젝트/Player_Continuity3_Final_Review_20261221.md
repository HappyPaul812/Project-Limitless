# 2026-12-21 플레이어 구조 재작화 3종 연속성 최종 실물 검수

## 기준
원격 검수 브랜치 codex/art-review-v5-20261218에서 adaaab3529fdb7413b8d742a5ed7dd185f4793f3 확인(ahead1/behind0), 인계 648926c01fd12e6987dc784eddffe3cb8679bc92 당시 HEAD 동일. 이전 STRUCTURAL 실물 ZIP 3종 SHA 기존 기록과 동일; 새 ZIP 내 PreviousStructuralCandidate 및 OfficialSource 각각 기존 ZIP의 시트·공식 PNG와 바이트 동일. AGENTS.md 제17조 준수, 읽기 전용.

## 개별 최종 판정 — 0 PASS / 3 PARTIAL / 0 HOLD

### 지체 여성 투사 — PARTIAL
- PASS: Attack01~04·Skill01~04 기존 구조 개선 8/8 픽셀 완전 보존. Hit01~02·KO01~03 새 차체 및 청금 십자 허브, 앞 캐스터와 발판, 착석, 적발/망토를 통일. 128/64px에서 차체·착석의 실질적 연결 개선, 40px에서 기존의 갑작스러운 큰 머리·차륜 전환 해소.
- 프레임 높이 Attack01~04 78/77/78/79px, Skill01~04 82px, Hit01~02 84/82px, KO01~03 84/77/65px. 동일 접지 y125. Hit/KO 크기 연결 개선.
- 미결: Hit01/02의 팔걸이와 전방 캐스터 금장 외곽이 Attack/Skill과 세부 차이; 특히 Hit02 앞바퀴가 작고 어두워 40px에서 구별 제한. KO01과 Hit02가 둘 다 좌석에서 몸을 숙이는 유사 외곽, KO02~03은 깊이 숙이지만 KO03도 바퀴 높이 이상 머리/몸통이 남아 이전 누운 자세 대비 전투불능 식별성이 약함. 40px Hit02→KO01 및 KO03 정지 상태 구별 보강 필요. 기존 8프레임 퇴행 없음.

### 지체 남성 수호자 — PARTIAL
- PASS: Attack01~04, Skill01~04, Hit01~02, KO01~03 전신 신규 13프레임. 일관된 청금 차체, 캐스터, 발판과 착석, 분리 방패·휠, 동일 접지 y125. Attack/Skill 높이86px 고정, Hit 85/81px, KO85/77/68px. 이전 Hit 차체 전환 문제 개선.
- PASS: Skill02 경고 발광→Skill03 큰 청색 방패 점등→Skill04 복귀. 실제 40px GIF에서 Attack과 구별, 이전 약한 발광 개선.
- 미결: Attack01~04/Skill01·04에서 방패가 몸 측면에 걸려 손이 가려진다. 특히 Attack03/04 검 뻗기 때 후면 손잡이·손 연결 판독 불가, 공식 방패 외곽 및 문장과 차이. KO01~03 방패가 아래로 내려오고 상체가 깊어지며 KO03 검끝은 지면에 가깝지만 차체 착석이 유지되어 40px Hit02→KO01 및 KO03 전투불능 구별이 약함. 보호된 이전 프레임 지정 0(재작화 범위 13), 기능상 차체와 방패 분리 개선 유지, 방패 외곽 크기가 이전보다 작아 40px 비점등 상태 가독성 일부 약화.

### 지적 남성 사수 — PARTIAL
- PASS: 기존 내부 합격 KO01~03 3/3 픽셀 완전 보존. Attack01~04·Skill01~04·Hit01~02 10개 재작화. 적갈색 머리, 녹색 목도리, 흑갈색 금장 갑옷, 청금 망토, 화살통을 KO와 통일. Attack 높이91px, Skill91~93px, Hit91/84px→KO84/70/51px, 동일 접지. Hit02→KO01 머리 비례 연결이 자연스럽고 40px에서 3단계 KO 읽힘.
- 미결: Attack01~04·Skill01~04 신규 금갈색 활이 공식 청금 장식/곡률·크기와 다름. 특히 Attack02/03 40px 활 윤곽·당김이 어두워 작게 보이며 사격04의 점등과 Skill02/03의 청색 효과 대비 기본 사격 자세 식별 약화. Hit01/02 활은 유지되나 KO01에서 사라지는 기존 연출 승계. Attack/Skill 망토 문양과 KO01~03의 금장 외곽 세부 차이, 전체 의상 실루엣 일관성은 실질 개선. 기존 KO 퇴행 없음.

## 기술 검증
실제 F:/Downloads의 3 ZIP CRC 정상, 내부 SHA 143/143(48+51+44). 대상 PNG 39/39 후보 512×512 시트의 128px 셀과 RGBA 동일, 활성 39/39 알파 하단 exclusive125. 직전 대비 변경 셀 10+5+13=28, 기존 개선 11셀 정확 보존, 빈 셀9 동일. 정리 좌표 겹치는 지체 여성 투사 153/153 RGBA 보호.
GIF45개 실제 순차 디코딩(종당15개), 9개 전체 사이클 13 고유 프레임, 120ms×8+160ms×2+250ms×3=2030ms. 128/64/40px 9개 전체 비교판 시각 확인 및 실제 전체 사이클 GIF의 프레임 순서대로 40px 디코딩 프레임 검수. 백그라운드 검수이며 Unity에서 재생/Runtime 전환은 미실행.

| ZIP | SHA256 |
|---|---|
| LIMITLESS_Correction10_Physical_Fighter_Female_CONTINUITY_REVIEW_20261221.zip | c4636ca99f250fac0d12979b3c8c910711fcc06461d70da32a05b76f76ebc022 |
| LIMITLESS_Correction10_Physical_Guardian_Male_CONTINUITY_REVIEW_20261221.zip | 5243031969c736cf5d874b34cccb4b4b36b7a973b05a105aa3670fe1bf89081a |
| LIMITLESS_Correction10_Intellectual_Marksman_Male_CONTINUITY_REVIEW_20261221.zip | 6228a9dc69bbf544e7df87097c563a80866808515cf72f52c718cead65dbcf30 |

## 보호 및 승인
승인 치유사 ZIP SHA e714c7279bca6cc25198476c4a3e4d3b24c63358f39e59809cb97c0e02c59aa3 및 풀린13/13, 보호70/70 SHA 일치. PHASE1~6 원본 SHA956/956 및 50종 ID 확인, HOLD40 대상 외 유지. 승인 몬스터 8/8 ZIP SHA 기존 승인 기록과 직접 대조 일치(마도기신 v2 c0994a9ed5ede7ba7e5df3b87d405db4b3c3d8ce9fe0f1e97f44cdcdee5181e8 포함). 대표 승인 수량 변경 없음. Unity 적용 및 main 병합 없음, 로컬 HEAD 65286c9817ffff461db07886aa69579bb7a89b53.
