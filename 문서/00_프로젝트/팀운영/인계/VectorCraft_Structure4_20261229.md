# VectorCraft 플레이어 구조 보완 4종 검수 및 후임 인계

2026-12-29 · 후보 납품 · 대표 미술 승인 대기

[기획 2842f928](https://github.com/HappyPaul812/Project-Limitless/commit/2842f9282a7206341cedd2eb8b44708dcc3ad17f), [Issue #135 작업 지시](https://github.com/HappyPaul812/Project-Limitless/issues/135#issuecomment-8176910409), 기존 FINAL_TARGET 4개 ZIP 확인.

| 대상 | 후보 변경 | 검수 잔여 |
|---|---|---|
| Hearing_Fighter_Male | Attack01–04 머리 높이 최대 3px 보완. 몸통, 검, 망토 및 접지 유지 | Skill/Hit와 머리 축척 차이를 줄였으며, 전체 자세 폭과 채색의 차이는 남습니다. |
| Intellectual_Marksman_Male | Attack02·03 시위 당김점을 손 방향으로 옮기고 수평 화살대 표시. 기존 손과 활을 유지 | 40px에서 조준 방향은 읽히지만 손가락 접점은 작습니다. |
| Physical_Guardian_Male | Attack02–04 방패 뒤 보이는 장갑 모서리 표적 보완. KO01 머리 숙임 보완, KO03 및 휠체어 차체·차륜 유지 | 40px에서 방패 판 뒤의 그립은 여전히 가려집니다. 기존 KO03 실루엣을 비교에 포함했습니다. |
| Physical_Fighter_Female | Hit02 앞 캐스터의 중첩 청색 픽셀에 Hit01 원화 색을 적용. KO01 머리 숙임 보완, KO02·03과 차체·차륜 유지 | 40px 캐스터 차이는 1픽셀입니다. 첫 KO와 피격 자세 구별은 여전히 제한적입니다. |

- VectorCraft MCP에서 편집 경로를 만들고 래스터 마스크로 출력했습니다. 양산 원화의 전신 재작화 없이 총 52개 중 12개 프레임만 편집했습니다. 비대상 40개 PNG 바이트 일치. 지체 여성 투사의 기존 정리 153/153 픽셀은 이전 Pixel Cleanup 결과와 RGBA 일치합니다.
- 128×128 캔버스 및 프레임별 하단 알파 접지 유지. 개별 ZIP CRC, Manifest, 내부 SHA256, 최종 납품 위치 SHA256 일치. 128·64·40px 전후 비교판과 GIF 96개 디코딩 검증. 각 모션별 기존 프레임 수와 Attack/Skill 120ms, Hit 160ms, KO 250ms, 무한 반복 유지. 화면상 연속 재생은 미관찰.
- 완료 4종 납품물, 승인 치유사, 청각 여성 치유사 HOLD 기준 ZIP SHA256 일치. HOLD40의 원본 파일은 쓰지 않았습니다. Unity 적용·main 병합 없음. 마지막 5시간 잔량 확인 48%.
- 후임은 개별 ZIP의 HANDOFF, Protected_Frames 및 비교 GIF를 확인하고 개별 표적 승인 결과를 기록하세요. 40px에서 남은 가독성 이슈에 범위 확대나 전체 재작화가 필요하면 별도 후보와 승인 대상으로 인계하세요.

- `F:/Downloads/LIMITLESS_Player_CombatMotion/VectorCraft/LIMITLESS_Hearing_Fighter_Male_VectorCraft_STRUCTURAL_REVIEW.zip` · `f66b38755461086989c425a7de0aed2ba5256fcf804bb47e5c4973f31bbe2f4b`
- `F:/Downloads/LIMITLESS_Player_CombatMotion/VectorCraft/LIMITLESS_Intellectual_Marksman_Male_VectorCraft_STRUCTURAL_REVIEW.zip` · `b7aee35e3bc453dd95ad94b1d255dffb2499d55b6927aa57dd0bdaac4f35de73`
- `F:/Downloads/LIMITLESS_Player_CombatMotion/VectorCraft/LIMITLESS_Physical_Fighter_Female_VectorCraft_STRUCTURAL_REVIEW.zip` · `f021510a329bba18557133b9b14735acd81138f4c3887fbe173ace1ca481f5af`
- `F:/Downloads/LIMITLESS_Player_CombatMotion/VectorCraft/LIMITLESS_Physical_Guardian_Male_VectorCraft_STRUCTURAL_REVIEW.zip` · `4fc2811c372572c99a75fb0e645c870a08c72aa10ab75ff5fb29ed253b7f5820`
