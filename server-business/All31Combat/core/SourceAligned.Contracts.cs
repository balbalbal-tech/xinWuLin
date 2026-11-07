using System.Collections.Immutable;

namespace XinWuLin.SourceAlignedDamage;

// Labels document caller-supplied provenance. They are not authentication or a live owner proof.
public enum InputOrigin { Unknown, ServerSnapshot, SourceConfiguration, NewTemporary, TestFixture }
public readonly record struct KnownNumber(int? Value, InputOrigin Origin, string? Evidence)
{
    public bool IsKnown => Value.HasValue && Enum.IsDefined(Origin) && Origin != InputOrigin.Unknown &&
        !string.IsNullOrWhiteSpace(Evidence) && Evidence.Length <= 256;
}

// Only the already-recovered Type0/X100, known-empty weapon, no-special-state branch.
// Unknown is not a declaration that modifiers, equipment or special states are zero/absent.
public enum PhysicalDamageDomain { Unknown, KnownUnarmedNoSpecialStatesV1, NewOwnedWeaponProjectedActorV1 }
public sealed record AttackStats(KnownNumber Minimum, KnownNumber Maximum);
public sealed record HitStats(KnownNumber Hit, KnownNumber Dodge, KnownNumber Bonus, KnownNumber Reduction,
    KnownNumber CoefficientA, KnownNumber CoefficientB, KnownNumber MinimumRate, KnownNumber MaximumRate);
public sealed record DefenseStats(KnownNumber Fixed, KnownNumber Percent, KnownNumber PenetrationPercent);
public sealed record SeriesStats(KnownNumber Attacker, KnownNumber Target);
public sealed record CriticalStats(KnownNumber ChanceAddA, KnownNumber ChanceAddB, KnownNumber ChanceReduction,
    KnownNumber DamageAddA, KnownNumber DamageAddB, KnownNumber DamageReduction);
public sealed record DestinyStats(KnownNumber AttackerBonus, KnownNumber TargetReduction);
public sealed record CallerStats(KnownNumber GroupPercent, KnownNumber CallerPercent, KnownNumber CallerFlat);
public sealed record DamageInput(PhysicalDamageDomain Domain, AttackStats Attack, HitStats Hit,
    DefenseStats Defense, SeriesStats Series, CriticalStats Critical, DestinyStats Destiny,
    CallerStats Caller, KnownNumber TargetHp);

// The caller supplies a separate nonnegative external integer only when an unequal pair is sampled.
// This component never obtains randomness, owns a native libc stream, or advances persistent state.
public readonly record struct RandomInput(uint ProbabilitySeed, int? ExternalAttackDraw);
public sealed record ProbabilityStep(string Stage, uint SeedBefore, uint SeedAfter, int Draw, int Threshold, bool Passed);
public sealed record InputTrace(string Name, int Value, InputOrigin Origin, string Evidence);
public sealed record SettlementTrace(int Attack, int PreDefense, int FixedDefenseAfterPenetration,
    int PercentageDefense, int TotalDefense, int AppliedDefense, long AfterDefense, int SeriesFactor,
    long AfterSeries, int CriticalChance, int CriticalBonus, long AfterCritical, int DestinyPerThousand,
    long AfterDestiny, long AfterMinimum);
public enum DamageOutcome { Rejected, Miss, Hit }
public sealed record DamageResolution(DamageOutcome Outcome, string Code, uint SeedBefore, uint SeedAfter,
    int ProbabilityDraws, int ExternalDraws, int? ExternalDrawUsed, int? HitRate, int? SampledAttack,
    int Damage, int? HpBefore, int? HpAfter, ImmutableArray<InputTrace> Inputs,
    ImmutableArray<ProbabilityStep> ProbabilityTrace, SettlementTrace? Settlement)
{
    public bool Accepted => Outcome != DamageOutcome.Rejected;
    // Accepted means arithmetic resolved, never that an authority gate or durable commit succeeded.
}
