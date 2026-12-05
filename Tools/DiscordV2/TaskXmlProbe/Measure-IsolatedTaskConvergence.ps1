#Requires -Version 7.5
param([switch]$ParseOnly)
$ErrorActionPreference='Stop'
if($ParseOnly){'ISOLATED_CONVERGENCE_PARSED';return}
$identity=[Security.Principal.WindowsIdentity]::GetCurrent()
try {
    if(!([Security.Principal.WindowsPrincipal]::new($identity)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)){
        throw 'HOLD_ISOLATED_ADMIN_REQUIRED'
    }
    $sid=$identity.User.Value
}finally{$identity.Dispose()}
if((Read-Host '격리 Task 생성·무해 동작 실행·삭제 승인 후 MEASURE-ISOLATED-CONVERGENCE 입력') -cne 'MEASURE-ISOLATED-CONVERGENCE'){return}
$service=New-Object -ComObject 'Schedule.Service'
$service.Connect()
$folder=$service.GetFolder('\')
foreach($duration in 0,180){
    $name='LIMITLESS-STATE-DIAG-'+[guid]::NewGuid().ToString('N')
    $definition=$service.NewTask(0)
    $definition.Principal.UserId=$sid
    $definition.Principal.LogonType=3
    $definition.Principal.RunLevel=0
    $definition.Settings.AllowDemandStart=$true
    $definition.Settings.ExecutionTimeLimit='PT3S'
    $action=$definition.Actions.Create(0)
    $action.Path='C:\Program Files\PowerShell\7\pwsh.exe'
    $action.Arguments="-NoProfile -NonInteractive -Command `"`$null='$name'; Start-Sleep -Milliseconds $duration`""
    $task=$null
    try{
        $task=$folder.RegisterTaskDefinition($name,$definition,2,$sid,$null,3,'O:BAG:SYD:P(A;;FA;;;SY)(A;;FA;;;BA)')
        $running=$task.Run($null)
        if(!$running -or [guid]$running.InstanceGuid -eq [guid]::Empty){throw 'HOLD_ISOLATED_RUN_RECEIPT'}
        $clock=[Diagnostics.Stopwatch]::StartNew()
        $task.Enabled=$false
        $disableEnd=$clock.Elapsed.TotalMilliseconds
        $samples=@(do{
            $begin=$clock.Elapsed.TotalMilliseconds
            $sample=$folder.GetTask($name)
            $enabled=$sample.Enabled
            $state=$sample.State
            $stateRead=$clock.Elapsed.TotalMilliseconds
            $instances=$sample.GetInstances(0).Count
            [ordered]@{BeginMs=$begin;StateReadMs=$stateRead;EndMs=$clock.Elapsed.TotalMilliseconds;Enabled=$enabled;State=$state;Instances=$instances}
            if(!$enabled -and $state -eq 1 -and $instances -eq 0){break}
            Start-Sleep -Milliseconds 15
        }while($clock.Elapsed.TotalMilliseconds -lt 3000))
        $remaining=@(Get-CimInstance Win32_Process -Filter "Name='pwsh.exe'" |
            Where-Object {$_.CommandLine -like "*$name*"}).Count
        [ordered]@{Fixture=$name;ActionWaitMs=$duration;DisableComMs=$disableEnd;Samples=$samples;RemainingFixtureProcesses=$remaining;
            Converged=(!$enabled -and $state -eq 1 -and $instances -eq 0 -and $remaining -eq 0)} | ConvertTo-Json -Depth 6
    }finally{
        if($task){
            $owned=$folder.GetTask($name)
            if($owned.Definition.Actions.Item(1).Arguments -cne $action.Arguments){throw 'HOLD_ISOLATED_TASK_OWNERSHIP'}
            $folder.DeleteTask($name,0)
            'ISOLATED_CONVERGENCE_TASK_REMOVED'
        }
    }
}
