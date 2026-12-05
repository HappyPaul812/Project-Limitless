# Reuse the pinned product read implementation in the isolated diagnostic assembly.
$accountSource=Join-Path $PSScriptRoot '../NativeBatch/Supervisor/AccountNative.cs'
if((Get-FileHash -LiteralPath $accountSource).Hash -cne '9684F0002A47075EC2E0EF9EB79EE083BAE5D77F3602C971EB87DB17B5E0E398'){throw 'HOLD_ACCOUNT_READ_SOURCE_PIN'}
$source=Get-Content -LiteralPath $accountSource -Raw
$source=$source.Replace('bool requireDirectBatch,Action<ReadStep>? observe=null)','bool requireDirectBatch,string worker,Action<ReadStep>? observe=null)').Replace('Native.Worker','worker')
Add-Type -TypeDefinition ("using System;`nusing System.Collections.Generic;`nusing System.Linq;`n"+$source+@"

public sealed record AccountObservation(string Sid,bool Enabled,bool Locked,DateTimeOffset ExpiresUtc,bool BatchKnown,bool BatchAllowed);
internal static class Native {
    [StructLayout(LayoutKind.Sequential)] internal struct LsaText { internal ushort Length,Maximum; internal nint Buffer; }
}
internal static class AdmissionPolicy {
    internal static void Require(bool ok,string code) { if(!ok)throw new InvalidOperationException(code); }
}
internal static class AdmissionWindows {
    internal static void Check(bool ok) { if(!ok)throw new Win32Exception(Marshal.GetLastWin32Error()); }
}
public static class WorkerAccountReadDiagnostic {
    public sealed record Result(string Stage,int? Win32,string? PolicyCode,bool Completed,bool? Enabled,bool? Locked,bool? BatchKnown,bool? BatchAllowed);
    public static Result Probe(Microsoft.Win32.SafeHandles.SafeAccessTokenHandle token,string worker) =>
        WindowsIdentity.RunImpersonated(token,() => {
            AccountNative.ReadStep step=AccountNative.ReadStep.Sid;
            try {
                var result=AccountNative.Read(DateTimeOffset.UtcNow,false,worker,current=>step=current);
                return new Result(step.ToString(),0,null,true,result.Enabled,result.Locked,result.BatchKnown,result.BatchAllowed);
            }
            catch(Win32Exception error){return new Result(step.ToString(),error.NativeErrorCode,null,false,null,null,null,null);}
            catch(InvalidOperationException error){return new Result(step.ToString(),null,error.Message,false,null,null,null,null);}
        });
}
"@) -CompilerOptions '/nullable:enable'