using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using LegacyPacket=Jianxia2.Shared.Packet;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private bool MobileManualLevelUpEnabled=>MobileMetricEnabled&&_mobileOptions?.EnableManualLevelUp==true;
    private MobilePlayerSenderLease? _mobileGrowthLease;
    private long _mobileGrowthRequest;
    internal string? MobileLastGrowthResult { get; private set; }
    private bool AcceptMobileManualLevelUp(Peer peer,bool requested)=>
        requested&&peer.MobileBootstrap&&MobileManualLevelUpEnabled&&_ordinaryGrowth is not null;

    // NEW finite mobile admission replaces the old AdventureMovement owner only
    // for a fresh marked role. The source Lua and durable receipt remain shared.
    private string? MobileManualGrowthAdmission(Peer peer,OrdinaryGrowthCaller caller,bool mutation)
    {
        if(!Monitor.IsEntered(_gate)||!MobileManualLevelUpEnabled||!peer.ManualLevelUpAccepted||
            peer.MobileWorld is not{Ready:true,SpeedReady:true,Runtime:{} runtime,PlayerConnection:{} lease} scope||
            lease.Character!=caller.CharacterId||lease.CharacterGeneration!=caller.Generation||
            !ReferenceEquals(ValidateMobilePlayerSender(lease),peer)||
            !(peer.TaskFlowVersionAccepted==MobileTaskFlowContract.Version?MobileTaskFlowPolicy.Eligible(_store.State,caller.CharacterId):MobileMetricGrowthPolicy.Eligible(_store.State,caller.CharacterId)))return "mobile_growth_owner_required";
        if(!mutation)return null;
        if(!OtherBusinessSaved||_store.PendingWantedMapEntry is not null)return "ordinary_growth_save_pending";
        if(_npc.HasOwnedInteraction(new(caller.CharacterId,caller.Generation))||_mobileOriginalNpcMenus.ContainsKey(peer.Id))
            return "ordinary_growth_interaction_active";
        var sample=scope.Registry.CaptureMetric(runtime);
        var queue=scope.Registry.InspectMetricQueue(runtime);
        if(sample.Resources.Hp<=0)return "ordinary_growth_actor_unavailable";
        if(sample.State.Moving||queue.PendingCount!=0||queue.RouteToken is not null)return "ordinary_growth_movement_active";
        if(_store.State.Gameplay.Actors[caller.CharacterId].Level>2)return "ordinary_growth_level_cap";
        return null;
    }

    private void CommitMobileManualGrowth(OnlineState proposal,Action publish)
    {
        var lease=_mobileGrowthLease??throw new InvalidOperationException("mobile_growth_execution_lease_missing");
        var peer=ValidateMobilePlayerSender(lease);
        var scope=peer.MobileWorld??throw new InvalidOperationException("mobile_growth_scope_missing");
        var runtime=scope.Runtime??throw new InvalidOperationException("mobile_growth_runtime_missing");
        var registry=scope.Registry;
        var live=_store.State.AdventurePlayers[lease.Character];
        var actor=_store.State.Gameplay.Actors[lease.Character];
        long playerRevision=live.Revision,actorRevision=actor.Revision;
        // The Store invokes this during its own unpublished hold. Validate only
        // this captured synchronous publication, without re-entering the general
        // authority gate which correctly rejects unrelated work during that hold.
        void Validate()
        {
            if(!Monitor.IsEntered(_gate)||_disposed||_stop.IsCancellationRequested||peer.Stop.IsCancellationRequested||peer.IsClosing||
                !HasLiveIdentity(peer)||peer.TravelTerminal||lease.Retired||!ReferenceEquals(lease.Host,this)||
                !_selected.TryGetValue(lease.Character,out var owner)||owner!=peer.Id||
                !_peers.TryGetValue(peer.Id,out var actual)||!ReferenceEquals(actual,peer)||
                !ReferenceEquals(peer.MobileWorld,scope)||peer.WholeSelectionEpoch!=lease.SelectionEpoch||peer.Character!=lease.Character||
                !ReferenceEquals(scope.PlayerConnection,lease)||!ReferenceEquals(_mobilePlayerLinks[lease.Link],lease)||
                !ReferenceEquals(scope.Registry,registry)||!ReferenceEquals(scope.Runtime,runtime)||
                !_store.State.Characters.TryGetValue(lease.Character,out var owned)||owned.Account!=peer.Account||
                !ReferenceEquals(_store.State.AdventurePlayers[lease.Character],live)||live.Revision!=playerRevision||
                !ReferenceEquals(_store.State.Gameplay.Actors[lease.Character],actor)||actor.Revision!=actorRevision||
                live.CharacterGeneration!=lease.CharacterGeneration||live.TaskInitializationVersion!=1||
                !registry.IsPlayerConnectionCurrent(runtime,lease,lease.Link))
                throw new InvalidOperationException("mobile_growth_publication_stale");
            var backing=registry.InspectPlayerBacking(runtime);
            if(!ReferenceEquals(backing.PlayerLifetime,lease.PlayerLifetime)||backing.PlayerAddress!=lease.PlayerAddress||backing.SlotGeneration!=runtime.SlotGeneration)
                throw new InvalidOperationException("mobile_growth_publication_lifetime");
            _mobilePracticeTargetValidator?.Invoke();
        }
        try
        {
            if(MobileTumoDemoEnabled)_store.CommitMobileTumoCastProposal(proposal,publish,Validate);
            else _store.CommitMobileGrowth(proposal,publish,Validate);
        }
        catch
        {
            if(_store.WholeTransitionUnpublished)EnterMobileGlobalRecovery();
            throw;
        }
    }

    private bool HandleMobileManualLevelUp(Peer peer,LegacyPacket packet)
    {
        try
        {
            MobileWorldCodec.DecodeManualLevelUpRequest(new(packet.Opcode,packet.Payload));
            if(!MobileManualLevelUpEnabled||!peer.ManualLevelUpAccepted||_ordinaryGrowth is null)
            {peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
            var caller=OrdinaryCaller(peer);
            if(caller is null||peer.MobileWorld?.PlayerConnection is not{} lease)
            {peer.Close(MobileCloseReason.ScopeExpired);return true;}
            string? denied=MobileManualGrowthAdmission(peer,caller,true);
            if(denied is not null){RejectMobileGrowth(peer,denied);return true;}
            var actor=_store.State.Gameplay.Actors[caller.CharacterId];
            var player=_store.State.AdventurePlayers[caller.CharacterId];
            if(actor.Level!=1){RejectMobileGrowth(peer,"ordinary_growth_level_cap");return true;}
            if(_mobileGrowthLease is not null)throw new InvalidOperationException("mobile_growth_reentry");
            _mobileGrowthLease=lease;
            OrdinaryGrowthResult result;
            try
            {
                // Original622 has no RPC sequence. NEW server-owned operation
                // identity binds the one allowed transition to current revisions.
                result=_ordinaryGrowth.Upgrade(caller,new OrdinaryGrowthRequest {
                    RequestId="mobile622."+peer.Id+"."+checked(++_mobileGrowthRequest),Generation=caller.Generation,
                    ExpectedActorRevision=actor.Revision,ExpectedPlayerRevision=player.Revision});
            }
            finally {_mobileGrowthLease=null;}
            MobileLastGrowthResult=result.Code;
            if(!result.Accepted)
            {
                if(_store.WholeTransitionUnpublished||_ordinaryGrowth.Faulted){EnterMobileGlobalRecovery();return true;}
                RejectMobileGrowth(peer,result.Code);return true;
            }
            if(!result.Saved||!AllBusinessSaved)throw new InvalidOperationException("mobile_growth_unpublished");
            PublishMobileGrowthState(peer,lease);
            PublishMobileRemoteLevel(peer,lease);
        }
        catch(ProtocolException){peer.Close(MobileCloseReason.ProtocolInvalid);}
        catch(Exception e) when(e is InvalidOperationException or InvalidDataException or OverflowException)
        {
            MobileLastGrowthResult=e.Message;
            if(_store.WholeTransitionUnpublished||_ordinaryGrowth?.Faulted==true)EnterMobileGlobalRecovery();
            else peer.Close(MobileCloseReason.ScopeExpired);
        }
        return true;
    }
    private void RejectMobileGrowth(Peer peer,string code)
    {
        MobileLastGrowthResult=code;
        // NEW explanatory text on the already recovered system-message channel.
        // This is not an invented622 ACK or a claim about original GS error text.
        string text=code=="ordinary_growth_experience_insufficient"?"经验不足，升级需要10点经验。":
            code=="ordinary_growth_level_cap"?"当前移动成长范围仅开放1级升至2级。":"当前角色状态不能升级。";
        if(!peer.IsClosing&&!_unpublishedRecoveryRequired)SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement(text));
    }
    private void PublishMobileGrowthState(Peer peer,MobilePlayerSenderLease lease)
    {
        if(!ReferenceEquals(ValidateMobilePlayerSender(lease),peer)||peer.MobileWorld is not{} scope)
            throw new InvalidOperationException("mobile_growth_publication_owner");
        var actor=_store.State.Gameplay.Actors[lease.Character];var player=_store.State.AdventurePlayers[lease.Character];
        if(actor.Level is <1 or >2||(HasMobileTaskFlow(peer)?!_mobileTaskFlowV2Catalog!.ExperienceDomain.Contains(player.Experience):player.Experience is <0 or >10))throw new InvalidOperationException("mobile_growth_publication_domain");
        SendMobile(peer,AttributeCodec.Encode(AttributeCodec.CreateMasked(84,scope.Hero,ObjectPropertyType.Hero,[new(4,checked((ulong)actor.Level))])));
        SendMobile(peer,AttributeCodec.Encode(AttributeCodec.CreateMasked(85,scope.Hero,ObjectPropertyType.Hero,[new(22,checked((ulong)player.Experience))])));
    }
    private void TickMobileManualGrowth()
    {
        if(!MobileManualLevelUpEnabled||_ordinaryGrowth is null||_mobileGrowthLease is not null)return;
        foreach(var peer in _peers.Values.ToArray())
        {
            if(peer.MobileWorld?.PlayerConnection is not{} lease||!peer.ManualLevelUpAccepted)continue;
            var caller=OrdinaryCaller(peer);
            if(caller is null||!_store.State.AdventurePlayers.TryGetValue(caller.CharacterId,out var p)||
                p.OrdinaryGrowth?.Receipts.LastOrDefault()?.Timer is not{Completed:false})continue;
            try
            {
                if(MobileManualGrowthAdmission(peer,caller,true) is not null)continue;
                _mobileGrowthLease=lease;
                var result=_ordinaryGrowth.Tick(caller);
                if(_store.WholeTransitionUnpublished||_ordinaryGrowth.Faulted){EnterMobileGlobalRecovery();return;}
                // The original one-shot callback changes its durable timer receipt,
                // not level/EXP; no fabricated attribute update is sent here.
                if(!result.Accepted&&result.Code!="ordinary_growth_timer_not_due")MobileLastGrowthResult=result.Code;
            }
            catch(InvalidOperationException e)
            {
                MobileLastGrowthResult=e.Message;
                if(_store.WholeTransitionUnpublished||_ordinaryGrowth.Faulted){EnterMobileGlobalRecovery();return;}
            }
            finally {_mobileGrowthLease=null;}
        }
    }

}
