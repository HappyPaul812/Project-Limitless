using System.Security.Cryptography;
using System.Text.Json;

internal static partial class AdmissionTests
{
    private sealed class RotationFixture : IDisposable
    {
        internal readonly AdmissionBinding Scope = new(Binding.WorkerSid,Binding.TaskPath,
            CurrentFakeOnlyContract.Code,CurrentFakeOnlyContract.Evidence);
        internal readonly DateTimeOffset Clock = new(2026,12,5,1,0,0,TimeSpan.Zero);
        internal readonly RSA Key = RSA.Create(2048);
        internal readonly TrialContract Prior = Candidate();
        internal readonly TrialContract Next = Candidate();
        internal readonly FakeBackend Backend;
        internal readonly string PriorSha, NextSha, Fingerprint;
        internal readonly byte[] Trial, Operation;
        internal readonly Dictionary<string,object> Recovery, Window;

        internal RotationFixture()
        {
            Prior.ExpiresUtc = Clock.AddMinutes(-1);
            Prior.Scope!.CodeRoot = Scope.CodeRoot;
            Prior.Scope.EvidenceRoot = Scope.EvidenceRoot;
            PriorSha = Hash(Raw(Prior));
            Next.TrialId = "1234567890abcdef1234567890abcdef";
            Next.ExpiresUtc = Clock.AddMinutes(5);
            Next.Scope!.CodeRoot = Scope.CodeRoot;
            Next.Scope.EvidenceRoot = Scope.EvidenceRoot;
            Next.Scope.Register = false;
            Next.Scope.Cleanup = false;
            Backend = Trusted(Next,Scope,Clock);
            Backend.Clock = Clock;
            Backend.AccountState = Backend.AccountState with { ExpiresUtc=Clock.AddDays(1) };
            Backend.GrantExpiry = Clock.AddMinutes(3);
            Backend.Preflight(Next,false);
            Backend.Xml = TaskPolicy.Xml(Prior,PriorSha,Scope);
            Backend.Present = true;
            Fingerprint = TaskPolicy.Validate(Backend.Observe()!,Prior,PriorSha,Scope);
            Trial = Raw(Next);
            NextSha = Hash(Trial);
            Operation = Backend.Approval("--start-once",Next.TrialId);
            Window = new()
            {
                ["Profile"]="DISCORD_V2_FAKE_ONLY_EXECUTION_V2",["Approved"]=true,["Mode"]="FAKE_ONLY",
                ["WorkerSid"]=Scope.WorkerSid,["TaskPath"]=Scope.TaskPath,["CodeRoot"]=Scope.CodeRoot,["EvidenceRoot"]=Scope.EvidenceRoot,
                ["SupervisorSha256"]=Next.SupervisorSha256,["ProbeSha256"]=Next.ProbeSha256,["ImageSignerSpkiSha256"]=Pin,
                ["NotBeforeUtc"]=Clock,["ExpiresUtc"]=Clock.AddMinutes(3),["TrialContractSha256"]=NextSha,
                ["OperationApprovalSha256"]=Hash(Operation),["NoAi"]=true,["NoIpc"]=true,
                ["JobSeconds"]=90,["SupervisorCount"]=1,["ProbeCount"]=1
            };
            Recovery = new()
            {
                ["Profile"]="DISCORD_V2_EXISTING_TASK_RECOVERY_V2",["TrialId"]=Next.TrialId,["PriorTrialId"]=Prior.TrialId,
                ["PriorTrialSha256"]=PriorSha,["NextTrialSha256"]=NextSha,["PriorSupervisorSha256"]=Prior.SupervisorSha256,
                ["NextSupervisorSha256"]=Next.SupervisorSha256,["ProbeSha256"]=Next.ProbeSha256,
                ["WorkerSid"]=Scope.WorkerSid,["TaskPath"]=Scope.TaskPath,["CodeRoot"]=Scope.CodeRoot,["EvidenceRoot"]=Scope.EvidenceRoot,
                ["TaskFingerprintSha256"]=Fingerprint,["RegisterIntentSha256"]=new string('c',64),["HoldEvidenceSha256"]=new string('d',64),
                ["PriorConsumptionSha256"]=new string('e',64),["RegistrationDiagnosticSha256"]=new string('f',64),
                ["PriorApprovalId"]=new string('1',32),["RecoveryId"]=new string('2',32),
                ["IssuedUtc"]=Clock.ToString("o"),["ExpiresUtc"]=Clock.AddMinutes(4).ToString("o"),
                ["NextTrialExpiresUtc"]=Next.ExpiresUtc.ToString("o")
            };
        }

        private string Pin => Hash(Key.ExportSubjectPublicKeyInfo());
        private byte[] Sign(byte[] data) => Key.SignData(data,HashAlgorithmName.SHA256,RSASignaturePadding.Pss);
        internal ExistingTaskRecovery.Verified Recover(string? taskArgument = null, DateTimeOffset? now = null, bool tamper = false)
        {
            byte[] raw = JsonSerializer.SerializeToUtf8Bytes(Recovery);
            byte[] sig = Sign(raw);
            if(tamper) sig[0] ^= 1;
            return ExistingTaskRecovery.Verify(raw,sig,Key,Pin,Scope,Next,NextSha,taskArgument,now??Clock);
        }
        internal CurrentFakeOnlyContract.ExecutionWindow VerifyWindow(string? sha = null, DateTimeOffset? now = null)
        {
            byte[] raw = JsonSerializer.SerializeToUtf8Bytes(Window);
            return CurrentFakeOnlyContract.ExecutionWindow.Verify(raw,Sign(raw),Key,Pin,Scope,now??Clock,
                Next.SupervisorSha256,Next.ProbeSha256,sha??NextSha,Hash(Operation));
        }
        internal int Start() => AdminController.ExecuteNative("--start-once",Trial,NextSha,Scope,Backend,null,default);
        internal void Bind()
        {
            Backend.Rotation = Recover();
            Backend.SignedOperationWindow = VerifyWindow();
            ExistingTaskRecovery.RequireWindow(Backend.Rotation,Backend.SignedOperationWindow);
            Backend.Records.Add(Next.TrialId+".admin.registered",Backend.Rotation.Receipt);
        }
        public void Dispose()=>Key.Dispose();
    }

    private static int RotationReadbackDelta()
    {
        Test("rotation-recovery-readback-only-and-prior-fingerprint",()=>
        {
            using var f = new RotationFixture();
            int route = TrialEntryGate.Dispatch(["--inspect-recovery","--contract",
                Path.Combine(f.Scope.CodeRoot,"TrialContract.json"),"--contract-sha",f.NextSha],f.Scope,
                ()=>
                {
                    var recovery=f.Recover(f.PriorSha);
                    ExistingTaskRecovery.RequireDisabledTask(recovery,f.Backend.Observe()!,f.Next,f.Scope);
                    Reject(()=>ExistingTaskRecovery.RequireDisabledTask(recovery,f.Backend.Observe()! with { Enabled=true },f.Next,f.Scope),
                        "ADMIN_INSPECT_TASK_BINDING");
                    Reject(()=>ExistingTaskRecovery.RequireDisabledTask(recovery with
                        { PriorTrialId=f.Next.TrialId },f.Backend.Observe()!,f.Next,f.Scope),"TASK_TRIAL_ID");
                    return 12;
                },()=>throw new Exception("WRONG_ROUTE"));
            Check(route==12 && f.Backend.Records.Count==0 && f.Backend.RunCalls==0 && f.Backend.EnableCalls==0);
        });
        Console.WriteLine($"ROTATION_READBACK: {passed} PASS / {failed} FAIL; WINDOWS_MUTATIONS=0");
        return failed==0 && passed>0 ? 0 : 1;
    }

    private static int RotationCommitDelta()
    {
        Test("rotation-verified-plan-and-marker-required",()=>
        {
            using var f=new RotationFixture();
            var recovery=f.Recover(f.PriorSha);
            string toolSha=new('c',64);
            var plan=new Dictionary<string,object>
            {
                ["Profile"]="DISCORD_V2_PROTECTED_TRIAL_ROTATION_V1",["NextId"]=f.Next.TrialId,
                ["WorkerSid"]=f.Scope.WorkerSid,["TaskPath"]=f.Scope.TaskPath,
                ["TaskArgumentSha"]=f.PriorSha,["TaskFingerprintSha"]=f.Fingerprint,
                ["IssuedUtc"]=f.Clock.AddMinutes(-1).ToString("o"),["ExpiresUtc"]=f.Clock.AddMinutes(3).ToString("o"),
                ["Next"]=new Dictionary<string,string>
                {
                    ["TrialContract.json"]=f.NextSha,["Supervisor.exe"]=f.Next.SupervisorSha256,
                    ["Limitless.DeploymentAdmin.exe"]=toolSha
                }
            };
            string name=f.Next.TrialId+".TrialRotation";
            byte[] raw=JsonSerializer.SerializeToUtf8Bytes(plan);
            byte[] sig=f.Key.SignData(raw,HashAlgorithmName.SHA256,RSASignaturePadding.Pss);
            var files=new Dictionary<string,byte[]>{{name+".plan.json",raw},{name+".plan.sig",sig}};
            void Marker(DateTimeOffset at,string hash)
                => files[name+".commit"]=System.Text.Encoding.ASCII.GetBytes($"{hash}\n{at:o}\n");
            void Read(string image)
                => ExistingTaskRecovery.RequireCommitted((leaf,_)=>files[leaf],f.Key,Hash(f.Key.ExportSubjectPublicKeyInfo()),
                    f.Next,f.NextSha,recovery,f.Clock,image);
            Reject(()=>Read(toolSha));
            Marker(f.Clock,Hash(raw));
            Read(toolSha);
            Reject(()=>Read(new string('d',64)),"TRIAL_ROTATION_PLAN_BINDING");
            Marker(f.Clock,new string('d',64));
            Reject(()=>Read(toolSha),"TRIAL_ROTATION_COMMIT_BINDING");
            Marker(f.Clock.AddMinutes(-2),Hash(raw));
            Reject(()=>Read(toolSha),"TRIAL_ROTATION_COMMIT_WINDOW");
            Marker(f.Clock,Hash(raw));
            sig[0]^=1;
            Reject(()=>Read(toolSha),"TRIAL_ROTATION_PLAN_SIGNATURE");
        });
        Console.WriteLine($"ROTATION_COMMIT_GATE: {passed} PASS / {failed} FAIL");
        return failed==0 && passed>0 ? 0 : 1;
    }

    private sealed class IntegratedLedger : IDeploymentLedgerIo
    {
        internal readonly Dictionary<string,MemoryStream> Rows=[];
        public void PinAndValidate() { }
        public Stream CreateNew(string path)
        {
            var stream=new MemoryStream();
            if(!Rows.TryAdd(path,stream)){stream.Dispose();throw new IOException("CREATE_NEW");}
            return stream;
        }
    }

    private static int RotationIntegratedDelta()
    {
        Test("rotation-completed-head-to-install-start-worker-and-drain",()=>
        {
            using var f=new RotationFixture();
            string pin=Hash(f.Key.ExportSubjectPublicKeyInfo()), toolSha=new('c',64);
            var recovery=f.Recover(f.PriorSha);
            byte[] plan=JsonSerializer.SerializeToUtf8Bytes(new Dictionary<string,object>
            {
                ["Profile"]="DISCORD_V2_PROTECTED_TRIAL_ROTATION_V1",["NextId"]=f.Next.TrialId,
                ["WorkerSid"]=f.Scope.WorkerSid,["TaskPath"]=f.Scope.TaskPath,
                ["TaskArgumentSha"]=f.PriorSha,["TaskFingerprintSha"]=f.Fingerprint,
                ["IssuedUtc"]=f.Clock.AddMinutes(-1).ToString("o"),["ExpiresUtc"]=f.Clock.AddMinutes(3).ToString("o"),
                ["Next"]=new Dictionary<string,string>
                {
                    ["TrialContract.json"]=f.NextSha,["Supervisor.exe"]=f.Next.SupervisorSha256,
                    ["Limitless.DeploymentAdmin.exe"]=toolSha
                }
            });
            string prefix=f.Next.TrialId+".TrialRotation";
            var files=new Dictionary<string,byte[]>
            {
                [prefix+".plan.json"]=plan,
                [prefix+".plan.sig"]=f.Key.SignData(plan,HashAlgorithmName.SHA256,RSASignaturePadding.Pss)
            };
            void Committed(string? tool=null)
                => ExistingTaskRecovery.RequireCommitted((name,_)=>files[name],f.Key,pin,f.Next,f.NextSha,recovery,f.Clock,tool);
            var ledger=new IntegratedLedger();
            Reject(()=>Committed());
            Check(ledger.Rows.Count==0 && f.Backend.RunCalls==0);
            files[prefix+".commit"]=System.Text.Encoding.ASCII.GetBytes($"{Hash(plan)}\n{f.Clock:o}\n");
            // 검토/발급 판독은 완료와 독립 Task 지문이 확인된 뒤에 연결합니다.
            Committed();
            ExistingTaskRecovery.RequireDisabledTask(recovery,f.Backend.Observe()!,f.Next,f.Scope);
            var window=f.VerifyWindow();
            ExistingTaskRecovery.RequireWindow(recovery,window);
            var approval=OperationApproval.Validate(f.Operation,f.Next.TrialId,f.NextSha,"--start-once",f.Clock,false,window);
            const string previousId="11111111111111111111111111111111";
            DeploymentLedger.Consume(DeploymentLedgerBinding.Root,previousId,f.PriorSha,ledger,()=>{ });
            string previousPath=DeploymentLedgerPolicy.RecordPath(DeploymentLedgerBinding.Root,previousId);
            byte[] previous=ledger.Rows[previousPath].ToArray();
            string signedBytesSha=Hash(JsonSerializer.SerializeToUtf8Bytes(f.Window));
            void Install() => DeploymentLedger.Consume(DeploymentLedgerBinding.Root,approval.ApprovalId,signedBytesSha,ledger,
                ()=>Committed(toolSha));
            Install();
            Reject(Install,"CREATE_NEW");
            f.Bind();
            Committed();
            f.Backend.OnRun=()=>
            {
                Committed();
                TrialEntryGate.Validate(f.Trial,f.NextSha,"--supervise",f.Operation,f.Scope,()=>f.Clock,
                    f.Backend.IsolationEvidence,_=>{ },f.Backend.Account,window:window);
                ReceiptPolicy.Start(recovery.Receipt,f.Backend.Records[f.Next.TrialId+".admin.start-intent"],approval,f.Next.TrialId,f.NextSha);
            };
            Check(f.Start()==0 && !f.Backend.Enabled && f.Backend.RunCalls==1);
            ReceiptPolicy.Instance(f.Backend.Records[f.Next.TrialId+".admin.instance"],f.Backend.Records[f.Next.TrialId+".admin.start-intent"]);
            var job=new FakeJob();
            var result=JobMonitor.Run(job,default);
            Check(result.Completed && result.Drained && job.Code==125);
            Check(previous.SequenceEqual(ledger.Rows[previousPath].ToArray()) && ledger.Rows.Count==2);
        });
        Console.WriteLine($"ROTATION_INTEGRATED: {passed} PASS / {failed} FAIL; WINDOWS_MUTATIONS=0");
        return failed==0 && passed>0 ? 0 : 1;
    }

    private static int PostRunResolutionDelta()
    {
        Test("disable-transient-running-zero-must-converge",()=>
        {
            using var f=new RotationFixture();
            f.Bind();
            int reads=0;
            f.Backend.AfterDisable=()=>f.Backend.Instances=[];
            f.Backend.BeforeDisableObservation=()=>f.Backend.StateOverride=++reads==1 ? 4 : 1;
            Check(f.Start()==0 && reads==2 && f.Backend.RunCalls==1 && f.Backend.DisableCalls==1);
        });
        Test("disable-persistent-running-zero-remains-hold",()=>
        {
            using var f=new RotationFixture();
            f.Bind();
            f.Backend.AfterDisable=()=>{f.Backend.Instances=[];f.Backend.StateOverride=4;};
            Reject(()=>f.Start(),"START_DISABLE_TRANSITION_NOT_SETTLED");
            Check(f.Backend.RunCalls==1 && f.Backend.DisableCalls==1);
        });
        Test("disable-transition-must-retain-owned-fingerprint",()=>
        {
            using var f=new RotationFixture();
            f.Bind();
            f.Backend.AfterDisable=()=>{f.Backend.Instances=[];f.Backend.StateOverride=4;f.Backend.Xml=f.Backend.Xml.Replace("Supervisor.exe","Different.exe");};
            Reject(()=>f.Start(),"TASK_ACTION_BINDING");
            Check(!f.Backend.Diagnostics.Any(line=>line.StartsWith("START_DISABLE_TRANSITION_READ_AGAIN")));
        });
        Test("worker-admission-exit-codes-distinguish-substages",()=>
        {
            var stages=Enum.GetValues<ReleaseAdmission.Stage>().Where(stage=>(int)stage<=96);
            Check(stages.Select(stage=>Program.WorkerExit(Program.WorkerStage.Admission,stage)).SequenceEqual(Enumerable.Range(80,17)));
            Check(Program.WorkerExit(Program.WorkerStage.Admission,null)==73);
            Check(Program.WorkerExit(Program.WorkerStage.Budget,ReleaseAdmission.Stage.FinalRecheck)==74);
        });
        Console.WriteLine($"POST_RUN_RESOLUTION: {passed} PASS / {failed} FAIL; WINDOWS_MUTATIONS=0");
        return failed==0 && passed>0 ? 0 : 1;
    }

    private static int HandleConvergenceDelta(bool windowsOnly=false)
    {
        if(!windowsOnly)Test("post-run-read-deadline-rejects-unresolved-state",()=>
        {
            using var f=new RotationFixture();
            f.Bind();
            f.Backend.AfterDisable=()=>{f.Backend.Instances=[];f.Backend.StateOverride=4;};
            Reject(()=>f.Start(),"START_DISABLE_TRANSITION_NOT_SETTLED");
            Check(f.Backend.RunCalls==1 && f.Backend.DisableCalls==1 &&
                f.Backend.Diagnostics.Any(line=>line.StartsWith("START_DISABLE_TRANSITION_ELAPSED_MS_")));
        });
        if(!windowsOnly)Test("worker-census-failures-remain-distinct-holds",()=>
        {
            Check((int)ReleaseAdmission.CensusFailure("HANDLE_QUERY_UNKNOWN")==99);
            Check((int)ReleaseAdmission.CensusFailure("HANDLE_IDENTITY_REDACTED_OR_UNKNOWN")==100);
            Check((int)ReleaseAdmission.CensusFailure("EXTERNAL_DANGEROUS_HANDLE")==101);
            Check(Program.WorkerExit(Program.WorkerStage.Admission,ReleaseAdmission.Stage.DuplicateProcessDenied)==102);
            Check(Program.WorkerExit(Program.WorkerStage.Admission,ReleaseAdmission.Stage.DuplicateThreadDenied)==103);
        });
        Test("windows-isolated-handle-census-reports-query-or-granted-masks",()=>
        {
            nint self=Native.GetCurrentProcess(),process=0,thread=0;
            try
            {
                AdmissionWindows.Check(AdmissionWindows.DuplicateHandle(self,self,self,out process,0,false,2));
                AdmissionWindows.Check(AdmissionWindows.DuplicateHandle(self,Native.GetCurrentThread(),self,out thread,0,false,2));
                var status=new List<int>();
                var granted=new List<uint>();
                try
                {
                    HandleCensus.Check(new Dictionary<nint,uint>{{process,AdmissionPolicy.ProcessDanger},{thread,AdmissionPolicy.ThreadDanger}},
                        (result,_)=>status.Add(result),granted.Add);
                }
                catch(InvalidOperationException error) when(ReleaseAdmission.CensusFailure(error.Message) is
                    ReleaseAdmission.Stage.CensusQuery or ReleaseAdmission.Stage.CensusOwnIdentity or
                    ReleaseAdmission.Stage.CensusOwnMissing or ReleaseAdmission.Stage.CensusOwnDuplicate or
                    ReleaseAdmission.Stage.CensusOwnObjectZero)
                {
                    Check(status.Count>0);
                    Console.WriteLine($"WINDOWS_CENSUS_HOLD STAGE={(int)ReleaseAdmission.CensusFailure(error.Message)} NTSTATUS=0x{unchecked((uint)status.Last()):X8}");
                    return;
                }
                Check(status.Last()==0 && granted.Count==2 && granted.All(mask=>mask!=0));
            }
            finally
            {
                if(process!=0)Native.CloseHandle(process);
                if(thread!=0)Native.CloseHandle(thread);
            }
        });
        Console.WriteLine($"HANDLE_CONVERGENCE: {passed} PASS / {failed} FAIL; WINDOWS_MUTATIONS=0");
        return failed==0 && passed>0 ? 0 : 1;
    }

    [System.Runtime.InteropServices.DllImport("Kernelbase.dll")]
    private static extern bool CompareObjectHandles(nint first,nint second);

    private static int HandleAddressFreeComparison()
    {
        Test("windows-own-object-identity-without-address",()=>
        {
            nint self=Native.GetCurrentProcess(),process=0,duplicate=0,thread=0,token=0;
            try
            {
                AdmissionWindows.Check(AdmissionWindows.DuplicateHandle(self,self,self,out process,0,false,2));
                AdmissionWindows.Check(AdmissionWindows.DuplicateHandle(self,process,self,out duplicate,0,false,2));
                AdmissionWindows.Check(AdmissionWindows.DuplicateHandle(self,Native.GetCurrentThread(),self,out thread,0,false,2));
                token=AdmissionWindows.Token(self);
                Check(CompareObjectHandles(process,duplicate));
                Check(!CompareObjectHandles(process,thread) && !CompareObjectHandles(process,token));
                foreach(var (role,handle,mask) in new[]{
                    ("PROCESS",process,AdmissionPolicy.ProcessDanger),("THREAD",thread,AdmissionPolicy.ThreadDanger),
                    ("TOKEN",token,AdmissionPolicy.TokenDanger)})
                {
                    string? ownFailure=null;
                    int query=0;
                    try
                    {
                        HandleCensus.Check(new Dictionary<nint,uint>{{handle,mask}},(status,_)=>query=status,
                            observeOwnFailure:(observed,reason)=>{
                                Check(observed==handle);
                                ownFailure=reason;
                            });
                        Console.WriteLine($"{role}: CENSUS_PASS");
                    }
                    catch(InvalidOperationException error) when(ownFailure==error.Message)
                    {
                        Check(query==0);
                        Console.WriteLine($"{role}: {ownFailure}; NTSTATUS=0x{unchecked((uint)query):X8}");
                    }
                }
            }
            finally
            {
                foreach(var handle in new[]{token,thread,duplicate,process})if(handle!=0)Native.CloseHandle(handle);
            }
        });
        return failed==0 && passed==1 ? 0 : 1;
    }

    private static int PreventionProfileDelta()
    {
        Test("versioned-prevention-basis-is-exact",()=>
        {
            byte[] Basis(string value)=>System.Text.Encoding.UTF8.GetBytes(value);
            Check(FakeOnlyPolicy.IsPreventionBasis(Basis(FakeOnlyPolicy.PreventionHeader+"operator basis")));
            Check(!FakeOnlyPolicy.IsPreventionBasis(Basis("operator basis")));
            Reject(()=>FakeOnlyPolicy.IsPreventionBasis(Basis(FakeOnlyPolicy.PreventionHeader.Replace("_V1","_V2"))),
                "PREVENTION_PROFILE_UNKNOWN");
        });
        Test("prevention-still-requires-unique-own-record-and-a-rejects-zero",()=>
        {
            var row=new HandleEntry(0,10,20,0x6000a);
            Reject(()=>HandleCensus.FindOwned([row],10,20),"HANDLE_OWN_OBJECT_ZERO");
            Reject(()=>HandleCensus.FindOwned([],10,20,allowUnknownAddress:true),"HANDLE_OWN_RECORD_MISSING");
            Reject(()=>HandleCensus.FindOwned([row,row],10,20,allowUnknownAddress:true),"HANDLE_OWN_RECORD_DUPLICATE");
            Check(HandleCensus.FindOwned([row],10,20,allowUnknownAddress:true)==row);
        });
        Test("prevention-windows-own-rights-and-inheritance-still-enforced",()=>
        {
            nint self=Native.GetCurrentProcess(),process=0;
            try
            {
                AdmissionWindows.Check(AdmissionWindows.DuplicateHandle(self,self,self,out process,0,false,2));
                var watched=new Dictionary<nint,uint>{{process,AdmissionPolicy.ProcessDanger}};
                var required=new Dictionary<nint,uint>{{process,0x61000}};
                HandleCensus.Check(watched,preventionRequiredAccess:required);
                required[process]=uint.MaxValue;
                Reject(()=>HandleCensus.Check(watched,preventionRequiredAccess:required),"PREVENTION_SELF_ACCESS");
                required[process]=0x61000;
                Native.Check(Native.SetHandleInformation(process,1,1));
                Reject(()=>HandleCensus.Check(watched,preventionRequiredAccess:required),"PREVENTION_INHERITABLE_HANDLE");
            }
            finally{if(process!=0)Native.CloseHandle(process);}
        });
        return failed==0 && passed==3 ? 0 : 1;
    }

    private static int DisableSettleDelta()
    {
        Test("disabled-idle-observed-after-old-budget",()=>
        {
            using var f=new RotationFixture();
            f.Bind();
            var elapsed=new System.Diagnostics.Stopwatch();
            f.Backend.AfterDisable=()=>{f.Backend.Instances=[];elapsed.Start();};
            f.Backend.BeforeDisableObservation=()=>f.Backend.StateOverride=elapsed.ElapsedMilliseconds>=250 ? 1 : 4;
            Check(f.Start()==0 && f.Backend.RunCalls==1 && f.Backend.DisableCalls==1);
        });
        Test("elapsed-settle-budget-holds-without-another-mutation",()=>
        {
            using var f=new RotationFixture();
            f.Bind();
            f.Backend.AfterDisable=()=>{f.Backend.Instances=[];f.Backend.StateOverride=4;};
            Reject(()=>f.Start(),"START_DISABLE_TRANSITION_NOT_SETTLED");
            Check(f.Backend.RunCalls==1 && f.Backend.DisableCalls==1);
        });
        Test("running-with-instance-is-not-a-converged-readback",()=>
        {
            using var f=new RotationFixture();
            f.Bind();
            var returned=Guid.Empty;
            f.Backend.AfterDisable=()=>{returned=f.Backend.Instances[0];f.Backend.Instances=[];f.Backend.StateOverride=4;};
            int reads=0;
            f.Backend.BeforeDisableObservation=()=>{if(++reads==2)f.Backend.Instances=[returned];};
            Reject(()=>f.Start(),"START_DISABLE_TRANSITION_NOT_SETTLED");
        });
        return failed==0 && passed==3 ? 0 : 1;
    }

    private static int HandleRoleExitDelta()
    {
        Test("worker-exit-identifies-handle-role-and-failure-without-stderr",()=>
        {
            int expected=107;
            foreach(string role in new[]{"PROCESS","THREAD","TOKEN"})
            foreach(string reason in new[]{"HANDLE_OWN_RECORD_MISSING","HANDLE_OWN_RECORD_DUPLICATE","HANDLE_OWN_OBJECT_ZERO"})
                Check(Program.WorkerExit(Program.WorkerStage.Admission,
                    ReleaseAdmission.OwnCensusFailure(role,reason))==expected++);
            Check(ReleaseAdmission.OwnCensusFailure("UNKNOWN","HANDLE_OWN_OBJECT_ZERO")==ReleaseAdmission.Stage.CensusOwnObjectZero);
            Check(ReleaseAdmission.OwnCensusFailure("PROCESS","EXTERNAL_DANGEROUS_HANDLE")==ReleaseAdmission.Stage.CensusForeignRights);
        });
        return failed==0 && passed==1 ? 0 : 1;
    }

    private static int HandleIdentityDelta()
    {
        Test("owned-handle-record-distinguishes-missing-duplicate-zero",()=>
        {
            var own=new HandleEntry(50,10,20,2);
            Reject(()=>HandleCensus.FindOwned([own with{Pid=11}],10,20),"HANDLE_OWN_RECORD_MISSING");
            Reject(()=>HandleCensus.FindOwned([own,own],10,20),"HANDLE_OWN_RECORD_DUPLICATE");
            Reject(()=>HandleCensus.FindOwned([own with{Object=0}],10,20),"HANDLE_OWN_OBJECT_ZERO");
            Check(HandleCensus.FindOwned([own],10,20)==own);
            Check((int)ReleaseAdmission.CensusFailure("HANDLE_OWN_RECORD_MISSING")==104);
            Check((int)ReleaseAdmission.CensusFailure("HANDLE_OWN_RECORD_DUPLICATE")==105);
            Check((int)ReleaseAdmission.CensusFailure("HANDLE_OWN_OBJECT_ZERO")==106);
        });
        return failed==0 && passed==1 ? 0 : 1;
    }

    private static int PostRunDiagnosticDelta()
    {
        Test("post-run-diagnostic-identifies-returned-instance-before-state-hold",()=>
        {
            using var f=new RotationFixture();
            f.Bind();
            f.Backend.AfterDisable=()=>f.Backend.StateOverride=1;
            Reject(()=>f.Start(),"TASK_STATE_OR_INSTANCE_UNKNOWN");
            Check(f.Backend.RunCalls==1 && f.Backend.DisableCalls==1 &&
                f.Backend.Diagnostics.Contains("START_READBACK_RETURNED_INSTANCE_MATCH") &&
                f.Backend.Diagnostics.Any(line=>line.StartsWith("HOLD_START_RECOVERY_DISABLE_READBACK_TASK_STATE_OR_INSTANCE_UNKNOWN")));
        });
        Console.WriteLine($"POST_RUN_DIAGNOSTIC: {passed} PASS / {failed} FAIL; WINDOWS_MUTATIONS=0");
        return failed==0 && passed>0 ? 0 : 1;
    }

    private static int EnabledIndentDelta()
    {
        Test("signed-disabled-indent-restoration-and-tamper-rejection",()=>
        {
            using var f=new RotationFixture();
            var recovery=f.Recover(f.PriorSha);
            const string enabled="<Enabled>false</Enabled>";
            const string gap="\n    ";
            var prior=f.Backend.Observe()!;
            prior=prior with {Xml=prior.Xml.Replace(enabled,gap+enabled+gap)};
            string signed=TaskPolicy.ValidateRecovered(prior,f.Next,f.PriorSha,f.Scope,priorTrialId:recovery.PriorTrialId);
            recovery.Receipt.Fingerprint=signed;
            TaskPolicy.EnabledAnchor? anchor=null;
            var active=prior with {Xml=prior.Xml.Replace(gap+enabled+gap,gap),Enabled=true,State=3};
            Reject(()=>ExistingTaskRecovery.Fingerprint(recovery,active,f.Next,f.Scope,false,ref anchor),"TASK_XML_CARDINALITY");
            Check(ExistingTaskRecovery.Fingerprint(recovery,prior,f.Next,f.Scope,false,ref anchor)==signed && anchor is not null);
            foreach(bool safety in new[]{false,true})
            {
                Check(ExistingTaskRecovery.Fingerprint(recovery,active,f.Next,f.Scope,safety,ref anchor)==signed);
                Reject(()=>ExistingTaskRecovery.Fingerprint(recovery,active with {Xml=active.Xml.Replace("--contract-sha ","--changed-sha ")},
                    f.Next,f.Scope,safety,ref anchor),"TASK_ACTION_BINDING");
                Reject(()=>ExistingTaskRecovery.Fingerprint(recovery,active with {Xml=active.Xml.Replace("PT90S","PT91S")},
                    f.Next,f.Scope,safety,ref anchor),"TASK_SETTING");
                Reject(()=>ExistingTaskRecovery.Fingerprint(recovery,active with {Sddl=active.Sddl+"(A;;FA;;;"+f.Scope.WorkerSid+")"},
                    f.Next,f.Scope,safety,ref anchor),"TASK_NONADMIN_ACE");
                Reject(()=>ExistingTaskRecovery.Fingerprint(recovery,active with {Xml=active.Xml.Replace(gap,"\n ")},
                    f.Next,f.Scope,safety,ref anchor),"TASK_ENABLED_ANCHOR_INDENT");
            }
            Check(ExistingTaskRecovery.Fingerprint(recovery,prior,f.Next,f.Scope,false,ref anchor)==signed);
        });
        Console.WriteLine($"ENABLED_INDENT: {passed} PASS / {failed} FAIL; WINDOWS_MUTATIONS=0");
        return failed==0 && passed>0 ? 0 : 1;
    }

    private static int EnabledOmissionDelta()
    {
        Test("enabled-omission-recovered-start-and-disable",()=>
        {
            using var f=new RotationFixture();
            f.Bind();
            f.Backend.OmitEnabledWhenTrue=true;
            Check(f.Start()==0 && f.Backend.RunCalls==1 && f.Backend.DisableCalls==1 && !f.Backend.Enabled);
        });
        Test("enabled-omission-safety-disable-accepts-transition-state-run-rejects",()=>
        {
            using var f=new RotationFixture();
            f.Bind();
            f.Backend.OmitEnabledWhenTrue=true;
            f.Backend.OnEnable=()=>f.Backend.StateOverride=2;
            f.Backend.AfterDisable=()=>f.Backend.StateOverride=null;
            Reject(()=>f.Start(),"TASK_STATE_OR_INSTANCE_UNKNOWN");
            Check(f.Backend.RunCalls==0 && f.Backend.DisableCalls==1 && !f.Backend.Enabled);
        });
        Test("enabled-omission-requires-signed-disabled-anchor-and-com-enabled",()=>
        {
            using var f=new RotationFixture();
            var recovery=f.Recover(f.PriorSha);
            var prior=f.Backend.Observe()!;
            const string node="<Enabled>false</Enabled>";
            var missing=prior with {Xml=prior.Xml.Replace(node,"")};
            TaskPolicy.EnabledAnchor? anchor=null;
            Reject(()=>ExistingTaskRecovery.Fingerprint(recovery,missing with {Enabled=true,State=3},f.Next,f.Scope,false,ref anchor),
                "TASK_XML_CARDINALITY");
            var unsigned=recovery.Receipt.Fingerprint;
            recovery.Receipt.Fingerprint=new string('0',64);
            ExistingTaskRecovery.Fingerprint(recovery,prior,f.Next,f.Scope,false,ref anchor);
            Check(anchor is null);
            recovery.Receipt.Fingerprint=unsigned;
            Check(ExistingTaskRecovery.Fingerprint(recovery,prior,f.Next,f.Scope,false,ref anchor)==unsigned && anchor is not null);
            Reject(()=>ExistingTaskRecovery.Fingerprint(recovery,missing,f.Next,f.Scope,true,ref anchor),"TASK_XML_CARDINALITY");
        });
        Test("enabled-omission-keeps-action-settings-and-acl-validation",()=>
        {
            using var f=new RotationFixture();
            var recovery=f.Recover(f.PriorSha);
            var prior=f.Backend.Observe()!;
            TaskPolicy.EnabledAnchor? anchor=null;
            ExistingTaskRecovery.Fingerprint(recovery,prior,f.Next,f.Scope,false,ref anchor);
            var active=prior with {Xml=prior.Xml.Replace("<Enabled>false</Enabled>",""),Enabled=true,State=3};
            Check(ExistingTaskRecovery.Fingerprint(recovery,active,f.Next,f.Scope,false,ref anchor)==f.Fingerprint);
            foreach(bool safety in new[]{false,true})
            {
                Reject(()=>ExistingTaskRecovery.Fingerprint(recovery,active with {Xml=active.Xml.Replace("Supervisor.exe","Different.exe")},
                    f.Next,f.Scope,safety,ref anchor),"TASK_ACTION_BINDING");
                Reject(()=>ExistingTaskRecovery.Fingerprint(recovery,active with {Xml=active.Xml.Replace("PT90S","PT91S")},
                    f.Next,f.Scope,safety,ref anchor),"TASK_SETTING");
                Reject(()=>ExistingTaskRecovery.Fingerprint(recovery,active with {Sddl=active.Sddl+"(A;;FA;;;"+f.Scope.WorkerSid+")"},
                    f.Next,f.Scope,safety,ref anchor),"TASK_NONADMIN_ACE");
            }
        });
        Console.WriteLine($"ENABLED_OMISSION: {passed} PASS / {failed} FAIL; WINDOWS_MUTATIONS=0");
        return failed==0 && passed>0 ? 0 : 1;
    }

    private static int TrialRotationDelta()
    {
        Test("rotation-signed-new-trial-controller-worker-job-and-disabled",()=>
        {
            using var f = new RotationFixture();
            f.Bind();
            var old = new ControlReceipt { TrialId=f.Prior.TrialId,ContractSha=f.PriorSha,Status="START_CONSUMED" };
            f.Backend.Records.Add(f.Prior.TrialId+".admin.start-intent",old);
            f.Backend.OnRun=()=>
            {
                var recovery = f.Recover(f.PriorSha);
                TrialEntryGate.Validate(f.Trial,f.NextSha,"--supervise",f.Operation,f.Scope,()=>f.Clock,
                    f.Backend.IsolationEvidence,_=>{ },f.Backend.Account,window:f.Backend.SignedOperationWindow);
                var approval = OperationApproval.Validate(f.Operation,f.Next.TrialId,f.NextSha,"--start-once",f.Clock,false,f.Backend.SignedOperationWindow);
                ReceiptPolicy.Start(recovery.Receipt,f.Backend.Records[f.Next.TrialId+".admin.start-intent"],approval,f.Next.TrialId,f.NextSha);
            };
            Check(f.Start()==0 && f.Backend.RunCalls==1 && !f.Backend.Enabled && f.Backend.RegisterCalls==0);
            ReceiptPolicy.Instance(f.Backend.Records[f.Next.TrialId+".admin.instance"],f.Backend.Records[f.Next.TrialId+".admin.start-intent"]);
            var job = new FakeJob();
            var result = JobMonitor.Run(job,default);
            Check(result.Completed && result.Drained && job.Code==125);
            f.Backend.Instances=[];
            Reject(()=>f.Start());
            Check(f.Backend.RunCalls==1 && ReferenceEquals(old,f.Backend.Records[f.Prior.TrialId+".admin.start-intent"]));
        });
        Test("rotation-failed-start-restores-disabled-and-keeps-new-intent",()=>
        {
            using var f = new RotationFixture();
            f.Bind();
            f.Backend.FailRun = true;
            Reject(()=>f.Start(),"run-response-lost");
            Check(!f.Backend.Enabled && f.Backend.RunCalls==1 && f.Backend.DisableCalls==1);
            Check(f.Backend.Records[f.Next.TrialId+".admin.start-intent"].Status=="START_CONSUMED" &&
                !f.Backend.Records.ContainsKey(f.Next.TrialId+".admin.instance"));
            Check(f.Backend.Diagnostics[0].StartsWith("HOLD_START_PRIMARY_RUN_",StringComparison.Ordinal) &&
                f.Backend.Diagnostics.Last()=="START_TASK_DISABLED_READBACK");
            f.Backend.Instances=[];
            Reject(()=>f.Start());
            Check(f.Backend.RunCalls==1);
        });
        Test("rotation-old-trial-and-operation-cannot-replay",()=>
        {
            using var f = new RotationFixture();
            Reject(()=>f.VerifyWindow(f.PriorSha),"FAKE_V2_EXECUTION_BINDING");
            var oldApproval = Grant(f.Prior);
            var bytes = JsonSerializer.SerializeToUtf8Bytes(oldApproval,ApprovalJson.Default.OperationApproval);
            Reject(()=>OperationApproval.Validate(bytes,f.Next.TrialId,f.NextSha,"--start-once",f.Clock,false),"OPERATION_APPROVAL_BINDING");
        });
        Test("rotation-expired-signed-window-or-recovery-holds",()=>
        {
            using var f = new RotationFixture();
            Reject(()=>f.VerifyWindow(now:f.Clock.AddMinutes(3)),"FAKE_V2_WINDOW_HOLD");
            Reject(()=>f.Recover(now:f.Clock.AddMinutes(4)),"TASK_RECOVERY_WINDOW");
            f.Window["ExpiresUtc"] = f.Clock.AddMinutes(5);
            Reject(()=>ExistingTaskRecovery.RequireWindow(f.Recover(),f.VerifyWindow()),"TASK_RECOVERY_EXECUTION_WINDOW");
        });
        Test("rotation-tampered-recovery-or-old-task-argument-holds",()=>
        {
            using var f = new RotationFixture();
            Reject(()=>f.Recover(tamper:true),"TASK_RECOVERY_SIGNATURE");
            Reject(()=>f.Recover(f.NextSha),"TASK_RECOVERY_BINDING");
        });
        Test("rotation-signed-wrong-id-and-worker-hold",()=>
        {
            using var f = new RotationFixture();
            f.Recovery["TrialId"] = f.Prior.TrialId;
            Reject(()=>f.Recover(),"TASK_RECOVERY_BINDING");
            f.Recovery["TrialId"] = f.Next.TrialId;
            f.Recovery["WorkerSid"] = "S-1-5-18";
            Reject(()=>f.Recover(),"TASK_RECOVERY_BINDING");
        });
        Test("rotation-modified-task-fingerprint-holds-without-mutation",()=>
        {
            using var f = new RotationFixture();
            f.Bind();
            f.Backend.Xml = f.Backend.Xml.Replace("PT90S","PT91S");
            Reject(()=>f.Start(),"TASK_SETTING");
            Check(f.Backend.RunCalls==0 && f.Backend.EnableCalls==0);
        });
        Test("rotation-trial-scoped-files-preserve-legacy-approvals",()=>
        {
            using var f = new RotationFixture();
            Check(CurrentFakeOnlyContract.ExecutionName(f.Prior.TrialId,"--start-once")=="FakeOnlyExecution.v2");
            Check(CurrentFakeOnlyContract.ExecutionName(f.Next.TrialId,"--start-once")==f.Next.TrialId+".FakeOnlyExecution.v2");
            var files = new List<string>();
            byte[] data = JsonSerializer.SerializeToUtf8Bytes(f.Recovery);
            byte[] signature = f.Key.SignData(data,HashAlgorithmName.SHA256,RSASignaturePadding.Pss);
            byte[] Read(string name,int limit)
            {
                files.Add(name);
                return name.EndsWith(".sig",StringComparison.Ordinal) ? signature : data;
            }
            var verified = ExistingTaskRecovery.Read(Read,f.Key,Hash(f.Key.ExportSubjectPublicKeyInfo()),
                f.Scope,f.Next,f.NextSha,f.PriorSha,f.Clock);
            Check(verified.PriorTrialId==f.Prior.TrialId && files.SequenceEqual(new[]
                {f.Next.TrialId+".ExistingTaskRecovery.v2.json",f.Next.TrialId+".ExistingTaskRecovery.v2.sig"}));
        });
        Test("rotation-signed-wrong-image-or-modified-operation-holds",()=>
        {
            using var f = new RotationFixture();
            f.Window["ProbeSha256"] = new string('0',64);
            Reject(()=>f.VerifyWindow(),"FAKE_V2_IMAGE_BINDING");
            f.Window["ProbeSha256"] = f.Next.ProbeSha256;
            var window = f.VerifyWindow();
            byte[] changed = [.. f.Operation, (byte)' '];
            Reject(()=>OperationApproval.Validate(changed,f.Next.TrialId,f.NextSha,"--start-once",f.Clock,false,window),
                "FAKE_V2_EXECUTION_INPUT_CHANGED");
        });
        Test("rotation-unsigned-new-trial-or-new-registration-holds",()=>
        {
            using var f = new RotationFixture();
            Reject(()=>NativeTrialPolicy.Shape(f.Next,"--start-once",Now),"TRIAL_TIME_HOLD");
            Reject(()=>NativeTrialPolicy.Shape(f.Next,"--register-only",f.Clock,f.VerifyWindow()),"TRIAL_ID_NOT_ADMITTED");
        });
        Console.WriteLine($"TRIAL_ROTATION: {passed} PASS / {failed} FAIL; WINDOWS_MUTATIONS=0");
        return failed==0 && passed>0 ? 0 : 1;
    }
}
