using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
using Jianxia2.Shared;

namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private sealed record MobileTumoSelection(MobileBootstrapClient Owner, New_OrdinaryRenderScope Scope,
        New_OrdinaryObject Entry, object Creation, object Death);
    private readonly SourceClickGesture _mobileTumoClick = new();
    private MobileTumoSelection? _mobileTumoPressed, _mobileTumoReleased, _mobileTumoSelected;
    private Vector2 _mobileTumoReleasePosition;
    private MobileBootstrapClient? _mobileTumoUiOwner;
    private New_OrdinaryRenderScope? _mobileTumoUiScope;
    private MobileHeroPresentation? _mobileTumoUiHero;
    private object _mobileTumoUiIdentity = new();
    private string _mobileTumoLastError = "";
    private int _mobileBladeSelectedDisplayId; //0 is no selection, never a cast fallback.

    private void InitializeMobileTumoDemoUi()
    {
        _ui.MobileTumoDemoRequested += CastMobileTumoDemo;
        _ui.MobileTumoDemoSelectionRequested += SelectMobileBladeAction;
        _ui.MobileTumoDemoRefreshRequested += RefreshMobileTumoDemo;
    }
    private bool MobileTumoOwnerCurrent(MobileBootstrapClient? owner) => _mobileBladeActionDemoEnabled &&
        MobileBootstrapEnabled && !_worldProfileRejected && !_mobileExiting && !_leaving && !_logoutPending &&
        _ui.Page == "adventure" && owner is { Phase: MobileBootstrapPhase.InMap } && ReferenceEquals(owner, _mobile) &&
        owner.CanUseBladeActionDemo && owner.Connection.Connected && _adventure.HeroReady;
    private bool MobileTumoInputReady => MobileTumoOwnerCurrent(_mobile) && !MobileHeroActionsBlocked && !_ui.ModalOpen && !_ui.TextFocused;
    private void CancelMobileTumoGesture()
    { _mobileTumoClick.Cancel(); _mobileTumoPressed = _mobileTumoReleased = null; }
    private void ResetMobileTumoDemoUi()
    {
        CancelMobileTumoGesture(); _mobileTumoSelected = null;
        _mobileTumoUiOwner = null; _mobileTumoUiScope = null; _mobileTumoUiHero = null;
        _mobileTumoUiIdentity = new(); _mobileTumoLastError = ""; _mobileBladeSelectedDisplayId = 0;
        _ui?.ResetMobileTumoDemo(); _adventure?.ClearMobileTumoDemoVisual(); _adventure?.ClearMobileTumoDemoTarget();
    }
    private bool MobileTumoSelectionCurrent(MobileTumoSelection value) => MobileTumoOwnerCurrent(value.Owner) &&
        ReferenceEquals(value.Owner.OrdinaryScope, value.Scope) && value.Scope.Current(value.Entry) &&
        ReferenceEquals(value.Entry.CreationIdentity, value.Creation) && ReferenceEquals(value.Entry.DeathIdentity, value.Death) &&
        value.Owner.IsBladeActionDemoTarget(value.Entry);
    private MobileTumoDemoView BuildMobileTumoView(MobileBootstrapClient owner)
    {
        var state = owner.BladeActionDemoState;
        bool source = state is { Enabled: true, Saved: true } && state.PolicyId == MobileBladeActionContract.PolicyId &&
            state.ActionCatalogVersion == MobileBladeActionContract.ActionCatalogVersion && MobileBladeActionContract.IsCatalogShapeValid(state.Definitions);
        var definitions = source ? state!.Definitions : Array.Empty<MobileBladeActionDefinition>();
        if (!definitions.Any(d => d.DisplaySkillId == _mobileBladeSelectedDisplayId)) _mobileBladeSelectedDisplayId = 0;
        var selected = _mobileTumoSelected;
        bool current = selected is not null && MobileTumoSelectionCurrent(selected);
        return new(source, definitions, _mobileBladeSelectedDisplayId, state?.PendingDefinitionId ?? "", owner.Presentation.CurrentMp,
            state?.Weapon?.Known == true, state?.Weapon?.Approved == true,
            state?.TargetKnown == true, current, current ? selected!.Scope.Project(selected.Entry).Name : "",
            owner.BladeActionDemoPending, current && owner.CanCastBladeActionDemo(selected!.Entry, _mobileBladeSelectedDisplayId),
            MobileTumoDemoView.ServerReason(owner.BladeActionDemoError, state?.Status, state?.Code));
    }
    private void ProcessMobileTumoDemoUi()
    {
        if (!_mobileBladeActionDemoEnabled) return;
        if (!MobileTumoOwnerCurrent(_mobile) || _mobile is not { OrdinaryScope: { } scope } owner || owner.Presentation.Hero is not { } hero)
        { ResetMobileTumoDemoUi(); return; }
        if (!ReferenceEquals(_mobileTumoUiOwner, owner) || !ReferenceEquals(_mobileTumoUiScope, scope) || !ReferenceEquals(_mobileTumoUiHero, hero))
        {
            ResetMobileTumoDemoUi(); _mobileTumoUiOwner = owner; _mobileTumoUiScope = scope; _mobileTumoUiHero = hero;
            // One scoped read on entry. Never repeat an unknown write or poll.
            owner.RequestBladeActionDemoState();
        }
        // Receipt rendering owns the captured cast root. Current UI selection
        // is deliberately not passed to it and cannot retarget a held action.
        _adventure.ProcessMobileTumoDemo(owner);
        if (_mobileTumoSelected is { } selected && !MobileTumoSelectionCurrent(selected))
        { CancelMobileTumoGesture(); _mobileTumoSelected = null; _adventure.ClearMobileTumoDemoTarget(); }
        _ui.ObserveMobileTumoDemo(_mobileTumoUiIdentity, BuildMobileTumoView(owner));
        string error = owner.BladeActionDemoError ?? "";
        if (error != _mobileTumoLastError)
        {
            _mobileTumoLastError = error;
            if (error.Length != 0) _ui.SetAdventureNotice(MobileTumoDemoView.ServerReason(error, null, null), prominent: true);
        }
    }
    private void RefreshMobileTumoDemo()
    {
        if (MobileTumoOwnerCurrent(_mobile) && _mobile is { } owner)
            owner.RequestBladeActionDemoState();
    }
    private void SelectMobileBladeAction(int displaySkillId)
    {
        if (!MobileTumoOwnerCurrent(_mobile) || _mobile is not { } owner || !_ui.MobileTumoDemoOpen) return;
        var state = BuildMobileTumoView(owner);
        if (!state.SourceKnown || !state.Definitions.Any(d => d.DisplaySkillId == displaySkillId)) return;
        _mobileBladeSelectedDisplayId = displaySkillId;
        // Local next-cast choice only. It never changes an accepted networking root.
        _ui.ObserveMobileTumoDemo(_mobileTumoUiIdentity, BuildMobileTumoView(owner));
    }
    private void CastMobileTumoDemo(int displaySkillId)
    {
        if (!MobileTumoInputReady || _mobile is not { } owner) return;
        var view = BuildMobileTumoView(owner);
        if (displaySkillId != _mobileBladeSelectedDisplayId || !view.Ready || _mobileTumoSelected is not { } selected || !MobileTumoSelectionCurrent(selected))
        { _ui.SetAdventureNotice(view.Reason, prominent: true); return; }
        string notice = owner.TryCastBladeActionDemo(selected.Entry, displaySkillId) ? "已提交一次" + view.Name + "动作演示，等待服务器确认；不会自动重发。" :
            MobileTumoDemoView.ServerReason(owner.BladeActionDemoError, owner.BladeActionDemoState?.Status, owner.BladeActionDemoState?.Code);
        _ui.SetAdventureNotice(notice, prominent: true);
        _ui.ObserveMobileTumoDemo(_mobileTumoUiIdentity, BuildMobileTumoView(owner));
    }
    private void ObserveMobileTumoDemoInput(InputEvent input)
    {
        if (!MobileTumoInputReady || input is InputEventKey { Pressed: true, Keycode: Key.Escape })
        { CancelMobileTumoGesture(); return; }
        _mobileTumoClick.Observe(input, GetViewport().GetScreenTransform());
        if (input is InputEventMouseButton mouse && SourceClickGesture.IsPointerOverGui(GetViewport(), mouse.Position)) CancelMobileTumoGesture();
    }
    private bool MobileTumoDemoInput(InputEvent input)
    {
        if (!_mobileBladeActionDemoEnabled) return false;
        if (input is InputEventKey { Pressed: true, Echo: false } key && !_ui.TextFocused)
        {
            if ((key.Keycode == Key.K || key.Keycode == Key.Escape) && _ui.MobileTumoDemoOpen)
            { _ui.CloseMobileTumoDemo(); GetViewport().SetInputAsHandled(); return true; }
            if (MobileTumoInputReady && (key.Keycode == Key.K ? _ui.ToggleMobileTumoDemo() :
                key.Keycode == Key.Key1 && _ui.HandleMobileTumoDemoShortcut()))
            { GetViewport().SetInputAsHandled(); return true; }
        }
        if (!MobileTumoInputReady) { CancelMobileTumoGesture(); return false; }
        if (input is not InputEventMouseButton { ButtonIndex: MouseButton.Left } mouse) return false;
        if (SourceClickGesture.IsPointerOverGui(GetViewport(), mouse.Position)) { CancelMobileTumoGesture(); return false; }
        if (mouse.Pressed)
        {
            CancelMobileTumoGesture();
            var target = _adventure.PickMobileNpc(mouse.Position, false);
            if (target is null || _mobile is not { OrdinaryScope: { } scope } owner || !owner.IsBladeActionDemoTarget(target)) return false;
            var selected = new MobileTumoSelection(owner, scope, target, target.CreationIdentity, target.DeathIdentity);
            if (!MobileTumoSelectionCurrent(selected)) return false;
            CancelMobileNpcInput(); CancelMobileNpcApproach(); _mobileTumoPressed = selected;
            _mobileTumoClick.Begin(mouse, GetViewport().GetScreenTransform()); GetViewport().SetInputAsHandled(); return true;
        }
        var pressed = _mobileTumoPressed; _mobileTumoPressed = null;
        if (pressed is null) return false;
        if (_mobileTumoClick.TryRelease(mouse) && MobileTumoSelectionCurrent(pressed) && ReferenceEquals(_adventure.PickMobileNpc(mouse.Position, false), pressed.Entry))
        { _mobileTumoReleased = pressed; _mobileTumoReleasePosition = mouse.Position; }
        GetViewport().SetInputAsHandled(); return true;
    }
    private void ProcessMobileTumoDemoTarget()
    {
        if (!_mobileBladeActionDemoEnabled) return;
        var released = _mobileTumoReleased; _mobileTumoReleased = null;
        if (released is not null && MobileTumoInputReady && MobileTumoSelectionCurrent(released) &&
            !SourceClickGesture.IsPointerOverGui(GetViewport(), _mobileTumoReleasePosition) &&
            ReferenceEquals(_adventure.PickMobileNpc(_mobileTumoReleasePosition, true), released.Entry))
        {
            _mobileTumoSelected = released;
            _ui.SetAdventureNotice("已选中" + released.Scope.Project(released.Entry).Name + "。先K选择刀法，再点击快捷1或按1提交一次动作演示。", prominent: true);
        }
        if (_mobileTumoSelected is { } current && MobileTumoSelectionCurrent(current))
            _adventure.SyncMobileTumoDemoTarget(current.Scope, current.Entry, current);
        else { _mobileTumoSelected = null; _adventure?.ClearMobileTumoDemoTarget(); }
    }
}
