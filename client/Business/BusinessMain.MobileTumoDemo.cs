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
    private string _mobileTumoLastError = "", _mobileGasRefillLastError = "";
    private int _mobileBladeSelectedDisplayId; //0 is no selection, never a cast fallback.

    private void InitializeMobileTumoDemoUi()
    {
        _ui.MobileTumoDemoRequested += CastMobileTumoDemo;
        _ui.MobileTumoDemoSelectionRequested += SelectMobileBladeAction;
        _ui.MobileTumoDemoRefreshRequested += RefreshMobileTumoDemo;
        _ui.MobileBladeGasRefillRequested += RefillMobileBladeTestGas;
    }
    private bool MobileBladeUiEnabled => _mobileBladeActionDemoEnabled || _mobileBladeRootCombatEnabled || _mobileBladeRootFieldEnabled || _mobileBladeRootEnduranceEnabled;
    private bool MobileBladeDamageUiEnabled => _mobileBladeRootCombatEnabled || _mobileBladeRootFieldEnabled || _mobileBladeRootEnduranceEnabled;
    private MobileTumoDemoState? MobileBladeState(MobileBootstrapClient owner) => _mobileBladeRootEnduranceEnabled ? owner.BladeRootEnduranceState : _mobileBladeRootFieldEnabled ? owner.BladeRootFieldState : _mobileBladeRootCombatEnabled ? owner.BladeRootCombatState : owner.BladeActionDemoState;
    private string? MobileBladeError(MobileBootstrapClient owner) => _mobileBladeRootEnduranceEnabled ? owner.BladeRootEnduranceError : _mobileBladeRootFieldEnabled ? owner.BladeRootFieldError : _mobileBladeRootCombatEnabled ? owner.BladeRootCombatError : owner.BladeActionDemoError;
    private bool MobileBladeTarget(MobileBootstrapClient owner, New_OrdinaryObject entry) => _mobileBladeRootEnduranceEnabled ? owner.IsBladeRootEnduranceTarget(entry) : _mobileBladeRootFieldEnabled ? owner.IsBladeRootFieldTarget(entry) : _mobileBladeRootCombatEnabled ? owner.IsBladeRootCombatTarget(entry) : owner.IsBladeActionDemoTarget(entry);
    private bool MobileBladeCanCast(MobileBootstrapClient owner, New_OrdinaryObject entry, int id) => _mobileBladeRootEnduranceEnabled ? owner.CanCastBladeRootEndurance(entry, id) : _mobileBladeRootFieldEnabled ? owner.CanCastBladeRootField(entry, id) : _mobileBladeRootCombatEnabled ? owner.CanCastBladeRootCombat(entry, id) : owner.CanCastBladeActionDemo(entry, id);
    private void RequestMobileBladeState(MobileBootstrapClient owner)
    { if (_mobileBladeRootEnduranceEnabled) owner.RequestBladeRootEnduranceState(); else if (_mobileBladeRootFieldEnabled) owner.RequestBladeRootFieldState(); else if (_mobileBladeRootCombatEnabled) owner.RequestBladeRootCombatState(); else owner.RequestBladeActionDemoState(); }
    private bool MobileTumoOwnerCurrent(MobileBootstrapClient? owner) => MobileBladeUiEnabled &&
        MobileBootstrapEnabled && !_worldProfileRejected && !_mobileExiting && !_leaving && !_logoutPending &&
        _ui.Page == "adventure" && owner is { Phase: MobileBootstrapPhase.InMap } && ReferenceEquals(owner, _mobile) &&
        (_mobileBladeRootEnduranceEnabled ? owner.CanUseBladeRootEndurance && !owner.CanUseBladeRootField && !owner.CanUseBladeRootCombat && !owner.CanUseBladeActionDemo :
         _mobileBladeRootFieldEnabled ? owner.CanUseBladeRootField && !owner.CanUseBladeRootEndurance && !owner.CanUseBladeRootCombat && !owner.CanUseBladeActionDemo :
         _mobileBladeRootCombatEnabled ? owner.CanUseBladeRootCombat && !owner.CanUseBladeRootEndurance && !owner.CanUseBladeRootField && !owner.CanUseBladeActionDemo :
         owner.CanUseBladeActionDemo && !owner.CanUseBladeRootEndurance && !owner.CanUseBladeRootField && !owner.CanUseBladeRootCombat) && owner.Connection.Connected && _adventure.HeroReady;
    private bool MobileTumoInputReady => MobileTumoOwnerCurrent(_mobile) && !MobileHeroActionsBlocked && !_ui.ModalOpen && !_ui.TextFocused;
    private void CancelMobileTumoGesture()
    { _mobileTumoClick.Cancel(); _mobileTumoPressed = _mobileTumoReleased = null; }
    private void ResetMobileTumoDemoUi()
    {
        CancelMobileTumoGesture(); _mobileTumoSelected = null;
        _mobileTumoUiOwner = null; _mobileTumoUiScope = null; _mobileTumoUiHero = null;
        _mobileTumoUiIdentity = new(); _mobileTumoLastError = _mobileGasRefillLastError = ""; _mobileBladeSelectedDisplayId = 0;
        _ui?.ResetMobileTumoDemo(); _adventure?.ClearMobileTumoDemoVisual(); _adventure?.ClearMobileTumoDemoTarget();
    }
    private bool MobileTumoSelectionCurrent(MobileTumoSelection value) => MobileTumoOwnerCurrent(value.Owner) &&
        ReferenceEquals(value.Owner.OrdinaryScope, value.Scope) && value.Scope.Current(value.Entry) &&
        ReferenceEquals(value.Entry.CreationIdentity, value.Creation) && ReferenceEquals(value.Entry.DeathIdentity, value.Death) &&
        MobileBladeTarget(value.Owner, value.Entry);
    private MobileTumoDemoView BuildMobileTumoView(MobileBootstrapClient owner)
    {
        var state = MobileBladeState(owner);
        bool source = state is { Enabled: true, Saved: true } && (_mobileBladeRootEnduranceEnabled ?
            state.PolicyId == MobileBladeRootEnduranceContract.PolicyId && state.ActionCatalogVersion == MobileBladeRootEnduranceContract.ActionCatalogVersion && MobileBladeRootEnduranceContract.IsCatalogShapeValid(state.Definitions) && MobileBladeRootEnduranceContract.IsTargetHealthValid(state.TargetHealth) :
            _mobileBladeRootFieldEnabled ?
            state.PolicyId == MobileBladeRootFieldContract.PolicyId && state.ActionCatalogVersion == MobileBladeRootFieldContract.ActionCatalogVersion && MobileBladeRootFieldContract.IsCatalogShapeValid(state.Definitions) && MobileBladeRootFieldContract.IsTargetsShapeValid(state.Targets) :
            _mobileBladeRootCombatEnabled ?
            state.PolicyId == MobileBladeRootCombatContract.PolicyId && state.ActionCatalogVersion == MobileBladeRootCombatContract.ActionCatalogVersion && MobileBladeRootCombatContract.IsCatalogShapeValid(state.Definitions) :
            state.PolicyId == MobileBladeActionContract.PolicyId && state.ActionCatalogVersion == MobileBladeActionContract.ActionCatalogVersion && MobileBladeActionContract.IsCatalogShapeValid(state.Definitions));
        var definitions = source ? state!.Definitions : Array.Empty<MobileBladeActionDefinition>();
        if (!definitions.Any(d => d.DisplaySkillId == _mobileBladeSelectedDisplayId)) _mobileBladeSelectedDisplayId = 0;
        var selectedDefinition = definitions.SingleOrDefault(d => d.DisplaySkillId == _mobileBladeSelectedDisplayId);
        bool weaponEligible = MobileBladeDamageUiEnabled ? MobileLuohanRootContract.MatchesEquipment(selectedDefinition, state?.Weapon) : state?.Weapon?.Approved == true;
        var selected = _mobileTumoSelected;
        bool current = selected is not null && MobileTumoSelectionCurrent(selected);
        var target = current ? selected!.Scope.Project(selected.Entry) : null;
        return new(source, definitions, _mobileBladeSelectedDisplayId, state?.PendingDefinitionId ?? "", owner.Presentation.CurrentMp,
            state?.Weapon?.Known == true, weaponEligible,
            _mobileBladeRootFieldEnabled ? source && state!.Targets is { Length: > 0 } : state?.TargetKnown == true, current, target?.Name ?? "",
            _mobileBladeRootEnduranceEnabled ? owner.BladeRootEndurancePending : _mobileBladeRootFieldEnabled ? owner.BladeRootFieldPending : _mobileBladeRootCombatEnabled ? owner.BladeRootCombatPending : owner.BladeActionDemoPending, current && MobileBladeCanCast(owner, selected!.Entry, _mobileBladeSelectedDisplayId),
            MobileTumoDemoView.ServerReason(MobileBladeError(owner), state?.Status, state?.Code, MobileBladeDamageUiEnabled, _mobileBladeRootFieldEnabled),
            MobileBladeDamageUiEnabled, current && MobileBladeDamageUiEnabled ? target?.Health64 : null, current && MobileBladeDamageUiEnabled ? target?.MaximumHealth64 : null, _mobileBladeRootFieldEnabled,
            _mobileBladeRootEnduranceEnabled, source && _mobileBladeRootEnduranceEnabled ? state!.TargetHealth : null,
            source && MobileBladeDamageUiEnabled ? state!.DachengPassive : null,
            MobileBladeDamageUiEnabled ? owner.Presentation.CurrentHp : null,
            MobileBladeDamageUiEnabled ? owner.Presentation.CurrentMaxHp : null,
            MobileBladeDamageUiEnabled ? owner.Presentation.CurrentMaxMp : null,
            current ? owner.BladeTargetLocallyInRange(selected!.Entry) : null,
            MobileBladeDamageUiEnabled ? owner.BladeCooldownFor(_mobileBladeSelectedDisplayId) : default,
            source && MobileBladeDamageUiEnabled ? state!.Gas : null,
            source && MobileBladeDamageUiEnabled && owner.HasBladeTestGasSupply,
            source && MobileBladeDamageUiEnabled && owner.CanRefillBladeTestGas,
            MobileBladeDamageUiEnabled && owner.BladeTestGasRefillPending,
            MobileBladeDamageUiEnabled ? owner.BladeTestGasRefillError ?? "" : "");
    }
    private void ProcessMobileTumoDemoUi()
    {
        if (!MobileBladeUiEnabled) return;
        if (!MobileTumoOwnerCurrent(_mobile) || _mobile is not { OrdinaryScope: { } scope } owner || owner.Presentation.Hero is not { } hero)
        { ResetMobileTumoDemoUi(); return; }
        if (!ReferenceEquals(_mobileTumoUiOwner, owner) || !ReferenceEquals(_mobileTumoUiScope, scope) || !ReferenceEquals(_mobileTumoUiHero, hero))
        {
            ResetMobileTumoDemoUi(); _mobileTumoUiOwner = owner; _mobileTumoUiScope = scope; _mobileTumoUiHero = hero;
            // One scoped read on entry. Never repeat an unknown write or poll.
            RequestMobileBladeState(owner);
        }
        // Receipt rendering owns the captured cast root. Current UI selection
        // is deliberately not passed to it and cannot retarget a held action.
        _adventure.ProcessMobileTumoDemo(owner);
        if (_mobileTumoSelected is { } selected && !MobileTumoSelectionCurrent(selected))
        { CancelMobileTumoGesture(); _mobileTumoSelected = null; _adventure.ClearMobileTumoDemoTarget(); }
        _ui.ObserveMobileTumoDemo(_mobileTumoUiIdentity, BuildMobileTumoView(owner));
        ObserveMobileBladeGasRefillError(owner);
        string error = MobileBladeError(owner) ?? "";
        if (error != _mobileTumoLastError)
        {
            _mobileTumoLastError = error;
            if (error.Length != 0) _ui.SetAdventureNotice(MobileTumoDemoView.ServerReason(error, null, null, MobileBladeDamageUiEnabled, _mobileBladeRootFieldEnabled), prominent: true);
        }
    }
    private void ObserveMobileBladeGasRefillError(MobileBootstrapClient owner)
    {
        string error = MobileBladeDamageUiEnabled ? owner.BladeTestGasRefillError ?? "" : "";
        if (error == _mobileGasRefillLastError) return;
        _mobileGasRefillLastError = error;
        if (error.Length != 0) _ui.SetAdventureNotice(MobileTumoDemoView.GasRefillServerReason(error), prominent: true);
    }
    private void RefillMobileBladeTestGas()
    {
        if (!MobileBladeDamageUiEnabled || !MobileTumoOwnerCurrent(_mobile) ||
            !_ui.MobileTumoDemoOpen || _mobile is not { } owner) return;
        var view = BuildMobileTumoView(owner);
        if (!view.GasRefillReady)
        { _ui.SetAdventureNotice(view.GasRefillReason, prominent: true); return; }
        bool sent = owner.TryRefillBladeTestGas();
        // The call only submits an explicit operation. Values remain the last
        // authoritative projection until the Networking reply/state pair matches.
        _ui.ObserveMobileTumoDemo(_mobileTumoUiIdentity, BuildMobileTumoView(owner));
        if (!sent) _ui.SetAdventureNotice(BuildMobileTumoView(owner).GasRefillReason, prominent: true);
    }
    private void RefreshMobileTumoDemo()
    {
        if (MobileTumoOwnerCurrent(_mobile) && _mobile is { } owner)
            RequestMobileBladeState(owner);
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
        bool sent = _mobileBladeRootEnduranceEnabled ? owner.TryCastBladeRootEndurance(selected.Entry, displaySkillId) : _mobileBladeRootFieldEnabled ? owner.TryCastBladeRootField(selected.Entry, displaySkillId) : _mobileBladeRootCombatEnabled ? owner.TryCastBladeRootCombat(selected.Entry, displaySkillId) : owner.TryCastBladeActionDemo(selected.Entry, displaySkillId);
        var state = MobileBladeState(owner);
        string notice = sent ? "已提交一次" + view.Name + view.ModeName + "，等待服务器确认；不会自动重发。" :
            MobileTumoDemoView.ServerReason(MobileBladeError(owner), state?.Status, state?.Code, MobileBladeDamageUiEnabled, _mobileBladeRootFieldEnabled);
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
        if (!MobileBladeUiEnabled) return false;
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
            if (target is null || _mobile is not { OrdinaryScope: { } scope } owner || !MobileBladeTarget(owner, target)) return false;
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
        if (!MobileBladeUiEnabled) return;
        var released = _mobileTumoReleased; _mobileTumoReleased = null;
        if (released is not null && MobileTumoInputReady && MobileTumoSelectionCurrent(released) &&
            !SourceClickGesture.IsPointerOverGui(GetViewport(), _mobileTumoReleasePosition) &&
            ReferenceEquals(_adventure.PickMobileNpc(_mobileTumoReleasePosition, true), released.Entry))
        {
            _mobileTumoSelected = released;
            _ui.SetAdventureNotice("已选中" + released.Scope.Project(released.Entry).Name + (MobileBladeDamageUiEnabled ? "。先K选择技能，再点击快捷1或按1提交一次" : "。先K选择刀法，再点击快捷1或按1提交一次") + (_mobileBladeRootEnduranceEnabled ? "单个耐打目标试验；切换目标不会自动攻击。" : _mobileBladeRootFieldEnabled ? "野外单主根试验；切换目标不会自动攻击。" : _mobileBladeRootCombatEnabled ? "单主根试验战斗。" : "动作演示。"), prominent: true);
        }
        if (_mobileTumoSelected is { } current && MobileTumoSelectionCurrent(current))
            _adventure.SyncMobileTumoDemoTarget(current.Scope, current.Entry, current);
        else { _mobileTumoSelected = null; _adventure?.ClearMobileTumoDemoTarget(); }
    }
}
