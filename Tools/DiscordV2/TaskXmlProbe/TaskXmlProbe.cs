using System.Runtime.InteropServices;
using System.Xml.Linq;

public static class TaskXmlProbe
{
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int StringGetter(nint self,out nint value);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int NumberGetter(nint self,out int value);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int EnabledGetter(nint self,out short value);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int FlagGetter(nint self,int flags,out nint value);
    private static T Slot<T>(nint self,int index) where T:Delegate
        => Marshal.GetDelegateForFunctionPointer<T>(Marshal.ReadIntPtr(Marshal.ReadIntPtr(self),index*IntPtr.Size));

    public sealed class Snapshot
    {
        public int QueryInterface,XmlResult,EnabledResult,StateResult,SddlResult,InstancesResult,CountResult;
        public string Xml="",Sddl="";
        public bool Enabled;
        public int State,InstanceCount;
    }

    // 운영 Supervisor와 동일한 IRegisteredTask 슬롯을 읽되 변경·Run 슬롯은 노출하지 않습니다.
    public static Snapshot Read(object task)
    {
        var result=new Snapshot();
        var iid=new Guid("9c86f320-dee3-4dd1-b972-a303f26b061e");
        nint unknown=Marshal.GetIUnknownForObject(task), registered=0, collection=0, xml=0,sddl=0;
        try
        {
            result.QueryInterface=Marshal.QueryInterface(unknown,in iid,out registered);
            if(result.QueryInterface<0 || registered==0)Marshal.ThrowExceptionForHR(result.QueryInterface<0?result.QueryInterface:unchecked((int)0x80004003));
            result.XmlResult=Slot<StringGetter>(registered,20)(registered,out xml);
            result.EnabledResult=Slot<EnabledGetter>(registered,10)(registered,out short enabled);
            result.StateResult=Slot<NumberGetter>(registered,9)(registered,out result.State);
            result.SddlResult=Slot<FlagGetter>(registered,21)(registered,5,out sddl);
            result.InstancesResult=Slot<FlagGetter>(registered,14)(registered,0,out collection);
            result.CountResult=collection==0?unchecked((int)0x80004003):Slot<NumberGetter>(collection,7)(collection,out result.InstanceCount);
            result.Enabled=enabled!=0;
            if(xml!=0)result.Xml=Marshal.PtrToStringBSTR(xml);
            if(sddl!=0)result.Sddl=Marshal.PtrToStringBSTR(sddl);
            return result;
        }
        finally
        {
            if(xml!=0)Marshal.FreeBSTR(xml);
            if(sddl!=0)Marshal.FreeBSTR(sddl);
            if(collection!=0)Marshal.Release(collection);
            if(registered!=0)Marshal.Release(registered);
            Marshal.Release(unknown);
        }
    }

    public static string ProjectedFingerprint(Snapshot snapshot,bool safetyDisable)
    {
        XNamespace ns="http://schemas.microsoft.com/windows/2004/02/mit/task";
        var trial=new TrialContract{TrialId=new string('1',32)};
        var binding=new AdmissionBinding("S-1-5-21-1-2-3-4",@"\Isolated",@"X:\Code",@"X:\Evidence");
        string sha=new('a',64);
        var fixture=XElement.Parse(TaskPolicy.Xml(trial,sha,binding));
        var settings=new XElement(XElement.Parse(snapshot.Xml).Element(ns+"Settings")!);
        // 실제 시험 Task의 수동 실행은 금지합니다. 정책 비교 입력에만 허용된 합성 값을 넣습니다.
        var demand=settings.Element(ns+"AllowStartOnDemand");
        if(demand!=null)demand.Value="true";
        fixture.Element(ns+"Settings")!.ReplaceWith(settings);
        try
        {
            return TaskPolicy.ValidateRecovered(new(fixture.ToString(SaveOptions.DisableFormatting),snapshot.Sddl,
                snapshot.Enabled,[],snapshot.State),trial,sha,binding,safetyDisable);
        }
        catch(InvalidOperationException error){return $"{error.Message}:0x{unchecked((uint)error.HResult):X8}";}
    }
}
