#Requires -Version 7.5
param(
    [DateTimeOffset]$StartUtc=[DateTimeOffset]::Parse('2026-12-05T04:07:30Z'),
    [DateTimeOffset]$EndUtc=[DateTimeOffset]::Parse('2026-12-05T04:09:30Z'),
    [switch]$CheckConsumptionOnly
)
$ErrorActionPreference='Stop'
$root='C:\ProgramData\Limitless\DiscordV2'
$contractPath=Join-Path $root 'Code/TrialContract.json'
$trial=Get-Content -Raw -LiteralPath $contractPath | ConvertFrom-Json
if($trial.TrialId -cnotmatch '^[a-f0-9]{32}$' -or !$trial.Scope.TaskPath){throw 'HOLD_TIMELINE_TRIAL_BINDING'}
$start=$StartUtc
$end=$EndUtc
$evidence=Join-Path $root 'Evidence'
$instance=$null
$files=foreach($suffix in '.admin.start-intent','.admin.instance','.created-once','.generation','.exclusivity','.final'){
    $path=Join-Path $evidence ($trial.TrialId+$suffix)
    $item=Get-Item -LiteralPath $path -ErrorAction SilentlyContinue
    if($item -and $suffix -eq '.admin.instance'){
        $receipt=Get-Content -LiteralPath $path -Raw | ConvertFrom-Json
        if($receipt.TrialId -eq $trial.TrialId){$instance=[guid]$receipt.Instance}
    }
    [ordered]@{Name=$suffix;Present=($null -ne $item);WriteUtc=$item.LastWriteTimeUtc}
}
$consumption=try{
    $lease=Get-Item -LiteralPath (Join-Path $evidence '.supervisor-once') -ErrorAction Stop
    $contractSha=(Get-FileHash -LiteralPath $contractPath).Hash.ToLowerInvariant()
    $expected=[Text.Encoding]::UTF8.GetBytes($trial.TrialId+"`n"+$contractSha+"`n")
    $expectedSha=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($expected))
    $classification=if($lease.Length -ne $expected.Length){'UNEXPECTED_LENGTH'}
        elseif((Get-FileHash -LiteralPath $lease.FullName).Hash -ceq $expectedSha){'CURRENT_TRIAL_MATCH'}
        else{'DIFFERENT_CONTENT'}
    [ordered]@{Status=$classification;WriteUtc=$lease.LastWriteTimeUtc}
}catch [Management.Automation.ItemNotFoundException]{
    [ordered]@{Status='ABSENT';WriteUtc=$null}
}
if($CheckConsumptionOnly){
    [ordered]@{TrialId=$trial.TrialId;ReceiptInstance=$instance;Evidence=@($files);WorkerConsumption=$consumption} |
        ConvertTo-Json -Depth 5
    return
}
$log='Microsoft-Windows-TaskScheduler/Operational'
$channel=Get-WinEvent -ListLog $log
$events=@(try{
    Get-WinEvent -FilterHashtable @{LogName=$log;StartTime=$start.LocalDateTime;EndTime=$end.LocalDateTime}
}catch{
    if($_.FullyQualifiedErrorId -notlike 'NoMatchingEventsFound*'){throw}
})
$timeline=@(foreach($event in ($events | Sort-Object TimeCreated,RecordId)){
    $data=[ordered]@{}
    foreach($field in ([xml]$event.ToXml()).Event.EventData.Data){
        if($field.Name){$data[[string]$field.Name]=[string]$field.'#text'}
    }
    $sameInstance=$false
    foreach($key in 'InstanceId','TaskInstanceId','InstanceGuid'){
        $id=[guid]::Empty
        if($instance -and [guid]::TryParse($data[$key],[ref]$id) -and $id -eq $instance){$sameInstance=$true}
    }
    if($data['TaskName'] -ine $trial.Scope.TaskPath -and !$sameInstance){continue}
    $safe=[ordered]@{}
    foreach($key in 'TaskName','InstanceId','TaskInstanceId','InstanceGuid','ActionName','ResultCode','ErrorCode','ProcessId','EnginePID'){
        if($data.Contains($key)){$safe[$key]=$data[$key]}
    }
    [ordered]@{Utc=$event.TimeCreated.ToUniversalTime();Id=$event.Id;RecordId=$event.RecordId;ReceiptGuidMatch=$sameInstance;Data=$safe}
})
[ordered]@{TrialId=$trial.TrialId;TaskPath=$trial.Scope.TaskPath;ReceiptInstance=$instance;
    ChannelEnabled=$channel.IsEnabled;WindowStartUtc=$start;WindowEndUtc=$end;
    Evidence=@($files);WorkerConsumption=$consumption;Timeline=$timeline} | ConvertTo-Json -Depth 6
