using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum MobileTumoDemoEventKind { Chant, Channel, Cast, Stop }
public sealed record MobileTumoDemoEvent(long Sequence, MobileTumoDemoEventKind Kind, long ScopeEpoch,
    ObjGuid CasterGuid, object CasterCreation, New_OrdinaryObject Target, object TargetCreation,
    uint CastSerial, ulong CastInstance, Vector3f Position, Vector3f Direction, uint AnimationTime,
    bool IsCanceled = false, int InterruptBy = 0)
{
    public uint SkillId => 1038;
}

public sealed partial class MobileBootstrapClient
{
    public bool EnableTumoDemo { get; }
    private bool _tumoDemoAccepted, _tumoSending, _tumoAwaitFresh;
    private string? _tumoStateRequest;
    private MobileTumoDemoState? _tumoState;
    private string _tumoError = "";
    private uint _tumoSerial;
    private long _tumoEventSequence, _tumoRequestedAt, _tumoFreshFloor;
    private int _tumoStage;
    private CancellationTokenSource _tumoCancellation = new();
    private sealed record TumoRoot(long Epoch, New_OrdinaryRenderScope Scope, object Hero, New_OrdinaryObject Target,
        object TargetCreation, uint Serial, ulong Instance);
    private TumoRoot? _tumoRoot;
    private New_OrdinaryObject? _tumoKnownTarget;
    private object? _tumoKnownCreation;
    private readonly List<MobileTumoDemoEvent> _tumoEvents = [];
    private bool TumoDemoAdmitted => EnableTumoDemo && _tumoDemoAccepted;
    public bool CanUseTumoDemo => TumoDemoAdmitted && WorldOwnerCurrent && Connection.Connected &&
        Phase == MobileBootstrapPhase.InMap && Presentation.Hero is { AppearanceId: 1011, Gender: "male" };
    public MobileTumoDemoState? TumoDemoState => _tumoState;
    public string TumoDemoError => _tumoError.Length != 0 ? _tumoError :
        (_tumoRoot is not null || _tumoAwaitFresh) && _milliseconds() >= _tumoRequestedAt &&
        _milliseconds() - _tumoRequestedAt >= 5000 ? "tumo_demo_waiting_for_completion" : "";
    // NEW feedback deadline only; it never clears a pending root or grants a cast.
    public bool TumoDemoPending => _tumoRoot is not null || _tumoStateRequest is not null || _tumoAwaitFresh;
    public IReadOnlyList<MobileTumoDemoEvent> TumoDemoEvents => _tumoEvents.AsReadOnly();
    private bool TumoIdle => CanMutateLivingHero && Presentation.CurrentHp is > 0 &&
        RepeatedPath is { ActiveOperation: null, Motion.Moving: false } && MovementWritesCompleted && !MovementWritesFailed;
    public bool IsTumoDemoTarget(New_OrdinaryObject target) => CanUseTumoDemo && EnteredMap?.InstanceGuid.MapId == 8 &&
        OrdinaryScope is { } scope && scope.Current(target) && scope.AllowsCreature(target.Guid) &&
        target.Guid == ObjGuid.Create(MobileTumoDemoContract.TargetUid, 10) &&
        ReferenceEquals(target, _tumoKnownTarget) && ReferenceEquals(target.CreationIdentity, _tumoKnownCreation) &&
        _tumoState is { TargetKnown: true, TargetCreationGeneration: > 0 } && !target.Snapshot().Body.Unit.IsDead &&
        scope.Project(target).Asset == OrdinaryAssetContract.Creature1183;
    private bool TumoWeaponEquipped => _tumoState?.Weapon is { Known: true, Approved: true, BagSlot: -1 } weapon &&
        EquipmentState is { Active: true, Busy: false, TumoDomain: true } equipment && equipment.Hero == HeroGuid &&
        equipment.Items.Count == 1 && equipment.Items[0] is { Storage: 0, Slot: 10, TypeId: 1001 } item &&
        item.Guid == weapon.WireGuid && item.SerialNumber == weapon.Serial;
    public bool CanCastTumoDemo(New_OrdinaryObject target) => IsTumoDemoTarget(target) && !TumoDemoPending &&
        TumoIdle && _combatHasSpeed && Presentation.CurrentMp is >= 1 && TumoWeaponEquipped &&
        _tumoState is { Enabled: true, Saved: true, Available: true, Status: "ready", PendingCastSerial: 0, Code: "" };
    public bool TryCastTumoDemo(New_OrdinaryObject target)
    {
        if (!CanCastTumoDemo(target) || _tumoSerial == uint.MaxValue) return false;
        var motion = RepeatedPath!.Motion; var position = target.Snapshot().Body.Locatable.Position;
        if (!MobileTargetCastDirection.TryResolve(motion.Position, position, motion.Direction, out var direction)) return false;
        uint serial = ++_tumoSerial;
        var packet = MobileWorldCodec.EncodeSpellCastRequest(new(1038, serial, target.Guid, position,
            _combatSpeedEpoch, motion.Position, direction));
        _tumoRoot = new(ScopeEpoch, OrdinaryScope!, Presentation.Hero!, target, target.CreationIdentity, serial, 0);
        _tumoStage = 0; _tumoRequestedAt = _milliseconds(); _tumoError = "";
        _ = Connection.SendPacketAsync(new(packet.Opcode, packet.Payload), _tumoCancellation.Token);
        return true; // No predictedMP, stage, animation, damage or learned skill.
    }
    public bool RequestTumoDemoState()
    {
        if (!CanUseTumoDemo || _tumoStateRequest is not null) return false;
        _tumoSending = true;
        try { _tumoStateRequest = SendControl(MobileTumoDemoOp.StateRequest, new EmptyRequest()); return true; }
        finally { _tumoSending = false; }
    }
    private bool AdmitTumoDemoControl(ushort opcode, Versioned value) => opcode == MobileTumoDemoOp.StateRequest &&
        _tumoSending && CanUseTumoDemo && value is EmptyRequest;
    private Versioned PrepareTumoDemoAuthentication(ushort opcode, Versioned value)
    {
        if (opcode is Op.AuthLogin or Op.AuthRegister && value is AuthRequest a)
        {
            if (a.TumoDemo && !EnableTumoDemo) throw new InvalidOperationException("mobile_tumo_demo_not_enabled");
            _tumoDemoAccepted = false; return a with { TumoDemo = EnableTumoDemo };
        }
        if (opcode == Op.AuthResume && value is ResumeRequest r)
        {
            if (r.TumoDemo && !EnableTumoDemo) throw new InvalidOperationException("mobile_tumo_demo_not_enabled");
            _tumoDemoAccepted = false; return r with { TumoDemo = EnableTumoDemo };
        }
        if (opcode == Op.Logout) _tumoDemoAccepted = false;
        return value;
    }
    private void AcceptTumoDemoAuthentication(AuthResult auth)
    {
        if (auth.TumoDemoAccepted != EnableTumoDemo) throw new InvalidDataException("mobile_tumo_demo_capability_not_accepted");
        _tumoDemoAccepted = auth.TumoDemoAccepted;
    }
    private void ReceiveTumoDemoState(Jianxia2.Shared.Packet packet)
    {
        if (!CanUseTumoDemo) throw new InvalidDataException("mobile_tumo_demo_state_scope");
        var state = ReadControl<MobileTumoDemoState>(packet);
        if (state.RequestId.Length != 0)
        {
            if (state.RequestId != _tumoStateRequest) return;
            if (!Correlate(state.RequestId, MobileTumoDemoOp.StateRequest)) return;
            _tumoStateRequest = null;
        }
        ValidateTumoDemoState(state);
        if (_tumoState is { } previous)
        {
            if (state.Generation != previous.Generation || state.MovementSession != previous.MovementSession)
                throw new InvalidDataException("mobile_tumo_demo_state_owner");
            if (state.StateSequence <= previous.StateSequence) return;
            if (state.PlayerRevision < previous.PlayerRevision || state.Revision < previous.Revision ||
                state.ServerTimeMs < previous.ServerTimeMs || state.NextCastSequence < previous.NextCastSequence)
                throw new InvalidDataException("mobile_tumo_demo_state_regression");
        }
        _tumoKnownTarget = null; _tumoKnownCreation = null;
        if (state.TargetKnown)
        {
            if (OrdinaryScope is not { } scope || scope.Registry.FindController(ObjGuid.Create(state.TargetUid, 10)) is not { } target || !scope.Current(target))
                throw new InvalidDataException("mobile_tumo_demo_target_not_created");
            _tumoKnownTarget = target; _tumoKnownCreation = target.CreationIdentity;
        }
        _tumoState = state; _tumoError = state.Code;
        if (_tumoRoot is null && _tumoAwaitFresh && state.StateSequence > _tumoFreshFloor) _tumoAwaitFresh = false;
        // An empty snapshot cannot reject an unanswered187 or terminate an accepted root.
    }
    private void ValidateTumoDemoState(MobileTumoDemoState s)
    {
        if (s.PolicyId != MobileTumoDemoContract.PolicyId || !s.Enabled || s.CharacterId != HeroGuid.Uid ||
            s.Generation <= 0 || string.IsNullOrEmpty(s.MovementSession) || s.MovementSession.Length > 128 ||
            s.MapId != EnteredMap!.InstanceGuid.MapId || s.StateSequence <= 0 || s.PositionRevision < 0 || s.PlayerRevision < 0 ||
            s.Revision < 0 || s.ServerTimeMs < 0 || s.SourceSkillId != 2359 || s.DisplaySkillId != 1038 || s.Level != 1 || s.ManaCost != 1 ||
            s.NextCastSequence <= 0 || s.TargetUid != MobileTumoDemoContract.TargetUid ||
            s.TargetKnown && (s.MapId != 8 || s.TargetCreationGeneration <= 0) ||
            (s.PendingCastSerial == 0) != (s.PendingCastInstance == 0) ||
            s.Status is not ("loading" or "save_pending" or "wrong_map" or "weapon_required" or "target_unavailable" or "moving" or "mana_insufficient" or "busy" or "ready") ||
            s.Available != (s.Status == "ready") || s.Available && (!s.Saved || s.PendingCastSerial != 0) ||
            s.Code is null || s.Code.Length > 256 || s.Weapon is not { } w || w.InventoryRevision < 0)
            throw new InvalidDataException("mobile_tumo_demo_state_domain");
        if (w.Known && (w.WireGuid != MobileTumoWeaponCatalog.WireGuid(HeroGuid.Uid) || w.Serial != w.WireGuid || w.Type != 1001 ||
            w.SourceInstanceId != 1 || w.SourceGeneration != 1 || w.BagSlot is < -1 or > 63) ||
            w.Approved && !w.Known || !w.Known && w.BagSlot != -2)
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
        if (!EnableTumoDemo || packet.Opcode is not (188 or 193 or 194 or 195 or 197)) return false;
        if (!CanUseTumoDemo) throw new InvalidDataException("mobile_tumo_demo_world_scope");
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
            !ReferenceEquals(root.TargetCreation, root.Target.CreationIdentity) || requireTargetCurrent && !root.Scope.Current(root.Target))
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
            _tumoRoot = null; _tumoStage = 0; _tumoAwaitFresh = true; _tumoFreshFloor = _tumoState?.StateSequence ?? 0;
            _tumoError = "tumo_demo_request_rejected"; return;
        }
        if (reply.InstanceId == 0 || !root.Scope.Current(root.Target)) throw new InvalidDataException("mobile_tumo_demo_accept_identity");
        _tumoRoot = root with { Instance = reply.InstanceId };
    }
    private void ReceiveTumoStage(MobilePacket packet)
    {
        var s = MobileWorldCodec.DecodeSpellStage(packet);
        if (s.SpellId != 1038 || s.Level != 1 || s.SubSkillId != 0 || s.Flags != 0 || s.CastSpeed != 1 ||
            s.Caster != HeroGuid || !MobileTargetCastDirection.IsLegal(s.Direction))
            throw new InvalidDataException("mobile_tumo_demo_stage_shape");
        if (OldTumoSerial(s.SpellSerial)) return;
        var root = RequireTumoRoot(s.SpellSerial, s.InstanceId, s.Caster, s.Target, true);
        uint duration = packet.Opcode switch { 193 => 0, 194 => 666, 195 => 266, _ => throw new InvalidDataException("mobile_tumo_demo_stage_opcode") };
        int expected = packet.Opcode - 193;
        if (_tumoStage != expected || s.AnimationTime != duration) throw new InvalidDataException("mobile_tumo_demo_stage_order");
        _tumoStage = expected + 1;
        AddTumoEvent(packet.Opcode switch { 193 => MobileTumoDemoEventKind.Chant, 194 => MobileTumoDemoEventKind.Channel, _ => MobileTumoDemoEventKind.Cast }, root, s.Position, s.Direction, duration);
    }
    private void ReceiveTumoStop(MobileSpellStop stop)
    {
        if (stop.SpellId != 1038 || stop.Level != 1 || stop.Flags != 0 || stop.Caster != HeroGuid ||
            !MobileTargetCastDirection.IsLegal(stop.Direction)) throw new InvalidDataException("mobile_tumo_demo_stop_shape");
        if (OldTumoSerial(stop.SpellSerial)) return;
        var root = RequireTumoRoot(stop.SpellSerial, stop.InstanceId, stop.Caster, stop.Target, false);
        if (_tumoStage < 1 || !stop.IsCanceled && _tumoStage != 3) throw new InvalidDataException("mobile_tumo_demo_stop_order");
        AddTumoEvent(MobileTumoDemoEventKind.Stop, root, stop.Position, stop.Direction, 0, stop.IsCanceled, stop.InterruptBy);
        _tumoRoot = null; _tumoStage = 0; _tumoAwaitFresh = true; _tumoFreshFloor = _tumoState?.StateSequence ?? 0;
        _tumoError = "";
    }
    private void AddTumoEvent(MobileTumoDemoEventKind kind, TumoRoot root, Vector3f position, Vector3f direction,
        uint duration, bool canceled = false, int interruptBy = 0)
    {
        if (_tumoEvents.Count == 128) _tumoEvents.RemoveAt(0);
        _tumoEvents.Add(new(checked(++_tumoEventSequence), kind, root.Epoch, HeroGuid, root.Hero, root.Target,
            root.TargetCreation, root.Serial, root.Instance, position, direction, duration, canceled, interruptBy));
    }
    private void RetireTumoDemo()
    {
        if (_tumoStateRequest is { } id) { _pending.Remove(id); _controlDeadline.Complete(id); }
        _tumoCancellation.Cancel(); _tumoCancellation.Dispose(); _tumoCancellation = new();
        _tumoStateRequest = null; _tumoState = null; _tumoRoot = null; _tumoStage = 0;
        _tumoKnownTarget = null; _tumoKnownCreation = null; _tumoEvents.Clear(); _tumoError = ""; _tumoAwaitFresh = false;
        _tumoRetiredPrefix = null;
        // Local issued SN/event high-water never resets or replays on a new scope.
    }
}
