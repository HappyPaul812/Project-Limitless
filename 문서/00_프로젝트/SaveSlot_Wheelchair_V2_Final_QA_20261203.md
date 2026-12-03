# 저장 슬롯 휠체어 일러스트 v2 최종 검수 · 2026-12-03

## ZIP 및 원화

- F:/Downloads/LIMITLESS_SaveSlot_Wheelchair_Art_v2_TARGETED_REVIEW_20261203.zip 실물 3,715,322 bytes, SHA256 2e97c89f8ba5b0deec171040242efb3eb8ff9fc1c416396310443d142f7dfa9c. ZIP CRC 7/7, SHA256SUMS 6/6, Manifest 5/5, PNG CRC·디코드·규격 4/4 PASS. 이전 불일치 2건은 Manifest 자체와 SHA256SUMS를 Manifest 목록에서 제외해 해소했습니다. 최종 Manifest는 SHA256SUMS에 포함되며 SHA256SUMS 자신은 ZIP CRC 및 실물 ZIP 해시로 검증했습니다.
- 제품 PNG는 원본 777×807 RGBA, 알파 255, 1,386,865 bytes, SHA256 c435079deb1bb426ac0b614c0e9ce26b31847880828ec9a1576b24046c5c369f. v1 검수 때 직접 측정해 기록한 PNG 길이와 SHA256이 동일합니다. v1 ZIP은 현재 다운로드 경로 및 보조 폴더에서 재확보되지 않아 기존 실측값과 대조했습니다.
- 제품 기준 87d73644 및 검증 보고 d325a19a. 승인 ZIP에서 제품 PNG만 별도 Sprite로 추가했습니다. 좌측 영역의 기존 FitInParent와 하단 정렬을 이용해 완전한 프레임과 종횡비를 유지합니다. 후보 자체 로고를 사용하며 슬롯 화면의 별도 로고 레이어만 제거했습니다. 기존 로고·좌측 원화와 독립 타이틀 자산 파일은 보존했습니다.
- 휠체어 전륜 여유를 위해 좌측 하단의 두 버튼을 8 Canvas 단위 아래로 옮겼습니다. 기존 버튼의 크기, 스타일, 동작, 탐색 순서 및 우측 슬롯 영역은 유지했습니다. 전환·취소·스크롤·자동 포커스·조작 안내·다시 보기 코드는 변경하지 않았습니다.
- Unity 6000.6.5f1 고정, #85 HOLD, 개인 Save/UserData 보호. main 병합 및 원격 Push 없음.

## 적용 검증 및 비교판

- 제품 417778a9d9bc5a00612c8d46b5e15f34da9767a0, 브랜치 codex/save-slot-wheelchair-v2-20261203. 숨김 격리 Unity 6000.6.5f1 실행 종료 0, 표적 9 PASS. 최초 타이틀과 전환, 이미지 실물 참조·내장 로고 단독, 기존 조작 UI와 마지막 행 자동 스크롤, 두 비율에서 종횡비와 전체 영역 확인. 두 화면에서 휠체어 큰 바퀴·전륜·발판과 인물 전신을 확인했습니다.
- 기준 대비 독립 타이틀 1280×720 렌더 픽셀 차이 0. 우측 슬롯 비교 4:3 차이 0. 16:9 우측의 이어하기 테두리에서 인접 2px의 색 채널 값이 각각 최대 1만큼 달라졌습니다. 우측 레이아웃·자산·코드는 변경하지 않았습니다.
- Temp/SaveSlotWheelchairV2QA20261203/Slots_Wheelchair_V2_BeforeAfter_16x9.png SHA256 67b1e03d0dc3594335604f0794c668495a6bf147a6af5e90a7e7f97bcf250ca1.
- Temp/SaveSlotWheelchairV2QA20261203/Slots_Wheelchair_V2_BeforeAfter_4x3.png SHA256 94ecfbd29a3aee6b7694db3b7a569fde311c52ce41a515156a23c741eea988a6.
- Unity_Targeted.log와 개별 렌더는 같은 폴더에 있습니다. 실제 Bootstrap UI의 Unity 오프스크린 렌더입니다. 실제 GameView 창과 물리 장치는 이번 표적 범위 밖이며, 다음 실물 검수에서 두 비율의 최종 배치를 확인할 수 있습니다.
