using System.Security.Cryptography;
using System.Security.Principal;
using System.Text.Json;
using System.Globalization;
using System.Text;

// 새 제품 계약을 검증해도 기존 실행 정책이나 개별 작업 승인까지 통과한 것은 아닙니다.
internal static class CurrentFakeOnlyContract
{
    internal const string Root = @"C:\ProgramData\Limitless\DiscordV2";
    internal const string Code = Root + @"\Code";
    internal const string Evidence = Root + @"\Evidence";
    internal const string Tool = Root + @"\Control\DeploymentTool\Limitless.DeploymentAdmin.exe";
    internal const string Approvals = Root + @"\Control\Approvals";
    internal const string Signer = "2a6d0a7d31e7642df209b6cbe12fa628500663f540eb6bd557cac2aca2d31f7c";

    // B2 증거가 참조하는 승인 입력은 각각 기존 검증을 통과한 바이트의 지문입니다.
    internal sealed record BatchEvidenceBinding(string TrialId, string TrialSha, string ApprovalSha,
        string WindowSha, string WorkerSid, string TaskFingerprint, string SupervisorSha, string ProbeSha);

    // 작업 엔진 PID와 Worker PID를 혼용하지 않습니다. 호출자는 보호된 Windows 관측으로
    // 인스턴스와 실제 action 프로세스를 연결한 뒤에만 SchedulerAction을 제공해야 합니다.
    internal sealed record BatchProcess(uint Pid, long CreatedFileTime, ulong AuthenticationId);
    internal sealed record SchedulerAction(Guid Instance, string TaskPath, BatchProcess Process);
    internal sealed record BatchWorker(Guid Instance, string TrialId, string ApprovalSha, string EvidenceSha,
        string Sid, uint LogonType, uint SessionId, BatchProcess Process);

    internal sealed record BatchEvidence(BatchEvidenceBinding Binding, string PolicySha,
        DateTimeOffset ObservedUtc, DateTimeOffset ExpiresUtc)
    {
        private const string Profile = "DISCORD_V2_FAKE_ONLY_BATCH_EVIDENCE_B2";

        internal void RequirePolicy(AccountObservation account, string currentPolicySha, DateTimeOffset now,
            bool expectedEnabled)
            => AdmissionPolicy.Require(account.Sid == Binding.WorkerSid && account.Enabled == expectedEnabled &&
                !account.Locked && now < account.ExpiresUtc && account.BatchKnown && account.BatchAllowed &&
                currentPolicySha == PolicySha, "B2_BATCH_POLICY_HOLD");

        internal void RequireWorker(SchedulerAction? action, BatchWorker worker, Guid returnedInstance,
            string taskPath)
        {
            AdmissionPolicy.Require(action is not null && returnedInstance != Guid.Empty &&
                action.Instance == returnedInstance && action.TaskPath == taskPath &&
                worker.Instance == returnedInstance && worker.Process == action.Process &&
                worker.Process is { Pid: > 0, CreatedFileTime: > 0, AuthenticationId: > 0 } &&
                worker.TrialId == Binding.TrialId && worker.ApprovalSha == Binding.ApprovalSha &&
                worker.EvidenceSha == ProtectedDeployment.Hash(Encode()) && worker.Sid == Binding.WorkerSid &&
                worker.LogonType == 4 && worker.SessionId == 0, "B2_WORKER_ATTRIBUTION_HOLD");
        }

        // 배치 정책 일치는 실행·Job 정리·비활성 복귀 증거를 대신하지 않습니다.
        internal void RequireCompletion(SchedulerAction? action, BatchWorker worker, Guid returnedInstance,
            string taskPath, AccountObservation finalAccount, string finalPolicySha, DateTimeOffset now,
            int controllerExit, int workerExit, int probeExit, bool jobDrained, bool finalEvidence,
            bool taskDisabled, int taskInstances, int remainingProductProcesses)
        {
            RequireWorker(action,worker,returnedInstance,taskPath);
            RequirePolicy(finalAccount,finalPolicySha,now,expectedEnabled:false);
            AdmissionPolicy.Require(controllerExit == 0 && workerExit == 0 && probeExit == 125 && jobDrained &&
                finalEvidence && taskDisabled && taskInstances == 0 && remainingProductProcesses == 0,
                "B2_COMPLETION_HOLD");
        }

        internal byte[] Encode()
        {
            string[] fields = [Profile, Binding.TrialId, Binding.TrialSha,
                Binding.ApprovalSha, Binding.WindowSha, Binding.WorkerSid, Binding.TaskFingerprint,
                Binding.SupervisorSha, Binding.ProbeSha, PolicySha,
                ObservedUtc.ToString("O", CultureInfo.InvariantCulture),
                ExpiresUtc.ToString("O", CultureInfo.InvariantCulture)];
            AdmissionPolicy.Require(fields.All(field => field.Length > 0 && field.All(c => c is >= '!' and <= '~')),
                "B2_EVIDENCE_FIELDS");
            return Encoding.ASCII.GetBytes(string.Join('\n', fields) + "\n");
        }

        internal static BatchEvidence Verify(byte[] raw, byte[] signature, RSA signer, string signerPin,
            BatchEvidenceBinding expected, DateTimeOffset now, DateTimeOffset windowStarts, DateTimeOffset windowExpires)
        {
            AdmissionPolicy.Require(raw.Length is > 0 and <= 4096 && signature.Length is > 0 and <= 4096 &&
                ProtectedDeployment.Hash(signer.ExportSubjectPublicKeyInfo()) == signerPin &&
                signer.VerifyData(raw, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pss),
                "B2_EVIDENCE_SIGNATURE");
            string[] fields = Encoding.Latin1.GetString(raw).Split('\n');
            AdmissionPolicy.Require(fields.Length == 13 && fields[0] == Profile && fields[12] == "",
                "B2_EVIDENCE_FIELDS");
            var binding = new BatchEvidenceBinding(fields[1], fields[2], fields[3], fields[4],
                fields[5], fields[6], fields[7], fields[8]);
            AdmissionPolicy.Require(binding == expected &&
                NativeTrialPolicy.IsTrialId(binding.TrialId) && binding.TrialId != NativeTrialPolicy.CandidateTrialId &&
                new[] { binding.TrialSha, binding.ApprovalSha, binding.WindowSha, binding.TaskFingerprint,
                    binding.SupervisorSha, binding.ProbeSha, fields[9] }.All(AdmissionPolicy.Sha),
                "B2_EVIDENCE_BINDING");
            if (!DateTimeOffset.TryParseExact(fields[10], "O", CultureInfo.InvariantCulture, DateTimeStyles.None, out var observed)
                || !DateTimeOffset.TryParseExact(fields[11], "O", CultureInfo.InvariantCulture, DateTimeStyles.None, out var expires))
                throw new InvalidOperationException("B2_EVIDENCE_WINDOW");
            AdmissionPolicy.Require(observed.Offset == TimeSpan.Zero && expires.Offset == TimeSpan.Zero &&
                windowStarts <= observed && observed <= now && now < expires && expires <= windowExpires,
                "B2_EVIDENCE_WINDOW");
            var verified = new BatchEvidence(binding, fields[9], observed, expires);
            AdmissionPolicy.Require(raw.AsSpan().SequenceEqual(verified.Encode()), "B2_EVIDENCE_FIELDS");
            return verified;
        }
    }

    internal static string ExecutionName(string trialId, string mode)
    {
        AdmissionPolicy.Require(NativeTrialPolicy.IsTrialId(trialId) && AdminController.IsMode(mode),
            "FAKE_V2_EXECUTION_NAME");
        if (trialId != NativeTrialPolicy.CandidateTrialId)
        {
            AdmissionPolicy.Require(mode == "--start-once","FAKE_V2_EXECUTION_NAME");
            return trialId + ".FakeOnlyExecution.v2";
        }
        return mode == "--start-once" ? "FakeOnlyExecution.v2" : "FakeOnlyExecution.v2." + mode[2..];
    }

    internal static void RequireBinding(AdmissionBinding binding)
    {
        AdmissionPolicy.Require(binding.CodeRoot == Code && binding.EvidenceRoot == Evidence &&
            binding.WorkerSid is { Length: > 0 } && binding.TaskPath is { Length: > 1 } &&
            binding.TaskPath.StartsWith('\\') && !binding.TaskPath.Contains("..", StringComparison.Ordinal) &&
            !binding.TaskPath.EndsWith('\\') && !binding.TaskPath.Contains(@"\\", StringComparison.Ordinal) &&
            !binding.TaskPath.EndsWith(@"\LIMITLESS-Bot-OnBoot", StringComparison.OrdinalIgnoreCase) &&
            !binding.TaskPath.EndsWith(@"\LIMITLESS-Art-OnBoot", StringComparison.OrdinalIgnoreCase),
            "FAKE_V2_BINDING_HOLD");
        var sid = new SecurityIdentifier(binding.WorkerSid);
        AdmissionPolicy.Require(sid.IsAccountSid() && sid.Value == binding.WorkerSid, "FAKE_V2_WORKER_SID");
    }

    // 서명된 제품 창이 실제 작업을 승인하려면 두 보호 입력의 해시도 서명에 포함되어야 합니다.
    internal sealed class ExecutionWindow
    {
        internal DateTimeOffset Starts { get; }
        internal DateTimeOffset Expires { get; }

        private readonly string trialSha, operationSha;
        private ExecutionWindow(DateTimeOffset starts, DateTimeOffset expires, string trialSha, string operationSha)
        { Starts = starts; Expires = expires; this.trialSha = trialSha; this.operationSha = operationSha; }

        internal static ExecutionWindow Verify(byte[] raw, byte[] signature, RSA signer, string expectedSigner,
            AdmissionBinding binding, DateTimeOffset now, string supervisorSha, string probeSha,
            string trialSha, string operationSha)
        {
            AdmissionPolicy.Require(AdmissionPolicy.Sha(trialSha) && AdmissionPolicy.Sha(operationSha), "FAKE_V2_EXECUTION_SHA");
            var window = ValidateCore(raw, signature, signer, expectedSigner, binding, now,
                supervisorSha, probeSha, trialSha, operationSha);
            return new ExecutionWindow(window.Starts, window.Expires, trialSha, operationSha);
        }

        internal void RequireInputs(string trial, byte[] operation)
            => AdmissionPolicy.Require(trial == trialSha && ProtectedDeployment.Hash(operation) == operationSha,
                "FAKE_V2_EXECUTION_INPUT_CHANGED");

        // 서명된 승인 기간과 보호된 Trial 기간을 둘 다 검사합니다.
        internal bool AllowsTrial(DateTimeOffset now, DateTimeOffset expiry)
            => Starts <= now && now < Expires && now < expiry;

        internal bool Allows(DateTimeOffset now, DateTimeOffset expiry)
            => AllowsTrial(now, expiry) && expiry <= Expires;
    }

    internal static DateTimeOffset Validate(byte[] raw, byte[] signature, RSA signer, string expectedSigner,
        AdmissionBinding binding, DateTimeOffset now, string supervisorSha, string probeSha)
        => ValidateCore(raw, signature, signer, expectedSigner, binding, now, supervisorSha, probeSha, null, null).Expires;

    private static (DateTimeOffset Starts, DateTimeOffset Expires) ValidateCore(byte[] raw, byte[] signature, RSA signer, string expectedSigner,
        AdmissionBinding binding, DateTimeOffset now, string supervisorSha, string probeSha, string? trialSha, string? operationSha)
    {
        RequireBinding(binding);
        string observedSigner = ProtectedDeployment.Hash(signer.ExportSubjectPublicKeyInfo());
        AdmissionPolicy.Require(raw.Length is > 0 and <= 4096 && signature.Length is > 0 and <= 4096 &&
            observedSigner == expectedSigner && signer.VerifyData(raw, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pss),
            "FAKE_V2_CONTRACT_SIGNATURE");
        using var doc = JsonDocument.Parse(raw);
        var contract = doc.RootElement;
        var fields = new HashSet<string>(StringComparer.Ordinal)
        {
            "Profile","Approved","WorkerSid","TaskPath","CodeRoot","EvidenceRoot","SupervisorSha256","ProbeSha256",
            "ImageSignerSpkiSha256","NotBeforeUtc","ExpiresUtc","Mode","NoAi","NoIpc","JobSeconds","SupervisorCount","ProbeCount"
        };
        if (trialSha is not null)
        {
            fields.Add("TrialContractSha256");
            fields.Add("OperationApprovalSha256");
        }
        AdmissionPolicy.Require(contract.ValueKind == JsonValueKind.Object &&
            contract.EnumerateObject().All(property => fields.Remove(property.Name)) && fields.Count == 0, "FAKE_V2_CONTRACT_FIELDS");
        string? Get(string name) => contract.GetProperty(name).GetString();
        AdmissionPolicy.Require(Get("Profile") == (trialSha is null ? "DISCORD_V2_FAKE_ONLY_PRODUCT_V1" : "DISCORD_V2_FAKE_ONLY_EXECUTION_V2") && contract.GetProperty("Approved").GetBoolean() &&
            Get("Mode") == "FAKE_ONLY" && contract.GetProperty("NoAi").GetBoolean() && contract.GetProperty("NoIpc").GetBoolean() &&
            contract.GetProperty("JobSeconds").GetInt32() == 90 && contract.GetProperty("SupervisorCount").GetInt32() == 1 &&
            contract.GetProperty("ProbeCount").GetInt32() == 1, "FAKE_V2_SCOPE_HOLD");
        AdmissionPolicy.Require(Get("WorkerSid") == binding.WorkerSid && Get("TaskPath") == binding.TaskPath &&
            Get("CodeRoot") == binding.CodeRoot && Get("EvidenceRoot") == binding.EvidenceRoot, "FAKE_V2_SCOPE_BINDING");
        AdmissionPolicy.Require(AdmissionPolicy.Sha(supervisorSha) && AdmissionPolicy.Sha(probeSha) &&
            Get("SupervisorSha256") == supervisorSha && Get("ProbeSha256") == probeSha &&
            Get("ImageSignerSpkiSha256") == expectedSigner, "FAKE_V2_IMAGE_BINDING");
        if (trialSha is not null)
            AdmissionPolicy.Require(Get("TrialContractSha256") == trialSha &&
                Get("OperationApprovalSha256") == operationSha, "FAKE_V2_EXECUTION_BINDING");
        var starts = contract.GetProperty("NotBeforeUtc").GetDateTimeOffset();
        var expires = contract.GetProperty("ExpiresUtc").GetDateTimeOffset();
        AdmissionPolicy.Require(starts.Offset == TimeSpan.Zero && expires.Offset == TimeSpan.Zero &&
            starts <= now && now < expires && expires - starts <= TimeSpan.FromMinutes(5), "FAKE_V2_WINDOW_HOLD");
        return (starts, expires);
    }
}
