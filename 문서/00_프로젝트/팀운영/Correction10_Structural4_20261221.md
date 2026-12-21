# Correction10 구조적 재작화 4종 — 2026-12-21

## 발주 및 작업 범위
- 대표 최신 발주: 지체 여성 투사 차체/착석, 지체 남성 수호자 방패/차체/KO, 지적 남성 사수 KO 의상/실루엣, 청각 남성 투사 방패형 외곽/공격 자세. 보고 `1643ec93`과 `480e0fb3`의 유효/공식 원화를 기준으로 새 전신 작화 후보를 생성.
- 4종 각각의 문제가 있는 모션에 한해 신규 ImageGen 전신 작화 아틀라스 6개(여성 투사 Attack/Skill 각각, 수호자 Attack+Skill 및 KO, 사수 KO, 청각 투사 Attack)를 생성해 26개 독립 128px 셀로 등록했다. 이전 국소 보정 재시도 0, 역사적 5/5 유지. PhotoCraft 직접 사용/미승인 PhotoCraft 파일 병합 없음. 공식/유효 시트/이전 후보와 분리.
- **검수 전용 4종 PARTIAL 후보 / 제품 Delta 0 / 승인·게임 적용·Unity·main 변경 금지.** 기존 PARTIAL/HOLD 상태 변경 없음.

## 산출물과 검수
| 캐릭터 | 대상 셀 | 비대상 동일 셀(빈 셀 포함) | 판정 |
|---|---|---:|---|
| 지체 여성 투사 | Attack01~04, Skill01~04 (8) | 8 | PARTIAL - 대표/Codex 검수 전 적용 금지 |
| 지체 남성 수호자 | Attack01~04, Skill01~04, KO01~03 (11) | 5 | PARTIAL - 대표/Codex 검수 전 적용 금지 |
| 지적 남성 사수 | KO01~03 (3) | 13 | PARTIAL - 대표/Codex 검수 전 적용 금지 |
| 청각 남성 투사 | Attack01~04 (4) | 12 | PARTIAL - 대표/Codex 검수 전 적용 금지 |

- 후보 26 PNG, 비대상 38셀 RGBA 동일(유효 프레임 26개 + 빈 셀 12개); 공식·유효 원화 PNG 바이트 동일 사본, 원본 덮어쓰기 0. 기존 513 좌표는 실제 cleanup Before/Delta에서 재계산, 이번 대상에 포함된 여성 투사 153좌표의 재점유/변경 0; 기타 360좌표는 타 캐릭터 작업 제외, HOLD40 무수정.
- 모든 후보 RGBA 128×128 셀, 512×512 시트, 하단 alpha exclusive 125 / 아래 3행 투명. Unity pivot metadata 및 런타임 접지 검증 미수행. 기존 정상 프레임은 그대로 유지. 128/64/40px 비교 PNG 21장 및 동일 크기 비교 GIF 21개 (Attack/Skill 4×120ms, KO 3×250ms), 실제 프레임 수 및 시간 확인.
- 신규 원화는 UnapprovedRaw / UnapprovedFrames / UnapprovedSheet로 분리. 기존 정상 자료 ReferenceOnly, ChangedFrames / FullSheetAudit / Protected513 / GIFAudit / Manifest / SHA256SUMS 포함. 개별 ZIP CRC 및 내부 SHA256 전 항목 검증 성공.

## 미결 및 판단 근거
- **지체 여성 투사**: 공격/스킬 원화가 별도 생성되어 팔걸이·차체 금장과 머리 세부가 완전히 동일하지 않다. 공통 휠 중심 x=77 및 0.188 배율로 보호 좌표 및 셀 외곽 여백을 확보하여 기존 공격보다 세로 높이가 작다. 기존 Hit/KO와 전환 및 40px 캐스터 판독 검수 필요. Skill03 VFX가 차체를 대부분 가리지 않도록 그렸으나 공식 동일성 미승인.
- **지체 남성 수호자**: 방패 외곽은 공식 원화의 금장 문장을 따른 신규 형태이며 정확한 외곽 일치·방패 후면 그립은 입증되지 않았다. KO 원화와 공격/스킬 원화 사이 앞 캐스터와 차체 세부, 방패 위치 차이가 있다. KO03은 의자에 앉은 상태로 상체가 숙여지는 선택으로 기존 바닥까지 낮게 쓰러지는 포즈보다 높다. 판정 필요.
- **지적 남성 사수**: 망토 문양·옷 장식의 픽셀 단위 동일성은 미확정이다. 기존 Attack/Skill/Hit의 화풍 및 컷 전환과 다른지 추가 검수 필요. 원래 KO 참조처럼 활은 KO에서 보이지 않게 구성했다.
- **청각 남성 투사**: 공식 원화는 독립 방패가 없는 것으로 보아 임의 방패를 추가하지 않았다. 전방 베기 및 망토 폭을 128px에 모두 넣기 위해 0.183 공통 배율을 사용, 기존 Attack보다 캐릭터 높이가 작고 Hit/Skill과 전환 크기 차이가 있다. 40px 파형/검격 세부 판독 및 공식 장비 형태 검수 필요. Skill은 이번 발주 범위 밖이라 보존했다.

## 개별 검수 ZIP (Library)
- [LIMITLESS_Correction10_Physical_Fighter_Female_STRUCTURAL_REVIEW_20261221.zip](https://chatgpt.com/library?file_id=libfile_9e8c8251c7988191b3f411d50c1d96db&account_id=personal) — 4,387,959 bytes; 41 entries; SHA256 `49f22032c88134d96de5c26c52e30e096576b9a063042135e26c47726a3904f0`.
- [LIMITLESS_Correction10_Physical_Guardian_Male_STRUCTURAL_REVIEW_20261221.zip](https://chatgpt.com/library?file_id=libfile_608513d8fd788191ac51e10ac53bedcc&account_id=personal) — 4,581,954 bytes; 44 entries; SHA256 `e426a3847f6d8f63f5feb53ce8d3c400a4331f0299cc7e867a90da9f4a66ac84`.
- [LIMITLESS_Correction10_Intellectual_Marksman_Male_STRUCTURAL_REVIEW_20261221.zip](https://chatgpt.com/library?file_id=libfile_cd2fd68523688191b01495d887f5b947&account_id=personal) — 2,059,357 bytes; 23 entries; SHA256 `fcab6a8d157fe74b621d6671032e370dbc075730b6877560644bad005a45e4ad`.
- [LIMITLESS_Correction10_Hearing_Fighter_Male_STRUCTURAL_REVIEW_20261221.zip](https://chatgpt.com/library?file_id=libfile_8c13e60f5e40819184a5f014f52024cd&account_id=personal) — 2,308,995 bytes; 24 entries; SHA256 `d10464451e9f871f9141deb2e58ab554a53236527b489f4851d1ac941d47013a`.

기준 ZIP SHA256 `8772518cfee93fb8e65c5720609e5b754f435ad91416784f8fe73fbadca53e31`. 후속 대표 및 Codex 판정 전 후보를 정본으로 승격하지 말 것.