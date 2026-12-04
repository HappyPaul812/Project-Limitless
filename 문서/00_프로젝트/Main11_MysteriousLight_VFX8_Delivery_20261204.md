# 2026-12-04 / Issue #124 — Main11 의문의 빛 VFX8 신규 납품

- 대표 실제 플레이 기반 발주: 미엘 “저쪽에서 빛이 났어요.” 직전 파란 사각형 임시 오브젝트 대체. MainQuest10FieldFlow.cs/MainQuest11DungeonFlow.cs 및 Field03Official_20261012 자료 목록 확인. 정확한 대사/대상 바인딩 및 최신 캡처 원본 미확보. 과거 main10_step4_runtime.png blob f5fe18e254cf512acb63fd055932f0ab31de1729는 최신 해당 장면으로 단정하지 않음.
- 신규 절차형 청백색 빛 256×256 RGBA 8프레임, 1024×512 4×2, 8FPS/125ms, 1초 loop, PPU128, Pivot Center. 캔버스 2×2 WU. 대칭 부유 입자 및 은은한 후광. 중심 alpha>=220 centroid (127.5,127.5) 8/8 동일, PNG 투명 가장자리 및 시트 셀 일치 8/8, GIF 8프레임 1초(120/130ms 교대) PASS. 기존 원화 사용/변경 없음.
- ZIP LIMITLESS_Main11_MysteriousLight_VFX8_REVIEW_20261204.zip, 563521 bytes, SHA256 5d809a09618a270cb1ca4f9932b2edf7a82623564a4c6ab9aeca1a7dc0215099. CRC18/18 Manifest16/16 SUMS17/17 PASS. 독립8/시트/GIF/밝고 어두운 배경 및 128PPU 교정판/QA/Manifest/합성 HTML 포함. 대화 납품, 바이너리 GitHub 업로드 아님.
- 실제 캡처 바이너리 반입 실패 및 최신 장면 미확보로 실제 입구 합성, 플레이어/NPC 실물 비교 HOLD. 합성 도구로 실제 로컬 캡처 선택 및 중심 클릭/화면 px/WU 지정 가능. PPU와 화면 px/WU는 별개. 실제 화풍·배율·대사 직전 표시/해제는 Codex 검수와 대표 미술 승인 필요.
- OFFLINE_QA_PASS / EXACT_GAMEVIEW_COMPOSITE_HOLD / USER_ART_REVIEW_PENDING / NOT_UNITY_APPLIED. 기존 NPC 좌표·월드·승인 VFX·Save/UserData·#85 HOLD·main 보호. Unity 실행/적용 및 제품 변경0.

---

