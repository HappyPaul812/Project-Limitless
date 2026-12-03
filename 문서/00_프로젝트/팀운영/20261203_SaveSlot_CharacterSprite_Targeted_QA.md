# LIMITLESS / UI v2 — 저장 슬롯 캐릭터 표시 표적 보완
2026-12-03 KST / Issue #135
상태: USER_APPROVED_TARGETED_QA / RUNTIME_NOT_VERIFIED

## 대표 지적과 승인
"아! 그리고 캐릭터 슬롯에 휠체어 탄 캐릭터가 없는거 같다?" 이후 표적 보완 제안에 "그래" 승인.
12/02 WORLD_ART_RENEWAL_LATEST 기록에서 슬롯 예시는 시각 남성 사수 검수용 축소 이미지 반복 사용, 실제 50종 외형 구현 검증 아님을 명시했다. 따라서 비교판의 휠체어 외형 검증 누락은 확인되나 최신 본편의 표시 결함 자체는 미확인이다.
기존 UI v2 로컬 적용 보고 [b2344050](https://github.com/HappyPaul812/Project-Limitless/commit/b2344050dc5badba0c622e95f67e8cd13935d7d8), [#135](https://github.com/HappyPaul812/Project-Limitless/issues/135) 참조. 최신 실제 local HEAD/외형 카탈로그/Bootstrap 슬롯 표시 코드와 Save 필드 확인부터 진행.

## Codex 검수 및 필요한 경우 최소 수정
1. 저장된 길·성별·직업 조합으로 실제 공식 캐릭터 스프라이트와 공식 길 문장을 선택하는지 확인. 검수용 반복 이미지/임의 기본 캐릭터로 정상 저장의 외형을 대체하지 않는다. 기존 공식 정면 idle sprite의 실제 atlas rect/pivot/alpha를 확인.
2. 5길 × 5직업 × 남녀 2 = 50조합 전체를 격리 합성 Save로 검수. 지체의 길 남녀 각 5직업 총10종은 휠체어 포함 전신 실루엣, 바퀴·발판·하단부 잘림/왜곡/다른 길 외형 오표시 여부를 별도 검사. 비율 유지(Contain), 원본 투명 여백과 실제 불투명 bounds 고려. 검수 화면에서 원화 자체를 잘라내거나 재작화하지 않는다.
3. 실제 승인 원화 및 카탈로그 매핑이 없는 조합은 BLOCKED/NOT_VERIFIED로 명시. 임의 생성/대체하여 50 PASS로 보고 금지. 불일치가 없으면 KEEP/NO_CHANGE, 발견 시 매핑·프리뷰 컨테이너만 최소 보완.
4. 기존 슬롯 선택·스크롤·포커스 자동 이동·생성·삭제·Continue 및 구버전 저장 호환 유지. 50조합은 검수 데이터 수이며 제품 저장 슬롯 수를 50개로 변경하라는 의미 아님. 기존 개인 Save/UserData 읽기/쓰기 및 변경 금지(격리 테스트 데이터 사용).
5. 실제 비교판(지체 10종 전신, 전체50 조합 상태표), Sprite path/GUID/조합/결과, 실제 변경 파일·SHA·테스트 PASS/FAIL/BLOCKED, 물리 입력 미검증 구분 보고. Unity 6000.6.5f1 고정.
6. 기존 UI v2 승인 PNG/기능, 월드 HUD 작업, 공식 길 문장·원화, #85 HOLD 보호. UI 전체 재제작/새 캐릭터 원화 제작/저장 스키마 변경/main 직접 Push 또는 병합 금지. Codex 실행은 사용자 전달 시 별도 착수; 현재 문서만 등록.
