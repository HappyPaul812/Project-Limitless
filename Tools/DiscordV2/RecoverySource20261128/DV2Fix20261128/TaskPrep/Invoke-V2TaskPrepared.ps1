#Requires -Version 7.0
[CmdletBinding()]
param([ValidateSet('Inspect','Register','Run')][string]$Mode='Inspect',[switch]$RegisterWithTemporaryWorkerActivation,[switch]$UseExistingTaskRecovery,[switch]$PreventionTrial)
$ErrorActionPreference='Stop'
Import-Module -Name (Join-Path $env:windir 'System32/WindowsPowerShell/v1.0/Modules/Microsoft.PowerShell.LocalAccounts/1.0.0.0/Microsoft.PowerShell.LocalAccounts.psd1') -ErrorAction Stop
$root='C:\ProgramData\Limitless\DiscordV2'
$code=Join-Path $root 'Code'
$evidence=Join-Path $root 'Evidence'
$control=Join-Path $root 'Control'
$tool=Join-Path $control 'DeploymentTool/Limitless.DeploymentAdmin.exe'
$supervisor=Join-Path $code 'Supervisor.exe'
$trialPath=Join-Path $code 'TrialContract.json'
$actor=[Security.Principal.WindowsIdentity]::GetCurrent()
try {
    $approved=[Security.Principal.NTAccount]::new([Environment]::MachineName,'windows').Translate([Security.Principal.SecurityIdentifier])
    if (!$actor.User.Equals($approved) -or !([Security.Principal.WindowsPrincipal]::new($actor)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {throw 'HOLD_ADMIN_TOKEN'}
} finally {$actor.Dispose()}
$bindingReader='F:\study\codex\Project-Limitless\Temp\DV2Fix20261128\TaskPrep\Read-TaskWorkerBinding.ps1'
if((Get-FileHash -LiteralPath $bindingReader).Hash -cne 'DECB4BFF132174D1F956F69BCE59BF0031EC0959CCCD560BF8EA2BCEB0F0B23C'){throw 'HOLD_BINDING_READER_PIN'}
$bound=@(& $bindingReader)
if ($bound[0] -cne 'PRODUCT_NATIVE_BINDING_LOCAL_VALUES_VERIFIED_ORIGINAL_RECEIPT_UNVERIFIED') {throw 'HOLD_BINDING'}
$binding=$bound[-1] | ConvertFrom-Json
$expiry=[DateTimeOffset]::MinValue
$trustUntil=[DateTimeOffset]::MinValue
$trialRaw=[IO.File]::ReadAllBytes($trialPath)
$trial=[Text.Encoding]::UTF8.GetString($trialRaw) | ConvertFrom-Json
$sha=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($trialRaw)).ToLowerInvariant()
if (!$trial.Approved -or $trial.TrialId -cnotmatch '^[0-9a-f]{32}$' -or $trial.Scope.WorkerSid -cne $binding.Worker -or
    $trial.Scope.TaskPath -cne $binding.TaskPath -or $trial.Scope.CodeRoot -cne $code -or $trial.Scope.EvidenceRoot -cne $evidence -or
    $trial.Scope.Mode -cne 'FAKE_ONLY' -or !$trial.Scope.NoAi -or !$trial.Scope.NoIpc -or $trial.Scope.JobSeconds -ne 90 -or
    $trial.Scope.SupervisorCount -ne 1 -or $trial.Scope.ProbeCount -ne 1) {throw 'HOLD_FAKE_ONLY_TRIAL_SCOPE'}
$trustFile=Join-Path $code ($trial.TrialId+'.fake-only-trust.json')
$trustRaw=[IO.File]::ReadAllBytes($trustFile)
if ([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($trustRaw)).ToLowerInvariant() -cne $trial.FakeOnlyIsolation.TrustEvidenceSha256) {throw 'HOLD_TRUST_HASH'}
$trust=[Text.Encoding]::UTF8.GetString($trustRaw) | ConvertFrom-Json
$basisRaw=[IO.File]::ReadAllBytes((Join-Path $code ($trial.TrialId+'.fake-only-trust-basis.txt')))
if([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($basisRaw)).ToLowerInvariant() -cne $trust.BasisSha256){throw 'HOLD_TRUST_BASIS_HASH'}
$prevention=[Text.Encoding]::UTF8.GetString($basisRaw).StartsWith(
    "DISCORD_V2_FAKE_ONLY_PREVENTION_V1`nFOREIGN_HANDLE_COVERAGE_UNKNOWN`nABNORMAL_IMMEDIATE_CLEANUP_NOT_GUARANTEED`n",[StringComparison]::Ordinal)
$batchEvidence=[Text.Encoding]::UTF8.GetString($basisRaw).StartsWith(
    "DISCORD_V2_FAKE_ONLY_PREVENTION_B2`nFOREIGN_HANDLE_COVERAGE_UNKNOWN`nABNORMAL_IMMEDIATE_CLEANUP_NOT_GUARANTEED`nTRANSIENT_BATCH_POLICY_CHANGE_UNDETECTED`n",[StringComparison]::Ordinal)
if($batchEvidence -and $Mode -ne 'Inspect'){throw 'B2_RUNTIME_PATH_NOT_READY'}
if($Mode -eq 'Run' -and ([bool]$PreventionTrial -ne $prevention -or ($prevention -and !$UseExistingTaskRecovery))){
    throw 'HOLD_PREVENTION_TRIAL_SELECTION'
}
$expectedFinal=if($prevention){"TOKEN_PROBE_PREVENTION_V1_COMPLETE`n"}else{"TOKEN_PROBE_ONLY_COMPLETE`n"}
$expiry=[DateTimeOffset]$trial.ExpiresUtc
$observed=[DateTimeOffset]$trust.ObservedUtc
$trustUntil=[DateTimeOffset]$trust.ExpiresUtc
if ($observed.AddMinutes(15) -lt $trustUntil) {$trustUntil=$observed.AddMinutes(15)}
$workerSid=[Security.Principal.SecurityIdentifier]::new($binding.Worker)
$worker=Get-LocalUser -SID $workerSid
$service=New-Object -ComObject Schedule.Service
$service.Connect()
if ($binding.TaskPath -cnotmatch '^\\[^\\]+$') {throw 'HOLD_ROOT_TASK_NAME'}
$folder=$service.GetFolder('\')
$task=$null
try {$task=$folder.GetTask($binding.TaskPath.Substring(1))}
catch {
    $missing=$false
    for($e=$_.Exception;$e;$e=$e.InnerException){if($e.HResult -eq -2147024894){$missing=$true}}
    if (!$missing){throw}
}
$now=[DateTimeOffset]::UtcNow
$live=$now -lt $expiry -and $observed -le $now -and $now -lt $trustUntil
$recovery=$null
$taskArgumentSha=$sha
if($UseExistingTaskRecovery){
    if($Mode -eq 'Register' -or !$task -or $worker.Enabled){throw 'HOLD_EXISTING_TASK_RECOVERY_WRAPPER_STATE'}
    $readV2Recovery={
        $image=[IO.File]::Open($supervisor,[IO.FileMode]::Open,[IO.FileAccess]::Read,[IO.FileShare]::Read)
        try {
            $signed=Get-AuthenticodeSignature -LiteralPath $supervisor
            if($signed.Status -ne 'Valid' -or !$signed.SignerCertificate -or
                [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($signed.SignerCertificate.RawData)).ToLowerInvariant() -cne
                    '7dba5310d6ded0035595e5e7ab8b8b73422f2925b49c633426995c322940672c' -or
                [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($image)).ToLowerInvariant() -cne $trial.SupervisorSha256){
                throw 'HOLD_EXISTING_TASK_RECOVERY_V2_SIGNED_IMAGE'
            }
            $PSNativeCommandUseErrorActionPreference=$false
            $validated=@(& $supervisor --inspect-recovery --contract $trialPath --contract-sha $sha)
            $inspectExit=$LASTEXITCODE
        } finally { $image.Dispose() }
        if($inspectExit -ne 0 -or $validated.Count -ne 2 -or $validated[0] -cnotmatch '^[a-f0-9]{64}$'){
            throw 'HOLD_EXISTING_TASK_RECOVERY_V2_READBACK'
        }
        $expiryUtc=[DateTimeOffset]::ParseExact($validated[1],'o',[Globalization.CultureInfo]::InvariantCulture)
        if($expiryUtc.Offset -ne [TimeSpan]::Zero -or $expiryUtc -le [DateTimeOffset]::UtcNow){
            throw 'HOLD_EXISTING_TASK_RECOVERY_V2_EXPIRY'
        }
        [pscustomobject]@{RecoveryReady=$true;PriorTrialSha=$validated[0];CurrentTrialSha=$sha;ExpiresUtc=$expiryUtc}
    }
    if($trial.TrialId -ceq 'deef7539de5b4efcb30e062f9b734342'){
        $recoveryReader='F:\study\codex\Project-Limitless\Temp\DV2ExistingTask20261128\Migration\Read-ExistingTaskRecoveryReady.ps1'
        if((Get-FileHash -LiteralPath $recoveryReader).Hash -cne '2D0B7B7ED7F11C208B783D13758907399AC22C6A8C27BD1139618654429C8023'){throw 'HOLD_EXISTING_TASK_RECOVERY_READER_PIN'}
        $recovery=& $recoveryReader
    } else {
        $recoveryReader=$readV2Recovery
        $recovery=& $recoveryReader
    }
    if(!$recovery.RecoveryReady -or $recovery.CurrentTrialSha -cne $sha){throw 'HOLD_EXISTING_TASK_RECOVERY_WRAPPER_BINDING'}
    $taskArgumentSha=$recovery.PriorTrialSha
}
$registered=$null
if($null -ne $task) {
    $definition=$task.Definition
    $action=$definition.Actions
    $actualIdentity=$definition.Principal.UserId
    if($actualIdentity -notmatch '^S-1-') {$actualIdentity=([Security.Principal.NTAccount]::new($actualIdentity)).Translate([Security.Principal.SecurityIdentifier]).Value}
    $duration=[string]$definition.Settings.ExecutionTimeLimit
    $limit90=$false
    if($duration.StartsWith('PT',[StringComparison]::Ordinal)){
        try{$limit90=[Xml.XmlConvert]::ToTimeSpan($duration) -eq [TimeSpan]::FromSeconds(90)}
        catch [FormatException], [OverflowException] {}
    }
    $registered=[ordered]@{
        Disabled=!$task.Enabled;TriggerCount=$definition.Triggers.Count;LeastPrivilege=($definition.Principal.RunLevel -eq 0)
        PasswordLogon=($definition.Principal.LogonType -eq 1);Limit90Seconds=$limit90
        ExecutionTimeLimitRaw=$duration
        WorkerSidMatch=($actualIdentity -ceq $binding.Worker);Instances=$task.GetInstances(0).Count
        ProtectedActionMatch=($action.Count -eq 1 -and $action.Item(1).Path -ceq $supervisor -and
            $action.Item(1).WorkingDirectory -ceq $code -and
            $action.Item(1).Arguments -ceq ('--supervise --contract "'+$trialPath+'" --contract-sha '+$taskArgumentSha))
    }
}
if ($Mode -eq 'Inspect') {
    $names=@('.admin.registered','.admin.start-intent','.admin.instance','.created-once','.generation','.exclusivity','.final')
    $evidenceStatus=[ordered]@{}
    foreach($name in $names){$evidenceStatus[$name]=Test-Path -LiteralPath (Join-Path $evidence ($trial.TrialId+$name)) -PathType Leaf}
    $final=Join-Path $evidence ($trial.TrialId+'.final')
    $completion=if($evidenceStatus['.final']){
        if([IO.File]::ReadAllText($final) -ceq $expectedFinal){
            if($prevention){'PREVENTION_V1_PROBE_EXIT_125_AND_JOB_DRAIN_FOREIGN_HANDLE_COVERAGE_UNKNOWN'}
            else{'SUPERVISOR_PROVED_PROBE_EXIT_125_AND_JOB_DRAIN'}
        }else{'HOLD_FINAL_EVIDENCE'}
    }else{'NO_FINAL_EVIDENCE'}
    $liveProcesses=@(Get-CimInstance Win32_Process -Filter "Name='Supervisor.exe' OR Name='Probe.exe'")
    $matching=@($liveProcesses | Where-Object {$_.ExecutablePath -ieq $supervisor -or $_.ExecutablePath -ieq (Join-Path $code 'Probe.exe')}).Count
    $unresolved=@($liveProcesses | Where-Object {!$_.ExecutablePath}).Count
    [ordered]@{WindowsUtc=$now.ToString('o');TrialExpiresUtc=$expiry.ToUniversalTime().ToString('o');TrustUntilUtc=$trustUntil.ToUniversalTime().ToString('o')
        TrialAndTrustLive=$live;WorkerDisabled=!$worker.Enabled;TaskPresent=($null -ne $task);Task=$registered
        SchedulerLastTaskResult=if($task){$task.LastTaskResult}else{$null}
        PreventionTrial=$prevention
        BatchEvidenceTrial=$batchEvidence
        ExistingTaskRecoveryVerified=($null -ne $recovery);CommittedTrialSha=if($recovery -and $trial.TrialId -cne 'deef7539de5b4efcb30e062f9b734342'){$sha}else{$null};ExistingTaskRecoveryExpiresUtc=if($recovery){$recovery.ExpiresUtc}else{$null}
        Evidence=$evidenceStatus;Completion=$completion;RemainingProductProcesses=$matching;UnresolvedProcessPaths=$unresolved
        EffectiveBatchToken='NOT_TESTED_BY_THIS_COMMAND'} | ConvertTo-Json -Depth 6
    return
}
if (!$live) {throw 'HOLD_TRIAL_OR_TRUST_EXPIRED'}
if ($Mode -eq 'Register') {
    if (!$RegisterWithTemporaryWorkerActivation){throw 'HOLD_TEMPORARY_WORKER_ACTIVATION_APPROVAL_REQUIRED'}
    if ($worker.Enabled -or $task) {throw 'HOLD_REGISTER_NEEDS_DISABLED_WORKER_AND_ABSENT_TASK'}
    if ((Read-Host '별도 일시 활성화·등록·비활성 복귀 승인 후 REGISTER-V2-TASK-AND-RESTORE-WORKER 입력') -cne 'REGISTER-V2-TASK-AND-RESTORE-WORKER'){
        throw 'HOLD_REGISTER_APPROVAL'
    }
    $signingManifest='C:\ProgramData\LimitlessDiscordV2SupervisorActivationSigning20261128\ProductSigningManifest.json'
    $signing=Get-Content -LiteralPath $signingManifest -Raw | ConvertFrom-Json
    $signedRows=@($signing.Results)
    if($signedRows.Count -ne 1 -or $signedRows[0].Name -cne 'Supervisor.exe' -or $signedRows[0].Status -cne 'PASS' -or
        $signedRows[0].SignedSha256 -cne $trial.SupervisorSha256 -or
        (Get-FileHash -LiteralPath $supervisor).Hash.ToLowerInvariant() -cne $trial.SupervisorSha256){
        throw 'HOLD_REGISTER_ACTIVATION_SUPERVISOR_NOT_DEPLOYED'
    }
    & (Join-Path $PSScriptRoot 'Test-V2ArchivedEvidenceWriteBoundary.ps1')
    & $tool --install-operation --register-only
    if ($LASTEXITCODE -ne 0){throw 'HOLD_REGISTER_SIDECARS_NO_RETRY'}
    $approvalPath=Join-Path $code ($trial.TrialId+'.register-only.approval.json')
    $approval=Get-Content -LiteralPath $approvalPath -Raw | ConvertFrom-Json
    if($approval.TrialId -cne $trial.TrialId -or $approval.Operation -cne '--register-only' -or
        $approval.ContractSha -cne $sha){throw 'HOLD_REGISTER_APPROVAL_BINDING'}
    $now=[DateTimeOffset]::UtcNow
    $deadline=@($now.AddSeconds(90),$expiry,$trustUntil,[DateTimeOffset]$approval.ExpiresUtc) | Sort-Object | Select-Object -First 1
    if($deadline -le $now.AddSeconds(15)){throw 'HOLD_REGISTER_INSUFFICIENT_TIME'}
    if((Get-LocalUser -SID $workerSid).Enabled){throw 'HOLD_WORKER_STATE_CHANGED'}
    Write-Host 'Supervisor 안내가 뜨면 기존 Worker 암호를 직접 입력하고 Enter를 누르세요. 입력마다 -가 표시됩니다.'
    try {
        Enable-LocalUser -SID $workerSid
        if(!(Get-LocalUser -SID $workerSid).Enabled){throw 'HOLD_WORKER_ENABLE_READBACK'}
        $registerExit = & (Join-Path $PSScriptRoot 'Write-V2RegistrationDiagnostic.ps1') -Supervisor $supervisor -TrialPath $trialPath -TrialSha $sha -Control $control -Deadline $deadline
        if ($registerExit -ne 0){throw 'HOLD_REGISTER_NO_RETRY'}
    } finally {
        if((Get-LocalUser -SID $workerSid).Enabled){Disable-LocalUser -SID $workerSid}
        if((Get-LocalUser -SID $workerSid).Enabled){throw 'HOLD_WORKER_DISABLE_READBACK'}
        'WORKER_DISABLED_READBACK'
    }
    'REGISTER_COMMAND_EXIT_0_VERIFY_DISABLED_TASK'
    return
}
if ($worker.Enabled -or !$task -or !$registered.Disabled -or $registered.TriggerCount -ne 0 -or
    !$registered.LeastPrivilege -or !$registered.PasswordLogon -or !$registered.Limit90Seconds -or
    !$registered.WorkerSidMatch -or !$registered.ProtectedActionMatch -or $registered.Instances -ne 0) {throw 'HOLD_START_PREREQUISITES'}
$startIntent=Join-Path $evidence ($trial.TrialId+'.admin.start-intent')
if (Test-Path -LiteralPath $startIntent -ErrorAction Stop) {throw 'HOLD_EXISTING_START_INTENT_NO_RETRY'}
$startPhrase=if($prevention){'START-ONE-FAKE-ONLY-PREVENTION-V1'}else{'START-ONE-FAKE-ONLY'}
if ((Read-Host "Token PASS 및 별도 활성화·시작·원복 승인 후 $startPhrase 입력") -cne $startPhrase){throw 'HOLD_START_APPROVAL'}
if($UseExistingTaskRecovery){
    $latest=& $recoveryReader
    if(!$latest.RecoveryReady -or $latest.CurrentTrialSha -cne $sha -or $latest.PriorTrialSha -cne $taskArgumentSha -or
        [DateTimeOffset]$latest.ExpiresUtc -le [DateTimeOffset]::UtcNow.AddSeconds(100)){
        throw 'HOLD_EXISTING_TASK_RECOVERY_TIME_OR_BINDING'
    }
}
if (([DateTimeOffset]::UtcNow.AddSeconds(100)) -ge $expiry -or ([DateTimeOffset]::UtcNow.AddSeconds(100)) -ge $trustUntil) {
    throw 'HOLD_INSUFFICIENT_TRIAL_TIME_FOR_RUN'
}
$startAttempted=$false
$startError=$null
$controllerExit=$null
try {
    & $tool --install-operation --start-once
    if ($LASTEXITCODE -ne 0){throw 'HOLD_START_SIDECARS_NO_RETRY'}
    & (Join-Path $PSScriptRoot 'Test-V2ArchivedEvidenceWriteBoundary.ps1')
    Enable-LocalUser -SID $workerSid
    if (!(Get-LocalUser -SID $workerSid).Enabled){throw 'HOLD_WORKER_ENABLE_READBACK'}
    $startAttempted=$true
    $PSNativeCommandUseErrorActionPreference=$false
    $diagnostics=@(& $supervisor --start-once --contract $trialPath --contract-sha $sha 2>&1)
    $controllerExit=$LASTEXITCODE
    $diagnosticText=($diagnostics | ForEach-Object { [string]$_ }) -join [Environment]::NewLine
    if ($diagnosticText) { Write-Host $diagnosticText }
    if ($controllerExit -ne 0){
        throw ("HOLD_START_NO_RETRY (Supervisor controller exit $controllerExit)" + [Environment]::NewLine + $diagnosticText)
    }
    'START_CONTROLLER_EXIT_0_CHECK_SUPERVISOR_EVIDENCE'
    $watch=[Diagnostics.Stopwatch]::StartNew()
    $finalPath=Join-Path $evidence ($trial.TrialId+'.final')
    do {
        $nowTask=$folder.GetTask($binding.TaskPath.Substring(1))
        if ($nowTask.Enabled) {throw 'HOLD_TASK_DISABLE_NOT_OBSERVED'}
        if ($nowTask.GetInstances(0).Count -eq 0 -and (Test-Path -LiteralPath $finalPath -PathType Leaf)) {break}
        Start-Sleep -Milliseconds 250
    } while($watch.Elapsed.TotalSeconds -lt 92)
    if ($nowTask.GetInstances(0).Count -ne 0 -or !(Test-Path -LiteralPath $finalPath -PathType Leaf)) {
        throw 'HOLD_EXECUTION_DRAIN_OR_FINAL_EVIDENCE'
    }
    $supervisorExit=[int64]$nowTask.LastTaskResult
    "SUPERVISOR_TASK_EXIT=$supervisorExit"
    if ($supervisorExit -ne 0 -or [IO.File]::ReadAllText($finalPath) -cne $expectedFinal) {
        throw 'HOLD_EXECUTION_RESULT'
    }
    if($prevention){
        $preventionEvidence=Join-Path $evidence ($trial.TrialId+'.exclusivity')
        if(!(Test-Path -LiteralPath (Join-Path $evidence ($trial.TrialId+'.created-once')) -PathType Leaf) -or
            !(Test-Path -LiteralPath $preventionEvidence -PathType Leaf) -or
            [IO.File]::ReadAllText($preventionEvidence) -cne "DISCORD_V2_FAKE_ONLY_PREVENTION_V1`nFOREIGN_HANDLE_COVERAGE_UNKNOWN`nABNORMAL_IMMEDIATE_CLEANUP_NOT_GUARANTEED`n"){
            throw 'HOLD_PREVENTION_EXECUTION_EVIDENCE'
        }
    }
} catch {
    $startError=$_
    throw
} finally {
    try {
        if ((Get-LocalUser -SID $workerSid).Enabled) { Disable-LocalUser -SID $workerSid }
        if ((Get-LocalUser -SID $workerSid).Enabled) {throw 'HOLD_WORKER_DISABLE_READBACK'}
        'WORKER_DISABLED_READBACK'
        if ($startAttempted) {
            $after=$folder.GetTask($binding.TaskPath.Substring(1))
            if ($after.Enabled) {
                $restore='F:\study\codex\Project-Limitless\Temp\DV2ExistingTask20261128\Restore-FailedStartTaskDisabled.ps1'
                if((Get-FileHash -LiteralPath $restore).Hash -cne 'ADFE130C50D4999F57C648D91E178C765CFC6CE816C7594273DADAC479C9C010'){throw 'HOLD_TASK_RESTORE_PIN'}
                & $restore
                $after=$folder.GetTask($binding.TaskPath.Substring(1))
            }
            if ($after.Enabled) {throw 'HOLD_TASK_DISABLE_READBACK'}
            'TASK_DISABLED_READBACK'
            "TASK_INSTANCES_READBACK=$($after.GetInstances(0).Count)"
            if($UseExistingTaskRecovery -and $controllerExit -eq 0 -and
                $startError -and $startError.Exception.Message -ceq 'HOLD_EXECUTION_DRAIN_OR_FINAL_EVIDENCE'){
                $recorder=Join-Path $PSScriptRoot '../../../TrialRotation/Invoke-ProductionTrialRotation.ps1'
                if((Get-FileHash -LiteralPath $recorder).Hash -cne '4B0CCC81FA502D5A4F8BF6915D0886802D5384045CA77B0D215ACF41C0B394B0'){throw 'HOLD_WRAPPER_RECORDER_PIN'}
                & 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File $recorder -Mode RecordWrapperHold -TrialId $trial.TrialId
                if($LASTEXITCODE -ne 0){throw 'HOLD_WRAPPER_RECORD_WRITE'}
            }
        }
    } catch {
        if (!$startError) { throw }
        Write-Warning ('HOLD_START_RECOVERY ' + $_.Exception.Message)
    }
}
$productRootPaths=@($supervisor,(Join-Path $code 'Probe.exe'))
$processes=@(Get-CimInstance Win32_Process -Filter "Name='Supervisor.exe' OR Name='Probe.exe'")
if(@($processes|Where-Object {!$_.ExecutablePath -or $_.ExecutablePath -in $productRootPaths}).Count -ne 0){
    throw 'HOLD_EXECUTION_REMAINING_OR_UNRESOLVED_PROCESS'
}
if($prevention){'PREVENTION_V1_PROBE_EXIT_125_AND_JOB_DRAIN_EVIDENCE_VERIFIED_FOREIGN_HANDLE_COVERAGE_UNKNOWN'}
else{'SUPERVISOR_EXIT_0_PROBE_EXIT_125_AND_JOB_DRAIN_EVIDENCE_VERIFIED'}
"FINAL_EVIDENCE_SHA256=$((Get-FileHash -LiteralPath $finalPath).Hash.ToLowerInvariant())"
