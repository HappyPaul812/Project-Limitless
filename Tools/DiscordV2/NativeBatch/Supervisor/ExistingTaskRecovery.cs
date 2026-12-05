using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;

// 복구 서명은 기존 Task 인자를 식별하는 데만 사용합니다.
internal static class ExistingTaskRecovery
{
    private static readonly string[] HashFields = [
        "PriorTrialSha256", "NextTrialSha256", "PriorSupervisorSha256", "NextSupervisorSha256",
        "ProbeSha256", "TaskFingerprintSha256", "RegisterIntentSha256", "HoldEvidenceSha256",
        "PriorConsumptionSha256", "RegistrationDiagnosticSha256"];
    private static readonly string[] TextFields = [
        "Profile", "TrialId", "WorkerSid", "TaskPath", "CodeRoot", "EvidenceRoot",
        "PriorApprovalId", "RecoveryId", "IssuedUtc", "ExpiresUtc", "NextTrialExpiresUtc"];

    internal sealed record Verified(string PriorTrialSha, string PriorTrialId, DateTimeOffset ExpiresUtc, ControlReceipt Receipt);

    internal static Verified Read(Func<string,int,byte[]> read, RSA signer, string expectedSigner,
        AdmissionBinding binding, TrialContract current, string currentSha, string? taskArgumentSha, DateTimeOffset now)
    {
        AdmissionPolicy.Require(NativeTrialPolicy.IsTrialId(current.TrialId),"TASK_RECOVERY_TRIAL_ID");
        string name = current.TrialId == NativeTrialPolicy.CandidateTrialId
            ? "ExistingTaskRecovery.v1"
            : current.TrialId + ".ExistingTaskRecovery.v2";
        return Verify(read(name+".json",8192),read(name+".sig",4096),signer,expectedSigner,
            binding,current,currentSha,taskArgumentSha,now);
    }

    // 새 Trial은 서명 패키지만으로 활성화되지 않습니다. 동일 패키지의 보호 완료 기록을 요구합니다.
    internal static void RequireCommitted(Func<string,int,byte[]> read, RSA signer, string expectedSigner,
        TrialContract current, string sha, Verified recovery, DateTimeOffset now, string? toolSha=null)
    {
        string name=current.TrialId+".TrialRotation";
        byte[] plan=read(name+".plan.json",8192);
        byte[] signature=read(name+".plan.sig",4096);
        AdmissionPolicy.Require(signature.Length==signer.KeySize/8 &&
            ProtectedDeployment.Hash(signer.ExportSubjectPublicKeyInfo())==expectedSigner &&
            signer.VerifyData(plan,signature,HashAlgorithmName.SHA256,RSASignaturePadding.Pss),
            "TRIAL_ROTATION_PLAN_SIGNATURE");
        static Dictionary<string,JsonElement> Fields(JsonElement element)
        {
            AdmissionPolicy.Require(element.ValueKind==JsonValueKind.Object,"TRIAL_ROTATION_FIELDS");
            var fields=new Dictionary<string,JsonElement>(StringComparer.Ordinal);
            foreach(var entry in element.EnumerateObject())
                AdmissionPolicy.Require(fields.TryAdd(entry.Name,entry.Value),"TRIAL_ROTATION_FIELDS");
            return fields;
        }

        using var doc=JsonDocument.Parse(plan);
        var root=Fields(doc.RootElement);
        var next=Fields(root["Next"]);
        string Value(string key)=>root[key].GetString()??"";
        AdmissionPolicy.Require(Value("Profile")=="DISCORD_V2_PROTECTED_TRIAL_ROTATION_V1" &&
            Value("NextId")==current.TrialId && Value("WorkerSid")==current.Scope?.WorkerSid &&
            Value("TaskPath")==current.Scope?.TaskPath && Value("TaskArgumentSha")==recovery.PriorTrialSha &&
            Value("TaskFingerprintSha")==recovery.Receipt.Fingerprint &&
            next["TrialContract.json"].GetString()==sha &&
            next["Supervisor.exe"].GetString()==current.SupervisorSha256 &&
            (toolSha is null || next["Limitless.DeploymentAdmin.exe"].GetString()==toolSha),
            "TRIAL_ROTATION_PLAN_BINDING");
        string marker=System.Text.Encoding.ASCII.GetString(read(name+".commit",256));
        string[] lines=marker.Split('\n');
        AdmissionPolicy.Require(lines.Length==3 && lines[0]==ProtectedDeployment.Hash(plan) && lines[2]=="",
            "TRIAL_ROTATION_COMMIT_BINDING");
        var issued=DateTimeOffset.ParseExact(Value("IssuedUtc"),"o",CultureInfo.InvariantCulture);
        var expiry=DateTimeOffset.ParseExact(Value("ExpiresUtc"),"o",CultureInfo.InvariantCulture);
        var committed=DateTimeOffset.ParseExact(lines[1],"o",CultureInfo.InvariantCulture);
        AdmissionPolicy.Require(issued.Offset==TimeSpan.Zero && expiry.Offset==TimeSpan.Zero &&
            committed.Offset==TimeSpan.Zero && issued<=committed && committed<expiry && committed<=now &&
            expiry-issued<=TimeSpan.FromMinutes(5),"TRIAL_ROTATION_COMMIT_WINDOW");
    }

    // The lease learns the XML position only from an idle, disabled Task matching the signed fingerprint.
    internal static string Fingerprint(Verified recovery, TaskObservation task, TrialContract contract,
        AdmissionBinding binding, bool safetyDisable, ref TaskPolicy.EnabledAnchor? enabledAnchor)
    {
        string hash=TaskPolicy.ValidateRecovered(task,contract,recovery.PriorTrialSha,binding,
            safetyDisable,recovery.PriorTrialId,enabledAnchor:enabledAnchor);
        if (enabledAnchor is null && !task.Enabled && !safetyDisable && task.Instances.Length==0 &&
            hash==recovery.Receipt.Fingerprint)
            enabledAnchor=TaskPolicy.ReadDisabledEnabledAnchor(task);
        return hash;
    }

    internal static void RequireDisabledTask(Verified recovery, TaskObservation task, TrialContract contract, AdmissionBinding binding)
    {
        AdmissionPolicy.Require(!task.Enabled && task.Instances.Length==0 &&
            TaskPolicy.ValidateRecovered(task,contract,recovery.PriorTrialSha,binding,priorTrialId:recovery.PriorTrialId)
                ==recovery.Receipt.Fingerprint, "ADMIN_INSPECT_TASK_BINDING");
    }

    internal static void RequireWindow(Verified recovery, CurrentFakeOnlyContract.ExecutionWindow window)
        => AdmissionPolicy.Require(window.Expires <= recovery.ExpiresUtc, "TASK_RECOVERY_EXECUTION_WINDOW");

    internal static Verified Verify(byte[] payload, byte[] signature, RSA signer, string expectedSigner,
        AdmissionBinding binding, TrialContract current, string currentSha, string? taskArgumentSha, DateTimeOffset now)
    {
        AdmissionPolicy.Require(payload.Length is > 0 and <= 8192 && signature.Length == signer.KeySize / 8 &&
            ProtectedDeployment.Hash(signer.ExportSubjectPublicKeyInfo()) == expectedSigner &&
            signer.VerifyData(payload, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pss),
            "TASK_RECOVERY_SIGNATURE");
        using var doc = JsonDocument.Parse(payload);
        bool newTrial = current.TrialId != NativeTrialPolicy.CandidateTrialId;
        var fields = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var field in doc.RootElement.EnumerateObject())
        {
            AdmissionPolicy.Require((HashFields.Contains(field.Name) || TextFields.Contains(field.Name) || newTrial && field.Name == "PriorTrialId") &&
                field.Value.ValueKind == JsonValueKind.String &&
                fields.TryAdd(field.Name, field.Value.GetString()!), "TASK_RECOVERY_FIELDS");
        }
        AdmissionPolicy.Require(fields.Count == HashFields.Length + TextFields.Length + (newTrial ? 1 : 0) &&
            HashFields.All(name => AdmissionPolicy.Sha(fields[name])), "TASK_RECOVERY_FIELDS");
        string priorTrialId = newTrial ? fields["PriorTrialId"] : current.TrialId;
        AdmissionPolicy.Require(!newTrial || NativeTrialPolicy.IsTrialId(current.TrialId) &&
            NativeTrialPolicy.IsTrialId(priorTrialId) && priorTrialId != current.TrialId, "TASK_RECOVERY_TRIAL_ID");
        string profile = newTrial ? "DISCORD_V2_EXISTING_TASK_RECOVERY_V2" : "DISCORD_V2_EXISTING_TASK_RECOVERY_V1";
        AdmissionPolicy.Require(fields["Profile"] == profile &&
            fields["TrialId"] == current.TrialId && fields["WorkerSid"] == binding.WorkerSid &&
            fields["TaskPath"] == binding.TaskPath && fields["CodeRoot"] == binding.CodeRoot &&
            fields["EvidenceRoot"] == binding.EvidenceRoot &&
            (taskArgumentSha is null || fields["PriorTrialSha256"] == taskArgumentSha) && fields["NextTrialSha256"] == currentSha &&
            fields["PriorTrialSha256"] != currentSha && fields["NextSupervisorSha256"] == current.SupervisorSha256 &&
            fields["ProbeSha256"] == current.ProbeSha256, "TASK_RECOVERY_BINDING");
        AdmissionPolicy.Require(Guid.TryParseExact(fields["RecoveryId"], "N", out var recovery) && recovery != Guid.Empty &&
            Guid.TryParseExact(fields["PriorApprovalId"], "N", out var prior) && prior != Guid.Empty && prior != recovery,
            "TASK_RECOVERY_ID");
        DateTimeOffset ReadTime(string name) => DateTimeOffset.ParseExact(fields[name], "o", CultureInfo.InvariantCulture);
        var issued = ReadTime("IssuedUtc");
        var expires = ReadTime("ExpiresUtc");
        AdmissionPolicy.Require(ReadTime("NextTrialExpiresUtc") == current.ExpiresUtc &&
            issued <= now && now < expires && expires <= current.ExpiresUtc &&
            expires - issued <= TimeSpan.FromMinutes(5), "TASK_RECOVERY_WINDOW");
        AdmissionPolicy.Require(!newTrial || issued.Offset == TimeSpan.Zero && expires.Offset == TimeSpan.Zero &&
            ReadTime("NextTrialExpiresUtc").Offset == TimeSpan.Zero, "TASK_RECOVERY_UTC");
        return new Verified(fields["PriorTrialSha256"], priorTrialId, expires, new ControlReceipt
        {
            Status = "REGISTERED_DISABLED", TrialId = current.TrialId, ContractSha = currentSha,
            Fingerprint = fields["TaskFingerprintSha256"], ApprovalId = fields["RecoveryId"]
        });
    }
}
