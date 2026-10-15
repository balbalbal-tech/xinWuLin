using Jianxia2.Shared;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private Dictionary<uint,MetricNavigation>? _mobilePortalNavigations;
    private readonly Dictionary<uint,NewMobileRuntimeRegistry> _mobilePortalRegistries=new();
    private Peer? _mobilePortalPublishingPeer;
    private sealed record PendingPortal(Peer Peer,MobileSelection Scope,NewMobileRuntimeHandle Runtime,MobileWalkPortal Portal);
    private readonly Dictionary<long,PendingPortal> _mobilePendingPortals=new();
    private void ActivateMobilePortalMap(uint id)
    {
        var map=MobileMapDefinition.Resolve(id,true);
        // Dormant-map NPCs remain in their own region through the source activation tail.
        if(_mobileOrdinaryMaps?.Find(id) is {} entry)_mobileSampler=entry.Sampler;
        _mobileActiveMap=map;_mobileRegistry=_mobilePortalRegistries[id];_mobileMetricNavigation=_mobilePortalNavigations![id];
    }
    // This capability is private to the synchronous post-replace publication tail.
    // No network handler or callback may use it to admit another player's input.
    private bool PortalPublicationAuthority(Peer peer)=>ReferenceEquals(_mobilePortalPublishingPeer,peer)&&Monitor.IsEntered(_gate)&&
        _store.HasPreparedWholeHold&&_store.WholeTransitionUnpublished&&!_unpublishedRecoveryRequired&&OtherBusinessSaved&&!peer.Stop.IsCancellationRequested;
    private bool TryDiscardPortalRetiredInput(Peer peer,Jianxia2.Shared.Packet packet)
    {
        if(!MobileCrossMapEnabled||peer.MobileWorld is not {Ready:false,PreviousPortalSpeedEpoch:{} previous} scope||
            previous==scope.SpeedEpoch||!MobileAuthority(peer))return false;
        var wire=new Jianxia2.MobileWorldProtocol.Packet(packet.Opcode,packet.Payload);
        return packet.Opcode switch
        {
            47=>MobileWorldCodec.DecodeWalkRequest(wire).SpeedEpoch==previous,
            49=>MobileWorldCodec.DecodeStopRequest(wire).SpeedEpoch==previous,
            57=>PreviousAck(MobileWorldCodec.DecodeSpeedAcknowledgment(wire)),
            _=>false
        };
        bool PreviousAck(MobileSpeedAcknowledgment ack)=>ack.SpeedEpoch==previous&&ack.AckKey==scope.PreviousPortalAckKey;
    }
    private void ObserveMobilePortalArrival(Peer peer,MobileSelection scope,NewMobileRuntimeHandle runtime,NewMobileMetricSnapshot snapshot,MetricPoint previous)
    {
        if(snapshot.State.Position==previous||!scope.Ready||!scope.SpeedReady||_mobilePendingPortals.ContainsKey(peer.Id))return;
        var portal=MobileWalkPortal.ForMap(scope.Map.MobileMapId);
        if(MetricPoint.Distance(snapshot.State.Position,new(portal.X,portal.Z))>MobileWalkPortal.ActivationRadius)return;
        if(!scope.Navigation.Contains(snapshot.State.Position))throw new InvalidOperationException("portal_source_navigation");
        _mobilePendingPortals.Add(peer.Id,new(peer,scope,runtime,portal));
    }
    // Called after Visit has returned: sampler mutations never occur during iteration.
    private void CompletePendingMobilePortal()
    {
        var pending=_mobilePendingPortals.Values.ToArray();_mobilePendingPortals.Clear();
        foreach(var item in pending)
        {
            if(_unpublishedRecoveryRequired)break;
            if(!ReferenceEquals(item.Peer.MobileWorld,item.Scope)||item.Peer.Stop.IsCancellationRequested)continue;
            CompleteMobilePortal(item);
        }
    }
    private void CompleteMobilePortal(PendingPortal pending)
    {
        var peer=pending.Peer;var scope=pending.Scope;var oldRegistry=scope.Registry;
        NewMobileRuntimeHandle? prepared=null;NewMobileRuntimeRegistry? targetRegistry=null;
        bool attempted=false;var departures=new List<RemoteMotionDelivery>();
        try
        {
            if(!MobileAuthority(peer)||peer.Stop.IsCancellationRequested||!ReferenceEquals(peer.MobileWorld,scope)||scope.Runtime!=pending.Runtime||scope.PlayerConnection is not{} lease||lease.Retired)
                throw new InvalidOperationException("portal_scope_stale");
            var target=MobileMapDefinition.Resolve(pending.Portal.TargetMapId,true);var arrival=new MetricPoint(pending.Portal.TargetX,pending.Portal.TargetZ);
            if(!_mobilePortalNavigations![target.MobileMapId].Contains(arrival))throw new InvalidOperationException("portal_target_navigation");
            var reverse=MobileWalkPortal.ForMap(target.MobileMapId);
            if(MetricPoint.Distance(arrival,new(reverse.X,reverse.Z))<=MobileWalkPortal.ActivationRadius)throw new InvalidOperationException("portal_arrival_overlap");
            var id=scope.Character;var player=_store.State.AdventurePlayers[id];var actor=_store.State.Gameplay.Actors[id];
            long epoch=checked(_wholeSelectionEpoch+1);uint speed=checked(_mobileNextSpeedEpoch+1);
            var proposal=_store.PrepareMobilePortal(id,target,arrival);var record=proposal.Proposal.MobileMetricRecords[id];
            var membership=_npc.PrepareAdventureTransferMembership(new(id,actor.Generation),target.SourceGsMapId);
            var mirror=MobileMetricStorePolicy.Mirror(arrival,target);
            targetRegistry=_mobilePortalRegistries[target.MobileMapId];
            prepared=targetRegistry.PrepareMetric(new(peer.Account!,id.ToString(System.Globalization.CultureInfo.InvariantCulture),player.CharacterGeneration,
                peer.Id.ToString(System.Globalization.CultureInfo.InvariantCulture),epoch,record.Resources.Hp,record.Resources.MaxHp,mirror.XQ16,mirror.YQ16),
                arrival,MobileMetricStorePolicy.Facing(record),speed,record.Resources.ToRuntime());
            var leave=MobileWorldCodec.EncodeLeaveMap(new(scope.Hero,scope.Instance));
            var load=MobileWorldCodec.EncodeLoadMap(new(scope.Hero,InstGuid.Create(1,checked((ushort)target.MobileMapId),target.InstanceType),new((float)arrival.X,0,(float)arrival.Z,0)));
            void Fence()
            {
                if(peer.Stop.IsCancellationRequested||_stop.IsCancellationRequested||_disposed||!HasLiveIdentity(peer)||!OtherBusinessSaved||_unpublishedRecoveryRequired||
                    !_peers.TryGetValue(peer.Id,out var held)||!ReferenceEquals(held,peer)||!_selected.TryGetValue(id,out var owner)||owner!=peer.Id||peer.Character!=id||
                    !ReferenceEquals(peer.MobileWorld,scope)||scope.Runtime!=pending.Runtime||!ReferenceEquals(scope.PlayerConnection,lease)||lease.Retired||!oldRegistry.IsLive(pending.Runtime))
                    throw new InvalidOperationException("portal_commit_fence");
                membership.Validate();
            }
            Fence();_store.WritePreparedWholeTransition(proposal.Proposal,proposal.Before,Fence);attempted=true;
            // Durable target is authoritative from here. Any exception requires cold reload.
            peer.RevokeQuest283PublicationAuthority();RetireMobileSelection(peer,departures);
            membership.Publish();proposal.Publish();_wholeSelectionEpoch=epoch;peer.WholeSelectionEpoch=epoch;_mobileNextSpeedEpoch=speed;
            _mobilePortalPublishingPeer=peer;
            BeginMobileSelection(peer,id,prepared);prepared=null;
            peer.MobileWorld!.PreviousPortalSpeedEpoch=scope.SpeedEpoch;peer.MobileWorld.PreviousPortalAckKey=scope.AckKey;
            _mobilePortalPublishingPeer=null;
            _store.CompletePreparedWholePublication();
            PublishDeferredRemoteDepartures(departures);
            peer.AuthorizeQuest283Publication(_tickets[peer.TokenHash!]);
            SendMobile(peer,leave);SendMobile(peer,load);
        }
        catch(Exception error)
        {
            _mobilePortalPublishingPeer=null;_mobileLastFailure="portal_transition:"+error.Message;
            if(attempted||_store.WholeTransitionReplacementAttempted||_store.WholeTransitionUnpublished)
            {
                _store.LatchWholeTransitionRecoveryRequired();_unpublishedRecoveryRequired=true;
                foreach(var other in _peers.Values){other.EnterRecoveryMode();other.Close();}
            }
            else _store.CompletePreparedWholePublication(); // Definite pre-replace failure: old FIFO remains usable.
            // Caller-provided preparation stays caller-owned until Begin succeeds. Cleanup must never mask
            // the mandatory durable failure latch/close above.
            if(prepared is not null)
            {
                try {targetRegistry!.Retire(prepared);}
                catch(Exception cleanup) {_mobileLastFailure+=";target_cleanup:"+cleanup.Message;}
            }
        }
    }
}
