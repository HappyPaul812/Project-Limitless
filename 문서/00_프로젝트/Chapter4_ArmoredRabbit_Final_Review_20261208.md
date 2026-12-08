# Chapter4 기갑토끼 개별 모션 — 2026-12-08
**PARTIAL / GAME_ART_HOLD / UNITY_NOT_APPLIED**
- 기획 [9848ec17](https://github.com/HappyPaul812/Project-Limitless/commit/9848ec176ebbcec6f2328fc1b098b30c9a37aacc) 및 Codex af4186ba [Issue #135 검수 원문](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-7511366028) 직접 확인. 원격 af4186ba 422(로컬 미푸시).
- v4 ZIP 실제 SHA256 4023c6514eaf21c4843f6284d97f90916a1821b5a87d1a79b784ad2ca49783e6 및 CRC 확인. 기갑토끼 원화1, 기본19, 기존 GIF6, 전리품8 총34 byte KEEP. 기타7 몬스터 교체물 없음. 기존 v4 변경0.
- 신규 생성 4×4 RGB 시트에서 개별 자세16 실물 추출, 마젠타 키 제거 및 경계 정리, 512 RGBA 고정 등방 배율1.32. Kick_Backward4(뒷발 펼침, 반전으로 +X 타격/머리 -X, 회전 연결 HOLD), Charge4(자세 낮춤), Electric_Leap4(이륙/공중/착지), Pet_Assault4(질주/도약/접촉 후보). 원화 장갑 모티프 유사하나 관절 비례 및 색감 차이, 미술 승인 필요. 별도 전격 VFX2 후보. 동/서 달리기 각4는 습격 재사용/서향 반전, 독립 보행 아님. 북향0, 생성 디자인 불일치로 제외. 신규 작화16+재사용8, 신규 GIF6 각4프레임 실제100ms/10FPS. 실제 공격 타이밍/진입·접촉·퇴장 및 4방향 완성 HOLD.
- 실제 PNG 비교판, 128/64/40px 실제 축소판, 프레임별 알파 bbox 및 128알파 하단 기록, 기준 y448/pivot(0.5,0.125)/256PPU 후보. 실제 접지·미끄럼·게임 카메라 배율 미검증. 모션별 PASS/HOLD 및 보존 원장 포함. 최종 게임용 PASS 아님.
- LIMITLESS_Chapter4_ArmoredRabbit_FINAL_REVIEW_20261208.zip 12,211,207 bytes SHA256 fd4e5cf84c528d92db8931594b27ff98f83b305e41a05f655b55e8acd8b2e774, CRC76/76 Manifest74/74 SHA75/75. 대화에 검수 ZIP 납품. GitHub 바이너리 등록 없음. main/Unity/Save 변경0. 다음 기갑토끼만 부족한 동작 보완, 다른 몬스터 반복 제작 금지.
