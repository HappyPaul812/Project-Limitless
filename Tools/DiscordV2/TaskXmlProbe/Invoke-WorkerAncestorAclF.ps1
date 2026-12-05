#Requires -Version 7.5
param([ValidateSet('Review','Apply','Restore','Run','ResumeAfterWrapperHold','VerifyAppliedAcl')][string]$Mode='Review',[switch]$CompileOnly)
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot 'WorkerAncestorFullPolicy.ps1')
if($CompileOnly){'WORKER_ACL_SEQUENCE_COMPILED_NO_OPERATING_ACCESS';return}

$root='C:\ProgramData\Limitless\DiscordV2'
$targets=[ordered]@{'C:\ProgramData\Limitless'=0x120000;'C:\ProgramData\Limitless\DiscordV2'=0x120080}
$leaves=@("$root\Code","$root\Evidence")
$journalRoot='C:\ProgramData\LimitlessDiscordV2WorkerAncestorAcl20261205'
$journalPath=Join-Path $journalRoot 'OriginalAndCandidate.json'
$parts=[Security.AccessControl.AccessControlSections]'Owner,Group,Access'
$source='b2c44ccd5d920a347d63a8a5e3e4bb7a1aadba8e'
$expectedPrior='e0e64d8903164cadb19d4b44434a5c05'
$bindingPath='F:\study\codex\Project-Limitless\Temp\DV2Fix20261128\TaskPrep\Read-TaskWorkerBinding.ps1'
$sequence=Join-Path $PSScriptRoot '../TrialRotation/Invoke-FakeOnlyRotationSequence.ps1'
$actor=[Security.Principal.WindowsIdentity]::GetCurrent()
try{
    $operator=[Security.Principal.NTAccount]::new([Environment]::MachineName,'windows').Translate([Security.Principal.SecurityIdentifier])
    if(!$actor.User.Equals($operator) -or !([Security.Principal.WindowsPrincipal]::new($actor)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)){
        throw 'HOLD_WORKER_ACL_ADMIN_TOKEN'
    }
}finally{$actor.Dispose()}
if((Get-FileHash -LiteralPath $bindingPath).Hash -cne 'DECB4BFF132174D1F956F69BCE59BF0031EC0959CCCD560BF8EA2BCEB0F0B23C'){
    throw 'HOLD_WORKER_BINDING_READER_PIN'
}
$bindingOutput=@(& $bindingPath)
if($bindingOutput[0] -cne 'PRODUCT_NATIVE_BINDING_LOCAL_VALUES_VERIFIED_ORIGINAL_RECEIPT_UNVERIFIED'){throw 'HOLD_WORKER_BINDING'}
$binding=$bindingOutput[-1] | ConvertFrom-Json
if($binding.CodeRoot -cne $leaves[0] -or $binding.EvidenceRoot -cne $leaves[1]){throw 'HOLD_WORKER_ACL_SCOPE'}
$worker=[Security.Principal.SecurityIdentifier]::new($binding.Worker)
Import-Module (Join-Path $env:windir 'System32/WindowsPowerShell/v1.0/Modules/Microsoft.PowerShell.LocalAccounts/1.0.0.0/Microsoft.PowerShell.LocalAccounts.psd1')
function Assert-SafeIdle {
    if((Get-LocalUser -SID $worker).Enabled){throw 'HOLD_WORKER_NOT_DISABLED'}
    $scheduler=New-Object -ComObject 'Schedule.Service'
    $scheduler.Connect()
    $task=$scheduler.GetFolder('\').GetTask($binding.TaskPath.TrimStart('\'))
    if($task.Enabled -or $task.GetInstances(0).Count -ne 0){throw 'HOLD_TASK_NOT_DISABLED_IDLE'}
}
function Read-Sddl([string]$Path){
    $item=Get-Item -LiteralPath $Path -Force
    if(!$item.PSIsContainer -or ($item.Attributes -band [IO.FileAttributes]::ReparsePoint)){throw "HOLD_ACL_DIRECTORY $Path"}
    (Get-Acl -LiteralPath $Path).GetSecurityDescriptorSddlForm($parts)
}
function Set-ExactDacl([string]$Path,[string]$Expected,[string]$Next) {
    if((Read-Sddl $Path) -cne $Expected){throw "HOLD_ACL_CONCURRENT_CHANGE $Path"}
    $dacl=[Security.AccessControl.DirectorySecurity]::new()
    $dacl.SetSecurityDescriptorSddlForm($Next,[Security.AccessControl.AccessControlSections]::Access)
    $code=[WorkerFullPathNative]::RestoreDacl($Path,$dacl.GetSecurityDescriptorBinaryForm())
    if($code -ne 0){throw "HOLD_ACL_WRITE_WIN32_${code} $Path"}
    if((Read-Sddl $Path) -cne $Next){throw "HOLD_ACL_READBACK $Path"}
}
function Assert-Leaves($State){
    if((Read-Sddl $leaves[0]) -cne $State.Code -or (Read-Sddl $leaves[1]) -cne $State.Evidence){
        throw 'HOLD_CODE_EVIDENCE_ACL_CHANGED'
    }
}
function Read-Journal {
    $dir=Get-Item -LiteralPath $journalRoot -Force
    $file=Get-Item -LiteralPath $journalPath -Force
    if(!$dir.PSIsContainer -or $file.PSIsContainer -or ($dir.Attributes -band 0x400) -or ($file.Attributes -band 0x400)){
        throw 'HOLD_ACL_JOURNAL_OBJECT'
    }
    foreach($item in $dir,$file){
        $acl=Get-Acl -LiteralPath $item.FullName
        if($acl.GetOwner([Security.Principal.SecurityIdentifier]).Value -notin @('S-1-5-18','S-1-5-32-544')){throw 'HOLD_ACL_JOURNAL_OWNER'}
        foreach($ace in $acl.GetAccessRules($true,$true,[Security.Principal.SecurityIdentifier])){
            if($ace.AccessControlType -eq 'Allow' -and $ace.IdentityReference.Value -notin @('S-1-5-18','S-1-5-32-544')){
                throw 'HOLD_ACL_JOURNAL_ACE'
            }
        }
    }
    $state=Get-Content -LiteralPath $journalPath -Raw | ConvertFrom-Json
    if($state.Worker -cne $worker.Value -or $state.PriorTrial -cne $expectedPrior -or @($state.Paths).Count -ne 2){throw 'HOLD_ACL_JOURNAL_BINDING'}
    foreach($path in $targets.Keys){
        if(@($state.Paths | Where-Object Path -CEQ $path).Count -ne 1){throw 'HOLD_ACL_JOURNAL_SCOPE'}
    }
    $state
}
function Assert-Applied($State){
    Assert-Leaves $State
    foreach($row in $State.Paths){if((Read-Sddl $row.Path) -cne $row.Candidate){throw "HOLD_ACL_CANDIDATE_NOT_CURRENT $($row.Path)"}}
}
function Confirm-AppliedWorker($State){
    Assert-SafeIdle
    Assert-Applied $State
    $check=Join-Path $PSScriptRoot 'Test-ActualWorkerPathContract.ps1'
    if((Get-FileHash -LiteralPath $check).Hash -cne '6D5D94AD3AD57A29E89410BD2E24404C1A94A8B1CB5FA806FFB7D5DEDFCB2C64'){throw 'HOLD_APPLIED_WORKER_CHECK_PIN'}
    & 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File $check -VerifyApplied
    if($LASTEXITCODE -ne 0){throw "HOLD_APPLIED_WORKER_VERIFICATION_$LASTEXITCODE"}
    Assert-SafeIdle
    Assert-Applied $State
}
function Restore-Exact($State){
    Assert-SafeIdle
    Assert-Leaves $State
    # Check both paths before changing either. Never overwrite an unrecognized descriptor.
    foreach($row in $State.Paths){
        if((Read-Sddl $row.Path) -cnotin @($row.Original,$row.Candidate)){throw "HOLD_ACL_CONCURRENT_CHANGE $($row.Path)"}
    }
    foreach($row in ($State.Paths | Sort-Object { $_.Path.Length } -Descending)){
        if((Read-Sddl $row.Path) -ceq $row.Candidate){Set-ExactDacl $row.Path $row.Candidate $row.Original}
    }
    Assert-Leaves $State
    'WORKER_ANCESTOR_ACL_RESTORED_EXACT'
}
function Invoke-NewTrial($State){
    Assert-SafeIdle
    Assert-Applied $State
    $manifestPath='C:\ProgramData\LimitlessDiscordV2SupervisorResolutionSigning20261205\ProductSigningManifest.json'
    $manifest=Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
    $installed=(Get-FileHash -LiteralPath "$root\Code\Supervisor.exe").Hash.ToLowerInvariant()
    $row=@($manifest.Results | Where-Object Name -CEQ 'Supervisor.exe')
    if($manifest.SourceCommit -cne $source -or $row.Count -ne 1 -or $row[0].Status -cne 'PASS' -or $row[0].SignedSha256 -cne $installed){
        throw 'HOLD_SIGNED_SUPERVISOR_REUSE'
    }
    if((Read-Host '신규 Trial 절차 시작 별도 승인 후 PREPARE-NEW-FAKE-ONLY-TRIAL 입력') -cne 'PREPARE-NEW-FAKE-ONLY-TRIAL'){return}
    $start=[DateTimeOffset]::UtcNow
    & 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File $sequence -SourceCommit $source
    $exit=$LASTEXITCODE
    try{& (Join-Path $PSScriptRoot 'Read-FPostRunTimeline.ps1') -StartUtc $start -EndUtc ([DateTimeOffset]::UtcNow)}
    catch{Write-Warning 'POST_RUN_TIMELINE_UNAVAILABLE'}
    if($exit -ne 0){throw 'HOLD_F_SEQUENCE_NO_RETRY'}
}
Assert-SafeIdle
if($Mode -eq 'VerifyAppliedAcl'){
    Assert-Applied (Read-Journal)
    'WORKER_ANCESTOR_ACL_APPLIED_EXACT_READ_ONLY'
    return
}
if($Mode -eq 'Restore'){
    $state=Read-Journal
    if((Read-Host '별도 ACL 원복 승인 후 RESTORE-WORKER-ANCESTOR-ACL 입력') -cne 'RESTORE-WORKER-ANCESTOR-ACL'){return}
    Restore-Exact $state
    return
}
if($Mode -eq 'Run'){
    $state=Read-Journal
    Confirm-AppliedWorker $state
    Invoke-NewTrial $state
    return
}
if($Mode -eq 'ResumeAfterWrapperHold'){
    $state=Read-Journal
    Assert-Applied $state
    $recorder=Join-Path $PSScriptRoot '../TrialRotation/Invoke-ProductionTrialRotation.ps1'
    if((Get-FileHash -LiteralPath $recorder).Hash -cne 'A9A6B2C019D0562D0CED6634FD60E97C50ED3D80DC4747B1E14E3E75E489FE0C'){throw 'HOLD_WRAPPER_RECORDER_PIN'}
    & 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File $recorder -Mode AttestHistoricalWrapperHold -TrialId $expectedPrior
    if($LASTEXITCODE -ne 0){throw 'HOLD_WRAPPER_ATTESTATION'}
    Invoke-NewTrial $state
    return
}

$prior=Get-Content -LiteralPath "$root\Code\TrialContract.json" -Raw | ConvertFrom-Json
if($prior.TrialId -cne $expectedPrior -or $prior.Scope.WorkerSid -cne $worker.Value){throw 'HOLD_WORKER_ACL_PRIOR_TRIAL'}
$state=[ordered]@{Worker=$worker.Value;PriorTrial=$expectedPrior;Code=(Read-Sddl $leaves[0]);Evidence=(Read-Sddl $leaves[1]);Paths=@()}
foreach($path in $targets.Keys){
    $original=Read-Sddl $path
    $sd=[Security.AccessControl.RawSecurityDescriptor]::new($original)
    if($sd.Owner.Value -cne 'S-1-5-32-544' -or !($sd.ControlFlags -band [Security.AccessControl.ControlFlags]::DiscretionaryAclProtected) -or
        $sd.DiscretionaryAcl.Count -ne 2){throw "HOLD_ACL_BASELINE $path"}
    $principals=@(foreach($ace in $sd.DiscretionaryAcl){
        if($ace -isnot [Security.AccessControl.CommonAce] -or $ace.IsCallback -or $ace.AceFlags -ne 'None' -or
            $ace.AceQualifier -ne 'AccessAllowed' -or $ace.AccessMask -ne 0x1F01FF){throw "HOLD_ACL_BASELINE_ACE $path"}
        $ace.SecurityIdentifier.Value
    })
    if('S-1-5-18' -cnotin $principals -or 'S-1-5-32-544' -cnotin $principals){throw "HOLD_ACL_BASELINE_PRINCIPALS $path"}
    $ace=[Security.AccessControl.CommonAce]::new('None','AccessAllowed',$targets[$path],$worker,$false,$null)
    $sd.DiscretionaryAcl.InsertAce($sd.DiscretionaryAcl.Count,$ace)
    $candidate=$sd.GetSddlForm($parts)
    $bytes=[byte[]]::new($sd.BinaryLength)
    $sd.GetBinaryForm($bytes,0)
    if([WorkerPathDescriptorReview]::Check($bytes,$worker.Value,$false,$true) -cne 'PASS'){throw "HOLD_ACL_POLICY $path"}
    $state.Paths+=@([pscustomobject]@{Path=$path;Original=$original;Candidate=$candidate})
}
$state.Paths | Select-Object Path,Original,Candidate | ConvertTo-Json -Depth 4
if($Mode -eq 'Review'){'WORKER_ANCESTOR_ACL_REVIEW_NO_WRITES';return}
if(Test-Path -LiteralPath $journalRoot){throw 'HOLD_WORKER_ACL_JOURNAL_EXISTS_USE_REVIEW_OR_RESTORE'}
if((Read-Host '별도 ACL 적용 승인 후 APPLY-WORKER-ANCESTOR-ACL 입력') -cne 'APPLY-WORKER-ANCESTOR-ACL'){return}
Assert-SafeIdle
Assert-Leaves $state
$journalAcl=[Security.AccessControl.DirectorySecurity]::new()
$journalAcl.SetSecurityDescriptorSddlForm('O:BAG:SYD:P(A;OICI;FA;;;SY)(A;OICI;FA;;;BA)')
$null=[IO.FileSystemAclExtensions]::CreateDirectory($journalAcl,$journalRoot)
$stream=[IO.File]::Open($journalPath,'CreateNew','Write','None')
try{
    $bytes=[Text.Encoding]::UTF8.GetBytes(($state | ConvertTo-Json -Depth 5))
    $stream.Write($bytes)
    $stream.Flush($true)
}finally{$stream.Dispose()}
$state=Read-Journal
try{
    foreach($row in $state.Paths){Set-ExactDacl $row.Path $row.Original $row.Candidate}
    Confirm-AppliedWorker $state
}catch{
    try{Restore-Exact $state}catch{Write-Warning $_.Exception.Message}
    throw
}
'WORKER_ANCESTOR_ACL_APPLIED_EXACT'
Invoke-NewTrial $state
