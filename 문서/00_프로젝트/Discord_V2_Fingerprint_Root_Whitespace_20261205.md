# Discord V2 지문 불일치와 XML 루트 공백 · 2026-12-05

근거 912c0984, 이전 진단 d2b8e81e, 대표 관리자 읽기 출력. 운영 Task 비활성 상태 1, 인스턴스 0, COM 원시 조회 HRESULT 모두 0. 운영 비활성 지문은 서명 값 38808125…와 일치합니다.

관리자 출력의 합성 Enabled 생략은 서명 지문과 불일치했습니다. 비활성 기준과 비교해 SDDL SHA-256 및 RegistrationInfo·Principals·Settings·Triggers·Actions의 개별 SHA-256, Settings 순서가 모두 같고 전체 XML SHA-256만 달랐습니다. 실제 F 활성 상태 값은 여전히 미관측입니다.

이전 합성 진단에서 XElement.Parse가 들여쓰기 공백을 제거합니다. 제품은 XmlReader로 XDocument.Load를 호출하며 동일 입력의 루트 텍스트 공백을 보존하는 것을 확인했습니다. 신규 표적에서 루트 들여쓰기 공백 6개를 넣은 기준에 대해 기존 합성 파서는 같은 섹션·SDDL과 다른 전체 XML 지문을 재현했습니다. 제품과 같은 파서로 Enabled만 제거하고 제품 복원을 적용하면 서명 지문이 다시 일치합니다. 이 실험은 기존 진단의 합성 불일치가 실제 활성 변환의 증거로 쓰일 수 없음을 보여줍니다. 운영 F의 원인은 UNKNOWN입니다.

## 관리자 읽기 전용 분리

~~~powershell
& 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File 'F:\study\codex\Project-Limitless\.discord-f-work\Tools\DiscordV2\TaskXmlProbe\Read-TaskFingerprintComponents.ps1'
~~~

이제 현재 비활성 기준의 루트 들여쓰기 노드 수, 루트 들여쓰기만 비교용으로 제거한 해시, 제품 파서를 사용한 Enabled 생략 가설을 같이 출력합니다. 실제 Task는 비활성으로 읽기만 합니다. 진단 시험 PASS. 제품 지문 비교는 변경하지 않았으며 운영 변경·F 재실행·신규 승인·제품 빌드·서명 없음. NO_GO / MANUAL / EXECUTION_HOLD.
