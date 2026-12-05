#Requires -Version 7.0
param([Parameter(Mandatory)][ValidateSet('Register','Start')][string]$Operation,[switch]$IssueAfterExplicitApproval,[switch]$UseExistingTaskRecovery,[switch]$PreventionTrial,[switch]$BatchEvidenceTrial)
$ErrorActionPreference='Stop'
$actor=[Security.Principal.WindowsIdentity]::GetCurrent()
try {
    $expected=[Security.Principal.NTAccount]::new([Environment]::MachineName,'windows').Translate([Security.Principal.SecurityIdentifier])
    if (!$actor.User.Equals($expected) -or !([Security.Principal.WindowsPrincipal]::new($actor)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {throw 'HOLD_ADMIN_TOKEN'}
    $sid=$actor.User.Value
} finally {$actor.Dispose()}
$ready=(& (Join-Path $PSScriptRoot 'Invoke-V2TaskPrepared.ps1') -Mode Inspect -UseExistingTaskRecovery:$UseExistingTaskRecovery) | ConvertFrom-Json
if([bool]$BatchEvidenceTrial -ne [bool]$ready.BatchEvidenceTrial -or
    ($BatchEvidenceTrial -and ($PreventionTrial -or $Operation -ne 'Start' -or !$UseExistingTaskRecovery -or !$ready.CommittedTrialSha))){
    throw 'HOLD_B2_OPERATION_SELECTION'
}
if([bool]$PreventionTrial -ne $ready.PreventionTrial -or ($PreventionTrial -and ($Operation -ne 'Start' -or !$UseExistingTaskRecovery))){
    throw 'HOLD_PREVENTION_OPERATION_SELECTION'
}
if (!$ready.TrialAndTrustLive -or !$ready.WorkerDisabled -or $ready.UnresolvedProcessPaths -ne 0 -or $ready.RemainingProductProcesses -ne 0) {throw 'HOLD_OPERATION_READINESS'}
if($Operation -eq 'Register' -and $ready.TaskPresent){throw 'HOLD_TASK_ALREADY_PRESENT'}
if($Operation -eq 'Start' -and (!$ready.TaskPresent -or !$ready.Task.Disabled -or $ready.Task.Instances -ne 0 -or
    $ready.Task.TriggerCount -ne 0 -or !$ready.Task.LeastPrivilege -or !$ready.Task.Limit90Seconds -or !$ready.Task.PasswordLogon -or
    !$ready.Task.WorkerSidMatch -or !$ready.Task.ProtectedActionMatch -or (!$ready.Evidence.'.admin.registered' -and !$ready.ExistingTaskRecoveryVerified) -or
    $ready.Evidence.'.admin.start-intent')){throw 'HOLD_START_TASK_PROOF'}
if($UseExistingTaskRecovery -and ($Operation -ne 'Start' -or !$ready.ExistingTaskRecoveryVerified)){
    throw 'HOLD_EXISTING_TASK_RECOVERY_ISSUE_STATE'
}
$deadline=[DateTimeOffset]$ready.TrialExpiresUtc
$trust=[DateTimeOffset]$ready.TrustUntilUtc
if($trust -lt $deadline){$deadline=$trust}
if(!$IssueAfterExplicitApproval){'OPERATION_SIDECAR_READINESS_NO_SIGNING_NO_WRITES';return}
$issuePhrase=if($BatchEvidenceTrial){'ISSUE-B2-START-SIDECARS'}elseif($PreventionTrial){'ISSUE-PREVENTION-V1-START-SIDECARS'}else{'ISSUE-V2-OPERATION-SIDECARS'}
if((Read-Host "별도 해당 동작 발급 승인 후 $issuePhrase 입력") -cne $issuePhrase){
    throw 'HOLD_OPERATION_ISSUE_APPROVAL'
}
$code='C:\ProgramData\Limitless\DiscordV2\Code'
$approvalRoot='C:\ProgramData\Limitless\DiscordV2\Control\Approvals'
$requestName=Join-Path $approvalRoot 'ProductDeploymentRequest.v2.json'
$cert=Get-Item -LiteralPath 'Cert:\LocalMachine\My\437423567AD4B703578F231E34A06592B38DB4EB'
try {
    $public=[Security.Cryptography.X509Certificates.RSACertificateExtensions]::GetRSAPublicKey($cert)
    $key=[Security.Cryptography.X509Certificates.RSACertificateExtensions]::GetRSAPrivateKey($cert)
    try {
        function Sha([byte[]]$bytes){[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes)).ToLowerInvariant()}
        $sha=[Security.Cryptography.HashAlgorithmName]::SHA256
        $pss=[Security.Cryptography.RSASignaturePadding]::Pss
        $utf8=[Text.UTF8Encoding]::new($false,$true)
        if(!$key -or !$public -or (Sha $cert.RawData) -cne '7dba5310d6ded0035595e5e7ab8b8b73422f2925b49c633426995c322940672c' -or
            (Sha ($public.ExportSubjectPublicKeyInfo())) -cne '2a6d0a7d31e7642df209b6cbe12fa628500663f540eb6bd557cac2aca2d31f7c' -or
            (Get-Date) -lt $cert.NotBefore -or (Get-Date) -ge $cert.NotAfter){throw 'HOLD_OPERATION_ISSUER_PIN'}
        if ($ready.CommittedTrialSha) {
            if ($Operation -ne 'Start' -or !$UseExistingTaskRecovery -or
                $ready.CommittedTrialSha -cnotmatch '^[a-f0-9]{64}$'){throw 'HOLD_COMMITTED_TRIAL_SCOPE'}
            $policy=Join-Path $PSScriptRoot '../../../TrialRenewal/TrialRenewalPolicy.ps1'
            if((Get-FileHash -LiteralPath $policy).Hash -cne 'A2DEB8D60733D753A44CC8AEC7AF68BEDC6107DD22645F037226D3079CE558C2'){throw 'HOLD_COMMITTED_TRIAL_POLICY_PIN'}
            . $policy
            $trialRaw=[IO.File]::ReadAllBytes((Join-Path $code 'TrialContract.json'))
            if((Sha $trialRaw) -cne $ready.CommittedTrialSha){throw 'HOLD_COMMITTED_TRIAL_HEAD_CHANGED'}
            $nextTrial=Read-TrialRenewalJson $trialRaw
            if ($nextTrial.TrialId -cnotmatch '^(?!0{32}$)[a-f0-9]{32}$'){throw 'HOLD_COMMITTED_TRIAL_ID'}
            $trustRaw=[IO.File]::ReadAllBytes((Join-Path $code ($nextTrial.TrialId+'.fake-only-trust.json')))
            if((Sha $trustRaw) -cne $nextTrial.FakeOnlyIsolation.TrustEvidenceSha256){throw 'HOLD_COMMITTED_TRIAL_TRUST_CHANGED'}
            $head=[pscustomobject]@{TrialSha=$ready.CommittedTrialSha;Trial=$nextTrial;Trust=(Read-TrialRenewalJson $trustRaw)}
        } else {
            $renewalLoader=Join-Path $PSScriptRoot '../TrialRenewal/Load-TrialRenewalTools.ps1'
            if((Get-FileHash -LiteralPath $renewalLoader).Hash -cne 'B8C1F647BC5DC3A9DE40D357B2335094881CC5BA73F60F66BB9BDFBB3DF5432D'){throw 'HOLD_RENEWAL_LOADER_SHA'}
            . $renewalLoader
            $renewalSession=Open-ApprovedTrialRenewalStore
            try {
                if(!$renewalSession.Binding.WorkerDisabled){throw 'HOLD_OPERATION_WORKER_ENABLED'}
                $head=Resolve-ProtectedTrialHead $renewalSession.Store $renewalSession.Binding $public $trialRenewalSpki ([DateTimeOffset]::UtcNow)
            } finally {$renewalSession.Store.Dispose()}
        }
        $trialSha=$head.TrialSha
        $trial=$head.Trial
        $deadline=Read-TrialRenewalUtc $head.Trial.ExpiresUtc
        $trustDeadline=Read-TrialRenewalUtc $head.Trust.ExpiresUtc
        $observedDeadline=(Read-TrialRenewalUtc $head.Trust.ObservedUtc).AddMinutes(15)
        if($trustDeadline -lt $deadline){$deadline=$trustDeadline}
        if($observedDeadline -lt $deadline){$deadline=$observedDeadline}
        if($UseExistingTaskRecovery){
            $liveRecovery=(& (Join-Path $PSScriptRoot 'Invoke-V2TaskPrepared.ps1') -Mode Inspect -UseExistingTaskRecovery) | ConvertFrom-Json
            if(!$liveRecovery.ExistingTaskRecoveryVerified -or !$liveRecovery.Task.ProtectedActionMatch -or
                ($ready.CommittedTrialSha -and $liveRecovery.CommittedTrialSha -cne $trialSha)){
                throw 'HOLD_EXISTING_TASK_RECOVERY_ISSUE_STATE'
            }
            $recoveryEnd=([DateTimeOffset]$liveRecovery.ExistingTaskRecoveryExpiresUtc).ToUniversalTime()
            if($recoveryEnd -lt $deadline){$deadline=$recoveryEnd}
        }
        $request=[ordered]@{ToolSha256=''}
        $mode=if($Operation -eq 'Register'){'--register-only'}else{'--start-once'}
        $base=if($Operation -eq 'Register'){'FakeOnlyExecution.v2.register-only'}else{'FakeOnlyExecution.v2'}
        if ($trial.TrialId -cne 'deef7539de5b4efcb30e062f9b734342') {
            if ($Operation -ne 'Start' -or !$UseExistingTaskRecovery) {throw 'HOLD_NEW_TRIAL_START_SCOPE'}
            $base=$trial.TrialId+'.FakeOnlyExecution.v2'
        }
        $names=@(($trial.TrialId+'.'+$mode.Substring(2)+'.approval.json'),($base+'.sig'),($base+'.json'))
        $store=Join-Path $PSScriptRoot 'OperationStore.cs'
        $adapter=Join-Path $PSScriptRoot 'OperationPreparation.cs'
        if((Get-FileHash -LiteralPath $store).Hash -cne 'E6781DF18E53B8DF9F7D285EF7C977E602658B2B74488E92316C04EBBA2FA6F5' -or (Get-FileHash -LiteralPath $adapter).Hash -cne 'ADB7CF6703D4DF9BDF69031A8F03397163303C98EBE6170C40BB5AE64F8BD502'){throw 'HOLD_OPERATION_ADAPTER_SHA'}
        Add-Type -Path $store,$adapter -CompilerOptions '/define:INSTALLER_SIGNING'
        $space=[LimitlessV2OperationIssuer20261128+ProductDeploymentPreparation]::new($sid,$request.ToolSha256,$trial.TrialId)
        try {
            $now=[DateTimeOffset]::UtcNow
            $expires=$now.AddMinutes(5)
            if($deadline -lt $expires){$expires=$deadline}
            $expires=$expires.ToUniversalTime()
            if(($expires-$now).TotalSeconds -lt 110 -or $cert.NotAfter.ToUniversalTime() -le $expires.UtcDateTime){throw 'HOLD_OPERATION_TIME_INSUFFICIENT'}
            $operationJson=$utf8.GetBytes(([ordered]@{
                Approved=$true;ApprovalId=[Guid]::NewGuid().ToString('N');TrialId=$trial.TrialId;ContractSha=$trialSha
                Operation=$mode;ExpiresUtc=$expires.ToString('o')
            }|ConvertTo-Json -Compress))
            $contractJson=$utf8.GetBytes(([ordered]@{
                Profile='DISCORD_V2_FAKE_ONLY_EXECUTION_V2';Approved=$true
                WorkerSid=$trial.Scope.WorkerSid;TaskPath=$trial.Scope.TaskPath;CodeRoot=$trial.Scope.CodeRoot;EvidenceRoot=$trial.Scope.EvidenceRoot
                SupervisorSha256=$trial.SupervisorSha256;ProbeSha256=$trial.ProbeSha256;ImageSignerSpkiSha256='2a6d0a7d31e7642df209b6cbe12fa628500663f540eb6bd557cac2aca2d31f7c'
                NotBeforeUtc=$now.ToString('o');ExpiresUtc=$expires.ToString('o')
                Mode='FAKE_ONLY';NoAi=$true;NoIpc=$true;JobSeconds=90;SupervisorCount=1;ProbeCount=1
                TrialContractSha256=$trialSha;OperationApprovalSha256=(Sha $operationJson)
            }|ConvertTo-Json -Compress))
            $serializedContract=Read-TrialRenewalJson $contractJson
            $serializedOperation=Read-TrialRenewalJson $operationJson
            $signedStart=Read-TrialRenewalUtc $serializedContract.NotBeforeUtc
            $signedEnd=Read-TrialRenewalUtc $serializedContract.ExpiresUtc
            $signedOperationEnd=Read-TrialRenewalUtc $serializedOperation.ExpiresUtc
            if($signedStart -ne $now -or $signedEnd -ne $signedOperationEnd -or $signedEnd -gt $deadline -or
                ($signedEnd-[DateTimeOffset]::UtcNow).TotalSeconds -lt 110 -or ($signedEnd-$signedStart).TotalMinutes -gt 5){
                throw 'HOLD_OPERATION_SERIALIZED_TIME_BOUNDARY'
            }
            $signature=$key.SignData($contractJson,$sha,$pss)
            if(!$public.VerifyData($contractJson,$signature,$sha,$pss)){throw 'HOLD_OPERATION_SIGNATURE_VERIFY'}
            if($BatchEvidenceTrial){
                $supervisor=Join-Path $code 'Supervisor.exe'
                $image=[IO.File]::Open($supervisor,'Open','Read','Read')
                try {
                    $auth=Get-AuthenticodeSignature -LiteralPath $supervisor
                    if($auth.Status -ne 'Valid' -or !$auth.SignerCertificate -or
                        (Sha $auth.SignerCertificate.RawData) -cne (Sha $cert.RawData) -or
                        [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($image)).ToLowerInvariant() -cne $trial.SupervisorSha256){
                        throw 'HOLD_B2_INSPECTOR_IMAGE'
                    }
                    $snapshot=@(& $supervisor --inspect-b2-policy --contract (Join-Path $code 'TrialContract.json') --contract-sha $trialSha)
                    if($LASTEXITCODE -ne 0 -or $snapshot.Count -ne 4 -or $snapshot[0] -cne $trialSha -or
                        $snapshot[1] -cnotmatch '^[a-f0-9]{64}$' -or $snapshot[2] -cnotmatch '^[a-f0-9]{64}$'){
                        throw 'HOLD_B2_POLICY_INSPECTION'
                    }
                } finally {$image.Dispose()}
                $inspected=Read-TrialRenewalUtc $snapshot[3]
                if($inspected -lt $now -or $inspected -gt [DateTimeOffset]::UtcNow -or
                    ($expires-[DateTimeOffset]::UtcNow).TotalSeconds -lt 110){throw 'HOLD_B2_POLICY_WINDOW'}
                $lines=@('DISCORD_V2_FAKE_ONLY_BATCH_EVIDENCE_B2',$trial.TrialId,$trialSha,(Sha $operationJson),
                    (Sha $contractJson),$trial.Scope.WorkerSid,$snapshot[1],$trial.SupervisorSha256,$trial.ProbeSha256,
                    $snapshot[2],$inspected.ToString('o',[Globalization.CultureInfo]::InvariantCulture),
                    $expires.ToString('o',[Globalization.CultureInfo]::InvariantCulture))
                $batchRaw=$utf8.GetBytes(($lines -join "`n")+"`n")
                $batchSig=$key.SignData($batchRaw,$sha,$pss)
                if(!$public.VerifyData($batchRaw,$batchSig,$sha,$pss)){throw 'HOLD_B2_SIGNATURE_VERIFY'}
                $names+=@(($trial.TrialId+'.BatchPolicy.B2'),($trial.TrialId+'.BatchPolicy.B2.sig'))
            }
            $space.PrepareOperationsDirectory()
            foreach($name in $names){$space.RequireApprovalAbsent($name)}
            $space.WriteApproval($names[0],$operationJson,$expires)
            $space.WriteApproval($names[1],$signature,$expires)
            if($BatchEvidenceTrial){
                $space.WriteApproval($names[3],$batchRaw,$expires)
                $space.WriteApproval($names[4],$batchSig,$expires)
            }
            $space.WriteApproval($names[2],$contractJson,$expires)
            'OPERATION_SIDECARS_ISSUED_PENDING_NO_TASK_CHANGE'
            "OPERATION_EXPIRES_UTC=$($expires.ToString('o'))"
        } finally {$space.Dispose()}
    } finally {if($key){$key.Dispose()};if($public){$public.Dispose()}}
} finally {$cert.Dispose()}
