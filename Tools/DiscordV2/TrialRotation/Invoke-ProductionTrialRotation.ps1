#Requires -Version 7.5
param(
    [Parameter(Mandatory)][ValidatePattern('^(?!0{32}$)[a-f0-9]{32}$')][string]$TrialId,
    [ValidateSet('Prepare','Review','Apply','Restore','RecordWrapperHold','AttestHistoricalWrapperHold','AuditPreventionEntry')][string]$Mode='Review',
    [ValidatePattern('^[a-f0-9]{40}$')][string]$SourceCommit,
    [switch]$PreventionTrial,
    [switch]$BatchEvidenceTrial
)
$ErrorActionPreference='Stop'
$hostPath='C:\Program Files\PowerShell\7\pwsh.exe'
if((Get-Process -Id $PID).Path -ine $hostPath -or ![Environment]::Is64BitProcess){throw 'HOLD_ROTATION_HOST'}
$hostSignature=Get-AuthenticodeSignature -LiteralPath $hostPath
if($hostSignature.Status -ne 'Valid' -or $hostSignature.SignerCertificate.Subject -notmatch '(^|,\s*)O=Microsoft Corporation(,|$)'){
    throw 'HOLD_ROTATION_HOST_SIGNATURE'
}
$legacy=Join-Path $PSScriptRoot '../RecoverySource20261128/DV2ExistingTask20261128'
$bindingReader='F:\study\codex\Project-Limitless\Temp\DV2Fix20261128\TaskPrep\Read-TaskWorkerBinding.ps1'
if((Get-FileHash -LiteralPath $bindingReader).Hash -cne 'DECB4BFF132174D1F956F69BCE59BF0031EC0959CCCD560BF8EA2BCEB0F0B23C'){
    throw 'HOLD_ROTATION_BINDING_READER_PIN'
}
$actor=[Security.Principal.WindowsIdentity]::GetCurrent()
try{
    $expected=[Security.Principal.NTAccount]::new([Environment]::MachineName,'windows').Translate([Security.Principal.SecurityIdentifier])
    if(!$actor.User.Equals($expected) -or !([Security.Principal.WindowsPrincipal]::new($actor)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)){
        throw 'HOLD_ROTATION_ADMIN_TOKEN'
    }
    $operatorSid=$actor.User.Value
}finally{$actor.Dispose()}

$inputs=@{
    '../TrialRenewal/TrialRenewalPolicy.ps1'='A2DEB8D60733D753A44CC8AEC7AF68BEDC6107DD22645F037226D3079CE558C2'
    'TrialRotationPolicy.ps1'='32998D0E5DB49C43B4B52F2CE3F777166244FA15ACDB2087DBE11D3575B9ACB8'
    'RotationSignedProducts.ps1'='8A2B0AAE402C2CD94140C84595D97C10DBAD5AAF8A7E1712FC80BFD4D0DD0D81'
    'RotationInputs.ps1'='478C2F326626D07B852769B01DB171A77A0A4DF417B0E32B056FAEB623990469'
    'ProductionTrialRotation.ps1'='374DB6464F9DAB0DFCC4A992EDA0760FEBA9EBAEA553B61C73252C72A86CC985'
    'ProductionRotationStore.cs'='B2BEC548368BB6087F78298847AFE3FE974308706F3DE79ADDA04903604C8238'
    '../RecoverySource20261128/DV2ExistingTask20261128/FRetry/Renewal/StoreBase.cs'='5AFBC264AE81007807DEF77FF495DB74B8C3C2ADF442DAAD183AA135E2041B3A'
    '../RecoverySource20261128/DV2ExistingTask20261128/FRetry/Renewal/TrialRenewalStore.cs'='8B885F5AD62E5E46B4C51AC0F8F833363B52DFBDC6577F9F5D47F22B1A8BDA7C'
    '../RecoverySource20261128/DV2ExistingTask20261128/FRetry/Renewal/ExistingTaskRecoverySignature.ps1'='78F20D1AA736DB595B260965C4147E725FADD239CBC16A7AB5787069F48DFF47'
    '../RecoverySource20261128/DV2ExistingTask20261128/Inspection/Read-ExistingTaskProductFingerprint.ps1'='30A93CC70C3F66DD8A39A9C1792B1AA195BF340D21DF0E7F41E0247E672235DA'
}
foreach($name in $inputs.Keys){
    if((Get-FileHash -LiteralPath (Join-Path $PSScriptRoot $name)).Hash -cne $inputs[$name]){
        throw 'HOLD_ROTATION_ADMIN_SOURCE_PIN'
    }
}

. (Join-Path $PSScriptRoot '../TrialRenewal/TrialRenewalPolicy.ps1')
. (Join-Path $PSScriptRoot 'TrialRotationPolicy.ps1')
. (Join-Path $PSScriptRoot 'RotationSignedProducts.ps1')
. (Join-Path $PSScriptRoot 'RotationInputs.ps1')
. (Join-Path $legacy 'FRetry/Renewal/ExistingTaskRecoverySignature.ps1')
. (Join-Path $PSScriptRoot 'ProductionTrialRotation.ps1')
Add-Type -Path (Join-Path $legacy 'FRetry/Renewal/StoreBase.cs'),(Join-Path $legacy 'FRetry/Renewal/TrialRenewalStore.cs'),
    (Join-Path $PSScriptRoot 'ProductionRotationStore.cs') -CompilerOptions '/define:INSTALLER_SIGNING'

Import-Module -Name (Join-Path $env:windir 'System32/WindowsPowerShell/v1.0/Modules/Microsoft.PowerShell.LocalAccounts/1.0.0.0/Microsoft.PowerShell.LocalAccounts.psd1') -ErrorAction Stop

function Read-NextRotationProducts($Store,[string]$Source,[bool]$SupervisorOnly,[string]$PriorId,[string]$ToolSha) {
    $products=Read-RotationSignedProducts $Store $Source {
        param($name) Assert-RotationProductAuthenticode $name -SupervisorOnly:$SupervisorOnly
    } -SupervisorOnly:$SupervisorOnly
    if($SupervisorOnly){
        $tool=Read-TrialRenewalStream ($Store.ReadRotationActive($PriorId,'Limitless.DeploymentAdmin.exe')) 16777216
        if((Get-TrialRenewalSha $tool) -cne $ToolSha){throw 'HOLD_ROTATION_DEPLOYMENT_ADMIN_PRESERVE'}
        $products['Limitless.DeploymentAdmin.exe']=$tool
    }
    return $products
}

function Read-Binding {
    $rows=@(& $bindingReader)
    if($rows[0] -cne 'PRODUCT_NATIVE_BINDING_LOCAL_VALUES_VERIFIED_ORIGINAL_RECEIPT_UNVERIFIED'){throw 'HOLD_ROTATION_BINDING'}
    $b=$rows[-1]|ConvertFrom-Json
    if(!$b.WorkerDisabled){throw 'HOLD_ROTATION_WORKER_ENABLED'}
    return $b
}
$binding=Read-Binding
$store=[LimitlessTrialRenewal20261128+Store]::new($operatorSid,$binding.Worker)
$adapter=[ProductionTrialRotation]::new()
$adapter.Native=$store
$pin='2a6d0a7d31e7642df209b6cbe12fa628500663f540eb6bd557cac2aca2d31f7c'
try {
    $cert=Get-Item -LiteralPath 'Cert:\LocalMachine\Root\437423567AD4B703578F231E34A06592B38DB4EB'
    try{
        if((Get-TrialRenewalSha $cert.RawData) -cne '7dba5310d6ded0035595e5e7ab8b8b73422f2925b49c633426995c322940672c'){
            throw 'HOLD_ROTATION_CERT_PIN'
        }
        $key=[Security.Cryptography.X509Certificates.RSACertificateExtensions]::GetRSAPublicKey($cert)
        try{
            if(!$key){throw 'HOLD_ROTATION_PUBLIC_KEY'}
            $readback=Join-Path $legacy 'Inspection/Read-ExistingTaskProductFingerprint.ps1'
            $adapter.Observe={
                $b=Read-Binding
                $row=@(& $readback -PriorTaskArgumentSha $plan.TaskArgumentSha -ForProtectedRotation |
                    Where-Object {$_ -cmatch '^TASK_FINGERPRINT_SHA256=[a-f0-9]{64}$'})
                if($row.Count -ne 1){throw 'HOLD_ROTATION_FINGERPRINT'}
                $svc=New-Object -ComObject Schedule.Service
                $svc.Connect()
                $task=$svc.GetFolder('\').GetTask($b.TaskPath.Substring(1))
                $running=@(Get-CimInstance Win32_Process -Filter "Name='Supervisor.exe' OR Name='Probe.exe'")
                [ordered]@{WorkerSid=$b.Worker;TaskPath=$b.TaskPath;TaskArgumentSha=$plan.TaskArgumentSha
                    TaskFingerprintSha=$row[0].Substring('TASK_FINGERPRINT_SHA256='.Length)
                    WorkerDisabled=$b.WorkerDisabled;TaskDisabled=!$task.Enabled;Instances=$task.GetInstances(0).Count
                    SchedulerLastTaskResult=[long]$task.LastTaskResult
                    UnresolvedProcessPaths=@($running|Where-Object {!$_.ExecutablePath}).Count
                    RemainingProductProcesses=@($running|Where-Object {
                        $_.ExecutablePath -ieq (Join-Path $b.CodeRoot 'Supervisor.exe') -or
                        $_.ExecutablePath -ieq (Join-Path $b.CodeRoot 'Probe.exe')
                    }).Count}
            }
            if($Mode -eq 'AuditPreventionEntry'){
                if($TrialId -cne '667769f315f74beb8c6e15b63ee155df'){throw 'HOLD_ENTRY_AUDIT_TRIAL'}
                $now=[DateTimeOffset]::UtcNow
                $head=Read-CommittedHead $store $adapter $TrialId $key $pin $now
                $plan=$head.Plan
                $adapter.ReadBackTask($plan)
                $preserved=$adapter.ReadPreserved($TrialId)
                $bound=$adapter.ReadWrapperBinding($TrialId,$preserved)
                if($bound.InstanceId -cne '53a4f729-682f-4244-8e95-de7274233eb1' -or
                    $bound.ContractSha -cne $plan.Next['TrialContract.json']){throw 'HOLD_ENTRY_AUDIT_INSTANCE'}
                $contractRaw=Read-TrialRenewalStream ($store.ReadRotationActive($TrialId,'TrialContract.json')) 4096
                $contract=Read-TrialRenewalJson $contractRaw
                $approval=Read-TrialRenewalJson (Read-TrialRenewalStream ($store.ReadPreservedRotationApproval($TrialId,'Approval',$false)) 4096)
                $windowRaw=Read-TrialRenewalStream ($store.ReadPreservedRotationApproval($TrialId,'Window',$false)) 4096
                $signature=Read-TrialRenewalStream ($store.ReadPreservedRotationApproval($TrialId,'Signature',$false)) 4096
                if(!$key.VerifyData($windowRaw,$signature,[Security.Cryptography.HashAlgorithmName]::SHA256,
                    [Security.Cryptography.RSASignaturePadding]::Pss)){throw 'HOLD_ENTRY_AUDIT_WINDOW_SIGNATURE'}
                $window=Read-TrialRenewalJson $windowRaw
                $trustName="$TrialId.fake-only-trust.json"
                $basisName="$TrialId.fake-only-trust-basis.txt"
                $trustRaw=Read-TrialRenewalStream ($store.ReadRotationActive($TrialId,$trustName)) 4096
                $basis=Read-TrialRenewalStream ($store.ReadRotationActive($TrialId,$basisName)) 16384
                $trust=Read-TrialRenewalJson $trustRaw
                if($contract.TrialId -cne $TrialId -or $contract.FakeOnlyIsolation.TrustEvidenceSha256 -cne (Get-TrialRenewalSha $trustRaw) -or
                    $trust.BasisSha256 -cne (Get-TrialRenewalSha $basis) -or !([Text.Encoding]::UTF8.GetString($basis)).StartsWith(
                        "DISCORD_V2_FAKE_ONLY_PREVENTION_V1`nFOREIGN_HANDLE_COVERAGE_UNKNOWN`nABNORMAL_IMMEDIATE_CLEANUP_NOT_GUARANTEED`n",[StringComparison]::Ordinal)){
                    throw 'HOLD_ENTRY_AUDIT_PREVENTION_BINDING'
                }
                if($window.Profile -cne 'DISCORD_V2_FAKE_ONLY_EXECUTION_V2' -or
                    $window.TrialContractSha256 -cne $bound.ContractSha -or $window.OperationApprovalSha256 -cne $bound.ApprovalSha -or
                    $window.SupervisorSha256 -cne $plan.Next['Supervisor.exe'] -or $contract.SupervisorSha256 -cne $window.SupervisorSha256 -or
                    $window.ProbeSha256 -cne $preserved['Probe.exe'] -or $contract.ProbeSha256 -cne $window.ProbeSha256 -or
                    $window.Mode -cne 'FAKE_ONLY' -or !$window.NoAi -or !$window.NoIpc){
                    throw 'HOLD_ENTRY_AUDIT_SIGNATURE_BINDING'
                }
                $at=[DateTimeOffset]::Parse('2026-12-05T09:23:32.4517963Z')
                if((Read-TrialRenewalUtc $window.NotBeforeUtc) -gt $at -or (Read-TrialRenewalUtc $window.ExpiresUtc) -le $at -or
                    (Read-TrialRenewalUtc $approval.ExpiresUtc) -le $at -or (Read-TrialRenewalUtc $trust.ExpiresUtc) -le $at -or
                    (Read-TrialRenewalUtc $contract.ExpiresUtc) -le $at){throw 'HOLD_ENTRY_AUDIT_HISTORICAL_TIME'}
                [ordered]@{TrialId=$TrialId;ReceiptInstance=$bound.InstanceId;EvidenceAtUtc=$at;PreventionBinding='PASS';
                    SignedWindowAndConsumption='PASS';ProtectedInstalledImageHashes='PASS';HistoricalWindow='PASS';
                    ActualWorkerAuthorization='NOT_OBSERVED';Writes=0} | ConvertTo-Json -Compress
                return
            }
            if($Mode -in @('RecordWrapperHold','AttestHistoricalWrapperHold')){
                $currentRaw=Read-TrialRenewalStream ($store.ReadRotationActive($TrialId,'TrialContract.json')) 4096
                $current=Read-TrialRenewalJson $currentRaw
                if($current.TrialId -cne $TrialId){throw 'HOLD_WRAPPER_ACTIVE_TRIAL'}
                $head=Read-CommittedHead $store $adapter $TrialId $key $pin ([DateTimeOffset]::UtcNow)
                $plan=$head.Plan
                $hashes=$adapter.ReadPreservedInputs($TrialId)
                $record=$adapter.ReadWrapperBinding($TrialId,$hashes)
                if($record.ContractSha -cne (Get-TrialRenewalSha $currentRaw) -or
                    $record.Fingerprint -cne $plan.TaskFingerprintSha){throw 'HOLD_WRAPPER_ACTIVE_BINDING'}
                $adapter.ReadBackTask($plan)
                $snapshot=& $adapter.Observe
                $record.Schema='LIMITLESS_V2_WRAPPER_HOLD_V1'
                $record.Origin=if($Mode -eq 'RecordWrapperHold'){'AutomaticWrapper'}else{'OperatorAttestedHistorical'}
                $record.Reason='HOLD_EXECUTION_DRAIN_OR_FINAL_EVIDENCE'
                $record.ControllerExit=0
                $record.SchedulerLastTaskResult=$snapshot.SchedulerLastTaskResult
                $record.RecordedUtc=[DateTimeOffset]::UtcNow.ToString('o')
                $expected=$adapter.ReadWrapperBinding($TrialId,$hashes)
                Assert-WrapperHoldRecord $record $expected
                if($Mode -eq 'AttestHistoricalWrapperHold'){
                    if((Read-Host '실제 이전 출력에서 관리자 0 및 최종 증거 대기 HOLD를 확인하고 별도 승인 후 ATTEST-HISTORICAL-WRAPPER-HOLD 입력') -cne 'ATTEST-HISTORICAL-WRAPPER-HOLD'){
                        throw 'HOLD_WRAPPER_ATTESTATION_APPROVAL'
                    }
                }
                $adapter.ReadBackTask($plan)
                $again=$adapter.ReadPreservedInputs($TrialId)
                foreach($name in $hashes.Keys){if($hashes[$name] -cne $again[$name]){throw 'HOLD_WRAPPER_INPUT_CHANGED'}}
                Assert-WrapperHoldRecord $record ($adapter.ReadWrapperBinding($TrialId,$again))
                $store.WriteWrapperHold($TrialId,[Text.Encoding]::UTF8.GetBytes(($record | ConvertTo-Json -Compress)))
                $null=$adapter.ReadPreserved($TrialId)
                'PROTECTED_WRAPPER_HOLD_RECORDED'
                return
            }
            if($Mode -eq 'Prepare'){
                $registeredId='deef7539de5b4efcb30e062f9b734342'
                $priorHashes=[ordered]@{}
                $priorRaw=Read-TrialRenewalStream ($store.ReadRotationActive($TrialId,'TrialContract.json')) 4096
                $priorHashes['TrialContract.json']=Get-TrialRenewalSha $priorRaw
                $prior=Read-TrialRenewalJson $priorRaw
                $priorId=$prior.TrialId
                if($priorId -cnotmatch '^(?!0{32}$)[a-f0-9]{32}$' -or $priorId -ceq $TrialId -or (Read-TrialRenewalUtc $prior.ExpiresUtc) -gt [DateTimeOffset]::UtcNow){
                    throw 'HOLD_ROTATION_PRIOR_TRIAL_LIVE_OR_CHANGED'
                }
                foreach($name in 'Supervisor.exe','Limitless.DeploymentAdmin.exe'){
                    $priorHashes[$name]=Get-TrialRenewalSha (Read-TrialRenewalStream ($store.ReadRotationActive($TrialId,$name)) 16777216)
                }
                $supervisorOnly=$priorId -cne $registeredId
                $oldHead=$null
                if($supervisorOnly){
                    $oldHead=Read-CommittedHead $store $adapter $priorId $key $pin ([DateTimeOffset]::UtcNow)
                    $oldRaw=Read-TrialRenewalStream ($store.ReadRotationActive($priorId,"$priorId.ExistingTaskRecovery.v2.json")) 8192
                    $oldSig=Read-TrialRenewalStream ($store.ReadRotationActive($priorId,"$priorId.ExistingTaskRecovery.v2.sig")) 4096
                    if((Get-TrialRenewalSha $oldRaw) -cne $oldHead.Plan.Next["$priorId.ExistingTaskRecovery.v2.json"] -or
                        (Get-TrialRenewalSha $oldSig) -cne $oldHead.Plan.Next["$priorId.ExistingTaskRecovery.v2.sig"]){
                        throw 'HOLD_ROTATION_PRIOR_RECOVERY_BYTES'
                    }
                }else{
                    $oldRaw=Read-TrialRenewalStream ($store.ReadExistingTaskRecovery('ExistingTaskRecovery.v1.json')) 8192
                    $oldSig=Read-TrialRenewalStream ($store.ReadExistingTaskRecovery('ExistingTaskRecovery.v1.sig')) 4096
                }
                $old=Read-TrialRenewalJson $oldRaw
                $historic=Read-TrialRenewalUtc $old.IssuedUtc
                $null=Assert-ExistingTaskRecoverySignature $oldRaw $oldSig $key $pin $old $historic
                if($supervisorOnly -and ($old.PriorTrialId -cne $registeredId -or
                    $old.PriorTrialSha256 -cne $oldHead.Plan.TaskArgumentSha -or
                    $old.TaskFingerprintSha256 -cne $oldHead.Plan.TaskFingerprintSha)){
                    throw 'HOLD_ROTATION_PRIOR_TASK_CHAIN'
                }
                if((Read-TrialRenewalUtc $old.ExpiresUtc) -gt [DateTimeOffset]::UtcNow -or
                    $old.TrialId -cne $priorId -or $old.NextTrialSha256 -cne $priorHashes['TrialContract.json'] -or
                    $old.NextSupervisorSha256 -cne $priorHashes['Supervisor.exe'] -or
                    $old.WorkerSid -cne $binding.Worker -or $old.TaskPath -cne $binding.TaskPath -or
                    $old.CodeRoot -cne $binding.CodeRoot -or $old.EvidenceRoot -cne $binding.EvidenceRoot){
                    throw 'HOLD_ROTATION_HISTORIC_READBACK'
                }
                $plan=@{WorkerSid=$binding.Worker;TaskPath=$binding.TaskPath;TaskArgumentSha=$old.PriorTrialSha256;TaskFingerprintSha=$old.TaskFingerprintSha256}
                $adapter.ReadBackTask($plan)
                $preserved=$adapter.ReadPreserved($priorId)
                $products=Read-NextRotationProducts $store $SourceCommit $supervisorOnly $priorId $priorHashes['Limitless.DeploymentAdmin.exe']
                $store.CheckRotationPaths($TrialId)
                if($PreventionTrial -and $BatchEvidenceTrial){throw 'HOLD_ROTATION_PROFILE_MIX'}
                if($BatchEvidenceTrial -and (Read-Host 'B2 FAKE_ONLY 잔여 위험 승인 후 APPROVE-FAKE-ONLY-B2 입력') -cne 'APPROVE-FAKE-ONLY-B2'){
                    throw 'HOLD_ROTATION_B2_APPROVAL'
                }
                if($PreventionTrial -and (Read-Host '외부 HANDLE 관측 불완전 및 비정상 종료 즉시 정리 미보장 수용 후 APPROVE-FAKE-ONLY-PREVENTION-V1 입력') -cne 'APPROVE-FAKE-ONLY-PREVENTION-V1'){
                    throw 'HOLD_PREVENTION_TRIAL_APPROVAL'
                }
                $basis=Read-Host '동일 SID 비신뢰 코드·자격 증명 공유·다른 실행기 검토 및 잔여 위험 승인 근거를 32~2000자로 입력'
                if($basis.Trim().Length -lt 32 -or $basis.Length -gt 2000){throw 'HOLD_ROTATION_BASIS'}
                if((Read-Host '별도 Trial 입력 발급 승인 후 ISSUE-PROTECTED-TRIAL-INPUTS 입력') -cne 'ISSUE-PROTECTED-TRIAL-INPUTS'){
                    throw 'HOLD_ROTATION_ISSUE_APPROVAL'
                }
                $adapter.ReadBackTask($plan)
                $adapter.Match($TrialId,$priorHashes)
                $adapter.AssertPreserved($priorId,$preserved)
                $identity=@{WorkerSid=$binding.Worker;TaskPath=$binding.TaskPath;CodeRoot=$binding.CodeRoot;EvidenceRoot=$binding.EvidenceRoot}
                $private=Get-Item -LiteralPath 'Cert:\LocalMachine\My\437423567AD4B703578F231E34A06592B38DB4EB'
                try{
                    $issued=[DateTimeOffset]::UtcNow
                    if((Get-TrialRenewalSha $private.RawData) -cne (Get-TrialRenewalSha $cert.RawData) -or
                        $issued.UtcDateTime -lt $private.NotBefore.ToUniversalTime() -or $issued.AddMinutes(15).UtcDateTime -ge $private.NotAfter.ToUniversalTime()){
                        throw 'HOLD_ROTATION_ISSUANCE_CERT'
                    }
                    $signer=[Security.Cryptography.X509Certificates.RSACertificateExtensions]::GetRSAPrivateKey($private)
                    try{
                        if(!$signer){throw 'HOLD_ROTATION_PRIVATE_KEY'}
                        $package=New-TrialRotationInputs $prior $old $identity $preserved $priorHashes $products $TrialId $basis $issued $signer -PreventionTrial:$PreventionTrial -BatchEvidenceTrial:$BatchEvidenceTrial
                        $null=Read-TrialRotationPlan $adapter $package.PlanRaw $package.Documents['Plan.sig'] $key $pin ([DateTimeOffset]::UtcNow)
                        $ordered=[string[]]@($package.Documents.Keys)
                        $contents=[byte[][]]::new($ordered.Length)
                        for($i=0;$i -lt $ordered.Length;$i++){$contents[$i]=$package.Documents[$ordered[$i]]}
                        $store.PublishRotationIncoming($TrialId,$ordered,$contents,$package.Deadline)
                        foreach($name in $ordered){
                            $bytes=Read-TrialRenewalStream ($store.ReadRotationIncoming($TrialId,$name))
                            if((Get-TrialRenewalSha $bytes) -cne (Get-TrialRenewalSha $package.Documents[$name])){
                                throw 'HOLD_ROTATION_INPUT_READBACK'
                            }
                        }
                        'TRIAL_ROTATION_INPUTS_ISSUED_NO_PRODUCT_REPLACEMENT'
                        "NEXT_TRIAL_ID=$TrialId"
                        "RECOVERY_EXPIRES_UTC=$($package.Deadline.ToString('o'))"
                        return
                    }finally{if($signer){$signer.Dispose()}}
                }finally{$private.Dispose()}
            }
            if($Mode -eq 'Restore'){
                $raw=Read-TrialRenewalStream ($store.ReadRotationJournal($TrialId,'Plan.json')) 8192
                $sig=Read-TrialRenewalStream ($store.ReadRotationJournal($TrialId,'Plan.sig')) 4096
            }else{
                $raw=Read-TrialRenewalStream ($store.ReadRotationIncoming($TrialId,'Plan.json')) 8192
                $sig=Read-TrialRenewalStream ($store.ReadRotationIncoming($TrialId,'Plan.sig')) 4096
            }
            $verified=Read-TrialRotationPlan $adapter $raw $sig $key $pin ([DateTimeOffset]::UtcNow) -RecoveryRead:($Mode -eq 'Restore')
            $plan=$verified.Plan
            if($plan.NextId -cne $TrialId -or $binding.Worker -cne $plan.WorkerSid -or $binding.TaskPath -cne $plan.TaskPath){
                throw 'HOLD_ROTATION_OBSERVED_ID'
            }
            $observation=& $adapter.Observe
            $adapter.ReadBackTask($plan)
            if($Mode -eq 'Restore'){
                if((Read-Host '별도 복구 승인 후 RESTORE-UNCOMMITTED-TRIAL 입력') -cne 'RESTORE-UNCOMMITTED-TRIAL'){throw 'HOLD_ROTATION_RESTORE_APPROVAL'}
                $adapter.ReadBackTask($plan)
                $store.ReopenUncommittedRotation($plan.Prior['TrialContract.json'],$TrialId)
                $adapter.Restore($plan)
                $adapter.AssertPreserved($plan.PriorId,$plan.Preserved)
                'TRIAL_ROTATION_PRIOR_RESTORED_NO_TASK_EXECUTION'
                return
            }
            $baseline=Read-TrialRenewalJson (Read-TrialRenewalStream ($store.ReadRotationActive($TrialId,'TrialContract.json')) 4096)
            if($baseline.TrialId -cne $plan.PriorId -or (Read-TrialRenewalUtc $baseline.ExpiresUtc) -gt (Read-TrialRenewalUtc $plan.IssuedUtc)){
                throw 'HOLD_ROTATION_PRIOR_TRIAL_LIVE_OR_CHANGED'
            }
            $supervisorOnly=$plan.PriorId -cne 'deef7539de5b4efcb30e062f9b734342'
            if($supervisorOnly){
                $null=Read-CommittedHead $store $adapter $plan.PriorId $key $pin ([DateTimeOffset]::UtcNow)
                if($plan.Prior['Limitless.DeploymentAdmin.exe'] -cne $plan.Next['Limitless.DeploymentAdmin.exe']){
                    throw 'HOLD_ROTATION_DEPLOYMENT_ADMIN_PRESERVE'
                }
            }
            $adapter.Staged=Read-NextRotationProducts $store $SourceCommit $supervisorOnly $plan.PriorId $plan.Prior['Limitless.DeploymentAdmin.exe']
            foreach($name in $verified.New){
                if(!$adapter.Staged.Contains($name)){
                    $adapter.Staged[$name]=Read-TrialRenewalStream ($store.ReadRotationIncoming($TrialId,$name))
                }
            }
            $newTrial=Read-TrialRenewalJson $adapter.Staged['TrialContract.json']
            $trust=Read-TrialRenewalJson $adapter.Staged["$TrialId.fake-only-trust.json"]
            $identity=@{TrialId=$TrialId;SupervisorSha256=$plan.Next['Supervisor.exe'];ProbeSha256=$plan.Preserved['Probe.exe']
                WorkerSid=$binding.Worker;TaskPath=$binding.TaskPath;CodeRoot=$binding.CodeRoot;EvidenceRoot=$binding.EvidenceRoot}
            Assert-TrialRenewalDocuments $newTrial $trust $adapter.Staged["$TrialId.fake-only-trust.json"] $adapter.Staged["$TrialId.fake-only-trust-basis.txt"] $identity
            if($newTrial.Scope.Start -cne $true -or $newTrial.Scope.Register -cne $false -or $newTrial.Scope.Cleanup -cne $false -or
                (Read-TrialRenewalUtc $newTrial.ExpiresUtc) -le [DateTimeOffset]::UtcNow){
                throw 'HOLD_ROTATION_NEXT_SCOPE_OR_EXPIRY'
            }
            $recoveryRaw=$adapter.Staged["$TrialId.ExistingTaskRecovery.v2.json"]
            $recoverySig=$adapter.Staged["$TrialId.ExistingTaskRecovery.v2.sig"]
            if(!$key.VerifyData($recoveryRaw,$recoverySig,[Security.Cryptography.HashAlgorithmName]::SHA256,
                [Security.Cryptography.RSASignaturePadding]::Pss)){throw 'HOLD_ROTATION_RECOVERY_SIGNATURE'}
            $recovery=Read-TrialRenewalJson $recoveryRaw
            if($recovery.Profile -cne 'DISCORD_V2_EXISTING_TASK_RECOVERY_V2' -or $recovery.TrialId -cne $TrialId -or
                $recovery.PriorTrialId -cne 'deef7539de5b4efcb30e062f9b734342' -or $recovery.PriorTrialSha256 -cne $plan.TaskArgumentSha -or
                $recovery.TaskFingerprintSha256 -cne $plan.TaskFingerprintSha -or
                $recovery.NextTrialSha256 -cne $plan.Next['TrialContract.json'] -or
                $recovery.NextSupervisorSha256 -cne $plan.Next['Supervisor.exe'] -or
                $recovery.ProbeSha256 -cne $plan.Preserved['Probe.exe'] -or
                $recovery.WorkerSid -cne $binding.Worker -or $recovery.TaskPath -cne $binding.TaskPath -or
                $recovery.CodeRoot -cne $binding.CodeRoot -or $recovery.EvidenceRoot -cne $binding.EvidenceRoot -or
                $recovery.NextTrialExpiresUtc -cne $newTrial.ExpiresUtc -or
                (Read-TrialRenewalUtc $recovery.ExpiresUtc) -le [DateTimeOffset]::UtcNow.AddSeconds(110)){
                throw 'HOLD_ROTATION_RECOVERY_READINESS'
            }
            $adapter.AssertBaseline($observation,$plan)
            $adapter.AssertStaged($TrialId,$plan.Next)
            $adapter.AssertNewPathsAbsent($TrialId)
            if($Mode -eq 'Review'){'TRIAL_ROTATION_REVIEW_PASS_NO_WRITES';return}
            if((Read-Host '별도 교체 승인 후 APPLY-PROTECTED-TRIAL-ROTATION 입력') -cne 'APPLY-PROTECTED-TRIAL-ROTATION'){
                throw 'HOLD_ROTATION_APPLY_APPROVAL'
            }
            Invoke-TrialRotationCommit $adapter $observation $raw $sig $key $pin { [DateTimeOffset]::UtcNow }
        }finally{if($key){$key.Dispose()}}
    }finally{$cert.Dispose()}
}finally{$store.Dispose()}
