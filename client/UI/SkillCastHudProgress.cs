using Jianxia2.Shared;

namespace Jianxia2.Client.UI;

/// <summary>Presentation-only progress projected from a server-owned active cast.</summary>
public readonly record struct SkillCastHudProgress(int SkillId, long DurationMs, long RemainingMs)
{
    public float Fraction => DurationMs <= 0 ? 0 : (float)Math.Clamp(1d - RemainingMs / (double)DurationMs, 0d, 1d);
    public string Label => RemainingMs > 0
        ? $"施放 {Math.Ceiling(RemainingMs / 100d) / 10:0.0}"
        : "等待命中";

    public static bool TryCreate(ActiveSkillState? state, long estimatedServerTimeMs, out SkillCastHudProgress progress)
    {
        progress = default;
        if (state is null || state.PendingCastId.Length == 0 || state.PendingImpactAtMs <= 0)
            return false;

        var accepted = state.Events.LastOrDefault(e => e.CastId == state.PendingCastId && e.Kind == "Cast");
        if (accepted is null || accepted.RootSkillId <= 0 || accepted.ServerTimeMs <= 0 ||
            state.PendingImpactAtMs <= accepted.ServerTimeMs)
            return false;

        long duration = state.PendingImpactAtMs - accepted.ServerTimeMs;
        long remaining = Math.Clamp(state.PendingImpactAtMs - estimatedServerTimeMs, 0, duration);
        progress = new(accepted.RootSkillId, duration, remaining);
        return true;
    }
}
