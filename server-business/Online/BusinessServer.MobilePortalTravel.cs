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
    // Test-only fault seam after durable replacement and old-scope revocation.
    // Default null; no network/launcher setting and no gameplay callback stand-in.
    internal Action? BeforeBoundedPortalCommitForTest {get;set;}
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
    private void RetireMobilePortalIntent(Peer peer)=>_mobilePendingPortals.Remove(peer.Id);
    private void ObserveMobilePortalArrival(Peer peer,MobileSelection scope,NewMobileRuntimeHandle runtime,NewMobileMetricSnapshot snapshot,MetricPoint previous)
    {
        if(!scope.Ready||!scope.SpeedReady)return;
        var portal=MobileWalkPortal.ForMap(scope.Map.MobileMapId);
        if(MetricPoint.Distance(snapshot.State.Position,new(portal.X,portal.Z))>MobileWalkPortal.ActivationRadius)
        {_mobilePendingPortals.Remove(peer.Id);return;}
        if(_mobilePendingPortals.TryGetValue(peer.Id,out var held))
        {
            if(ReferenceEquals(held.Scope,scope)&&ReferenceEquals(held.Runtime,runtime))return;
            _mobilePendingPortals.Remove(peer.Id);
        }
        // Only actual movement into this area creates an intent. Once recorded,
        // a subsequent stationary49/idle frame may complete it after Visit.
        if(snapshot.State.Position==previous)return;
        if(!scope.Navigation.Contains(snapshot.State.Position))throw new InvalidOperationException("portal_source_navigation");
        _mobilePendingPortals.Add(peer.Id,new(peer,scope,runtime,portal));
    }
    // Called after Visit has returned: sampler mutations never occur during iteration.
    private void CompletePendingMobilePortal()
    {
        foreach(var item in _mobilePendingPortals.Values.ToArray())
        {
            if(_unpublishedRecoveryRequired)break;
            var peer=item.Peer;var scope=item.Scope;
            if(!ReferenceEquals(peer.MobileWorld,scope)||peer.Stop.IsCancellationRequested||peer.IsClosing||
                !scope.Ready||!scope.SpeedReady||!ReferenceEquals(scope.Runtime,item.Runtime)||!scope.Registry.IsLive(item.Runtime))
            {_mobilePendingPortals.Remove(peer.Id);continue;}
            var current=scope.Registry.CaptureMetric(item.Runtime);
            if(MetricPoint.Distance(current.State.Position,new(item.Portal.X,item.Portal.Z))>MobileWalkPortal.ActivationRadius)
            {_mobilePendingPortals.Remove(peer.Id);continue;}
            if(MobileBoundedPortalLifetimeEnabled&&!scope.Registry.IsMetricSpatialTransferReady(item.Runtime))continue;
            // Consume only a proved idle attempt. Other failures retain the
            // original pre/post-replace handling, never exception-text retries.
            _mobilePendingPortals.Remove(peer.Id);
            CompleteMobilePortal(item);
        }
    }
    private void CompleteMobilePortal(PendingPortal pending)
    {
        var peer=pending.Peer;var scope=pending.Scope;var oldRegistry=scope.Registry;
        NewMobileRuntimeHandle? prepared=null;NewMobileRuntimeRegistry? targetRegistry=null;
        NewMobileRuntimeRegistry.BoundedTransfer? boundedTransfer=null;
        NewMobileRuntimeRegistry.TypedRegionDetachedMember? typedTicket=null;
        bool attempted=false;var departures=new List<RemoteMotionDelivery>();
        try
        {
            if(!MobileAuthority(peer)||peer.Stop.IsCancellationRequested||!ReferenceEquals(peer.MobileWorld,scope)||scope.Runtime!=pending.Runtime||scope.PlayerConnection is not{} lease||lease.Retired)
                throw new InvalidOperationException("portal_scope_stale");
            if(MobileCombatDensityChaseEnabled&&pending.Portal.TargetMapId==8&&!peer.CombatDensityChaseAccepted)
            {
                // Fixed NEW feedback from this authoritative refusal, before any transfer proposal.
                SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("此练习地图需要三目标受击追近能力，当前客户端尚未协商。请使用与服务器匹配的测试入口重新连接。"));
                throw new InvalidOperationException("mobile_density_chase_map_requires_capability");
            }
            if(MobileCombatChaseEnabled&&pending.Portal.TargetMapId==8&&!peer.CombatChaseAccepted)
            {
                // Fixed NEW feedback from this authoritative refusal, before any transfer proposal.
                SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("此练习地图需要受击追近能力，当前客户端尚未协商。请使用与服务器匹配的测试入口重新连接。"));
                throw new InvalidOperationException("mobile_chase_map_requires_capability");
            }
            if(MobileCombatWanderEnabled&&pending.Portal.TargetMapId==8&&(!peer.CombatWanderAccepted||MobileCombatDensityWanderEnabled&&!peer.CombatDensityWanderAccepted||MobileCombatFieldWanderEnabled&&!peer.CombatFieldWanderAccepted))
            {SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("此练习地图需要开启游走能力，请更新并启用客户端选项。"));return;}
            var target=MobileMapDefinition.Resolve(pending.Portal.TargetMapId,true);var arrival=new MetricPoint(pending.Portal.TargetX,pending.Portal.TargetZ);
            if(!_mobilePortalNavigations![target.MobileMapId].Contains(arrival))throw new InvalidOperationException("portal_target_navigation");
            var reverse=MobileWalkPortal.ForMap(target.MobileMapId);
            if(MetricPoint.Distance(arrival,new(reverse.X,reverse.Z))<=MobileWalkPortal.ActivationRadius)throw new InvalidOperationException("portal_arrival_overlap");
            var id=scope.Character;var player=_store.State.AdventurePlayers[id];var actor=_store.State.Gameplay.Actors[id];
            long epoch=checked(_wholeSelectionEpoch+1);uint speed=checked(_mobileNextSpeedEpoch+1);
            var castLedger=_store.State.MobileTumoCasts?.GetValueOrDefault(id);
            var heldRoot=castLedger?.Casts.LastOrDefault();
            var castSession=_mobileTumoSessions.GetValueOrDefault(peer.Id);var heldCast=castSession?.Cast;
            var proposal=_store.PrepareMobilePortal(id,target,arrival,Now);var record=proposal.Proposal.MobileMetricRecords[id];
            var membership=_npc.PrepareAdventureTransferMembership(new(id,actor.Generation),target.SourceGsMapId);
            var mirror=MobileMetricStorePolicy.Mirror(arrival,target);
            targetRegistry=_mobilePortalRegistries[target.MobileMapId];
            var nextInput=new NewMobileAdmissionInput(peer.Account!,id.ToString(System.Globalization.CultureInfo.InvariantCulture),player.CharacterGeneration,
                peer.Id.ToString(System.Globalization.CultureInfo.InvariantCulture),epoch,record.Resources.Hp,record.Resources.MaxHp,mirror.XQ16,mirror.YQ16);
            if(MobileBoundedPortalLifetimeEnabled)
                boundedTransfer=oldRegistry.PrepareBoundedTransfer(pending.Runtime,targetRegistry,nextInput,arrival,MobileMetricStorePolicy.Facing(record),speed);
            else prepared=targetRegistry.PrepareMetric(nextInput,arrival,MobileMetricStorePolicy.Facing(record),speed,record.Resources.ToRuntime());
            var leave=MobileWorldCodec.EncodeLeaveMap(new(scope.Hero,scope.Instance));
            var load=MobileWorldCodec.EncodeLoadMap(new(scope.Hero,InstGuid.Create(1,checked((ushort)target.MobileMapId),target.InstanceType),new((float)arrival.X,0,(float)arrival.Z,0)));
            void Fence()
            {
                if(peer.Stop.IsCancellationRequested||_stop.IsCancellationRequested||_disposed||!HasLiveIdentity(peer)||!OtherBusinessSaved||_unpublishedRecoveryRequired||
                    !_peers.TryGetValue(peer.Id,out var held)||!ReferenceEquals(held,peer)||!_selected.TryGetValue(id,out var owner)||owner!=peer.Id||peer.Character!=id||
                    !ReferenceEquals(peer.MobileWorld,scope)||scope.Runtime!=pending.Runtime||!ReferenceEquals(scope.PlayerConnection,lease)||lease.Retired||!oldRegistry.IsLive(pending.Runtime))
                    throw new InvalidOperationException("portal_commit_fence");
                if(heldRoot is{Status:"pending"}&&
                    (!ReferenceEquals(_store.State.MobileTumoCasts?.GetValueOrDefault(id),castLedger)||
                     !ReferenceEquals(castLedger!.Casts.LastOrDefault(),heldRoot)||
                     !ReferenceEquals(_mobileTumoSessions.GetValueOrDefault(peer.Id),castSession)||!ReferenceEquals(castSession?.Cast,heldCast)||
                     heldCast is not null&&(!ReferenceEquals(castSession!.Scope,scope)||!ReferenceEquals(heldCast.Lease,lease)||
                         heldCast.Receipt.Sequence!=heldRoot.Sequence||MobileBladeRootCombatEnabled&&heldRoot.TargetSessionEpoch!=_mobilePracticeWorldEpoch||
                         RootAcceptedTargetUid(heldRoot)!=heldCast.Target.Subject.SourceNpcId||
                         !_mobilePracticeCreations.TryGetValue(heldCast.TargetCreation,out long creation)||creation!=heldRoot.TargetCreation)))
                    throw new InvalidOperationException("portal_cast_owner_stale");
                membership.Validate();
                ValidateMobileTypedRegionForTransfer(scope);
                if(boundedTransfer is not null)oldRegistry.ValidateBoundedTransfer(boundedTransfer);
            }
            Fence();_store.WritePreparedWholeTransition(proposal.Proposal,proposal.Before,Fence);attempted=true;
            // Durable target is authoritative from here. Any exception requires cold reload.
            peer.RevokeQuest283PublicationAuthority();
            // Experimental network-only lifetime transfer revokes sampler/member/
            // connection scope, but retains the actual Player/NPC and children.
            // Original native companion/action/map-event business remains deferred.
            typedTicket=DetachMobileTypedRegionForTransfer(scope);
            RetireMobileSelection(peer,departures,preserveRuntime:boundedTransfer is not null);
            if(boundedTransfer is not null)
            {
                BeforeBoundedPortalCommitForTest?.Invoke();
                prepared=oldRegistry.CommitBoundedTransfer(boundedTransfer);
            }
            membership.Publish();proposal.Publish();_wholeSelectionEpoch=epoch;peer.WholeSelectionEpoch=epoch;_mobileNextSpeedEpoch=speed;
            _mobilePortalPublishingPeer=peer;
            BeginMobileSelection(peer,id,prepared);prepared=null;
            if(typedTicket is not null){StageMobileTypedRegionTicket(peer.MobileWorld!,typedTicket);typedTicket=null;}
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
                try
                {
                    if(peer.MobileWorld is{} failed&&ReferenceEquals(failed.Runtime,prepared))
                        RetireMobileSelection(peer,departures);
                    else targetRegistry!.Retire(prepared);
                }
                catch(Exception cleanup) {_mobileLastFailure+=";target_cleanup:"+cleanup.Message;}
            }
            else if(boundedTransfer is not null&&scope.Runtime is null&&oldRegistry.IsLive(pending.Runtime))
            {
                // Detached source retained only if commit did not take ownership.
                // A durable failure is terminal; never leave it live for reuse.
                try {oldRegistry.Retire(pending.Runtime);}
                catch(Exception cleanup){_mobileLastFailure+=";source_cleanup:"+cleanup.Message;}
            }
        }
        finally
        {
            try {typedTicket?.Dispose();boundedTransfer?.Dispose();}
            catch(Exception cleanup){_mobileLastFailure+=";reservation_cleanup:"+cleanup.Message;}
        }
    }
}
