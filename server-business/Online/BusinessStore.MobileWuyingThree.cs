using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

// Catalog20-only journal. The existing RootImpact/FollowupImpact slots and their
// old JSON meaning are not changed. No entry is a command to replay live HP.
internal sealed record StoredMobileWuyingThreePlan
{
    [JsonRequired] public int Version { get; init; } = 1;
    [JsonRequired] public string PolicyId { get; init; } = MobileWuyingThreePolicy.PolicyId;
    [JsonRequired] public List<StoredMobileWuyingThreeImpact> Impacts { get; init; } = [];
}

internal sealed record StoredMobileWuyingThreeImpact
{
    [JsonRequired] public int Ordinal { get; init; }
    [JsonRequired] public int SourceSkillId { get; init; }
    // NEW monotonic runtime elapsed since the first committed195/ordinal1.
    // Not UTC subtraction, GS frames, or an original source timer unit.
    [JsonRequired] public long ElapsedFromFirstMs { get; init; }
    [JsonRequired] public StoredMobileBladeRootImpact Impact { get; init; } = null!;
}

// Pure helpers only: no clock, HP write, owner random cursor, save mutation,
// definition activation, charge/refund, or publication. The caller commits the
// returned journal atomically with its live-health lease and existing owner RNG.
internal static class MobileWuyingThreePolicy
{
    internal const string PolicyId = "NEW-wuying42-three-journal-v2";
    internal static StoredMobileWuyingThreePlan Create() => new();
    internal static int SourceFor(int ordinal) => WuyingThreeImpactSource.ForOrdinal(ordinal).GsSkillId;
    internal static int DelayFor(int ordinal) => WuyingThreeImpactSource.ForOrdinal(ordinal).DelayMilliseconds;

    internal static bool Complete(StoredMobileWuyingThreePlan? plan)
    {
        if (plan is not { Version: 1, PolicyId: PolicyId, Impacts.Count: > 0 and <= 3 }) return false;
        var entries = plan.Impacts;
        for (int i = 0; i < entries.Count; i++)
            if (entries[i] is not { Impact.Trace: { } trace } entry || entry.Ordinal != i + 1 ||
                entry.SourceSkillId != SourceFor(i + 1) || trace.HpAfter < 0 ||
                (i < entries.Count - 1 && trace.HpAfter == 0)) return false;
        return entries.Count == 3 || entries[^1].Impact.Trace.HpAfter == 0;
    }

    // Exact identity dispatch: a historical v1 record with null journal remains
    // wholly owned by its old validator. Null never upgrades v1 into this plan.
    internal static void Validate(StoredMobileTumoCast cast, StoredMobileWuyingThreePlan? plan,
        uint targetUid, MobileBladeTargetHealthPolicy health)
    {
        ArgumentNullException.ThrowIfNull(cast);
        if (!MobilePlayerRootBatch2Contract.IsWuyingThree(cast.DefinitionId))
        {
            if (plan is not null) throw new InvalidDataException("wuying_three_journal_forbidden_for_definition");
            return;
        }
        if (plan is null || plan.Version != 1 || plan.PolicyId != PolicyId || plan.Impacts is null || plan.Impacts.Count > 3)
            throw new InvalidDataException("wuying_three_journal_shape");
        if (cast.SourceSkillId != 42 || cast.DisplaySkillId != 11076 || cast.SkillLevel != 1 || cast.MagicAttack is null ||
            cast.RootImpact is not null || cast.FollowupImpact is not null || cast.FirstImpactAcceptedCoreFrame is not null ||
            cast.FollowupDueAcceptedCoreFrame is not null || cast.FollowupSkipReason is not null ||
            cast.OrdinaryAttack is not null || cast.OrdinaryMissile is not null || cast.PhysicalAttack is not null ||
            cast.MagicAttack.WeaponGuid != cast.WeaponGuid || cast.MagicAttack.WeaponSerial != cast.WeaponSerial)
            throw new InvalidDataException("wuying_three_accepted_shape");
        if (!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health) || targetUid == 0 ||
            (cast.TargetUid ?? MobileBladeRootCombatContract.TargetUid) != targetUid ||
            (cast.TargetHealth ?? MobileBladeRootEnduranceContract.StandardHealth) != health ||
            !MobileBladeRootCombatPolicy.IsEpoch(cast.TargetSessionEpoch) || cast.TargetCreation < 1 || cast.AcceptedMs < 0)
            throw new InvalidDataException("wuying_three_accepted_target");
        if (cast.Status is not ("pending" or "resolved" or "cancelled") ||
            (cast.Status == "pending" ? cast.EndedMs != 0 || cast.Reason != "" :
                cast.EndedMs < cast.AcceptedMs || cast.Reason is not { Length: > 0 and <= 128 }))
            throw new InvalidDataException("wuying_three_cast_lifecycle");

        StoredMobileWuyingThreeImpact? previous = null;
        for (int i = 0; i < plan.Impacts.Count; i++)
        {
            var entry = plan.Impacts[i];
            if (entry is null || entry.Ordinal != i + 1 || entry.SourceSkillId != SourceFor(i + 1) ||
                entry.ElapsedFromFirstMs < DelayFor(i + 1) || (i == 0 && entry.ElapsedFromFirstMs != 0) ||
                entry.Impact is not { Trace: { } trace } impact)
                throw new InvalidDataException("wuying_three_ordinal_shape_or_elapsed");
            if (impact.ResolvedMs < cast.AcceptedMs || (cast.Status != "pending" && impact.ResolvedMs > cast.EndedMs) ||
                impact.AcceptedCoreFrame is not null || impact.OrdinaryCollision is not null || impact.MapId != 8 ||
                impact.TargetSessionEpoch != cast.TargetSessionEpoch || impact.TargetUid != targetUid ||
                impact.TargetCreation != cast.TargetCreation || impact.TargetRevision < 1 ||
                (cast.TargetDefense is { } defense && impact.TargetRevision < defense.TargetRevision) ||
                impact.MaximumHp != health.MaxHp || impact.TargetHealth != cast.TargetHealth ||
                trace.SourceSkillId != entry.SourceSkillId || trace.DisplaySkillId != 11076 || trace.SkillLevel != 1 ||
                trace.Contract != WuyingThreeImpactCombatArithmetic.Contract || trace.MagicAttack is null ||
                trace.PhysicalAttack is not null || trace.OrdinaryAttack is not null || trace.HpBefore < 1 || trace.HpBefore > health.MaxHp)
                throw new InvalidDataException("wuying_three_impact_identity");
            if (previous is { } prior && (prior.Impact.Trace.HpAfter == 0 ||
                entry.ElapsedFromFirstMs < prior.ElapsedFromFirstMs || impact.ResolvedMs < prior.Impact.ResolvedMs ||
                impact.Frame < prior.Impact.Frame || impact.TargetRevision < prior.Impact.TargetRevision ||
                (prior.Impact.Trace.Damage > 0 && impact.TargetRevision == prior.Impact.TargetRevision)))
                throw new InvalidDataException("wuying_three_prefix_timing_life_or_revision");
            // Replay one trace with its recorded input streams. The common owner
            // validator separately enforces the single global RNG chain across
            // all roots/ordinals; this helper never creates a second owner chain.
            // Do not force prior HpAfter==current HpBefore: another valid health
            // transaction (including regeneration) may occur between impacts.
            var exact = WuyingThreeImpactCombatArithmetic.Resolve(entry.Ordinal, cast.MagicAttack,
                trace.HpBefore, trace.SeedBefore, trace.MagicAttack.ExternalSeedBefore, health, cast.DachengPassive);
            if (trace != exact) throw new InvalidDataException("wuying_three_impact_arithmetic");
            previous = entry;
        }
        if (cast.Status == "resolved" && !Complete(plan))
            throw new InvalidDataException("wuying_three_resolved_without_complete_plan");
    }

    internal static StoredMobileWuyingThreePlan Append(StoredMobileTumoCast cast, StoredMobileWuyingThreePlan? plan,
        int ordinal, long elapsedFromFirstMs, StoredMobileBladeRootImpact impact,
        uint targetUid, MobileBladeTargetHealthPolicy health)
    {
        Validate(cast, plan, targetUid, health);
        if (!MobilePlayerRootBatch2Contract.IsWuyingThree(cast.DefinitionId) || plan is null || cast.Status != "pending" ||
            Complete(plan) || ordinal != plan.Impacts.Count + 1 || ordinal is < 1 or > 3)
            throw new InvalidOperationException("wuying_three_append_terminal_stale_or_duplicate");
        var entry = new StoredMobileWuyingThreeImpact
        {
            Ordinal = ordinal, SourceSkillId = SourceFor(ordinal), ElapsedFromFirstMs = elapsedFromFirstMs, Impact = impact
        };
        var next = plan with { Impacts = [.. plan.Impacts, entry] };
        Validate(cast, next, targetUid, health);
        return next;
    }
}
