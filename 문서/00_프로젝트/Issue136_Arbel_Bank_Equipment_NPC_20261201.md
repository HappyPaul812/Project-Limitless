# Issue #136 — Chapter2 아르벨 은행 안내인·장비 상인 독립 원화 납품 (2026-12-01)

**FILE_TECH_PASS / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED.** 대표 직접 발주 2종. #135 전체 외관 개선(5인 독립 타이틀 승인/슬롯 후속)은 별도 유지.

## 선행 조사·재사용 판단
- docs/planning 최신 PLANNING_LATEST 및 [아이템·개인가방·은행·우편·경매장 통합설계](https://github.com/HappyPaul812/Project-Limitless/commit/4be630489e32a8913a8aca90bdf2c832c83df084) 확인. 은행=물품 창고, 화폐 예금 아님. 기능/배치/ID/대사/이름 미확정. 아르벨 별도 직접 발주가 이전 후순위 권고보다 우선.
- 기준 main e750e4548bc402c5336caccfe94f0905caff2254: Chapter2IntroFlow.cs에서 아르벨 잡화·치유·파티·분양·관리·주민·포털 및 레온 확인; 은행/장비 역할 신규 필요. Evidence/ArbelNPCFinal/NpcUsage.tsv, Issue99_OGA02_OGA17_OriginalApply_20261116.md, Issue95 은행 검토, Issue117/119 아르벨 원화 보고 확인.
- Library에서 확보한 512 RGBA OGA16_Bank_Original_512_BYTE_KEEP.png SHA256 1199c57d3c279b51af83452c8b580814d6456417ea8e3f3b83ea9fdc6c5f8dcd, OGA17_EquipmentShop_Original_512_RGBA.png SHA256 1282d90a7f89924e3efaad40679cbc272193bb9e05397765671549d9de646359. 직접 PNG 열람, Git blob SHA 계산 후 main 승인 원화 4104790485acfffe4241d442e409c1a2aa2438e1 / ab82b19e3a7c268562fbbd2a59fb76f8aab6cd6a 일치. 기존 승인 원본 재사용 가능하지만 지역 복식 및 최근 Arbel NPC의 상세 명암/몸통·다리 비율과 차이. 은행 기존 남색 정장·장부·안경, 장비 기존 고글·앞치마는 역할에 적합하나 현재 요청의 지역 전용 외형에 맞춰 독립 후보 2종 선택(미술 판단/대표 승인 전 확정 아님). 시작 마을 및 카타콤 공유 원화 BYTE_KEEP.
- 실제 현재 Arbel 잡화 OGA03, 펫 관리, 서쪽 주민 OGA11 원본을 Library에서 확보, SHA1 Git blob main과 모두 일치. GitHub에서 파티 안내인 OGA10_PartyManager_HandFix_v2_Approved.png (8f1c15f4cba9629cd192bedaeff443d0557a2df6) 및 Arbel_PortalKeeper.png (a597ece76f27abd3c5f2491e928ed8abbcd19028) base64 PNG 실물 육안 확인. 파티는 웃는 얼굴/환영 손짓/인원 문장/조끼, 포털은 자주색 망토·모자·지도·환영 손짓. 두 PNG의 컨테이너 직접 복사 미완료, 오프라인 비교판에는 미포함. 다른 5개 실제 원본 비교 포함. 실제 Unity 배치 검증 아님.

## 신규 산출물
- 은행 안내인: 묶은 머리, 둥근 안경, 올리브 외투, 장부·열쇠, 차분한 정면 자세. 기존 파티/포털 환영 손짓·지도와 역할별 구분. 장비 상인: 넓은 어깨, 적갈색 머리·수염, 소매 걷은 실용복, 가죽 앞치마·망치·칼집. 잡화상 일반 주머니와 다른 실루엣/공구. 펫 관리인과 수염 및 실용복 일부 유사하므로 실제 소형 판독·미술 승인 필요. 신상/스토리/장비 기능 확정 아님.
- 생성 원천 RGBA 1774×887 1장(좌우 독립 두 인물), Source/ 보존. 각 절반에서 alpha>8, 소수 고립 제거, 비율 유지 414px 높이 LANCZOS, 캔버스 중앙 x/하단 y470 배치. 512×512 RGBA 각 1장. alpha 테두리0, PNG verify PASS. 기존 원화 재작화/덮어쓰기0.
| PNG | bytes | SHA256 | bbox (x0,y0,x1,y1) |
|---|---:|---|---|
| Art/Arbel_BankKeeper_Original_512_RGBA.png |144808|d43d4a8ba576d3a01c9d0cd251712e538302f90c2731f80732abc66c497c5c0a|167,56,345,470|
| Art/Arbel_EquipmentMerchant_Original_512_RGBA.png |168050|b1da346ebd7690317a229be308bddb3799807e3b7e9711b6112fde36b5b4a06f|135,56,377,470|

- Review/Comparison_512_Actual.png SHA256 b1fe0b26a289f39982b155a0bcd98b59b2f81890d36635ea8d539743416b7633, Comparison_128_40_Actual.png SHA256 c68c8135124b6a44bd20d53cae84623e95d6b321c1d87f2486a1f2948073f993. 신규2+기존5 실제 512/128/40 캔버스 비교, 밝음/어두움 40px 및 개별 실제 축소4 포함. 40px에서 열쇠·공구 세부 판독은 제한, 실루엣/복장 차이 우선. 기존 아르벨의 평면형/세밀형 혼재, 완전 동일 화풍·실제 게임 월드 크기 PASS 아님.
- ZIP LIMITLESS_Arbel_Service_NPC2_20261201.zip 3153164 bytes SHA256 a6ed5f26afd2fca10dacb762f192e0750acd33c61c6b5cad772b8e2d2cd706fb. CRC19/19, Manifest17/17 size+SHA, SHA256SUMS18/18 PASS. 대화 다운로드 실물. GitHub 바이너리 업로드/F: 자동복사 없음. Art/ 신규 후보2개만 적용 대상. Reference/Source/Review 비교 전용.
- 대표 미술 승인 필요. 초상화·애니메이션·TTS·Unity·Codex 실행 및 적용0, 기존 NPC·기능·Save/UserData·가격/거래·GUID/meta·#135·main 변경0. 담당 docs/art-renewal, 별도 Issue #136. UNKNOWN146 및 상업권 HOLD 별개.
