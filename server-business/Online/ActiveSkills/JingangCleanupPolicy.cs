using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Candidate-only, pure schedule gate. These inputs must come from a future
// validated whole-store adapter, never from request fields or a local timer.
// No clock, HP, RNG, save, cost balance, packet or resource permission is owned here.
internal sealed record JingangAcceptedFence(
    string DefinitionId, uint Character, int Generation, long CastSequence,
    string Operation, uint Serial, string MovementSession, long RuntimeClockToken,
    uint Target, string TargetEpoch, long TargetCreation, string HealthPolicyHash,
    long TargetRevision, long PlayerRevision, long AcceptedMilliseconds);
internal sealed record JingangCleanupLiveFence(
    uint Character, int Generation, string MovementSession, long RuntimeClockToken,
    uint Target, string TargetEpoch, long TargetCreation, string HealthPolicyHash,
    long TargetRevision, long PlayerRevision, bool CasterAlive, bool TargetAlive,
    bool TargetIsNpc, bool ScopeCurrent, bool RuntimeClockPresent, bool Cancelled,
    bool CastStageCommitted);
// Merely structurally checked evidence supplied by the future owner adapter.
// This cannot grant policy permission or prove a receipt exists in a real store.
internal sealed record JingangCostAdapterFact(
    string ResourceKind, int AcceptedAmount, string PolicyId, string PolicyHash,
    long CastSequence, string Operation, string AcceptedReceiptDigest,
    bool ValidatedInWholeStoreByCaller);
internal enum JingangCleanupKind { Wait, DueCleanup, AlreadyCommitted, Stop }
internal sealed record JingangCleanupDecision(
    JingangCleanupKind Kind, string Reason, int Ordinal = 0, int SourceSkill = 0,
    int SourcePhase = 0, long DueMilliseconds = 0)
{
    // A decision is not an admitted capability or an instruction to mutate HP.
    internal bool GrantsExecutionAuthority => false;
}
internal static class JingangCleanupPolicy
{
    internal const string CandidateDefinitionId = "gs2376-mobile11065-l1-cleanup-primary-candidate-v1";
    internal const string Policy = "NEW-jingang-Cleanup3-at866-single-primary-gate-v1";
    internal const int SourceSkill = 2376, DisplaySkill = 11065, Ordinal = 1,
        SourcePhase = 3, CastOffsetMilliseconds = 266, DueMilliseconds = 866;
    internal const string CanonicalRules =
        "candidate-only-not-admitted-or-cost-owner-policy;GS2376-mobile11065-L1;" +
        "source-stage0,266,600,0-Cleanup3-at866-not-Cast2-at266;single-primary-ordinal1;" +
        "NEW-elapsed-monotonic-ms-from-accepted-runtime-clock-no-UTC-frame-conversion;" +
        "caller-must-validate-separate-AggregatedQi-cost2-receipt-in-whole-store;" +
        "source-monster-only;same-character-generation-hex-operation64-movement32-case-target-epoch32-case-creation64-health;" +
        "revisions-nondecreasing;cancel-death-scope-cold-pending-stop-no-rebirth-rebind;" +
        "already-committed-never-reissues;no-HP-RNG-clock-save-packet-resource-mutation;" +
        "no-sub2380-missile-selector-execution-no-public-capability";
    internal static readonly string PolicyHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(CanonicalRules))).ToLowerInvariant();
    private static JingangCleanupDecision Stop(string why) => new(JingangCleanupKind.Stop, why);
    private static bool Hex(string? s,int n) => s is not null && s.Length==n && s.All(char.IsAsciiHexDigit);
    private static bool Hash(string? s) => s is { Length: 64 } && s.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    internal static JingangCleanupDecision Decide(JingangAcceptedFence? accepted,
        JingangCleanupLiveFence? live, JingangCostAdapterFact? cost,
        long elapsedFromAcceptedMilliseconds, int committedOrdinal)
    {
        if (accepted is not { } a || live is not { } l) return Stop("missing_owner_fence");
        if (a.DefinitionId != CandidateDefinitionId || a.Character == 0 || a.Generation < 1 ||
            a.CastSequence < 1 || !Hex(a.Operation,64) ||
            a.Serial == 0 || !Hex(a.MovementSession,32) ||
            a.RuntimeClockToken < 1 || a.Target == 0 || a.Target == a.Character || !Hex(a.TargetEpoch,32) ||
            a.TargetCreation < 1 || !Hash(a.HealthPolicyHash) || a.TargetRevision < 1 ||
            a.PlayerRevision < 1 || a.AcceptedMilliseconds < 0)
            return Stop("invalid_accepted_fence");
        if (elapsedFromAcceptedMilliseconds < 0) return Stop("negative_monotonic_elapsed");
        if (committedOrdinal is < 0 or > 1) return Stop("invalid_committed_ordinal");
        if (l.Character != a.Character || l.Generation != a.Generation ||
            l.MovementSession != a.MovementSession || l.RuntimeClockToken != a.RuntimeClockToken ||
            l.Target != a.Target || l.TargetEpoch != a.TargetEpoch || l.TargetCreation != a.TargetCreation ||
            l.HealthPolicyHash != a.HealthPolicyHash)
            return Stop("identity_scope_or_target_generation_changed");
        if (l.PlayerRevision < a.PlayerRevision || l.TargetRevision < a.TargetRevision)
            return Stop("owner_revision_regressed");
        // The actual owner validates immutable past receipts. A committed primary
        // is never reissued, even if a later cancellation, death or cold load occurs.
        if (committedOrdinal == 1) return new(JingangCleanupKind.AlreadyCommitted, "no_second_primary");
        if (!l.RuntimeClockPresent) return Stop("cold_pending_never_resumed");
        if (!l.ScopeCurrent) return Stop("scope_retired");
        if (l.Cancelled) return Stop("cancelled_before_primary");
        if (!l.CasterAlive) return Stop("caster_dead");
        if (!l.TargetAlive) return Stop("target_dead_before_primary");
        if (!l.TargetIsNpc) return Stop("source_monster_only");
        if (cost is not { } c || c.ResourceKind != "AggregatedQi" || c.AcceptedAmount != 2 ||
            string.IsNullOrWhiteSpace(c.PolicyId) || c.PolicyId.Length > 256 || !Hash(c.PolicyHash) ||
            !Hash(c.AcceptedReceiptDigest) || c.CastSequence != a.CastSequence || c.Operation != a.Operation ||
            !c.ValidatedInWholeStoreByCaller)
            return Stop("source_cost2_owner_fact_missing_or_mismatched");
        if (!l.CastStageCommitted) return new(JingangCleanupKind.Wait, "owner_cast_stage_not_committed");
        if (elapsedFromAcceptedMilliseconds < DueMilliseconds)
            return new(JingangCleanupKind.Wait, "waiting_for_source_Cleanup3_not_Cast2");
        return new(JingangCleanupKind.DueCleanup, "owner_may_atomically_commit_Cleanup_and_primary",
            Ordinal, SourceSkill, SourcePhase, DueMilliseconds);
    }
}
