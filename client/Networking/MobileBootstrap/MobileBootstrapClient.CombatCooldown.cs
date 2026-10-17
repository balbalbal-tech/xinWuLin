using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public readonly record struct MobileCombatCooldownSnapshot(bool Known, long RemainingMs, long DurationMs);

public sealed partial class MobileBootstrapClient
{
    private bool _combatCooldownKnown;
    private long _combatCooldownServerTime, _combatCooldownUntil, _combatCooldownObservedAt, _combatCooldownDuration;

    // NEW practice2431/2434/2435 fields, not original198/199. Both HUD and
    // request admission use this estimate of a server-supplied deadline.
    public MobileCombatCooldownSnapshot CombatPracticeCooldown
    {
        get
        {
            if (!CanUseCombatPractice || !_combatCooldownKnown) return default;
            long elapsed = Math.Max(0, _milliseconds() - _combatCooldownObservedAt);
            long received = Math.Max(0, _combatCooldownUntil - _combatCooldownServerTime);
            return new(true, Math.Max(0, received - elapsed), _combatCooldownDuration);
        }
    }

    private void ObserveCombatPracticeCooldown(OrdinaryCombatState? state)
    {
        if (state is not { Enabled: true, Saved: true, Code: "", Combat: { Enabled: true, Saved: true } combat })
        { ClearCombatPracticeCooldown(); return; }
        if (combat.ServerTimeMs < 0 || combat.CooldownUntilMs < 0)
            throw new InvalidDataException("mobile_combat_cooldown_time");
        // An older sample cannot shorten a newer deadline. An identical sample
        // must not restart the receipt clock and prolong the displayed cooldown.
        if (_combatCooldownKnown && (combat.ServerTimeMs < _combatCooldownServerTime ||
            combat.ServerTimeMs == _combatCooldownServerTime && combat.CooldownUntilMs == _combatCooldownUntil)) return;
        long remaining = Math.Max(0, combat.CooldownUntilMs - combat.ServerTimeMs);
        _combatCooldownDuration = _combatCooldownKnown && combat.CooldownUntilMs == _combatCooldownUntil
            ? Math.Max(_combatCooldownDuration, remaining) : remaining;
        _combatCooldownServerTime = combat.ServerTimeMs;
        _combatCooldownUntil = combat.CooldownUntilMs;
        _combatCooldownObservedAt = _milliseconds();
        _combatCooldownKnown = true;
    }

    private void ClearCombatPracticeCooldown()
    {
        _combatCooldownKnown = false;
        _combatCooldownServerTime = _combatCooldownUntil = _combatCooldownObservedAt = _combatCooldownDuration = 0;
    }
}
