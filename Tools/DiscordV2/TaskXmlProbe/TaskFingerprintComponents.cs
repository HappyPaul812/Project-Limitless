using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;

public static class TaskFingerprintComponents
{
    private static readonly XNamespace Ns="http://schemas.microsoft.com/windows/2004/02/mit/task";

    public sealed record Result(string Scenario,string ProductFingerprint,string XmlSha256,string SddlSha256,
        bool MatchesSigned,string[] SettingOrder,Dictionary<string,string> Sections);

    private static string Hash(string value)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();

    private static Result Measure(string scenario,TaskObservation snapshot,TrialContract prior,AdmissionBinding binding,
        string taskSha,string signed,int? anchor)
    {
        string actual=TaskPolicy.ValidateRecovered(snapshot,prior,taskSha,binding,priorTrialId:prior.TrialId,disabledEnabledIndex:anchor);
        // Report the policy inputs independently, and require byte-for-byte agreement with the product digest.
        var root=XElement.Parse(snapshot.Xml);
        var principal=root.Element(Ns+"Principals")!.Element(Ns+"Principal")!;
        if(principal.Element(Ns+"RunLevel") is null)principal.Add(new XElement(Ns+"RunLevel","LeastPrivilege"));
        var settings=root.Element(Ns+"Settings")!;
        if(snapshot.Enabled && settings.Element(Ns+"Enabled") is null && anchor is int index)
        {
            var fields=settings.Elements().ToArray();
            var enabled=new XElement(Ns+"Enabled","true");
            if(index==fields.Length) settings.Add(enabled);
            else fields[index].AddBeforeSelf(enabled);
        }
        foreach(var (name,value) in new (string,string)[]{
            ("AllowHardTerminate","true"),("StartWhenAvailable","false"),("RunOnlyIfNetworkAvailable","false"),
            ("AllowStartOnDemand","true"),("RunOnlyIfIdle","false"),("WakeToRun","false"),("Priority","7")})
            if(settings.Element(Ns+name) is null)settings.Add(new XElement(Ns+name,value));
        settings.Element(Ns+"Enabled")!.Value="false";
        string xml=root.ToString(SaveOptions.DisableFormatting);
        string sddl=new RawSecurityDescriptor(snapshot.Sddl).GetSddlForm(AccessControlSections.Owner|AccessControlSections.Access);
        if(Hash(xml+"\n"+sddl)!=actual)throw new InvalidOperationException("DIAGNOSTIC_CANONICAL_DIVERGED");
        return new(scenario,actual,Hash(xml),Hash(sddl),actual==signed,
            settings.Elements().Select(e=>e.Name.LocalName).ToArray(),
            root.Elements().ToDictionary(e=>e.Name.LocalName,e=>Hash(e.ToString(SaveOptions.DisableFormatting))));
    }

    public static Result[] FromDisabled(TaskXmlProbe.Snapshot disabled,string priorId,string priorSha,
        string workerSid,string taskPath,string codeRoot,string evidenceRoot,string signed)
    {
        if(disabled.Enabled || disabled.State!=1 || disabled.InstanceCount!=0)
            throw new InvalidOperationException("DIAGNOSTIC_BASELINE_NOT_DISABLED");
        var binding=new AdmissionBinding(workerSid,taskPath,codeRoot,evidenceRoot);
        var prior=new TrialContract{TrialId=priorId};
        var baseline=new TaskObservation(disabled.Xml,disabled.Sddl,false,[],disabled.State);
        var before=Measure("DISABLED_OBSERVED",baseline,prior,binding,priorSha,signed,null);
        if(!before.MatchesSigned)throw new InvalidOperationException("DIAGNOSTIC_BASELINE_SIGNATURE_MISMATCH");
        int index=TaskPolicy.ReadDisabledEnabledIndex(baseline);
        var root=XElement.Parse(disabled.Xml);
        var settings=root.Element(Ns+"Settings")!;
        settings.Element(Ns+"Enabled")!.Remove();
        var active=baseline with {Xml=root.ToString(SaveOptions.DisableFormatting),Enabled=true,State=3};
        var omission=Measure("SYNTHETIC_ENABLED_OMISSION",active,prior,binding,priorSha,signed,index);

        // These separate probes alter only representation. They must still fail the signed-digest comparison.
        var first=settings.Elements().First();
        first.Remove();
        settings.Add(first);
        var reorder=Measure("SYNTHETIC_SETTINGS_ORDER",active with{Xml=root.ToString(SaveOptions.DisableFormatting)},
            prior,binding,priorSha,signed,index);
        var sd=new RawSecurityDescriptor(disabled.Sddl);
        var dacl=sd.DiscretionaryAcl!;
        var ace=dacl[0];
        dacl.RemoveAce(0);
        dacl.InsertAce(1,ace);
        string reversed=sd.GetSddlForm(AccessControlSections.Owner|AccessControlSections.Access);
        var acl=Measure("SYNTHETIC_ALLOW_ACE_ORDER",active with{Sddl=reversed},prior,binding,priorSha,signed,index);
        return [before,omission,reorder,acl];
    }

    public static Result[] SelfTest()
    {
        string id=new('1',32), sha=new('a',64);
        var prior=new TrialContract{TrialId=id};
        var binding=new AdmissionBinding("S-1-5-21-1-2-3-4",@"\Test",@"X:\Code",@"X:\Evidence");
        string xml=TaskPolicy.Xml(prior,sha,binding);
        var snapshot=new TaskXmlProbe.Snapshot{Xml=xml,Sddl=TaskPolicy.Sddl,State=1};
        var baseline=new TaskObservation(xml,snapshot.Sddl,false,[],1);
        string signed=TaskPolicy.ValidateRecovered(baseline,prior,sha,binding);
        var results=FromDisabled(snapshot,id,sha,binding.WorkerSid,binding.TaskPath,binding.CodeRoot,binding.EvidenceRoot,signed);
        if(!results[1].MatchesSigned || results[2].MatchesSigned || results[3].MatchesSigned ||
            results[1].XmlSha256!=results[0].XmlSha256 || results[1].SddlSha256!=results[0].SddlSha256 ||
            results[2].XmlSha256==results[0].XmlSha256 || results[2].SddlSha256!=results[0].SddlSha256 ||
            results[3].XmlSha256!=results[0].XmlSha256 || results[3].SddlSha256==results[0].SddlSha256)
            throw new InvalidOperationException("DIAGNOSTIC_COMPONENT_ASSERT");
        return results;
    }
}
