#Requires -Version 7.5
param([switch]$EntrypointOnly)
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot '../TrialRenewal/TrialRenewalPolicy.ps1')
. (Join-Path $PSScriptRoot 'TrialRotationPolicy.ps1')
. (Join-Path $PSScriptRoot 'RotationInputs.ps1')
. (Join-Path $PSScriptRoot '../RecoverySource20261128/DV2ExistingTask20261128/FRetry/Renewal/ExistingTaskRecoverySignature.ps1')

if($EntrypointOnly){
    . (Join-Path $PSScriptRoot 'RotationSignedProducts.ps1')
    $path=Join-Path $PSScriptRoot 'Invoke-ProductionTrialRotation.ps1'
    $tokens=$null
    $errors=$null
    $ast=[System.Management.Automation.Language.Parser]::ParseFile($path,[ref]$tokens,[ref]$errors)
    if($errors){throw 'HOLD_ROTATION_ENTRYPOINT_PARSE'}
    $local=@($ast.FindAll({param($node)
        $node -is [System.Management.Automation.Language.FunctionDefinitionAst]
    },$true)|ForEach-Object Name)
    $commands=@($ast.FindAll({param($node)
        $node -is [System.Management.Automation.Language.CommandAst]
    },$true)|ForEach-Object {$_.GetCommandName()}|Where-Object {$_ -and $_ -ne '.'})
    foreach($name in $commands){
        if($name -notin $local -and !(Get-Command -Name $name -ErrorAction SilentlyContinue)){
            throw "HOLD_ROTATION_ENTRYPOINT_UNBOUND $name"
        }
    }
    $headCalls=@($commands | Where-Object {$_ -ceq 'Read-CommittedHead'})
    if($headCalls.Count -ne 2){throw 'HOLD_ROTATION_ENTRYPOINT_HEAD_CALLS'}
    'PASS production entrypoint resolves commands and binds both committed-head reads'
    return
}

class RolloverStore {
    [hashtable] $Files=@{}
    [hashtable] $Control=@{}
    [Collections.Generic.List[string]] $Changes=[Collections.Generic.List[string]]::new()
    [bool]$Committed
    [void] AssertPreserved([string]$id,[object]$expected){
        if($this.Control['PreservedId'] -cne $id -or $this.Control['StartIntent'] -cne $expected.StartIntent){
            throw 'MOCK_PRIOR_EVIDENCE'
        }
    }
    [void] AssertBaseline([object]$observed,[object]$plan){ $this.Match($plan.NextId,$plan.Prior) }
    [void] AssertStaged([string]$id,[object]$expected){}
    [void] AssertNewPathsAbsent([string]$id){}
    [void] Begin([string]$prior,[string]$id,[byte[]]$raw,[byte[]]$signature,[DateTimeOffset]$expires){}
    [void] Replace([string]$name,[string]$prior,[string]$next,[DateTimeOffset]$expires){
        if($this.Files[$name] -cne $prior){throw 'MOCK_PRIOR_CHANGED'}
        $this.Files[$name]=$next
        $this.Changes.Add($name)
    }
    [void] ActivateNew([string]$name,[string]$next,[DateTimeOffset]$expires){
        $this.Files.Add($name,$next)
        $this.Changes.Add($name)
    }
    [void] Match([string]$id,[object]$expected){
        foreach($name in $expected.Keys){
            if($this.Files[$name] -cne $expected[$name]){throw 'MOCK_ACTIVE_HEAD_CHANGED'}
        }
    }
    [void] AssertActivated([object]$observed,[object]$plan){$this.Match($plan.NextId,$plan.Next)}
    [void] Commit([string]$sha,[DateTimeOffset]$expires){$this.Committed=$true}
    [void] Restore([object]$plan){throw 'UNEXPECTED_RESTORE'}
    [IO.MemoryStream] ReadActiveRotationProof([string]$id,[string]$leaf){
        return [IO.MemoryStream]::new([byte[]]$this.Control["$id.$leaf"],$false)
    }
}
function Assert($value){if(!$value){throw 'ASSERT'}}
function Reject([scriptblock]$script,[string]$pattern){
    try{& $script|Out-Null}catch{if($_.Exception.Message -cne $pattern){throw};return}
    throw 'EXPECTED_REJECTION'
}
$key=[Security.Cryptography.RSA]::Create(2048)
try{
    $first='deef7539de5b4efcb30e062f9b734342'
    $second='22222222222222222222222222222222'
    $third='33333333333333333333333333333333'
    $now=[DateTimeOffset]::new(2026,12,5,2,0,0,[TimeSpan]::Zero)
    $previousTime=$now.AddHours(-1)
    $pin=Get-TrialRenewalSha ($key.ExportSubjectPublicKeyInfo())
    $scope=@{WorkerSid='S-1-5-21-1-2-3-4';TaskPath='\LIMITLESS-V2-FAKE-ONLY';CodeRoot='X:\Code';EvidenceRoot='X:\Evidence'}
    $tool=[byte[]](7,8,9)
    $priorHashes=[ordered]@{'TrialContract.json'=('a'*64);'Supervisor.exe'=('b'*64);'Limitless.DeploymentAdmin.exe'=(Get-TrialRenewalSha $tool)}
    $preserved=[ordered]@{}
    foreach($name in 'PendingApproval','PendingWindow','PendingSignature','InstalledApproval','InstalledWindow',
        'InstalledSignature','StartConsumption','StartIntent','FailureEvidence','Probe.exe'){$preserved[$name]='d'*64}
    $legacy=[ordered]@{TrialId=$first;Profile='DISCORD_V2_EXISTING_TASK_RECOVERY_V1'
        PriorTrialSha256=('e'*64);NextTrialSha256=$priorHashes['TrialContract.json'];PriorSupervisorSha256=('f'*64)
        NextSupervisorSha256=$priorHashes['Supervisor.exe'];ProbeSha256=$preserved['Probe.exe']
        WorkerSid=$scope.WorkerSid;TaskPath=$scope.TaskPath;CodeRoot=$scope.CodeRoot;EvidenceRoot=$scope.EvidenceRoot
        TaskFingerprintSha256=('2'*64);RegisterIntentSha256=('3'*64);HoldEvidenceSha256=('4'*64)
        PriorConsumptionSha256=('5'*64);RegistrationDiagnosticSha256=('6'*64);PriorApprovalId=('1'*32)
        RecoveryId=('7'*32);IssuedUtc=$previousTime.AddHours(-1).ToString('o')
        ExpiresUtc=$previousTime.AddMinutes(-55).ToString('o');NextTrialExpiresUtc=$previousTime.AddMinutes(-45).ToString('o')}
    $basis='SYNTHETIC ONLY. Dedicated scope reviewed for test fixture.'
    $prior=New-TrialRotationInputs @{TrialId=$first;ProbeSha256=$preserved['Probe.exe']} $legacy $scope $preserved $priorHashes (
        @{'Supervisor.exe'=[byte[]](1,2,3);'Limitless.DeploymentAdmin.exe'=$tool}) $second $basis $previousTime $key

    $s=[RolloverStore]::new()
    foreach($name in $prior.Plan.Next.Keys){$s.Files[$name]=$prior.Plan.Next[$name]}
    $s.Control.PreservedId=$first; $s.Control.StartIntent=$preserved.StartIntent
    $s.Control["$second.plan.json"]=$prior.PlanRaw
    $s.Control["$second.plan.sig"]=$prior.Documents['Plan.sig']
    $hash=Get-TrialRenewalSha $prior.PlanRaw
    $marker=[Text.Encoding]::ASCII.GetBytes("$hash`n$($previousTime.ToString('o'))`n")
    $s.Control["$second.commit"]=$marker
    $head=Read-CommittedHead $s $s $second $key $pin $now
    Assert ($head.Plan.NextId -ceq $second)
    $s.Control["$second.commit"]=[Text.Encoding]::ASCII.GetBytes("changed`n")
    Reject {Read-CommittedHead $s $s $second $key $pin $now} 'HOLD_ROTATION_ACTIVE_HEAD_COMMIT'
    $s.Control["$second.commit"]=$marker
    'PASS expired committed predecessor accepted as history and modified commit rejected'

    $v2=Read-TrialRenewalJson $prior.Documents["$second.ExistingTaskRecovery.v2.json"]
    $null=Assert-ExistingTaskRecoverySignature $prior.Documents["$second.ExistingTaskRecovery.v2.json"] (
        $prior.Documents["$second.ExistingTaskRecovery.v2.sig"]) $key $pin $v2 $previousTime
    $secondPreserved=[ordered]@{}
    foreach($name in $preserved.Keys){$secondPreserved[$name]=$preserved[$name]}
    $secondPreserved.StartIntent='8'*64
    $s.Control.PreservedId=$second; $s.Control.StartIntent=$secondPreserved.StartIntent
    $activeFixed=[ordered]@{}
    foreach($name in $priorHashes.Keys){$activeFixed[$name]=$prior.Plan.Next[$name]}
    $next=New-TrialRotationInputs (Read-TrialRenewalJson $prior.Documents['TrialContract.json']) $v2 $scope (
        $secondPreserved) $activeFixed @{'Supervisor.exe'=[byte[]](4,5,6);'Limitless.DeploymentAdmin.exe'=$tool} $third $basis $now $key
    $proof=Read-TrialRenewalJson $next.Documents["$third.ExistingTaskRecovery.v2.json"]
    Assert ($next.Plan.PriorId -ceq $second -and $proof.PriorTrialId -ceq $first -and
        $proof.PriorTrialSha256 -ceq $legacy.PriorTrialSha256 -and $proof.RecoveryId -cne $v2.RecoveryId)
    'PASS next Trial preserves original Task registration identity and issues a distinct recovery ID'

    $observed=@{WorkerSid=$scope.WorkerSid;TaskPath=$scope.TaskPath
        TaskFingerprintSha=$legacy.TaskFingerprintSha256;TaskArgumentSha=$legacy.PriorTrialSha256}
    $outcome=Invoke-TrialRotationCommit $s $observed $next.PlanRaw $next.Documents['Plan.sig'] $key $pin { $now }
    Assert ($outcome -ceq 'TRIAL_ROTATION_COMMITTED_NO_TASK_EXECUTION' -and $s.Committed)
    Assert ($s.Changes -ccontains 'Supervisor.exe' -and $s.Changes -cnotcontains 'Limitless.DeploymentAdmin.exe')
    Assert ($s.Files['Limitless.DeploymentAdmin.exe'] -ceq $activeFixed['Limitless.DeploymentAdmin.exe'])
    Assert ($s.Control.StartIntent -ceq $secondPreserved.StartIntent -and $s.Files.ContainsKey("$second.ExistingTaskRecovery.v2.json"))
    'PASS Supervisor-only application keeps DeploymentAdmin and prior Trial evidence'
} finally {$key.Dispose()}
