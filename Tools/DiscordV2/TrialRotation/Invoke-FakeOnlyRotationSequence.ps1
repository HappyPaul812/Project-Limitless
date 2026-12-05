#Requires -Version 7.5
param([ValidatePattern('^[a-f0-9]{40}$')][string]$SourceCommit='566d1667faf9c3a59b4e871ace0bbc19c05cd166',[switch]$PreventionTrial)
$ErrorActionPreference='Stop'
$PSNativeCommandUseErrorActionPreference=$false
$pwsh='C:\Program Files\PowerShell\7\pwsh.exe'
$source=$SourceCommit
$prep=Join-Path $PSScriptRoot '../RecoverySource20261128/DV2Fix20261128/TaskPrep'
$rotation=Join-Path $PSScriptRoot 'Invoke-ProductionTrialRotation.ps1'
$issuer=Join-Path $prep 'Issue-V2TaskOperationSidecars.ps1'
$runner=Join-Path $prep 'Invoke-V2TaskPrepared.ps1'
# 자식 콘솔의 운영 로그를 그대로 표시하고 실패 뒤에 다음 쓰기 단계로 진행하지 않습니다.
function Invoke-CheckedStep([string]$Name,[string[]]$Arguments){
    & $pwsh -NoProfile -File @Arguments
    if($LASTEXITCODE -ne 0){throw "HOLD_ROTATION_SEQUENCE_$Name (exit $LASTEXITCODE)"}
}
$actor=[Security.Principal.WindowsIdentity]::GetCurrent()
try {
    if(!([Security.Principal.WindowsPrincipal]::new($actor)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)){
        throw 'HOLD_ROTATION_ADMIN_TOKEN'
    }
}finally{$actor.Dispose()}
$sources=@{
    'Invoke-ProductionTrialRotation.ps1'='4B0CCC81FA502D5A4F8BF6915D0886802D5384045CA77B0D215ACF41C0B394B0'
    '../RecoverySource20261128/DV2Fix20261128/TaskPrep/Issue-V2TaskOperationSidecars.ps1'='193943DF257ACF264F669EA8DCFE06D800FE97652BEA928FFD198703C5967CA0'
    '../RecoverySource20261128/DV2Fix20261128/TaskPrep/Invoke-V2TaskPrepared.ps1'='B92A0BFB5286FB0CDC4B6F2DF19B4A39ABF56BC44F02D3BF3A0BC08C52D588FE'
    '../RecoverySource20261128/DV2Fix20261128/TaskPrep/Test-V2ArchivedEvidenceWriteBoundary.ps1'='B27E2444D00B753CA9B9692481A8C41CADDEB5FC31AAED89F07F50D743FE8772'
}
foreach($name in $sources.Keys){
    if((Get-FileHash -LiteralPath (Join-Path $PSScriptRoot $name)).Hash -cne $sources[$name]){
        throw 'HOLD_ROTATION_SEQUENCE_SOURCE_PIN'
    }
}
# 승인 단계나 복구에 필요한 ID를 수기 전사하지 않습니다.
$trialId=[Guid]::NewGuid().ToString('N')
"NEXT_TRIAL_ID=$trialId"
$profileArgs=@()
if($PreventionTrial){$profileArgs=@('-PreventionTrial')}
Invoke-CheckedStep 'PREPARE' (@($rotation,'-Mode','Prepare','-TrialId',$trialId,'-SourceCommit',$source)+$profileArgs)
Invoke-CheckedStep 'REVIEW' @($rotation,'-Mode','Review','-TrialId',$trialId,'-SourceCommit',$source)
try{
    Invoke-CheckedStep 'APPLY' @($rotation,'-Mode','Apply','-TrialId',$trialId,'-SourceCommit',$source)
}catch{
    Write-Warning "HOLD_ROTATION_TRANSITION_NO_RETRY TRIAL_ID=$trialId"
    throw
}
Invoke-CheckedStep 'START_APPROVAL_REVIEW' (@($issuer,'-Operation','Start','-UseExistingTaskRecovery')+$profileArgs)
Invoke-CheckedStep 'START_APPROVAL' (@($issuer,'-Operation','Start','-UseExistingTaskRecovery','-IssueAfterExplicitApproval')+$profileArgs)
$startError=$null
try {
    Invoke-CheckedStep 'FAKE_ONLY' (@($runner,'-Mode','Run','-UseExistingTaskRecovery')+$profileArgs)
} catch {
    $startError=$_
    throw
} finally {
    try {
        # 실행 결과가 HOLD여도 계정·Task 상태와 최종 증거를 같이 표시합니다.
        Invoke-CheckedStep 'FINAL_READBACK' @($runner,'-Mode','Inspect')
    } catch {
        if(!$startError){throw}
        Write-Warning $_.Exception.Message
    }
}
