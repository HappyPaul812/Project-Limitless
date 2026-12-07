# Chapter4 장착템 8차 공식 문장 실물 제작 및 분리 납품 — 2026-12-07

- 7차 ZIP 실물 SHA256 8b4c1ee2fea1ef2a43e3f6fc5552d98f45a24ff8ffd639a1a85710ca11e08af9, CRC72/72·Manifest70/70 PASS, 기존 42종 128 RGBA byte KEEP. 고정 main efe94385 공식 원본 두 개의 실제 base64 디코드, Git blob SHA1 재계산 일치, PNG CRC 및 DEFLATE Adler 검사 PASS. 재작화0.
- 실제 원본 픽셀로 128×128 RGBA 후보 2종 제작, PNG 왕복 검사 PASS. 지적 동행의 문장 원본 1306×1205 RGBA, premultiplied area 축소 후 최대 알파253인 픽셀2166개를255로 정규화; 후보 blob 5dcc4177e8c3452d08e04ebfed50569111cce0bd / SHA256 c146c144a1287d58e91b4ef5034bde9070cb16e39a741258ccb286ffe50a8bdf. 마음 이어진 심장석 원본1254×1254 RGB, 근흑 연결 성분7개 마스크 후보, 후보 blob f72af876201cb1c538e5edabb0051a9b6fca2d5a / SHA256 8d8a54081bbcd072fe508b307f39c7958b0fdef731c2e06e84e268cd926f955e. 각65737 bytes. 원본/후보 화면 열람; 심장석 마스크 밝은 배경 및 실크기 비교, T1 가독성 최종 대표 판정 대기.
- 실제 후보 2 PNG는 docs/art-new 문서 디렉터리 Chapter4_Equipment44_Batch08_Candidates에만 등록, 제품 파일 변경0. 컨테이너 원격 반입 차단으로 ZIP 내부 42종 유지. 8차 ZIP LIMITLESS_Chapter4_Equipment44_BATCH08_42_PLUS_GITHUB_2_HANDOFF_20261207.zip 11388103 bytes SHA256 4334bacf27c092388761907f2eb3637e03b50a8237bd197599d8ac1c291812d4, CRC74/74 Manifest72/72 PASS. 신규 read-only assemble_batch08.py 구문검사 완료; 로컬 Git 원본/후보 blob SHA 대조·기존42 보존·44종 비교판/Manifest/SHA 재구성 기능, 실제 로컬 실행 미검증. 원본 PNG 및 후보 2종은 이 ZIP에 미포함.
- 상태: 44/44 후보 실물 분리 확보 / ZIP_42_PLUS_GITHUB_2 / USER_ART_REVIEW_PENDING / UNITY_NOT_APPLIED / LOCAL_ASSEMBLY_NOT_VERIFIED. 다음 Codex가 docs/art-new fetch만 수행하고 고정 Git 객체로 통합 ZIP 생성 및 실제 44종 검수, T1·문장 미술 판정 후 잡템 순서. main/Unity/Save/기획 변경0.



## 후보 실물
- [동행의 문장](Chapter4_Equipment44_Batch08_Candidates/equip_path_intellectual_t0.png)
- [이어진 심장석](Chapter4_Equipment44_Batch08_Candidates/equip_path_emotional_t0.png)

| ID | 원본 Git blob | 원본 SHA256 | PNG CRC chunk | 출력 알파0/255 |
|---|---|---|---:|---:|
| equip_path_intellectual_t0 | 41177d9a44df784718029dfa1b31bf51b046fa48 | 679c69c96e6c2b433e5b9feaa286d04eefe27fb4538f650cb4b3434f36721732 | 27 | 11046/2166 |
| equip_path_emotional_t0 | 60cf9024c5cb769962fe72ec0ecabb9a7b3f38ef | 32a7a3640ac035a8ee713d4aeeda818ec195d5da5bb92c8dc879e1a3aa7f057f | 22 | 11755/3984 |

- 원본 경로: Unity/Client/Assets/_Project/Art/Characters/PathVisuals/Intellectual/Path_Intellectual_Companion_Emblem.png 및 EmotionalScar/Path_EmotionalScar_Heart.png; 고정 main efe943859cea4805222c28a5431428aa04021b1f.
- 지적 원본 alpha bbox [0,0,1282,1205), 축소112×105; 마음 마스크 bbox [268,33,986,1205), 축소69×112. 128 canvas 중앙 배치. 2종 모두 기존 원본 색·형상에서 파생, 새 이미지 생성0.
- 마음 제거 성분 픽셀: 경계1082120, 내부1619/1575/2641/7988/5492/524. 내부 검은 요소의 손상 여부는 최종 밝은 배경 비교 필요.
- 코드 검증: 원본 SHA1 Git blob 직접 계산, SHA256 표준 abc 테스트, PNG CRC·Adler·출력 roundtrip. Unity, 완성 ZIP 조립, 44종 사용자 승인 미검증. 실제 후보는 docs/art-new 문서 영역에만 저장.
- 로컬 조립은 8차 ZIP 압축 해제 후 git fetch origin docs/art-new (병합 금지), `python Docs/assemble_batch08.py <로컬 저장소 경로>`. 원본과 후보의 고정 SHA를 확인한 뒤 새 44종 ZIP과 비교판을 생성한다. 실패 시 HOLD. 기존 42 원화 변경 금지.
