# Issue #130 / F4 원정 쉼터 — 임시 전진 거점 미술 범위 (2026-11-30)

대표 최신 지시: F4 원정 쉼터는 임시 전진 거점. 바람막이, 간이 서비스 지점, 포탈 장치, 소수 피난 주민을 전제로 필요한 신규 원화만 발주하고 승인 NPC 재사용 우선. 정식 마을 규모 확장 금지.

## 확인 근거
- [바람막이 최종 승인 제품 적용](https://github.com/HappyPaul812/Project-Limitless/issues/130#issuecomment-7265688602): 제품 88974527218d5ee3cba9de19e5dd829c2b889cc3, 보고 fe9187d91f3fb94bec4c773219920d8dbf8d37de, LOCAL_COMMITTED/REMOTE_NOT_PUSHED. 승인 PNG SHA256 6f31b976de12d1572daf642cf10f8499cb01b69aa0c4679d732553afeebfb640, 384×256 RGBA, 128PPU, 하단 중앙, (-4,-3.65), 남향 개구부1.34WU, 1WU 휠체어 진입/후진 이탈 및 남북 왕복 표적23 확인. 내부 넓은 회전 미검증. 기존 승인 배치 KEEP.
- [기존 소품 시험](https://github.com/HappyPaul812/Project-Limitless/issues/130#issuecomment-7264597664): OGA07 입구 옆 외부 후보, 인물 외형 중복 허용 조건. Arbel 모닥불 당시 좌표는 나뭇가지 겹침으로 HOLD. 다른 안전한 야외 좌표에서 재사용 우선. 실제 PNG/최종 화면은 이 세션에서 직접 확보하지 않음.
- [아르벨 포털 관리인 승인](https://github.com/HappyPaul812/Project-Limitless/issues/119#issuecomment-6999768343), [적용](https://github.com/HappyPaul812/Project-Limitless/issues/119#issuecomment-7000172208): 512 RGBA SHA256 31c063f5a6d80491d74cd8207b670e8340cd624c21f0af200d8911171ce1b4cf. 아르벨 고유 인물과 역할/정체성 보호, 외형 재사용 조건부. 포털 기능은 당시 비활성.
- 원격 main VillageNpcAppearanceCatalog.cs에서 OGA03 일반 상인, OGA06 치유사, OGA07/11/13/19 주민 및 기존 안전거점 공유 사례 확인. 최신 로컬 카탈로그/실물 SHA·승인 상태/설원 복장 적합성 직접 대조 필요(원격 main은 최신 로컬과 다를 수 있음). 기존 서릿길 도아/마레 등 고유 캐릭터를 다른 인물로 무단 복제하지 않음.
- [서릿길 포탈 OFF 계약](https://github.com/HappyPaul812/Project-Limitless/issues/45), Main23_Village_Technical_Contract_20261021.md: 비활성 기단/부지 예약과 실제 포탈 기능 별개. F4에 포탈 장치 배치 전제는 이번 대표 지시이나 활성화 조건/목적지/서비스 종류·가격·해금은 별도 기획. 기존 기단/장치 실물 존재·승인·적합성 미확인.

## 최소 발주 및 재사용 게이트
1. KEEP: 승인 바람막이/침엽수/풍설/지면/안내판/정령/퀘스트. 바람막이 원본 수정·재작화 금지.
2. P1 간이 서비스 지점: 기존 승인 상자·탁자·보급 소품/간판 및 서비스 NPC 먼저 조사. 적합한 조합이 없다는 실물 근거가 있는 경우에만 눈 쌓인 간이 보급대 1종 후보(256×192 RGBA, 128PPU/하단 중앙 제안). 건물·대형 상점/서비스별 전용 건물 금지.
3. P1 포탈 장치: 기존 승인 포탈 기단/장치/관련 원화, 실제 GUID/사용처 확인. 재사용 불가능 확인 시에만 휴대형/소형 마법 이동 기단 1종 후보(256×256 RGBA, 128PPU/하단 중앙 제안), 비활성 외형부터. 새로운 VFX/활성화/이동 목적지/Trigger/Scene/기능은 별도 승인.
4. 서비스/관리 NPC: 기존 승인 일반 상인/치유사/관리인 중 역할·복장·정체성 적합한 외형 재사용. 피난 주민은 2~3명 제안(확정 아님), OGA07 및 다른 승인 일반 주민 우선. 실제 필요한 역할/인원 기획 확인, 중복 인물/퀘스트 충돌/입구 차단 방지. 신규 NPC는 재사용 부적합 증거와 별도 발주 전 금지. 초상·애니메이션 신규0.
5. 기존 야외 모닥불 재사용 우선, 닫힌 난로 필요 근거 없으면 신규0. Main28 전용 마법 화로를 F4 일반 난로/포탈로 전용하지 않음.

## 배치 및 후속 검수
남쪽 F3 입구→북쪽 F5 출구 기존 세로 주동선 유지. 기존 서쪽 바람막이 입구와 전면 접근/후진 이탈 공간 보존. 보급대/주민/포탈은 양측 공터 후보로 분리하되 새 실제 좌표는 지정하지 않음. 포탈 접근/착지/회전 여유, 서비스 상호작용 반경 및 퀘스트 표식 가림, 나뭇가지/Sorting/Collider, 휠체어 왕복과 UI 가독성은 실제 화면에서 표적 확인. 이미 통과한 검수 전수 반복 금지. 기존 로컬 캡처 원격 게시 HOLD 유지.
이번 발주는 재사용 감사 및 조건부 신규 후보 최대2종(보급대/포탈 장치) 범위 확정이며, 신규 이미지 제작 개시/Unity 적용/서비스·포탈 기능 구현은 아님. 감사 결과로 적합한 기존 자산을 찾으면 신규 제작0. 신규 필요 증거 및 제안 규격 보고 후 제작 순서 확정.
**FORWARD_OUTPOST_ART_SCOPE_DEFINED / WINDBREAK_APPLIED_KEEP / REUSE_AUDIT_PENDING / CONDITIONAL_NEW_ART_MAX2 / NO_NEW_PNG / NO_UNITY_CHANGE**. docs/art-new 문서·이슈만 변경. Unity6000.6.5f1/#85/#131/#132/Save/UserData/main 및 기존 승인 작업 보호.