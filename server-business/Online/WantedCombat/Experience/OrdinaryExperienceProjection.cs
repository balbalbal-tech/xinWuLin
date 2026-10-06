namespace Jianxia2.BusinessHost.WantedCombat.Experience;

/// <summary>
/// Immutable projection of the actor's ordinary positive-EXP result only.
/// RequestedDelta is the wrapper's clamped/truncated integer, before gates or storage saturation.
/// Award retains the original finite positive request. Level is always the unchanged actual level.
/// A zero AppliedDelta is not a claim that the complete native call has no side effects.
/// </summary>
public sealed record OrdinaryExperienceResult(
    long Before, long After, long RequestedDelta, long AppliedDelta,
    double Award, int Level, bool GateBlocked, string Code);

public static class OrdinaryExperienceProjection
{
    public const long MaximumWrapperDelta = 2_000_000_000L;
    public const string AppliedCode = "ordinary_exp_actor_projection_applied";
    public const string StorageClampedCode = "ordinary_exp_actor_projection_storage_clamped";
    public const string FractionTruncatedCode = "ordinary_exp_actor_projection_fraction_truncated_to_zero";
    public const string GlobalCapBlockedCode = "ordinary_exp_gate_global_cap";
    public const string Predicate5BlockedCode = "ordinary_exp_gate_predicate5";
    public const string Predicate6BlockedCode = "ordinary_exp_gate_predicate6";

    /// <summary>
    /// Projects the finite audited selector-zero, mode-zero actor EXP path. Unsupported domains
    /// throw before projection; those exceptions do not describe general native refusal semantics.
    /// The caller supplies known actor predicates and the signed configured global cap, never defaults.
    /// This does not implement native bookkeeping, logging, persistence, callbacks, or explicit LevelUp.
    /// </summary>
    public static OrdinaryExperienceResult Apply(OrdinaryExperienceCatalog catalog, int level,
        long currentExperience, double award, int selector, bool predicate5, bool predicate6,
        int configuredGlobalCap)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        if (level is < 1 or > OrdinaryExperienceCatalog.MaximumActualLevel)
            throw new ArgumentOutOfRangeException(nameof(level), "ordinary_exp_actual_level_outside_projection_domain");
        if (currentExperience < 0 || currentExperience > catalog.StorageCap)
            throw new ArgumentOutOfRangeException(nameof(currentExperience), "ordinary_exp_balance_outside_projection_domain");
        if (selector != 0)
            throw new NotSupportedException("ordinary_exp_selector_outside_projection_domain");
        if (!double.IsFinite(award) || award <= 0)
            throw new ArgumentOutOfRangeException(nameof(award), "ordinary_exp_award_outside_positive_projection_domain");

        long requested = checked((long)Math.Truncate(Math.Min(award, MaximumWrapperDelta)));
        OrdinaryExperienceResult Blocked(string code) =>
            new(currentExperience, currentExperience, requested, 0, award, level, true, code);

        // These early returns precede the native bookkeeping and actor write. Negative nonzero
        // configured caps also satisfy the signed comparison for the admitted positive actual levels.
        if (configuredGlobalCap != 0 && level >= configuredGlobalCap) return Blocked(GlobalCapBlockedCode);
        if (predicate5) return Blocked(Predicate5BlockedCode);
        if (predicate6) return Blocked(Predicate6BlockedCode);

        // In the admitted domain this sum is at most4e9 and cannot overflow signed64.
        long sum = checked(currentExperience + requested);
        long after = Math.Min(sum, catalog.StorageCap);
        string code = requested == 0 ? FractionTruncatedCode :
            sum > catalog.StorageCap ? StorageClampedCode : AppliedCode;
        return new(currentExperience, after, requested, after - currentExperience, award, level, false, code);
    }
}
