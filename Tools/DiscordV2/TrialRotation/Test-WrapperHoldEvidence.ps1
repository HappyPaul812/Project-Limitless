#Requires -Version 7.5
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot '../TrialRenewal/TrialRenewalPolicy.ps1')
. (Join-Path $PSScriptRoot 'TrialRotationPolicy.ps1')
. (Join-Path $PSScriptRoot 'ProductionTrialRotation.ps1')
class WrapperTestStore {
    [hashtable]$Files=@{}
    [string]$Legacy=''
    [IO.MemoryStream] Open([string]$key){return [IO.MemoryStream]::new([Text.Encoding]::UTF8.GetBytes($this.Files[$key]))}
    [IO.MemoryStream] ReadPreservedRotationApproval([string]$id,[string]$name,[bool]$pending){return $this.Open($name)}
    [IO.MemoryStream] ReadOriginalConsumption([string]$id){return $this.Open('Ledger')}
    [IO.MemoryStream] ReadRotationStartIntent([string]$id){return $this.Open('Intent')}
    [IO.MemoryStream] ReadRotationInstance([string]$id){return $this.Open('Instance')}
    [IO.MemoryStream] ReadCode([string]$name){return $this.Open('Probe')}
    [IO.MemoryStream] ReadWrapperHold([string]$id){if($this.Files.ContainsKey('Wrapper')){return $this.Open('Wrapper')};return $null}
    [string] HashRotationHoldEvidence([string]$id,[bool]$valid){
        if(!$valid -and !$this.Legacy){throw 'HOLD_ROTATION_HOLD_EVIDENCE_MISSING'}
        return $this.Legacy
    }
}
function Reject([scriptblock]$Action,[string]$ExpectedFailure){
    try{& $Action | Out-Null}catch{
        if($_.Exception.Message.Contains($ExpectedFailure,[StringComparison]::Ordinal)){return}
        throw
    }
    throw "UNEXPECTED_ACCEPT $ExpectedFailure"
}
$id='e0e64d8903164cadb19d4b44434a5c05'
$approvalId='b'*32
$contract='c'*64
$intent=[ordered]@{TrialId=$id;ApprovalId=$approvalId;ContractSha=$contract;Fingerprint=('d'*64);Status='START_CONSUMED'}
$native=[WrapperTestStore]::new()
$native.Files=@{Approval=(@{TrialId=$id;ApprovalId=$approvalId;ContractSha=$contract;Operation='--start-once'}|ConvertTo-Json -Compress);
    Window='window';Signature='signature';Probe='probe';Intent=($intent|ConvertTo-Json -Compress)}
$native.Files.Ledger=$approvalId+"`n"+(Get-TrialRenewalSha ([Text.Encoding]::UTF8.GetBytes('window')))+"`n"
$instance=[ordered]@{}+$intent
$instance.Status='INSTANCE_RETURNED'
$instance.Instance='7b0ff61d-edae-41c3-bb96-c9947d18d89b'
$native.Files.Instance=$instance | ConvertTo-Json -Compress
$adapter=[ProductionTrialRotation]::new()
$adapter.Native=$native
Reject {$adapter.ReadPreserved($id)} 'HOLD_ROTATION_HOLD_EVIDENCE_MISSING'
$native.Legacy='a'*64
if($adapter.ReadPreserved($id).FailureEvidence -cne $native.Legacy){throw 'LEGACY_DIGEST_CHANGED'}
$native.Legacy=''
$binding=$adapter.ReadWrapperBinding($id,$adapter.ReadPreservedInputs($id))
$record=[ordered]@{}+$binding
$record.Schema='LIMITLESS_V2_WRAPPER_HOLD_V1'
$record.Origin='OperatorAttestedHistorical'
$record.Reason='HOLD_EXECUTION_DRAIN_OR_FINAL_EVIDENCE'
$record.ControllerExit=0
$record.SchedulerLastTaskResult=81
$record.RecordedUtc=[DateTimeOffset]::UtcNow.AddSeconds(-1).ToString('o')
$native.Files.Wrapper=$record | ConvertTo-Json -Compress
$expected=$adapter.ReadPreserved($id)
$adapter.AssertPreserved($id,$expected)
'PASS wrapper-only failure evidence and legacy compatibility'
$now=[DateTimeOffset]::UtcNow
$nextId='f'*32
$prior=[ordered]@{'TrialContract.json'=$contract;'Supervisor.exe'=('e'*64);'Limitless.DeploymentAdmin.exe'=('6'*64)}
$next=[ordered]@{}+$prior
$next['TrialContract.json']='7'*64
foreach($suffix in 'fake-only-trust.json','fake-only-trust-basis.txt','ExistingTaskRecovery.v2.json','ExistingTaskRecovery.v2.sig'){
    $next["$nextId.$suffix"]='8'*64
}
$plan=[ordered]@{Profile='DISCORD_V2_PROTECTED_TRIAL_ROTATION_V1';PriorId=$id;NextId=$nextId;
    IssuedUtc=$now.AddSeconds(-1).ToString('o');ExpiresUtc=$now.AddMinutes(2).ToString('o');
    WorkerSid='S-1-5-21-1-2-3-1001';TaskPath='\LIMITLESS-V2-FAKE-ONLY';TaskFingerprintSha=('d'*64);TaskArgumentSha=('9'*64);
    Prior=$prior;Next=$next;Preserved=$expected}
$signer=[Security.Cryptography.RSA]::Create(2048)
try{
    $pin=Get-TrialRenewalSha ($signer.ExportSubjectPublicKeyInfo())
    $raw=[Text.Encoding]::UTF8.GetBytes(($plan | ConvertTo-Json -Depth 6 -Compress))
    $signature=$signer.SignData($raw,[Security.Cryptography.HashAlgorithmName]::SHA256,[Security.Cryptography.RSASignaturePadding]::Pss)
    $rotation=Read-TrialRotationPlan $adapter $raw $signature $signer $pin $now
    if($rotation.Plan.NextId -cne $nextId -or 'Supervisor.exe' -cin $rotation.Writes){throw 'WRAPPER_ROTATION_PLAN_ACCEPTANCE'}
    'PASS signed wrapper-backed plan with unchanged Supervisor'
}finally{$signer.Dispose()}
foreach($name in 'TrialId','ApprovalId','InstanceSha','ConsumptionSha'){
    $original=$record[$name]
    $record[$name]='0'*$original.Length
    $native.Files.Wrapper=$record | ConvertTo-Json -Compress
    Reject {$adapter.ReadPreserved($id)} $(if($name -eq 'TrialId'){'HOLD_HISTORICAL_WRAPPER_SCOPE'}else{'HOLD_WRAPPER_RECORD_BINDING'})
    $record[$name]=$original
}
$native.Files.Wrapper=$record | ConvertTo-Json -Compress
$original=$native.Files.Ledger
$native.Files.Ledger='reused-approval'
Reject {$adapter.ReadPreserved($id)} 'HOLD_ROTATION_PRESERVED_EVIDENCE'
$native.Files.Ledger=$original
$record.RecordedUtc=[DateTimeOffset]::UtcNow.AddSeconds(-3).ToString('o')
$native.Files.Wrapper=$record | ConvertTo-Json -Compress
Reject {$adapter.AssertPreserved($id,$expected)} 'HOLD_ROTATION_PRESERVED_EVIDENCE'
'PASS altered receipt, consumed approval and post-plan replacement rejection'
'WRAPPER_HOLD_TARGETS_PASS'
