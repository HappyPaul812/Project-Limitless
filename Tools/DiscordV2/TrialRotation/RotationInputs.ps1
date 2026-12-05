#Requires -Version 7.5

function New-TrialRotationInputs($Prior,$OldRecovery,$Identity,$Preserved,$PriorHashes,$Products,
    [string]$TrialId,[string]$Basis,[DateTimeOffset]$Now,[Security.Cryptography.RSA]$Key,[switch]$PreventionTrial,
    [switch]$BatchEvidenceTrial) {
    if($PreventionTrial -and $BatchEvidenceTrial){throw 'HOLD_ROTATION_PROFILE_MIX'}
    if($TrialId -cnotmatch '^(?!0{32}$)[a-f0-9]{32}$' -or $TrialId -ceq $Prior.TrialId -or
        $Now.Offset -ne [TimeSpan]::Zero -or $Basis.Trim().Length -lt 32 -or $Basis.Length -gt 2000){
        throw 'HOLD_ROTATION_INPUTS'
    }
    if($OldRecovery.TrialId -cne $Prior.TrialId -or
        $OldRecovery.NextTrialSha256 -cne $PriorHashes['TrialContract.json'] -or
        $OldRecovery.NextSupervisorSha256 -cne $PriorHashes['Supervisor.exe'] -or
        $Prior.ProbeSha256 -cne $Preserved['Probe.exe'] -or $OldRecovery.ProbeSha256 -cne $Preserved['Probe.exe']){
        throw 'HOLD_ROTATION_HISTORIC_BINDING'
    }
    $utf8=[Text.UTF8Encoding]::new($false,$true)
    function Encode($obj){ return ,$utf8.GetBytes(($obj|ConvertTo-Json -Compress -Depth 12)) }
    function Sign([byte[]]$data){
        $sig=$Key.SignData($data,[Security.Cryptography.HashAlgorithmName]::SHA256,[Security.Cryptography.RSASignaturePadding]::Pss)
        if(!$Key.VerifyData($data,$sig,[Security.Cryptography.HashAlgorithmName]::SHA256,[Security.Cryptography.RSASignaturePadding]::Pss)){
            throw 'HOLD_ROTATION_NEW_SIGNATURE'
        }
        return ,$sig
    }
    if($Basis.StartsWith('DISCORD_V2_FAKE_ONLY_PREVENTION_', [StringComparison]::Ordinal)){
        throw 'HOLD_ROTATION_RESERVED_TRUST_BASIS'
    }
    $header=if($BatchEvidenceTrial){"DISCORD_V2_FAKE_ONLY_PREVENTION_B2`nFOREIGN_HANDLE_COVERAGE_UNKNOWN`nABNORMAL_IMMEDIATE_CLEANUP_NOT_GUARANTEED`nTRANSIENT_BATCH_POLICY_CHANGE_UNDETECTED`n"}elseif($PreventionTrial){"DISCORD_V2_FAKE_ONLY_PREVENTION_V1`nFOREIGN_HANDLE_COVERAGE_UNKNOWN`nABNORMAL_IMMEDIATE_CLEANUP_NOT_GUARANTEED`n"}else{''}
    $trustBytes=$utf8.GetBytes($header+$Basis)
    $image=Get-TrialRenewalSha $Products['Supervisor.exe']
    $tool=Get-TrialRenewalSha $Products['Limitless.DeploymentAdmin.exe']
    $trialEnd=$Now.AddMinutes(15)
    $recoverEnd=$Now.AddMinutes(5)
    $trust=[ordered]@{Approved=$true;TrialId=$TrialId;WorkerSid=$Identity.WorkerSid;TaskPath=$Identity.TaskPath
        CodeRoot=$Identity.CodeRoot;EvidenceRoot=$Identity.EvidenceRoot;SupervisorSha256=$image;ProbeSha256=$Preserved['Probe.exe']
        ObservedUtc=$Now.ToString('o');ExpiresUtc=$trialEnd.ToString('o');BasisSha256=(Get-TrialRenewalSha $trustBytes)
        NoUntrustedSameSidCode=$true;CredentialsNotShared=$true;NoOtherLaunchers=$true;ResidualRiskAccepted=$true;GlobalSidAbsence='UNKNOWN'}
    $trustRaw=Encode $trust
    $scope=[ordered]@{WorkerSid=$Identity.WorkerSid;TaskPath=$Identity.TaskPath;CodeRoot=$Identity.CodeRoot;EvidenceRoot=$Identity.EvidenceRoot
        Mode='FAKE_ONLY';NoIpc=$true;NoAi=$true;JobSeconds=90;SupervisorCount=1;ProbeCount=1;Register=$false;Start=$true;Cleanup=$false}
    $trial=[ordered]@{Approved=$true;TrialId=$TrialId;SupervisorSha256=$image;ProbeSha256=$Preserved['Probe.exe']
        ExpiresUtc=$trialEnd.ToString('o');Scope=$scope
        FakeOnlyIsolation=[ordered]@{Profile='FAKE_ONLY_EXECUTION_V1';GlobalSidAbsence='UNKNOWN';TrustEvidenceSha256=(Get-TrialRenewalSha $trustRaw)}}
    $contract=Encode $trial
    $recovery=[ordered]@{}
    foreach($name in $OldRecovery.Keys){$recovery[$name]=$OldRecovery[$name]}
    $recovery.Profile='DISCORD_V2_EXISTING_TASK_RECOVERY_V2'
    # The existing Task action still points to the original registration across all rotations.
    $recovery.PriorTrialId=if($OldRecovery.Contains('PriorTrialId')){$OldRecovery.PriorTrialId}else{$Prior.TrialId}
    $recovery.TrialId=$TrialId
    $recovery.NextTrialSha256=Get-TrialRenewalSha $contract
    $recovery.NextSupervisorSha256=$image
    $recovery.RecoveryId=[Guid]::NewGuid().ToString('N')
    $recovery.IssuedUtc=$Now.ToString('o')
    $recovery.ExpiresUtc=$recoverEnd.ToString('o')
    $recovery.NextTrialExpiresUtc=$trialEnd.ToString('o')
    $recoveryRaw=Encode $recovery
    $docs=[ordered]@{}
    $docs["$TrialId.fake-only-trust.json"]=$trustRaw
    $docs["$TrialId.fake-only-trust-basis.txt"]=$trustBytes
    $docs["$TrialId.ExistingTaskRecovery.v2.json"]=$recoveryRaw
    $docs["$TrialId.ExistingTaskRecovery.v2.sig"]=Sign $recoveryRaw
    $docs['TrialContract.json']=$contract
    $hashes=[ordered]@{}
    foreach($name in $docs.Keys){$hashes[$name]=Get-TrialRenewalSha $docs[$name]}
    $hashes['Supervisor.exe']=$image
    $hashes['Limitless.DeploymentAdmin.exe']=$tool
    $plan=[ordered]@{Profile='DISCORD_V2_PROTECTED_TRIAL_ROTATION_V1';PriorId=$Prior.TrialId;NextId=$TrialId
        IssuedUtc=$Now.ToString('o');ExpiresUtc=$recoverEnd.ToString('o');WorkerSid=$Identity.WorkerSid;TaskPath=$Identity.TaskPath
        TaskFingerprintSha=$OldRecovery.TaskFingerprintSha256;TaskArgumentSha=$OldRecovery.PriorTrialSha256
        Prior=$PriorHashes;Next=$hashes;Preserved=$Preserved}
    $planRaw=Encode $plan
    $docs['Plan.sig']=Sign $planRaw
    $docs['Plan.json']=$planRaw
    [pscustomobject]@{Documents=$docs;PlanRaw=$planRaw;Plan=$plan;Deadline=$recoverEnd}
}
