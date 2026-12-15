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
$downloads = 'F:/Downloads'
$workspace = Join-Path $downloads '_LIMITLESS_PhotoCraft'
$python = (Get-Command python -CommandType Application -All | Select-Object -First 1).Source -replace '\\','/'
$proxy = (Join-Path $PSScriptRoot 'photocraft_mcp.py') -replace '\\','/'

function Get-PhotoCraftConfig {
    $result = & $codex mcp get photocraft --json
    if ($LASTEXITCODE -ne 0) { throw 'PhotoCraft MCP registration could not be read.' }
    return ($result | ConvertFrom-Json)
}

function Assert-PhotoCraftConfig {
    $entry = Get-PhotoCraftConfig
    if ($entry.enabled -ne $false -or $entry.transport.command -ne $python -or
        (($entry.transport.args -join '|') -cne ($proxy))) {
        throw 'Unexpected PhotoCraft MCP registration. Review it before running a session.'
    }
}

if ($Mode -eq 'Install') {
    if (!(Test-Path -LiteralPath $cli -PathType Leaf)) { throw "PhotoCraft CLI missing: $cli" }
    if (!(Test-Path -LiteralPath $config -PathType Leaf)) { throw "Codex config missing: $config" }
    foreach ($folder in @($downloads, $workspace)) {
        $item = New-Item -ItemType Directory -Path $folder -Force
        if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw "Expected a regular directory: $folder" }
    }
    $old = [IO.File]::ReadAllBytes($config)
    $utf8 = [Text.UTF8Encoding]::new($false, $true)
    $original = $utf8.GetString($old)
    $existing = [regex]::new('(?m)^\[mcp_servers\.photocraft\][^\S\r\n]*\r?\n(?:(?!^[ \t]*\[)[^\n]*\n?)*')
    $before = $existing.Match($original)
    $block = @"
[mcp_servers.photocraft]
enabled = false
command = "$python"
args = ["$proxy"]

"@ + [Environment]::NewLine
    if ($before.Success) {
        $entry = Get-PhotoCraftConfig
        if ($entry.transport.command -eq $python) {
            Assert-PhotoCraftConfig
            Write-Output 'PhotoCraft is already registered and disabled.'
            exit 0
        }
        $oldFolder = (Join-Path $env:LOCALAPPDATA 'LIMITLESS/PhotoCraft') -replace '\\','/'
        $oldArgs = @('mcp', '--headless', '--no-gpu', '--automation-read-root', "$oldFolder/Input",
                     '--automation-write-root', "$oldFolder/Output")
        if ($entry.enabled -ne $false -or $entry.transport.command -ne $cli -or
            ($entry.transport.args -join '|') -cne ($oldArgs -join '|') -or
            ($before.Value -split '\r?\n' | Where-Object { $_ -and $_ -notmatch '^\[mcp_servers\.photocraft\]$|^(enabled|command|args)\s*=' }).Count) {
            throw 'Existing PhotoCraft settings differ from the expected initial setup.'
        }
        $updated = $original.Substring(0, $before.Index) + $block +
            $original.Substring($before.Index + $before.Length)
    } else {
        $updated = $original + [Environment]::NewLine + $block
    }
    $backup = "$config.photocraft-before-$(Get-Date -Format 'yyyyMMdd-HHmmss-fff').bak"
    [IO.File]::WriteAllBytes($backup, $old)
    [IO.File]::WriteAllText($config, $updated, $utf8)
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
foreach ($folder in @($downloads, $workspace)) {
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
