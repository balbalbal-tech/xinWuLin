using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// A display/input estimate of a confirmed server deadline, never a cast grant.
public readonly record struct MobileBladeCooldownSnapshot(bool Known, bool ClockValid, long RemainingMs, int DurationMs);

public sealed partial class MobileBootstrapClient
{
    private sealed record BladeCooldownProjection(long Deadline, long ServerTime, long Remaining, long SampleAt);
    private readonly Dictionary<string, BladeCooldownProjection> _bladeCooldowns = [];
    private bool _bladeCooldownClockValid;
    private long _bladeCooldownLocalHighWater;
    private long BladeCooldownNow() => _bladeCooldownLocalHighWater = Math.Max(_bladeCooldownLocalHighWater, _milliseconds());
    public MobileBladeCooldownSnapshot BladeCooldownFor(int displaySkillId)
    {
        if (!CanUseBladeRootPresentation || BladeDefinition(displaySkillId) is not { Cooldown: { } policy } definition ||
            !_bladeCooldowns.TryGetValue(definition.DefinitionId, out var value)) return default;
        long elapsed = BladeCooldownNow() - value.SampleAt;
        return new(true, _bladeCooldownClockValid, elapsed >= value.Remaining ? 0 : value.Remaining - elapsed, policy.DurationMs);
    }
    private bool BladeCooldownReady(int displaySkillId) => !BladeRootMode ||
        BladeCooldownFor(displaySkillId) is { Known: true, ClockValid: true, RemainingMs: 0 };
    private static bool TumoCooldownStateShapeValid(MobileTumoDemoState state, bool root) => root
        ? MobileBladeCooldownContract.IsSnapshotValid(state.Definitions, state.Cooldowns, state.CooldownClockValid, state.ServerTimeMs) &&
            (state.CooldownClockValid == true || !state.Available) &&
            (state.Status != "clock_unavailable" || state.CooldownClockValid == false)
        : state.Status != "clock_unavailable" && state.Cooldowns is null && state.CooldownClockValid is null &&
            state.Definitions is not null && state.Definitions.All(d => d is not null && d.Cooldown is null);
    private void ObserveBladeCooldownState(MobileTumoDemoState state)
    {
        if (!BladeRootMode) return;
        // Caller has validated identity/catalog and a strictly newer StateSequence.
        // UTC is allowed to move backwards, even while ClockValid remains true.
        // Accepted deadlines cannot regress within this scope; cancel/followup
        // neither erase nor replace them. Retiring the owner clears the cache.
        foreach (var value in state.Cooldowns!)
            if (_bladeCooldowns.TryGetValue(value.DefinitionId, out var previous) && value.ReadyAtMs < previous.Deadline)
                throw new InvalidDataException("mobile_blade_cooldown_deadline_regression");
        long now = BladeCooldownNow();
        foreach (var value in state.Cooldowns!)
        {
            if (_bladeCooldowns.TryGetValue(value.DefinitionId, out var previous) &&
                previous.Deadline == value.ReadyAtMs && previous.ServerTime == state.ServerTimeMs) continue;
            _bladeCooldowns[value.DefinitionId] = new(value.ReadyAtMs, state.ServerTimeMs,
                MobileBladeCooldownContract.RemainingMilliseconds(value, state.ServerTimeMs), now);
        }
        _bladeCooldownClockValid = state.CooldownClockValid == true;
    }
    private void ClearBladeCooldownState()
    { _bladeCooldowns.Clear(); _bladeCooldownClockValid = false; _bladeCooldownLocalHighWater = 0; }
}
