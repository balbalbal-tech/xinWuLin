using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private readonly SourceClickGesture _mobileNpcClick = new();
    private sealed record MobileNpcSelection(MobileBootstrapClient Owner, New_OrdinaryRenderScope Scope,
        New_OrdinaryObject Entry, object Creation);
    private MobileNpcSelection? _mobileNpcPressed, _mobileNpcReleased;
    private Vector2 _mobileNpcReleasePosition;
    private bool MobileNpcInputReady => MobileBootstrapEnabled && !_worldProfileRejected && _mobileNpcDialogueEnabled &&
        !_mobileExiting && !_leaving && !_logoutPending && !_ui.ModalOpen && _ui.Page == "adventure" &&
        _mobile is { EnableNpcDialogue: true, Phase: MobileBootstrapPhase.InMap } && _adventure.HeroReady;

    private bool MobileNpcSelectionCurrent(MobileNpcSelection value) => MobileNpcInputReady &&
        ReferenceEquals(_mobile, value.Owner) && ReferenceEquals(value.Owner.OrdinaryScope, value.Scope) &&
        value.Scope.Current(value.Entry) && ReferenceEquals(value.Entry.CreationIdentity, value.Creation);

    private void CancelMobileNpcInput()
    { _mobileNpcClick.Cancel(); _mobileNpcPressed = _mobileNpcReleased = null; }

    private void ObserveMobileNpcInput(InputEvent e)
    {
        if (!MobileNpcInputReady || e is InputEventKey { Pressed: true, Keycode: Key.Escape })
        { CancelMobileNpcInput(); return; }
        _mobileNpcClick.Observe(e, GetViewport().GetScreenTransform());
        if (e is InputEventMouseButton mouse && SourceClickGesture.IsPointerOverGui(GetViewport(), mouse.Position))
            CancelMobileNpcInput();
    }

    private bool MobileNpcInput(InputEvent e)
    {
        // NEW test-profile protection: an open NPC form owns Escape locally.
        // No exit option, RPC or character-leave is synthesized.
        if (_mobileNpcDialogueEnabled && _ui.MobileNpcMenuOpen &&
            e is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape })
        { CancelMobileNpcInput(); _ui.CloseMobileNpcMenu(); GetViewport().SetInputAsHandled(); return true; }
        if (!MobileNpcInputReady) { CancelMobileNpcInput(); return false; }
        if (e is not InputEventMouseButton { ButtonIndex: MouseButton.Left } mouse) return false;
        if (SourceClickGesture.IsPointerOverGui(GetViewport(), mouse.Position))
        { CancelMobileNpcInput(); return true; }
        if (mouse.Pressed)
        {
            CancelMobileNpcInput();
            var target = _adventure.PickMobileNpc(mouse.Position, false);
            if (target is null || target.Guid != ObjGuid.Create(24860, 10) || _mobile?.OrdinaryScope is not { } scope || !scope.Current(target)) return false;
            _mobileNpcPressed = new(_mobile, scope, target, target.CreationIdentity);
            _mobileNpcClick.Begin(mouse, GetViewport().GetScreenTransform());
            GetViewport().SetInputAsHandled(); return true;
        }
        var selected = _mobileNpcPressed; _mobileNpcPressed = null;
        if (selected is null) return false;
        if (_mobileNpcClick.TryRelease(mouse) && MobileNpcSelectionCurrent(selected) &&
            ReferenceEquals(_adventure.PickMobileNpc(mouse.Position, false), selected.Entry))
        { _mobileNpcReleased = selected; _mobileNpcReleasePosition = mouse.Position; }
        GetViewport().SetInputAsHandled(); return true;
    }

    public override void _PhysicsProcess(double delta)
    {
        SyncMobileNpcVisualSelection();
        var selected = _mobileNpcReleased; _mobileNpcReleased = null;
        if (selected is null) return;
        if (!MobileNpcSelectionCurrent(selected) || SourceClickGesture.IsPointerOverGui(GetViewport(), _mobileNpcReleasePosition) ||
            !ReferenceEquals(_adventure.PickMobileNpc(_mobileNpcReleasePosition, true), selected.Entry)) return;
        _mobileNpcChosen = selected; _mobileNpcChosenDeath = selected.Entry.DeathIdentity; SyncMobileNpcVisualSelection();
        // Explicit selected-object request only. The facade owns SN/fence; server owns distance/state.
        bool sent = selected.Owner.TryRequestNpcMain(out _);
        GD.Print(sent ? "MOBILE_NPC_SELECTED request=241 uid=24860" : "MOBILE_NPC_SELECTED request_rejected_locally uid=24860");
    }
}
