using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private readonly Queue<string> _mobileChaseDecisions=[];
    private void TraceMobileCombatChase(string decision)
    {if(_mobileChaseDecisions.Count==16)_mobileChaseDecisions.Dequeue();_mobileChaseDecisions.Enqueue(decision);}
    internal string InspectMobileCombatChaseDecisions()
    {lock(_gate)return string.Join(" | ",_mobileChaseDecisions);}
    private bool MobileCombatChaseEnabled=>_mobileOptions?.EnableCombatChase==true;
    // NEW first-positive received-hit ownership, not original AI4 target search.
    private sealed class MobileChaseCapture(object npcRoot,object playerRoot,NewMobileRuntimeHandle runtime,long started)
    {
        internal readonly object NpcRoot=npcRoot,PlayerRoot=playerRoot;
        internal readonly NewMobileRuntimeHandle Runtime=runtime;
        internal readonly long Started=started;
        internal long NextPlanFrame;
        internal MetricPoint? PlannedTarget;
    }
    // Per actor, across every NPC: skipped/cancelled causes are consumed and are
    // never resurrected after another NPC has committed a later CastSequence.
    private readonly Dictionary<uint,long> _mobileRetaliationObservedThrough=[];
    private bool MobileCombatChaseOwns(MobileOrdinaryMapEntry entry)=>
        MobileCombatChaseEnabled&&_mobileChaseNpcOwners.TryGetValue(entry.Subject.SourceNpcId,out var owner)&&
        ReferenceEquals(owner.AttackerCreation,entry.CreationIdentity)&&_mobileRetaliations.TryGetValue(owner.Lease.Character,out var pending)&&ReferenceEquals(pending,owner);
    private void StopMobileCombatChase(MobileRetaliationContext context,bool capturing=false)
    {
        if(context.Chase is not {} chase||!MobileCombatChaseTarget(context.AttackerUid)||
            !capturing&&(!_mobileChaseNpcOwners.TryGetValue(context.AttackerUid,out var held)||!ReferenceEquals(held,context))||
            _mobileOrdinaryMaps?.Find(8,context.AttackerUid) is not {} entry||
            !ReferenceEquals(entry.CreationIdentity,context.AttackerCreation))return;
        var snap=entry.Creature.Capture();var actual=entry.Creature.InspectRuntime();
        if(!snap.Live||snap.IsDead||snap.ResourceState.Hp<=0||!actual.Live||actual.IsDead||
            !ReferenceEquals(actual.RootLifetime,chase.NpcRoot))return;
        if(entry.Creature.StopPracticeChase(snap.CreationIdentity,snap.Revision) is {} notice)
            PublishMobileCombatWanderWalk(notice);
        // Density uses independent per-UID clocks. Update only this exact
        // creation's stop stamp; retain its RNG streams and all other NPC clocks.
        if(!_mobileWanderClocks.TryGetValue(context.AttackerUid,out var clock))
            _mobileWanderClocks[context.AttackerUid]=clock=new(context.AttackerUid);
        clock.Creation=entry.CreationIdentity;clock.Stamp=_mobileCore!.Frame;
        clock.LastDecision="chase_stop";
    }
    private void CancelMobileRetaliation(uint id,MobileRetaliationContext context)
    {
        // Never remove a replacement context. The host gate owns all callers.
        if(!_mobileRetaliations.TryGetValue(id,out var current)||!ReferenceEquals(current,context))return;
        try{StopMobileCombatChase(context);}
        catch(Exception e) when(e is InvalidOperationException or InvalidDataException or OverflowException)
        {EnterMobileGlobalRecovery();throw;}
        finally{ReleaseMobileRetaliation(id,context);}
    }
    private bool TryCaptureMobileCombatChase(Peer peer,MobileOrdinaryMapEntry attacker,MobileRetaliationContext context)
    {
        uint uid=attacker.Subject.SourceNpcId;
        if(!MobileCombatChasePeerAccepted(peer,uid)||context.AttackerUid!=uid||attacker.Instance.MapId!=8||
            peer.MobileWorld is not {Ready:true,Runtime:{} runtime} scope||scope.Instance!=attacker.Instance||
            !ReferenceEquals(scope,context.Scope)||!ReferenceEquals(attacker.PlayerRegistry,scope.Registry)||
            !scope.OrdinaryEntries.Contains(attacker)||!scope.Knows(uid,attacker.CreationIdentity)||
            !attacker.Creature.PracticeWanderEnabled||_mobileChaseNpcOwners.ContainsKey(uid)||_mobileRetaliations.ContainsKey(context.Lease.Character)||
            !TryValidateMobilePlayerSender(context.Lease,out var sender)||!ReferenceEquals(sender,peer))
        {TraceMobileCombatChase("capture_scope_rejected");return false;}
        var npc=attacker.Creature.InspectRuntime();var player=scope.Registry.Inspect(runtime);
        if(!npc.Live||npc.IsDead||!npc.PoolResolvesSame||!npc.SameFifo||!npc.AttributeOwnerIsSelf||
            !player.Published||!player.RootPoolResolvesSame||!player.PlayerPoolResolvesSame||
            !player.AttributeOwnerIsSelf||!player.SameFifoConstruction||player.Hp<=0)
        {TraceMobileCombatChase($"capture_runtime_rejected npcLive={npc.Live} npcDead={npc.IsDead} npcPool={npc.PoolResolvesSame} npcFifo={npc.SameFifo} npcAttr={npc.AttributeOwnerIsSelf} playerPublished={player.Published} playerRoot={player.RootPoolResolvesSame} playerPool={player.PlayerPoolResolvesSame} playerAttr={player.AttributeOwnerIsSelf} playerFifo={player.SameFifoConstruction} playerHp={player.Hp}");return false;}
        var captured=context with {Chase=new(npc.RootLifetime,player.RootLifetime,runtime,_time.GetTimestamp())};
        try{StopMobileCombatChase(captured,capturing:true);} // stop the real idle-wander route before capture
        catch(Exception error) when(error is InvalidOperationException or InvalidDataException or OverflowException)
        {EnterMobileGlobalRecovery();throw;}
        _mobileRetaliations.Add(scope.Character,captured);_mobileChaseNpcOwners.Add(uid,captured);
        TraceMobileCombatChase($"captured npc={uid} actor={scope.Character} cast={context.CastSequence}");return true;
    }
    // false means still chasing or cancelled; true means an actual live stop has
    // committed and the existing whole-save 701 path may execute this tick.
    private bool AdvanceMobileCombatChase(uint id,MobileRetaliationContext context)
    {
        try
        {
            var chase=context.Chase!;
            double elapsed=_time.GetElapsedTime(chase.Started,_time.GetTimestamp()).TotalSeconds;
            if(!MobileCombatChaseEnabled||!double.IsFinite(elapsed)||elapsed<0||elapsed>=20||
                !_peers.TryGetValue(context.Lease.PeerId,out var peer)||!ReferenceEquals(peer,context.Lease.Peer)||peer.IsClosing||
                !MobileCombatChasePeerAccepted(peer,context.AttackerUid)||peer.MobileWorld is not {Ready:true,Runtime:{} runtime,PlayerConnection:{} lease} scope||
                !ReferenceEquals(scope,context.Scope)||!ReferenceEquals(lease,context.Lease)||!ReferenceEquals(runtime,chase.Runtime)||
                scope.Instance.MapId!=8||MobilePracticeAdmission(peer,false) is not null||
                !TryValidateMobilePlayerSender(lease,out var sender)||!ReferenceEquals(sender,peer)||
                !_mobileChaseNpcOwners.TryGetValue(context.AttackerUid,out var held)||!ReferenceEquals(held,context)||
                _mobileOrdinaryMaps?.Find(8,context.AttackerUid) is not {} entry||entry.Instance!=scope.Instance||
                !ReferenceEquals(entry.PlayerRegistry,scope.Registry)||!ReferenceEquals(entry.CreationIdentity,context.AttackerCreation)||
                entry.LoadedWorld is not {IsRetired:false}||!scope.OrdinaryEntries.Contains(entry)||!scope.Knows(context.AttackerUid,context.AttackerCreation))
            {TraceMobileCombatChase($"advance_scope_rejected elapsed={elapsed:R}");CancelMobileRetaliation(id,context);return false;}
            var npc=entry.Creature.InspectRuntime();var player=scope.Registry.Inspect(runtime);
            var snap=entry.Creature.Capture();var metric=scope.Registry.CaptureMetric(runtime);
            var ledger=_store.State.MobileMetricRecords[id].Retaliations;
            if(!npc.Live||npc.IsDead||!npc.PoolResolvesSame||!npc.SameFifo||!npc.AttributeOwnerIsSelf||
                !ReferenceEquals(npc.RootLifetime,chase.NpcRoot)||!ReferenceEquals(player.RootLifetime,chase.PlayerRoot)||
                !player.Published||!player.RootPoolResolvesSame||!player.PlayerPoolResolvesSame||!player.SameFifoConstruction||
                !snap.Live||snap.IsDead||snap.ResourceState.Hp<=0||metric.Resources.Hp<=0||
                ledger is {Count:>0}&&ledger[^1].CastSequence>=context.CastSequence)
            {TraceMobileCombatChase("advance_owner_or_ledger_rejected");CancelMobileRetaliation(id,context);return false;}
            if(PracticeNear(MetricWire(metric.State.Position),snap.Position,MobileNpc701PracticeSource.RangeMetres))
            {TraceMobileCombatChase("arrived_701_range");StopMobileCombatChase(context);return true;}
            long frame=_mobileCore!.Frame;
            // NEW bounded replanning at most every six accepted source frames.
            // Always use the actual target root's current same-map metric point.
            if(frame<chase.NextPlanFrame)return false;
            chase.NextPlanFrame=checked(frame+6);
            var target=metric.State.Position;
            var queue=entry.Creature.InspectPracticeChaseQueue();
            if(chase.PlannedTarget==target&&(snap.Move.IsMoving||queue.PendingCount>0))return false;
            StopMobileCombatChase(context);
            snap=entry.Creature.Capture();
            // NEW near-target endpoint policy: approach a reachable 2.5m ring,
            // never require entering the Player's point or crossing a source region.
            // The original planner, region checks and real FIFO still admit every route.
            var planOwner=entry.Creature.InspectRuntime();var planQueue=entry.Creature.InspectPracticeChaseQueue();
            TraceMobileCombatChase($"plan_owner action={planOwner.Action} queue={planOwner.QueueCount} pending={planQueue.PendingCount} moving={snap.Move.IsMoving}");
            TraceMobileCombatChase("player_point_plan:"+entry.Creature.InspectPracticeChasePlan(target));
            double angle=Math.Atan2(snap.Position.Z-target.Z,snap.Position.X-target.X);
            double radius=MobileNpc701PracticeSource.RangeMetres-0.5;
            bool queued=false;string reason="no_admissible_near_target_route";
            for(int sample=0;sample<16;sample++)
            {
                double theta=angle+sample*Math.PI/8;
                var endpoint=new MetricPoint(target.X+radius*Math.Cos(theta),target.Z+radius*Math.Sin(theta));
                reason=entry.Creature.InspectPracticeChasePlan(endpoint);
                if(reason!="ready")continue;
                queued=entry.Creature.TryQueuePracticeWander(snap.CreationIdentity,snap.Revision,endpoint);
                if(queued)TraceMobileCombatChase($"actual_near_route_queued endpoint=({endpoint.X:R},{endpoint.Z:R})");
                else reason="real_queue_rejected_after_readonly_plan";
                break;
            }
            if(!queued)
            {TraceMobileCombatChase("near_plan_rejected:"+reason);CancelMobileRetaliation(id,context);return false;}
            chase.PlannedTarget=target;return false;
        }
        catch(Exception error) when(error is InvalidOperationException or InvalidDataException or OverflowException)
        {
            TraceMobileCombatChase("advance_exception:"+error.Message);
            CancelMobileRetaliation(id,context);
            if(_peers.TryGetValue(context.Lease.PeerId,out var peer)&&!peer.IsClosing)
                SendMobile(peer,Jianxia2.MobileWorldProtocol.MobileWorldCodec.EncodeSystemAnnouncement("练习追近已取消："+error.Message));
            return false;
        }
    }
    internal (OrdinaryNpcInspection Runtime,NewMobileMetricQueueInspection Queue) InspectMobileCombatChaseMotion(uint uid=28732)
    {
        lock(_gate)
        {
            var entry=_mobileOrdinaryMaps?.Find(8,uid)??throw new InvalidOperationException("chase_owner_missing");
            return (entry.Creature.InspectRuntime(),entry.Creature.InspectPracticeChaseQueue());
        }
    }
    internal (int Pending,uint Character,long CastSequence,object? NpcRoot,object? PlayerRoot) InspectMobileCombatChase(uint uid=28732)
    {
        lock(_gate)
        {
            var held=_mobileRetaliations.Where(x=>x.Value.Chase is not null&&x.Value.AttackerUid==uid).ToArray();
            if(held.Length==0)return (0,0,0,null,null);
            var p=held.Single();return (held.Length,p.Key,p.Value.CastSequence,p.Value.Chase!.NpcRoot,p.Value.Chase.PlayerRoot);
        }
    }
}
