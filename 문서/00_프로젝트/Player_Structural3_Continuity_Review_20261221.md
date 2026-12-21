# 플레이어 구조 재작화 3종 연속성 검수 후보 — 2026-12-21

판정: **UNAPPROVED / 기존 PARTIAL 유지 / 대표·Codex 검수 대기**. 기준은 Codex `adaaab3529fdb7413b8d742a5ed7dd185f4793f3`, 기획 인계 `648926c01fd12e6987dc784eddffe3cb8679bc92`.

## 납품 (개별 ZIP)

- **지적 남성 사수** — [LIMITLESS_Correction10_Intellectual_Marksman_Male_CONTINUITY_REVIEW_20261221.zip](https://chatgpt.com/library?file_id=libfile_c9952c806aa881919b147f46ae941ea6&account_id=personal) (6264808 bytes)
  - SHA256: `6228a9dc69bbf544e7df87097c563a80866808515cf72f52c718cead65dbcf30`
  - 직전 구조 후보 ZIP SHA256: `fcab6a8d157fe74b621d6671032e370dbc075730b6877560644bad005a45e4ad`
  - 후보 시트 SHA256: `a703d1b810c512e772dbf6d0d9d2bf98ed16a7b561c1a1808bdbb8a4f83eac47`
  - 공식 원본 SHA256: `374b169778943907607ed24d99178de6b64e3b04e064d96e059ef41f5d8f390e`
  - 신규 10개, 활성 기존 3개 RGBA 일치. 각 128/64/40px 전후 비교판 3장 및 전후 GIF 15개.
- **지체 남성 수호자** — [LIMITLESS_Correction10_Physical_Guardian_Male_CONTINUITY_REVIEW_20261221.zip](https://chatgpt.com/library?file_id=libfile_e0593c2011d0819183ad1d6d7493c2ba&account_id=personal) (4131612 bytes)
  - SHA256: `5243031969c736cf5d874b34cccb4b4b36b7a973b05a105aa3670fe1bf89081a`
  - 직전 구조 후보 ZIP SHA256: `e426a3847f6d8f63f5feb53ce8d3c400a4331f0299cc7e867a90da9f4a66ac84`
  - 후보 시트 SHA256: `e4bfee657fb5c1dc26e17c3fe05b5842c5d9a3e0cbe076f08254939c2a60ea98`
  - 공식 원본 SHA256: `68ba491f19b8410b51639d579e053016e9691af810c2c36e3cd99dac884da618`
  - 신규 13개, 활성 기존 0개 RGBA 일치. 각 128/64/40px 전후 비교판 3장 및 전후 GIF 15개.
- **지체 여성 투사** — [LIMITLESS_Correction10_Physical_Fighter_Female_CONTINUITY_REVIEW_20261221.zip](https://chatgpt.com/library?file_id=libfile_891a5663eee881919aa7caf6e15ea0c4&account_id=personal) (4407581 bytes)
  - SHA256: `c4636ca99f250fac0d12979b3c8c910711fcc06461d70da32a05b76f76ebc022`
  - 직전 구조 후보 ZIP SHA256: `49f22032c88134d96de5c26c52e30e096576b9a063042135e26c47726a3904f0`
  - 후보 시트 SHA256: `c0fb9cc48c22a8bac4476d5e1e136d2f0e9d36e6cb8f6917bed20e577991ab18`
  - 공식 원본 SHA256: `32145eb36f8692ea851e186a8a5a7d71032960019499a9962d4e341560200a7b`
  - 신규 5개, 활성 기존 8개 RGBA 일치. 각 128/64/40px 전후 비교판 3장 및 전후 GIF 15개.

## 실제 작화 및 연속 재생

|대상|신규 구조 전신 자세|보호|연속성 확인 및 미결|
|---|---:|---|---|
|지적 남성 사수|Attack4+Skill4+Hit2=10|기존 KO 내부 PASS 3컷 RGBA 일치|KO의 머리·목도리·단소매·망토 비례를 참고한 전투 작화. 첫 후보는 KO 연결 비례 차이 때문에 미채택. 새 활이 기존 청자색 활 대비 금갈색·크기 차이가 남아 무기 공식 동일성 미확정.|
|지체 남성 수호자|Attack4+Skill4+Hit2+KO3=13|공식 및 이전 개선 시트 별도 보존|한 세트로 휠 중심, 착석, 방패 위치를 통일. Skill03 점등 40px 구별. 후면 그립/문장 동일성 미확정, KO03은 좌석에 숙이는 자세라 바닥 쓰러짐과 차이.|
|지체 여성 투사|Hit2+KO3=5|기존 Attack·Skill 개선 8컷 RGBA 일치|큰 바퀴 중심 x=77과 청금 차체를 기준으로 통일. 캐스터·팔걸이 세부 차이는 남으며 KO 좌석 지지 자세의 식별성 재확인 필요.|

- ImageGen 전신 구조 원화 4개 아틀라스(채택 후보 3, 사수 비례 부적합 1은 별도 RejectedAlternative). 국소 픽셀 반복 보정 0회, 기존 5회 상한 유지, PhotoCraft 사용 없음. 등록/균일 리샘플만 수행.
- 3종 × 13컷 = 39 활성 컷 중 신규 28, 기존 11 RGBA 일치. 9 빈 셀 RGBA 일치; 합계 20셀 보존.
- 512×512 RGBA 후보 시트, 128×128, 각 활성 프레임 하단 exclusive y=125, 하단 3행 투명. 독립 프레임과 시트 셀의 RGBA 정확히 일치.
- 153개 여성 투사 보호 좌표 실제 비교: 재점유 0, RGBA 변경 0. 나머지 360/513 및 HOLD40은 범위 밖 무수정. 공식 원화 및 유효 기준 시트는 이전 ZIP과 바이트 동일, ReferenceOnly 별도 보존.
- 9 전후 PNG, 45 GIF(풀사이클 9 + 개별 36). GIF 실제 디코딩 프레임 수/시간 확인. 풀사이클 Attack4→Skill4→Hit2→KO3 13프레임/2030ms. Attack·Skill 120ms, Hit 160ms(검수용), KO 250ms. 128/40px 디코딩 병렬 재생 영상 샘플로 모션 전환 확인. 64px 정지판/디코딩도 검증.
- 패키지별 Manifest.csv, SHA256SUMS.txt, SourceProvenance.csv, FullSheetAudit.csv, GIFAudit.csv, Registration.csv, FullCyclePlaybackAudit.md. ZIP CRC 및 내부 SHA256 검증 완료.

## 다음 검수

Review/FullCycle_BeforeAfter_40px.gif 우선 확인 후 128/64px 판에서 세부 그립·차체·무기·외형을 대조한다. 대표 최종 승인과 Codex 판정 이전에는 PARTIAL 유지. 기존 정상/승인 프레임을 새 후보로 자동 치환하지 않는다. Unity 피벗 메타데이터와 런타임은 미검증. **Unity 적용, main 수정, 병합 없음.** 이 문서는 docs/art-renewal 브랜치 기록 전용.
