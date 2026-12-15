# LIMITLESS VectorCraft 초기 환경 설정

기획 [운영 정본 9e68f76b](https://github.com/HappyPaul812/Project-Limitless/commit/9e68f76b) 및 [인계 7883c7b0](https://github.com/HappyPaul812/Project-Limitless/commit/7883c7b0) 기준.

- 실행 파일 `E:/Program Files/VectorCraft/vectorcraft-0.25.3-windows-x64-portable/vectorcraft.exe`, CLI는 같은 폴더 `vectorcraft-cli.exe`. GUI 제품 버전과 CLI 출력 모두 0.25.3. PhotoCraft는 기존 `E:/Program Files/PhotoCraft`의 0.24.6과 기존 실행기를 유지합니다.
- 기존 Codex 설정을 같은 디렉터리의 `config.toml.vectorcraft-before-*.bak`에 백업하고 VectorCraft만 추가했습니다. 기존 설정의 바이트가 백업과 일치합니다. 평소 두 서버 모두 `enabled = false`입니다.
- 공식 CLI는 headless safe mode에서 읽기·쓰기 루트를 `F:/Downloads`로 제한합니다. 중계기는 `F:/Downloads/_LIMITLESS_VectorCraft` 아래에 명시한 새 SVG·PNG·.vectorcraft 파일만 저장합니다. 기존 파일 교체, 경로 없는 저장과 범위 밖 쓰기를 거부합니다. 일반 파일 명령과 임의 명령 실행은 제한된 세션에서 제공하지 않습니다.
- 최종 검수 ZIP은 전용 폴더에서 검증한 뒤 `[IO.File]::Move($staged, $destination, $false)`로 `F:/Downloads`에 새 이름으로 옮깁니다.

## 사용

PowerShell 7과 PATH의 Python 3.9 이상이 필요합니다. 저장소 루트에서 실행합니다.

```powershell
pwsh -NoProfile -File ./Tools/PhotoCraft/Start-GraphicsCraftCodex.ps1 -Tool VectorCraft
pwsh -NoProfile -File ./Tools/PhotoCraft/Start-GraphicsCraftCodex.ps1 -Tool PhotoCraft
pwsh -NoProfile -File ./Tools/PhotoCraft/Start-GraphicsCraftCodex.ps1 -Tool Both
pwsh -NoProfile -File ./Tools/PhotoCraft/Start-GraphicsCraftCodex.ps1 -Mode Status
```

VectorCraft 단독이 기본입니다. 두 도구를 한 작업에서 함께 쓰는 경우 `-Tool Both`를 지정합니다. 시동 인자에서만 활성화하므로 설정 파일을 수동 편집할 필요가 없습니다. 새 환경에서만 `-Mode Install`, stdio 자동화 클라이언트에서만 `-Mode AppServer`를 사용합니다.

## 시험

- 32×32 임시 검증 도형으로 SVG 저장·파싱, PNG 알파 0~255, .vectorcraft 저장·재열기·문서 검사 성공.
- Downloads 밖 읽기·쓰기, 기존 SVG 덮어쓰기, 경로 없는 저장 거부. 원본 바이트 일치 및 시험 파일 정리 확인.
- 일반/전용 Codex 세션 도구 분리 및 종료 후 기본 비활성 확인. 신규 게임 미술·Unity·main 변경 없음.

[VectorCraft 공식 릴리스](https://github.com/storytold/vectorcraft/releases/tag/v0.25.3)
