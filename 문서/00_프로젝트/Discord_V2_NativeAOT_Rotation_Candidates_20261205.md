# Discord V2 신규 TrialId NativeAOT 후보 · 2026-12-05

## 상승 관리자 격리 PASS

바울 대표 관리자 출력에서 Windows NTFS commit, activate-fault, reopen-after-interruption, acl-mismatch 4 PASS. Admin/SYSTEM·합성 Worker ACL 전용 격리 시험으로 확인했습니다. 기존 관리형 통합 표적 1 PASS와 이력 복구 시각 1 PASS를 재사용합니다. 실제 운영 COM 실행, 제품 교체, 승인 발급 및 F 시험은 미실행입니다.

## 후보 및 검증

소스 e2fa2fbcceb725698cf6cba6e555d11dd8391a3e. 기존 SDK 10.0.403과 승인된 오프라인 10.0.10 feed 사용. DeploymentAdmin 초기 복원에서 관리형 apphost 패키지가 오프라인 feed에 없어 UseAppHost=false로 조정한 뒤 NativeAOT 발행했습니다. 두 후보는 AMD64 PE32+, CLR 헤더 없음, 미서명이며 기존 빌드 입력과 후보 SHA를 재대조했습니다.

- Supervisor.exe 7913472 bytes, SHA-256 54079821ce5208c44b926459836ba4d6e1ce5d49680d75f7832fcce39be76452.
- Limitless.DeploymentAdmin.exe 3752960 bytes, SHA-256 fc73434cabf6bc0a34252558f9f95762aa3929029e0b82fd814e75e6ee926b6c.

로컬 후보 매니페스트 SHA-256 12f7219c15b36b7877c5e0634769d6d6539caeed136cdc6efe25b94ccdbba682. 일괄 서명 스크립트 SHA-256 49247faf3aab901af8c4d2426c60ceb1c8f8a9c2274e6c8e6984736fc3d50890. 스크립트 구문과 보호 어댑터 컴파일 PASS. 미서명 파일·비공개 바인딩은 Git 제외입니다.

## 별도 서명 승인 후 실행할 명령

관리자 PowerShell에서 한 번 실행한 뒤 안내에 SIGN-DISCORD-V2-ROTATION-PRODUCTS를 입력합니다. 성공 표식은 DISCORD_V2_ROTATION_PRODUCTS_SIGNED_VERIFIED입니다. 보호 매니페스트 위치는 C:\ProgramData\LimitlessDiscordV2RotationSigning20261205\ProductSigningManifest.json입니다.

~~~powershell
& 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File 'F:\study\codex\Project-Limitless\.discord-f-work\.qa\rotation-native-candidates-20261205\Signing\Invoke-RotationProductSigning.ps1'
~~~

보호 교체 진입점은 서명된 후보, 신규 Trial·신뢰·복구 입력과 전환 의도를 요구합니다. 승인된 운영용 신규 Trial 입력을 보호 저장소에 발급하는 명령 및 이를 포함한 교체·F 일괄 실행본은 아직 미완료입니다. 운영 권한·Task·Probe의 변경 및 Probe 재빌드/서명 0. 신규 후보 실제 서명·전환·발급·AI·F 0. NO_GO / MANUAL / EXECUTION_HOLD, FAKE_ONLY / NoAi / NoIpc. LOCAL_COMMITTED / REMOTE_NOT_PUSHED.
