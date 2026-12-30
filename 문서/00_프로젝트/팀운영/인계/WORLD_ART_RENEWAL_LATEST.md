## Issue #135 청각 남성 투사 최종 색상 독립 검수 · PARTIAL

[PhotoCraft 최종 색상 납품](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-8184977549)과 동봉 HANDOFF를 확인했습니다. 비교 기준은 직전 FINAL_REDRAW ZIP이며 실제 SHA-256이 동봉 인계의 `e3e5dcb95bdaf7a49c7395cd5055d5e9687261c9bc0af589b4b9f8c8257b9f00`과 일치합니다.

- **색상 일관성 PARTIAL.** Attack 흉갑·망토 금장의 밝은 선과 그림자가 정리됐고, 검날의 자홍색 가장자리와 밝은 중심이 분리됩니다. 128·64px에서 Attack 금장은 넓고 매끈한 선으로, 보호 Skill 금장은 더 밝고 잘게 끊기는 선으로 읽힙니다. Skill 검날의 거친 자홍색 외곽과 공격 프레임의 매끈한 경계 사이에도 차이가 남습니다. 검의 투영 길이, 옆으로 내딛는 자세, 손잡이 가림, 광원에 따른 차이와 Attack03 베기 잔광은 정상 표현으로 봤습니다.
- **형태·보호 PASS.** 재작화에서 개선된 머리·몸통 비례, 검날·가드·장갑 접점을 유지했습니다. Attack 변경 픽셀 524·454·526·493개가 동봉 마스크와 4/4 일치합니다. 전체 알파와 하단 118–127행 RGBA가 4/4 동일하며 알파 최하단 y124를 유지했습니다. Skill 4·Hit 2·KO 3 PNG는 9/9 바이트 동일합니다.
- **GIF 실재생 PASS.** 격리 Edge 무창 재생으로 128·64·40px에서 보정 전 Attack, 후보 Attack, 보호 Skill 9개를 약 5.45초 동안 45회 캡처했습니다. 모든 GIF에서 네 자세가 반복됐고, 40px에서도 검과 동작 방향을 식별했습니다. 프레임당 120ms, 한 주기 480ms, 무한 반복입니다.
- **무결성 PASS.** `F:/Downloads/LIMITLESS_Player_CombatMotion/PhotoCraft/LIMITLESS_Hearing_Fighter_Male_PhotoCraft_FINAL_COLOR_REVIEW.zip` (448,361 bytes). CRC 33개 오류 0, Manifest 파일 크기·SHA 31/31, SHA256SUMS 32/32. ZIP SHA-256 `a2f7c546e87d29860330ee1ac2894899538f4aa3abb9b1cba670489b229a0586`.
- **최초 보완 대상 10종.** 대표 승인 9종 승계 — 지체 남성 치유사, 시각 남성 마도사, 지적 여성 마도사, 지적 남성 치유사, 청각 남성 치유사, 지체 남성 수호자, 지적 남성 사수, 지체 여성 투사, 청각 여성 치유사. 청각 남성 투사 1종 PARTIAL이며 바울 대표의 최종 미술 승인 대기입니다. 승인 9종과 별도 HOLD 40종은 이번 검수 범위에서 제외했습니다.
- Unity 피벗과 실제 전투 타이밍은 별도 런타임 검증 대기입니다. 원화 수정·Unity 제품 적용·main 병합 없이 검수를 마쳤습니다. 로컬 증거는 `Temp/HearingFighterFinalColorReview/`의 `Audit.json`, `Closeup.png`, `PlaybackProof_Independent.json`, `PlaybackSample.png`입니다.

## 청각 남성 투사 최종 부분 재작화 독립 검수 · PARTIAL

Issue #135의 [대표 승인 9종 및 잔여 재작화 지시](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-8184257343), 기획 인계 `351478ba` 및 [최신 납품](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-8184629647) 기준입니다.

- **체형·채색·장비 PARTIAL.** 재작화 Attack 4프레임의 머리와 몸통 비율, 은발·붉은 헤드폰·적금 장비가 보호 Skill에 가까워졌고 40px에서도 같은 인물과 동작을 식별할 수 있습니다. 옆으로 내딛는 자세, 굽힌 무릎, 검의 투영 길이·베기 잔광은 정상 동작 표현으로 판정했습니다. 128·64px 전환에서는 Attack의 굵고 매끈한 흉갑·망토 금장과 어두운 외곽이 Skill의 세분된 금장·자홍색 외곽과 여전히 다르게 읽힙니다.
- **검날과 그립.** Attack 네 장의 검날·가드·장갑 접점은 연결돼 보입니다. Attack02의 검 손잡이 일부가 머리와 어깨 뒤에 가리는 것은 자세에 따른 정상 가림입니다. Attack03의 붉은 베기 궤적은 검날과 구분됩니다. 검의 흰 중심과 붉은 날은 이어지지만, 밝은 자홍색 외곽이 더 강한 보호 Skill과의 경계 표현 차이는 남습니다.
- **128·64·40px 실제 재생 PASS.** 격리 Edge에서 납품 GIF 12개(기존 Attack·후보 Attack·보호 Skill·연속 비교)를 무창으로 재생해 약 5.58초 동안 45회 캡처했습니다. 모든 배율에서 4프레임 및 연속 비교 8프레임의 반복을 확인했습니다. 각 120ms, 4프레임 480ms·8프레임 960ms, 무한 반복입니다.
- **보호·발점 PASS.** 동봉 PhotoCraft 기준 ZIP은 로컬 기준 ZIP과 바이트 동일합니다. Skill·Hit·KO 9/9 PNG 동일. 재작화 4장의 바닥 118–127행 5,120픽셀 RGBA 및 알파 최하단 y124 유지. 20,864 변경 RGBA 픽셀과 마스크 4/4, OpenRaster 합성본 4/4가 일치합니다. 납품에 피벗 메타데이터가 없고 제품 임포트를 수행하지 않아 후보의 Unity 피벗과 실제 전투 타이밍은 미검증입니다.
- **무결성 PASS.** ZIP SHA-256 `e3e5dcb95bdaf7a49c7395cd5055d5e9687261c9bc0af589b4b9f8c8257b9f00`, CRC 62개 오류 0, Manifest 60/60, SHA 목록 61/61.

대표 승인 9종과 별도 HOLD 40종은 기존 판정을 승계했고 재검수하지 않았습니다. 보완 대상 10종 중 **대표 승인 9종, 청각 남성 투사 PARTIAL 1종**입니다. 대표 최종 미술 승인 대기. 원화 수정·Unity 적용·main 병합 없음.

로컬 증거 `Temp/HearingFighterRedrawReview20261229/Review.md`, `Audit.json`, `Closeup.png`, `PlaybackProof_Independent.json`, `PlaybackSample.png`.

# 2026-12-29 / 청각 남성 투사 최종 부분 재작화 — 검수 후보

- Issue #135 최신 PhotoCraft 검수 b409142d 및 대표 결정·기획 인계 351478ba 확인. **대표 승인 9종/HOLD40 보호, 청각 남성 투사 PARTIAL 1종만** 신규 Attack01~04 1회 ImageGen 재작화. 정상 Skill·Hit·KO 9/9 PNG 바이트 동일, Attack 하단 118–127행 총 5,120RGBA 동일, 차분 20,864픽셀/마스크 4/4 일치. 기존 원본 변경 없음.
- 납품: [LIMITLESS_Hearing_Fighter_Male_FINAL_REDRAW_REVIEW.zip](https://chatgpt.com/library?file_id=libfile_1933990e8c3c819191fe90fe141daa4a&account_id=personal) · 4277207 bytes · SHA256 `e3e5dcb95bdaf7a49c7395cd5055d5e9687261c9bc0af589b4b9f8c8257b9f00`. 기준 ZIP SHA `40e99f9667118b26673a0f0c42a1d8cc07e65285068bf212f755fdedbae2c2da` 일치. 비교판 128/64/40px 3장·GIF12·OpenRaster 편집본4·원시 아틀라스/기준 원본 ZIP·Manifest/SHA·보존표 포함.
- FFmpeg 실물 GIF 12/12 반복 디코딩(120ms, 단일 6주기/연결 3주기). Chromium 브라우저 실재생 미검증, Unity runtime/pivot metadata 미검증. 신규 얼굴 방향·금장 및 검격 발광 차이 남아 최종 미술 판정 대기. 원본 덮어쓰기, 승인 9종·HOLD40 수정, Unity 적용 및 main 병합 없음.
- 최신 상세 [후임 인계](Hearing_Fighter_Male_FinalRedraw_20261229.md) 커밋 `03f41573eea7f89483e1ee24e2677ca00fc3e97e`. 다음은 대표/Codex 독립 검수 후 승인이면 별도 적용 발주; 현재 PARTIAL 유지. 기존 이력은 아래 그대로 보존.

---

# 2026-12-18 / Correction10 잔여 2종 5회차 표적 검수

- 시각 남성 마도사: Skill03 원본 장식 픽셀을 Skill04에 등록, Skill01~03 및 비대상 모션 보존. 신규 생성 장식은 연속성 미충족으로 반려/분리. 지적 남성 치유사: 단일 공식 참조 29×71px 성구 원형을 Attack01~04에서 동일 강체 회전/이동·고정 그립 기준(36px/19px) 사용, 기존 손 비투명 픽셀 보호. 기존 Skill 보존(Attack↔Skill 장식 및 정확한 공식 디테일은 검수 필요).
- 2종×1회, 각각 5/5 상한 도달. 실제 후보 5 PNG/4,625 RGBA픽셀/4,063 alpha 변동(무기 ROI 내부). 비대상 27셀·하단4행·그립 기존 비투명 픽셀·513 보호좌표 변경0. PhotoCraft 전환 대상8종 편집0, HOLD40 원본 보존. 대상2 및 문맥2 비교판12/GIF4. 검수 후보이며 제품 적용 Delta0; Unity/main 변경0. 동일 결함 6회째 금지.
- [실물 검수 보고](../Correction10_Final2_v5_20261218.md) `904f7ef453c48069f66e14540bdbd5e983458824`. ZIP `LIMITLESS_Player_CombatMotion_Correction10_FINAL2_v5_TARGETED_REVIEW_20261218.zip` 4,990,774 bytes, SHA256 `f7da5b923ce32cd44c54e86b4e68d28a97a5ecfb22104ef4a41d967c68dc7303`; CRC64/SHA63/Manifest62 검증 완료. 대표/Codex 검수 대기.

---

# 2026-12-18 / Correction10 표적 9종 국소 작화 · PARTIAL

- 최신 기획 발주 `480e0fb3` 확인. 대상별 단일 국소 생성 1회, 총 9종. 30프레임 실제 변경 후보/19,848 RGBA픽셀(반려3 포함), 알파 변화0, 하단4행 변화0, 513 보호좌표 재점유0. 기존 비대상 셀 보존. 지체 남성 치유사 제외(0회). HOLD40 및 기존 원본 변경0; PhotoCraft 미승인 후보 별도 보존.
- 8종 PARTIAL 미승인 후보: 지체 여투사(허브), 지체 남수호자(방패 문장), 지적 여마도사(장식), 청각 남투사(망토 문장), 청각 여/남 치유사(성구 장식), 시각 남마도사(Skill04 장식), 지적 남치유사(성구). 지적 남사수 KO 의상/실루엣은 반려, 별도 저장. 기존 PARTIAL10/HOLD40 유지, 제품 Delta0. 5회 상한 7종 동일 결함 추가 발주 금지, 4회 2종 별도 발주 없이는 추가 작업 금지.
- [실물 검수 보고](../Correction10_Targeted9_20261218.md) `1643ec93ae4fbc61b536b08e555865d87f8bcb65`; ZIP `LIMITLESS_Player_CombatMotion_Correction10_TARGETED9_PARTIAL_REVIEW_20261218.zip` 18,150,528 bytes, SHA256 `8772518cfee93fb8e65c5720609e5b754f435ad91416784f8fe73fbadca53e31`. PNG 비교판39, GIF13, ZIP CRC179/SHA178/Manifest177 검증. 대표 및 Codex 검수 대기. Unity/main 적용 금지.

---

# 2026-12-16 / Correction10 후속 표적 작화 · PARTIAL

- Codex 7356325d 및 PhotoCraft 7554c314 실물 확인. PhotoCraft v3 ZIP CRC21/SHA20/Manifest19 PASS, 승인01=기존 v9 RGBA, 후보01→v2 02의 40px 하단 IoU 54.8→99.2%, 전체 54.3→88.2% 재현. 기존01 및 비공격 셀 보호, 미승인 후보와 v2 진행 컷 별도 보관. 대표 승인 전 교체 금지.
- 신규 ImageGen 실제 작화 6종29 프레임(캐릭터별 1회), 전부 검수 전용으로 분리. 지체 여투사/지적 여마도사/시각 남마도사/지적 남사수 PARTIAL 후보, 지체 남수호자/청각 남투사 반려. 동일 결함 반복 상한에 따라 추가 반복 중단. 제품 Delta0. 기존 PARTIAL10/HOLD40, 실측 513좌표 재점유0. 비교판51+PhotoCraft3, GIF17+PhotoCraft1, CRC209/SHA208/Manifest207. Unity/main 변경0.
- [실물 후속 보고](../Correction10_Followup_PARTIAL_20261216.md) `845e60266e6c6b866fb1e12fbda1b915823eb313` · ZIP `LIMITLESS_Player_CombatMotion_Correction10_FOLLOWUP_PARTIAL_REVIEW_20261216.zip` (18542298 bytes, SHA256 `dd99482403a468676acda30b08074a5f8ed2201cf3fc73afd6cfa832a24a9eeb`). 대표 승인 대기.

---

# 2026-12-15 / Correction10 v9 공식 부품 기반 국소 보완 PARTIAL

- 1f00591d 조회422. 불량 전체 생성판 폐기. 공식 Physical_Healer_Male PNG API 실제 디코딩 및 측면 허브 크롭(팔레트 양자화 파생본), 고정 허브/수작업 포크·차축 지지부 사용. 7종18 PNG 실제 RGBA11,561px/7시트/9GIF. 기존 성구 유지, 청각 투사 Attack04 중복 칼날 제거, 사수 KO03 폭, 수호자 KO03 위치, 기타 그립·망토 국소 보완.
- [실물 보고](../../Player_CombatMotion_Correction10_v9_OfficialParts_PARTIAL_20261215.md) e9ee0b1c5792a90cd6c1b9a8a134048cf612ca52. ZIP LIMITLESS_Player_CombatMotion_Correction10_v9_TARGETED_REVIEW_20261215.zip / 4743197 bytes / SHA256 bc0cb957f9d600b4f19f923a6f0519d98797d5099b2fbe2f85ece6993380135c / CRC111 SHA110 PASS. 정상94셀, GIF 비대상 RGBA, 기존 투명화 변경 대상 좌표 보호. 128/64/40px 비교 포함. 공식 전체 차체·방패/VFX·의상/장식 최종 미술 미결. PARTIAL10/HOLD40 유지, Unity/main 변경0.

---

# 2026-12-15 / Correction10 v8 무기 연속성 PARTIAL

- Codex2297a2cc 원격 조회422. 불량 전체 생성판 폐기, v7 기반 고정 무기 국소 작화6종15 PNG/8832px/6시트/7GIF. 청각 투사 Skill02~04 동일 검 및 망토 보완, 지체 수호자 Skill03 검 복원, 지체 투사 Skill02 검/허브, 시각 마도사 Skill04 실제 변경. 정상115 PNG/81셀, 투명화513좌표, 치유사 전체 보존. [정식 보고](../../Player_CombatMotion_Correction10_v8_WeaponContinuity_PARTIAL_20261215.md) fb58e988da7eaabf36387c4170c3ab79579ab87b.
- ZIP LIMITLESS_Player_CombatMotion_Correction10_v8_TARGETED_REVIEW_20261215.zip / 3764211 bytes / SHA256 cfc4f681bdd35337b6645370f662b6473764d3a8a0f87cd12b2fa00d90cb0b35 / CRC97 SHA96 PASS. 128/64/40px 비교판 포함. 지체 치유사 공식 차체 HOLD, 나머지 미결 원장 참조. PARTIAL10/HOLD40 유지, Unity/main 변경0.

---

# 2026-12-15 / Correction10 v7 잔여 작화 PARTIAL

- Codex67c49154 원격 조회422, 공개 원장 및 대표 지시 기준. 치유사2종+기존 PARTIAL6 대상 중 7종15 PNG 실제 변경 22,790px/7시트/9GIF. 신규 짧은 머리 사수 KO3컷, 기타 국소 보완. 시각 남성 Skill04 분리 알파 조각 미검출 및 정확 좌표 미확보로 무수정. [정식 보고](../../Player_CombatMotion_Correction10_v7_Targeted_PARTIAL_20261215.md) 68a5e57bf4720bd9fe4d841e44213c3b9d8a9ee6.
- ZIP LIMITLESS_Player_CombatMotion_Correction10_v7_TARGETED_REVIEW_20261215.zip / 4800531 bytes / SHA256 cc82fef0ebaec29e6a5936a3cb44457c1fd0d1247c89804abdb8d398b8829ee1 / CRC86 SHA85 PASS. 정상115 PNG/97셀/기존 제거513px 및 치유사 Skill·청각 남성/지적 남성 치유사 보호. 공식 온라인 비교, 오프라인 원본 미동봉. 차체·방패·VFX 및 미술 일치 검수 미결. PASS0/PARTIAL10/HOLD40/FAIL0. Unity/main 변경0.

---

# 2026-12-15 / Correction10 v6 Attack 국소 보완 PARTIAL

- Codex58f069f6 조회422, v5 실제 PNG 자체 확대/알파 분석 좌표로 보완(원장 좌표 미확보). 12 PNG 실제 RGBA301px(알파 제거235), 시트4/GIF4, 비대상40 PNG/52셀·Skill 전체·투명화176좌표 보호. 손 접점 국소 음영·분리 잔재 및 좌석 접점 보정; 기존 성구·바퀴·등받이 유지. [실물 보고](../../Player_CombatMotion_Correction10_v6_HealerAttack_PARTIAL_20261215.md) 2d446ec4a44901aa5ec6dd0da1a3a4bc053dd918.
- ZIP LIMITLESS_Player_CombatMotion_Correction10_v6_HEALER_ATTACK_REVIEW_20261215.zip / 3147934 bytes / SHA256 8ba8370af41190a2268e8b55663125ac352ce51732ee5473d0011b665095981e / CRC66 SHA65 PASS. 공식 온라인 비교 및 실제 전후/접점 확대판. 공식 측면 차체 완전 일치 HOLD, 손·자루 연속성 미술 검수 필요. PASS0/PARTIAL10/HOLD40/FAIL0, Unity/main 변경0.

---

# 2026-12-15 / Correction10 v5 치유사 Attack 집중 보완 PARTIAL

- a12221b0 원격 조회422, 대표 발주 기준 v3+v4 실물 대조. 치유사4종 지정 Attack11 PNG 실제 수정 46,684 RGBA 픽셀, 시트4/GIF4 갱신. 청각 남녀 고정 성구, 지적 다각형 성구 및 손상된 몸체 복원, 지체 Attack01 휠체어/착석 고정(바퀴 지정 영역 diff0). [실물 보고](../../Player_CombatMotion_Correction10_v5_HealerAttack_PARTIAL_20261215.md) 23d4cffdbc7935bfecec6bbb1dee4b98655967e5.
- ZIP LIMITLESS_Player_CombatMotion_Correction10_v5_HEALER_ATTACK_REVIEW_20261215.zip / 2897975 bytes / SHA256 59a081b55751d7d2d9562ce30fd17db65a378f732482f4588334b3289c584b7e / CRC59 SHA58 PASS. 비대상41 PNG/53셀 및 v4 Skill 행/GIF 유지, 투명화176좌표 유지. 공식 API 시각 확인4, 오프라인 PNG 미동봉. 미술 검수 및 Skill 미결 유지. 기존 PARTIAL10/HOLD40, Unity/main 변경0.

---

# 2026-12-15 / Correction10 v4 스킬 성구 고정 표적 보완 PARTIAL

- 대표 추가 지적 Hearing 남성 Skill03/04 및 Intellectual 남성 Skill02~04만 실제 게임 PNG 수정. v3 기준 신규 RGBA5,154px/5 PNG/2시트/2GIF. 기존47 PNG, 정상 시트27셀, GIF 비대상 RGB, 제거176좌표 보호. 기존 성구 머리 고정 및 자루 작화, 손 기준 회전·이동. 생성 전체 시안 미채택.
- [정식 보고](../../Player_CombatMotion_Correction10_v4_SkillFix_PARTIAL_20261215.md) d48e90346420d4b8f0345d65fc9ab1af47e38bee. 실제 델타 ZIP LIMITLESS_Player_CombatMotion_Correction10_v4_HEALER_SKILL_FIX_PARTIAL_REVIEW_20261215.zip SHA256 e2ef7d3d5bd4d560d0f7f281d6f5b0a3246445db599056df46bb964d2bc285e0. v4 기존14프레임 세부 보완 및 미술 승인 미결. PASS0/PARTIAL10/HOLD40/FAIL0, Unity/main 변경0.

---

# 2026-12-15 / Correction10 v3 치유사4종 실제 신규 작화 PARTIAL

- 04f311ab 원격 조회422, 대표 제공 지적 기준 v2/12-11 실물 대조. 공식 4종 API 시각 확인, 오프라인 다운로드 불가. 신규 작화5 실제 활용, 14 PNG RGBA 변경69,684px, 38 PNG 바이트 동일, 4시트 비대상50셀 동일, 5 GIF 갱신/11 유지/정상 RGB diff0. 지체 Skill02–04 성구 국소 신규 작화, 휠체어/몸체 기존 유지. [실물 보고](../../Player_CombatMotion_Correction10_v3_Healer_PARTIAL_20261215.md) b0e94298e1ef4d028630e20bd1ccae30106a7ba1.
- 실제 ZIP LIMITLESS_Player_CombatMotion_Correction10_v3_HEALER_REVIEW_20261215.zip / 11407094 bytes / SHA256 73299344776f9fe2c622607f85a3aba01dbdca69732fdc1211da67a215b9edfe / CRC119 SHA118 PASS. 공식 온라인 비교 HTML, 실제 전후 비교8, 변경원장. 기존 제거176좌표 재등장0/범위 외337 보호. 미술 승인/정확 성구·외형/프레임 연속성 검수 남음, PASS0/PARTIAL10/HOLD40/FAIL0 유지. Unity/main 변경0.

---

# 2026-12-15 / Correction10 신규 성구 작화 파일럿 PARTIAL

- 이미지 생성 기능 실제 작동. 청각 남성 치유사 Attack02/03 신규 성구 작화 국소 적용, 기존 몸체·발점 및 정상 프레임 보호. PNG2/시트1/GIF1, 비교판 및 검수 ZIP 제작. [실물 보고](../../Player_CombatMotion_Correction10_StaffArt_PARTIAL_20261215.md) c908039813373c036849c972ad3cfd17c0b38497.
- ZIP LIMITLESS_Player_CombatMotion_Correction10_STAFF_ART_PARTIAL_REVIEW_20261215.zip / SHA256 636fc0a05ebf3b5fea8fe486c208ab3e0b1fd7d9d5c41a53a9b79c53904cb7a1. 성구 공식 일치 및 연결 검수, 나머지9종 작화 미결. 기존 PASS0/PARTIAL10/HOLD40/FAIL0 유지. Unity/main 변경0.

---

# 2026-12-15 / Correction10 최종 작화 — 작업 게이트 HOLD

- 최신 기획 d7d5cb07 / 픽셀 보완99518f6f / 마감2d95ed48 / 공개 원장3cb30e2a 직접 확인. 기존 RECOVERY50 및 PIXEL_CLEANUP_PARTIAL ZIP 실물 SHA256 정본 일치. 공식 원화10종 GitHub base64 PNG 응답 및 blob SHA 확인, 컨테이너 저장 및 전수 육안 비교 미실시.
- 이미지 생성/편집 기능 미제공으로 대표 지시대로 HOLD 즉시 보고. 신규 작화0/수정0/최종 ZIP0. [정식 보고](../../Player_CombatMotion_Correction10_FinalArt_HOLD_20261215.md), commit 0e423a3f224dce953887a91a83d2a404878bcbf9.
- PASS0/PARTIAL10/HOLD40/FAIL0 유지. 기존 기술 PASS6종10 PNG/513px·시트6/GIF7 및 수정완료2종/HOLD40/공식50/800/Unity/main 변경0. 실제 작화 가능한 환경에서 표적 보완. 단순 픽셀 제거 반복 금지.

---

# 2026-12-11 / Correction10 — 실제 분리 픽셀 보완 PARTIAL

- 기획 21c3caeb 및 Codex 원장 3cb30e2a 직접 확인, PARTIAL10 정확 ID 확보. 기존 RECOVERY50 Correction2 ZIP 실물 SHA 일치.
- 6종 10 PNG의 분리 픽셀 513개 제거, 시트6/GIF7 갱신, 정상 영역 RGBA 및 GIF 디코딩 RGB/시간 동일. [정식 실물 보고](../../Player_CombatMotion_Correction10_PixelCleanup_PARTIAL_20261211.md), commit 99518f6f6a77197ba6d65a0f1a6c37c3f1e0d79d.
- 실제 납품 LIMITLESS_Player_CombatMotion_Correction10_PIXEL_CLEANUP_PARTIAL_REVIEW_20261211.zip / 1766886 bytes / SHA256 7530bc3736c5caf12a3893309e3eb224ecdb3133a7124ffb77a50a41ae874b75 / 39 entries, CRC/SHA PASS.
- 신규 이미지 생성 도구 없음 및 공식 원화 바이너리 컨테이너 확보 실패: 무기·머리·휠체어 재작화0, 공식 원화 합성 비교판 미제작, 최종 Correction10 ZIP 미완성. PASS0/PARTIAL10/HOLD40/FAIL0 유지. HOLD40/기존 Correction2/공식50/800/Unity/main 변경0.

---

# 2026-12-11 / 플레이어 전투 모션 Correction10 — 작업 게이트 HOLD

- 기획 0afe545a 및 [Codex RECOVERY50 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7615178555) 확인. 50 확보/미납품0/중복0, PASS0/PARTIAL10/HOLD40/FAIL0. e558c139 원격 조회 422(로컬 미푸시); 로컬 Temp/PlayerCombatMotionRecovery20261211/ 미결 원장 미확보, 나머지8 ID 추정 금지.
- 명시된 남성 치유사2 실제 기존 PNG 및 공식 main 원화 재확인. 청각 Attack02/03 검 형태, 04 지팡이 형태 불일치 후보; 지적 Attack02 검, 03 무기 형태/소실, 04 고립 조각 후보. 상세 [정식 보고](../../Player_CombatMotion_Correction10_Blockers_20261211.md), commit f8e5c0d82254ad2c5dd9bd1258766f27408eff86.
- 신규 이미지 생성 기능 사용 불가, 신규 작화0/수정 프레임0/최종 Correction10 ZIP 미제작. 다음: 실제 Codex 10종 ID·프레임 원장 확보 후 지정 범위만 작화 수정. 기존 정상 프레임·수호자 Attack02/03·투사 KO03 수정본·HOLD40·공식50/800·Unity/main 보호, 변경0.

---

# 2026-12-11 / 플레이어 전투 모션 후보50 복구 및 표적 재분리2종 — PARTIAL

- 기획 1ba776ac 및 [Codex Issue135 검수](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7613705093) 확인. 99baae02 로컬 미푸시, 정확한 미납품15/PARTIAL 잔여3 ID 미확정. Codex 기준 35/15, PARTIAL7/HOLD28/FAIL15/PASS0 유지. [실제 복구·보완 보고](../../Player_CombatMotion_Recovery_Correction_PARTIAL_20261211.md), commit 513f79845ef9ef678d7bac795eba30890df9a6e6.
- 기존6 ZIP 실물 원본 바이트 그대로 회수, 50종/650 RGBA 후보, 중복0, CRC 검증. ArchiveInventory 및 50행 현황표, 로컬4 ZIP SHA256 대조용 읽기 전용 IdentifyMissing.py 포함. 신규 미납품15 원화 제작 아님. 정확한 로컬 원장 대조 후 누락분만 복구 가능, 기존 HOLD 보호.
- 공식 원화2 재확인, 기존 생성판에서 Hearing_Guardian_Female Attack02/03, Heartscar_Fighter_Male KO03 재분리. 3 PNG+시트2+GIF2+전후 비교판. 시트 변경 셀 외 픽셀 동일. 외형/키잉 미술 검수 필요, 치유사2 무기 변화 미해결, 공식 원본 PNG/공식 비교판 미동봉. 현재 신규 이미지 생성 불가. 신규 제작0, HOLD28 및 원본6 ZIP 변경0.
- 실제 대화 ZIP LIMITLESS_Player_CombatMotion_RECOVERY50_Correction2_PARTIAL_REVIEW_20261211.zip / 62618352 bytes / SHA256 c33569e16f5c49cc8fa5cfee56babbe9f2eabd310ec47e7b6bb436d73071e621 / 24 entries CRC/SHA PASS. 최종 Missing15_Correction7 ZIP 미완성. Unity/main/동료/기존50/800 변경0.
- 다음: 실제 Codex 원장과 복구 후보 해시 대조, 미납품15 및 PARTIAL7 확정, 치유사 무기 및 잔여3 표적 작화 검증. 전체 승인/적용 금지.

---

# 2026-12-09 / 플레이어 전투 모션 1차 10종 제작 초안 — ART HOLD

- 대표 후속 지시로 10종 제작 확대. 공식 PNG 10종 GitHub 실제 시각 확인 및 Git blob/SHA256 10/10. [초안 납품 및 HOLD 보고](../../Player_CombatMotion_PHASE1_10_Draft_20261209.md), commit a492fbe12871d29219be83f9cdd0a85727753a58.
- 신규 생성 통합판에서 독립 128 RGBA 후보130(픽셀 해시 고유130), GIF40 프레임수 정상, 512 시트10, 정적 128/40px 검토판. ZIP188개/10785499 bytes/SHA256 6658487744b70f616541407111c7e103d070a07e78883f668deb5cf6fbccc2c0, CRC/SHA 검증 PASS. 파일 LIMITLESS_Player_CombatMotion_PHASE1_10_DRAFT_REVIEW_20261209.zip, 대화 납품용.
- DRAFT_ART_HOLD_NOT_UNITY_APPLIED: 원본 PNG 미동봉, 원화 충실도·투명 경계·저해상도 확대·사수 Skill 인접포즈 분리 2쌍 미결. 정식 원본 비교판/실게임 검증 미완. 파일럿 미술 승인 전 40종 확대 금지. 기존50/800·동료·Unity/main 변경0.

---

# 2026-12-09 / 플레이어 전투 모션 PILOT5 공식 원본 조사 — 제작 HOLD

- 기획 [104a5edd](https://github.com/HappyPaul812/Project-Limitless/commit/104a5edd21fa151a3e275f8675b8d29d31a0eebb) 확인. 길 매개체 강화 외형 취소. 지정 5종 실제 원본 PNG 시각 확인 및 Git blob/SHA256/IHDR 512×512 RGBA 확인 5/5. [원본 감사 및 모션 후보](../../Player_CombatMotion_Pilot5_SourceAudit_20261209.md), commit 9fd39025a066da6bd2255807428a06b3bf1b1932.
- SOURCE_VISUAL_CHECK_5_OF_5 / NEW_MOTION_ART_HOLD / NOT_UNITY_APPLIED. 세션 신규 포즈 이미지 생성 기능 없음 및 컨테이너 GitHub 원본 파일 다운로드 DNS 실패. 신규 프레임 0/65, GIF 0/20, 검수 ZIP 미제작. 이동 시트 단순 변형으로 신규 전투 모션을 가장하지 않음.
- 다음: 해당 원본 바이트 확보/해시 대조 후 좌향 Attack4/Skill4/Hit2/KO3 독립 제작 및 검수. 파일명 LIMITLESS_Player_CombatMotion_PILOT5_REVIEW_20261209.zip. 파일럿 승인 전 잔여45종 금지. 기존50시트/800 Sprite·월드·동료·Unity/main 보호. 이번 기록 외 제품 변경0.

---

# 2026-12-08 / 도움말 UI 게임용 독립 부품 검수 납품

- 대표 v2 승인 및 Codex 35c55704 [검수 전문](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7511944471) 기준. [상세 납품 c23a3a13](https://github.com/HappyPaul812/Project-Limitless/commit/c23a3a1316aa82b3ab7aceb1ff02c16111709906).
- 승인 v2 ZIP 실물 SHA 일치 및 동봉, 기존 원본56 byte/Git blob/SHA256 KEEP, 신규 무문자 RGBA8+스크롤 손잡이 상태 파생3, 총67. 16:9·16:10 각22 조립판 및 승인 납품본과 비교44/44 픽셀 일치. 제목·본문·8분류·은행/준비중 안내·등급 예약 보호. 공식 문장5 고정 경로/blob 확인, 전체 PNG 미반입. Codex Help_Rebound_v2 덮어쓰기 금지, 원본 추출/별도 조립 도구 제공, 48px 견본 제품 사용 금지.
- LIMITLESS_Help_UI_COMPLETE_REVIEW_20261208.zip 145295126 bytes SHA256 222aa8a5cc345498d465c886afd83d6e3638253b431343158be3f143d21c3c04. CRC182/Manifest180/SHA256SUMS181/PNG163 PASS. Review46, 비교44. 대화 납품, 원격 바이너리 업로드 아님.
- UI_PARTS_OFFLINE_QA_PASS / OFFICIAL_FULL_SYMBOL_LOCAL_REBIND_PENDING / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. 실제 조작·거래·출시 표시 검증 별도. 다음 Codex 최종 부품 및 공식 재합성 검수 후 대표 미술 승인. Unity/main/제품 변경0.

---

# 2026-12-08 / 도움말 UI v2 최종 표적 보완 납품

- 대표 발주 및 ea3dafd5/ee9ef36a/9848ec17, Codex af4186ba [검수 전문](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7511366028) 기준. [상세 납품 55f44f7a](https://github.com/HappyPaul812/Project-Limitless/commit/55f44f7a34f390d6c68c1e951145568b97cff246).
- 원본 v1 실제 ZIP SHA 일치, Art56 및 문장 견본5 바이트 KEEP, 기존 8분류·제작목적 본문 보호. 상단 제목 복원, 루미테라 은행 입출고/은행 확장과 가방 확장 준비중 분리, about 하단 및 타이틀 우상단 등급정보 예약(특정 등급/마크 생성0). 기존 12개 대상 화면 변경 영역 외 픽셀 보존, 두 화면비 비교10. 실제 타이틀 원본 동봉, 16:10 fit 정적 시안.
- LIMITLESS_Help_UI_v2_TARGETED_CONCEPT_REVIEW_20261208.zip 64900553 bytes SHA256 c5788802a0d88a8c4b18dfddd272d3df3cbd901836ba46f5e0e2e5fe8fa7f993. CRC139/Manifest137/SHA256SUMS138/PNG126 PASS. 대화 납품, 원격 바이너리 업로드 아님.
- TARGETED_CONCEPT_OFFLINE_QA_PASS / CODEX_FULL_SYMBOL_COMPOSITE_LOCAL_ONLY / USER_CONCEPT_REVIEW_PENDING / NOT_UNITY_APPLIED. Codex 로컬 공식 문장 재합성본 미반입·덮어쓰기 금지. 실제 은행 거래/저장/입력·타이틀 앵커·출시 표시 규정 검증 별도. 다음 Codex 최종 표적 검수 및 대표 시안 승인. Unity/main/제품 변경0.

---

# 2026-12-08 도움말 통합 UI 시안 납품

- 상세 기록: [Help_UI_Concept_20261208.md](../../Help_UI_Concept_20261208.md), commit 811bd38a.
- 기획 21a2c9c1 기준 8개 분류 + 제작 목적 별도 선택 열람. 기존 오른쪽 Help 진입점 유지, 통합 화면 신규 설계. 16:9·16:10, 장문 스크롤 및 조작 상태 비교 포함 50장.
- 기존 원본 56종 Git blob 일치, 공식 길 문장 5종은 축소 견본이며 전체 원본 연결 재검수 대기. 장비/은행/제작/확장 준비 중 표시.
- LIMITLESS_Help_UI_CONCEPT_REVIEW_20261208.zip / SHA256 eb246655be9b2624327a87740d4f525972fe2e1872c65bb21fd4179c92b7318d. CRC 121, Manifest 119, SHA256 120 검증 PASS.
- CONCEPT_ONLY / FULL_RES_SYMBOL_REBIND_PENDING / USER_CONCEPT_REVIEW_PENDING / NOT_UNITY_APPLIED. 실제 입력 미검증. 기존 원본과 Unity/main 무변경.

---

# 2026-12-08 / 전투 UI 게임용 독립 부품 납품

- 대표 승인 v2 및 [Codex c2071d5e 검수 전문](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7508231436) 기준. [상세 납품 07d8f243](https://github.com/HappyPaul812/Project-Limitless/commit/07d8f2431b0773ee51febcc475ec3066d1e67507).
- 기존 승인70 바이트 그대로 Git blob/SHA256 대조, 추가 공식4(냉기3/설빙의 폭군 Idle4), 신규 투명 RGBA18/파생2 = 총94 아트. 승인 v2 ZIP 전체 그대로 동봉. 24상태×2 화면비 독립 조립48, 비교48, 부품/조작2, 배치2167 경계 PASS. 기존 원화 재제작0.
- 기존 전투 및 Main28 화로/보상/패배 자동복귀 계약 보호. 동일 늑대2 및 사수별 소유자, 독립 HP·턴·파티 슬롯 추가0. Chapter4 동력 차단 승인 신규/미구현 6상태.
- Codex 최신 로컬 공식 합성판 미반입/덮어쓰기 금지, 미엘/주인공/마도기신/Chapter4 배경/아이템 명령 atlas/Main28 IceBackdrop 및 KeyPose는 연결 미결. 공식 원화 전체 합성 PARTIAL, 정적 조립과 런타임 검증 구분.
- 납품 LIMITLESS_Battle_UI_COMPLETE_REVIEW_20261208.zip 100602574 bytes SHA256 78e8bf3d6e2ef31d384031ee46247451defb520d223476e99b8e789d85d8f3cc. CRC204/Manifest202/SHA256SUMS203/PNG192 PASS. 원격 바이너리 업로드 아님.
- OFFLINE_PARTS_QA_PASS / ORIGINAL_ART_COMPOSITE_PARTIAL / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. Unity/main/제품/Save/UserData 변경0. 다음 Codex 표적 검수 및 대표 미술 승인.

---

# 2026-12-08 / 전투 UI v2 표적 보완

- [Codex 83ee5630 검수 전문](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7506763696) 직접 확인(로컬 미푸시 커밋 원격 조회 불가). [상세 납품 73b51042](https://github.com/HappyPaul812/Project-Limitless/commit/73b510423ad01f18bb34e302fdd564cea8af2376). 기획 정정0233859f 및 승인 상세 정본 확인.
- 사수 주인공/세린 동일 늑대 각각 장착, 공식 Wolf_sheet frame0/4 전장 동시 표시 및 소유자 명시. 정적 읽기 전용 표시 제안, 독립 HP/MP/턴/파티/스킬 슬롯/타깃/AI 없음. 신규 원화0.
- Chapter4 마도기신 동력 차단 승인 신규/미구현 6상태×2 화면비. 예고 중 행동 가능 아군 행동1, 자원비용0, 예고당1, 방출 취소 완료와 방출 불발 후 노출 직접2회 +25% 구분, 잔여1 및 적 행동 중 불가. Main28 화로/기존 도망 제한 보호. 신규 보스·전장 원화 미확보 연결 자리.
- v1 ZIP 119개 전부 바이트 보호, 기존 원본70 Git blob 및 SHA 일치. 43 기존 Review 유지, 22 신규 Review +2 alpha overlay. 이전 v1 dual 양 화면비 마스크 외 픽셀 동일 시험. Codex 최신 로컬 공식 원화 재합성판 미반입, 절대 덮어쓰기 금지. 레이아웃 육안 검수 후 별도 출력 오버레이 도구, 최신 로컬 실물 검증 HOLD.
- 대화 ZIP LIMITLESS_Battle_UI_v2_TARGETED_CONCEPT_REVIEW_20261208.zip 34813890 bytes SHA256 42284cf4dd5d98ccef745a3d3ee2a1892fcaeffd4f78d64ffab950a70e5ff20a, CRC149/Manifest147/SHA256SUMS148/PNG137 PASS. 원격 바이너리 업로드 아님.
- TARGETED_CONCEPT_QA_PASS / CODEX_OFFICIAL_COMPOSITE_LOCAL_ONLY / USER_CONCEPT_REVIEW_PENDING / NOT_UNITY_APPLIED. 기존 전체 재제작0, Unity/main/제품/기획/Save/UserData 변경0. 다음 Codex 표적 검수, 대표 승인 및 제품 부품 제작 별도.

---

# 2026-12-08 / 전투 UI 통합 리뉴얼 시안 납품

- 대표 발주 및 기획4515b801, 고정 제품491df250 대조. [상세 보고 c9a1e36f](https://github.com/HappyPaul812/Project-Limitless/commit/c9a1e36f713ddb3bc06c321b364d911afe718555). 로컬37f6c5fc 직접 조회 불가.
- HP/상태/조건부 MP 상세, 적6/아군3, 턴 순서, 행동 명령·6스킬·소모품·유효 대상/전후열, 투사 기세·사수별 습격, 승리/패배/보상 기존 계약 보호. 패배1.2초 자동 복귀, Main28 화로, 보스 도망 제한, 입력 잠금, 별도 펫 턴·HP·슬롯 없음. 동종 펫 소유자 요약은 읽기 전용 표시 제안.
- 기존 Git 원본70개 실물 바이트 일치. 43 Review PNG(18상태×2, 재현2, 전후2, 개요2, 조작1). 1280×720/800. 코드 기반 기존 화면 재현, 합성 표본값. 주인공·미엘·보스 및 일부 아이콘은 원본 미반입으로 연결 자리/문자, 전체 합성 HOLD. 원화 재제작0.
- 대화 납품 LIMITLESS_Battle_UI_CONCEPT_REVIEW_20261208.zip 31024811 bytes SHA256 4fd9329f7160a21a61615cfdcb692ec60ee7173ea90f50b2647d121e06a58538. CRC119/Manifest117/SHA256SUMS118/PNG113 검증 통과. 원격 바이너리 업로드 아님.
- CONCEPT_ONLY / OFFLINE_FILE_QA_PASS / ORIGINAL_ART_COMPOSITE_PARTIAL / USER_CONCEPT_REVIEW_PENDING / NOT_UNITY_APPLIED. 다음 Codex 원본 합성 및 정적/실기 별도 검수, 대표 시안 승인 후 독립 부품 제작. Unity/main/제품/기획/Save/UserData 변경0.

---

# 2026-12-08 / 잡화·스킬 상점 UI 최종 표적 보완

- [Codex a6257f39](https://github.com/HappyPaul812/Project-Limitless/commit/a6257f39068b0a722093b1b80f3856d3762db26e) 기준 유일 미결 클릭 안내 복원. [상세 보고 8413c3fa](https://github.com/HappyPaul812/Project-Limitless/commit/8413c3fa708e593a5a586edc48c051578931f456). 기존 키/패드/휠, 잡화 신규 스크롤 표기 유지. 491df250 코드 onClick 등 대조, 로컬 37f6c5fc 원격 확인 불가.
- 이전 납품본으로 54개 화면/비교판의 안내 영역 밖 픽셀 완전 일치 및 UI71+파생4/공식26 바이트 유지 테스트. 하렌 미래 영입/상태판 보호. 16:9/16:10 비교4/확대4는 이전 납품본 기준.
- Codex 공식5 재합성 ZIP SHA256 5bf3572ad8273828a00a9940c44eb2bfeaea2ba84d0e7a0134e1eba3ab69d02e 자체 미반입. 델타 도구는 해당 정확한 SHA 및 공식5 Git blob/공식26/UI75/기존 픽셀 검증 후 별도 결과 ZIP에 안내만 수정, 실제 비교4/Manifest/SHA/PIXEL_QA 생성. 불일치 중단. 실제 로컬 적용 HOLD.
- 대화 납품 LIMITLESS_General_Skill_Shop_UI_FINAL_TARGETED_REVIEW_20261208.zip 816586 bytes SHA256 26b3d20eab8de8e50a412faa6664acde24a60397ad55b7e0be93d6adb8cda404 CRC93/Manifest91/SHA256SUMS92/PNG87 통과. 표적 델타, 완성 재합성본 아님. 원격 바이너리 업로드 아님.
- TARGETED_DELTA_QA_PASS / CODEX_RECOMPOSED_APPLY_PENDING / NOT_UNITY_APPLIED. 다음 Codex 로컬 재합성본 적용 및 최종 검수. 신규 원화/Unity/main/제품/기획/Save/UserData/Discord/#85 HOLD 변경0.

---

# 2026-12-08 / 잡화·스킬 상점 게임용 UI 독립 부품 납품

- 대표 승인 시안 및 [Codex cdfb1087](https://github.com/HappyPaul812/Project-Limitless/commit/cdfb108778e7d4d2218c0b5da09207772a532c59), 제품491df250. [상세 납품 보고 29c81c98](https://github.com/HappyPaul812/Project-Limitless/commit/29c81c98b695983575ac8a39ba9aceca499944d8).
- 승인 원본 71종 고정 Git blob 바이트 일치, 독립 청색 포커스 합성 파생4, 총 RGBA75종. 시안 원본12 보존, 기존 장비 상점 재제작0. 58 정적 Review PNG(두 화면비 48, 비교8, 상태2). 신규 정렬 버튼 외형은 비활성·미구현. 가방·확장권·만석·스택 및 분류/스크롤 계약 별도, 6슬롯/강화 승계·실제 상품/동료 구매 및 저장 보호. 하렌 미래 영입만 별도, 직업/상품/가격 미지정.
- 공식 원화26 실제 바이트 검증(스킬15 및 아이템·화폐·하렌 등11), 기존 Codex 로컬 전체 합성 ZIP 미확보. 폴/미엘/태온/세린 원본 및 냉각약 총5 미반입. 검수 미리보기 및 연결 자리 제품 사용 금지. 고정 git show 재합성 도구 포함, 로컬 실행 미검증.
- ZIP LIMITLESS_General_Skill_Shop_UI_COMPLETE_REVIEW_20261208.zip 14175099 bytes SHA256 e5cfe253f362452ae959606c3c41e37ffb04d251dca7b1fbe3deb4948c5a9240. CRC178/Manifest176/SHA256SUMS177/PNG164/UI RGBA75 통과. 대화 납품, 원격 바이너리 업로드 아님.
- UI_PARTS_FILE_QA_PASS / ORIGINAL_ART_COMPOSITE_PARTIAL / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. 다음 Codex 원본5 재합성 및 실제 화면/입력/거래 후속 검수. Unity/main/제품/기획/Save/UserData/Discord/#85 HOLD 변경0.

---

# 2026-12-08 / 잡화·스킬 상점 통합 UI 시안 납품

- 대표 직접 지시, 기획 ac5c2cc4/제품 491df250/가방 정본 8cb1ec85 대조. [상세 보고 7bc22d2c](https://github.com/HappyPaul812/Project-Limitless/commit/7bc22d2c38ea49d30b19c72c7d405e5431d87291).
- 현행 잡화 구매·판매·수량 및 스킬 캐릭터별 구매/재확정/6슬롯 강화 승계 계약 조사. 승인 가방 60~120, 확장권, 20개 다중 스택, 만석/분류/잡화 스크롤 신규 연결은 미구현 표기. 하렌 미영입 현행 및 미래 영입 표본 별도. 5직업 상품과 신규/강화 구분.
- 승인 원본12종 실제 Git blob 일치 합성(SkillListV2 5/EquipmentUI 7, 공유 스크롤2 동일 blob). 나머지 패널/탭/초상화/아이콘 원본 전체 합성 HOLD. 16:9/16:10, 55 Review PNG, Before는 코드 재현(실제 GameView 아님), 7상태·스크롤 상하. 장비 상점 기존 원화 재제작0.
- ZIP LIMITLESS_General_Skill_Shop_UI_CONCEPT_REVIEW_20261208.zip 4588782 bytes SHA256 8d22fc0b95117933f73fc4402794ae4ce7f8bae88052878900ea3112d562eba6. CRC73/Manifest71/SHA256SUMS72/PNG67 통과. 대화 납품, 원격 바이너리 업로드 아님.
- CONCEPT_ONLY / OFFLINE_FILE_QA_PASS / FULL_ORIGINAL_COMPOSITE_HOLD / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. 다음 Codex 원본 전체 합성/실제 화면 대조·표적 QA, 대표 시안 승인. 신규 게임용 부품0, Unity/main/제품/기획/Save/UserData/Discord/#85 HOLD 변경0.

---

# 2026-12-07 / 동료·파티·펫 관리 UI v2 표적 보완 납품

- 대표 직접 표적 보완 지시, [Codex b623ef93 검수 댓글](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7480020795) 근거. [v2 상세 보고 8542905d](https://github.com/HappyPaul812/Project-Limitless/commit/8542905d05b3f650aa8d5f87b005468f24721d85).
- 기존 승인 시안/공용 가방은행/v1 ZIP 실물 SHA 일치. 승인 UI 원본26/26 바이트 일치, 87 논리 부품 중67을 승인 원본26에 연결, v1 전용 후보20 바이트 보존. 새 대체 원화0. v1/승인 시안 ZIP 동봉, 448 배치/200 원화 위치 byte KEEP. 기존 기능·화면 상태 보호. 크기 차이는 오프라인 9-slice 렌더만.
- 하렌 승인 투명 원본1254×1254 RGBA 역사적 승인 ZIP 실물 및 고정 main GitHub 실제 원본 Git blob 4d4f9dffed28da0671dabb7a8831ae476e9f8809 재계산 일치. PNG 원본 동봉 및 잘못된 배경형 참조 수정, 6위치 직접 합성. 다른8종 승인 시안 미리보기 복원, 나머지 참조 보호; 제품에 미리보기 사용 금지. 전체18종 실제 원본 조립은 Codex 별도 검수 필요.
- PartyManagementPresenter/PetFacilityPresenter/WorldHudMenuPresenter 소스 직접 확인, 40화면 조작 안내 복원. 파티 Tab/Shift+Tab, 공용 방향/Enter/A, Esc/B; 펫 시설에 미구현 전용 Tab 추가 금지; 월드 Esc/B 메뉴 복귀. 기존 입력/스크롤 실제 실행 미검증, 신규 조회 상세 행 연결 검증 필요.
- ZIP LIMITLESS_Companion_Party_Pet_UI_v2_TARGETED_REVIEW_20261207.zip 18204495 bytes SHA256 4acf10300314fc1822501a0fd74382ec9a898037e5b7305b899b2c6e483d4653. CRC112 / Manifest110 / SHA256SUMS111 / PNG100 / RGBA UI46 / Review45. 대화 납품이며 원격 바이너리 업로드 아님.
- TARGETED_OFFLINE_CANDIDATE / APPROVED_UI_26_BYTE_MATCH / HAREN_TRANSPARENT_ORIGINAL_MATCH / INPUT_CODE_REVIEWED / NOT_UNITY_APPLIED. Codex 최종 오프라인 검수, 전체 원본 연결 및 대표 미술 승인 대기. Unity/main/Save/UserData/기획 변경0. 전체 재제작 금지.

---

# 2026-12-07 / 동료·파티·펫 관리 UI 독립 부품 검수 후보 — PARTIAL

- 대표 게임용 UI 부품 제작 발주 및 Codex 4cf3bcb8 검수 [댓글7477340955](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7477340955) 기준. [납품 보고 ee93a873](https://github.com/HappyPaul812/Project-Limitless/commit/ee93a873fea2c2b093dd368a185bcbef52ee063c).
- ZIP LIMITLESS_Companion_Party_Pet_UI_COMPLETE_REVIEW_20261207.zip 3225533 bytes SHA256 155dad2ccd238f30e0f251b0206ee40f44e49fd7fa86ab92af5c9fd475b4ef61. 독립 RGBA 후보87(9그룹×7상태63), 조립/상태/종합판43, CRC139/Manifest137/SHA256SUMS138/PNG130/alpha87 PASS. 두 화면비와 두 사수/동일종/대기/미영입/미래 하렌 및 스크롤 모의 표본. 대화 납품, 원격 바이너리 업로드 아님.
- 승인 시안 ZIP 실물 및 기존 UI26부품 확보 실패, 정확한 기존 부품 재사용0. 공식 원화18개 경로 및 Git blob 확인, 실물 원화 합성0. 승인 시안 문서 기반 후보로 한정. 임시 원화 연결 영역 제품 사용 금지. 원본 재합성 도구 포함(로컬 실물 테스트 미실행). 다음은 Codex 로컬 승인 ZIP/26부품/공식 원화 비교·보존·재합성 및 미술 재검수. 실제 입력/저장/전투 미검증. 기존 기능·디자인 확정 변경 금지.
- PARTIAL / FILE_QA_PASS / APPROVED_CONCEPT_EXACT_REUSE_HOLD / ORIGINAL_ART_COMPOSITE_HOLD / NOT_UNITY_APPLIED. 신규 캐릭터·펫 원화0, Unity/main/Save/UserData 변경0.

---

# 2026-12-07 / 동료·파티·펫 통합 UI 시안 납품

- 기획 인계 [8b350356](https://github.com/HappyPaul812/Project-Limitless/commit/8b350356395665c2c59b22b141a512b2b29e543f), 승인 #135 7474928379, docs/planning 사수 BeastCompanion 확장 정본 blob 6d7775df400f7c08f0ca75c90616ff0d468e4906 및 동료 파티 편성 기획 확인. main PartyManagementPresenter 88ebce8f, PetFacilityPresenter db111eb6, CompanionRosterService 8975e003, BeastCompanionService 7b46f91d, WorldHudMenuPresenter 1c3a225b, DialoguePortraitCatalog ef93cc5c, SafeZonePetServiceRollout b8cb513c, BeastCompanionSystem fc70a541 직접 확인.
- 월드 메뉴 조회 전용, 파티 NPC 초안 선택·해제·전후열·확정/취소, 펫 관리 NPC 사수별 교체, 분양 NPC 발견 종 권한 해금100T 분리. 주인공 고정+영입 동료 최대2, 미영입 숨김, 개인 가방0. 사수 0/1/2, 동일 종 동시 장착, 세린 대기 시 독립 장착 유지 및 동행 수 제외, 미래 하렌 영입 6인 표본, 하렌 실제 영입 정의 미구현 및 능력치 미정 표시. 펫 별도 HP/턴/전후열/파티슬롯 없음. 기존 TryEquip에는 빈 종으로 해제 기능 없음(새 버튼 추가 금지), 교체만 표시. 기본 Wolf/세린 Fox 현행 코드 기준, 분양 중복 결제 금지, 사수 0 기존 안내 대사 유지. 장소/전투/저장/경고 정책 보존. 실제 Lv/HP/MP/보유/영입 상태는 모의 표본.
- 1280×720/800, 남색·금색, 금색 확정/청색 포커스, 6개 조작 상태 및 결합 상태, 긴 펫 목록 상하 스크롤·포커스 자동 노출 표본. 기존 승인 가방 UI 26개 부품 직접 읽어 합성 및 원본 SHA 일치, 장비/스킬/가방 승인 ZIP SHA 3/3 일치. Review64 PNG, 기존 비교는 코드 기반 모의 재현으로 실제 Unity 캡처 아님.
- 공식 초상화 5종 및 승인 Wolf/Bear/Fox Run 3종·독침벌 Idle 1종의 원본 데이터 유래 저해상도 감색 미리보기 연결. 실제 전체 원본 합성 HOLD. 기존 시설의 기본 펫 레거시 아이콘 3종은 Git blob 원본 바이트 일치 및 별도 보존. 나머지 몬스터9종은 연결 자리만 표시. 플레이어 고정 초상화 없음으로 P 표시. ART_REFERENCES/ART_PLACEMENTS/REUSED_UI 및 적용 명세 포함. 신규 캐릭터·펫 원화/독립 제품용 부품 제작0.
- ZIP LIMITLESS_Companion_Party_Pet_UI_CONCEPT_REVIEW_20261207.zip 7161670 bytes SHA256 d14affb18074a8f80fe6a846759c3cf328cf2f80982dc792d3acf0748c6b29eb. CRC83/83 Manifest81/81 SHA256SUMS82/82 PNG76/76 디코드, 재사용 출처26/26 PASS. 대화 납품, 원격 바이너리 업로드 아님.
- CONCEPT_ONLY / USER_ART_REVIEW_PENDING / ORIGINAL_FULL_COMPOSITE_HOLD / NOT_UNITY_APPLIED. 실제 입력/저장/전투/스크롤 동작 미검증. 기존 능력치·전투 규칙·제품·원화·Unity·main·Save 변경0. Codex 검수 및 대표 승인 전 독립 부품 제작 보류.

---

# 2026-12-07 / 공용 가방·은행 제품용 독립 UI 부품 납품

- 대표 발주, Codex 1f661ea9e71eb005579343802fb152d40888acce 원격 조회422, 동일 검수 [#135 댓글7474484754](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7474484754) 확인. v2 시안 PASS 및 중첩20 미반영 지적, Codex 로컬 원본 아이콘7개/검수 복사본44장 합성 확인은 해당 보고 근거. 최신 기획 [94755c18](https://github.com/HappyPaul812/Project-Limitless/commit/94755c18d31fe0bfffcd3d4cb5a597d271d72f38), b907f1d4, 8cb1ec85 기준. 승인 v2 ZIP SHA256 b6c4837e16765087d56fb08fcc82e81ff9e3ab8cf0be4e951296113762d254bb 및 장비 승인 ZIP a6afe929e3cabda2307413d6b0fc4cbf58e3ed378c9f328aa97c755283e9cee4 직접 일치 검증, v2 원본 ZIP 동봉.
- Art/Reuse 27개 원본 바이트 KEEP, Art/New 84개 독립 RGBA(규격별 상태 파생 포함), 총111개. 기존 1040×650 패널, 공용 3분류, 가방·상세/은행 좌우 목록/수량·동작 영역 유지. 정상·호버·누름·선택·포커스·비활성·선택+포커스, 금색 확정/청색 모서리 조작 구분, 수량 최소·최대 비활성, 스크롤 트랙/손잡이. 순간 동작 버튼은 영구 선택 래치 금지. 부품별 좌표·동적 문구·입력 계약 명세. 드래그 강제0. 실기 입력 검증 아님.
- 공용 가방60~120, 은행100~200, 스택 가능 소모품/잡템 최대20, 45→20+20+5=3칸 및 30→20+10=2칸, 선택 칸과 총 보유 수량 구분. 모든 모의 스택20 이하 확인. 45 표본은 가방/은행 각각 독립 보유 상태로 거래 결과 아님. 장비1칸 권장/실제 거래·만석·병합·저장 기술 계약 미확정 유지. 1280×720/800 개별 조립판·전후판·10단계 포커스 왕복·장문 스크롤·비활성·상태 비교 등 Review71 PNG.
- 원본 아이콘7종 실제 연결 경로/Git blob SHA 명세, 기존 원화 축소·감색 32px 미리보기 272 위치 합성. 이번 환경에서 전체 원본 PNG 바이너리 반입 실패(원격 접근 및 컨테이너 다운로드 제한), 제품 아이콘으로 미리보기 사용 금지. Reference/IconPreviews 별도 보존, Tools/rebind_original_icons.py 로컬 원본 SHA 확인/개별 조립판 재합성 도구 및 배치 좌표 동봉. 이전 Codex 로컬 합성 PASS와 현재 납품의 원본 픽셀 합성 HOLD 구분. 원화 신규 제작0.
- ZIP LIMITLESS_Bag_Bank_UI_COMPLETE_REVIEW_20261207.zip 12691238 bytes SHA256 ddfbfc1f6649d2e76a90131b6bfe2dcab6ddf0223bc4f452429980a35c5b2b48. CRC200/200 Manifest198/198 SHA256SUMS199/199 Art111/111 RGBA 및 투명 영역, 재사용27/27 바이트 일치. 대화 납품, 바이너리 원격 업로드 아님.
- OFFLINE_FILE_QA_PASS / ORIGINAL_ICON_FULL_COMPOSITE_HOLD / PRODUCT_ART_REVIEW_PENDING / NOT_IMPLEMENTED / NOT_UNITY_APPLIED. 기존 승인 제품/원화·기획 수치·가격·레시피·Save/UserData·#85 HOLD 보호. Unity/제품/main 변경0.

---

# 2026-12-07 / 공용 가방·은행 UI v2 표적 보완 시안

- Codex 545f790932aecdacc4b8c8420c6c21778fd2b1ce 원격 직접 조회422, 동일 검수 [#135 댓글7474025819](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7474025819) 확인. 기획 승인 정본 [b907f1d4](https://github.com/HappyPaul812/Project-Limitless/commit/b907f1d468492fcf5e8d7dde1248b60772f6a841) 직접 확인. v1 ZIP SHA256 f3eadb81c64f2bf1c33886abb75132f68290270266336d617f0da2fd53052495 일치 및 원본 ZIP 동봉.
- 공용 가방 기본60/최대120, 은행 기본100/최대200칸, 소모품/장비/잡템 공통 용량 필터 유지. 모의 사용량 및 잔액은 실제 Save 아님. 승인 단계별 확장 비용·기획 데이터 변경0. 기존 1040×650 패널·남색/금색·청색 포커스·좌우 배치 유지, 12/12 기본 화면의 헤더·탭·하단 버튼·안내 픽셀 일치.
- GitHub 승인 아이콘 7종 실제 원화 및 Git blob SHA 직접 확인: 회복약·마력 회복약·따끈 어묵탕·해빙 연고·슬라임 점액·서리 묻은 털뭉치·서리깃. 실제 원화에서 축소·64색 변환한 32px 검수 미리보기 7종 234개 위치에 합성. 원본 PNG 전체 바이트 반입 불가, 원본 픽셀 완전 일치 검수 HOLD. ICON_REFERENCES.tsv/ICON_PLACEMENTS.tsv와 로컬 원본 Git blob SHA 검증 후 재합성하는 Tools/rebind_original_icons.py 동봉. 기존 원화 재제작0.
- 두 화면비 기본/최대 용량/3분류/긴 목록 전후, 독립 스크롤·자동 포커스 노출, 은행 좌우→수량−/+→출고→좌측 복귀→수량→입고 10단계 각 화면비, 금색 확정 선택과 청색 포커스 독립. 마우스/키보드/패드·드래그 비강제. 모의 목록·보유량·스크롤 예시, 실제 입력/저장/스택 규칙 검증 아님. 승인 기존 부품16종 참조, 신규 제품용 부품0.
- ZIP LIMITLESS_Bag_Bank_UI_v2_CONCEPT_REVIEW_20261207.zip 6926180 bytes SHA256 b6c4837e16765087d56fb08fcc82e81ff9e3ab8cf0be4e951296113762d254bb. CRC70/70 Manifest68/68 SUMS69/69 PNG61/61 PASS. 대화 납품, 바이너리 원격 업로드 아님.
- CONCEPT_ONLY / USER_REVIEW_PENDING / SOURCE_ICON_PREVIEW_LINKED_7 / FULL_RES_ORIGINAL_COMPOSITE_HOLD / NOT_IMPLEMENTED / NOT_UNITY_APPLIED. 전체 재제작0, Unity 실행/적용/제품/main/Save 변경0.

---

# 2026-12-07 / 공용 가방·은행 창고 신규 UI 설계 시안

- 대표 최신 직접 발주: 싱글플레이 파티 공용 가방, 같은 저장 슬롯 공용 은행, 소모품/장비/잡템(전리품·제작 재료) 동일 3분류, 전체 용량 공유. 개인 가방 및 캐릭터 소유자 탭 제외. 최신 지시를 이 시안에 적용하되 기존 장비 기획/제품 계약은 직접 변경하지 않음. 기존 개인 가방 계약과의 충돌 및 장비/구매/제작 소유권 변경은 별도 기획·기술 정리 필요.
- 장비 UI 제품 원화 최종 승인 #135 [7472827905](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7472827905), 스킬 최종 승인 [7470648448](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7470648448), 적용 보고7470846883 확인. 승인 장비 ZIP SHA256 a6afe929e3cabda2307413d6b0fc4cbf58e3ed378c9f328aa97c755283e9cee4, 스킬 ZIP b3c141c2e567f6b117e2ea1dbfb327c3fccb19602bd19077a4291495907a8d1b 일치. 장비 승인 UI 14종 실제 합성, REUSED_ART.tsv에 원본 경로/해시 기록. InventoryPresenter.cs main blob b1007b994f75dbd235bbb8fb494d502348b71154 확인. 기존 소모품 대상 선택은 가방 소유자 탭과 구분, 자동 대상 지정 금지.
- 1040×650 패널, 1280×720/800, 가방 아이템 슬롯/수량/상세/사용·장착·정렬·닫기/공용 탈렌트, 은행 좌우 배치/공통 분류/입출고·수량±/정렬/전체 사용량. 금색 확정 선택과 청색 모서리 포커스 분리, 정상/호버/누름/포커스/비활성/빈 상태/이동 제한 표본. 드래그 강제0. 가방11/은행6칸은 합성 보유 행 수 예시, 실제 용량 산정 단위/최대 용량/확장 비용 미확정. 240T는 모의 잔액. 기존 효과/가격/레시피 변경0. 아이템 데이터·원본 아이콘 경로와 Git blob 확인, 실물 바이너리 반입 없음으로 연결 위치 및 텍스트 placeholder, 실제 아이콘 합성 HOLD. 독립 제품 부품 제작0.
- ZIP LIMITLESS_Bag_Bank_UI_CONCEPT_REVIEW_20261207.zip 1476222 bytes SHA256 f3eadb81c64f2bf1c33886abb75132f68290270266336d617f0da2fd53052495. CRC25/25 Manifest23/23 SUMS24/24 PNG19/19, 두 화면×3분류×2화면비12장 및 상태/비교7장. 대화 납품, 바이너리 원격 업로드 아님.
- CONCEPT_ONLY / USER_REVIEW_PENDING / OFFICIAL_ICON_COMPOSITE_HOLD / NOT_IMPLEMENTED / NOT_UNITY_APPLIED. 실제 입력/스크롤/용량·확장/스택/저장/은행 이동/장비 소유권 계약 및 기능 후속 검증. 기존 승인 장비·스킬·HUD·Save/UserData·#85 HOLD 보호. Unity/main/제품 변경0.

---

# 2026-12-07 / 장비 통합 UI 제품용 독립 부품 납품

- 대표 최종 시안 승인 [#135 댓글7472091554](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7472091554), v2 검수 [7472038938](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7472038938) 확인. 승인 v2 ZIP SHA256 56d68cb7ebae98e3cc28924768409f80daf14997bfb0fbb490b4d7212d2efc32 및 스킬 ZIP b3c141c2e567f6b117e2ea1dbfb327c3fccb19602bd19077a4291495907a8d1b 일치. v2 ZIP 원본 동봉. 스킬 UI 32 PNG 바이트 KEEP, 신규 텍스트 없는 UI62 PNG, 총94 RGBA. REUSE.tsv/NEW_PARTS.tsv/초상화 바인딩/적용 명세 포함.
- 1040×650 공통 패널, 145×38 캐릭터 선택/간격154 및 초상화 연결 위치 유지. 4슬롯, 보유 목록, 비교, 장착·해제·구매·판매·제작·닫기, 5종 조작 상태, 직업/길 제한·잠금·장착/미장착·잔액/재료 부족, 스크롤/안내. 금색 확정 선택과 청색 포커스 오버레이 분리(재사용 스킬 포커스 원화는 금색이므로 이 UI에서 청색 오버레이 조립). 구매/제작 공통 PrimaryAction, 판매 SecondaryAction 등 역할별 동적 라벨. 판매 외형만, 규칙 미확정 비활성 유지. 판매 버튼 배치 때문에 구매 버튼 기존 v2 폭584→280으로 분할; 다른 기본 배치 유지, 신규 슬롯/행 테두리 및 패널 스케일 미세 차이. 기능/실제 hit rect 검증 아님.
- 16:9/16:10 3화면 독립 PNG 조립판, 제한 상태/미래 영입6인·상태 비교 및 v2 전후 비교 등 검수 PNG38장. 하렌 영입 전 노출 금지, 미편성 영입자 포함. 공식 초상화·기존 아이콘 실물 연결은 미실행, 신규 장비 아이콘44종 제작0. 합성 보유 상태/지갑/재료 표본. 기존 5/8/12/18%, 30/45/60/80T, 저항핵 봉인의 결정1+절연 기어2+20T/100%/저항20% 및 Main33 해금, 완성 핵 판매 금지 계약 보호. 교체 장소/판매가/귀속/가방 용량/자동 장착 등 미확정 계약 유지.
- ZIP LIMITLESS_EquipmentIntegrated_UI_COMPLETE_REVIEW_20261207.zip 7790139 bytes SHA256 a6afe929e3cabda2307413d6b0fc4cbf58e3ed378c9f328aa97c755283e9cee4. CRC141/141 Manifest139/139 SHA256SUMS140/140 RGBA94/94 재사용 원본32/32 검증. 대화 납품, 바이너리 원격 업로드 아님.
- OFFLINE_FILE_QA_PASS / PRODUCT_ART_REVIEW_PENDING / NOT_IMPLEMENTED / NOT_UNITY_APPLIED. 실제 Unity 렌더·입력·스크롤·공식 원화 연결 미검증. 제품·Unity·main·기획 수치·개인 Save 변경0.

---

# 2026-12-07 / 장비 통합 UI v2 표적 보완 시안

- Codex c0bd4a4337da61a3023dce16eda028e45dcf0e81 원격 미푸시로 직접 조회422, 동일 검수 [#135 댓글7471553999](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7471553999) 확인. v1 ZIP SHA256 2f047cd60a6876a0f12bc7ae12efac43dbe74deb38dd3d1953f60bfcd8308844 일치, 원본14파일 보존. v1 배치 직접 표적 수정, 전체 디자인 재제작0.
- 폴/마도사/지체의 길 합성 표본: 성구 치유사 전용 직업 불일치 및 바이저 시각의 길 전용 길 불일치 표시, 상세 사유. 마도핵 Main33 이전 잠금, 완성 핵 상점 판매 금지 유지. 선택=금색 채움/포커스=청색 모서리와 명시 문자, 활성화 전 데이터 변경 금지. 선택·장착 중·미장착·잔액 부족·재료 부족 구분. 기존 초상화 연결 영역 유지(주 화면 ROI 픽셀 일치), 미래 영입6인 각각 선택/포커스 비교, 하렌 실제 영입 전 미표시. 실제 초상화 실물 합성 HOLD.
- 기획 e4a1809c/97ab9168 유지. 4슬롯, 5/8/12/18%, 30/45/60/80T, 저항핵 봉인의 결정1+절연 기어2+20T/100%/저항20% 그대로. 잔액/재료/소유 상태 합성 표본, 교체 장소/귀속/자동장착 등 미확정 유지. 16:9 및 16:10 개별 시안·상태·전후판 총26 PNG. 16:10 중앙 배치 오프라인. 초기 생성 보드의 가상 데이터 미사용.
- ZIP LIMITLESS_EquipmentIntegrated_UI_v2_CONCEPT_REVIEW_20261207.zip 4372889 bytes SHA256 56d68cb7ebae98e3cc28924768409f80daf14997bfb0fbb490b4d7212d2efc32. CRC44/44 Manifest42/42 SUMS43/43 검증. 대화 납품, 바이너리 원격 업로드 아님.
- CONCEPT_ONLY / USER_REVIEW_PENDING / NOT_IMPLEMENTED. 독립 제품 부품 제작0. 실제 입력/스크롤/공식 원화 합성 미검증. Unity/제품/기획 수치/main/Save 변경0.

---

# 2026-12-07 / 장비 목록·장비 상점·제작 통합 신규 UI 설계 시안

- 대표 발주 및 기획 최신 캐릭터 선택 확정 e4a1809c3d5c76847beb5e783d783f57d675562d / 장비 최종 승인 97ab91685acf595cae084b833f8e5911b0c4055a 확인. 스킬 목록 승인 #135 댓글7470648448 및 적용 보고7470846883 확인. 미구현 신규 UI 설계, 기존 제품 화면 리뉴얼/기능 구현 아님.
- 승인 스킬 ZIP의 캐릭터 선택 145×38/154 간격 및 패널1040×650 디자인 재사용. 주인공+영입 동료만(미편성 포함), 현행 하렌 영입 정의 없음으로 미표시, 미래 영입 6명 별도 시안. 폴 선택 4슬롯·개인 가방·구매/제작 대상·비교 동일 구조. 기본0%, Ch1~4 5/8/12/18%, 가격30/45/60/80T, 저항핵 봉인의 결정1+절연 기어2+20T, 성공100%, 저항20%(특수 기믹 제외), Main33 해금, 완성 핵 판매 금지. 초기 생성 시안의 가상 능력치/가격/아이템 및 임의 키 계약 폐기. 실제 Save 아닌 합성 보유 상태/지갑, 가방 용량 미확정. 교체 장소/해제/귀속/자동 장착 등 미확정 사항은 명세에 구분. 기존 원화 변경 및 재제작0, 공식 초상화/아이콘은 연결 위치만(실물 합성 HOLD).
- 16:9/16:10 3화면 6장, 미래 영입/재료부족2장, 종합판1장, 승인 스킬 참조1장, 명세 및 무결성 문서. ZIP LIMITLESS_EquipmentIntegrated_UI_CONCEPT_REVIEW_20261207.zip 1230714 bytes SHA256 2f047cd60a6876a0f12bc7ae12efac43dbe74deb38dd3d1953f60bfcd8308844, CRC14/14 Manifest12/12 SUMS13/13 PASS. 대화 납품, 바이너리 원격 업로드 아님.
- CONCEPT_ONLY / USER_REVIEW_PENDING / NOT_IMPLEMENTED. 독립 제품 부품 제작은 승인 후, Unity/제품/기획 데이터/main/개인 Save 변경0.

---

# 2026-12-07 / Issue #135 — 스킬 목록 UI 리뉴얼 납품

- 월드 메뉴 스킬 OpenPanel(false)만 대상, 상점 OpenPanel(true) 제외. main SkillManagementPresenter.cs bf38e77fbe6875a5d9b7827210c598d15970e83f, SkillLoadoutService.cs e0684e09b95a0053cb69515dbfe08a8c800911e2, BattleSkillSystem.cs 4aafc6e4a610f8898a98af9e5bc77bf637c482d6, Chapter3SkillCatalog 및 Ch3 25종 승인 정본, Ch4 30종 최종 승인 57ef57f476907ad7a22cd51633a2f32bf35c964c 직접 확인. 대화창 최신 승인 7468481440 확인.
- 현행 전투 밖 무료 장착/해제, Battle/타 modal/이동 잠금 차단. 구매·강화에만 Chapter3SkillShop 장소/해금 제한 적용. 사용자의 장소 규칙 변경 금지 지시 준수: 새로운 장착 제한 또는 허용 범위 추가0. 안전지대 전용 장착 의도라면 별도 기획 승인 필요. 캐릭터+직업 키 분리, 영입 동료만, 강화 원본 대체 및 동일 슬롯 승계, 동일 기술 슬롯 중복 금지. Chapter4 미구현 6계열은 레이아웃 fixture만.
- 1040×650 패널, 145×38 캐릭터, 215×54 슬롯 6개, 522×340 보관함 viewport/506×54 실제 행, 장착·해제280×54/닫기298×54 유지 명세. 상태별 PNG 49개, 주인공 마도사/미엘 치유사 실제 스킬 정의 기반 합성 소유·장착 예시, 16:9/16:10 비교, 미장착 선택 및 6행 fixture. 기존 아이콘/공식 초상화 재제작0. 원본 경로·Git blob SHA 참조 TSV 포함. 실제 바이너리 미반입으로 빈 연결 프레임, 공식 원화 조립 검수 HOLD.
- 2026-10-13 실제 Unity management_1280x720.png GitHub blob 41fbf3986804b2c0f819510d2451b27148c1352f 직접 열람, 원본 ZIP 미반입. 최신 코드 기반 기존 화면 재현 및 오프라인 새 조립판이며 실제 최신 GameView 비교 아님. 실제 원화/장문/포커스/스크롤/물리 입력 검수 HOLD. 기존 스킬 수치/효과/구매/강화/장착 규칙, HUD, 대화창, Save/UserData, #85 HOLD 보호.
- ZIP LIMITLESS_SkillList_UI_REVIEW_20261207.zip 1202400 bytes SHA256 b3c141c2e567f6b117e2ea1dbfb327c3fccb19602bd19077a4291495907a8d1b. CRC68/68 Manifest66/66 SHA256SUMS67/67 Art49/49 RGBA/alpha 및 상태별 바이트 구분 PASS. 대화 납품, GitHub 바이너리 업로드 아님. OFFLINE_FILE_QA_PASS / OFFICIAL_ASSET_COMPOSITE_HOLD / ACTUAL_GAMEVIEW_HOLD / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. Unity 실행·제품/main 변경0.

---

# 2026-12-07 / Issue #135 — 퀘스트 목록 UI v2 표적 수정

- 대표 지적: 메인/서브 탭과 혼합 목록 불일치로 v1 반려. 재작업 지시로 메인 탭 ActiveMainQuest 0/1, 서브 탭 ActiveSideQuests 0/N만 표시하는 시안 제출. 탭 전환 시 상세/선택은 해당 분류 내에서 갱신, 전역 추적은 임의 변경 금지. 원격 main QuestLogPresenter.cs blob 7a1b3beccaab0a10577a66c96fbdbd178edd652e 직접 확인. 현행은 단일 목록 섹션 구조이며 탭은 신규 UI 분류 제안, 런타임 적용 전 검수 필요. 기존 진행 중 목록만 유지, 완료 이력/수락/보고 기능 추가 금지.
- 기존 남색·금색 계열 유지, v1 생성 시트는 Source 참조용으로 보존하고 제품 후보는 정밀 독립 RGBA 35종으로 정리. 탭·행 선택/포커스 구분, 상태별, 빈 목록, 스크롤 위치 표시 후보, 실제 Main24/Chapter3Side_Tea/SafeRoad 원문 기반 예시, 진행/재료 수치는 모의. 기존 54 높이 행, 320×48 닫기, 300×48 추적 클릭 영역 유지 명세. Q/View, Esc/B, 상하/패드, T/Y, Tab/Shift+Tab 포커스 유지. 탭 활성화 추가 입력은 Codex 검수 대상.
- 1280×720/800 기존 코드 재현 및 분리 시안 비교. 실제 GameView 캡처 미확보, 상세 장문/입력/스크롤 실제 검증 HOLD. 기존 HUD/대화/퀘스트/보상/Save/UserData/Unity/main 변경0.
- ZIP LIMITLESS_QuestList_UI_v2_TARGETED_REVIEW_20261207.zip, 3646828 bytes SHA256 05abe618800e396f0e8a520baf7181d41790840f24a0d945e3cc56e9a91ce472. CRC59/59 Manifest57/57 SUMS58/58 독립RGBA35/35 디코드 및 투명 영역 PASS. 기존 파일 v1 사용 금지. 대화 납품, 바이너리 원격 업로드 아님. OFFLINE_FILE_QA_PASS / ACTUAL_GAMEVIEW_HOLD / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED.

---

# 2026-12-07 / Issue #135 — 공용 대화창 UI v2 자동 진행 통합 검수 납품

- 기존 대화창 및 자동 진행 생성 원천 4개 바이트 그대로 Source 보존. Art/Base32 및 Art/AutoPlay14 독립 RGBA 후보 총46종, 자동 ON/OFF 각각 일반·호버·누름·포커스·비활성 10종 및 보조 부품4. 기존 전체 디자인 재생성0. 일부 부품 크롭·정규화 및 독립 스크롤 thumb 파생. 생성 시안의 가상 캐릭터/대사/월드 및 Tab 자동진행 안내는 실제 게임 근거가 아니므로 제품 참조 금지.
- main DialoguePresenter.cs blob a76427b15768a7f8d078f65067bcc497779359c4 직접 확인. 패널 폭84%/하단5%/높이23~40%, 초상화150×150 내부6px PreserveAspect, 본문28~24pt, 선택지250×48 가로2개/간격20, ScrollRect 장문 유지. 진행 안내 E/F/Enter/Space 또는 A, Esc/B, 상하/패드/휠. 현행 자동 진행 구현 미확인. 버튼144×50 우상단 배치 후보, 실제 선택지/장문/TTS 자동진행 정책 및 신규 포커스 입력은 기획·Codex 검증 필요.
- 기존 코드 기반 재현 및 1280×720/800 중립 배경 비교판, 초상화 연결 자리·NPC·선택지·장문·자동 상태 비교판 포함. 공식 초상화 실물/실제 최신 GameView 미확보로 실제 화면 합성은 HOLD. 초상화·대사·TTS·스토리·퀘스트·Unity·main 변경0. 자동 버튼 추가 후보이며 작동 구현/입력 검증 아님.
- ZIP LIMITLESS_CommonDialogue_UI_v2_AutoPlay_REVIEW_20261207.zip 8198619 bytes SHA256 3d53052ee675bb4d1038e1fde8b4c24134f8e9eba4d30c29159f8d2c562a0670. CRC59/59 Manifest57/57 SUMS58/58 독립RGBA46개 디코드·투명 영역 PASS. Manifest 자기/SUMS 제외, SUMS 최종 Manifest 포함. 대화 납품, GitHub 바이너리 업로드 아님.
- OFFLINE_FILE_QA_PASS / ACTUAL_GAMEVIEW_HOLD / AUTO_RUNTIME_NOT_VERIFIED / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. 기존 승인 UI 및 개인 Save/UserData/#85 HOLD 보호.

---

# 2026-12-07 / Issue #135 — 공용 확인·취소 팝업 UI 납품

- 설정 v2 최종 승인 [7466434059](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7466434059), 제품 06a69a37/42 PASS 댓글 확인. 해당 로컬 SHA 직접 조회 422. main BootstrapLoader.cs blob d617802b9ccea1b6e81bef1d19b56cb8f0a4df10 lines402–426 실제 삭제 확인창 조사. 560×300 패널, 기존 제목/동적 이름·직업·Lv/복구불가 경고, 왼쪽 취소/오른쪽 삭제, 최초 취소 포커스, 170×50 버튼 및 Esc/패드 B 취소 계약 보존. 초기 생성 시안의 부정확한 버튼 순서/문구 및 가상 월드 배경 제외.
- 원격 main UI/Core 검색에서 게임 종료 작은 팝업 구현 미확인(검색 결과만으로 미구현 단정 금지). DialoguePresenter/SideQuestNpcPresenter 실제 확인 선택지는 대화 패널 내부이며 별도 범위, 캐릭터 생성 최종 확인도 전체 화면이라 제외. 일반 확인 부품은 재사용 후보만, 미확인 기능 연결 금지.
- 생성 원천 RGBA 시트에서 독립 부품 29종 정리/알파·정규화·누름 외형 보완, Normal/Cancel/DangerConfirm 각 5상태 총15 버튼 170×50, 패널2 560×300, 별도 포커스·경고·구분선·소품. 글자는 동적 렌더, 기존 사각형 Raycast 유지 명세. 삭제는 적색+기존 문구+삭제 라벨, 취소 기본 포커스. 비교판은 실제 코드 기반 재현(기존 Secondary Normal/Focused PNG 2개 Git blob 검증 원본 포함)이며 최신 실제 GameView 아님. 16:9/16:10은 중립 배경 오프라인 배치. 실제 종료/기타 팝업·Unity/입력/폰트 검증 HOLD.
- ZIP LIMITLESS_CommonConfirmationPopup_UI_REVIEW_20261207.zip 2763734 bytes SHA256 54a48121ab21ea9578da7fddd5e4acaf16ca2d608b6b834d83c00c81c3075c94. CRC43/43 Manifest41/41 SUMS42/42 Art29/29 RGBA·투명 영역, 버튼 상태15 해시 구분 PASS. Manifest 자기/SUMS 제외, SUMS 최종 Manifest 포함. 대화 납품, GitHub 바이너리 업로드 아님.
- OFFLINE_FILE_QA_PASS / ACTUAL_SCREEN_COMPARISON_HOLD / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. 기존 설정 v2·타이틀·슬롯·HUD·승인 자산·개인 Save/UserData·#85 HOLD 보호. Unity 실행/제품/main 변경0. Codex 실제 로컬 삭제/종료 구현 및 캡처 검수 후 최종 판정.

---

# 2026-12-07 / Issue #135 — 설정 컨트롤러 UI v2 표적 보완 및 독립 부품 납품

- 대표 직접 발주, Codex [a1534d56](https://github.com/HappyPaul812/Project-Limitless/commit/a1534d565984864aa594ca06ff416b8ae70b577f) 원문 및 [검수 댓글](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7404247840) 확인. 기존 v1 ZIP 실물 SHA256 6cdf4e615fcf18345b8374995cb5878399b7bc48546a4c4ca8158c2994ded30d 일치. main AudioSettingsPresenter.cs blob f591fdba7d3d15fa621367ceb6eb930aab024961 확인.
- 기존 620×480 남색·금색 프레임 유지, v1 표적 시안에서 하단 안내 ROI 밖 픽셀 변경0. 기존 실제 캡처 WEBP/crop 및 v1 패널 원본 보존. 효과음 포커스/호버/누름/드래그/0·100 끝점/비활성/패드 A 선택 안내 추가, 상태 예시16개. Art/ 독립 RGBA PNG 36개(패널, 행 상태/포커스, 토글, 트랙/필/손잡이, 값칸, 닫기); 모든 부품 alpha min0 max255, 텍스트 없음. 독립 부품 조립 시안은 선·글자 배치 미세 차이 가능. 기존 F10 진입 버튼 원화 재제작0. OFF/100/100/11 기본, ON/0/52/disabled는 별도 합성 상태만.
- 시각 손잡이18×30, 기존 hit 최소22×36/slider300×42 유지 명세, 끝점 중심 x199/477, fill0/278. 포커스 별도 표식 유지, 비활성은 기존 interactable=false의 예비 외형이며 신규 기능/음소거 연동 금지. 기존 5개 조작점/입력/모달/환경설정 JSON/Audio Mixer/Start 우선순위 보호. 실제 Raycast/drag/값/폰트/공용 패널 및 물리 입력 검증은 Codex 승인 후.
- 실제 제공 캡처에 합성한 두 시안의 패널 외 변경 픽셀 각각0. 1280×720 및 1280×800 배치 비교판은 오프라인, 16:10은 16:9 배경 중앙 배치로 실제 Unity 캡처 아님. 실제 UI 기능 검수 미실행.
- ZIP LIMITLESS_SettingsController_UI_v2_TARGETED_REVIEW_20261207.zip, 3431088 bytes, SHA256 e7339054152aa9b1ff649a65635ea56042bc58c6d28f88c75f492497df5ca662. ZIP CRC55/55, Manifest53/53, SUMS54/54, Art36/36 RGBA 및 투명 영역 PASS. Manifest 자기 자신/SUMS 제외, SUMS 최종 Manifest 포함. 대화 납품, 바이너리 GitHub 업로드 아님.
- OFFLINE_QA_PASS / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. Unity 실행/제품 적용/main 변경0. 기존 승인 타이틀/슬롯/HUD/설정 버튼/Save/UserData/#85 HOLD 보호.

---

# 2026-12-04 / Issue #135 — 설정 컨트롤러 UI 리뉴얼 v1 비교 시안

- 대표 직접 발주 및 실제 GameView 캡처 제공. main AudioSettingsPresenter.cs blob 9aac3ae1dc15ea6ee21c973cb3f9a53f6b0adc0b 직접 확인. #135 월드 HUD 46PASS/31 연결 승인 기록 [7378961270](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7378961270), [7379446634](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7379446634) 확인.
- 실제 캡처 1031×633 WEBP SHA256 390dfb2b9c012a17b985adaf2a5431e348d68e759d3eea48b64bdb5c39c0a700, 게임 영역 (9,23)-(1023,593) 1014×570. 기존 설정 패널 ROI (261,95)-(751,475) 안에만 새 620×480 디자인을 축소 합성, 바깥 변경 픽셀0. 비교판 SHA256 dda9d37a17788e72a6ed2b19d800a42aa6fb9b8889d02e10b6141bc0eef480bc. 남색/금색 프레임, 슬라이더 18×30 시각 손잡이, 행 테두리+화살표 포커스, 수치칸, 닫기, 2줄 기존 조작 안내. 기존 설정 버튼·월드 원화 미변경.
- 전체 음소거 OFF, 음성100/효과음100/배경음11 실제 캡처 그대로. 기존 0–100 정수, F10/버튼, Tab/Shift+Tab·상하/좌우/Enter/Esc/패드 B 및 기존 Start 우선순위/모달/저장/Audio Mixer 유지 계약. 새 항목0. ON 예시는 별도 상태판에만 표시. 오프라인 시안 폰트는 제품 폰트 교체 승인 아님. 16:9 및 16:10 중앙 배치 모의판, 16:10은 실제 16:9 캡처에 상하 여백을 둔 참고판(실제 게임 화면 아님).
- ZIP LIMITLESS_SettingsController_UI_REVIEW_20261204.zip 2905485 bytes, SHA256 6cdf4e615fcf18345b8374995cb5878399b7bc48546a4c4ca8158c2994ded30d. CRC11/11, Manifest9/9, SUMS10/10 PASS. 원본 캡처·오프라인 전후/상태/화면비 비교·보고 포함. Manifest 자기/SUMS 제외, SUMS 최종 Manifest 포함. 대화 납품, GitHub 바이너리 업로드 아님.
- VISUAL_CONCEPT / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. 독립 제품 PNG 부품은 미술 승인 이후에만 제작. 실제 Unity Canvas/폰트/포커스/물리 입력/16:10/모달 회귀 NOT_VERIFIED. 기존 설정 버튼·타이틀·저장 슬롯·HUD·승인 원화·Save/UserData·#85 HOLD 보호. Unity 실행/제품/main 변경0.

---

# 2026-12-04 / Issue #124 — Main11 의문의 빛 VFX8 신규 납품

- 대표 실제 플레이 기반 발주: 미엘 “저쪽에서 빛이 났어요.” 직전 파란 사각형 임시 오브젝트 대체. MainQuest10FieldFlow.cs/MainQuest11DungeonFlow.cs 및 Field03Official_20261012 자료 목록 확인. 정확한 대사/대상 바인딩 및 최신 캡처 원본 미확보. 과거 main10_step4_runtime.png blob f5fe18e254cf512acb63fd055932f0ab31de1729는 최신 해당 장면으로 단정하지 않음.
- 신규 절차형 청백색 빛 256×256 RGBA 8프레임, 1024×512 4×2, 8FPS/125ms, 1초 loop, PPU128, Pivot Center. 캔버스 2×2 WU. 대칭 부유 입자 및 은은한 후광. 중심 alpha>=220 centroid (127.5,127.5) 8/8 동일, PNG 투명 가장자리 및 시트 셀 일치 8/8, GIF 8프레임 1초(120/130ms 교대) PASS. 기존 원화 사용/변경 없음.
- ZIP LIMITLESS_Main11_MysteriousLight_VFX8_REVIEW_20261204.zip, 563521 bytes, SHA256 5d809a09618a270cb1ca4f9932b2edf7a82623564a4c6ab9aeca1a7dc0215099. CRC18/18 Manifest16/16 SUMS17/17 PASS. 독립8/시트/GIF/밝고 어두운 배경 및 128PPU 교정판/QA/Manifest/합성 HTML 포함. 대화 납품, 바이너리 GitHub 업로드 아님.
- 실제 캡처 바이너리 반입 실패 및 최신 장면 미확보로 실제 입구 합성, 플레이어/NPC 실물 비교 HOLD. 합성 도구로 실제 로컬 캡처 선택 및 중심 클릭/화면 px/WU 지정 가능. PPU와 화면 px/WU는 별개. 실제 화풍·배율·대사 직전 표시/해제는 Codex 검수와 대표 미술 승인 필요.
- OFFLINE_QA_PASS / EXACT_GAMEVIEW_COMPOSITE_HOLD / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. 기존 NPC 좌표·월드·승인 VFX·Save/UserData·#85 HOLD·main 보호. Unity 실행/적용 및 제품 변경0.

---

# 2026-12-04 / Issue #135 — 저장 슬롯 좌측 일러스트 v4 독립 재제작 후보

- 대표 직접 발주, v3 HOLD 후속. 지정 e19ff88c GitHub 조회 422(원문 미확보), #135 [v3 검수 댓글](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7398573059) 및 기존 납품 인계로 보완 기준 확인.
- main 공식 초상화 5인 실제 PNG 직접 열람: Portrait_Paul.png blob f32d83f0dbee9e5166c3db63b93ab940f9c39011, Portrait_Miel.png bbcd42e1f3a17eca73b4d7884f4f57e1699038e6, Serin_Portrait_InGame.png 9a2534afac1d5469d1f3ed75e886271189b82f02, Portrait_Taeon.png 46e52ebd13012ffba6255862e1a2054afebfd274, Haren/Haren_Portrait.png dbe41d703013e698f05cc61d0d0d7373a5be0524 (Unity/Client/Assets/_Project/Art/Portraits/). 폴·하렌 전투 시트, 세린 필드 시트 직접 대조. 세린 공식은 긴 갈색 머리·황동 헤드폰 청색 보석·붉은 망토·활/화살통, v3의 분홍 머리 정정.
- 처음부터 독립 생성한 1254×1254 불투명 RGBA Art/SaveSlot_LeftIllustration_v4.png, SHA256 2a8d9698caf1e769d65185c22d1c1977ad6134eabfc073aae80dcf4dec76cf7d. 기존 합성 crop 재사용0, 로고/버튼/우측 UI 없음. 폴 전신·주 바퀴·전륜·발판 경계 내, 세린 갈색 머리/헤드폰/활/화살통. 태온·하렌 하체는 다른 인물에 가려짐. 폴 얼굴·헤어/일부 장비 정확 일치 미확정. 16:9/16:10 모의 배치도, 4:3 제외, 기존 로고 별도 1회 및 Preserve Aspect 제안.
- 공식 5인 원본은 GitHub connector에서 직접 시각 열람했지만 원본 바이트를 ZIP 제작 환경에 반입 실패. Review/Official_5_Comparison.html은 실제 원본 URL과 신규 PNG를 나란히 표시(인터넷/로컬 원본 선택 필요), Docs/OfficialReferences.json 및 Build_Offline_Comparison.py(공식 원본 Git blob SHA 검증 후 비교 PNG 생성) 포함. **실제 원본 내장 오프라인 비교 PNG 미완료, PARTIAL**. 모의 배치도는 실제 Unity 캡처 아님.
- ZIP LIMITLESS_SaveSlot_LeftIllustration_v4_REVIEW_20261204.zip, 5238746 bytes, SHA256 09c0e5f39aed5899c39c14859018f7aafa154157db79c8b1a78159d998909b0f. CRC9/9 Manifest7/7 SUMS8/8 PASS. ZIP 대화 납품(바이너리 GitHub 업로드 아님). REVIEW_CANDIDATE_PARTIAL / USER_VISUAL_REVIEW_PENDING / NOT_UNITY_APPLIED. 기존 타이틀/우측 슬롯/스크롤/입력/Save/UserData/#85 HOLD 보호. Unity/제품/main 변경0.

---

# 2026-12-04 / Issue #124 — 누락 아이템 아이콘 5종 오리지널 납품

- 대표 직접 발주 및 [Codex 감사 댓글](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7397414691) 확인. 로컬 e20fec4f 직접 조회 422(REMOTE_NOT_PUSHED). main 실제 Art/Monsters/05_MossBeetle/Moss_Beetle_Battle_Final.png blob 8e7be4c80b0ffa2f9e8df81ac2b504fc25295c31, 06_ShadeBat/Shade_Bat_Battle_Final.png 6ec435cd6cd6423d73394c7b3e3e7c81550104df, 07_GraveWight/Grave_Wight_Battle_Final.png 7649dad0f3833b38dfb89d4608a3347690a84719 직접 이미지 열람. 기존 VenomSnakeScale_Original_128_RGBA.png b841a5e7bbfd03632280059834729a301f65bf43, Loot_IceBeetle_IceCarapace.png 660dcd7b9a3246231a526cde62883fd9b14920ec 비교 열람.
- 독립 128×128 투명 RGBA 신규5: material_moss_beetle_shell(갈색 겹갑각·이끼·흰 꽃), material_shade_bat_wing(자주색 막·검푸른 뼈대), material_grave_wight_fragment(뼈·낡은 갑옷·천 조각 해석안), thaw_ointment(열린 연고 단지), warm_fish_cake_soup(어묵·국물·수증기). 새 생성 시트 분리/알파 정리/비율 유지 축소. 기존 몬스터 재작화·트레이스 없음. 각 실제 PNG SHA256/원화 출처는 Manifest. 128/50/40/30px 실제 크기 비교판 및 50/30 이진 실루엣 비교판 포함.
- ZIP `LIMITLESS_ItemIcons_Missing5_Original_20261204.zip` 322127 bytes SHA256 `98395ba9c3558ee669579636b18d309ae2757f800010d8349c4dcf82c42d59ad`. CRC10/10, Manifest8/8, SUMS9/9, PNG7/7 decode PASS, Art5/5 규격·alpha min0/max255 및 경계 여백 PASS. Manifest 자기/SUMS 제외, SUMS에 최종 Manifest 포함. 대화 납품, GitHub 바이너리 미업로드.
- USER_REVIEW_PENDING / OFFLINE_QA_PASS / NOT_UNITY_APPLIED. 30px 세부 질감 감소, 실제 제품 Canvas/상점/인벤토리 검수 및 화풍 승인 별도. 기존 ID/가격/드롭률/효과/원화/Save/UserData/#85 HOLD 보호. Unity 실행/제품/main 변경0.

---

# 2026-12-04 / Issue #135 — 저장 슬롯 좌측 일러스트 v3 대표 선택 및 독립 부품 납품

- 기존 휠체어 v1/v2 좌측 일러스트 미승인 및 전면 재제작 발주. 대표 최종 선택: 분홍 머리 세린 헤드폰, 금발 미엘 치유사(휠체어 없음), 하렌 바이저, 태온 수호자, 폴 안경 없는 휠체어 마도사. 최종 선택 이미지에서 좌측 그림만 추출, 제품 PNG에 오른쪽 UI/하단 버튼 없음. 원본 crop (0,0)-(789,854), 789×854 RGBA, SHA256 ca05478fc7f5d91853526219c0cbb7bfa5fa5b91775406362628ebc31c5f7c54. crop 내부 RGB 원본 일치, 추가 재작화/비율 왜곡 없음. 원안에서 휠체어 일부가 화면 우측/하단 경계에 닿는 한계는 유지.
- 사용자 최신 실제 GameView 캡처 1016×571 영역을 이용한 1280×720 오프라인 비교. 좌측 폭 478/1016, 상단 고정·비율 유지, 하단 별도 버튼 footer 예약(약 68px@720p), 우측 UI 변경 픽셀0. 기존 버튼은 별도 원본 캡처 비교용 합성, 제품에는 기존 버튼 프리팹 사용. 로고 포함 고정 그림이므로 저장 슬롯의 별도 로고 중복 방지. 타이틀/기타 승인 UI 보호. 실제 16:9/4:3 Unity 적용·입력·화면비 검수 미실행.
- ZIP `LIMITLESS_SaveSlot_LeftIllustration_v3_REVIEW_20261204.zip`, 5713775 bytes, SHA256 `c85924027812ded6dc0d6790899e1c9dbae907250623b522b21cdeafdceb16ad`. CRC7/7, Manifest5/5, SUMS6/6, PNG4/4 PASS. Art1, Review3, Integration/Manifest/SUMS. Manifest 자기/SUMS 제외, 최종 Manifest SUMS 포함. 대화 납품(바이너리 GitHub 업로드 아님).
- USER_SELECTED_ART / OFFLINE_QA_PASS / CODEX_REVIEW_PENDING / NOT_UNITY_APPLIED. Unity 6000.6.5f1, 기존 저장/스크롤/개인 Save/UserData/월드 HUD/#85 HOLD 보호. Unity/제품/main 변경0.

---

# 2026-12-03 / Issue #135 — 월드 HUD v2 표적 배치 보완 납품

- 대표 발주 및 [Codex 검수 댓글](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7371424969) 확인. 로컬 보고 7542c134a7a42dca7e710faa16f19257efded735은 REMOTE_NOT_PUSHED로 직접 조회 422. v1 ZIP 실물 SHA256 d8e01e3ac9b1f3ba3480708502e3385f7a7fdb5c5620e4456e9b2b0aad47e927 일치.
- v1 Art 33/33 byte identical. WorldMenuBarFrame_Compact_v2.png 1000×132 RGBA 1종만 추가(기존 프레임 파생 9-slice LBRT24). 1280×720 top-left tray (766,590,500,66), 버튼 (774+81*i,594,78,58), icon32px, 검수 글자16px, 토글 기존 위치 유지. 순서 퀘스트/스킬/장비/가방/동료/도움말. 기존 5상태 부품과 접힘·펼침 유지, 조작 안내 도움말 내부.
- 실제 v1 1017×569 접힘 캡처를 동일 1280×720 확대 기반 합성. 계단 ROI (625,560)-(758,683), 목표 ROI (810,546)-(963,589)에서 v1 펼침-접힘 변경 픽셀 각각 13403/6579 → v2 0/0. tray/토글 외 변경0, 상단 HUD 변경0. 캡처별 표적 검증이며 모든 카메라 위치 보장 아님. 기존 캡처에 없는 퀘스트 미니 패널을 임의 삽입하지 않음. 실제 TMP, 공식 길 문장, 퀘스트 미니/목표/NPC 공존 및 마우스·키보드·물리 게임패드 입력/모달 소유권 QA HOLD. 기존 Start/South/F10 충돌 확인 필요. 장비 연동/사수2펫 미구현 HOLD.
- ZIP `LIMITLESS_WorldHUD_v2_TARGETED_REVIEW_20261203.zip`, 8225576 bytes, SHA256 `ae50cf4c808fe71231d84f440333b16012595535dc7fb2405b8c47618443ec39`. CRC45/45, Manifest34/34 Art, SUMS44/44, PNG41/41 decode PASS. Art34 RGBA 규격 검증. 1280×720 접힘/펼침 각각 및 비교판, v1 펼침 참고, compact 상태 비교, QA_Targeted_v2.json/Integration/Manifest/SUMS 포함. Manifest Art만, SUMS 자체 제외 최종 Manifest 포함. 기존 33개 승인 후보 원본 변경0. 신규 생성 시안은 실제 캡처 증거로 사용하지 않음.
- 상태 TARGETED_LAYOUT_REVIEW_CANDIDATE / OFFLINE_QA_PASS / CODEX_REVIEW_PENDING / NOT_UNITY_APPLIED. ZIP 대화 납품, GitHub 바이너리 업로드 아님. Unity 실행/제품/main 변경0, 기존 UI v2/Save/UserData/#85 보호.

---

# 2026-12-03 / Issue #135 — 저장 슬롯 휠체어 일러스트 v2 무결성 표적 수정

- 대표 발주 및 [Codex 검수 댓글](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7372075397) 확인. 로컬 보고 a578b4152297992c99b95e2d7dee4f92ffa56ab0은 REMOTE_NOT_PUSHED, GitHub 직접 조회 422; 댓글 및 기존 ZIP 실물로 불일치2 재현. 기존 ZIP SHA256 90b66c8d89037ef42be58e8abb2ce89ab7aa8ba1c961ec031ed61c7ddd07f824 일치.
- 수정 파일 오직 Docs/Manifest.json 및 SHA256SUMS.txt. Manifest 파일 목록에서 자기 자신과 SUMS 제외, integrity_policy 명시. 최종 Manifest를 포함한 6개 파일을 SUMS에서 검증, SUMS 자체는 외부 ZIP SHA256 및 CRC로 검증. 순환 자기 참조 없음.
- 납품 `LIMITLESS_SaveSlot_Wheelchair_Art_v2_TARGETED_REVIEW_20261203.zip` 3715322 bytes, SHA256 `2e97c89f8ba5b0deec171040242efb3eb8ff9fc1c416396310443d142f7dfa9c`. 자체 재개봉 CRC7/7, Manifest5/5, SUMS6/6, PNG4/4 규격·디코드 PASS. 나머지 payload5/5 byte identical, PNG4종 decoded pixels 변경0. 제품 후보 777×807 RGBA SHA256 c435079deb1bb426ac0b614c0e9ce26b31847880828ec9a1576b24046c5c369f 유지. Manifest SHA256 51d0809ec717a1e63512cf7a7e22facb4a9a862e91290cb17315a617519bc787 (2412 bytes), SUMS SHA256 ee33bae7c47d4393e5d5eb5a16b0a019b086ba3c672dc2d91b375829343e6bdc (568 bytes).
- 상태 TARGETED_INTEGRITY_FIX / OFFLINE_QA_PASS / CODEX_REVIEW_PENDING / NOT_UNITY_APPLIED. 기존 PNG/리뷰/Integration 원본 모두 보호. 그림 재제작·픽셀 변경·Unity 실행/적용·제품/main 변경0. 기존 화면비/로고 중복 등 제품 적용 검수는 별도. ZIP 대화 납품, GitHub 바이너리 업로드 아님.

---

# 2026-12-03 / Issue #135 — 저장 슬롯 좌측 일러스트 휠체어 보완 (대표 정정)

- 대표가 실제 캐릭터 선택 GameView를 제공하며 바위 때문에 좌측 메인 일러스트에 휠체어가 보이지 않는 점을 지적. 이전 50조합 슬롯 행 검수 계약은 지적을 잘못 해석한 것으로 이번 작업 범위에서 철회/보류. 별도 지시 없이 실행 금지.
- 대표 확인 시안에서 왼쪽 일러스트만 분리한 독립 불투명 RGBA PNG 777×807 1종 납품. ZIP `LIMITLESS_SaveSlot_Wheelchair_Art_20261203_REVIEW.zip`, SHA256 `90b66c8d89037ef42be58e8abb2ce89ab7aa8ba1c961ec031ed61c7ddd07f824`, CRC7/7·SHA6/6 PASS. 사용자 캡처 좌측 패치 외 변경 픽셀0. Review 비교판 및 명세/Manifest 포함. ZIP은 대화 납품이며 GitHub 바이너리 업로드 아님.
- 생성 시안 기반으로 좌측 풍경·로고·캐릭터 디테일 일부 차이 있음. 로고 포함 고정 합성 패널이며 기존 승인 로고 중복 방지 및 실제 v2 원화/배치 대조 필요. 우측 슬롯, 타이틀, 생성 UI, 월드 HUD, Save 보호. 실제 Unity 적용/제품 수정/main 변경0. Codex 검수 후 별도 적용 승인.

---

# 2026-12-03 / Issue #135 — 저장 슬롯 휠체어 외형 표적 검수 승인

- 대표 지적 및 보완 승인. UI v2 슬롯 예시 시각 남성 사수 반복 사용으로 지체 외형 검수 누락 확인. 실제 최신 본편 표시 오류는 미확인.
- [검수 계약](https://github.com/HappyPaul812/Project-Limitless/commit/42e446e09379ca4505b01fd4cd294618d7cc4c22): 실제 공식 원화·길/성별/직업 매핑 50조합, 지체10종 휠체어 바퀴·발판·전신 잘림/왜곡 집중 검사. 없는 원화/매핑은 BLOCKED, 정상 항목 KEEP, 오류에만 최소 수정. 개인 Save/UserData 대신 격리 합성 Save, 기존 슬롯/스크롤/Continue 보존. 50개는 검수 조합 수이지 저장 슬롯 개수 변경 아님.
- 별도 Codex 착수 전 문서화만. 신규 원화·Unity/제품/main 변경0, 승인 UI v2 및 월드 HUD 보호.

---

# 2026-12-03 / Issue #135 — 싱글플레이 HUD 하단 메뉴 6종 확정

- 대표 직접 지시: 하단 키 설명 대신 **퀘스트 | 스킬 | 장비 | 가방 | 동료 | 도움말**. 퀘스트 목록, 자신·동료 습득 스킬 목록/교체, 신규 장비, 인벤토리, 플레이어 제외 동료 캐릭터·펫(플레이어 사수면 펫2), 키 설명 및 기타 도움말. 기존 키 기능/상황별 상호작용 유지.
- [결정 정본](https://github.com/HappyPaul812/Project-Limitless/blob/docs/art-renewal/문서/00_프로젝트/팀운영/20261203_WorldHUD_Menu6_User_Decision.md) / commit 987f564d1d5c970c1f17a55e4bf3d7c8d9217f62. 10/13 기존 기획의 전투 밖 무료 스킬 교체·최대6슬롯 유지, #46/#70 과거 격리 저장·복원 구현 보고 확인. 최신 로컬 스킬·인벤토리·동료 메뉴 동작 확인 필요. 장비 신규 구현 대기. 미확정 세부 기능 임의 추가 금지.
- 대표 제공 실제 묘지 입구 화면 및 두 번째 남색·금색 외형 방향 계승. 이번 승인 범위는 여섯 상시 메뉴에 한정하며, 기존 상단 HUD·공식 길 문장·월드·UI v2 보호. 멀티플레이 HOLD. 이번은 문서화만, 신규 PNG/Unity/Codex/제품/main 변경0.

---

# 2026-12-03 / Issue #135 — 싱글플레이 월드 HUD 외형 파일럿

- 대표 후임 진행 지시. 이전 4ac6562e 기준의 실제 10/23 F1·서릿길 마을 Unity 캡처 2장을 GitHub에서 다시 직접 열람. 최신 로컬 GameView 미확보. 원본 이미지의 컨테이너 반입 실패로 원본 픽셀 유지 합성 비교판 미완료. 생성한 UI 외형 파일럿은 실제 GameView가 아니며 신규 월드 그림을 만들지 않음.
- 후보 파일 `a_clean_flat_ui_mockup_hud_design_for_a_2d_jrpg.png`, 1672×941 RGB, 1349992 bytes, SHA256 `fdb5e624d51859b1ffc7877bd247aa58cc96738c98cab57801f22038c38e5ba0`, PNG decode PASS. 대화 이미지 생성 결과이며 GitHub 바이너리 업로드 없음. 독립 게임용 부품 아님.
- 실제 1280×720 배치에서 상단 Lv/EXP 320×72 및 하단 목표 안내 460×248 범위 유지 필요. 원형 빈 영역에는 기존 공식 길 문장 적용. 상황별 안내/상호작용 및 비활성·포커스 표현, 원본 비교 및 조작 QA 미완료. 미술 승인 전 양산/Unity 적용 금지.
- 상태 `VISUAL_STYLE_PILOT / EXACT_GAMEVIEW_COMPOSITE_HOLD / USER_REVIEW_PENDING / NOT_UNITY_APPLIED`. UI v2, 기존 자산, Save, #85, main 보호. 신규 제품 부품 ZIP/Unity 실행/제품 수정0.

---

# 2026-12-03 / Issue #135 — 싱글플레이 월드 HUD 재시안 기준

- 대표 재시안 지시 "그려봐 그럼." main 207ff5598e23f09c0207acea3a2c26e409f6e901의 WorldExperienceHud, QuestHudPresenter, QuestNavigationPresenter, Main23GuidanceHud, NpcInteractionPrompt, InteractionSystem, InventoryPresenter, PartyManagementPresenter 확인. 실제 2026-10-23 Unity 캡처 두 장 직접 열람: Evidence/Main23FirstPlayable20261023/F1_TwoTraces_UnityCameraUI.png blob e4f7fac959600105bac4fb2a63d4b274d6b29183 및 Evidence/Main23Presentation20261023/Village_Presentation_1280x720.png blob 59669318638ff867a0f58cf12e62bd7b6fa85e74. 과거 캡처이며 최신 로컬 GameView 미확보. 현재 제품과 동일하다고 단정 금지.
- 실제 Main23 예시의 기존 상단 좌측 길 문장/Lv·이름/EXP(320×72), 우측 설정 F10, 상황별 목표 알림·월드 상호작용/캐릭터 머리 위 이름, 하단 좌측 목표 안내(460×248)/목표로 이동·조사/선택·마을 출구로 이동·이동 취소 유지. 화면 중앙 단일 플레이어, 직교 2D 탑다운 카메라·타일·원화 규모 보존. 파티 HP/MP 카드, 상시 가방/메뉴 버튼, 초상화, 미니맵, 동료 필드 동행 등 미확인 신규 표시 금지. 제안은 기존 패널 안의 남색/금색 테두리·문자 대비·간격·포커스 개선에 한정. 원화 재작화 금지.
- 시안은 미술 검토용이며 실제 캡처와 신규 생성 그림을 혼동하지 않는다. 최신 로컬 GameView 및 실제 공식 원화와 픽셀 일치 검증, 입력/동선/해상도 QA는 별도. UI v2, Save/UserData, main, #85 보호. 부품 양산/Unity 적용 금지. 이전 멀티플레이 참고 시안 HOLD 유지.
 
---

# 2026-12-03 / Issue #135 — 월드 HUD 시안 보류 및 2D Top-Down 원칙 재확정

- 대표 직접 결정: "이건 멀티 플레이 지원할 때 그때 쓰고. 그리고 우리는 2d 탑다운 게임이라는거 잊지 말아줄래?" 기존 설원 마을 HUD 생성 비교판은 **FUTURE_MULTIPLAYER_REFERENCE / SINGLEPLAYER_REJECTED / HOLD**. 현재 싱글플레이 제품 적용·부품 양산 금지. 멀티플레이 구현이나 사양 승인으로 해석하지 않는다.
- 앞선 생성 비교판의 '현재 화면'은 실제 Unity 캡처가 아닌 생성 이미지였으며, 등장 캐릭터·HP/MP·퀘스트·버튼·필드 원근은 현행 제품 근거로 검증되지 않았다. 실제 비교 증빙으로 사용 금지.
- LIMITLESS는 **2D Top-Down + 턴제 JRPG**. 월드 리뉴얼은 실제 현행 게임 카메라·타일/스프라이트·싱글플레이 필드 표시와 기능 계약을 기준으로 한다. 파티 전원 동행 연출, 새 초상화·버튼·정보·기능을 임의 추가하지 않는다. 남색·황금 UI 계승, 실제 휠체어 이동 동선과 필드 시야 보호. 마우스/키보드/게임패드 접근성 유지. 다음 시안 전 현행 코드와 실제 GameView 확보·대조 필수. 실제 자료 없으면 비교판 HOLD.
- #135 최신 Codex [적용 댓글](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7364267287) 확인: UI v2 승인 부품 및 슬롯1~5 ScrollRect 로컬 제품 6bee3b4baa89764d4b87fec1770fe590db71f242 적용, 원격 제품 Push/병합 없음. 격리 가상 입력/합성 IME/Save 검증과 실제 물리 입력·Windows IME·화면 품질 미검증 구분. UI v2 추가 수정 금지.
- 이번은 사용자 방향 정정 및 문서 인계만. 신규 원화/Unity 실행·적용/제품/main 변경0. 전투 HUD·상점·대화창 제외 유지.

---

# 2026-12-02 / Issue #135 — UI 구성 요소 v2 표적 보완 납품

- 대표 직접 발주: #135 및 Codex 27f1fab4 검수 근거, 슬롯 장식/정보·Step1 임시 캐릭터·완료/비활성 단계 구분·선택/완료/비활성 문자 및 체크. 기존 PASS/공식 길 문장5/스크롤 유지, 전체 재제작 및 Unity 적용 금지. Codex [#135 댓글 7346609199](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7346609199) 직접 확인. 27f1fab4는 LOCAL_COMMITTED/REMOTE_NOT_PUSHED로 GitHub 직접 조회 422; 로컬 보고 원문 미열람. 기존 ZIP SHA256 6d2c8a45fe2fecb5fcb12b7cf51ea0442b11ccc8d1f1b8cc75ad76580840cfea 일치 확인.
- Art 기존70 중 SlotRow 7상태 + Step_Complete/Inactive 2종만 수정(9), 슬롯 전용 장식 패널/헤더 장식2 추가, 총72 RGBA. 나머지61 PNG byte SHA256 일치, 기존 승인 Reference6 byte 동일. 기존 Step_Active/Check/배경/로고/카드/버튼/스크롤바 보호. 공식 PathSymbol5 미변경/신규 제작0; 기존 Step2~4 합성판의 단계띠 밖 pixel diff0 (native 1672×941, diff bbox (234,214,1438,276)), 실제 제품 PathSymbol 직접 참조 계약 유지.
- 슬롯 승인 참고에 맞춘 독립 9slice 프레임과 row LBRT24/전용 패널32, 좌측 캐릭터·레벨/이름·위치/직업/길 문장·선택 체크/문자. 사용 불가 및 빈 슬롯 예시와 스크롤 상/하 정적 비교. 저장일·플레이시간은 기존 제품 데이터 미확정으로 추가하지 않음. 실제 BootstrapLoader는 고정1~5행; ScrollRect 구현/포커스 자동 스크롤 후속 검증, 기존 저장1~5 및 기능 보호. 예시 이름/레벨은 실제 Save 아님. 전체 확대/재제작 없음.
- Step1 실제 main e750e4548bc402c5336caccfe94f0905caff2254의 CharacterCreation.unity 및 두 Base Walk128 PNG/meta 직접 확인. 남성 Git blob 085de3a4a13d2215fe52bd3385d87f6e19988c9c GUID 67d92138ffadaac4ebc6cc295a7719f6 fileID 5249180244662576433, 여성 blob 899baab5c5c6a63c298365ff8309a805e9e4a914 GUID 08b87531155d89246b5290f0c8dc08c5 fileID -4202641690109842950. 원본 512 RGBA 디코드 후 좌상단 128셀 64px 최근접 샘플링/최대63색/alpha80 threshold의 검수용 이미지2(Reference). 실제 제품 기존 Sprite 참조, Review/Reference import 금지. 슬롯 예시는 기존 Step4 HTML의 시각 남성 사수 검수용 축소 이미지와 길 문장 반복 사용, 실제 50종 외형 구현 검증 아님.
- 완료 solid double rim+기존 Check+완료, 진행 중 기존 Step_Active+번호/진행 중, 비활성 interrupted inner rail+번호/대기. 회색조 실제 부품 조합 정적 시각 검토 PASS, 색상 비의존. 선택 체크+선택됨 및 사용 불가 별도 문자. 포커스 별도 상태 유지. 실제 입력/스크롤/Unity/Save 미검증.
- 실물 ZIP LIMITLESS_UI_Components_v2_Targeted_20261202_REVIEW.zip, 31450896 bytes, SHA256 4b03995a6a4372cf3ad892cf545777c8f53ebb78346f5254fd4294a1ad695a45; CRC100/100, Manifest98/98, SHA256SUMS99/99, Art72/72 RGBA decode PASS. Docs/TargetedDelta.json 변경전후 및 보호61 해시, QA_Targeted.json, AssetContract/Layout/CODEX_Integration 갱신, Review/Targeted_Before_After.png, StepStates_Color/Grayscale, Slots_Approved_vs_V2, Slots_ScrollBottom, All6 포함. 기존 ZIP 별도 보존. 대화 다운로드 Limitless_remodeling 별도 경로, 사용자 F: 자동복사/GitHub 바이너리 업로드 아님.
- 상태 TARGETED_COMPONENT_CANDIDATE / OFFLINE_QA / USER_REVIEW_PENDING / NOT_UNITY_APPLIED. 가려진 풍경/위치 고정 로고 기존 제약 유지. 기존 Unity6000.6.5f1/Save/UserData/공식 원화/#85 HOLD/main 보호. Unity/Codex 실행/제품 적용0. 다음: 대표·기획 표적 검수 및 Codex 변경9/추가2/보호61 대조, 기존 PASS 반복 금지. 실제 게임 적용 별도 승인. #136 별도 승인 대기.

---

# 2026-12-02 / Issue #135 — 4단계 미술 승인·UI 제품용 분리 부품 검수 납품

- 대표 직접 승인·발주: "좋아 이걸 게임에 적용할 수 있게 각 부품으로". 4단계 USER_VISUAL_APPROVED. 타이틀~캐릭터 선택~생성 1~4단계 승인 방향 보호. 이번은 분리 부품 제작 및 적용 계약 후보이며 Unity/Codex 실제 적용 승인으로 확대하지 않음.
- Library 실제 원본 3종 회수: 타이틀 SHA256 2666631081591ad3fa12eab07d5e86820a6e5c686fc02e8a9190e7a90d4522f9(기존 승인 해시 일치), 슬롯 f0b3d37c44c0b16bf70023623cb43151e73d8d33e34ccac81f056a64e8a4d30c, 기본 정보 cf80888ac8c41dea9511ae215c5b1f59d1041181d3dc254f218491dd74351c4b. 2~4단계 HTML/PNG 검수 자료 활용. 원본3 1672×941 RGB 보존.
- Art 70개 RGBA PNG(고정 배경3+로고 위치고정 패치3, 공용 UI64). 기존 합성 원화의 숨은 풍경은 미복원, 컷아웃 투명부는 실제 지정 좌표에서 Opaque_Cover/패널로 반드시 덮음. LogoRegion은 하늘 포함 직사각 패치이며 투명 로고 독립 활용 불가. 프레임·버튼·행·카드·선택/포커스/스크롤·입력·진행 단계 등 CSS 기반 독립 재구성 후보, 원안 장식/배치 차이 있어 미술 검수 필요. 글자·캐릭터·문장·스킬 아이콘을 UI 부품에 합성하지 않음. 기존 공식 Sprite 직접 연결, 50 외형 READY 계약 및 PathDefinition/JobDefinition 유지.
- ZIP LIMITLESS_UI_Components_20261202_REVIEW.zip 27365655 bytes SHA256 6d2c8a45fe2fecb5fcb12b7cf51ea0442b11ccc8d1f1b8cc75ad76580840cfea. CRC89/89, Manifest87/87, SUMS88/88 검증 PASS. PNG70 decode/RGBA/크기 PASS, 고정 배경의 남긴 픽셀 원본 일치, 실제 PNG 조합 6화면 및 부품판 포함. Review는 오프라인 정적 합성판(슬롯 예시 데이터, Step1 실제 기본 Sprite 미연결, Step4 축소 검수 샘플1종). Unity 화면·실제 조작·50 원화·Save 검증 아님.
- Docs/AssetContract.json(Import 후보 및 9-slice LBRT), Docs/Layout.json(고정 배경 컷아웃/정규화 좌표·레이어 순서·6화면 배치 후보), Docs/CODEX_Integration.md(기존 기능 유지·접근성·저장·표적 QA). Art만 제품 후보, Reference/Review import 금지. 신규 70개 도입 여부는 실제 검수 후 결정. 현행 5슬롯 저장 구조 확대 별도 기획 승인, 스크롤형 UI 조건 및 게임패드 실제 조작 보존.
- 상태 COMPONENT_CANDIDATE / OFFLINE_ASSEMBLY_QA / USER_REVIEW_PENDING / NOT_UNITY_APPLIED. 실물은 대화 다운로드, GitHub 바이너리/F: 자동복사 아님. Unity6000.6.5f1/원본 Save/GUID/기승인 원화/#85/main 보호. Codex·Unity 실행/제품 변경/main 변경0. 다음: 분리 부품 미술 검수 후 Codex 읽기 전용 현행 계약 대조 및 격리 적용 승인, 전체 입력·저장 회귀 검증. #136 별도 승인 대기.

---

# 2026-12-02 / Issue #135 — 3단계 미술 승인 및 4단계 최종 확인 시안

- 대표 직접 승인: "좋아. 다음." 3단계 USER_VISUAL_APPROVED / NOT_UNITY_APPLIED. 4단계 오프라인 시안 납품, USER_VISUAL_APPROVAL_PENDING / NOT_UNITY_APPLIED.
- main e750e4548bc402c5336caccfe94f0905caff2254의 최종_확인.md, Player_Appearance_선택_Save.md, FinalConfirmationController.cs 확인. 자동 Gender/Path/Job 매핑 READY50/BLOCKED0 최신 계약 우선. 이전 단계의 배경·공식 길 문장 축소본·5직업 정보 재사용. 좌측 캐릭터 이름/성별/미리보기, 중앙 선택한 길/실제 PassiveDescription 전문/직업 역할/패시브/시작 스킬3, 우측 6능력치 기본10+직업 보너스2개(+2씩), 추천 비강제. 게임 시작 황금색 강조·초기 포커스, 이전/다음 실제 기능 불변.
- 공식 예시 원화 Unity/Client/Assets/_Project/Art/Characters/Player/Validated50/Vision/Visual_Marksman_Male.png, Git blob 998ae8e61c834ba06cfb7844daf6dc9af68b078a, 512×512 RGBA 직접 base64 열람/PNG 디코드. 첫 정면 128셀을 64px 최근접 샘플링/31색 양자화·알파 이진화한 미리보기용 데이터로 사용(원본 그대로가 아님). 나머지 49조합 원화 실제 연결 미완료로 명시적 빈 프리뷰 표시; 공식 TraitIcon 및 스킬 PNG 미연결(텍스트만). 원본 재작화0, 제품에서는 기존 정본 Sprite 자동 매핑 및 TraitIcon/SkillIcon 직접 참조 필요.
- 실물 HTML LIMITLESS_CharacterCreation_Step4_Offline.html 2958194 bytes SHA256 21670f0473b971ced53b3f6c2ba44a2c0f65ac7b95dedaa296dc181e92896ef6; PNG LIMITLESS_CharacterCreation_Step4_Review.png 1648×928 1257656 bytes SHA256 805350d198cde57e289f4c707e1d3ef06440fa8265f1cae9d102bf5e5ea0f5bc. 대화 납품, GitHub 바이너리 업로드/F: 자동복사 아님.
- Chromium 직접 URL 정책 차단으로 HTML 내용 주입 및 테스트 쿼리 대입 검수. 50/50 정보 표시/문장 이미지 로딩/6능력치/보너스2/스킬3/패널 넘침 없음, 예시 1종 원화 표시, 초기 게임 시작 포커스/Enter·Space/방향키/Escape 팝업 및 포커스 복귀 PASS, JS오류0. 물리 게임패드, 50종 실제 원화, Unity 런타임/이전·시작 실제 화면 전환/Save 미검증. URL 검수 파라미터는 이전 단계 선택값 전달 구현 아님. 게임 시작 버튼 시안은 안내 팝업만. 기존 승인 아트/Save/GUID/Unity6000.6.5f1/main 보호, Unity/Codex 호출0.
- 다음: 4단계 미술 승인 후 타이틀부터 생성 4단계까지 통합 시각 검토·제품용 분리 자산 준비 및 Codex 적용 계약 제안. 사용자 별도 승인 전 실제 제품 적용 금지. #136 별도 승인 대기.

---

# 2026-12-02 / Issue #135 — 2단계 미술 승인 및 3단계 직업 선택 시안

- 대표 직접 승인: "전임자가 2단계 했고 좋아 3단계 해봐." 2단계 USER_VISUAL_APPROVED, 제품 적용/실제 게임패드 검증은 미완료. 3단계 제작 승인 및 오프라인 시안 납품, USER_VISUAL_APPROVAL_PENDING / NOT_UNITY_APPLIED.
- 이전 2단계 HTML 실물 Library 회수(2949390 bytes), 배경·공식 길 문장 5종의 시안용 축소본 재사용. main e750e4548bc402c5336caccfe94f0905caff2254의 JobDefinitions 5종, PathDefinitions 5종, JobSelectionController, CharacterCreationStatsCalculator, BattleUiIconCatalog, 직업_선택.md 직접 읽기. 직업별 icon fileID 0으로 전용 직업 문장 없음. 신규 직업 문장을 임의 생성하지 않고 텍스트 카드로 구성, 공식 시작 스킬 PNG 실제 바이트는 미확보하여 텍스트로 표시. 향후 실제 카탈로그 Sprite 참조 권고. 5종 직업, 길별 추천2종, 15 시작 스킬명, 직업 고유 패시브 요약, 6능력치 기본10/직업 보너스 각 +2(총+4) 표시. 수호자 패시브는 현행 데이터의 1차 설계 문구 유지; 스킬 세부 수치 확정/변경하지 않음.
- 시안에서 길 변경은 25조합 검수용 셀렉트이며 실제 제품은 이전 단계 선택값 유지. 실제 캐릭터 이름/외형/스프라이트 미연결. 이전/다음은 안내 팝업만; 실제 장면 전환·저장·물리 게임패드·Unity 검증 없음. 키보드/게임패드 API 입력 경로 제안 포함. 승인 후 실제 캐릭터 프리뷰와 원본 스킬 Sprite 연결, 4단계 최종 확인 후속.
- 실물 HTML LIMITLESS_CharacterCreation_Step3_Offline.html 2951376 bytes SHA256 f294a318a6549c59c5d23d226c3c2e9fab2b9197a45299b1b20d3175e7cb0a4d; PNG LIMITLESS_CharacterCreation_Step3_Review.png 1648×928 1307997 bytes SHA256 b90d9d5728c5749bfbd2b4c19caaf753367d8b1e18864368e796ed791518196c. 대화 납품, GitHub 바이너리 업로드/F: 자동복사 아님.
- Chromium 내용 주입 검수: 25/25 길×직업 선택, 각 추천2/선택1/시작스킬3/보너스2/길 이미지 로딩 PASS, 방향키·다음/Enter·Escape 팝업 PASS, JS 오류0, 패널 overflow0. 최종 문구 및 보너스 괄호 표기 소폭 보완 후 PNG 재캡처. 물리 게임패드 및 실제 제품 검증 별도. 기존 원화/Save/GUID/Unity6000.6.5f1/main 보호, Unity/Codex 호출0, #136 별도 승인 대기.

---

# 2026-12-02 / Issue #135 — 캐릭터 생성 2단계 공식 길 문장 오프라인 검수 시안

- 상태: ART_PREVIEW / BROWSER_QA_PASS / USER_VISUAL_APPROVAL_PENDING / NOT_UNITY_APPLIED. 승인된 1단계 배경·타이틀 및 전임 브라우저 시안 레이아웃 재사용. 5종 선택 카드, 하단 상세·고유 능력 텍스트·비강제 추천 직업, 이전/다음 버튼. 기존 능력 설명은 전임 HTML 재사용, 최신 제품 수치 재검증 별도.
- main e750e4548bc402c5336caccfe94f0905caff2254의 Unity/Client/Assets/_Project/Art/Characters/PathVisuals/ 실제 PNG 5종 직접 읽기·디코드: Symbols/PathSymbol_Vision.png c273d3dae605bca85edde7eaba8747ed530fdbed; Symbols/PathSymbol_Hearing.png d8c21bd15e34c24874e32942b15e984a1d740809; Intellectual/Path_Intellectual_Companion_Emblem.png 41177d9a44df784718029dfa1b31bf51b046fa48; Symbols/PathSymbol_Mobility.png 5abf7be0dc4f5d9a58738e975da55dc2a7484d23; EmotionalScar/Path_EmotionalScar_Heart.png 60cf9024c5cb769962fe72ec0ecabb9a7b3f38ef. 원화 재작화0. 시안 전용 80px 축소·64색 이내 양자화, 지적 비율 보정, 마음 외부 연결 검정 배경 마스킹. 제품 적용 시 기존 정본 Sprite 직접 참조 필수.
- 실물: LIMITLESS_CharacterCreation_Step2_Offline.html 2949390 bytes SHA256 dc38b2a65a960b8b2304cd198cdd0ae571a2fbe9a9473f0507d2a2f3b1ae1ab7; LIMITLESS_CharacterCreation_Step2_Review.png 1648×928, 1424634 bytes SHA256 1a76d858d1e6a6613198c6978f385466e85b3f3551c042fd02172a9b7c13d74b. HTML 자체 이미지 포함. 대화 납품, GitHub 바이너리 업로드/F: 자동복사 아님.
- Chromium HTML 내용 렌더 이미지5/5, 클릭 선택5/5, 좌우 선택/아래 다음 버튼 이동/Enter/ESC 안내 PASS, JS 오류0. 컨테이너 file:// 직접 열기 정책 차단으로 HTML 내용 주입 렌더로 검증. 물리 게임패드·Unity·실제 화면 전환/Save 미검증. 이전·다음은 시안 안내까지만.
- 사용자 미술 승인 후 3단계 직업 선택. Codex 호출0/Unity 실행0/제품 적용0/main 변경0. 기존 원화/Save/입력·접근성 보호. #136 별도 승인 대기 유지.

---

# 2026-12-02 / Issue #135 — 캐릭터 생성 1단계 기본 정보 미술 승인

- 대표 "좋아." 승인. 승인된 타이틀의 밝은 픽셀풍 배경과 남색·황금 프레임, 4단계 진행 표시, 남성/여성 카드, 이름 입력(한글/영문/숫자 1~12자), 다음 버튼의 미술 방향 승인. 시안은 GitHub 실제 Male/Female Base Walk 128 시트를 확인한 뒤 외형 참조로 그린 합성 시안이며 적용 시 기존 승인 Down Idle 원본 사용. 기존 성별+길+직업 자동 매핑 및 Save 보호. 실제 키보드/마우스/게임패드 입력·한글 IME·게임패드 이름 입력은 구현/검증 별도. 시안에는 이전 버튼이 없으므로 슬롯 복귀 경로는 후속 설계 검토. USER_VISUAL_APPROVED / PRODUCT_ASSET_PREPARATION_PENDING / NOT_UNITY_APPLIED. 다음 길 선택 5종, 기존 공식 PathSymbol/TraitIcon 및 비강제 추천 보존. Codex/Unity/main 변경0.

---

# 2026-12-01 / Issue #135 — 스크롤형 캐릭터 선택 게임패드 지원 조건부 승인

- 대표 직접 승인 조건: "게임기로도 되면 승인,". 스크롤형 캐릭터 선택 디자인 방향은 게임패드로 전 과정 조작 가능하다는 조건으로 승인(USER_DIRECTION_CONDITIONALLY_APPROVED / GAMEPAD_QA_PENDING). 실제 구현/제품 적용 및 검증 완료 승인은 아님. 기존 마우스·키보드 지원도 보존.
- 후속 구현/검증 조건: 방향 패드 및 왼쪽 스틱으로 행/버튼/스크롤 이동, 선택 항목 자동 스크롤과 명확한 포커스, 확인/취소 버튼으로 이어하기·새 캐릭터·삭제 확인·타이틀 복귀·시작 이야기 다시 보기 조작. 삭제는 취소 기본 포커스와 명시적 재확인, 입력 중복 방지. Xbox/PlayStation/Switch 계열 버튼 표기는 실제 플랫폼/장치 지원 및 매핑에 따라 결정; 콘솔 출시/빌드 지원을 확정한 것은 아님. 마우스·키보드·패드 전환 및 빈 목록/긴 목록/손상 저장 검증 필요.
- 총 저장 가능 수 미확정, 기존 5슬롯 데이터 보존/호환 별도 기획·구현 검증. Codex 및 Unity 실행0, 실제 게임패드 QA 미실행, main/제품 변경0. #135 타이틀 승인 및 #136 NPC 별도 유지.

---

# 2026-12-01 / Issue #135 — 저장 슬롯 스크롤형 목록 전환

- 대표 직접 정정: "저장 슬롯은 정확히 5개로 유지. 이건 아니고, 스크롤로 하게.." 기존 5개 고정 슬롯 UI 제약을 폐기하고 스크롤형 캐릭터 선택 목록으로 시안 수정. 전체 최대 저장 개수는 미확정(무제한으로 단정하지 않음). 한 화면에 보이는 행 수와 총 저장 가능 수를 분리. 휠, 클릭 가능한 스크롤바/상하 이동, 키보드 방향키 및 선택 포커스 자동 스크롤 권고.
- 현행 BootstrapLoader/GameSaveService의 5슬롯 구현을 변경하는 것은 후속 기획·Codex 구현 및 저장 호환 검증 대상. 지금은 시각 설계만. 유효 캐릭터 이어하기/삭제, 새 캐릭터, 손상 저장 비활성/안내, 시작 이야기 다시 보기, 타이틀 복귀 유지 또는 제안; 실제 사용자 생성 캐릭터 데이터만 표시, 미구현 플레이 시간·저장 날짜 제외. #135 승인 타이틀 및 #136 NPC 별도 유지. Unity/Codex/제품/main 변경 없음.

---

# 2026-12-01 / Issue #136 — 아르벨 은행 안내인·장비 상인 2종 납품

- 대표 별도 발주. #135 5인 독립 타이틀 미술 승인/슬롯 후속은 그대로 유지. 최신 기획 개인가방·은행·장비 계약 및 main e750e4548bc402c5336caccfe94f0905caff2254의 Arbel 서비스 목록 확인. 기존 시작마을 은행/장비 512 원본을 Library에서 확보해 Git blob 일치 확인. 역할 재사용 가능하나 지역 복식/최근 아르벨 화풍 차이로 신규 지역 전용 후보 2종 제안. 기존 승인 원본 변경0.
- 은행: 올리브 외투, 안경·장부·열쇠, 차분한 자세. 장비: 적갈색 머리/수염, 실용복/가죽 앞치마/망치·칼집. 512 RGBA 정지 각각1, alpha 외곽0, 가시 높이414px/하단470. SHA256 은행 d43d4a8ba576d3a01c9d0cd251712e538302f90c2731f80732abc66c497c5c0a / 장비 b1da346ebd7690317a229be308bddb3799807e3b7e9711b6112fde36b5b4a06f. 512/128/40 비교판 기존 실물5(아르벨 잡화/펫 관리/서쪽 주민+시작마을 은행/장비) 및 신규2. 파티/포털은 GitHub 실물 직접 열람하였으나 컨테이너 복사 미완, 판에는 미포함. 40px 소품 판독 및 월드 배치 미검증.
- ZIP LIMITLESS_Arbel_Service_NPC2_20261201.zip 3153164 bytes SHA256 a6ed5f26afd2fca10dacb762f192e0750acd33c61c6b5cad772b8e2d2cd706fb / CRC19, Manifest17, SUMS18 PASS. 대화 다운로드 실물, GitHub 바이너리/F: 자동복사 아님. [납품 보고](https://github.com/HappyPaul812/Project-Limitless/commit/38f1786737b6fa524ab5b08ef30c1063d1a8d635).
- FILE_TECH_PASS / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. 초상화/애니메이션/TTS/Codex/Unity/기능/기존 원화/main 변경0. 대표 미술 승인 후 별도 배치 및 기능 기획/검증. 기존 #135 외관 개선 작업과 분리. UNKNOWN146/상업권 별도 HOLD.

---

# 2026-12-01 / Issue #135 — 5인 독립 타이틀 미술 승인

- 대표 "좋아좋아." 승인. 실제 첨부 5인 시트를 참조하여 폴·미엘·태온·세린·하렌을 새롭게 그린 픽셀풍 독립 타이틀. 실제 원본 픽셀 합성 아님, 기존 승인 원화 변경0. 이전 A안은 슬롯 참고용으로만 유지.
- 승인 PNG 리미트리스_꽃피는_계곡의_동료들.png (1672×941 RGB, 3135690 bytes) SHA256 2666631081591ad3fa12eab07d5e86820a6e5c686fc02e8a9190e7a90d4522f9, PNG verify PASS. 대화 실물이며 GitHub 바이너리 업로드/F: 자동복사 아님. [승인 보고](https://github.com/HappyPaul812/Project-Limitless/commit/9df15e44fa69b0ae4df0de9b8945ddb4cda81619).
- USER_VISUAL_APPROVED / PRODUCT_ASSET_PREPARATION_PENDING / NOT_UNITY_APPLIED. 후속 적용용 배경·로고·안내 분리 검토 및 기존 5슬롯 화면 시안 제안. 현재 하단 안내가 이미지에 합성되어 있어 동적 UI 준비 미완. Unity/Codex 호출0, 제품/main 변경0. 별도 적용 승인 필요, 기존 Save/접근성/원화 보호, UNKNOWN146/상업권 HOLD 유지.

---

# 2026-12-01 / Issue #135 대표 피드백 — 독립 타이틀·저장 슬롯 분리 방향 수정

- 대표 지적에 따라 제목+슬롯 동시 표시 A안을 첫 화면 후보에서 제외. A는 슬롯 화면의 색감·패널 참고용으로 보존. 독립 타이틀 → 입력(클릭/키/게임패드 확인, 자동 전환 여부 미확정) → 기존 5슬롯 구조 제안. 별도 로그인·중간 메뉴 추가 제안 없음. 타이틀 진입 입력의 슬롯 중복 실행 방지, 기존 저장/삭제 확인/인트로/접근성 보호. 강제 대기·시간 제한 없음 권고. 최종 디자인 및 전환 방식 승인 대기.
- [수정 보고](https://github.com/HappyPaul812/Project-Limitless/commit/65b80733c2aaa03d461c805eb2ffe0232621ff55). REVISION_REQUIRED / USER_DIRECTION_REVIEW_PENDING / NOT_UNITY_APPLIED. 새 시안/원화 제작0, Unity/Codex 호출0, 제품/main 변경0, UNKNOWN146 및 상업권 별도 HOLD.

---

# 2026-12-01 / Issue #135 게임 외관 리뉴얼 2단계 — 타이틀 파일럿 A

- 최신 기획 [149b8438](https://github.com/HappyPaul812/Project-Limitless/commit/149b84389e19713028d41369a41d49c94628e954) 및 역할 [37df9b67](https://github.com/HappyPaul812/Project-Limitless/commit/37df9b674583b8286802e91ee1eb7d5461e75c7b) 수용. 확인된 런타임 외부 미술0/필수 교체 발주0, UNKNOWN146·상업권 별도 HOLD. 전 챕터 공용 기존 외관 품질 개선 담당, Chapter4 신규 콘텐츠는 신규 아트 담당.
- 기준 main e750e4548bc402c5336caccfe94f0905caff2254의 BootstrapLoader.cs/OpeningIntroController.cs 및 접근성·인트로 계약 직접 확인. 사용자 기존 공모전 PPTX 실제 과거 저장슬롯 캡처 직접 추출, 최신 GameView 미확보. 최신 코드 재구성 별도 표기. 과거 구표기/최신 LIMITLESS 및 인트로 다시보기 차이 구분.
- 시안 A '따뜻한 여정': 1280×720, 왼쪽 타이틀과 임시 벡터 풍경/오른쪽 아이보리 5슬롯. 제목 serif/한글 sans, 숲빛 #315E50/아이보리 #F6F1E5/황동 #AB7430/위험 #833C36, 선택 테두리+방향 표식. 별도 신규 타이틀 씬 추가/기능 변경 아님. 문구·배경·치수·폰트는 미승인 후보. 기존 캐릭터·아이콘·환경·몬스터·VFX 보호. 
- 납품 Title_Comparison.png SHA256 00bdf119a7a22cc9491f9c7638d071a239c51aaa38ab94ef9560a430aef009a6, Title_Pilot_A.png SHA256 b6e1a1091b0c1ba0893650b3e46917e1a9ec7c7013a8d690e9c3da63c9696404, 코드 근사 및 SVG 포함. 대화 다운로드 실물, GitHub 바이너리/F: 자동 복사 아님. [상세 시각 감사·제안 커밋](https://github.com/HappyPaul812/Project-Limitless/commit/77a8ace78732e9330e9e6d84d65672904ff7a91f).
- 상태 SOURCE_CODE_AUDIT_PASS / HISTORICAL_CAPTURE_CONFIRMED / LATEST_GAMEVIEW_NOT_VERIFIED / USER_DIRECTION_REVIEW_PENDING / NOT_UNITY_APPLIED. 다음: 대표 방향 승인/보완 → 타이틀 상세 원화/서체 및 상태별 UX 승인 → 별도 한도 여유 시 Unity QA. Codex 주간7% 보존, 호출0/Unity 실행0/제품 변경0/전체 화면 양산0/main 병합·제품 Push0. 기존 Save/UserData·슬롯·삭제 확인·입력/접근성·인트로 기능 보호.

---

## 2026-11-30 / Issue #124 탈롄트 화폐 아이콘 검수 납품 (최신)

- 최신 외부 감사 [7274415291](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7274415291), 후속 [7276420934](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7276420934), 최신 PLANNING_LATEST 및 피해 틱 승인 [7276867293](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7276867293) 확인. 현재 사용자 발주에 따라 화폐 1종만 제작. 소형 HP/MP 물약 및 기존 승인 아이템은 변경하지 않음. 최신 로컬 외부 화폐 실사용 확정은 Codex 감사 근거이며 정확한 현행 리소스 매핑/슬롯 배율/외부 원화 바이트는 직접 미확보.
- Art/TalentCurrency_Original_128_RGBA.png SHA256 8420e4cab7dcc5b29591278b9b1412b2e1e9f01ab212e8b5ea5288ff2344e1e8. 둥근 금화/굵은 대문자 T 음각/간결한 금속 테두리. 생성 원천 보존, 낮은 알파 제거 및 비율 유지 120px 이내 중앙 정렬. 128x128 RGBA, 네 변 투명, PNG verify PASS. 기존 외부 원화 직접 복제/트레이스 없음.
- 실제 40/30/24/20/14/12px Lanczos 컬러/흑백 축소 PNG 12개, 밝고 어두운 UI 오프라인 1:1 비교판 및 12/14/20px 최근접 6배 확대판. 기존 잡템 참조 4개 비교용 바이트 복사, 원본과 복사본 해시 일치. 최신 런타임 승인 바이트 별도 검증 및 물약 실물 대조는 미완료. 자체 관찰상 12px 흑백에서도 T 형태가 남음. 독립 의미 판독, 실제 Unity 슬롯 및 전체 사용처 확인 미완료. 비교판은 Unity GameView 아님.
- ZIP LIMITLESS_Issue124_TalentCurrency_Original_20261130.zip, 1753536 bytes, SHA256 73cbb4df9e253a47788621f863087d05e2ca00ab48c57afc45d2f5ad20a62ed8. CRC26/26, Manifest24/24 SHA+size, SHA256SUMS25/25 PASS. 대화 다운로드 실물, GitHub PNG 바이너리 업로드/F: 자동복사 아님. Art/1개만 신규 후보. Reference/Source/Review 비교 전용.
- 기존 승인 아이템/물약/투사체/VFX/상태 원화 보호. 기능·가격·획득량·상점 로직·Unity·코드·Save/UserData·#85/#131/#132·main 변경0. Codex/Unity 실행·적용·main 병합/Push0. FILE_QA_PASS / CURRENT_RESOURCE_MAPPING_PENDING / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED. 대표 승인 및 실제 사용처 표적 검수 후 별도 연결.
- 보고 51d1531775353eaad588c9ab8a41e8c6f05d21ed

## 2026-11-30 / Issue #124 잔여 피해 틱 VFX 2종 (최신)

- 최신 Codex 외부 감사 [7274415291](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7274415291), 후속 [7276420934](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7276420934), 기획 발주 [7276179395](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7276179395) 확인. 이번 독/비마도사 화상 틱 2종만. 추가 화폐/물약 등 별도 발주 대상 임의 제작0.
- backup/2026-11-27-final-sync 실제 BattlePoisonVisuals.cs blob 641619ff7cbb0f1aba3fca15a4e078164c009648, BattleActionPresenter.cs 071aac5d7a08dc3f5b825dc2c7a6eddc5f7c61a5, BattleSceneController.cs 2d86f64de47ab580ba1e92dc2aed9456d9c2f1e3 및 BattleFireballVisuals.cs 확인. 최신 로컬 제품 b7d571ae3e24937b9439b44f2aae7c3b9bfd600e fetch 404, 최신 마도사/비마도사 분기 및 현행 호출 직접 미검증.
- PoisonTick_96px_6f_5x3_RGBA.png SHA256 a14b402c8979d1f74af63965713fa3444c49cda5916393ea0ea4b2eb25115fc0: 기존 PVFX AcidSplash 96셀/5열/14장 SliceGrid 후 Skip(3).Take(6), 시트480x288 슬롯3~8만 신규6장, 나머지 투명. 50ms/52UI/offset(0,8)/재생 index3(원본 슬롯6) 피해1회 계약. 독 상태 승인 원화 SHA 985fadadaa1d2991edb8a192297105a246a82c97389f6d463c3e8ecd35076aa4 비교용 바이트 보존. VenomWard/상태 아이콘 변경0.
- NonMageBurnTick_32px_7f_4x2_RGBA.png SHA256 fe4c4a8f18612e4ea6b16f8df625bb6e1f053cd5955e388983309f8f3c157b15: 128x64/7장/마지막 셀 RGBA0, 60ms/46UI/offset(0,12)/index3 피해1회. 기존 마도사 화상 틱은 규격상 재사용 가능하나 사용자 발주 제자리 화염과 차별화하여 독립 후보 제작. 승인 마도사 Fireball 시트 SHA 1d733a23ad59beab6bb6bcea738d556a649fc57353d88a36abf45b18f318683a 일치 확인 및 비교용 원본 복사, 기존 외부 Fireball7도 이전 납품 ZIP에서 바이트 복사. 공유 Fireball/마도사/불씨망령 원본 덮어쓰기 금지.
- 생성 원천2 보존. 격자별 추출, 채도/알파 기반 중성 배경 제거, 고정 셀 배율 축소, 경계 투명화 및 후반 감쇠. 독 확산/소멸 및 비마도사 제자리 불꽃. 개별 RGBA13장, 시트2, APNG2 프레임 픽셀·재생 간격 및 GIF4 프레임/재생 간격 검증 PASS. Review 실제 52/46px Point 근사 밝고 어두운 단색 배경 1x/3x, 독 HUD와 틱 비교, 기존 Fireball 및 마도사 동배율 비교. 독 AcidSplash 원본 실물 비교 미완료. 후반 약한 잔상, 밝은 배경 대비, 생성 배경 잔여, 실제 캐릭터/HUD 가림 및 타격 미검증. Unity GameView 아님.
- ZIP LIMITLESS_Issue124_DamageTickVFX2_Original_20261130.zip 4312013 bytes SHA256 d438412d328190fac27c89b4c818f40f2cdc30efb3f939663fc1279e5dc3ac01. CRC46/46, Manifest44/44 SHA+size, SHA256SUMS45/45 PASS. Art/Frames만 신규 후보. Reference/Source/Review 비교 전용. 대화 다운로드 실물, F: 자동복사 또는 GitHub 바이너리 업로드 아님.
- 기존 승인 투사체/VFX/상태/길/냉기/몬스터/보스 및 기능·피해·상태·타이밍·코드·GUID/meta·Save/UserData·#85/#131/#132·main 변경0. Unity/Codex 실행·적용 및 main 병합/Push0. FILE_QA_PASS / CURRENT_RUNTIME_NOT_VERIFIED / ACID_SOURCE_COMPARISON_PENDING / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED.
- 보고 1443fc46adf59cdd80c3e57402e55ad1c0d02a9d

## 2026-11-30 / Issue #124 공통 상태 표시 6종 (최신)

- 기획 2f70c345b641d56057a9ca92c4242c7d6d067464 및 #124 7272592982, 최신 Codex 7273300975 확인. 도발v3/독v2/감전 기술 PASS 및 사용자 승인 대기 상태 유지. 공통6종 독립 제작.
- Art/Status_{Silence,Incapacitated,Acting,CooldownStart,CooldownProgress,CooldownFinal}_Original_128_RGBA.png 각128×128 RGBA, 네 변 투명, PNG verify PASS. 생성 원천6 보존 및 알파 정리/비율 유지 120px 이내 중앙 정렬. 침묵 말풍선+금지선, 전투불능 파손 투구+X, 행동 중 연속 화살표, 재사용 대기 모래시계 상/중/하 모래 위치. 모래시계 장식도 다르므로 동일 프레임 아트 계약 및 12px 흑백 단계 판독 추가 검수 필요. 전투불능과 도발 투구 혼동 여부도 검수 필요.
- SHA256: Silence 37aa1791ee06c0d05c9c0bab5ef69711d96be539cf97f1b5918177d943810ed3; Incapacitated 9ccfb7fa743d5c53362512ea8e3d77952c0e80ddce3c63c5927961357da81d18; Acting d947942a0ba49f2521bd25cc086fcc4960369b5c1243d21f85666f2d891a6e40; CooldownStart d9dfdab5972145ce29496fd1161e1611bea597e113ac76e5d1a5966298284a15; CooldownProgress b7703bfb28731a44b7e0fae560a008e6845419d70972f08b9ea027b0951e4799; CooldownFinal c37b9369567c07b5d5bdf9b00ec7ef250659ada7ec39c1da021193c4632b0d60.
- 이전 v3 ZIP SHA e21cdf50a07ea572bbd442e461f90d65445923c623ca91f5e75593e7229e0129 일치. 도발/독/감전, 길5/냉기3 및 공유 승인 원화 등 17장 비교용 바이트 복사 및 원본 일치 검증. 신규 적용 후보 Art/6종만. 12/14/20/24/30/40px Lanczos 컬러/흑백 72개 축소 PNG, 12/14px 6배 확대, 무라벨 및 별도 정답, 승인 배경 오프라인 합성(어두운 명도 시험 포함). 생성 QA 포스터 미수록. 실제 Unity 화면/독립 판독 미검증.
- 침묵 기존 상태명 병기, KO 기존 문자 옆 별도 표시 후보이며 일반 상태 슬롯 강제 추가 금지, 기존 배지 숨김/입력 차단 유지. 행동/재사용 3단계 기존 분기·타이밍·숫자 유지. 기능/수치/코드/Unity/Save/main/#85/#131/#132 변경0. 기존 원화 재제작0. 
- ZIP LIMITLESS_Issue124_CommonStatus6_Original_20261130.zip 5817757 bytes SHA256 8a68b96406000294ec40d1fb6293a49e50f887a7a0d8d9a7f567573ac44a830f, CRC113/113, Manifest111/111, SHA256SUMS112/112 PASS. 대화 다운로드 파일. GitHub 바이너리 업로드 및 F: 자동복사 아님. FILE_QA_PASS / SEMANTIC_QA_PENDING / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED.
- 보고 fa091c285927f63351dbe9c3084ed89c208dd88d

## 2026-11-30 / Issue #124 상태 아이콘 소형 가독성 보완 (최신)

- 최신 Codex [7272777309](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7272777309), 기획 [7272868641](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7272868641) 및 공통 표시6종 발주 [7272592982](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7272592982) 확인. 불씨망령 방향/기능 PASS, 상태3 파일/12·14px 표시 PASS, 도발v2·독 12px 무색 형상 HOLD. 최신 로컬 실제 비교판 자체는 미열람. 대표 지시 범위 도발과 독만 보완.
- Art/Status_Taunt_v3_128_RGBA.png SHA256 d8a35c072a60fd69c7a9682e1e5f16431ff41860aa51575953e21b1902ea13a2: 외곽 원과 작은 강조선 제거, 투구 및 세 굵은 집중 화살표 유지. Art/Status_Poison_v2_128_RGBA.png SHA256 985fadadaa1d2991edb8a192297105a246a82c97389f6d463c3e8ecd35076aa4: 외부 기포 제거, 단일 독액 방울과 단순 확대 해골. 생성 표적 재구성으로 기존 도상/색상/미감을 유지하되 픽셀 단위 국소 편집은 아님. 원천에서 두 도상을 분리(중간 투명 간격), 낮은 알파 정리, 비율 유지 120px 이내 중앙 배치. 이전 도발v2/독v1 원본 별도 Reference/Previous 바이트 보존 및 공인 SHA 일치.
- Art/Status_Shock_Original_128_RGBA.png SHA256 ca710347c0ddddf89ae4a72fed62e01afa2ce750f273ce3445ee4c2f4bb43fa1 원본 바이트 KEEP, 재작화0. 이전 v2 ZIP SHA256 dc32bd40c45193efd956c84a42978a7e173f9239c246a944597be66e06d5558f 직접 일치 확인. Reference/Source 원본 보존.
- 128×128 RGBA 3종 및 네 변 완전투명, PNG verify PASS. 실제 PNG에서 12/14/20/24/30/40px Lanczos 컬러/흑백 축소 60장, 12/14px 6배 최근접 확대판, 무라벨 흑백 1:1 및 별도 답안, 승인 배경 밝은/어두운 오프라인 비교. 기존 도발/독 대비 십자형/물방울 외곽의 시각 차이 개선 관찰, 12px 무색 내부 세부 및 독립 의미 판독은 여전히 미검증. 실제 Unity GameView 아님. 기존 라벨/숫자 및 슬롯 보호.
- ZIP LIMITLESS_Issue124_StatusIcons_Pilot1_v3_SmallHUD_20261130.zip 6258388 bytes SHA256 e21cdf50a07ea572bbd442e461f90d65445923c623ca91f5e75593e7229e0129, CRC102/102, Manifest100/100 SHA+size, SHA256SUMS101/101 PASS. 대화 다운로드 실물. Art/3종 통합 검수(변경2, 감전 KEEP1), Reference/Source/Review 비교 전용. 기존 감사표는 이력 보존, 후속 변경된 과열/침묵 상태는 README와 QA에 명시.
- 침묵/전투불능/행동 중/재사용 대기 3단계 총6종 기존 발주 유지, 이번에는 신규6종 제작0. 과열 Main18 원본 출처 PASS/미술 승인 HOLD, 원화 보호. 길 능력5 승인 재사용 및 후속12/14px 판독, 재작화0. 불씨망령/감전 기존 후보 보호. 기능·수치·타이밍·스킬/상태공유·승인 VFX/몬스터/보스/투사체·Save/UserData·#85/#131/#132·main 변경0. Codex/Unity 실행·적용·main 병합/Push0. FILE_QA_PASS / SMALL_HUD_SEMANTIC_QA_PENDING / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED.
- 보고 e4357df06f2c1ac3993c500cf6a294eb0cc7514e

## 2026-11-30 / Issue #124 상태 아이콘 파일럿 v2 (최신)

- 대표 피드백: 도발 v1 갈고리/낚싯바늘 형태의 의미 판독 부족. 도발 v2는 투구 중심 세 방향 집중 화살표. 독/감전 변경 금지, 기존 도발 v1 Reference/V1 보존. v2는 구성 재작화, 기존 스킬 도발과 별개 상태 표시. 화살표는 의미적 집중 표시이며 실제 공격 방향 지시 아님.
- Art/Status_Taunt_v2_128_RGBA.png SHA256 9b10a40c84fcc11939c49c8dcc3da0f0b9db6965a9800a32881556e427a7dfcb. 독 SHA256 62e7d644eb3e13da8978d59172caf332e4aa6a8fdc56246831c3a01529434f2f, 감전 ca710347c0ddddf89ae4a72fed62e01afa2ce750f273ce3445ee4c2f4bb43fa1 이전 ZIP과 동일. 128 RGBA 3종 검증. 신규 v2 원천 보존, 알파 정리 및 116px 이내 비율 유지 축소. 실제 40/30/24/20/14/12px 컬러·흑백, v1/v2/스킬 도발 비교, 승인 배경 오프라인 비교. 생성 QA 포스터 제외. 작은 크기 독립 의미 판독 및 실제 Unity 미검증.
- ZIP LIMITLESS_Issue124_StatusIcons_Pilot1_v2_20261130.zip, 6682270 bytes, SHA256 dc32bd40c45193efd956c84a42978a7e173f9239c246a944597be66e06d5558f, CRC77/77, Manifest75/75, SHA256SUMS76/76 PASS. 이전 감사표·참조 원본 보존. Art 3종만 후보. 외부 실물 미확보 및 과열/침묵 HOLD 등 이전 감사 유지. Unity/Codex 실행·적용 및 기존 기능·수치·타이밍·공유 계약·승인 자산·Save/main/#85/#131/#132 변경0. 미술 승인 대기.
- 보고 8a838cd4a9d7e9fb733c8bcf6a3af5c49b4339fa

## 2026-11-30 / Issue #124 상태 HUD 실사용 감사 및 1차 파일럿 납품 (최신)

- 대표 최신 발주: Chapter1~3 실사용 버프·디버프 오리지널화. 공통 규칙/리뉴얼 역할·인계/Issue #124 최신 [7269497861](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7269497861), 마도사 제품 적용 [7268868453](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7268868453), 상태 선행 조사 [7215512593](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7215512593), 전체 UI 논의 보류 [7269453891](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7269453891), #88 냉기 기획 및 #89 승인/가독성 문서 확인. 전체 UI 신규 디자인 및 미승인 상태 양산0.
- 실제 backup/2026-11-27-final-sync 코드: BattleUiIconCatalog.cs blob 29fc30c835148c92b3cc57066af3a15ddf372ce7, BattleSceneController.cs 2d86f64de47ab580ba1e92dc2aed9456d9c2f1e3, BattleCombatantStatusViewModel.cs, BattlePoisonVisuals.cs 641619ff7cbb0f1aba3fca15a4e078164c009648, Core/PathPresentationResolver.cs. 25행 표시 감사표(재사용 3단계 및 KO 문자 포함, 25개의 신규 상태 의미 아님). 최신 미Push 로컬 제품 직접 열람 및 전 상태 실제 발동 전수검증은 미완료. 코드의 활성 조건/적용 분기와 기존 Codex 실제 보고를 구분.
- 우선 신규3: taunt -> status.taunt -> KenneyBattleIcons/pawn_right(별도 도발 스킬 공유 금지); poison -> status.poison -> BattlePoisonVisuals.LoadStatusIcon -> BattleStatusEffects/Poison/venom_ward_sheet 고정 index6(독 틱 AcidSplash 별도 KEEP); shock -> status.shock -> KenneyBattleIcons/power(썬더볼트 스킬 공유 금지). 기존 외부 참조 확인, 외부 PNG 실물 미확보. 기존 라벨/상태 규칙/횟수/해제/피해/중첩 보호.
- KEEP: 철벽/맹세 각각 승인 스킬 동일 Sprite(7129650829), 화상/가이아 웰 각각 파이어 볼 v1/가이아 웰 v3(7209977130), 기세/회심의 일격 v2(7208383967), 방어 및 HasIceShell 갑각 닫힘 -> command.defend. 한기 cold.chill/동상 cold.frostbite/동결괴사 cold.necrosis -> BattleApprovedColdAssets.Icon, [#89 최종 승인](https://github.com/HappyPaul812/Project-Limitless/issues/89#issuecomment-6627893169) 및 [가독성 PARTIAL](https://github.com/HappyPaul812/Project-Limitless/issues/89#issuecomment-6787123247) 유지. 승인 냉기 아이콘3 실물 ZIP SHA f758b59b73847f18c13e0d48aafee2f58eac33802ec597a1c739078335b2baa3 및 개별3 SHA 재계산 일치, 재작화0. 5개 path.* 상태는 PathPresentationResolver.FindTraitIcon -> PathDefinitions.TraitStatusMarkerIds/TraitIcon, 승인 Trait5 원화 보호, 최신 실제 매핑 재확인 필요. 공식 PathSymbol5 보호.
- HOLD/후속: 과열 overheat -> Main18/UI/Status_Overheat, 적용 및 표시 코드 확인, 출처/원화 승인 여부 미확인(HOLD_SOURCE). 침묵 silence는 B2 Silent Echo 등의 ApplyOrRefreshSilence 및 marker 확인, 전용 Sprite 매핑 없음/텍스트 표시 유지(TEXT_ONLY_HOLD), 별도 아이콘 추가는 후속 승인. 행동 중 status.acting -> Kenney arrowRight, cooldown 3단 -> hourglass_top/hourglass/hourglass_bottom, 버프/디버프와 구분하여 후속 제작. 전투불능은 배지 숨김+문자 유지. 치유/정화/사수 전용 지속 상태 임의 신규0. 실사용 여부 불명확한 다른 상태 HOLD.
- 신규 Art/Status_Taunt_Original_128_RGBA.png SHA256 e48997675e74480ad63ee97908c4dcde03009df9c436a0b6fa51be16a6d424c9; Art/Status_Poison_Original_128_RGBA.png SHA256 62e7d644eb3e13da8978d59172caf332e4aa6a8fdc56246831c3a01529434f2f; Art/Status_Shock_Original_128_RGBA.png SHA256 ca710347c0ddddf89ae4a72fed62e01afa2ce750f273ce3445ee4c2f4bb43fa1. 독립 도상: 철제 투구+갈고리 강제 전환 / 독액 방울+해골 / 번개+깨진 고리. 생성 원천3개 도상 분리, 낮은 알파 정리, 비율 유지 116px 이내 배치, 128 RGBA/투명 네 변 PASS. 승인 자산 재작화0. Reference 18파일 기존 납품 ZIP 바이트 복사, 그 중 10개 별도 공인 SHA 일치(나머지는 납품 출처/해시 기록, 현재 실제 runtime byte 재검증 아님). 
- Docs/Status_Audit.csv 및 .md, Review/Style_Guide.png 1장, Color_Actual.png/Grayscale_Actual.png 실제 128/40/30/24/20/14/12px, 별도 3배 확대판, Blind_Grayscale_Actual.png+별도 정답표, 신규3 개별 실제 축소 컬러·흑백. 복구본 일반 HUD 슬롯 12 UI px 및 Cold 확장 분기 확인, 실제 해상도별 픽셀/최신 layout 미검증. #91 실게임 승인 Snowroad/Forest v2 원화2 ZIP 회수, 밝은 설원 및 Forest 명도 .37 어두운 스트레스 시험 합성; 실제 어두운 지하묘지/Unity GameView 캡처 아님. 12/14px 및 20/24px에서 독 내부 해골/도발 세부/감전과 썬더볼트 차이 독립 무라벨 의미 판독은 미검증, 기존 냉기 픽셀풍과 새 후보 미감 차이 및 기존 공유 아이콘 세부 판독은 대표 검수 대상. 색만으로 구분하지 않으며 기존 텍스트 보존.
- ZIP LIMITLESS_Issue124_StatusIcons_Pilot1_20261130.zip, 5622637 bytes SHA256 fd8120fcccbbbd18450a46d63f13ae7060b2ce235a58dfbd3fe0f2585e31f0fe, CRC73/73, Manifest71/71 SHA+size, SHA256SUMS72/72 PASS. 대화 다운로드 실물, GitHub 바이너리 업로드/사용자 F: 자동복사 아님. Art/3개만 신규 교체 후보, Reference/Review/Source 비교 전용. 신규 미술 승인 필요. Unity 실행/적용·기능/수치/타이밍/상태코드/스킬·HUD 공유/기승인 VFX·투사체·몬스터·보스/GUID/meta/Save/UserData/#85/#131/#132/main 변경0, main 병합/Push0, Codex 실행0. STATUS_REFERENCE_AUDIT / PILOT3_FILE_QA_PASS / KEEP_APPROVED / OVERHEAT_SOURCE_HOLD / SILENCE_TEXT_ONLY_HOLD / LATEST_RUNTIME_NOT_VERIFIED / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED. 다음: 대표 도발/독/감전 미술 승인 후 별도 표시 QA, 과열 출처·현행 참조 확정, 침묵 표시 및 공용 행동/재사용 3단계 후속 논의.
- 보고 커밋 aeed0d6e8d383ee7386dc7f54713fd82c80a7082

## 2026-11-30 / Issue #124 불씨망령 전용 Fireball 검수 납품 (최신)

- 최신 기획 [7269220870](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7269220870), 방향 감사/마도사 적용 [7268601481](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7268601481), [7268868453](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7268868453) 및 후속 UI 논의 보류 7269453891 확인. 신규 불씨망령 1종만.
- backup/2026-11-27-final-sync BattleSceneController.cs 실제 ember_wraith Magic 분류 및 PlayBasicAttack 비아군 Fireball fallback 확인: BattleProjectiles/Fireball, 32px7장/60ms/52×52 UI/준비 .26초/비행 .35초/directional true/Orb/도착 피해 콜백. 명목 비행 index0~5, 전체 시퀀스 .42초. 최신 로컬 방향 코드 및 실제 발동 미검증. 기존 피해/상태/타격/방향 코드 보호. 정상 적 좌→아군 우, 원화 우향, 선단 우/잔상 좌.
- 승인 불씨망령 Idle/Attack 통합 시트 SHA256 d25afb4cc932fd333f67854a28821bf239afa43c36ed937f479793e03285197a 및 #120 실제 적용/검수 [7004742285](https://github.com/HappyPaul812/Project-Limitless/issues/120#issuecomment-7004742285) 확인. 공식 PNG GitHub blob c43deefdd1cebe40b2141963da8c7028832373c7 응답 0 bytes 및 Library 검색 실패로 승인 몬스터 실물 직접 대조 미완료. 문서 설명과 사용자 발주 기준 검붉은 잿불/망령형 독립 디자인. 기존 몬스터 원화 재작화0.
- Art/EmberWraith_Fireball_32px_7f_4x2_RGBA.png SHA256 b73981ef821d1331d183e53ca9f080c9bec5da637eebafe4c738f8198a701175. 생성 원천 1774×887 RGBA 4×2 중 7셀 추출, alpha<=24 정리, 25~28px 폭으로 크기 변화 완화, 우측 선단 정렬 및 32px 투명 중앙 배치. 128×64 시트, 마지막 셀 완전 RGBA0, 7개 개별 RGBA, 시트와 개별 픽셀 일치, 테두리 투명. APNG7장 60ms 픽셀 일치, GIF 밝고 어두운 2종 7장60ms, 반복은 검수용.
- Reference 기존 외부 Fireball7/승인 기본 불7/승인 스킬 Fireball7을 이전 ZIP에서 바이트 복사. 실제 동일 52px Point 근사 밝고 어두운 비교 1x/3x (마도사 스킬 실제 80px임을 표기), 정상 우향/대각선 모식도. 생성 비교 포스터 제외. 어두운 배경에서 검붉은 잔상 대비 약할 수 있어 실제 게임 검수 필요. 비교판은 Unity GameView 아님. 다른 외부 VFX 신규 참조 확인 없음(전수 부재 단정 금지).
- ZIP LIMITLESS_Issue124_EmberWraithFireball_Original_20261130.zip 1089391 bytes SHA256 169e6c31602194f0fabd72dd89e602669cdb98d24395aed82926eeead057fe4e. CRC39/39, Manifest37/37 SHA+size, SUMS38/38 PASS. 대화 다운로드 실물; GitHub PNG 바이너리 업로드/F: 자동복사 아님. Art/Frames만 신규 후보.
- Codex 실행/Unity 실행·적용/기존 몬스터/마도사 승인 VFX/사수/깃털/공용 Fireball/기능·수치·타이밍·상태·코드/Save/UserData/main 변경0. main 병합/Push0. 신규 상태 아이콘0. FILE_QA_PASS / MONSTER_SOURCE_COMPARISON_PENDING / LATEST_RUNTIME_NOT_VERIFIED / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED.
- 보고 커밋 8d17c13d53db07b21c2e1d96b7503b2eff0aa4d4

## 2026-11-30 / Issue #124 적 전용 깃털 투사체 2종 납품 (최신)

- 최신 [Codex GoldenArrow 전수 감사](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7268153073) 및 [기획 발주](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7268263277) 확인. 열풍매/서리올빼미 실제 사용자2종, 5행동, 32셀8/80ms/52UI/준비.20초/비행.35초/도착 피해 및 상태 콜백 계약. Chapter1 사용0, 다른 적 Fireball/냉기 구체 제작0. 사수 방향 HOLD [7268163453] 유지.
- Art/HeatwindHawk_FlameFeather_32px_8f_4x2_RGBA.png SHA256 becb9e2eee2cd3e184256bc5a8482a4a62effce71fc1e46721fdbf5c89c13d4d. 적갈색 길고 굽은 깃털과 주황색 불꽃. 공식 Heatwind_Hawk_Sprite_Sheet.png 경로 확인했으나 GitHub 응답 이미지 바이트 미확보, 실제 몬스터 원화 직접 대조 미완료.
- Art/FrostOwl_FrostFeather_32px_8f_4x2_RGBA.png SHA256 9430e5fc0a5a9c7cbb90700d06fdb8731e05acc802b2c3c06497cdd1047ddc47. 청회색 넓은 겹깃과 얼음 입자. Library /LIMITLESS/Main24_Issue74_Owl_Attack02_20261103/Attack02_03_Idle00_Review.png 승인 비교판 실제 열람 및 비교 참고로 수록. 현행 런타임 원화 바이트 직접 검증은 아님.
- 생성 원천16포즈에서 개별 독립 셀 추출, 동일 배율/우향 선단 기준 정렬, alpha 정리/경계 투명화. 단순 재색상 아님. 각각32×32 RGBA8장/4×2 128×64/80ms, APNG2 프레임 픽셀/간격 및 GIF4 재생간격 검증. 기존 GoldenArrow8/기본 화살8/정조준 후보8은 이전 납품 ZIP에서 비교용 바이트 복사; 정조준 현재 승인 HOLD. Reference는 교체용 아님. Review/Actual_UI_1x.png 및 3x.png 밝고 어두운 배경 52px, First5_Direction_2x.png 원화 우향/좌우 반전 모식도. 0~4 우선, 실제 Unity 방향·배율·피해/화상/한기 콜백 및 밝은 배경 가독성 미검증. 저해상도에서 서리 입자 및 두 깃털 모티프 판독성 표적 검수 필요.
- ZIP LIMITLESS_Issue124_EnemyFeather2_Original_20261130.zip 2207780 bytes SHA256 eb66dc17b5d4dfc3d6ae920e046f37fabb103908f8f3fc59bee7813786d30622. CRC57/57, Manifest55/55 SHA+size, SUMS56/56 PASS. 신규 PNG16 및 시트2, 비교판3, APNG2/GIF4, 생성 원천/README/QA 수록. 대화 다운로드 실물, Windows F: 자동복사 또는 GitHub 바이너리 업로드 아님.
- 기존 몬스터/사수 투사체/GoldenArrow/마도사 VFX 납품/공격 기능·수치·상태이상·타이밍·코드·Unity·GUID/meta·Save/UserData/#85/#131/#132/main 변경0. Unity 실행/적용·병합/Push0. 신규 상태 아이콘0. ART_CANDIDATE / FILE_QA_PASS / HAWK_SOURCE_COMPARISON_PENDING / GAMEVIEW_DIRECTION_NOT_VERIFIED / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED. 사용자 승인 및 Codex 실제 방향 전수 감사에 연계한 좁은 표적 QA 후 별도 연결.
- 보고 커밋 66925d1762357441caa43ba3b97fb3fcb7da7cfe

## 2026-11-30 / Issue #124 투사 KEEP 및 마도사 VFX 5계열 검수 납품 (최신)

- 최신 기획 [7267966319](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7267966319) 및 사수 표적 QA [7267798997](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7267798997) 확인. 사수 대표 방향 조건부 승인, 방향 검증 완료/적용은 별도 Codex 보고 대기. backup/2026-11-27-final-sync 실제 BattleSceneController/BattleActionPresenter/BattleFireballVisuals/BattleThunderboltVisuals/BattleGaiaWallVisuals 코드 확인. 최신 로컬 제품 직접 접근 불가.
- 투사 난도/회심 PlayFighterMeleeSkill -> PlayMeleeAttack(Transform/피격/숫자), 회오리 PlayWhirlwindAttack -> GetOrbSprite 런타임 생성 Texture2D/회전 참격. 확인한 호출 내 외부 VFX 참조 없음, 3종 KEEP, 신규0. 최신 제품 참조 최종 대조 필요.
- FireballCharge_96px_2f_5x1_RGBA.png SHA256 a3ebcb210cb3a32a6eca9088eb5e7435c7e94bea8768790a45727290268882b9: 기존 SolarShrapnelCharge 초기 2셀, 50ms 3회 반복 총6장 .30초, 128px offset(0,-2). 원본 SolarShrapnelCharge 시트 전체 변경 금지.
- FireballProjectile_32px_7f_4x2_RGBA.png SHA256 1d733a23ad59beab6bb6bcea738d556a649fc57353d88a36abf45b18f318683a: 이전 이관된 독립 생성 화염구 원천7장 정렬/축소, 60ms/80px/.42초 비행, 우향/반전 계약 유지. BurnTick 동일 전용 프레임7장 60ms/46px/offset(0,12)/index3 피해 1회, 별도 화상 신규 PNG 없음. 적 공유 Fireball 및 승인 Mage_BasicFire 덮어쓰기 금지. 기존 외부 Fireball 7 PNG Git blob SHA1 7/7 검증 및 비교용 수록.
- FireballExplosion_96px_15f_5x3_RGBA.png SHA256 54703af7d46ce7075d5b89c1e79ccd143818c5413bd7ddaddbbff252b3492eb2: WarmExplosion 15장/50ms/192px/offset0/peak4(폭발 시작 후 명목 .20초), 피해 및 화상 1회. 기존 승인 스킬/화상 HUD Sprite는 변경 금지.
- Thunderbolt_96px_14f_5x3_RGBA.png SHA256 45bc9bcbd3e013bcc8b1d7b9edaaca81dae5b533d996b015ccc6655604d74691: ElectricImpact 14장/50ms/144px/offset(0,18)/peak1(.05초), 모든 대상 동시 재생 및 피해 1회씩. 코드 생성 예고 54px/.14초 KEEP.
- GaiaWell_96px_16f_5x4_RGBA.png SHA256 939e25e4aedcd4b09a546d6ba04703c0fba6df81f1a5fe5e4e2cb95bf8774187: ArcaneParry 16장/50ms/150px/offset(0,12)/Tint(.72,1,1,1)/peak8(.4초), 자연 암석과 마력, 기존 철벽과 구분. ArcaneParry 및 회복의 파동 공유 원본 보호.
- 외부 원본 4시트 SolarShrapnelCharge blob 725ab44849c82591da0bba7493ea1240ac81615f, WarmExplosion 4fd01e77727b2558503a72dace6d798614c1758c, ElectricImpact 42c8d587f05ba0d06b5a2e2dcee4b561db9b7472, ArcaneParry 0bae34ac09e15f2fc1d5268661e5122c2ed59101 GitHub 원본 직접 시각 확인. 해당 4시트 원본 바이트 ZIP 미수록 및 직접 외부/신규 동배율 합성 미완료. 신규 원화는 생성 합성판에서 셀 추출/중성 배경·격자 alpha 제거/정규화; 화염구는 이전 독립 생성 원천 재사용. 밝은 배경 작은 입자 대비, 생성 배경 제거 잔여, 실제 캐릭터/휠체어/HUD 가림, 192px 폭발/150px 암벽 가독성, 비행/반전 및 실제 타격은 Codex 표적 검수 필요. 실제 UI 크기 정적 합성 및 GIF는 Unity GameView 아님. 승인 기본 불 및 철벽 원본 SHA 일치 보존·실제 표시 비교, 외부 화염구/화상 비교. 54개 개별 RGBA 및 5시트/APNG5, 사용하지 않는 셀 투명, APNG 프레임 픽셀/재생간격 및 시트-개별 일치 검증.
- ZIP LIMITLESS_Issue124_MageVFX5_Original_20261130.zip 5419044 bytes SHA256 2dc3d6ed9c9a7860bb8ebc6cb4d9acc3e94a8c5a8ce47f48e1dca30bc355c955. CRC97/97, Manifest95/95, SHA256SUMS96/96 PASS. 대화 다운로드 파일, GitHub PNG 바이너리 업로드/F: 자동복사 아님. Art/Frames 신규 후보, Reference 비교 전용. Unity 실행/적용0, 기존 기능/수치/타이밍/승인15 아이콘/기본3투사체/수호자/치유사/사수/야수/상태 HUD/코드/GUID/meta/Save/UserData/#85/#131/#132/main 변경0. 상태 신규 아이콘0. FIGHTER_KEEP / MAGE_VFX5_CANDIDATE / FILE_QA_PASS / EXTERNAL_GRID_COMPARISON_PENDING / GAMEVIEW_NOT_VERIFIED / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED.
- 보고 커밋 77963e830a8f70f922d55c368a7448a94299f7a6

## 2026-11-30 / Issue #124 사수 VFX 검수 납품 (최신)

- 최신 기획 [7265660895](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7265660895) 및 Codex 치유사 적용/사수 읽기 전용 감사 [7265689781](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7265689781), 제품 05bd1e394a2e5e6ac23beded269a1cc2adb61453 확인. 11/27 복구 브랜치 backup/2026-11-27-final-sync의 BattleSceneController.cs 및 BattleActionPresenter.cs 실제 호출 확인. 최신 로컬 제품 직접 열람은 불가하며 Codex 보고와 대조.
- 정조준: PlayAimedShot -> PlaySkillEmphasis -> PlayProjectileAttack, 기존 BattleProjectiles/GoldenArrow, 32셀8장, 80ms, 52×52 UI px, 중앙 Pivot, 우향/방향각 및 반전, 흰 tint, 준비 .08초 및 비행 .42초, 도착 후 단일 피해 1회. 기존 스킬 강조 및 160%/대상 규칙 보존. 기본 화살과 차별화하기 위해 금빛 가속 궤적이 있는 신규 독립 후보 1종 제작.
- Art/AimedShot_32px_8f_4x2_RGBA.png 128×64 RGBA SHA256 c7205e606059461dec65185a593060f0076a9d76380bceb963695f1bdb40a444. 생성 원천7개 가시 포즈 중 비행5개 선택, 충돌처럼 보이는 2개 제외, 정렬/고정 배율 축소 및 보간 3장으로 8장 구성. 실제 비행 .42초에서는 뒤 프레임 일부가 보이지 않을 수 있음. 기본 화살과 독립 디자인이지만 화살 몸체 계열은 유지. 52px 어두운 배경에서 금빛 구분 개선 가능, 밝은 배경 및 화살촉의 세부 가독성/보간 잔상은 표적 QA 필요.
- 화살비: PlaySharpshooterArrowRain -> PlayProjectileVolleyAttack, 기존 GoldenArrow 80ms/52 UI px/중앙 Pivot, 조준 .10초, 3발 상승 .13초(+220 UI px, +90도), 대기 .16초, 대상별 장식3발 낙하 .18초(-90도, .03초씩 시차), 모두 종료 뒤 공유 타격 1회(대상당120% 1회). 별도 광역 VFX 시트 불필요. 승인 기본 화살 재사용 제안, 새 화살비 생성 시안은 납품 제외. 사수 기본 공격 원화/적 공유 GoldenArrow 변경 금지, 스킬 호출별 별도 참조로 후속 승인 연결. 회복/수치/타이밍/후열 규칙/쿨타임 변경 금지.
- 동료의 습격: PlayBeastCompanionAssault -> 승인 Beast RunResourcePath 또는 장착 MonsterDefinition 프레임, Run6/12FPS/Transform 이동/접촉 1회 및 코드 피격 반응. 실제 호출 내 별도 외부 VFX 참조 없음. 늑대·곰·여우 Run6 및 장착 몬스터 외형/공용 승인 아이콘 KEEP. 외부 잔여 전수 부재는 단정하지 않음.
- Reference/GoldenArrow/의 원본 8 PNG를 복구 브랜치에서 직접 fetch 후 Git blob SHA1 8/8 재계산 일치. Reference/ApprovedBasicArrow/는 기존 납품 ZIP 승인 기본 화살 시트 SHA256 ea91f0f3e37687ce1d6626f98dcd9e4183e540a04a87929e9b3c6ff8026d9f3b 일치 및 개별8장 바이트 복사. 비교 전용, 신규 임포트/덮어쓰기 금지. 실제 기존 외부/승인 기본/신규 52 UI px 밝고 어두운 비교판 1x/3x. APNG 8장 80ms 및 시트-개별 프레임 픽셀 일치, GIF 밝고 어두운 후보/재사용 및 화살비 이동 목업. 목업은 실제 게임 화면이 아니며 캐릭터/HUD 없이 방향·배치 시연, Unity 타격/가독성 미검증.
- ZIP LIMITLESS_Issue124_SharpshooterVFX_Original_20261130.zip, 979272 bytes, SHA256 0505c0b19800e5ee3ec01e4bd75b7320a2eac99177458186e2f615a3d6cc35bc. CRC40/40, Manifest38/38 SHA+size, SHA256SUMS39/39 PASS. Art/ 및 Frames/AimedShot만 신규 게임용 후보. 대화 다운로드 파일, GitHub 바이너리 업로드나 F: 자동복사 아님.
- Unity 실행/적용, 제품 코드, 기능/수치/타이밍, 승인15아이콘/기본3투사체/수호자/치유사/야수/공유 GoldenArrow/Save/UserData/#85/#131/#132/main 변경0. 상태 HUD 신규 제작0, 전체 스킬 VFX 완료 후 진행 정책 유지. AimedShot_NEW_CANDIDATE / ArrowRain_REUSE_PROPOSED / Companion_KEEP / FILE_QA_PASS / GAMEVIEW_NOT_VERIFIED / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED.
- 보고 커밋 7f393c0ac72346ca47fb8bcf382e2fde843a5baf

## 2026-11-30 / Issue #124 치유사 VFX 3종 검수 납품 (최신)

- 최신 기획 발주 https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7263228026 및 2026-11-27 최종 복구 브랜치 backup/2026-11-27-final-sync (기획 기록 e8aa097415bda2a0727ee701b2cffb837a1ddbaa)의 실제 BattleSceneController.cs, BattleActionPresenter.cs, BattleGaiaWallVisuals.cs, BattleCleanseVisuals.cs 확인. 수호자 마감 자산 보호. 이번 작업 치유사 VFX 3계열 후보만. 기존 승인 고유 VFX 대체본의 전수 부재는 독립 확인하지 못했으므로 교체 직전 최신 로컬 참조 확인 필요.
- 치유의 빛: Art/HealingLight_96px_14f_5x3_RGBA.png (480x288), SHA256 917eb5a18e96d62e0c189a2df0c7e5ee4725e56ff72f4d2e609acbdcb11fe2e6. RadiantHeal 14셀/50ms/peak7(.35초 명목)/96x96 UI/offset(0,-42)/UI pivot(.5,29/96) 유지. 기존 Resources.LoadAll<Sprite> 이름순 계약에 맞춘 개별 00~13 PNG. 마지막 미사용 셀 투명.
- 회복의 파동: Art/HealingWave_96px_16f_5x4_RGBA.png (480x384), SHA256 3cde0629d64ea43dd9aec02d7656e44cb616bdf3fb7d53f323869b841f59f478. 실제 PlayHealingWave는 시전자 ArcaneParry 16셀/180x180 UI/offset(0,12)/Tint(.72,1,1,1) + 살아 있는 아군별 RadiantHeal 14셀/78x78 UI/offset(0,-42)/UI pivot(.5,29/96)/Tint(1,.94,.62,1)를 동시에 50ms로 재생. 총 max(16,14)=16장(.8초 명목), 회복 index7, 짧은 배열 마지막 프레임 유지. 시전자용 파동만 독립 디자인, 아군별 치유광은 치유의 빛 후보 공유 계약 유지. 생성 원천14장에서 7~8 및 12~13 사이 보간 2장으로 16장 정규화. 가이아 웰의 공용 ArcaneParry 원본 및 경로 덮어쓰기 금지.
- 정화: Art/Cleanse_96px_16f_5x4_RGBA.png (480x384), SHA256 50a9341dd3b332dacf8a88893b0e3bdc75ddd54701de51d24778ae6b5b4932d0. SpectralBloom 16셀/50ms/release7(.35초 명목)/132x132 UI/offset(0,-8)/Tint(.68,1,.86,1). 기존 승인 정화 버튼 및 상태/스킬 카탈로그 변경 금지. 전용 신규 시트 후보, 기존 외부 공유 원본 덮어쓰기 금지. 미사용4셀 완전 투명.
- 기존 ArcaneParry 원본 480x384 (Git blob 0bae34ac09e15f2fc1d5268661e5122c2ed59101) 및 SpectralBloom 원본 480x384 (Git blob e76742734e43f78b3a19510a07aa6551c6956791) 직접 시각 확인, RadiantHeal/radiant_heal_00.png blob 892807899560eb7f64472e26db86f7535fc9ef67 확인. 기존 RadiantHeal 전체 시퀀스 및 원본 바이트를 검수 ZIP에 수록하지 못했으므로 기존/신규 동일 배율 합성 비교 미완료. Review는 신규 후보 실제 UI 크기 밝고 어두운 배경 Point 근사 및 기존 Tint 곱 합성, 아군 배치 합성은 게임 캐릭터 없는 목업이며 Unity GameView 아님.
- 생성 원천3 보존, 셀별 축소/경계 alpha taper/중앙 인물 및 광무리 alpha 감쇠. 금백 단일 치유광, 넓은 낮은 파동, 청백/금백 및 보라색 파편의 정화. 중앙 인물 잔상 및 밝은 배경 대비, 정화 release에서 해로운 파편의 소멸 판독, 휠체어/HUD 가림은 실제 검수 필요. 치유사 기본 공격 빛과 별도. 46개 96x96 RGBA 개별 PNG, 시트3, APNG3(모든 프레임 픽셀 및 50ms 일치), GIF8(밝고 어두운 단독 및 합성 목업) 포함. 시트-개별 픽셀 일치 및 미사용 셀 투명 확인.
- ZIP LIMITLESS_Issue124_HealerVFX3_Original_20261130.zip, 8846978 bytes, SHA256 d9dae90c66b3d37ea8b9704e140d5b44e3c9adcec68002400baed7e4334f6f16. ZIP CRC73/73, Manifest71/71 SHA+size, SHA256SUMS72/72 PASS. 대화 다운로드 파일, GitHub PNG 바이너리 업로드/F: 자동복사 아님.
- 기능/수치/타이밍/기존 VFX/상태 HUD 공유/승인15 아이콘/기본3투사체/수호자/코드/GUID/meta/Unity/Save/UserData/#85/#131/#132/main 변경0. Unity 실행/적용·main 병합/Push0. 전체 스킬 VFX 완료 전 버프·디버프 신규 제작 금지(최신 정책 우선). FILE_QA_PASS / EXTERNAL_COMPARISON_PENDING / GAMEVIEW_NOT_VERIFIED / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED.
- 보고 커밋 ea134c6db3a7f204b974ff5b3003e392a702423b

## 2026-11-27 / Issue #124 직업별 상태 HUD 교체 준비 (최신)

- 대표 최신 지시: 직업별 스킬 VFX 교체가 마감된 직업부터 해당 버프/디버프/상태 HUD 오리지널화 준비. 기존 고유 승인 자산은 KEEP, 외부 실사용 참조만 신규 제작. 기능·수치·타이밍·턴/중첩/해제·HUD 라벨·공유 계약 유지. 수호자 VFX2 납품(7215314368)은 현재 검수/승인 대기이며 교체 완료 아님. 이번은 읽기 전용 참조 조사 및 문서화만, 신규 PNG/ZIP/Unity 작업0.
- main 실제 코드 Unity/Client/Assets/_Project/Scripts/Battle/BattleUiIconCatalog.cs blob 4cde68fc3958a2136db72eb6921f12292ed0125f, BattleSceneController.cs blob f1b1c02600617f5b721b6414fff57841a9220544 확인. 상태 marker -> catalog ID -> Load(Sprite) 경로, 고유 아이콘 연결은 로컬 Codex 보고와 대조. 최신 로컬 제품 파일 및 원본 PNG 직접 확보 불가(추정 Resources/KenneyBattleIcons/pawn_right.png 등 404); 실제 파일 위치/PNG/현행 제품 매핑은 다음 좁은 읽기 전용 감사로 확정. main 기준 구 경로를 최신 격리 제품의 현행 매핑으로 오인하지 않음.
- 수호자: marker taunt -> status.taunt -> KenneyBattleIcons/pawn_right(도발 버튼 skill.guardian.taunt의 구 pawn_left와 별개). [Codex 연결 보고](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7129650829)에서 도발 상태 pawn_right 유지 확인. 신규 후보는 도발 상태 1종만, 실제 최신 참조/승인 대체본 없음 확인 및 VFX 마감 후 제작. 적에게 부여되는 강제 공격 대상 상태를 표현하고 수호자 자신의 스킬 버튼과 구분. 기존 도발 VFX 코드 KEEP과 별개.
- marker iron_wall -> status.guardian.iron_wall / skill.guardian.iron_wall 구 structure_wall 공유, guardian_cover -> status.guardian.cover_allies / skill.guardian.cover_allies 구 pawns 공유. 동일 Codex 보고 제품 931325391a3f5ae1da8c4e7f0ceb7f98a64519d9에서 승인 철벽 v2 및 맹세 v2 각각 동일 Sprite 객체 검증 7 PASS, LOCAL_COMMITTED / REMOTE_NOT_PUSHED. 두 상태 원화 KEEP. 맹세 20/24px 세부 보호 관계 PARTIAL 기획 수용 유지, 라벨 보존. defend -> command.defend 구 shield 공유, 기존 고유 방어 승인 원화 유지(제품 보고 1d8ec56059458b18a3344eb1753c9f63fc041ae2 및 7119017275); 최신 통합 후보에서 공유 경로 확인.
- 후속 직업 사전 분류: 치유사 치유/정화는 현재 확인한 카탈로그에서 별도 전용 지속 상태 ID 없음, 실제 상태 모델/공유 참조 감사 후 판단, 새 상태를 만들지 않음. 사수도 확인한 카탈로그에서 전용 상태 ID 없음, 정조준/화살비/동료의 습격 실제 상태 참조 감사 후 판단. 투사 marker fighter.momentum -> status.fighter.momentum / skill.fighter.critical_strike 구 skull 공유, [7208383967](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7208383967) 제품 7c05706ddbce17d3cc76299faf0d45f197276f34에서 회심 v2와 실제 기세2 HUD 동일 Sprite 객체 및 20/24px 확인. KEEP.
- 마도사 marker burn -> status.burn / skill.mage.fireball 구 WarmExplosion index4 공유, gaia -> status.gaia_wall / skill.mage.gaia_wall 구 dice_shield 공유. [7209977130](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7209977130) 제품 a4825b7c1913e4e845a6d873bdd9f7fbde4404c5에서 승인 파이어 볼 v1/가이아 웰 v3와 합성 상태 HUD 동일 Sprite 확인(실제 발동 미검증). KEEP. shock -> status.shock -> KenneyBattleIcons/power 별도 유지 확인, 마도사 VFX 마감 후 실사용 최신 감사 및 신규 후보 검토. 썬더볼트 스킬 아이콘과 임의 공유 금지.
- 공용/기타 별도 감사 대기: status.acting arrowRight, cooldown 3단 hourglass_top/hourglass/hourglass_bottom, status.poison -> BattlePoisonVisuals.LoadStatusIcon() (Venom Ward index6, 독 틱 Acid Splash와 별도), overheat -> Main18/UI/Status_Overheat, path.* -> PathPresentationResolver.FindTraitIcon. 한기/동상 등 직접/텍스트 표시 여부는 상태 모델 추가 확인 전 미확정. 독/감전 등의 적·플레이어 공유 가능성 확인, 공용 항목 직업별 중복 제작 금지. 기존 길 Trait5/승인 상태 원화 보호.
- 순서: 수호자 VFX 검수·승인·연결 마감 -> 도발 상태 1종 최신 참조/원본/기존 승인 대체본 확인 -> 외부 잔여만 제작. 이후 치유사→사수→투사→마도사 동일 절차(기존 직업 순서 유지). 신규 HUD 후보는 제안 규격 128×128 투명 RGBA, 실제 20/24px 중심 및 30/40px 밝고 어두운 배경 컬러/흑백, 기존 원본·승인 스킬과 비교, Manifest/SHA256/ZIP, 사용자 승인 후 Codex 표시 매핑만 별도 적용. 기존 PASS 전수 반복 금지. Unity6000.6.5f1 및 승인15 아이콘/기본3투사체/기존 VFX/코드/기능/수치/타이밍/Save/UserData/#85/#131/#132/main 보호. 상태: STATUS_REFERENCE_PREP / GUARDIAN_TAUNT_CANDIDATE_AFTER_VFX_CLOSE / SHARED_ICONS_KEEP / LOCAL_PRODUCT_RECHECK_PENDING.
- 정식 보고 커밋 bf9c21bb1b986952c058a100a0fa27db59bacc9e

## 2026-11-27 / Issue #124 수호자 VFX 2종 검수 후보 (최신)

- 기획 발주 https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7214829342 및 기본 투사체3 격리 적용 7214673675 확인. 승인15 아이콘 및 기본3투사체 보호. 신규 VFX는 철벽과 수호의 맹세만.
- main의 실제 외부 원본 EarthRupture/earth_rupture_sheet.png(480×384, Git blob 98319816b4bd52b2c3c417b5f8c1d40f38718e66), FrostNova/frost_nova_sheet.png(480×288, Git blob aea2b7dd12b7a86cb7ea5fb7d399db656307581c)를 GitHub fetch로 직접 시각 확인. BattleIronWallVisuals.cs, BattleGuardianCoverVisuals.cs, BattleActionPresenter.cs, BattleSceneController.cs 및 기존 import meta 확인. 최신 로컬 전용 제품 worktree는 독립 확인 불가. 외부 원본 전체 바이트는 로컬 ZIP으로 옮기지 못했으며 원본 대비 실제 배율 합성판 미완료.
- Art/IronWall_96px_20f_5x4_RGBA.png SHA256 b83c79884917a065f76152df613be911ccc8686c2d32bbe77b7974be3af0c01a, 480×384 RGBA, 96셀 20장, 50ms/20FPS, 1회 1초, 상태 index9(프레임 진입 명목 .45초), 158×158 UI px, offset(0,-34), Tint(1,.82,.58,1). 생성 원천 4×5 구성을 5×4 행 우선 시트로 재배열, 낮은 알파/경계 정리 및 발밑 위치 조정. 장벽 상승/형성/소멸.
- Art/GuardianCover_96px_7f_5x3_RGBA.png SHA256 a1593cd43d9d41f092192f9ddb52425b1ba09a0a36a4d398e444596f9dafda04, 480×288 RGBA, 96셀 7장, 실제 슬롯 4~10만 사용, 나머지 전체 투명. 45ms/약22.22FPS, 1회 .315초, 상태 적용 출력 index1/원본 index5(명목 .045초), 460×250 UI px, offset(-95,-20), Tint(1,.88,.52,.58). 생성 원천에서 하단·측면 파동 추출, 중앙 큰 방패 및 상부 안개 억제, 알파 감쇠. 전용 신규 리소스 후보이며 기존 공유 FrostNova 시트 덮어쓰기 금지.
- 도발 KEEP: main에서 PlaySkillEmphasis로 캐릭터 색상 맥동/텍스트, .34초 중 .14초 효과 적용, 해당 호출의 별도 외부 VFX 참조 없음. 수호의 맹세 실제 피해 이전 시 기존 코드 금색 UI 연결선/섬광/텍스트 KEEP. 최신 로컬 제품에서 재검증 필요할 경우 Codex 표적 확인만.
- 27개 독립 96×96 RGBA, 시트와 각 개별 프레임 바이트 일치, APNG 2종 프레임 픽셀·50/45ms 정확, GIF 4종 밝고 어두운 158×158/460×250 UI 표시. GIF 맹세는 포맷 10ms 단위 제약으로 40/50ms 교대 총310ms(정본 APNG315ms); GIF 반복은 검수용, 실제 1회 재생. Review/Native_Frames.png 및 IronWall_Actual_UI_LightDark.png, GuardianCover_Actual_UI_LightDark.png는 후보 실제 표시 크기 정적 Point 근사/Tint RGB 곱 합성, Unity GameView 아님. 철벽 높은 장벽의 실제 캐릭터 가림 여부와 맹세 밝은 배경 대비/캐릭터 및 HUD 중첩은 추가 검수 필요.
- ZIP LIMITLESS_Issue124_GuardianVFX2_Original_20261127.zip, 5728639 bytes, SHA256 f0068ac50e6868e619af83bbe7c47c0bda893f04f7819f90f02192b1a78c2400. CRC46/46, Manifest44/44 SHA/size, SHA256SUMS45/45 PASS. 대화 다운로드 실물, GitHub PNG 바이너리 업로드/F: 자동복사 아님.
- 기존 기능/수치/타이밍/상태 HUD 공유/원본 VFX 및 투사체/코드/GUID/meta/Unity/Save/UserData/#85/#131/#132/main 변경0. Unity 실행/적용 및 main 병합/Push0. FILE_QA_PASS / EXTERNAL_COMPARISON_PENDING / GAMEVIEW_NOT_VERIFIED / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED.
- 보고 커밋 fa9b8c3207dbd758cd4d0d24a30b507002fa96ca

## 2026-11-27 / Issue #124 기본 공격 투사체 3종 정식 규격 납품 (최신)

- Codex 감사 https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7210907911 및 3종 정정 https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7210987313 확인. 기본 공격 3종만. 파이어 볼 전용 원천은 이번 ZIP 제외, 후속 마도사 스킬 VFX 이관. 기존 파이어 볼/화상/정조준/화살비/적 공유 경로 임의 교체 금지.
- Sharpshooter_Arrow_32px_8f_4x2_RGBA.png 128x64 SHA256 ea91f0f3e37687ce1d6626f98dcd9e4183e540a04a87929e9b3c6ff8026d9f3b, 80ms/12.5FPS/52 UI px.
- Healer_Light_96px_5f_5x1_RGBA.png 480x96 SHA256 97f55488a23939fbb5a1074350d945dd3ab9aef986d4b810a58723c290616751, 50ms/20FPS/72 UI px.
- Mage_BasicFire_32px_7f_4x2_RGBA.png 128x64 SHA256 758a768d2f42bf31717c22a3e2c85516a247423a2df8f97a2512f2bb471d8795, 60ms/약16.67FPS/52 UI px. 마지막 셀 전체 RGBA 0.
- 우향, PPU32, 중앙 Pivot(.5,.5), 개별 Single/Full Rect/Point 계약을 Docs/QA.json에 명시(실제 Unity import 미실행). 독립 생성 원천3 보존, 셀 경계 alpha taper/밝은 핵심 정렬 및 시퀀스별 고정 배율 LANCZOS 축소. PNG 20개/시트3/동일 픽셀 APNG3/밝고 어두운 배경 GIF6. GIF는 3배 최근접 확대, 실제 80/50/60ms 및 프레임수 검증. 네 모서리 투명, 시트와 개별 프레임 일치, 미사용 셀 투명 검증. Review/Class3_Actual_UI_1x.png 및 3x.png는 감사 UI 표시 크기 Point 근사 정적 합성. 자체 시각 검토상 화살/빛/불 구분되나 치유사 밝은 배경 대비 약함, 기본 불 꼬리/크기 맥동과 프레임 연속성은 독립 검수 필요. 실제 게임 렌더/이동/타격 미검증.
- 기존 GitHub Resources/BattleProjectiles/GoldenArrow, HealerMagicalProjectile, Fireball 폴더 존재 확인, 실제 원본 PNG 파일명/바이트 미확보. Codex 로컬 1:1 증빙 바이너리 접근 불가. 외부 원본과 신규 실물 비교 미완료; 이전 미술 파일럿 비교판은 명시적으로 NOT_External. 후속 Codex 실제 원본 동배율 대조 필요.
- ZIP LIMITLESS_Issue124_BasicProjectile3_Original_20261127.zip 2157209 bytes SHA256 b36c33570075c0ac84a83082330f07d4dbf9a311659bb6a6fe353b9fe3ef6fc6. CRC42/42, Manifest40/40 SHA/size, SUMS41/41 PASS. 대화 다운로드 실물, GitHub PNG 업로드/F: 자동복사 아님.
- 승인15 아이콘/기능/수치/타이밍/VFX/기존 투사체/코드/Unity/Save/UserData/#85/#131/#132/main 변경0. Unity 실행/적용·병합·Push0. BASIC3_CONTRACT_SIZED_CANDIDATE / FILE_QA_PASS / EXTERNAL_COMPARISON_PENDING / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED.
- 보고 커밋 a53751ac00287b663928d32c79c556f48325e426

## 2026-11-27 / Issue #124 직업별 투사체 3계열 미술 파일럿 (최신)

- 최신 기획 [7210570097](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7210570097) 확인. 직업 간 공용 투사체 금지: 사수 화살/마도사 불/치유사 기본 공격 빛. 이전 2종 발주 7210440043 및 기획 d73aff743ebd486dbff6b169e79bd56952f2bc58에서 golden_arrow 8프레임, fireball 7프레임, 정조준 이동0.42초, 화살비 장식 상승/낙하 및 대상당 피해1회, 파이어 볼 80×80 및 화상 틱 46×46 기록 확인. 최신 런타임 코드/실제 원본/기존 승인 대체본 검색은 결과 없음; 셀/배열/방향/PPU/Pivot/FPS/수명/기본 공격 표시 크기 및 실제 공유 경로 미확인. 읽기 전용 최소 감사 전 확정 제작 금지.
- 이미 생성된 3개 시트의 미술 검수 파일럿만 패키징. 각 1536×1024 RGBA, 3열2행/512×512 셀/6프레임. 생성 원천 보존, alpha<=8 정리, 임시 기준점 정렬 및 공통 0.69배 축소, 화염구 원천 좌향을 미리보기 우향으로 반전. 8FPS는 검수 전용 임시 값이며 기존 타이밍 아님. 애니메이션 경계에서 꼬리 증가→초기 상태 반복으로 튈 가능성. 실제 원본과 비교는 미완료. 기존 계약에 맞춘 8/7프레임 정식 교체 시트 아님.
- Art/Sharpshooter_Arrow_PILOT_6f_3x2_RGBA.png SHA256 fa904f60cde2e1422a81181599924790e36dc0ab9d190845f93f4766f6dcb674; Art/Mage_Fireball_PILOT_6f_3x2_RGBA.png SHA256 3b12c298916bb9d8449d31de04c220049012297e84f9f390462e208b69c81774; Art/Healer_Light_PILOT_6f_3x2_RGBA.png SHA256 6e09b0557dd04d1cfaeefda28006279eed1e96714cd20d29b565975294648350. 18개 RGBA 프레임, 키포즈 3종, 동일 프레임 기반 APNG 3종 및 밝고 어두운 GIF 6종, 합동 GIF 2종, 실제 픽셀 비교판 포함. 시트 셀과 프레임 바이트 일치, 프레임수와 열기 검증 PASS. 치유사 후보는 기본 공격용 광체로 검토하며 회복/정화 VFX는 변경하지 않음.
- ZIP LIMITLESS_Issue124_ClassProjectile3_ArtPilot_20261127.zip, 8685964 bytes, SHA256 615258b3658a7987fce1423d2b3b89b07d8c95b4563f79d9a64cda7ebda354d8. CRC45/45, Manifest43/43 SHA+size, SUMS44/44 PASS. 대화 다운로드 실물. 기존 외부 자산과 신규 실물 비교는 원본 미확보로 미제공.
- ART_PILOT_ONLY / RUNTIME_CONTRACT_HOLD / FILE_QA_PASS / NOT_UNITY_APPLIED. 후속: golden_arrow/fireball/치유사 기본 빛 실제 참조와 셀/배열/방향/PPU/Pivot/FPS/수명/표시 및 승인 대체본 여부 최소 감사 후 정식 규격 제작 및 실물 비교. 승인 15종 아이콘 및 야수 Run6, 기존 VFX/투사체/기능/수치/타이밍/코드/Unity/Save/UserData/#85/#131/#132/main 변경0. Unity 실행/적용, 병합/Push, Codex 직접 호출0. 스킬 VFX 후속 제작 착수0.
- 정식 보고 커밋 0481ee9fd96fcc162cd36f3db88390774e18aed0

## 2026-11-27 / Issue #124 가이아 웰 v3 표적 보완 검수 납품 (최신)

- 최신 Codex https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7209212544 (보고 92375fc4e9e20fbb55c5bbf22e4b2565bd49518f) 확인. v2 30px 무라벨 흑백 3종 핵심 윤곽 PASS, 가이아 단일 인물 PARTIAL, 두 버튼 표적 5PASS. 공용 배치 종료3은 후속 Defeat 관측 문제로 마도사 버튼 실패가 아님. 기존 PASS 반복0. 대표의 대지에서 벽이 솟아오르는 표현 요청 및 현재 대화 발주 기준 가이아 1종만 변경.
- Art/Mage_GaiaWell_v3_128_RGBA.png SHA256 04c838023f5863e124e76a4c10d42513636313d24f64ae6a922135db550e5f1f, 29819 bytes. 마도사 한 명 주위에 솟아오르는 반원형 불규칙 암석 장벽, 금빛 마력 균열 및 상부 돔 보조. 기존 v3 생성 원천을 보존하고 alpha<=8 제거, 116px 이내 비율 유지 및 128px 중앙 배치. 구성 표적 수정이며 일부 픽셀만 수정한 것은 아님.
- Art/Mage_FireBall_v1_KEEP_128_RGBA.png SHA256 5743937ce641fec1ecaefddaf7a85192c0af116e8cdb1181e58912a703cee67e 및 Art/Mage_Thunderbolt_v2_128_RGBA.png SHA256 84d1b5407b30148eebc574af3b7a51b29d59f4b261b0091c3107d9c290db007e: 이전 v2 패키지 원본과 바이트 동일. 가이아 v2 SHA256 87ca3a402c6874d404a879d008f58f1f9987efed5f0a11570b004d412e35b6e1 비교용 보존. 이전 v2 ZIP SHA와 참조21 파일의 Manifest SHA 대조 일치, 원본 변경0.
- 128×128 RGBA 3/3, alpha0..255, 모서리 투명, PNG verify PASS. Review/V2_V3_Color_Actual.png 및 V2_V3_Grayscale_Actual.png, Gaia_vs_Defense_Color_Actual.png 및 Gaia_vs_Defense_Grayscale_Actual.png: 실제 128/40/30/24/20px 동일 밝고 어두운 배경 비교. All_Color_4x.png 및 All_Grayscale_4x.png는 최근접 확대. Blind_30px_Grayscale_Unlabeled.png와 별도 정답표, 개별 투명 축소본 포함. 실제 PNG 직접 LANCZOS 축소, 흑백 alpha 보존. 자체 시각 관찰: 암석 하단의 묵직한 질량과 불규칙한 돌기 구조, 썬더볼트 X자 실루엣의 차이 확인. 30px 흑백에서 인물과 장벽 세부 판독은 여전히 약할 수 있으며 독립 무라벨 의미 테스트 및 실제 Unity/HUD NOT_VERIFIED. 20/24px 의미 판독 PASS 주장 금지.
- ZIP LIMITLESS_Issue124_MageSkill3_v3_GaiaWell_Targeted_20261127.zip, 3538853 bytes, SHA256 2182c3352ad0d132c4dae9e7bac244a278f1902e25c202435783992769826c63. CRC93/93, Manifest91/91 SHA+size, SUMS92/92 PASS. 대화 다운로드 실물, Windows F: 자동복사/GitHub PNG 바이너리 업로드 아님. Art/의 가이아 v3만 신규 후보, 나머지 두 PNG KEEP; Reference/Source/Review 비교 전용.
- 기존 기능·수치·VFX·투사체·파이어 볼/화상 및 가이아/HUD 공유 계약·감전 별도 계약·코드/GUID/meta/Unity/Save/UserData/#85/#131/#132/main 변경0. 별도 상태 PNG 제작0. Unity 실행/적용·main 병합/Push·Codex 호출0. 사용자 미술 승인 및 가이아 변경1종 표적 검수 대기. FIREBALL_V1_KEEP / THUNDERBOLT_V2_KEEP / GAIA_V3_CANDIDATE / FILE_QA_PASS / SEMANTIC_QA_PENDING / NOT_UNITY_APPLIED.
- 정식 보고 커밋 793d67ef0a0a44e7844be5080cb4f8fadcb009da

## 2026-11-27 / Issue #124 마도사 v2 표적 보완 검수 납품 (최신)

- Codex https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7208730453 및 기획 https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7208920162 확인. 기존 6PASS 및 적용12PASS 반복0. 파이어 볼 KEEP, 썬더볼트·가이아 웰만 구성 보완.
- Art/Mage_FireBall_v1_KEEP_128_RGBA.png SHA256 5743937ce641fec1ecaefddaf7a85192c0af116e8cdb1181e58912a703cee67e: v1 바이트 동일.
- Art/Mage_Thunderbolt_v2_128_RGBA.png SHA256 84d1b5407b30148eebc574af3b7a51b29d59f4b261b0091c3107d9c290db007e: 굵은 사방 분기 번개, 원형 금속 테두리 축소. Art/Mage_GaiaWell_v2_128_RGBA.png SHA256 87ca3a402c6874d404a879d008f58f1f9987efed5f0a11570b004d412e35b6e1: 단일 마도사와 마력 돔. 기존 생성 편집 원천2를 보존하고 alpha<=8 정리, 116px 이내 비율 유지 중앙 배치. 구성 보완 방식이며 v1 일부 픽셀만 수정한 것은 아님.
- 128×128 RGBA 3/3, alpha 0..255, 투명 모서리, PNG verify PASS. v1 원본3 및 기존 승인 참조15의 이전 Manifest SHA256 일치, 바이트 복사만. 원본 수정0.
- Review/V1_V2_Color_Actual.png, V1_V2_Grayscale_Actual.png: 실제 128/40/30/24/20px 동일 밝고 어두운 배경, 별도 4x 최근접 확대판. Blind_30px_Grayscale_Unlabeled.png와 별도 정답표, Gaia_vs_Defense_Actual_Grayscale.png, Gaia_vs_Defense_Color_4x.png, ApprovedStyle_40px.png 및 개별 실제 축소 PNG. 최종 PNG 직접 LANCZOS 축소, 흑백 alpha 유지. 자체 시각 확인에서 썬더볼트는 방사형 X자 실루엣이 더 명확해졌으나 가이아 웰의 30px 흑백 내부 인물은 여전히 약하고 20/24px 의미 판독 한계가 있음. 독립 무라벨 테스트 및 실제 Unity/HUD 미검증. 미술 승인 및 변경2종 표적 검수 대기.
- ZIP LIMITLESS_Issue124_MageSkill3_v2_Targeted_20261127.zip, 5124581 bytes, SHA256 ea0d8ba5692674ea32eafbbc19a0408f027a2c6cc8bbe68723a68ee11b00032c. ZIP CRC84/84, Manifest82/82 SHA+size, SUMS83/83 PASS. 대화 다운로드 실물, Windows F: 자동복사 및 GitHub 바이너리 업로드 아님.
- 파이어 볼/화상 및 가이아 웰/HUD 공유 계약과 감전 별도 계약 유지. 별도 상태 PNG 제작0. 기능·수치·VFX·투사체·코드·Unity·Save/UserData·#85/#131/#132·main 변경0. Unity 실행/적용·main 병합/Push·Codex 호출0. FIREBALL_V1_KEEP / FILE_QA_PASS / SEMANTIC_QA_PENDING / NOT_UNITY_APPLIED.
- 정식 보고 커밋 e4818c5f2265b919045297a9c9ef047003d575b6

## 2026-11-27 / Issue #124 마도사 기본 스킬3종 납품 (최신)

- 최신 기획 발주 https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7208145010 및 사수·투사 최종 승인 7208174629, Codex 승인9종 격리 적용 7208383967 확인. 마도사3종만 신규 후보.
- Art/Mage_FireBall_Original_128_RGBA.png SHA256 5743937ce641fec1ecaefddaf7a85192c0af116e8cdb1181e58912a703cee67e; Art/Mage_Thunderbolt_Original_128_RGBA.png SHA256 a0460b67ea10a4936d1bb22be774bc691277034a1cccdf47bfdcc90c581b37e8; Art/Mage_GaiaWell_Original_128_RGBA.png SHA256 f759b7fe413bef81531a2e0095f8ad3c8d1781e43062e2242f754f580351eeb7. 단일 화염구/분기 번개/마력 돔. 기존 생성 원천3 바이트 보존, alpha<=8 정리, 비율 유지 116px 내 중앙 배치. 128×128 RGBA 3/3, alpha 0..255, 모서리 투명, PNG verify PASS.
- 기본 명령3 및 수호자/치유사/사수/투사 채택 원화12(총15) 기존 공인 SHA256 대조 일치 및 비교 전용 원본 복사. 기존 원화 수정0.
- Review/Mage_Color_Actual.png, Mage_Grayscale_Actual.png 실제 128/40/30/24/20px 동일 밝고 어두운 배경, 4x 최근접 확대판, 30px 무라벨 흑백+별도 정답표, GaiaWell_vs_Defense_Grayscale_Actual.png, ApprovedStyle_Actual.png 및 개별 실제 축소 PNG. 생성 비교 포스터가 아닌 최종 PNG 직접 LANCZOS 축소. 자체 시각 관찰상 화염 꼬리/분기 번개/돔 구조 차이 존재하나 공통 금빛 원형 외곽과 작은 크기 디테일 때문에 30px 흑백에서 썬더볼트/가이아 웰 혼동 가능성 있음. 가이아 웰은 자기 대상 인물 없이 돔으로 표현해 자기 보호 의미의 추가 확인 필요. 독립 무라벨 테스트/실제 Unity/HUD 미검증.
- ZIP LIMITLESS_Issue124_MageSkill3_Original_20261127.zip, 5615659 bytes, SHA256 3bb8ae16511970170e738ba43f1128b87ea58949747bb8fc5b310b3cb303ed96, CRC57/57 PASS, Manifest55/55 SHA+size PASS, SUMS56/56 PASS. 대화 다운로드 실물, GitHub 바이너리 업로드 및 Windows F: 자동 복사 아님.
- 파이어 볼/화상 및 가이아 웰/상태 HUD 공유 계약, 감전 별도 계약 유지. 감전 신규 PNG0. 기능·수치·VFX·투사체·코드·GUID/meta·Scene/Prefab·Save/UserData·#85/#131/#132·main 변경0. Unity 실행/적용, main 병합/Push, Codex 요청0. 미술 승인 및 신규 표적 QA 대기. FILE_QA_PASS / SEMANTIC_QA_PENDING / NOT_UNITY_APPLIED.
- 정식 보고 커밋 50299820f52bcd6b8bfa25bcb6dcc3470184ad81

## 2026-11-27 / Issue #124 투사 및 동료의 습격 v2 표적 보완 (최신)

- 최신 Codex 7207723280 (https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7207723280) 및 기획 7207777459 (https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7207777459) 확인. 기존 7PASS 반복0. 회오리 30/40px PASS KEEP, 난도/회심/동료 30px PARTIAL만 보완.
- Art/Fighter_Nando_v2_128_RGBA.png SHA256 d010dbde76ef9f9dad66f4234a265cc1e46826a6595090fb2decec2ee1f6fdfb: 상향 3단 기세 문양 중심, 작은 검과 참격 보조.
- Art/Fighter_CriticalStrike_v2_128_RGBA.png SHA256 27552b554efa24a2ead170de2876af759359ef4cda106adaac4e0ad047b889d1: 수직 하향 단일 검과 집중 착탄, 원형 궤적 축소.
- Art/Sharpshooter_CompanionAssault_v2_128_RGBA.png SHA256 4116525786bbb2fbf64e8c83b89c9866031818346d9877b1d41fcc2d6f00bdb1: 크게 읽히는 종족 중립 발자국, 발톱/돌진 보조.
- Art/Fighter_Whirlwind_v1_KEEP_128_RGBA.png SHA256 bd50c4ea5e3965ca1cc3706010f86cd9ba80bb1506701db42cb5ae1ea0adec7b: v1 원본과 바이트 일치. 모든 v1 4종 및 이전 참조11종 SHA 확인·보존. v2 3종은 생성 편집 시안의 구성 표적 보완이며 일부 픽셀만 수정한 것은 아님. 생성 원천 시트 보존, 116px 이내 비율 유지 및 128 RGBA 중앙 배치.
- Review/V1_V2_Color_Actual.png, V1_V2_Grayscale_Actual.png: 기본 공격 포함 v1/v2 128/40/30/24/20px 동일 밝고 어두운 배경, 별도 4x 비교판. Blind_30px_Grayscale_Unlabeled.png 실제 30px 무라벨 검사판 및 별도 정답표, Style_40px_Comparison.png와 개별 실축소 PNG 포함. 자체 오프라인 관찰에서 30px의 대각선 검/상향 문양/수직 검/발자국 형태 차이 확인. 독립 평가 및 실제 Unity 버튼/HUD는 미검증. 20/24px 세부 의미 판독 추가 검수 필요.
- ZIP LIMITLESS_Issue124_FighterSkill3_Companion1_v2_Targeted_20261127.zip, 4279032 bytes, SHA256 c093b0caa73eb84338a4ef555edebe90c36e4c0c1e694893904948f93c565758. ZIP CRC96/96, Manifest94/94 SHA+size, SUMS95/95 PASS. PNG 4종 128 RGBA, 투명 모서리·alpha 0..255 확인. 대화 다운로드 실물, GitHub 바이너리 업로드 또는 F: 자동복사 아님.
- 회심/기세 HUD 공유 계약 및 야수 Run6, 기존 기능/수치/VFX/코드/GUID/meta/Unity/Save/UserData/#85/#131/#132/main 변경0. 별도 기세 상태 원화 제작0. Unity 적용·실행, 병합·Push, Codex 호출0. 변경3종 표적 검수 및 사용자 미술 승인 대기. FILE_QA_PASS / WHIRLWIND_V1_KEEP / TARGETED_QA_PENDING / NOT_UNITY_APPLIED.
- 정식 보고 커밋 c1133e046de63243b25995a3044a8cc2d8dc2379

## 2026-11-27 / Issue #124 동료의 습격 공통 및 투사3종 정정 납품 (최신)

- 최신 기획 7207318682 및 Codex 사수 검수 7207153640 확인. 기존 정조준/화살비 재작화0. 동료의 습격은 종족 중립 공통 1종으로 신규 발주, 야수 Run6 및 기존 기능 보호. 투사 회심의 일격/기세 HUD 공유 계약 유지(별도 상태 원화0).
- 사용자 지적: 생성 비교 포스터에서 발톱/발자국이 난도로 잘못 표기되고 이전 늑대 시안이 동료의 습격으로 삽입되었으며 실제 회심 원화 누락. 해당 포스터 폐기, ZIP 미포함. 실제 독립 원천4개를 시각 대조 후 정확히 배치하고 실제 PNG에서 비교판을 직접 합성. 추가 원화 재생성0.
- 신규 128×128 투명 RGBA 4종: Art/Sharpshooter_CompanionAssault_Original_128_RGBA.png SHA256 aab77f422bbdd9f927e9478df8f67314a07440c2581456918b5b13e6b9c9b270 (발톱/발자국 돌진); Art/Fighter_Nando_Original_128_RGBA.png SHA256 f59f7e0413009991874ae8753a65f11014d2f007cd128845a6adaf7abca98a2a (단일 검격+상향 기세); Art/Fighter_CriticalStrike_Original_128_RGBA.png SHA256 b1e41c8b931fe80960e010792d6d617b86644d9e1ceab8ad981ecbdc8ec88b6d (단일 하향 결정타); Art/Fighter_Whirlwind_Original_128_RGBA.png SHA256 bd50c4ea5e3965ca1cc3706010f86cd9ba80bb1506701db42cb5ae1ea0adec7b (원형 참격). 원천 PNG4 바이트 보존, alpha<=8 제거 후 116px 내 중앙 배치.
- Review/Color_Actual.png 및 Grayscale_Actual.png 실제 128/40/30/24/20px 동일 밝고 어두운 배경, Color_4x.png 및 Grayscale_4x.png 최근접 확대, 개별 실제 축소본 및 기존 참조11종 ApprovedStyle_40px.png. 참조는 기존 납품 원본 바이트 복사만. 난도/회심/기본 공격의 작은 크기 혼동 및 공통 붉은 광휘 과다 가능성은 후속 미술 검수 대상. 실제 Unity 화면과 최신 카탈로그 ID 독립 확인은 NOT_VERIFIED.
- ZIP LIMITLESS_Issue124_FighterSkill3_Companion1_20261127.zip 7276069 bytes SHA256 fd7a2058b425795a85147643bd7d163ce77c2f8c484ae70133ee63d9460f3e42. CRC60/60, Manifest58/58, SUMS59/59 PASS. 대화 다운로드 실물, F: 자동복사/GitHub 바이너리 업로드 아님.
- 기존 원화, 야수 애니메이션, VFX/투사체, 기능/수치/기세 공유 계약/코드/GUID/meta/Save/UserData/#85/#131/#132/main 변경0. Unity 실행/적용, 병합/Push, Codex 호출0. FILE_QA_PASS / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED.
- 보고 커밋 8bb48ad018593e37dce853402a1d9921c63531f9

## 2026-11-27 / Issue #124 사수 기본 스킬 2종 신규 납품 및 동료의 습격 KEEP (최신)

- 최신 기획 발주 https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7206871646 및 치유사 사용자 최종 승인 대기 기록 7206930171 확인. 정조준(target)·화살비(bow)만 신규 제작. 동료의 습격은 기획 기록의 BeastCompanion 동적 Run index4 계약 기준 KEEP. 실제 최신 카탈로그 소스 검색 결과 없음, 야수별 런타임 아이콘 픽셀 및 고유 자산 여부 독립 확인은 NOT_VERIFIED. 고정 늑대 생성 시안과 생성 QA 포스터는 납품에서 제외. 동적 매핑 변경0.
- Art/Sharpshooter_AimedShot_Original_128_RGBA.png SHA256 1312e3b8b7dc5772005227ac457f07010813fc3d9527a75c79cad0e9ccd857ba; Art/Sharpshooter_ArrowRain_Original_128_RGBA.png SHA256 0f022a455a1df51d7048f2a2503ce496b5362013ce3c8b5b11a522859d7d7f31. 두 생성 원화의 alpha<=8 정리, 비율 유지 116px 이내 배치, 128 RGBA 투명 모서리 확인. 정조준은 단일 화살과 조준점, 화살비는 다수 낙하 화살과 넓은 착탄 범위. 금은색 금속과 주황 동작 강조. 속성·효과 변경을 뜻하지 않음.
- 승인 기본 명령3/수호자3 및 기획 채택 치유사3(사용자 최종 승인 대기) 참조9 파일 SHA256 일치 및 원본 바이트 보존. Review/Sharpshooter_Actual_Color.png 및 Sharpshooter_Actual_Grayscale.png 실제 128/40/30/24/20px 비교; 개별 투명 컬러/흑백 축소와 별도 4배 NEAREST 확대판, ApprovedStyle_Actual_Comparison.png 포함. 20px의 다중 화살 세부 및 밝은 효과 구분은 추가 검수 필요. 실제 Unity 화면 및 동료의 습격 비교 실물 미검증.
- ZIP LIMITLESS_Issue124_SharpshooterSkill2_Original_20261127.zip, 3919054 bytes, SHA256 6d5a9dbfed242e0d28604b3011dc5f9954927407be9aad02caa03a5961192a60. ZIP CRC38/38, Manifest36/36 SHA256+size, SUMS37/37 PASS. 대화 다운로드용 실물이며 GitHub 바이너리 업로드나 Windows F: 자동복사 아님.
- 기존 야수별 동적 아이콘 계약, 승인 원화, 투사체, VFX, 스킬 기능·수치, 코드, Unity, GUID/meta, #85/#131/#132, main, Save/UserData 변경0. Unity 실행/적용, 병합/Push, Codex 호출0. 신규2종 미술 승인/표적 QA 대기. COMPANION_KEEP_RUNTIME_NOT_VERIFIED / FILE_QA_PASS / NOT_UNITY_APPLIED.
- 정식 보고 커밋 602923a4ffd5aef3cb03d21df93524285d4271a9

## 2026-11-27 / Issue #124 치유사 v2 검수 납품 (최신)

- 최신 Codex https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7205411904 및 기획 https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7205701051 확인. v1 20 PASS 유지, 30/24/20px 치유의 빛·정화 구분 PARTIAL 대상만 보완.
- Art/Healer_HealingLight_v2_128_RGBA.png SHA256 80ba80300e069f9092de546f1333af750d9f7fcb51b85ff794a65f2b14fbeb01. 단일 인물 확대, 집중광 강조.
- Art/Healer_Cleanse_v2_128_RGBA.png SHA256 850a23b528b0bebc8625829729a32991da671670e00ec82412ad0049ac70b731. 균열과 파편화된 상태 문양 확대.
- Art/Healer_HealingWave_v1_KEEP_128_RGBA.png SHA256 fecfc5b86cd8d54c91bf5ac7fb2b13ee7dc604a0afe36d9ba5708925803b3593, v1 바이트 일치. v1 원본3종 SHA 확인 후 Reference에 보존. 승인 기본/수호자 참조6종은 기존 납품 파일에서 그대로 복사.
- 두 v2는 생성 편집 원화를 정규화하고 외곽 장식 alpha를 감쇠한 구성 보완 후보이며, v1에서 일부 픽셀만 수정한 결과는 아님. 128×128 RGBA, 투명 모서리 및 실제 40/30/24/20px 축소본, v1/v2 색상·흑백 확대판, 승인 화풍 비교, v2 밝고 어두운 배경 비교 포함. v1/v2 색상 비교판은 행별 배경이 다르므로 동일 배경 정밀 비교는 별도 필요. 20px에서 잔여 공통 외곽·정화 세부 판독 한계 가능. 실제 Unity 및 상태 HUD 미검증.
- ZIP LIMITLESS_Issue124_HealerSkill3_v2_Targeted_20261127.zip, 3159123 bytes, SHA256 3cd4ee38db090799ef9e1b1d8f9eb34abc338f7c4d8f8956ef28f3d17177c46d, ZIP CRC47/47, Manifest45/45 SHA/size, SUMS46/46 PASS. 채팅 다운로드 파일, GitHub 바이너리 업로드 또는 F: 자동복사 아님.
- VFX·기존 원화·기능·수치·코드·Unity·#85/#131/#132·main 변경0. Codex 호출/검수 요청0. 미술 승인 대기 및 변경2종 표적 검수 대기. NOT_UNITY_APPLIED.
- 보고 커밋 85db7891ff9770330b0b4e46ec9f5396f7e5679f

## 2026-11-27 / Issue #124 치유사 기본 스킬 3종 납품 (최신)

- 11/24 기획 발주 https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7129561043 및 수호자 적용 보고 7129650829 확인. healing_light 기존 suit_hearts, healing_wave RadiantHeal 고정 프레임, cleanse SpectralBloom peak5 매핑은 기획 기록 기준. 실제 VFX 프레임 직접 열람은 하지 않았음. 독립 기존 원화 검색 결과 없음, 저장소 전수 부재 확인은 아님.
- 11/27 기존 생성 원화 3종을 게임용 128×128 RGBA로 정규화. 낮은 alpha<=8 제거, 116px 이내 비율 유지, 중앙 배치. 원천 PNG 바이트 보존.
- skill.healer.healing_light: Art/Healer_HealingLight_Original_128_RGBA.png, SHA256 f7b40475ac18794c72803f5601830b9463c176990b29fe61585499ecfe94f28d
- skill.healer.healing_wave: Art/Healer_HealingWave_Original_128_RGBA.png, SHA256 fecfc5b86cd8d54c91bf5ac7fb2b13ee7dc604a0afe36d9ba5708925803b3593
- skill.healer.cleanse: Art/Healer_Cleanse_Original_128_RGBA.png, SHA256 a86dfcf1dd75a725ae679b1b1ed6b3785568a10218d5776348eeebc21c25d6f4
- 치유의 빛 단일 인물+금빛, 회복의 파동 3인+녹색 원형 파동, 정화 보라색 상태 문양 파편화. 공통 금빛 별/금은색 장식으로 화풍 통일. 30px에서 색상/대상 수로 구분되나 공통 별과 테두리로 인해 특히 밝은 배경에서 세부 기능 판독이 약해질 수 있음. 미술 승인 및 실제 게임 가독성 미검증.
- 승인 기본 명령 공격/방어/스킬 및 채택 수호자 도발v1/철벽v2/맹세v2 실제 PNG 6/6 이전 공인 SHA256 일치, Reference/ 비교 전용 바이트 복사. 기존 자산 수정0.
- Review/HealerSkill3_Actual_128_40_30.png, HealerSkill3_ApprovedStyle_128_40_30.png, HealerSkill3_30_40_Actual_4xZoom.png, 개별 30/40px 투명 PNG. 실제 원화 LANCZOS 축소, 밝은/어두운 가상 배경, Unity GameView 아님.
- ZIP LIMITLESS_Issue124_HealerSkill3_Original_20261127.zip, 4732317 bytes, SHA256 1f7bbfb01efbee2e0c7f37d2c12c6058c70fe581dbb56b843a6b6cf1976f4fe5; ZIP CRC25/25, Manifest23/23, SUMS24/24 검증 PASS. Docs/QA.json, README, Source/, Reference/, Review/ 포함. Art/만 신규 후보. 채팅 다운로드 실물, Windows F: 자동복사나 GitHub 바이너리 업로드 아님.
- 기존 회복/정화 VFX, 스킬 기능/수치/발동 타이밍/코드/GUID/meta/Scene/Prefab/Save/UserData/#85/#131/main 보호. Unity 실행/적용, Codex 요청, main 병합/Push0. USER_ART_APPROVAL_PENDING / FILE_QA_PASS / GAMEVIEW_NOT_VERIFIED / NOT_UNITY_APPLIED.
- [정식 보고](../../Renewal_20261127_Issue124_HealerSkill3_Original_Delivery.md) commit 2ae9bc309e6b8b67d4c90fec8cabd84d0a410323, docs/art-renewal.

## 2026-11-24 / Issue #124 수호자 스킬 3종 표적 보완 v2 (최신)

- Codex 검수 댓글 7127093770 확인. 기존 v1 파일·Unity 표시·공유 계약 PASS 유지, 작은 HUD 구분 PARTIAL만 개선. 기존 PASS 반복0.
- 도발 원본 KEEP SHA256 960bd0a3b87eadae637a1e2243eb3eab848b28963651ba328b01e699dba5687b. 철벽 v2 SHA256 6bebeac7b03c6906b6f23adb822f6a05531c3fe49ea48b8452d44cf76ae5f08f: 요새/흉벽 강조, 중앙 방패 축소, 기존 화풍 유지한 구성 수정. 맹세 v2 SHA256 3b66adf62bff00d86056f29564e7a885d0987b58812624c4bb8de03ba6e49977: 기존 v1 좌우 아군 주변 RGB 1835픽셀 보완, alpha 전부 동일. 기존 v1 3종과 승인 기본 명령3종 SHA 일치 및 원본 보존.
- 128 RGBA 및 실제 40/30/24/20px v1/v2 비교판, 기본 방어/철벽 직접 비교, HUD 확대. v2 Unity 실제 화면 NOT_VERIFIED.
- ZIP LIMITLESS_Issue124_GuardianSkill3_v2_Targeted_20261124.zip, 2204204B, SHA256 9abaa07de47ee869f35570a7647aad70189eb660400a77c5332acdbb0d9dfb18; CRC41/41, Manifest39/39, SUMS40/40 PASS. 대화 다운로드 실물.
- [정식 보고](../../Renewal_20261124_Issue124_GuardianSkill3_v2_Targeted_Delivery.md) commit edd73d714aceb69a7ad6ad2f26c757b5bb5c0112, docs/art-renewal.
- 미술 승인 대기. 기존 원화/기능/공유 계약/수치/코드/GUID/meta/Save/UserData/#85/#131/main 보호. Codex 검수 요청·Unity 적용·병합/Push0.

## 2026-11-24 / Issue #124 수호자 기본 스킬 3종 원화 납품 (최신)

- 최신 기획 발주 댓글 7123880804 확인. 도발/철벽/수호의 맹세만 제작. Codex 휴식 중 검수 요청·Unity 적용0. 상태 아이콘 별도 제작0.
- 신규 128×128 RGBA: Guardian_Taunt_Original_128_RGBA.png SHA256 960bd0a3b87eadae637a1e2243eb3eab848b28963651ba328b01e699dba5687b; Guardian_IronWall_Original_128_RGBA.png SHA256 76954eabf4557c6c4c44aacb8b6a0a9432d005373db159b5956d63c3d14a960e; Guardian_CoverAllies_Original_128_RGBA.png SHA256 e6dd2c2516c07e8d3a415b04cb60599fbc50a62cba64a603ced686a8d4593906. 기존 승인 공격·방어·스킬 SHA 일치/바이트 보존.
- 실제 128/40/30/24/20px 비교판 및 30px 4배 확대 포함. 공통 방패 형상으로 작은 HUD 구분성 추가 확인 필요. 기존 Kenney 실제 PNG 픽셀 비교 및 Unity GameView NOT_VERIFIED.
- ZIP LIMITLESS_Issue124_GuardianSkill3_Original_20261124.zip, 4991933B, SHA256 8526cfc6e041022e0b1019535bd0350f9de9b69f5fec1b98f17232fdde93c5eb; CRC27/27, Manifest25/25, SUMS26/26 PASS. 대화 다운로드 실물, F: 자동복사 아님.
- [정식 보고](../../Renewal_20261124_Issue124_GuardianSkill3_Original_Delivery.md) commit e0cd9fab6b101b1a3feeb0b5f92a84fe27f32c02, docs/art-renewal.
- 대표 미술 승인 대기 / CODEX_REST / NOT_UNITY_APPLIED. 기존 승인 자산·기능·수치·GUID/meta·코드·Save/UserData·#131·#85·main 보호. 병합·Push0.

## 2026-11-24 / Issue #124 Chapter1 남은 잡템 2종 신규 원화 납품 (최신)

- 기획 발주 댓글 7121604210 확인. ForestSpiderSilk/VenomSnakeScale 2종만 제작. 실제 승인 #90 숲거미 Attack00(승인 ZIP SHA 일치) 및 #97 실제 적용 뱀 Idle00(원본 SHA 일치), #43 승인 KeyArt 직접 열람. 기존 승인 독침벌 침·초원 슬라임 젤 SHA 일치·보존.
- 신규 128×128 RGBA: ForestSpiderSilk_Original_128_RGBA.png SHA256 af0270104e6f9a18230fdfc12367c12b4b4068bd0e385b9f1e2151985802369a; VenomSnakeScale_Original_128_RGBA.png SHA256 ab5233986383622101e0b3b168cabf6050c6d1cb1b13a34606f7beb81e74eea2. 실타래 이끼색 국소 조정, 뱀은 최초 부적합 녹색안 폐기 후 실제 흑갈색/황금빛 무늬 반영. 실제 30/40/50px, 몬스터·승인 잡템 비교 및 원색/현재 Tint 검토판. 외부 기존 PNG 2종 직접 조회 및 32px 4-bit alpha 파생 비교(원본 파일 자체는 ZIP 미포함). Chapter2 실물 및 Unity GameView NOT_VERIFIED. White Tint 우선 검토, ItemDefinition 변경0.
- ZIP LIMITLESS_Issue124_Chapter1_Loot2_Original_20261124.zip, 3143659B, SHA256 907f6a188cdc1eca792f2026ef2156b0696ae38d53b76b273a9555630d2d2f39; CRC29/29, Manifest27/27, SUMS28/28 PASS. 채팅 다운로드 실물, F: 자동복사 아님.
- [정식 보고](../../Renewal_20261124_Issue124_Chapter1_Loot2_Original_Delivery.md) commit fcf7c675a1e2d94a9d1d06046e6ec70ae9452c66, docs/art-renewal.
- Codex 표적 검수 및 대표 미술 승인 대기. 승인 원화·수치/드롭/가격/코드/Unity6000.6.5f1/#85/GUID/meta/Save/UserData/main 보호. Unity 적용·병합·Push0. 기존 승인 명령5종 재제작0.

## 2026-11-24 / Issue #124 기본 취소 버튼 독립 원화 1종 (최신)

- 기획 발주 댓글 7121163563 확인: command.cancel / Kenney arrowLeft 대상 1종. 공격·방어·스킬·도망 v2 최종 승인 원본 4종 SHA256 일치, 비교용 바이트 보존.
- 신규 CancelButton_Original_128_RGBA.png SHA256 3eeb5e4090ec330c60cf45ee65ebf02b7bc008b1557e0a77a1a20c5b9ba47533, 128×128 투명 RGBA. 은색 좌향 화살표/금색 테두리, 문틀·마법광 없는 단순 실루엣으로 우향 도망과 구분. 승인 4종+취소 실제 128/40/30px 비교판. 실제 Kenney 원본 및 Unity GameView NOT_VERIFIED.
- ZIP LIMITLESS_Issue124_CancelButton_Original_20261124.zip, 1149497B, SHA256 b879e2ce1768511d0f06ab07063dbd5ea9eead3dd4fcc7165c06baa6cf6e8ef0; CRC14/14, Manifest12/12, SUMS13/13 PASS. 대화 첨부 실물.
- [정식 보고](../../Renewal_20261124_Issue124_CancelButton_Original_Pilot_Delivery.md) commit 33de0b13716311b206600549d1fc10d077bf1274, docs/art-renewal.
- 대표 미술 승인 및 Codex 표적 QA 대기. 기존 승인 자산/Unity6000.6.5f1/#85/전투 기능/코드/GUID/meta/Save/UserData/Discord/main 보호. Unity 적용/병합/Push0.

## 2026-11-24 / Issue #124 도망 버튼 v2 국소 보완 (최신)

- Codex 댓글 7120230169 및 기획 7120275605 확인. v1 기능/표시 PASS, 포털 구분 PARTIAL, 보스전 제한 미실행. 기존 PASS 반복 금지.
- v1 SHA256 b8bb8399c52ea6992810ce93eb1b56198817f789cae431a5313c855cd4bce054 바이트 보존. 신규 FleeButton_v2_128_RGBA.png SHA256 58d7f66283031737f65069df6fb281a818d8c32e6ae7a6230b2f5e53783f5d73, 128×128 RGBA. v1 은색 우향 화살촉·금색 기둥·문턱 재사용, 직선 상단 문틀 부분 합성, 청색 마법 원호/내부 광휘 제거. 발광 제거로 콘텐츠 bbox 축소, 기존 화살촉 위치 유지. 승인 공격·방어·스킬 참조 SHA 일치.
- 실제 128/40/30px v1/v2 및 승인 3종+v2 동배율 비교판. v2 실제 Unity 포털 구분 미검증, 변경부 가독성 표적 QA 필요.
- ZIP LIMITLESS_Issue124_FleeButton_v2_Targeted_20261124.zip, 354563B, SHA256 931274626db9230cdaeb63e191100c68a43af14e8b50969c0ed26608ecb74fed, CRC15/15, Manifest13/13, SUMS14/14 PASS. 대화 첨부용 실물, F: 자동 복사 아님.
- [정식 보고](../../Renewal_20261124_Issue124_FleeButton_v2_Targeted_Delivery.md) commit 251f3639142dd67fb193aafe18169aa1f52696f2, docs/art-renewal.
- Unity6000.6.5f1/#85, 기존 승인 자산/command.flee 로직/코드/GUID/meta/Save/UserData/Discord/main 보호. 미적용/병합·Push0. USER_ART_APPROVAL_PENDING / V2_TARGETED_QA_PENDING.

## 2026-11-24 / Issue #124 기본 도망 버튼 독립 원화 1종 (최신)

- 기획 발주 댓글 7119305405 확인: command.flee / Kenney exitRight 대상 1종. 승인 공격·방어·스킬 원본 SHA256 일치 확인, 비교용 바이트 보호.
- 신규 FleeButton_Original_128_RGBA.png SHA256 b8bb8399c52ea6992810ce93eb1b56198817f789cae431a5313c855cd4bce054, 128×128 투명 RGBA. 금색 출구·우향 은색 화살표·청색 이동 강조. 4종 128/40/30px 실제 크기 비교판. 아치형·청색 광휘로 포털 혼동 가능성 PARTIAL. 기존 Kenney/포털/취소/뒤로가기 실제 PNG와 Unity GameView NOT_VERIFIED.
- ZIP LIMITLESS_Issue124_FleeButton_Original_20261124.zip, 1383049B, SHA256 2d406c8556e2eef67b0b6d3cceab5868ee0804036490981a273eada238221f91; CRC12/12, Manifest10/10, SUMS11/11 PASS. 대화 다운로드 실물, Windows F: 자동 복사 아님.
- [정식 보고](../../Renewal_20261124_Issue124_FleeButton_Original_Pilot_Delivery.md) commit a00917725d0f6365a5d82d82262e3371cf0e0a9c, docs/art-renewal.
- 대표 도망 미술 승인 대기. 기존 승인 자산/Unity6000.6.5f1/#85/도망 로직/코드/GUID/meta/Save/UserData/Discord/main 보호. 제품 적용·병합·Push0.

## 2026-11-24 / Issue #124 기본 스킬 버튼 독립 원화 1종 (최신)

- 기획 발주 댓글 7118370936 확인: command.skill / Kenney star 대상 1종. 공격·방어 대표 최종 미술 승인 원본의 SHA256 일치 확인 및 비교용 바이트 보호.
- 신규 SkillButton_Original_128_RGBA.png SHA256 dd9b8a971751d597d97c216ae83b44db68b0caabaf0ea32503e8b13100baab00, 128×128 투명 RGBA. 공용 스킬 메뉴 별 문양, 은금속 장식, 청색 동작 강조. 공격/방어/스킬 128·40·30px 실제 크기 다크/라이트 비교판. 실제 게임의 주문/길 능력 아이콘 및 기존 Kenney 실물 비교, Unity GameView NOT_VERIFIED.
- ZIP LIMITLESS_Issue124_SkillButton_Original_20261124.zip, 1507469B, SHA256 b8d9a0076278cbb39656c0f3fbc3e7c188d35ae4bc38f7875cada4572ebee256; CRC11/11, Manifest9/9, SUMS10/10 PASS. 대화 다운로드 실물, Windows F: 자동 복사 아님.
- [정식 보고](../../Renewal_20261124_Issue124_SkillButton_Original_Pilot_Delivery.md) commit 19ff0a90c126d5a4cf294933c461811e98250c0f, docs/art-renewal.
- 대표 스킬 미술 승인 대기. 기존 승인 공격·방어·전리품·Trait5/공식 길 문장·게임 자산 보존. Unity6000.6.5f1, #85, 코드/GUID/meta/Save/UserData/Discord/main 변경0. 제품 적용·병합·Push0.

## 2026-11-24 / Issue #124 기본 방어 버튼 독립 원화 1종 (최신)

- 기획 발주 댓글 7116871218 확인: command.defend / Kenney shield 대상 1종. 공격 승인 원본 SHA256 cf775727e27be825809a6b3d9bd04b227abe3408055873f70616cc8a9ca19a32 그대로 비교용 보존. 공격 및 전리품2 대표 미술 승인 사실은 댓글 7116923432 / 7117133033 기준, 이번 방어 승인과 구분.
- 신규 DefendButton_Original_128_RGBA.png SHA256 026574c506cf03db37eca4b57a24ba74251db4d6e48f5c868cf421ca69c43413, 128×128 투명 RGBA. 은색 방패/금색 장식/청색 동작, 기본 공격과 128·40·30px 실제 픽셀 비교판 제작. 스킬 실제 PNG/Kenney 원본 픽셀 비교 및 Unity GameView NOT_VERIFIED.
- ZIP LIMITLESS_Issue124_DefendButton_Original_20261124.zip, 1368605B, SHA256 3cdfa248cd0fc2d363f3bcbc3345665da5aa72de24fd6aa46bdcde834ffb3a5a; CRC 10/10 PASS, Manifest 8/8 SHA·bytes PASS. 대화 다운로드 실물, Windows F: 자동 복사 아님.
- [정식 보고](../../Renewal_20261124_Issue124_DefendButton_Original_Pilot_Delivery.md) commit c90831068b10802e6694153d26f300848bc6c231, docs/art-renewal.
- 대표 방어 미술 승인 대기. 기존 공격·전리품·Trait5/공식 길 문장·몬스터·펫·기타 스킬 보호, Unity6000.6.5f1/#85/기존 게임 코드 및 Scene/Prefab/GUID/meta/Save/UserData/Discord/main 변경0. Unity 적용/병합/Push0.

## 2026-11-24 / Issue #124 신규 공격 버튼 아이콘 오리지널 파일럿 1종

- [최신 기획 발주](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7115939762) 따라 Kenney BattleUiIconCatalog의 Attack(sword) 기능을 참고하되 원본 이미지 재사용·트레이싱 없이 **1종 신규 그래픽 PNG** 제작. 은색 검날·금색 손잡이·붉은 참격의 LIMITLESS 화풍.
- 게임 후보 `AttackButton_Original_128_RGBA.png` 128×128 투명 RGBA SHA256 `cf775727e27be825809a6b3d9bd04b227abe3408055873f70616cc8a9ca19a32`. 40px·30px 실축소 투명 Preview, 다크/라이트 버튼 실제 픽셀 보드 및 512 마스터 포함.
- 검수 ZIP `LIMITLESS_Issue124_AttackButton_Original_20261124.zip` 1,659,563 bytes SHA256 `14aeea5420912bbfc4c996f108a96db36058f34433324e02321c5de32b1ba9c7`, CRC **10/10 PASS**, Manifest payload **8/8** hash/size PASS. 실물 파일은 현재 대화 다운로드 첨부, 대표 Windows F: 및 GitHub 아트 바이너리 자동 복사·등록 아님.
- [제작·QA 보고서](../../Renewal_20261124_Issue124_AttackButton_Original_Pilot_Delivery.md), 최초 문서 commit `5f95aad00810b817eae70bdb0cf7ab59247973fa`, 브랜치 `docs/art-renewal`.
- 기존 Kenney 원본 실제 PNG 및 Unity GameView 직접 실픽셀 대조 `NOT_VERIFIED`; 40/30 오프라인 가독성 검토일 뿐 제품 미술 승인 아님. **대표 최종 미술 승인 대기**, Codex 제품 연결 교체는 별도.
- 기존 독침벌 침·초원 슬라임 젤·Trait5/PathSymbol5·기승인 몬스터/펫/NPC/환경/ItemDefinition/기존 Kenney 버튼/라이선스/Scene/Prefab/GUID/meta/Save/UserData/Discord/main 무변경. Unity 6000.6.5f1, Codex #85 HOLD. main 병합/Push0.
- 상태 `NEW_ATTACK_PILOT_1 / FILE_TECH_PASS / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED`.

## 2026-11-23 / Issue #124 독침벌 Organic v2 + 초원 슬라임 젤 / Tint·30px 국소검토 (최신)

- Codex 격리 검수 https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7096499843: 128/50/40 PASS, 30px 침끝·독방울 PARTIAL, Gold Tint·Ch2 스타일 PARTIAL.
- 원본 Organic v2 SHA256 9b6d0b82f63b2e38813c9a0a979274b82729a970d84b8851456d22ea0179edd3, GrassSlimeGel SHA256 ca06a5384883e0c848c4a2e893f5f524ee0d81ef22a0420425f3c0c58a902a55 **둘 다 바이트 보존**.
- ItemDefinition 기존 색: 독침 Gold(1,.72,.18,1), 젤 Green(.55,1,.38,1). 각각 White (1,1,1,1)와 실제 30/40/50px 오프라인 비교. **두 아이콘 모두 White Tint 격리 비교 우선 권고**; 본편 값 수정0.
- 독침 **침끝/독방울 59픽셀만** 보완한 선택 후보 SHA256 d614ed5250e790efb1ed57268aba4cfe99f5ad9982e2eb6a53c7f82a669de233. 기존 v2 원화 덮어쓰기 금지, 대표 최종 승인 전 적용 금지.
- ZIP LIMITLESS_Issue124_StingerGel_Tint_TipOnly_20261123.zip, SHA256 a62442885359d75abd556cca01f648e1c7d71058dcf44050391860eff9cb2a98, 418286 bytes, CRC26/26 PASS, Manifest24/24 PASS. 실물 PNG/보드/QA 포함, 이 ChatGPT 대화 첨부에만 저장됨.
- Chapter1 기존 두 아이콘 자체 비교; Ch2 실제 PNG 파일 없으므로 Codex 화풍 PARTIAL 유지·실화소 QA 미완료.
- [정식 보고](../../Renewal_20261123_Issue124_StingerGel_Tint_TipOnly_FinalReview.md), 문서 커밋 a101ea82a708b008e758436d55a1fbc8347a4665, 브랜치 docs/art-renewal.
- 숲거미 실·맹독뱀 비늘 신규0; 기존 몬스터/펫/승인 길 Trait5/PathSymbol5, Unity6000.6.5f1, #85 HOLD, Scene/Prefab/GUID/meta/ItemDefinition/Save/UserData/Discord/main 변경0.
- 상태: SOURCE_KEEP / OFFLINE_TINT_COMPARE_DONE / OPTIONAL_TIP_DELTA_59PX / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED.

## 2026-11-23 / 독침벌의 침 아이콘 v1 반려 → v2 신규 유기체형 직접 제작

- 바울 대표 피드백: 기존 독침벌 침 시안이 우리 벌에서 나온 침처럼 안 보이고 무기 형태이므로 **v1 미술 반려**. 대표 승인으로 기록하거나 적용하지 말 것.
- 실제 이전 `독침벌 리뉴얼 게임 아트 시트.png`를 확인하고 검황 키틴 배마디/자주색 배 끝 독침을 참고해 **새 오리지널 v2 독침 단독 PNG 128 RGBA 한 장** 제작. 40/30 실제 축소와 어두운/밝은 배경, 벌 원화 비교판 제작. 과거 시트는 현재 게임 최신 Sprite의 최종 원본 동등성 미확인.
- 납품 ZIP `LIMITLESS_VenomBeeStinger_Organic_v2_20261123.zip` 454080 bytes, SHA256 `345017cf17c1a07eaad5dc866150a090b48ce16803bcecada3dcc43640945f53`, ZIP CRC8 PASS, Manifest payload6 SHA/size PASS. 현재 대화 첨부에서 직접 제공, F:로 자동복사/게임 적용하지 않음.
- [보고서](../../Renewal_20261123_Issue124_VenomBeeStinger_Organic_v2_UserFeedback.md), 문서 최초 커밋 `8455a238296684768819af77bd1090a4245c59e7`, 브랜치 `docs/art-renewal`.
- **초원 슬라임 젤 재제작0**, 나머지 전리품2 신규PNG0. Unity6000.6.5f1, Scene/Prefab/GUID/meta/ItemDefinition/승인 Path Symbol/몬스터/Save/UserData/Discord/main 변경0.
- `V1_ART_REJECTED / V2_FILE_QA_PASS / V2_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED`.

## 2026-11-23 / Issue #124 대표 재작업 지시 — Trait Icon 5종 직접 제작 (현 최신)

- **대표 피드백:** 11/23 기존 후보의 귀/뇌형 직설적 표현 거부. 시각 포함 Trait5 전부 외부 게임 사용 아이콘의 추상적 구조를 더 가깝게 계승하되 직접 복제·트레이스 금지.
- **신규 실물:** 128×128 RGBA5, 40px/30px 실제 축소10, 5종 밝은/어두운 UI 보드, 외부 원본 공식 CDN 이미지와 신규 이미지를 나란히 호출하는 HTML, Manifest/SHA256/QA. ZIP `LIMITLESS_Issue124_Trait5_Rework_20261123.zip` **2,478,785 bytes**, SHA256 `b2f468126e1880d39d2a487f347568b61d8cbbfaf460bcb44849dcda8923b5df`, ZIP CRC25/25 PASS, Manifest payload23/23 SHA/bytes PASS. **이 ChatGPT 대화 첨부 파일**이며 대표 F:\\Downloads/게임 Unity/원격 GitHub에 ZIP 바이너리 자동 복사·반영 없음.
- **기술/미술 구분:** 생성 이미지 직접 분리·검증 `FILE_TECH_PASS`; 기존 5종 원본 PNG는 제작 환경에 저장하지 못해 원본 실픽셀 비교 PNG 미제작, **HTML 공식 URL 비교판**으로 대체. 대표 실물 미술 승인 `PENDING`, 실제 Unity GameView `NOT_VERIFIED`. 기존 오늘 후보 5종은 참고 이력으로 보존하되 이번 후보를 신규 검토 대상 취급.
- **정식 보고:** [Trait5 전면 재작업 납품 보고](../../Renewal_20261123_Issue124_Trait5_Rework_OriginalIdentity_Report.md); 최초 문서 commit `7f7dc7df2c111901cc6e2ba179f65e0cce937890`, 브랜치 `docs/art-renewal`.
- **보호:** 기존 `pathSymbol` 5종 절대 수정0. 외부 `traitIcon` 원본 GUID/meta/PathDefinitions, Unity6000.6.5f1, Scene/Prefab/Save/UserData, 공식 NPC/몬스터/펫/환경, #85 HOLD, main 직접 변경0. **최종 미술 승인 후 별도 Codex 최소 교체**.
- **상태:** `ART_CANDIDATE_5_DELIVERED / FILE_TECH_PASS / ORIGINAL_PIXEL_COMPARE_PENDING / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED`.

## 2026-11-23 / Issue #124 후속 — 청각·지적·지체·마음의 상처 Trait4 신규 오리지널 PNG 납품

- **바울 대표 최신 지시:** 시각 Trait v2 **30px 기획검수 통과** (기존 원화 KEEP, 실제 Unity 적용/대표 최종 게임 교체 승인 아님), 나머지 청각·지적·지체·마음의 상처 Trait 4종 각각 128×128 RGBA 새 미술 후보 제작. 기존 공식 PathSymbol5·경로 정의/GUID/meta·Unity 모두 변경0.
- **신규 PNG4 (128², RGBA, 모든 구석 alpha 0) / SHA256:** 청각 `Hearing_Trait_Original_128_RGBA.png` **`fb429502cf62d063887e196ed878d402f0b575d0658a9e9de864440cfeb949bb`**, 지적 `Intellectual_Trait_Original_128_RGBA.png` **`9bbc023310f8210d6f7d7e17e2e089edb7e0352f4065dd76a2732b148106bb71`**, 지체 `Mobility_Trait_Original_128_RGBA.png` **`740f5c832799a471c6d83ede60b1b094756d7d5456d6a19e85cf930acec9709e`**, 마음 `EmotionalScar_Trait_Original_128_RGBA.png` **`9a4801e883eee89305c6835bce3038da9992832b6a44aa74e644cf23204285c5`**. 소리·사고 결절·이동 궤적·봉합/회복 중심 모티프를 시각 v2의 냉청색/흰색/네이비·방향점 스타일과 연결.
- **실제 픽셀 128/40/30 비교판:** `Review/Trait4_vs_Vision_v2_128_40_30_Comparison.png` 승인 방향 Vision v2 SHA256 `6b4fcdc9897d712b2490dc14dbe8ea59abc30876738aa2f7443e5effc55aacb1` 원본 vs 신규4 시각 동일크기. `Review/Trait4_40_30_DarkLight_Readability.png` 밝은/어두운 UI 모의 슬롯. 생성 AI 2×2 원본은 RGB 체커 무늬 인쇄였으므로 진짜 투명 알파로 분리한 후보만 제공. **원본 PathSymbol 5 PNG 실물과 직접 1:1 픽셀 비교 및 실제 Unity GameView는 미검증**.
- **검증 PASS/납품:** 128 RGBA4·알파·마진·고유 중심 문양 검수, 40/30 실축소 및 보드, 전체 ZIP `/mnt/data/LIMITLESS_Issue124_Trait4_OriginalArt_20261123.zip` **1,176,825 bytes SHA256 `0fa4db686a5886af004bddb0f4df15ed4557be8335019bef5a187c9e125de1c0`**, **23파일 ZIP CRC PASS / Manifest payload21/21 SHA256·bytes PASS**. PNG4 전용 ZIP `/mnt/data/LIMITLESS_Issue124_Trait4_128PNG_ONLY_20261123.zip` 85,152 bytes SHA `ed3772372fbcb49cff6866ed85723691b69fcadb9b23210d86f5e37e319a7789` CRC PASS. Library `/LIMITLESS_Art_Delivery/Issue124_Trait4_OriginalIcons_20261123/`에 ZIP2/PNG4/보드2 총8파일 실제 저장 PASS.
- **정식 보고:** [`Renewal_20261123_Issue124_TraitFour_OriginalIcons_ArtPilot.md`](../../Renewal_20261123_Issue124_TraitFour_OriginalIcons_ArtPilot.md), `docs/art-renewal` commit **`5634c13d15596325a24eae3ee9e1cf8f7f6f4fda`**. `FILE_TECH_PASS / USER_ART_APPROVAL_PENDING_4 / PATHSYMBOL_PIXEL_COMPARISON_NOT_VERIFIED / NOT_UNITY_APPLIED`. 기존 외부 Game-icons.net 청각 Skoll/지적·마음 Delapouite/지체 Lorc CC BY 3.0 표기 유지; 전리품 3종/GrassSlimeGel 파일럿 별도 승인 상태 유지. 사용자 PC F:\Downloads 직접 복사/Unity 적용0.
- **보호:** Unity6000.6.5f1 / #85 HOLD, 승인 Vision v2, 모든 공식 PathSymbol5, 기존 NPC·몬스터·펫·환경·물약·BG·아이템·Quest·Scene/Prefab/GUID/meta/Save/UserData/Discord/main 변경0. 차기 실제 게임 교체는 대표 미술 승인 후 Codex의 별도 최소 DeltaQA만. `main` 직접 Commit/Push/Merge0.

## 2026-11-23 / Issue #124 후속 — 시각 Trait v2 최소 대비 보완·GrassSlimeGel 독립 아이콘1종 납품 (최신)

- **이번 대표 직접 발주**: 최신 #124 Codex 비교 및 11/23 기획 최신 후속 접수. Vision v1 40px PASS, 30px 청색 동심원 약함, 24/26px 표적 우세 → v1 **원본 그대로 보존**하고 색·형상/투명도 **국소 보완** v2 후보 제작. 별도 신규 오리지널 GrassSlimeGel 128px PNG1 제작. 나머지 길 Trait4 및 전리품3 미제작.
- **Vision v2 실물:** `VisionTrait_v2_128_RGBA.png` 128×128 투명 PNG SHA256 **`6b4fcdc9897d712b2490dc14dbe8ea59abc30876738aa2f7443e5effc55aacb1`**; `VisionTrait_v2_Master512_RGBA.png` SHA256 **`c86d5ab634d2a9bab855222335f2583275975ab070454a568cb53104915a4072`**. 정확한 v1 512 SHA `9a903a53dacc8190e35c2ae77cd034f4c92fef00c93a9e933639fc81cf024232` 확인 후 화소기반 대비 보완, 기존 원화의 눈·4방 구조 및 색감 유지. 512/128/40/30/26/24 v1-v2 직접 크기판과 512 변경픽셀 위치 Delta overlay 포함, 기존 v1 바이트 불변. 변경픽셀20.451%(많은 픽셀은 국소·저강도 투명도/음영 변화), 전면 재작화0. 30/26/24 원래 문제에 대한 **오프라인 후보**, 실제 Unity 30px GameView PASS 아님.
- **GrassSlimeGel 신규 독립:** `GrassSlimeGel_Original_128_RGBA.png` 128×128 투명 SHA256 **`ca06a5384883e0c848c4a2e893f5f524ee0d81ef22a0420425f3c0c58a902a55`**; 512 마스터 SHA **`7d838c7005837e60178bbcdcaf5265fa309b67c88c78d6a25bb75dc6ce3e4816`**; 별도 원천 SVG 포함. **128/40/30 크기 + ItemDefinition 기존 iconTint=(.55,1,.38,1) 적용 미리보기**로 가독성 확인; 실제 Unity 인벤토리 아님. GrassSlimeGel.asset `itemId: material_grass_slime_gel` 외부 dripping-goo GUID `40b87c1443b1efa4f82e58cbfd197337`는 ItemDefinition·MonsterDefinition Loot·InventoryPresenter로 실참조 확인, 기존 GUID/원본은 변경0.
- **대조 검증 한계**: Codex 공식 Vision Symbol/외부 eye-target 실제 비교 **이전 댓글 결과 재사용**, 로컬 미Push 실제 비교 PNG는 이번 환경에서 미보유. dripping-goo 원본 바이너리와 Ch2/3 공식 잡템 PNG는 이번 실행환경에 미보유이므로 **기존 이미지 화소/동배율 스타일 PASS 주장 불가**. 신규 PNG/자체 기획 원천 외 제3자 아이콘 이미지는 납품에 포함하지 않음. 시각/Ch2·3 스타일 최종 판정은 대표 미술 및 Codex 로컬 QA 대기.
- **납품 ZIP** `/mnt/data/LIMITLESS_Issue124_VisionTrait_v2_GrassSlimeGel_Pilot_20261123.zip` **893138 bytes**, SHA256 **`9940b54a3fa4828d745470a580be4a952c5e0b3ab5431ddc4f322fa3a5560bff`**, **23 files CRC PASS / Manifest payload21/21 SHA256+bytes PASS**. PNG 2장만 ZIP `LIMITLESS_Issue124_2PNG_GameCandidates_20261123.zip` SHA256 **`8af188413faa53418ffe1bf073fda2d0e2891d6db0efd3482367eb9868a255d8`**, CRC PASS. ChatGPT Library `/LIMITLESS_Art_Delivery/Issue124_VisionTrait_v2_GrassSlimeGel_20261123/`에 ZIP2·PNG2·비교판3 **7파일 업로드 성공**. 사용자 F: 자동 복사 없음.
- **[정식 보고](../../Renewal_20261123_Issue124_VisionTrait_v2_GrassSlimeGel_Pilot_Delivery.md)**, `docs/art-renewal` commit **`d8b6d773541ed6289ec34ec808c5d055dfdd6084`**. `FILE_TECH_PASS / OFFLINE_READABILITY_REVIEW_READY / USER_ART_APPROVAL_REQUIRED_BOTH / NOT_UNITY_APPLIED / GAMEVIEW_NOT_VERIFIED`. 대표 승인 후에만 Codex가 새 Sprite GUID 생성(구 원본 GUID/meta는 KEEP), 정확히 VisionPath.traitIcon과 GrassSlimeGel.icon 두 개만 별도 권한으로 최소 적용/PPU/Pivot/Tint/GameView 테스트.
- **보호:** Unity **6000.6.5f1**, #85 HOLD, 기존 공식 PathSymbol5, v1/외부 GameIcons 원본, Ch2/3 승인 아이콘·NPC/몬스터/펫/환경·물약/BG, Scene/Prefab/PathDefinition/ItemDefinition/기존 GUID/meta/Save/UserData/Discord/main **변경0**. main 직접 commit/Push/Merge0.

## 2026-11-23 / Issue #124 후속 — 길 특성5 대조·시각 신규 파일럿1종 납품

- **대표 후속 발주:** Game-icons.net 직접 실참조9개 가운데 Path trait5 아이콘 교체 준비, 기존 공식 Path Symbol5와 전리품4 대조. 새 원화는 **시각 trait 1종만** 제작. [정식 보고서](../../Renewal_20261123_Issue124_PathTrait5_VisionPilot_Delivery.md) `docs/art-renewal` commit **`12295e303459f8f96750e28319ad801326c7bad0`**.
- 11/19 복구 commit `f64082914e114096b6b9393263e7a36f7d829a55`의 PathDefinitions 5개 실물 텍스트에서 프로젝트 독자 `pathSymbol` 5 GUID와 외부 `traitIcon` 5 GUID가 **서로 다름**을 확인. 공식 문장 전체 **재사용/수정 금지 KEEP**. 시각 trait eye-target(Delapouite `c94e7ffd...`), 청각 sound-waves(Skoll `e54a40b3...`), 지적 mesh-network(Delapouite `b5ddb75c...`), 지체 cog(Lorc `765c9dee...`), 마음 heart-shield(Delapouite `ecc84d2d...`) 모두 기존 참조 유지. 신작 후보 시각 외4종 미제작.
- **실제 신규 파일:** 시각 512×512 RGBA PNG `VisionTrait_Original_Pilot_512_RGBA.png` SHA256 **`9a903a53dacc8190e35c2ae77cd034f4c92fef00c93a9e933639fc81cf024232`**; 128×128 RGBA `VisionTrait_Original_Pilot_128_RGBA.png` SHA256 **`080cb11af9ccd93325a1aaed9c9e63df4bcc64d2ce93dace3434143f873e283a`**; 40px 실제 축소 1장. 기존 외부 PNG/Path Symbol 합성·직접 수정0. 40px UX 미술 검토 대기.
- **비교/계획:** `Path5_GUID_Comparison_Board.png` SHA **`cdea9d133d29e6e2c80b40f62a00a1f4dd21f73845e5980547df5cbe65724c43`** (5종 실사용 GUID·역할 및 시각 신규 후보 텍스트+실물, **기존 5+5 PNG 원본 실물 미포함**), 시각 신규 512/128/40 실제 축소판 SHA **`715a44b476286a7881785b6dd85110fabb4f95f2cb4f97ba6bc6a860f5e31c1f`**. **`GUID_REFERENCE_COMPARE_COMPLETE / EXISTING_PNG_PIXEL_COMPARE_NOT_VERIFIED`**. 기존 외부 원화·공식 Path Symbol의 픽셀 자체 대비는 Codex 로컬 읽기 전용 후속, 합격 주장 금지.
- 전리품 외부4: GrassSlimeGel=dripping-goo `40b87c14...`, VenomBeeStinger=wasp-sting `73b52f1f...`, ForestSpiderSilk=spider-web `fa189694...`, VenomSnakeScale=dorsal-scales `aeb1ca89...`; 기존 ItemDefinition 직접 GUID 확인·변경0, 신규 전리품 PNG0. Path5 이후 발주. Game-icons.net CC BY 3.0 기존 표기 유지.
- **납품 ZIP:** `/mnt/data/LIMITLESS_Issue124_Trait5_VisionPilot_20261123.zip`, 512911bytes, SHA256 **`f8d0d09986131cf68d19d72a2b6546fe4324583758777e06a2c80b53d11e3a9c`**, 10파일 ZIP CRC PASS / Manifest payload8/8 HASH/BYTES PASS. Docs/Path_Trait5_Replacement_Plan.md, SourceDeclaration, QA, SHA256SUMS 포함. 사용자 F: 자동 복사/Unity 적용0.
- **게이트:** `ART_PILOT_1_READY / TECH_FILE_PASS / GUID_COMPARISON_ONLY / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED`. 실제 Unity6000.6.5f1/Issue85 HOLD/PathDefinition·ItemDefinition/GUID/meta/기존 승인 NPC·몬스터·펫/Save/UserData/Discord/main 변경0. 이후 대표 승인과 실제 기존 PNG 원화 비교를 거쳐 1개씩 진행, main 직접 Commit/Push/Merge0.

## 2026-11-23 / Issue #124 — Ch1·2 잔여 실사용 비고유 전투 VFX·아이콘 집중 감사 (최신)

- **정식 보고:** [`Renewal_20261123_Issue124_ActiveThirdParty_VFX_Icon_Audit.md`](../../Renewal_20261123_Issue124_ActiveThirdParty_VFX_Icon_Audit.md), `docs/art-renewal` commit **`2f0f6c747299217b3a2967e9d5d7af87bdb9fff3`**. 2026-11-23 #124 최신 지시, #57 기존 54행 정적 감사 재활용. 11/19 복구 ref **`f64082914e114096b6b9393263e7a36f7d829a55`** 트리 7,502 blob / truncated=false 기준. **사용자 최신 로컬·실제 Unity GameView 아님**.
- **정적 실참조 증거 중대 정정:** 이전 #57에서 `GameIconsNet` 전체 Path10+Material4 “실사용 미확인” 처리했던 범위 중 **White Path trait icon 5 + Material 4 = 정확히 9 PNG가 원격 복구본에서 직접 GUID로 직렬화되어 있음**. PathDefinitions/01~05의 traitIcon 5개 → PathSelectionController 상세/카드 Image, ItemDefinitions/GrassSlimeGel·VenomBeeStinger·ForestSpiderSilk·VenomSnakeScale의 icon4 → MonsterDefinitions/01~04 loot 및 InventoryPresenter item.Icon 연결 확인. 원본 디렉터리만 있는 게 아닌 `ACTIVE_SERIALIZED_GUID_AND_UI_CODE_MAPPED`; GameView 실제 노출은 `NOT_VERIFIED`. Path/Black 5는 이 좁은 PathDefinitions 참조에는 불포함; 전역 미사용 확정 아님. 기존 프로젝트 고유 길 문장 `pathSymbol` 5 유지.
- **권리:** 위 9종 Game-icons.net 개별 제작자는 Material4 Lorc; trait eye-target/mesh-network/heart-shield Delapouite, cog Lorc, sound-waves Skoll. 전부 **CC BY 3.0 상용 사용 허용·저작자 표시 필요** (패키지 license.txt 및 제작자 웹페이지 확인). 저작자 표시/라이선스 출처 정리 P1, 원본/크레딧 무단 삭제 금지.
- **상위3군:** ① Game-icons.net **9종 직접 GUID 아이콘** (P1, 난이도 중간) ② PVFX `BattleSkillEffects/SpectralBloom` 정화 (CC0, `BattleCleanseVisuals` 96×96/5열/16장/20FPS, release7/버튼peak5, 난이도 중간) ③ Kenney BattleIcons **14+7=21PNG** (`BattleUiIconCatalog` Resources 매핑, 기본 전투 버튼 코드 직접 연결, CC0, 교체 난이도 중~높음). 모두 실제 play/render는 미검증이며 기술 참조 단계 구별.
- **보관 vs 사용:** `Art/Effects/ThirdParty/PVFX_Foundry_0.3.0` 원본 보관, `_Project/Resources/BattleSkillEffects`가 별도 런타임 복사본. PVFX WarmExplosion/SolarShrapnelCharge/ElectricImpact/ArcaneParry/EarthRupture/FrostNova/RadiantHeal 후순위; ThirdParty Kenney RPGBase/Schwarnhild/Xariami 실사용 미증명, Xariami 권리미확인 HOLD. 완료 #96 HP/MP, #91 BG, 승인 NPC/몬스터/펫/불씨망령 재제작·재감사0.
- **파일럿 게이트:** `PILOT_NOT_PRODUCED`. #124의 VFX 1개 제작 조건 중 `SpectralBloom` 정적 기술 사양은 확인됐으나 **현재 제품 GameView 기준 시각적 교체 필요성/이미 승인된 대체본 부재 최종 확인이 안 됨**. 새 PNG를 추측 생성하거나 Unity에 적용하지 않음. Codex 읽기 전용 좁은 정화 효과 GameView 캡처(peak5/release7) 및 승인 후보 여부 확인 후 실제 필요하면 1개 파일럿 별도 발주.
- **안전:** `STATIC_REFERENCE_AUDIT_COMPLETE / GAMEVIEW_NOT_VERIFIED / 3_PRIORITY_GROUPS_IDENTIFIED / REPLACEMENT_USER_APPROVAL_REQUIRED / NOT_UNITY_APPLIED`. Unity **6000.6.5f1**, Issue #85 HOLD, Scene/Prefab/GUID/meta/Resources/ThirdParty 원본/전투 기능/Save/UserData/Discord/main 변경0. 11/19 기존 Unity PASS 숫자를 이번 새 검증으로 재기록 금지. `docs/art-renewal` 문서화만, main 직접 Commit/Push/Merge0.

## 2026-11-19 / Issue #120 — 승인 Idle4 보존 및 Attack4 국소 보완 납품

- 대표 Idle4 최종 미술 승인: 전체 승인 Idle 시트 SHA256 `7b26e90652f9916faf5712647a2bf23c91a1ca2ea8bc266ca273a1de1dd58e70`. 기존 원본/승인 시트 파일 해시 불변. 이번 후보는 Attack04–07만 변경; 승인 Idle4 및 Hit/Defeat8 픽셀 차이0.
- 신규 `Ember_Wraith_Sprite_Sheet_Idle4_Attack4_Candidate.png` SHA256 `d25afb4cc932fd333f67854a28821bf239afa43c36ed937f479793e03285197a`, 1256² RGBA/314² 4×4, 8FPS. 기존 Attack 포즈 기반의 연기 국소 흐름, 기존 큰 화염 호 광량 일부 감소, 신규 시안에서 분리한 불꽃 효과만 05·06에 합성(응축/우향 방출), 재·불씨. 핵/후드 보호 영역·셀 경계4px RGBA 변화0. 전체 원화 회전/재생성 시트 통째 교체0.
- 실제 비교 GIF SHA256 `a61461ee9f31834b71f271349ca8804437accf8bc497598d5a5dc5a9321e146f`, 4프레임/500ms. 314/128/40 비교판, 원본/신규 Attack strip. ZIP `Limitless_EmberWraith_Issue120_Attack4.zip` 5481648 bytes SHA256 `bd5fefaa815361ae0d76e397fecaeb5e312a8d70ee85347e2de3179f76c56b69`, CRC10/10, Manifest8/8, SUMS9/9 PASS. 기존 큰 불꽃 호 일부 남음, 40px 세부 재 판독 제한. 기존 시트 경계 잔여 알파 보존, Unity 미검증.
- [제작 보고서](../../Renewal_20261119_Issue120_EmberWraith_Attack4_LocalEffects_Pilot.md), docs/art-renewal commit `050d54a0d946c850f45af49090592067047c26ba`. FILE_TECH_PASS / IDLE_USER_ART_APPROVED / ATTACK_ART_REVIEW_PENDING / HIT_DEFEAT_REVIEW_DEFERRED / NOT_UNITY_APPLIED. 기존 전투/타이밍/드롭/펫 불가/GUID/meta/Unity6000.6.5f1/#85 HOLD/Save/UserData/Discord/main 보호.

## 2026-11-19 / Issue #120 — 불씨망령 기존 원화 기반 Idle4 순환 보완 납품

- **NPC 리뉴얼 종료**: 대표 최종 종료 및 #111 50PASS/0FAIL/오류0, 기존 승인 공용 NPC8 유지. #113/#117, 아르벨 임시 주민 및 #119 로컬 적용 보고 확인. 불씨망령 기존 HOLD는 미술 검토/Idle 발주 범위에서만 해제.
- **원본 실물 확보**: Library Ember_Wraith_Sprite_Sheet(1).png의 raw bytes Git blob SHA1 `56d00511dea6f0bace2276199f32974b8b8680ad` = 복구본 ba59838b의 GitHub 원본 SHA. 원본 SHA256 `e6dfe61da6d754f615aaeff7f10719cc336b46d0ff7f5c09249545fd10c25655` 전후 동일. 1256×1256 RGBA 4×4/314px, Idle4/8FPS, PPU314, 슬라이스 하단 중앙 pivot, GUID 4828f7482c83eb949abd1f3017c227b3. 최신 로컬 직접 접근/Unity 실행 없음.
- **후보**: `Ember_Wraith_Sprite_Sheet_Idle4_Candidate.png` SHA256 `7b26e90652f9916faf5712647a2bf23c91a1ca2ea8bc266ca273a1de1dd58e70`. 기존 smoke 국소 이동, 테이퍼 흐름 및 불씨/재 공전. 전체 회전0/새 원화 제작0/프레임 확대0. Idle 얼굴·핵 보호 마스크 frame당10729px RGBA 변화0, 셀 경계 alpha 변화0, 나머지 Attack/Hit/Defeat 12셀 RGBA 변화0. 외곽 연기 alpha 일부 의도적 변경. 기존 중심/실루엣을 유지해 회전은 국소적, 40px 작은 재 판독 제한. Blizzard v2 비교 GIF는 방향 참고, 최종 승인 아님.
- **납품**: `Limitless_EmberWraith_Issue120_Idle4.zip` 5848242 bytes, SHA256 `0c5356d6e807f79c0fde9b1763715e89c2d03c4443ee57a100b81b2f376b9a37`, CRC12/12, Manifest10/10, SUMS11/11 PASS. 원본/후보 비교 GIF SHA256 `e52e9e802481a09b0d152e6f8cdcf5d19866132ca7f16c68299cd590897048c3`, 재디코드 4프레임/120·130·120·130ms, 314/128/40 실제 비교판 포함. Windows 자동 복사 및 Unity 적용 없음.
- [제작 보고서](../../Renewal_20261119_Issue120_EmberWraith_Idle4_LocalRotation_Pilot.md) docs/art-renewal commit `ff5c4a999e6313df12140d4373178e626dd92504`. **FILE_TECH_PASS / IDLE_ART_REVIEW_PENDING / NOT_UNITY_APPLIED / ATTACK_REVIEW_DEFERRED**. Idle 승인 이후 Attack 보완 여부 결정, 기존 전투 및 몬스터 정의/GUID/meta/Save/UserData/Discord 보호. Unity6000.6.5f1, #85 HOLD 유지, main 직접 commit/Push/Merge0.

## 2026-11-19 / Issue #119 — 아르벨 포털 관리인 독립 정지 원화 납품

- 기존 arbel-portal-keeper (-7,-3), Resident, “연결 기능은 아직 준비 중입니다.”, 승인 OGA20 공유. 복구본 ba59838b 및 북부 거점 서비스 기획/#45/#56 확인. 북부 포털 OFF 유지; 신규 기능/배치/대사/ID 확정0. 전용 승인 원화 확인 범위 내 미발견. 기존 전용 이슈 미발견으로 #119 신규 개설.
- 신규 `Arbel_PortalKeeper.png` 512×512 투명 RGBA 정지1포즈, 140331 bytes, SHA256 `31c063f5a6d80491d74cd8207b670e8340cd624c21f0af200d8911171ce1b4cf`, alpha>8 bbox(149,57,361,469), 외곽 접촉0. 최종 자주색 망토·모자·옆땋은 머리·지도/원형 표장 시안만 납품. 은행/장비/관리/경비와 차별, 펫 분양 담당과 얼굴·환영 손짓/소품 모티프 유사성 잔존하여 미술 검토 필요.
- 실제 NPC8종 512/128/40 비교판 SHA256 `6dd2edabe93a6cec569e4a0da5ea523c69e3be10854b7f2d42f3e50f5556d99b`. 북부 공식 NPC 원본 미확보, 직접 비교 미검증. 전체 ZIP `Limitless_PortalKeeper.zip` 1215647 bytes SHA256 `4cab4373d0b8d2a1efddb0b38230aa459a5848d8149ef4d1a34233a8ab6f14cd`, CRC9/9/Manifest7/7/SUMS8/8 PASS. PNG 전용 ZIP `PortalKeeper_PNG.zip` 139766 bytes SHA256 `aa720ef47900f0e99e767949bcbb90622355d550d55227608a8cf8623ee2928c` CRC PASS.
- [제작 보고](../../Renewal_20261119_Issue119_Arbel_PortalKeeper_StillArt_Pilot.md), docs/art-renewal commit `b0bfc47cc7267353a7b3677dcf407df62d163e7a`. FILE_TECH_PASS / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. 기존 승인 원화·임시 주민 후보·펫2 미적용·Scene·Save/UserData·Discord 보호. 새 기능·초상화·애니메이션·Unity 적용0. Unity6000.6.5f1/#85 HOLD/불씨망령 HOLD 유지, main 직접 commit/Push/Merge0.

## 2026-11-19 / 아르벨 임시 주민 교체용 독립 정지 원화 납품 (#111)

- 대표 지시: 단색 임시 주민 1명만 독립 외형 제작. #111 실제 감사 기준 Arbel (1.5,-1.5) Scene VillageNpc, VillageNpcPlaceholder GUID4c4988789a0e2a049b860bfa288d71bc, StableID/Role 없음, 일반 인사대사. 별도 arbel-resident-west 아님. 기존 실제 감사 보고를 확인했으며 이번 PC 화면 직접 재실행0. 기존 독립 승인 원화는 확인 범위에서 미발견.
- 신규 `Arbel_PlaceholderResident.png` 512×512 투명 RGBA 정지1포즈, 124405bytes SHA256 `9f2a425f7ab40cb106b13cf812c43b2e2ecf5dcf48ddd79b84f1d8ef0d28822c`, alpha>8 bbox(174,58,337,470), 외곽접촉0. 적갈색 곱슬머리·적자색 생활 튜닉·크림색 바지·작은 물병. 신상·새 직업/퀘스트/ID 확정0. 기존 서비스NPC와 구별, 기존 평면 원화 대비 세밀한 명암 미술 검토 필요.
- 실제 OGA16/17·승인 펫 분양/관리·레온·OGA11·신규 실물 512/128/40 비교판 SHA256 `03dd0fe56cf067bcfbb967984a206c31e8c1f5e550f64e6c4b55864b139e300e`, 참조 원본 SHA 불변. ZIP `Limitless_Arbel_Resident.zip`, 1050091bytes, SHA256 `968f8f6ca8ba4dc0c5b59b162e333a2d0ea7075f88c45391008f86fc3ee95143`, 9파일 CRC PASS, Manifest7/7 SUMS8/8 PASS. PNG 전용 ZIP `Arbel_Resident_PNG.zip`, 123716bytes SHA256 `c7cecdd7bb2351baf72e681f0e468e6735541b32d0bf4da8168927fa7e607c40`, CRC PASS.
- [정식 보고서](../../Renewal_20261119_Arbel_PlaceholderResident_StillArt_Pilot.md), docs/art-renewal commit `9031e83cabf30c393d03c4e2b7303c1e349dbdda`. FILE_TECH_PASS / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. 기존 승인17 원화, 펫2 미적용, 독립 후보9 보호. 후속 별도 승인 시 Codex 최소 적용 검증. 불씨망령 HOLD, Unity6000.6.5f1, #85 HOLD, Save/UserData/Discord/Scene/main 보호. 초상화·애니메이션·Unity·main 직접 commit/Push/Merge0.

## 2026-11-19 / 펫 관리 담당 최종 승인 · Chapter1·2 NPC 잔여 목록 · 불씨망령 HOLD

- **대표 최종 승인:** #117 펫 관리 담당 원화 SHA256 `62a771d90ccf27bc9754779c900178d22740dee041b66b1ec74172b00df285b9` BYTE_KEEP. #113 분양 담당 승인 유지. 두 전용 원화 모두 기술PASS/미술 승인/Unity 미적용. 기존 미술 승인 대기 기록은 최신 결정으로 대체. 재작화 금지.
- **잔여 조사:** [정식 보고](../../Renewal_20261119_Ch1_Ch2_NPC_Remaining_Inventory.md) commit `e59b4bbf6b9cbc311e1d470e1c0194a0408bc8ad`. 11/17 EOD #114의 복구본 `ba59838bf923832362f3b1fccf4897864cc678fa` 카탈로그/실제 파일 경로와 개별 Codex 보고 및 최신 기획 대조. 시작마을12+Main04/07 여행자2+레온1=승인·로컬 적용15종, 신규 펫2=승인 후 적용 대기. #111 3지역×2진행조건 NPC56기록 legacy 외부 렌더0, 전 게임 전수검증 아님.
- **독립 원화 후보9(기존 승인 공유 외형, 추가 제작 결정 필요):** Ch1 Field_03 지하묘지 입구 보급상인/파티안내인/치유사/감시인 4종, Ch2 아르벨 잡화상인/치유사/파티안내인/서쪽정보주민/포털관리인 5종. 구체 stable ID 및 공유 경로는 정식 보고. 새 제작 의무 확정0, 기존 공유 원화는 적법한 오리지널 사용으로 구분. Arbel (1.5,-1.5) 단색 임시 주민1은 역할/StableID 없음, 제작·삭제·정식화 별도 결정 전 보호.
- **불씨망령 HOLD_UNTIL_NPC_RENEWAL_COMPLETE**. NPC 완료 범위 확정 및 실제 적용/잔여 감사 이후 별도 발주. 이번 신규 그림·Unity 변경0, Unity6000.6.5f1/Issue85 HOLD/Save/UserData/Discord/main 보호. 기존 승인 원화 수정 또는 대규모 QA 반복 금지. 원격 main 직접 commit/Push/Merge0.

## 2026-11-19 / Issue #117 — 아르벨 펫 관리 담당 독립 정지 원화 납품 (현재 최신)

- #117 기준 #113 펫 분양 담당 미술 승인, 게임 미적용. 승인 PNG SHA256 `d64c342bd4bd8953bafce1feb8949d3cb5ce1a4b67ecf88cda3a6757beb4e47d` 보존 확인. 관리 담당은 OGA16_Bank 공유. 담당 인계·접근 가능한 Library 및 Issue에서 전용 승인 원화 미발견(전체 로컬/브랜치 전수조사 아님).
- 신규 관리 담당 `Arbel_PetManagement.png` 512×512 RGBA 투명 정지1포즈, 148207 bytes, SHA256 `62a771d90ccf27bc9754779c900178d22740dee041b66b1ec74172b00df285b9`, alpha>8 bbox(152,56,361,469), 외곽 알파 접촉0. 짧은 회색빛 머리·수염·황토 조끼·청회색 실용복·빗/관리 가방으로 분양 담당 및 은행과 차별. 기존 평면 화풍보다 세밀한 명암, 레온과 일부 모티프 유사성은 미술 검토 필요.
- 실물 OGA17/16·승인 분양 담당·레온 최근 납품본·신규 512/128/40px 오프라인 비교판 SHA256 `03e39bdcec5da64fd550199d3ed8b7c0fb0eefccb8d2ad2ae619aa0981b806cf`. 참조 원본 바이트 불변.
- 전체 ZIP `Limitless_PetManagement_117.zip` 807823 bytes SHA256 `72b7d5312097ad0599916f92f656cdfbe896742bfb9c07468c5adf97b448cf8d`, 9파일 CRC PASS/Manifest7/7/SUMS8/8 PASS. PNG 전용 ZIP `PetManagement_117_PNG.zip` 147204 bytes SHA256 `ccd1845a320e313a2cbcaa92c82e77da2e71fb3fd4b2bea3a3bfaeb3bcde42d4` CRC PASS. Library `/LIMITLESS_Art_Delivery/Issue117_Arbel_PetManagement_20261119/` PNG·ZIP2·비교판4파일 저장 완료.
- [제작 보고서](../../Renewal_20261119_Issue117_Arbel_PetManagement_StillArt_Pilot.md), docs/art-renewal commit `9ef7cfd1b00a2ae834b9b580eb3c154e48210856`. FILE_TECH_PASS / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. 기존 승인 NPC·Placeholder·Unity6000.6.5f1·Issue85 HOLD·Save/UserData·Discord 보호. 새 이름/서사/기능/동물/초상화/애니메이션/Unity/Codex 적용0. main 직접 commit/Push/Merge0. 승인 후 PPU/Pivot·실제 월드 배치·관리 fallback 범위 별도 QA.

## 2026-11-17 / Issue #113 — 아르벨 펫 분양 담당 독립 정지 원화 납품 (현재 최신)

- **현재 매핑 확인:** arbel-pet-adoption → OGA17_EquipmentShop, arbel-pet-management → OGA16_Bank. [#113](https://github.com/HappyPaul812/Project-Limitless/issues/113), 최신 인계 및 접근 가능한 Library에서 분양 담당 독립 기승인 원화 미발견. Windows 및 모든 브랜치 전수검사 아님.
- **신규 실제 원화:** `Arbel_PetAdoption.png` 512×512 투명 RGBA 정지 1포즈, 134346 bytes, SHA256 `d64c342bd4bd8953bafce1feb8949d3cb5ce1a4b67ecf88cda3a6757beb4e47d`, alpha>8 bbox (155,59,357,471), 외곽 알파 접촉0. 최초 AI 시안에서 고립 외부 알파 제거·비율 유지 축소·접지 정렬. 올리브/크림 실용복, 묶은 머리·천 리본, 친근한 표정·환영 손짓, 돌봄 주머니/빗/줄고리. OGA17 공구/고글, OGA16 장부/안경과 구별. 별도 동물, 신상·서사 추가0.
- **실물 비교판:** OGA17/OGA16/OGA03 및 최근 레온 후보와 신규 원화 512/128/40px 오프라인 직접 비교, SHA256 `8e7c89198f096844131c1558282ab216f7ce63a9afa26e1ccc189c1ae860b53a`. 기존 원본 불변, 기존 평면 화풍보다 세밀한 명암 및 소품 수는 미술 검토 필요. 레온 승인은 본 작업에서 확정하지 않음.
- **검수 ZIP:** `/mnt/data/Limitless_PetAdoption_113.zip` 722753 bytes / SHA256 `b99c853fb4c92f8f8f1a7b6ef10c6c0b83a18d2759f565b5387e20d309bdc307` / 9 entries CRC PASS, Manifest7/7, SUMS8/8 PASS. PNG 전용 `/mnt/data/PetAdoption_113_PNG.zip` 133365 bytes / SHA256 `55be5daee8f224391878e5f404e9f8b11030b6c495405d059654a72dcb2175a1` / CRC PASS. 사용자 F: 자동 복사 아님.
- **정식 보고:** [Renewal_20261117_Issue113_Arbel_PetAdoption_StillArt_Pilot.md](../../Renewal_20261117_Issue113_Arbel_PetAdoption_StillArt_Pilot.md), `docs/art-renewal` commit `3357555aea9adb64820cb0e365b402e2333aed8a`. **FILE_TECH_PASS / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED**.
- 기존 승인 NPC/레온/Main04/07 및 Unity6000.6.5f1/Issue85 HOLD/Save/UserData/Discord·기존 역할 및 Placeholder 보호. 초상화·애니메이션·Unity/Codex 적용0, main 직접 commit/Push/Merge0. 승인 후 별도 Codex 최소 QA에서 arbel-pet-adoption과 후속 서비스 fallback 범위, 실제 크기·PPU·접지·라벨 확인.

## 2026-11-17 / Issue #109 — Main13 레온 정지 원화 납품 / Main07 최종 미술 승인 (현재 최신)

- **대표 확정:** Main07 숲길 부상자 미술 최종 승인, SHA256 `90c727b95bee6b2586333d44ebb05b8077664a7e5877084cbbe4a1010676b432` BYTE_KEEP. 실제 Unity 적용은 이번 작업에서 검증하지 않음.
- **Main13 레온:** [Issue #109](https://github.com/HappyPaul812/Project-Limitless/issues/109), Main12~14 스토리 정본, 원격 main NPC 외형 카탈로그 확인. `arbel-leon`은 현재 OGA09 시작마을 주민대표 Sprite 공유. main 재귀 트리 7600개(truncated=false), 담당 인계·Library에서 레온 전용 승인 원화/공식 초상화 발견되지 않아 후보 **1명만** 제작. 사용자 로컬 및 다른 브랜치 전수 조사 아님.
- **원화:** `Main13_Leon.png`, 512×512 투명 RGBA 정지 1포즈, 155385 bytes, SHA256 `ff7cfd081e7727a7ab228bae0a5ece879727b98594514c932d4a616396bc8fdc`, alpha>8 bbox(158,57,354,469), 외곽 접촉0. 묶은 머리·수염·적갈색 어깨천·청록 실용복·가죽 허리 주머니. OGA09 은회색 머리·푸른 옷·지팡이와 구별, 부상/신상/퀘스트 설정 추가 없음. 공식 레온 초상화 미발견으로 일치 여부 미검증, 기존 평면 화풍 대비 신규 명암이 세밀하여 사용자 미술 검토 필요.
- **실제 비교판:** `Main13_Leon_Comparison.png` SHA256 `f9019d550ee702121356e343d84dad0a6ce1cbb7864d801b9083f037cba55b7c`, OGA09·OGA20 후보·승인 Main07·레온 실물의 512/128/40 비교. 검색 이미지 대용0, 원본 보호. Unity 화면 아님.
- **납품:** `/mnt/data/Limitless_Main13_Leon.zip` 732482 bytes, SHA256 `dfaaf5fe453dadeaa268a24edbdcefafb6a9b0266db4c6e6251131b741d6504a`, 9파일 CRC PASS/Manifest7/7/SUMS8/8 PASS. `/mnt/data/Main13_Leon_PNG.zip` 154865 bytes, SHA256 `8564b42547848f24117da7518b889f703aa8de02811c96577b1ae77ea9d6759d`, PNG1·CRC PASS. Library `/LIMITLESS_Art_Delivery/Issue109_Main13_Leon_20261117/`에 PNG·ZIP2·비교판 총4파일 저장 성공. F: 자동복사 없음.
- **정식 보고:** [Renewal_20261117_Issue109_Main13_Leon_StillArt_Pilot.md](../../Renewal_20261117_Issue109_Main13_Leon_StillArt_Pilot.md), `docs/art-renewal` commit `9dbd604880a1deda66a28e0f0888fa581f70a0bf`. **FILE_TECH_PASS / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED**. 미술 승인 후에만 Codex의 arbel-leon 독립 매핑·PPU/Pivot/실게임 배치 최소 QA 검토. 기존 OGA09 및 NPC·Main04/07·세린 원화 보호. Unity6000.6.5f1·Issue85 HOLD·Save/UserData·Discord 보호. 초상화/애니메이션/Unity 적용·main 직접 Commit/Push/Merge0.

## 2026-11-17 / Issue #108 — Main07 숲길 부상 여행자 정지 원화 납품 / Main04 미술 승인 (현재 최신)

- **바울 대표 결정:** Main04 부상 여행자 최종 미술 승인, `Main04_WoundedTraveler.png` SHA256 `2687c1c62e5bd20e6e0fb16c3428225aa28fc156c80a5c08b6af2350d9e9715d` BYTE_KEEP. 본 작업에서 Main04 Unity 적용 여부는 확정하지 않음.
- **Main07:** [Issue #108](https://github.com/HappyPaul812/Project-Limitless/issues/108), 스토리 공식 Main07 및 `MainQuest07FieldFlow.cs`에서 Field_02 임시 OGA07 참조, 미엘 부상자 돌봄 확인. Main04와 동일인 공식 명시·기승인 Main07 전용 원화는 확인되지 않아 **별도 외형 후보1명만** 제작. 동일 여부·부상 부위·신상 캐논 미확정, Windows F: 전수 미조사.
- **실물** `Main07_WoundedTraveler.png` **512×512 transparent RGBA**, 164593 bytes, SHA256 **`90c727b95bee6b2586333d44ebb05b8077664a7e5877084cbbe4a1010676b432`**. alpha>8 bbox (96,122,414,466), 캔버스 변 접촉0. 회색 앞머리/좁은 눈매/자주색 여행복, 앉아 한 손을 지지·다리 붕대로 Main04 녹색 외투/팔 붕대와 구별. 부상 부위 시각 제안이며 공식 설정 아님.
- **실제 비교:** Main04 승인 PNG·OGA07·OGA11 원본 직접 사용, 512 동일 캔버스/128·40 LANCZOS 실축소. `Main07_Actual_512_128_40_Comparison.png` SHA256 `0bf98062bcac3b044a50ff558df890df902729ac63eb9e696baf681fa0114d25`. 원본 변경0, 무관 이미지 대용0, Unity 미검증.
- **검수 ZIP** `/mnt/data/Limitless_Main07_Traveler.zip` 815952 bytes / SHA256 `b943fb9198f02da7a6df90853457e1bac2b74d916c356b2faab6bac8089db6bd` / 9 files / CRC PASS / Manifest7/7·SUMS8/8 PASS. PNG만 `/mnt/data/Main07_Traveler_PNG.zip` 163802 bytes / SHA256 `64906abbb46200338bb8cf81ea7635c553dfdbf56e4887a64085a25c5da137da` / CRC PASS. Library `/LIMITLESS_Art_Delivery/Issue108_Main07_WoundedTraveler_20261117/` 실제 PNG·ZIP2·비교판 저장 완료.
- **정식 보고:** [Renewal_20261117_Issue108_Main07_WoundedTraveler_StillArt_Pilot.md](../../Renewal_20261117_Issue108_Main07_WoundedTraveler_StillArt_Pilot.md), `docs/art-renewal` commit `bbda25a9143d611ae817a636ddc5641d12609adc`. `FILE_TECH_PASS / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED`. 사용자 승인 후 Codex 최소 참조 교체 및 미엘과 월드배율·Pivot·PPU·접지·UI 검사. 기존 승인 원화·Unity6000.6.5f1·Issue85 HOLD·Save/UserData·Discord 보호, 초상화/애니메이션/Unity 적용0, main 직접 commit/Push/Merge0.

## 2026-11-17 / Issue #107 — Main04 부상 여행자 임포트용 원화 PNG 실물 납품 (현재 최신)

- **바울 대표 명시 요구:** 보여주는 원화가 아닌 **게임에 넣을 수 있는 실제 PNG** 요청. 신규 **`Main04_WoundedTraveler.png`** 512×512 투명 RGBA 정지 1포즈 제작 완료, SHA256 **`2687c1c62e5bd20e6e0fb16c3428225aa28fc156c80a5c08b6af2350d9e9715d`**. 원본 별도 그림에서 비율 유지 축소·투명 정렬: 최종 alpha bbox (106,122,406,470), 정지 앉은 자세, 기준 접지 y470. 캐릭터1인 추가, Main07 미제작.
- **퀘스트 실제 설정:** Main04 「세 사람」 Field_01의 미엘 옆 부상 여행자. 공식 `MainQuest04FieldFlow.CreateWoundedTraveler`은 현재 기승인 `OGA07_Resident01` PNG를 임시 재사용함. 이번 후보는 OGA07과 외형·실루엣·옷을 구분한 단독 PNG이며 **OG A07/미엘/태온 자산 변경0**. 붕대의 위치는 아트 제안이지 정식 부상 부위 확정이 아님.
- **실물 직접 다운로드:** `/mnt/data/Main04_WoundedTraveler.png`; **한 PNG ZIP** `/mnt/data/Main04_Traveler_PNG.zip` **165562 bytes / SHA256 `a72c51245e126313d1e75442adbf42ddfd6f7c21af86d909306179e4732d663e` / CRC PASS**. **전체 검수 ZIP** `/mnt/data/Limitless_Main04_Traveler.zip` **650099 bytes / SHA256 `286fe97b6f68f44f45d22a6a4940b9e5b84fc09d8b53d7d9333211e3bc4311a3` / 9파일/CRC PASS**. 128/40 실물 축소2, 실제 OGA07/OGA11 vs 여행자512/128/40 비교판 `Main04_Actual_512_128_40_Comparison.png` SHA `75155f718905fd7dc16a9441bb0e90d49f08a835dbf5aa42295657d258e03bd7`, SourceDeclaration/Manifest/SUMS/QA 포함.
- **라이브러리:** `/LIMITLESS_Art_Delivery/Issue107_Main04_WoundedTraveler_20261117/`에 실제 PNG·ZIP2·비교판1 총4파일 업로드 성공. Windows F: 자동복사/Unity 게임 적용 없음. GitHub 정식 보고: [`Renewal_20261117_Issue107_Main04_WoundedTraveler_StillArt_Pilot.md`](../../Renewal_20261117_Issue107_Main04_WoundedTraveler_StillArt_Pilot.md), `docs/art-renewal` commit **`0eeb97487054901ff1283d069f0f44e2ad73f79c`**.
- **게이트:** `MASTER_PNG_READY / FILE_TECH_PASS / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED / GAMEVIEW_NOT_VERIFIED`. 실제 Unity PPU/Pivot, Miel scene-relative height, `StoryLabel` Y1.15 및 정렬/월드크기는 검증 전. 대표 미술 승인 후 Codex가 Main04 임시 OGA07 **참조만** 바꾸어 최소 DeltaQA/권한검증 진행. 기존승인 NPC12/Quest/씬·원본 Unity6000.6.5f1·Issue85 HOLD·Save/UserData·Discord/main 보호. 직접 main commit/Push/Merge0.

## 2026-11-17 / 바울 대표 퀘스트 NPC 부상·회복 상태 시각 표현 지침 신규 확정 (현재 최신)

- **바울 대표 직접 확정:** “시작마을 일반 주민 정리가 끝났으니, 이제 퀘스트에 등장하는 NPC는 다친 설정이라면 그 상태가 외형에 자연스럽게 반영되어야 한다.” 앞으로 Chapter1·2 **퀘스트 등장 NPC 신규 제작**에서 **기획 문서에 확정된 부상/회복 사유**가 외형에서 자연스럽게 읽히도록 한다. **퀘스트에 없는 부상·장애·원인/직업/서사 임의 생성 금지**.
- **구체 시각 원칙:** 다리 부상은 무리하지 않는 체중 분배·앉은 자세·지팡이, 팔 부상은 한쪽 팔 사용 제한·팔걸이/부목, 회복 중은 의자/담요/기댄 자세 등 **상황에 맞는 최소 시각 단서**. 피·고어·과장된 고통·‘불쌍함’ 연출 금지. 긴장·피로·조심스러움·회복의 표정과 존엄·생활감 유지. 보조기구 사용/장애를 자동으로 도움이 필요한 원인으로 규정하지 않는다.
- **비교판 제출:** 실물 원본 512/128/40 기준, **‘이 NPC는 어떤 상태인가’·‘어떤 퀘스트 설정을 반영했나’·‘기존 승인 NPC와 어떤 점이 다른가’** 를 짧게 설명. 기존 [외형 다양성 규칙](../../Renewal_StarterVillage_NPC_Visual_Diversity_Rule_20261117.md)과 픽셀 밀도·시점·명암·발접지 유지.
- **정본 신설:** [`Renewal_Quest_NPC_Injury_Recovery_Visual_Rule_20261117.md`](../../Renewal_Quest_NPC_Injury_Recovery_Visual_Rule_20261117.md), `docs/art-renewal` commit **`0096cddedd8a1abb1a8b1386f867fd9d73d66919`**. 담당 행동요령 [`WORLD_ART_RENEWAL.md`](../담당/WORLD_ART_RENEWAL.md)도 반영, commit **`c446111e937e51dad7c4fd176ffa943ac0ffdccb`**.
- **이번 결과의 범위:** 정책·행동요령 문서화만. 신규 퀘스트 NPC PNG/초상화/애니메이션 생성0, Unity/씬·GUID/meta/StableID·Quest/Save/UserData/Discord 변경0. 기존 승인 NPC 보호, OGA19/OGA20의 #104/#105 이전 미술 승인대기·OGA20 구형 HOLD 유지. Unity **6000.6.5f1**, Issue **#85 HOLD**, 사용자 미술 승인 전 Unity 적용 금지, main 직접 Commit/Push/Merge0.

## 2026-11-17 / Issue #104 + #105 — OGA19 주민4·OGA20 남문경비 새 1포즈 정지 원화 납품 (현재 최신)

- **대표 요청:** NPC가 가족처럼 닮지 않도록 서로 다른 얼굴형·눈매·헤어·체형/실루엣·색면·역할 소품을 강화하면서 기존 10종 승인 원화 보호. 기존 [NPC 외형 다양성 규칙](../../Renewal_StarterVillage_NPC_Visual_Diversity_Rule_20261117.md) 준수, 신규 정확히 **2명 각 정지 1포즈**만 작업. 기존 승인 OGA02/03/06/07/09/10/11/13/16/17 PNG 원본 BYTE_KEEP, OGA20 과거 태온 닮음 **구형 시안 HOLD** 유지.
- **실제 신규 PNG2 (512×512 투명 RGBA):** `OGA19_Resident04_Original_512_RGBA.png` SHA256 **`d0ec6f5712ea9d7d6cada6335742986613b2d4149b1f4b75c662b0a3e22a1028`**, `starter-village-resident-04` / `OGA20_GateGuard_Distinct_512_RGBA.png` SHA256 **`19efaea3859246a41d9bd3cb1880744f3b0802b9c51ec22f0937a6794e201ef9`**, `starter-village-gate-guard`. 후보 실루엣 유효 bbox(>8 alpha) 각각 (153,53,358,473)/(134,53,377,473); alpha 캔버스 4변 접촉0, 512→128·40 실제 축소 프리뷰4.
- **디자인 차별화:** OGA19는 OGA07/13/11보다 넓은 얼굴, 올라간 좁은 눈매, 적갈색 옆가르마 웨이브, 넓은 어깨·청회색 외투·가방. OGA20은 OGA10/11보다 각진 얼굴·짙은 짧은 머리/수염·단단한 경비 체형, 남색+가죽/금속 방어구·장병기. 새 직업·설정·퀘스트/대사 창작0.
- **태온 직접 비교 제한:** 공식 태온 초상화·스프라이트의 검증된 실제 원본은 이번 작업환경에서 확보하지 못함. **`TAEON_VISUAL_NOT_VERIFIED`**; 인게임 비교 PASS 금지. 과거 유사 OGA20 정지 시안 계속 HOLD. 사용자 시각 승인 전 OGA20 대체 적용 금지. #105에서 추가 확인 가능.
- **실물 승인10 + 신규2 오프라인 비교:** `Issue104_105_12NPC_512_ActualScale_OFFLINE.png` SHA `8f20b841eccde923a6f169de31fee28cb9738eaf420584256b2eb4fdceb8ded1`(승인10 실제512 원본 픽셀 직접 배치), `Issue104_105_12NPC_128_40_ActualScale_OFFLINE.png` SHA `dc8f599c5427359cd0e831958d9c9ef8128956e4ee8a41790b24396ee1da1756`(LANCZOS 실축소), `Issue104_105_Distinction_256_Preview_OFFLINE.png` SHA `399e33ae8cb738426499a88db867a093c95aeab980cc61eb1cb33dfb37090cb0`. 무관 이미지 검색·타인 혼입 없음, 실제 Unity 화면 아님.
- **납품 ZIP:** `/mnt/data/Limitless_NPC_104_105.zip` **2166760 bytes / SHA256 `807f7d6bb3c29f8846c08d5c7e985244b009ebc6b1bea4a1181c641ed3d9351e` / 14 entries / ZIP CRC PASS / Manifest12/12 SHA PASS**. 작은 `/mnt/data/Limitless_NPC_104_105_2PNG.zip` **325672 bytes / SHA256 `df48347008a808fbe787d362f301724d837337a4f5314faec4c8f97621876018` / 2 PNG CRC PASS**. 과거 사용자 다운로드 실패 대응하여 **ChatGPT Library `/LIMITLESS_Art_Delivery/Issue104_105_OGA19_OGA20_NPC_20261117/`에 2 ZIP, PNG2, 비교판1 총5개 업로드 성공**. 사용자 F: 자동복사/원격 GitHub 바이너리 Push0.
- **제작·검수 정식 보고:** [Renewal_20261117_Issue104_105_OGA19_OGA20_NPC2_ArtPilot.md](../../Renewal_20261117_Issue104_105_OGA19_OGA20_NPC2_ArtPilot.md), 담당 `docs/art-renewal`, 실제 report commit **`9ebb2238565d7961b5e4240df429148a7bf66937`**. `NEW_2_STILL_ART_CANDIDATES / FILE_TECH_PASS / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED`.
- **기존 보호:** 원본 Unity6000.6.5f1/Issue85 HOLD·Scene/Prefab·Quest·StableID·GUID/meta·Save/UserData·Discord·기존 미Push 작업·승인NPC10 원화 변경0, 초상화·애니메이션0, 대형 QA 복제0. #106 이름표 얼굴 가림은 Codex 별도. `main` 직접 commit/Push/Merge0. 미술 승인 후에만 Codex OGA20 다중 경비 재사용 범위·PPU/발접지/이름표 최소 DeltaQA 요청.

## 2026-11-17 / Issue #102 사용자 원화 승인 및 향후 시작마을 NPC 외형 다양성 의무화 (현재 최신)

- **사용자 최신 결정:** 바울 대표 직접 피드백 "이번 NPC는 이대로 승인하지만, 다음부터는 서로 다른 느낌을 더 강하게 줘라. 플레이어가 마을 사람들이 다 가족처럼 느끼지 않게 해라." **Issue #102 OGA11 주민2·OGA13 주민3 시안은 `USER_ART_APPROVED_AS_IS`**. 기존512 PNG2 바이트 그대로 보존(OGA11 SHA `5fde2e4cfbcdca2839f7da1071dbbbc4b7f239ee85ab7f7b9985be48a5cb91f9`, OGA13 SHA `0b2b5a1a19965eeff4bbdccff0072d25c7881e6695bdc32b146542311be7f849`). **미술 승인과 Unity/로컬 원본 적용은 별개**: `USER_ART_APPROVED / NOT_UNITY_APPLIED`; Codex 최소 DeltaQA/적용은 별도 승인 필요.
- **신규 공통 제작 기준:** [`Renewal_StarterVillage_NPC_Visual_Diversity_Rule_20261117.md`](../../Renewal_StarterVillage_NPC_Visual_Diversity_Rule_20261117.md) 문서 `docs/art-renewal` commit **`a05753dd4431c805c086bc06a941f123c178184f`**. 개별 캐릭터의 **얼굴형/턱선·눈매/눈썹·헤어/연령 인상·체형 실루엣·의상 색배합·생활 소품**을 더 벌려 동일 마을 주민이지만 한 가족처럼 보이지 않게. 단, 기존 승인 NPC들과 **픽셀 밀도·시점·명암 톤·발 접지** 및 접근성은 유지.
- **검수·비교판:** 가장 닮은 승인 인물들과 실물 PNG 동배율 512·128·40px로 비교하고 **얼굴/실루엣/복장·소품 차별화 설명**을 짧게 반드시 작성. 검색·무관 인물 이미지 대용 금지. 기존 승인본 수정0.
- **담당 행동요령 반영:** `팀운영/담당/WORLD_ART_RENEWAL.md` `docs/art-renewal` commit **`d43eed81e87a96b6cb29f6879461c97284af87cf`**.
- **보호:** OGA02/03/06/07/09/10/11/13/16/17 승인 자산 원화 재작업0. OGA20 남문경비 태온 유사성 HOLD, 추가 주민/초상화/애니메이션 제작0. Unity6000.6.5f1/Issue85 HOLD/원본 Scene·GUID/meta/Save/UserData/Discord/main 전부 변경0. `docs/art-renewal` 문서화만 수행, main 직접 commit/Push/Merge0.

## 2026-11-17 / Issue #102 — OGA11 주민2·OGA13 주민3 고유 정지 NPC 2종 신규 납품 (최신)

- **실제 제작 파일:** `OGA11_Resident02_Original_512_RGBA.png` 512×512 RGBA SHA256 **`5fde2e4cfbcdca2839f7da1071dbbbc4b7f239ee85ab7f7b9985be48a5cb91f9`**, `starter-village-resident-02` / `OGA13_Resident03_Original_512_RGBA.png` 512×512 RGBA SHA256 **`0b2b5a1a19965eeff4bbdccff0072d25c7881e6695bdc32b146542311be7f849`**, `starter-village-resident-03`. 신규 정지 원화 정확히2, 추가 NPC/초상화/애니메이션 0. 실제 보이는 높이 약410px·발y470, alpha 가장자리0, 비균등 축척왜곡0. 두 인물 모두 시작마을 생활감; 소품에 별도 직업·퀘스트 신규 계약 없음.
- **중복 조사:** GitHub [#102](https://github.com/HappyPaul812/Project-Limitless/issues/102)/이전 #101·담당 인계·GitHub 코드 검색/접근 가능한 Library에서 OGA11·OGA13 승인 고유 원화 없음을 확인한 범위에서 신규 제작. **F: 로컬 전수 미확인**, 이 범위를 넘어 기존 파일 부재 확정 금지.
- **실물 비교판 2종:** 승인 NPC **OGA02/03/06/07/09/10/16/17** 8명 원본 SHA 검증 후 읽기 전용으로 사용. 실제 512px 원본 10명 동비율 보드 `Issue102_10NPC_512_Master_ActualScale_OFFLINE.png` SHA `115f94686e551def405a59919b86a308fbc275f6bde441d21587120e32d791f9`, 진짜 128·40 크기 보드 `Issue102_10NPC_128_40_ActualScale_OFFLINE.png` SHA `915a578eba42cb3141c4312d47cf16486033fd769e45e47eb46b6a96bdaee709`. 검색형 타인 이미지 대용0. 기존8 PNG BYTE_KEEP; 원본 화풍 중 OGA07/10과 근접하지만 타 승인 캐릭터보다 명암·눈 세밀함은 **USER_ART_STYLE_REVIEW_PENDING**.
- **실제 납품:** `/mnt/data/Limitless_NPC_102.zip`, **1,436,792bytes / SHA256 `c6e2268f817df91447f462ad7b7f30de3710fcc2abb168556884f7136c285b95` / 13entries / ZIP CRC PASS / Manifest 11/11 SHA·bytes PASS**. 원화2, 128/40 축소4, 비교판2, 선언/README/QA/Manifest/SUMS5. 다운로드 문제 대비 `/mnt/data/Limitless_NPC_102_2PNG.zip` SHA `99446dbd018c5b82eb4b20d4ecfd7e8f5ce90d87663b6294d2ba4928e659d650`, 289,061bytes, 2PNG/CRC PASS. 모델 컨테이너 파일이며 Windows F: 복사 또는 GitHub 바이너리 Push 수행0.
- **보고서:** [Renewal_20261117_Issue102_OGA11_OGA13_OriginalNPC2_ArtPilot.md](../../Renewal_20261117_Issue102_OGA11_OGA13_OriginalNPC2_ArtPilot.md), 담당 `docs/art-renewal`, 실제 report commit **`bfb34f6a4b11d3904f68446fc7adc589a2c09870`**. `NEW_2_STILL_ART_MASTERS_DELIVERED / FILE_QA_PASS / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED`.
- **보호·다음:** 원본 Unity6000.6.5f1/Issue85 HOLD/Scene·Prefab·Quest·StableID·GUID/meta·Save/UserData·Discord/main 변경0, OGA20 경비 태온 유사성 HOLD, OGA19 제외. 바울 대표 미술 승인 후에만 Codex가 32px/PPU28·발접지/이름표 최소 Delta QA 수행. main 직접 Commit/Push/Merge0.

## 2026-11-16 / Issue #101 — 잘못 표시된 금발 비교 이미지 진상 확인 / 실물 PNG PASS (현재 최신)

- **바울 대표의 지적:** v2 보고 화면에 OGA10·OGA07이 아닌 금발 여성 이미지 노출. 이전 응답에서 **실제 PNG를 사용하지 않은 이미지 검색형 화면**을 넣어 출처 불명 무관 이미지를 표시한 답변 오류로 정정. 실물 ZIP 속 대상 PNG에서 금발 제3인물 파일은 발견되지 않음. 금발 이미지의 정확한 서비스 출처/파일명은 확인 불가. 이전 비교 이미지 **검증 증거로 사용 금지**.
- **실제 파일 직접 검증:** 현재 모델 실행환경 `/mnt/data/npc101_fix.zip`, SHA256 `ee98f2bde1062193f3b9100d9af67ca3b9fc2f17342c5ee30449193d20b2be3e`, 287887 bytes, 2PNG, ZIP CRC PASS. ZIP 안 `OGA10.png` SHA `6be1a2d777a312dedd392b8ad6fbb2ba77b350d46d7bd2113d9d11bf09c7e6f3`, `OGA07.png` SHA `640b82a236afd5ca6025d5eb28970009f40941d39eadedeeeea0e180d5034d28`. 기존 v2 후보 파일과 내용 바이트 일치. 원본 v1 각각 SHA `7a53cbb71544b69e996a06c7b576c9498d0565cc701a9123a6ad9485cd1d18a1`, `940aa98590333b1423ed5f49101c9cf5a146a0079c8e354fc33e0ce943dff798`. 동일512×512 RGBA 좌표 비교 결과 OGA10 손178px·OGA07 손127px만 변화 / 손 허용 영역 밖 변화0.
- **검증용 정확 비교판:** `/mnt/data/Issue101_Actual_PNG_Verified_20261116/Actual_PNG_Original_vs_v2_512_128_40.png` SHA256 `412f87683ce62ccac49103bd466b6280836ea233ff2bce24fc15a1bdbc4ad817`. 원본과 v2 512·128·40 **실제 PNG만 직접 읽어** 작성; 생성·검색 인물 이미지 사용0. 증거 ZIP `/mnt/data/npc101_verified_actual_pngs.zip` SHA `4c19c12c27cd387c2443e3179bef0788e3aef3fb94fea12fdb6d6ee12a5b8646`, CRC PASS. F: 로컬 파일은 본 도구로 읽지 못하므로 **Windows `F:\Downloads\npc101_fix.zip` 사본 직접검증은 하지 못함**.
- **상세 보고:** [Renewal_20261116_Issue101_Wrong_Image_Identity_Audit.md](../../Renewal_20261116_Issue101_Wrong_Image_Identity_Audit.md), `docs/art-renewal` 보고서 커밋 `07f14ec9f4287dedad30cb07078e1fba85aa281c`. 원본/보정 v2 기존 파일 수정0, OGA02/03/06/09/16/17 보호, OGA20 HOLD, Unity6000.6.5f1/Issue85 HOLD/Save/UserData/Discord/main 변경0. **`FILES_OK / WRONG_DISPLAY_CORRECTED / ART_REVIEW_PENDING / NOT_UNITY_APPLIED`**.

## 2026-11-16 / Issue #101 손 전용 최소 보정 v2 — OGA10·OGA07 수정 파일 납품 (현재 최신)

- **바울 대표 요청:** 원래 OGA10 파티 관리인·OGA07 시작마을 주민1 디자인/복장/얼굴/색감 유지하고 **손의 손가락·주먹 마디만 최소 보완**. 기존 #101 원본 v1 파일 삭제·덮어쓰기0.
- **수정 512×512 RGBA 2장:** `OGA10_PartyManager_HandFix_v2_512_RGBA.png` SHA256 **`6be1a2d777a312dedd392b8ad6fbb2ba77b350d46d7bd2113d9d11bf09c7e6f3`**, 기존 178px(0.0679%)만 변경. `OGA07_Resident01_HandFix_v2_512_RGBA.png` SHA256 **`640b82a236afd5ca6025d5eb28970009f40941d39eadedeeeea0e180d5034d28`**, 기존 127px(0.0484%)만 변경. 두 원화 모두 **손 허용 영역 밖 픽셀 차이0, alpha 캔버스 경계 접촉0**. 전신 재생성 출력은 실제 수정본에 사용하지 않고 기존 원화에 국소 손 표현만 편집. 최종 변경은 전체 실루엣/의상/안면 포함 전부 보호.
- **납품 ZIP** `Limitless_NPC_101_HandFix_v2.zip`, 실제 ChatGPT 작업컨테이너 `/mnt/data/Limitless_NPC_101_HandFix_v2.zip` (사용자 F: 자동복사·GitHub 바이너리 Push0). **695127 bytes, ZIP SHA256 `acbc523c6de831bc0d6b6556c36cd28cce297858218e38ca61e5414387063a64`, 13 entries, CRC PASS, Manifest11/11 PASS**. 마스터2, 개별 실제 크기128/40 PNG4, 손 국소 전후512 보드1, 실제 128/40 비교판1, SourceDeclaration/README/QA/Manifest/SHA256SUMS 5 포함.
- **정식 제작/검수 보고:** [Renewal_20261116_Issue101_OGA10_OGA07_HandOnly_TargetedFix_v2.md](../../Renewal_20261116_Issue101_OGA10_OGA07_HandOnly_TargetedFix_v2.md), `docs/art-renewal`, 실제 report commit **`14abb647411ebf460503287d6bd93eca33a6f36f`**. 원본 6종 OGA02/03/06/09/16/17 `BYTE_KEEP`/로컬 반영 KEEP; OGA20 태온 유사성 HOLD; 기타 주민, 초상화, 애니메이션 추가0.
- **다음 게이트:** `HAND_ONLY_V2_TARGETED / FILE_TECH_PASS / USER_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED`. 바울 대표 시각 승인 전 Unity6000.6.5f1·Scene·NPC IDs·Save/UserData·Discord·기존 메타·main 변경0, Issue85 HOLD/기존 대형 QA 복제 금지. 승인 후 Codex만 32px/PPU28/월드 발접지·이름표 최소 Delta QA 수행. 512마스터 PPU28 그대로 Import 금지.

## 2026-11-16 / Issue #101 — OGA10 파티 관리인·OGA07 주민1 신규 오리지널 정지 NPC 2종 실제 파일 납품 (현재 최신)

- **실제 미술 파일럿 2장 제출 완료**: `OGA10_PartyManager_Original_512_RGBA.png` / `starter-village-party-manager` / SHA256 `7a53cbb71544b69e996a06c7b576c9498d0565cc701a9123a6ad9485cd1d18a1`; `OGA07_Resident01_Original_512_RGBA.png` / `starter-village-resident-01` / SHA256 `940aa98590333b1423ed5f49101c9cf5a146a0079c8e354fc33e0ce943dff798`. 각각 512×512 투명 RGBA 한 포즈/alpha 외곽 침범0. 이번 신규 마스터 정확히2장, 초상화·애니메이션0.
- **중복 방지:** [#101](https://github.com/HappyPaul812/Project-Limitless/issues/101), 기획 `20261116_Renewal_OGA10_OGA07_NPC_TwoPilot_Order.md`, 기존 #57/#95/#99, ChatGPT Library `/LIMITLESS_Art_Delivery` 목록에서 기승인 OGA10/07 오리지널 자산을 확인하지 못해 신규 제작. 사용자 PC F: 전수부재 검증은 아님.
- **납품 ZIP** `LIMITLESS_ISSUE101_OGA10_OGA07_NPC_ORIGINAL_ART_PILOT_20261116.zip`, 모델 작업 컨테이너 `/mnt/data/` 산출물, **1,188,626 bytes / ZIP SHA256 `0ec80e1fa546f1ce9cde560bea34f07b3359a0678565d72daec3f711bc232ca5` / 13 entries / CRC PASS / Manifest11/11 PASS**. 마스터2, 각각128/40 프리뷰4, 승인 NPC6와 신규2 512/128/40 동배율 오프라인 비교판2, 선언·QA·Manifest·SHA256SUMS 포함. 사용자 F: 복사/원격 GitHub PNG·ZIP 업로드0.
- **상세 정식 보고:** [Renewal_20261116_Issue101_OGA10_OGA07_OriginalNPC2_ArtPilot.md](../../Renewal_20261116_Issue101_OGA10_OGA07_OriginalNPC2_ArtPilot.md), `docs/art-renewal` 실제 보고서 commit `98fd4b210515199af2e78c00fbdb09bd6276a646`. 최신 6종 실물은 읽기전용·바이트 보호. 기존 #99 OGA02/17 승인·로컬적용 62PASS 유지(사용자 최신 실플레이 수용은 별도 PENDING), OGA03/09/06/16 완료 유지. OGA20 남문경비 유사성 HOLD, 다른 OGA11/13/19 미제작.
- **미술 검토:** 기존 NPC의 단순한 눈/평탄한 명암 대비 신규 후보는 눈/피부 음영이 더 세밀해 `ART_STYLE_REVIEW_REQUIRED`; 40px의 소품 세부 가독성과 시각적 일치 여부는 바울 대표 승인 대기. GIF/Animation/Unity GameView·본편 PPU 측정0. `USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED`. Codex는 승인 전 Import 금지, 승인 후 기존 PPU28/32px/월드높이/접지·이름표 최소검수. 512마스터 PPU28 직접 Import 금지.
- **보호:** 기존 6NPC/원본 Unity6000.6.5f1/Scene·Quest·StableID·GUID/meta/Save/UserData/Discord·Ch1/2 공식 몬스터·펫·환경/main 변경0. 대형 QA 복제0, main 직접 Commit/Push/Merge0.

## 2026-11-16 / Issue #99 — OGA02 훈련장 안내인·OGA17 장비상인 신규 오리지널 정지 NPC 2종 파일 납품 (최신)

- **근거:** [Issue #99 신규 제작 발주](https://github.com/HappyPaul812/Project-Limitless/issues/99), [기획 공통 계약](https://github.com/HappyPaul812/Project-Limitless/blob/docs/planning/문서/00_프로젝트/20261116_Parallel_Art_MouseCloseout_NPC02_17.md). 기존 기승인 오리지널 후보 OGA02/17 재사용 근거가 #99/#57/#95 및 접근 가능한 Library 검색에서 확인되지 않아 신규 **정확히 NPC 2종 각 정지 1포즈** 제작. 사용자 Windows F: 전체 파일 전수 감사 완료 주장 금지.
- **납품 512×512 투명 RGBA 후보 2장:** `OGA02_TrainingGuide_Original_512_RGBA.png` **SHA256 `07bdb6368dcab01c85f551b71bd79ba391a3c3f621355664fc6453cb5da98cdf` (132,616 bytes)**. 크림색 머리띠/호루라기/손목 보호대/연습봉으로 훈련 담당 식별. `OGA17_EquipmentShop_Original_512_RGBA.png` **SHA256 `1282d90a7f89924e3efaad40679cbc272193bb9e05397765671549d9de646359` (137,471 bytes)**. 황동 고글/금속 어깨보호구/공구/대장장이 앞치마로 OGA03 잡화상인과 직업 구분. **원본 독립 생성 1254RGBA 2장**은 ZIP에 바이트 그대로 보관; 발 접지 시각 y~470, 보이는 높이 409~410px, alpha 경계0; 비균등 비율 변형0. 실제 게임 PPU/Pivot 접지 QA 아님.
- **검수:** 승인 OGA03/06/09/16 실제 512 마스터를 `References_BYTE_KEEP`에 바이트 고정하여 동일캔버스 화풍비교판1, 128/40 실제 비율 축소판1, 개별128/40 투명 PNG4, SourceDeclaration·README/QA JSON/Manifest/SUMS. **40px 휘슬·작은 공구 세부는 흐릿하지만 머리띠·고글/앞치마/큰 소품의 역할 구분 가능**. 이미지 모두 `OFFLINE`; 실제 Unity GameView/PPU 검사 아님.
- **실물 ZIP** `LIMITLESS_ISSUE99_OGA02_OGA17_NPC_ORIGINAL_ART_PILOT_20261116.zip` **1,903,948 bytes / SHA256 `f10cb1f417f6bc03c64a05028f9549eacc23276e148c81136d5d922b2b4f1bdd` / 19 entries / ZIP CRC PASS / Manifest17/17 bytes+SHA256 PASS**. ChatGPT Library **`/LIMITLESS_Art_Delivery/Issue99_OGA02_OGA17_NPC_20261116/`**에 ZIP·마스터PNG2·비교판2·128/40별4·QA·출처 **총11개 파일 업로드 성공**. Windows F: 복사/원격 GitHub 바이너리 Push0.
- **정식 제작 보고서:** [Renewal_20261116_Issue99_OGA02_OGA17_OriginalNPC2_ArtPilot.md](../../Renewal_20261116_Issue99_OGA02_OGA17_OriginalNPC2_ArtPilot.md), 담당 **`docs/art-renewal`**, 실제 보고서 commit **`1acc7d55f7f6da8848fa07e75581afe2ee0322cc`**.
- **보호:** [#57 OGA03/09](https://github.com/HappyPaul812/Project-Limitless/issues/57#issuecomment-6791260745), [#95 OGA06/16](https://github.com/HappyPaul812/Project-Limitless/issues/95#issuecomment-6786869689) 기존4명 **`USER_ART_APPROVED / LOCAL_ORIGINAL_APPLIED / USER_REALPLAY_ACCEPTED`** 보호·추가 QA0. OGA20 남문경비 태온 유사성 **HOLD** 그대로. `starter-village-training-guide`/`starter-village-equipment-shop` 기존 Stable ID/리소스 경로·Quest/상점/E·패드·마우스·Collider/Nameplate/Sorting/GUID/meta·Unity6000.6.5f1/Save/UserData/Discord/main 변경0. Portrait/애니메이션/추가 NPC0, 대형 QA 복제0, main 직접 Commit/Push/Merge0.
- **다음 게이트:** `OGA02_OGA17_2_ORIGINAL_ART_MASTERS_DELIVERED / FILE_TECH_PASS / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED`. 대표 미술 승인 후 Codex 기존32px/PPU28 NPC와 월드높이/발접지/Nameplate 비교 최소 격리 DeltaQA; **512마스터 그대로 PPU28 Import 금지**. 승인 전에 게임에 미적용.

## 2026-11-11 / Issue #57 — OGA03 잡화상인·OGA09 주민대표 **기존 원화 2종 최종 승인 검토 완료** (최신)

- [#57 2026-11-11 기획 발주](https://github.com/HappyPaul812/Project-Limitless/issues/57#issuecomment-6786953795)·#60·#95 확인. **새 NPC 원화 제작/재그리기/수정0**. 기존 10/23 실물 ZIP에서 두 PNG 회수하고, 기존 11/10 #95 납품 참조 원본과 바이트 exact match.
- **OGA03 기존 512×512 RGBA** `Eldiran_GeneralShop_Concept_512.png`, SHA256 **`09b2d97643a7aaefd51930eb374c48bf358020f015cc4cce9e7ef4903853151d`**. **OGA09 512² RGBA** `Eldiran_VillageRepresentative_Concept_512.png`, SHA256 **`ca0336ab6bbc7aaeb16169037e73ee39ced1b674f48324baeb75b1debfa29fcf`**. 네 변 alpha>8 접촉 둘 다0. 이전 10/23 파일과 이번 사본 동일 바이트.
- **OGA06·16 최신 실제 상태 정정:** [#95 사용자 실게임 수용 기록](https://github.com/HappyPaul812/Project-Limitless/issues/95#issuecomment-6786869689)으로 **`USER_ART_APPROVED / LOCAL_ORIGINAL_APPLIED / UNITY_QA_PASS / USER_REALPLAY_ACCEPTED / REMOTE_NOT_PUSHED`**. 기존 인계 중 #95 승인 대기/Unity 미적용 문구는 이 최신 확정으로 대체. 이번에는 재검증·재적용0. 승인 원화 마스터 OGA06 SHA `67aef89677e9b9f174f30b2c2a9e854eaee4e61814774402bd94a18691bd401f`, OGA16 SHA `1199c57d3c279b51af83452c8b580814d6456417ea8e3f3b83ea9fdc6c5f8dcd`를 기존 참조로 사용.
- **동화풍 4인 시각 비교:** OGA03 갈색 앞치마/가방 vs OGA06 크림 모자·녹색 외투/약주머니, OGA09 긴 남색 외투·지팡이 vs OGA16 남색 정장·안경·장부로 128/40 실축소 역할 식별 가능. 얼굴 작은 미세선은 40px에서 자연스레 약화. **두 후보 모두 `KEEP/NO_TARGETED_CHANGE_RECOMMENDED`**, 다만 **`USER_ART_APPROVAL_PENDING`**. GameView 실제 출력 및 512→32 PPU28 월드크기 검증은 아직 미실행. 512 마스터 직접 Import 금지.
- **실물 보고:** [Issue57_OGA03_OGA09_FinalArtReview](../../Renewal_20261111_Issue57_OGA03_OGA09_ExistingNPC_FinalArtReview.md), `docs/art-renewal` 실제 보고서 **commit `18c4504ee8f3dd531460a2c39f93397640f9f15b`**. **검수 ZIP** `LIMITLESS_ISSUE57_OGA03_OGA09_FINAL_VISUAL_REVIEW_20261111.zip` **606,247bytes / SHA256 `7d5d4ca4def6e21164c2c318480b428c1cc14f708590ec44c4074579fcd058ab` / 10 entries / CRC PASS / Manifest 8/8 PASS**. ChatGPT Library **`/LIMITLESS_Art_Delivery/Issue57_OGA03_OGA09_FinalReview_20261111/`** ZIP·원본2·비교판1·128/40 세부판1·QA 총6파일 저장 완료.
- **보호:** OGA20 경비(태온 유사성 HOLD) 제외, 나머지 NPC 시안/초상화/애니메이션 새 작업0. `starter-village-general-shop`, `starter-village-main-guide`, `safezone-catacomb-supply`, `arbel-shop`, `arbel-leon` 기존 stable ID 및 상점/퀘스트 대화/E·패드·마우스 입력, Unity6000.6.5f1/Scene/Prefab/GUID/meta/Collider/Save/UserData/main 변경0. docs 브랜치만 커밋, main 직접 커밋·Push·병합 금지.
- **상태:** `OGA03_OGA09_SOURCE_BYTE_SHA_PASS / OFFLINE_128_40_REVIEW_PASS / KEEP_2_RECOMMENDED / USER_FINAL_ART_APPROVAL_PENDING / NOT_UNITY_APPLIED`.

## 2026-11-11 / Issue #95 — 기존 OGA06·OGA16 2종 최종 미술 검토 자료 납품 (현재 최신)

- **기존 후보 PNG 재제작/수정 0.** 2026-11-10 원본 납품 ZIP `LIMITLESS_ELDIRAN_NPC_OGA06_OGA16_ORIGINAL_PILOTS_20261110.zip` SHA256 **`89088854c3965299a206b9123e56c9ae072ced885731083e37a2347413e6c885`** 재검증. OGA06 512² RGBA SHA **`67aef89677e9b9f174f30b2c2a9e854eaee4e61814774402bd94a18691bd401f`**, OGA16 512² RGBA SHA **`1199c57d3c279b51af83452c8b580814d6456417ea8e3f3b83ea9fdc6c5f8dcd`** 바이트 그대로 KEEP.
- **정식 Issue #95 검수 보고서** [Renewal_20261111_Issue95_OGA06_OGA16_FinalVisualApproval_Review.md](../../Renewal_20261111_Issue95_OGA06_OGA16_FinalVisualApproval_Review.md), 담당 `docs/art-renewal`, 실제 보고서 commit **`803f1cfb2494da892ab997380c17acecce45afd0`**. 최신 [기획 #95 최종 비교 지시](https://github.com/HappyPaul812/Project-Limitless/issues/95#issuecomment-6781033231) 반영. 과거 OGA03/OGA09 **미승인** 시안2와 실물 512/40 화풍 비교, OGA06/16 128/40 실축소, 40px 6배 확대, 가독성·수정 필요성·원본 SHA/승인 대기 상세 기록. 사용자 최종 미술 승인은 아직 없음.
- **구형 원본 1:1 비교는 NOT_VERIFIED:** 현행 GitHub `main`의 `Unity/Client/Assets/_Project/Resources/VillageNpcSprites/Eldiran/OGA06_Healer.png` Git blob SHA **`736bffc38e828467dc3c10f77a664f0778ed2a48`** (916bytes), `OGA16_Bank.png` Git blob SHA **`4ce0874b038688f83b28715228e66eded60a5b7b`** (786bytes) 경로·메타 확인, 그러나 연결이 비-UTF8 PNG 파일 읽기를 거부하여 실제 픽셀 획득 불가. **임의 이미지로 구형 NPC를 흉내 내지 않고** 원본 비교판에 `ORIGINAL_IMAGE_UNAVAILABLE` 표시. Codex 로컬 읽기전용 실제 원본 입수 후에만 동월드배율 비교 가능.
- **미엘·승인 시작마을 환경 1:1 비교도 PENDING:** 공식 미엘/마을 화면 원본이 이 작업 파일에 없어 명확한 유사성 화소검증을 완료했다고 주장하지 않음. 디자인상 OGA06 모자/녹색 외투/약주머니 대 OGA16 안경/남색 정장/장부로 역할 구별. OGA16과 과거 OGA09는 남색 계열이지만 지팡이 vs 장부·안경으로 구별, OGA03 상인 앞치마/가방과 은행 안내인 구별. 과도한 NPC polishing 불필요, **두 신규 후보 KEEP/NO_ART_CHANGE 권고**.
- **실물 최종 검토 ZIP:** `LIMITLESS_ISSUE95_OGA06_OGA16_FINAL_ART_REVIEW_20261111.zip`, **745,547bytes / SHA256 `c382592ac6857a47b6631e8ebdd4ff2ea87835eaf0ef4292ab5f3c77c8a90cb4` / 18 entries / CRC PASS / Manifest16/16 SHA+bytes PASS**. ChatGPT Library **`/LIMITLESS_Art_Delivery/Issue95_FinalReview_20261111/`** ZIP·원본2·상태보드·실축소·4인화풍·40px 확대·README **8파일 저장**.
- **기술:** 원본 NPC 메타 **PPU28/하단 Pivot(0.5,0)/Point**, 512 마스터를 그대로 Unity Import 금지. 실제 기존 게임 원본의 픽셀 크기·월드 높이·Nameplate/Collider/StableID 등을 검증하지 않음. 승인 후 Codex 읽기 전용 PPU·원본 사이즈 검증→별도 격리 적용 준비; 사용자 최종 미술 승인만으로 Unity 본편 자동 적용 아님.
- **현재 상태:** `OGA06_OGA16_MASTER_BYTE_KEEP / OFFLINE_VISUAL_128_40_COMPLETE / LIVE_ORIGINAL_1TO1_PENDING / USER_FINAL_ART_REVIEW_PENDING / NOT_UNITY_APPLIED`. 동료/기존 NPC·초상화/애니메이션·기존 승인 아트·Unity6000.6.5f1/Scene/Prefab/StableID/Quest/Collider/Save/UserData/main 수정0, 직접 Push/Merge 금지.

## 2026-11-10 / Issue #96 — 시작 마을 소형 HP·MP 회복약 오리지널 아이콘 2종 후보 실제 납품 (최신)

- **근거:** [#96 기존 원본 없음 / Codex `ART2_NEEDED`](https://github.com/HappyPaul812/Project-Limitless/issues/96#issuecomment-6758023477) 및 [기획 아트 2종 발주](https://github.com/HappyPaul812/Project-Limitless/issues/96#issuecomment-6759409066). 정확히 HP·MP 신규 아트 2장만 제작. [신규 정식 검수·SHA·출처 보고서](../../Renewal_20261110_Issue96_SmallHPMP_Potions_Original128_ArtPilot.md), `docs/art-renewal` 실제 보고서 **commit `3b5d2f87ac8f755e09d5b2cbf4a8a9b8a693354c`**.
- **새 HP 아이콘:** `Small_HP_Potion_Original_128_RGBA.png` **128×128 RGBA**, SHA256 **`675a62927ee6a1321ad552674e931a8f53f88680f8d14de7a0acde7c17497f64`**, 붉은 둥근 병·코르크·십자 메달. **새 MP:** `Small_MP_Potion_Original_128_RGBA.png` **128×128 RGBA**, SHA256 **`39b90dfc0dac057c61ef39adb23d215236bb9ef7abe721c6bce0e713cdfdb64a`**, 파란 날씬한 병·수정 마개·달과 별 메달. 두 장 모두 실제 소스별 독립 제작, Kenney/Ch2 잡템/상태해제약 리컬러나 트레이싱 아님. 1254 RGBA 신규 소스 이미지 각각 파일/선언 포함; alpha>8 캔버스 네 변 접촉0.
- **실물 ZIP:** `LIMITLESS_ISSUE96_HP_MP_ORIGINAL_POTIONS_20261110.zip` **2,286,596 bytes / SHA256 `d1ce0e1cbbf64b588dd2b905a50cc4ecbc2e9bf2bd06378b58ab1d2cb62d7ead` / 13entries / CRC PASS / Manifest11/11 SHA+bytes PASS**. 128/64/40/32 오프라인 동배율 비교판, 실제 상점 규격 **64×64 Image/preserveAspect**를 따르는 밝음/어두움 UI 목업(실 Unity GameView 아님), 64px 개별2·SourceDeclaration/QA JSON/SUMS. **ChatGPT Library `/LIMITLESS_Art_Delivery/Issue96_HP_MP_Potions_20261110/`에 ZIP·PNG2·비교판2·64px PNG2 =7파일 업로드 성공**, 사용자 Windows F: 자동복사·GitHub 바이너리 Push0.
- **기능/임포트 보호:** 기존 Kenney `HealingPotionSmall.png` / `ManaPotionSmall.png`, ItemDefinition·기존 .meta/GUID·ShopPresenter·Scene/Prefab/Save/UserData·Unity6000.6.5f1/`main` 수정0. 원래 수치 **HP+30/가격20, MP+12/가격30 유지**, importer `Single/PPU100/Pivot(.5,.5)/Bilinear/Uncompressed` 참고. **`USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED`**.
- 대표 신규2 미술 승인 후에만 Codex가 시작 마을 **64px 거래창 표시 한정** 격리 적용 및 구매·판매·수량·Save0·아이콘 확대/어둠 가독성 DeltaQA. 공용 ItemDefinition 자산 직접 교체·main 직접 commit/Push/병합 금지. #97 VenomSnake Attack01v2 KEEP·Attack03v2 KEEP 권고 및 원본8 프레임 유지; #95 NPC 후보2 유지.

## 2026-11-10 / Issue #97 Attack03 복귀 최종 국소 시도 — **v2 KEEP 권고, 수정 후보 1장 별도 보관** (최신)

- 근거: [#97 최신 총괄 검수 댓글](https://github.com/HappyPaul812/Project-Limitless/issues/97#issuecomment-6762248009) 및 [정식 실물/ZIP 비교 보고서](../../Renewal_20261110_Issue97_Attack03_LocalReturn_FinalReview_KEEP.md). `docs/art-renewal` **보고서 commit `ceded521a7e46f0cb95f09c8dd30933ffff0ef9d`**.
- **고정 7프레임 보호:** Idle00/01/02/03, Attack00/02, **Attack01v2 KEEP**, 기존 Attack03v2 PNG 또한 원본 그대로. 바울 대표 승인 단일 v3 원화 SHA **`7001d199b279cb8e541fc603bd62351ab460d3b44da91bc91a2d65dc099f8fd0`** 바이트 유지. 기존 Attack03 v2 SHA `4e93ef15bd26b8692f56f93aa97dd01434f3c995156704575c45f28e9da6ad0a`.
- **신규 후보 1 PNG만** `VenomSnake_Attack03_HeadNeck_LOCAL_REVIEW_v3_512_RGBA.png` SHA **`a21c6a01b5a5facdec35509cd79b12fff5b6b04d686482f45745ab6a7aeab9d9`**. x>185/y<325 머리·목 국소 좌표 조정(최대 +5x,+8y), 하부 똬리 y>=325와 좌측 x<=185 픽셀 exact KEEP. 기존 v2 대비 RGBA 53,820픽셀 차이. 새 대형 독사 생성 이미지와 장식 비교판은 디자인 불일치로 탈락·납품 제외, 전체 새 원화 재작화 없음.
- **실루엣 IoU 비교:** A02→A03 `0.726891→0.727948`, A03→Idle00 `0.820077→0.820179`. **미세 개선뿐으로 40/32px 자연스러운 모션 개선 입증 불가** → `ATTACK03_V2_KEEP_RECOMMENDED`; 사용자가 새 후보를 분명히 선택하기 전까지 v2 유지. **최종 애니메이션 미술 승인 아직 없음**. 128/40/32 실제 다운샘플 전후 보드, 4프레임 평균8FPS(120/130/120/130ms) Attack/Idle복귀 GIF.
- **검증 ZIP** `LIMITLESS_VENOMSNAKE_ISSUE97_ATTACK03_LOCAL_REVIEW_20261110.zip` **1,563,927bytes / SHA256 `5bfb44b15b4eb70b5b7285afe9673e3199c6371428dc7bc094442cf376238bda` / 23entries / CRC PASS / Manifest21/21 SHA PASS**. ChatGPT Library **`/LIMITLESS_Art_Delivery/VenomSnake_Issue97_Attack03_FinalReview_20261110/`** 업로드 11항목(Zip/PNG/전후GIF/보드/QA) 확인, Windows F: 자동복사·Github 바이너리 Push0.
- **다음:** #97 `USER_ANIM_APPROVAL_PENDING / NOT_UNITY_APPLIED`; 기존 32×32/4열/4fr/8FPS/`sourceFacesRight=0`와 우향 후보 PPU/Flip/Idle복귀는 승인 후 Unity6000.6.5f1 격리 QA 대상. `main` 직접 commit/Push/merge·Unity 원본/MonsterDefinition/AI·독/Drop/Save/UserData/기존 공식 아트 수정0. 추가 반복 수정 STOP, 다음 제작 큐 **#96 HP/MP 오리지널 회복약 소형 아이콘2**.

## 2026-11-10 / Issue #97 — VenomSnake Anim8 **Attack01·Attack03 두 프레임만 연속성 국소 보완 v2** (현재 최신)

- [실물 v2 PNG·10FPS가 아닌 실제 평균8FPS GIF·SHA·CRC 검수 보고서](../../Renewal_20261110_Issue97_VenomSnake_Anim8_MotionContinuity_v2_Review.md), `docs/art-renewal` 실제 commit **`a2963135646ab28da6fe177e57d339f3d6debcd5`**. 근거: [#97 최신 총괄 실물 모션 QA](https://github.com/HappyPaul812/Project-Limitless/issues/97#issuecomment-6761585133). 기존 **바울 대표 승인 v3 원화 SHA `7001d199b279cb8e541fc603bd62351ab460d3b44da91bc91a2d65dc099f8fd0` BYTE_KEEP**.
- **원본 프레임 8PNG 덮어쓰기0.** Idle00/01/02/03과 Attack00/02 총6장 **정확 바이트 KEEP**, 신규 변경 후보는 **Attack01** 512 RGBA SHA `7caeb3e9f622dc2e5567233ef5c52b7303b6f85dbe8621cb2ff68dc97984db2c` (118,770 RGBA픽셀 차이), **Attack03** SHA `4e93ef15bd26b8692f56f93aa97dd01434f3c995156704575c45f28e9da6ad0a` (129,412픽셀 차이) **두 장뿐**. 이것은 head-neck과 coil의 순간적 체형변화를 줄이는 2축 기하 비율·중심 리샘플링 수정이며 **독립 수작업 관절/얼굴 재작화나 물리 접지 완성 PASS 아님**.
- **alpha 실루엣 IoU:** Attack00→01 **.68984→.74934**, Attack01→02 **.78288→.79576**, Attack02→03 **.66340→.72689**, Attack03→Idle00 **.83199→.82008(소폭 하락, 미술 검토 필요)**. Idle4 네 프레임 순환은 기존 0.825~0.875이며 PNG 수정 불필요하여 KEEP. 숫자들은 alpha silhouette 겹침 지표이지 실제 모션/Hit/PPU 검증이 아님.
- **검증 ZIP2:** 전체 `LIMITLESS_VENOMSNAKE_ISSUE97_MOTION_CONTINUITY_TARGETED_v2_20261110.zip` **11,322,672bytes / ZIP SHA256 `a3ac47cc6cb9c63a6429009efb781bc3728cfd767fa059a46e9960846a41f393` / 47 entries / CRC PASS / Manifest45/45**. 작은 검토 `LIMITLESS_VENOMSNAKE_ISSUE97_2POSE_REVIEW_ONLY_v2_20261110.zip` **908,035bytes / SHA256 `9a6b0315fd66eb8a66992085c4a7bbcfb7558759e00dab9a3de54050efe3cc73` / 16entries / CRC PASS / Manifest14/14**. ChatGPT Library **`/LIMITLESS_Art_Delivery/VenomSnake_Issue97_Continuity_v2_20261110/`**에 ZIP2/신규PNG2/8FPS 기존·수정 GIF4/비교판2/32px 가독성/512셀 전체8 시트 **12파일 저장 성공**. 사용자 F: 로컬 자동복사 및 Github 바이너리 Push0.
- **8FPS**: 각 GIF 네 프레임 120/130/120/130ms = 평균8FPS. 128·40·32 오프라인 동배율 비교와 512 마스터시트 4×2 참고. **현행 MonsterDefinition 32×32/4열/각4/8FPS/`sourceFacesRight=0` vs 신규 우향 원화 차이 미해결**; 실제 PPU/Pivot/visualSize(0.9,0.75)/Idle복귀/독·AI·Hit, Unity6000.6.5f1 격리 QA 전 **`NOT_UNITY_APPLIED`**.
- **최종 상태:** `VENOMSNAKE_ANIM8_CONTINUITY_V2_TARGETED / FILE_TECH_PASS / IDLE4_KEEP / USER_ANIM_VISUAL_APPROVAL_PENDING / 32PX_IN_GAME_NOT_VERIFIED / NOT_UNITY_APPLIED`. 승인 v3·기존 8원본·공식 아트·#95 NPC·Unity/Scene/Prefab/MonsterDefinition/GUID/meta/Save/UserData/main 전부 변경0; main commit/Push/merge 금지. 다음: 대표 128/40 GIF 미술 검토 → 승인 후 Codex 최소 격리 DeltaQA; #96 HP/MP 및 #95 NPC 후속은 별도.

## 2026-11-10 / Issue #97 VenomSnake v3 → 신규 Idle4+Attack4 8프레임 파일럿 실제 납품 (최신)

- **바울 대표 승인 v3 원화 유지:** `VenomSnake_KeyArt_v3.png` **1254×1254 RGBA / SHA256 `7001d199b279cb8e541fc603bd62351ab460d3b44da91bc91a2d65dc099f8fd0`** BYTE_KEEP, [#43 사용자 최종 승인](https://github.com/HappyPaul812/Project-Limitless/issues/43#issuecomment-6758854877). 이번 8프레임 후보는 원본 승인이 아니라 **애니메이션 신규 미술 승인 대기**.
- **#97 정식 보고서:** [VenomSnake Anim8 독립 8프레임 납품·QA](../../Renewal_20261110_Issue97_VenomSnake_Anim8_ArtPilot_Delivery.md), 브랜치 `docs/art-renewal`, **문서 commit `bf7f05865eda6db5c6fc18cc8a1fa9b9efb52243`**. ChatGPT 내 독립 생성 원화 **1254² 8장**에서 각각 **512×512 RGBA 마스터 Idle4 + Attack4 총8장** 변환. 8개 SHA 모두 고유; 셀 512 크기 시트 4열×2행 **2048×1024**, Idle/Attack별 4열×1행 **2048×512**; 128·40·32 참조 시트·8FPS GIF·원본 대비 비교판·SourceDeclaration/SHA Manifest 포함.
- **실물 Full ZIP** `LIMITLESS_VENOMSNAKE_ANIM8_ISSUE97_20261110.zip` **29,495,533 bytes / SHA256 `3baee658437ba56fb0becd59211b1ac1440456848b78e06e7c2fd0072d7fabdb` / 47entries / CRC PASS / Manifest45/45**. **간편 ZIP** `LIMITLESS_VENOMSNAKE_ANIM8_ISSUE97_DELIVERY_ONLY_20261110.zip` **12,586,609 bytes / SHA256 `07f5922d89078b869b95abcb165a3f66355cc49a9ea63667f631c438bad74256` / 39entries / CRC PASS / Manifest37/37**. ChatGPT Library `/LIMITLESS_Art_Delivery/VenomSnake_Issue97_Anim8_20261110/`에 통합 ZIP2·Master sheet3·프레임 PNG8·GIF4·비교3 **20파일 업로드·재목록 확인**. Windows F: 자동복사·Github 바이너리 Push0.
- **8FPS 정확도:** GIF 10ms 한계 때문에 120/130ms 교대하여 4프레임=500ms 평균 정확8FPS, 실제 디코딩 PASS. Idle 실루엣 IoU 0.825~0.875, Attack 준비→돌진 0.690 / 타격→복귀 0.664로 **목·턱·코일 모델 연속성 미술 검토 대기**. 생성 소스 일부의 1254 캔버스 하단 접촉을 512 출력안전여백으로 가렸어도 원본의 잘린 체형이 복구됐다고 보증하지 않음.
- **현재 게임과 미연결:** 원격 MonsterDefinition `04_VenomSnake.asset` 기존 32×32/4열/각4/8FPS 및 **sourceFacesRight=0**, visualSize(0.9,0.75). 신규 후보 512 마스터·128 참고 이미지는 **우향**, 실제 32px PPU/Pivot/Flip/Hit/독·AI·Idle 복귀 Unity 검증 `NOT_VERIFIED`. 게임 원본 Unity6000.6.5f1/MonsterDefinition/AI/독/드롭/Save/UserData/main 변경0, main 직접 Push·병합 금지.
- **판정:** `VENOMSNAKE_ANIM8_ART_CANDIDATE / 8_FRAMES_FILE_TECH_PASS / USER_ANIM_VISUAL_APPROVAL_PENDING / NOT_UNITY_APPLIED`. 대표의 애니메이션 시각 승인 후에만 Codex 격리 Unity Delta QA. 이번 NPC 추가 제작 없음. 이미 납품한 #95 PNG2는 미술 승인 대기, #96 HP/MP 2아이콘은 #97 뒤 소량 차례로 인계.

## 2026-11-10 / Issue #43 최종 승인 + Issue #95 Eldiran NPC 2종 신규 정지 시안 납품 (최신)

- **바울 대표 최종 승인:** VenomSnake v3 **`USER_ART_APPROVED_AS_IS`**, 원본 1254×1254 RGBA SHA256 `7001d199b279cb8e541fc603bd62351ab460d3b44da91bc91a2d65dc099f8fd0` 그대로 고정. [Issue #43 실제 승인 기록](https://github.com/HappyPaul812/Project-Limitless/issues/43#issuecomment-6758854877). `NO_CHANGE_NEEDED / NOT_UNITY_APPLIED`. 40px 미세 독니/왼쪽 alpha=1×25 잔여를 알고도 원본 유지. Idle/Attack 양산·Unity 적용 승인 아님.
- **Issue #95 신규 실물 2종 완료:** [OGA06·OGA16 납품·QA 보고서](../../Renewal_20261110_Issue95_OGA06_OGA16_OriginalStaticNPC2_Pilot_Delivery.md), 브랜치 **`docs/art-renewal`**, 실제 보고서 **commit `d9f60fe39aab52416fc236b222a3527d129a717e`**. **치유사 OGA06** 512 RGBA SHA256 `67aef89677e9b9f174f30b2c2a9e854eaee4e61814774402bd94a18691bd401f`, **은행 안내인 OGA16** 512 RGBA SHA256 `1199c57d3c279b51af83452c8b580814d6456417ea8e3f3b83ea9fdc6c5f8dcd`.
- **ZIP** `LIMITLESS_ELDIRAN_NPC_OGA06_OGA16_ORIGINAL_PILOTS_20261110.zip` **569,127 bytes / SHA256 `89088854c3965299a206b9123e56c9ae072ced885731083e37a2347413e6c885` / 18 entries / CRC PASS / Manifest 16/16 SHA+bytes PASS**. 신규 독립 SVG2→투명 PNG2, 128·40px 실제 축소, 과거 미승인 OGA03/09 실제 콘셉트 원본 바이트보존과 동512 스타일비교판, 밝음/어두움/마을 비교판, QA/SourceDeclaration/DesignNotes/SUMS 포함.
- **실물 전달:** ChatGPT Library **`/LIMITLESS_Art_Delivery/Issue95_Eldiran_NPC_20261110/`**에 ZIP + PNG2 + 스타일·크기/배경 비교 3 + 40px2 **8개 파일 저장**. 사용자 PC F: 자동저장·Github 바이너리 Push 없음.
- **원래 NPC 코드 규격 확인:** `starter-village-healer` → `VillageNpcSprites/Eldiran/OGA06_Healer` (safezone-catacomb-healer/arbel-healer도 재사용), `starter-village-bank` → `VillageNpcSprites/Eldiran/OGA16_Bank` (arbel-pet-management도 재사용). 현행 .meta는 양쪽 **PPU28/하단 Pivot(0.5,0)/Point**, OGA06 GUID `a1060000000000000000000000000003`, OGA16 GUID `a1160000000000000000000000000006`. **실제 원본 PNG 바이너리는 GitHub fetch에서 디코딩 실패** → 기존 PNG 실크기·게임내 동배율 비교 **PENDING**, 512 마스터를 PPU28로 그대로 Import 금지.
- **상태:** `OGA06_OGA16_2_NEW_ART_PILOTS_FILE_TECH_PASS / USER_ART_REVIEW_PENDING / IMPORT_SIZE_SPEC_PENDING / NOT_UNITY_APPLIED`. 기존 OGA03/09/20 미승인 원화, 공식 몬스터/펫/환경, NPC stable ID/상호작용/Quest/Collider/Prefab/Scene/Save/UserData/원본 Unity 6000.6.5f1/main 모두 변경0. main 직접 commit·Push·merge 금지.
- **#96 HP/MP 물약:** 과거 원본 좁은 범위 재탐색 **NOT_FOUND 확정 전**, 새 아이콘2 제작하지 않음. 후속은 사용자의 NPC2 미술 결정 뒤 격리 Codex에서 원본 스프라이트 규격 및 실제 표시만 최소 검증(기존 원본/코드 보호).

## 2026-11-10 / Issue #43 / VenomSnake v3 x0 알파·40px 최종 표적 검수 — 원본 KEEP (현재 최신)

- 근거: [Issue #43 최신 총괄 지시](https://github.com/HappyPaul812/Project-Limitless/issues/43#issuecomment-6757398584) 및 Codex 단일 포즈 기술·미술 PASS 권고. [정식 NO_CHANGE_NEEDED 보고서](../../Renewal_20261110_Issue43_VenomSnake_v3_Final_Alpha40_QA_KEEP.md) / **docs/art-renewal commit `13dab8f4da1d28be2dd4220580374497b02ab423`**.
- 기준 원본 v3 **1254×1254 RGBA / 2,285,408 bytes / SHA256 `7001d199b279cb8e541fc603bd62351ab460d3b44da91bc91a2d65dc099f8fd0`** 정확한 바이트 보존. 원본 x=0 알파>0 **25픽셀**, 그 값 **모두 1/255**, 알파>1 및 알파>8 **0**이어서 시각적으로 유의한 잔상/잘림 아님. 따라서 **별도 보정 PNG 미제작 · NO_CHANGE_NEEDED**. 40px 우향 머리·벌어진 입/S자 코일 유지, 개별 독니의 뭉침은 소형 축소의 한계로 판단; 전체 재작화/입모양 수정0.
- 실 ZIP **`LIMITLESS_VENOMSNAKE_ISSUE43_KEEP_NOCHANGE_20261110.zip`**, **3,318,345 bytes**, SHA256 **`8c6871ec0cdaa452dd9000b95ac2dfce95c52b798b0925a7e683aa273c47ca80`**, **13entries/CRC PASS/Manifest11/11 SHA PASS**. v3 PNG 원본·512/128/40 실제 OFFLINE 좌우 동일원본 KEEP vs NO_CHANGE 보드·40px 밝음/어두움/숲·알파진단/QA/DesignNotes/SUMS. 원본처럼 보이게 한 가짜 v4 후보 없음.
- 파일 7개 ChatGPT Library **`/LIMITLESS_Art_Delivery/VenomSnake_Issue43_FinalKeep_20261110/`** 저장. 사용자 F: 자동 복사 없음, GitHub에 ZIP/PNG Push 없음.
- **종료:** `VENOM_SNAKE_ART_CANDIDATE_FINALIZED / NO_CHANGE_NEEDED / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED`. Codex 후보 PASS는 바울 대표 승인과 별개. 실제 Unity PPU/Runtime 검증0. **Issue #95 OGA06·OGA16 NPC 제작은 바울 대표 뱀 최종 승인 후 다음 턴**, 이번 NPC0. **Issue #96 물약 HP·MP는 Codex 기존 이미지 원본탐색 NOT_FOUND 확정될 때에만 별도 2아이콘 제작**, 현재 제작0.
- 기존 MonsterDefinition/AI/독/드롭/Spawn/Quest, 승인 아트/Unity6000.6.5f1 원본/Scene/Prefab/Save/UserData 및 main 변경0, main 직접 Push/병합 없음.

## 2026-11-10 / Chapter1 VenomSnake 단일 포즈 후보 정리 — Issue #43 (현재 최신)

- **실물 원본 v3 확보·SHA 검증:** `VenomSnake_KeyArt_v3.png` **1254×1254 RGBA / 2,285,408bytes / SHA256 `7001d199b279cb8e541fc603bd62351ab460d3b44da91bc91a2d65dc099f8fd0`**. 과거 #43 Codex 정적 1포즈 **PASS 권고**(사용자 최종 미술 승인 별개). v3 **원본 바이너리 수정0**. v1 미술 DISCARDED, v2 32×32 20프레임 HOLD/비교 참고만.
- [신규 v3 단일 포즈 마감 보고서](../../Renewal_20261110_VenomSnake_v3_SinglePose_Closeout_Issue43.md) / `docs/art-renewal` 실제 보고서 commit **`f8dabb66a787ec6cc4d8dc89c6ecb22291a5ff4c`**. 실물 **`LIMITLESS_VENOMSNAKE_SINGLEPOSE_CLOSEOUT_20261110.zip`** **3,619,505bytes / SHA256 `5c708234539a7751c1646508feb5fc66e8a5e11439b222494145e99923980b8b` / 14 entries / CRC PASS / Manifest 12/12 + SHA256SUMS 13/13 PASS**.
- **납품 파일:** `Candidate/VenomSnake_KeyArt_v3_FINAL_CANDIDATE_SOURCE_KEEP.png` SHA=원본 v3 SHA (바이트동일). 512/128/40 OFFLINE 투명 축소 PNG·v2 Idle00 실물 32px vs v3 비교판·어둡고 밝은 단색/숲색 가독성 판. ChatGPT Library **`/LIMITLESS_Art_Delivery/VenomSnake_Issue43_20261110/`에 ZIP·PNG·비교판 6파일 저장**. GitHub 바이너리/사용자 F: 자동복사0.
- **투명 알파 경고:** 원본 x0 경계 알파 25px 유지, 역사 소형 알파군집 548건은 별도 측정기준. 이번 알파>0 8연결 컴포넌트 184개(면적1~4px 176개) 확인. **원본 alpha 수정/재작화 완료라고 주장하지 않음**. v3 입·독니의 강한 위협감은 대표 최종 미술 판단사항. 실제 40px 비늘 디테일은 축소로 제한, Unity 실제 PPU/Runtime 미검증.
- **이번 턴 NPC OGA06 치유사·OGA16 은행 안내인 신규 제작0.** 다음 턴에는 최소 투자 NPC 2종 착수 가능(뱀 최종 승인·게임적용 자동 승인 의미 아님). Idle/Attack 전체 모션0; VenomBee/Spider/WolfBearFox/공식 Ch2 몬스터·보스·승인 환경·Unity/Scene/Prefab/Quest/Save/UserData/main 변경0, Push·병합·본게임 적용 금지.
- **상태:** `VENOM_SNAKE_ART_CANDIDATE_FINALIZED / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED`.

## 2026-11-03 / Issue #63 / VenomBee Sting·Recover 2개 신규 원화 후보 실제 납품 — 최신

- [Sting·Recover 2포즈 제작·검수 보고서](../../Renewal_20261103_VenomBee_StingRecover_TwoPose_TargetedArt_Delivery.md), 브랜치 `docs/art-renewal`, commit **`bd8957d584d31aab23de77230c84e387cfed4500`**. [Issue #63 Codex 153 PASS 타이밍](https://github.com/HappyPaul812/Project-Limitless/issues/63#issuecomment-6599482389) 및 [기획 후보 A 판정](https://github.com/HappyPaul812/Project-Limitless/issues/63#issuecomment-6599597527) 확인. **후보 A는 격리 코드/타이밍만 PASS, 본편 적용·실타깃 접점·아트 승인 전부 별개**.
- **새 실물 ZIP** `LIMITLESS_BEE_STING_RECOVER_NEW_20261103.zip` **4,086,641 bytes / 24 entries / CRC PASS / SHA256 `b05fcbd17572863494216499dc2befa0806361742d3c67f7866f5b871cef2c9e`**, 내부 Manifest 22/22 파일별 bytes+SHA PASS, `SHA256SUMS.txt`, `QA_Results.json`, `SourceDeclaration.md`. 현재 ChatGPT 파일로만 제공, 사용자 F: 자동 복사·GitHub 바이너리 Push0.
- **새 후보 PNG 실제 픽셀 변경:** `Sting` 512 RGBA 마스터 SHA **`1d0c5c8d8653db3e1023bcd1655181fae0e3110a18b9b25ceb00a92aa59b95a8`**, 315×253 PNG SHA **`a10fefc6db6ff2289d298ab8b3def2263283eb163d946e7b2cd7641428485de8`** (이전 Sting `391ed94e...`, RGBA **35,668px** 다름). `Recover` 512 SHA **`5206076f556c23636b165b42a6b3555c2875b0f0b39539c4089887baa43b18ef`**, 315×253 SHA **`c5792c1c7c5f1b3be788dea96b013865f7f42162ca67e7d85d09add65bf9bb25`** (이전 Recover `2afc69e8...`, RGBA **40,725px** 다름). 새 생성 원화 1399×1124 2개를 원본바이트 포함한 채 비율유지 크롭/축소; 기존 프레임 색바꿈·재포장 아님.
- 128/40px 원 종횡비 보존 PNG·기존vs신규 비교판, **10FPS GIF 두 개(각10슬롯×100ms)**/후보A 피해0.25초(index02)·+X 공격방향 타임라인 포함. **주의: GIF는 기존 Prepare를 00·01, 새 Sting을 02·03, 새 Recover를 04–09에 반복배치한 오프라인 검토판이며, 실제 새로운 Attack10 10장 완성 아님.** 가시알파 315×253 캔버스 네 변 접촉0.
- **보호:** 기존 정상 Idle2·Prepare·이전 Sting·Recover 및 10/29 신규 Idle10+Attack10 전체20 SHA·바이트 보존; Owl/유기형 Spider(v5/Idle8/Walk8 승인·접지 별도)·공식 Ch2 몬스터·Wolf/Bear/Fox·Unity/Scene/Prefab/MonsterDefinition/GUID/meta·Spawn/AI/독/Drop·Save/UserData·main 변경0. 기존 PilotBee OpenGameArt BY3.0 vs 원본 LICENSE BY4.0 **`RIGHTS_HOLD`**.
- **핵심 미술 판정:** 새로운 Sting+X 찌르기 의도는 생겼지만 신규 Recover와 기존 Prepare 사이 **복부/날개 뿌리/다리의 모델 동일성·모션 연속성 불충분**. 새 아트 파일 기술 PASS만, **`ART_REVISE / KEYPOSE_CONTINUITY_HOLD / TARGET_CONTACT_NOT_VERIFIED / USER_ART_APPROVAL_PENDING / NOT_COMBAT_READY / NOT_UNITY_APPLIED`**. 바울 대표 실물 시각 판단 후 필요시 두 포즈만 추가 표적작화; 20프레임 재양산·제품 반영 금지.

## 2026-11-03 / Issue #60 — Organic Spider Walk8 4프레임 캔버스 끝단 교정 (현재 최신)

- **최신 Codex 실제 결함**: [#60 경계 잘림 검수](https://github.com/HappyPaul812/Project-Limitless/issues/60#issuecomment-6595712350) / [기획 4프레임 표적 범위](https://github.com/HappyPaul812/Project-Limitless/issues/60#issuecomment-6595844892). 원본 승인 v5 `c600cd2264f6a0323771288666d16b49aa213ad938036d0746ed6f7f1d50adb9`·기존 Idle8 **바이트 불변**.
- [실제 Walk8 수정/검수 보고서](../../Renewal_20261103_ForestSpider_Walk8_EdgeCorrection_CodexFollowup.md) `docs/art-renewal` **commit `edd38a33dd48e9c42e868368c29945d8d45117bc`**. 바로 이전 6프레임 수정본 `LIMITLESS_WALK8_FIX.zip`에 새 **캔버스 경계 잘림** 발생했으므로, **이번 수정은 Walk01/02 오른쪽, Walk06/07 왼쪽의 발 끝 네 프레임만** 대상. 기존 Walk00·03·04·05 **모두 정확한 SHA·픽셀 KEEP**, 승인 원화/Idle8도 보호.
- **신규 ZIP 실물** `LIMITLESS_WALK8_EDGE_FIX_20261103.zip`: **4,431,916 bytes / SHA256 `771bd1813608aa3e350c6124ab0d43293c6d2988b1833014da64484d5272c8da` / 20 entries / ZIP CRC PASS / Manifest18/18 PASS**. 512 RGBA Walk8 PNG, 4×2(2048×1024) 시트, 10FPS(8×100ms) GIF128/40, 4문제부위 확대 Before/After, 128/40 전후판·지지/스윙 **계획표**, 개별 SHA/픽셀 변경 QA. **지정 경계 알파:** 01 26→0, 02 30→0, 06 58→0, 07 26→0. 01/02/06/07 변경 RGBA픽셀 8813/9413/10604/10446.
- 실물 다운로드 오류에 대비한 [로컬 Codex 재현 Python 스크립트](../../Walk8_EdgeContact_Rebuild_20261103.py), `docs/art-renewal` **commit `8a6c16c068e71e57341e9a457583678dce0f60e1`**. 기존 검증 ZIP 두 개를 읽기전용으로 사용해 사용자의 격리 Temp에 4프레임·시트·GIF 출력. 파일이 없으면 추정 금지. 사용자 F: 자동 복사/원격 바이너리 업로드 없음.
- **판정** `WALK_EDGE_CLIP_FILE_TECH_PASS / IDLE8_KEEP / V5_STATIC_APPROVED / WALK_GAIT_ART_REVIEW_PENDING / ACTUAL_GROUNDED_FOOT_LOCK_NOT_VERIFIED / UNITY_NOT_TESTED`. 사각형 알파 통삭제·원화 전신 축소 아님; 다리끝의 국소 리매핑/곡선테이퍼, 독립 IK나 자연스러운 보행까지 보증하지 않음. 다리 접지/40px 실제 시각 QA는 Codex 격리 후 대표 승인 필요. Attack8/Shoot8 신규0, Bee 신규0, PilotBee 권리 HOLD, Ch2 공식몬스터·펫 Wolf/Bear/Fox·Ch4 메카닉 v3·Unity/Scene/Save/UserData·main 미변경. 본게임 적용·Push/병합 금지.

## 2026-11-03 / Issue #60 유기형 ForestSpider Walk8 국소 수정 6프레임·10FPS 검토 (현재 최신)

- **승인 원화 v5 고정:** `ForestSpider_Organic_v5_FORELEG_CONTOUR_ALPHA_512.png` SHA256 **`c600cd2264f6a0323771288666d16b49aa213ad938036d0746ed6f7f1d50adb9`** 바이트 불변. Idle8은 Codex의 **`KEEP_CANDIDATE`** 판정 유지하며 원본 파일 모두 변경0.
- [Walk8 표적보완 통합 보고](../../Renewal_20261103_ForestSpider_Walk8_Targeted_Delta_Review.md) `docs/art-renewal` commit **`ae465f35460acc9faab935d3e6b5f7c55fab41d7`**. 채팅 다운로드 실패 대비 **[GitHub 텍스트 재현 스크립트](../../Walk8_Targeted_Rebuild_20261103.py)** commit **`7744145c3921a3076ee45b01eb506635264e1b6c`**. 이 스크립트는 Unity Assets가 아닌 Codex 격리 Temp에서만 사용. 사용자 Windows F: 자동 다운로드/게임 원본 업데이트를 주장하지 않음.
- **실 ZIP** `LIMITLESS_WALK8_FIX.zip` **4,687,734 bytes / SHA256 `d840e5ddd8ac2666e4b0c7a9f4b2d0bdfc688b5ff03e01a0019ba7808d6b86b8` / 18 entries / CRC PASS / Manifest 16/16 SHA PASS**. `Walk00`, `Walk04` 기존 SHA 바이트 동일, 나머지 **Walk01·02·03·05·06·07 6개 파일만 픽셀 변형**. 8개 전부 512×512 RGBA, Sheet **2048×1024 4×2**, GIF128/40 **각 8프레임×100ms=기존 게임 10FPS 정확**. 128/40 Old/New 실제 비교판 + 지지/스윙 표시 계획도 + 픽셀별 변경량 CSV/QA/Manifest.
- **Codex 최종 3ZIP 검사 근거**: [#60 검수](https://github.com/HappyPaul812/Project-Limitless/issues/60#issuecomment-6594793586), [기획 후속 지시](https://github.com/HappyPaul812/Project-Limitless/issues/60#issuecomment-6594918071). 기존 파일럿의 Idle `KEEP_CANDIDATE`, Walk `WALK_CONTACT_HOLD` 분리. 이번 것은 발끝/무릎 **서로 다른 국소 픽셀 워프**로 스윙 위치를 강화했지만 완전 수작업 8다리 독립 IK/발 지면 고정까지 검증한 것이 아님. **`WALK_TARGETED_FILE_QA_PASS / WALK_GAIT_ART_REVIEW_PENDING / ACTUAL_CONTACT_NOT_VERIFIED`**; 미술 PASS로 승격 금지. 반복 같은 방식으로 실패하면 다리별 레이어·관절 작화로 제작 방식 전환 필요.
- 공격·발사 신규 Attack8/Shoot8 0. VenomBee 신규 작업0, 기존 Idle10+Attack10=20 및 키포즈5·출처 CC BY3/4 충돌 HOLD 유지. Chapter2 공식 몬스터·보스·Wolf/Bear/Fox·기승인 환경/NPC·Chapter4 메카닉 Spider·Unity/Scene/Prefab/GUID/meta·MonsterDefinition/Spawn/AI/독/Drop·Save/UserData·main 변경0. **승인 필요:** 바울 대표 Walk8 모션 미술 판정 및 Codex 실제 Unity 10FPS·PPU256 접지 격리 QA 후에만 후속 Attack8/Shoot8 검토.
 
## 2026-11-03 / 신규: 유기형 Spider v5 승인 후 Idle8·Walk8 16프레임 파일럿 / Bee 표적 계약 HOLD (최신)

- 바울 대표 **ForestSpider Organic v5 원화 최종 미술 승인** [Issue #60 댓글](https://github.com/HappyPaul812/Project-Limitless/issues/60#issuecomment-6593591885). 승인 원화 `c600cd2264f6a0323771288666d16b49aa213ad938036d0746ed6f7f1d50adb9` **바이트 보존**, 원화 재작업 0. 승인 범위는 **정지 원화**로 신규 모션 품질·Unity 본편 적용 승인 아님.
- [신규 아트 제작 통합 정식 보고서](../../Renewal_20261103_OrganicSpider_IdleWalk16_VenomBee_Target_Preflight.md), 브랜치 `docs/art-renewal`, commit **`41e3672b10861d684d5075850ff154ba239e16cc`**. 새 `Spider/Idle` 8 PNG/ `Spider/Walk` 8 PNG **총16개 512×512 RGBA**, 각 4×2 Sprite Sheet(2048×1024), 128px·40px 오프라인 ContactSheet, 8FPS(임시)와 10FPS(현행 계약) 검토 GIF. **Idle00 원본 v5 바이트 동일**; 다른 프레임은 다리 끝/무릎 구역의 국소 왜곡 시뮬레이션 후보. 실제 독립다리 수작업 재작화/IK·접지 확인은 아직 **`MOTION_ART_REVIEW/REVISE_POSSIBLE`**, PNG/CRC 기술 PASS와 구분. 원게임 `forest_spider` 4모션 각8PNG/10FPS/우향/PPU256·scale0.7 기준 그대로, Attack8/Shoot8 **신규 제작0**, Unity 적용0.
- 실제 분할 ZIP: `spider_motion.zip` **7,953,765bytes / 33entries / SHA256 `d4c7c73a7c830f2e7884a664ec45759b673434ed5d70fcc49fc52458ea4524db` / CRC/독립 Manifest31/31 PASS**. `bee_target.zip` **709,946bytes / 9entries / SHA256 `450b78e4c68b812afff4f9b30d6ff0d54a5d74cb898feb5770cc308a0e9d7bd0` / CRC/독립 Manifest7/7 PASS**. 합본 `limitless_motion_full.zip` **8,666,252bytes / 41entries / SHA256 `f7264dae1a585a9670624149e1c72dd622e6e48674ce0c664064241dc50c53d1` / CRC/Manifest37/37 PASS**. ChatGPT 파일 링크로만 제공, 바울 대표의 Windows F: 자동 복사·원격 PNG/ZIP Push0.
- VenomBee는 Codex #82에서 Sting 침끝 **우하향** 관찰·공격 전열/후열의 실제 표적 좌표/접점/몸 이동 **NOT_VERIFIED**. `Bee/VenomBee_Attack_Target_Storyboard_TEST_ONLY.png` 1장 + 이전 실제 Attack3/정상 Idle2 원본 바이트 보호만. 테스트 타깃은 가상 오른쪽 표적이며 실제 Runtime 타격 성공 주장이 아님. **신규 Bee Attack PNG0**, 기존 Idle10+Attack10 전체20원본 변경0, `TARGET_CONTRACT_HOLD / MOTION_CONTINUITY_HOLD / FULL_COMBAT_NOT_READY`. PilotBee CC BY3.0/4.0 출처 불일치 `RIGHTS_HOLD`.
- 기존 Chapter2 공식 몬스터·보스/환경, WolfBearFox, Ch4 기계형 Spider v3 ARCHIVE_ONLY·NPC, Unity/Scene/Prefab/GUID/meta/MonsterDefinition/Spawn/AI/독·Drop·Save/UserData·main **원형 보존**. `SPIDER_16_FILES_TECH_PASS / SPIDER_MOTION_USER_REVIEW_PENDING / BEE_TARGET_CONTRACT_HOLD / NO_PRODUCTION_APPLY`. 후속 Codex **읽기전용 실제 공격 대상/접촉점·Spider 40px 8다리 접지/10fps** 검증 → 표적확정 뒤에만 Bee Sting/Recover 추가 포즈 별도 작업.

## 2026-11-03 / Issue #60·#63·#81 마지막 표적보완 — Spider v5 윤곽 알파 + Bee Attack 신규3 (현재 최신)

- **정식 보고서**: [Renewal_20261103_Issue81_FinalContour_And_RearSting_Pose_Review.md](../../Renewal_20261103_Issue81_FinalContour_And_RearSting_Pose_Review.md), 브랜치 `docs/art-renewal`, **commit `dfecd1ed6e9a0782ab140fd731bdbf56be013a79`**. Codex [#81 후속 실제 알파 검수](https://github.com/HappyPaul812/Project-Limitless/issues/81#issuecomment-6591984789) 및 [기획 판정](https://github.com/HappyPaul812/Project-Limitless/issues/81#issuecomment-6592162086)에 따른 표적 수정. 새 v5 및 Bee3 원본 20/Idle2 기존 SHA 보호.
- **새 ZIP 실제 생성·검사** `LIMITLESS_ISSUE81_FINAL_TARGETED_20261103.zip` **2,443,598bytes / 29entries / CRC PASS / SHA256 `53e280ffe499049dc7544e436bbc471c3de00ea9df81975988fe81220e28fb46`**, 내부 Manifest 27개 전체 SHA PASS. 채팅 다운로드만, Windows F:에 자동 저장되지 않았고 GitHub에는 Markdown만 커밋.
- **Spider** 승인 유기형 `ForestSpider_Organic_v4_ALPHA_EDGE_CANDIDATE_512.png` SHA `c9eedca2634baaae41b53af26f5c26e18b1abe3be7fe15fe35a717d0a7e8378d` 바이트 보존. 신규 `ForestSpider_Organic_v5_FORELEG_CONTOUR_ALPHA_512.png` 512 RGBA SHA **`c600cd2264f6a0323771288666d16b49aa213ad938036d0746ed6f7f1d50adb9`**, RGB 전262144픽셀 변경0, **알파380픽셀만 감소/증가0**, 변경 bbox x23..72/y341..388. 앞다리 끝의 실제 곡선 윤곽을 따라 행별 마스크·경계1~2px 완충; 사각형 일괄삭제 안 함. v4/v5 부위4.8배·512/128/40·밝음/어둠/**합성 가상 숲바닥** OFFLINE 비교. 실제 Field03 배경·Unity PPU/최종 시각 PASS **NOT_TESTED**, 바울 대표 알파 마감 검토 대기. 신규 Spider32프레임0, 메카닉 Spider Ch4 ARCHIVE_ONLY.
- **Bee** 기존 Idle2, 기존 Attack3, 전체 오프라인 Idle10/Attack10 **20프레임 그대로 보존**. 신규 독립 원화 Attack3 `Prepare` SHA `e337921236b7b947f92bbb5d88824bc6729d6668a050a85fc2f519ff4df26212` (변경 RGBA37807px), `Sting` SHA `391ed94e50ffc4ddcf3bc4442e9913e0b947cc9d5d9a57aaf865f46556e021ce` (31970px), `Recover` SHA `2afc69e803334b1ededdadb39e786f297d8fe3d9918e72997943c9f1593c740e` (39037px). 315×253 RGBA 유지, 128/40 비율보존, 이전/신규 실제비교판과 **3포즈/100ms=10FPS 검토 GIF**. **우향 머리+좌측 뒤쪽 독침은 '후방 찌르기' 후보**일 뿐, 기존 우향 적을 공격하는 표적/좌우 flip/타격 타이밍 **미해결**, 관절 시간 연결 `REVISE`, `NOT_COMBAT_READY`, 사용자 최종 승인 필요. 신규20프레임 전체 양산0.
- **권리·보호** 기존 PilotBee 웹 CC BY3.0 vs 내부 CC BY4.0 불일치 미해결. 원본 Unity/MonsterDefinition·Spawn/AI·독/드롭·Sprite GUID/meta·Scene/Prefab·Save/UserData, 기존 승인 Ch2 몬스터/보스/펫 WolfBearFox/환경/NPC, main 불변. `OFFLINE_TECH_PASS / SPIDER_ALPHA_VISUAL_REVIEW_PENDING / BEE_REAR_STRIKE_ATTACK_HOLD / MOTION_CONTINUITY_REVISE / NOT_UNITY_APPLIED / MAIN_UNCHANGED`.
- **다음 최소 검사** 바울 대표 오프라인 비교를 보고 표적 알파 여부 판정; Codex 기존 실제 Field03 지면에서 v5 경계 및 10FPS 공격 표적 방향을 **격리·읽기전용** 검수. 제품 교체·main 병합은 대표 별도 승인 전 금지.

## 2026-11-03 / Issue #60·#63·#81 — 실제 신규 Spider 알파 / Bee 새 5포즈 (최신 후속)

- **정식 증거 보고서:** [Renewal_20261103_Issue81_SpiderEdge_BeeNew5_ActualArt_Delivery.md](../../Renewal_20261103_Issue81_SpiderEdge_BeeNew5_ActualArt_Delivery.md). 최초 생성 commit `b39401dd7f53a2ef6f8221b57518605350a163cf`, 검증된 Sting SHA 정정 후 최종 commit **`6bde32ddbcf745a8eb0b95fbaa53e0d5a7f65e3b`**. 기존 11/03 초안(Bee PNG5/GIF2 SHA7/7 동일보존)과 달리, **실제 NEW PNG5 파일 모두 새 SHA이며 기존 그림과 픽셀상 자세 변화가 있음**. 이 최신 기획 주문은 전투 교체가 아니라 후보 아트 표적수정.
- **실 납품 ZIP** `LIMITLESS_ISSUE81_ART_DELTA.zip` **2,444,044 bytes / SHA256 `d3ac1c2137a150e0b883e8fe3b236e71575915758620949ee8c84d8ceb1c1955` / 35 entries / CRC PASS**, Manifest/SHA256SUMS, OFFLINE PNG/ROI/검토 GIF 포함. 현재 ChatGPT 파일로 제공, 사용자의 Windows `F:\Downloads` 자동 복사 및 GitHub PNG/ZIP Push는 미수행.
- **Organic Spider** 기승인 디자인 v3 `52d2e5fbf0090bf9925cd2fc295df1afd1e20ad6f1368dac10368d3e1fa8a137` 원본과 RGB 262144픽셀 전부 동일. **지정 x35..95, y304..353**의 회백색 앞다리 밑띠만 알파491픽셀 감소/증가0한 신규 `ForestSpider_Organic_v4_ALPHA_EDGE_CANDIDATE_512.png` SHA256 **`c9eedca2634baaae41b53af26f5c26e18b1abe3be7fe15fe35a717d0a7e8378d`**. 512/128/40 및 밝음/어둠/**합성 숲바닥** OFFLINE 비교. `TARGETED_ALPHA_TECH_PASS / USER_FINAL_ART_REVIEW_PENDING / UNITY_NOT_TESTED`. 신규32모션0, Ch4 메카닉 Spider v3 ARCHIVE_ONLY.
- **VenomBee** 종전 5키포즈 PNG 원본 `Bee/Old5_KEEP` 바이트 유지, 이전 Idle10+Attack10 20오프라인 PNG 별도 종전 ZIP 그대로 보호. **신규 Idle2/Attack3 총5 PNG**는 11/03 생성 원화 시트 분리/규격 배치: `Idle_Folded` SHA `d17114176c13c2911cd533a0e7a363a1f4ae2ca110b540bcec5d63a2aa941605`; `Idle_Spread` `d35f4583c0fa119396a40a6637f48b36b677fe00327640c655d86bde3dd47820`; `Attack_Prepare` `50c8047125e86bced17073fead14adaaa35545dea19beb9306f1c267481ea7e8`; `Attack_Sting` `17bd20da372f1453ec903228a0394148bf1a0000c3d6d714d0b2404c31863624`; `Attack_Recover` `9002a76ffa2b35b8aa34c35178e3cae4967992878e2df2b72db3e96e068d18be`. 5/5 기존 SHA와 다름, 실제 BEFORE/AFTER 보드·128/40 및 **10FPS 2/3키포즈 GIF** 제공. 새 독침벌 포즈 시트는 새 그림이지만 **우향 머리와 좌측 독침 공격축 충돌이 여전히 발생**, 실제 10프레임 연결·관절 대응 및 알파 외곽 검증 미완. `NEW_ART_DELTA_CONFIRMED / ATTACK_AXIS_ART_REVISE / RUNTIME_HOLD / FULL_COMBAT_READY_NO`. **금지: 전체20 재양산·기존 활성 Sprite 교체**.
- PilotBee 웹 CC BY3.0 / 동봉 CC BY4.0 버전 충돌 `RIGHTS_HOLD` 지속. 공식 Ch2 동일 Unity PPU 실비교 미실행(기존 Codex OFFLINE 근거와 구분). `main`, Unity/Scene/Prefab, Sprite GUID/meta, MonsterDefinition/Spawn/AI/독/Drop, Save/UserData, Wolf·Bear·Fox/승인 자산/NPC 기능 변경0.
- 다음: 바울 대표 **Spider 알파 최종 시각 승인** 여부 검토; Bee는 **실제 우측 공격축 독침·날개뿌리/다리관절**을 부분 표적 재작화한 후 Codex 격리 Unity/10fps·128/40 실제 재생 QA; 승인 전 본편 적용·main Push/병합 금지.

## 2026-11-03 / Issue #60·#63 — Organic Spider 최소 알파 마감 + VenomBee 전투 모션 준비 (현재 최신)

- [정식 통합 보고서](../../Renewal_20261103_OrganicSpider_FinalAlpha_VenomBee_MotionPrep_Review.md) `docs/art-renewal` commit **`73df96652499c471017a435550bfa0a24078a4b6`**. 원격 `main` 기준 `bfd281545632877325f5d21e04cefb924042c465`, 공통규칙·#60/#63/#65 최신 인계 대조.
- **실 ZIP** `LIMITLESS_Spider_AlphaFinal_Bee_MotionPrep_20261103.zip` **5,501,345 bytes / SHA256 `56f194561895ad875de3d89d75385471ce6709780d4fb52ad4fa82e222739f48` / 30 entries / CRC PASS**, Manifest 28/28. 대화 첨부 다운로드용, 바울 대표 PC F: 자동 저장이나 원격 PNG·ZIP GitHub 업로드 없음.
- **숲거미 유기형 외형 방향 승인** [#60 바울 대표 기록](https://github.com/HappyPaul812/Project-Limitless/issues/60#issuecomment-6495054916), 단 최종 알파/애니메이션/Unity 승인은 별도. 기존 채택 `ForestSpider_Organic_v2_CLEAN_ALPHA_512_RGBA.png` SHA `c949f37ad5511753b064b83d521e79bb76409b0427cd0abf0c9742d6d9d46661` 바이트 그대로 보존. 신규 `ForestSpider_Organic_v3_EDGE_FINAL_CANDIDATE_512_RGBA.png` **512 RGBA SHA256 `52d2e5fbf0090bf9925cd2fc295df1afd1e20ad6f1368dac10368d3e1fa8a137`**, 원본 RGB 262,144/262,144 동일·**좌전각 주변 알파282픽셀만 감소, 증가0**. 512/128/40 및 밝은/어두운/합성 숲바닥 OFFLINE QA 자료. `FILE_TECH_PASS / EDGE_ART_REVIEW_PENDING / UNITY_NOT_TESTED`, 새 32프레임 0. 이전 메카닉 v3 Ch4 `ARCHIVE_ONLY` 보존.
- **독침벌** 기존 오프라인 **Idle10+Attack10 총20 PNG** ZIP 실바이트 SHA20/20 새로 계산한 `Evidence/Existing20_SHA256_PRESERVE_REFERENCE.json` 제공. 기존 별도 Idle2+Attack3 5키포즈/10fps GIF도 바이트 보존. 기존20 ContactSheet, 5키포즈의 **종횡비 비틀지 않은** 128/40 비교판 제작. 우향 머리 vs 좌측 독침 / 6개 다리·날개 뿌리/몸통 축·회수/알파 문제 여전히 `MOTION_REVISE_CONTINUE / RUNTIME_HOLD / FULL_COMBAT_READY_NO`. 이번 새 Bee 키포즈 작화0, 전체20 재작업0. PilotBee 웹 CC BY3.0 / 원본 CC BY4.0 충돌 미해결.
- Ch2 공식 11~15 정확 경로/링크 제공 및 참고 보드(제품 Sprite 파일 아님), 온라인 실제 PNG 링크 뷰어 포함. **동일 Unity PPU·CombatSlot 40/128 공식 비교는 미검증**하여 `CH2_SAME_PPU_HOLD`. Codex 기존 로컬 공식5종 OFFLINE 보완판이 있지만 원격 이미지 바이트 직접 검증 불가.
- `USER_SPIDER_ORGANIC_DESIGN_APPROVED / ALPHA_FINAL_ART_REVIEW_PENDING / BEE_MOTION_PLANNING_READY / NO_UNITY_APPLY / MAIN_UNCHANGED`. 기존 Ch2 공식몬스터/보스/환경·Wolf/Bear/Fox·NPC·Unity·Save/UserData·MonsterDefinition/GUID/meta·Spawn/AI·독/Drop·Scene/Prefab 보호. 다음은 바울 대표 알파 후보 외형 및 Bee 포즈 방향 검토 → Codex 격리 PPU/Combat QA → 필요한 Pose·Alpha만 별도 표적수정 후 최종 제품교체 별도 승인. 일반 NPC polishing 후순위.

## 2026-10-29 / Issue #60 유기형 forest_spider v2 알파 매트 표적수정 — 현재 최신

- **정식 보고 문서** [Renewal_ForestSpider_Organic_v2_CleanAlpha_TargetedFix_20261029.md](../../Renewal_ForestSpider_Organic_v2_CleanAlpha_TargetedFix_20261029.md), `docs/art-renewal` commit **`525d542fd1a696942baa42f0dae974776f764e2b`**. 기존 유기형 v1 디자인 그대로 보존, 원본 `ForestSpider_Organic_v1_512_RGBA_CANDIDATE.png` SHA256 `692ee2a520c661f0ece5d9ba955d7de1ed32f3a44ed1fdc38d9d934b9e61e3c1`.
- **새 깨끗한 알파 후보** `ForestSpider_Organic_v2_CLEAN_ALPHA_512_RGBA.png` **512×512 RGBA / SHA256 `c949f37ad5511753b064b83d521e79bb76409b0427cd0abf0c9742d6d9d46661`**. v1 대비 **RGB 262,144/262,144 동일, 변경 RGB 0**, 알파 감소 32,433 pixel/증가0. 다리 사이 밝은 쐐기/하부 갈색 바닥 매트·오른쪽 잔상만 알파로 선택 제거. 털·이끼·거미줄의 원화 RGB 보존, 극세선 알파는 최종 미술 검토 필요.
- **실 ZIP** `LIMITLESS_OrganicSpider_AlphaFix.zip` 3,118,909 bytes / 18 entries / CRC PASS / SHA256 **`716a7f800a2cd43fa316eb280607b614112a818637aaed086a73f6e91b0372bf`**. 내부 Original_KEEP 원본/수정512·128·40 PNG/실물 v1-v2 비교/밝은·어두운·**가상 합성 숲바닥** 3배경 QA, Manifest 16개 파일 기록 + SHA256SUMS/QA_Results. **OFFLINE 파일 PASS**로 Unity GameView/실제 Field02·03, PPU256, Combat Slot과 최종 미술승인 **NOT_TESTED/PENDING**.
- **기존 메카닉 v3 → Chapter4 `ARCHIVE_ONLY`** 유지. Chapter1·2 기존 외부 Spider 32프레임(Idle8/Walk8/Attack8/Shoot8) 현재 게임 KEEP, **신규32프레임0**, 새 유기형 1포즈의 바울 대표 시각 승인 전 제작 금지. 기존 메카닉 v1/v2/v3, 공식 Ch2 몬스터·Wolf/Bear/Fox/환경, Quest·MonsterDefinition·Spawn·AI·독·Drop·Sprite GUID/meta, 원본 Unity/Save/UserData/`main` 변경0.
- **VenomBee** 기존 Idle10+Attack10 총20 PNG/5키포즈·마스터 원본과 SHA 보존, 기존 `MOTION_REVISE_CONTINUE / RUNTIME_HOLD`. PilotBee 웹 CC BY3.0 vs 패키지 CC BY4.0 출처 충돌 미해결, 신규 Bee 그림 제작0.
- 최종 상태 **`OFFLINE_FILE_TECH_PASS / ORGANIC_ALPHA_TARGETED_FIX / USER_DESIGN_REVIEW_PENDING / UNITY_NOT_TESTED / NO_SPIDER_ANIMATION / NO_MAIN_MERGE`**. 바울 대표가 외형 시각 검토 → Codex 격리 PPU·40px QA → 별도 승인 때만 본게임 교체 검토. `F:\Downloads` 자동 저장이나 원격 GitHub 바이너리 업로드는 하지 않았음.

## 2026-10-29 / 최우선 최신 결정 — Spider v3 Chapter4 기계형 후보 보관·Ch1/2 유기형 1포즈 신규 (현재 최신)

- **정식 근거 보고서:** [Renewal_20261029_OrganicForestSpider_Ch12_MechanicSpiderCh4_Reclassification.md](../../Renewal_20261029_OrganicForestSpider_Ch12_MechanicSpiderCh4_Reclassification.md) / `docs/art-renewal` commit **`55d9dda6f9ba6d917286b2b79b017d7f9cec2606`**. 바울 대표의 최신 직접 미술 결정으로 이전 10/29 Spider v3의 Ch1·2 `DESIGN_READY_CANDIDATE` 검수는 기술적 관찰만 유지하고 **Ch1/2 미술 승인 후보에서는 철회**.
- **Spider v3 → Chapter4 기계형 미래 후보 `CH4_MECHANIC_ARCHIVE_ONLY`**: 본편 애니메이션/색변경/미술 적용 전부 금지. 기존 Spider v1 `9a80f18c3793daa17aa2586c0effd19f9ecb72beaf654d70ba8f0af3392fb32e`, v2 `3dedf30e2d5e95e299016980bec1c31456f4c3c796cd2222da948eeab92784ca`, v3 `d7ad4062eea84d6520e672b46630a26cfa92f54e55d587d1da936ac33bc50fc4` **바이트·SHA 보존**, 신규 ZIP에도 원본 사본 수록. Chapter4 실 제작은 Chapter3+ 신규 아트 담당의 향후 별도 승인 영역.
- **새 Ch1/2 forest_spider 유기형**: `ForestSpider_Organic_v1_512_RGBA_CANDIDATE.png` **512×512 RGBA** SHA256 **`692ee2a520c661f0ece5d9ba955d7de1ed32f3a44ed1fdc38d9d934b9e61e3c1`**, 실제 128/40 PNG와 기계형 v3 대비 OFFLINE 비교판. 이끼·거미줄·유기적 몸통/다리/독니/다수 눈. 단 **생성 콘셉트 RGB 보드에서 GrabCut 추출한 후보로 다리/바닥 매트 잔상 있음 = `ALPHA_MATTE_REVISE`**. 40px 디자인/Chapter2 화풍/Unity GameView는 사용자+Codex 검토 대기, 미술 최종 승인 처리 금지.
- **실 ZIP** `Limitless_ForestSpider_OrganicCh12_MechanicCh4_Handoff_20261029.zip`: **4,184,421 bytes / 14 files / CRC PASS / SHA256 `4cb287994e069bd2f99b0fcff7517500fd504ce6b9ba13d16b0258f3bca68234`**. 내부 Manifest 파일 12/12·SHA256SUMS 기록. 채팅 다운로드만 존재하며 바울 대표 F: 자동 복사/원격 GitHub 바이너리 등록0.
- **현행 Spider** Field02/03 Spawn, Resources Idle8/Walk8/Attack8/Shoot8=32PNG, 10FPS, 우향 PPU256·scale0.7 외부 CC0 원본 임시 KEEP. 신규 Ch1/2 Spider 애니메이션 **0/32** / 본편 적용0.
- **VenomBee** 기존 마스터+Idle10/Attack10=20 RGBA/시트/GIF 및 최신 신규5키포즈·ZIP 원본·SHA 전부 보존. 최신 Codex QA는 KEYPOSE_IMPROVED지만 독침 축·관절·알파 `MOTION_REVISE_CONTINUE / RUNTIME_HOLD`; 이번 회차 Bee 작업0. PilotBee 웹 **CC BY3.0 / 동봉 CC BY4.0 충돌 미해결**. 기존 Ch2 공식/펫 WolfBearFox·환경/NPC·Unity/Save/Spawn·AI·독·드롭/GUID/meta·main 전부 미변경.
- **다음 승인 게이트**: 바울 대표 유기형 숲거미 외형을 직접 보고 1포즈 승인·표적보완·반려 결정 → 알파 바닥 잔상 제거 → Codex 격리 동배율 QA → 승인 후에만 4×8 모션 제작 별도 발주. `FILE_TECH_PASS / ORGANIC_DESIGN_REVIEW / ALPHA_REVISE / CH4_ARCHIVE_ONLY / SPIDER_MOTION_HOLD / BEE_HOLD / UNITY_NOT_TESTED / MAIN_UNCHANGED`.

## 2026-10-29 / 숲거미 v3 · 독침벌 독립 5포즈 재묘사 납품 (최신)

- [정식 통합 보고서](../../Renewal_20261029_ForestSpider_v3_VenomBee_FivePose_Redraw_Delivery.md) **`docs/art-renewal` commit `5075048ddae727c4113ce724cf90869cad61d7a9`**. 바울 대표 10/29 요청 및 [Codex #74 후속QA](https://github.com/HappyPaul812/Project-Limitless/issues/74#issuecomment-6489115424) 반영. **기존 v2와 Bee v1/20프레임 및 전 회차 5키포즈 소스는 그대로 보존**.
- **신규 아트 ZIP** `Limitless_ForestSpider_v3_VenomBee_5RedrawnKeyposes_20261029.zip` **7,539,712 bytes / SHA256 `779da207c79be9193e5d23f88901b6b9f863b4ebbc53b30e82eb1c7392a12439` / 35 entries / ZIP CRC PASS**, 내부 Manifest **33/33**, SHA256SUMS **34/34**. 현재 대화 다운로드 아티팩트만 존재; 바울 대표 F: 자동 복사0, GitHub PNG/ZIP 바이너리 Push0.
- **Spider v3** `Spider/ForestSpider_v3_REPAINT_CANDIDATE_512_RGBA.png` **512×512 RGBA** SHA256 `d7ad4062eea84d6520e672b46630a26cfa92f54e55d587d1da936ac33bc50fc4`. v2 갑각/눈/복부문양·여덟다리 방향을 참고한 별도 디테일 재그림, 미세 노이즈/리컬러가 아님. 다만 v2 대비 실루엣/관절 비례가 일부 달라 사용자 디자인 심사 대기. 128/40 실제 축소와 v2/v3 비교판 SHA `4a504e377a086dd2466f2a1e012cad56a27b9ec426db2bc05eef1b5fd94bf64b`. 기존 Spider 4×8=32 새 애니메이션0, 오리지널 교체 P1/현재 외부 CC0 원본 게임 KEEP.
- **Bee 5 독립 새 포즈**: 기존 20장 유지/새 Idle2×238×215/Attack3×315×253 RGBA. 이번 키포즈는 10/29 국소 Pixel Warp를 재사용한 것이 아니라 새로 그려진 5개 포즈 구성 이미지를 독립 추출해 비율 유지 배치. `Evidence/VenomBee_5Poses_PreviousVsNew_128_40_OFFLINE.png` SHA `9c3890cf3a9f8c200549acd03f90a57d4f29b6326fc733993c574132851b2e09`. 40/128 종횡비 보존. Idle2/Attack3 검토용 GIF 각각 100ms/keyframe, **전체10/10 완성 애니메이션은 아님**. 발·독침·날개/관절 동일 모델 일관성과 붉은 테두리/알파 프린지 **ART_REVIEW / CONTINUITY_HOLD**.
- **Chapter2 공식 몬스터** 11~15 GitHub 실파일 경로는 확인했으나 PNG 원본 픽셀 데이터 확보 못하여 **동일 PPU 실물 비교 `HOLD`**. ZIP의 Chapter2 비교 참조 보드는 **경로·검수 체크리스트만** 제공하고 실제 아트 비교판으로 위장하지 않음. Unity/GameView/실전 전투 교체는 NOT_TESTED.
- **권리·보호** PilotBee 2DPIXX **OGA CC BY3.0 / 동봉 CC BY4.0 충돌 미해결**. 승인 Ch2 몬스터·보스/환경·Wolf/Bear/Fox·NPC3, 원본 Unity·Scene/Prefab/GUID/meta, 전투·독/드롭·Spawn/AI·Quest·Save/UserData·main **변경0**. 최종 판정 `FILE_TECH_PASS / SPIDER_V3_USER_REVIEW / BEE_5POSE_USER_REVIEW / ANIMATION_FULL_HOLD / CH2_STYLE_PIXEL_HOLD / NO_UNITY_APPLY / MAIN_UNCHANGED`.
- **다음 게이트** 바울 대표 실제 그림 확인 → Codex 로컬 실제 공식 원화 동배율+Bee 관절연속성/알파 격리 QA → 필요한 부위만 수작업 보완 → 최종 사용자 디자인/모션 승인 → 별도 게임 적용. 일반 NPC polishing 제외.

## 2026-10-29 / #60·#63 — Spider v2 1포즈 + VenomBee 5키포즈 표적 보완 (현재 최신)

- **새 보고서 정식 등록**: [Renewal_20261029_Spider_v2_Bee_5_Keyposes_TargetedFix_Report.md](../../Renewal_20261029_Spider_v2_Bee_5_Keyposes_TargetedFix_Report.md), `docs/art-renewal` commit **`8631c191d659e414a73a074fdf97381b8425f265`**. Codex [#74 10/29 통합검수](https://github.com/HappyPaul812/Project-Limitless/issues/74#issuecomment-6488218748), 기획 [#60의 표적 수정 게이트](https://github.com/HappyPaul812/Project-Limitless/issues/60#issuecomment-6488513653) 반영. 이전 35-file ZIP·Spider v1/원화·Bee 20프레임 기존 스프라이트와 SHA 전부 보존. 기존 대형 QA 재실행0.
- **새 ZIP**: `Limitless_Spider_v2_Bee_5Keyposes_20261029.zip` **1,986,288 bytes / 26 entries / CRC PASS / SHA256 `b509445f62c0fafc91513f846913ca05c9bc427cb0c30749e0c54b0c85801cc4`**, 이 대화에서 실제 생성·검증. GitHub에 ZIP·PNG 바이너리 업로드0 / 사용자 Windows F: 자동복사0.
- **숲거미**: 기존 512 RGBA v1 alpha/실루엣 **바이트 단위 동일 alpha** 유지, 512RGBA v2 단일 포즈 `Spider/ForestSpider_OriginalPilot_v2_TargetedTexture_512_RGBA.png` SHA256 **`3dedf30e2d5e95e299016980bec1c31456f4c3c796cd2222da948eeab92784ca`**, 기존 색면에 절지·갑각·표면 거친 질감/눈매 국소 보완. 128/40PNG + v1/v2 OFFLINE 비교판 SHA `7f569eff201a2551edc5c4d019c1d177c2a7139220b4147c2aff45e3ed55aaff`. **외부 원본 Spider 트레이스/리컬러 없음. 사용자 v2 미술 승인 필요**, 32프레임 Idle8/Walk8/Attack8/Shoot8 제작0. 현재 외부 CC0 자산은 정식 교체 전 KEEP, 신규 오리지널 P1 큐 유지.
- **독침벌**: 기존 오리지널 v1 마스터와 기존 2026-10-29 **Idle10+Attack10 총20 PNG/시트/GIF 모두 보존**. 신규 후보 키포즈만 **Idle 2×238×215 / Attack 3×315×253** 각각 RGBA 5PNG, 128/40 실제 축소, **100ms/키포즈의 10FPS 플립북 GIF 2개**. 후보 전체 이동·회전이 아닌 날개/다리/독침 **국소 워프**를 적용했으나 독립 관절 수작업 재작화가 아니라 **`MOTION_ART_REVISE`** 유지. 기존후보-신규후보 비교판 SHA `4b9bbb88248b1a8a87fe0b05b627550b40121da93ebe7da7dc84ea7a5385fcd7`. 신규 5PNG 개별 SHA는 보고서/ZIP Manifest에 기재. 제품 Animation 10+10 교체는 **HOLD**.
- **권리·기능**: 활성 PilotBee CC BY3.0/원본 동봉 CC BY4.0 버전 충돌 **미해결**. 기존 MonsterDefinition/ResourcePath·GUID/meta·Spawn/AI/독/Drop/전투/Quest/Save·Unity 원본·Chapter2 공식 몬스터/보스/환경·Wolf/Bear/Fox·NPC3 및 `main` 변경0. 이번 파일은 모두 **OFFLINE/NOT_UNITY_TESTED**, 정적 파일검증 PASS ≠ 미술/게임 PASS.
- **다음 게이트**: 바울 대표 v2 원화/키포즈 실물·GIF 검토→ Spider v2 미술승인일 때만 별도 8×4 모션 제작, Bee 5키포즈 수작업 독립 관절 재작화·검수 후 부족 프레임만 국소 개선→ Codex 격리 Unity 동일 스케일 QA→ 최종 대표 승인·별도 본편 적용/PR 결정. **일반 NPC polishing 후순위**.

## 2026-10-29 / 숲거미 + 독침벌 동시 오리지널 제작 (최신 인계 / 본게임 미적용)

- **이번 실제 신규 보고서**: [Renewal_20261029_ForestSpider_VenomBee_Joint_Offline_Art_Delivery.md](../../Renewal_20261029_ForestSpider_VenomBee_Joint_Offline_Art_Delivery.md), `docs/art-renewal` commit **`4a327ab9e3140ec32fd478885471ea026f8cda41`**. [담당 행동요령 업데이트](../담당/WORLD_ART_RENEWAL.md) commit **`74dc30032cd78452b5101621fe4705a455932515`**. 이번 직접 지시는 종전 '독침벌 20프레임 제작0' 계획을 **오프라인 모션 초안 제작에 한해 갱신**했으며 Unity 적용·main 병합 금지는 유효.
- **ZIP 생성 완료 (이번 대화 다운로드만)**: `Limitless_Chapter12_ForestSpider_VenomBee_OfflineArtPilot_20261029.zip`, **3,683,006 bytes / 35 files / CRC PASS / SHA256 `4b24310669e9db40b50e3d691acaf6077fab8b1102475e2dbaaddd5d57d1d82a`**. 실제 파일·PNG 별 SHA는 보고서와 ZIP `Evidence/Manifest.json`, `Evidence/SHA256SUMS.txt`에서 확인. GitHub에 PNG/ZIP 바이너리 업로드0; 사용자 `F:\Downloads` 자동 복사0.
- **숲거미** `FORESTSPIDER_DESIGN_PILOT_REVISE / SPIDER_MOTION_NOT_STARTED`: 외부 `ethanf30games 2D Spider / CC0` 현행 Sprite·Spawn/리소스 규격 (Idle8 Walk8 Attack8 Shoot8, 10FPS, 우향, PPU256, Field02 4+Field03 1) 보존. 새 자체 디자인 512×512 RGBA 1포즈+128/40 및 SVG 소스 제작, **벡터의 평면적 질감이 공식 Ch2 몬스터와 미일치**하여 미술 REVISE. 실제 실전 교체 32프레임 제작0, 사용자 디자인 승인 필요. 기존 CC0 원본/런타임 변경0.
- **독침벌** `VENOMBEE_20FILES_OFFLINE_DRAFT / MOTION_ART_REVISE / NOT_UNITY_READY`: 기존 오리지널 v1 512 RGBA 마스터 보존 후 우향으로 변환, `Idle/VenomBee_Idle_00..09.png` **10×238×215** / `Attack/VenomBee_Attack_00..09.png` **10×315×253**, 10FPS, Idle 시트 8×2, Attack 시트 10×1, GIF2 생성. **각각 10개의 고유 PNG 바이트**·알파/규격/ZIP 정적 QA PASS이지만 프레임 차이 대부분 회전·부유·전진 변형이고 날개·다리·독침 독립 재작화 부족으로 **최종 애니메이션 PASS 아님**. 실제 Attack 타이밍/PPU/Pivot·Unity/GameView NOT_TESTED. 기존 `venom_bee` 우향10+10/10FPS/scale.85 및 독·AI·Drop·Spawn/GUID/meta/전투 모두 유지.
- **기존 라이선스**: PilotBee **OpenGameArt CC BY3.0 vs 원본 동봉 LICENSE CC BY4.0** 충돌 그대로 `RIGHTS_VERSION_CONFLICT_OPEN`. 현재 런타임 외부 원본 사용을 오리지널 교체 완료로 오기 금지.
- **오프라인 비교자료**: `Evidence/ForestSpider_VenomBee_DesignAndMotion_Comparison_OFFLINE.png` 512/128/40 두 새 후보 + BEE 20프레임 썸네일. **현행 Active 외부 PNG/Ch2 공식 원본 포함 실 Unity 동배율 비교 자료가 아니며, 이전 #65 원본 Unity 보드는 Codex 로컬에만 존재**. 사용자 승인·본편 적용 금지. 결과 명시: `FILE_QA_PASS / SPIDER_ART_REVISE / BEE_MOTION_REVISE / USER_ART_REVIEW_PENDING / UNITY_NOT_TESTED / NO_APPLY / MAIN_UNCHANGED`.
- **다음 순서**: (1) 바울 대표 오프라인 128/40 및 모션 GIF 실제 시각 검토 (2) Spider Ch2급 질감과 자연스러운 자세 보완 → 별도 애니메이션8×4, Bee 독립 날개/다리/침 10+10 키포즈 재작화 (3) 기존 활성 스프라이트·Chapter2 공식 아트의 동배율 추가 비교, Codex 격리 Unity 기술/런타임 QA (4) 사용자 최종 승인 후 별도 본게임 적용.
- **강제 보호**: Wolf/Bear/Fox, Chapter2 공식 몬스터/보스/환경, NPC OGA03/09/20 및 Quest·상호작용, 원본 Unity/Scene/Prefab/Sprite GUID/meta·Save/UserData·전투/독/Drop/Spawn/AI·main 변경0. 신규 자산은 별도 작업 ZIP에만 존재. 일반 NPC 최소 투자 원칙 유지.

## 2026-10-29 / 바울 대표 리뉴얼 방향 수정 — 숲거미 우선·NPC 최소 투자 (현재 최신)

- **우선 결정 정본:** [Renewal_20261029_Original_Asset_Priority_Spider_Pilot_NPC_Minimal.md](../../Renewal_20261029_Original_Asset_Priority_Spider_Pilot_NPC_Minimal.md), 보고서 commit `4d53f67f07c7185074a63a2d1f44e8870d245474`; [WORLD_ART_RENEWAL 담당 행동요령](../담당/WORLD_ART_RENEWAL.md) 10/29 추가 commit `d8ad1e84935e5bff6c2c8c6cb6f1f6da519e37df`. 최신 사용자 결정으로 이전 '숲거미 HOLD/KEEP'의 **정책 의미가 수정**되었으나 기존 기록 삭제·조작 없음.
- **P1 = forest_spider 오리지널 교체 확정**. 현재 사용되는 외부 ethanf30games/CC0 1.0 Spider 32 PNG (Idle8/Walk8/Attack8/Shoot8, 10FPS 우향, Field02 4+Field03 1 Spawn). Codex [#60 직접QA](https://github.com/HappyPaul812/Project-Limitless/issues/60#issuecomment-6470843053)에서 현행32/ThirdParty ZIP 대응SHA 32/32 일치 확인(보고 근거이며 이번 리뉴얼 세션 자체 F: 바이트 검사 아님). CC0은 사용 가능한 권리 성격이고 **오리지널 게임 아트임을 뜻하지 않음**. 이전 `KEEP_CURRENT`는 교체 전 현재 게임 보존 뜻; **리뉴얼 큐는 확정**.
- **숲거미 실행 게이트:** 디자인 오리지널 **1포즈 파일럿** → **바울 대표 이미지 시각 승인** → 승인 뒤에만 기존 4동작/각8프레임/10FPS 호환 목표의 **단계별 애니메이션**. 현재 `SPIDER_PILOT_NOT_STARTED / NEW_SPIDER_ANIMATION_0 / NOT_UNITY_APPLIED`. Scene/AI/Spawn/기존 32PNG/GUID/meta 보호, 기존 공식 승인 자산 재제작 금지.
- **P3 일반 NPC 최소 투자:** 초상화 없이 가만히 서 있는 상인·주민대표·남문 경비/퀘스트 NPC는 과도한 고급화와 반복 polishing 불필요. 오리지널화+역할 식별/스타일·기능만 검수. 기존 OGA03/09/20 후보 보존. 태온·경비 비슷하다는 피드백은 유효하지만 **새로운 전면 재제작·장기 미술 QA 발주 금지**. 공식 태온과 기존 OGA20 직접 A/B는 [#72 읽기전용 보고](https://github.com/HappyPaul812/Project-Limitless/issues/72#issuecomment-6485438666)에서도 OGA20 원본 미확보로 HOLD; 이 이슈가 P1 숲거미 파일럿을 막지 않는다.
- **VenomBee #63 홀드 지속:** 좌향 1포즈 TECH PASS/기존 우향 Idle10+Attack10 실전 교체 ART HOLD, 바울 대표 승인 전 키포즈·20프레임 제작0, PilotBee CC BY3.0/4.0 버전 충돌 여전히 미해결. 기존 원화·조사·계약·ZIP 변경0.
- **이번 작업 한정:** GitHub `docs/art-renewal`의 정책 보고·담당 행동요령·최신 인계·Issue #60 결과만 기록. 신규 PNG/ZIP 생성 0, 기존 게임 Unity/Save/Quest/몬스터·펫·환경·NPC 기능/main 변경0. 승인 필요: **향후 숲거미 파일럿 디자인(1포즈) 심사**, 애니메이션은 별도 명시 승인.
 
## 2026-10-28 / Issue #60 후속 — OGA20·태온 참고 비교판 및 숲거미 CC0 정적 조사 (현재 최신)

- 담당 보고서: [Renewal_Issue60_GateGuard_Taeon_Spider_Review_20261028.md](../../Renewal_Issue60_GateGuard_Taeon_Spider_Review_20261028.md) commit fc23cd6fa9ed8aa9b03157c40dc4639a1297879c. 기존 #60 후보·#63 VenomBee 조사/제작 계약과 기존54행 감사 원형 보존.
- OGA20 기존 RGBA512 SHA256 6e52a6f1c9a7e66e915e20652ee6171b7e6b43f2da5beda61bb5568116b2b9a4. 태온 Library 참고 픽셀 전투 시트 대기 포즈를 사용한 128×128/40×40 참고판 SHA256 a54e405875912119c380c61903e6d01ad4774dccfbfb3cf569df464c65b58656. **공식 Taeon Portrait_Taeon.png의 정본 바이너리 및 실제 Unity PPU/GameView 비교는 미확인**; 참고 그림과 공식 이미지 구별. 갈색 머리·회색 판금·푸른 의복의 높은 공통점, 창 vs 검·방패는 차별점. USER_ART_APPROVAL_PENDING / STYLE_SIMILARITY_REVIEW_HOLD. 기존 OGA03/09/20 및 NPC 모든 기능 보존.
- Spider: MonsterDefinitions/03_ForestSpider.asset의 Idle/Walk/Attack/Shoot ResourcePath·10FPS·우향, Field02의4 Spawn 및 Field03 Spider Spawn 데이터 확인. 실제 PNG 8+8+8+8=32, 각 첫 이미지 크기336×226 /359×229 /325×228 /357×236 및 첫 meta PPU256/pivot0.5 확인. ThirdParty ethanf30games/2DSpider 원본·OGA 공식 https://opengameart.org/content/2d-spider **CC0 1.0** 직접 확인. 현재 정적 Runtime/Spawn 연결 있지만 실제 GameView·원본62프레임 바이트 대조·공식 사용자 최종 아트 승인 기록 미확정. SPIDER_NEW_ART_HOLD / GAMEVIEW_NOT_VERIFIED.
- 결과 ZIP Limitless_Issue60_GateGuard_Spider_Review_20261028.zip / 263760 bytes / SHA256 064c1ecee4a01c7c8826c2b8763d2cb1765b334ca7cb1376631395c2f6c03905 / 6 entries / CRC PASS. 비교판·감사 MD·프레임CSV·QA·Manifest·SHA. 사용자 F: 직접 저장/깃허브 바이너리 등록은 하지 않음.
- VenomBee 기존 TECH_PASS_SINGLE_POSE / ART_HOLD_REPLACEMENT / CC_BY3_4_LICENSE_CONFLICT_OPEN 및 신규 키포즈0·20프레임0 유지. Wolf/Bear/Fox, Ch2 공식 원화·환경·NPC 기능·Unity/Save/main 변경0. 차기 Codex가 공식 태온 PNG와 OGA20 동배율 비교/Spider 전체 소스 실제 QA를 **읽기전용** 확인, 바울 대표 최종 승인 전 일체 원화교체·main 병합 금지.
## 2026-10-23 / Issue #63·#65 Codex 최종 실물 비교판 인계 — 미술 승인 대기 (현재 최신)

- **이번 새 보고서**: [Renewal_VenomBee_Issue65_FinalUnity_Evidence_Handoff_20261023.md](../../Renewal_VenomBee_Issue65_FinalUnity_Evidence_Handoff_20261023.md), `docs/art-renewal` commit **`0b58085a48a43c7481d69d07f949b791ecd27817`**. 기존 [독침벌 PilotBee 원본·라이선스·모션 계약](../../Renewal_VenomBee_Codex64_65_Rights_Comparison_And_MotionContract_20261023.md) 및 v1 원화/ZIP은 **그대로 보존**.
- Codex [#65 최신 최종 보고](https://github.com/HappyPaul812/Project-Limitless/issues/65#issuecomment-6358720003), [#63 직접 인계](https://github.com/HappyPaul812/Project-Limitless/issues/63#issuecomment-6358735741) 확인. 재사용 Unity 검토 Canvas 보드 `A_REUSED_A64_Bee_Ch2_Original_UnityBoard_UNAPPROVED.png` SHA256 **`0c228ce8d9f679b6b6f88564f038e7eb2371234ce98d32d73cd3983d46b77777`**. 현 PilotBee Idle·Attack / 신규 좌향1포즈 / Ch2 공식11~15를 40px·128px 공통 Image/전투크기에서 비교. **Codex 로컬 이미지 바이너리는 이 담당이 직접 열람하지 않았으며 원격 미게시** (`REMOTE_IMAGE_UNAVAILABLE`).
- **대표 열람 경로**: `F:\Downloads\Limitless_MinimalDelta65_Final_Unity_20261023_17db915d.zip` 압축 해제 → `index.html` → 독침벌. Codex 보고 ZIP **47,639,471 bytes / 44 entries / CRC PASS / SHA256 `17db915d60dab9dcf0de521d0ac4e37e8cf9a7c0a8876461dd2aa6e944c333fd`**; 담당 자체 Windows 바이트 대조는 하지 않았음.
- **정확 판정**: 신규 1포즈 격리 Unity 표시 `TECH_PASS_SINGLE_POSE`; 기존 우향 Idle10+Attack10·10FPS/scale.85 즉시 교체 `ART_HOLD_REPLACEMENT`. 신규 128px 갑각·날개·침 식별, 40px 앞다리/독침/날개맥 약함. 마스터 alpha 경계0, 축소 프리뷰 경계 접촉·색 다른 배경 QA 필요. 사용자 시각 승인 `USER_ART_REVIEW_PENDING`. #65 신규 **23PASS는 Main23 오르나 Delta**이지 독침벌 PASS가 아님; 이전148/136/41/15/33/8 재실행0.
- 현재 전투 사용 Sprite는 2DPIXX Pilot Bee와 **바이트 동일(Codex #64)**, 제작자 **Jana Ochse / 2D!PIXX**, OGA **CC BY3.0**와 동봉 LICENSE **CC BY4.0** `RIGHTS_VERSION_CONFLICT_OPEN` 유지. 이전 README의 '미연결'은 현 시점 사실과 충돌.
- **바울 대표가 실 Unity 비교판을 보고 디자인을 명시적으로 승인하기 전** 신규 키포즈0/Idle10+Attack10 애니메이션 제작0/게임 적용0/main 병합0. 기존 v1 ZIP SHA `2e65662d68c77cfb90d7e39d9d40c2cd2816ee33882debe8a8e93ace782bd478` 그대로. Wolf·Bear·Fox, Ch2 공식몬스터·보스, NPC3, Spider HOLD, 54행 감사, 독·드랍·AI·Spawn/MonsterDefinition/GUID/meta, Save/UserData/원본 Unity 모두 보호.
- Codex 로컬 브랜치 `codex/art-minimaldelta-final-review-20261023` 보고 commit `263283823186ab99abddce45b97b2b3be7e31a82`: `LOCAL_COMMITTED / REMOTE_NOT_PUSHED`. 다음은 **바울 대표 디자인 승인·보완·반려 결정을 기다림**.

## 2026-10-23 / Issue #63·#64·#65 — VenomBee v1 권리·모션 조건부 계약·실 Unity 비교판 인계

- [정식 보고](../../Renewal_VenomBee_Codex64_65_Rights_Comparison_And_MotionContract_20261023.md) commit **`f908e6761433a21d4c459b13ccd2bf6e5277439c`**. 외부 `Pilot_Bee_Game_Character` 원작 **Jana Ochse / 2D!PIXX**, OGA 웹 **CC BY3.0** vs 보존 `LICENSE.TXT` **CC BY4.0** 버전 불일치 **RIGHTS_VERSION_CONFLICT_OPEN**. Original idle/attack GUID (`210000...07/08`)와 활성 MonsterDefinition GUID (`240000...04/05`)는 별개이며 Codex #64가 실제 사용 이미지의 바이트 동일을 보고함.
- v1 ZIP **2,291,579 bytes/SHA256 `2e65662d68c77cfb90d7e39d9d40c2cd2816ee33882debe8a8e93ace782bd478` 재확인**, 512 RGBA 좌향 1포즈/128·40 미리보기. #64 단일 격리 Unity 표시 `TECH_PASS`, 그러나 기존 우향 Idle10+Attack10·10FPS를 대체하지 못해 `ART_HOLD`. 후보 알파·40px 세부/양쪽 가장자리·사용자 미술승인 여전히 필요.
- **#65 실 GameView 동배율 Ch2 공식·기존독침벌·신규 후보 비교판은 GitHub 원격 공개 실물·SHA 아직 없음**(검색 당시 #65 댓글0, Codex 브랜치 원격 없음). 따라서 그림을 직접 검수했다고 주장 금지. Codex 기존 캡처 재사용하여 파일 경로·비기밀 이미지·SHA 공유 요청, Unity 전수 재실행 금지.
- **조건부 모션 계약만 작성, 신규 20프레임/키포즈 제작0**. 바울 대표 #65 실제 그림 열람 및 `DESIGN_V1_USER_APPROVED` 명시 전 제작·정식 Unity 적용·main 병합 전부 금지. 승인 후 기존 우향·Idle10/Attack10/10FPS·독/드롭/Spawn/AI/Quest/Save를 보존하는 별도 키포즈 게이트부터 진행. 공식 Ch2몬스터·Wolf/Bear/Fox·NPC3·Spider HOLD·54행 감사 변경0.

## 2026-10-23 / Issue #63 독침벌 v1 정식 납품 재확인 (기존 작업 보호)

- 정식 재확인 보고: [Renewal_VenomBee_v1_Formal_Delivery_Verification_20261023.md](../../Renewal_VenomBee_v1_Formal_Delivery_Verification_20261023.md), 커밋 `4b5a40608d20121505e42282234087aa80470083`.
- 바울 대표 F: Downloads ZIP 전달 확인. 작업 컨테이너 원본 **2,291,579바이트 SHA256 `2e65662d68c77cfb90d7e39d9d40c2cd2816ee33882debe8a8e93ace782bd478` 재계산 일치**. F: 파일 자체 SHA는 직접 검증하지 않았음.
- 512×512 RGBA 1포즈, 128×128·40×40 PNG, 디자인 참고 보드, Manifest/SHA256SUMS/QA. 기존 게임 원본 PNG와 공식 Ch2 원화 간 **실물 비교판은 아직 NOT_VERIFIED**, 참고용 보드를 실측 비교로 오인 금지. 기존 GUID 원본·라이선스 `RIGHTS_SOURCE_PENDING`.
- 사용자 **미술 승인 필요** / 20프레임 제작 0 / Unity 적용 0 / main 병합 0. 원본 MonsterDefinition·독·Spawn·드롭 및 승인 공식아트·NPC3·Spider HOLD·54행 감사 보존.

## 2026-10-23 / Issue #63 — VenomBee 오리지널 원화 1포즈 후보

- 보고서 `../../Renewal_VenomBee_OriginalKeyArt_Pilot_20261023.md` commit `3840193957f8f83e67f820bd4065ee4519e00c50`. 기존 MonsterDefinition Idle GUID ...04, Attack ...05, 10FPS·각10프레임 확인. GUID에 매핑된 물리 PNG/라이선스 미확정 `RIGHTS_SOURCE_PENDING`.
- 신규 512×512 RGBA 1포즈 + 128/40 미리보기, 원화 보드, Manifest/SHA/QA ZIP `Limitless_Chapter1_VenomBee_OriginalKeyArt_Pilot_v1_20261023.zip`, SHA256 `2e65662d68c77cfb90d7e39d9d40c2cd2816ee33882debe8a8e93ace782bd478`, CRC PASS. 자동 마스킹 가장자리·실 GameView 미검증. 실제 기존 게임 PNG와의 정밀 비교 불가. `USER_REVIEW_PENDING / NOT_UNITY_APPLIED`.
- **기존 54행 감사·OGA03/09/20 세 NPC 시안·Issue #60 숲거미 출처 HOLD** 이력 보존. 승인 Wolf/Bear/Fox 및 모든 공식 몬스터/보스, 독/드롭/Spawn/Unity/Save/Main 무변경. Idle10/Attack10 전체20 제작0.

# WORLD_ART_RENEWAL 최신 인계 — 2026-10-23

## 2026-10-23 / Issue #57 — Chapter1·2 비고유 자산 사용·보관 정적감사 및 Eldiran NPC 2종 시안 (최신)

- 기준 main 47ad2eecb40135b2ee28e4947d642ebdbf0bf68a; Issue #57 및 10/23 기획 계약. 승인 Wolf/Bear/Fox Run6, Ch2 몬스터·보스, 공식 초상화·환경 모두 보호·변경0.
- Eldiran NPC **12 StableID**는 StarterVillageHubInstaller에서 생성하고 VillageNpcAppearanceCatalog.Resources.Load<Sprite> 경로에 12/12 매핑; 실제 PNG meta GUID 12/12, PPU28. 게임 Unity 실제 GameView 렌더12/12는 아직 검증하지 않아 Codex 읽기전용 QA 필요.
- MonsterDefinitions 18개 + Field01/02 독침벌/거미/뱀 실제 Spawn YAML 참조 확인. 독침벌/숲거미/맹독뱀 아트 출처·최종 시각 미확정; Ch2 11~18 KEEP. PilotBee README상 미연결, CC BY3.0/4.0 충돌. PVFX Foundry 8 Resources 그룹(7 그룹 연동 문서·코드, FrostNova 호출 불명), Kenney BattleIcons 14+7 런타임 매핑, Game-icons.net Path10+Material4는 실제 화면 확인 전; Xariami license unknown HOLD.
- 54행 로컬 CSV NonOriginal_Asset_Runtime_Audit_20261023.csv + 한국어 보고서 + **오리지널 디자인 시안 2종만**(잡화상인 starter-village-general-shop, 주민대표 starter-village-main-guide) 실제 PNG512/SVG/128·40 미리보기 납품. 캐논/Unity 규격 승인은 별도이며 교체0.
- ZIP 실제 납품: Limitless_Chapter12_NonOriginal_Audit_NPCPilot2_20261023.zip SHA256 4b9e08538f8669cc00c2a8a9f73db5141f8377fe5a94cf69a9d137e38847b4dd CRC PASS; NPC ZIP Limitless_Eldiran_NPC_Pilot2_Concepts_20261023.zip SHA256 7162600a51fddffc8a51087c8d1bbb1f8b14c928250ade120c197d23677fb0b3 CRC PASS. Both in ChatGPT sandbox; ZIP/PNG 바이너리 GitHub 업로드·대표 F: 자동복사 아님.
- 문서 정본: ../../Renewal_NonOriginal_ActiveVsStored_Audit_NPCPilot2_20261023.md (최초 commit 2ea29d6a82b3722ba1822bb3d3d848826c25605e).
- 후속: Codex read-only Scene/Prefab Sprite GUID/MonsterSpawn/Renderer/UI icon/Resources dynamic usage + GameView 실사, ACTIVE_RENDER_CONFIRMED/STORED_ONLY/UNKNOWN 분류. 바울 대표 NPC 2종 스타일 승인 후에만 1포즈 게임용 규격 Pilot; 12종 전체 제작 금지. Chapter3 Main23 병렬 실행 방해·main 병합 금지.
- 상태 STATIC_REPO_AUDIT_COMPLETE / LOCAL_UNITY_READ_ONLY_AUDIT_PENDING / TWO_NPC_DESIGN_CANDIDATES_CREATED / USER_ART_APPROVAL_PENDING / MAIN_UNCHANGED.


## 2026-10-22 Fox Run6 v6 미술 FAIL → v7 Frame03 앞다리 국소 복원 후보 (최신)
- 바울 대표 직접 피드백: v6 오른쪽 앞발 이상. v6는 Frame03 결함 국소수정 주문 위반으로 전신 포즈 교체, 기존 v5 대비 60,629 픽셀 변경하여 동작·앞발 방향이 달라진 **미술 FAIL**. ZIP·CRC PASS는 미술 PASS 아님. v6 정식 사용 금지.
- v7 기준은 Fox v5 ManifestFix 6개 원본 PNG. Frame03만 기존 v3에서 **원래 그려진 정상적인 연속 앞다리/관절/발끝 페인팅**으로 국소 복원, 잘려 떠있는 흰 사각형/쐐기·분리된 발 제거. 변경 6,275 RGBA 픽셀 (x159..255,y185..294). Frame00/01/02/04/05 PNG 압축바이트 해시 **5/5 그대로**; 승인 Wolf·Bear v4·게임 원본·main/Unity/Save 변경0.
- 실제 사용자 다운로드 **Limitless_Beast_Fox_Run6_v7_Frame03_ForelegFix.zip** 2,990,546바이트, SHA256 `de6139858b2f5de95c9e8256a350f0e45744f15e404efb00161688c88e1c0030`. 6PNG 512x384, strip3072x384, atlas1536x768, 12FPS GIF/APNG, 128/40 contact, frame03 old/new zoom, v6 rejection comparison, 02→03→04/05→00→01, changed coord CSV, bbox script, Manifest self-hash excluded, SHA256SUMS external. ZIP CRC PASS, Manifest 26/26 PASS, SHA256SUMS 27/27 PASS, frames exact6/6, bbox6/6 PASS. ZIP is in chat sandbox, not automatically uploaded to Github or F:.
- [Fox v7 local foreleg repair report](../../Fox_Run6_v6_VisualReject_v7_Frame03_LocalForeleg_Repair_20261022.md), initial commit `dfd714c7428c13592e22d1332dfcfbfe6b1e8a95`. Accurate state **V7_REAL_FILE_DELIVERED / OFFLINE_FILE_QA_PASS / RUN_MOTION_ART_APPROVAL_PENDING / CODEX_ISOLATED_UNITY_V7_NOT_RUN / MAIN_UNCHANGED**. Do not call the candidate approved; restore physical leg continuity is not proof of 12FPS gait acceptance.


## 2026-10-22 Fox Run6 v5 ManifestFix ZIP 무결성 정상화 — 최신
- Codex v5: CRC PASS, SHA256SUMS 38/38 PASS, Manifest 37/38 FAIL. 기존 Manifest가 자기 자신(기록 9,184bytes / 실제 9,345bytes)을 해시 목록에 넣어 SHA·CRC·크기 순환 불일치. 일반 37개 항목은 기존 해시 검사 PASS.
- 실제 새 아카이브 Limitless_Beast_Fox_Run6_v5_ManifestFix.zip 3,131,729 bytes / SHA256 `b0968d4358c916057bd23734d426f6fa0e6548a0ad8880400e4d061413f2ae29` / 39 entries; 원본 v5 ZIP SHA `5f6da110fe64f280528d9768bc9154d4175c0724f8541d72aa9ebbecf1cd44df` 보존.
- 변경된 내부 파일 정확히 Manifest.json, SHA256SUMS.txt만 2개. 새 Manifest에서는 자기 자신과 SHA256SUMS를 제외한 37개 항목의 SHA/bytes/CRC32만 검사. SHA256SUMS에는 나머지 37 + 최종 Manifest 38항목 기록, 자기 자신은 제외.
- **실물 재검증:** ZIP CRC PASS, Manifest 37/37 PASS, SHA256SUMS 38/38 PASS, 원본 대비 나머지 37/37 바이너리 파일 byte-for-byte 동일. 그중 이미지 31/31(독립 포즈 PNG6/6) SHA·바이트 변경0, CSV ↔ 실제 Alpha bbox 6/6 동일. 승인 Wolf/Bear v4 및 본게임(main) 변경0.
- [Fox v5 ManifestFix 공식 납품 문서](../../Fox_Run6_v5_ManifestFix_Integrity_Delivery_20261022.md); 최초 문서 커밋 `cf9e7485847a84e31299081985a432da77c4c5a0`.
- 파일은 이번 ChatGPT 대화 sandbox 다운로드로만 납품하고 ZIP 자체 GitHub 업로드/대표 F: 자동 복사는 하지 않음. Codex는 이 ZIP SHA부터 대조한 후 Frame03 밝은 접합부/02→03→04 실제 12FPS Unity 미술 QA 재개. 미술 사용자 최종 승인 대기, 정식 게임 적용 금지.
- STATUS: FOX_V5_MANIFESTFIX_ACTUAL_ZIP_DELIVERED / MANIFEST37_PASS / SUMS38_PASS / IMAGE31_BYTE_IDENTICAL / CODEX_ART_DELTA_PENDING / USER_ART_APPROVAL_PENDING / MAIN_UNCHANGED.


## 2026-10-22 Bear/Fox Run6 v4 연속 모션 보완 — 실제 독립 ZIP 납품 (최신)
- Codex v3 Bear/Fox PNG/metadata tech PASS, gait art HOLD. Bear 02→03→04→05 mass/head/foot transition; Fox 01→02→03→04 forepaw release/recovery/landing. Already corrected bbox CSV convention kept exactly, no unnecessary metadata refix.
- Bear v4 6×512×384 PNG/3072×384 Strip/1536×768 Atlas/6-frame 500ms GIF/APNG/128·40 previews, target motion v3-v4 comparison, Manifest/SHA256SUMS/alpha bbox QA. v3 00,01,02,05 PNG compressed bytes unchanged; 03 controlled descent/recovery, 04 shoulder-height continuity with planted paws. ZIP **Limitless_Beast_Bear_Run6_v4.zip**, **5,130,611 bytes**, **SHA256 4a9fedd54d58999def05b92839a1f00bc1d001375746e572f5d88bcade44977a**, 35 entries. [실제 납품 보고](../../Beast_Bear_Run6_v4_Continuity_Motion_Delivery_20261022.md); doc commit `37b30a6dbbd457445c2989ddcb3d321b06de59cc`.
- Fox v4 6×512×384 PNG/Strip/Atlas/12FPS GIF/APNG/128·40 previews. v3 00,05 PNG compressed bytes unchanged. 01/04 head/chest continuity, 02 near forepaw lift, 03 far foreleg bending from existing painted source and near paw recovery. Tail silhouette remains consistent. ZIP **Limitless_Beast_Fox_Run6_v4.zip**, **3,698,704 bytes**, **SHA256 9c46764df7f88194b1d15663e4df34ecdb24367f7e65eed298dfc089221b5827**, 35 entries. [실제 납품 보고](../../Beast_Fox_Run6_v4_Continuity_Motion_Delivery_20261022.md); doc commit `5a809599f54354b31911fdcf5030b41b7f14a69d`.
- **Actual files in ChatGPT sandbox** (not copied to representative's F:, not binary-uploaded to GitHub): `/mnt/data/Limitless_Beast_Bear_Run6_v4.zip`, `/mnt/data/Limitless_Beast_Fox_Run6_v4.zip`.
- Each: Pillow PNG6/6, RGB+Alpha Strip/Atlas per-frame 6/6, 3px alpha border leak0, unique6, GIF/APNG duration500ms/6frames, Python recompute alpha bbox 6/6 from final pixels, ZIP CRC testzip PASS, all Manifest per-file SHA/readback PASS. Combined bbox12/12 PASS. ZIP SHA readback from final immutable archive. QA indicates asset integrity only; NOT 12FPS Unity art PASS.
- **Important provenance**: v4 local pose deformation and painted-source far-foreleg rearticulation, not newly hand-painted all six original animals; 6-motion aesthetic PASS subject to Codex and user. User-approved Wolf v5 and main/Unity/Scene/Save/monsters untouched. Current `BEAR_FOX_V4_FILE_QA_PASS / CODEX_ISOLATED_UNITY_V4_PENDING / EACH_USER_MOTION_ART_APPROVAL_PENDING / NO_PRODUCTION_APPLY`.


## 2026-10-22 Bear/Fox Run6 v3 실 PNG·ZIP 및 bbox CSV 12행 전체 수정 (현재 최신)
- User reports Codex v2 Unity technical PASS / art HOLD. Bear issue 03→04 landing and realistic fore/hind foot support; Fox issue 02→03 far foreleg visibility/recovery. Bear v2 05→00 improved head-height and Fox v2 tail preserved.
- Bear actual deliverable Limitless_Beast_Bear_Run6_v3.zip; 5,554,445 bytes; SHA256 adc3f36a65c9bc093cf2c1b3e68b7da3abe5d68c4edac461096fb1611f4a0a35. Changed independent art poses 03/04; exact v2 PNG compressed bytes preserved 00/01/02/05. Six RGBA 512x384, strip3072x384, atlas1536x768, 12FPS GIF/APNG, 128px/40px, frame/transition comparisons, CSV/meta/Manifest/SHA256SUMS. Documentation commit 83944ecbe22b5181e8886f2c49bd62cf71b356bf.
- Fox actual deliverable Limitless_Beast_Fox_Run6_v3.zip; 4,138,420 bytes; SHA256 d4727d0e5fedbb2db7d224f0684fc6c80c78221aa120da3bef356ab43b800696. Local painted-source far leg cutout from v2 Frame01 added beneath unchanged torso on frames02/03; v2 compressed bytes of 00/01/04/05 preserved. Remaining knee/shoulder movement requires Codex art QA. Documentation commit 26ee05c2535b5460caa9666d95ba87e3974bb2f9.
- Both ZIPs are tangible user-download files in this conversation sandbox, NOT uploaded as GitHub binaries or directly copied to F:. 24 entries each; zip CRC PASS, manifest SHA readback, PNG decode 6/6, strip/atlas per frame pixel equality 6/6, 3px no alpha bleed, 12FPS 6 frames per 500ms cycle.
- Important QA fix: Both QA/Frame_Gait_And_Contact.csv have actual PNG A>0 bbox values in order bbox_min_x,bbox_min_y,bbox_max_x_exclusive,bbox_max_y_exclusive, 0-based top-left x-right/y-down. All 12 rows checked by included Python QA/verify_bbox.py. Unchanged frames NOT reworked to fix metadata.
- Status BEAR_V3_FILE_QA_PASS / FOX_V3_FILE_QA_PASS / BBOX_CSV_12_OF_12_PASS / REAL_UNITY_12FPS_V3_NOT_RUN / USER_ART_APPROVAL_PENDING / WOLF_APPROVED_UNTOUCHED / MAIN_UNCHANGED. Genuine gait/weight and paw timing cannot be established by ZIP integrity alone. Codex delta-only Unity visual QA for each before user final acceptance; no auto game replacement.
- Documents: [Bear v3](../../Beast_Bear_Run6_v3_TargetedArt_BBoxFix_Delivery_20261022.md); [Fox v3](../../Beast_Fox_Run6_v3_TargetedArt_BBoxFix_Delivery_20261022.md).


## 2026-10-22 Bear/Fox Run6 v1 Codex 기술 PASS·미술 HOLD → 독립 v2 실제 PNG/ZIP 납품 (최신)

- 바울 대표: Wolf Run6 v5 사용자 최종 미술 승인/실게임 반영 완료이므로 **Wolf 정본 재제작 및 변경 금지**. Bear와 Fox 각 v1이 격리 Unity 기술 PASS/미술 HOLD. Bear Frame05→00 머리/접지, Fox 앞발 구분/꼬리 일관성을 집중 보완한 **동물별 v2 독립 아트 후보** 제작.
- 신규 1774×887 3×2 포즈 시트에서 **실제 서로 다른 동물 자세6을 각각 분리**하고 세부 실루엣 정돈, 512×384 RGBA PNG6, 3072×384 Strip, 1536×768 Atlas, 12FPS GIF/APNG 500ms/6, 128px·40px·v1 대비·05→00 미리보기 및 QA 생성. 기존 v1의 작은 그림 확대를 다시 재사용한 게 아니라 신규 원화 시트 이용. **전 프레임 512px 단위 완전 수작업 드로잉이 아님**, 미술 PASS 아직 미정.
- **Bear** `Limitless_Beast_Bear_Run6_v2.zip`: **5,784,917 bytes / SHA256 `3d74103e01fcd9f17127afcecf52eaa9f578af96f8fa23a197a1237681c3c147` / 36 entries**. Frame05→00 바닥 bbox 최하단 325→326px, 머리/가슴 무게감 새 6포즈. `docs/art-renewal/문서/00_프로젝트/Beast_Bear_Run6_v2_TargetedMotion_Delivery_20261022.md`, 첫 문서 commit `5a6a451de1205b82ba81ff953d6ff4748c015722`.
- **Fox** `Limitless_Beast_Fox_Run6_v2.zip`: **4,166,008 bytes / SHA256 `22e780627a96a87b2d1ce06f746248b0b9158cc59c834b8c6d4b2c6f9661c6ea` / 36 entries**. 앞다리 교차 자세와 꼬리 기준 윤곽을 유지한 신규 6포즈, 바닥 bbox 마지막05→첫00 325→326px. `docs/art-renewal/문서/00_프로젝트/Beast_Fox_Run6_v2_TargetedMotion_Delivery_20261022.md`, 첫 문서 commit `b1bffed559f871da2723a780a8a992df063d9072`.
- 실제 ZIP/개별 PNG는 해당 ChatGPT 대화 Sandbox 다운로드로만 납품. GitHub 브랜치에는 문서/인계만 저장, 바울 대표 F: 로컬 파일 직접 사용·복사0. Bear/Fox 별도 GitHub 승인 KeyArt 정본은 main tree에서 확인 못하고 제3자 ScratchIO 임시 Sprite 두 개만 존재 → 새 두 v2 원화는 자체 제작 6포즈 시트 출처, 기존 제3자 픽셀 복제 아님.
- 검사: 각 ZIP 6 PNG 재해독, 사방 프레임 Alpha 침범0, Strip/Atlas 6cell RGBA 바이트 동일6/6, GIF/APNG 총0.5sec/12FPS, ZIP testzip CRC/모든 entry SHA PASS. 단 이것은 `OFFLINE_ASSET_TECH_PASS / CODEX_V2_UNITY_QA_PENDING / BEAR_FOX_INDEPENDENT_USER_MOTION_APPROVAL_PENDING / OFFICIAL_WOLF_AND_MAIN_UNCHANGED`. Codex 격리 GameView 05→00·자세/접지 및 바울 대표 종별 승인 필요. 승인 이전 Bear/Fox 정식 Unity 적용 금지, 기존 승인 Wolf 등 자산/게임/Save/main 불변.



## 2026-10-22 승인 Wolf Run6 v5 다음 단계 — Bear/Fox 각각 Run6 v1 실제 PNG+ZIP 납품 (현재 최신)

- 바울 대표 직접 최신 결정: **Wolf Run6 v5 최종 미술승인/실제 게임 적용/main 통합·로컬동기화 완료, 기존 Wolf 변경 금지**. 이번 발주는 **Bear → Fox 독립 Run6 v1 파일럿 2종**. Codex Unity 실제 Bear/Fox 검증/본게임 반영은 아직 아님.
- GitHub main 전체 tree 7088 항목에서 Bear/Fox 각각 공식 승인 고해상도 정적 PNG는 발견하지 못하고 `Resources/CompanionAssaultValidation/{Bear,Fox}_Run.png` 제3자 ScratchIO 임시 후보만 확인. 제3자 그림 픽셀 트레이스/리컬러0. 신규 동물 원화는 ChatGPT 이미지 생성 원본 6포즈 보드에서 서로 다른 6포즈를 개별 분리·투명 처리한 후보이며 **보드 원본 각 포즈의 정보량은 약120px, 512px는 확대 후보**. '승인 정적 Bear/Fox 원화' 혹은 512px 수작업 순수 원화라고 주장 금지.
- **Bear ZIP** `Limitless_Beast_Bear_Run6_v1.zip` 실제 채팅 Sandbox 파일, **5,725,723 bytes / 37 entries / SHA256 `1a29475207c0f99db87726b637d301e5010bf5ef6790e2415ad679f67ffd7f19`**. 512×384 투명 좌향 PNG 6개, 3072×384 Strip/1536×768 3×2 Atlas, 12FPS/0.5초 GIF/APNG, 128px·40px 콘택트 시트/개별/05→00, Manifest/SHA256SUMS/오프라인 QA/프레임 설명/원본·분리 코드. **CRC/PNG6/Strip·Atlas6 동등/프레임 테두리 Alpha0 PASS**. 보고서 [Bear v1](../../Beast_Bear_Run6_v1_ArtPilot_Delivery_20261022.md) Commit `cd9a666fbc549c9deb97a494e1f1ce68c44c681f`.
- **Fox ZIP** `Limitless_Beast_Fox_Run6_v1.zip` 실제 채팅 Sandbox 파일, **4,860,377 bytes / 37 entries / SHA256 `6d352219505497a261ffe2c1d687cece28bdf4859003d16fce88334d9a15f43d`**, 위와 같은 독립 6 PNG/Strip/Atlas/12FPS/128·40/검증 구성, **CRC/PNG6/셀 동등/Alpha0 PASS**. 보고서 [Fox v1](../../Beast_Fox_Run6_v1_ArtPilot_Delivery_20261022.md) Commit `fc0bc2afac2a6751ca4e055dbc42b29b569b4cb4`.
- 현재 정확 상태 `BEAR_V1_PNG6_ZIP_DELIVERED / FOX_V1_PNG6_ZIP_DELIVERED / BOTH_OFFLINE_FILE_QA_PASS / BOTH_USER_MOTION_STYLE_APPROVAL_PENDING / BOTH_NOT_UNITY_APPLIED / MAIN_UNCHANGED`. 아트 위험: 프레임 사이 접지/05→00 모션 자연스러움 **아직 미술 검토 필요**, 확대 원화 detail은 생성 원본의 소형 포즈 한계 있음. 128px 검토는 실제 Unity 동일 WorldSize/GameView가 아님.
- 다음: 바울 대표 Bear/Fox **각각 별도 미술/모션 승인** 후 필요한 포즈만 보완; 그 후 Codex 격리 실제 PPU/게임 런타임/40px UI 12FPS QA. 기존 승인 Wolf Run6 v5, Field09 합격6, 몬스터, Unity Editor·Save·UserData, main 직접 commit/Push/merge 보호. GitHub에는 문서만 커밋; PNG/ZIP 바이너리는 채팅 Sandbox에서 납품(바울 대표 F: 자동 복사0).



## 2026-10-21 Wolf Run6 v4 기술 PASS·Unity 12FPS PASS / Frame05 미술 FAIL → v5 국소 보완 실제 납품 (현재 최신)

- 바울 대표 확정: 기존 Frame00~04/복원 03·04 꼬리/승인 Wolf 단일 v5 KeyArt **변경금지**. 실패 한 곳: `Wolf_Run_05_v4.png` 뒷다리 x315~338 / y235~280의 직각 윤곽. 다른 늑대 그림 이미지 생성기 결과는 **폐기·사용0**.
- 새 `Wolf_Run_05_v5.png` 원본 v4 실제 PNG에서 **174 RGBA픽셀만**, bbox **x318..333 / y245..280**, 무릎-정강이 윤곽 곡선형 재구성 및 해당 복원 영역의 기존 다리 근접 색 보간. Frame00~04 5PNG **파일 바이트·SHA 완전 동일**. 독립 신규 늑대 전체 원화로 교체한 게 아니며 승인 KeyArt SHA `b770c73c36b9035a2bb0e70b8c126090b5fa248d27db542af077094d12ee2ea1` 직접 재대조 PASS.
- 실제 ZIP **`Limitless_Beast_Wolf_Run6_FromApprovedV5_ArtRework_v5.zip`**: **2,663,380bytes / SHA256 `16ba7923771c98f05b0f041b5c5a63857cdecfcdfd2e1f7768d9f24d1af0e351`**. 6 독립 PNG 512×384, Strip 3072×384, 3×2 Atlas 1536×768, 12FPS 0.5초 GIF/APNG, 128px·40px 미리보기, Frame05 5x 확대 v4↔v5, 루프 05→00 비교, 변경 RGBA 정확174행 CSV, Manifest per-file SHA, QA. ZIP CRC/readback·PNG Decode6·Strip/Atlas 6/6·00~04 원본 byte5/5 PASS.
- [v5 수정·미술 보류·SHA 정본](../../Wolf_Run6_ArtRework_v5_Frame05_Hindleg_Delivery_20261021.md), 최초 문서 commit `1dd00402ece7cd6cfcd77c92e83d556c6cdc5b25`. ZIP/PNG 실제 파일은 본 ChatGPT 샌드박스 다운로드 제공, GitHub 바이너리와 F:에 자동저장0. 원본 Unity/main 변경0.
- 정확 상태 `WOLF_RUN6_V5_ACTUAL_PNG_ZIP_DELIVERED / OFFLINE_TECH_QA_PASS / FRAME05_MOTION_ISOLATED_UNITY_QA_PENDING / USER_RUN_ART_APPROVAL_PENDING / NO_RUNTIME_APPLY`. Codex는 **05만 격리 12FPS 실제 Motion/05→00 DeltaQA**, 대표 승인 전 나머지 모든 아트/정식 펫 교체/전체 QA 반복 금지.



## 2026-10-21 Wolf Run6 v3 기술/Unity PASS · 미술 HOLD → v4 모션보완 실제 PNG ZIP (최신)
- [Issue #43](https://github.com/HappyPaul812/Project-Limitless/issues/43) 최신 `#issuecomment-6310494103`, `docs/planning/문서/00_프로젝트/20261021_Village_WolfRun_JointQA_ShaMismatch_TargetedProduction.md` 확인. v3는 격리 Unity 실제 12FPS PASS이나 Frame04 어색한 후지관절/발접지·중간 몸체비율·05→00 Loop 미술 HOLD.
- v3 ZIP 해시불일치: **초기 Codex 수령 f7eb4122… (보고상 2,788,009 bytes) vs 이 세션 실제 최종 파일 171b954d… (2,788,020 bytes)**, 최종 GIF 타이밍/인계 갱신 단계에서 서로 다른 ZIP 릴리스 존재. 11byte 차이; **초기 ZIP 바이너리가 현 컨테이너에 없으므로 어떤 ZIP 엔트리가 다른지 세부 원인은 추가 read-only 대조 필요**, 동일 바이너리라고 주장하지 않음.
- v4 실제 `Limitless_Beast_Wolf_Run6_FromApprovedV5_ArtRework_v4.zip`, **3,024,517 bytes / 34 files / SHA256 `3ab0b57d2389b55ed33f73c1d3d13862b9b595245e196d1f3a4c98f090b8a412`**. 512×384 RGBA PNG 6장, 3072×384 Strip, 1536×768 Atlas, 12FPS GIF/APNG, 128px/40px, v3↔v4 동시 움직임, Frame04 후지·Frame05 전지의 2x Before/After, 05→00 정적 전후, Manifest/per-file SHA/foot·bbox CSV/QA.
- v3 **00~03 PNG 파일 바이트 동일**. 04의 부자연스럽게 위로 꺾인 뒷발을 Frame01에 실제로 칠해진 관절·털·발끝을 활용해 굽힌 새 독립 다리 위치로 재구성(4,368 RGBA픽셀 변경)하고 승인된 꼬리 영역(346,88..485,164) pixel 동일. 05는 기존 뻣뻣한 앞다리를 들어 올린 전완 굽힘 자세로 재배치(7,542픽셀 변경), 05→00 루프 개선 후보. **이전 원화 조각을 회전/재배치한 포즈 구성이지 전체6 신작을 독립 손그림으로 그렸다는 주장 금지**.
- 승인 Wolf v5 KeyArt `b770c73c36b9035a2bb0e70b8c126090b5fa248d27db542af077094d12ee2ea1` 실제 SHA 재검사/변경0. ZIP stdlib CRC PASS/PNG6 Decode/Strip·Atlas 6칸 픽셀동일/3px 외곽알파0. 모션은 **Codex 격리 실제 Unity v4 재검수/바울 대표 모션 최종승인 별개**, PPU/본게임 Wolf Run 교체 금지.
- [납품·해시·QA 보고](../../Wolf_Run6_ArtRework_v4_RealPNGs_DeltaQA_20261021.md), 최초 보고 커밋 `e6b80f84aecda57ebcc29c3b77ce739e4766e979`. 새 PNG/ZIP은 이번 채팅 sandbox 파일, GitHub 바이너리/F: 자동전달 아님. 다른 챕터1·2/Chapter3 asset, Bear/Fox/Snake, Scene/Save/UserData/main 변경0.
- 현재 `WOLF_RUN6_V4_DELIVERED / OFFLINE_TECH_QA_PASS / MOTION_VISUAL_ART_PENDING / CODEX_ISOLATED_UNITY_V4_PENDING / USER_APPROVAL_PENDING`.



## 2026-10-21 Wolf Run6 v2 기술 PASS / 미술 FAIL → v3 실제 6PNG+Strip/Atlas/12FPS 재작업 (현재 최신)

- 근거 Issue #43 최신 Codex 댓글 및 `docs/planning/문서/00_프로젝트/20261021_Main22_ApplyReady_WolfRun6_ArtFail_NextActions.md`. 이전 v2는 프레임03·04 꼬리 절단, 03 뒷발 절단, 05→00 접지·몸통 비율 미술 FAIL, 형식 PASS/실제 Unity Import 미실행.
- **현재 v3 ZIP 실물** `Limitless_Beast_Wolf_Run6_FromApprovedV5_ArtRework_v3.zip`, **2,788,020bytes/36entries/SHA256 `171b954ddeef2b37d1bfaeb197b8a9f028293494457b66664c1d83509b87b5e0`**. Frame 00~05 각 512×384 RGBA, Strip 3072×384, 3×2Atlas 1536×768, 실제 GIF 80/80/90/80/80/90ms 총 500ms=12FPS 및 APNG, 128px·40px 아이콘/실 프레임 v2↔v3 동시 GIF, 꼬리03/04 2x 비교, 발 접지/몸통 시각비례 추정 CSV·JSON, Manifest per-file SHA, CRC 재검증 PASS. ZIP은 채팅 Sandbox 파일, GitHub 바이너리/사용자 F: 자동저장 없음.
- **정직한 변경 범위**: 00/01/02/05 미술 원본 v2 그대로, **03 꼬리+후방 잘린 발 재구성**, **04 꼬리 스텁→연속 꼬리 재구성**. 같은 늑대 05의 실제 털 페인팅을 자세별 방향·접지에 맞게 재배치/복원. 6프레임을 단일 정적 PNG 여섯 번 위치이동한 것이 아님. 다만 v2 콤포지트의 근본적인 체형/움직임은 **Run6 미술 승인 전까지 QA 대상**, 완전 독립 신작6포즈로 허위 보고 금지.
- 승인 원본 `Wolf_KeyArt_v3_AlphaFix_v5.png` SHA256 `b770c73c36b9035a2bb0e70b8c126090b5fa248d27db542af077094d12ee2ea1` 실제 재확인, 원본 변경0. v2 ZIP SHA256 `c69ca17e8ebe2b8591c4dc77ebc6531b60dbe8a44ee3475d39d4cc6159f8f2ad` 재확인 변경0.
- [Run v3 제작·실물 파일 명세 및 미술 보류사항](../../Wolf_Run6_ApprovedV5_ArtRework_v3_Delivery_20261021.md), 문서 최종 커밋 `b6800d7a5ecd84c9c26537e3aa636c621eef50b7`. 현재 `WOLF_RUN_V3_6PNG_AND_ZIP_DELIVERED / OFFLINE_FILE_TECH_PASS / 12FPS_PREVIEW_READY / USER_RUN_MOTION_ART_APPROVAL_PENDING / CODEX_RUNTIME_NOT_RUN / MAIN_UNCHANGED`. Codex는 새 ZIP만 격리 Delta 확인, 전체 타 작업 재실행·원본 Unity 변경 금지. Bear/Fox/뱀 모션과 환경 신규 제작 없음.



## 2026-10-21 Wolf Run6 실제 Import 후보: 6 PNG + Strip + 12 FPS / 시각 승인 전 (최신)
- 사용자 질의 "이걸 게임에 어떻게 넣니?"에 대한 조치: 일렬 합성 아트는 그대로 Unity 사용 불가 → 이번 이미지 소스에서 6포즈를 **실제 개별 동일 캔버스 512×384 RGBA PNG**로 추출하고 독립 strip/atlas/12FPS GIF/APNG/128·40px QA 생성.
- 실제 ZIP `Limitless_Beast_Wolf_Run6_FromApprovedV5_ArtPilot_v2_CANDIDATE.zip`: 2,482,392 bytes, 29 entries, SHA256 `c69ca17e8ebe2b8591c4dc77ebc6531b60dbe8a44ee3475d39d4cc6159f8f2ad`. Strip 3072×384/6 cells, 3×2 Atlas 1536×768도 있음. PNG Frame→Strip→Atlas 픽셀 대조6/6, Alpha frame boundary0, frame SHA 중복0, ZIP CRC PASS.
- 승인 v5 정적 1포즈 SHA256 `b770c73c36b9035a2bb0e70b8c126090b5fa248d27db542af077094d12ee2ea1` **확인·보호**. 이전 v1/v2 런 재활용/게임 코드 변경/Unity 원본 적용 없음. 기존 원본 v3/v4/v5 변경0.
- **반드시 구분:** 이 작업은 *그림 6마리 합성 소스를 분리한 import 후보*로, 4→5/5→6 경계의 원화 겹침·모션/알파 프린지·05→00 루프는 실제 미술 심사 필요. **ART_NOT_YET_APPROVED / UNITY_NOT_APPLIED**. 유저가 ZIP 내려받아 승인한 뒤 Codex 새GUID 격리QA; 이 ZIP만 있으면 Unity에 넣을 수 있는 구조지만 즉시 공식 반영하지 않음.
- [완료 내역과 Codex 기술 지시](../../Wolf_Run6_ArtPilot_Composite_ImportCandidate_20261021.md), 문서 최초 커밋 `768f77f3e2d68386311e8badd3eb0c58806d5e50`.
  


## 2026-10-21 Wolf v4 미술 HOLD → 세 영역만 AlphaFix v5 실제 PNG/ZIP 납품 (최신)

- Issue #43 최신 Codex 및 `docs/planning/문서/00_프로젝트/20261021_Wolfv4_F1v2_QA_TargetedFix_Orders.md` 직접 확인: Wolf v4 기술 PASS, 미술 HOLD(가슴 **위쪽 회색 배경조각**, 다리 미세 배경잔여, 앞발 밑 바닥조각). **v3/v4 원본 보호, v5 별도 후보만**, RGB·생물 실털/발톱·크기·포즈 수정 금지.
- 실제 원본 SHA 재검증: v3 `30b2d464fe2c456c0fa7d82f1fad51f64065b6e8379ea174548deec7d1b91b4e`; v4 `62f72e97525f0266cbb6132da8b21571594f7c0deb3b1e1749cce749c9bf1c0a`; Snake v3 원본 `7001d199b279cb8e541fc603bd62351ab460d3b44da91bc91a2d65dc099f8fd0` 보존/Codex 정적 PASS **권고**, 대표 최종 승인 아님.
- 새 **`Wolf_KeyArt_v3_AlphaFix_v5.png`** 실제 파일 952×1306 RGBA SHA256 **`b770c73c36b9035a2bb0e70b8c126090b5fa248d27db542af077094d12ee2ea1`**. 원본 v4 기반 국소 alpha 감소 2,174px (**가슴 900, 다리 237, 앞발 1,037**). 전체 RGB 변경 0, Alpha 증가 0, 변경 영역 외 변화 0. v3/v4 원본 PNG 덮어쓰기0.
- 실제 ZIP **`Limitless_Wolf_KeyArt_v3_TargetedAlphaFix_v5.zip`** 2,214,467 bytes/13 entries/SHA256 **`920459eb2ef4e160461b2b6425a9b183da633cd14411655a4d5affdbaf3d8bc7`**. 이번 대화 Sandbox 다운로드만 제공, GitHub ZIP 바이너리·사용자 F: 자동저장 아님. Assets/ v5 단일 PNG, Manifest old/new SHA, QA/Changed_Alpha_Coordinates_v4_to_v5.csv(2,174 행), 2배 가슴/다리/앞발 v4↔v5 실제 이미지, 128px BeforeAfter(2배경), Alpha 변경 오버레이/오프라인 QA. ZIP `testzip` CRC PASS, PNG 디코드/해시 readback PASS.
- [v5 실제 납품·픽셀·검증 기록](../../Wolf_v4_HOLD_TargetedAlphaFix_v5_ActualDelivery_20261021.md), 최초 commit `56e901f271e63c70ba6bd745f3f60bd57ff061fd`. **Codex 실제 GameView 아님 / User 미술 승인 대기**. Wolf Run·Bear·Fox·Snake 모션/원본 Unity/Field09 5+B/Save/MonsterDefs/main 변경 없음. `CODEX_WOLF_V5_DELTA_ART_QA_PENDING / USER_ART_APPROVAL_PENDING / MONSTER_ANIMATION_HOLD`.
  


## 2026-10-21 Snake v3 PASS 권고 보존 · Wolf v4 한정 알파 보정 실제 PNG/ZIP 납품 (현재 최신)

- Issue #43 최신 Codex: **Snake v3 정적1포즈 미술 PASS 권고(대표 최종승인 별개), Wolf v3 미술 FAIL**. Codex 비교는 실제 Unity GameView 아닌 오프라인 합성. 이 세션에서 Snake 그림 변경0. 정본 `VenomSnake_KeyArt_v3.png` SHA256 `7001d199b279cb8e541fc603bd62351ab460d3b44da91bc91a2d65dc099f8fd0` 실제 원본 재대조 PASS. 독사 x=0 알파 접촉25px·작은 알파 군집548건 기술 경고 기록 유지.
- Wolf v3 실제 PNG 원본 `30b2d464fe2c456c0fa7d82f1fad51f64065b6e8379ea174548deec7d1b91b4e` **보존**, 새 `Wolf_KeyArt_v3_AlphaFix_v4.png` SHA256 `62f72e97525f0266cbb6132da8b21571594f7c0deb3b1e1749cce749c9bf1c0a` (952×1306 RGBA). 회색 가슴 매트·다리 근처 배경 조각만 국소 알파 12,088px 감소/제거, 원본대비 RGB 픽셀 변경0, 새로운 늑대 재디자인0. 원본 PNG도 ZIP에 별도 보존.
- 실제 ZIP `Limitless_Wolf_KeyArt_v3_TargetedAlphaFix_v4.zip` 2,466,565 bytes / 14 entries / SHA256 `e241535f1c505bf50f4de09317e74dbc3780be722139ff0baa02c908223765c6`. 이번 ChatGPT Sandbox 파일로 실물 납품. Chest/Rear/Leg 전후 체커보드 비교·128px 전후·Alpha 변경 지도·Manifest/픽셀별 CSV/QA 제공, ZIP testzip CRC/PNG 재Decode/SHA PASS. **게임 실제 시각 최종 통과 아님**, 털 가장자리 대표 미술검수 필요. ZIP GitHub 바이너리나 사용자 F: 자동저장으로 주장 금지.
- [실제 납품 기록](../../MonsterWolf_v3_SnakePass_WolfAlphaFix_v4_ActualDelivery_20261021.md) 최초 문서 Commit `ca455df97a405d5818d63a55f49f8b6ccd2af2ff`. `docs/art-renewal`만 커밋, 원본 공식 Field09 승인5+B/기존 18 몬스터/게임 시스템/main 변경0. Codex 별도 Chapter3 검증 방해 금지, Snake 모션/Wolf Run/Bear/Fox 제작 및 Unity 정식 적용은 사용자 승인 전 HOLD.
- 상태 `SNAKE_V3_PASS_RECOMMENDED_USER_PENDING / WOLF_V4_ACTUAL_FIX_DELIVERED / WOLF_V4_OFFLINE_QA_PASS / WOLF_V4_USER_ART_PENDING / NO_ANIMATIONS / MAIN_UNCHANGED`.



## 2026-10-21 Chapter1·2 맵 핵심 마감 관리 → 맹독뱀·늑대 기존 v3 단일 원화 실물 재검사 (최신)

- 기획 정본 `docs/planning/문서/00_프로젝트/Renewal_20261021_Map_Closeout_And_MonsterWolf_V3_Resume.md`, 발주 `Chapter1_2_Monsters_And_Beasts_Original_Art_Renewal_Assignment_20261019.md`, Issue #43/#38 확인. **Field09 승인 5+B Glow PR41 official main 반영됨; 기존 합격본 재제작 금지.** 잔여 HeatVent/Spire·Field10 예술 승인 backlog만. Codex 현재 Chapter3 FrostFieldMouse 전투 Fix v2 작업 중 → 중복 요청 금지.
- 이전 세션 자체 v3 PNG **실물 2개 이번 컨테이너에서 발견**, 이전 기록 SHA256 2/2 정확히 일치, **신규 재제작 없음**:
  - `VenomSnake_KeyArt_v3.png` 1254×1254 RGBA SHA256 `7001d199b279cb8e541fc603bd62351ab460d3b44da91a2d65dc099f8fd0`
  - `Wolf_KeyArt_v3.png` 952×1306 RGBA SHA256 `30b2d464fe2c456c0fa7d82f1fad51f64065b6e8379ea174548deec7d1b91b4e`.
- 실제 새 **검토 패키지** `Limitless_MonsterWolf_KeyArt_v3_Review_20261021.zip` **3,468,949 bytes / 13 entries / SHA256 `a5189bdb542988da69581135f137b39c98b3c5434272cb5020d13310a98fdae8`**. 원본바이트 동일 PNG2 + 개별 128px RGBA 미리보기2 + 밝기배경 테스트4 + 두 종 128px 동일 슬롯 이미지1 + 기존 Chapter2 공식5종 GitHub raw PNG와 비교하는 온라인 HTML + Manifest/QA/README. ZIP testzip CRC PASS.
- 실제 Unity `.meta` 확인: 공식 Ch2 5종은 모두 314×314 sprite rect, PPU314, Pivot center → 프레임당 1 world-unit. 하지만 GitHub raw 큰 PNG5가 현재 로컬로 내려오지 않음. HTML은 공식 실제 GitHub PNG URL을 참조하며 **네트워크 필요**, 동일 GameView RenderScale로 검증한 화면 아님. v3 PPU/WorldSize는 **미결**. 공식 5와 동배율 실제 Unity 비교 `NOT_VERIFIED`.
- 원화 미술 QA: 독사 x=0에 alpha25픽셀 접촉, low-alpha 고립 군집 다수(16px 미만 548개) → 직수입 전 아트 정리 필요 가능성. 늑대 털·발 끝 배경제거 매트 잔여 위험. 모두 **USER_ART_REVIEW_PENDING**, 전체 애니/Run/Bear/Fox 작업0.
- [실제 PNG2 원본·128px·공식5 비교 링크·QA 납품 보고](../../MonsterWolf_v3_ActualFile_Review_128px_And_Chapter2_Reference_20261021.md); 첫 문서 commit `8ee584f26e01fc3203b43f8b0c574f4cbca5fcd6`. 아트 ZIP/PNG는 채팅 Sandbox에서 제공; 브랜치에는 보고서/인계만(바이너리 GitHub 저장0, 사용자 F: 자동 복사0). 정식 장면/몬스터정의/메인 변경0.
- 정확 상태 `MAP_CORE_CLOSEOUT_SUBSTANTIAL / FIELD09_REMAINING_PROPS_BACKLOG / FIELD10_USER_ART_REVIEW_PENDING / V3_SOURCE_2PNG_FOUND_SHA_PASS / V3_128PX_REVIEW_DELIVERED / OFFICIAL_SAME_GAME_SCALE_NOT_VERIFIED / USER_V3_APPROVAL_PENDING / NO_ANIMATION_OR_PET_EXPANSION`.



## 2026-10-20 Field09 Phase2 Cliff/Fissure 실제 PNG 2종 v2 보완 납품 (현재 최신)

- 바울 대표와 Codex 검수 Phase2 Pilot v1: **기술 30PASS / 미술 Visual FAIL** (Cliff 발치 밝은 매트, Fissure 외곽 매트와 기존 Glow 붉은 띠 노출). 기획 정본 `docs/planning/문서/00_프로젝트/Field09_Phase2_Pilot_v1_VisualFail_CliffFissure_TargetedArtFix_20261020.md`, Issue #38 최신 댓글 확인.
- 기존 v1 실제 PNG에서 **두 후보만 국소 수정**: `LL_Field09_Phase2_Cliff_Blocker_v2.png` SHA256 `ad995f3cc4914759d6c88fa47c80227cb1a7c5f1a9a549679e06472402fee9f1` (13,918px 변경), `LL_Field09_Phase2_Fissure_Edge_v2.png` SHA256 `c3dc0c131c11fef72e4d210a1a43528f9882d8c50486e8da0bc15b6984ea145a` (14,574px 변경). Canvas512² RGBA, PPU128/Pivot center 제안, Collider/Sorting/Scene 원본 불변.
- 실제 ZIP `Limitless_Field09_Redesign_Phase2_Pilot_Fix_v2.zip` **3,602,303bytes / SHA256 `0e4b7bfb3784b5b97a4a719c669f9564f502d67e88c2096d32475fa69a6876c8`**, 13 entries. Assets 신규 PNG2만, Manifest 원본/수정 SHA, 픽셀별 변경 CSV 28,492개, 승인 Base+새 소품 전후/접지 확대 PNG, 온라인 원본 Glow 정확 겹침 HTML, QA JSON, 재현 스크립트. 표준 ZIP 재해제/CRC testzip/Pillow PNG Decode/SHA **오프라인 PASS**. ZIP과 PNG는 이번 채팅 sandbox에 실제 첨부. **GitHub repo에 바이너리 넣거나 바울 대표 F: 자동 복사하였다고 주장하지 않음**.
- 승인 Base Ground v1 SHA `1bd8a614988ee182640a71b9771646c3009545140e0522a3290ee3b0e3138203` / Cracked Overlay v2 SHA `0147e6aff58e5304fd71e7474a9c018958a4234ec4c2dc2cf7382a905a7be9b7` / Obsidian Slab v1 SHA `dfa3abb2c6c86abc3f94baa213428038a1c15b4c963e76fef69491a6deb09692` **실제 파일 재대조 3PASS / 수정0**. 공식 Fissure Glow PNG/meta/GUID 원본 그대로. Glow sorting -7가 Edge sorting -8보다 앞이므로 아트 외곽 정리만으로 Glow 붉은 띠가 전체적으로 사라진다는 주장은 **금지**. 독립 Unity 실제 Glow 결합 검증 필수, 지속 시 Renderer/Material/Mask 기술문제 분리해 추가 승인 받음. `OnlineCompare.html`은 GitHub 공식 Glow를 URL에서 읽어와 동일 위치 위아래로 겹침; 오프라인 PNG는 Glow 실제 포함하지 않고 GameView도 아님.
- 보고서 [Field09 Phase2 Cliff/Fissure 수정 v2](../../Field09_Phase2_Pilot_v1_VisualFail_CliffFissure_ArtFix_v2_Delivery_20261020.md) 최초 commit `6fb4701d9749b28d7735991a3b68721c713f3a14`. Codex 재현용 `Art_Tools/Field09_Phase2_CliffFissure_Fix_v2.py` commit `7e92e05f1a8cd27b17c60a6f5e4b412f5f4937fb`. 상태 `FIX_PNG2_DELIVERED / OFFLINE_QA_PASS / GLOW_RENDERMASK_RISK / CODEX_UNITY_DELTA_PENDING / USER_VISUAL_APPROVAL_PENDING / MAIN_UNCHANGED`.
- Codex 다음은 기존 PASS30/17/92 **재실행 금지**. Cliff 접지/Edge+Glow 결합/3 GameView, 기존 Main18 시각 정보만 델타 검증. 바울 대표 최종 미술 승인 전 다른 환경 소품 양산/공식 원본 적용/메인 병합 금지.



## 2026-10-20 Field09 Phase2 신규 소품 2종 실제 납품 — 최신 결정/승인 상태

- [Issue #38](https://github.com/HappyPaul812/Project-Limitless/issues/38) 및 기획 `docs/planning/문서/00_프로젝트/Field09_Redesign_Sample3_UserVisualApproval_And_Phase2_20261020.md`: **승인된 Base Ground v1/Cracked Overlay v2/Slab v1 절대 수정 금지**. 실제 SHA256 재확인 3/3 PASS (`1bd8a614988ee182640a71b9771646c3009545140e0522a3290ee3b0e3138203`, `0147e6aff58e5304fd71e7474a9c018958a4234ec4c2dc2cf7382a905a7be9b7`, `dfa3abb2c6c86abc3f94baa213428038a1c15b4c963e76fef69491a6deb09692`).
- 실제 Scene `Unity/Client/Assets/_Project/Scenes/Field_09_ObsidianScar.unity` 및 공식 원본 PNG6종 육안 확인 후 분류: **AshPatch KEEP 후보**, **Cliff Blocker와 Fissure Edge REDESIGN 이번 Pilot**, FissureGlow·HeatVent·Spire **REDESIGN 필요/HOLD 다음 묶음**. 분류/Renderer 실제 position/scale/sorting CSV는 ZIP에 포함. Cracked02 미사용 HOLD.
- 신규 `512x512 RGBA` PNG 실제 제작2: `LL_Field09_Phase2_Cliff_Blocker_v1.png` SHA256 `2e7a863547688773dbb3d6672623e0958fbab01c8241d2665d8739a0777a231c`, `LL_Field09_Phase2_Fissure_Edge_v1.png` SHA256 `7c892de74b1f3327b37f4fb3ff7673954d64542498b32f6ab76826e6ca53b1d0`. 새 원화에서 개별 원본 투명 PNG2로 추출. 합격3종 수정0.
- ZIP **`Limitless_Field09_Redesign_Phase2_Pilot_v1.zip`** (실제 ChatGPT sandbox 파일, 1,672,537 bytes, 9 entries, SHA256 **`f12b056924665eeb593d084d5a5b73ba67a1a3a335d2bd9f882a547e5b8a7ff6`**). ZIP CRC/testzip PASS, PNG2 decode/RGBA/알파/가이드선/고립픽셀 오프라인 PASS, Manifest/승인3종 해시 PASS. 승인3과 시각비교/오프라인 합성 Preview + Role/Renderer CSV 포함. **실제 Unity 시각 PASS 아님; 외곽 매트/겹침 검증 필요**.
- **GitHub에는 보고서만 커밋**(현재 대화 ZIP 바이너리 GitHub 업로드0/사용자 F: 자동저장0). 보고서 [Field09 Phase2 Pilot v1](../../Field09_Redesign_Phase2_Pilot_v1_ActualArt_Delivery_20261020.md), 최초 문서 Commit `f5cdd9821136b7582558af6af1a08d973d90b3c5`.
- Codex만 격리 Import/실제 GameView·기존 Glow/퀘스트/과열 델타QA; 기존 승인3 QA17/92PASS 재검증0. 대표 미술 승인 전 다음 묶음 제작/공식 Scene 적용/Push/main 병합 금지. 현재 `PHASE2_PNG2_DELIVERED / OFFLINE_QA_PASS / CODEX_UNITY_QA_PENDING / USER_ART_APPROVAL_PENDING / MAIN_UNCHANGED`.



## 2026-10-20 Issue #37 Field09 Cracked Overlay 1종만 보완한 v2 실제 PNG/ZIP 납품 (현재 최신)

- **Codex 격리 QA**: Base Ground Visual PASS, Slab Visual PASS — **둘 다 수정0 / SHA v1 그대로**. 유일 FAIL: Cracked Overlay의 오른쪽 x≈-1.5 밝은 균열 직선 절단.
- 기존 v1 Overlay PNG만 변경. `512×512 RGBA / PPU128 / Pivot 중앙`, Tile x≈128 인접 3개 균열 끝의 Alpha만 3,705픽셀(x100..155) 국소 조정, RGB 전체 원본과 완전 동일. Old SHA256 `56d8e0ea9bf3ca2167227362b87bb219a21d4470f317456f36eb8aba99caedeb`, New SHA256 `0147e6aff58e5304fd71e7474a9c018958a4234ec4c2dc2cf7382a905a7be9b7`.
- 신규 ZIP `Limitless_Field09_Redesign_Sample3_OverlayFix_v2.zip` **3,338,697 bytes / 11 entries / SHA256 `ec831166a753eef179da8fc283faf1fe81d1880941bce10c8d93225269cd418c`**. 실제 Sandbox ZIP/PNG 다운로드로 납품; Manifest/수정픽셀3705행/오프라인 Base 21×15 + Overlay 9×15 전후 및 접합 확대컷/QA/재현 스크립트 포함. ZIP `testzip`=None, 새 PNG 딥 검사 PASS. **Unity 실제시각 재검수 대기**.
- GitHub `docs/art-renewal`에 실제 재현용 Python 소스 `Art_Tools/Field09_Issue37_OverlayFix_v2.py` (Commit `b9dbd5e66524eb249a86e4d7cc421c12656b60dc`) 업로드. Codex는 바울 대표 F: 기존 Sample3 v1 ZIP에서 오버레이 원본1개만 읽기전용으로 꺼내 같은 아트를 자동 재생성·SHA 대조 가능. 사용자 원본·합격2종·main 변경 금지.
- [Issue37 새 v2 아트 납품 보고서](../../Field09_Redesign_Sample3_OverlayFix_v2_Issue37_Delivery_20261020.md), 보고서 commit `a50dcd86abca567906c2c3aada919af53b41bb76`. **다음 담당 Codex**: 동일 x≈-1.5 및 3개 GameView 시각 Delta QA만; 기존 31PASS/0FAIL·Main18 PASS 전체 재검사 하지 않음. 진짜 Unity에서 수직 경계 0FAIL, 바울 대표 미술승인, 별도 공식 적용승인 전 후속 Field09 아트/병합 금지.
- **정확 상태**: `ISSUE37_OVERLAY_V2_PNG_AND_ZIP_DELIVERED / BASE_SLAB_PASS_UNCHANGED / OFFLINE_QA_PASS / CODEX_UNITY_DELTA_QA_PENDING / USER_ART_APPROVAL_PENDING / MAIN_UNCHANGED`.



## 2026-10-20 Field09 새 환경 3종 기술계약 대응 — 실제 신규 PNG3 납품 (최신)

- 기획 정본: docs/planning/문서/00_프로젝트/Field09_Art_Redesign_Sample3_Technical_Contract_20261020.md 직접 확인. 기존 부분 수정 중단, 맵 구조/Collider/Main18/과열/몬스터/세린/전투/Save/Continue 보호.
- PNG3 전부 512×512 RGBA / PPU128 / 중앙 Pivot 제안. Ground Base (0,0) Tiled 21×15 — SHA256 1bd8a614988ee182640a71b9771646c3009545140e0522a3290ee3b0e3138203. Cracked Overlay (-6,0) Tiled 9×15 — SHA256 56d8e0ea9bf3ca2167227362b87bb219a21d4470f317456f36eb8aba99caedeb. Obsidian Slab (5.2,1) 월드 약 2×2 — SHA256 dfa3abb2c6c86abc3f94baa213428038a1c15b4c963e76fef69491a6deb09692.
- 신규 ZIP `Limitless_Field09_Redesign_Sample3_v1.zip`: 4,207,395 bytes / 14 entries / SHA256 4ca6ea65f6315b0e35011a902d520549ba7d944145e6ec0b05962ff945f893b4. 실제 ChatGPT 대화 파일 다운로드용. GitHub 바이너리 업로드나 F: 자동 저장 아님. 원본 공식 PNG/meta/GUID/Scene 및 main 불변.
- PNG 3/3 Decode, 지면 2종 양축 RGBA edge exact equality, ZIP `zipfile.testzip()==None`, ZIP 내 PNG SHA 대조 PASS. 3×3 반복·정확한 WorldSize 위치 모식도 포함. 다만 실제 GameView 아님; 반복 주기성/Overlay 끝단 이종재질 연결/Slab 접지 등 Unity 시각QA 대기.
- 상태: NEW_ART_PNG3_DELIVERED / ZIP_OFFLINE_QA_PASS / USER_ART_REVIEW_PENDING / CODEX_UNITY_VISUAL_QA_PENDING / REMAINING_ENV_HOLD.
- [상세 납품 문서](../../Field09_Redesign_Sample3_v1_Art_Delivery_20261020.md), 최초 문서 커밋 26edd65c25359f208170eaadf45ee9feca3178aa. 바울 대표 미술승인과 Codex 시각 QA 통과 전 나머지 자산 제작·정식 반영 금지.


## 2026-10-20 Field09 부분수정 중단 → 환경 신규제작 3종 샘플 실제 납품 (최신/최우선)

- **바울 대표 최신 결정:** Field09 v1/v2 최소 보완은 중단·역사보존. **맵 구조·Main18 조사/과열/퀘스트·충돌/몬스터/세린/전투/Save/Continue** 전부 보호. 신규 환경 미술만 다시 제작하며 전체 환경 아트 자동 발주가 아니라 **1차 샘플 3종 승인 후 다음 진행**.
- 실제 새 PNG3: `LL_Field09_Ground_Basalt_Base_Sample_v1.png` (**512² RGBA, SHA256 e41b9ee7b4f197dcd77319130b7cfc79f7da38b8f98afdc0c71cc78fa0b78a83**), `LL_Field09_Ground_Fissure_Overlay_Sample_v1.png` (**512² RGBA alpha0~180, SHA256 c29209c89701bf0a93094e22ec7bb07e78a0db507c87c04f37867a3284aebbf2**), `LL_Field09_Obsidian_Spire_Sample_v1.png` (**512² RGBA 투명배경, SHA256 529db3c18f8d15adf7bc1217e88d27838de9e5019ac7734a3530c582ba13e2af**).
- 실제 ZIP `Limitless_Field09_Environment_NewArt_Samples_v1.zip` **4,411,937 bytes / SHA256 af1475a04649b8033a5f8266ef670cdae0e998d0b0429266461f0ae18bdc75e8 / 11 entries** ChatGPT 파일 링크로 납품. PNG Decode3/3, 독립 ZIP testzip CRC PASS, PNG3 SHA 대조 PASS, 지면2종 외곽 좌우·상하 RGBA seam mismatch0. 미리보기/원화→PNG 비교/기존 공식 GitHub PNG와 나란히 보는 온라인 HTML 비교 수록. **실제 Unity 전후캡처·실행 PASS 아님**. 현재 GitHub 브랜치에는 **명세문서와 해시만**, ZIP 바이너리는 대화 첨부 파일이고 바울 대표 F: 자동 저장 아님.
- **주의:** 신규 Cracked Overlay는 투명 RGBA이므로 현재 불투명 Tiled Overlay와 동일 Render 설정임을 보장하지 못함. 기존 공식8·Field08 PNG·meta/GUID·Scene 불변. 실제 3×3 반복에서 큰 암석 무늬의 주기성, 소품 마스크 테두리, Field08 실제 접합/게임크기 화면은 **미술 검토 및 Codex 통합검증 필요**.
- 상태 `NEWART_SAMPLE3_DELIVERED / OFFLINE_FILE_QA_PASS / USER_SAMPLE_STYLE_REVIEW_PENDING / UNITY_NOT_APPLIED / NO_FULL_ART_AUTHORIZATION`.
- [새 3종 샘플 실제 납품·SHA·QA·온라인 비교 보고](../../Field09_Environment_NewArt_3Samples_v1_Delivery_20261020.md), 보고서 Commit `2278f9a95cad1b6b167de1d1fbcd409e4f180c29`. 이전 v1/v2 부분 보완 납품·미검증 기록은 이제 **이전 방식의 역사 기록**, 신규 환경 샘플이 최신 지시를 대체. 사용자 승인 후만 후속 제작 및 Codex Unity 통합.


## 2026-10-20 Field09 v2 실제 8 PNG 수정 ZIP 납품 (최신)

- **Issue #29** 확인 후 최신 공식 `main 12c69c72`의 `Resources/Main18/Environment`에서 **원본 공식 PNG8 바이너리 직접 취득·RGBA 디코드**하여 수정 PNG8 실제 제작. v1 단순 재포장 아님. 공식10 PNG·meta·GUID/원본 Unity 변경0.
- `Art_Deliveries/Limitless_Field09_ObsidianScar_Minimal_Fix_v2.zip` **2,659,837 bytes**, `SHA256 30f102c223aa127a7b6a290ef9fa503354cb9e0104faac03e6c395c2b247b8b8`, **Git blob** `380cc2c0f588f0a6d562e8250cfe223bf229cd9c`. ZIP 납품 commit `4babb98b1c90bbd001dda1cff4be46097d02cfc7`. 업로드 이후 GitHub size/sha 재조회 일치.
- 실제 수정: Ground2 **135085 / 139085px**, 외곽88px 질감 블렌딩·상하좌우 RGBA 반복 mismatch0. Guide6 **3120 / 2457 / 3035 / 2258 / 2297 / 2905px** 원본 공식 안내선 근처 밝은 무채색 경계픽셀 국소 제거. 모든 수정 PNG8 RGBA512x512 재Decode/PixelRoundtrip PASS, 원본PNG CRC PASS. ZIP `Fixed_Candidates/PNG8 + Preview/Before_After_8.png + Manifest + Changed_Pixels.csv + VisualFail_Cases.csv + README + QA` 총14 entries 표준 STORED 작성. **GitHub Connector ZIP readback이 크기 제한으로 빈 값을 반환하여 Python `zipfile.testzip()` 독립 검증은 아직 없음**; Codex 최초 게이트로 지정.
- **중요 구분:** `ART_V2_8PNG_DELIVERED / GITHUB_BLOB_VERIFIED / OFFLINE_PNG_QA_PASS / USER_ART_REVIEW_PENDING / ZIP_INDEPENDENT_TEST_PENDING / UNITY_VISUAL_QA_PENDING / OFFICIAL_UNITY_NOT_APPLIED`. 이전 실제 화면 반복회색띠6·가이드잔여6종 **Runtime에서 해결됐다는 주장 금지**. 같은 카메라 v1 FAIL→v2 Delta QA로 0FAIL 입증 후 대표 미술 승인·별도 공식 Unity 적용.
- [v2 실제 아트 PNG8 납품·해시·픽셀수·Codex 검수 게이트](../../Field09_ObsidianScar_Minimal_Fix_v2_Real_PNG_Delivery_20261020.md), 문서 commit `5b84285d3ef462cab1e7a4fc4a99360d02239d6e`. v1 손상·재포장 및 v1 Unity Visual FAIL 기록 보존; main 직접 병합/Push 없음.


## 2026-10-19 v3 독사·Wolf PNG2 실제 파일 납품, Field09 소스 접근 보류 (최신)

- 독사 `VenomSnake_KeyArt_v3.png` 1254×1254 RGBA / SHA256 `7001d199b279cb8e541fc603bd62351ab460d3b44da91bc91a2d65dc099f8fd0`; 늑대 `Wolf_KeyArt_v3.png` 952×1306 RGBA / SHA256 `30b2d464fe2c456c0fa7d82f1fad51f64065b6e8379ea174548deec7d1b91b4e`. 두 개 모두 현재 세션에서 **실제 별도 PNG 파일로 생성**하고 디코드/투명도/해시 확인; GitHub 바이너리 및 대표 F: 디스크 자동 저장0. 미술 승인, 공식 몬스터5 원본 PNG 동배율 비교, Unity 적용 미완료.
- Field09 v1 재포장/격리 기술 검사 PASS 기록과 실제 화면 아트 FAIL(지면 반복띠6/가이드6종) 구분. 기존 8개 공식 PNG와 원본 스크린샷이 현재 이 세션 컨테이너에 없어서 픽셀 원본 보존을 검증하는 Field09 v2 실제 수정8PNG/ZIP **제작·납품0**. 공식 원본/실물 화면 확보 이후 국소 수정 필요. 재포장만 반복/가짜 합성 비교 금지.
- `KEYART_V3_2PNG_DELIVERED / USER_STYLE_PENDING / REAL_OFFICIAL_COMPARISON_BLOCKED / FIELD09_V2_NOT_DELIVERED / ANIMATIONS_HOLD / UNITY_UNCHANGED`. [상세 작업·한계·SHA](../../MonsterWolf_v3_KeyArt_Actual_PNG_And_Field09_Blocker_20261019.md), 최초 문서 commit `2f38e4096f2ec3228284aba9ad97d1bf7cee93e1`.


## 2026-10-19 Chapter2 품질 게이트 및 잘못된 이미지 비교 정정 (최신)

- 새 기획 정본 `docs/planning/문서/00_프로젝트/Field09_Zip_Header_Repair_And_MonsterWolf_Chapter2_Quality_Gate_20261019.md` 직접 열람. 바울 대표는 **VenomSnake v2·Wolf v2를 미술 품질 보류**하고 Chapter2 공식 몬스터 5종(11~15)의 명암·형태·질감·액션 완성도를 기준으로 재설정. **32×32 확대만 하는 방식 금지**.
- 직전 세션이 생성한 뱀/늑대 2장의 레이아웃형 'Concept Art' 하단 비교는 **공식 5종 원본의 실제 PNG·실게임 렌더 배율 비교가 아님**. 부정확한 비교 이미지이므로 **미술 승인/실게임 사이즈 증거로 사용 금지**. 비교 UI 등 홍보용 장식과 게임 납품용 원화 구분 필수.
- 상태: `V1_REJECTED / V2_USER_QUALITY_HOLD / CHAPTER2_QUALITY_TARGET_CONFIRMED / REAL_COMPARISON_UNVERIFIED / V3_KEYART_REVIEW_PENDING / NO_FULL_ANIMATION / NO_BEAR_FOX / UNITY_UNCHANGED`.
- 다음: 기존 공식 Sprite 5종의 실물 고유 프레임·메타와 PPU·게임 World Size를 확인하고, **뱀/늑대 독립 고해상도 단일 포즈 원화 1장씩**, 정확한 실물 5종과 동일 스케일 비교판 제출. **바울 대표 스타일 승인 전** 새 20/6프레임, 추가 Bear/Fox 그림 제작 금지.
- [상세 정정 기록](../../Monster_Wolf_Chapter2_Quality_Gate_Correction_20261019.md), 문서 commit `3f3002cca53c080bfe7b0f023a3219b5dddb4332`. 기존 손상 Field09 ZIP 재포장은 Codex 별도 기술 작업.


## 2026-10-19 맹독뱀·Wolf v1 반려 → v2 실제 PNG 파일럿 신규 납품 (최신)

- **바울 대표 확정:** `Limitless_Monster_Renewal_Pilot_VenomSnake_v1.zip`은 '뱀이 무섭지 않음', `Limitless_Beast_Companions_Wolf_v1.zip`은 '보노보노에 나오는 강아지처럼 만화적임'으로 **둘 다 v1 반려**. 최종 미술 승인 이력으로 쓰지 않음.
- v2 아트 별도 제작 완료(채팅 ZIP 실제 납품, GitHub 바이너리·대표 PC F: 자동 업로드 아님). **뱀** `Limitless_Monster_Renewal_Pilot_VenomSnake_v2.zip` 82,330 bytes / SHA256 `b4d2c023c312893bb5035620bcfa049131b25b9a471920e4da16c60481ef4e38`, PNG26 / 5동작×4프레임, 시트5장128×32 RGBA. 날카로운 머리·독니·열린 입·S자 긴장/공격성 강화. **Wolf** `Limitless_Beast_Companions_Wolf_v2.zip` 47,659 bytes / SHA256 `cbcb62a766ae044bf4b1ca549eeb16027f91938aab5044eb7d701a574ef106cd`, PNG12 / Run384×40 6프레임12fps / IconFrame04 crop / 40px 확인 이미지. 길고 좁은 주둥이·선 귀·탄탄한 다리·현실적인 판타지 야수 체형 강조.
- 두 ZIP CRC/전체PNG decode/SHA/프레임 시트 대조/프레임 경계Alpha0·프레임 중복0 **오프라인 PASS**. **최종 상태 `V1_REJECTED / V2_ART_DELIVERED / V2_OFFLINE_QA_PASS / USER_V2_ART_APPROVAL_PENDING / UNITY_NOT_APPLIED / RUNTIME_NOT_VERIFIED`**.
- Bear/Fox 신작은 Wolf v2 미술 승인 전 제작 **HOLD**. 몬스터18·펫3 기존 애니메이션/권리/공식 아트/GUID/meta/Scene/Quest/Save/펫패시브 보호. 승인 이후에만 Codex 격리 worktree 신규 Import 및 실제 Runtime/접근성 회귀.
- [v1 반려 사유·v2 실제 자산 규격·납품 SHA·Codex 후속 정본](../../Monster_Beast_Pilot_v1_Rejection_v2_Delivery_20261019.md), 담당 `docs/art-renewal`; 신규 문서 최초 커밋 `213457cd1547254969bd71cbe29bf02a3cb31ca6`. **이전의 v1 납품·미술 승인 대기 표기는 모두 역사 기록**입니다.


## 2026-10-19 Field09 공식 아트 8종 국소 최소 보완 — 실제 ZIP GitHub 납품

- **바울 대표 작업 범위 승인:** 기존 Main18 공식 환경 PNG 8종의 실제 지면 경계/흰 가이드선만 국소 수정. 디자인/역할/원본 경로/색감 보호, 전체 재디자인 금지. `AshPatch_01`·`Ground_Cracked_02` 완전 보호. 이전 Field09 기존 아트 감사의 '0종 확정'은 **이후 사용자 실제 결함 보완 발주 전에 작성한 역사 기록**이며, 현재 이 8종 국소 작업이 승인됨.
- 원본은 `main` `675988c9f2c5c507d9a696b0378be27c0bd3309b`, `Resources/Main18/Environment/ObsidianScar_*.png` 8개 그대로 보존. **별도 ZIP으로만** 픽셀 변경한 8종 후보를 제작하고 `docs/art-renewal` 브랜치에 GitHub 바이너리 납품 **실제 업로드/목록 크기 검증**. ZIP은 바울 대표 로컬 `F:`에 자동 생성·저장한 것이 아님.
- 파일: [`Art_Deliveries/Limitless_Field09_ObsidianScar_Minimal_Fix_v1.zip`](https://github.com/HappyPaul812/Project-Limitless/blob/docs/art-renewal/Art_Deliveries/Limitless_Field09_ObsidianScar_Minimal_Fix_v1.zip); **2,995,422 bytes, 13 entries**(실사용 수정 PNG8 + Manifest + QA표2 + README + Codex HOLD), **SHA256 `7dfa2417a8135e29e3e72c7d7921d3ade76fbedfdb376f764c09b02892296139`**, GitBlob `34bce32d0d91b9ef8167308383355590d3834f9f`, 최초 바이너리 납품 commit `434f506ff20b9b6cf99ab9937616a76803467ae0`.
- **실제 변경 범위:** Ground Base **21,919px** / Ground Cracked01 **22,859px**, 모든 변경이 12px 외곽 대역 안이며 RGBA 좌우·상하 seam mismatch**0**. Cliff Blocker **2,363px**, Fissure Edge **895px**, Fissure Glow **2,785px**, HeatVent **873px**, Obsidian Slab **2,030px**, Obsidian Spire **1,169px** — 기준 원본의 밝은 무채색 낮은 alpha 가이드계열 바깥 프레임 픽셀만 선별 제거. 원본/후보 각 SHA·바이트·BBox `QA/Original_Source_SHA256_and_Delta.csv` 및 `Manifest.json`에 모두 기록.
- 오프라인 QA: 원본 각 PNG와 수정 PNG8 RGBA512×512 decode 및 픽셀 roundtrip **8 PASS**, 지면2종 edge0·중심부 변경0, 가이드6종 alpha 제거 픽셀 각각 존재 확인. ZIP 각 Entry local/central CRC를 작성하여 업로드한 GitHub Blob SHA/크기 확인. **GitHub 바이너리 커넥터는 >1MB ZIP 본문 다운로드를 비워 돌려주므로 이번 세션에서 ZIP를 Python zipfile로 별도 재다운로드 CRC 실측한 것은 아니며**, Codex가 추후 바이너리를 직접 받아 `testzip`/Manifest 재확인 필요.
- **품질 보류:** 지면의 `GroundCrackedWest` Tiled Overlay와 다른 Ground Material 간 **이종 접합부가 완벽한지 아직 실제 Unity 1280/1600/1920 GameView 미검증**. 가이드 자동 삭제가 Cliff 실루엣 일부 픽셀과 겹치는지 실제 장면 확인 필요. 본 패키지는 아트 최소 수리 **후보**이고 바울 대표 최종 수정본 미술 승인과 공식 Unity 적용/Runtime PASS와 다름.
- 상태 `DELTA_ART8_DELIVERED / OFFLINE_QA_PASS / USER_DELTA_VISUAL_REVIEW_PENDING / UNITY_NOT_APPLIED / RUNTIME_NOT_VERIFIED`. Codex 작업은 바울 대표 승인 후에만 **별도 `codex/*` worktree**에서 기본 원본SHA 대조→Importer GUID/meta·Scene Sprite 참조 보호→지면 접합/기존 가이드선 흔적·Collider/Quest/과열/세린/Save 회귀. `main` 직접 Commit/Push/병합 금지.
- [Field09 정식 납품/기술 QA 문서](../../Field09_ObsidianScar_OfficialArt_MinimalFix_v1_Delivery_20261019.md), 최초 문서 commit `935c53686e5a464e483221f36480f0bd958f5e8f`.

## 2026-10-19 환경 신규제작 일시 마감 / 몬스터18·기본 펫3 감사 및 두 파일럿 납품

- 바울 대표 최신 지시: 환경 지도 **신규 아트 제작 일시 마감**, 미해결 환경 기술/승인 게이트는 역사대로 독립 유지. Chapter1·2 **등록 몬스터18 + 기본 펫 Wolf/Bear/Fox3** 소스 감사 및 **非공식 몬스터1 + Wolf1** 오리지널 파일럿 신규 PNG 제작 승인. Phase2 Bear/Fox 그림은 Wolf 미술 승인 전 HOLD. 기준 `main` **`675988c9f2c5c507d9a696b0378be27c0bd3309b`**, 기획 `docs/planning/문서/00_프로젝트/Chapter1_2_Monsters_And_Beasts_Original_Art_Renewal_Assignment_20261019.md`.
- 실제 최신 `Resources/MonsterDefinitions` 01~18 **18개 YAML 전수 검토**. `11~15` Chapter2 보호된 공식 몬스터5종, `18` Main20 공식 보스 v3, `16~17` Main18 등록 시트(최종 사람 미술 승인 필요)는 **무단 재제작 금지**. `05~10`도 이미 개별 전용 시트·프레임(보스 포함)이 있어 저작권·승인 근거 확인 전 KEEP/HOLD. 기존 ThirdParty 후보 `02 venom_bee`(2D!PIXX CC BY 표기3.0 vs 원본4.0 확인 필요), `03 forest_spider`(ethanf30games CC0), **`04 venom_snake`(XenosNS CC0)** 중 실제 32×32/4프레임/8fps 안정 contract 가진 `venom_snake`를 첫 신작 대상으로 선정.
- **A 몬스터 파일럿 실제 ZIP:** `Limitless_Monster_Renewal_Pilot_VenomSnake_v1.zip` **81,582 bytes / 35파일 / PNG26개**, SHA256 **`8eb8d512b1ec1249f18f4770616e988acbee449dfc74a63678eb5916fb37d303`**. 새로운 독청록 뱀 실루엣 **Idle/Walk/Attack/Hit/Defeat 각4 = 20개 32×32 프레임** → 128×32 시트5 + 개별 PNG20 + Contact PNG1 + 애니메이션 GIF. `Monster18_Source_Rights_Audit.csv` 18행, `Source_Mapping.csv`, `Animation_Contract.csv`, Manifest SHA, QA/권리/통합 인계 포함. Idle/Attack 기존 C# sheet slicing과 호환; Walk/Hit/Defeat는 신규 Sprite12개를 승인 후 Codex가 Explicit 프레임 배열에 별도 연결해야 실제 실행됨. 기존 CC0 원본/몬스터ID/독/AI/Quest/Save 변경0. 상세 [VenomSnake 납품·18종 감사](../../Monster_VenomSnake_Original_Art_Pilot_v1_Delivery_20261019.md), 최초 기록 커밋 `713da1bfc92daf5056608b0e017ea77d38b90187`.
- **B Wolf 펫 파일럿 실제 ZIP:** `Limitless_Beast_Companions_Wolf_v1.zip` **55,181 bytes / 20파일 / PNG10개**, SHA256 **`d6c490df6a458c95ad55e2f0eb1b902c4db5768aee529184a335545b00bdb56b`**. 새 픽셀 Wolf LEFT Run 시트 **384×40 = 6×(64×40), 12FPS**, 6개 Frame PNG 및 기존 아이콘 `IconFrameIndex4` 동일 픽셀 Crop, ContactSheet/40px Preview/ GIF. 현재 검증용 ScratchIO CC0 원본 `Resources/CompanionAssaultValidation/Wolf_Run.png` **실제 코드 실사용**; 옛 README의 미연결 표기는 낡았음. 신규 코드를 자동 변경하지 않고, 미술 승인 후 Codex만 새 Resources 경로+RunResourcePath 교체. 현재 기본 Wolf Direct+5%, Bear HP+10%, Fox AGI+2, Beast 슬롯0/턴0/HP0, 세린 기본 Fox·비사수 주인공+세린 동행 시 펫 접근·몬스터펫100Talent 규칙 보호. 상세 [Wolf 납품·3종 계약](../../Beast_Wolf_Original_Run_Pilot_v1_Delivery_20261019.md), 최초 기록 커밋 `9ca1628cd46005ffd087dde14e48914a37c1c70c`.
- **Bear/Fox 미술 제작0, 규격만 확인:** 현재 Bear **320×33 = 5×(64×33)**, Fox **384×36 = 6×(64×36)**, 둘 다 12fps/LEFT/하단중앙 Pivot, Catalog 기존 IconFrameIndex0. Wolf 프레임 수를 억지로 강제할 수 없음. Wolf 미술 승인 후 2종 새 실루엣 별도 발주·제작.
- **오프라인 QA:** A ZIP CRC PASS, PNG26 decode/Manifest SHA PASS, 20개 프레임 비어있음0, 사방 경계 비투명0, 동일프레임 중복0, 분리 PNG 시트와 byte일치. B ZIP CRC PASS, PNG10 Decode/Manifest SHA PASS, Run6·Icon index4 픽셀 정확·프레임 edge0·반복 유니크6. 기존 ThirdParty PNG 복제/수정0. **두 파일럿 모두 `USER_ART_APPROVAL_PENDING / UNITY_NOT_APPLIED / UNITY_RUNTIME_NOT_VERIFIED`.**
- 새로운 png는 ChatGPT 다운로드 ZIP로 제공됨; 바울 대표 로컬 `F:`나 GitHub 본체 자산에 직접 저장한 것 **아님**. 몬스터 공식 승인/기존 TTS/Unity Scene·Animator·GUI/Quest/Save/아이템/Gold/GUID/meta 등 무단 변경0. GitHub `docs/art-renewal` 문서 커밋만; `main` 직접 Commit/Push·병합·강제 Push 없음.
- **다음 게이트:** 바울 대표가 ① VenomSnake 미술 시안 5동작 ② Wolf Run·40px 아이콘을 **각각 승인/수정 지시** → Codex가 이후 별도 `codex/*` worktree에서 신규 Import·Sprite GUID·프레임 배열 및 사수 '동료의 습격'·펫 시설/세린/Fox·MonsterPet·Save/16:9·4:3 QA → 필요 범위만 승인 후 반영. Bear/Fox 제작은 Wolf 파일럿 승인 이후. 현재 미술 승인도 Runtime 승인도 없음.

## 2026-10-19 Field08 공식 아트 유지 종료 및 Field09 ObsidianScar 기존 아트 감사

- **바울 대표 확정:** `Field_08_RedRift` 공식 Main17 환경 아트를 **그대로 유지하고 추가 PNG/ZIP 제작 생략 승인**. **상태 `CLOSED_EXISTING_OFFICIAL_ART_PROTECTED`**. Field07 실제 적용 후 Field07↔08 색감·경계 문제 *입증 시* 별도 최소 보완 제안만 허용; 승인 자산 무단 교체 금지. 기존 Field08 감사 [정본](../../Field08_RedRift_ExistingOfficialArt_Audit_20261019.md) 유지.
- 다음 `Field_09_ObsidianScar`은 최신 `main` **`675988c9f2c5c507d9a696b0378be27c0bd3309b`** 기준 읽기 전용 조사. 실제 Field09 Scene `f02ef9f2eccba4a32cc9afb7e819a3f9536816fc` **GameObject18, SpriteRenderer9(모두 표시), MeshRenderer1(텍스트), BoxCollider2D6**. Sprite9는 전부 Main18 전용 `Resources/Main18/Environment` 등록 PNG와 **GUID/fileID21300000 일치**, 따라서 활성 무료/임시 환경 Sprite 없음. 공식 환경 PNG 총10, 사용9, `ObsidianScar_Ground_Cracked_02.png` 1개 등록·미사용.
- 현행 지면 구조 `ObsidianScar_Ground_Base.png` **Tiled 21×15**, 위에 `ObsidianScar_Ground_Cracked_01.png` **Tiled 9×15, 위치(-6,0), Alpha255 불투명**. 기존 Main18 기술 QA는 `PASS_WITH_NOTE17/FAIL_BLOCKING0`, **`USER_ART_REVIEW_REQUIRED17`**. *미술 승인 완료라고 절대 해석 금지*.
- Main18 `main_18_black_heat` 목표13, 동쪽 Field08 왕복·서쪽 폐쇄 안내와 Field10 미래 연결 정의, 과열0~2(3차 중첩 HP8% 피해 후0), 냉각약/몬스터2/세린·접근성·Save 보호. 이전 `Main18_Final_QA` **Runtime 고유500PASS/0FAIL**은 과거 Codex 검수로 재사용하며 이 세션은 실행0.
- **확정 교체 필수 PNG 0종.** 단 조건부 가시성 검수 항목: (1) **Ground_Base + Ground_Cracked_01**의 반복·서쪽 오버레이 경계, (2) Main18 아트 QA에서 원본 흰 가이드 형태 선/테두리 문제가 기록된 **Cliff_Blocker/Fissure_Edge/Fissure_Glow/HeatVent/Obsidian_Slab/Obsidian_Spire 6종**. 실제 HUD 포함 화면에서 가이드·seam이 식별되고 Import/Tint/기존 배치로 해결 불가능한 개별 범위만 **바울 대표 별도 미술 발주 후** 픽셀 최소 보완 검토. `AshPatch` 및 미사용 `Cracked02` 임의 재제작·등록·활성화 금지.
- 원본 QA의 1280/1600/1920 캡처 파일 **기록 경로만 확인**, GitHub 바이너리 픽셀 직접 열람·새 Unity RenderTexture 캡처 검증은 하지 않았음. 결함을 실제 현재 게임에서 확인했다는 표현 금지. `main` Scene·.meta/GUID·Art·Main18/Heat/Quest/Collider/Save/LocalDirty 및 PNG/ZIP 변경0.
- **상태 `FIELD09_SOURCE_AUDIT_DONE / CONFIRMED_MUST_REPLACE_ENV_PNG_0 / VISUAL_DEFECT_REVIEW_REQUIRED / NO_NEW_PNG_AUTHORIZED / UNITY_UNCHANGED`**. [Field09 상세 감사 및 최소 보완 게이트](../../Field09_ObsidianScar_ExistingArt_MinimalReplacement_Audit_20261019.md), 문서 첫 기록 커밋 **`48f3a44ddba08603fe5741f427dc6b93078ae450`**. 브랜치 `docs/art-renewal`, `main` 직접 Commit·Push·병합 없음.
- **다음:** 바울 대표 필요시 Field09 실제 게임 화면 국소 검수 범위 확정 → 결함 확정된 PNG만 개별 아트 보완 범위 승인 → 그 뒤 실제 제작. 보완 승인 전 신규 PNG 생성 금지. Field10 이후는 별도 지시 필요.

## 2026-10-19 Field08 RedRift 기존 공식 아트 감사 — 새 PNG 제작 확정 0종

- **사용자 최신 결정:** Field06 v1.1 및 Field07 v1의 **미술 승인 완료**. 이전 섹션의 이들 `USER_ART_REVIEW_PENDING`은 제작 당시 상태 이력. 다만 현재 `main`의 원본 Unity/Runtime 공식 적용 완료까지 포함하는 승인은 아니므로 별도 적용·검증 여부는 각각 최신 Codex 작업으로 확인.
- 기준 `main` `675988c9f2c5c507d9a696b0378be27c0bd3309b`, GitHub `Field_08_RedRift.unity` blob `6100dde3685e26c85b06fd2d4f06995fb6d582ee` 원문 YAML 전체 직접 감사. 저장 GameObject **428 / SpriteRenderer375(표시7·비표시368) / MeshRenderer45(표시30·비표시15)**. 표시 중 **37 Renderer는 공식 Main17 환경 PNG와 연결**되어 있음.
- 표시되는 7 SpriteRenderer: Obsidian `RockWest`/`RockNorth` 2, CanyonLip2, DeadShrub3. 표시되는 Mesh30: Ground1, DeepCrack1, Glow1, Ash24, Obsidian3. 기존 Grass/AshSoil315, 남북 Road30, BrokenTrack10, Tree5는 GameObject 비활성; AshCrack8 및 옛 Branch6/Track8은 Renderer.enabled=0. **비표시 임시 Sprite를 전부 신규 아트 작업으로 오인하지 않는다.**
- 정본 원본 아트 `_Project/Art/Environment/Chapter2/RedRift/` **PNG9개 등록/7종 실제 적용/CrackedGround2종 의도적 미사용**. 원본 1254px, 기등록 meta/GUID·Materials `Ground/Fissure/Glow/Ash/Obsidian` 보호. 원본 ZIP SHA `a238bc2eca0450b95fb5a61cd8cc655018bff82e54096fa91cfb2f7f424e19fb`은 기존 공식 감사 보고 값. 로컬 ZIP 직접 열람하지 않음.
- `Main17_Field08_Art_Applied.md`, `Main17_ArtAudio_QA.md` 등 기존 **270 고유 PASS/0FAIL**, DeepCrack 충돌과 북남 우회, 3해상도 HUD 포함 가독성·seam PASS를 재사용 **(새 QA로 재실행하지 않음)**. 원본 Material/Sprite 연결 현재 YAML은 직접 확인.
- Field07 승인 v1은 **최신 main Field07 Scene blob이 과거 `2f267575bfbd1d7802b58c8653c2b33d7a84d6ac`와 동일**하여, 승인만으로 실제 렌더 적용 완료 단정 금지. 조건부 후보 1개: **Field07 서쪽(-8,0) ↔ Field08 동쪽(+7,0) 왕복 진입 색감/타일 경계**를 승인된 Field07이 실제 설치된 뒤 Codex가 동일 카메라로 재검토. 눈에 띄는 결함이 *입증되는 경우에만* 새 경계 Decal 또는 Material Tint를 사용자 별도 미술 범위 승인 뒤 검토. 현재 신규 PNG 정당화 증거0.
- Field08 `Field08_WestToField09.asset` 전환 정의도 존재하므로 Main17 당시 서쪽 차단 설명으로 현행 연결을 임의 삭제/신설하면 안 됨. Quest/Player/세린/Collider/Spawn/Save/Official Art 보호.
- **최종 상태:** `EXISTING_OFFICIAL_ART_AUDIT_COMPLETE / CONFIRMED_NEW_PNG_REQUIRED_0 / CONDITIONAL_VISUAL_BRIDGE_CHECK_PENDING / NO_NEW_ASSET_AUTHORIZED / UNITY_UNCHANGED`. 제작 PNG 0, ZIP 0, GitHub 문서+인계만 담당 `docs/art-renewal` 커밋. 최신 상세 [Field08 공식 아트 감사 정본](../../Field08_RedRift_ExistingOfficialArt_Audit_20261019.md), 최초 감사 커밋 `f3315356f9d8ba54e192fa8acdd4cdedc8d9d3d6`.
- 다음: 바울 대표 감사 결론 승인 → 필요 시 Field07/08 동일 카메라 격리 연결 화면만 확인 → 실제 문제와 별도 범위 승인 전까지 **공식 PNG 재제작·덮어쓰기 및 Field08 신규 제작 금지**. 다음 Field09 오리지널화도 별도 사용자 기획 발주 후 진행.

## 2026-10-19 Field06 v1.1 기술 보완 및 Field07 v1 신규 아트 — 두 ZIP 납품

**최신 정본 우선 (2026-10-19 오후 기준):** 기획 `docs/planning`의 `Field06_Art_v1_UserVisualApproval_TechnicalFix_20261019.md`, `Chapter2_Field07_AshenReach_Renewal_Art_Assignment_20261019.md`에 의해 **Field06 v1 미술 방향은 바울 대표 승인**, 단 **기술 수정/Unity 정식 적용/PR·main 병합은 미승인·미완료**. 기존 역사적 Field06 `USER_ART_REVIEW_PENDING`을 오늘 현재 상태로 오인하지 않을 것. Field04/Arbel/Field05는 승인 적용 정본 유지.

### 작업 A — Field06 v1.1 기술 최소 보완

- 제작 ZIP: `Limitless_Field06_ScorchedTrail_Renewal_Art_v1_1.zip`, **1,399,079 bytes / 41파일 / PNG29(실사용22 + Preview/QA7)**, SHA256 **`d8551df7315495dcc6e4556ec33f30b711af8aeb85dc7b0a1c3612a5a6197f42`**. v1 ZIP `d01f797dd5566c33c6bf917a397c2032f5fc44fcf31a53dc328807e912a23b70` 보호·무변경.
- v1 실사용 PNG22 중 **Road Upper/Lower/WestEnd Upper/WestEnd Lower 4개만 v1.1 기술 수정**. 기존 그림의 상하 위상과 실제 y=+0.5/-0.5 행이 반대로 읽히는 배치 오류를 교정하고, 중앙 경계 Alpha0 자리에 불투명한 동일 RGBA 연결 한 줄 부여. 기존 Ground3/Props7/선택 Runtime6/Decal2 **실사용 PNG18개 모두 v1 SHA/바이트 동일**. 새 Road4는 128×128 RGBA PPU128 Center/Point NoMip.
- `Road_EW_Placement_Proposals.csv` A30/B42 72행은 새로운 v1.1 파일명으로 갱신했으나 **A/B 사용자 최종 결정 없음**. 기존 `Renderer_Mapping_363.csv` 원본 source/coord 보존, **Road30은 `LAYOUT_GATE_REQUIRES_A30_OR_B42` 명시**. 원본 Scene을 Sprite-only 교체로 처리하지 말 것.
- QA: 중앙 불투명 연결 128px(직선 Upper/Lower), WestEnd 동일 중앙 결합, 직선 반복·End→직선·UpperLower **6조건 seam RGBA mismatch0**; ZIP CRC/PNG29 해독/Manifest22 SHA PASS. Props 7 새 후보 Alpha 접지 수치표만 제공하고 기존 소품 PNG는 전혀 수정하지 않음. Codex가 원본 Sprite.rect/본체 Alpha/Collider 차이를 실제 측정한 후 개별 문제 확정 필요.
- **Runtime Grass 49개 비활성화 및 Unity Sorting/실제 빈틈 문제는 Codex 영역.** 717 PASS/0 FAIL은 Codex v1 이전 격리 QA이므로 v1.1 재검증으로 승격 금지. 현재 `USER_V1_VISUAL_DIRECTION_APPROVED / ART_V1_1_OFFLINE_QA_PASS / ROAD_A_B_UNDECIDED / OFFICIAL_UNITY_NOT_APPLIED / RUNTIME_NOT_VERIFIED`.
- [납품·기술 QA 정본](../../Field06_ScorchedTrail_Renewal_Art_v1_1_TechFix_Delivery_20261019.md), 문서 첫 커밋 `c189e8a784d33c979b58b4800e5993740ca53e86`.

### 작업 B — Field07 AshenReach v1 오리지널 신규 미술

- 실제 GitHub `Field_07_AshenReach.unity` blob `2f267575bfbd1d7802b58c8653c2b33d7a84d6ac`: **정적 SpriteRenderer372 = AshSoil315/Road30/AshCrack8/BrokenTrack10/CanyonLip2/Tree5/Rock2**, 기존 Road30은 남북형. Runtime `Chapter2Main16Flow.CreateAshMarks()`는 첫 `AshSoil_` Sprite를 선택해 **WindlessAsh7개** 생성하므로 새 Ground 적용 시 재 입자의 불투명 사각형 표현·가독성 변화를 꼭 Codex가 별도 테스트해야 함.
- v1 ZIP **`Limitless_Field07_AshenReach_Renewal_Art_v1.zip`**, **477,759 bytes, 27파일, PNG18(실사용15+Preview/QA3)**, SHA256 **`5d398295b6f98491a294628a18763b6d72e0dedfdf5f691ccd2e8d0539150403`**. 새 후보 PNG15=Ground3/Road4/Props5/Decal2/별도 Runtime 선택1. 본체/세린/불씨망령/공식 자산·이전 Field 아트 재사용/덮어쓰기0.
- `Renderer_Mapping_372.csv` 이름 고유372·GUID/fileID/XY/Sorting/Flip/target, `Road_EW_A_B_Proposals.csv` A30/B42 후보72행, `Runtime_WindlessAsh_7_Audit.csv`, Manifest15 SHA 및 Alpha footprint·PPU/Pivot·QA, Contact Sheet·실제 PNG 합성 Preview(실 Unity 캡처 아님) 포함. **오프라인 Ground18 + Road6 =24 seam RGBA mismatch0**, ZIP CRC/PNG18 Decode/SHA PASS.
- Main16 12목표/세린(4,-2), 조사·목격(7,0)(4,0)(1,-2)(-1,1)(-3,0)(-3,-1)(-8,0), Path Hearing/공식 Ember Wraith·아르벨왕복/Save/도보·휠체어 모두 보호, **실제 Unity 검증 전**.
- **상태:** `ART_DELIVERED / OFFLINE_QA_PASS / USER_ART_REVIEW_PENDING / ROAD_LAYOUT_UNDECIDED / RUNTIME_ASH7_HOLD / UNITY_NOT_APPLIED`; A30/B42 사용자 승인 전 Scene 이동/추가 Renderer12 생성 금지. Runtime WindlessAsh 선택1도 별도 코드 승인 전 자동 적용0.
- [Field07 납품·검수 정본](../../Field07_AshenReach_Renewal_Art_v1_Delivery_20261019.md), 문서 첫 커밋 `670173ee19d422992086f4dd11644ad4b1b32136`.

**둘 다** 이 ChatGPT 세션에서 생성해 다운로드로 전달. 바울 대표 PC F: 드라이브에 자동 저장했다고 말하지 않음. GitHub 문서 커밋은 `docs/art-renewal` 전용이며 main/Unity 원본/GUID/meta/Save/사용자 미커밋/Monsters/Chapter3 변경 없음. 다음: Field06은 Codex 소규모 Delta QA, Field07은 바울 대표 시안 미술 승인 후 Codex 격리 통합. Field07 미술 검토 전에 Field08 공식 자산 중복 제작 착수 금지.

## 2026-10-19 Field06 ScorchedTrail 환경 리뉴얼 v1 제작·ZIP 납품

- **최신 확인 기준:** `main` `675988c9f2c5c507d9a696b0378be27c0bd3309b`; 기획 발주 `docs/planning/문서/00_프로젝트/Chapter2_Field06_ScorchedTrail_Renewal_Art_Assignment_20261019.md`. 현행 Field04 승인42길/Arbel 공식23종/Field05 공식 B42는 모두 **기존 공식 적용 자산**, 재작업 금지. 이전 본 인계에서 Field05 A/B 미선정이라고 쓴 부분은 2026-10-19 그때의 **역사 기록**이며 최신 main Field05 B42 공식 적용 상태가 우선.
- 실제 GitHub Field06 Scene(원본 blob `01c31f42fb1ff477f496193f14ca9c1e349ad7fc`) **static SpriteRenderer363 = Grass315 + Road30 + Props18** 분석. 21×15 지면/원본 Ground Source ID 104·105·106개, Road 기존 15행×2열 **남북형**. `Chapter2Main15Flow.BuildEnvironment`는 **Runtime MeshRenderer Quad6** 추가하며 x<2 Grass tint/x<-3 짝수 Y 비활성화 처리 → 정적 렌더러와 분리. Main15 입장 (7,0), 조사 5곳·세린(-6,1), Encounter4 원본 위치 및 Quest12·기능 보호.
- 실제 제작 다운로드 **`Limitless_Field06_ScorchedTrail_Renewal_Art_v1.zip`**, SHA256 **`d01f797dd5566c33c6bf917a397c2032f5fc44fcf31a53dc328807e912a23b70`**, 크기 **1,362,496 bytes**, **38파일/PNG28**(새 실사용 후보22 + Preview/QA6). **새 PNG22종**: 정적 후보 **14**(Ground3/Road4/Props7), 별도 사용자 개별 승인 선택 **8**(Main15 Runtime Quad6용 후보·새 Decal2). 기존 Field04/Arbel/Field05/세린/몬스터 Sprite 복사·재제작·덮어쓰기0.
- **A30 / B42 동서 Road 배치는 둘 다 제안만**, 기존 남북 Road30의 위치 이동이 필요하므로 **Sprite-only 적용 금지**. A30 기존 30위치 재배치 x=-4..10/y±0.5, B42는 12 Renderer 추가 x=-10..10/y±0.5; 서쪽 흙길 끝은 **출입구·Portal 아님**. `Road_EW_Placement_Proposals.csv` 72행 제공, 어떤 안도 확정 선택하지 않음.
- 오프라인 QA: 대응표 static 363행·고유 이름363, Ground3× 양방향 + Road 중앙/반복/WestEnd/Alpha **27조건 RGBA 불일치0**, ZIP CRC PASS, PNG28 해독 PASS, Manifest 신규 PNG22 SHA PASS. 실물 Unity Import·Runtime/도보·휠체어/Monster/Quest15/Save·Main15 Runtime Grass 빈틈·원본 Sprite foot/Cam QA는 **NOT_VERIFIED**.
- 출처/권리 및 Codex 읽기전용 감사 프롬프트, `Runtime_Patch_Audit_6.csv`, `Renderer_Mapping_363.csv`, ContactSheet/Scene좌표 합성 비교 Preview 제공. 사용자 F드라이브·Unity 원본·Git main 수정0, Codex는 Main09 음성작업 우선이므로 **실제 Codex 조사 수행을 주장하지 않음**.
- [Field06 v1 납품 정본](../../Field06_ScorchedTrail_Renewal_Art_v1_Delivery_20261019.md), 최초 docs commit `532c8c0af196192a0e9caa051afff4fcc817c5ff`, 작업 브랜치 `docs/art-renewal`.
- **현재 상태 `ART_DELIVERED / OFFLINE_QA_PASS / USER_ART_REVIEW_PENDING / UNITY_NOT_APPLIED / UNITY_RUNTIME_NOT_VERIFIED`**. 다음: 바울 대표 실 PNG/미리보기 미술 승인 → Road A/B·선택8 개별 여부 확정 → Codex 격리 Scene·접근성·Main15·Arbel왕복 QA → 별도 승인 후 Unity 적용. 다음 차례 Field07 환경은 Field06 미술 방향 확인 후 착수, Chapter3 아트는 `docs/art-new`.

## 2026-10-19 Field05 동서 Road v2 최소 아트 보완 납품 — A/B 미선정

- 발주: [`docs/planning`의 동서 진행로 정본](https://github.com/HappyPaul812/Project-Limitless/blob/docs/planning/문서/00_프로젝트/Chapter2_Field05_EastWestRoad_VisualCorrection_20261019.md), 기획 SHA `b614a5c6d6a1e51316c0ed22e03cc34b517982c5` 및 사용자 전달 Codex 실제 Unity6000.6.5f1 격리 비교/PNG 인계. 리뉴얼 담당은 Codex 로컬 `F:/.../Road_PNG_Handoff.md`를 직접 읽었다고 주장하지 않고 전달받은 전문으로 작업.
- **신규 최소 Road4종 실제 제작**: `LL_C2_F05_Road_EW_Upper_128_v2.png`, `...Lower_128_v2.png`, `...WestEnd_Upper_128_v2.png`, `...WestEnd_Lower_128_v2.png`. PPU128/Center/128×128 RGBA, Z0/Flipfalse. 북·남 외곽 투명 흙 경계/서쪽 끝 흙으로 자연 소멸. 새 서쪽 Exit/Portal/화살표 아트0.
- 채팅 다운로드 실제 ZIP **`Limitless_Field05_EastWest_Road_v2.zip`**, 589,850 bytes, 14파일/PNG8(실사용4+합성Preview4). **SHA256 `3a0d3b91cd87a5362ebbe435c1e5acd06ffc74354eafaa41f02b4f181d27c3d3`**. v1 ZIP은 **`a6646a676a619bc149798fe0f3909401b9c3b5a75f253cf6a1e61e21661b1258`** 그대로 보존, Ground3/Props7/선택7·Field04/Arbel 승인 파일 재제작0.
- 오프라인 RGBA 연결 seam 검증: 직선 Upper/Lower 좌우 반복, Upper-Lower, End→직선, End Upper-Lower 각 mismatch **0**, 북·남/서쪽 외곽 Alpha0. PNG4 hash/Decode/ZIP CRC PASS. **실제 Unity RenderTexture/접근성/물리/Save·Quest14/몬스터/Arbel 귀환 Runtime 미검증.**
- 두 배치 모두 별도 승인 대기: **A 30기존 Renderer(x=-4..10,y±0.5)** / **B42(신규12추가, x=-10..10,y±0.5)**. 두 경우 서쪽 최소 두 타일은 Endcap. B 끝은 지도 경계이지 새 서쪽 출구 아님. `Road_Placement_A_B.csv` 72행 및 Codex 적용 인계 ZIP 포함.
- **현재 `ART_DELIVERED / OFFLINE_SEAM_QA_PASS / A_B_UNDECIDED / USER_FINAL_ART_APPROVAL_PENDING / UNITY_NOT_APPLIED / RUNTIME_NOT_VERIFIED`.** Codex A/B 기능 검수는 사용자 인계 시 아직 진행 중. 여기서 A/B 최종 선택·원본 Scene 반영·새 GUID/Renderer 추가 승인으로 해석하지 않음.
- 다음: 바울 대표 4개 PNG 및 반복/WestEnd 미술 검토 + A/B 최종 선택 → 승인안만 Codex 격리 worktree 실제 Unity Road·가독성·휠체어·Main14/Save 검증 → 별도 사용자 정식 적용 승인. 기존 Field03 Rock B·선택 소품7·Field06 범위는 독립 보류.
- [Field05 Road v2 납품 문서](../../Field05_EastWest_Road_v2_Art_Delivery_20261019.md), 최초 기록 SHA `8463ef25be012a792ab67c29fb277647e34ad771`, 담당 `docs/art-renewal`. `main` 직접 Commit/Push/병합 금지.

## 2026-10-19 최신 main 우선 갱신 및 Field05 v1 아트 납품

**상태 기준시점 2026-10-19 / 기준 `main` `c263d9e36fc0570b16130d9c011abf3965def5f7`.** 현재 `main`에서는 **Field04 v2 공식 42도로**와 **Arbel v3 기본23종·건물 Depth/가림 보완**이 승인·적용 및 검증된 상태입니다. 이 문서 10월13~14일의 `USER_ART_REVIEW_PENDING` / `UNITY_NOT_APPLIED`는 **그 당시의 역사 기록**으로만 읽으세요. Arbel 선택 장식11개는 여전히 미배치, 기존 Portal/나무 겹침 OPEN. Field03 Rock B 미술 승인은 Field05 범위와 무관하게 별도 유지.

### Field05 실제 납품 (리뉴얼 담당)

- 최신 기획 `docs/planning` 발주서 `Chapter2_Field05_Renewal_Art_Assignment_20261019.md` 조회 후 Source Audit. GitHub `Field_05_WesternOutskirts.unity` **직렬화 SpriteRenderer363 = Grass315 + Road30 + Props18**, 실제 좌표·GUID/local fileID 대조. Grass 원본 Sprite 분포 104/105/106참조, 기존 Road는 남북 계단형; 포지션 이동0.
- 메인14 보호좌표: 메마른 수로 **(5,2)**, 감시초소 **(-2,2)**, 강한 진동 **(-6,-2)**, 세린 **(1,0)**. 몬스터 두 종 각각 **(3,-3)** / **(-4,3)**, 리스폰35초, 동쪽 Arbel Spawn **(8,0)** / Trigger **(10.7,0)**.
- 실제 제작 `Limitless_Field05_Renewal_Art_v1.zip` **3,275,850 bytes / 35파일 / PNG26**. PNG **19종 신규 환경 후보** = 기존 Renderer에 바로 대응하는 12종(Ground3/Road2/Props7) + 현재 Scene에 없는 **별도 승인 필요 선택7종**(수로·낡은 감시초소·진동 등). Preview/QA PNG 7. ZIP SHA256 **`a6646a676a619bc149798fe0f3909401b9c3b5a75f253cf6a1e61e21661b1258`**.
- `Renderer_Mapping_363.csv` 363/363 (GameObject 이름·XY·원본 GUID/fileID·Sorting·신품경로), `Manifest.json` PNG19 SHA, `QA/Alpha_Grounding_Audit.csv`, `QA/Offline_Validation_v1.json`, `Codex_ReadOnly_Source_Audit_Prompt.md`, `README.md`, `Rights_and_Provenance.md`, ContactSheet 및 비교(기존 Scene 역할 **모식도**, 실제 Unity 캡처 아님) 포함.
- 오프라인 ZIP CRC PASS, 전체 PNG26 decode, PNG19 Manifest SHA 일치, Ground3·Road2 좌우/상하 최외곽 RGBA seam 불일치0. **Original Sprite alpha foot, new Unity Import, 실제 가독성·휠체어·Monster/Quest14/Save·Runtime는 NOT_VERIFIED**. 특히 RockNorth의 기존 Sprite 85×54/PPU100 Pivot/접지는 Codex 실물 검수 필수.
- 이 ChatGPT 세션의 다운로드 링크로 제공하며 바울 대표 F드라이브 직접 기록/Unity 적용은 하지 않았습니다. Field04·Arbel 승인 PNG 재작업0, 정식 Scene·Save·기존 GUID/meta·NPC/몬스터·TTS/BGM·ThirdParty 원본수정0.
- **현재 상태:** `ART_DELIVERED / OFFLINE_QA_PASS / USER_ART_REVIEW_PENDING / UNITY_NOT_APPLIED / RUNTIME_NOT_VERIFIED`. 다음: 바울 대표 전체 Scene 합성 및 개별 PNG 미술 승인(직접교체12/선택7 범위 별도 결정) → Codex 읽기 전용 실물 대조 → 승인 후 feature worktree에서 Import/Scene·기능 회귀. 다음 환경 Field06은 Field05 미술 방향 검토 후 착수.
- [Field05 v1 납품 정본](../../Field05_Renewal_Art_v1_Delivery_20261019.md). 납품 문서 최초 커밋 `236bb3c2a4478f9098f7cbf5634ab8e290010541`; 담당 `docs/art-renewal`. main 직접 커밋/Push/병합 금지.

---

**최종 사용자 결정(2026-10-12): 리뉴얼 담당은 Chapter 1·2 기존 아트 교체(환경·몬스터·보스·펫·NPC·VFX)만 전담합니다. 기존 스프라이트 담당은 Chapter 3 이후 모든 신규 아트(환경·필드·던전·몬스터·보스·펫·NPC·캐릭터·VFX·UI 필요 이미지)를 총괄합니다. 기존 공식 승인 자산은 별도 승인 없이 교체하지 않습니다. Codex는 구현·Unity 통합·QA 전담입니다.**

Chapter2 Field04 실제 아트 ZIP 제작부터 시작. 환경 순서 Field04 → Arbel → Field05~Field11. 환경 완료 후 Chapter1·2 기존 몬스터→펫→NPC→VFX. 실제 공식 승인 몬스터 시트·캐릭터·보스는 임의 교체하지 않습니다. B1 문 상태 표시는 Codex 보완 보고, Field03 Rock B는 **ART_FIX_PENDING**. 최신 로드맵 `../../LIMITLESS_Chapter2_Original_Art_Roadmap_20261012.md`·전체결정 `../../LIMITLESS_20261012_전체대화_결정_인계.md` 참고. 사용자 승인 뒤 Codex Unity 통합. 세션 여유가 줄면 사용자에게 사전 보고·후임 인계.


## 2026-10-13 신규 리뉴얼 담당 인수인계 중

사용자 보고: Chapter 1·2 기존 아트 **리뉴얼 담당 신입 세션이 교육 중**입니다. 교육 완료·실제 신규 납품·Unity 통합 완료로 기록하지 않습니다. 위 역할 경계와 기존 리뉴얼 로드맵을 우선 학습시키고, 진행 중인 Field03 Rock B v2·Field04 결과는 새 담당이 최신 검수/승인 상황을 조회한 뒤 인계받도록 합니다. 이전 담당의 결과물을 중복 제작하거나 신규 Chapter3 아트를 담당하지 않습니다.

## 2026-10-13 Field04 v2 동서 길 보완 — 아트 납품, 사용자 승인 대기

- 담당 브랜치: `docs/art-renewal`. 납품·기술 보류 정본: [Field04 v2](../../Field04_Art_v2_EastWestRoad_Delivery_20261013.md). 기존 v1/Unity 원본·Scene·GUID/meta·Save·공식 세린/몬스터를 변경하지 않았음.
- 실제 v2 ZIP `Limitless_Field04_Renewal_Art_v2.zip`을 ChatGPT 파일로 생성하여 사용자 다운로드용으로 제공. SHA256 `178ad6b235c65848cce48f4e2cfe86ff77c36857a12663237f7d7afa561f969d`; 파일68개/PNG60개. 사용자 F: 저장 확인은 아직 없음.
- 기존 Road30 오브젝트별 서→동 15열×2행 후보(30개 독립 PNG와 배치표) 및 추가 양끝 연결용 12PNG(별도 승인 필요) 제공. Scene 자체 회전/원본 전면 교체하지 않음. v1 합성 대비 Preview는 실제 Unity RenderTexture 아님.
- Grass `tiles_grass_6_0` 라벨 정정, 실제 Medium3/Big2 나무 역할 정정, Field04 RockNorth 접지 후보만 신규 제작. **Field03 Rock B v2와 혼동 금지**.
- 상태: `ART_DELIVERED / USER_ART_REVIEW_PENDING / UNITY_NOT_APPLIED / RUNTIME_NOT_VERIFIED`. 다음: 사용자 미술 승인 → Codex 전용 worktree에서 선별 연결·접지/휠체어/세린 Main12~13/Save QA. 기존 서쪽 Spawn-TreeWest 겹침, 북쪽 경계 이슈 유지.
- 저장소 협업: main 직접 커밋/강제 Push 금지. 담당별 문서는 `docs/art-renewal`; 사용자 승인 후 별도 main 병합.

## 2026-10-14 Arbel 리뉴얼 v1 — 실제 Sprite PNG34종 ZIP 납품

- GitHub main 최신 `bddca540d2fdd9e93f642f8d0f387b34730bd2d8`, PR10 병합 및 5씬 Sprite복구1747/11PNG/123Sprite·23BuildScene PASS를 기준으로 복구 원본 자산 모두 보호. 과거 PR10 Blocked를 최신 상태로 오인하지 않음.
- 현행 Arbel 직렬화 SpriteRenderer **284(Grass247/Path16/건물8/기타13)**, Runtime295는 별개. GUID+fileID·이름·좌표를 근거로 정확히 284행 Renderer 대응표 제작. 실제 서비스 NPC는 대부분 Runtime 생성.
- 새 납품: `Limitless_Arbel_Renewal_Art_v1.zip` 파일47/PNG40 중 **신규 환경34**(기존 렌더러 치환후보23 + 별도 장식11). SHA256 `ec707452169aa99ec297a7ac23a14928d4a0123b4b7b051d17ddcb282953d626`. ChatGPT 다운로드용이며 사용자 F드라이브 저장·청취/미술 검수는 별도.
- 미술 콘셉트: Field04 v2와 연속되는 건조 올리브·황토 흙길, 따뜻한 목재·지붕/석재·중앙 광장/생활 소품. 정본 고정된 두 건물 및 기존 Path16/Grass247로 정적 합성 Preview 제작. Preview는 실제 Unity RenderTexture 아님.
- 현행 PortalAnchor(-7,-4)와 기존 TreeSouthWest(-7,-4.2) 중첩 확인. Portal 장식 추가는 **HOLD_COLLISION_WITH_EXISTING_TREE**로 등록하고 미리보기에서도 제외. 두 지붕 384×192 확장으로 NPC/Camera·접지 QA 필요.
- 아트 결과물 내부 `Manifest.json`, `Renderer_Mapping_284.csv`, `Optional_Service_Placement.csv`, `README.md`, `QA/Offline_Validation_v1.json`, 출처·상업 사용 선언, Codex 인계, Preview/Contact Sheet 및 비교 모식도 포함.
- **상태:** `ART_DELIVERED / USER_ART_REVIEW_PENDING / UNITY_NOT_APPLIED / RUNTIME_NOT_VERIFIED`. 오프라인 PNG/CRC/SHA·284행 대응과 Ground 외곽 검사는 PASS이나 실제 Unity Import/직접 플레이/휠체어·Quest·Portal·마차/23Scene회귀는 검증 전.
- 문서 기록: [Arbel v1 납품](../../Arbel_Renewal_Art_v1_Delivery_20261014.md), 최초 Docs Commit `e84acba692f8e211bd2f28cef0de7f27a1ca82f6`. 담당 `docs/art-renewal`, main 무변경·강제 Push 없음.
- 다음 순서: 바울 대표 미술 승인(교체23종, 장식11종 각각 선택) → Codex의 로컬 원본 비교/선별Import·Scene 적용·복구 자산 보호·Runtime 검증 → 사용자 최종 화면 확인. 기존 Field04 공식42, Chapter3 신규 아트는 타 담당 영역으로 보호.

## 2026-10-14 Arbel v2 최소 수정 납품 — 사용자 최종 미술 승인 대기

- 기획 `docs/planning`의 `Arbel_Renewal_v1_MinorFix_QA_Handoff_20261014.md` 검토 후 **v1 전체 재제작이 아닌 Road2 + 북서 건물1 + Props9 접지 정보**만 보완.
- 실제 v2 ZIP `Limitless_Arbel_Renewal_Art_v2.zip`, SHA256 `17625d35c93599bdd74a4b8280c0416240c402be279815c8966199410bca97b7` (1,509,138 bytes, 파일55개/PNG43개 중 실사용34·Preview8·QA1). v1 ZIP SHA `ec707452169aa99ec297a7ac23a14928d4a0123b4b7b051d17ddcb282953d626` 불변.
- 사용 PNG34 가운데 **변경3, 동일 바이트31**: Road Left10pixel / Right4pixel 변경해 Left→Right·상하 RGBA seam mismatch 0. 북서 `Roof_Respite`의 실제 치유 위치와 무관한 십자205pixel만 동일 메달 배경으로 바꾸고 외형/384×192 HOLD 보호.
- Props9종의 원본 회복 Sprite.rect px와 신품 canvas/alpha foot를 `QA/Props_9_Grounding_Audit_v2.csv`로 보완. Props PNG 변경0; 원본 PNG의 실제 alpha foot 및 Unity 직접 접지는 `NOT_VERIFIED`. 부정확한 이미지 전면교체보다 현장 재측정 우선.
- `Renderer_Mapping_284.csv`: 이름/원본GUID+fileID/Transform/Sorting/PPU 불변, PNG target 필드 17참조만 새이름으로 정정. 직접 후보23 / 선택장식11 유지. PortalAnchor와 Tree 충돌/대형 지붕 런타임 가림 HOLD, 공식 캐릭터/NPC/Save/Quest/GUID/meta/복구 자산 변경0.
- 정본 기록: [Arbel v2 납품 및 QA](../../Arbel_Renewal_Art_v2_MinorFix_Delivery_20261014.md). 아트 문서 최초 commit `5d975a65cef117061fee9c3b6c89247ec18301aa`, 브랜치 `docs/art-renewal`.
- 현 단계 `ART_DELIVERED / OFFLINE_QA_PASS / USER_ART_REVIEW_PENDING / UNITY_NOT_APPLIED / RUNTIME_NOT_VERIFIED`. 사용자 미술 검토→Codex 읽기전용 소품 원본 Alpha 접지/scene 감사→미술 승인 후에만 Unity 최소 적용 및 QA. 기존 v1 인계는 이력으로 남기며 v2 미술 승인으로 자동 승격하지 않습니다.

## 2026-10-14 Arbel v3 소품 rect 기록 정정 — Codex 인계 접수

- **현재 최신 Arbel 후보는 v3**. 바울 대표가 Codex의 완료 인계/검증 근거를 전달했고, 리뉴얼 담당 세션은 **로컬 F: ZIP을 직접 열거나 검사하지 않았습니다**. v2는 역사 자료이며 8종의 `source_sprite_rect` 수치가 최신 정본이 아닙니다.
- 사용자 로컬 ZIP: `F:\Downloads\Limitless_Arbel_Renewal_Art_v3.zip`; 보고 SHA256 **`84e9707df7f0409e0238781f0860499dd4344b79ec88b49964a7ce7d8e10633b`**, **1,521,440 bytes / 60파일 / PNG43** (실사용34·Preview8·QA1). v2 SHA `17625d35c93599bdd74a4b8280c0416240c402be279815c8966199410bca97b7`·v1 SHA `ec707452169aa99ec297a7ac23a14928d4a0123b4b7b051d17ddcb282953d626` 보호.
- v2 대비 **PNG43/43 전부 byte·SHA 동일**. 변경은 문서/CSV·JSON뿐이고 새 PNG 재작업0. **직접 교체 후보23/선택11** 및 Renderer284/284, 이름·좌표·GUID/fileID·PPU/Pivot/Sorting/target 경로 불변.
- `fileID21300000` Single Sprite 실체 확인 후 8종 원본 `source_sprite_rect`만 정정: Barrel/Bush_Dry/Bush_Olive/Campfire/Chest/DryMossRock 모두 **128×128**; OldTree_Big **255×256**, OldTree_Medium **128×156**. Fence **128×128 불변**. 기존 meta의 Multiple slice rect를 Single Sprite rect로 혼용 금지.
- 원본/후보 Alpha>0 하단은 그림자 포함 **오프라인 계측**이며 **본체·Collider 물리 접지 PASS가 아님**. v3 CSV `QA/Props_9_Grounding_Audit_v3.csv`·`QA/Props_8_Rect_BeforeAfter_v3.csv`·Manifest를 정본으로 사용. **v2 Props9 Preview의 숫자 자막은 의도적으로 보존한 구 버전 수치이므로 재사용 금지**.
- Codex 보고 QA: `main` 대응 **2455 PASS**, 패키지 **191 PASS/FAIL0**, rect 정정 오류0, Road RGB/Alpha Seam0, ZIP CRC·Manifest·PNGDecode PASS, 기존 원본5,221개 SHA 및 dirty·HEAD 불변, Unity/Play/포커스/원본 PNG·GUID/meta/Scene/Quest/Save 변경0, Codex commit·Push·main병합0.
- **HOLD 유지:** Roof2 NPC·출입구·Camera 가림, Props9 실제 본체 접지, Optional11 개별 미술·배치 승인, Portal(-7,-4)/TreeSouthWest(-7,-4.2) 겹침. **미술 승인·Unity 적용·Runtime 승인 없음**.
- 정본 문서: [Arbel v3 Codex 문서 정정 인계](../../Arbel_Renewal_Art_v3_Metadata_Correction_Handoff_20261014.md). Codex 로컬 상세보고: `F:\study\codex\Project-Limitless\Temp\ArbelV3Metadata20261014\Arbel_v3_Metadata_Correction_Report_20261014.md` (이 세션 미열람). 문서 담당 브랜치 `docs/art-renewal`, main 직접 커밋/강제 Push/병합 금지.
- **현재 상태:** `CODEX_METADATA_QA_PASS / USER_ART_FINAL_APPROVAL_PENDING / UNITY_NOT_APPLIED / RUNTIME_NOT_APPROVED`. 다음: 바울 대표 v3 미술 승인 범위 결정 → Codex가 원본 물리 접지·Roof·Portal/선택장식 HOLD 재검토 → 승인 범위만 Unity 적용 후 Runtime QA.
