# Physical_Healer_Male PhotoCraft 파일럿 v2

**기술·보호 검증 PASS / 공격 전환 미술 PARTIAL / 대표 승인 대기.** 기준은 첫 파일럿 `0944aeed`와 Issue #135 보고입니다.

- 기존 .pcraft 세 개를 재사용했습니다. 각 문서의 몸통·망토와 성구 스마트 오브젝트만 교체했습니다. Attack01의 원형 성구 머리 장식을 분리해 가변 성구에 사용했고, 머리·망토 색조를 Attack01에 맞췄습니다. 기존 팔·그립과 착석 기준은 유지했습니다.
- Attack01→02의 색과 성구 장식 차이가 128/64/40px에서 줄었습니다. 보호한 Attack01의 차체·등받이와 02의 공식 측면 차체, 망토 실루엣 차이는 40px에서도 남아 전체 전환은 PARTIAL입니다. 02~04의 바퀴와 착석 기준은 유지했습니다.
- 기존 세 .pcraft의 고정 휠체어 레이어, 잠금, 좌표, 임베디드 픽셀 데이터와 팔 레이어는 각각 v1과 일치합니다. 세 최종 PNG의 바퀴 영역도 v1과 각각 일치합니다.
- Attack03·04에 있던 1픽셀 분리 성분 2개씩이 제거됐고, Attack02~04는 각각 연결 성분 1개입니다. 내부 완전 투명 열과 가장자리 접촉은 0입니다. Attack01 PNG는 바이트 일치하며 시트의 Skill·Hit·KO와 Attack01 픽셀이 일치합니다. GIF는 4장×120ms입니다.
- PhotoCraft MCP 도구 호출 **19회**. 확인 1회, 본작업 18회(열기·검사·저장·PNG 내보내기 각 3회, 스마트 오브젝트 교체 6회). 문서 생성이나 전체 재배치는 없었습니다. 종료 후 기본 enabled=false 및 PhotoCraft CLI 잔존 0개 확인.
- 계정 잔여는 작업 시작 5시간 73%/주간 69%, 제작 검수 종료 5시간 70%/주간 69%. 다른 캐릭터 제작과 Unity 적용, main 변경 없음.

## 납품

`F:/Downloads/LIMITLESS_PhotoCraft_PhysicalHealer_Male_PILOT_v2_REVIEW_20261215.zip` · 806214 bytes · SHA256 `d85b4fab71b46e9878a2aec0b187572750f88398fe9baa469725f5c05b165b16`. CRC 19건, SHA 목록 18건, Manifest 17건 PASS. 공식 원화·128/64/40px 비교판, 전후 GIF, 독립 PNG, 시트, PhotoCraft 편집 원본 3개 및 프레임 검수 포함.
