using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private bool MobileCombatWanderEnabled=>_mobileOptions?.EnableCombatWander==true;
    private bool MobileCombatDensityWanderEnabled=>MobileCombatWanderEnabled&&MobileCombatDensityEnabled&&_mobileOptions?.EnableCombatDensityWander==true;
    private bool MobileCombatFieldWanderEnabled=>MobileCombatDensityWanderEnabled&&MobileCombatFieldEnabled&&_mobileOptions?.EnableCombatFieldWander==true;
    // The selected source definitions, not an ID range or all Field entries, own eligibility.
    private bool MobileCombatWanderTarget(uint uid)=>MobileCombatWanderEnabled&&
        MobileOrdinaryDefinitions.ForMap(8,true,true,true,MobileCombatDensityWanderEnabled,MobileCombatFieldWanderEnabled)
            .Any(d=>d.SpawnId==uid&&d.PrototypeId==1183&&d.ModelId==4058);
    private bool MobileCombatWanderAccepted(Peer peer,uint uid)=>peer.CombatWanderAccepted&&MobileCombatWanderTarget(uid)&&
        (uid==28732||peer.CombatDensityAccepted&&peer.CombatDensityWanderAccepted&&
            (uid is 28733 or 28734||peer.CombatFieldAccepted&&peer.CombatFieldWanderAccepted));
    private sealed class MobileWanderClock(uint uid)
    {
        internal object? Creation;
        internal long Stamp;
        // Read-only diagnostics for real scheduler decisions, never a test override.
        internal long LastAttemptFrame;
        internal string LastDecision="new";
        internal string LastAttempt="none";
        // NEW independent per-target streams. Existing three-target seeds are preserved.
        // Every root retains private occupancy; this policy does not add mutual avoidance.
        internal uint Gate=unchecked(0x28732001u+(uid-28732u)*0x9e3779b9u);
        internal uint Offset=unchecked(0x28732002u+(uid-28732u)*0x9e3779b9u);
    }
    private readonly Dictionary<uint,MobileWanderClock> _mobileWanderClocks=[];
    private void TickMobileCombatWander()
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("wander_host_gate");
        if(!MobileCombatWanderEnabled||!AllBusinessSaved||_unpublishedRecoveryRequired||_mobileOrdinaryMaps is null)return;
        long frame=_mobileCore!.Frame;
        foreach(var entry in _mobileOrdinaryMaps.ForMap(8).Where(e=>MobileCombatWanderTarget(e.Subject.SourceNpcId)))
        {
            uint uid=entry.Subject.SourceNpcId;
            if(!_mobileWanderClocks.TryGetValue(uid,out var clock))_mobileWanderClocks[uid]=clock=new(uid);
            if(!ReferenceEquals(clock.Creation,entry.CreationIdentity))
            {clock.Creation=entry.CreationIdentity;clock.Stamp=frame;clock.LastDecision="creation_changed";continue;}
            if(frame-clock.Stamp<=36)continue;
            clock.Stamp=frame;
            var s=entry.Creature.Capture();
            if(MobileCombatChaseOwns(entry)){clock.LastDecision="chase_owned";continue;}
            if(!s.Live||s.IsDead||s.Move.IsMoving||!entry.Creature.PracticeWanderEnabled){clock.LastDecision="source_not_idle";continue;}
            if(!_peers.Values.Any(p=>MobileCombatWanderAccepted(p,uid)&&p.MobileWorld is {Ready:true} scope&&
                scope.Instance==entry.Instance&&scope.OrdinaryEntries.Contains(entry)&&scope.Knows(uid,entry.CreationIdentity))){clock.LastDecision="no_known_observer";continue;}
            clock.Gate=unchecked(clock.Gate*1664525u+1013904223u);
            if((clock.Gate&15)!=0){clock.LastDecision="gate_closed";continue;}
            clock.LastAttemptFrame=frame;
            int Offset(){clock.Offset=unchecked(clock.Offset*0xF25u+0x7385u);return (int)(clock.Offset%512)-256;}
            var point=entry.Creature.InspectProjectedState().SourcePoint;var projection=point.Projection;
            int x=checked(point.ClassifiedNativeX+Offset()),y=checked(point.ClassifiedNativeY+Offset());
            var target=new MetricPoint(projection.MetricAnchor.X+(x-(double)projection.AnchorNativeX)*MetricProjection.MetricUnitsPerScriptX/32,
                projection.MetricAnchor.Z+(y-(double)projection.AnchorNativeY)*MetricProjection.MetricUnitsPerScriptY/32);
            var classified=projection.Classify(projection.World.Navigation,target);
            if(classified is null||classified.ClassifiedNativeX!=x||classified.ClassifiedNativeY!=y){clock.LastDecision=clock.LastAttempt="native_projection_rejected";continue;}
            clock.LastDecision=clock.LastAttempt=entry.Creature.TryQueuePracticeWander(s.CreationIdentity,s.Revision,target)?"queued":"queue_rejected";
        }
    }
    private void PublishMobileCombatWanderWalk(New_CanonicalCreatureState.WalkNotice notice)
    {
        uint uid=notice.Guid.Uid;
        if(!Monitor.IsEntered(_gate)||!MobileCombatWanderTarget(uid)||_mobileOrdinaryMaps?.Find(8,uid) is not {} entry||
            !entry.Creature.PracticeWanderEnabled||!ReferenceEquals(entry.Creature,notice.Owner)||!ReferenceEquals(entry.CreationIdentity,notice.CreationIdentity)||
            !notice.Owner.Live||notice.Instance!=entry.Instance||notice.Guid!=ObjGuid.Create(uid,10)||notice.CommandKind is not (1 or 2))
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
            if(!MobileCombatWanderAccepted(peer,uid)||peer.MobileWorld is not {Ready:true,PlayerConnection:{} lease} scope||
                scope.Instance!=entry.Instance||!scope.OrdinaryEntries.Contains(entry)||!scope.Knows(uid,entry.CreationIdentity))continue;
            if(!TryValidateMobilePlayerSender(lease,out var actual)||!ReferenceEquals(actual,peer))continue;
            SendSourceSingleWander(peer,packet,notice,entry);
        }
    }
    private bool MobileWanderReportedTarget(Peer peer,MobileOrdinaryMapEntry entry,int rootSkill,Vector3f reported)
    {
        var current=entry.Creature.Capture();
        // NEW report tolerance only. Actual root/caster source range stays unchanged.
        // Wenshu uses current sourcepoint at each stage, never this reported point.
        double tolerance=MobileCombatWanderAccepted(peer,entry.Subject.SourceNpcId)&&entry.Creature.PracticeWanderEnabled&&(rootSkill is 1 or 35 or 36 or 38 or 39 or 41 or 46)?1.0:0.01;
        return PracticeNear(reported,current.Position,tolerance);
    }
}
