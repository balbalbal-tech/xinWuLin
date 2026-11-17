using Jianxia2.Shared;

namespace Jianxia2.Client;

/// <summary>Filters authoritative NEW native combat receipts before their UI-only rendering.</summary>
internal static class NativeCombatEventDisplayAdmission
{
    internal static bool CanDisplay(NativeCombatEvent value, long afterSequence,
        uint actorGeneration, uint targetGeneration)
    {
        if (value is null || value.Sequence <= afterSequence || value.Sequence <= 0 ||
            value.AtUnixMs < 0 || value.ImpactAtUnixMs < value.AtUnixMs ||
            value.EndsAtUnixMs < value.ImpactAtUnixMs ||
            value.ActorKind is not ("player" or "monster") || value.ActorId == 0 || value.ActorGeneration == 0 ||
            value.TargetKind is not ("player" or "monster") || value.TargetId == 0 || value.TargetGeneration == 0 ||
            value.ActorGeneration != actorGeneration || value.TargetGeneration != targetGeneration)
            return false;

        return value.Kind switch
        {
            "hit" => value.Damage is > 0 and <= 1_000_000,
            "miss" => value.Damage == 0,
            _ => false
        };
    }
}
