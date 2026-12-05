#Requires -Version 7.5
param([switch]$SelfTest,[switch]$SettingsIndentTest,[switch]$CompileOnly,[switch]$MeasuredSettingsTest)
$ErrorActionPreference='Stop'
$base=Split-Path $PSScriptRoot
$legacy=Join-Path $base 'RecoverySource20261128/DV2ExistingTask20261128'
$sourcePins=@{
    '../RecoverySource20261128/DV2ExistingTask20261128/Inspection/ReadbackAdapter.cs'='2EAA87D8C3900793913D9485750B275380C5B3746DB7325119344243E1C07234'
    '../NativeBatch/Supervisor/TaskPolicy.cs'='7F5609DAE1570B91855D99FF4CC23F2ED36643267F48C251F2422F0A3EF3553E'
    'TaskXmlProbe.cs'='F9DE115229AB14C5F76980B5FF9AD3853ED08AB3ADC67DE91A3A1BEA3A8BCBE4'
    'TaskFingerprintComponents.cs'='4F75E1C3E117D18C40178335D71231F296726134743D0A31B24D4F222CED9246'
    '../TrialRenewal/TrialRenewalPolicy.ps1'='A2DEB8D60733D753A44CC8AEC7AF68BEDC6107DD22645F037226D3079CE558C2'
    '../RecoverySource20261128/DV2ExistingTask20261128/FRetry/Renewal/ExistingTaskRecoverySignature.ps1'='78F20D1AA736DB595B260965C4147E725FADD239CBC16A7AB5787069F48DFF47'
}
foreach($name in $sourcePins.Keys){
    if((Get-FileHash -LiteralPath (Join-Path $PSScriptRoot $name)).Hash -cne $sourcePins[$name]){
        throw 'HOLD_TASK_COMPONENT_SOURCE_PIN'
    }
}
$sources=@(
    (Get-Content -LiteralPath (Join-Path $legacy 'Inspection/ReadbackAdapter.cs') -Raw),
    (Get-Content -LiteralPath (Join-Path $base 'NativeBatch/Supervisor/TaskPolicy.cs') -Raw),
    (Get-Content -LiteralPath (Join-Path $PSScriptRoot 'TaskXmlProbe.cs') -Raw),
    (Get-Content -LiteralPath (Join-Path $PSScriptRoot 'TaskFingerprintComponents.cs') -Raw)
)
# Hook only the hash input of the pinned product source in this diagnostic assembly.
$target='return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical))).ToLowerInvariant();'
if([regex]::Matches($sources[1],[regex]::Escape($target)).Count -ne 1){throw 'HOLD_TASK_COMPONENT_CAPTURE_SITE'}
$sources[1]=$sources[1].Replace($target,"TaskFingerprintComponents.CaptureCanonical(canonical);`n        $target")
$usingPattern='(?m)^(?:global )?using ([A-Za-z][A-Za-z0-9.]*);\r?$'
$names=[Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
$classes=foreach($source in $sources){
    foreach($match in [regex]::Matches($source,$usingPattern)){$null=$names.Add($match.Groups[1].Value)}
    [regex]::Replace($source,$usingPattern,'')
}
$headers=foreach($name in $names){"using $name;"}
Add-Type -TypeDefinition ((@($headers)+@($classes)) -join "`n") -CompilerOptions '/nullable:enable'
if($CompileOnly){return}
if($MeasuredSettingsTest){
    [TaskFingerprintComponents]::MeasuredSettingsSelfTest() | ConvertTo-Json -Depth 10 -Compress
    return
}
if($SettingsIndentTest){
    [TaskFingerprintComponents]::SettingsIndentSelfTest() | ConvertTo-Json -Depth 6 -Compress
    return
}
if($SelfTest){
    [TaskFingerprintComponents]::SelfTest() | ConvertTo-Json -Depth 6 -Compress
    return
}
$actor=[Security.Principal.WindowsIdentity]::GetCurrent()
try {
    if(!([Security.Principal.WindowsPrincipal]::new($actor)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)){
        throw 'HOLD_TASK_XML_ADMIN_TOKEN'
    }
}finally{$actor.Dispose()}
. (Join-Path $base 'TrialRenewal/TrialRenewalPolicy.ps1')
. (Join-Path $legacy 'FRetry/Renewal/ExistingTaskRecoverySignature.ps1')

$taskPath='\LIMITLESS-V2-FAKE-ONLY'
$codeRoot='C:\ProgramData\Limitless\DiscordV2\Code'
$evidenceRoot='C:\ProgramData\Limitless\DiscordV2\Evidence'
$trialRaw=[IO.File]::ReadAllBytes((Join-Path $codeRoot 'TrialContract.json'))
$trial=Read-TrialRenewalJson $trialRaw
$id=$trial.TrialId
if($id -cnotmatch '^(?!0{32}$)[a-f0-9]{32}$' -or $trial.Scope.TaskPath -cne $taskPath -or
    $trial.Scope.CodeRoot -cne $codeRoot -or $trial.Scope.EvidenceRoot -cne $evidenceRoot){
    throw 'HOLD_TASK_COMPONENT_DIAG_SCOPE'
}
$recoveryRaw=[IO.File]::ReadAllBytes((Join-Path $codeRoot "$id.ExistingTaskRecovery.v2.json"))
$recoverySig=[IO.File]::ReadAllBytes((Join-Path $codeRoot "$id.ExistingTaskRecovery.v2.sig"))
$recovery=Read-TrialRenewalJson $recoveryRaw
$cert=Get-Item -LiteralPath 'Cert:\LocalMachine\Root\437423567AD4B703578F231E34A06592B38DB4EB'
try{
    if((Get-TrialRenewalSha $cert.RawData) -cne '7dba5310d6ded0035595e5e7ab8b8b73422f2925b49c633426995c322940672c'){
        throw 'HOLD_TASK_COMPONENT_SIGNER'
    }
    $key=[Security.Cryptography.X509Certificates.RSACertificateExtensions]::GetRSAPublicKey($cert)
    try{
        if(!$key){throw 'HOLD_TASK_COMPONENT_KEY'}
        # Expired history is verified at its recorded issuance time for diagnosis, never for admission.
        $issued=Read-TrialRenewalUtc $recovery.IssuedUtc
        if($issued -gt [DateTimeOffset]::UtcNow){throw 'HOLD_TASK_COMPONENT_FUTURE'}
        $null=Assert-ExistingTaskRecoverySignature $recoveryRaw $recoverySig $key (
            '2a6d0a7d31e7642df209b6cbe12fa628500663f540eb6bd557cac2aca2d31f7c') $recovery $issued
    }finally{if($key){$key.Dispose()}}
}finally{$cert.Dispose()}
if($recovery.TrialId -cne $id -or $recovery.PriorTrialId -cne 'deef7539de5b4efcb30e062f9b734342' -or
    $recovery.NextTrialSha256 -cne (Get-TrialRenewalSha $trialRaw) -or
    $recovery.NextSupervisorSha256 -cne $trial.SupervisorSha256 -or $recovery.ProbeSha256 -cne $trial.ProbeSha256 -or
    $recovery.WorkerSid -cne $trial.Scope.WorkerSid -or $recovery.TaskPath -cne $taskPath -or
    $recovery.CodeRoot -cne $codeRoot -or $recovery.EvidenceRoot -cne $evidenceRoot){
    throw 'HOLD_TASK_COMPONENT_RECOVERY_BINDING'
}
$scheduler=New-Object -ComObject Schedule.Service
$scheduler.Connect()
$task=$scheduler.GetFolder('\').GetTask($taskPath.Substring(1))
$snapshot=[TaskXmlProbe]::Read($task)
$codes=[ordered]@{}
foreach($field in 'QueryInterface','XmlResult','EnabledResult','StateResult','SddlResult','InstancesResult','CountResult'){
    $codes[$field]='0x{0:X8}' -f $snapshot.$field
    if($snapshot.$field -lt 0){throw "HOLD_TASK_COMPONENT_READ $field $($codes[$field])"}
}
$result=[TaskFingerprintComponents]::FromDisabled($snapshot,$recovery.PriorTrialId,$recovery.PriorTrialSha256,
    $recovery.WorkerSid,$taskPath,$codeRoot,$evidenceRoot,$recovery.TaskFingerprintSha256)
[ordered]@{Enabled=$snapshot.Enabled;State=$snapshot.State;Instances=$snapshot.InstanceCount;
    HResult=$codes;Diagnostics=$result} | ConvertTo-Json -Depth 7
'TASK_COMPONENTS_READ_ONLY_NO_TASK_CHANGE'
