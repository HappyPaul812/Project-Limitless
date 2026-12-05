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

    public sealed record Steps(int OpenWin32,int? AttributeWin32,int? NormalizedWin32,
        string? NormalizedPath,int? OpenedNameWin32,int? DescriptorWin32,int? HandleFlagsWin32);

    public static Steps Probe(SafeAccessTokenHandle token,string path) =>
        WindowsIdentity.RunImpersonated(token,() => {
            using var handle=CreateFileW(path,0x120080,1,0,3,0x02200000,0);
            if(handle.IsInvalid)
                return new Steps(Marshal.GetLastWin32Error(),null,null,null,null,null,null);
            int attributes=GetFileInformationByHandleEx(handle,9,out _,8) ? 0 : Marshal.GetLastWin32Error();
            var name=new StringBuilder(32768);
            uint normalized=GetFinalPathNameByHandleW(handle,name,(uint)name.Capacity,0);
            int normalizedError=normalized==0 ? Marshal.GetLastWin32Error() : 0;
            string? normalizedPath=normalized>0 && normalized<name.Capacity ? name.ToString() : null;
            name.Clear();
            uint opened=GetFinalPathNameByHandleW(handle,name,(uint)name.Capacity,8);
            int openedError=opened==0 ? Marshal.GetLastWin32Error() : 0;
            uint sdError=GetSecurityInfo(handle.DangerousGetHandle(),1,7,out _,out _,out _,out _,out var sd);
            if(sd!=0)LocalFree(sd);
            int flags=Native.GetHandleInformation(handle.DangerousGetHandle(),out _) ? 0 : Marshal.GetLastWin32Error();
            return new Steps(0,attributes,normalizedError,normalizedPath,openedError,(int)sdError,flags);
        });

    [DllImport("advapi32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    private static extern bool SetFileSecurityW(string path,uint information,byte[] descriptor);
    public static int RestoreDacl(string path,byte[] descriptor)
        => SetFileSecurityW(path,0x80000004,descriptor) ? 0 : Marshal.GetLastWin32Error();
}
"@ -CompilerOptions '/nullable:enable'

function Test-WorkerAncestorFullPolicy($Fixture,$Token,[string]$Subject,[switch]$CallMatrix,[switch]$AppExactMask,[switch]$ActualWorker){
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
        $mask=if($AppExactMask -and $path -eq $app){0x120080}else{0x120000}
        $rule=[Security.AccessControl.FileSystemAccessRule]::new([Security.Principal.SecurityIdentifier]::new($Subject),[Security.AccessControl.FileSystemRights]$mask,'None','None','Allow')
        $acl.AddAccessRule($rule)
        [IO.FileSystemAclExtensions]::SetAccessControl([IO.DirectoryInfo]::new($path),$acl)
        [ordered]@{Path=$path;Before=$before[$path];Applied=(Get-Acl -LiteralPath $path).GetSecurityDescriptorSddlForm($sections)}
    })
    $calls=@(if($CallMatrix){
        $other=[WorkerAncestorHandleProbe]::Restricted([bool]$AppExactMask)
        $modes=if($AppExactMask){[ordered]@{RestrictingSid=$other;DenyOnly=$Token}}
            else{[ordered]@{RestrictingSid=$Token;DenyOnly=$other}}
        try{
            foreach($mode in $modes.GetEnumerator()){
                foreach($path in $Fixture,$parent,$app,$code,$evidence){
                    $steps=[WorkerFullPathNative]::Probe($mode.Value,$path)
                    $firstFailure=if($steps.OpenWin32){'CreateFileW'}
                        elseif($steps.AttributeWin32){'GetFileInformationByHandleEx'}
                        elseif($steps.NormalizedWin32){'GetFinalPathNameByHandleW_Normalized'}
                        elseif($steps.NormalizedPath -ine ('\\?\'+[IO.Path]::GetFullPath($path))){'NormalizedPathMismatch'}
                        elseif($steps.HandleFlagsWin32){'GetHandleInformation'}
                        elseif($steps.DescriptorWin32){'GetSecurityInfo'}
                    [ordered]@{Token=$mode.Key;Path=$path;DesiredAccess='0x00120080';SecurityInformation=7;
                        FirstProductCallFailure=$firstFailure;Steps=$steps}
                }
            }
        }finally{$other.Dispose()}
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
        $restoreWin32=if($CallMatrix -or $ActualWorker){
            [WorkerFullPathNative]::RestoreDacl($path,$restore.GetSecurityDescriptorBinaryForm())
        }else{
            [IO.FileSystemAclExtensions]::SetAccessControl([IO.DirectoryInfo]::new($path),$restore)
            0
        }
        $restored=(Get-Acl -LiteralPath $path).GetSecurityDescriptorSddlForm($sections)
        [ordered]@{Path=$path;Before=$before[$path];Restored=$restored;RestoreWin32=$restoreWin32;
            Matches=($restoreWin32 -eq 0 -and $restored -ceq $before[$path])}
    })
    [ordered]@{Token=if($ActualWorker){'ACTUAL_WORKER_BATCH_TOKEN_ISOLATED_PATHS'}elseif($AppExactMask){'DENY_ONLY_FIXTURE_SUBSTITUTE_NOT_PRODUCTION_BATCH_TOKEN'}else{'RESTRICTED_FIXTURE_SUBSTITUTE_NOT_PRODUCTION_BATCH_TOKEN'};
        BaselineWin32=$baselineWin32;
        Candidate=if($AppExactMask){'PARENT_0x00120000_APP_0x00120080_NON_INHERITING'}else{'0x00120000_NON_INHERITING'};
        Rows=$rows;Calls=$calls;AclChanges=$aclChanges;Rollback=$rollback;Leaves=$leavesUnchanged;
        RollbackExact=($false -notin $rollback.Matches);LeafDescriptorsUnchanged=($false -notin $leavesUnchanged.Matches);
        Pass=($baselineWin32 -eq 5 -and $false -notin $leavesUnchanged.Matches -and $false -notin $rollback.Matches -and @($rows | Where-Object {!$_.Pass}).Count -eq 0)} |
        ConvertTo-Json -Depth 6
}
