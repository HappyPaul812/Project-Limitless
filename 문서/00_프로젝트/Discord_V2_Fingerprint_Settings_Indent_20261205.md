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