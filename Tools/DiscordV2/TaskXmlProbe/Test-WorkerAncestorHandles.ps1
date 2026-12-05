#Requires -Version 7.5
param([switch]$CompileOnly,[switch]$FullPolicy,[switch]$CallMatrix,[switch]$AppExactMask)
$ErrorActionPreference='Stop'
if($AppExactMask){$CallMatrix=$true}
if($CallMatrix){$FullPolicy=$true}
Add-Type -TypeDefinition @"
using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.Win32.SafeHandles;

public static class WorkerAncestorHandleProbe
{
    [StructLayout(LayoutKind.Sequential)]
    private struct SidEntry { public IntPtr Sid; public uint Attributes; }

    [DllImport("advapi32.dll",SetLastError=true)]
    private static extern bool CreateRestrictedToken(IntPtr token,uint flags,uint disabled,
        ref SidEntry disabledSid,uint removed,IntPtr privileges,uint restricted,ref SidEntry restrictingSid,
        out SafeAccessTokenHandle result);

    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    private static extern SafeFileHandle CreateFileW(string path,uint access,uint share,IntPtr security,
        uint mode,uint flags,IntPtr template);

    public static SafeAccessTokenHandle Restricted(bool useRestrictingSid)
    {
        using var identity=WindowsIdentity.GetCurrent();
        var administrators=new SecurityIdentifier("S-1-5-32-544");
        var user=identity.User!;
        byte[] adminBytes=new byte[administrators.BinaryLength], userBytes=new byte[user.BinaryLength];
        administrators.GetBinaryForm(adminBytes,0);
        user.GetBinaryForm(userBytes,0);
        var admin=GCHandle.Alloc(adminBytes,GCHandleType.Pinned);
        var self=GCHandle.Alloc(userBytes,GCHandleType.Pinned);
        try {
            var disabled=new SidEntry{Sid=admin.AddrOfPinnedObject()};
            var restricted=new SidEntry{Sid=self.AddrOfPinnedObject()};
            if(!CreateRestrictedToken(identity.Token,1,1,ref disabled,0,IntPtr.Zero,useRestrictingSid ? 1U : 0U,ref restricted,out var token))
                throw new Win32Exception(Marshal.GetLastWin32Error());
            return token;
        } finally { self.Free();admin.Free(); }
    }

    public static int Open(SafeAccessTokenHandle token,string path,uint access)
        => WindowsIdentity.RunImpersonated(token,() => {
            using var identity=WindowsIdentity.GetCurrent();
            if(new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator))
                throw new InvalidOperationException("HOLD_TEST_TOKEN_IS_ADMIN");
            using var handle=CreateFileW(path,access,1,IntPtr.Zero,3,0x02200000,IntPtr.Zero);
            return handle.IsInvalid ? Marshal.GetLastWin32Error() : 0;
        });
}
"@ -CompilerOptions '/nullable:enable'
if($FullPolicy){
    . (Join-Path $PSScriptRoot 'WorkerAncestorFullPolicy.ps1')
}
if($CompileOnly){'WORKER_DIRECTORY_PROBE_COMPILED_NO_FIXTURE';return}
$actor=[Security.Principal.WindowsIdentity]::GetCurrent()
try {
    if(!([Security.Principal.WindowsPrincipal]::new($actor)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)){
        throw 'HOLD_TEST_ADMIN_REQUIRED'
    }
    $subject=$actor.User.Value
}finally{$actor.Dispose()}
$workingRoot=if($FullPolicy){
    (Resolve-Path -LiteralPath ([Environment]::GetFolderPath('CommonApplicationData'))).Path
}else{
    [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../..'))
}
$fixture=Join-Path $workingRoot ('.worker-handle-fixture-'+[guid]::NewGuid().ToString('N'))
if(Test-Path -LiteralPath $fixture){throw 'HOLD_TEST_FIXTURE_EXISTS'}
$baseAcl='O:BAG:SYD:P(A;;FA;;;SY)(A;;FA;;;BA)'
function New-FixtureDirectory([string]$Path,[uint32]$SubjectMask){
    $acl=[Security.AccessControl.DirectorySecurity]::new()
    $suffix=if($SubjectMask){'(A;;0x{0:X8};;;{1})' -f $SubjectMask,$subject}else{''}
    $acl.SetSecurityDescriptorSddlForm($baseAcl+$suffix)
    $null=[IO.FileSystemAclExtensions]::CreateDirectory($acl,$Path)
}
$token=[WorkerAncestorHandleProbe]::Restricted(!$AppExactMask)
try {
    New-FixtureDirectory $fixture 0x1200A9
    if($FullPolicy){
        Test-WorkerAncestorFullPolicy $fixture $token $subject -CallMatrix:$CallMatrix -AppExactMask:$AppExactMask
        return
    }
    $forbidden=[ordered]@{CreateSubdirectory=4;DeleteChild=0x40;WriteAttributes=0x100;Delete=0x10000;WriteDacl=0x40000;WriteOwner=0x80000}
    $rows=@(foreach($variant in ([ordered]@{AdminOnly=0;ExactMask=0x120080;MinusAttributes=0x120000;MinusReadControl=0x100080;MinusSynchronize=0x020080}).GetEnumerator()){
        $parent=Join-Path $fixture $variant.Key
        $child=Join-Path $parent 'Code'
        $evidence=Join-Path $parent 'Evidence'
        New-FixtureDirectory $parent $variant.Value
        New-FixtureDirectory $child 0x1200A9
        New-FixtureDirectory $evidence 0x1200AB
        $denied=[ordered]@{}
        foreach($key in $forbidden.Keys){$denied[$key]=[WorkerAncestorHandleProbe]::Open($token,$parent,$forbidden[$key])}
        [ordered]@{Variant=$variant.Key;ParentMask=('0x{0:X8}' -f $variant.Value);
            ParentOpenWin32=[WorkerAncestorHandleProbe]::Open($token,$parent,0x120080);
            CodeOpenWin32=[WorkerAncestorHandleProbe]::Open($token,$child,0x120080);
            EvidenceOpenWin32=[WorkerAncestorHandleProbe]::Open($token,$evidence,0x120080);
            ParentCreateFileWin32=[WorkerAncestorHandleProbe]::Open($token,$parent,2);
            CodeCreateFileWin32=[WorkerAncestorHandleProbe]::Open($token,$child,2);
            EvidenceCreateFileWin32=[WorkerAncestorHandleProbe]::Open($token,$evidence,2);
            ForbiddenParentOpenWin32=$denied}
    })
    [ordered]@{Token='RESTRICTED_FIXTURE_SUBSTITUTE_NOT_PRODUCTION_BATCH_TOKEN';RequestedMask='0x00120080';
        ExpectedRowsPass=(@($rows | Where-Object {
            $_.ParentOpenWin32 -ne $(if($_.Variant -eq 'ExactMask'){0}else{5}) -or
            $_.CodeOpenWin32 -ne 0 -or $_.EvidenceOpenWin32 -ne 0 -or
            $_.ParentCreateFileWin32 -ne 5 -or $_.CodeCreateFileWin32 -ne 5 -or $_.EvidenceCreateFileWin32 -ne 0 -or
            @($_.ForbiddenParentOpenWin32.Values | Where-Object {$_ -ne 5}).Count -ne 0
        }).Count -eq 0);Rows=$rows} | ConvertTo-Json -Depth 6
}finally{
    $token.Dispose()
    if(Test-Path -LiteralPath $fixture){
        $resolved=(Resolve-Path -LiteralPath $fixture).Path
        if($resolved -ine $fixture -or [IO.Path]::GetDirectoryName($resolved) -ine $workingRoot -or
           ((Get-Item -LiteralPath $resolved -Force).Attributes -band [IO.FileAttributes]::ReparsePoint)){
            throw 'HOLD_TEST_FIXTURE_CLEANUP_PATH'
        }
        Remove-Item -LiteralPath $resolved -Recurse -Force
    }
}
