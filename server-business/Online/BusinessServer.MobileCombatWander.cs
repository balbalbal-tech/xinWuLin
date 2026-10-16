using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private bool MobileCombatWanderEnabled=>_mobileOptions?.EnableCombatWander==true;
    private object? _mobileWanderCreation;
    private long _mobileWanderStamp;
    // NEW independent per-host gate stream, not a claim to recover process libc rand.
    private uint _mobileWanderGate=0x28732001;
    // Original F628C6 arithmetic, with an explicitly NEW independent initial seed.
    private uint _mobileWanderOffset=0x28732002;
    private void TickMobileCombatWander()
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("wander_host_gate");
        if(!MobileCombatWanderEnabled||!AllBusinessSaved||_unpublishedRecoveryRequired||
            _mobileOrdinaryMaps?.Find(8,28732) is not {} entry)return;
        long frame=_mobileCore!.Frame;
        if(!ReferenceEquals(_mobileWanderCreation,entry.CreationIdentity))
        {_mobileWanderCreation=entry.CreationIdentity;_mobileWanderStamp=frame;return;}
        if(frame-_mobileWanderStamp<=36)return;
        _mobileWanderStamp=frame;
        var s=entry.Creature.Capture();
        if(!s.Live||s.IsDead||s.Move.IsMoving||!entry.Creature.PracticeWanderEnabled)return;
        if(!_peers.Values.Any(p=>p.CombatWanderAccepted&&p.MobileWorld is {Ready:true} scope&&
            scope.Instance==entry.Instance&&scope.OrdinaryEntries.Contains(entry)&&scope.Knows(28732,entry.CreationIdentity)))return;
        _mobileWanderGate=unchecked(_mobileWanderGate*1664525u+1013904223u);
        if((_mobileWanderGate&15)!=0)return;
        int Offset(){_mobileWanderOffset=unchecked(_mobileWanderOffset*0xF25u+0x7385u);return (int)(_mobileWanderOffset%512)-256;}
        var point=entry.Creature.InspectProjectedState().SourcePoint;var projection=point.Projection;
        int x=checked(point.ClassifiedNativeX+Offset()),y=checked(point.ClassifiedNativeY+Offset());
        var target=new MetricPoint(projection.MetricAnchor.X+(x-(double)projection.AnchorNativeX)*MetricProjection.MetricUnitsPerScriptX/32,
            projection.MetricAnchor.Z+(y-(double)projection.AnchorNativeY)*MetricProjection.MetricUnitsPerScriptY/32);
        var classified=projection.Classify(projection.World.Navigation,target);
        if(classified is null||classified.ClassifiedNativeX!=x||classified.ClassifiedNativeY!=y)return;
        entry.Creature.TryQueuePracticeWander(s.CreationIdentity,s.Revision,target);
    }
    private void PublishMobileCombatWanderWalk(New_CanonicalCreatureState.WalkNotice notice)
    {
        if(!Monitor.IsEntered(_gate)||!MobileCombatWanderEnabled||_mobileOrdinaryMaps?.Find(8,28732) is not {} entry||
            !ReferenceEquals(entry.Creature,notice.Owner)||!ReferenceEquals(entry.CreationIdentity,notice.CreationIdentity)||
            !notice.Owner.Live||notice.Instance!=entry.Instance||notice.Guid.Uid!=28732||notice.CommandKind is not (1 or 2))
            throw new InvalidOperationException("wander_publication_identity");
        var state=notice.Snapshot.State;
        if(state.Moving!=(notice.CommandKind==2))throw new InvalidOperationException("wander_publication_state");
        var w=new PacketWriter();w.Guid(notice.Guid);w.Vec3(New_CanonicalCreatureState.Wire(state.Position));
        w.Vec3(new(checked((float)state.Facing.X),0,checked((float)state.Facing.Z)));
        if(notice.CommandKind==2)
        {
            var move=New_CanonicalCreatureState.BuildMove(state);w.Vec3(move.FacePosition);w.Vec3(move.TargetPosition);
            w.F32(move.KeepDistance);w.U32(move.MovePathIndex);w.U32(checked((uint)move.Points.Count));foreach(var p in move.Points)w.Vec3(p);
        }
        var packet=new Packet((ushort)(notice.CommandKind==2?215:217),w.ToArray());
        foreach(var peer in _peers.Values)
        {
            if(!peer.CombatWanderAccepted||peer.MobileWorld is not {Ready:true,PlayerConnection:{} lease} scope||
                scope.Instance!=entry.Instance||!scope.OrdinaryEntries.Contains(entry)||!scope.Knows(28732,entry.CreationIdentity))continue;
            if(!TryValidateMobilePlayerSender(lease,out var actual)||!ReferenceEquals(actual,peer))continue;
            SendMobile(peer,packet);
        }
    }
    private bool MobileWanderReportedTarget(Peer peer,MobileOrdinaryMapEntry entry,int rootSkill,Vector3f reported)
    {
        var current=entry.Creature.Capture();
        // NEW report tolerance only. PracticeTarget still checks authoritative
        // caster/target distance using the original skill range. Wenshu dispatch
        // takes its aim from the actual target root, never this reported point.
        double tolerance=peer.CombatWanderAccepted&&entry.Creature.PracticeWanderEnabled&&entry.Subject.SourceNpcId==28732&&(rootSkill is 35 or 36 or 39 or 46)?1.0:0.01;
        return PracticeNear(reported,current.Position,tolerance);
    }
}
