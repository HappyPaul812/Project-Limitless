#Requires -Version 7.5
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot '../TrialRenewal/TrialRenewalPolicy.ps1')
. (Join-Path $PSScriptRoot 'TrialRotationPolicy.ps1')

class RotationMemoryStore {
    [hashtable] $Files
    [hashtable] $Staged
    [hashtable] $Preserved
    [hashtable] $Journal=@{}
    [hashtable] $PriorClaims=@{}
    [hashtable] $Backup=@{}
    [string] $FailAt
    [bool] $RestoreFails
    [bool] $Idle=$true
    [string] $Committed
    [void] AssertPreserved([string]$id,[object]$expected) { $this.Match($this.Preserved,$expected) }
    [void] Match([object]$observed,[object]$expected) {
        foreach($key in $expected.Keys) {
            if($observed[$key] -cne $expected[$key]) {throw 'TEST_STORE_HASH'}
        }
    }
    [void] AssertBaseline([object]$observed,[object]$plan) {
        if(!$this.Idle){throw 'TEST_STORE_BUSY'}
        $this.Match($this.Files,$plan.Prior)
    }
    [void] AssertStaged([string]$id,[object]$expected) { $this.Match($this.Staged,$expected) }
    [void] AssertNewPathsAbsent([string]$id) {
        foreach($name in $this.Files.Keys) {
            if($name.StartsWith($id+'.')){throw 'TEST_STORE_COLLISION'}
        }
    }
    [void] Begin([string]$priorSha,[string]$id,[byte[]]$raw,[byte[]]$sig,[DateTimeOffset]$deadline) {
        if($this.Journal.ContainsKey($id)){throw 'TEST_STORE_CONSUMED'}
        if($this.PriorClaims.ContainsKey($priorSha)){throw 'TEST_STORE_PRIOR_CLAIMED'}
        $this.PriorClaims.Add($priorSha,$id)
        $this.Journal.Add($id,(Get-TrialRenewalSha $raw))
    }
    [void] ActivateNew([string]$name,[string]$hash,[DateTimeOffset]$deadline) {
        $this.Files.Add($name,$hash)
        if($this.FailAt -ceq $name){throw 'TEST_STORE_INJECTED'}
    }
    [void] Replace([string]$name,[string]$old,[string]$new,[DateTimeOffset]$deadline) {
        if($this.Files[$name] -cne $old) {throw 'TEST_STORE_PRIOR_CHANGED'}
        $this.Backup.Add($name,$this.Files[$name])
        $this.Files[$name]=$new
        if($this.FailAt -ceq $name){throw 'TEST_STORE_INJECTED'}
    }
    [void] AssertActivated([object]$observed,[object]$plan) { $this.Match($this.Files,$plan.Next) }
    [void] Commit([string]$sha,[DateTimeOffset]$deadline) { $this.Committed=$sha }
    [void] Restore([object]$plan) {
        if($this.RestoreFails){throw 'TEST_STORE_RESTORE_ERROR'}
        foreach($name in $plan.Next.Keys) {
            if($this.Backup.ContainsKey($name)){$this.Files[$name]=$this.Backup[$name]}
            elseif($name.StartsWith($plan.NextId+'.')){$this.Files.Remove($name)}
        }
    }
}

function Assert($condition) { if(!$condition){throw 'ASSERT'} }
function Reject([scriptblock]$execute,[string]$expected) {
    try { & $execute | Out-Null } catch {
        if($_.Exception.Message -notlike "*$expected*"){throw}
        return
    }
    throw 'EXPECTED_REJECTION'
}
$key=[Security.Cryptography.RSA]::Create(2048)
try {
    $pin=Get-TrialRenewalSha ($key.ExportSubjectPublicKeyInfo())
    $now=[DateTimeOffset]::new(2026,12,5,1,0,0,[TimeSpan]::Zero)
    $prior='11111111111111111111111111111111'
    $next='22222222222222222222222222222222'
    $plan=[ordered]@{Profile='DISCORD_V2_PROTECTED_TRIAL_ROTATION_V1';PriorId=$prior;NextId=$next
        IssuedUtc=$now.ToString('o');ExpiresUtc=$now.AddMinutes(4).ToString('o')
        WorkerSid='S-1-5-21-1-2-3-4';TaskPath='\LIMITLESS-V2-FAKE-ONLY'
        TaskFingerprintSha=('e'*64);TaskArgumentSha=('f'*64)
        Prior=[ordered]@{};Next=[ordered]@{};Preserved=[ordered]@{}}
    foreach($name in 'TrialContract.json','Supervisor.exe','Limitless.DeploymentAdmin.exe'){
        $plan.Prior[$name]='a'*64
        $plan.Next[$name]='b'*64
    }
    foreach($leaf in 'fake-only-trust.json','fake-only-trust-basis.txt','ExistingTaskRecovery.v2.json','ExistingTaskRecovery.v2.sig'){
        $plan.Next["$next.$leaf"]='c'*64
    }
    foreach($name in 'PendingApproval','PendingWindow','PendingSignature','InstalledApproval','InstalledWindow',
        'InstalledSignature','StartConsumption','StartIntent','FailureEvidence','Probe.exe'){$plan.Preserved[$name]='d'*64}
    $raw=[Text.Encoding]::UTF8.GetBytes(($plan|ConvertTo-Json -Compress -Depth 8))
    $sig=$key.SignData($raw,[Security.Cryptography.HashAlgorithmName]::SHA256,[Security.Cryptography.RSASignaturePadding]::Pss)
    function New-Store {
        $s=[RotationMemoryStore]::new()
        $s.Files=@{}; $s.Staged=@{}; $s.Preserved=@{}
        foreach($n in $plan.Prior.Keys){$s.Files[$n]=$plan.Prior[$n]}
        foreach($n in $plan.Next.Keys){$s.Staged[$n]=$plan.Next[$n]}
        foreach($n in $plan.Preserved.Keys){$s.Preserved[$n]=$plan.Preserved[$n]}
        return $s
    }
    $observation=@{WorkerSid=$plan.WorkerSid;TaskPath=$plan.TaskPath
        TaskFingerprintSha=$plan.TaskFingerprintSha;TaskArgumentSha=$plan.TaskArgumentSha}
    function Apply($s,[byte[]]$r=$raw,[scriptblock]$clock={ $now }) {
        Invoke-TrialRotationCommit $s $observation $r $sig $key $pin $clock
    }
    $s=New-Store
    Assert ((Apply $s) -ceq 'TRIAL_ROTATION_COMMITTED_NO_TASK_EXECUTION')
    Assert ($s.Committed -ceq (Get-TrialRenewalSha $raw) -and $s.Journal.Count -eq 1 -and $s.Preserved.Count -eq 10)
    'PASS commit preserves prior approval, evidence and Probe'
    $s=New-Store
    $s.Files["$next.fake-only-trust.json"]='x'
    Reject {Apply $s} 'TEST_STORE_COLLISION'
    Assert ($s.Journal.Count -eq 0 -and $s.Files["$next.fake-only-trust.json"] -ceq 'x')
    'PASS new path collision before consumption'
    $s=New-Store
    $s.Staged['Supervisor.exe']='x'
    Reject {Apply $s} 'TEST_STORE_HASH'
    Assert ($s.Journal.Count -eq 0)
    'PASS staged image tamper before consumption'
    $s=New-Store
    $s.Preserved['StartConsumption']='x'
    Reject {Apply $s} 'TEST_STORE_HASH'
    Assert ($s.Journal.Count -eq 0)
    'PASS prior consumption tamper before mutation'
    $s=New-Store
    Reject {Apply $s ([byte[]]($raw+32))} 'HOLD_ROTATION_SIGNATURE'
    Reject {Apply $s $raw { $now.AddMinutes(4) }} 'HOLD_ROTATION_WINDOW'
    Assert ($s.Journal.Count -eq 0)
    'PASS signed intent tamper and exact expiry'
    foreach($fail in $plan.Next.Keys){
        $s=New-Store
        $s.FailAt=$fail
        Reject {Apply $s} 'TEST_STORE_INJECTED'
        Assert (!$s.Committed -and $s.Journal.Count -eq 1 -and $s.Files.Count -eq 3 -and $s.Preserved.Count -eq 10)
        $s.Match($s.Files,$plan.Prior)
        Reject {Apply $s} 'TEST_STORE_CONSUMED'
    }
    'PASS failure after each mutation restores prior state and retains consumption'
    $s=New-Store
    $s.FailAt='Supervisor.exe'
    $s.RestoreFails=$true
    Reject {Apply $s} 'HOLD_ROTATION_RESTORE_UNVERIFIED'
    Assert (!$s.Committed -and $s.Journal.Count -eq 1)
    'PASS rollback failure stays HOLD and preserves attempt journal'
    $s=New-Store
    $counter=@{n=0}
    Reject {Apply $s $raw { if(++$counter.n -gt 2){$now.AddMinutes(4)}else{$now} }} 'HOLD_ROTATION_WINDOW'
    Assert (!$s.Committed -and $s.Journal.Count -eq 1 -and $s.Files.Count -eq 3)
    'PASS expiry after a mutation restores prior state'
    $s=New-Store
    $s.Idle=$false
    Reject {Apply $s} 'TEST_STORE_BUSY'
    Assert ($s.Journal.Count -eq 0)
    'PASS active Task cannot begin transition'
    $s=New-Store
    $observation.TaskArgumentSha='a'*64
    Reject {Apply $s} 'HOLD_ROTATION_READBACK_BINDING'
    Assert ($s.Journal.Count -eq 0)
    'PASS observed Task argument cannot diverge from signed intent'
    $observation.TaskArgumentSha=$plan.TaskArgumentSha
    $s.PriorClaims[$plan.Prior['TrialContract.json']]='33333333333333333333333333333333'
    Reject {Apply $s} 'TEST_STORE_PRIOR_CLAIMED'
    Assert ($s.Journal.Count -eq 0)
    'PASS competing transition cannot claim same prior head'
} finally {$key.Dispose()}
