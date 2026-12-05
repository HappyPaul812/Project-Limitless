using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;

internal static class TaskPolicy
{
    internal const string Sddl="O:BAG:SYD:P(A;;FA;;;SY)(A;;FA;;;BA)";
    private static readonly XNamespace Ns="http://schemas.microsoft.com/windows/2004/02/mit/task";
    internal static string Arguments(string contractSha,AdmissionBinding b) => "--supervise --contract \""+Path.Combine(b.CodeRoot,"TrialContract.json")+"\" --contract-sha "+contractSha;
    internal static string Xml(TrialContract c,string sha,AdmissionBinding b)
    {
        var task=new XElement(Ns+"Task",new XAttribute("version","1.4"),
            new XElement(Ns+"RegistrationInfo",new XElement(Ns+"Description","FAKE_ONLY / "+c.TrialId)),new XElement(Ns+"Triggers"),
            new XElement(Ns+"Principals",new XElement(Ns+"Principal",new XAttribute("id","ProbeWorker"),new XElement(Ns+"UserId",b.WorkerSid),new XElement(Ns+"LogonType","Password"),new XElement(Ns+"RunLevel","LeastPrivilege"))),
            new XElement(Ns+"Settings",new XElement(Ns+"MultipleInstancesPolicy","IgnoreNew"),new XElement(Ns+"DisallowStartIfOnBatteries",false),new XElement(Ns+"StopIfGoingOnBatteries",false),new XElement(Ns+"AllowHardTerminate",true),new XElement(Ns+"StartWhenAvailable",false),new XElement(Ns+"RunOnlyIfNetworkAvailable",false),new XElement(Ns+"AllowStartOnDemand",true),new XElement(Ns+"Enabled",false),new XElement(Ns+"Hidden",true),new XElement(Ns+"RunOnlyIfIdle",false),new XElement(Ns+"WakeToRun",false),new XElement(Ns+"ExecutionTimeLimit","PT90S"),new XElement(Ns+"Priority",7)),
            new XElement(Ns+"Actions",new XAttribute("Context","ProbeWorker"),new XElement(Ns+"Exec",new XElement(Ns+"Command",Path.Combine(b.CodeRoot,"Supervisor.exe")),new XElement(Ns+"Arguments",Arguments(sha,b)),new XElement(Ns+"WorkingDirectory",b.CodeRoot))));
        return task.ToString(SaveOptions.DisableFormatting);
    }
    private static bool IsNinetySecondLimit(string value)
    {
        // Windows Scheduler가 PT90S를 PT1M30S로 반환할 수 있습니다.
        if(!value.StartsWith("PT",StringComparison.Ordinal))return false;
        try{return XmlConvert.ToTimeSpan(value)==TimeSpan.FromSeconds(90);}
        catch(FormatException){return false;}
        catch(OverflowException){return false;}
    }
    private static XDocument ReadTaskXml(string xml)
    {
        using var input=XmlReader.Create(new StringReader(xml),
            new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=65536});
        return XDocument.Load(input);
    }

    internal sealed record EnabledAnchor(int Index,XName? Previous,XName? Next,string? Before,string? After);

    internal static EnabledAnchor ReadDisabledEnabledAnchor(TaskObservation task)
    {
        var settings=ReadTaskXml(task.Xml).Root?.Element(Ns+"Settings");
        var enabled=settings?.Element(Ns+"Enabled");
        AdmissionPolicy.Require(!task.Enabled && enabled?.Value=="false","TASK_DISABLED_ENABLED_ANCHOR");
        return new(enabled!.ElementsBeforeSelf().Count(),enabled.ElementsBeforeSelf().LastOrDefault()?.Name,
            enabled.ElementsAfterSelf().FirstOrDefault()?.Name,Indent(enabled.PreviousNode),Indent(enabled.NextNode));
    }

    private static string? Indent(XNode? node) =>
        node is XText text && node is not XCData && text.Value.All(c=>c is ' ' or '\t' or '\r' or '\n') ? text.Value : null;

    internal static int ReadDisabledEnabledIndex(TaskObservation task)
    {
        var settings=ReadTaskXml(task.Xml).Root?.Element(Ns+"Settings");
        var fields=settings?.Elements().ToArray() ?? [];
        int index=Array.FindIndex(fields,element=>element.Name==Ns+"Enabled" && element.Value=="false");
        AdmissionPolicy.Require(!task.Enabled && index>=0,"TASK_DISABLED_ENABLED_ANCHOR");
        return index;
    }

    internal static string ValidateRecovered(TaskObservation task,TrialContract c,string taskArgumentSha,AdmissionBinding b,
        bool safetyDisable=false,string? priorTrialId=null,int? disabledEnabledIndex=null,EnabledAnchor? enabledAnchor=null)
    {
        // 서명 시 별도 COM 읽기에서 확인한 Windows 생략 형태를 복원합니다.
        // 복원 결과 전체는 서명된 fingerprint와 시작 전 및 직전에 일치해야 합니다.
        var doc=ReadTaskXml(task.Xml);
        var principal=doc.Root?.Element(Ns+"Principals")?.Element(Ns+"Principal");
        if(principal is not null && principal.Element(Ns+"RunLevel") is null)
            principal.Add(new XElement(Ns+"RunLevel","LeastPrivilege"));
        var settings=doc.Root?.Element(Ns+"Settings");
        if(settings is not null)
        {
            // Windows omits the default Enabled=true. Restore only that omission at the position
            // captured from a disabled readback that already matched the signed fingerprint.
            if(task.Enabled && (enabledAnchor?.Index ?? disabledEnabledIndex) is int index && settings.Element(Ns+"Enabled") is null)
            {
                var fields=settings.Elements().ToArray();
                AdmissionPolicy.Require(index>=0 && index<=fields.Length,"TASK_ENABLED_ANCHOR_OUT_OF_RANGE");
                XElement? enabled=new XElement(Ns+"Enabled","true");
                if(enabledAnchor is not null)
                {
                    var previous=index==0 ? null : fields[index-1];
                    var next=index==fields.Length ? null : fields[index];
                    AdmissionPolicy.Require(previous?.Name==enabledAnchor.Previous && next?.Name==enabledAnchor.Next,
                        "TASK_ENABLED_ANCHOR_NEIGHBORS");
                    if(enabledAnchor.Before is string before && enabledAnchor.After is string after)
                    {
                        var gap=next?.PreviousNode;
                        string? indent=Indent(gap);
                        AdmissionPolicy.Require(indent==before || indent==after || indent==before+after,
                            "TASK_ENABLED_ANCHOR_INDENT");
                        gap!.ReplaceWith(new XText(before),enabled,new XText(after));
                        enabled=null;
                    }
                }
                if(enabled is not null)
                {
                    if(index==fields.Length) settings.Add(enabled);
                    else fields[index].AddBeforeSelf(enabled);
                }
            }
            foreach(var (name,value) in new (string,string)[]{
                ("AllowHardTerminate","true"),("StartWhenAvailable","false"),("RunOnlyIfNetworkAvailable","false"),
                ("AllowStartOnDemand","true"),("RunOnlyIfIdle","false"),("WakeToRun","false"),("Priority","7")})
                if(settings.Element(Ns+name) is null)settings.Add(new XElement(Ns+name,value));
        }
        return Validate(task with{Xml=doc.ToString(SaveOptions.DisableFormatting)},c,taskArgumentSha,b,recovery:true,safetyDisable:safetyDisable,taskTrialId:priorTrialId);
    }
    internal static string Validate(TaskObservation task,TrialContract c,string sha,AdmissionBinding b,bool recovery=false,bool safetyDisable=false,string? taskTrialId=null)
    {
        // 비활성화 권한은 등록 지문으로 확인합니다. 전환 중인 상태/인스턴스 조회값은 시작과 복귀 확인에서 검사합니다.
        if (!safetyDisable)
        {
            AdmissionPolicy.Require(task.Instances.Length<=1 && task.Instances.All(id=>id!=Guid.Empty),"TASK_INSTANCE_LIMIT");
            AdmissionPolicy.Require(task.Instances.Length==0?task.State==(task.Enabled?3:1):task.State is 2 or 4,"TASK_STATE_OR_INSTANCE_UNKNOWN");
        }
        var settings=new XmlReaderSettings {DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=65536};
        using var reader=XmlReader.Create(new StringReader(task.Xml),settings);
        var root=XDocument.Load(reader).Root ?? throw new InvalidOperationException("TASK_XML_EMPTY");
        AdmissionPolicy.Require(root.Name==Ns+"Task" && (string?)root.Attribute("version")=="1.4","TASK_XML_NAMESPACE_OR_VERSION");
        foreach(var e in root.Elements()) AdmissionPolicy.Require(e.Name.Namespace==Ns && e.Name.LocalName is "RegistrationInfo" or "Triggers" or "Principals" or "Settings" or "Actions","TASK_XML_EXTRA");
        XElement One(XContainer parent,string name)
        {var values=parent.Elements(Ns+name).ToArray();AdmissionPolicy.Require(values.Length==1,"TASK_XML_CARDINALITY");return values[0];}
        var triggers=One(root,"Triggers");AdmissionPolicy.Require(!triggers.Elements().Any(),"TASK_TRIGGERS");
        var principals=One(root,"Principals");var principal=One(principals,"Principal");
        AdmissionPolicy.Require(principals.Elements().Count()==1 && (string?)principal.Attribute("id")=="ProbeWorker","TASK_PRINCIPAL");
        AdmissionPolicy.Require(principal.Elements().Count()==3 && One(principal,"UserId").Value==b.WorkerSid && One(principal,"LogonType").Value=="Password" && One(principal,"RunLevel").Value=="LeastPrivilege","TASK_LOGON");
        var actions=One(root,"Actions");var exec=One(actions,"Exec");
        AdmissionPolicy.Require(actions.Elements().Count()==1 && (string?)actions.Attribute("Context")=="ProbeWorker" && exec.Elements().Count()==3,"TASK_ACTION_COUNT");
        AdmissionPolicy.Require(One(exec,"Command").Value==Path.Combine(b.CodeRoot,"Supervisor.exe") && One(exec,"Arguments").Value==Arguments(sha,b) && One(exec,"WorkingDirectory").Value==b.CodeRoot,"TASK_ACTION_BINDING");
        var observed=One(root,"Settings");var expected=XElement.Parse(Xml(c,sha,b)).Element(Ns+"Settings")!;
        foreach(var e in expected.Elements())
        {
            string value=One(observed,e.Name.LocalName).Value;
            bool matches=e.Name.LocalName switch
            {
                "Enabled"=>safetyDisable ? value is "true" or "false" : value==(task.Enabled?"true":"false"),
                "ExecutionTimeLimit"=>IsNinetySecondLimit(value),
                _=>value==e.Value
            };
            AdmissionPolicy.Require(matches,"TASK_SETTING");
        }
        // Scheduler의 추가 기본값도 모르는 설정이면 거부합니다. 등록 후 readback 불명은 삭제/재등록하지 않습니다.
        foreach(var e in observed.Elements())
        {
            if(expected.Element(e.Name) is not null)continue;
            bool knownExtra=e.Name.Namespace==Ns && !e.HasAttributes && observed.Elements(e.Name).Count()==1 &&
                (e.Name.LocalName switch
                {
                    "UseUnifiedSchedulingEngine"=>!e.HasElements && e.Value=="true",
                    "IdleSettings"=>e.Elements().Count()==2 &&
                        e.Elements(Ns+"StopOnIdleEnd").Count()==1 && e.Elements(Ns+"RestartOnIdle").Count()==1 &&
                        e.Elements().All(child=>!child.HasAttributes && !child.HasElements) &&
                        e.Element(Ns+"StopOnIdleEnd")?.Value=="true" && e.Element(Ns+"RestartOnIdle")?.Value=="false",
                    _=>false
                });
            AdmissionPolicy.Require(recovery && knownExtra,"TASK_SETTING_EXTRA_HOLD");
        }
        var sd=new RawSecurityDescriptor(task.Sddl);
        AdmissionPolicy.Require(AdmissionPolicy.TrustedOwner(sd.Owner?.Value??"") && (sd.ControlFlags&ControlFlags.DiscretionaryAclProtected)!=0 && sd.DiscretionaryAcl is not null,"TASK_SECURITY");
        var trustees=new HashSet<string>();
        foreach(GenericAce e in sd.DiscretionaryAcl!)
        {
            AdmissionPolicy.Require(e is CommonAce {IsCallback:false,AceQualifier:AceQualifier.AccessAllowed,AceFlags:AceFlags.None} a && AdmissionPolicy.TrustedOwner(a.SecurityIdentifier.Value),"TASK_NONADMIN_ACE");
            var ace=(CommonAce)e;AdmissionPolicy.Require(trustees.Add(ace.SecurityIdentifier.Value) && unchecked((uint)ace.AccessMask) is 0x1f01ff or 0x10000000,"TASK_ADMIN_RIGHTS");
        }
        AdmissionPolicy.Require(sd.DiscretionaryAcl!.Count==2,"TASK_SECURITY_COUNT");
        var registered=One(root,"RegistrationInfo");AdmissionPolicy.Require(One(registered,"Description").Value=="FAKE_ONLY / "+(taskTrialId ?? c.TrialId),"TASK_TRIAL_ID");
        // Enable/Disable만 예외로 하는 fingerprint입니다. 다른 모든 XML/보안 변경은 실패합니다.
        One(observed,"Enabled").Value="false";
        string canonical=root.ToString(SaveOptions.DisableFormatting)+"\n"+sd.GetSddlForm(AccessControlSections.Owner|AccessControlSections.Access);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical))).ToLowerInvariant();
    }
}
