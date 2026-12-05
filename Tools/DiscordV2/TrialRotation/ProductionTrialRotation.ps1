#Requires -Version 7.5
# Native owns path selection, protection and handle-based moves. This adapter binds the signed
# bytes and independent Task observations to the shared transition policy.
function Assert-WrapperHoldRecord($Record,[System.Collections.IDictionary]$Binding) {
    Assert-TrialRenewalFields $Record (@($Binding.Keys)+@('Schema','Origin','Reason','ControllerExit','SchedulerLastTaskResult','RecordedUtc'))
    if($Record.Schema -cne 'LIMITLESS_V2_WRAPPER_HOLD_V1' -or
        $Record.Origin -cnotin @('AutomaticWrapper','OperatorAttestedHistorical') -or
        $Record.Reason -cne 'HOLD_EXECUTION_DRAIN_OR_FINAL_EVIDENCE' -or
        $Record.ControllerExit -isnot [long] -and $Record.ControllerExit -isnot [int] -or
        $Record.ControllerExit -ne 0 -or
        ($Record.SchedulerLastTaskResult -isnot [int] -and $Record.SchedulerLastTaskResult -isnot [long])){
        throw 'HOLD_WRAPPER_RECORD_SHAPE'
    }
    if($Record.Origin -ceq 'OperatorAttestedHistorical' -and
        ($Record.TrialId -cne 'e0e64d8903164cadb19d4b44434a5c05' -or
         $Record.InstanceId -cne '7b0ff61d-edae-41c3-bb96-c9947d18d89b' -or
         $Record.SchedulerLastTaskResult -ne 81)){throw 'HOLD_HISTORICAL_WRAPPER_SCOPE'}
    foreach($name in $Binding.Keys){
        if($Record[$name] -cne $Binding[$name]){throw 'HOLD_WRAPPER_RECORD_BINDING'}
    }
    if((Read-TrialRenewalUtc $Record.RecordedUtc) -gt [DateTimeOffset]::UtcNow){throw 'HOLD_WRAPPER_RECORD_TIME'}
}

function Get-RotationFailureEvidenceHash([string]$Legacy,[string]$Wrapper) {
    if(!$Wrapper){
        if(!$Legacy){throw 'HOLD_ROTATION_HOLD_EVIDENCE_MISSING'}
        return $Legacy
    }
    Get-TrialRenewalSha ([Text.Encoding]::ASCII.GetBytes("WRAPPER_HOLD_V1`nADMIN=$Legacy`nWRAPPER=$Wrapper`n"))
}

class ProductionTrialRotation {
    [object]$Native
    [System.Collections.IDictionary]$Staged
    [scriptblock]$Observe
    [System.Collections.IDictionary]$Plan

    [System.Collections.IDictionary] ReadPreservedInputs([string]$id) {
        if($id -cnotmatch '^(?!0{32}$)[a-f0-9]{32}$'){throw 'HOLD_ROTATION_CONSUMED_TRIAL_ID'}
        $approval=$null
        $hashes=[ordered]@{}
        foreach($leaf in 'Approval','Window','Signature'){
            $pending=Read-TrialRenewalStream ($this.Native.ReadPreservedRotationApproval($id,$leaf,$true)) 4096
            $installed=Read-TrialRenewalStream ($this.Native.ReadPreservedRotationApproval($id,$leaf,$false)) 4096
            $hashes["Pending$leaf"]=Get-TrialRenewalSha $pending
            $hashes["Installed$leaf"]=Get-TrialRenewalSha $installed
            if($leaf -ceq 'Approval'){$approval=Read-TrialRenewalJson $installed}
        }
        if($approval.TrialId -cne $id -or $approval.Operation -cne '--start-once' -or
            $approval.ApprovalId -cnotmatch '^(?!0{32}$)[a-f0-9]{32}$'){throw 'HOLD_ROTATION_PRIOR_APPROVAL'}
        $ledger=Read-TrialRenewalStream ($this.Native.ReadOriginalConsumption($approval.ApprovalId)) 512
        $intent=Read-TrialRenewalStream ($this.Native.ReadRotationStartIntent($id)) 4096
        $record=Read-TrialRenewalJson $intent
        if([Text.Encoding]::UTF8.GetString($ledger) -cne ($approval.ApprovalId+"`n"+$hashes.InstalledWindow+"`n") -or
            $record.Status -cne 'START_CONSUMED' -or $record.TrialId -cne $id -or
            $record.ContractSha -cne $approval.ContractSha -or $record.ApprovalId -cne $approval.ApprovalId){
            throw 'HOLD_ROTATION_PRESERVED_EVIDENCE'
        }
        $hashes.StartConsumption=Get-TrialRenewalSha $ledger
        $hashes.StartIntent=Get-TrialRenewalSha $intent
        $hashes['Probe.exe']=Get-TrialRenewalSha (Read-TrialRenewalStream ($this.Native.ReadCode('Probe.exe')) 16777216)
        return $hashes
    }

    [System.Collections.IDictionary] ReadWrapperBinding([string]$id,[System.Collections.IDictionary]$hashes) {
        $intentRaw=Read-TrialRenewalStream ($this.Native.ReadRotationStartIntent($id)) 4096
        $intent=Read-TrialRenewalJson $intentRaw
        $instanceRaw=Read-TrialRenewalStream ($this.Native.ReadRotationInstance($id)) 4096
        $instance=Read-TrialRenewalJson $instanceRaw
        if((Get-TrialRenewalSha $intentRaw) -cne $hashes.StartIntent -or $instance.Status -cne 'INSTANCE_RETURNED' -or
            $instance.TrialId -cne $id -or $instance.ContractSha -cne $intent.ContractSha -or
            $instance.ApprovalId -cne $intent.ApprovalId -or $instance.Fingerprint -cne $intent.Fingerprint -or
            $instance.Instance -cnotmatch '^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$' -or
            [guid]$instance.Instance -eq [guid]::Empty){throw 'HOLD_WRAPPER_INSTANCE_BINDING'}
        return [ordered]@{TrialId=$id;ContractSha=$intent.ContractSha;ApprovalId=$intent.ApprovalId;
            InstanceId=$instance.Instance;Fingerprint=$intent.Fingerprint;StartIntentSha=$hashes.StartIntent;
            InstanceSha=(Get-TrialRenewalSha $instanceRaw);ConsumptionSha=$hashes.StartConsumption;
            ApprovalSha=$hashes.InstalledApproval;WindowSha=$hashes.InstalledWindow}
    }

    [System.Collections.IDictionary] ReadPreserved([string]$id) {
        $hashes=$this.ReadPreservedInputs($id)
        $wrapper=$this.Native.ReadWrapperHold($id)
        $wrapperSha=''
        if($null -ne $wrapper){
            $raw=Read-TrialRenewalStream $wrapper 4096
            Assert-WrapperHoldRecord (Read-TrialRenewalJson $raw) ($this.ReadWrapperBinding($id,$hashes))
            $wrapperSha=Get-TrialRenewalSha $raw
        }
        $legacy=$this.Native.HashRotationHoldEvidence($id,($wrapperSha -ne ''))
        $hashes.FailureEvidence=Get-RotationFailureEvidenceHash $legacy $wrapperSha
        return $hashes
    }

    [void] AssertPreserved([string]$id,[object]$expected) {
        $actual=$this.ReadPreserved($id)
        foreach($name in $actual.Keys){
            if($actual[$name] -cne $expected[$name]){throw 'HOLD_ROTATION_PRESERVED_EVIDENCE'}
        }
    }

    [void] ReadBackTask([object]$plan) {
        $snapshot=& $this.Observe
        if(!$snapshot.WorkerDisabled -or !$snapshot.TaskDisabled -or $snapshot.Instances -ne 0 -or
            $snapshot.RemainingProductProcesses -ne 0 -or $snapshot.UnresolvedProcessPaths -ne 0){
            throw 'HOLD_ROTATION_NOT_IDLE'
        }
        foreach($key in 'WorkerSid','TaskPath','TaskArgumentSha','TaskFingerprintSha'){
            if($snapshot[$key] -cne $plan[$key]){throw 'HOLD_ROTATION_TASK_CHANGED'}
        }
    }

    [void] AssertBaseline([object]$observed,[object]$plan) {
        $this.ReadBackTask($plan)
        $this.Match($plan.NextId,$plan.Prior)
        $this.Plan=$plan
    }

    [void] Match([string]$id,[object]$hashes) {
        foreach($name in $hashes.Keys){
            $raw=Read-TrialRenewalStream ($this.Native.ReadRotationActive($id,$name)) 16777216
            if((Get-TrialRenewalSha $raw) -cne $hashes[$name]){throw 'HOLD_ROTATION_ACTIVE_HASH'}
        }
    }

    [void] AssertStaged([string]$id,[object]$hashes) {
        Assert-TrialRenewalFields $this.Staged @($hashes.Keys)
        foreach($name in $hashes.Keys){
            $bytes=$this.Staged[$name]
            if($bytes -isnot [byte[]] -or (Get-TrialRenewalSha $bytes) -cne $hashes[$name]){
                throw 'HOLD_ROTATION_STAGED_HASH'
            }
        }
    }

    [void] AssertNewPathsAbsent([string]$id){$this.Native.CheckRotationPaths($id)}

    [void] Begin([string]$priorSha,[string]$id,[byte[]]$raw,[byte[]]$signature,[DateTimeOffset]$deadline){
        $this.Native.BeginRotation($priorSha,$id,$raw,$signature,$deadline)
        foreach($name in $this.Plan.Next.Keys){
            if(!$this.Plan.Prior.Contains($name) -or $this.Plan.Prior[$name] -cne $this.Plan.Next[$name]){
                $this.Native.StageRotationFile($name,$this.Staged[$name],$this.Plan.Next[$name],$deadline)
            }
        }
    }

    [void] ActivateNew([string]$name,[string]$hash,[DateTimeOffset]$deadline){
        $this.Native.ActivateRotationFile($name,'',$hash,$deadline)
    }

    [void] Replace([string]$name,[string]$prior,[string]$next,[DateTimeOffset]$deadline){
        $this.Native.ActivateRotationFile($name,$prior,$next,$deadline)
    }

    [void] AssertActivated([object]$observed,[object]$plan){
        $this.Match($plan.NextId,$plan.Next)
        $this.ReadBackTask($plan)
    }

    [void] Commit([string]$sha,[DateTimeOffset]$deadline){$this.Native.CommitRotation($sha,$deadline)}

    [void] Restore([object]$plan){
        $names=@($plan.Next.Keys)
        [Array]::Reverse($names)
        foreach($name in $names){
            if(!$plan.Prior.Contains($name) -or $plan.Prior[$name] -cne $plan.Next[$name]){
                $this.Native.RestoreRotationFile($name,[string]$plan.Prior[$name],$plan.Next[$name])
            }
        }
        $this.Match($plan.NextId,$plan.Prior)
    }
}
