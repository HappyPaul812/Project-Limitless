#Requires -Version 7.5
[CmdletBinding()]
param([switch]$ParseOnly,[switch]$RunArgument)
$ErrorActionPreference='Stop'
if($ParseOnly){return}
$identity=[Security.Principal.WindowsIdentity]::GetCurrent()
try {
    if(!([Security.Principal.WindowsPrincipal]::new($identity)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)){
        throw 'HOLD_ISOLATED_ADMIN_REQUIRED'
    }
    $sid=$identity.User.Value
}finally{$identity.Dispose()}
$phrase=if($RunArgument){'MEASURE-B2-RUN-ARGUMENT'}else{'MEASURE-B2-ATTRIBUTION'}
if((Read-Host "무해 격리 Task 1개와 단기 Scheduler ETW 수집 승인 후 $phrase 입력") -cne $phrase){
    throw 'HOLD_ISOLATED_APPROVAL'
}

Add-Type -TypeDefinition @'
using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.Win32.SafeHandles;
public static class B2FixtureProcess {
    [DllImport("kernel32.dll", SetLastError=true)]
    static extern bool GetProcessTimes(SafeProcessHandle h, out long created, out long exited, out long kernel, out long user);
    [DllImport("advapi32.dll", SetLastError=true)]
    static extern bool OpenProcessToken(SafeProcessHandle h, uint access, out SafeAccessTokenHandle token);
    [DllImport("advapi32.dll", SetLastError=true)]
    static extern bool GetTokenInformation(SafeAccessTokenHandle token, int kind, byte[] buffer, int size, out int used);
    public static object Read(SafeProcessHandle process) {
        if(!GetProcessTimes(process,out long created,out _,out _,out _))
            throw new Win32Exception(Marshal.GetLastWin32Error());
        if(!OpenProcessToken(process,8,out var token))
            throw new Win32Exception(Marshal.GetLastWin32Error());
        using(token)
        using(var identity=new WindowsIdentity(token.DangerousGetHandle())) {
            var statistics=new byte[56];
            if(!GetTokenInformation(token,10,statistics,statistics.Length,out int used) || used!=statistics.Length)
                throw new Win32Exception(Marshal.GetLastWin32Error());
            return new { CreatedFileTime=created, Sid=identity.User.Value, AuthenticationId=BitConverter.ToUInt64(statistics,8) };
        }
    }
}
'@

$suffix=[guid]::NewGuid().ToString('N')
$name="LIMITLESS-B2-ATTR-$suffix"
$taskPath="\$name"
$trace=Join-Path $env:TEMP "$name.etl"
$provider='Microsoft-Windows-TaskScheduler'
$service=New-Object -ComObject 'Schedule.Service'
$service.Connect()
$folder=$service.GetFolder('\')
$definition=$service.NewTask(0)
$definition.Principal.UserId=$sid
$definition.Principal.LogonType=3
$definition.Principal.RunLevel=0
$definition.Settings.AllowDemandStart=$true
$definition.Settings.ExecutionTimeLimit='PT20S'
$action=$definition.Actions.Create(0)
$action.Path='C:\Program Files\PowerShell\7\pwsh.exe'
if(!(Test-Path -LiteralPath $action.Path -PathType Leaf)){throw 'HOLD_FIXTURE_PWSH'}
$marker=if($RunArgument){'$'+'(Arg0)'}else{$name}
$nonce=if($RunArgument){[Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))}
$action.Arguments="-NoProfile -NonInteractive -Command `"`$null='$name'; `$null='$marker'; Start-Sleep -Seconds 12`""
$expectedArgs=[string]$action.Arguments
$task=$null
$process=$null
$traceStarted=$false
try {
    & logman start $name -ets -p $provider '0x8000000000000000' 5 -o $trace -f bincirc -max 16 | Out-Null
    if($LASTEXITCODE -ne 0){throw 'HOLD_ISOLATED_ETW_START'}
    $traceStarted=$true
    $task=$folder.RegisterTaskDefinition($name,$definition,2,$sid,$null,3,'O:BAG:SYD:P(A;;FA;;;SY)(A;;FA;;;BA)')
    $start=[DateTimeOffset]::UtcNow
    $run=if($RunArgument){$task.Run([string]$nonce)}else{$task.Run($null)}
    if(!$run -or $run.Path -cne $taskPath -or [guid]$run.InstanceGuid -eq [guid]::Empty){throw 'HOLD_ISOLATED_INSTANCE'}
    $guid=[guid]$run.InstanceGuid
    $watch=[Diagnostics.Stopwatch]::StartNew()
    do {
        $hits=@(Get-CimInstance Win32_Process -Filter "Name='pwsh.exe'" | Where-Object CommandLine -like "*$name*")
        if($hits.Count -gt 1){throw 'HOLD_ISOLATED_MULTIPLE_PROCESSES'}
        if($hits.Count -eq 1){break}
        Start-Sleep -Milliseconds 50
    } while($watch.Elapsed.TotalSeconds -lt 5)
    if($hits.Count -ne 1){throw 'HOLD_ISOLATED_PROCESS_MISSING'}
    $actionPid=[int]$hits[0].ProcessId
    $process=[Diagnostics.Process]::GetProcessById($actionPid)
    $handle=$process.SafeHandle
    $observed=[B2FixtureProcess]::Read($handle)
    $affirm=@(Get-CimInstance Win32_Process -Filter "ProcessId=$actionPid")
    if($process.HasExited -or $affirm.Count -ne 1 -or $affirm[0].CommandLine -cne $hits[0].CommandLine -or
        $observed.Sid -cne $sid -or !$observed.AuthenticationId -or
        $observed.CreatedFileTime -lt $start.UtcDateTime.ToFileTimeUtc()){
        throw 'HOLD_ISOLATED_PROCESS_REUSED'
    }
    $nonceVisible=$RunArgument -and $affirm[0].CommandLine.Contains($nonce,[StringComparison]::Ordinal)
    if(!$process.WaitForExit(16000)){throw 'HOLD_ISOLATED_PROCESS_DRAIN'}
    Start-Sleep -Milliseconds 300
    & logman stop $name -ets | Out-Null
    if($LASTEXITCODE -ne 0){throw 'HOLD_ISOLATED_ETW_STOP'}
    $traceStarted=$false
    $events=@(Get-WinEvent -Path $trace -Oldest | Where-Object {$_.ProviderName -eq $provider -and $_.Id -in 129,200,201,202} | ForEach-Object {
        $xml=[xml]$_.ToXml()
        $fields=@{}
        foreach($field in $xml.Event.EventData.Data){if($field.Name){$fields[[string]$field.Name]=[string]$field.'#text'}}
        if($fields.TaskName -ieq $taskPath){
            [pscustomobject]@{Id=$_.Id;Version=$_.Version;Activity=[string]$_.ActivityId;Related=[string]$_.RelatedActivityId;
                Instance=$fields.TaskInstanceId;ProcessId=$fields.ProcessID;EnginePid=$fields.EnginePID}
        }
    })
    $launch=@($events | Where-Object {$_.Id -eq 129})
    $started=@($events | Where-Object {$_.Id -eq 200 -and ($_.Instance -as [guid]) -eq $guid})
    $sharedActivity=$false
    if($launch.Count -eq 1 -and $started.Count -eq 1){
        $a=$launch[0].Activity -as [guid]
        $b=$started[0].Activity -as [guid]
        $ar=$launch[0].Related -as [guid]
        $br=$started[0].Related -as [guid]
        $sharedActivity=($a -and $a -ne [guid]::Empty -and ($a -eq $b -or $a -eq $br)) -or
            ($b -and $b -ne [guid]::Empty -and $b -eq $ar)
    }
    $candidate=[bool]($sharedActivity -and $launch[0].ProcessId -eq [string]$actionPid)
    [ordered]@{Fixture=$name;Token='INTERACTIVE_FIXTURE';ReceiptInstance=$guid;ActionPid=$actionPid;
        CreatedFileTime=$observed.CreatedFileTime;AuthenticationId=$observed.AuthenticationId;SidMatch=$true;
        Events=$events;RunArgumentTest=[bool]$RunArgument;NonceVisibleInCommandLine=$nonceVisible;
        CandidateLink=$candidate} | ConvertTo-Json -Depth 6
}finally{
    try{
        if($task){
            $owned=$folder.GetTask($name)
            if($owned.Definition.Actions.Count -ne 1 -or $owned.Definition.Actions.Item(1).Arguments -cne $expectedArgs){
                throw 'HOLD_ISOLATED_TASK_OWNERSHIP'
            }
            if($owned.GetInstances(0).Count -gt 0){$owned.Stop(0)}
            $folder.DeleteTask($name,0)
        }
    }finally{
        if($process){$process.Dispose()}
        if($traceStarted){& logman stop $name -ets | Out-Null}
        if(Test-Path -LiteralPath $trace){Remove-Item -LiteralPath $trace}
    }
}
