using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private sealed record WuxiangObserverRecipient(Peer Peer, MobileSelection Scope, MobilePlayerSenderLease Lease, MobileWuxiangObserverStart Start);
    private sealed class WuxiangObserverPublication(Peer source, WuxiangSession cast, object root)
    {
        internal readonly Peer Source = source;
        internal readonly WuxiangSession Cast = cast;
        internal readonly object Root = root;
        internal readonly List<WuxiangObserverRecipient> Recipients = [];
    }
    private readonly Dictionary<long, WuxiangObserverPublication> _wuxiangObservers = [];
    private bool CurrentWuxiangObserverSource(WuxiangObserverPublication held, bool allowDead = false) =>
        MobileBladeRootCombatEnabled && held.Source.WuxiangObserverAccepted && held.Source.BladeRootObserverAccepted &&
        TumoOwner(held.Source, out var scope) && ReferenceEquals(scope, held.Cast.Scope) &&
        ReferenceEquals(scope.PlayerConnection, held.Cast.Lease) && !held.Cast.Lease.Retired &&
        scope.Runtime is {} runtime && ReferenceEquals(scope.Registry.Inspect(runtime).RootLifetime, held.Root) &&
        (allowDead || !MobilePlayerIsDead(held.Source));
    private bool CurrentWuxiangObserverRecipient(WuxiangObserverPublication held, WuxiangObserverRecipient r) =>
        !ReferenceEquals(held.Source, r.Peer) && r.Peer.WuxiangObserverAccepted && r.Peer.BladeRootObserverAccepted &&
        ReadyRemoteRecipient(r.Peer, out var scope) && ReferenceEquals(scope, r.Scope) &&
        ReferenceEquals(scope.PlayerConnection, r.Lease) && scope.Instance == held.Cast.Scope.Instance &&
        scope.Map.MobileMapId is 8 or 25 && scope.KnownPlayers.TryGetValue(held.Cast.Scope.Character, out var known) &&
        ReferenceEquals(known, held.Cast.Scope) && TumoSessionFor(r.Peer).Token == r.Start.ObserverMovementSession;
    private void SendWuxiangObserverBatch(WuxiangObserverPublication held, Func<WuxiangObserverRecipient, MobilePacket[]> packets, bool allowDead = false)
    {
        if (!Monitor.IsEntered(_gate)) throw new InvalidOperationException("wuxiang_observer_host_gate");
        if (!CurrentWuxiangObserverSource(held, allowDead)) { held.Recipients.Clear(); return; }
        foreach (var r in held.Recipients.ToArray())
        {
            if (!CurrentWuxiangObserverRecipient(held, r)) { held.Recipients.Remove(r); continue; }
            var batch = packets(r);
            if (batch.Length is < 1 or > 3 || batch.Any(p => p.Opcode is not (193 or 194 or 195 or 197 or MobileWuxiangObserverContract.Start)))
                throw new InvalidOperationException("wuxiang_observer_no_private_or_hurt_packet");
            if (!r.Peer.EnqueueOrderedVisibleBatch(batch.Select(p => FrameCodec.Encode(p.Opcode, p.Payload)).ToArray())) held.Recipients.Remove(r);
        }
    }
    private void BeginMobileWuxiangObserver(Peer peer, WuxiangSession cast)
    {
        if (!peer.WuxiangObserverAccepted || !peer.BladeRootObserverAccepted || cast.Scope.Runtime is not {} runtime) return;
        if (_wuxiangObservers.ContainsKey(peer.Id)) throw new InvalidOperationException("wuxiang_observer_unretired");
        var held = new WuxiangObserverPublication(peer, cast, cast.Scope.Registry.Inspect(runtime).RootLifetime);
        if (!CurrentWuxiangObserverSource(held)) return;
        string publication = Guid.NewGuid().ToString("N");
        foreach (var destination in _peers.Values)
        {
            if (ReferenceEquals(destination, peer) || !destination.WuxiangObserverAccepted || !ReadyRemoteRecipient(destination, out var observer) || observer.PlayerConnection is not {} lease) continue;
            var start = new MobileWuxiangObserverStart {
                PublicationId = publication, ObserverCharacterId = observer.Character, ObserverGeneration = checked((int)lease.CharacterGeneration),
                ObserverMovementSession = TumoSessionFor(destination).Token, MapId = checked((int)observer.Map.MobileMapId),
                CasterUid = cast.Scope.Character, CasterCharacterGeneration = checked((int)cast.Lease.CharacterGeneration),
                CasterCreationGeneration = BladeObserverCreation(cast.Scope), CasterDeathGeneration = MobileSelfSupportPolicy.Deaths(_store.State, cast.Scope.Character),
                TargetUid = cast.Scope.Character, CastSerial = cast.Stage.SpellSerial, CastInstance = cast.Stage.InstanceId
            };
            var recipient = new WuxiangObserverRecipient(destination, observer, lease, start);
            if (MobileWuxiangObserverContract.IsStartValid(start) && CurrentWuxiangObserverRecipient(held, recipient)) held.Recipients.Add(recipient);
        }
        if (held.Recipients.Count == 0) return;
        _wuxiangObservers.Add(peer.Id, held);
        SendWuxiangObserverBatch(held, r => [new(MobileWuxiangObserverContract.Start, WireJson.Encode(r.Start)),
            MobileWorldCodec.EncodeSpellStage(193, cast.Stage), MobileWorldCodec.EncodeSpellStage(194, cast.Stage)]);
        SendWuxiangObserverBatch(held, _ => [MobileWorldCodec.EncodeSpellStage(195, cast.Stage with { AnimationTime = MobileWuxiangContract.CastMs })]);
    }
    private void EndMobileWuxiangObserver(Peer peer, WuxiangSession cast, MobileSpellStop stop)
    {
        if (!_wuxiangObservers.Remove(peer.Id, out var held)) return;
        if (!ReferenceEquals(held.Cast, cast) || stop.InstanceId != cast.Stage.InstanceId || stop.SpellSerial != cast.Stage.SpellSerial ||
            stop.Caster != cast.Scope.Hero || stop.Target != cast.Scope.Hero || stop.SpellId != 11057)
            throw new InvalidOperationException("wuxiang_observer_terminal_identity");
        SendWuxiangObserverBatch(held, _ => [MobileWorldCodec.EncodeSpellStop(stop)], allowDead: true);
    }
    private void RetireMobileWuxiangObserver(Peer peer)
    {
        foreach (var p in _wuxiangObservers.ToArray())
            if (ReferenceEquals(p.Value.Source, peer)) _wuxiangObservers.Remove(p.Key);
            else p.Value.Recipients.RemoveAll(r => ReferenceEquals(r.Peer, peer));
        // Existing original83/171 and local scope retirement own visual removal.
        // A newly-known or reconnected recipient is never added mid-cast.
    }
}
