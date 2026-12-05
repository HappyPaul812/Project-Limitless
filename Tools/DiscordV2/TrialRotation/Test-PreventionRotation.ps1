#Requires -Version 7.5
param([switch]$BatchEvidenceTrial)
$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot '../TrialRenewal/TrialRenewalPolicy.ps1')
. (Join-Path $PSScriptRoot 'TrialRotationPolicy.ps1')
. (Join-Path $PSScriptRoot 'RotationInputs.ps1')
class InputFixtureStore {
    [void]AssertPreserved([string]$id,[object]$expected) {}
}
function Assert($value){if(!$value){throw 'ASSERT'}}
$key=[Security.Cryptography.RSA]::Create(2048)
try{
    $utc=[DateTimeOffset]::new(2026,12,5,1,0,0,[TimeSpan]::Zero)
    $priorId='deef7539de5b4efcb30e062f9b734342'
    $nextId='22222222222222222222222222222222'
    $identity=@{WorkerSid='S-1-5-21-1-2-3-4';TaskPath='\LIMITLESS-V2-FAKE-ONLY';CodeRoot='X:\Code';EvidenceRoot='X:\Evidence'}
    $prior=[ordered]@{TrialId=$priorId;ProbeSha256=('d'*64)}
    $priorHashes=[ordered]@{'TrialContract.json'=('a'*64);'Supervisor.exe'=('b'*64);'Limitless.DeploymentAdmin.exe'=('c'*64)}
    $preserved=[ordered]@{}
    foreach($n in 'PendingApproval','PendingWindow','PendingSignature','InstalledApproval','InstalledWindow',
        'InstalledSignature','StartConsumption','StartIntent','FailureEvidence','Probe.exe'){$preserved[$n]='d'*64}
    $historic=[ordered]@{Profile='DISCORD_V2_EXISTING_TASK_RECOVERY_V1';TrialId=$priorId
        PriorTrialSha256=('e'*64);NextTrialSha256=$priorHashes['TrialContract.json'];PriorSupervisorSha256=('f'*64)
        NextSupervisorSha256=$priorHashes['Supervisor.exe'];ProbeSha256=$preserved['Probe.exe'];WorkerSid=$identity.WorkerSid
        TaskPath=$identity.TaskPath;CodeRoot=$identity.CodeRoot;EvidenceRoot=$identity.EvidenceRoot
        TaskFingerprintSha256=('2'*64);RegisterIntentSha256=('3'*64);HoldEvidenceSha256=('4'*64)
        PriorConsumptionSha256=('5'*64);RegistrationDiagnosticSha256=('6'*64);PriorApprovalId=('1'*32)
        RecoveryId=('3'*32);IssuedUtc=$utc.AddHours(-1).ToString('o');ExpiresUtc=$utc.AddMinutes(-55).ToString('o')
        NextTrialExpiresUtc=$utc.AddMinutes(-45).ToString('o')}
    $products=@{'Supervisor.exe'=[byte[]](1,2,3);'Limitless.DeploymentAdmin.exe'=[byte[]](4,5,6)}
    $basis='SYNTHETIC ONLY. Dedicated scope controls reviewed for this fixture.'
    if($BatchEvidenceTrial){
        $package=New-TrialRotationInputs $prior $historic $identity $preserved $priorHashes $products $nextId $basis $utc $key -BatchEvidenceTrial
        $name="$nextId.fake-only-trust-basis.txt"
        $header="DISCORD_V2_FAKE_ONLY_PREVENTION_B2`nFOREIGN_HANDLE_COVERAGE_UNKNOWN`nABNORMAL_IMMEDIATE_CLEANUP_NOT_GUARANTEED`nTRANSIENT_BATCH_POLICY_CHANGE_UNDETECTED`n"
        Assert ([Text.Encoding]::UTF8.GetString($package.Documents[$name]) -ceq ($header+$basis))
        $pin=Get-TrialRenewalSha ($key.ExportSubjectPublicKeyInfo())
        $read=Read-TrialRotationPlan ([InputFixtureStore]::new()) $package.PlanRaw $package.Documents['Plan.sig'] $key $pin $utc
        Assert ($read.Plan.Next[$name] -ceq (Get-TrialRenewalSha $package.Documents[$name]))
        try{
            New-TrialRotationInputs $prior $historic $identity $preserved $priorHashes $products $nextId $basis $utc $key -BatchEvidenceTrial -PreventionTrial
            throw 'UNEXPECTED_PROFILE_MIX'
        }catch{if($_.Exception.Message -ne 'HOLD_ROTATION_PROFILE_MIX'){throw}}
        'B2_SIGNED_ROTATION_PROFILE_PASS'
        return
    }
    $a=New-TrialRotationInputs $prior $historic $identity $preserved $priorHashes $products $nextId $basis $utc $key
    $b=New-TrialRotationInputs $prior $historic $identity $preserved $priorHashes $products $nextId $basis $utc $key -PreventionTrial
    $name="$nextId.fake-only-trust-basis.txt"
    $header="DISCORD_V2_FAKE_ONLY_PREVENTION_V1`nFOREIGN_HANDLE_COVERAGE_UNKNOWN`nABNORMAL_IMMEDIATE_CLEANUP_NOT_GUARANTEED`n"
    Assert ([Text.Encoding]::UTF8.GetString($a.Documents[$name]) -ceq $basis)
    Assert ([Text.Encoding]::UTF8.GetString($b.Documents[$name]) -ceq ($header+$basis))
    Assert ($a.Plan.Next['TrialContract.json'] -cne $b.Plan.Next['TrialContract.json'])
    $pin=Get-TrialRenewalSha ($key.ExportSubjectPublicKeyInfo())
    $read=Read-TrialRotationPlan ([InputFixtureStore]::new()) $b.PlanRaw $b.Documents['Plan.sig'] $key $pin $utc
    Assert ($read.Plan.Next[$name] -ceq (Get-TrialRenewalSha $b.Documents[$name]))
    try{
        New-TrialRotationInputs $prior $historic $identity $preserved $priorHashes $products $nextId ($header+$basis) $utc $key
        throw 'UNEXPECTED_PROFILE_MIX'
    }catch{if($_.Exception.Message -ne 'HOLD_ROTATION_RESERVED_TRUST_BASIS'){throw}}
    'PREVENTION_SIGNED_ROTATION_PROFILE_PASS'
}finally{$key.Dispose()}
