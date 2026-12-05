using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32.SafeHandles;

// Supervisor 전체 수명 동안 경로/파일/소비 marker/토큰 HANDLE을 보유합니다.
// 여기에는 Task 등록이나 사용자 권리 변경, 디렉터리 ACL 수정이 없습니다.
internal sealed class ReleaseAdmission : IDisposable
{
    private readonly List<SafeFileHandle> pins=[];
    private readonly Dictionary<nint,uint> watched=[];
    private readonly Dictionary<nint,uint> preventionRequired=[];
    private IDisposable? consumption;
    private readonly Dictionary<string,byte[]> trustInputs=[];
    private nint token,process,thread,childToken;
    private CurrentFakeOnlyContract.ExecutionWindow executionWindow=null!;
    private OperationApproval startOperation=null!;
    private string expectedContractSha="";
    private ControlReceipt startIntent=null!;
    internal TrialContract Contract { get; private set; }=null!;
    internal Native.TokenStats Identity { get; private set; }
    internal bool PreventionOnly { get; private set; }
    internal AdmissionWindows.KernelSecurity Security { get; }=new(Native.Worker);

    // 스케줄러에 고정 단계 번호만 남깁니다. 서명 자료나 오류 원문은 출력하지 않습니다.
    internal enum Stage
    {
        Identity=80, ProtectedPaths=81, Contract=82, Inputs=83, ProductSignature=84,
        RecoveryTrust=85, ExecutionWindow=86, CommittedTransition=87, StartReceipts=88,
        Scope=89, HandleCensus=90, EntryPolicy=91, Consumption=92, Recheck=93, Hardening=94,
        FinalRecheck=95, ExclusivityRecord=96, DuplicateProcess=97, DuplicateThread=98,
        CensusQuery=99, CensusOwnIdentity=100, CensusForeignRights=101,
        DuplicateProcessDenied=102, DuplicateThreadDenied=103,
        CensusOwnMissing=104, CensusOwnDuplicate=105, CensusOwnObjectZero=106,
        CensusProcessMissing=107, CensusProcessDuplicate=108, CensusProcessObjectZero=109,
        CensusThreadMissing=110, CensusThreadDuplicate=111, CensusThreadObjectZero=112,
        CensusTokenMissing=113, CensusTokenDuplicate=114, CensusTokenObjectZero=115,
        EntryContract=116, EntryApproval=117, EntryTrust=118, EntryImages=119,
        EntryWindowOrScope=120, EntryAccount=121, EntryTrustRecheck=122, EntryAuthorize=123,
        EntryAccountAccessDenied=124,
        EntryReadSid=130, EntryReadUser=131, EntryReadLocalGroups=132, EntryReadGlobalGroups=133,
        EntryReadPrivilegedGroups=134, EntryReadLsaPolicy=135, EntryReadBatchAllow=136,
        EntryReadBatchDeny=137, EntryReadBatchEvaluation=138,
        EntryFinalSid=140, EntryFinalDisabled=141, EntryFinalLocked=142,
        EntryFinalExpiry=143, EntryFinalBatchUnknown=144, EntryFinalBatchDenied=145
    }

    internal static ReleaseAdmission Acquire(string contractPath,string contractSha,Action<Stage> report)
    {
        report(Stage.Identity);
        var admission=new ReleaseAdmission();
        try {admission.Prepare(contractPath,contractSha,report);return admission;}
        catch {admission.Dispose();throw;}
    }
    private void Prepare(string contractPath,string taskArgumentSha,Action<Stage> report)
    {
        AdmissionPolicy.Require(AdmissionPolicy.Sha(taskArgumentSha),"CONTRACT_HASH_FORMAT");
        Native.NoImpersonation();Identity=Native.Identity(Native.GetCurrentProcess());
        token=AdmissionWindows.Token(Native.GetCurrentProcess());AdmissionWindows.LimitedToken(token);

        report(Stage.ProtectedPaths);
        PinDirectoryTree(Native.CodeRoot,false);PinDirectoryTree(Native.EvidenceRoot,true);
        report(Stage.Contract);
        var contract=PinFile(contractPath);byte[] raw=ReadSmall(contract,4096);
        string contractSha=Hash(raw);
        Contract=System.Text.Json.JsonSerializer.Deserialize(raw,ContractJson.Default.TrialContract) ?? throw new InvalidOperationException("CONTRACT_NULL");
        expectedContractSha=contractSha;
        AdmissionPolicy.Require(Contract.Scope?.Start == true,"SUPERVISOR_START_NOT_APPROVED");
        bool newTrial = Contract.TrialId != NativeTrialPolicy.CandidateTrialId;
        AdmissionPolicy.Require(NativeTrialPolicy.IsTrialId(Contract.TrialId) &&
            (!newTrial || taskArgumentSha != contractSha), "TRIAL_ID_NOT_ADMITTED");
        report(Stage.Inputs);
        var startApproval=PinFile(Path.Combine(Native.CodeRoot,OperationApproval.FileName(Contract.TrialId,"--start-once")));
        byte[] operationRaw=ReadSmall(startApproval,4096);
        var supervisor=PinFile(Path.Combine(Native.CodeRoot,"Supervisor.exe"));
        var probe=PinFile(Path.Combine(Native.CodeRoot,"Probe.exe"));
        AdmissionPolicy.Require(Hash(supervisor)==Contract.SupervisorSha256 && Hash(probe)==Contract.ProbeSha256,"IMAGE_SHA");
        report(Stage.ProductSignature);
        ExistingTaskRecovery.Verified? recovery = null;
        using (var signer = RSA.Create())
        {
            // 보호된 Code의 동일 HANDLE에서 해시와 실제 서명자를 확인하고, 그 공개키로 실행 계약을 검증합니다.
            byte[] signerKey = ProductAuthenticode.VerifyAuthenticode(supervisor, Path.Combine(Native.CodeRoot, "Supervisor.exe"),
                ProductAuthenticode.ApprovedCertificateSha, CurrentFakeOnlyContract.Signer);
            ProductAuthenticode.VerifyAuthenticode(probe, Path.Combine(Native.CodeRoot, "Probe.exe"),
                ProductAuthenticode.ApprovedCertificateSha, CurrentFakeOnlyContract.Signer);

            signer.ImportSubjectPublicKeyInfo(signerKey, out _);
            report(Stage.RecoveryTrust);
            if (taskArgumentSha != contractSha)
                recovery = ExistingTaskRecovery.Read(ReadTrust, signer, CurrentFakeOnlyContract.Signer,
                    AdmissionBinding.Current, Contract, contractSha, taskArgumentSha, DateTimeOffset.UtcNow);
            report(Stage.ExecutionWindow);
            string executionName = CurrentFakeOnlyContract.ExecutionName(Contract.TrialId,"--start-once");
            executionWindow = CurrentFakeOnlyContract.ExecutionWindow.Verify(ReadTrust(executionName+".json",4096),
                ReadTrust(executionName+".sig",4096), signer, CurrentFakeOnlyContract.Signer,
                AdmissionBinding.Current, DateTimeOffset.UtcNow, Contract.SupervisorSha256, Contract.ProbeSha256,
                contractSha, Hash(operationRaw));
            if (newTrial)
            {
                report(Stage.CommittedTransition);
                ExistingTaskRecovery.RequireWindow(recovery!,executionWindow);
                ExistingTaskRecovery.RequireCommitted(ReadTrust,signer,CurrentFakeOnlyContract.Signer,
                    Contract,contractSha,recovery!,DateTimeOffset.UtcNow);
            }
        }
        report(Stage.StartReceipts);
        AdmissionPolicy.Contract(raw,DateTimeOffset.UtcNow,AdmissionBinding.Current,window:executionWindow);
        NativeTrialPolicy.Shape(Contract,"--supervise",DateTimeOffset.UtcNow,executionWindow);
        var operation=OperationApproval.Validate(operationRaw,Contract.TrialId,contractSha,"--start-once",DateTimeOffset.UtcNow,false,executionWindow);
        startOperation=operation;
        var registration=recovery?.Receipt??ControlRecord("registered");startIntent=ControlRecord("start-intent");
        ReceiptPolicy.Start(registration,startIntent,operation,Contract.TrialId,contractSha);
        report(Stage.Scope);
        CheckScope(null);
        PreventionOnly=Contract.FakeOnlyIsolation is not null &&
            FakeOnlyPolicy.IsPreventionBasis(ReadTrust(Contract.TrialId+".fake-only-trust-basis.txt",16384));
        AdmissionPolicy.Require(!PreventionOnly || (newTrial && recovery is not null),"PREVENTION_COMMITTED_TRIAL_REQUIRED");
        // 계약·이미지·신뢰 자료·실제 계정을 읽기 검증하기 전에는 DACL을 바꾸지 않습니다.
        void ValidateEntry(bool diagnose=false)=>TrialEntryGate.Validate(raw,contractSha,"--supervise",operationRaw,AdmissionBinding.Current,
            ()=>DateTimeOffset.UtcNow,ReadTrust,c=> {
                AdmissionPolicy.Require(Hash(supervisor)==c.SupervisorSha256 && Hash(probe)==c.ProbeSha256,"IMAGE_SHA");
                if(diagnose)report(Stage.EntryWindowOrScope);
                RequireProductWindow();
                CheckScope(null);
            },()=> {
                AccountNative.ReadStep? accountStep=null;
                try{return AccountNative.Read(DateTimeOffset.UtcNow,false,diagnose ? step=>{
                    accountStep=step;
                    report(EntryAccountReadStage(step));
                } : null);}
                catch(System.ComponentModel.Win32Exception error) when(diagnose)
                {
                    if(accountStep is null && error.NativeErrorCode==5)report(Stage.EntryAccountAccessDenied);
                    WriteHandleDiagnostic($"WORKER_ENTRY_ACCOUNT_{accountStep}_WIN32_{error.NativeErrorCode}");
                    throw;
                }
            },window:executionWindow,observe:diagnose ? step=>report(EntryFailureStage(step)) : null,
            observeAccountFailure:diagnose ? failure=>report(EntryAccountFinalStage(failure)) : null);
        // 읽기 HANDLE만 복제하여 외부 위험 HANDLE을 먼저 검사합니다. 아직 DACL/영구 기록은 바꾸지 않습니다.
        process=DuplicateForCensus(Native.GetCurrentProcess(),Stage.DuplicateProcess,Stage.DuplicateProcessDenied,report);
        thread=DuplicateForCensus(Native.GetCurrentThread(),Stage.DuplicateThread,Stage.DuplicateThreadDenied,report);
        watched.Add(process,AdmissionPolicy.ProcessDanger);watched.Add(thread,AdmissionPolicy.ThreadDanger);watched.Add(token,AdmissionPolicy.TokenDanger);
        if(PreventionOnly)
        {
            AdmissionPolicy.Require(CompareObjectHandles(process,Native.GetCurrentProcess()) &&
                CompareObjectHandles(thread,Native.GetCurrentThread()),"PREVENTION_SELF_IDENTITY");
            CheckTokenIdentity(Native.GetCurrentProcess(),token);
            preventionRequired.Add(process,0x61000);
            preventionRequired.Add(thread,0x60800);
            preventionRequired.Add(token,0x6000a);
        }
        report(Stage.CensusQuery);
        Stage? ownFailure=null;
        try
        {
            HandleCensus.Check(watched,(status,needed)=>
                WriteHandleDiagnostic($"WORKER_HANDLE_QUERY_NTSTATUS_0x{unchecked((uint)status):X8}_BYTES_{needed}"),
                access=>WriteHandleDiagnostic($"WORKER_HANDLE_OWN_GRANTED_0x{access:X8}"),
                (handle,reason)=>{
                    string role=OwnHandleRole(handle);
                    ownFailure=OwnCensusFailure(role,reason);
                    WriteHandleDiagnostic($"WORKER_HANDLE_OWN_{role}_{reason}");
                },PreventionOnly ? preventionRequired : null);
        }
        catch(InvalidOperationException error)
        {
            report(ownFailure ?? CensusFailure(error.Message));
            throw;
        }
        report(Stage.EntryPolicy);
        ValidateEntry(diagnose:true);
        // 완전한 읽기 승인 후 첫 영구 변경입니다. 중복은 CREATE_NEW에서 거부하여 DACL 변경도 하지 않습니다.
        // 실패/취소/프로세스종료 후에도 남기며 기존 소비 기록은 삭제/초기화하지 않습니다.
        report(Stage.Consumption);
        consumption=AdmissionConsumption.Acquire(Native.EvidenceRoot,Encoding.UTF8.GetBytes(Contract.TrialId+"\n"+contractSha+"\n"),AdmissionWindows.CreateRecord);
        report(Stage.Recheck);
        ValidateEntry();
        report(Stage.Hardening);
        Security.Harden(process,AdmissionWindows.KernelKind.Process);Security.Harden(thread,AdmissionWindows.KernelKind.Thread);
        using(var tokenSecurity=new AdmissionWindows.KernelSecurity(Native.Worker,queryToken:true))tokenSecurity.Harden(token,AdmissionWindows.KernelKind.Token);
        foreach(var handle in watched.Keys)NonInherited(handle);
        CheckWatched();
        report(Stage.FinalRecheck);
        ValidateEntry();
        if(Contract.FakeOnlyIsolation is not null)
        {
            report(Stage.ExclusivityRecord);
            using var evidence=AdmissionWindows.CreateRecord(Path.Combine(Native.EvidenceRoot,Contract.TrialId+".exclusivity"));
            evidence.Write(Encoding.UTF8.GetBytes(PreventionOnly ? FakeOnlyPolicy.PreventionHeader :
                "FAKE_ONLY_EXECUTION_V1\nGLOBAL_SID_ABSENCE_UNKNOWN\n"));((FileStream)evidence).Flush(true);
        }
    }
    internal static Stage EntryFailureStage(TrialEntryGate.Step step) => step switch
    {
        TrialEntryGate.Step.Contract => Stage.EntryContract,
        TrialEntryGate.Step.Approval => Stage.EntryApproval,
        TrialEntryGate.Step.TrustBeforeRead => Stage.EntryTrust,
        TrialEntryGate.Step.ReadOnly => Stage.EntryImages,
        TrialEntryGate.Step.Account => Stage.EntryAccount,
        TrialEntryGate.Step.TrustAfterRead => Stage.EntryTrustRecheck,
        TrialEntryGate.Step.Authorize => Stage.EntryAuthorize,
        _ => Stage.EntryPolicy
    };

    internal static Stage EntryAccountReadStage(AccountNative.ReadStep step) => step switch
    {
        AccountNative.ReadStep.Sid => Stage.EntryReadSid,
        AccountNative.ReadStep.User => Stage.EntryReadUser,
        AccountNative.ReadStep.LocalGroups => Stage.EntryReadLocalGroups,
        AccountNative.ReadStep.GlobalGroups => Stage.EntryReadGlobalGroups,
        AccountNative.ReadStep.PrivilegedGroups => Stage.EntryReadPrivilegedGroups,
        AccountNative.ReadStep.LsaPolicy => Stage.EntryReadLsaPolicy,
        AccountNative.ReadStep.BatchAllow => Stage.EntryReadBatchAllow,
        AccountNative.ReadStep.BatchDeny => Stage.EntryReadBatchDeny,
        AccountNative.ReadStep.BatchEvaluation => Stage.EntryReadBatchEvaluation,
        _ => Stage.EntryAccount
    };

    internal static Stage EntryAccountFinalStage(NativeTrialPolicy.AccountFailure failure) => failure switch
    {
        NativeTrialPolicy.AccountFailure.Sid => Stage.EntryFinalSid,
        NativeTrialPolicy.AccountFailure.DisabledOrPasswordExpired => Stage.EntryFinalDisabled,
        NativeTrialPolicy.AccountFailure.Locked => Stage.EntryFinalLocked,
        NativeTrialPolicy.AccountFailure.Expiry => Stage.EntryFinalExpiry,
        NativeTrialPolicy.AccountFailure.BatchUnknown => Stage.EntryFinalBatchUnknown,
        NativeTrialPolicy.AccountFailure.BatchDenied => Stage.EntryFinalBatchDenied,
        _ => Stage.EntryAuthorize
    };

    private static nint DuplicateForCensus(nint source,Stage stage,Stage denied,Action<Stage> report)
    {
        report(stage);
        nint self=Native.GetCurrentProcess();
        bool success=AdmissionWindows.DuplicateHandle(self,source,self,out nint duplicate,0,false,2);
        int error=success ? 0 : Marshal.GetLastWin32Error();
        if(error==5)report(denied);
        WriteHandleDiagnostic($"WORKER_{stage}_DUPLICATE_SAME_ACCESS_RESULT_{(success?1:0)}_WIN32_{error}");
        if(!success)throw new System.ComponentModel.Win32Exception(error);
        return duplicate;
    }

    [DllImport("Kernelbase.dll")]
    private static extern bool CompareObjectHandles(nint first,nint second);
    [DllImport("kernel32.dll")] private static extern uint GetProcessId(nint handle);
    [DllImport("kernel32.dll")] private static extern uint GetThreadId(nint handle);
    [DllImport("kernel32.dll")] private static extern uint GetProcessIdOfThread(nint handle);

    private static void CheckTokenIdentity(nint processHandle,nint tokenHandle)
    {
        AdmissionWindows.Check(Native.OpenProcessToken(processHandle,8,out nint query));
        try{AdmissionPolicy.Require(CompareObjectHandles(tokenHandle,query),"PREVENTION_TOKEN_IDENTITY");}
        finally{Native.CloseHandle(query);}
    }

    private void CheckWatched() =>
        HandleCensus.Check(watched,preventionRequiredAccess:PreventionOnly ? preventionRequired : null);

    private string OwnHandleRole(nint handle) =>
        handle==process ? "PROCESS" : handle==thread ? "THREAD" : handle==token ? "TOKEN" : "UNKNOWN";

    // Scheduler의 마지막 종료 코드만 남아도 대상과 실패 조건을 함께 식별합니다.
    internal static Stage OwnCensusFailure(string role,string reason) => (role,CensusFailure(reason)) switch
    {
        ("PROCESS",Stage.CensusOwnMissing) => Stage.CensusProcessMissing,
        ("PROCESS",Stage.CensusOwnDuplicate) => Stage.CensusProcessDuplicate,
        ("PROCESS",Stage.CensusOwnObjectZero) => Stage.CensusProcessObjectZero,
        ("THREAD",Stage.CensusOwnMissing) => Stage.CensusThreadMissing,
        ("THREAD",Stage.CensusOwnDuplicate) => Stage.CensusThreadDuplicate,
        ("THREAD",Stage.CensusOwnObjectZero) => Stage.CensusThreadObjectZero,
        ("TOKEN",Stage.CensusOwnMissing) => Stage.CensusTokenMissing,
        ("TOKEN",Stage.CensusOwnDuplicate) => Stage.CensusTokenDuplicate,
        ("TOKEN",Stage.CensusOwnObjectZero) => Stage.CensusTokenObjectZero,
        (_,var failure) => failure
    };

    private static void WriteHandleDiagnostic(string line)
    {
        try{Console.Error.WriteLine(line);}
        catch(IOException){}
    }

    internal static Stage CensusFailure(string reason) => reason switch
    {
        "HANDLE_OWN_RECORD_MISSING" => Stage.CensusOwnMissing,
        "HANDLE_OWN_RECORD_DUPLICATE" => Stage.CensusOwnDuplicate,
        "HANDLE_OWN_OBJECT_ZERO" => Stage.CensusOwnObjectZero,
        "HANDLE_IDENTITY_REDACTED_OR_UNKNOWN" or "HANDLE_OBJECT_UNKNOWN" => Stage.CensusOwnIdentity,
        "EXTERNAL_DANGEROUS_HANDLE" => Stage.CensusForeignRights,
        _ => Stage.CensusQuery
    };

    private void PinDirectoryTree(string path,bool evidence)
    {
        var chain=new Stack<string>();for(DirectoryInfo? d=new(path);d is not null;d=d.Parent)chain.Push(d.FullName);
        while(chain.Count>0)
        {
            string directory=chain.Pop();bool leaf=chain.Count==0;
            var file=AdmissionWindows.Pin(directory,true);pins.Add(file);
            byte[] sd=AdmissionWindows.Descriptor(file.DangerousGetHandle(),1);
            AdmissionPolicy.Descriptor(new RawSecurityDescriptor(sd,0),Native.Worker,leaf&&evidence,!leaf);
            uint mutation=AdmissionPolicy.OwnerMutation|0x40U;
            if(leaf)mutation|=evidence?0x114U:0x116U;
            for(uint bit=1;bit!=0;bit<<=1)
                if((mutation&bit)!=0)AdmissionPolicy.Require(!AdmissionWindows.Allowed(sd,token,bit),"EFFECTIVE_DIRECTORY_MUTATION");
            if(leaf&&evidence)AdmissionPolicy.Require(AdmissionWindows.Allowed(sd,token,2),"EVIDENCE_CREATE_DENIED");
        }
    }
    private SafeFileHandle PinFile(string path)
    {
        AdmissionPolicy.Require(string.Equals(Path.GetDirectoryName(path),Native.CodeRoot,StringComparison.OrdinalIgnoreCase),"CODE_PATH_ESCAPE");
        var file=AdmissionWindows.Pin(path,false);pins.Add(file);
        byte[] sd=AdmissionWindows.Descriptor(file.DangerousGetHandle(),1);
        AdmissionPolicy.Descriptor(new RawSecurityDescriptor(sd,0),Native.Worker,false);
        foreach(uint access in new uint[]{2,4,0x10,0x100,AdmissionPolicy.Delete,AdmissionPolicy.WriteDac,AdmissionPolicy.WriteOwner})
            AdmissionPolicy.Require(!AdmissionWindows.Allowed(sd,token,access),"EFFECTIVE_FILE_MUTATION");
        AdmissionPolicy.Require(AdmissionWindows.Allowed(sd,token,1),"FILE_READ_DENIED");return file;
    }
    internal void BeforeResume(nint job,Native.ProcessInfo child)
    {
        // 승인 파일만 읽고 관리자 시작 순서를 건너뛰는 수동 실행은 허용하지 않습니다.
        // 응답 기록이 아직 없거나 유실됐으면 suspended Probe를 재개하지 않고 HOLD합니다.
        ReceiptPolicy.Instance(ControlRecord("instance"),startIntent);
        NativeTrialPolicy.Authorize(Contract,expectedContractSha,"--supervise",startOperation,AccountNative.Read(DateTimeOffset.UtcNow,false),DateTimeOffset.UtcNow,AdmissionBinding.Current,executionWindow);
        Security.Harden(child.Process,AdmissionWindows.KernelKind.Process);Security.Harden(child.Thread,AdmissionWindows.KernelKind.Thread);
        AdmissionPolicy.Require(childToken==0,"CHILD_TOKEN_ALREADY_BOUND");childToken=AdmissionWindows.Token(child.Process);
        using(var tokenSecurity=new AdmissionWindows.KernelSecurity(Native.Worker,queryToken:true))tokenSecurity.Harden(childToken,AdmissionWindows.KernelKind.Token);
        AdmissionWindows.LimitedToken(childToken);
        watched.Add(job,AdmissionPolicy.JobDanger);watched.Add(child.Process,AdmissionPolicy.ProcessDanger);watched.Add(child.Thread,AdmissionPolicy.ThreadDanger);watched.Add(childToken,AdmissionPolicy.TokenDanger);
        if(PreventionOnly)
        {
            AdmissionPolicy.Require(child.Pid!=0 && child.Tid!=0 && GetProcessId(child.Process)==child.Pid &&
                GetProcessIdOfThread(child.Thread)==child.Pid && GetThreadId(child.Thread)==child.Tid,"PREVENTION_CHILD_IDENTITY");
            CheckTokenIdentity(child.Process,childToken);
            preventionRequired.Add(job,0x0e);
            preventionRequired.Add(child.Process,0x161000);
            preventionRequired.Add(child.Thread,0x60802);
            preventionRequired.Add(childToken,0x6000a);
        }
        foreach(var handle in watched.Keys)NonInherited(handle);
        CheckIsolation(child.Pid);
        // 파일/디렉터리 HANDLE은 계속 열려 있어 swap/rename/write 공유를 차단합니다.
        RequireProductWindow();
        AdmissionPolicy.Require(Contract.ExpiresUtc>DateTimeOffset.UtcNow,"APPROVAL_EXPIRED_BEFORE_RESUME");
    }
    private ControlReceipt ControlRecord(string suffix)
    {
        var file=AdmissionWindows.Pin(Path.Combine(Native.EvidenceRoot,Contract.TrialId+".admin."+suffix),false);pins.Add(file);
        byte[] sd=AdmissionWindows.Descriptor(file.DangerousGetHandle(),1);
        AdmissionPolicy.Descriptor(new RawSecurityDescriptor(sd,0),Native.Worker,false);
        foreach(uint access in new uint[]{2,4,0x10,0x100,AdmissionPolicy.Delete,AdmissionPolicy.WriteDac,AdmissionPolicy.WriteOwner})
            AdmissionPolicy.Require(!AdmissionWindows.Allowed(sd,token,access),"ADMIN_RECEIPT_WORKER_MUTATION");
        return ControlReceipt.Parse(ReadSmall(file,4096));
    }
    internal void CheckIsolation(uint childPid)
    {CheckScope(childPid);CheckWatched();}
    private void RequireProductWindow() => AdmissionPolicy.Require(
        executionWindow.AllowsTrial(DateTimeOffset.UtcNow, Contract.ExpiresUtc), "FAKE_V2_WINDOW_HOLD");
    private void CheckScope(uint? childPid)=>FakeOnlyPolicy.Exclusivity(Contract,DateTimeOffset.UtcNow,
        ReadTrust,()=>HandleCensus.Exclusive(childPid),window:executionWindow);
    private byte[] ReadTrust(string name,int limit)
    {
        // 최종 경로를 검증한 공유읽기 HANDLE을 수명 내내 보유하고, 주기 검사에서 HANDLE을 늘리지 않습니다.
        if(!trustInputs.TryGetValue(name,out var bytes)){bytes=ReadSmall(PinFile(Path.Combine(Native.CodeRoot,name)),limit);trustInputs.Add(name,bytes);}
        AdmissionPolicy.Require(bytes.Length<=limit,"FAKE_TRUST_SIZE");return bytes;
    }
    private static void NonInherited(nint handle)
    {Native.Check(Native.SetHandleInformation(handle,1,0));Native.Check(Native.GetHandleInformation(handle,out uint flags));AdmissionPolicy.Require((flags&1)==0,"INHERITABLE_ADMISSION_HANDLE");}
    private static byte[] ReadSmall(SafeFileHandle file,int limit)
    {long size=RandomAccess.GetLength(file);AdmissionPolicy.Require(size>0&&size<=limit,"FILE_SIZE");byte[] raw=new byte[size];int read=RandomAccess.Read(file,raw,0);AdmissionPolicy.Require(read==raw.Length,"SHORT_READ");return raw;}
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static string Hash(SafeFileHandle file)
    {
        long length=RandomAccess.GetLength(file);AdmissionPolicy.Require(length is >0 and <=268435456,"IMAGE_SIZE");
        using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);byte[] buffer=new byte[65536];long offset=0;
        while(offset<length){int count=RandomAccess.Read(file,buffer.AsSpan(0,(int)Math.Min(buffer.Length,length-offset)),offset);AdmissionPolicy.Require(count>0,"IMAGE_SHORT_READ");hash.AppendData(buffer,0,count);offset+=count;}
        return Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
    }
    public void Dispose()
    {
        consumption?.Dispose();consumption=null;
        for(int i=pins.Count-1;i>=0;i--)pins[i].Dispose();pins.Clear();
        if(childToken!=0){Native.CloseHandle(childToken);childToken=0;}if(thread!=0){Native.CloseHandle(thread);thread=0;}if(process!=0){Native.CloseHandle(process);process=0;}if(token!=0){Native.CloseHandle(token);token=0;}
        Security.Dispose();
    }
}
