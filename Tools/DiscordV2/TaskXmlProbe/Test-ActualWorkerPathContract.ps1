#Requires -Version 7.5
param([switch]$CompileOnly,[switch]$VerifyApplied,[switch]$AccountReadOnly)
$ErrorActionPreference='Stop'
if($AccountReadOnly -and $VerifyApplied){throw 'HOLD_WORKER_DIAGNOSTIC_MODE'}
if($AccountReadOnly){
    $reader=Join-Path $PSScriptRoot 'WorkerAccountReadDiagnostic.ps1'
    if((Get-FileHash -LiteralPath $reader).Hash -cne '39B6E1019D4B1736A62B70B414A868EFB6B18166538E281AB04B338C0A38B18D'){throw 'HOLD_WORKER_ACCOUNT_READER_PIN'}
    . $reader
}
. (Join-Path $PSScriptRoot 'WorkerAncestorFullPolicy.ps1')
Add-Type -TypeDefinition @"
using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using Microsoft.Win32.SafeHandles;

public static class WorkerBatchPathToken
{
    [DllImport("advapi32.dll",EntryPoint="LogonUserW",CharSet=CharSet.Unicode,SetLastError=true)]
    private static extern bool Logon(string user,string computer,IntPtr password,int kind,int provider,out SafeAccessTokenHandle token);

    [DllImport("advapi32.dll",SetLastError=true)]
    private static extern bool GetTokenInformation(SafeAccessTokenHandle token,int kind,IntPtr buffer,int length,out int required);

    public static SafeAccessTokenHandle Acquire(string user,SecureString password)
    {
        IntPtr secret=Marshal.SecureStringToGlobalAllocUnicode(password);
        try{
            if(!Logon(user,Environment.MachineName,secret,4,0,out var token))
                throw new Win32Exception(Marshal.GetLastWin32Error());
            return token;
        }finally{Marshal.ZeroFreeGlobalAllocUnicode(secret);}
    }

    public static int RestrictingSidCount(SafeAccessTokenHandle token,string expectedSid)
    {
        using var identity=new WindowsIdentity(token.DangerousGetHandle());
        if(identity.User?.Value!=expectedSid || new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator) ||
            identity.Groups==null || !identity.Groups.Contains(new SecurityIdentifier("S-1-5-3")))
            throw new InvalidOperationException("HOLD_ACTUAL_WORKER_TOKEN_BINDING");
        if(GetTokenInformation(token,11,IntPtr.Zero,0,out int size) ||
            Marshal.GetLastWin32Error()!=122 || size<4 || size>65536)
            throw new InvalidOperationException("HOLD_RESTRICTING_SID_SIZE");
        IntPtr buffer=Marshal.AllocHGlobal(size);
        try{
            if(!GetTokenInformation(token,11,buffer,size,out _))
                throw new Win32Exception(Marshal.GetLastWin32Error());
            int count=Marshal.ReadInt32(buffer);
            if(count<0 || count>(size-4)/IntPtr.Size)
                throw new InvalidOperationException("HOLD_RESTRICTING_SID_LAYOUT");
            return count;
        }finally{Marshal.FreeHGlobal(buffer);}
    }
}
"@
if($CompileOnly){'ACTUAL_WORKER_PATH_DIAGNOSTIC_COMPILED_NO_ACCOUNT_ACCESS';return}

$actor=[Security.Principal.WindowsIdentity]::GetCurrent()
try{
    $operator=[Security.Principal.NTAccount]::new([Environment]::MachineName,'windows').Translate([Security.Principal.SecurityIdentifier])
    if(!$actor.User.Equals($operator) -or !([Security.Principal.WindowsPrincipal]::new($actor)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)){
        throw 'HOLD_WORKER_PATH_ADMIN_TOKEN'
    }
}finally{$actor.Dispose()}

$bindingPath='F:\study\codex\Project-Limitless\Temp\DV2Fix20261128\TaskPrep\Read-TaskWorkerBinding.ps1'
if((Get-FileHash -LiteralPath $bindingPath).Hash -cne 'DECB4BFF132174D1F956F69BCE59BF0031EC0959CCCD560BF8EA2BCEB0F0B23C'){
    throw 'HOLD_WORKER_BINDING_READER_PIN'
}
$bindingOutput=@(& $bindingPath)
if($bindingOutput[0] -cne 'PRODUCT_NATIVE_BINDING_LOCAL_VALUES_VERIFIED_ORIGINAL_RECEIPT_UNVERIFIED'){throw 'HOLD_WORKER_BINDING'}
$binding=$bindingOutput[-1] | ConvertFrom-Json
Import-Module (Join-Path $env:windir 'System32/WindowsPowerShell/v1.0/Modules/Microsoft.PowerShell.LocalAccounts/1.0.0.0/Microsoft.PowerShell.LocalAccounts.psd1')
$sid=[Security.Principal.SecurityIdentifier]::new($binding.Worker)
$worker=Get-LocalUser -SID $sid
function Confirm-DisabledTask{
    $scheduler=New-Object -ComObject 'Schedule.Service'
    $scheduler.Connect()
    $task=$scheduler.GetFolder('\').GetTask($binding.TaskPath.TrimStart('\'))
    if($task.Enabled -or $task.GetInstances(0).Count -ne 0){throw 'HOLD_TEST_TASK_NOT_DISABLED_IDLE'}
}
Confirm-DisabledTask
if($worker.Enabled){throw 'HOLD_TEST_WORKER_NOT_DISABLED'}
$confirmation=if($AccountReadOnly){'CHECK-WORKER-ACCOUNT-91'}else{'CHECK-WORKER-PATH-TOKEN'}
if((Read-Host "Worker 일시 활성화·배치 토큰 조회·비활성 복귀 별도 승인 후 $confirmation 입력") -cne $confirmation){
    throw 'HOLD_WORKER_PATH_TOKEN_APPROVAL'
}

$workingRoot=(Resolve-Path -LiteralPath ([Environment]::GetFolderPath('CommonApplicationData'))).Path
$fixture=Join-Path $workingRoot ('.worker-batch-path-fixture-'+[guid]::NewGuid().ToString('N'))
if(Test-Path -LiteralPath $fixture){throw 'HOLD_TEST_FIXTURE_EXISTS'}
function New-FixtureDirectory([string]$Path,[uint32]$SubjectMask){
    $acl=[Security.AccessControl.DirectorySecurity]::new()
    $suffix=if($SubjectMask){'(A;;0x{0:X8};;;{1})' -f $SubjectMask,$sid.Value}else{''}
    $acl.SetSecurityDescriptorSddlForm('O:BAG:SYD:P(A;;FA;;;SY)(A;;FA;;;BA)'+$suffix)
    $null=[IO.FileSystemAclExtensions]::CreateDirectory($acl,$Path)
}
$password=Read-Host '기존 전용 Worker 암호 입력' -AsSecureString
$token=$null
$activationAttempted=$false
try{
    if(!$password -or $password.Length -eq 0){throw 'HOLD_EMPTY_PASSWORD'}
    if(!$VerifyApplied -and !$AccountReadOnly){New-FixtureDirectory $fixture 0x1200A9}
    Confirm-DisabledTask
    if((Get-LocalUser -SID $sid).Enabled){throw 'HOLD_WORKER_STATE_CHANGED'}
    $activationAttempted=$true
    Enable-LocalUser -SID $sid
    $token=[WorkerBatchPathToken]::Acquire($worker.Name,$password)
    if($AccountReadOnly){
        $null=[WorkerBatchPathToken]::RestrictingSidCount($token,$sid.Value)
        [WorkerAccountReadDiagnostic]::Probe($token,$sid.Value) | ConvertTo-Json -Compress
        return
    }
    Disable-LocalUser -SID $sid
    if((Get-LocalUser -SID $sid).Enabled){throw 'HOLD_WORKER_DISABLE_READBACK'}
    $count=[WorkerBatchPathToken]::RestrictingSidCount($token,$sid.Value)
    "WORKER_RESTRICTING_SID_COUNT=$count"
    if($count -ne 0){throw 'HOLD_WORKER_TOKEN_DIFFERS_FROM_PASS_FIXTURE'}
    if($VerifyApplied){
        foreach($path in 'C:\','C:\ProgramData','C:\ProgramData\Limitless','C:\ProgramData\Limitless\DiscordV2',$binding.CodeRoot,$binding.EvidenceRoot){
            $evidence=$path -ieq $binding.EvidenceRoot
            $ancestor=$path -notin @($binding.CodeRoot,$binding.EvidenceRoot)
            $changedAncestor=$path -in @('C:\ProgramData\Limitless','C:\ProgramData\Limitless\DiscordV2')
            try{$sd=[WorkerFullPathNative]::Read($token,$path)}
            catch{throw "HOLD_APPLIED_WORKER_PATH $path $($_.Exception.GetBaseException().Message)"}
            $policy=[WorkerPathDescriptorReview]::Check($sd,$sid.Value,$evidence,$ancestor)
            if($policy -cne 'PASS'){throw "HOLD_APPLIED_WORKER_DESCRIPTOR $path $policy"}
            [uint32]$mutation=0xD0040
            if(!$ancestor){$mutation=$mutation -bor $(if($evidence){0x114}else{0x116})}
            if($changedAncestor){$mutation=$mutation -bor 0x116}
            for([uint32]$bit=1;$bit -le 0x80000;$bit=$bit -shl 1){
                if(($mutation -band $bit) -and [WorkerFullPathNative]::Grants($sd,$token,$bit)){
                    throw ('HOLD_APPLIED_WORKER_MUTATION {0} 0x{1:X8}' -f $path,$bit)
                }
            }
            $create=[WorkerFullPathNative]::Grants($sd,$token,2)
            if(($evidence -and !$create) -or (!$ancestor -and !$evidence -and $create) -or
                ($changedAncestor -and $create)){
                throw "HOLD_APPLIED_WORKER_FILE_CREATE $path"
            }
            "WORKER_APPLIED_PATH_PASS=$path"
        }
        'WORKER_APPLIED_PATH_CONTRACT_PASS'
        return
    }
    $operating=@(foreach($path in 'C:\','C:\ProgramData','C:\ProgramData\Limitless','C:\ProgramData\Limitless\DiscordV2',$binding.CodeRoot,$binding.EvidenceRoot){
        [ordered]@{Path=$path;Steps=[WorkerFullPathNative]::Probe($token,$path)}
    })
    [ordered]@{UnmodifiedOperatingPaths=$operating} | ConvertTo-Json -Depth 5
    $report=Test-WorkerAncestorFullPolicy $fixture $token $sid.Value -AppExactMask -ActualWorker
    $report
    if(!(($report | ConvertFrom-Json).Pass)){throw 'HOLD_ACTUAL_WORKER_PATH_FIXTURE'}
}finally{
    try{
        if($token){$token.Dispose()}
        if($password){$password.Dispose()}
        if($activationAttempted -and (Get-LocalUser -SID $sid).Enabled){Disable-LocalUser -SID $sid}
        if((Get-LocalUser -SID $sid).Enabled){throw 'HOLD_WORKER_DISABLE_READBACK'}
        'WORKER_DISABLED_READBACK_NO_TASK_CHANGE'
        Confirm-DisabledTask
        'TASK_DISABLED_IDLE_READBACK'
    }finally{
        if(Test-Path -LiteralPath $fixture){
            $resolved=(Resolve-Path -LiteralPath $fixture).Path
            if($resolved -ine $fixture -or [IO.Path]::GetDirectoryName($resolved) -ine $workingRoot -or
               ((Get-Item -LiteralPath $resolved -Force).Attributes -band [IO.FileAttributes]::ReparsePoint)){
                throw 'HOLD_BATCH_FIXTURE_CLEANUP_PATH'
            }
            Remove-Item -LiteralPath $resolved -Recurse -Force
        }
    }
}
