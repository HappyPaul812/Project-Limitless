#Requires -Version 7.5
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot '../TrialRenewal/TrialRenewalPolicy.ps1')
. (Join-Path $PSScriptRoot 'RotationSignedProducts.ps1')
$legacy=Join-Path $PSScriptRoot '../RecoverySource20261128/DV2ExistingTask20261128/FRetry/Renewal'
Add-Type -Path (Join-Path $legacy 'StoreBase.cs'),(Join-Path $legacy 'TrialRenewalStore.cs'),
    (Join-Path $PSScriptRoot 'ProductionRotationStore.cs') -CompilerOptions '/define:INSTALLER_SIGNING'
function Assert($condition){if(!$condition){throw 'ASSERT'}}
function Reject([scriptblock]$test,[string]$pattern){
    try { & $test | Out-Null } catch {
        if($_.Exception.Message -notlike "*$pattern*"){throw}
        return
    }
    throw 'EXPECTED_REJECTION'
}
class SignedRotationTestStore {
    [hashtable]$InputFiles=@{}
    [System.IO.MemoryStream] ReadSignedRotationArtifact([string]$name){
        return [IO.MemoryStream]::new([byte[]]$this.InputFiles[$name],$false)
    }
}
$id=[Guid]::NewGuid().ToString('N')
$other=[Guid]::NewGuid().ToString('N')
$type=[LimitlessTrialRenewal20261128+Store]
Assert ($type::RotationWorkerMask($id,'Supervisor.exe') -eq 0x1200a9)
Assert ($type::RotationWorkerMask($id,'Limitless.DeploymentAdmin.exe') -eq 0)
Assert ($type::RotationWorkerMask($id,'TrialContract.json') -eq 0x120089)
Assert ($type::RotationWorkerMask($id,"$id.ExistingTaskRecovery.v2.sig") -eq 0x120089)
foreach($forbidden in 'Probe.exe','../Supervisor.exe',"$other.fake-only-trust.json","$id.start-once.approval.json"){
    Reject {$type::RotationWorkerMask($id,$forbidden)} 'HOLD_ROTATION_FILE'
}
'PASS production rotation path and Worker ACL scopes'
$source='a'*40
$fixture=[SignedRotationTestStore]::new()
$manifest=[ordered]@{Schema='LIMITLESS_DISCORD_V2_PRODUCT_SIGNING_MANIFEST_V1';SourceCommit=$source;Results=@()}
foreach($name in 'Supervisor.exe','Limitless.DeploymentAdmin.exe'){
    $bytes=[Text.Encoding]::ASCII.GetBytes("synthetic:"+$name)
    $fixture.InputFiles[$name]=$bytes
    $manifest.Results+=@{Name=$name;Status='PASS';SignTool='PASS';Authenticode='Valid'
        CertificateDerSha256='7dba5310d6ded0035595e5e7ab8b8b73422f2925b49c633426995c322940672c'
        RsaSpkiSha256='2a6d0a7d31e7642df209b6cbe12fa628500663f540eb6bd557cac2aca2d31f7c'
        SignedSha256=(Get-TrialRenewalSha $bytes);SignedBytes=$bytes.Length}
}
function Sync-Manifest {
    $fixture.InputFiles['ProductSigningManifest.json']=[Text.Encoding]::UTF8.GetBytes(($manifest|ConvertTo-Json -Compress -Depth 6))
}
Sync-Manifest
$signatureCalls=[Collections.Generic.List[string]]::new()
$products=Read-RotationSignedProducts $fixture $source {param($name) $signatureCalls.Add($name)}
Assert ($products.Count -eq 2 -and $signatureCalls.Count -eq 2)
Reject {Read-RotationSignedProducts $fixture ('b'*40) {throw 'UNEXPECTED'}} 'HOLD_ROTATION_PRODUCT_MANIFEST'
$fixture.InputFiles['Supervisor.exe'][0] = 12
Reject {Read-RotationSignedProducts $fixture $source {throw 'UNEXPECTED'}} 'HOLD_ROTATION_PRODUCT_SHA'
$fixture.InputFiles['Supervisor.exe'][0] = [byte][char]'s'
Reject {Read-RotationSignedProducts $fixture $source {throw 'AUTHENTICODE_REJECTED'}} 'AUTHENTICODE_REJECTED'
$manifest.Results[1].Name='Probe.exe'
Sync-Manifest
Reject {Read-RotationSignedProducts $fixture $source {}} 'HOLD_ROTATION_PRODUCT_NAMES'
'PASS two-product signed manifest, digest and signature callback checks'
# Validate the isolated host token without opening any production file or account.
$identity=[Security.Principal.WindowsIdentity]::GetCurrent()
try {
    $elevated=([Security.Principal.WindowsPrincipal]::new($identity)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
    if(!$elevated){
        Reject {$type::new($identity.User.Value,'S-1-5-21-1-2-3-4')} 'HOLD_SIGNER_TOKEN'
        'PASS production Store denies this non-elevated token before filesystem access'
    } else {
        'SKIP: live Store constructor deliberately never invoked from an elevated identity by this isolated test'
    }
} finally {$identity.Dispose()}

. (Join-Path $PSScriptRoot 'ProductionTrialRotation.ps1')
$adapter=[ProductionTrialRotation]::new()
$adapter.Staged=[ordered]@{'Supervisor.exe'=[byte[]](11,12,13)}
$expected=[ordered]@{'Supervisor.exe'=(Get-TrialRenewalSha $adapter.Staged['Supervisor.exe'])}
$adapter.AssertStaged($id,$expected)
$adapter.Staged['Supervisor.exe'][0]=99
Reject {$adapter.AssertStaged($id,$expected)} 'HOLD_ROTATION_STAGED_HASH'
$binding=@{WorkerSid='S-1-5-21-1-2-3-4';TaskPath='\LIMITLESS-V2-FAKE-ONLY';TaskArgumentSha=('a'*64);TaskFingerprintSha=('b'*64)}
$snapshot=@{}+$binding
$snapshot.WorkerDisabled=$true;$snapshot.TaskDisabled=$true
$snapshot.Instances=0;$snapshot.RemainingProductProcesses=0;$snapshot.UnresolvedProcessPaths=0
$adapter.Observe={ $snapshot }
$adapter.ReadBackTask($binding)
$snapshot.UnresolvedProcessPaths=1
Reject {$adapter.ReadBackTask($binding)} 'HOLD_ROTATION_NOT_IDLE'
$snapshot.UnresolvedProcessPaths=0
$snapshot.TaskFingerprintSha='c'*64
Reject {$adapter.ReadBackTask($binding)} 'HOLD_ROTATION_TASK_CHANGED'
'PASS production policy adapter binds staged bytes and rejects unsafe Task observations'
