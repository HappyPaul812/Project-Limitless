# Discord V2 Settings 들여쓰기와 F 지문 · 2026-12-05

기준 912c0984 및 3e0d0604. 대표 추가 관리자 출력에서 운영 비활성·State 1·인스턴스 0, COM 조회 전부 HRESULT 0, 운영 비활성 기준 지문 서명 일치 확인.

제품과 동일한 파서로 운영 비활성 XML의 Enabled를 제거한 합성 활성 비교에서도 지문 불일치. 루트 공백 6개 유지, SDDL·Settings 항목 순서·RegistrationInfo·Principals·Triggers·Actions 섹션은 동일, Settings 섹션만 다름. 이전 진단 파서가 루트와 하위 들여쓰기를 없앤 경우와 분리했습니다.

기존 제품은 Enabled를 다음 요소 바로 앞에 삽입합니다. 이 방식은 기존 Enabled 앞뒤에 있던 둘로 나뉜 들여쓰기 텍스트를 복원하지 않습니다. Settings에 들여쓰기를 넣고 Enabled만 제거하거나 요소와 옆 들여쓰기 한 조각을 함께 제거한 별도 합성 표적에서 기존 제품 수정은 지문 불일치, 인증된 기준 파일의 Enabled 위치·인접 요소·인접 들여쓰기만 복원한 진단 수정안은 전체 서명 지문 일치. 제한시간 변경과 Worker 쓰기 ACE는 여전히 거부합니다. 이 수정안은 진단 코드에만 있으며 제품 코드에 적용하지 않았습니다.

운영 F 실패 시점의 실제 활성 XML은 미채집입니다. 다음은 운영과 분리된 시험 Task의 Enabled 앞뒤 노드·공백 구조를 관측하고 확인된 형태에만 최소 수정을 적용하는 것입니다. 제품 빌드·서명·교체·운영 Task 활성화·신규 승인·F 재실행 없음. 소비 기록 및 운영 보호. NO_GO / MANUAL / EXECUTION_HOLD.

## 격리 Windows 실측 명령

관리자 PowerShell에서 시험 Task의 생성·전환·삭제를 별도로 승인한 뒤 실행합니다.

```powershell
& 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File 'F:\study\codex\Project-Limitless\.discord-f-work\Tools\DiscordV2\TaskXmlProbe\Invoke-TaskXmlProbe.ps1' -ExecuteAfterExplicitApproval
```

확인 프롬프트에는 `DIAGNOSE-ISOLATED-TASK-XML`을 입력합니다. 세 단계의 원문 XML SHA-256과 실제 SDDL SHA-256을 읽고, 실측 Settings를 동일한 격리 모델에 투영해 Enabled 앞뒤 공백과 현재·복원 후보의 지문을 대조합니다. 투영 지문의 기준은 격리 시험의 비활성 관측값입니다. 운영 승인 지문을 대체하지 않습니다.

새 실측 비교 경로의 합성 표적과 Task 미접근 컴파일 검사 PASS. 관리자 실측 대기. 실제 Settings 공백 원인 및 제품 최소 수정 확정은 보류합니다. NO_GO / MANUAL / EXECUTION_HOLD.
## Windows 격리 실측 결과 및 최소 수정안

비활성 Enabled 앞뒤에는 각각 LF와 공백 4개가 있었고, 활성화 시 Enabled가 생략되며 이웃 설정 사이에 같은 구분자 하나만 남았습니다. COM 조회 HRESULT는 모두 0이고 인스턴스는 0이었습니다. 원본 SDDL SHA-256은 세 단계에서 동일했고, 원복 후 원본 XML SHA-256도 초기값과 일치했습니다. 시험 Task는 실행 없이 삭제됐습니다.

실측 Settings 투영에서 현재 제품 지문 f14864d3…은 비활성 기준 d1e541af…과 달랐습니다. Enabled와 원래 양옆 구분자를 복원하자 d1e541af…로 일치했습니다. 이 차이는 격리 환경에서 재현됐으며 운영 활성 원문은 관측 범위 밖입니다.

제품 최소 수정안은 기존 서명 지문에 일치한 유휴 비활성 관측으로부터 Enabled 인덱스와 양쪽 이웃 이름·공백을 함께 보관하는 것입니다. 활성 COM 관측에서 Enabled가 빠졌을 때만, 이웃과 알려진 구분자가 일치하면 Enabled와 양쪽 공백을 복원합니다. 복원한 전체 XML·SDDL에 기존 검증과 지문 대조를 그대로 적용합니다. 기존 시간 제한·Worker ACE 거부 증거와 함께, 실행 인자 변조가 TASK_ACTION_BINDING으로 계속 거부됨을 신규 진단 표적에서 확인했습니다.

제품 소스 반영·빌드·서명 및 F 재실행은 이 단계에서 수행하지 않았습니다. NO_GO / MANUAL / EXECUTION_HOLD.