using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;

public static class TaskFingerprintComponents
{
    private static readonly XNamespace Ns="http://schemas.microsoft.com/windows/2004/02/mit/task";

    public sealed record Result(string Scenario,string ProductFingerprint,string XmlSha256,string SddlSha256,
        bool MatchesSigned,string[] SettingOrder,Dictionary<string,string> Sections,
        int RootIndentNodes, string RootIndentNeutralXmlSha256);

    private static string Hash(string value)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();

    private static XElement ReadWithProductParser(string xml)
    {
        using var input=XmlReader.Create(new StringReader(xml),
            new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=65536});
        return XDocument.Load(input).Root ?? throw new InvalidOperationException("DIAGNOSTIC_XML_ROOT");
    }

    private static bool IsRootIndent(XNode node)
        => node.GetType()==typeof(XText) && ((XText)node).Value.All(c=>c is ' ' or '\t' or '\r' or '\n');

    [ThreadStatic]
    private static string? capturedCanonical;

    // The diagnostic compile adds this observer at the production hash boundary, without changing its return value.
    internal static void CaptureCanonical(string canonical) => capturedCanonical=canonical;

    private static Result Measure(string scenario,TaskObservation snapshot,TrialContract prior,AdmissionBinding binding,
        string taskSha,string signed,int? anchor)
    {
        capturedCanonical=null;
        string actual=TaskPolicy.ValidateRecovered(snapshot,prior,taskSha,binding,priorTrialId:prior.TrialId,disabledEnabledIndex:anchor);
        string canonical=capturedCanonical ?? throw new InvalidOperationException("DIAGNOSTIC_CAPTURE_MISSING");
        capturedCanonical=null;
        int separator=canonical.LastIndexOf('\n');
        if(separator<0 || Hash(canonical)!=actual)throw new InvalidOperationException("DIAGNOSTIC_CAPTURE_INVALID");
        string xml=canonical[..separator], sddl=canonical[(separator+1)..];
        var root=ReadWithProductParser(xml);
        var settings=root.Element(Ns+"Settings")!;
        var indent=root.Nodes().Where(IsRootIndent).ToArray();
        foreach(var node in indent)node.Remove();
        return new(scenario,actual,Hash(xml),Hash(sddl),actual==signed,
            settings.Elements().Select(e=>e.Name.LocalName).ToArray(),
            root.Elements().ToDictionary(e=>e.Name.LocalName,e=>Hash(e.ToString(SaveOptions.DisableFormatting))),
            indent.Length,Hash(root.ToString(SaveOptions.DisableFormatting)));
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
        var preserving=ReadWithProductParser(disabled.Xml);
        preserving.Element(Ns+"Settings")!.Element(Ns+"Enabled")!.Remove();
        var preservedFormat=Measure("SYNTHETIC_ENABLED_OMISSION_PRODUCT_PARSER",
            active with{Xml=preserving.ToString(SaveOptions.DisableFormatting)},prior,binding,priorSha,signed,index);
        return [before,omission,reorder,acl,preservedFormat];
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
        var indented=XElement.Parse(xml);
        foreach(var section in indented.Elements().ToArray())
            section.AddBeforeSelf(new XText("\n  "));
        indented.Add(new XText("\n"));
        string withIndent=indented.ToString(SaveOptions.DisableFormatting);
        var indentedSnapshot=new TaskXmlProbe.Snapshot{Xml=withIndent,Sddl=TaskPolicy.Sddl,State=1};
        string signedIndented=TaskPolicy.ValidateRecovered(baseline with{Xml=withIndent},prior,sha,binding);
        var compare=FromDisabled(indentedSnapshot,id,sha,binding.WorkerSid,binding.TaskPath,binding.CodeRoot,binding.EvidenceRoot,signedIndented);
        var observed=compare[0];
        var dropped=compare[1];
        var retained=compare[4];
        if(observed.RootIndentNodes==0 || dropped.RootIndentNodes!=0 || dropped.MatchesSigned ||
            dropped.RootIndentNeutralXmlSha256!=observed.RootIndentNeutralXmlSha256 ||
            !dropped.Sections.SequenceEqual(observed.Sections) || dropped.SddlSha256!=observed.SddlSha256 ||
            !retained.MatchesSigned || retained.XmlSha256!=observed.XmlSha256)
            throw new InvalidOperationException("DIAGNOSTIC_ROOT_INDENT_ASSERT");
        return compare;
    }
}
