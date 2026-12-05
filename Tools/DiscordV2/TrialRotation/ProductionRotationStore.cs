using System;
using System.IO;
using System.Text;
using System.Security.AccessControl;
using System.Collections.Generic;
using Microsoft.Win32.SafeHandles;

public static partial class LimitlessTrialRenewal20261128
{
    public sealed partial class Store
    {
        const string RotationCases = Control + @"\TrialRotations";
        const string DeploymentToolDirectory = Control + @"\DeploymentTool";
        const string RotationSigning = @"C:\ProgramData\LimitlessDiscordV2RotationSigning20261205";
        string rotationCase;
        string rotationId;
        bool rotationRootsPinned, rotationSigningPinned, supervisorSigningPinned;
        const string SupervisorSigning = @"C:\ProgramData\LimitlessDiscordV2SupervisorHandleConvergenceSigning20261205";
        SafeFileHandle rotationLease;

        static bool IsRotationId(string id) => Guid.TryParseExact(id,"N",out Guid parsed) &&
            parsed!=Guid.Empty && parsed.ToString("N")==id;

        // 세 고정 교체 대상과 새 Trial 전용 입력만 처리합니다.
        static bool FixedRotationFile(string name) => name=="TrialContract.json" ||
            name=="Supervisor.exe" || name=="Limitless.DeploymentAdmin.exe";

        static bool RotationInput(string id,string name) => FixedRotationFile(name) ||
            name==id+".fake-only-trust.json" || name==id+".fake-only-trust-basis.txt" ||
            name==id+".ExistingTaskRecovery.v2.json" || name==id+".ExistingTaskRecovery.v2.sig";

        public static int RotationWorkerMask(string id,string name)
        {
            Need(IsRotationId(id) && RotationInput(id,name),"HOLD_ROTATION_FILE");
            if(name=="Limitless.DeploymentAdmin.exe") return 0;
            return name=="Supervisor.exe" ? 0x1200a9 : 0x120089;
        }

        string RotationPath(string id,string name)
        {
            RotationWorkerMask(id,name);
            return Path.Combine(name=="Limitless.DeploymentAdmin.exe" ? DeploymentToolDirectory : Code,name);
        }

        void PinRotationRoots()
        {
            Check();
            if(rotationRootsPinned)return;
            Add(DeploymentToolDirectory,false);
            rotationRootsPinned=true;
        }

        public FileStream ReadRotationActive(string id,string file)
        {
            PinRotationRoots();
            return OpenRead(RotationPath(id,file),RotationWorkerMask(id,file));
        }

        public FileStream ReadSignedRotationArtifact(string name)
        {
            Check();
            Need(name=="Supervisor.exe" || name=="Limitless.DeploymentAdmin.exe" ||
                name=="ProductSigningManifest.json","HOLD_ROTATION_SIGNED_NAME");
            if(!rotationSigningPinned)
            {
                Add(RotationSigning,false);
                rotationSigningPinned=true;
            }
            return OpenRead(Path.Combine(RotationSigning,name),0);
        }

        public FileStream ReadSignedSupervisorRotationArtifact(string name)
        {
            Check();
            Need(name=="Supervisor.exe" || name=="ProductSigningManifest.json","HOLD_ROTATION_SIGNED_NAME");
            if(!supervisorSigningPinned){ Add(SupervisorSigning,false);supervisorSigningPinned=true; }
            return OpenRead(Path.Combine(SupervisorSigning,name),0);
        }

        public FileStream ReadActiveRotationProof(string id,string leaf)
        {
            Check();
            Need(IsRotationId(id) && id!=TrialId && (leaf=="plan.json" || leaf=="plan.sig" || leaf=="commit"),
                "HOLD_ROTATION_ACTIVE_PROOF_NAME");
            return OpenRead(Path.Combine(Code,id+".TrialRotation."+leaf),0x120089);
        }

        static string PreservedApprovalFile(string trial,string alias)
        {
            Need(IsRotationId(trial),"HOLD_ROTATION_PRESERVED_TRIAL");
            string window=trial==TrialId ? "FakeOnlyExecution.v2" : trial+".FakeOnlyExecution.v2";
            switch(alias)
            {
                case "Approval": return trial+".start-once.approval.json";
                case "Window": return window+".json";
                case "Signature": return window+".sig";
                default: throw new InvalidOperationException("HOLD_ROTATION_PRESERVED_NAME");
            }
        }

        bool legacyPendingPinned, rotationEvidencePinned;
        const string Evidence = Runtime + @"\Evidence";

        public FileStream ReadPreservedRotationApproval(string trial,string alias,bool pending)
        {
            Check();
            string path=Code;
            if(pending)
            {
                path=Path.Combine(Approvals,"PendingOperations");
                if(!legacyPendingPinned){ Add(path,false); legacyPendingPinned=true; }
            }
            return OpenRead(Path.Combine(path,PreservedApprovalFile(trial,alias)),pending ? 0 : 0x120089);
        }

        FileStream OpenRotationAdminEvidence(string name)
        {
            Check();
            if(!rotationEvidencePinned){ Add(Evidence,false,0x1200ab); rotationEvidencePinned=true; }
            string path=Path.Combine(Evidence,name);
            var handle=CreateFileW(path,0x120089,1,IntPtr.Zero,3,0x02200000,IntPtr.Zero);
            try
            {
                Win(!handle.IsInvalid);
                ReadPinned(handle,path,true,out ulong seen,false,false);
                Need(seen==volume,"HOLD_ROTATION_EVIDENCE_VOLUME");
                var sd=new RawSecurityDescriptor(ReadDescriptor(handle),0);
                Need(sd.Owner?.Value==AdminSid && (sd.ControlFlags&ControlFlags.DiscretionaryAclProtected)!=0 &&
                    sd.DiscretionaryAcl?.Count==4,"HOLD_ROTATION_EVIDENCE_ACL");
                var trustees=new HashSet<string>(StringComparer.Ordinal);
                foreach(GenericAce entry in sd.DiscretionaryAcl)
                {
                    var ace=entry as CommonAce;
                    Need(ace!=null && !ace.IsCallback && ace.AceFlags==AceFlags.None &&
                        trustees.Add(ace.SecurityIdentifier.Value),"HOLD_ROTATION_EVIDENCE_ACE");
                    string sid=ace.SecurityIdentifier.Value;
                    if(sid=="S-1-3-4")
                        Need(ace.AceQualifier==AceQualifier.AccessDenied && ace.AccessMask==0xd0000,"HOLD_ROTATION_EVIDENCE_DENY");
                    else
                        Need(ace.AceQualifier==AceQualifier.AccessAllowed &&
                            (((sid==AdminSid || sid==SystemSid) && ace.AccessMask==0x1f01ff) ||
                                (sid==worker && ace.AccessMask==0x120089)),"HOLD_ROTATION_EVIDENCE_ALLOW");
                }
                return new FileStream(handle,FileAccess.Read);
            }
            catch { handle.Dispose();throw; }
        }

        public FileStream ReadRotationStartIntent(string trial)
        {
            Need(IsRotationId(trial),"HOLD_ROTATION_PRESERVED_TRIAL");
            return OpenRotationAdminEvidence(trial+".admin.start-intent");
        }

        string WrapperHoldPath(string trial)
        {
            Need(IsRotationId(trial),"HOLD_ROTATION_PRESERVED_TRIAL");
            return Path.Combine(Code,trial+".wrapper.hold.json");
        }

        public FileStream ReadRotationInstance(string trial)
        {
            Need(IsRotationId(trial),"HOLD_ROTATION_PRESERVED_TRIAL");
            return OpenRotationAdminEvidence(trial+".admin.instance");
        }

        public FileStream ReadWrapperHold(string trial)
        {
            string path=WrapperHoldPath(trial);
            if(!Exists(path))return null;
            Need(!Exists(Path.Combine(Evidence,trial+".final")),"HOLD_ROTATION_UNEXPECTED_FINAL_EVIDENCE");
            return OpenRead(path,0);
        }

        public void WriteWrapperHold(string trial,byte[] record)
        {
            string path=WrapperHoldPath(trial);
            Need(!Exists(Path.Combine(Evidence,trial+".final")),"HOLD_ROTATION_UNEXPECTED_FINAL_EVIDENCE");
            WriteNew(path,record,DateTimeOffset.UtcNow.AddSeconds(15),0,4096);
        }

        public string HashRotationHoldEvidence(string trial,bool hasValidatedWrapper)
        {
            Need(IsRotationId(trial),"HOLD_ROTATION_PRESERVED_TRIAL");
            Check();
            if(!rotationEvidencePinned){ Add(Evidence,false,0x1200ab); rotationEvidencePinned=true; }
            var hashes=new SortedDictionary<string,string>(StringComparer.Ordinal);
            foreach(string path in Directory.EnumerateFiles(Evidence,trial+".admin.hold-*"))
            {
                string name=Path.GetFileName(path);
                string prefix=trial+".admin.hold-";
                Need(name.StartsWith(prefix,StringComparison.Ordinal) && IsRotationId(name.Substring(prefix.Length)),
                    "HOLD_ROTATION_HOLD_FILE");
                using(var file=OpenRotationAdminEvidence(name))
                    hashes.Add(name,Hash(file));
            }
            Need(hashes.Count>0 || hasValidatedWrapper,"HOLD_ROTATION_HOLD_EVIDENCE_MISSING");
            if(hashes.Count==0)return "";
            var result=new StringBuilder();
            foreach(var entry in hashes) result.Append(entry.Key).Append(' ').Append(entry.Value).Append('\n');
            using(var text=new MemoryStream(Encoding.ASCII.GetBytes(result.ToString()),false))return Hash(text);
        }

        public void CheckRotationPaths(string id)
        {
            PinRotationRoots();
            Need(IsRotationId(id) && id!=TrialId,"HOLD_ROTATION_NEXT_ID");
            string pending=Path.Combine(Approvals,"PendingOperations");
            foreach(string name in new[]{
                id+".fake-only-trust.json",id+".fake-only-trust-basis.txt",
                id+".ExistingTaskRecovery.v2.json",id+".ExistingTaskRecovery.v2.sig",
                id+".TrialRotation.plan.json",id+".TrialRotation.plan.sig",id+".TrialRotation.commit",
                id+".start-once.approval.json",id+".FakeOnlyExecution.v2.json",id+".FakeOnlyExecution.v2.sig"})
                Need(!Exists(Path.Combine(Code,name)) && !Exists(Path.Combine(pending,name)),
                    "HOLD_ROTATION_NEXT_PATH_COLLISION");
        }

        partial void ReleaseRotationLease()
        {
            rotationLease?.Dispose();
            rotationLease=null;
        }

        void OpenRotationLease(string folder,bool create,DateTimeOffset deadline)
        {
            Need(rotationLease==null,"HOLD_ROTATION_LEASE_HELD");
            string path=Path.Combine(folder,"Lease");
            if(create)WriteNew(path,Encoding.ASCII.GetBytes("PROTECTED_ROTATION_LEASE\n"),deadline,0);
            SafeFileHandle handle=CreateFileW(path,0x120089,0,IntPtr.Zero,3,0x02200000,IntPtr.Zero);
            try
            {
                Win(!handle.IsInvalid);
                Identity(handle,path,false,false,0);
                rotationLease=handle;
            }
            catch {handle.Dispose();throw;}
        }

        public void BeginRotation(string priorSha,string id, byte[] plan,byte[] signature,DateTimeOffset deadline)
        {
            CheckRotationPaths(id);
            string previous = Path.GetFileName(CasePath(priorSha));
            Need(rotationCase==null && activeCase==null && DateTimeOffset.UtcNow<deadline,"HOLD_ROTATION_BEGIN");
            if(!Exists(RotationCases))CreateDirectoryNew(RotationCases);
            else Add(RotationCases,false);
            string claim=Path.Combine(RotationCases,"prior-"+previous+".claim");
            WriteNew(claim,Encoding.ASCII.GetBytes(id+"\n"),deadline,0);
            string directory=Path.Combine(RotationCases,id);
            CreateDirectoryNew(directory);
            OpenRotationLease(directory,true,deadline);
            rotationCase=directory;
            rotationId=id;
            WriteNew(Path.Combine(directory,"Plan.json"),plan,deadline,0);
            WriteNew(Path.Combine(directory,"Plan.sig"),signature,deadline,0);
            // 제품은 완료 표식도 함께 확인하므로 계획 게시만으로 실행되지 않습니다.
            WriteNew(Path.Combine(Code,id+".TrialRotation.plan.json"),plan,deadline,0x120089);
            WriteNew(Path.Combine(Code,id+".TrialRotation.plan.sig"),signature,deadline,0x120089);
        }

        const string RotationIncoming = Control + @"\TrialRotationIncoming";
        bool incomingPinned;

        public FileStream ReadRotationIncoming(string id,string name)
        {
            Check();
            Need(IsRotationId(id) && id!=TrialId &&
                (name=="Plan.json" || name=="Plan.sig" ||
                 RotationInput(id,name) && name!="Supervisor.exe" && name!="Limitless.DeploymentAdmin.exe"),
                "HOLD_ROTATION_INCOMING_FILE");
            if(!incomingPinned){ Add(RotationIncoming,false); incomingPinned=true; }
            string directory=Path.Combine(RotationIncoming,id);
            using(var parent=Pin(directory))
            {
                Identity(parent,directory,true,false,0);
                return OpenRead(Path.Combine(directory,name),0);
            }
        }

        public void PublishRotationIncoming(string id,string[] names,byte[][] contents,DateTimeOffset deadline)
        {
            CheckRotationPaths(id);
            string[] allowed={id+".fake-only-trust.json",id+".fake-only-trust-basis.txt",
                id+".ExistingTaskRecovery.v2.json",id+".ExistingTaskRecovery.v2.sig","TrialContract.json","Plan.sig","Plan.json"};
            Need(names.Length==allowed.Length && contents.Length==allowed.Length && DateTimeOffset.UtcNow<deadline,
                "HOLD_ROTATION_INCOMING_BUNDLE");
            for(int index=0;index<allowed.Length;index++)
                Need(names[index]==allowed[index] && contents[index]!=null && contents[index].Length>0 &&
                    contents[index].Length<=(names[index].EndsWith(".sig",StringComparison.Ordinal)?4096:16384),
                    "HOLD_ROTATION_INCOMING_MEMBER");
            if(!incomingPinned)
            {
                if(!Exists(RotationIncoming))CreateDirectoryNew(RotationIncoming);
                else Add(RotationIncoming,false);
                incomingPinned=true;
            }
            string directory=Path.Combine(RotationIncoming,id);
            CreateDirectoryNew(directory);
            // The signed plan is visible only after its referenced documents and signature have been flushed.
            for(int index=0;index<allowed.Length;index++)
                WriteNew(Path.Combine(directory,names[index]),contents[index],deadline,0);
        }

        public void ReopenUncommittedRotation(string priorSha,string id)
        {
            PinRotationRoots();
            Need(rotationCase==null && activeCase==null && IsRotationId(id) && id!=TrialId,
                "HOLD_ROTATION_RECOVERY_ID");
            string previous=Path.GetFileName(CasePath(priorSha));
            Add(RotationCases,false);
            using(var file=OpenRead(Path.Combine(RotationCases,"prior-"+previous+".claim"),0))
            {
                byte[] expected=Encoding.ASCII.GetBytes(id+"\n");
                using(var value=new MemoryStream(expected,false))
                    Need(file.Length==expected.Length && Hash(file)==Hash(value),"HOLD_ROTATION_RECOVERY_CLAIM");
            }
            Need(!Exists(Path.Combine(Code,id+".TrialRotation.commit")),"HOLD_ROTATION_ALREADY_COMMITTED");
            string target=Path.Combine(RotationCases,id);
            Add(target,false);
            OpenRotationLease(target,false,default);
            rotationCase=target;
            rotationId=id;
        }

        public FileStream ReadRotationJournal(string id,string name)
        {
            Check();
            Need(IsRotationId(id) && id!=TrialId && (name=="Plan.json" || name=="Plan.sig"),
                "HOLD_ROTATION_JOURNAL_FILE");
            string directory=Path.Combine(RotationCases,id);
            using(var journalRoot=Pin(RotationCases))
            using(var journalCase=Pin(directory))
            {
                Identity(journalRoot,RotationCases,true,false,0);
                Identity(journalCase,directory,true,false,0);
                return OpenRead(Path.Combine(directory,name),0);
            }
        }

        public void StageRotationFile(string name,byte[] bytes,string expected,DateTimeOffset deadline)
        {
            Check();
            int mask=ActiveRotationMask(name);
            using(var stream=new MemoryStream(bytes,false))
                Need(Hash(stream)==expected,"HOLD_ROTATION_STAGING_SHA");
            WriteNew(Path.Combine(rotationCase,"Next-"+name),bytes,deadline,mask,
                name=="Limitless.DeploymentAdmin.exe"?16777216:0);
        }

        int ActiveRotationMask(string name)
        {
            Need(rotationCase!=null && rotationId!=null,"HOLD_ROTATION_CASE");
            return RotationWorkerMask(rotationId,name);
        }

        void RotationMove(string source,string target,string expected,int mask,DateTimeOffset? deadline)
        {
            Check();
            Need(!Exists(target),"HOLD_ROTATION_MOVE_COLLISION");
            using(var handle=CreateFileW(source,0x130089,0,IntPtr.Zero,3,0x02200000,IntPtr.Zero))
            {
                Win(!handle.IsInvalid);
                string receipt=Identity(handle,source,false,false,mask);
                using(var stream=new FileStream(handle,FileAccess.Read))
                {
                    Need(Hash(stream)==expected,"HOLD_ROTATION_MOVE_SHA");
                    Check();
                    Need(!deadline.HasValue || DateTimeOffset.UtcNow<deadline.Value,"HOLD_ROTATION_MOVE_EXPIRED");
                    RenameWithoutReplacement(handle,target);
                    Need(Identity(handle,target,false,false,mask)==receipt && Hash(stream)==expected,
                        "HOLD_ROTATION_MOVE_READBACK");
                }
            }
        }

        public void ActivateRotationFile(string name,string prior,string next,DateTimeOffset deadline)
        {
            int mask=ActiveRotationMask(name);
            string destination=RotationPath(rotationId,name);
            Need(FixedRotationFile(name)==!string.IsNullOrEmpty(prior),"HOLD_ROTATION_PRIOR_SCOPE");
            if(FixedRotationFile(name))
                RotationMove(destination,Path.Combine(rotationCase,"Prior-"+name),prior,mask,deadline);
            RotationMove(Path.Combine(rotationCase,"Next-"+name),destination,next,mask,deadline);
        }

        public void RestoreRotationFile(string name,string prior,string next)
        {
            int mask=ActiveRotationMask(name);
            Need(!Exists(Path.Combine(Code,rotationId+".TrialRotation.commit")),"HOLD_ROTATION_ALREADY_COMMITTED");
            string destination=RotationPath(rotationId,name);
            string backup=Path.Combine(rotationCase,"Prior-"+name);
            bool fixedFile=FixedRotationFile(name);
            if(fixedFile && !Exists(backup))return;
            if(!fixedFile && Exists(Path.Combine(rotationCase,"Next-"+name)))return;
            if(Exists(destination))
                RotationMove(destination,Path.Combine(rotationCase,"Failed-"+name),next,mask,null);
            if(fixedFile)RotationMove(backup,destination,prior,mask,null);
        }

        public void CommitRotation(string expectedPlanSha,DateTimeOffset deadline)
        {
            Check();
            Need(rotationCase!=null && rotationId!=null && DateTimeOffset.UtcNow<deadline,"HOLD_ROTATION_COMMIT");
            using(var stream=OpenRead(Path.Combine(rotationCase,"Plan.json"),0))
                Need(Hash(stream)==expectedPlanSha,"HOLD_ROTATION_COMMIT_SHA");
            byte[] marker=Encoding.ASCII.GetBytes(expectedPlanSha+"\n"+
                DateTimeOffset.UtcNow.ToString("o",System.Globalization.CultureInfo.InvariantCulture)+"\n");
            string staged=Path.Combine(rotationCase,"Commit-staged");
            WriteNew(staged,marker,deadline,0x120089);
            using(var bytes=new MemoryStream(marker,false))
                RotationMove(staged,Path.Combine(Code,rotationId+".TrialRotation.commit"),Hash(bytes),0x120089,deadline);
        }
    }
}
