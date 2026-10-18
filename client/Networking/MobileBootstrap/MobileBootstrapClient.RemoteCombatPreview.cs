using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum MobileRemoteCombatEventKind { Chant, Channel, Cast, Hurt, Stop }
// Read-only receipt identity. No owner combat state, health mutation or castbar.
public sealed record MobileRemoteCombatEvent(long Sequence, long ScopeEpoch, long LocalEpoch, long CastId,
    MobileRemoteCombatEventKind Kind, New_OrdinaryObject Caster, object CasterCreation, object CasterDeath,
    New_OrdinaryObject Target, object TargetCreation, uint CastSerial, ulong CastInstance,
    Vector3f Position, Vector3f Direction, long Damage = 0, long FinalHp = 0, bool IsCanceled = false)
{
    public int AttackResult { get; init; }
    public uint DisplaySkillId { get; init; } = 11069;
    // Full82 may reuse the target entry and creation; its refresh is still a boundary.
    public int TargetRefreshCount { get; init; }
}

public sealed partial class MobileBootstrapClient
{
    public bool EnableRemoteCombatPreview { get; }
    private bool _remoteCombatPreviewAccepted;
    public bool EnableRemoteCombatJiayePreview { get; }
    private bool _remoteCombatJiayePreviewAccepted;
    public bool CanUseRemoteCombatJiayePreview => EnableRemoteCombatJiayePreview && _remoteCombatJiayePreviewAccepted && CanUseRemoteCombatPreview;
    public bool EnableRemoteCombatFuhuPreview { get; }
    private bool _remoteCombatFuhuPreviewAccepted;
    public bool CanUseRemoteCombatFuhuPreview => EnableRemoteCombatFuhuPreview && _remoteCombatFuhuPreviewAccepted && CanUseRemoteCombatPreview;
    private bool RemoteSkillEnabled(uint display) => display switch
    { 11069 => CanUseRemoteCombatPreview, 11070 => CanUseRemoteCombatJiayePreview, 11046 => CanUseRemoteCombatFuhuPreview, _ => false };
    public bool CanUseRemoteCombatPreview => EnableRemoteCombatPreview && _remoteCombatPreviewAccepted &&
        CanUseCombatPractice && EnableTwoPlayerCrossMap && EnteredMap?.InstanceGuid.MapId == 8 &&
        RemotePlayerScope is { Registry.Active: true } && OrdinaryScope is { Registry.Active: true };
    private sealed class RemoteRoot(MobileRemoteCombatEvent start)
    { internal readonly MobileRemoteCombatEvent Start = start; internal int Stage = 1, Impacts; }
    private RemoteRoot? _remoteCombatRoot;
    private readonly HashSet<(object Creation, uint Serial, ulong Instance)> _remoteCombatSeen = [];
    private readonly List<MobileRemoteCombatEvent> _remoteCombatEvents = [];
    private long _remoteCombatSequence, _remoteCombatEpoch;
    public IReadOnlyList<MobileRemoteCombatEvent> RemoteCombatEvents => _remoteCombatEvents.AsReadOnly();
    public int RemoteCombatContextCount => _remoteCombatRoot is null ? 0 : 1;

    private Versioned PrepareRemoteCombatPreviewAuthentication(ushort opcode, Versioned value)
    {
        if (opcode is Op.AuthLogin or Op.AuthRegister && value is AuthRequest a)
        {
            if (a.RemoteCombatPreview && !EnableRemoteCombatPreview) throw new InvalidOperationException("mobile_remote_combat_preview_not_enabled");
            if (a.RemoteCombatJiayePreview && !EnableRemoteCombatJiayePreview) throw new InvalidOperationException("mobile_remote_combat_jiaye_preview_not_enabled");
            if (a.RemoteCombatFuhuPreview && !EnableRemoteCombatFuhuPreview) throw new InvalidOperationException("mobile_remote_combat_fuhu_preview_not_enabled");
            _remoteCombatPreviewAccepted = false; _remoteCombatJiayePreviewAccepted = false; _remoteCombatFuhuPreviewAccepted = false;
            return a with { RemoteCombatPreview = EnableRemoteCombatPreview, RemoteCombatJiayePreview = EnableRemoteCombatJiayePreview, RemoteCombatFuhuPreview = EnableRemoteCombatFuhuPreview };
        }
        if (opcode == Op.AuthResume && value is ResumeRequest r)
        {
            if (r.RemoteCombatPreview && !EnableRemoteCombatPreview) throw new InvalidOperationException("mobile_remote_combat_preview_not_enabled");
            if (r.RemoteCombatJiayePreview && !EnableRemoteCombatJiayePreview) throw new InvalidOperationException("mobile_remote_combat_jiaye_preview_not_enabled");
            if (r.RemoteCombatFuhuPreview && !EnableRemoteCombatFuhuPreview) throw new InvalidOperationException("mobile_remote_combat_fuhu_preview_not_enabled");
            _remoteCombatPreviewAccepted = false; _remoteCombatJiayePreviewAccepted = false; _remoteCombatFuhuPreviewAccepted = false;
            return r with { RemoteCombatPreview = EnableRemoteCombatPreview, RemoteCombatJiayePreview = EnableRemoteCombatJiayePreview, RemoteCombatFuhuPreview = EnableRemoteCombatFuhuPreview };
        }
        return value;
    }
    public bool CurrentRemoteCombatEvent(MobileRemoteCombatEvent receipt) => RemoteSkillEnabled(receipt.DisplaySkillId) &&
        receipt.ScopeEpoch == ScopeEpoch && receipt.LocalEpoch == _remoteCombatEpoch && RemotePlayerScope is { } remote && OrdinaryScope is { } ordinary &&
        remote.Current(receipt.Caster) && ordinary.Current(receipt.Target) &&
        ReferenceEquals(receipt.Caster.CreationIdentity, receipt.CasterCreation) &&
        ReferenceEquals(receipt.Caster.DeathIdentity, receipt.CasterDeath) &&
        ReferenceEquals(receipt.Target.CreationIdentity, receipt.TargetCreation) &&
        receipt.Target.RefreshCount == receipt.TargetRefreshCount &&
        !receipt.Caster.Snapshot().Body.Unit.IsDead;
    private void PruneRemoteCombatPreview()
    {
        if (_remoteCombatRoot is { } root && !CurrentRemoteCombatEvent(root.Start)) _remoteCombatRoot = null;
    }
    private void RetireRemoteCombatPreview()
    { _remoteCombatRoot = null; _remoteCombatSeen.Clear(); _remoteCombatEvents.Clear(); checked { _remoteCombatEpoch++; } }
    private void ObserveRemoteCombatLifecycle(MobilePacket packet)
    {
        if (!EnableRemoteCombatPreview || packet.Opcode is not (82 or 83)) return;
        var guid = new PacketReader(packet.Payload).Guid();
        // A full82 refresh resets actor/path state even if the registry reuses its
        // entry. Do not let that reset inherit a prior action.83/82 recreation also
        // changes the canonical creation identity. Neither is a replay trigger.
        if (_remoteCombatRoot?.Start.Caster.Guid == guid || _remoteCombatEvents.Any(e => e.Caster.Guid == guid))
        {
            _remoteCombatRoot = null; _remoteCombatEvents.Clear(); checked { _remoteCombatEpoch++; }
            return;
        }
        // A previous target leaving/refreshing must not retire a newer root on
        // another target. The actual registry83/82 invalidates old receipts via
        // Current/CreationIdentity/RefreshCount before the next render pass.
        if (_remoteCombatRoot?.Start.Target.Guid == guid) _remoteCombatRoot = null;
        _remoteCombatEvents.RemoveAll(e => e.Target.Guid == guid);
    }
    private void AddRemoteCombatEvent(MobileRemoteCombatEvent receipt)
    {
        if (_remoteCombatEvents.Count == 128) _remoteCombatEvents.RemoveAt(0);
        _remoteCombatEvents.Add(receipt);
    }
    private static bool RemoteFinite(Vector3f p) => float.IsFinite(p.X) && float.IsFinite(p.Y) && float.IsFinite(p.Z);
    private bool RemoteActors(ObjGuid casterGuid, ObjGuid targetGuid, out New_OrdinaryObject caster, out New_OrdinaryObject target)
    {
        caster = null!; target = null!;
        if (!CanUseRemoteCombatPreview || EnteredMap?.InstanceGuid.MapId != 8 ||
            casterGuid == HeroGuid || casterGuid.TypeId != 11 || casterGuid.ServerId != 0 || casterGuid.Uid == 0 ||
            !IsCombatPracticeTarget(targetGuid) || RemotePlayerScope is not { } remote || OrdinaryScope is not { } ordinary ||
            remote.AdmissionPolicy != OrdinaryAdmissionPolicy.RemotePlayerV1 ||
            remote.Registry.FindController(casterGuid) is not { } c || !remote.Current(c) || c.Snapshot().Body.Unit.IsDead ||
            c.Snapshot().Body is not PlayerCreateBody { Player.CreateConfigId: 1011 } || ordinary.Registry.FindController(targetGuid) is not { } t || !ordinary.Current(t)) return false;
        caster = c; target = t; return true;
    }
    // Independent route before the Hero-only receiver. Unsupported/unknown remote
    // actors are consumed without manufacturing an actor or granting owner casts.
    private bool TryReceiveRemoteCombatPreview(MobilePacket packet)
    {
        if (packet.Opcode is not (193 or 194 or 195 or 176 or 197)) return false;
        var reader = new PacketReader(packet.Payload);
        var caster = reader.Guid();
        if (packet.Opcode == 176) caster = reader.Guid();
        if (caster == HeroGuid || caster.TypeId != 11) return false;
        if (Phase == MobileBootstrapPhase.Leaving) return true;
        if (!EnableRemoteCombatPreview || !_remoteCombatPreviewAccepted)
            throw new InvalidDataException("mobile_remote_combat_preview_capability");
        if (packet.Opcode == 197) ReceiveRemoteCombatStop(MobileWorldCodec.DecodeSpellStop(packet));
        else if (packet.Opcode == 176) ReceiveRemoteCombatHurt(MobileWorldCodec.DecodeUnitHurt(packet));
        else ReceiveRemoteCombatStage(packet.Opcode, MobileWorldCodec.DecodeSpellStage(packet));
        return true;
    }
    private void ReceiveRemoteCombatStage(ushort opcode, MobileSpellStage stage)
    {
        if (!RemoteSkillEnabled(stage.SpellId) || stage.Level != 1 || stage.SpellSerial == 0 || stage.InstanceId == 0 ||
            stage.Flags != 0 || stage.SubSkillId != 0 || stage.CastSpeed != 1 ||
            stage.AnimationTime != (stage.SpellId switch { 11046 => MobileFuhuTiming.Stage(opcode, 0).AnimationTimeMs, 11070 => MobileJiayeTiming.Stage(opcode, 0).AnimationTimeMs, _ => MobileLuohanTiming.Stage(opcode, 0).AnimationTimeMs }) ||
            !RemoteFinite(stage.Position) || !RemoteFinite(stage.Direction) || !RemoteFinite(stage.TargetPosition) ||
            stage.Direction.X == 0 && stage.Direction.Z == 0 ||
            !RemoteActors(stage.Caster, stage.Target, out var caster, out var target)) return;
        if (opcode == 193)
        {
            // No timeout, guessed hit count or later193 may replace an open root.
            // Its matching197 or actual actor/scope retirement is the boundary.
            if (_remoteCombatRoot is not null || _remoteCombatSeen.Count >= 4096 ||
                !_remoteCombatSeen.Add((caster.CreationIdentity, stage.SpellSerial, stage.InstanceId))) return;
            long sequence = checked(++_remoteCombatSequence);
            var start = new MobileRemoteCombatEvent(sequence, ScopeEpoch, _remoteCombatEpoch, sequence, MobileRemoteCombatEventKind.Chant,
                caster, caster.CreationIdentity, caster.DeathIdentity, target, target.CreationIdentity,
                stage.SpellSerial, stage.InstanceId, stage.Position, stage.Direction) { DisplaySkillId = stage.SpellId, TargetRefreshCount = target.RefreshCount };
            _remoteCombatRoot = new(start); AddRemoteCombatEvent(start); return;
        }
        if (_remoteCombatRoot is not { } root || !RemoteRootMatches(root, stage.Caster, stage.Target, stage.SpellSerial, stage.InstanceId) ||
            root.Start.DisplaySkillId != stage.SpellId || root.Stage != opcode - 193) return;
        root.Stage++;
        AddRemoteCombatEvent(root.Start with { Sequence = checked(++_remoteCombatSequence),
            Kind = opcode == 194 ? MobileRemoteCombatEventKind.Channel : MobileRemoteCombatEventKind.Cast });
    }
    private bool RemoteRootMatches(RemoteRoot root, ObjGuid caster, ObjGuid target, uint serial, ulong instance) =>
        CurrentRemoteCombatEvent(root.Start) && root.Start.Caster.Guid == caster && root.Start.Target.Guid == target &&
        root.Start.CastSerial == serial && root.Start.CastInstance == instance;
    private void ReceiveRemoteCombatHurt(MobileUnitHurt hurt)
    {
        //176 has no serial. This bounded mapping relies on the Host's actual-root
        //producer and per-peer FIFO: all old176 then197 precede any next193. Equal
        //damage is NOT a duplicate key; each received result is a separate event.
        if (_remoteCombatRoot is not { } root || root.Stage != 3 || root.Impacts >= (root.Start.DisplaySkillId == 11046 ? 1 : 2) ||
            !CurrentRemoteCombatEvent(root.Start) || hurt.Attacker != root.Start.Caster.Guid || hurt.Target != root.Start.Target.Guid ||
            hurt.SpellId != root.Start.DisplaySkillId || hurt.AttackResult is not (1 or 2) || hurt.Damage < 0 || hurt.Damage > 144 ||
            hurt.FinalHp < 0 || hurt.FinalHp > 144) return;
        root.Impacts++;
        AddRemoteCombatEvent(root.Start with { Sequence = checked(++_remoteCombatSequence), Kind = MobileRemoteCombatEventKind.Hurt,
            Damage = hurt.Damage, FinalHp = hurt.FinalHp, AttackResult = hurt.AttackResult });
    }
    private void ReceiveRemoteCombatStop(MobileSpellStop stop)
    {
        if (_remoteCombatRoot is not { } root || stop.SpellId != root.Start.DisplaySkillId || stop.Level != 1 || stop.Flags != 0 ||
            stop.InterruptBy is < 0 or > 5 || !RemoteFinite(stop.Position) || !RemoteFinite(stop.Direction) || !RemoteFinite(stop.TargetPosition) ||
            !RemoteRootMatches(root, stop.Caster, stop.Target, stop.SpellSerial, stop.InstanceId)) return;
        // Original197 updates only this known remote controller's real pose and
        // aborts SmoothMove; it does not replace PathMove or network transforms.
        if (RemotePlayerScope is not { } remote || !remote.Registry.ApplyRemoteSpellStop(
            root.Start.Caster, root.Start.CasterCreation, stop.Position, stop.Direction)) return;
        AddRemoteCombatEvent(root.Start with { Sequence = checked(++_remoteCombatSequence), Kind = MobileRemoteCombatEventKind.Stop,
            Position = stop.Position, Direction = stop.Direction, IsCanceled = stop.IsCanceled });
        _remoteCombatRoot = null;
    }
}
