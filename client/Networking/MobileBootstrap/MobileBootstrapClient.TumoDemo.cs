using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum MobileTumoDemoEventKind { Chant, Channel, Cast, Stop, Hurt }
public sealed record MobileTumoDemoEvent(long Sequence, MobileTumoDemoEventKind Kind, long ScopeEpoch,
    ObjGuid CasterGuid, object CasterCreation, New_OrdinaryObject Target, object TargetCreation,
    uint CastSerial, ulong CastInstance, Vector3f Position, Vector3f Direction, uint AnimationTime,
    bool IsCanceled = false, int InterruptBy = 0)
{
    // Exact validated stage/stop wire field, never inferred from a current actor.
    public Vector3f? TargetPosition { get; init; }
    public MobileBladeActionDefinition Definition { get; init; } = new();
    public uint SkillId => checked((uint)Definition.DisplaySkillId);
    public string DefinitionId => Definition.DefinitionId;
    public bool RootCombat { get; init; }
    public int TargetRefreshCount { get; init; }
    public int AttackResult { get; init; }
    public long Damage { get; init; }
    public long FinalHp { get; init; }
    public int ImpactOrdinal { get; init; }
}

public sealed partial class MobileBootstrapClient
{
    public bool EnableBladeActionDemo { get; }
    private bool _bladeRootEnemyChaseAccepted, _bladeRootBasicAttackAccepted, _bladeRootBladeBasicAttackAccepted, _bladeRootGloveBasicAttackAccepted, _bladeRootStaffBasicAttackAccepted;
    private BladeCooldownProjection? _bladeBasicCooldown, _bladeBladeBasicCooldown, _bladeGloveBasicCooldown, _bladeStaffBasicCooldown;
    public bool CanUseBladeRootBasicAttack => _bladeRootBasicAttackAccepted && CanUseBladeRootPresentation;
    public bool CanUseBladeRootBladeBasicAttack => _bladeRootBladeBasicAttackAccepted && CanUseBladeRootBasicAttack;
    public bool CanUseBladeRootGloveBasicAttack => _bladeRootGloveBasicAttackAccepted && CanUseBladeRootBasicAttack;
    public bool CanUseBladeRootStaffBasicAttack => _bladeRootStaffBasicAttackAccepted && CanUseBladeRootBasicAttack;
    public bool CanUseBladeRootEnemyChase => _bladeRootEnemyChaseAccepted && CanUseBladeRootEnemyCombat;
    private bool _tumoDemoAccepted, _tumoSending, _tumoAwaitFresh;
    private string? _tumoStateRequest;
    private MobileTumoDemoState? _tumoState;
    private MobileBladeActionDefinition[]? _tumoCatalog;
    private string _tumoError = "";
    private uint _tumoSerial;
    private long _tumoEventSequence, _tumoRequestedAt, _tumoFreshFloor;
    private int _tumoStage;
    private CancellationTokenSource _tumoCancellation = new();
    private sealed record TumoRoot(long Epoch, New_OrdinaryRenderScope Scope, object Hero, New_OrdinaryObject Target,
        object TargetCreation, uint Serial, ulong Instance, MobileBladeActionDefinition Definition, long TargetGeneration, int TargetRefresh) { internal RegisteredTargetRef? RegisteredTarget {get;init;} }
    private TumoRoot? _tumoRoot;
    private MobileSkillWriteObservation? _tumoWriteObservation;
    private New_OrdinaryObject? _tumoKnownTarget;
    private object? _tumoKnownCreation;
    private readonly List<MobileTumoDemoEvent> _tumoEvents = [];
    private bool TumoDemoAdmitted => EnableBladeActionDemo && _tumoDemoAccepted || EnableBladeRootCombat && _bladeRootCombatAccepted || BladeRootFieldAdmitted || BladeRootEnduranceAdmitted;
    private bool CanUseBladePresentation => TumoDemoAdmitted && WorldOwnerCurrent && Connection.Connected &&
        Phase == MobileBootstrapPhase.InMap && Presentation.Hero is { AppearanceId: 1011, Gender: "male" };
    public bool CanUseBladeActionDemo => EnableBladeActionDemo && CanUseBladePresentation;
    public MobileTumoDemoState? BladeActionDemoState => EnableBladeActionDemo ? _tumoState : null;
    // Feedback only. A socket write is not an accepted cast, and an unknown
    // write never retires the pending root or authorizes a retry.
    private bool TumoWriteUnconfirmed => _tumoRoot is { Instance: 0 } root &&
        root.Epoch == ScopeEpoch && ReferenceEquals(root.Scope, OrdinaryScope) &&
        ReferenceEquals(root.Hero, Presentation.Hero) &&
        _tumoWriteObservation?.IsUnconfirmedFor(root) == true;
    private string TumoError => _tumoError.Length != 0 ? _tumoError :
        TumoWriteUnconfirmed ? "mobile_tumo_cast_write_unconfirmed" :
        (_tumoRoot is not null || _tumoAwaitFresh) && _milliseconds() >= _tumoRequestedAt &&
        _milliseconds() - _tumoRequestedAt >= 5000 ? "tumo_demo_waiting_for_completion" : "";
    // NEW feedback deadline only; it never clears a pending root or grants a cast.
    private bool TumoPending => _chanyuanPending is not null || _wuxiangRoot is not null || _rootWeaponOperation is not null || _selfSupportRoot is not null || _tumoRoot is not null || _tumoStateRequest is not null || _tumoAwaitFresh || _bladeGasSupply is not null || _rootMedicineOperation is not null;
    public bool BladeActionDemoPending => EnableBladeActionDemo && TumoPending;
    public string BladeActionDemoError => EnableBladeActionDemo ? TumoError : "";
    public IReadOnlyList<MobileTumoDemoEvent> TumoDemoEvents => _tumoEvents.AsReadOnly();
    public IReadOnlyList<MobileTumoDemoEvent> BladeActionDemoEvents => EnableBladeActionDemo ? TumoDemoEvents : Array.Empty<MobileTumoDemoEvent>();
    private bool TumoIdle => CanMutateLivingHero && Presentation.CurrentHp is > 0 &&
        RepeatedPath is { ActiveOperation: null, Motion.Moving: false } && MovementWritesCompleted && !MovementWritesFailed;
    public bool IsBladeActionDemoTarget(New_OrdinaryObject target) => CanUseBladeActionDemo && IsTumoTarget(target);
    private bool IsTumoTarget(New_OrdinaryObject target) => UsesBladeRootTargetDirectory ? IsCurrentBladeRootFieldTarget(target) : CanUseBladePresentation && EnteredMap?.InstanceGuid.MapId == 8 &&
        OrdinaryScope is { } scope && scope.Current(target) && scope.AllowsCreature(target.Guid) &&
        target.Guid == ObjGuid.Create(MobileTumoDemoContract.TargetUid, 10) &&
        ReferenceEquals(target, _tumoKnownTarget) && ReferenceEquals(target.CreationIdentity, _tumoKnownCreation) &&
        _tumoState is { TargetKnown: true, TargetCreationGeneration: > 0 } && !target.Snapshot().Body.Unit.IsDead &&
        scope.Project(target).Asset == OrdinaryAssetContract.Creature1183;
    // NEW local preflight for the existing Host1.2 XZ / strict1 Y policy.
    // Uses wire-space predictor/snapshot positions, never the rendered transform.
    // Null means current idle input/identity/position is unavailable; true is not
    // a server acceptance or a movement acknowledgment. Selection is unchanged.
    public bool? BladeTargetLocallyInRange(New_OrdinaryObject target)
    {
        if (!CanUseBladePresentation || !TumoIdle || !IsTumoTarget(target) ||
            RepeatedPath is not { IsRetired: false } path) return null;
        var self = path.Motion.Position; var other = target.Snapshot().Body.Locatable.Position;
        if (!float.IsFinite(self.X) || !float.IsFinite(self.Y) || !float.IsFinite(self.Z) ||
            !float.IsFinite(other.X) || !float.IsFinite(other.Y) || !float.IsFinite(other.Z)) return null;
        return BladeTargetWithinLocalRange(self, other);
    }
    // Mirror BusinessServer.PracticeNear(a,b,1.2) exactly, including float32
    // subtraction before conversion to double. The Host still rechecks both
    // request position tolerances and range at acceptance/each actual impact.
    private static bool BladeTargetWithinLocalRange(Vector3f a, Vector3f b) => TumoTargetWithinRange(a, b, 1.2);
    private static bool TumoTargetWithinRange(Vector3f a, Vector3f b, double range)
    {
        double x = a.X - b.X, z = a.Z - b.Z;
        return double.IsFinite(x) && double.IsFinite(z) && Math.Abs(a.Y - b.Y) < 1 && x * x + z * z <= range * range;
    }
    private bool TumoWeaponEquipped(MobileBladeActionDefinition definition) =>
        _tumoState?.Weapon is { Known: true, Approved: true, BagSlot: -1 } weapon &&
        EquipmentState is { Active: true, Busy: false, TumoDomain: true } equipment && equipment.Hero == HeroGuid &&
        equipment.LuohanRootDomain == BladeRootMode && (BladeRootMode ? MobileRootWeaponInventoryCatalog.CompleteInitialSet(equipment.LegacyItemTypes,_rootWeaponSupplyAccepted) : equipment.Items.Count==1) &&
        equipment.Items.SingleOrDefault(i => i.Storage == 0 && i.Slot == 10) is { } item &&
        item.Guid == weapon.WireGuid && item.SerialNumber == weapon.Serial && item.TypeId == weapon.Type &&
        (BladeRootMode ? (MobileLuohanRootContract.MatchesEquipment(definition, weapon)||ConfiguredCombatMatches(definition,weapon)) : item.TypeId == 1001);
    private bool TumoResourcesAvailable(MobileBladeActionDefinition definition) => BladeRootMode
        ? Presentation.CurrentMp is long mp && mp is >= 0 and <= int.MaxValue && MobileLuohanRootContract.HasResources(definition, (int)mp, _tumoState?.Gas, _tumoState?.AggregatedQi)
        : Presentation.CurrentMp >= definition.ManaCost;
    private static bool TumoGasStateShapeValid(MobileTumoDemoState state, bool root) => root
        ? MobileBladeGasSupplyContract.IsStateValid(state.Gas, state.GasSupplyPolicy)
        : state.Gas is null && state.GasSupplyPolicy is null && state.Definitions is not null && state.Definitions.All(d => d is not null && d.Requirement is null);
    private MobileBladeActionDefinition? BladeDefinition(int displaySkillId) =>
        displaySkillId == MobileBladeStaffBasicAttackContract.DisplaySkillId && CanUseBladeRootStaffBasicAttack ? _tumoState?.StaffBasicAttack?.Definition :
        displaySkillId == MobileBladeBasicAttackContract.DisplaySkillId && CanUseBladeRootBasicAttack ? _tumoState?.BasicAttack?.Definition :
        displaySkillId == MobileBladeBladeBasicAttackContract.DisplaySkillId && CanUseBladeRootBladeBasicAttack ? _tumoState?.BladeBasicAttack?.Definition :
        _tumoCatalog?.SingleOrDefault(d => d.DisplaySkillId == displaySkillId);
    public bool CanCastBladeActionDemo(New_OrdinaryObject target, int displaySkillId) => CanUseBladeActionDemo && CanCastTumo(target, displaySkillId);
    private bool CanCastTumo(New_OrdinaryObject target, int displaySkillId) =>
        BladeDefinition(displaySkillId) is { } definition && (!EnableRegisteredSkillTargets||RegisteredSkillTargets.Allows(definition)) && !MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(definition) && IsTumoTarget(target) && !TumoPending &&
        TumoIdle && BladeTargetLocallyInRange(target) == true && BladeCooldownReady(displaySkillId) && _combatHasSpeed && TumoResourcesAvailable(definition) && TumoWeaponEquipped(definition) &&
        _tumoState is { Enabled: true, Saved: true, Available: true, Status: "ready", PendingCastSerial: 0, Code: "" };
    public bool TryCastBladeActionDemo(New_OrdinaryObject target, int displaySkillId) => CanUseBladeActionDemo && TryCastTumo(target, displaySkillId);
    private bool TryCastTumo(New_OrdinaryObject target, int displaySkillId)
    {
        if (!CanCastTumo(target, displaySkillId) || _tumoSerial == uint.MaxValue ||
            BladeDefinition(displaySkillId) is not { } definition) return false;
        return SendTumoCast(target, definition);
    }
    private bool SendTumoCast(New_OrdinaryObject target, MobileBladeActionDefinition definition)
    {
        if (_tumoSerial == uint.MaxValue||EnableRegisteredSkillTargets&&!RegisteredSkillTargets.Allows(definition)) return false;
        var motion = RepeatedPath!.Motion; var position = target.Snapshot().Body.Locatable.Position;
        if (!MobileTargetCastDirection.TryResolve(motion.Position, position, motion.Direction, out var direction)) return false;
        uint serial = ++_tumoSerial;
        var packet = MobileWorldCodec.EncodeSpellCastRequest(new(definition.DisplaySkillId, serial, target.Guid, position,
            _combatSpeedEpoch, motion.Position, direction){RegisteredTarget=EnableRegisteredSkillTargets?RegisteredWireReference(target):null});
        var root = new TumoRoot(ScopeEpoch, OrdinaryScope!, Presentation.Hero!, target, target.CreationIdentity, serial, 0, definition, TumoTargetGeneration(target), target.RefreshCount){RegisteredTarget=EnableRegisteredSkillTargets?CurrentRegisteredReference(target):null};
        _tumoRoot = root;
        ResetBladeRootImpact();
        _tumoStage = 0; _tumoRequestedAt = _milliseconds(); _tumoError = "";
        var write = new MobileSkillWriteObservation(root);
        _tumoWriteObservation = write;
        // The observer may run on an I/O thread. It updates only this immutable
        // cast token's write evidence, never presentation or gameplay state.
        _ = write.ObserveSendAsync(observer => Connection.SendPacketObservedAsync(
            new(packet.Opcode, packet.Payload), _tumoCancellation.Token,
            outcome => observer(outcome == GameConnection.BinaryWriteOutcome.SocketWriteCompleted)));
        // False is not proof of non-execution. The pending root remains held.
        return !write.IsUnconfirmedFor(_tumoRoot);
    }
    // Four closed confirmed ordinary roots; none is a selectable K skill.
    // GS1 and GS2 share display11001: only the confirmed real slot chooses a request;
    // all later events and witnesses remain bound to the accepted root DefinitionId.
    public string BladeRootBasicAttackUnavailableReason(New_OrdinaryObject target) => TumoWriteUnconfirmed
        ? "mobile_tumo_cast_write_unconfirmed" : BasicAttackPreflight(target, out _);
    private string BasicAttackPreflight(New_OrdinaryObject target, out MobileBladeActionDefinition? definition)
    {
        definition = null;
        if (!CanUseBladeRootBasicAttack || _tumoState?.BasicAttack is not { } basic) return "blade_root_basic_attack_unavailable";
        if (TumoPending) return "busy";
        if (!TumoIdle || !_combatHasSpeed) return "moving";
        if (!IsTumoTarget(target)) return "target_unavailable";
        if (EquipmentState is not { Active: true, Busy: false, TumoDomain: true, LuohanRootDomain: true } equipment ||
            equipment.Hero != HeroGuid || !MobileRootWeaponInventoryCatalog.CompleteInitialSet(equipment.LegacyItemTypes,_rootWeaponSupplyAccepted) || equipment.HasEquippedWeapon is null)
            return "blade_root_basic_attack_waiting_for_state";
        var item = equipment.Items.SingleOrDefault(i => i.Storage == 0 && i.Slot == 10);
        BladeCooldownProjection? projection;
        if (equipment.HasEquippedWeapon == false)
        {
            if (item is not null || !basic.EmptyWeapon) return "blade_root_basic_attack_waiting_for_state";
            definition = basic.Definition; projection = _bladeBasicCooldown;
        }
        else if (CanUseBladeRootBladeBasicAttack && (item?.TypeId == MobileTumoWeaponCatalog.Type||item is not null&&ConfiguredCombatType(item.TypeId)))
        {
            if (_tumoState.BladeBasicAttack is not { WeaponEquipped: true } blade || !TumoWeaponEquipped(blade.Definition))
                return "blade_root_basic_attack_waiting_for_state";
            definition = blade.Definition; projection = _bladeBladeBasicCooldown;
        }
        else if (CanUseBladeRootGloveBasicAttack && item?.TypeId == MobileLuohanWeaponCatalog.Type)
        {
            if (_tumoState.GloveBasicAttack is not { WeaponEquipped: true } glove || !TumoWeaponEquipped(glove.Definition))
                return "blade_root_basic_attack_waiting_for_state";
            definition = glove.Definition; projection = _bladeGloveBasicCooldown;
        }
        else if (CanUseBladeRootStaffBasicAttack && item?.TypeId == MobileFuhuWeaponCatalog.Type)
        {
            if (_tumoState.StaffBasicAttack is not { WeaponEquipped: true } staff || !TumoWeaponEquipped(staff.Definition))
                return "blade_root_basic_attack_waiting_for_state";
            definition = staff.Definition; projection = _bladeStaffBasicCooldown;
        }
        else return CanUseBladeRootStaffBasicAttack ? MobileBladeStaffBasicAttackContract.WeaponRequiredError :
            CanUseBladeRootGloveBasicAttack ? MobileBladeGloveBasicAttackContract.WeaponRequiredError :
            CanUseBladeRootBladeBasicAttack ? MobileBladeBladeBasicAttackContract.WeaponRequiredError : MobileBladeBasicAttackContract.WeaponRequiredError;
        if (EnableRegisteredSkillTargets&&!RegisteredSkillTargets.Allows(definition))return "registered_root_not_connected";
        if (_tumoState is not { Enabled: true, Saved: true, PendingCastSerial: 0, CooldownClockValid: true } state ||
            state.Status is not ("ready" or "weapon_required") || projection is not { } cd)
            return "blade_root_basic_attack_waiting_for_state";
        var self = RepeatedPath!.Motion.Position; var other = target.Snapshot().Body.Locatable.Position;
        if (!float.IsFinite(self.X) || !float.IsFinite(self.Y) || !float.IsFinite(self.Z) ||
            !float.IsFinite(other.X) || !float.IsFinite(other.Y) || !float.IsFinite(other.Z) ||
            !TumoTargetWithinRange(self, other, MobileBladeBasicAttackContract.AdmissionRangeMeters(definition)))
            return "mobile_tumo_position_or_range";
        if (BladeCooldownNow() - cd.SampleAt < cd.Remaining) return "blade_root_basic_attack_cooldown";
        return "";
    }
    public bool CanCastBladeRootBasicAttack(New_OrdinaryObject target) => BladeRootBasicAttackUnavailableReason(target).Length == 0;
    public bool TryCastBladeRootBasicAttack(New_OrdinaryObject target) => BasicAttackPreflight(target, out var definition).Length == 0 &&
        definition is not null && SendTumoCast(target, definition);
    private static bool TumoBasicStateShapeValid(MobileTumoDemoState state, bool accepted, bool bladeAccepted, bool gloveAccepted, bool staffAccepted) =>
        (accepted ? MobileBladeBasicAttackContract.IsStateValid(state.BasicAttack, state.ServerTimeMs, state.CooldownClockValid) : state.BasicAttack is null) &&
        (bladeAccepted ? accepted && MobileBladeBladeBasicAttackContract.IsStateValid(state.BladeBasicAttack, state.ServerTimeMs, state.CooldownClockValid) : state.BladeBasicAttack is null) &&
        (gloveAccepted ? accepted && MobileBladeGloveBasicAttackContract.IsStateValid(state.GloveBasicAttack, state.ServerTimeMs, state.CooldownClockValid) : state.GloveBasicAttack is null) &&
        (staffAccepted ? accepted && MobileBladeStaffBasicAttackContract.IsStateValid(state.StaffBasicAttack, state.ServerTimeMs, state.CooldownClockValid) : state.StaffBasicAttack is null);
    private void ObserveBasicAttackState(MobileTumoDemoState state)
    {
        if (state.BasicAttack is not { } basic) return;
        if (_bladeGasSupply is not null && _tumoState?.BasicAttack != basic)
            throw new InvalidDataException("blade_basic_supply_changed_state");
        if (_tumoState?.BasicAttack is { } old && old.Definition != basic.Definition)
            throw new InvalidDataException("blade_basic_definition_changed");
        if (_bladeBasicCooldown is { } previous && basic.ReadyAtMs < previous.Deadline)
            throw new InvalidDataException("blade_basic_cooldown_regression");
        if (_bladeBasicCooldown is not { } same || same.Deadline != basic.ReadyAtMs || same.ServerTime != state.ServerTimeMs)
            _bladeBasicCooldown = new(basic.ReadyAtMs, state.ServerTimeMs, Math.Max(0, basic.ReadyAtMs - state.ServerTimeMs), BladeCooldownNow());
    }
    private void ObserveBladeBasicAttackState(MobileTumoDemoState state)
    {
        if (state.BladeBasicAttack is not { } basic) return;
        if (_bladeGasSupply is not null && _tumoState?.BladeBasicAttack != basic)
            throw new InvalidDataException("blade_blade_basic_supply_changed_state");
        if (_tumoState?.BladeBasicAttack is { } old && old.Definition != basic.Definition)
            throw new InvalidDataException("blade_blade_basic_definition_changed");
        if (_bladeBladeBasicCooldown is { } previous && basic.ReadyAtMs < previous.Deadline)
            throw new InvalidDataException("blade_blade_basic_cooldown_regression");
        if (_bladeBladeBasicCooldown is not { } same || same.Deadline != basic.ReadyAtMs || same.ServerTime != state.ServerTimeMs)
            _bladeBladeBasicCooldown = new(basic.ReadyAtMs, state.ServerTimeMs, Math.Max(0, basic.ReadyAtMs - state.ServerTimeMs), BladeCooldownNow());
    }
    private void ObserveGloveBasicAttackState(MobileTumoDemoState state)
    {
        if (state.GloveBasicAttack is not { } basic) return;
        if (_bladeGasSupply is not null && _tumoState?.GloveBasicAttack != basic)
            throw new InvalidDataException("blade_glove_basic_supply_changed_state");
        if (_tumoState?.GloveBasicAttack is { } old && old.Definition != basic.Definition)
            throw new InvalidDataException("blade_glove_basic_definition_changed");
        if (_bladeGloveBasicCooldown is { } previous && basic.ReadyAtMs < previous.Deadline)
            throw new InvalidDataException("blade_glove_basic_cooldown_regression");
        if (_bladeGloveBasicCooldown is not { } same || same.Deadline != basic.ReadyAtMs || same.ServerTime != state.ServerTimeMs)
            _bladeGloveBasicCooldown = new(basic.ReadyAtMs, state.ServerTimeMs, Math.Max(0, basic.ReadyAtMs - state.ServerTimeMs), BladeCooldownNow());
    }
    private void ObserveStaffBasicAttackState(MobileTumoDemoState state)
    {
        if (state.StaffBasicAttack is not { } basic) return;
        if (_bladeGasSupply is not null && _tumoState?.StaffBasicAttack != basic)
            throw new InvalidDataException("blade_staff_basic_supply_changed_state");
        if (_tumoState?.StaffBasicAttack is { } old && old.Definition != basic.Definition)
            throw new InvalidDataException("blade_staff_basic_definition_changed");
        if (_bladeStaffBasicCooldown is { } previous && basic.ReadyAtMs < previous.Deadline)
            throw new InvalidDataException("blade_staff_basic_cooldown_regression");
        if (_bladeStaffBasicCooldown is not { } same || same.Deadline != basic.ReadyAtMs || same.ServerTime != state.ServerTimeMs)
            _bladeStaffBasicCooldown = new(basic.ReadyAtMs, state.ServerTimeMs, Math.Max(0, basic.ReadyAtMs - state.ServerTimeMs), BladeCooldownNow());
    }
    private static bool TumoImpactStageValid(MobileBladeActionDefinition? definition, int stage) =>
        MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(definition) ? stage is >= 1 and <= 3 : stage == 3;
    private static bool TumoImpactPlanComplete(MobileBladeActionDefinition definition, int consumed, bool skipped) =>
        MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(definition)
            ? !skipped && MobileBladeBasicAttackContract.IsCompletedImpactCount(consumed)
            : MobileBladeRootCombatContract.IsImpactPlanComplete(definition, consumed, skipped);
    public bool RequestBladeActionDemoState() => CanUseBladeActionDemo && RequestTumoState();
    private bool RequestTumoState()
    {
        if (!CanUseBladePresentation || _tumoStateRequest is not null || _bladeGasSupply is not null) return false;
        _tumoSending = true;
        try { _tumoStateRequest = SendControl(MobileTumoDemoOp.StateRequest, new EmptyRequest()); return true; }
        finally { _tumoSending = false; }
    }
    private bool AdmitTumoDemoControl(ushort opcode, Versioned value) => opcode == MobileTumoDemoOp.StateRequest &&
        _tumoSending && CanUseBladePresentation && value is EmptyRequest;
    private Versioned PrepareTumoDemoAuthentication(ushort opcode, Versioned value)
    {
        if (opcode is Op.AuthLogin or Op.AuthRegister && value is AuthRequest a)
        {
            if (a.TumoDemo) throw new InvalidOperationException(MobileBladeActionContract.LegacyReplacementError);
            if (a.BladeActionDemo && !EnableBladeActionDemo) throw new InvalidOperationException("mobile_blade_action_demo_not_enabled");
            if (a.BladeRootCombat && !EnableBladeRootCombat) throw new InvalidOperationException("mobile_blade_root_combat_not_enabled");
            if (a.BladeRootField && !EnableBladeRootField) throw new InvalidOperationException("mobile_blade_root_field_not_enabled");
            if (a.BladeRootEndurance && !EnableBladeRootEndurance) throw new InvalidOperationException("mobile_blade_root_endurance_not_enabled");
            _bladeRootStaffBasicAttackAccepted = false; _bladeRootGloveBasicAttackAccepted = false; _bladeRootBladeBasicAttackAccepted = false; _bladeRootBasicAttackAccepted = false; _bladeRootEnemyChaseAccepted = false; _bladeRootEnemyCombatAccepted = false; RetireBladeEnemyCombat(); _wuxiangObserverAccepted = false; _bladeObserverAccepted = false; _bladeObserverGloveGroupAccepted = false; _bladeObserverCompleteAccepted = false; RetireBladeObserver();
            _registeredTargetHealth=null;_tumoDemoAccepted = false; _bladeRootCombatAccepted = false; _bladeRootFieldAccepted = false; _bladeRootEnduranceAccepted = false; _bladeRootEnduranceCampAccepted = false; return a with { RegisteredSkillTargetsSha256=EnableRegisteredSkillTargets?RegisteredSkillTargets.Sha256:null, WuxiangObserverVersion = BladeRootMode && EnableWuxiangObserver ? MobileWuxiangObserverContract.PolicyVersion : 0, WuxiangObserverSha256 = BladeRootMode && EnableWuxiangObserver ? MobileWuxiangObserverContract.CapabilitySha256 : null, SkillCostConfigurationSha256 = BladeRootMode ? MobileSkillCostDomains.SourceDigest : null, PlayerRootCatalogVersion = BladeRootMode ? MobileBladeRootCombatContract.ActionCatalogVersion : 0, BladeRootEnduranceCamp = EnableBladeRootEndurance&&!EnableRegisteredSkillTargets, BladeRootEnduranceCampVersion = EnableBladeRootEndurance&&!EnableRegisteredSkillTargets ? MobileBladeEnduranceCampContract.CatalogVersion : 0, BladeRootStaffBasicAttack = BladeRootMode, BladeRootGloveBasicAttack = BladeRootMode, BladeRootBladeBasicAttack = BladeRootMode, BladeRootBasicAttack = BladeRootMode, BladeRootEnemyChase = BladeRootMode, BladeRootEnemyCombat = BladeRootMode, BladeRootObserver = BladeRootMode, BladeRootObserverGloveGroup = BladeRootMode, BladeRootObserverComplete = BladeRootMode, TumoDemo = false, BladeActionDemo = EnableBladeActionDemo, BladeRootCombat = EnableBladeRootCombat, BladeRootField = EnableBladeRootField, BladeRootEndurance = EnableBladeRootEndurance };
        }
        if (opcode == Op.AuthResume && value is ResumeRequest r)
        {
            if (r.TumoDemo) throw new InvalidOperationException(MobileBladeActionContract.LegacyReplacementError);
            if (r.BladeActionDemo && !EnableBladeActionDemo) throw new InvalidOperationException("mobile_blade_action_demo_not_enabled");
            if (r.BladeRootCombat && !EnableBladeRootCombat) throw new InvalidOperationException("mobile_blade_root_combat_not_enabled");
            if (r.BladeRootField && !EnableBladeRootField) throw new InvalidOperationException("mobile_blade_root_field_not_enabled");
            if (r.BladeRootEndurance && !EnableBladeRootEndurance) throw new InvalidOperationException("mobile_blade_root_endurance_not_enabled");
            _bladeRootStaffBasicAttackAccepted = false; _bladeRootGloveBasicAttackAccepted = false; _bladeRootBladeBasicAttackAccepted = false; _bladeRootBasicAttackAccepted = false; _bladeRootEnemyChaseAccepted = false; _bladeRootEnemyCombatAccepted = false; RetireBladeEnemyCombat(); _wuxiangObserverAccepted = false; _bladeObserverAccepted = false; _bladeObserverGloveGroupAccepted = false; _bladeObserverCompleteAccepted = false; RetireBladeObserver();
            _registeredTargetHealth=null;_tumoDemoAccepted = false; _bladeRootCombatAccepted = false; _bladeRootFieldAccepted = false; _bladeRootEnduranceAccepted = false; _bladeRootEnduranceCampAccepted = false; return r with { RegisteredSkillTargetsSha256=EnableRegisteredSkillTargets?RegisteredSkillTargets.Sha256:null, WuxiangObserverVersion = BladeRootMode && EnableWuxiangObserver ? MobileWuxiangObserverContract.PolicyVersion : 0, WuxiangObserverSha256 = BladeRootMode && EnableWuxiangObserver ? MobileWuxiangObserverContract.CapabilitySha256 : null, SkillCostConfigurationSha256 = BladeRootMode ? MobileSkillCostDomains.SourceDigest : null, PlayerRootCatalogVersion = BladeRootMode ? MobileBladeRootCombatContract.ActionCatalogVersion : 0, BladeRootEnduranceCamp = EnableBladeRootEndurance&&!EnableRegisteredSkillTargets, BladeRootEnduranceCampVersion = EnableBladeRootEndurance&&!EnableRegisteredSkillTargets ? MobileBladeEnduranceCampContract.CatalogVersion : 0, BladeRootStaffBasicAttack = BladeRootMode, BladeRootGloveBasicAttack = BladeRootMode, BladeRootBladeBasicAttack = BladeRootMode, BladeRootBasicAttack = BladeRootMode, BladeRootEnemyChase = BladeRootMode, BladeRootEnemyCombat = BladeRootMode, BladeRootObserver = BladeRootMode, BladeRootObserverGloveGroup = BladeRootMode, BladeRootObserverComplete = BladeRootMode, TumoDemo = false, BladeActionDemo = EnableBladeActionDemo, BladeRootCombat = EnableBladeRootCombat, BladeRootField = EnableBladeRootField, BladeRootEndurance = EnableBladeRootEndurance };
        }
        if (opcode == Op.Logout) { _bladeRootStaffBasicAttackAccepted = false; _bladeRootGloveBasicAttackAccepted = false; _bladeRootBladeBasicAttackAccepted = false; _bladeRootBasicAttackAccepted = false; _bladeRootEnemyChaseAccepted = false; _bladeRootEnemyCombatAccepted = false; RetireBladeEnemyCombat(); _wuxiangObserverAccepted = false; _bladeObserverAccepted = false; _bladeObserverGloveGroupAccepted = false; _bladeObserverCompleteAccepted = false; RetireBladeObserver(); _registeredTargetHealth=null;_tumoDemoAccepted = false; _bladeRootCombatAccepted = false; _bladeRootFieldAccepted = false; _bladeRootEnduranceAccepted = false; _bladeRootEnduranceCampAccepted = false; }
        return value;
    }
    private int _acceptedRootCatalogVersion;
    private string? _acceptedSkillCostIdentity;
    private sealed record TumoAuthenticationDecision(int AcceptedRootCatalogVersion, bool WuxiangObserverAccepted, bool BladeRootStaffBasicAttackAccepted, bool BladeRootGloveBasicAttackAccepted, bool BladeRootBladeBasicAttackAccepted, bool BladeRootBasicAttackAccepted, bool BladeRootEnemyChaseAccepted, bool BladeRootEnemyCombatAccepted, bool BladeObserverAccepted, bool BladeObserverGloveGroupAccepted, bool BladeObserverCompleteAccepted, bool BladeRootEnduranceCampAccepted, bool TumoDemoAccepted, bool BladeRootCombatAccepted, bool BladeRootFieldAccepted, bool BladeRootEnduranceAccepted){internal MobileNpcHealthDomainV2? RegisteredHealth{get;init;}};
    private TumoAuthenticationDecision PreflightTumoAuthentication(AuthResult auth)
    {
        if(auth.RegisteredSkillTargetsSha256!=(EnableRegisteredSkillTargets?RegisteredSkillTargets.Sha256:null))throw new InvalidDataException("registered_targets_not_accepted");
        if(EnableRegisteredSkillTargets){if(auth.RegisteredTargetHealthDomain is not{GsTemplateKey:"无赖",GsBaseHp:144,NewMultiplier:1,MaxHp:144} rh||auth.BladeRootEnduranceCampAccepted)throw new InvalidDataException("registered_target_health_auth");MobileNpcHealthDomainContract.ValidateDescriptor(rh);}else if(auth.RegisteredTargetHealthDomain is not null)throw new InvalidDataException("registered_target_health_unrequested");
        bool wuxiangObserverAccepted = PreflightWuxiangObserverAuthentication(auth);
        if(!MobileSkillCostDomains.AcceptsServerCatalog(BladeRootMode,auth.PlayerRootCatalogVersion))throw new InvalidDataException(MobilePlayerRootExtensionContract.UpgradeError);
        if(auth.BladeRootStaffBasicAttackAccepted&&(!BladeRootMode||!auth.BladeRootBasicAttackAccepted))throw new InvalidDataException("blade_staff_basic_unrequested_capability");
        bool bladeRootStaffBasicAttackAccepted=BladeRootMode&&auth.BladeRootStaffBasicAttackAccepted;
        if(auth.BladeRootGloveBasicAttackAccepted&&(!BladeRootMode||!auth.BladeRootBasicAttackAccepted))throw new InvalidDataException("blade_glove_basic_unrequested_capability");
        bool bladeRootGloveBasicAttackAccepted=BladeRootMode&&auth.BladeRootGloveBasicAttackAccepted;
        if(auth.BladeRootBladeBasicAttackAccepted&&(!BladeRootMode||!auth.BladeRootBasicAttackAccepted))throw new InvalidDataException("blade_blade_basic_unrequested_capability");
        bool bladeRootBladeBasicAttackAccepted=BladeRootMode&&auth.BladeRootBladeBasicAttackAccepted;
        if(auth.BladeRootBasicAttackAccepted&&(!BladeRootMode||!auth.BladeRootObserverAccepted))throw new InvalidDataException("blade_basic_unrequested_capability");
        bool bladeRootBasicAttackAccepted=BladeRootMode&&auth.BladeRootBasicAttackAccepted;
        if(auth.BladeRootEnemyChaseAccepted&&(!BladeRootMode||!auth.BladeRootEnemyCombatAccepted||!auth.BladeRootObserverAccepted))throw new InvalidDataException("blade_enemy_chase_unrequested_capability");
        bool bladeRootEnemyChaseAccepted=BladeRootMode&&auth.BladeRootEnemyChaseAccepted;
        if(auth.BladeRootEnemyCombatAccepted&&(!BladeRootMode||!auth.BladeRootObserverAccepted))throw new InvalidDataException("blade_enemy_unrequested_capability");
        bool bladeRootEnemyCombatAccepted=BladeRootMode&&auth.BladeRootEnemyCombatAccepted;
        if(auth.BladeRootObserverCompleteAccepted&&(!BladeRootMode||!auth.BladeRootObserverAccepted))throw new InvalidDataException("blade_observer_complete_unrequested_capability");
        if(auth.BladeRootObserverGloveGroupAccepted&&(!BladeRootMode||!auth.BladeRootObserverAccepted))throw new InvalidDataException("blade_observer_glove_group_unrequested_capability");
        if(auth.BladeRootObserverAccepted&&!BladeRootMode)throw new InvalidDataException("blade_observer_unrequested_capability");
        bool bladeObserverAccepted=BladeRootMode&&auth.BladeRootObserverAccepted;
        bool bladeObserverGloveGroupAccepted=bladeObserverAccepted&&auth.BladeRootObserverGloveGroupAccepted;
        bool bladeObserverCompleteAccepted=bladeObserverAccepted&&auth.BladeRootObserverCompleteAccepted;
        if (auth.TumoDemoAccepted || auth.BladeActionDemoAccepted != EnableBladeActionDemo || auth.BladeRootCombatAccepted != EnableBladeRootCombat || auth.BladeRootFieldAccepted != EnableBladeRootField || auth.BladeRootEnduranceAccepted != EnableBladeRootEndurance)
            throw new InvalidDataException("mobile_blade_action_demo_capability_not_accepted");
        if (auth.BladeRootEnduranceCampAccepted && (!EnableBladeRootEndurance || !auth.BladeRootEnduranceAccepted)) throw new InvalidDataException("blade_endurance_camp_unrequested_capability");
        if (auth.BladeRootEnduranceCampVersion != (auth.BladeRootEnduranceCampAccepted ? MobileBladeEnduranceCampContract.CatalogVersion : 0)) throw new InvalidDataException("blade_endurance_camp_catalog_version");
        bool bladeRootEnduranceCampAccepted = EnableBladeRootEndurance && auth.BladeRootEnduranceCampAccepted;
        bool tumoDemoAccepted = auth.BladeActionDemoAccepted; bool bladeRootCombatAccepted = auth.BladeRootCombatAccepted; bool bladeRootFieldAccepted = auth.BladeRootFieldAccepted; bool bladeRootEnduranceAccepted = auth.BladeRootEnduranceAccepted;
        return new TumoAuthenticationDecision(BladeRootMode ? auth.PlayerRootCatalogVersion : 0, wuxiangObserverAccepted, bladeRootStaffBasicAttackAccepted, bladeRootGloveBasicAttackAccepted, bladeRootBladeBasicAttackAccepted, bladeRootBasicAttackAccepted, bladeRootEnemyChaseAccepted, bladeRootEnemyCombatAccepted, bladeObserverAccepted, bladeObserverGloveGroupAccepted, bladeObserverCompleteAccepted, bladeRootEnduranceCampAccepted, tumoDemoAccepted, bladeRootCombatAccepted, bladeRootFieldAccepted, bladeRootEnduranceAccepted){RegisteredHealth=auth.RegisteredTargetHealthDomain};
    }
    private void CommitTumoAuthentication(TumoAuthenticationDecision decision)
    {
        _registeredTargetHealth=decision.RegisteredHealth;
        _acceptedRootCatalogVersion = decision.AcceptedRootCatalogVersion;
        _wuxiangObserverAccepted = decision.WuxiangObserverAccepted;
        _bladeRootStaffBasicAttackAccepted = decision.BladeRootStaffBasicAttackAccepted;
        _bladeRootGloveBasicAttackAccepted = decision.BladeRootGloveBasicAttackAccepted;
        _bladeRootBladeBasicAttackAccepted = decision.BladeRootBladeBasicAttackAccepted;
        _bladeRootBasicAttackAccepted = decision.BladeRootBasicAttackAccepted;
        _bladeRootEnemyChaseAccepted = decision.BladeRootEnemyChaseAccepted;
        _bladeRootEnemyCombatAccepted = decision.BladeRootEnemyCombatAccepted;
        _bladeObserverAccepted = decision.BladeObserverAccepted;
        _bladeObserverGloveGroupAccepted = decision.BladeObserverGloveGroupAccepted;
        _bladeObserverCompleteAccepted = decision.BladeObserverCompleteAccepted;
        _bladeRootEnduranceCampAccepted = decision.BladeRootEnduranceCampAccepted;
        _tumoDemoAccepted = decision.TumoDemoAccepted;
        _bladeRootCombatAccepted = decision.BladeRootCombatAccepted;
        _bladeRootFieldAccepted = decision.BladeRootFieldAccepted;
        _bladeRootEnduranceAccepted = decision.BladeRootEnduranceAccepted;
    }
    private void ReceiveTumoDemoState(Jianxia2.Shared.Packet packet)
    {
        if (!CanUseBladePresentation) throw new InvalidDataException("mobile_tumo_demo_state_scope");
        var state = ReadControl<MobileTumoDemoState>(packet);
        if (state.RequestId.Length != 0)
        {
            if (state.RequestId != _tumoStateRequest) return;
            if (!Correlate(state.RequestId, MobileTumoDemoOp.StateRequest)) return;
            _tumoStateRequest = null;
        }
        ValidateTumoDemoState(state);
        if(EquipmentState is{} configuredState&&!configuredState.MatchesConfiguredWeaponState(state.Weapon))return;
        if (_tumoState is { } previous)
        {
            if (state.Generation != previous.Generation || state.MovementSession != previous.MovementSession)
                throw new InvalidDataException("mobile_tumo_demo_state_owner");
            if (state.StateSequence <= previous.StateSequence) return;
            if (state.PlayerRevision < previous.PlayerRevision || state.Revision < previous.Revision ||
                (!BladeRootMode && state.ServerTimeMs < previous.ServerTimeMs) || state.NextCastSequence < previous.NextCastSequence)
                throw new InvalidDataException("mobile_tumo_demo_state_regression");
        }
        if (_tumoCatalog is not null && !_tumoCatalog.SequenceEqual(state.Definitions))
            throw new InvalidDataException("mobile_blade_action_catalog_changed_in_scope");
        if (_tumoRoot is { } pending && state.PendingCastSerial == pending.Serial &&
            (state.PendingDefinitionId != pending.Definition.DefinitionId || pending.Instance != 0 && state.PendingCastInstance != pending.Instance))
            throw new InvalidDataException("mobile_blade_action_pending_definition");
        ValidateAggregatedQiTransition(state);
        bool suppliedGas = ValidateBladeGasStateTransition(state);
        var fieldTargets = UsesBladeRootTargetDirectory ? BindBladeRootFieldTargets(state) : null;
        ObserveBasicAttackState(state);
        ObserveBladeBasicAttackState(state);
        ObserveGloveBasicAttackState(state);
        ObserveStaffBasicAttackState(state);
        ObserveBladeCooldownState(state);
        ObserveBladeRootImpactState(state);
        _tumoCatalog ??= state.Definitions.ToArray();
        _tumoKnownTarget = null; _tumoKnownCreation = null;
        if (state.TargetKnown)
        {
            if (OrdinaryScope is not { } scope || scope.Registry.FindController(ObjGuid.Create(state.TargetUid, 10)) is not { } target || !scope.Current(target))
                throw new InvalidDataException("mobile_tumo_demo_target_not_created");
            _tumoKnownTarget = target; _tumoKnownCreation = target.CreationIdentity;
        }
        if (fieldTargets is not null) CommitBladeRootFieldTargets(fieldTargets);
        AcceptChanyuanTumoState(state);
        ObserveWuxiangState(state);
        ObserveSelfSupportState(state);
        _tumoState = state; _tumoError = state.Code;
        if (suppliedGas) { _bladeGasSupply = null; _bladeGasSupplyError = ""; }
        if (_tumoRoot is null && _tumoAwaitFresh && state.StateSequence > _tumoFreshFloor) _tumoAwaitFresh = false;
        // An empty snapshot cannot reject an unanswered187 or terminate an accepted root.
    }
    private void ValidateAuthenticatedRootCatalog(int catalog)
    {
        if(BladeRootMode&&(_acceptedRootCatalogVersion==0||catalog!=_acceptedRootCatalogVersion))throw new InvalidDataException(MobilePlayerRootExtensionContract.UpgradeError);
    }
    private void ValidateTumoDemoState(MobileTumoDemoState s)
    {
        ValidateAuthenticatedRootCatalog(s.ActionCatalogVersion);
        if(BladeRootMode&&!(EnableRegisteredSkillTargets?RegisteredTargetSourceStateValid(s,RecoveryQiRuntimeMode):MobileAggregatedQiRecoveryWireContract.MatchesState(s,RecoveryQiRuntimeMode)))throw new InvalidDataException("aggregated_qi_recovery_live_definition_pin");
        if(BladeRootMode&&(_acceptedSkillCostIdentity!=MobileSkillCostDomains.SourceDigest||!MobileSkillCostDomains.MatchesCatalogVersion(s.ActionCatalogVersion,s.Definitions)))throw new InvalidDataException(MobilePlayerRootExtensionContract.UpgradeError);
        if (s.PolicyId != (EnableBladeRootEndurance ? MobileBladeRootEnduranceContract.PolicyId : EnableBladeRootField ? MobileBladeRootFieldContract.PolicyId : EnableBladeRootCombat ? MobileBladeRootCombatContract.PolicyId : MobileBladeActionContract.PolicyId) || !s.Enabled || s.CharacterId != HeroGuid.Uid ||
            s.Generation <= 0 || string.IsNullOrEmpty(s.MovementSession) || s.MovementSession.Length > 128 ||
            s.MapId != EnteredMap!.InstanceGuid.MapId || s.StateSequence <= 0 || s.PositionRevision < 0 || s.PlayerRevision < 0 ||
            s.Revision < 0 || s.ServerTimeMs < 0 || s.SourceSkillId != 0 || s.DisplaySkillId != 0 || s.Level != 0 || s.ManaCost != 0 ||
            !(BladeRootMode ? MobileSkillCostDomains.MatchesCatalogVersion(s.ActionCatalogVersion,s.Definitions) : s.ActionCatalogVersion==MobileBladeActionContract.ActionCatalogVersion&&MobileBladeActionContract.IsCatalogShapeValid(s.Definitions)) ||
            BladeRootMode && s.Definitions!.Any(d=>MobileGunsaoRootContract.IsGunsao(d.DefinitionId)&&!MobileGunsaoRootContract.MatchesWorldDefinition(d,EnableBladeRootEndurance)) ||
            BladeRootMode && s.Definitions!.Any(d=>MobileMingjingRootContract.IsMingjing(d.DefinitionId)&&!MobileMingjingRootContract.MatchesWorldDefinition(d,EnableBladeRootEndurance)) ||
            BladeRootMode&&s.Definitions.Any(d=>MobileBawangRootContract.IsBawang(d.DefinitionId)&&!MobileBawangRootContract.MatchesWorldDefinition(d,EnableBladeRootEndurance?MobileBladeRootEnduranceContract.RuntimeMode:EnableBladeRootField?MobileBladeRootFieldContract.RuntimeMode:MobileBladeRootCombatContract.RuntimeMode)) ||
            BladeRootMode&&s.Definitions.Any(d=>MobileLiuheRootContract.IsLiuhe(d.DefinitionId)&&!MobileLiuheRootContract.MatchesWorldDefinition(d,EnableBladeRootEndurance?MobileBladeRootEnduranceContract.RuntimeMode:EnableBladeRootField?MobileBladeRootFieldContract.RuntimeMode:MobileBladeRootCombatContract.RuntimeMode)) ||
            s.RootImpact is not null && (!BladeRootMode || !BladeRootWitnessShapeValid(s.RootImpact)) ||
            s.NextCastSequence <= 0 || !TumoTargetStateShapeValid(s) || !TumoTargetHealthShapeValid(s, EnableBladeRootEndurance,EnableRegisteredSkillTargets) ||
            !(BladeRootMode ? MobileDachengPassiveContract.IsGrantValid(s.DachengPassive) : s.DachengPassive is null) ||
            !TumoBasicStateShapeValid(s, _bladeRootBasicAttackAccepted && BladeRootMode, _bladeRootBladeBasicAttackAccepted && BladeRootMode, _bladeRootGloveBasicAttackAccepted && BladeRootMode, _bladeRootStaffBasicAttackAccepted && BladeRootMode) || !TumoCooldownStateShapeValid(s, BladeRootMode) || !TumoGasStateShapeValid(s, BladeRootMode) ||
            (BladeRootMode ? !MobileAggregatedQiRecoveryContract.IsViewValid(s.AggregatedQi) : s.AggregatedQi is not null) ||
            (s.PendingCastSerial == 0) != (s.PendingCastInstance == 0) || s.PendingDefinitionId is null ||
            (s.PendingCastSerial == 0 ? s.PendingDefinitionId.Length != 0 : !(s.Definitions.Any(d => d.DefinitionId == s.PendingDefinitionId) || _bladeRootBasicAttackAccepted && s.BasicAttack?.Definition.DefinitionId == s.PendingDefinitionId || _bladeRootBladeBasicAttackAccepted && s.BladeBasicAttack?.Definition.DefinitionId == s.PendingDefinitionId || _bladeRootGloveBasicAttackAccepted && s.GloveBasicAttack?.Definition.DefinitionId == s.PendingDefinitionId || _bladeRootStaffBasicAttackAccepted && s.StaffBasicAttack?.Definition.DefinitionId == s.PendingDefinitionId)) ||
            s.Status is not ("loading" or "save_pending" or "wrong_map" or "weapon_required" or "target_unavailable" or "moving" or "mana_insufficient" or "busy" or "clock_unavailable" or "ready") ||
            s.Available != (s.Status == "ready") || s.Available && (!s.Saved || s.PendingCastSerial != 0) ||
            s.Code is null || s.Code.Length > 256 || s.Weapon is not { } w || w.InventoryRevision < 0)
            throw new InvalidDataException("mobile_tumo_demo_state_domain");
        uint expectedWire=MobileRootWeaponInventoryCatalog.KnownWire(HeroGuid.Uid,w.Type,BladeRootMode&&_rootWeaponSupplyAccepted);
        long expectedInstance=MobileRootWeaponInventoryCatalog.KnownInstance(w.Type,BladeRootMode&&_rootWeaponSupplyAccepted);
        if(BladeRootMode&&_configuredEquipmentAccepted&&_configuredEquipmentView?.Items.Any(i=>i.Type==w.Type&&i.Guid==w.WireGuid&&i.Serial==w.Serial&&i.Instance==w.SourceInstanceId)==true){expectedWire=w.WireGuid;expectedInstance=w.SourceInstanceId;}
        if (w.Known && (expectedWire==0||w.WireGuid!=expectedWire||w.Serial!=w.WireGuid||w.SourceInstanceId!=expectedInstance||
            !BladeRootMode&&w.Type!=1001||w.SourceGeneration!=1||w.BagSlot is < -1 or >63)||w.Approved&&!w.Known||!w.Known&&w.BagSlot!=-2)
            throw new InvalidDataException("mobile_tumo_demo_weapon_qualification");
    }
    private bool ReceiveTumoDemoFailure(ActionResult result)
    {
        if (result.RequestOpcode != MobileTumoDemoOp.StateRequest || result.RequestId != _tumoStateRequest) return false;
        if (result.Success) throw new InvalidDataException("mobile_tumo_demo_unexpected_success_result");
        _tumoStateRequest = null; _tumoError = result.Error;
        return true; // Caller already correlated the exact request; never clears an active cast.
    }
    private bool TryReceiveTumoDemoWorld(MobilePacket packet)
    {
        if(TryReceiveMobileWuxiangWorld(packet))return true;
        if(TryReceiveMobileSelfSupportWorld(packet))return true;
        if (!(EnableBladeActionDemo || BladeRootMode) || !(packet.Opcode is 188 or 193 or 194 or 195 or 197 || BladeRootMode && packet.Opcode == 176)) return false;
        if (!CanUseBladePresentation) throw new InvalidDataException("mobile_tumo_demo_world_scope");
        if (packet.Opcode == 176) { ReceiveBladeRootHurt(MobileWorldCodec.DecodeUnitHurt(packet)); return true; }
        if (packet.Opcode == 188) { ReceiveTumoReply(MobileWorldCodec.DecodeSpellCastResponse(packet)); return true; }
        if (packet.Opcode == 197) { ReceiveTumoStop(MobileWorldCodec.DecodeSpellStop(packet)); return true; }
        ReceiveTumoStage(packet); return true;
    }
    private bool OldTumoSerial(uint serial)
    {
        if (serial == 0 || serial > _tumoSerial) throw new InvalidDataException("mobile_tumo_demo_serial");
        return _tumoRoot is null || serial < _tumoRoot.Serial;
    }
    private TumoRoot RequireTumoRoot(uint serial, ulong instance, ObjGuid caster, ObjGuid target, bool requireTargetCurrent)
    {
        if (_tumoRoot is not { } root || root.Serial != serial || root.Instance == 0 || root.Instance != instance ||
            root.Epoch != ScopeEpoch || !ReferenceEquals(root.Scope, OrdinaryScope) || !ReferenceEquals(root.Hero, Presentation.Hero) ||
            !CanMutateLivingHero || caster != HeroGuid || target != root.Target.Guid ||
            !ReferenceEquals(root.TargetCreation, root.Target.CreationIdentity) || requireTargetCurrent && (!root.Scope.Current(root.Target) || BladeRootMode && root.Target.RefreshCount != root.TargetRefresh))
            throw new InvalidDataException("mobile_tumo_demo_root_owner");
        return root;
    }
    private void ReceiveTumoReply(MobileSpellCastResponse reply)
    {
        if (OldTumoSerial(reply.SpellSerial)) return;
        if (_tumoRoot is not { Instance: 0 } root || root.Serial != reply.SpellSerial || root.Epoch != ScopeEpoch ||
            !ReferenceEquals(root.Scope, OrdinaryScope) || !ReferenceEquals(root.Hero, Presentation.Hero))
            throw new InvalidDataException("mobile_tumo_demo_reply_owner");
        if (reply.Error != 0)
        {
            if (reply.Error != 1 || reply.InstanceId != 0) throw new InvalidDataException("mobile_tumo_demo_rejection_shape");
            _tumoRoot = null; _tumoStage = 0; _rootChantProgress.Clear(); ResetBladeRootImpact(); _tumoAwaitFresh = true; _tumoFreshFloor = _tumoState?.StateSequence ?? 0;
            _tumoError = "tumo_demo_request_rejected"; return;
        }
        if (reply.InstanceId == 0 || !root.Scope.Current(root.Target)) throw new InvalidDataException("mobile_tumo_demo_accept_identity");
        _tumoRoot = root with { Instance = reply.InstanceId };
    }
    private void ReceiveTumoStage(MobilePacket packet)
    {
        var s = MobileWorldCodec.DecodeSpellStage(packet);
        if (s.SpellId > int.MaxValue || BladeDefinition((int)s.SpellId) is null || s.Level != 1 || s.SubSkillId != 0 || s.Flags != 0 || s.CastSpeed != 1 ||
            s.Caster != HeroGuid || !MobileTargetCastDirection.IsLegal(s.Direction))
            throw new InvalidDataException("mobile_tumo_demo_stage_shape");
        if (OldTumoSerial(s.SpellSerial)) return;
        var root = RequireTumoRoot(s.SpellSerial, s.InstanceId, s.Caster, s.Target, true);
        if (s.SpellId != root.Definition.DisplaySkillId || s.Level != root.Definition.Level)
            throw new InvalidDataException("mobile_blade_action_stage_definition");
        uint duration = packet.Opcode switch { 193 => root.Definition.ChantMilliseconds, 194 => root.Definition.ChannelMilliseconds,
            195 => root.Definition.CastMilliseconds, _ => throw new InvalidDataException("mobile_tumo_demo_stage_opcode") };
        int expected = packet.Opcode - 193;
        if (_tumoStage != expected || s.AnimationTime != duration) throw new InvalidDataException("mobile_tumo_demo_stage_order");
        _tumoStage = expected + 1;
        AddTumoEvent(packet.Opcode switch { 193 => MobileTumoDemoEventKind.Chant, 194 => MobileTumoDemoEventKind.Channel, _ => MobileTumoDemoEventKind.Cast }, root, s.Position, s.Direction, duration, targetPosition: s.TargetPosition);
        // Publish display timing only after the actual accepted event is recorded.
        if(packet.Opcode==193)_rootChantProgress.Accepted(root,duration,_milliseconds());else _rootChantProgress.Clear();
    }
    private void ReceiveTumoStop(MobileSpellStop stop)
    {
        if (stop.SpellId > int.MaxValue || BladeDefinition((int)stop.SpellId) is null || stop.Level != 1 || stop.Flags != 0 || stop.Caster != HeroGuid ||
            !MobileTargetCastDirection.IsLegal(stop.Direction)) throw new InvalidDataException("mobile_tumo_demo_stop_shape");
        if (OldTumoSerial(stop.SpellSerial)) return;
        var root = RequireTumoRoot(stop.SpellSerial, stop.InstanceId, stop.Caster, stop.Target, false);
        if (stop.SpellId != root.Definition.DisplaySkillId || stop.Level != root.Definition.Level)
            throw new InvalidDataException("mobile_blade_action_stop_definition");
        if (_tumoStage < 1 || !stop.IsCanceled && _tumoStage != 3) throw new InvalidDataException("mobile_tumo_demo_stop_order");
        if (BladeRootMode && (_bladeRootWitness is not null || !stop.IsCanceled &&
            !TumoImpactPlanComplete(root.Definition, _bladeRootImpactsConsumed, _bladeRootFirstImpactLethalSkip)))
            throw new InvalidDataException("mobile_blade_root_stop_before_hurt");
        AddTumoEvent(MobileTumoDemoEventKind.Stop, root, stop.Position, stop.Direction, 0, stop.IsCanceled, stop.InterruptBy, targetPosition: stop.TargetPosition);
        _tumoRoot = null; _tumoStage = 0; _rootChantProgress.Clear(); _tumoAwaitFresh = true; _tumoFreshFloor = _tumoState?.StateSequence ?? 0;
        _tumoError = ""; ResetBladeRootImpact();
    }
    private void AddTumoEvent(MobileTumoDemoEventKind kind, TumoRoot root, Vector3f position, Vector3f direction,
        uint duration, bool canceled = false, int interruptBy = 0, MobileUnitHurt? hurt = null, int impactOrdinal = 0, Vector3f? targetPosition = null)
    {
        if (_tumoEvents.Count == 128) _tumoEvents.RemoveAt(0);
        _tumoEvents.Add(new(checked(++_tumoEventSequence), kind, root.Epoch, HeroGuid, root.Hero, root.Target,
            root.TargetCreation, root.Serial, root.Instance, position, direction, duration, canceled, interruptBy) { TargetPosition = targetPosition, Definition = root.Definition, RootCombat = BladeRootMode, TargetRefreshCount = root.TargetRefresh,
                AttackResult = hurt?.AttackResult ?? 0, Damage = hurt?.Damage ?? 0, FinalHp = hurt?.FinalHp ?? 0, ImpactOrdinal = hurt is null ? 0 : impactOrdinal });
    }
    private void RetireTumoDemo()
    {
        _tumoWriteObservation = null; // Detach before cancellation can invoke a late observer.
        RetireChanyuan();
        RetireWuxiang();
        RetireSelfSupport();
        RetireBladeEnemyCombat();
        RetireWuxiangObserver();
        RetireBladeObserver();
        RetireBladeGasSupply();
        if (_tumoStateRequest is { } id) { _pending.Remove(id); _controlDeadline.Complete(id); }
        _tumoCancellation.Cancel(); _tumoCancellation.Dispose(); _tumoCancellation = new();
        _bladeBasicCooldown = null; _bladeBladeBasicCooldown = null; _bladeGloveBasicCooldown = null; _bladeStaffBasicCooldown = null;
        _tumoStateRequest = null; _tumoState = null; _tumoCatalog = null; _tumoRoot = null; _tumoStage = 0; _rootChantProgress.Clear();
        _tumoKnownTarget = null; _tumoKnownCreation = null; _tumoEvents.Clear(); _tumoError = ""; _tumoAwaitFresh = false;
        _tumoRetiredPrefix = null; ResetBladeRootImpact(); ResetBladeRootFieldTargets(); ClearBladeCooldownState();
        // Local issued SN/event high-water never resets or replays on a new scope.
    }
}
