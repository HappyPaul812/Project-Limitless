[CmdletBinding()]
param(
    [ValidateSet('Install', 'Status', 'Session', 'AppServer')]
    [string]$Mode = 'Session',
    [Parameter(ValueFromRemainingArguments)]
    [string[]]$CodexArguments
)

$ErrorActionPreference = 'Stop'
$cli = 'E:/Program Files/PhotoCraft/photocraft-cli.exe'
$codex = (Get-Command codex -CommandType Application).Source
$configDirectory = if ($env:CODEX_HOME) { $env:CODEX_HOME } else { Join-Path $env:USERPROFILE '.codex' }
$config = Join-Path $configDirectory 'config.toml'
$workspace = Join-Path $env:LOCALAPPDATA 'LIMITLESS/PhotoCraft'
$readRoot = Join-Path $workspace 'Input'
$writeRoot = Join-Path $workspace 'Output'

function Get-PhotoCraftConfig {
    $result = & $codex mcp get photocraft --json
    if ($LASTEXITCODE -ne 0) { throw 'PhotoCraft MCP registration could not be read.' }
    return ($result | ConvertFrom-Json)
}

function Assert-PhotoCraftConfig {
    $entry = Get-PhotoCraftConfig
    $expected = @('mcp', '--headless', '--no-gpu', '--automation-read-root', ($readRoot -replace '\\','/'),
                  '--automation-write-root', ($writeRoot -replace '\\','/'))
    if ($entry.enabled -ne $false -or $entry.transport.command -ne $cli -or
        (($entry.transport.args -join '|') -cne ($expected -join '|'))) {
        throw 'Unexpected PhotoCraft MCP registration. Review it before running a session.'
    }
}

if ($Mode -eq 'Install') {
    if (!(Test-Path -LiteralPath $cli -PathType Leaf)) { throw "PhotoCraft CLI missing: $cli" }
    if (!(Test-Path -LiteralPath $config -PathType Leaf)) { throw "Codex config missing: $config" }
    foreach ($folder in @($workspace, $readRoot, $writeRoot)) {
        $item = New-Item -ItemType Directory -Path $folder -Force
        if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw "Expected a regular directory: $folder" }
    }
    if (Select-String -LiteralPath $config -Pattern '^\s*\[\s*mcp_servers\s*\.\s*photocraft\s*(?:\]|\.)' -Quiet) {
        Assert-PhotoCraftConfig
        Write-Output 'PhotoCraft is already registered and disabled.'
        exit 0
    }
    $backup = "$config.photocraft-before-$(Get-Date -Format 'yyyyMMdd-HHmmss-fff').bak"
    $stream = [IO.File]::Open($config, 'Open', 'ReadWrite', 'Read')
    try {
        $old = New-Object byte[] $stream.Length
        $stream.ReadExactly($old)
        [IO.File]::WriteAllBytes($backup, $old)
        $readToml = $readRoot -replace '\\','/'
        $writeToml = $writeRoot -replace '\\','/'
        $block = @"

[mcp_servers.photocraft]
enabled = false
command = "$cli"
args = ["mcp", "--headless", "--no-gpu", "--automation-read-root", "$readToml", "--automation-write-root", "$writeToml"]

"@
        $bytes = [Text.UTF8Encoding]::new($false).GetBytes([Environment]::NewLine + $block)
        $stream.Write($bytes, 0, $bytes.Length)
    } finally {
        $stream.Dispose()
    }
    try {
        Assert-PhotoCraftConfig
    } catch {
        [IO.File]::WriteAllBytes($config, $old)
        throw
    }
    Write-Output "Config backup: $backup"
    exit 0
}

Assert-PhotoCraftConfig
if ($Mode -eq 'Status') { Get-PhotoCraftConfig | ConvertTo-Json -Depth 8; exit 0 }

if ($env:PHOTOCRAFT_CONTROL_PORT -or $env:PHOTOCRAFT_CONTROL_TOKEN -or $env:PHOTOCRAFT_CONTROL_TOKEN_FILE) {
    throw 'PhotoCraft bridge environment is set. Start from a shell without bridge variables.'
}
foreach ($folder in @($workspace, $readRoot, $writeRoot)) {
    $item = Get-Item -LiteralPath $folder
    if (!$item.PSIsContainer -or ($item.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        throw "Expected a regular directory: $folder"
    }
}

$override = 'mcp_servers.photocraft.enabled=true'
if ($Mode -eq 'AppServer') {
    & $codex -c $override app-server --listen stdio:// @CodexArguments
} else {
    & $codex -c $override @CodexArguments
}
exit $LASTEXITCODE
