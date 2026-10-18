using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private sealed record MobileRemoteSelection(MobileBootstrapClient Owner, New_OrdinaryRenderScope Scope,
        New_OrdinaryObject Entry, object Creation, object Death);
    private readonly SourceClickGesture _mobileRemoteClick = new();
    private MobileRemoteSelection? _mobileRemotePressed, _mobileRemoteReleased, _mobileRemoteChosen;
    private Vector2 _mobileRemoteReleasePosition;

    private bool MobileRemoteInputReady => MobileBootstrapEnabled && !_worldProfileRejected &&
        !_mobileExiting && !_leaving && !_logoutPending && !_ui.ModalOpen && _ui.Page == "adventure" &&
        _mobile is { Phase: MobileBootstrapPhase.InMap, RemotePlayerScope: { } scope } owner &&
        owner.Connection.Connected && scope.Registry.Active && _adventure.HeroReady;

    private bool MobileRemoteSelectionCurrent(MobileRemoteSelection selected) =>
        MobileBootstrapEnabled && !_worldProfileRejected && !_mobileExiting && !_leaving && !_logoutPending &&
        _ui.Page == "adventure" && ReferenceEquals(_mobile, selected.Owner) &&
        selected.Owner.Phase == MobileBootstrapPhase.InMap && selected.Owner.Connection.Connected &&
        ReferenceEquals(selected.Owner.RemotePlayerScope, selected.Scope) && selected.Scope.Current(selected.Entry) &&
        selected.Entry.Guid.TypeId == 11 && selected.Entry.Guid != selected.Scope.Hero &&
        ReferenceEquals(selected.Entry.CreationIdentity, selected.Creation) &&
        ReferenceEquals(selected.Entry.DeathIdentity, selected.Death) && !selected.Entry.Snapshot().Body.Unit.IsDead;

    private void CancelMobileRemoteGesture()
    { _mobileRemoteClick.Cancel(); _mobileRemotePressed = _mobileRemoteReleased = null; }

    private void ClearMobileRemotePlayerSelection()
    { CancelMobileRemoteGesture(); _mobileRemoteChosen = null; _adventure?.ClearMobileRemotePlayerVisualSelection(); _ui?.ClearMobileRemotePlayer(); }

    private void ObserveMobileRemotePlayerInput(InputEvent e)
    {
        if (!MobileRemoteInputReady || e is InputEventKey { Pressed: true, Keycode: Key.Escape })
        { CancelMobileRemoteGesture(); return; }
        _mobileRemoteClick.Observe(e, GetViewport().GetScreenTransform());
        if (e is InputEventMouseButton mouse && SourceClickGesture.IsPointerOverGui(GetViewport(), mouse.Position))
            CancelMobileRemoteGesture();
    }

    private bool MobileRemotePlayerInput(InputEvent e)
    {
        if (!MobileRemoteInputReady) { CancelMobileRemoteGesture(); return false; }
        if (e is not InputEventMouseButton { ButtonIndex: MouseButton.Left } mouse) return false;
        if (SourceClickGesture.IsPointerOverGui(GetViewport(), mouse.Position))
        { CancelMobileRemoteGesture(); return false; }
        if (mouse.Pressed)
        {
            CancelMobileRemoteGesture();
            var target = _adventure.PickMobileRemotePlayer(mouse.Position, false);
            if (target is null || _mobile is not { RemotePlayerScope: { } scope } owner ||
                !scope.Current(target) || target.Guid.TypeId != 11 || target.Guid == scope.Hero || target.Snapshot().Body.Unit.IsDead)
            { ClearMobileRemotePlayerSelection(); return false; }
            CancelMobileNpcInput(); CancelMobileNpcApproach();
            _mobileNpcChosen = null; _mobileNpcChosenDeath = null; _adventure.ClearMobileNpcVisualSelection();
            _mobileRemotePressed = new(owner, scope, target, target.CreationIdentity, target.DeathIdentity);
            _mobileRemoteClick.Begin(mouse, GetViewport().GetScreenTransform());
            GetViewport().SetInputAsHandled(); return true;
        }
        var selected = _mobileRemotePressed; _mobileRemotePressed = null;
        if (selected is null) return false;
        if (_mobileRemoteClick.TryRelease(mouse) && MobileRemoteSelectionCurrent(selected) &&
            ReferenceEquals(_adventure.PickMobileRemotePlayer(mouse.Position, false), selected.Entry))
        { _mobileRemoteReleased = selected; _mobileRemoteReleasePosition = mouse.Position; }
        GetViewport().SetInputAsHandled(); return true;
    }

    private void ProcessMobileRemotePlayerSelection()
    {
        var released = _mobileRemoteReleased; _mobileRemoteReleased = null;
        if (released is not null && MobileRemoteInputReady && MobileRemoteSelectionCurrent(released) &&
            !SourceClickGesture.IsPointerOverGui(GetViewport(), _mobileRemoteReleasePosition) &&
            ReferenceEquals(_adventure.PickMobileRemotePlayer(_mobileRemoteReleasePosition, true), released.Entry))
            _mobileRemoteChosen = released;
        var selected = _mobileRemoteChosen;
        if (selected is null || !MobileRemoteSelectionCurrent(selected) ||
            !_adventure.MobileRemotePlayerInSourceRange(selected.Scope, selected.Entry))
        { _mobileRemoteChosen = null; _adventure.ClearMobileRemotePlayerVisualSelection(); _ui?.ClearMobileRemotePlayer(); return; }
        var projection = selected.Scope.Project(selected.Entry);
        if (projection.Dead || projection.Health64 == 0)
        { ClearMobileRemotePlayerSelection(); return; }
        // NEW live snapshot refresh: original SecondHeadForm only rereads Level
        // on OnReset; its attribute listener handles HP/MP, not slot4 Level.
        _adventure.SyncMobileRemotePlayerVisualSelection(selected.Scope, selected.Entry, selected);
        _ui.ObserveMobileRemotePlayer(projection);
    }
}
