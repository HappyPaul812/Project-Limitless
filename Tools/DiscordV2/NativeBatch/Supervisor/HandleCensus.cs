using System.ComponentModel;
using System.Runtime.InteropServices;

// 외부 HANDLE은 기존 권한을 DACL 변경만으로 회수할 수 없으므로 별도 관측합니다.
// 정보 class64의 Windows 내부 ABI/주소 노출은 공개 안정 계약이 아닙니다.
// 버퍼/주소/관측을 신뢰할 수 없으면 빈 결과를 성공으로 간주하지 않고 HOLD합니다.
internal static class HandleCensus
{
    [DllImport("ntdll.dll")] private static extern int NtQuerySystemInformation(int kind,nint buffer,uint length,out uint needed);
    [DllImport("kernel32.dll",SetLastError=true)] private static extern nint CreateToolhelp32Snapshot(uint flags,uint pid);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)] private static extern bool Process32FirstW(nint snapshot,ref ProcessEntry entry);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)] private static extern bool Process32NextW(nint snapshot,ref ProcessEntry entry);
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] internal struct ProcessEntry
    {
        internal uint Size,Usage,Pid; internal nuint Heap; internal uint Module,Threads,Parent;
        internal int Priority; internal uint Flags; [MarshalAs(UnmanagedType.ByValTStr,SizeConst=260)] internal string Name;
    }
    internal static List<HandleEntry> Parse(byte[] data)
    {
        AdmissionPolicy.Require(data.Length>=16,"HANDLE_HEADER");
        ulong count=BitConverter.ToUInt64(data);
        AdmissionPolicy.Require(count>0 && count<=(ulong)(data.Length-16)/40,"HANDLE_COUNT");
        var entries=new List<HandleEntry>((int)count);
        for(int i=0;i<(int)count;i++)
        {
            int offset=16+i*40;
            entries.Add(new(BitConverter.ToUInt64(data,offset),BitConverter.ToUInt64(data,offset+8),BitConverter.ToUInt64(data,offset+16),BitConverter.ToUInt32(data,offset+24)));
        }
        return entries;
    }
    internal static void Check(IReadOnlyDictionary<nint,uint> handles,Action<int,uint>? observeQuery=null,
        Action<uint>? observeOwnAccess=null,Action<nint,string>? observeOwnFailure=null,
        IReadOnlyDictionary<nint,uint>? preventionRequiredAccess=null)
    {
        AdmissionPolicy.Require(nint.Size==8,"HANDLE_ABI_X64_REQUIRED");
        uint size=1024*1024;
        for(int attempt=0;attempt<5;attempt++)
        {
            AdmissionPolicy.Require(size<=32*1024*1024,"HANDLE_BUFFER_LIMIT");
            nint p=Marshal.AllocHGlobal((int)size);
            try
            {
                int status=NtQuerySystemInformation(64,p,size,out uint needed);
                observeQuery?.Invoke(status,needed); // 실제 조회 오류/길이만 기록하며 권한·판정은 바꾸지 않습니다.
                if(status==unchecked((int)0xc0000004)){size=checked(Math.Max(size*2,needed+65536));continue;}
                AdmissionPolicy.Require(status==0 && needed>=16 && needed<=size,"HANDLE_QUERY_UNKNOWN");
                byte[] bytes=new byte[needed];Marshal.Copy(p,bytes,0,bytes.Length);
                var entries=Parse(bytes); ulong self=AdmissionWindows.GetCurrentProcessId();
                var objects=new Dictionary<ulong,uint>();
                foreach(var pair in handles)
                {
                    HandleEntry found;
                    try{found=FindOwned(entries,self,pair.Key,preventionRequiredAccess is not null);}
                    catch(InvalidOperationException error)
                    {
                        observeOwnFailure?.Invoke(pair.Key,error.Message);
                        throw;
                    }
                    observeOwnAccess?.Invoke(found.Access);
                    if(preventionRequiredAccess is not null)
                    {
                        AdmissionPolicy.Require(preventionRequiredAccess.TryGetValue(pair.Key,out uint required) &&
                            (found.Access&required)==required,"PREVENTION_SELF_ACCESS");
                        AdmissionWindows.Check(Native.GetHandleInformation(pair.Key,out uint flags));
                        AdmissionPolicy.Require((flags&1)==0,"PREVENTION_INHERITABLE_HANDLE");
                        // 주소가 없는 기록은 알려지지 않은 상태로 남기며, 알려진 외부 참조는 계속 거부합니다.
                        if(found.Object==0)continue;
                    }
                    objects[found.Object]=objects.GetValueOrDefault(found.Object)|pair.Value;
                }
                // SYSTEM/관리자라는 추측으로 외부 handle을 예외 처리하지 않습니다.
                // Scheduler가 위험 권리 handle을 유지하는 경우도 실제 시험은 HOLD가 됩니다.
                if(objects.Count!=0 || preventionRequiredAccess is null)AdmissionPolicy.ForeignHandles(entries,objects,self);
                return;
            }
            finally{Marshal.FreeHGlobal(p);}
        }
        throw new InvalidOperationException("HANDLE_CENSUS_UNSTABLE");
    }

    internal static HandleEntry FindOwned(IReadOnlyList<HandleEntry> entries,ulong self,nint handle,bool allowUnknownAddress=false)
    {
        var found=entries.Where(e=>e.Pid==self && e.Handle==(ulong)(nuint)handle).ToArray();
        AdmissionPolicy.Require(found.Length>0,"HANDLE_OWN_RECORD_MISSING");
        AdmissionPolicy.Require(found.Length==1,"HANDLE_OWN_RECORD_DUPLICATE");
        AdmissionPolicy.Require(found[0].Object!=0 || allowUnknownAddress,"HANDLE_OWN_OBJECT_ZERO");
        return found[0];
    }

    internal static void Exclusive(uint? child,Action<uint,string,string,int>? observe=null)
    {
        // AppContainer 목록은 필터링될 수 있으므로 전체 독점 증거로 사용하지 않습니다.
        Native.Check(Native.OpenProcessToken(Native.GetCurrentProcess(),8,out nint callerToken));
        try{AdmissionPolicy.Require(Native.Info<int>(callerToken,29)==0,"PROCESS_CENSUS_APPCONTAINER_VIEW_UNKNOWN");}
        finally{Native.CloseHandle(callerToken);}
        nint snapshot=CreateToolhelp32Snapshot(2,0); AdmissionWindows.Check(snapshot!=new nint(-1));
        try
        {
            var entry=new ProcessEntry { Size=(uint)Marshal.SizeOf<ProcessEntry>(),Name="" };
            AdmissionWindows.Check(Process32FirstW(snapshot,ref entry));
            bool seenSelf=false,seenChild=child is null,unknown=false; uint self=AdmissionWindows.GetCurrentProcessId();
            do
            {
                if(entry.Pid==self){seenSelf=true;continue;}
                if(entry.Pid==child){seenChild=true;continue;}
                if(entry.Pid==0)continue; // Idle은 사용자 process가 아닙니다.
                nint process=AdmissionWindows.OpenProcess(0x1000,false,entry.Pid);
                if(process==0)
                {
                    int error=Marshal.GetLastWin32Error();observe?.Invoke(entry.Pid,entry.Name,"PROCESS_OPEN_UNKNOWN",error);
                    if(observe is null)throw new Win32Exception(error,"PROCESS_CENSUS_UNKNOWN");
                    unknown=true;continue;
                }
                try
                {
                    if(!Native.OpenProcessToken(process,8,out nint token))
                    {
                        int error=Marshal.GetLastWin32Error();observe?.Invoke(entry.Pid,entry.Name,"TOKEN_OPEN_UNKNOWN",error);
                        if(observe is null)throw new Win32Exception(error,"PROCESS_TOKEN_CENSUS_UNKNOWN");
                        unknown=true;continue;
                    }
                    try
                    {
                        using var identity=new System.Security.Principal.WindowsIdentity(token);
                        observe?.Invoke(entry.Pid,entry.Name,identity.User is null?"SID_UNKNOWN":identity.User.Value==Native.Worker?"TARGET_SID_FOUND":"OTHER_SID_CONFIRMED",0);
                        AdmissionPolicy.Require(identity.User is not null && identity.User.Value!=Native.Worker,"EXTRA_WORKER_PROCESS");
                    }
                    finally{Native.CloseHandle(token);}
                }
                finally{Native.CloseHandle(process);}
            }while(Process32NextW(snapshot,ref entry));
            AdmissionPolicy.Require(Marshal.GetLastWin32Error()==18 && seenSelf && seenChild,"PROCESS_CENSUS_INCOMPLETE");
            // 진단에서 후속 항목을 관측해도 미확인이 한 건이라도 남으면 전체 판정은 HOLD입니다.
            AdmissionPolicy.Require(!unknown,"PROCESS_CENSUS_OBSERVATIONS_UNKNOWN");
        }
        finally{Native.CloseHandle(snapshot);}
    }
}
