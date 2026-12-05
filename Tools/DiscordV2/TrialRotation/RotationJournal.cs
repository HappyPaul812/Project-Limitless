using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using Microsoft.Win32.SafeHandles;

public static partial class LimitlessTrialRenewal20261128
{
    // 격리 루트만 허용합니다. 운영 ACL과 허가된 관리자 검증은 기존 Store의 경계입니다.
    public sealed class RotationJournal : IDisposable
    {
        readonly string root, actor, acl;
        readonly bool elevatedAcl;
        const string TestWorker="S-1-5-21-1-2-3-4242";
        readonly SafeFileHandle rootHandle;
        readonly string rootIdentity;
        string journal;
        public RotationJournal(string workspace, string id, bool reopen=false,bool useElevatedAcl=false)
        {
            Need(Guid.TryParseExact(id,"N",out Guid parsed) && parsed.ToString("N")==id,"HOLD_ISOLATION_ID");
            root=Path.Combine(Path.GetFullPath(workspace),".qa","rotation-windows-"+id);
            Need(root.StartsWith(@"F:\study\codex\Project-Limitless\.discord-f-work\.qa\",StringComparison.OrdinalIgnoreCase),
                "HOLD_ISOLATION_ROOT");
            Need(new DriveInfo(Path.GetPathRoot(root)).DriveFormat=="NTFS","HOLD_ISOLATION_NTFS");
            using (var identity=WindowsIdentity.GetCurrent()) actor=identity.User.Value;
            elevatedAcl=useElevatedAcl;
            if(elevatedAcl)
            {
                var now=DateTimeOffset.UtcNow;
                DemandActor(actor,now,now.AddMinutes(5));
            }
            acl=elevatedAcl ? InitialSddl : $"O:{actor}D:P(A;;FA;;;SY)(A;;FA;;;{actor})";
            string parent=Path.GetDirectoryName(root);
            using(var parentHandle=Pin(parent))
            {
                Win(ReadTag(parentHandle,9,out FileTag parentTag,8));
                var final=new StringBuilder(1024);
                uint length=GetFinalPathNameByHandleW(parentHandle,final,(uint)final.Capacity,0);
                Need((parentTag.Attributes&0x410)==0x10 && length>0 && length<final.Capacity &&
                    final.ToString().Equals(@"\\?\"+parent,StringComparison.OrdinalIgnoreCase),"HOLD_ISOLATION_PARENT");
                if(!reopen) WithAcl(acl,attrs=>Win(CreateDirectoryW(root,ref attrs)));
            }
            rootHandle=Pin(root);
            try { rootIdentity=Own(rootHandle,root,true); }
            catch {rootHandle.Dispose();throw;}
        }

        delegate void WithAttributes(SecurityAttributes attrs);
        void WithAcl(string sddl,WithAttributes action)
        {
            Win(ConvertStringSecurityDescriptorToSecurityDescriptorW(sddl,1,out IntPtr descriptor,out uint size));
            try
            {
                action(new SecurityAttributes{Size=(uint)Marshal.SizeOf(typeof(SecurityAttributes)),Descriptor=descriptor,Inherit=0});
            }
            finally {LocalFree(descriptor);}
        }

        int WorkerMask(string path,bool directory)
        {
            if(!elevatedAcl || directory)return 0;
            string leaf=Path.GetFileName(path);
            if(leaf.EndsWith("-Supervisor.exe",StringComparison.Ordinal))return 0x1200a9;
            if(leaf.EndsWith("-Limitless.DeploymentAdmin.exe",StringComparison.Ordinal))return 0;
            if(leaf.StartsWith("active-",StringComparison.Ordinal) || leaf.StartsWith("staged-",StringComparison.Ordinal) ||
                leaf.StartsWith("backup-",StringComparison.Ordinal) || leaf.StartsWith("failed-",StringComparison.Ordinal) ||
                leaf.EndsWith(".TrialRotation.commit",StringComparison.Ordinal) ||
                leaf.EndsWith(".TrialRotation.commit-staged",StringComparison.Ordinal))return 0x120089;
            return 0;
        }

        string Own(SafeFileHandle handle,string path,bool directory=false)
        {
            // 같은 HANDLE의 최종 경로, NTFS ID 및 DACL을 함께 확인합니다.
            Win(ReadTag(handle,9,out FileTag tag,8));
            Need((tag.Attributes&0x410)==(directory?0x10U:0U),"HOLD_ROTATION_REPARSE");
            Win(ReadFileId(handle,18,out FileId id,24));
            var final=new StringBuilder(1024);
            uint length=GetFinalPathNameByHandleW(handle,final,(uint)final.Capacity,0);
            Need(length>0 && length<final.Capacity && final.ToString().Equals(@"\\?\"+path,StringComparison.OrdinalIgnoreCase),
                "HOLD_ROTATION_FINAL_PATH");
            var sd=new RawSecurityDescriptor(ReadDescriptor(handle),0);
            int workerMask=WorkerMask(path,directory);
            string owner=elevatedAcl ? AdminSid : actor;
            Need(sd.Owner?.Value==owner && (!elevatedAcl || sd.Group?.Value==SystemSid) &&
                (sd.ControlFlags&ControlFlags.DiscretionaryAclProtected)!=0 &&
                sd.DiscretionaryAcl?.Count==(workerMask==0?2:3),"HOLD_ROTATION_DACL");
            bool ownerFound=false, systemFound=false, workerFound=false;
            foreach(GenericAce entry in sd.DiscretionaryAcl)
            {
                var ace=entry as CommonAce;
                Need(ace!=null && !ace.IsCallback && ace.AceFlags==AceFlags.None &&
                    ace.AceQualifier==AceQualifier.AccessAllowed,"HOLD_ROTATION_ACE");
                string sid=ace.SecurityIdentifier.Value;
                if(sid==owner && !ownerFound && ace.AccessMask==0x1f01ff)ownerFound=true;
                else if(sid==SystemSid && !systemFound && ace.AccessMask==0x1f01ff)systemFound=true;
                else if(sid==TestWorker && !workerFound && workerMask!=0 && ace.AccessMask==workerMask)workerFound=true;
                else throw new InvalidOperationException("HOLD_ROTATION_ACE");
            }
            Need(ownerFound && systemFound && (workerMask==0 || workerFound),"HOLD_ROTATION_PRINCIPALS");
            return $"{id.Volume:x16}:{id.High:x16}{id.Low:x16}";
        }

        string Leaf(string name)
        {
            Need(!string.IsNullOrEmpty(name) && name.Length<=200 && name!="." && name!=".." &&
                System.Text.RegularExpressions.Regex.IsMatch(name,@"\A[A-Za-z0-9][A-Za-z0-9.-]*[A-Za-z0-9]\z"),"HOLD_ROTATION_LEAF");
            Need(Own(rootHandle,root,true)==rootIdentity,"HOLD_ROTATION_ROOT_CHANGED");
            return Path.Combine(root,name);
        }

        public bool Present(string name)
        {
            using(var h=OpenPath(Leaf(name)))
            {
                if(!h.IsInvalid)return true;
                Need(Marshal.GetLastWin32Error()==2,"HOLD_ROTATION_PATH_UNKNOWN");
                return false;
            }
        }

        public void Write(string name,byte[] bytes)
        {
            string path=Leaf(name);
            Need(bytes.Length>0 && bytes.Length<=16777216,"HOLD_ROTATION_WRITE_SIZE");
            int mask=WorkerMask(path,false);
            string descriptor=mask==0 ? acl : acl+$"(A;;0x{mask:x8};;;{TestWorker})";
            WithAcl(descriptor,attrs=>
            {
                using(var h=CreateReplacement(path,0xc0020000,0,ref attrs,1,0x80200000,IntPtr.Zero))
                {
                    Win(!h.IsInvalid);
                    string receipt=Own(h,path);
                    using(var f=new FileStream(h,FileAccess.ReadWrite))
                    {
                        f.Write(bytes,0,bytes.Length);
                        f.Flush(true);
                        Need(Hash(f)==Digest(bytes) && Own(h,path)==receipt,"HOLD_ROTATION_WRITE_READBACK");
                    }
                }
            });
        }

        static string Digest(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        static string Hash(Stream stream)
        {
            stream.Position=0;
            return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
        }

        public string ReadHash(string name)
        {
            string path=Leaf(name);
            using(var h=CreateFileW(path,0x120089,1,IntPtr.Zero,3,0x02200000,IntPtr.Zero))
            {
                Win(!h.IsInvalid);
                string receipt=Own(h,path);
                using(var f=new FileStream(h,FileAccess.Read))
                {
                    Need(f.Length>0 && f.Length<=16777216,"HOLD_ROTATION_READ_SIZE");
                    string hash=Hash(f);
                    Need(Own(h,path)==receipt,"HOLD_ROTATION_READ_CHANGED");
                    return hash;
                }
            }
        }

        public byte[] ReadJournal(string name,int limit)
        {
            string path=Leaf(name);
            Need(limit>0 && limit<=8192,"HOLD_ROTATION_JOURNAL_LIMIT");
            using(var h=CreateFileW(path,0x120089,1,IntPtr.Zero,3,0x02200000,IntPtr.Zero))
            {
                Win(!h.IsInvalid);
                string identity=Own(h,path);
                using(var f=new FileStream(h,FileAccess.Read))
                {
                    Need(f.Length>0 && f.Length<=limit,"HOLD_ROTATION_JOURNAL_SIZE");
                    byte[] data=new byte[f.Length];
                    f.ReadExactly(data);
                    Need(Own(h,path)==identity,"HOLD_ROTATION_JOURNAL_CHANGED");
                    return data;
                }
            }
        }

        public void Move(string oldName,string newName,string expected)
        {
            string path=Leaf(oldName), next=Leaf(newName);
            using(var h=CreateFileW(path,0x130089,0,IntPtr.Zero,3,0x02200000,IntPtr.Zero))
            {
                Win(!h.IsInvalid);
                string receipt=Own(h,path);
                using(var f=new FileStream(h,FileAccess.Read))
                {
                    Need(Hash(f)==expected,"HOLD_ROTATION_MOVE_SHA");
                    RenameWithoutReplacement(h,next);
                    Need(Own(h,next)==receipt && Hash(f)==expected,"HOLD_ROTATION_MOVE_READBACK");
                }
            }
        }

        public void Begin(string priorSha,string nextId,byte[] plan,byte[] signature)
        {
            Need(journal==null,"HOLD_ROTATION_ALREADY_STARTED");
            // 이전 head와 다음 ID를 각각 CREATE_NEW로 소비합니다. 부분 실패도 재시도를 막습니다.
            Write("prior-"+priorSha+".claim",Encoding.ASCII.GetBytes(nextId+"\n"));
            journal=nextId+".TrialRotation";
            Write(journal+".plan.json",plan);
            Write(journal+".plan.sig",signature);
        }

        public void Commit(string expected,DateTimeOffset deadline)
        {
            Need(journal!=null && ReadHash(journal+".plan.json")==expected,"HOLD_ROTATION_COMMIT_PLAN");
            byte[] marker=Encoding.ASCII.GetBytes(expected+"\n"+DateTimeOffset.UtcNow.ToString("o",System.Globalization.CultureInfo.InvariantCulture)+"\n");
            Need(DateTimeOffset.UtcNow<deadline,"HOLD_ROTATION_DISK_EXPIRED");
            Write(journal+".commit-staged",marker);
            Need(DateTimeOffset.UtcNow<deadline,"HOLD_ROTATION_DISK_EXPIRED");
            Move(journal+".commit-staged",journal+".commit",Digest(marker));
        }
        public void Dispose()=>rootHandle.Dispose();
    }
}
