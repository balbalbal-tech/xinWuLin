using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private sealed record MobileWuchangKnockbackOwner(Peer Peer,MobileSelection Scope,MobilePlayerSenderLease Lease,
        MobileOrdinaryMapEntry Target,object Creation,long CastSequence,string OperationId,long QueuedRevision,ulong QueueToken,MetricPoint Destination);
    private MobileWuchangKnockbackOwner? _mobileWuchangKnockbackOwner;

    private void StartMobileWuchangKnockback(Peer peer,MobileSelection scope,TumoCast cast,StoredMobileTumoCast receipt)
    {
        if(!MobileWuchangKnockbackEnabled||!MobileBladeRootCombatPolicy.WuchangKnockbackWorldEnabled(_store.State)||
            cast.Definition.SourceSkillId!=28||receipt.SourceSkillId!=28||receipt.WuchangKnockback is not{} operation||operation.Status!=MobileWuchangKnockbackStorePolicy.Armed)return;
        if(_mobileWuchangKnockbackOwner is not null)throw new InvalidOperationException("wuchang_knockback_owner_busy");
        var entry=cast.Target;
        if(!TumoOwner(peer,out var current)||!ReferenceEquals(current,scope)||scope.PlayerConnection is not{} lease||
            !ReferenceEquals(lease,cast.Lease)||!TumoHeldTargetCurrent(scope,cast,false)||entry.MapId!=8||entry.Subject.SourceNpcId!=28732||
            !ReferenceEquals(entry.CreationIdentity,cast.TargetCreation)||operation.TargetSessionEpoch!=_mobilePracticeWorldEpoch||operation.TargetCreation!=PracticeCreation(cast.TargetCreation))
        {RejectMobileWuchangKnockback(peer,scope,receipt.Sequence,"target-owner-stale");return;}
        var snap=entry.Creature.Capture();
        if(!snap.Live||snap.IsDead||snap.ResourceState.Hp<=0||snap.Revision!=operation.HitTargetRevision||
            new MetricPoint(snap.Position.X,snap.Position.Z)!=new MetricPoint(operation.HitTargetX,operation.HitTargetZ)||snap.Move.IsMoving)
        {RejectMobileWuchangKnockback(peer,scope,receipt.Sequence,"target-pose-changed");return;}
        MetricNavigation? nav=_mobilePortalNavigations is not null&&_mobilePortalNavigations.TryGetValue(8,out var portal)?portal:
            _mobileMetricNavigation?.Map.MobileMapId==8?_mobileMetricNavigation:null;
        if(nav is null||nav.Map.MobileMapId!=8){RejectMobileWuchangKnockback(peer,scope,receipt.Sequence,"map8-navigation-unavailable");return;}
        var proposalCast=new MobileWuchangKnockbackProposal.CommittedCast(receipt.OperationId,28,
            Hit(receipt,receipt.RootImpact!,1),Hit(receipt,receipt.FollowupImpact!,2));
        var pose=new MobileWuchangKnockbackProposal.TargetPose(8,28732,operation.TargetCreation,EpochNumber(operation.TargetSessionEpoch),snap.Revision,
            new(snap.Position.X,snap.Position.Z),snap.Move.IsMoving);
        var caster=new MobileWuchangKnockbackProposal.Point(operation.HitCasterX,operation.HitCasterZ);
        bool Contains(MobileWuchangKnockbackProposal.Point p)=>nav.Contains(new MetricPoint(p.X,p.Z));
        bool Segment(MobileWuchangKnockbackProposal.Point a,MobileWuchangKnockbackProposal.Point b)=>nav.ContainsSegment(new MetricPoint(a.X,a.Z),new MetricPoint(b.X,b.Z));
        if(!MobileWuchangKnockbackProposal.TryPlanFinal(proposalCast,pose,caster,Contains,Segment,out var plan)||plan is null)
        {RejectMobileWuchangKnockback(peer,scope,receipt.Sequence,"proposal-rejected");return;}
        // Metric movement publishes float coordinates. Persist the exact
        // representable endpoint the queue will commit, then revalidate its
        // nav membership and hit-to-destination segment before claiming it.
        var destination=new MetricPoint((float)plan.Destination.X,(float)plan.Destination.Z);
        var wireDestination=new MobileWuchangKnockbackProposal.Point(destination.X,destination.Z);
        if(!Contains(wireDestination)||!Segment(pose.Position,wireDestination))
        {RejectMobileWuchangKnockback(peer,scope,receipt.Sequence,"destination-wire-projection");return;}
        string navStatus=entry.Creature.InspectPracticeChasePlan(destination);
        if(navStatus!="ready")
        {RejectMobileWuchangKnockback(peer,scope,receipt.Sequence,"destination-"+navStatus);return;}
        var proof=entry.Creature.PrepareCombatHealth(cast.TargetCreation,snap.Revision);
        void ValidateClaim()
        {
            entry.Creature.ValidateCombatHealth(proof);var now=entry.Creature.Capture();
            if(!ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.PlayerConnection,lease)||!TumoHeldTargetCurrent(scope,cast,false)||
                now.Revision!=proof.Revision||now.Position!=snap.Position||now.Move.IsMoving||_mobileWuchangKnockbackOwner is not null||_unpublishedRecoveryRequired)
                throw new InvalidOperationException("wuchang_knockback_claim_stale");
        }
        CommitMobileWuchangKnockbackTransition(peer,scope,receipt.Sequence,MobileWuchangKnockbackStorePolicy.Claimed,"",destination,null,ValidateClaim);
        var queueBefore=entry.Creature.InspectPracticeChaseQueue();
        ulong queueToken=checked(queueBefore.LastToken+1);
        var owner=new MobileWuchangKnockbackOwner(peer,scope,lease,entry,cast.TargetCreation,receipt.Sequence,operation.OperationId,
            checked(proof.Revision+1),queueToken,destination);
        _mobileWuchangKnockbackOwner=owner;
        try
        {
            var after=entry.Creature.Capture();
            if(queueBefore.PendingCount!=0||queueBefore.RouteToken is not null||after.Revision!=proof.Revision||after.Position!=snap.Position||after.Move.IsMoving||entry.Creature.InspectPracticeChasePlan(destination)!="ready"||
                !entry.Creature.TryQueueRootEnemyChase(cast.TargetCreation,proof.Revision,destination))
            {
                CommitMobileWuchangKnockbackTransition(peer,scope,receipt.Sequence,MobileWuchangKnockbackStorePolicy.Rejected,"queue-admission-rejected",null,null);
                _mobileWuchangKnockbackOwner=null;return;
            }
            var queued=entry.Creature.InspectPracticeChaseQueue();
            if(queued.LastToken!=owner.QueueToken||queued.PendingCount!=1||queued.RouteToken is not null)
                throw new InvalidOperationException("wuchang_knockback_queue_token_mismatch");
            CommitMobileWuchangKnockbackTransition(peer,scope,receipt.Sequence,MobileWuchangKnockbackStorePolicy.Queued,"",null,owner.QueuedRevision);
            _mobileRootEnemyChaseRequired=true;
        }
        catch{EnterMobileGlobalRecovery();throw;}
    }

    private static MobileWuchangKnockbackProposal.CommittedHit Hit(StoredMobileTumoCast cast,StoredMobileBladeRootImpact impact,int ordinal)=>
        new(cast.OperationId,impact.Trace.SourceSkillId,ordinal,true,false,impact.Trace.Damage,impact.Trace.HpAfter);
    private static long EpochNumber(string epoch)=>long.Parse(epoch[..15],System.Globalization.NumberStyles.HexNumber,System.Globalization.CultureInfo.InvariantCulture);
    private void RejectMobileWuchangKnockback(Peer peer,MobileSelection scope,long sequence,string reason)=>
        CommitMobileWuchangKnockbackTransition(peer,scope,sequence,MobileWuchangKnockbackStorePolicy.Rejected,reason,null,null);

    private void CommitMobileWuchangKnockbackTransition(Peer peer,MobileSelection scope,long sequence,string status,string reason,
        MetricPoint? destination,long? queuedRevision,Action? validate=null)
    {
        OnlineState Stage(OnlineState next){MobileWuchangKnockbackStorePolicy.StageTransition(next,scope.Character,sequence,status,reason,Now,destination,queuedRevision);return next;}
        void Validate(){if(_disposed||!MobileBladeRootCombatPolicy.WuchangKnockbackWorldEnabled(_store.State))throw new InvalidOperationException("wuchang_knockback_transition_owner");validate?.Invoke();}
        if(TumoOwner(peer,out var owner)&&ReferenceEquals(owner,scope)){CommitTumo(peer,next=>{Stage(next);return true;},Validate);return;}
        var before=_store.State;var proposal=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(before,BusinessStore.Json),BusinessStore.Json)??throw new InvalidDataException("wuchang_knockback_clone");
        Stage(proposal);BusinessStore.Validate(proposal);Validate();var id=scope.Character;var player=before.AdventurePlayers[id];var actor=before.Gameplay.Actors[id];
        _store.CommitMobileTumoCastProposal(proposal,()=>{player.Revision=proposal.AdventurePlayers[id].Revision;actor.Revision=proposal.Gameplay.Actors[id].Revision;
            _store.State.MobileMetricRecords[id]=proposal.MobileMetricRecords[id];_store.State.MobileTumoCasts=proposal.MobileTumoCasts;},Validate);
    }

    // true means the displacement owner owns this tick, including its release tick.
    private bool CompleteMobileWuchangKnockback()
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("wuchang_knockback_gate");
        if(_mobileWuchangKnockbackOwner is not{} held)return false;
        if(!AllBusinessSaved||_unpublishedRecoveryRequired)return true;
        var creature=held.Target.Creature;var pose=creature.Capture();var q=creature.InspectPracticeChaseQueue();
        bool targetEnded=!ReferenceEquals(held.Target.CreationIdentity,held.Creation)||!ReferenceEquals(creature.CreationIdentity,held.Creation)||!creature.Live||pose.IsDead;
        bool ownerEnded=held.Peer.IsClosing||!TumoOwner(held.Peer,out var scope)||!ReferenceEquals(scope,held.Scope)||!ReferenceEquals(scope.PlayerConnection,held.Lease);
        if(targetEnded||ownerEnded)
        {
            try
            {
                if(pose.Move.IsMoving||q.PendingCount>0||q.CurrentToken is not null||q.RouteToken is not null)
                {var stop=creature.StopRootEnemyChase(held.Creation,pose.Revision);if(stop is not null)PublishMobileRootEnemyChaseWalk(stop);}
                pose=creature.Capture();q=creature.InspectPracticeChaseQueue();
                if(pose.Move.IsMoving||q.PendingCount>0||q.CurrentToken is not null||q.RouteToken is not null)return true;
                string reason=targetEnded?"target-ended":"owner-ended-after-queue";
                CommitMobileWuchangKnockbackTransition(held.Peer,held.Scope,held.CastSequence,MobileWuchangKnockbackStorePolicy.Abandoned,reason,null,null,
                    ()=>{if(!ReferenceEquals(_mobileWuchangKnockbackOwner,held))throw new InvalidOperationException("wuchang_knockback_abandon_owner_stale");});
                _mobileWuchangKnockbackOwner=null;return true;
            }
            catch{EnterMobileGlobalRecovery();throw;}
        }
        bool finishedQueue=q.PendingCount==0&&q.RouteToken is null&&q.CurrentToken==held.QueueToken&&q.CurrentTarget==held.Destination;
        if(pose.Move.IsMoving||!finishedQueue)return true;
        if(new MetricPoint(pose.Position.X,pose.Position.Z)!=held.Destination)
        {
            CommitMobileWuchangKnockbackTransition(held.Peer,held.Scope,held.CastSequence,MobileWuchangKnockbackStorePolicy.Rejected,"arrival-pose-mismatch",null,null);
            _mobileWuchangKnockbackOwner=null;return true;
        }
        try
        {
            CommitMobileWuchangKnockbackTransition(held.Peer,held.Scope,held.CastSequence,MobileWuchangKnockbackStorePolicy.Completed,"",null,null,()=>
            {var after=creature.Capture();var pending=creature.InspectPracticeChaseQueue();if(!ReferenceEquals(_mobileWuchangKnockbackOwner,held)||
                !ReferenceEquals(held.Target.CreationIdentity,held.Creation)||!ReferenceEquals(creature.CreationIdentity,held.Creation)||after.Move.IsMoving||after.IsDead||
                pending.PendingCount!=0||pending.CurrentToken!=held.QueueToken||pending.CurrentTarget!=held.Destination||pending.RouteToken is not null||new MetricPoint(after.Position.X,after.Position.Z)!=held.Destination)
                throw new InvalidOperationException("wuchang_knockback_completion_stale");});
            _mobileWuchangKnockbackOwner=null;return true;
        }
        catch{EnterMobileGlobalRecovery();throw;}
    }
}
