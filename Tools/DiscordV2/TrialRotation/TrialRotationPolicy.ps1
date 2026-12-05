#Requires -Version 7.5

# The store supplies pinned reads and CREATE_NEW/move-without-replacement operations.
function Read-TrialRotationPlan($Store, [byte[]]$Raw, [byte[]]$Signature,
    [Security.Cryptography.RSA]$Signer, [string]$SignerPin, [DateTimeOffset]$Now, [switch]$RecoveryRead) {
    if ($Raw.Length -le 0 -or $Raw.Length -gt 8192 -or $Signature.Length -ne ($Signer.KeySize / 8) -or
        (Get-TrialRenewalSha ($Signer.ExportSubjectPublicKeyInfo())) -cne $SignerPin -or
        !$Signer.VerifyData($Raw,$Signature,[Security.Cryptography.HashAlgorithmName]::SHA256,
            [Security.Cryptography.RSASignaturePadding]::Pss)) { throw 'HOLD_ROTATION_SIGNATURE' }

    $plan=Read-TrialRenewalJson $Raw
    Assert-TrialRenewalFields $plan @('Profile','PriorId','NextId','IssuedUtc','ExpiresUtc','WorkerSid','TaskPath',
        'TaskFingerprintSha','TaskArgumentSha','Prior','Next','Preserved')
    if ($plan.Profile -cne 'DISCORD_V2_PROTECTED_TRIAL_ROTATION_V1' -or
        $plan.PriorId -cnotmatch '^(?!0{32}$)[a-f0-9]{32}$' -or
        $plan.NextId -cnotmatch '^(?!0{32}$)[a-f0-9]{32}$' -or $plan.PriorId -ceq $plan.NextId) {
        throw 'HOLD_ROTATION_ID'
    }
    if ($plan.WorkerSid -cnotmatch '^S-1-5-21-(?:[0-9]+-){3}[0-9]+$' -or
        $plan.TaskPath -cne '\LIMITLESS-V2-FAKE-ONLY' -or
        $plan.TaskFingerprintSha -cnotmatch '^[a-f0-9]{64}$' -or $plan.TaskArgumentSha -cnotmatch '^[a-f0-9]{64}$') {
        throw 'HOLD_ROTATION_TASK_BINDING'
    }
    $issued=Read-TrialRenewalUtc $plan.IssuedUtc
    $end=Read-TrialRenewalUtc $plan.ExpiresUtc
    if ($issued -gt $Now -or (!$RecoveryRead -and $Now -ge $end) -or $end -le $issued -or $end -gt $issued.AddMinutes(5)) { throw 'HOLD_ROTATION_WINDOW' }

    $fixed=@('TrialContract.json','Supervisor.exe','Limitless.DeploymentAdmin.exe')
    $next=@(($plan.NextId+'.fake-only-trust.json'),($plan.NextId+'.fake-only-trust-basis.txt'),
        ($plan.NextId+'.ExistingTaskRecovery.v2.json'),($plan.NextId+'.ExistingTaskRecovery.v2.sig'))+$fixed
    $preserved=@('PendingApproval','PendingWindow','PendingSignature','InstalledApproval','InstalledWindow',
        'InstalledSignature','StartConsumption','StartIntent','FailureEvidence','Probe.exe')
    Assert-TrialRenewalFields $plan.Prior $fixed
    Assert-TrialRenewalFields $plan.Next $next
    Assert-TrialRenewalFields $plan.Preserved $preserved
    foreach ($map in @($plan.Prior,$plan.Next,$plan.Preserved)) {
        foreach ($hash in $map.Values) {
            if ($hash -isnot [string] -or $hash -cnotmatch '^[a-f0-9]{64}$') { throw 'HOLD_ROTATION_HASH' }
        }
    }
    if ($plan.Next['TrialContract.json'] -ceq $plan.Prior['TrialContract.json']) { throw 'HOLD_ROTATION_PRIOR_REUSE' }
    $Store.AssertPreserved($plan.PriorId,$plan.Preserved)
    $writes=@($next|Where-Object {$_ -cnotin $fixed -or $plan.Prior[$_] -cne $plan.Next[$_]})
    [pscustomobject]@{Plan=$plan;Fixed=$fixed;New=$next;Writes=$writes;Deadline=$end;ReceiptSha=(Get-TrialRenewalSha $Raw)}
}

function Invoke-TrialRotationCommit($Store,$Observed,[byte[]]$Raw,[byte[]]$Signature,
    [Security.Cryptography.RSA]$Signer,[string]$SignerPin,[scriptblock]$Clock) {
    $rotation=Read-TrialRotationPlan $Store $Raw $Signature $Signer $SignerPin (& $Clock)
    $plan=$rotation.Plan
    # Revalidate the signed intent against the protected head, Task and staged bytes before consuming it.
    foreach ($name in 'WorkerSid','TaskPath','TaskFingerprintSha','TaskArgumentSha') {
        if ($Observed[$name] -cne $plan[$name]) { throw 'HOLD_ROTATION_READBACK_BINDING' }
    }
    $Store.AssertBaseline($Observed,$plan)
    $Store.AssertStaged($plan.NextId,$plan.Next)
    $Store.AssertNewPathsAbsent($plan.NextId)
    $Store.Begin($plan.Prior['TrialContract.json'],$plan.NextId,$Raw,$Signature,$rotation.Deadline)
    try {
        foreach ($name in $rotation.Writes) {
            if ((& $Clock) -ge $rotation.Deadline) { throw 'HOLD_ROTATION_WINDOW' }
            if ($name -cin $rotation.Fixed) {
                $Store.Replace($name,$plan.Prior[$name],$plan.Next[$name],$rotation.Deadline)
            } else {
                $Store.ActivateNew($name,$plan.Next[$name],$rotation.Deadline)
            }
        }
        $Store.AssertActivated($Observed,$plan)
        $Store.AssertPreserved($plan.PriorId,$plan.Preserved)
        if ((& $Clock) -ge $rotation.Deadline) { throw 'HOLD_ROTATION_WINDOW' }
        $Store.Commit($rotation.ReceiptSha,$rotation.Deadline)
    } catch {
        $primary=$_
        try {
            # The backend must restore only objects identified by the durable attempt journal.
            $Store.Restore($plan)
            $Store.AssertPreserved($plan.PriorId,$plan.Preserved)
        } catch {
            throw [AggregateException]::new('HOLD_ROTATION_RESTORE_UNVERIFIED',
                [Exception[]]@($primary.Exception,$_.Exception))
        }
        throw $primary
    }
    'TRIAL_ROTATION_COMMITTED_NO_TASK_EXECUTION'
}

function Read-CommittedHead($Store,$Adapter,[string]$Id,[Security.Cryptography.RSA]$Key,[string]$Pin,[DateTimeOffset]$Now) {
    $raw=Read-TrialRenewalStream ($Store.ReadActiveRotationProof($Id,'plan.json')) 8192
    $sig=Read-TrialRenewalStream ($Store.ReadActiveRotationProof($Id,'plan.sig')) 4096
    $head=Read-TrialRotationPlan $Adapter $raw $sig $Key $Pin $Now -RecoveryRead
    $marker=Read-TrialRenewalStream ($Store.ReadActiveRotationProof($Id,'commit')) 256
    $lines=[Text.Encoding]::ASCII.GetString($marker).Split([char]10)
    if($head.Plan.NextId -cne $Id -or $lines.Count -ne 3 -or $lines[0] -cne $head.ReceiptSha -or $lines[2] -cne ''){
        throw 'HOLD_ROTATION_ACTIVE_HEAD_COMMIT'
    }
    $at=Read-TrialRenewalUtc $lines[1]
    if($at -lt (Read-TrialRenewalUtc $head.Plan.IssuedUtc) -or $at -ge $head.Deadline -or $at -gt $Now){
        throw 'HOLD_ROTATION_ACTIVE_HEAD_TIME'
    }
    $Adapter.Match($Id,$head.Plan.Next)
    return $head
}
