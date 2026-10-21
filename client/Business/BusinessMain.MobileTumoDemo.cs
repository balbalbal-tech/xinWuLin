using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
using Jianxia2.Shared;

namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private sealed record MobileTumoSelection(MobileBootstrapClient Owner, New_OrdinaryRenderScope Scope,
        New_OrdinaryObject Entry, object Creation, object Death)
    { public MobileBladeClickIdentity ClickIdentity => new(Owner, Scope, Entry, Creation, Death); }
    private readonly SourceClickGesture _mobileTumoClick = new();
    private MobileTumoSelection? _mobileTumoPressed, _mobileTumoReleased, _mobileTumoSelected;
    private Vector2 _mobileTumoReleasePosition;
    private MobileBootstrapClient? _mobileTumoUiOwner;
    private New_OrdinaryRenderScope? _mobileTumoUiScope;
    private MobileHeroPresentation? _mobileTumoUiHero;
    private object _mobileTumoUiIdentity = new();
    private string _mobileTumoLastError = "", _mobileGasRefillLastError = "";
    private readonly MobileRootSkillHotbar _mobileRootHotbar = new();
    private MobileRootSkillHotbarPreferences? _mobileRootHotbarPreferences;
    private MobileRootSkillHotbarPreferences.Scope? _mobileRootHotbarPreferenceScope;
    private uint _mobileRootHotbarPreferenceCharacter;
    private int _mobileRootHotbarPreferenceGeneration;
    private bool _mobileRootHotbarStorageWarned;
    private int _mobileBladeSelectedDisplayId; //0 is no selection, never a cast fallback.

    private void InitializeMobileTumoDemoUi()
    {
        _mobileRootHotbarPreferences = new(ProjectSettings.GlobalizePath("user://preferences/new-mobile-root-hotbar-v1"));
        _ui.MobileTumoDemoRequested += CastMobileTumoDemo;
        _ui.MobileTumoDemoSelectionRequested += SelectMobileBladeAction;
        _ui.MobileTumoDemoSlotRequested += SelectMobileRootHotbarSlot;
        _ui.MobileTumoDemoRefreshRequested += RefreshMobileTumoDemo;
        _ui.MobileBladeGasRefillRequested += RefillMobileBladeTestGas;
        _ui.MobileSelfSupportRequested += CastMobileSelfSupport;
        _ui.MobileWuxiangRequested += CastMobileWuxiang;
        _ui.MobileChanyuanLearningRequested += RequestMobileChanyuanLearning;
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
    private bool MobileTumoInputReady => MobileCombatWindowFocused && MobileTumoOwnerCurrent(_mobile) && !MobileHeroActionsBlocked && !_ui.ModalOpen && !_ui.TextFocused;
    private void CancelMobileTumoGesture()
    { _mobileTumoClick.Cancel(); _mobileTumoPressed = _mobileTumoReleased = null; }
    private void ResetMobileTumoDemoUi()
    {
        CancelMobileTumoGesture(); _mobileTumoSelected = null;
        _mobileTumoUiOwner = null; _mobileTumoUiScope = null; _mobileTumoUiHero = null;
        _mobileTumoUiIdentity = new(); _mobileTumoLastError = _mobileGasRefillLastError = ""; _mobileBladeSelectedDisplayId = 0;
        _mobileRootHotbar.Reset();
        _mobileRootHotbarPreferenceScope = null; _mobileRootHotbarPreferenceCharacter = 0; _mobileRootHotbarPreferenceGeneration = 0;
        _ui?.ResetMobileTumoDemo(); _adventure?.ClearMobileTumoDemoVisual(); _adventure?.ClearMobileTumoDemoTarget();
    }
    private bool MobileTumoSelectionCurrent(MobileTumoSelection value) => MobileTumoOwnerCurrent(value.Owner) &&
        ReferenceEquals(value.Owner.OrdinaryScope, value.Scope) && value.Scope.Current(value.Entry) &&
        ReferenceEquals(value.Entry.CreationIdentity, value.Creation) && ReferenceEquals(value.Entry.DeathIdentity, value.Death) &&
        MobileBladeTarget(value.Owner, value.Entry);
    private MobileTumoDemoView BuildMobileTumoView(MobileBootstrapClient owner, int? explicitDisplayId = null)
    {
        var state = MobileBladeState(owner);
        bool source = state is { Enabled: true, Saved: true } && (_mobileBladeRootEnduranceEnabled ?
            state.PolicyId == MobileBladeRootEnduranceContract.PolicyId && state.ActionCatalogVersion == MobileBladeRootEnduranceContract.ActionCatalogVersion && MobileBladeRootEnduranceContract.IsCatalogShapeValid(state.Definitions) && MobileBladeRootEnduranceContract.IsTargetHealthValid(state.TargetHealth) &&
            (!owner.CanUseBladeRootEnduranceCamp || MobileBladeEnduranceCampContract.IsTargetsShapeValid(state.Targets)) :
            _mobileBladeRootFieldEnabled ?
            state.PolicyId == MobileBladeRootFieldContract.PolicyId && state.ActionCatalogVersion == MobileBladeRootFieldContract.ActionCatalogVersion && MobileBladeRootFieldContract.IsCatalogShapeValid(state.Definitions) && MobileBladeRootFieldContract.IsTargetsShapeValid(state.Targets) :
            _mobileBladeRootCombatEnabled ?
            state.PolicyId == MobileBladeRootCombatContract.PolicyId && state.ActionCatalogVersion == MobileBladeRootCombatContract.ActionCatalogVersion && MobileBladeRootCombatContract.IsCatalogShapeValid(state.Definitions) :
            state.PolicyId == MobileBladeActionContract.PolicyId && state.ActionCatalogVersion == MobileBladeActionContract.ActionCatalogVersion && MobileBladeActionContract.IsCatalogShapeValid(state.Definitions));
        var definitions = source ? state!.Definitions : Array.Empty<MobileBladeActionDefinition>();
        // Only a confirmed catalog may retire a local binding. A pending/unknown read is not a revocation.
        if (source)
        {
            ReconcileMobileRootHotbarPreferences(owner, state!, definitions);
            if (!definitions.Any(d => d.DisplaySkillId == _mobileBladeSelectedDisplayId)) _mobileBladeSelectedDisplayId = 0;
        }
        int displayId = explicitDisplayId ?? (MobileBladeDamageUiEnabled ? _mobileRootHotbar[_mobileRootHotbar.EditingSlot] : _mobileBladeSelectedDisplayId);
        var selectedDefinition = definitions.SingleOrDefault(d => d.DisplaySkillId == displayId);
        bool weaponEligible = MobileBladeDamageUiEnabled ? MobileLuohanRootContract.MatchesEquipment(selectedDefinition, state?.Weapon) : state?.Weapon?.Approved == true;
        var selected = _mobileTumoSelected;
        bool current = selected is not null && MobileTumoSelectionCurrent(selected);
        var target = current ? selected!.Scope.Project(selected.Entry) : null;
        return new(source, definitions, displayId, state?.PendingDefinitionId ?? "", owner.Presentation.CurrentMp,
            state?.Weapon?.Known == true, weaponEligible,
            owner.CanUseBladeRootEnduranceCamp || _mobileBladeRootFieldEnabled ? source && state!.Targets is { Length: > 0 } : state?.TargetKnown == true, current, target?.Name ?? "",
            _mobileBladeRootEnduranceEnabled ? owner.BladeRootEndurancePending : _mobileBladeRootFieldEnabled ? owner.BladeRootFieldPending : _mobileBladeRootCombatEnabled ? owner.BladeRootCombatPending : owner.BladeActionDemoPending, current && MobileBladeCanCast(owner, selected!.Entry, displayId),
            MobileTumoDemoView.ServerReason(MobileBladeError(owner), state?.Status, state?.Code, MobileBladeDamageUiEnabled, _mobileBladeRootFieldEnabled),
            MobileBladeDamageUiEnabled, current && MobileBladeDamageUiEnabled ? target?.Health64 : null, current && MobileBladeDamageUiEnabled ? target?.MaximumHealth64 : null, _mobileBladeRootFieldEnabled,
            _mobileBladeRootEnduranceEnabled, source && _mobileBladeRootEnduranceEnabled ? state!.TargetHealth : null,
            source && MobileBladeDamageUiEnabled ? state!.DachengPassive : null,
            MobileBladeDamageUiEnabled ? owner.Presentation.CurrentHp : null,
            MobileBladeDamageUiEnabled ? owner.Presentation.CurrentMaxHp : null,
            MobileBladeDamageUiEnabled ? owner.Presentation.CurrentMaxMp : null,
            current ? owner.BladeTargetLocallyInRange(selected!.Entry) : null,
            MobileBladeDamageUiEnabled ? owner.BladeCooldownFor(displayId) : default,
            source && MobileBladeDamageUiEnabled ? state!.Gas : null,
            source && MobileBladeDamageUiEnabled && owner.HasBladeTestGasSupply,
            source && MobileBladeDamageUiEnabled && owner.CanRefillBladeTestGas,
            MobileBladeDamageUiEnabled && owner.BladeTestGasRefillPending,
            MobileBladeDamageUiEnabled ? owner.BladeTestGasRefillError ?? "" : "",
            RootEnduranceCamp: owner.CanUseBladeRootEnduranceCamp && owner.EnteredMap?.InstanceGuid.MapId == 8, AggregatedQi: owner.AggregatedQi);
    }
    private void ReconcileMobileRootHotbarPreferences(MobileBootstrapClient owner, MobileTumoDemoState state,
        IReadOnlyList<MobileBladeActionDefinition> definitions)
    {
        if (!MobileBladeDamageUiEnabled || !MobileTumoOwnerCurrent(owner) ||
            state.CharacterId == 0 || state.CharacterId != owner.HeroGuid.Uid || state.Generation <= 0) return;
        int[] admitted = definitions.Select(d => d.DisplaySkillId).ToArray();
        int[] before = _mobileRootHotbar.Snapshot();
        if (_mobileRootHotbarPreferenceCharacter != state.CharacterId || _mobileRootHotbarPreferenceGeneration != state.Generation)
        {
            // Both identity and catalog have already been validated by Networking.
            // The endpoint matches the explicit local-only connection in this scene.
            _mobileRootHotbar.Reset();
            _mobileRootHotbarPreferenceCharacter = state.CharacterId;
            _mobileRootHotbarPreferenceGeneration = state.Generation;
            _mobileRootHotbarPreferenceScope = MobileRootSkillHotbarPreferences.Scope.Create(
                "127.0.0.1", _port, MobileWorldProfileFlag, state.PolicyId, _mobileAccount, state.CharacterId, state.Generation);
            before = _mobileRootHotbar.Snapshot();
            if (_mobileRootHotbarPreferenceScope is { } scope && _mobileRootHotbarPreferences is { } preferences)
            {
                var result = preferences.Read(scope, out var saved);
                if (result == MobileRootSkillHotbarPreferences.ReadResult.Loaded)
                {
                    _mobileRootHotbar.Restore(saved, true, admitted);
                    before = saved!;
                }
                else if (result is MobileRootSkillHotbarPreferences.ReadResult.Invalid or MobileRootSkillHotbarPreferences.ReadResult.Unavailable)
                    WarnMobileRootHotbarStorage("本机技能快捷键记录无法读取，槽位暂为空；可重新绑定。");
            }
        }
        _mobileRootHotbar.Reconcile(true, admitted);
        if (!before.SequenceEqual(_mobileRootHotbar.Snapshot())) SaveMobileRootHotbarPreferences();
    }
    private void SaveMobileRootHotbarPreferences()
    {
        if (_mobileRootHotbarPreferenceScope is { } scope && _mobileRootHotbarPreferences is { } preferences &&
            !preferences.Write(scope, _mobileRootHotbar.Snapshot()))
            WarnMobileRootHotbarStorage("快捷键已生效，但未能保存到本机；重进角色后可能需要重新绑定。");
    }
    private void WarnMobileRootHotbarStorage(string notice)
    {
        if (_mobileRootHotbarStorageWarned) return;
        _mobileRootHotbarStorageWarned = true;
        _ui.SetAdventureNotice(notice, prominent: true);
    }
    private void ObserveMobileRootHotbar(MobileBootstrapClient owner)
    {
        var selected = BuildMobileTumoView(owner);
        var slots = MobileBladeDamageUiEnabled
            ? _mobileRootHotbar.Snapshot().Select(id => BuildMobileTumoView(owner, id)).ToArray()
            : new[] { selected };
        _ui.ObserveMobileTumoDemo(_mobileTumoUiIdentity, selected, slots, _mobileRootHotbar.EditingSlot);
        _ui.ObserveMobileSelfSupport(owner.SelfSupportState,owner.CanCastSelfSupport,owner.SelfSupportPending);
        _ui.ObserveMobileWuxiang(owner.WuxiangState,owner.CanCastWuxiang,owner.WuxiangPending);
        _ui.ObserveMobileChanyuan(owner.ChanyuanLearning.Value,owner.CanRequestChanyuanLearning,owner.ChanyuanLearning.Pending);
    }
    private void SelectMobileRootHotbarSlot(int slot)
    {
        if (!MobileBladeDamageUiEnabled || !MobileTumoOwnerCurrent(_mobile) || _mobile is not { } owner ||
            !_ui.MobileTumoDemoOpen || !_mobileRootHotbar.SelectSlot(slot)) return;
        ObserveMobileRootHotbar(owner);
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
        ObserveMobileRootHotbar(owner);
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
        ObserveMobileRootHotbar(owner);
        if (!sent) _ui.SetAdventureNotice(BuildMobileTumoView(owner).GasRefillReason, prominent: true);
    }
    private void RefreshMobileTumoDemo()
    {
        if (MobileTumoOwnerCurrent(_mobile) && _mobile is { } owner)
        {
            RequestMobileBladeState(owner);
            // Explicit K/open refresh only. Never claim, use, or retry an item.
            if (MobileRootMedicineOwnerCurrent(owner) && !owner.RootMedicine.Pending)
                _rootMedicineInitialRead |= owner.TryRequestRootMedicineState();
        }
    }
    private void SelectMobileBladeAction(int displaySkillId)
    {
        if (!MobileTumoOwnerCurrent(_mobile) || _mobile is not { } owner || !_ui.MobileTumoDemoOpen) return;
        var state = BuildMobileTumoView(owner);
        if (!state.SourceKnown || !state.Definitions.Any(d => d.DisplaySkillId == displaySkillId)) return;
        if (MobileBladeDamageUiEnabled)
        {
            if (_mobileRootHotbar.Bind(displaySkillId, state.SourceKnown, state.Definitions.Select(d => d.DisplaySkillId)))
                SaveMobileRootHotbarPreferences();
        }
        else _mobileBladeSelectedDisplayId = displaySkillId;
        // Local next-cast choice only. It never changes an accepted networking root.
        ObserveMobileRootHotbar(owner);
    }
    private void CastMobileTumoDemo(int displaySkillId)
    {
        if (!MobileTumoInputReady || _mobile is not { } owner) return;
        var view = BuildMobileTumoView(owner, displaySkillId);
        bool bound = MobileBladeDamageUiEnabled ? _mobileRootHotbar.Contains(displaySkillId) : displaySkillId == _mobileBladeSelectedDisplayId;
        if (displaySkillId == 0 || !bound || !view.Ready || _mobileTumoSelected is not { } selected || !MobileTumoSelectionCurrent(selected))
        { _ui.SetAdventureNotice(view.Reason, prominent: true); return; }
        bool sent = _mobileBladeRootEnduranceEnabled ? owner.TryCastBladeRootEndurance(selected.Entry, displaySkillId) : _mobileBladeRootFieldEnabled ? owner.TryCastBladeRootField(selected.Entry, displaySkillId) : _mobileBladeRootCombatEnabled ? owner.TryCastBladeRootCombat(selected.Entry, displaySkillId) : owner.TryCastBladeActionDemo(selected.Entry, displaySkillId);
        var state = MobileBladeState(owner);
        string notice = sent ? "已提交一次" + view.Name + view.ModeName + "，等待服务器确认；不会自动重发。" :
            MobileTumoDemoView.ServerReason(MobileBladeError(owner), state?.Status, state?.Code, MobileBladeDamageUiEnabled, _mobileBladeRootFieldEnabled);
        _ui.SetAdventureNotice(notice, prominent: true);
        ObserveMobileRootHotbar(owner);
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
            { CancelMobileTumoGesture(); _ui.CloseMobileTumoDemo(); GetViewport().SetInputAsHandled(); return true; }
            if (_ui.MobileTumoDemoOpen && MobileBladeDamageUiEnabled && key.Keycode >= Key.Key1 && key.Keycode <= Key.Key6)
            {
                SelectMobileRootHotbarSlot((int)(key.Keycode - Key.Key1));
                GetViewport().SetInputAsHandled(); return true;
            }
            // Opening or closing K retires a world click even before the next physics tick.
            if (key.Keycode == Key.K) CancelMobileTumoGesture();
            if (MobileTumoInputReady && (key.Keycode == Key.K ? _ui.ToggleMobileTumoDemo() :
                key.Keycode >= Key.Key1 && key.Keycode <= (MobileBladeDamageUiEnabled ? Key.Key6 : Key.Key1) &&
                _ui.HandleMobileTumoDemoShortcut((int)(key.Keycode - Key.Key1))))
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
    // A finite same-target input adapter. Identity references are deliberately
    // separate from GUID values, and the selected K skill is not an input.
    // The caller proves a real world release/current input; Networking still
    // owns life, idle/write tail, equipment, range, pending and frequency gates.
    internal readonly record struct MobileBladeClickIdentity(object Owner, object Scope,
        object Entry, object Creation, object Death);
    internal static bool SameMobileBladeClick(MobileBladeClickIdentity a, MobileBladeClickIdentity b) =>
        ReferenceEquals(a.Owner,b.Owner) && ReferenceEquals(a.Scope,b.Scope) &&
        ReferenceEquals(a.Entry,b.Entry) && ReferenceEquals(a.Creation,b.Creation) && ReferenceEquals(a.Death,b.Death);
    internal static bool DispatchMobileRootBasicClick(MobileBladeClickIdentity? previous,
        MobileBladeClickIdentity current, bool inputCurrent, bool basicAdmitted, string targetName,
        Func<bool> trySubmit, Func<string> unavailableReason, out string notice)
    {
        notice = "";
        if (!inputCurrent) return false;
        if (previous is not { } old || !SameMobileBladeClick(old,current))
        {
            notice = "已选中" + targetName + (basicAdmitted ?
                "。再次点击同一目标可提交一次普通攻击；技能仍用K绑定后按1–6。" :
                "。先K绑定技能，再点击对应快捷槽或按1–6提交一次技能。");
            return false;
        }
        if (!basicAdmitted)
        { notice = "本次连接未开放普通攻击；目标保持选中，可用K绑定技能后按1–6。"; return false; }
        bool sent = trySubmit();
        notice = sent ? "已请求一次普通攻击，等待服务器确认；不会自动连击。" : MobileRootBasicClickReason(unavailableReason());
        return sent;
    }
    internal static string MobileRootBasicClickReason(string? code) => code switch
    {
        "blade_root_basic_attack_requires_empty_slot" => "本次普通攻击需要空手。按 I/F4 打开装备，点击已装备的武器卸下；等待同步后再点目标。",
        "blade_root_blade_basic_attack_requires_real1001" => "当前武器的普通攻击尚未开放。按 I/F4 打开装备，换上戒刀或卸下武器；等待同步后再点目标。",
        "blade_root_glove_basic_attack_requires_real1005" => "当前武器的普通攻击尚未开放。按 I/F4 打开装备，换上飞鱼手或卸下武器；等待同步后再点目标。",
        "blade_root_staff_basic_attack_requires_real1010" => "当前武器的普通攻击尚未开放。按 I/F4 打开装备，换上锡杖或卸下武器；等待同步后再点目标。",
        "busy" => "仍有施法、补气或状态请求待确认；本次点击不会排队，请完成后再点目标。",
        "moving" => "请先停稳并等待位置同步，再次点击目标；不会自动停步或追击。",
        "target_unavailable" => "目标已失效或死亡，请重新选择当前目标。",
        "mobile_tumo_position_or_range" => "当前位置或目标距离未符合普通攻击要求，请手动靠近、停稳并等待位置同步后再点目标。",
        "blade_root_basic_attack_cooldown" => "普通攻击尚未恢复，请稍后再次点击；不会自动连击。",
        "blade_root_basic_attack_unavailable" => "本次连接尚未确认普通攻击，请等待同步；目标保持选中。",
        "blade_root_basic_attack_waiting_for_state" => "普通攻击或时钟状态正在同步，请等待后再次点击。",
        _ => "普通攻击尚不可用，请确认角色、装备和服务器状态后再次点击。"
    };
    private bool CommitMobileTumoSelection(MobileTumoSelection released)
    {
        if (!MobileTumoInputReady || !MobileTumoSelectionCurrent(released)) return false;
        var previous = _mobileTumoSelected is { } old && MobileTumoSelectionCurrent(old) ?
            (MobileBladeClickIdentity?)old.ClickIdentity : null;
        _mobileTumoSelected = released;
        string name = released.Scope.Project(released.Entry).Name;
        if (!MobileBladeDamageUiEnabled)
        {
            _ui.SetAdventureNotice("已选中" + name + "。先K选择刀法，再点击快捷1或按1提交一次动作演示。", prominent:true);
            return false;
        }
        bool sent = DispatchMobileRootBasicClick(previous,released.ClickIdentity,true,
            released.Owner.CanUseBladeRootBasicAttack,name,
            () => released.Owner.TryCastBladeRootBasicAttack(released.Entry),
            () => released.Owner.BladeRootBasicAttackUnavailableReason(released.Entry),out string notice);
        _ui.SetAdventureNotice(notice,prominent:true);
        return sent;
    }
    private void ProcessMobileTumoDemoTarget()
    {
        if (!MobileBladeUiEnabled) return;
        RetireUnavailableMobileCombatInput();
        var released = _mobileTumoReleased; _mobileTumoReleased = null;
        if (released is not null && MobileTumoInputReady && MobileTumoSelectionCurrent(released) &&
            !SourceClickGesture.IsPointerOverGui(GetViewport(), _mobileTumoReleasePosition) &&
            ReferenceEquals(_adventure.PickMobileNpc(_mobileTumoReleasePosition, true), released.Entry))
        {
            CommitMobileTumoSelection(released);
        }
        if (_mobileTumoSelected is { } current && MobileTumoSelectionCurrent(current))
            _adventure.SyncMobileTumoDemoTarget(current.Scope, current.Entry, current);
        else { _mobileTumoSelected = null; _adventure?.ClearMobileTumoDemoTarget(); }
    }
}
