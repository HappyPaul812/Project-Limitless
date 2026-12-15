# LIMITLESS PhotoCraft 실행 안내

PhotoCraft GUI와 CLI는 `E:/Program Files/PhotoCraft`의 0.24.6을 사용합니다. 공식 CLI의 headless stdio MCP 읽기 루트와 쓰기 루트는 모두 `F:/Downloads`입니다. PhotoCraft MCP는 기본 비활성입니다.

## 실행

PowerShell 7에서 저장소 루트 기준으로 실행합니다.

```powershell
pwsh -NoProfile -File ./Tools/PhotoCraft/Start-PhotoCraftCodex.ps1
pwsh -NoProfile -File ./Tools/PhotoCraft/Start-PhotoCraftCodex.ps1 -Mode Status
```

새 장비에서 처음 설정하거나 이전 Input/Output 설정을 이전할 때만 `-Mode Install`을 실행합니다. Python 3.9 이상이 PATH에 있어야 합니다. 설치는 기존 Codex 설정을 같은 폴더의 `config.toml.photocraft-before-*.bak`로 백업합니다. 기존 등록이 예상과 다르면 변경 없이 오류를 반환합니다. 자동화 클라이언트는 `-Mode AppServer`로 전용 stdio 세션을 실행할 수 있습니다.

## 작업 파일과 납품 ZIP

- `F:/Downloads`의 기존 파일을 읽을 수 있습니다. 편집본과 임시 파일은 `F:/Downloads/_LIMITLESS_PhotoCraft` 하위에 둡니다.
- PhotoCraft 저장·내보내기에는 작업 폴더 아래의 새 파일명을 명시합니다. 런처의 MCP 중계기가 기존 파일을 덮어쓰는 저장, 경로 없는 저장, 작업 폴더 밖 이미지 저장을 거부합니다. 다중 내보내기도 작업 폴더로 제한하며 PhotoCraft 자체의 덮어쓰기 방지를 사용합니다. 일반 편집 명령의 `file.*` 계열은 중계기에서 차단합니다.
- 검수 ZIP은 작업 폴더에서 만들고 검증한 뒤 `F:/Downloads` 바로 아래에 새 이름으로 옮깁니다. PowerShell의 아래 명령은 대상 파일이 이미 있으면 실패합니다.

```powershell
[IO.File]::Move(
    'F:/Downloads/_LIMITLESS_PhotoCraft/검수_20261215.zip',
    'F:/Downloads/검수_20261215.zip',
    $false
)
```

## 검증

- 일반 Codex에서 PhotoCraft 도구 미노출. 전용 세션에서 PhotoCraft 0.24.6 도구 목록 확인.
- Downloads 파일 열기와 전용 폴더 새 파일 저장 성공. Downloads 밖 읽기·쓰기, Downloads 최상위 이미지 저장, 기존 이미지 덮어쓰기 거부. 임시 검증 파일의 바이트 보존과 정리 확인.
- 정상 및 오류 종료 후 기본값 false, PhotoCraft CLI 잔존 프로세스 0 확인.
- Unity 및 main 변경 없음.

[운영 정본](https://github.com/HappyPaul812/Project-Limitless/commit/1d31db1f) · [PhotoCraft MCP 공식 문서](https://github.com/storytold/photocraft/blob/main/docs/mcp.md)
