#Requires -Version 7.5
param([switch]$ElevatedAcl)
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot '../TrialRenewal/TrialRenewalPolicy.ps1')
. (Join-Path $PSScriptRoot 'TrialRotationPolicy.ps1')

# 운영 경로를 열지 않고 동일 정책을 실제 NTFS 저장소에 연결합니다.
class IsolatedRotationStore {
    [object]$Files
    [string]$NextId
    [string]$FailAfterBackup
    [string]$FailAfterActivate

    [void] Match([string]$prefix,[object]$files) {
        foreach($name in $files.Keys) {
            if($this.Files.ReadHash($prefix+$name) -cne $files[$name]){throw 'HOLD_DISK_READBACK_SHA'}
        }
    }
    [void] AssertPreserved([string]$priorId,[object]$files){$this.Match('preserved-',$files)}
    [void] AssertBaseline([object]$observed,[object]$plan){$this.Match('active-',$plan.Prior)}
    [void] AssertStaged([string]$nextId,[object]$files){$this.Match('staged-',$files)}
    [void] AssertNewPathsAbsent([string]$id){
        foreach($leaf in 'fake-only-trust.json','fake-only-trust-basis.txt','ExistingTaskRecovery.v2.json','ExistingTaskRecovery.v2.sig',
            'start-once.approval.json','FakeOnlyExecution.v2.json','FakeOnlyExecution.v2.sig'){
            if($this.Files.Present("active-$id.$leaf")){throw 'HOLD_DISK_NEXT_PATH_EXISTS'}
        }
    }
    [void] Begin([string]$priorSha,[string]$id,[byte[]]$plan,[byte[]]$signature,[DateTimeOffset]$deadline){
        if([DateTimeOffset]::UtcNow -ge $deadline){throw 'HOLD_DISK_EXPIRED'}
        $this.Files.Begin($priorSha,$id,$plan,$signature)
        $this.NextId=$id
    }
    [void] ActivateNew([string]$name,[string]$hash,[DateTimeOffset]$deadline){
        if([DateTimeOffset]::UtcNow -ge $deadline){throw 'HOLD_DISK_EXPIRED'}
        $this.Files.Move("staged-$name","active-$name",$hash)
        if($this.FailAfterActivate -ceq $name){throw 'INJECTED_AFTER_ACTIVATE'}
    }
    [void] Replace([string]$name,[string]$prior,[string]$next,[DateTimeOffset]$deadline){
        if([DateTimeOffset]::UtcNow -ge $deadline){throw 'HOLD_DISK_EXPIRED'}
        $this.Files.Move("active-$name","backup-$name",$prior)
        if($this.FailAfterBackup -ceq $name){throw 'INJECTED_AFTER_BACKUP'}
        $this.ActivateNew($name,$next,$deadline)
    }
    [void] AssertActivated([object]$observed,[object]$plan){$this.Match('active-',$plan.Next)}
    [void] Commit([string]$sha,[DateTimeOffset]$deadline){
        if([DateTimeOffset]::UtcNow -ge $deadline){throw 'HOLD_DISK_EXPIRED'}
        $this.Files.Commit($sha,$deadline)
    }
    [void] Restore([object]$plan){
        if($this.Files.Present("$($this.NextId).TrialRotation.commit")){throw 'HOLD_DISK_ALREADY_COMMITTED'}
        foreach($name in $plan.Next.Keys){
            $isFixed=$plan.Prior.Contains($name)
            $backedUp=$isFixed -and $this.Files.Present("backup-$name")
            if($isFixed -and !$backedUp){continue}
            if($this.Files.Present("active-$name")){
                $this.Files.Move("active-$name","failed-$name",$plan.Next[$name])
            }
            if($backedUp){$this.Files.Move("backup-$name","active-$name",$plan.Prior[$name])}
        }
        $this.Match('active-',$plan.Prior)
    }
}

function Assert($condition){if(!$condition){throw 'ASSERT'}}
$workspace=(Resolve-Path (Join-Path $PSScriptRoot '../../..')).Path
$legacy=Join-Path $PSScriptRoot '../RecoverySource20261128/DV2ExistingTask20261128/FRetry/Renewal'
Add-Type -Path (Join-Path $legacy 'StoreBase.cs'),(Join-Path $legacy 'TrialRenewalStore.cs'),(Join-Path $PSScriptRoot 'RotationJournal.cs') -CompilerOptions '/define:INSTALLER_SIGNING'
$key=[Security.Cryptography.RSA]::Create(2048)
try {
    $pin=Get-TrialRenewalSha ($key.ExportSubjectPublicKeyInfo())
    $cases=if($ElevatedAcl){@('commit','activate-fault','reopen-after-interruption','acl-mismatch')}
        else{@('commit','backup-fault','activate-fault','collision','reopen-after-interruption')}
    foreach($scenario in $cases){
        $id=[Guid]::NewGuid().ToString('N')
        $next=[Guid]::NewGuid().ToString('N')
        $prior=[Guid]::NewGuid().ToString('N')
        $now=[DateTimeOffset]::UtcNow
        $plan=[ordered]@{Profile='DISCORD_V2_PROTECTED_TRIAL_ROTATION_V1';PriorId=$prior;NextId=$next
            IssuedUtc=$now.ToString('o');ExpiresUtc=$now.AddMinutes(3).ToString('o')
            WorkerSid='S-1-5-21-1-2-3-4';TaskPath='\LIMITLESS-V2-FAKE-ONLY'
            TaskFingerprintSha=('b'*64);TaskArgumentSha=('c'*64)
            Prior=[ordered]@{};Next=[ordered]@{};Preserved=[ordered]@{}}
        $observed=@{WorkerSid=$plan.WorkerSid;TaskPath=$plan.TaskPath;TaskFingerprintSha=$plan.TaskFingerprintSha;TaskArgumentSha=$plan.TaskArgumentSha}
        $s=[IsolatedRotationStore]::new()
        $s.Files=[LimitlessTrialRenewal20261128+RotationJournal]::new($workspace,$id,$false,[bool]$ElevatedAcl)
        try{
            function Seed([string]$prefix,[string]$name){
                $bytes=[Text.Encoding]::UTF8.GetBytes($id+$prefix+$name)
                $s.Files.Write($prefix+$name,$bytes)
                Get-TrialRenewalSha $bytes
            }
            foreach($name in 'TrialContract.json','Supervisor.exe','Limitless.DeploymentAdmin.exe'){
                $plan.Prior[$name]=Seed 'active-' $name
                $plan.Next[$name]=Seed 'staged-' $name
            }
            foreach($leaf in 'fake-only-trust.json','fake-only-trust-basis.txt','ExistingTaskRecovery.v2.json','ExistingTaskRecovery.v2.sig'){
                $name="$next.$leaf"
                $plan.Next[$name]=Seed 'staged-' $name
            }
            foreach($name in 'PendingApproval','PendingWindow','PendingSignature','InstalledApproval','InstalledWindow',
                'InstalledSignature','StartConsumption','StartIntent','FailureEvidence','Probe.exe'){
                $plan.Preserved[$name]=Seed 'preserved-' $name
            }
            $raw=[Text.Encoding]::UTF8.GetBytes(($plan|ConvertTo-Json -Depth 8 -Compress))
            $sig=$key.SignData($raw,[Security.Cryptography.HashAlgorithmName]::SHA256,[Security.Cryptography.RSASignaturePadding]::Pss)
            if($scenario -eq 'backup-fault'){$s.FailAfterBackup='Supervisor.exe'}
            if($scenario -eq 'activate-fault'){$s.FailAfterActivate='TrialContract.json'}
            if($scenario -eq 'collision'){$collision=Seed 'active-' "$next.fake-only-trust.json"}
            if($scenario -eq 'reopen-after-interruption'){
                $s.Begin($plan.Prior['TrialContract.json'],$next,$raw,$sig,$now.AddMinutes(3))
                $s.Files.Move('active-Supervisor.exe','backup-Supervisor.exe',$plan.Prior['Supervisor.exe'])
                $s.Files.Dispose()
                $s.Files=[LimitlessTrialRenewal20261128+RotationJournal]::new($workspace,$id,$true,[bool]$ElevatedAcl)
                $signedPlan=$s.Files.ReadJournal("$next.TrialRotation.plan.json",8192)
                $signedProof=$s.Files.ReadJournal("$next.TrialRotation.plan.sig",4096)
                $verified=Read-TrialRotationPlan $s $signedPlan $signedProof $key $pin ([DateTimeOffset]::UtcNow)
                $s.Restore($verified.Plan)
                Assert (!$s.Files.Present("$next.TrialRotation.commit"))
                Assert ($s.Files.Present(('prior-'+$plan.Prior['TrialContract.json']+'.claim')))
                'PASS Windows NTFS reopen-after-interruption'
                continue
            }
            if($scenario -eq 'acl-mismatch'){
                $path=Join-Path $workspace ".qa/rotation-windows-$id/staged-Supervisor.exe"
                $acl=Get-Acl -LiteralPath $path
                $identity=[Security.Principal.SecurityIdentifier]::new('S-1-5-21-1-2-3-4242')
                $rule=[Security.AccessControl.FileSystemAccessRule]::new($identity,'WriteData','Allow')
                $acl.AddAccessRule($rule)
                Set-Acl -LiteralPath $path -AclObject $acl
                $blocked=$false
                try { Invoke-TrialRotationCommit $s $observed $raw $sig $key $pin { [DateTimeOffset]::UtcNow } | Out-Null }
                catch { $blocked=$_.Exception.Message -like '*HOLD_ROTATION_ACE*' }
                Assert ($blocked -and !$s.Files.Present("$next.TrialRotation.commit"))
                $s.Match('active-',$plan.Prior)
                $s.AssertPreserved($prior,$plan.Preserved)
                'PASS Windows NTFS acl-mismatch ElevatedAcl=True'
                continue
            }
            $failure=$null
            try{$result=Invoke-TrialRotationCommit $s $observed $raw $sig $key $pin { [DateTimeOffset]::UtcNow }}
            catch{$failure=$_.Exception.Message}
            $s.AssertPreserved($prior,$plan.Preserved)
            $claimed='prior-'+$plan.Prior['TrialContract.json']+'.claim'
            if($scenario -eq 'commit'){
                Assert (!$failure -and $result -ceq 'TRIAL_ROTATION_COMMITTED_NO_TASK_EXECUTION')
                Assert ($s.Files.Present("$next.TrialRotation.commit") -and $s.Files.Present($claimed))
                $s.Match('active-',$plan.Next)
            } else {
                if($scenario -eq 'collision'){
                    Assert ($failure -like '*HOLD_DISK_NEXT_PATH_EXISTS*' -and !$s.Files.Present($claimed))
                    Assert ($s.Files.ReadHash("active-$next.fake-only-trust.json") -ceq $collision)
                } else {
                    Assert ($failure -like '*INJECTED_AFTER_*' -and $s.Files.Present($claimed))
                }
                Assert (!$s.Files.Present("$next.TrialRotation.commit"))
                $s.Match('active-',$plan.Prior)
            }
            "PASS Windows NTFS $scenario ElevatedAcl=$ElevatedAcl"
        }finally{$s.Files.Dispose()}
    }
} finally {$key.Dispose()}
