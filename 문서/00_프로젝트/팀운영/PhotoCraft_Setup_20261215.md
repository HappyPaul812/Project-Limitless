# LIMITLESS PhotoCraft 초기 설정

기획 [운영 정본 1d31db1f](https://github.com/HappyPaul812/Project-Limitless/commit/1d31db1f) 및 [최신 인계 9161cf67](https://github.com/HappyPaul812/Project-Limitless/commit/9161cf67) 기준으로 초기 설정과 연결 시험을 완료했습니다.

- GUI `E:/Program Files/PhotoCraft/photocraft.exe` 0.24.6 (파일 제품 버전).
- 공식 CLI `E:/Program Files/PhotoCraft/photocraft-cli.exe` 0.24.6 (빌드 `3d66f4ef4`).
- MCP는 headless CPU stdio로 실행합니다. 이미지 읽기 루트는 `%LOCALAPPDATA%/LIMITLESS/PhotoCraft/Input`, 쓰기 루트는 `%LOCALAPPDATA%/LIMITLESS/PhotoCraft/Output`입니다. Input에는 작업 복사본을 두고 Output에서 결과를 수거합니다.
- 사용자 Codex 설정에 PhotoCraft 항목을 추가했습니다. 기본은 `enabled = false`입니다. 설치 전 설정의 전체 바이트가 백업과 일치하고 기존 MCP 설정이 보존됐습니다. 백업은 같은 폴더의 `config.toml.photocraft-before-*.bak`입니다.

## 실행

PowerShell 7에서 저장소 루트 기준 명령입니다.

```powershell
pwsh -NoProfile -File ./Tools/PhotoCraft/Start-PhotoCraftCodex.ps1
pwsh -NoProfile -File ./Tools/PhotoCraft/Start-PhotoCraftCodex.ps1 -Mode Status
```

첫 명령은 PhotoCraft만 실행 인수로 활성화한 새 Codex CLI 세션을 엽니다. 종료하면 평상시의 비활성 설정이 계속 적용됩니다. 현재 Codex 대화에서 자동화할 때는 같은 스크립트의 `-Mode AppServer`를 stdio 클라이언트와 함께 실행할 수 있습니다. PhotoCraft 도구는 새 전용 세션에서 제공됩니다. 새 장비에서 최초 한 번은 `-Mode Install`을 실행합니다. 기존 등록이 예상과 다르면 스크립트가 설정을 보존하고 오류를 반환합니다.

## 확인 결과

- 일반 Codex app-server에서 PhotoCraft의 연결 정보와 도구 미노출. 전용 스크립트 경유 app-server에서 서버 0.24.6 및 도구 20개 확인.
- 임시 1픽셀 기술 검증 파일로 Input 읽기와 Output 쓰기 성공. 폴더 밖 읽기와 Input 쓰기는 거부. 시험 파일 정리 완료.
- 정상 종료와 의도적으로 잘못된 CLI 명령 실행 후 기본값 false 및 PhotoCraft CLI 잔존 프로세스 0 확인.
- 프로젝트 아트 제작·편집 파일럿, Unity, main 변경 없음.

[PhotoCraft MCP 공식 문서](https://github.com/storytold/photocraft/blob/main/docs/mcp.md) · [Codex MCP 공식 문서](https://developers.openai.com/codex/mcp)
