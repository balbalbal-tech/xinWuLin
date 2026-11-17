using Jianxia2.Shared;

namespace Jianxia2.Client;

/// <summary>Accepts the one source-bound native basic-attack animation receipt.</summary>
internal static class NativeCombatCastAnimationAdmission
{
    internal const string SourceClip = "act_d1_m1";
    internal const uint SourceSpellId = 11017;

    internal static bool CanPlay(NativeCombatEvent value, long afterSequence, uint actorGeneration,
        uint targetGeneration, long serverNowUnixMs, out double elapsedSeconds, out double remainingSeconds)
    {
        elapsedSeconds = remainingSeconds = 0;
        if (value is null || value.Kind != "cast" || value.Sequence <= afterSequence || value.Sequence <= 0 ||
            value.ActorKind != "player" || value.ActorId == 0 || value.ActorGeneration == 0 ||
            value.ActorGeneration != actorGeneration || value.TargetKind != "monster" || value.TargetId == 0 ||
            value.TargetGeneration == 0 || value.TargetGeneration != targetGeneration ||
            value.SourceSpellId != SourceSpellId || value.Animation != SourceClip || value.AtUnixMs < 0 ||
            value.ImpactAtUnixMs < value.AtUnixMs || value.EndsAtUnixMs < value.ImpactAtUnixMs ||
            serverNowUnixMs < value.AtUnixMs || serverNowUnixMs >= value.EndsAtUnixMs ||
            value.ImpactAtUnixMs - value.AtUnixMs != 500 || value.EndsAtUnixMs - value.AtUnixMs != 1000)
            return false;

        elapsedSeconds = (serverNowUnixMs - value.AtUnixMs) / 1000d;
        remainingSeconds = (value.EndsAtUnixMs - serverNowUnixMs) / 1000d;
        return true;
    }
}
