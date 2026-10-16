using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileNpcSelection? _mobileNpcChosen;
    private object? _mobileNpcChosenDeath;
    private void SyncMobileNpcVisualSelection()
    {
        // Unlike input admission, an already chosen target survives an open UI.
        if (_mobileNpcChosen is not { } selected || !MobileNpcTargetSupported(selected.Owner, selected.Entry) ||
            _mobileExiting || _leaving || _logoutPending || !ReferenceEquals(_mobile, selected.Owner) ||
            selected.Owner.Phase != MobileBootstrapPhase.InMap || !selected.Owner.Connection.Connected ||
            !ReferenceEquals(selected.Owner.OrdinaryScope, selected.Scope) || !selected.Scope.Current(selected.Entry) ||
            !ReferenceEquals(selected.Entry.CreationIdentity, selected.Creation) ||
            !ReferenceEquals(selected.Entry.DeathIdentity, _mobileNpcChosenDeath) || selected.Entry.Snapshot().Body.Unit.IsDead)
        { _mobileNpcChosen = null; _mobileNpcChosenDeath = null; _adventure?.ClearMobileNpcVisualSelection(); return; }
        _adventure.SyncMobileNpcVisualSelection(selected.Scope, selected.Entry, selected);
    }
}
