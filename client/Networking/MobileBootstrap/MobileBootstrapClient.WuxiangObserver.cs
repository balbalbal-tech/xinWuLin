using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// Public self-target presentation only. No owner pending state or resource data.
public sealed record MobileWuxiangObserverEvent(long Sequence, long ScopeEpoch, MobileWuxiangObserverStart Start,
    New_OrdinaryObject Caster, object Creation, object Death, int Refresh, object ObserverHero,
    ushort Opcode, Vector3f Position, Vector3f Direction, bool Cancelled = false);
public sealed partial class MobileBootstrapClient
{
    public bool EnableWuxiangObserver { get; init; } = true;
    private bool _wuxiangObserverAccepted;
    private sealed class WuxiangObservedRoot(MobileWuxiangObserverEvent seed)
    { internal readonly MobileWuxiangObserverEvent Seed = seed; internal int Stage; }
    private readonly Dictionary<uint, WuxiangObservedRoot> _wuxiangObservedRoots = [];
    private readonly List<MobileWuxiangObserverEvent> _wuxiangObserverEvents = [];
    private readonly HashSet<string> _wuxiangObserverSeen = new(StringComparer.Ordinal);
    private readonly Dictionary<uint, (object Creation, object Death, int Character, long Generation, long DeathGeneration)> _wuxiangObservedCasters = [];
    private long _wuxiangObserverSequence;
    public bool CanUseWuxiangObserver => _wuxiangObserverAccepted && _bladeObserverAccepted && CanUseBladeRootPresentation &&
        EnteredMap?.InstanceGuid.MapId is 8 or 25 && RemotePlayerScope is { Registry.Active: true };
    public int WuxiangObservedRootCount => _wuxiangObservedRoots.Count;
    public IReadOnlyList<MobileWuxiangObserverEvent> WuxiangObserverEvents => _wuxiangObserverEvents.AsReadOnly();
    private bool CurrentWuxiangObservedIdentity(MobileWuxiangObserverEvent e) => CanUseWuxiangObserver &&
        e.ScopeEpoch == ScopeEpoch && ReferenceEquals(e.ObserverHero, Presentation.Hero) && RemotePlayerScope!.Current(e.Caster) &&
        ReferenceEquals(e.Caster.CreationIdentity, e.Creation) && ReferenceEquals(e.Caster.DeathIdentity, e.Death) &&
        e.Caster.RefreshCount == e.Refresh && !e.Caster.Snapshot().Body.Unit.IsDead;
    public bool CurrentWuxiangObserverEvent(MobileWuxiangObserverEvent e) =>
        _wuxiangObserverEvents.Any(value => ReferenceEquals(value, e)) && CurrentWuxiangObservedIdentity(e);
    private void AcceptWuxiangObserverAuthentication(AuthResult auth)
    {
        bool advertised = auth.WuxiangObserverAcceptedVersion != 0 || auth.WuxiangObserverSha256 is not null;
        bool exact = MobileWuxiangObserverContract.IsCapability(auth.WuxiangObserverAcceptedVersion, auth.WuxiangObserverSha256);
        if (advertised && (!exact || !BladeRootMode || !EnableWuxiangObserver || !auth.BladeRootObserverAccepted))
            throw new InvalidDataException("wuxiang_observer_unrequested_capability");
        _wuxiangObserverAccepted = exact && BladeRootMode && EnableWuxiangObserver && auth.BladeRootObserverAccepted;
    }
    private bool TryReceiveWuxiangObserverControl(Jianxia2.Shared.Packet packet)
    {
        if (packet.Opcode != MobileWuxiangObserverContract.Start) return false;
        using var json = JsonDocument.Parse(packet.Payload);
        if (!json.RootElement.TryGetProperty("policyId", out var id) || id.GetString() != MobileWuxiangObserverContract.PolicyId) return false;
        if (!BladeRootMode || !_wuxiangObserverAccepted) throw new InvalidDataException("wuxiang_observer_capability");
        var start = ReadControl<MobileWuxiangObserverStart>(packet);
        if (!MobileWuxiangObserverContract.IsStartValid(start)) throw new InvalidDataException("wuxiang_observer_start_shape");
        if (!CanUseWuxiangObserver || _tumoState is not {} state || state.CharacterId != start.ObserverCharacterId ||
            state.Generation != start.ObserverGeneration || state.MovementSession != start.ObserverMovementSession || state.MapId != start.MapId ||
            _wuxiangObserverSeen.Contains(start.PublicationId)) return true;
        if (_wuxiangObserverSeen.Count >= 4096) return true;
        _wuxiangObserverSeen.Add(start.PublicationId); // Unknown now means no delayed replay after later82.
        var guid = ObjGuid.Create(start.CasterUid, 11);
        if (RemotePlayerScope!.Registry.FindController(guid) is not {} caster || !RemotePlayerScope.Current(caster) ||
            caster.Snapshot().Body.Unit.IsDead || RemotePlayerScope.Project(caster).Asset != OrdinaryAssetContract.Male1011 ||
            caster.Snapshot().Body is not PlayerCreateBody body || body.Player.VisibleEquipment.SingleOrDefault(i => i.Slot == 10)?.Item.TypeId != 1010) return true;
        if (_wuxiangObservedRoots.TryGetValue(start.CasterUid, out var root))
        { if (CurrentWuxiangObservedIdentity(root.Seed)) return true; _wuxiangObservedRoots.Remove(start.CasterUid); }
        if (_wuxiangObservedRoots.Count >= 64) return true;
        if (_wuxiangObservedCasters.TryGetValue(start.CasterUid, out var old) &&
            (ReferenceEquals(old.Creation, caster.CreationIdentity)
                ? start.CasterCharacterGeneration != old.Character || start.CasterCreationGeneration != old.Generation ||
                    (ReferenceEquals(old.Death, caster.DeathIdentity) ? start.CasterDeathGeneration != old.DeathGeneration : start.CasterDeathGeneration <= old.DeathGeneration)
                : start.CasterCharacterGeneration < old.Character || start.CasterCreationGeneration <= old.Generation)) return true;
        _wuxiangObservedCasters[start.CasterUid] = (caster.CreationIdentity, caster.DeathIdentity, start.CasterCharacterGeneration, start.CasterCreationGeneration, start.CasterDeathGeneration);
        _wuxiangObservedRoots.Add(start.CasterUid, new(new(0, ScopeEpoch, start, caster, caster.CreationIdentity, caster.DeathIdentity,
            caster.RefreshCount, Presentation.Hero!, 0, default, default)));
        return true;
    }
    private bool TryReceiveWuxiangObserverWorld(MobilePacket packet)
    {
        if (!BladeRootMode || packet.Opcode is not (193 or 194 or 195 or 197)) return false;
        var caster = new PacketReader(packet.Payload).Guid();
        if (caster == HeroGuid || caster.TypeId != 11) return false;
        var stage = packet.Opcode == 197 ? null : MobileWorldCodec.DecodeSpellStage(packet);
        var stop = packet.Opcode == 197 ? MobileWorldCodec.DecodeSpellStop(packet) : null;
        if ((stage?.SpellId ?? stop!.SpellId) != 11057) return false;
        if (!_wuxiangObserverAccepted) throw new InvalidDataException("wuxiang_observer_capability");
        if (!_wuxiangObservedRoots.TryGetValue(caster.Uid, out var root)) return true;
        if (!CurrentWuxiangObservedIdentity(root.Seed)) { _wuxiangObservedRoots.Remove(caster.Uid); return true; }
        var start = root.Seed.Start;
        if ((stage?.SpellSerial ?? stop!.SpellSerial) != start.CastSerial || (stage?.InstanceId ?? stop!.InstanceId) != start.CastInstance) return true;
        if (stop is not null)
        {
            if (stop.Caster != root.Seed.Caster.Guid || stop.Target != stop.Caster || stop.Level != 1 || stop.InterruptBy != 0 || stop.Flags != 0 ||
                root.Stage != 3 || !WuxiangObservedPose(stop.Position, stop.Direction, stop.TargetPosition)) throw new InvalidDataException("wuxiang_observer_stop_shape");
            RemotePlayerScope!.Registry.ApplyRemoteSpellStagePose(root.Seed.Caster, root.Seed.Creation, stop.Position, stop.Direction);
            AddWuxiangObservedEvent(root.Seed with { Opcode = 197, Position = stop.Position, Direction = stop.Direction, Cancelled = stop.IsCanceled });
            _wuxiangObservedRoots.Remove(caster.Uid); return true;
        }
        uint duration = packet.Opcode == 195 ? 500u : 0u;
        if (stage!.Caster != root.Seed.Caster.Guid || stage.Target != stage.Caster || stage.Level != 1 || stage.SubSkillId != 0 || stage.Flags != 0 ||
            stage.CastSpeed != 1 || stage.AnimationTime != duration || root.Stage != packet.Opcode - 193 ||
            stage.Position != stage.TargetPosition || !WuxiangObservedPose(stage.Position, stage.Direction, stage.TargetPosition))
            throw new InvalidDataException("wuxiang_observer_stage_shape");
        root.Stage++;
        RemotePlayerScope!.Registry.ApplyRemoteSpellStagePose(root.Seed.Caster, root.Seed.Creation, stage.Position, stage.Direction);
        AddWuxiangObservedEvent(root.Seed with { Opcode = packet.Opcode, Position = stage.Position, Direction = stage.Direction });
        return true;
    }
    private static bool WuxiangObservedPose(Vector3f p, Vector3f d, Vector3f t) =>
        float.IsFinite(p.X) && float.IsFinite(p.Y) && float.IsFinite(p.Z) && float.IsFinite(t.X) && float.IsFinite(t.Y) && float.IsFinite(t.Z) && MobileTargetCastDirection.IsLegal(d);
    private void AddWuxiangObservedEvent(MobileWuxiangObserverEvent e)
    {
        if (_wuxiangObserverEvents.Count == 128) _wuxiangObserverEvents.RemoveAt(0);
        _wuxiangObserverEvents.Add(e with { Sequence = checked(++_wuxiangObserverSequence) });
    }
    private void ObserveWuxiangObserverLifecycle(MobilePacket packet)
    {
        if (!_wuxiangObserverAccepted || packet.Opcode is not (82 or 83 or 171 or 417)) return;
        var guid = new PacketReader(packet.Payload).Guid();
        _wuxiangObservedRoots.Remove(guid.Uid);
        _wuxiangObserverEvents.RemoveAll(e => e.Caster.Guid == guid);
    }
    private void RetireWuxiangObserver()
    { _wuxiangObservedRoots.Clear(); _wuxiangObserverEvents.Clear(); _wuxiangObserverSeen.Clear(); _wuxiangObservedCasters.Clear(); }
}
