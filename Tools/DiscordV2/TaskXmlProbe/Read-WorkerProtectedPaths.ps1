#Requires -Version 7.5
param([switch]$CompileOnly)
$ErrorActionPreference='Stop'
$policy=Join-Path $PSScriptRoot '../NativeBatch/Supervisor/AdmissionPolicy.cs'
if((Get-FileHash -LiteralPath $policy).Hash -cne '714B37DAB21A7C2D910E320D6CA9D02528B49EB9F511942F0210CB56D842D323'){throw 'HOLD_PATH_DIAGNOSTIC_SOURCE_PIN'}
$text=Get-Content -LiteralPath $policy -Raw
$parts=@(
    [regex]::Match($text,'(?m)^    internal const uint Delete .*').Value
    [regex]::Match($text,'(?m)^    internal const uint OwnerMutation .*').Value
    [regex]::Match($text,'(?m)^    internal const string SystemSid .*').Value
    [regex]::Match($text,'(?ms)^    internal static void Require\(.*?^    \{ if \(!condition\).*?\}').Value
    [regex]::Match($text,'(?m)^    internal static bool TrustedOwner\(.*').Value
    [regex]::Match($text,'(?ms)^    internal static void Descriptor\(.*?(?=^    internal static void ForeignHandles)').Value
)
if(@($parts | Where-Object {$_}).Count -ne 6){throw 'HOLD_PATH_DIAGNOSTIC_SOURCE_SHAPE'}
Add-Type -TypeDefinition (@"
using System;
using System.Security.AccessControl;
public static class WorkerPathDescriptorReview {
$($parts -join "`n")
    public static string Check(byte[] bytes, string worker, bool evidence, bool ancestor) {
        try { Descriptor(new RawSecurityDescriptor(bytes,0),worker,evidence,ancestor); return "PASS"; }
        catch(InvalidOperationException e) { return e.Message; }
    }
}
"@)
if($CompileOnly){'WORKER_PATH_DIAGNOSTIC_COMPILED_NO_PATH_ACCESS';return}

$root='C:\ProgramData\Limitless\DiscordV2'
$trial=Get-Content -Raw -LiteralPath (Join-Path $root 'Code/TrialContract.json') | ConvertFrom-Json
$worker=[Security.Principal.SecurityIdentifier]::new([string]$trial.Scope.WorkerSid).Value
$paths=[ordered]@{}
foreach($leaf in 'Code','Evidence'){
    $chain=[Collections.Generic.Stack[IO.DirectoryInfo]]::new()
    for($directory=[IO.DirectoryInfo]::new((Join-Path $root $leaf));$directory;$directory=$directory.Parent){$chain.Push($directory)}
    while($chain.Count){$path=$chain.Pop().FullName;$paths[$path]=if($path -eq (Join-Path $root $leaf)){$leaf}else{'Ancestor'}}
}
$rows=foreach($path in $paths.Keys){
    $role=$paths[$path]
    try {
        $item=Get-Item -LiteralPath $path -Force
        if(!$item.PSIsContainer -or ($item.Attributes -band [IO.FileAttributes]::ReparsePoint)){
            [ordered]@{Path=$path;Role=$role;Result='REPARSE_OR_FILE_KIND';Attributes=[string]$item.Attributes}
            continue
        }
        $acl=Get-Acl -LiteralPath $path
        $bytes=$acl.GetSecurityDescriptorBinaryForm()
        $sd=[Security.AccessControl.RawSecurityDescriptor]::new($bytes,0)
        $aces=@(foreach($ace in $sd.DiscretionaryAcl){
            if($ace -is [Security.AccessControl.KnownAce]){
                [ordered]@{Principal=if($ace.SecurityIdentifier.Value -eq $worker){'WORKER'}else{$ace.SecurityIdentifier.Value};
                    AceType=[string]$ace.AceType;Flags=[string]$ace.AceFlags;Mask=('0x{0:X8}' -f $ace.AccessMask)}
            }else{[ordered]@{AceType=[string]$ace.AceType;Flags=[string]$ace.AceFlags}}
        })
        [ordered]@{Path=$path;Role=$role;OwnerSid=$sd.Owner.Value;DaclProtected=$acl.AreAccessRulesProtected;
            Attributes=[string]$item.Attributes;Result=[WorkerPathDescriptorReview]::Check($bytes,$worker,($role -eq 'Evidence'),($role -eq 'Ancestor'));Aces=$aces}
    }catch{
        [ordered]@{Path=$path;Role=$role;Result='ADMIN_READ_FAILED';HResult=('0x{0:X8}' -f $_.Exception.GetBaseException().HResult)}
    }
}
[ordered]@{TrialId=$trial.TrialId;ConfiguredPathMatches=($trial.Scope.CodeRoot -ieq (Join-Path $root 'Code') -and
    $trial.Scope.EvidenceRoot -ieq (Join-Path $root 'Evidence'));WorkerEffectiveToken='NOT_OBSERVED';WorkerHandlePin='NOT_OBSERVED';Paths=@($rows)} |
    ConvertTo-Json -Depth 7