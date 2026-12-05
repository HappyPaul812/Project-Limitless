#Requires -Version 7.5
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
    $package=New-TrialRotationInputs $prior $historic $identity $preserved $priorHashes $products $nextId $basis $utc $key
    $pin=Get-TrialRenewalSha ($key.ExportSubjectPublicKeyInfo())
    $read=Read-TrialRotationPlan ([InputFixtureStore]::new()) $package.PlanRaw $package.Documents['Plan.sig'] $key $pin $utc
    $contract=Read-TrialRenewalJson $package.Documents['TrialContract.json']
    $recovery=Read-TrialRenewalJson $package.Documents["$nextId.ExistingTaskRecovery.v2.json"]
    $trust=Read-TrialRenewalJson $package.Documents["$nextId.fake-only-trust.json"]
    $expected=@{}+$identity
    $expected.TrialId=$nextId
    $expected.SupervisorSha256=Get-TrialRenewalSha $products['Supervisor.exe']
    $expected.ProbeSha256=$prior.ProbeSha256
    Assert-TrialRenewalDocuments $contract $trust $package.Documents["$nextId.fake-only-trust.json"] $package.Documents["$nextId.fake-only-trust-basis.txt"] $expected
    Assert ($package.Documents.Keys -join ',' -ceq "$nextId.fake-only-trust.json,$nextId.fake-only-trust-basis.txt,$nextId.ExistingTaskRecovery.v2.json,$nextId.ExistingTaskRecovery.v2.sig,TrialContract.json,Plan.sig,Plan.json")
    Assert ($read.Plan.NextId -ceq $nextId -and $read.Plan.Next['TrialContract.json'] -ceq $recovery.NextTrialSha256)
    Assert ($recovery.PriorTrialId -ceq $priorId -and $recovery.PriorTrialSha256 -ceq $historic.PriorTrialSha256)
    Assert ($recovery.RecoveryId -cne $historic.RecoveryId -and (Read-TrialRenewalUtc $recovery.ExpiresUtc) -eq $utc.AddMinutes(5))
    Assert ((Read-TrialRenewalUtc $contract.ExpiresUtc) -eq $utc.AddMinutes(15) -and $recovery.NextTrialExpiresUtc -ceq $contract.ExpiresUtc)
    Assert (!$contract.Scope.Register -and !$contract.Scope.Cleanup -and $contract.Scope.Start -and $contract.Scope.NoAi -and $contract.Scope.NoIpc)
    Assert ($key.VerifyData($package.Documents["$nextId.ExistingTaskRecovery.v2.json"],$package.Documents["$nextId.ExistingTaskRecovery.v2.sig"],
        [Security.Cryptography.HashAlgorithmName]::SHA256,[Security.Cryptography.RSASignaturePadding]::Pss))
    $rejected=$false
    try { New-TrialRotationInputs $prior $historic $identity $preserved $priorHashes $products $priorId $basis $utc $key | Out-Null }
    catch {$rejected=$_.Exception.Message -ceq 'HOLD_ROTATION_INPUTS'}
    Assert $rejected
    'PASS new Trial, signed V2 recovery, plan, UTC windows, ordered publication and consumed-ID rejection'
} finally {$key.Dispose()}
