using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // Once a source route has changed position/facing, a legacy static scope
    // cannot be admitted by merely waiting until all new peers have left.
    private bool _mobileRootEnemyChaseRequired;
    private void RetireRootEnemyEngagement(RootEnemyEngagement held)
    {
        try{StopRootEnemyChase(held,false);}
        catch{_mobileRootEnemyEngagement=null;EnterMobileGlobalRecovery();throw;}
        if(ReferenceEquals(_mobileRootEnemyEngagement,held))
        {
            _mobileRootEnemyEngagement=null;
            BeginRootEnemyReturnHome(held);
        }
    }
    private void StopRootEnemyChase(RootEnemyEngagement held,bool requireCommand)
    {
        var creature=held.Npc.Creature;
        if(!creature.RootEnemyChaseEnabled||!creature.Live||!ReferenceEquals(creature.CreationIdentity,held.NpcCreation))return;
        var current=creature.Capture();
        // The health transaction already stopped/retired a lethal NPC's FIFO.
        if(current.IsDead)return;
        var stop=creature.StopRootEnemyChase(held.NpcCreation,current.Revision,requireCommand);
        if(stop is null)return;
        held.StopCoreFrame=_mobileCore!.Frame;held.StopCommandSequence=stop.Snapshot.State.LastCommandSequence;
        held.StoppedPlan=held.ChasePlans;
        PublishMobileRootEnemyChaseWalk(stop);
    }
    private void AdvanceRootEnemyChase(RootEnemyEngagement held,MetricPoint target)
    {
        try
        {
            if(!held.Peer.BladeRootEnemyChaseAccepted||!held.Npc.Creature.RootEnemyChaseEnabled){RetireRootEnemyEngagement(held);return;}
            if(IsRootEnemyFettered(held.Npc)){StopRootEnemyChase(held,held.ChasePlans>held.StoppedPlan);return;}
            long frame=_mobileCore!.Frame;
            if(frame<held.NextPlanCoreFrame)return;
            var creature=held.Npc.Creature;var current=creature.Capture();var queue=creature.InspectPracticeChaseQueue();
            if(held.PlannedTarget==target&&(current.Move.IsMoving||queue.PendingCount>0))return;
            if(held.ChasePlans>=MobileBladeEnemyChaseContract.MaximumPlans){RetireRootEnemyEngagement(held);return;}
            StopRootEnemyChase(held,false);current=creature.Capture();
            double angle=Math.Atan2(current.Position.Z-target.Z,current.Position.X-target.X);
            for(int sample=0;sample<16;sample++)
            {
                double theta=angle+sample*Math.PI/8;
                var endpoint=new MetricPoint(target.X+MobileBladeEnemyChaseContract.ApproachMetres*Math.Cos(theta),target.Z+MobileBladeEnemyChaseContract.ApproachMetres*Math.Sin(theta));
                if(creature.InspectPracticeChasePlan(endpoint)!="ready")continue;
                if(!creature.TryQueueRootEnemyChase(held.NpcCreation,current.Revision,endpoint))continue;
                held.ChasePlans++;held.LastPlanCoreFrame=frame;held.NextPlanCoreFrame=checked(frame+MobileBladeEnemyChaseContract.ReplanCoreFrames);
                held.PlannedTarget=target;_mobileRootEnemyChaseRequired=true;return;
            }
            RetireRootEnemyEngagement(held);
        }
        catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException)
        {
            RetireRootEnemyEngagement(held);
            if(!held.Peer.IsClosing)SendMobile(held.Peer,MobileWorldCodec.EncodeSystemAnnouncement("测试追击已取消："+error.Message));
        }
    }
    private MobileRootEnemyChaseEvidence? CaptureRootEnemyChase(RootEnemyEngagement held,MetricPoint target)
    {
        if(held.ChasePlans==0)return null;
        var current=held.Npc.Creature.Capture();var queue=held.Npc.Creature.InspectPracticeChaseQueue();
        var point=held.Npc.Creature.InspectProjectedState().SourcePoint.Metric;
        if(current.Move.IsMoving||queue.PendingCount!=0||queue.CurrentToken is not null||queue.RouteToken is not null||held.StoppedPlan!=held.ChasePlans||held.StopCommandSequence==0||
            (!PracticeNear(current.Position,MetricWire(target),MobileBladeEnemyChaseContract.RangeMetres)||MetricPoint.Distance(point,target)>MobileBladeEnemyChaseContract.RangeMetres))throw new InvalidOperationException("root_enemy_chase_stop_proof");
        return new(MobileBladeEnemyChaseContract.PolicyId,MobileBladeEnemyChaseContract.PolicyVersion,held.ChasePlans,held.LastPlanCoreFrame,held.StopCoreFrame,held.StopCommandSequence,
            MobileMetricStorePolicy.Bits(point.X),MobileMetricStorePolicy.Bits(point.Z),MobileMetricStorePolicy.Bits(target.X),MobileMetricStorePolicy.Bits(target.Z),
            BladeObserverCreation(held.Scope),TumoSessionFor(held.Peer).Token);
    }
    private void PublishMobileRootEnemyChaseWalk(New_CanonicalCreatureState.WalkNotice notice)
    {
        if(!Monitor.IsEntered(_gate)||!MobileBladeRootCombatEnabled||notice.Guid!=ObjGuid.Create(28732,10)||
            _mobileOrdinaryMaps?.Find(8,28732) is not{} entry||!entry.Creature.RootEnemyChaseEnabled||!ReferenceEquals(entry.Creature,notice.Owner)||
            !ReferenceEquals(entry.CreationIdentity,notice.CreationIdentity)||!notice.Owner.Live||notice.Instance!=entry.Instance||notice.CommandKind is not(1 or 2))
            throw new InvalidOperationException("root_enemy_chase_publication_identity");
        var state=notice.Snapshot.State;
        if(state.Moving!=(notice.CommandKind==2))throw new InvalidOperationException("root_enemy_chase_publication_state");
        var w=new PacketWriter();w.Guid(notice.Guid);w.Vec3(New_CanonicalCreatureState.Wire(state.Position));w.Vec3(new(checked((float)state.Facing.X),0,checked((float)state.Facing.Z)));
        if(notice.CommandKind==2)
        {
            var move=New_CanonicalCreatureState.BuildMove(state);w.Vec3(move.FacePosition);w.Vec3(move.TargetPosition);w.F32(move.KeepDistance);
            w.U32(move.MovePathIndex);w.U32(checked((uint)move.Points.Count));foreach(var point in move.Points)w.Vec3(point);
        }
        var packet=new Packet((ushort)(notice.CommandKind==2?215:217),w.ToArray());
        // Shutdown already stopped the authoritative FIFO. Keep all notice/packet
        // shape checks above, but never validate or publish through retired senders.
        if(_disposed)return;
        foreach(var peer in _peers.Values)
        {
            if(!peer.BladeRootEnemyChaseAccepted||peer.MobileWorld is not{Ready:true,PlayerConnection:{} lease} scope||scope.Instance!=entry.Instance||
                !scope.OrdinaryEntries.Contains(entry)||!scope.Knows(28732,entry.CreationIdentity)||!TryValidateMobilePlayerSender(lease,out var actual)||!ReferenceEquals(actual,peer))continue;
            // Existing writer/ticket/visibility barriers. No recovered companion
            // dispatch is claimed for a NEW scheduler-issued stop or natural arrival.
            SendMobile(peer,packet);
        }
    }
}
