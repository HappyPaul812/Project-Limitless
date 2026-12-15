[CmdletBinding()]
param(
    [ValidateSet('Install','Status','Session','AppServer')]
    [string]$Mode = 'Session',
    [ValidateSet('VectorCraft','PhotoCraft','Both')]
    [string]$Tool = 'VectorCraft',
    [Parameter(ValueFromRemainingArguments)]
    [string[]]$CodexArguments
)
$ErrorActionPreference = 'Stop'
$codex = (Get-Command codex -CommandType Application -All | Select-Object -First 1).Source
$python = (Get-Command python -CommandType Application -All | Select-Object -First 1).Source -replace '\\','/'
$proxy = (Join-Path $PSScriptRoot 'vectorcraft_mcp.py') -replace '\\','/'
$cli = 'E:/Program Files/VectorCraft/vectorcraft-0.25.3-windows-x64-portable/vectorcraft-cli.exe'
$configDir = if ($env:CODEX_HOME) { $env:CODEX_HOME } else { Join-Path $env:USERPROFILE '.codex' }
$config = Join-Path $configDir 'config.toml'
function Read-Entry([string]$Name) {
    $json = & $codex mcp get $Name --json
    if ($LASTEXITCODE) { throw "Cannot read MCP registration for $Name" }
    $json | ConvertFrom-Json
}
function Assert-Vector {
    $entry = Read-Entry 'vectorcraft'
    if ($entry.enabled -ne $false -or $entry.transport.command -cne $python -or
        ($entry.transport.args -join '|') -cne $proxy) {
        throw 'Unexpected VectorCraft registration. Keep it disabled and review the registration.'
    }
}
if ($Mode -eq 'Install') {
    if (!(Test-Path -LiteralPath $cli -PathType Leaf)) { throw "Missing CLI: $cli" }
    foreach ($folder in @('F:/Downloads', 'F:/Downloads/_LIMITLESS_VectorCraft')) {
        $dir = New-Item -ItemType Directory -Path $folder -Force
        if ($dir.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw "Unexpected link: $folder" }
    }
    if (Select-String -LiteralPath $config -Pattern '^\s*\[\s*mcp_servers\s*\.\s*vectorcraft\s*(?:\]|\.)' -Quiet) {
        Assert-Vector
        return
    }
    $backup = "$config.vectorcraft-before-$(Get-Date -Format 'yyyyMMdd-HHmmss-fff').bak"
    $old = [IO.File]::ReadAllBytes($config)
    [IO.File]::WriteAllBytes($backup,$old)
    $block = @"

[mcp_servers.vectorcraft]
enabled = false
command = "$python"
args = ["$proxy"]

"@
    try {
        [IO.File]::AppendAllText($config,[Environment]::NewLine+$block,[Text.UTF8Encoding]::new($false))
        Assert-Vector
    } catch {
        [IO.File]::WriteAllBytes($config,$old)
        throw
    }
    Write-Output "Config backup: $backup"
    return
}
Assert-Vector
$photo = Read-Entry 'photocraft'
if ($photo.enabled -ne $false) { throw 'PhotoCraft must remain disabled by default.' }
if ($Mode -eq 'Status') {
    @((Read-Entry 'vectorcraft'),$photo) | ConvertTo-Json -Depth 8
    return
}
$argsForSession = @('-c',"mcp_servers.vectorcraft.enabled=$(([bool]($Tool -ne 'PhotoCraft')).ToString().ToLowerInvariant())",
                    '-c',"mcp_servers.photocraft.enabled=$(([bool]($Tool -ne 'VectorCraft')).ToString().ToLowerInvariant())")
if ($Mode -eq 'AppServer') { $argsForSession += @('app-server','--listen','stdio://') }
& $codex @argsForSession @CodexArguments
exit $LASTEXITCODE
