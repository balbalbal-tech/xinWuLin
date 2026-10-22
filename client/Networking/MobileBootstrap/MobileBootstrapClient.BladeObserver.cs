using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// Public, current-known presentation receipts. Never an owner's pending request.
public sealed record MobileBladeObserverEvent(long Sequence, MobileTumoDemoEventKind Kind, long ScopeEpoch,
    MobileBladeObserverStart Start, New_OrdinaryObject Caster, object CasterCreation, object CasterDeath, int CasterRefresh,
    New_OrdinaryObject Target, object TargetCreation, int TargetRefresh, object ObserverHero,
    Vector3f Position, Vector3f Direction, uint AnimationTime = 0, bool IsCanceled = false,
    int AttackResult = 0, long Damage = 0, long FinalHp = 0, int ImpactOrdinal = 0)
{
    // Present only when copied from a validated actual stage/stop, not the seed.
    public Vector3f? TargetPosition { get; init; }
}

public sealed partial class MobileBootstrapClient
{
    private bool _bladeObserverAccepted, _bladeObserverGloveGroupAccepted, _bladeObserverCompleteAccepted;
    private sealed class BladeObserverRoot(MobileBladeObserverEvent seed)
    {
        internal readonly MobileBladeObserverEvent Seed = seed;
        internal int Stage;
        internal int Consumed;
        internal bool FirstImpactLethalSkip;
        internal MobileBladeRootImpactWitness? Witness;
    }
    private BladeObserverRoot? _bladeObserverRoot;
    private readonly List<MobileBladeObserverEvent> _bladeObserverEvents = [];
    private readonly HashSet<string> _bladeObserverSeen = new(StringComparer.Ordinal);
    private readonly Dictionary<uint, (object Creation, int CharacterGeneration, long Generation)> _bladeObserverCasters = [];
    private readonly Dictionary<uint, (object Creation, string Epoch, long Generation)> _bladeObserverTargets = [];
    private long _bladeObserverSequence;
    public bool CanUseBladeObserver => _bladeObserverAccepted && CanUseBladeRootPresentation &&
        EnteredMap?.InstanceGuid.MapId == 8 && RemotePlayerScope is { Registry.Active: true } && OrdinaryScope is { Registry.Active: true };
    public bool CanUseBladeObserverGloveGroup => _bladeObserverGloveGroupAccepted && CanUseBladeObserver;
    public bool CanUseBladeObserverComplete => _bladeObserverCompleteAccepted && CanUseBladeObserver;
    public IReadOnlyList<MobileBladeObserverEvent> BladeObserverEvents => _bladeObserverEvents.AsReadOnly();
    private string BladeObserverRuntime => EnableBladeRootEndurance ? MobileBladeRootEnduranceContract.RuntimeMode :
        EnableBladeRootField ? MobileBladeRootFieldContract.RuntimeMode : MobileBladeRootCombatContract.RuntimeMode;
    private bool CurrentBladeObserverIdentity(MobileBladeObserverEvent value) => CanUseBladeObserver &&
        value.ScopeEpoch == ScopeEpoch && ReferenceEquals(value.ObserverHero, Presentation.Hero) &&
        RemotePlayerScope!.Current(value.Caster) && OrdinaryScope!.Current(value.Target) &&
        ReferenceEquals(value.Caster.CreationIdentity, value.CasterCreation) && value.Caster.RefreshCount == value.CasterRefresh &&
        ReferenceEquals(value.Caster.DeathIdentity, value.CasterDeath) && !value.Caster.Snapshot().Body.Unit.IsDead &&
        ReferenceEquals(value.Target.CreationIdentity, value.TargetCreation) && value.Target.RefreshCount == value.TargetRefresh;
    public bool CurrentBladeObserverEvent(MobileBladeObserverEvent value) =>
        _bladeObserverEvents.Any(e => ReferenceEquals(e, value)) && CurrentBladeObserverIdentity(value);
    private bool BladeObserverOwner(uint character, int generation, string session, int map) =>
        CanUseBladeObserver && _tumoState is { } s && s.CharacterId == character && s.Generation == generation &&
        s.MovementSession == session && s.MapId == map;
    private void ReceiveBladeObserverControl(Jianxia2.Shared.Packet packet)
    {
        if (!BladeRootMode || !_bladeObserverAccepted) throw new InvalidDataException("blade_observer_capability");
        if (packet.Opcode == MobileBladeObserverContract.Start)
        {
            var start = ReadControl<MobileBladeObserverStart>(packet);
            if(MobileAggregatedQiRecoveryContract.IsResourceDefinition(start.Definition?.DefinitionId)&&!MobileAggregatedQiRecoveryWireContract.MatchesObserver(start))
                throw new InvalidDataException("aggregated_qi_recovery_observer_definition_pin");
            if (!MobileBladeObserverContract.IsStartValid(start) || start.RequestId != "")
                throw new InvalidDataException("blade_observer_start_shape");
            if (start.RegisteredTarget is not null&&!EnableRegisteredSkillTargets||EnableRegisteredSkillTargets&&start.RegisteredTarget is null)throw new InvalidDataException("registered_observer_capability");
            if (!EnableRegisteredSkillTargets&&start.RuntimeMode == MobileBladeRootEnduranceContract.RuntimeMode && start.TargetUid != MobileBladeRootEnduranceContract.TargetUid && !BladeRootEnduranceCampAdmitted)
                throw new InvalidDataException("blade_endurance_camp_observer_capability");
            if (MobileBladeObserverContract.RequiresStaffBasicAttackCapability(start.Definition) && !_bladeRootStaffBasicAttackAccepted)
                throw new InvalidDataException("blade_observer_staff_basic_capability");
            if (MobileBladeObserverContract.RequiresGloveBasicAttackCapability(start.Definition) && !_bladeRootGloveBasicAttackAccepted)
                throw new InvalidDataException("blade_observer_glove_basic_capability");
            if (MobileBladeObserverContract.RequiresBladeBasicAttackCapability(start.Definition) && !_bladeRootBladeBasicAttackAccepted)
                throw new InvalidDataException("blade_observer_blade_basic_capability");
            if (MobileBladeObserverContract.RequiresBasicAttackCapability(start.Definition) && !_bladeRootBasicAttackAccepted)
                throw new InvalidDataException("blade_observer_basic_capability");
            if (MobileBladeObserverContract.RequiresCompleteCapability(start.Definition) && !_bladeObserverCompleteAccepted)
                throw new InvalidDataException("blade_observer_complete_capability");
            if (MobileBladeObserverContract.RequiresGloveGroupCapability(start.Definition) && !_bladeObserverGloveGroupAccepted)
                throw new InvalidDataException("blade_observer_glove_group_capability");
            if (!BladeObserverOwner(start.ObserverCharacterId, start.ObserverGeneration, start.ObserverMovementSession, start.MapId) ||
                start.RuntimeMode != BladeObserverRuntime || _bladeObserverSeen.Contains(start.PublicationId)) return;
            if (_bladeObserverRoot is { } previous && !CurrentBladeObserverIdentity(previous.Seed)) _bladeObserverRoot = null;
            if (_bladeObserverSeen.Count >= 4096) return;
            _bladeObserverSeen.Add(start.PublicationId); // A rejected/unknown sighting can never become a late replay.
            if (_bladeObserverRoot is not null || start.Definition != (MobileBladeBasicAttackContract.IsDefinitionShapeValid(start.Definition) ? _tumoState!.BasicAttack?.Definition : MobileBladeBladeBasicAttackContract.IsDefinitionShapeValid(start.Definition) ? _tumoState!.BladeBasicAttack?.Definition : MobileBladeGloveBasicAttackContract.IsDefinitionShapeValid(start.Definition) ? _tumoState!.GloveBasicAttack?.Definition : MobileBladeStaffBasicAttackContract.IsDefinitionShapeValid(start.Definition) ? _tumoState!.StaffBasicAttack?.Definition : _tumoState!.Definitions.SingleOrDefault(d => d.DefinitionId == start.Definition!.DefinitionId))) return;
            var casterGuid = ObjGuid.Create(start.CasterUid, 11); var targetGuid = ObjGuid.Create(start.TargetUid, 10);
            if (RemotePlayerScope!.Registry.FindController(casterGuid) is not { } caster || !RemotePlayerScope.Current(caster) ||
                caster.Snapshot().Body.Unit.IsDead || RemotePlayerScope.Project(caster).Asset != OrdinaryAssetContract.Male1011 ||
                OrdinaryScope!.Registry.FindController(targetGuid) is not { } target || !OrdinaryScope.Current(target) ||
                target.Snapshot().Body.Unit.IsDead || OrdinaryScope.Project(target).Asset != OrdinaryAssetContract.Creature1183 ||
                OrdinaryScope.Project(target).MaximumHealth64 != start.MaximumHp) return; // No unknown or late-known replay.
            if(EnableRegisteredSkillTargets&&CurrentRegisteredReference(target)!=start.RegisteredTarget)return;
            if (caster.Snapshot().Body is not PlayerCreateBody player ||
                (MobileBladeBasicAttackContract.IsDefinitionShapeValid(start.Definition) ? player.Player.VisibleEquipment.Any(i => i.Slot == 10) : player.Player.VisibleEquipment.SingleOrDefault(i => i.Slot == 10)?.Item.TypeId != start.Definition!.Requirement!.WeaponType)) return;
            if (_bladeObserverCasters.TryGetValue(start.CasterUid, out var old) &&
                (ReferenceEquals(old.Creation, caster.CreationIdentity) ? start.CasterCharacterGeneration != old.CharacterGeneration || start.CasterCreationGeneration != old.Generation : start.CasterCharacterGeneration < old.CharacterGeneration || start.CasterCreationGeneration <= old.Generation)) return;
            if (_bladeObserverTargets.TryGetValue(start.TargetUid, out var priorTarget) &&
                (ReferenceEquals(priorTarget.Creation, target.CreationIdentity)
                    ? start.TargetSessionEpoch != priorTarget.Epoch || start.TargetCreationGeneration != priorTarget.Generation
                    : start.TargetSessionEpoch == priorTarget.Epoch && start.TargetCreationGeneration <= priorTarget.Generation)) return;
            _bladeObserverTargets[start.TargetUid] = (target.CreationIdentity, start.TargetSessionEpoch, start.TargetCreationGeneration);
            _bladeObserverCasters[start.CasterUid] = (caster.CreationIdentity, start.CasterCharacterGeneration, start.CasterCreationGeneration);
            _bladeObserverRoot = new(new(0, MobileTumoDemoEventKind.Chant, ScopeEpoch, start, caster, caster.CreationIdentity,
                caster.DeathIdentity, caster.RefreshCount, target, target.CreationIdentity, target.RefreshCount,
                Presentation.Hero!, default, default));
            return;
        }
        var impact = ReadControl<MobileBladeObserverImpact>(packet);
        if (_bladeObserverRoot is not { } root || impact.PublicationId != root.Seed.Start.PublicationId) return;
        if (!CurrentBladeObserverIdentity(root.Seed)) { _bladeObserverRoot = null; return; }
        if (impact.RequestId != "" || !TumoImpactStageValid(root.Seed.Start.Definition, root.Stage) || root.Witness is not null ||
            MobileBladeRootCombatContract.IsImpactPlanComplete(root.Seed.Start.Definition!, root.Consumed, root.FirstImpactLethalSkip) ||
            impact.Witness?.Ordinal != root.Consumed + 1 ||
            !MobileBladeObserverContract.IsImpactValid(impact, root.Seed.Start)) throw new InvalidDataException("blade_observer_impact_witness");
        root.Witness = impact.Witness;
    }
    private bool TryReceiveBladeObserverWorld(MobilePacket packet)
    {
        if (!BladeRootMode || packet.Opcode is not (193 or 194 or 195 or 176 or 197)) return false;
        var reader = new PacketReader(packet.Payload); var caster = reader.Guid();
        if (packet.Opcode == 176) caster = reader.Guid();
        if (caster == HeroGuid || caster.TypeId != 11) return false;
        if (!_bladeObserverAccepted) throw new InvalidDataException("blade_observer_capability");
        if (_bladeObserverRoot is not { } root || !CurrentBladeObserverIdentity(root.Seed)) { _bladeObserverRoot = null; return true; }
        var start = root.Seed.Start;
        if (caster != root.Seed.Caster.Guid) return true;
        if (packet.Opcode == 176)
        {
            var hurt = MobileWorldCodec.DecodeUnitHurt(packet);
            if (!TumoImpactStageValid(root.Seed.Start.Definition, root.Stage) || root.Witness is not { } w || w.Ordinal != root.Consumed + 1 || hurt.Target != root.Seed.Target.Guid ||
                hurt.SpellId != start.Definition!.DisplaySkillId || hurt.AttackResult != w.AttackResult || hurt.Damage != w.Damage || hurt.FinalHp != w.HpAfter)
                throw new InvalidDataException("blade_observer_hurt_without_witness");
            root.Witness = null; root.Consumed = w.Ordinal;
            root.FirstImpactLethalSkip = MobileBladeRootCombatContract.IsLethalPlanSkip(w);
            AddBladeObserverEvent(root.Seed with { Kind = MobileTumoDemoEventKind.Hurt, AttackResult = hurt.AttackResult, Damage = hurt.Damage, FinalHp = hurt.FinalHp, ImpactOrdinal = w.Ordinal });
            return true;
        }
        if (packet.Opcode == 197)
        {
            var stop = MobileWorldCodec.DecodeSpellStop(packet);
            if (stop.SpellSerial != start.CastSerial || stop.InstanceId != start.CastInstance) return true;
            if (stop.Target != root.Seed.Target.Guid || stop.SpellId != start.Definition!.DisplaySkillId || stop.Level != 1 || stop.Flags != 0 ||
                stop.InterruptBy is < 0 or > 5 || !ObserverPose(stop.Position, stop.Direction, stop.TargetPosition) || root.Stage < 1 ||
                root.Witness is not null || !stop.IsCanceled && (root.Stage != 3 || !TumoImpactPlanComplete(start.Definition!, root.Consumed, root.FirstImpactLethalSkip))) throw new InvalidDataException("blade_observer_stop_order");
            RemotePlayerScope!.Registry.ApplyRemoteSpellStagePose(root.Seed.Caster, root.Seed.CasterCreation, stop.Position, stop.Direction);
            AddBladeObserverEvent(root.Seed with { Kind = MobileTumoDemoEventKind.Stop, Position = stop.Position, Direction = stop.Direction, TargetPosition = stop.TargetPosition, IsCanceled = stop.IsCanceled });
            _bladeObserverRoot = null; return true;
        }
        var stage = MobileWorldCodec.DecodeSpellStage(packet);
        if (stage.SpellSerial != start.CastSerial || stage.InstanceId != start.CastInstance) return true;
        uint duration = packet.Opcode switch { 193 => start.Definition!.ChantMilliseconds, 194 => start.Definition!.ChannelMilliseconds, _ => start.Definition!.CastMilliseconds };
        if (stage.Target != root.Seed.Target.Guid || stage.SpellId != start.Definition!.DisplaySkillId || stage.Level != 1 ||
            stage.Flags != 0 || stage.SubSkillId != 0 || stage.CastSpeed != 1 || stage.AnimationTime != duration ||
            root.Stage != packet.Opcode - 193 || !ObserverPose(stage.Position, stage.Direction, stage.TargetPosition)) throw new InvalidDataException("blade_observer_stage_order");
        root.Stage++;
        RemotePlayerScope!.Registry.ApplyRemoteSpellStagePose(root.Seed.Caster, root.Seed.CasterCreation, stage.Position, stage.Direction);
        AddBladeObserverEvent(root.Seed with { Kind = packet.Opcode switch { 193 => MobileTumoDemoEventKind.Chant, 194 => MobileTumoDemoEventKind.Channel, _ => MobileTumoDemoEventKind.Cast },
            Position = stage.Position, Direction = stage.Direction, TargetPosition = stage.TargetPosition, AnimationTime = duration });
        return true;
    }
    private static bool ObserverPose(Vector3f position, Vector3f direction, Vector3f target) =>
        float.IsFinite(position.X) && float.IsFinite(position.Y) && float.IsFinite(position.Z) &&
        float.IsFinite(target.X) && float.IsFinite(target.Y) && float.IsFinite(target.Z) && MobileTargetCastDirection.IsLegal(direction);
    private void AddBladeObserverEvent(MobileBladeObserverEvent value)
    {
        if (_bladeObserverEvents.Count == 128) _bladeObserverEvents.RemoveAt(0);
        _bladeObserverEvents.Add(value with { Sequence = checked(++_bladeObserverSequence) });
    }
    private void ObserveBladeObserverLifecycle(MobilePacket packet)
    {
        if (!_bladeObserverAccepted || packet.Opcode is not (82 or 83 or 171)) return;
        var guid = new PacketReader(packet.Payload).Guid();
        if (_bladeObserverRoot is { } root && (root.Seed.Caster.Guid == guid || packet.Opcode != 171 && root.Seed.Target.Guid == guid)) _bladeObserverRoot = null;
        _bladeObserverEvents.RemoveAll(e => e.Caster.Guid == guid || packet.Opcode != 171 && e.Target.Guid == guid);
    }
    private void RetireBladeObserver()
    { _bladeObserverRoot = null; _bladeObserverEvents.Clear(); _bladeObserverSeen.Clear(); _bladeObserverCasters.Clear(); _bladeObserverTargets.Clear(); }
    private void ValidateBladeObserverEquipment(ObjGuid owner, IReadOnlyList<ItemInSlot> values)
    {
        if (!BladeRootMode || !_bladeObserverAccepted) return;
        if (owner.TypeId != 11 || owner.ServerId != 0 || owner.Uid is 0 or >= MobileTumoWeaponCatalog.CharacterLimitExclusive || values.Count > 1)
            throw new InvalidDataException("blade_observer_equipment_owner");
        foreach (var row in values)
        {
            if (row is null || row.Item is null) throw new InvalidDataException("blade_observer_equipment_identity");
            var item = row.Item;
            uint expected = MobileRootWeaponInventoryCatalog.KnownWire(owner.Uid,item.TypeId,_rootWeaponSupplyAccepted);
            if (row.Slot != 10 || expected == 0 || item.Guid != expected || item.SerialNumber != expected || item.Owner != owner.Uid ||
                item.Creator != owner.Uid || item.Count != 1 || item.Status != 0) throw new InvalidDataException("blade_observer_equipment_identity");
        }
    }
}
