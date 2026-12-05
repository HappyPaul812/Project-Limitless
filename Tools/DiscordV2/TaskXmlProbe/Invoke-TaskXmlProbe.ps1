#Requires -Version 7.5
param([switch]$ExecuteAfterExplicitApproval)
$ErrorActionPreference='Stop'
$base=Split-Path $PSScriptRoot
$probe=Join-Path $PSScriptRoot 'TaskXmlProbe.cs'
$adapter=Join-Path $base 'RecoverySource20261128/DV2ExistingTask20261128/Inspection/ReadbackAdapter.cs'
$policy=Join-Path $base 'NativeBatch/Supervisor/TaskPolicy.cs'
if((Get-FileHash -LiteralPath $probe).Hash -cne 'F9DE115229AB14C5F76980B5FF9AD3853ED08AB3ADC67DE91A3A1BEA3A8BCBE4'){throw 'HOLD_TASK_XML_SOURCE_PIN'}
if((Get-FileHash -LiteralPath $adapter).Hash -cne '2EAA87D8C3900793913D9485750B275380C5B3746DB7325119344243E1C07234'){throw 'HOLD_TASK_XML_SOURCE_PIN'}
if((Get-FileHash -LiteralPath $policy).Hash -cne 'DF5F8BB42981BEFC2299823A97AF432809CBCC9371E2C3A7AF11457DA9E60E19'){throw 'HOLD_TASK_XML_SOURCE_PIN'}
Add-Type -Path $adapter,$policy,$probe -CompilerOptions '/nullable:enable'
if(!$ExecuteAfterExplicitApproval){
    'TASK_XML_PROBE_COMPILED_NO_WINDOWS_TASK_ACCESS'
    return
}
$actor=[Security.Principal.WindowsIdentity]::GetCurrent()
try{
    if(!([Security.Principal.WindowsPrincipal]::new($actor)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)){
        throw 'HOLD_TASK_XML_ADMIN_TOKEN'
    }
    $account=$actor.Name
} finally {$actor.Dispose()}
if((Read-Host '별도 시험 Task 생성·활성/비활성·삭제 승인 후 DIAGNOSE-ISOLATED-TASK-XML 입력') -cne 'DIAGNOSE-ISOLATED-TASK-XML'){
    throw 'HOLD_TASK_XML_APPROVAL'
}
function Read-State($object){
    $state=[TaskXmlProbe]::Read($object)
    foreach($field in 'XmlResult','EnabledResult','StateResult','SddlResult','InstancesResult','CountResult'){
        if($state.$field -lt 0){throw ('HOLD_TASK_XML_'+$field+' 0x{0:X8}' -f $state.$field)}
    }
    if($state.InstanceCount -ne 0){throw 'HOLD_TASK_XML_UNEXPECTED_INSTANCE'}
    return $state
}
function Show-State([string]$Label,$state){
    $document=[xml]$state.Xml
    $settings=$document.SelectSingleNode("/*[local-name()='Task']/*[local-name()='Settings']")
    $nodes=@($settings.ChildNodes|Where-Object {$_.NodeType -eq [Xml.XmlNodeType]::Element})
    $enabledIndices=@(for($i=0;$i -lt $nodes.Count;$i++){if($nodes[$i].LocalName -ceq 'Enabled'){$i}})
    $hr=[ordered]@{}
    foreach($field in 'QueryInterface','XmlResult','EnabledResult','StateResult','SddlResult','InstancesResult','CountResult'){
        $hr[$field]='0x{0:X8}' -f $state.$field
    }
    [ordered]@{Phase=$Label;Enabled=$state.Enabled;State=$state.State;Instances=$state.InstanceCount;HResult=$hr
        XmlVersion=$document.DocumentElement.GetAttribute("version");XmlEnabledIndices=$enabledIndices;XmlEnabledValues=@($enabledIndices | ForEach-Object {$nodes[$_].InnerText})
        SettingsOrder=@($nodes | ForEach-Object {$_.LocalName})
        XmlSha256=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($state.Xml)))
        SddlSha256=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($state.Sddl)))
        ProjectedRunFingerprint=[TaskXmlProbe]::ProjectedFingerprint($state,$false)
        ProjectedSafetyFingerprint=[TaskXmlProbe]::ProjectedFingerprint($state,$true)} | ConvertTo-Json -Depth 5 -Compress
}
$scheduler=New-Object -ComObject Schedule.Service
$scheduler.Connect()
$folder=$scheduler.GetFolder('\')
$baseline=Read-State ($folder.GetTask('LIMITLESS-V2-FAKE-ONLY'))
if($baseline.Enabled -or $baseline.State -ne 1){throw 'HOLD_OPERATION_TASK_NOT_DISABLED'}
Show-State 'OPERATING_DISABLED_READ_ONLY' $baseline
$id=[Guid]::NewGuid().ToString('N')
$name='LIMITLESS-XML-DIAG-'+$id
$marker='Isolated Task XML diagnostic '+$id
$definition=$scheduler.NewTask(0)
$definition.RegistrationInfo.Description=$marker
$definition.Principal.UserId=$account
$definition.Principal.LogonType=3
$definition.Principal.RunLevel=0
$definition.Settings.Enabled=$false
$definition.Settings.AllowDemandStart=$false
$definition.Settings.StartWhenAvailable=$false
$action=$definition.Actions.Create(0)
$action.Path=Join-Path ([Environment]::SystemDirectory) ("LIMITLESS-NONEXISTENT-"+$id+".exe")
if(Test-Path -LiteralPath $action.Path){throw 'HOLD_TASK_XML_ACTION_COLLISION'}
# 기존 Task의 실제 Settings XML 형태를 사용하고 실행이 필요한 기능은 비활성화합니다.
$template=[xml]$definition.XmlText
$original=[xml]$baseline.Xml
$originalVersion=$original.DocumentElement.GetAttribute('version')
if($originalVersion -cnotin @('1.3','1.4') -or $template.DocumentElement.NamespaceURI -cne $original.DocumentElement.NamespaceURI){
    throw 'HOLD_TASK_XML_TEMPLATE_SCHEMA'
}
$templateVersion=$template.DocumentElement.GetAttribute('version')
$template.DocumentElement.SetAttribute('version',$originalVersion)
"ISOLATED_XML_SCHEMA template=$templateVersion submitted=$originalVersion"
$selector="/*[local-name()='Task']/*[local-name()='Settings']"
$existing=$template.SelectSingleNode($selector)
$settings=$template.ImportNode($original.SelectSingleNode($selector),$true)
foreach($field in 'Enabled','AllowStartOnDemand','StartWhenAvailable'){
    $node=$settings.SelectSingleNode("*[local-name()='$field']")
    if(!$node){$node=$template.CreateElement($field,$settings.NamespaceURI);$null=$settings.AppendChild($node)}
    $node.InnerText='false'
}
$null=$existing.ParentNode.ReplaceChild($settings,$existing)
function Get-OwnedTrialTask {
    $value=$folder.GetTask($name)
    if($value.Path -cne ('\'+$name) -or $value.Definition.RegistrationInfo.Description -cne $marker -or
        $value.Definition.Triggers.Count -ne 0 -or $value.Definition.Settings.AllowDemandStart -or
        $value.Definition.Actions.Count -ne 1 -or $value.Definition.Actions.Item(1).Path -cne $action.Path -or
        $value.GetInstances(0).Count -ne 0){throw 'HOLD_TASK_XML_OWNERSHIP'}
    return $value
}
"ISOLATED_TASK_NAME=$name"
$created=$false
$registrationAttempted=$false
try {
    $registrationAttempted=$true
    $null=$folder.RegisterTask($name,$template.OuterXml,2,$account,$null,3,'O:BAG:SYD:P(A;;FA;;;SY)(A;;FA;;;BA)')
    $created=$true
    $trial=Get-OwnedTrialTask
    $before=Read-State $trial
    if($before.Enabled){throw 'HOLD_TASK_XML_FIXTURE_NOT_DISABLED'}
    Show-State 'ISOLATED_DISABLED_BEFORE' $before
    $trial.Enabled=$true
    $after=Read-State (Get-OwnedTrialTask)
    if(!$after.Enabled){throw 'HOLD_TASK_XML_FIXTURE_NOT_ENABLED'}
    Show-State 'ISOLATED_ENABLED' $after
} finally {
    if($registrationAttempted -and !$created){
        try {
            $null=Get-OwnedTrialTask
            $created=$true
        } catch {
            if($_.Exception.GetBaseException().HResult -ne -2147024894){throw}
            'ISOLATED_TASK_ABSENT_AFTER_REGISTRATION_FAILURE'
        }
    }
    if($created){
        $trial=Get-OwnedTrialTask
        $trial.Enabled=$false
        $restored=Read-State (Get-OwnedTrialTask)
        if($restored.Enabled){throw 'HOLD_TASK_XML_FIXTURE_NOT_RESTORED'}
        try { Show-State 'ISOLATED_DISABLED_AFTER' $restored } finally { $folder.DeleteTask($name,0) }
        try {$null=$folder.GetTask($name);throw 'HOLD_TASK_XML_FIXTURE_NOT_REMOVED'}
        catch {if($_.Exception.GetBaseException().HResult -ne -2147024894){throw}}
        'ISOLATED_TASK_REMOVED_NO_RUN'
    }
}
