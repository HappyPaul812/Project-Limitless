# 2026-12-11 플레이어 전투 모션 50종 정적 검수

**전체 PARTIAL.** ZIP 4개에서 초안 35종, 미납품 15종, 중복 캐릭터 0종을 확인했습니다. 캐릭터 최종 PASS 0, PARTIAL 7, HOLD 28, FAIL 15입니다. 기준 [기획 인계 3107a121](https://github.com/HappyPaul812/Project-Limitless/commit/3107a121) · [발주 104a5edd](https://github.com/HappyPaul812/Project-Limitless/commit/104a5edd).

|차수|캐릭터|프레임 PNG|시트 PNG|GIF|CRC 엔트리|SHA256 목록|
|---|---:|---:|---:|---:|---:|---:|
|1|10|130|10|40|188|187|
|2|5|65|5|20|97|96|
|3|10|130|10|40|188|187|
|4|10|130|10|40|188|187|

- 공식 조합은 Validated50의 PNG 50종으로 확정했습니다. Vision/Visual, Mobility/Physical, EmotionalScar/Heartscar 접두사를 통합해 직업·성별 기준으로 대조했습니다. CRC 661건, 기재 SHA256 657건, Manifest 목록·개수 및 원본 등록 SHA256·Git blob 35건이 일치했습니다. 2차 Manifest는 프레임 색인이며 파일 해시는 SHA256SUMS로 검증했습니다.
- 후보 455프레임은 128×128 RGBA, 시트 35개는 512×512 RGBA입니다. 투명 Alpha를 확인했습니다. 리뷰 이미지 12개도 디코딩했습니다. GIF 140개를 전 프레임 디코딩했습니다. 프레임 수는 공격/스킬/피격/전투불능 4/4/2/3, 타이밍은 120/120/120/250ms입니다. PNG 455개와 각 GIF 내부에서 정확한 픽셀 중복은 0입니다. GIF의 검수용 배경은 모두 불투명입니다.
- 후보 Alpha 하단 경계의 클립 내 범위는 0–1px입니다. 실제 발·바퀴 접점과 신체 비율 일치까지 확정할 수 없습니다. 후보는 대체로 좌향입니다. 정면에 가까운 자세, 무기/매개체 연속성, 공식 헤어·복장 세부 차이는 승인 전 재확인이 필요합니다. 비교판에서 휠체어 후보 6종의 착석과 바퀴 구조를 확인했고, 일부 끝 프레임의 잘림과 이웃 픽셀을 보완 대상으로 남겼습니다.
- 우선 보완 7종은 현황표에 기록했습니다. Hearing_Guardian_Female Attack 02–03 잘림, Hearing_Healer_Male 및 Intellectual_Healer_Male 공격 중 직업 무기 변화, Heartscar_Fighter_Male KO 03 이웃 조각을 우선 확인해야 합니다. 4차의 일부 프레임은 몸체와 스킬 효과가 함께 그려져 있어 기존 VFX와의 분리 확인이 필요합니다.
- 피격 생략 허용과 길 매개체 강화 외형 제작 취소를 유지했습니다. 미납품 FAIL은 필수 Attack·Skill·KO 부재 기준입니다. P2 계획표의 미납품 5종은 전체 누락 15종에 포함됩니다.

## 자료 및 보호

- F:/study/codex/Project-Limitless/Temp/PlayerCombatMotionAudit20261211에 현황표 50행, ZIP·프레임·GIF·원본 해시 원장, 비교판 7장, 실제 원본 GIF 140개, Review.html 및 누락 목록을 보관했습니다.
- ZIP·공식 원화는 읽기 전용으로 검사했습니다. Validated50 경로 작업트리 변경 0건, 기존 UI 브랜치 6e42bcf6 유지. Unity Import/Play Mode/제품 적용 및 재제작 0건. 사용자 Save·Settings·영상에 접근하지 않았습니다. 원격 Push·병합은 별도 승인 대상입니다.
