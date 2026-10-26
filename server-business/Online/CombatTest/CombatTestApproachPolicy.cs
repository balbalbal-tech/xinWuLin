using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTestMap;

namespace Jianxia2.BusinessHost.CombatTest;

// Explicit NEW discrete test positioning. No natural AI, speed/heading/animation,
// source coordinate equivalence, attack selection or RNG is claimed.
internal sealed record CombatTestApproachRules
{
    internal const string Identity = "new-test-discrete-approach-v1";
    internal const int MaximumHistoryMoves = 64;
    public string PolicyId { get; init; } = Identity;
    public int IntervalMs { get; init; } = 2000;
    public int MaximumMovesPerEpoch { get; init; } = 16;
    // Distances use the existing NEW map's projected XZ units, NOT metres.
    public double TriggerDistance { get; init; } = 8;
    public double StopDistance { get; init; } = .5;
    public double MaximumStep { get; init; } = .5;
    public double BirthTether { get; init; } = 12;
    internal void Validate()
    {
        if (PolicyId != Identity || IntervalMs is <2000 or >60000 || MaximumMovesPerEpoch is <1 or >32 ||
            !double.IsFinite(TriggerDistance) || !double.IsFinite(StopDistance) ||
            !double.IsFinite(MaximumStep) || !double.IsFinite(BirthTether) ||
            TriggerDistance is <1 or >12 || StopDistance is <.25 or >2 || StopDistance >= TriggerDistance ||
            MaximumStep is <.05 or >1 || BirthTether is <1 or >12)
            throw new InvalidDataException("combat_test_approach_rules_domain");
    }

    internal bool AllowsStep(int historyCount, int epochCount, long now, long last)
    {
        return historyCount is >=0 and <MaximumHistoryMoves && epochCount >=0 && epochCount < MaximumMovesPerEpoch &&
            last >=0 && now >=last && now <=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() && now-last >=IntervalMs;
    }

    // One bounded, directly visible nav segment. No wall crossing or implicit
    // pathfinding. Quantization that exceeds ANY bound produces no step.
    internal bool TryStep(CombatTestMapProfile navigation, AdventurePosition birth,
        AdventurePosition from, AdventurePosition serverObservedOwner, out AdventurePosition to)
    {
        to = default;
        if (!navigation.Contains(birth) || !navigation.Contains(from) || !navigation.Contains(serverObservedOwner)) return false;
        var start = CombatTestMapProfile.Project(from); var owner = CombatTestMapProfile.Project(serverObservedOwner);
        double distance = AdventureNavigation.Distance(start, owner);
        if (distance <= StopDistance || distance > TriggerDistance) return false;
        // Reserve below both caps before Q16/float projection. Final comparisons
        // remain strict; no tolerance can permit an overlong or too-close step.
        const double quantizationReserve = .0001;
        double amount = Math.Min(MaximumStep - quantizationReserve, distance - StopDistance - quantizationReserve);
        if (amount <= 0) return false;
        double fraction = amount / distance;
        if (!CombatTestMapProfile.TryQuantize(start.X + ((double)owner.X - start.X) * fraction,
            start.Z + ((double)owner.Z - start.Z) * fraction, out var candidate) || candidate == from ||
            !navigation.Contains(candidate) || !navigation.ContainsSegment(from, candidate)) return false;
        var end = CombatTestMapProfile.Project(candidate);
        double remaining = AdventureNavigation.Distance(end, owner);
        if (remaining >= distance || remaining < StopDistance || AdventureNavigation.Distance(start, end) > MaximumStep ||
            AdventureNavigation.Distance(CombatTestMapProfile.Project(birth), end) > BirthTether) return false;
        to = candidate; return true;
    }
}
