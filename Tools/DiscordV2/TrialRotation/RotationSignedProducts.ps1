#Requires -Version 7.5

# 승인된 후보 보호 경로, 서명 매니페스트와 실제 바이트를 같은 읽기 핸들로 묶습니다.
function Read-RotationSignedProducts($Store,[string]$Source,[scriptblock]$CheckSignature,[switch]$SupervisorOnly) {
    if($Source -cnotmatch '^[a-f0-9]{40}$'){throw 'HOLD_ROTATION_PRODUCT_SOURCE'}
    $open={param($name)
        if($SupervisorOnly){$Store.ReadSignedSupervisorRotationArtifact($name)}
        else{$Store.ReadSignedRotationArtifact($name)}
    }
    $manifest=Read-TrialRenewalJson (Read-TrialRenewalStream (& $open 'ProductSigningManifest.json'))
    $names=if($SupervisorOnly){@('Supervisor.exe')}else{@('Supervisor.exe','Limitless.DeploymentAdmin.exe')}
    $rows=@($manifest.Results)
    if($manifest.Schema -cne 'LIMITLESS_DISCORD_V2_PRODUCT_SIGNING_MANIFEST_V1' -or
        $manifest.SourceCommit -cne $Source -or $rows.Count -ne @($names).Count){throw 'HOLD_ROTATION_PRODUCT_MANIFEST'}
    $products=[ordered]@{}
    foreach($name in $names){
        $matching=@($rows|Where-Object {$_.Name -ceq $name})
        if($matching.Count -ne 1){throw 'HOLD_ROTATION_PRODUCT_NAMES'}
        $row=$matching[0]
        if($row.Status -cne 'PASS' -or $row.SignTool -cne 'PASS' -or $row.Authenticode -cne 'Valid' -or
            $row.CertificateDerSha256 -cne '7dba5310d6ded0035595e5e7ab8b8b73422f2925b49c633426995c322940672c' -or
            $row.RsaSpkiSha256 -cne '2a6d0a7d31e7642df209b6cbe12fa628500663f540eb6bd557cac2aca2d31f7c' -or
            $row.SignedSha256 -cnotmatch '^[a-f0-9]{64}$' -or
            $row.SignedBytes -le 0 -or $row.SignedBytes -gt 16777216){
            throw 'HOLD_ROTATION_PRODUCT_MANIFEST_ROW'
        }
        $stream=(& $open $name)
        try{
            if($stream.Length -ne $row.SignedBytes){throw 'HOLD_ROTATION_PRODUCT_LENGTH'}
            $bytes=[byte[]]::new([int]$stream.Length)
            $stream.ReadExactly($bytes)
            if((Get-TrialRenewalSha $bytes) -cne $row.SignedSha256){throw 'HOLD_ROTATION_PRODUCT_SHA'}
            & $CheckSignature $name
            $products.Add($name,$bytes)
        } finally {$stream.Dispose()}
    }
    return $products
}

function Assert-RotationProductAuthenticode([string]$Name,[switch]$SupervisorOnly) {
    if($Name -cnotin @('Supervisor.exe','Limitless.DeploymentAdmin.exe')){throw 'HOLD_ROTATION_PRODUCT_NAME'}
    if($SupervisorOnly -and $Name -cne 'Supervisor.exe'){throw 'HOLD_ROTATION_PRODUCT_NAME'}
    $directory=if($SupervisorOnly){'C:\ProgramData\LimitlessDiscordV2SupervisorHandleConvergenceSigning20261205'}
        else{'C:\ProgramData\LimitlessDiscordV2RotationSigning20261205'}
    $path=Join-Path $directory $Name
    $status=Get-AuthenticodeSignature -LiteralPath $path
    if($status.Status -ne 'Valid' -or !$status.SignerCertificate -or
        (Get-TrialRenewalSha $status.SignerCertificate.RawData) -cne '7dba5310d6ded0035595e5e7ab8b8b73422f2925b49c633426995c322940672c'){
        throw 'HOLD_ROTATION_PRODUCT_AUTHENTICODE'
    }
}
