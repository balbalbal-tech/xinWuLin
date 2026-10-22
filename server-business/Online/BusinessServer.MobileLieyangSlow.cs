using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private sealed record LieyangSlowActivator(Peer Peer,MobileSelection Scope,MobilePlayerSenderLease Lease,MobileOrdinaryMapEntry Npc,object Creation);
    private LieyangSlowActivator? _lieyangSlowActivator;
    private MobileOrdinaryMapEntry? _lieyangSlowBoundEntry;
    private bool PrepareOrdinaryLieyangSlow(Peer peer,MobileSelection scope,MobileBladeActionDefinition definition,MobileOrdinaryMapEntry target)
    {
        if(MobileAggregatedQiRecoveryContract.ExecutionFamilyId(definition.DefinitionId)!=MobileAggregatedQiRecoveryContract.LieyangDefinitionId)return false;
        if(target.Subject.SourceNpcId!=28732)return false;
        if(!peer.BladeRootEnemyChaseAccepted||!target.Creature.RootEnemyChaseEnabled||!BladeRootPeerAccepted(peer)||
            !ReferenceEquals(peer.MobileWorld,scope))throw new InvalidOperationException("lieyang_slow_chase_required_before_cost");
        var snap=target.Creature.Capture();
        target.Creature.EnsureOrdinaryLieyangSlow(target.CreationIdentity,snap.Revision,PracticeCreation(target.CreationIdentity),_mobilePracticeWorldEpoch);
        _lieyangSlowBoundEntry=target;PublishOrdinaryLieyangSlow(target);return true;
    }
    private New_CanonicalCreatureState.LieyangSlowHealthLease? StageOrdinaryLieyangSlow(OnlineState next,uint id,MobileOrdinaryMapEntry entry,
        New_CanonicalCreatureState.CombatHealthLease hp,StoredMobileBladeRootImpact impact,int ordinal)
    {
        var c=next.MobileTumoCasts![id].Casts.Last();
        if(!MobileLieyangSlowStorePolicy.Eligible(c,impact,ordinal))return null;
        var target=entry.Creature.EnsureOrdinaryLieyangSlow(hp.CreationIdentity,hp.Revision,impact.TargetCreation,impact.TargetSessionEpoch);
        var p=next.AdventurePlayers[id];
        var parent=MobileLieyangSlowStorePolicy.Parent(id,p.CharacterGeneration,c,impact,p.Revision-1,target);
        var prepared=entry.Creature.PrepareLieyangSlowHealth(hp,parent);
        MobileLieyangSlowStorePolicy.StageImpact(next,id,impact,prepared);return prepared;
    }
    private void CompleteOrdinaryLieyangSlow(Peer peer,MobileSelection scope,TumoCast cast,New_CanonicalCreatureState.LieyangSlowHealthLease? prepared)
    {
        if(prepared is null)return;
        cast.Target.Creature.CommitLieyangSlowHealth(prepared);
        if(prepared.Runtime.Proposal.Disposition==MobileLieyangSlowDisposition.Started)
            _lieyangSlowActivator=new(peer,scope,cast.Lease,cast.Target,cast.TargetCreation);
        PublishOrdinaryLieyangSlow(cast.Target);
    }
    private void RetireOrdinaryLieyangSlow(Peer peer)
    {
        if(_lieyangSlowActivator is not{} held||!ReferenceEquals(held.Peer,peer))return;
        _lieyangSlowActivator=null;
        if(held.Npc.Creature.Live&&ReferenceEquals(held.Npc.CreationIdentity,held.Creation))
        {held.Npc.Creature.RetireLieyangSlow(MobileLieyangSlowRetirement.ActivatorScopeExit);PublishOrdinaryLieyangSlow(held.Npc);}
    }
    private void TickOrdinaryLieyangSlow()
    {
        if(!MobileBladeRootCombatEnabled||!AllBusinessSaved||_unpublishedRecoveryRequired)return;
        if(_lieyangSlowBoundEntry is not{} entry)return;
        if(!ReferenceEquals(_mobileOrdinaryMaps?.Find(8,28732),entry)||!entry.Creature.Live)
        {_lieyangSlowActivator=null;_lieyangSlowBoundEntry=null;return;}
        if(_lieyangSlowActivator is{} a)
        {
            if(!ReferenceEquals(a.Npc,entry)||!ReferenceEquals(a.Creation,entry.CreationIdentity))_lieyangSlowActivator=null;
            else if(a.Peer.IsClosing||!TumoOwner(a.Peer,out var scope)||!ReferenceEquals(scope,a.Scope)||
                !ReferenceEquals(scope.PlayerConnection,a.Lease)||MobilePlayerIsDead(a.Peer)||
                !scope.OrdinaryEntries.Contains(entry)||!scope.Knows(28732,a.Creation))RetireOrdinaryLieyangSlow(a.Peer);
        }
        PublishOrdinaryLieyangSlow(entry);
    }
    // Internal single-use producer proof. No inbound flag or general84 allowance.
    private sealed class LieyangSlowWireProof(BusinessServer server,Peer peer,MobileSelection scope,MobilePlayerSenderLease lease,
        MobileOrdinaryMapEntry entry,New_CanonicalCreatureState.LieyangSlowChange change,byte[] bytes)
    {
        private bool used;
        internal void Validate(Peer actual,byte[] frame)
        {
            if(used||!Monitor.IsEntered(server._gate)||!ReferenceEquals(actual,peer)||!ReferenceEquals(frame,bytes)||
                !server.AllBusinessSaved||server._unpublishedRecoveryRequired||!peer.BladeRootEnemyChaseAccepted||!server.BladeRootPeerAccepted(peer)||
                !ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.PlayerConnection,lease)||scope.Instance!=entry.Instance||
                !scope.OrdinaryEntries.Contains(entry)||!scope.Knows(28732,entry.CreationIdentity)||
                !server.TryValidateMobilePlayerSender(lease,out var owner)||!ReferenceEquals(owner,peer)||
                !ReferenceEquals(server._mobileOrdinaryMaps?.Find(8,28732),entry)||!ReferenceEquals(entry.Creature,change.Owner)||
                !ReferenceEquals(entry.CreationIdentity,change.Creation)||change.Target.Uid!=28732||change.Target.Creation!=server.PracticeCreation(entry.CreationIdentity)||
                change.Target.Session!=server._mobilePracticeWorldEpoch||change.Speed is not(3.4f or 4f))throw new InvalidOperationException("lieyang_slow_wire_producer");
            entry.Creature.ValidateLieyangSlowEnqueue(change);
            var packet=AttributeCodec.Encode(AttributeCodec.CreateMasked(84,ObjGuid.Create(28732,10),ObjectPropertyType.Creature,
                [new(9,unchecked((uint)BitConverter.SingleToInt32Bits(change.Speed)))]));
            if(!frame.AsSpan().SequenceEqual(FrameCodec.Encode(packet.Opcode,packet.Payload)))throw new InvalidOperationException("lieyang_slow_wire_exact_slot9");
            used=true;
        }
    }
    private void PublishOrdinaryLieyangSlow(MobileOrdinaryMapEntry entry)
    {
        if(!Monitor.IsEntered(_gate)||!AllBusinessSaved||_unpublishedRecoveryRequired)return;
        for(int i=0;i<2;i++)
        {
            var change=entry.Creature.PeekLieyangSlowChange();if(change is null)return;
            if(!ReferenceEquals(_mobileOrdinaryMaps?.Find(8,28732),entry)||!entry.Creature.Live||!ReferenceEquals(entry.CreationIdentity,change.Creation))return;
            entry.Creature.ValidateLieyangSlowChange(change);
            var packet=AttributeCodec.Encode(AttributeCodec.CreateMasked(84,ObjGuid.Create(28732,10),ObjectPropertyType.Creature,
                [new(9,unchecked((uint)BitConverter.SingleToInt32Bits(change.Speed)))]));
            foreach(var peer in _peers.Values)
            {
                if(peer.IsClosing||!peer.BladeRootEnemyChaseAccepted||!BladeRootPeerAccepted(peer)||peer.MobileWorld is not{Ready:true,PlayerConnection:{} lease} scope||
                    scope.Instance!=entry.Instance||!scope.OrdinaryEntries.Contains(entry)||!scope.Knows(28732,entry.CreationIdentity)||
                    !TryValidateMobilePlayerSender(lease,out var actual)||!ReferenceEquals(actual,peer))continue;
                byte[] frame=FrameCodec.Encode(packet.Opcode,packet.Payload);
                if(!peer.Enqueue(frame,lieyangSlow:new(this,peer,scope,lease,entry,change,frame)))
                {EnterMobileGlobalRecovery();throw new InvalidOperationException("lieyang_slow_publication_queue_failed");}
            }
            entry.Creature.CompleteLieyangSlowChange(change);
        }
    }
}
