# Dot-source only from the isolated fixture entry point.
& (Join-Path $PSScriptRoot 'Read-WorkerProtectedPaths.ps1') -CompileOnly | Out-Null
$native=Join-Path $PSScriptRoot '../NativeBatch/Supervisor/AdmissionWindows.cs'
if((Get-FileHash -LiteralPath $native).Hash -cne 'E3F26B1CADD34CC4D59D912D3FC252612FE9AA4062814067A3F83F95381F0E6F'){throw 'HOLD_WORKER_FULL_POLICY_SOURCE_PIN'}
$source=Get-Content -LiteralPath $native -Raw
$patterns=@(
    '(?ms)^    \[StructLayout\(LayoutKind.Sequential\)\] internal struct Mapping.*?(?=^    \[DllImport\("advapi32.dll",\s*CharSet=CharSet.Unicode,\s*SetLastError=true\)\])'
    '(?m)^    \[DllImport\("kernel32.dll"\)\] private static extern nint LocalFree.*'
    '(?ms)^    internal static void Check\(bool value\).*?(?=^    internal static nint Token\()'
    '(?ms)^    internal static SafeFileHandle Pin\(string path.*?(?=^    internal sealed class KernelSecurity)'
)
$parts=foreach($pattern in $patterns){
    $match=[regex]::Match($source,$pattern)
    if(!$match.Success){throw ("HOLD_WORKER_FULL_POLICY_SOURCE_SHAPE: "+$pattern)}
    $match.Value
}
# 제품의 비교 조건을 유지하고 격리 로그에만 Win32 및 비교 결과를 더합니다.
$nativeParts=$parts -join "`n"
$check='        AdmissionPolicy.Require(length>0 && length<final.Capacity && string.Equals(final.ToString(),"\\\\?\\"+Path.GetFullPath(path),StringComparison.OrdinalIgnoreCase),failure);'
$detail=@'
        int error=length==0 ? Marshal.GetLastWin32Error() : 0;
        string expected="\\\\?\\"+Path.GetFullPath(path);
        AdmissionPolicy.Require(length>0 && length<final.Capacity && string.Equals(final.ToString(),expected,StringComparison.OrdinalIgnoreCase),
            $"{failure}; Win32={error}; Expected={expected}; Returned={final}");
'@
if(!$nativeParts.Contains($check)){throw 'HOLD_FINAL_PATH_CAPTURE_SITE'}
$nativeParts=$nativeParts.Replace($check,$detail)
Add-Type -TypeDefinition @"
using System;
using System.IO;
using System.Text;
using System.ComponentModel;
using System.Security.Principal;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

public static class WorkerFullPathNative {
    internal struct Attributes { }
    private static class AdmissionPolicy {
        internal static void Require(bool condition,string code) {
            if(!condition) throw new InvalidOperationException(code);
        }
    }
    private static class Native {
        [DllImport("kernel32.dll",SetLastError=true)] internal static extern bool GetHandleInformation(nint handle,out uint flags);
        [DllImport("kernel32.dll")] internal static extern bool CloseHandle(nint handle);
    }
$nativeParts
    public static byte[] Read(SafeAccessTokenHandle token,string path) =>
        WindowsIdentity.RunImpersonated(token,() => {
            using var handle=Pin(path,true);
            return Descriptor(handle.DangerousGetHandle(),1);
        });
    public static bool Grants(byte[] descriptor,SafeAccessTokenHandle token,uint access)
        => Allowed(descriptor,token.DangerousGetHandle(),access);
}
"@ -CompilerOptions '/nullable:enable'

function Test-WorkerAncestorFullPolicy($Fixture,$Token,[string]$Subject){
    $parent=Join-Path $Fixture 'ProtectedParent'
    $app=Join-Path $parent 'ProtectedApp'
    $code=Join-Path $app 'Code'
    $evidence=Join-Path $app 'Evidence'
    New-FixtureDirectory $parent 0
    New-FixtureDirectory $app 0
    New-FixtureDirectory $code 0x1200A9
    New-FixtureDirectory $evidence 0x1200AB
    $baselineWin32=try{[void][WorkerFullPathNative]::Read($Token,$parent);0}catch{
        $cause=$_.Exception.GetBaseException()
        if($cause -isnot [ComponentModel.Win32Exception]){throw}
        $cause.NativeErrorCode
    }
    $before=@{}
    $leafBefore=@{}
    $sections=[Security.AccessControl.AccessControlSections]'Owner,Group,Access'
    foreach($path in $code,$evidence){
        $leafBefore[$path]=(Get-Acl -LiteralPath $path).GetSecurityDescriptorSddlForm($sections)
    }
    $aclChanges=@(foreach($path in $parent,$app){
        $acl=Get-Acl -LiteralPath $path
        $before[$path]=$acl.GetSecurityDescriptorSddlForm($sections)
        $rule=[Security.AccessControl.FileSystemAccessRule]::new([Security.Principal.SecurityIdentifier]::new($Subject),[Security.AccessControl.FileSystemRights]0x120000,'None','None','Allow')
        $acl.AddAccessRule($rule)
        [IO.FileSystemAclExtensions]::SetAccessControl([IO.DirectoryInfo]::new($path),$acl)
        [ordered]@{Path=$path;Before=$before[$path];Applied=(Get-Acl -LiteralPath $path).GetSecurityDescriptorSddlForm($sections)}
    })
    $rows=@(foreach($path in $Fixture,$parent,$app,$code,$evidence){
        $isEvidence=$path -eq $evidence
        $ancestor=$path -notin @($code,$evidence)
        try {
            $sd=[WorkerFullPathNative]::Read($Token,$path)
        } catch {
            $cause=$_.Exception.GetBaseException()
            [ordered]@{Name=[IO.Path]::GetFileName($path);Path=$path;Pass=$false;Failure=$cause.Message;
                Win32=if($cause -is [ComponentModel.Win32Exception]){$cause.NativeErrorCode}else{$null}}
            continue
        }
        $descriptor=[WorkerPathDescriptorReview]::Check($sd,$Subject,$isEvidence,$ancestor)
        [uint32]$mutation=0xD0040
        if(!$ancestor){$mutation=$mutation -bor $(if($isEvidence){0x114}else{0x116})}
        $granted=@(for([uint32]$bit=1;$bit -le 0x80000;$bit=$bit -shl 1){
            if(($mutation -band $bit) -and [WorkerFullPathNative]::Grants($sd,$Token,$bit)){
                '0x{0:X8}' -f $bit
            }
        })
        $create=[WorkerFullPathNative]::Grants($sd,$Token,2)
        [ordered]@{Name=[IO.Path]::GetFileName($path);Descriptor=$descriptor;GrantedMutation=$granted;
            FileCreate=$create;Pass=($descriptor -eq 'PASS' -and $granted.Count -eq 0 -and $create -eq $isEvidence)}
    })
    $leavesUnchanged=@(foreach($path in $code,$evidence){
        $after=(Get-Acl -LiteralPath $path).GetSecurityDescriptorSddlForm($sections)
        [ordered]@{Path=$path;Before=$leafBefore[$path];After=$after;Matches=($after -ceq $leafBefore[$path])}
    })
    $rollback=@(foreach($path in $parent,$app){
        $restore=[Security.AccessControl.DirectorySecurity]::new()
        $restore.SetSecurityDescriptorSddlForm($before[$path],[Security.AccessControl.AccessControlSections]::Access)
        [IO.FileSystemAclExtensions]::SetAccessControl([IO.DirectoryInfo]::new($path),$restore)
        $restored=(Get-Acl -LiteralPath $path).GetSecurityDescriptorSddlForm($sections)
        [ordered]@{Path=$path;Before=$before[$path];Restored=$restored;Matches=($restored -ceq $before[$path])}
    })
    [ordered]@{Token='RESTRICTED_FIXTURE_SUBSTITUTE_NOT_PRODUCTION_BATCH_TOKEN';BaselineWin32=$baselineWin32;
        Candidate='0x00120000_NON_INHERITING';Rows=$rows;AclChanges=$aclChanges;Rollback=$rollback;Leaves=$leavesUnchanged;
        RollbackExact=($false -notin $rollback.Matches);LeafDescriptorsUnchanged=($false -notin $leavesUnchanged.Matches);
        Pass=($baselineWin32 -eq 5 -and $false -notin $leavesUnchanged.Matches -and $false -notin $rollback.Matches -and @($rows | Where-Object {!$_.Pass}).Count -eq 0)} |
        ConvertTo-Json -Depth 6
}
