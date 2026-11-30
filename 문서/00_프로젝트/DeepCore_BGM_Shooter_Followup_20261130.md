# 2026-11-30 · Field11 정비 거점·Chapter3 승인 BGM·사수 VFX 보완

작업 브랜치 `codex/chapter3-integration-20261130`. Unity 6000.6.5f1 격리 배치 모드, 시험 Save/UserData 사용. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.

## Field11 · Chapter2 결전 직전 정비 거점

제품 `df9313a507cd7add415d6326ee771c240a13ed08`. Main19 완료 후 심부 동쪽 입구 남측 (6.2, -2.0)을 중심으로 보급·치유·파티·펫·비활성 포탈을 배치했습니다. 승인 NPC 외형 4종과 기존 경계석 외형을 재사용했습니다. 필수 신규 원화 0건.

보급은 기존 가격의 소형 HP·MP 물약 두 종, 치유는 기존 파티 HP·MP 완전 회복, 파티·펫은 기존 관리 화면입니다. 편성 허용은 해당 파티 관리인에게 한정됩니다. 포탈은 알림만 표시합니다. 과열, 보스 처리, 퀘스트와 보상 데이터, 체크포인트 및 Field10은 종전대로 유지했습니다.

Unity 표적 39 PASS, 종료 0. 휠체어의 PlayerController와 Rigidbody2D로 동쪽 입구에서 서비스 사이를 돌아 기존 보스 진행로으로 이탈했습니다. 상점 실제 구매, 치유 취소 및 확정, 파티 UI, 펫 실제 교체·합성 슬롯 저장, 포탈 비활성 유지, 기존 퀘스트 지점 9개를 확인했습니다. 실제 화면은 Temp/Followup1130/Field11_Preparation_GameView_1280x720.png, 로그는 Temp/Followup1130/deepcore-save.log입니다.

## #31 / #129 · Chapter3 BGM

제품 `eaef6343a5366617b825dfcff3cc0d9915f9f3af`. 기존 F4 Scene은 F2와 같은 Beneath the Frozen Boughs를 참조하고 있었습니다. [Issue #129 최종 승인](https://github.com/HappyPaul812/Project-Limitless/issues/129#issuecomment-7118365126)과 바이트를 대조해 F4에 Breath Upon The Pass를 연결했습니다. F2 참조를 보존했습니다. F5에는 Where the Ice Rests, Main28 지정 조우에는 Embers On The Permafrost를 연결했습니다.

| 승인 패키지 | ZIP SHA256 | Intro / Loop |
|---|---|---|
| F4 | `2ab6609247c0232565e3adf51c0654b9d417ce9300a7634bc4a42c69e9af26ac` | 546699 / 2064637 samples |
| F5 | `a1b4443ee42312f9a8303611e2e5a6d32f2416954dcb8a5bb0d3604e90772ef5` | 682795 / 2011401 samples |
| Frost Tyrant | `bc31cf3a78e24a58f21af3ff33b9623f1386cda4aade8ac390f1e2fc68db4932` | 1017775 / 2442385 samples |

3 ZIP CRC·Manifest·SHA256SUMS, WAV 6개 PCM16 44.1kHz stereo 및 납품 해시 일치. 음원별 전체 SHA와 LUFS는 `Temp/Followup1130/bgm-package.txt`.

표적 23 PASS, 종료 0. Unity DSP에서 각 Intro 이후 실제 Loop의 샘플 증가 확인. Main28 HP 899의 2페이즈 전환에서 재생 샘플이 계속 증가했습니다. 승리 결과와 패배 지연 중 전용곡 유지 및 F5 복귀 후 탐험 Intro 전환을 확인했습니다. 검수는 시험 승패로 수행했습니다. 기존 일반전·열맥 거신 배정 확인 및 그 밖의 기존 보스 매핑 보존.

승인 세린 대사 재생과 Mixer 분리를 확인했습니다. 런타임 기본값 Voice·SFX 0 dB, BGM -1.94 dB. 세린 표본 -17.8 LUFS, 감쇠를 반영한 F5·폭군 Loop는 각각 약 -15.9 / -15.5 LUFS여서 동시 재생에서 대사 명료도는 출력 장치 청취로 확인할 여지가 있습니다. 현 조우에 연결된 실제 SFX 신호와 출력 장치 청취는 미확인입니다. 게인·Mixer 설정은 보존했습니다. 상업 출시 권리 `COMMERCIAL_USE_EXPLICIT_LICENSE_PENDING`.

## #124 · 사수 표시 재검수

시험 복제본에서만 정조준 전용 50 ms와 약 1.25 UI px 어두운 외곽선을 적용했습니다. 원화 픽셀, 기존 52×52 UI, 0.42초 비행, 명중 콜백을 유지했습니다. 비교판에서 밝은 초원 배경의 외곽 구분이 개선됐습니다. 실제 밝고 어두운 Battle 모두 8개 프레임을 표시했고, 100Hz 검수 샘플에서 생성부터 제거까지 약 0.430초이며 비행 중 HP 변화 0회, 제거 후 피해 1회였습니다.

화살비를 승인 기본 화살로 시험해 배경별 후열 두 명 HP 감소 각 1회, 전열 한 명 0회를 확인했습니다. 후열 없는 편성에서 기존 거절 문구, 피해 및 투사체 0을 확인했습니다. 동료의 습격 승인 늑대 외형 KEEP. 적 공용 GoldenArrow 및 제품의 사수 코드는 이전 제품과 바이트 동일합니다. 최종 승인 대기이며 사수 제품 커밋은 없습니다.

`Temp/Followup1130/Shooter/Contrast_Comparison.png` 열 순서는 기본 공격, 기존 80 ms 후보, 50 ms/외곽선 후보, 화살비입니다. 위쪽 초원, 아래쪽 지하묘지. 축소 전체 화면 아래에 1:1 게임 화면 일부를 붙였습니다. 원본 1280×720 화면과 로그도 같은 폴더에 있습니다.

## 보호 상태

기존 F4·F5 제품 변경은 이번 승인 BGM 라우팅에 한정했습니다. 승인 음성 234개와 Voice Catalog, #85/#131/#132 보호. 격리 실행에서 알려진 #85 SearchDatabase 예외 재현. 기존 PASS 전수 반복, 원본 동기화, main 병합, Push 없음.
