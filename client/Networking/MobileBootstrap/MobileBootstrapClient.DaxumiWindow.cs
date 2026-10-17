using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public readonly record struct MobileCombatDaxumiWindowSnapshot(bool Known, long RemainingMs);

public sealed partial class MobileBootstrapClient
{
    private bool _daxumiWindowKnown;
    private long _daxumiWindowServerTime, _daxumiWindowUntil, _daxumiWindowObservedAt, _daxumiWindowRevision;
    private int _daxumiWindowGeneration;
    private string _daxumiWindowMovement = "";

    // NEW practice window only. A 38 receipt, local animation, or elapsed local
    // cast duration cannot open it. This estimate can only expire a server grant.
    public MobileCombatDaxumiWindowSnapshot CombatDaxumiWindow
    {
        get
        {
            if (!CanUseCombatDaxumi || !CanMutateLivingHero || !_daxumiWindowKnown) return default;
            long elapsed = Math.Max(0, _milliseconds() - _daxumiWindowObservedAt);
            return new(true, Math.Max(0, Math.Max(0, _daxumiWindowUntil - _daxumiWindowServerTime) - elapsed));
        }
    }
    private void ValidateCombatDaxumiWindow(OrdinaryCombatState state)
    {
        bool accepted = EnableCombatDaxumi && _combatDaxumiAccepted;
        if (accepted != state.DaxumiAvailableUntilUnixMs.HasValue)
            throw new InvalidDataException("mobile_combat_daxumi_window_capability");
        if (state.DaxumiAvailableUntilUnixMs is not { } until) return;
        if (until < 0 || until > 0 && (state.Combat is not { ServerTimeMs: >= 0 } combat ||
            until > combat.ServerTimeMs && until - combat.ServerTimeMs > 4000))
            throw new InvalidDataException("mobile_combat_daxumi_window_time");
    }
    private void ObserveCombatDaxumiWindow(OrdinaryCombatState? state)
    {
        if (!EnableCombatDaxumi || !_combatDaxumiAccepted || state is not
            { Enabled: true, Saved: true, Code: "", DaxumiAvailableUntilUnixMs: { } until,
              Combat: { Enabled: true, Saved: true, ServerTimeMs: >= 0 } combat })
        { ClearCombatDaxumiWindow(); return; }
        if (_daxumiWindowGeneration != state.Generation || _daxumiWindowMovement != state.MovementSession)
            ClearCombatDaxumiWindow();
        if (_daxumiWindowKnown && (combat.Revision < _daxumiWindowRevision ||
            combat.ServerTimeMs < _daxumiWindowServerTime ||
            combat.Revision == _daxumiWindowRevision && combat.ServerTimeMs == _daxumiWindowServerTime && until == _daxumiWindowUntil)) return;
        _daxumiWindowGeneration = state.Generation; _daxumiWindowMovement = state.MovementSession;
        _daxumiWindowRevision = combat.Revision; _daxumiWindowServerTime = combat.ServerTimeMs;
        _daxumiWindowUntil = until; _daxumiWindowObservedAt = _milliseconds(); _daxumiWindowKnown = true;
    }
    private void ClearCombatDaxumiWindow()
    {
        _daxumiWindowKnown = false; _daxumiWindowGeneration = 0; _daxumiWindowMovement = "";
        _daxumiWindowRevision = _daxumiWindowServerTime = _daxumiWindowUntil = _daxumiWindowObservedAt = 0;
    }
}
