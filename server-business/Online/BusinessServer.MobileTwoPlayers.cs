using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Read existing held peer state only. Filtering is identical to the old
    // two-player loop and the single-player BlocksMobileSelectionTakeover gate.
    private string? MobilePlayerAdmissionRejection(Peer incoming,uint character)
    {
        if(RegisteredTargetsEnabled&&!incoming.RegisteredTargetsAccepted)return "mobile_registered_targets_client_required";
        if(MobileBladeRootEnduranceEnabled&&!RegisteredTargetsEnabled&&!incoming.BladeRootEnduranceCampAccepted)return "mobile_endurance_camp_client_required";
        // NEW Root-domain compatibility fence, before selection/runtime/publication.
        // Exact same-owner takeover still follows the original retire/rebind path.
        // Separate characters must agree on life capability; an83/82 rewrite cannot
        // substitute for the observer's stable server/local creation identity pair.
        if(MobileBladeRootCombatEnabled&&_peers.Values.Any(peer=>
            !ReferenceEquals(peer,incoming)&&peer.MobileWorld?.Runtime is not null&&
            BlocksMobileSelectionTakeover(incoming,peer,character)&&
            peer.BladeRootEnemyCombatAccepted!=incoming.BladeRootEnemyCombatAccepted))
            return "mobile_root_enemy_capability_mismatch";
        if(MobileBladeRootCombatEnabled&&(!incoming.BladeRootEnemyChaseAccepted&&_mobileRootEnemyChaseRequired||_peers.Values.Any(peer=>
            !ReferenceEquals(peer,incoming)&&peer.MobileWorld?.Runtime is not null&&BlocksMobileSelectionTakeover(incoming,peer,character)&&
            peer.BladeRootEnemyChaseAccepted!=incoming.BladeRootEnemyChaseAccepted)))
            return "mobile_root_enemy_chase_capability_mismatch";
        return MobileSelectionAdmission.Rejection(MobileTwoPlayersEnabled&&(!MobileTumoDemoEnabled||MobileBladeObserverAdmission(incoming)),
            _peers.Values.Where(peer=>!ReferenceEquals(peer,incoming)&&peer.MobileWorld?.Runtime is not null)
                .Select(peer=>new MobileSelectionOccupant(peer.Character==character,peer.Account==incoming.Account,
                    BlocksMobileSelectionTakeover(incoming,peer,character))));
    }
    private bool ReadyRemoteRecipient(Peer peer,out MobileSelection scope)
    {
        scope=peer.MobileWorld!;
        return !_disposed&&!_stop.IsCancellationRequested&&!peer.Stop.IsCancellationRequested&&MobileAuthority(peer)&&scope is {Ready:true,RemotePlayers:true,Runtime:not null,PlayerConnection:{} lease}&&
            TryValidateMobilePlayerSender(lease,out var actual)&&ReferenceEquals(actual,peer);
    }
    private PlayerCreateBody BuildRemotePlayer(MobileSelection source,byte? sampledPercent=null)
    {
        var stored=_store.State.AdventurePlayers[source.Character];
        if(MobileFemaleTwoPlayersEnabled)
        {
            if(!MobileFemaleProfilePolicy.TwoPlayerEquipmentWorld(_store.State)||
                !MobileFemaleProfilePolicy.Eligible(_store.State,source.Character))
                throw new InvalidOperationException("remote_female_player_identity_not_supported");
        }
        else if(stored.AppearanceId!=1011||stored.Gender!="male")throw new InvalidOperationException("remote_player_appearance_not_supported");
        var snapshot=source.Registry.CaptureMetric(source.Runtime!);
        var hero=BuildMobileHero(source); // Own Hero remains absolute; this separate remote body exposes only a ratio.
        byte percent=sampledPercent??Recovered_SourceHpPercent.Encode(snapshot.Resources.Hp,snapshot.Resources.MaxHp);
        hero.Values64[3]=percent;hero.Values64[4]=100; // Explicit NEW PC25 -> mobile ratio encoding, never absolute HP.
        hero.Locatable.Position=MetricWire(snapshot.State.Position);hero.Locatable.Direction=MetricWire(snapshot.State.Facing);
        hero.Player.HasPlayerNavPath=snapshot.State.Moving;
        if(snapshot.State.Moving)hero.Player.PlayerNavPath=RemotePlayerPath(snapshot);
        // Player has38/80 properties but no Hero-only inventory/quest tail.
        return new PlayerCreateBody{Values32=hero.Values32,Values64=hero.Values64,Locatable=hero.Locatable,Unit=hero.Unit,Player=hero.Player};
    }
    private static PlayerPath RemotePlayerPath(NewMobileMetricSnapshot snapshot)
    {
        var points=snapshot.State.RemainingWaypoints.Select(MetricWire).ToList();
        if(!snapshot.State.Moving||points.Count==0)throw new InvalidOperationException("remote_player_path_missing");
        return new(){TargetPosition=points[^1],KeepDistance=0,MovePathIndex=checked((uint)snapshot.State.WaypointIndex),Points=points};
    }
    private void SendRemotePlayerCreate(Peer recipient,MobileSelection target,MobileSelection source,byte? sampledPercent=null)
    {
        if(ReferenceEquals(target,source)||target.Instance!=source.Instance||!source.Ready)return;
        if(target.KnownPlayers.TryGetValue(source.Character,out var known))
        {if(!ReferenceEquals(known,source))throw new InvalidOperationException("remote_player_creation_requires_prior83");return;}
        if(target.KnownPlayers.Count!=0)throw new InvalidOperationException("remote_player_capacity");
        SendMobile(recipient,MobileWorldCodec.EncodeCreateObject(new(source.Hero,BuildRemotePlayer(source,sampledPercent)),target.Hero));
        target.KnownPlayers.Add(source.Character,source);
        PublishBladeObserverEquipmentTo(recipient,target,source);
    }
    private void PublishRemoteFemaleEquipment(Peer sourcePeer,MobileSelection source,Packet reload)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_remote_equipment_gate_required");
        if(!MobileFemaleTwoPlayersEnabled||!ReadyRemoteRecipient(sourcePeer,out var current)||
            !ReferenceEquals(current,source)||!sourcePeer.FemaleProfileAccepted||!sourcePeer.FemaleEquipmentAccepted)return;
        // Reuse the male profile's exact-current, same-instance, known-source
        // recipient boundary. Only the committed public417 is shared.
        foreach(var recipient in _peers.Values)
        {
            if(ReferenceEquals(recipient,sourcePeer)||!recipient.FemaleProfileAccepted||!recipient.FemaleEquipmentAccepted||
                !ReadyRemoteRecipient(recipient,out var observer)||!observer.EquipmentPreview||observer.Instance!=source.Instance||
                !observer.KnownPlayers.TryGetValue(source.Character,out var known)||!ReferenceEquals(known,source))continue;
            SendMobile(recipient,reload);
        }
    }
    private void PublishReadyRemotePlayers(Peer entering,MobileSelection scope)
    {
        if(!Monitor.IsEntered(_gate)||!ReadyRemoteRecipient(entering,out var current)||!ReferenceEquals(current,scope))return;
        foreach(var peer in _peers.Values)
        {
            if(ReferenceEquals(peer,entering)||!ReadyRemoteRecipient(peer,out var other)||other.Instance!=scope.Instance)continue;
            SendRemotePlayerCreate(peer,other,scope);
            SendRemotePlayerCreate(entering,scope,other);
        }
    }
    private void PublishRemotePlayerDeparture(MobileSelection leaving,List<RemoteMotionDelivery>? deferred=null)
    {
        // Packet ownership belongs to each current recipient, not the retiring
        // source lease. Same-GUID takeover therefore queues old83 before new82.
        foreach(var peer in _peers.Values)
        {
            var scope=peer.MobileWorld;
            if(scope is null||ReferenceEquals(scope,leaving)||!scope.KnownPlayers.TryGetValue(leaving.Character,out var known)||!ReferenceEquals(known,leaving))continue;
            scope.KnownPlayers.Remove(leaving.Character);
            var packet=MobileWorldCodec.EncodeRemoveObject(leaving.Hero);
            // During durable publication ordinary authority is deliberately unavailable.
            // Capture identity only; publish after the whole transition completes.
            if(deferred is not null)deferred.Add(new(peer,scope,packet));
            else if(ReadyRemoteRecipient(peer,out var current)&&ReferenceEquals(current,scope))SendMobile(peer,packet);
        }
        leaving.KnownPlayers.Clear();
    }
    private void PublishDeferredRemoteDepartures(List<RemoteMotionDelivery> pending)
    {
        foreach(var item in pending)
            if(ReferenceEquals(item.Recipient.MobileWorld,item.Target)&&ReadyRemoteRecipient(item.Recipient,out var current)&&ReferenceEquals(current,item.Target))
                SendMobile(item.Recipient,item.Packet);
    }
    private bool PublishRemotePlayerSample(StableCurrentRegionSampler sampler,ObjectSampleForRecipient sample)
    {
        var sourcePeer=_peers.Values.SingleOrDefault(p=>p.MobileWorld?.Subject?.SourceNpcId==sample.SourceNpcId&&ReferenceEquals(p.MobileWorld.Sampler,sampler));
        if(sourcePeer is null)return false; // Ordinary NPC source continues its separate route.
        if(!ReadyRemoteRecipient(sourcePeer,out var source))return true;
        var peer=_peers.Values.SingleOrDefault(p=>p.MobileWorld?.ReceiverIndex==sample.RecipientPlayerIndex&&ReferenceEquals(p.MobileWorld.Sampler,sampler));
        if(peer is null||ReferenceEquals(peer,sourcePeer)||!ReadyRemoteRecipient(peer,out var target)||target.Instance!=source.Instance||target.PlayerConnection!.Link!=sample.RecipientLink)return true;
        if(!target.KnownPlayers.TryGetValue(source.Character,out var known))
        {SendRemotePlayerCreate(peer,target,source,sample.Sample.HpRatio8);return true;}
        if(!ReferenceEquals(known,source))throw new InvalidOperationException("remote_player_sample_stale_creation");
        // Preserve the qualified pre-update sample byte. Do not reread HP here.
        // Splitting PC25 into mobile85 then optional48 is an explicit NEW payload bridge.
        SendMobile(peer,AttributeCodec.Encode(AttributeCodec.CreateMasked(85,source.Hero,ObjectPropertyType.Player,
            [new(3,sample.Sample.HpRatio8),new(4,100)])));
        var snapshot=source.Registry.CaptureMetric(source.Runtime!);
        if(!snapshot.State.Moving)return true; // Original48 requires a valid active Player path.
        var writer=new PacketWriter();writer.Guid(source.Hero);writer.U32(0); // Source client consumes/discards this U32; no invented ACK meaning.
        writer.Vec3(MetricWire(snapshot.State.Position));writer.Vec3(MetricWire(snapshot.State.Facing));writer.U32(checked((uint)snapshot.State.WaypointIndex));
        SendMobile(peer,new Packet(48,writer.ToArray()));return true;
    }
    private sealed record RemoteMotionDelivery(Peer Recipient,MobileSelection Target,Packet Packet);
    private void CaptureRemotePlayerMotion(Peer sourcePeer,MobileSelection source,int command,NewMobileMetricSnapshot snapshot,List<RemoteMotionDelivery> pending)
    {
        if(!ReadyRemoteRecipient(sourcePeer,out var current)||!ReferenceEquals(current,source)||source.Subject is not{} subject)return;
        if(command is not(1 or 2))throw new InvalidOperationException("remote_player_command_kind");
        Packet packet;
        if(command==2)
        {
            var path=RemotePlayerPath(snapshot);var writer=new PacketWriter();writer.Guid(source.Hero);writer.U32(0);
            writer.Vec3(MetricWire(snapshot.State.Position));writer.Vec3(MetricWire(snapshot.State.Facing));
            writer.Vec3(path.TargetPosition);writer.F32(path.KeepDistance);writer.U32(path.MovePathIndex);writer.U32(checked((uint)path.Points.Count));
            foreach(var point in path.Points)writer.Vec3(point);
            packet=new Packet(47,writer.ToArray());
        }
        else packet=MobileWorldCodec.EncodeStopNotification(new(source.Hero,0,MetricWire(snapshot.State.Position),MetricWire(snapshot.State.Facing)));
        // Actual successful dispatch, after C->S and before the action callback.
        // Run the original receiver qualification here; defer only wire publication
        // until this frame's durable save succeeds (explicit NEW safety policy).
        source.Sampler.VisitPlayerCommandReceivers(subject,snapshot.HeldRootFlagsAt138,receiver=>
        {
            var peer=_peers.Values.SingleOrDefault(p=>p.MobileWorld?.ReceiverIndex==receiver.PlayerIndex&&ReferenceEquals(p.MobileWorld.Sampler,source.Sampler));
            if(peer is null||ReferenceEquals(peer,sourcePeer)||!ReadyRemoteRecipient(peer,out var target)||
                target.Instance!=source.Instance||!ReferenceEquals(target.Sampler,source.Sampler)||target.PlayerConnection!.Link!=receiver.Link||
                !target.KnownPlayers.TryGetValue(source.Character,out var known)||!ReferenceEquals(known,source))return;
            pending.Add(new(peer,target,packet));
        });
    }
    private void PublishRemotePlayerMotion(MobileSelection source,List<RemoteMotionDelivery> pending)
    {
        foreach(var delivery in pending)
            if(ReadyRemoteRecipient(delivery.Recipient,out var target)&&ReferenceEquals(target,delivery.Target)&&
                target.KnownPlayers.TryGetValue(source.Character,out var known)&&ReferenceEquals(known,source))
                SendMobile(delivery.Recipient,delivery.Packet);
    }
}
