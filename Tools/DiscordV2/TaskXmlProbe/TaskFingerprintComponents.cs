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

    private static TaskObservation RestoreEnabledIndent(TaskObservation trustedDisabled,TaskObservation active)
    {
        if(trustedDisabled.Enabled || !active.Enabled)throw new InvalidOperationException("DIAGNOSTIC_INDENT_STATE");
        var oldSettings=ReadWithProductParser(trustedDisabled.Xml).Element(Ns+"Settings")!;
        var original=oldSettings.Element(Ns+"Enabled")!;
        var root=ReadWithProductParser(active.Xml);
        var live=root.Element(Ns+"Settings")!;
        int index=TaskPolicy.ReadDisabledEnabledIndex(trustedDisabled);
        var elements=live.Elements().ToArray();
        if(live.Element(Ns+"Enabled") is not null || index<=0 || index>=elements.Length ||
            original.ElementsBeforeSelf().Last().Name!=elements[index-1].Name ||
            original.ElementsAfterSelf().First().Name!=elements[index].Name)
            throw new InvalidOperationException("DIAGNOSTIC_INDENT_ANCHOR");
        var next=elements[index];
        if(original.PreviousNode is not XText before || !IsRootIndent(before) ||
            original.NextNode is not XText after || !IsRootIndent(after) ||
            next.PreviousNode is not XText gap || !IsRootIndent(gap) ||
            (gap.Value!=before.Value && gap.Value!=after.Value && gap.Value!=before.Value+after.Value))
            throw new InvalidOperationException("DIAGNOSTIC_INDENT_GAP");
        gap.ReplaceWith(new XText(before.Value),new XElement(Ns+"Enabled","true"),new XText(after.Value));
        return active with {Xml=root.ToString(SaveOptions.DisableFormatting)};
    }

    public sealed record Gap(string Kind,int Length,string? Whitespace);
    public sealed record MeasuredSettings(Result Before,Result EnabledCurrent,Result? EnabledIndentRestored,Result After,
        Gap BeforeEnabled,Gap AfterEnabled,Gap ActiveNeighborGap,string RawSddlBefore,string RawSddlEnabled,
        string RawSddlAfter,string? RestoreRejection);

    private static Gap DescribeGap(XNode? node)
    {
        if(node is null)return new("None",0,null);
        if(node is XText text && IsRootIndent(node))return new("Whitespace",text.Value.Length,text.Value);
        return new(node.NodeType.ToString(),0,null);
    }

    private static TaskObservation ProjectSettings(TaskXmlProbe.Snapshot source,TrialContract prior,AdmissionBinding binding,string sha)
    {
        if(source.InstanceCount!=0)throw new InvalidOperationException("DIAGNOSTIC_NOT_IDLE");
        var root=ReadWithProductParser(source.Xml);
        var fixture=XElement.Parse(TaskPolicy.Xml(prior,sha,binding));
        var settings=new XElement(root.Element(Ns+"Settings")!);
        fixture.Element(Ns+"Settings")!.ReplaceWith(settings);
        var demand=settings.Element(Ns+"AllowStartOnDemand");
        if(demand!=null)demand.Value="true"; // The actual isolated Task forbids demand start.
        return new(fixture.ToString(SaveOptions.DisableFormatting),TaskPolicy.Sddl,source.Enabled,[],source.State);
    }

    public static MeasuredSettings CompareMeasuredSettings(TaskXmlProbe.Snapshot before,TaskXmlProbe.Snapshot active,TaskXmlProbe.Snapshot after)
    {
        if(before.Enabled || !active.Enabled || after.Enabled || before.State!=1 || active.State!=3 || after.State!=1)
            throw new InvalidOperationException("DIAGNOSTIC_MEASURED_PHASES");
        string sha=new('a',64);
        var prior=new TrialContract{TrialId=new string('1',32)};
        var binding=new AdmissionBinding("S-1-5-21-1-2-3-4",@"\Isolated",@"X:\Code",@"X:\Evidence");
        var disabled=ProjectSettings(before,prior,binding,sha);
        var enabled=ProjectSettings(active,prior,binding,sha);
        var restored=ProjectSettings(after,prior,binding,sha);
        string fingerprint=TaskPolicy.ValidateRecovered(disabled,prior,sha,binding);
        int anchor=TaskPolicy.ReadDisabledEnabledIndex(disabled);
        var original=ReadWithProductParser(disabled.Xml).Element(Ns+"Settings")!.Element(Ns+"Enabled")!;
        var live=ReadWithProductParser(enabled.Xml).Element(Ns+"Settings")!;
        if(live.Element(Ns+"Enabled") is not null)throw new InvalidOperationException("DIAGNOSTIC_ENABLED_NOT_OMITTED");
        var knownNext=live.Elements().ElementAt(anchor);
        var beforeResult=Measure("MEASURED_DISABLED_BEFORE",disabled,prior,binding,sha,fingerprint,null);
        var activeResult=Measure("MEASURED_ENABLED_CURRENT",enabled,prior,binding,sha,fingerprint,anchor);
        var afterResult=Measure("MEASURED_DISABLED_AFTER",restored,prior,binding,sha,fingerprint,null);
        Result? indentResult=null;
        string? rejected=null;
        try
        {
            indentResult=Measure("MEASURED_ENABLED_INDENT_RESTORED",RestoreEnabledIndent(disabled,enabled),
                prior,binding,sha,fingerprint,anchor);
        }
        catch(InvalidOperationException error){rejected=error.Message;}
        return new(beforeResult,activeResult,indentResult,afterResult,
            DescribeGap(original.PreviousNode),DescribeGap(original.NextNode),DescribeGap(knownNext.PreviousNode),
            Hash(before.Sddl),Hash(active.Sddl),Hash(after.Sddl),rejected);
    }

    public static MeasuredSettings MeasuredSettingsSelfTest()
    {
        string sha=new('a',64);
        var prior=new TrialContract{TrialId=new string('1',32)};
        var binding=new AdmissionBinding("S-1-5-21-1-2-3-4",@"\Isolated",@"X:\Code",@"X:\Evidence");
        var root=XElement.Parse(TaskPolicy.Xml(prior,sha,binding));
        var settings=root.Element(Ns+"Settings")!;
        foreach(var setting in settings.Elements().ToArray())setting.AddBeforeSelf(new XText("\n    "));
        var before=new TaskXmlProbe.Snapshot{Xml=root.ToString(SaveOptions.DisableFormatting),Sddl=TaskPolicy.Sddl,State=1};
        var enabled=settings.Element(Ns+"Enabled")!;
        enabled.NextNode!.Remove();
        enabled.Remove();
        var active=new TaskXmlProbe.Snapshot{Xml=root.ToString(SaveOptions.DisableFormatting),Sddl=TaskPolicy.Sddl,Enabled=true,State=3};
        var measured=CompareMeasuredSettings(before,active,before);
        if(measured.EnabledCurrent.MatchesSigned || measured.EnabledIndentRestored?.MatchesSigned!=true ||
            !measured.After.MatchesSigned || measured.BeforeEnabled.Kind!="Whitespace" ||
            measured.ActiveNeighborGap.Whitespace!=measured.BeforeEnabled.Whitespace || measured.RestoreRejection is not null)
            throw new InvalidOperationException("DIAGNOSTIC_MEASURED_SETTINGS_ASSERT");
        string changedXml=active.Xml.Replace("--contract-sha ","--changed-sha ",StringComparison.Ordinal);
        try
        {
            TaskPolicy.ValidateRecovered(RestoreEnabledIndent(
                new(before.Xml,before.Sddl,false,[],1),new(changedXml,active.Sddl,true,[],3)),
                prior,sha,binding);
            throw new Exception("DIAGNOSTIC_ARGUMENT_TAMPER_ACCEPTED");
        }
        catch(InvalidOperationException error) when(error.Message=="TASK_ACTION_BINDING") { }
        return measured;
    }

    public static Result[] SettingsIndentSelfTest()
    {
        string id=new('1',32), sha=new('a',64);
        var prior=new TrialContract{TrialId=id};
        var binding=new AdmissionBinding("S-1-5-21-1-2-3-4",@"\Test",@"X:\Code",@"X:\Evidence");
        var root=XElement.Parse(TaskPolicy.Xml(prior,sha,binding));
        var settings=root.Element(Ns+"Settings")!;
        foreach(var setting in settings.Elements().ToArray())setting.AddBeforeSelf(new XText("\n    "));
        settings.Add(new XText("\n  "));
        var disabled=new TaskObservation(root.ToString(SaveOptions.DisableFormatting),TaskPolicy.Sddl,false,[],1);
        string signed=TaskPolicy.ValidateRecovered(disabled,prior,sha,binding);
        int anchor=TaskPolicy.ReadDisabledEnabledIndex(disabled);
        var enabledNode=settings.Element(Ns+"Enabled")!;
        var followingIndent=enabledNode.NextNode!;
        enabledNode.Remove();
        var merged=disabled with{Xml=root.ToString(SaveOptions.DisableFormatting),Enabled=true,State=3};
        followingIndent.Remove();
        var single=merged with{Xml=root.ToString(SaveOptions.DisableFormatting)};
        var before=Measure("INDENT_DISABLED",disabled,prior,binding,sha,signed,null);
        var old=Measure("INDENT_CURRENT_FIX",single,prior,binding,sha,signed,anchor);
        var fixedSingle=Measure("INDENT_RESTORED_SINGLE_GAP",RestoreEnabledIndent(disabled,single),prior,binding,sha,signed,anchor);
        var fixedMerged=Measure("INDENT_RESTORED_MERGED_GAP",RestoreEnabledIndent(disabled,merged),prior,binding,sha,signed,anchor);
        if(old.MatchesSigned || !fixedSingle.MatchesSigned || !fixedMerged.MatchesSigned ||
            old.SddlSha256!=before.SddlSha256 ||
            before.Sections.Where(x=>x.Value!=old.Sections[x.Key]).Select(x=>x.Key).Single()!="Settings")
            throw new InvalidOperationException("DIAGNOSTIC_SETTINGS_INDENT_ASSERT");
        try
        {
            var changed=single with{Xml=single.Xml.Replace("PT90S","PT91S")};
            Measure("TAMPERED_LIMIT",RestoreEnabledIndent(disabled,changed),prior,binding,sha,signed,anchor);
            throw new Exception("DIAGNOSTIC_SETTINGS_TAMPER_ACCEPTED");
        }
        catch(InvalidOperationException error) when(error.Message=="TASK_SETTING") { }
        try
        {
            var changed=single with{Sddl=single.Sddl+"(A;;FA;;;"+binding.WorkerSid+")"};
            Measure("TAMPERED_ACL",RestoreEnabledIndent(disabled,changed),prior,binding,sha,signed,anchor);
            throw new Exception("DIAGNOSTIC_ACL_TAMPER_ACCEPTED");
        }
        catch(InvalidOperationException error) when(error.Message=="TASK_NONADMIN_ACE") { }
        return [before,old,fixedSingle,fixedMerged];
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
