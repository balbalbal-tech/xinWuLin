using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // NEW actual-creation mirror. Preserve first-observed insertion order across
    // snapshots; rebuilt creations append. This is not native region registration.
    private readonly List<MobileOrdinaryMapEntry> _mobileWenshuMembers=[];
    private New_MobileWorldRegionOwner? _mobileWenshuMirrorWorld;
    private sealed record WenshuObserved(MobileOrdinaryMapEntry Entry,object Root,object Creation,
        long Revision,int Hp,bool Dead,int Action,int NativeX,int NativeY);
    private sealed class MobileWenshuWorldProof
    {
        internal readonly object Scope;
        internal readonly MobilePlayerSenderLease Lease;
        internal readonly NewMobileRuntimeRegistry.SourcePointReader CasterReader;
        internal readonly NewMobileCurrentSourcePoint Caster;
        internal readonly New_MobileWorldRegionOwner World;
        internal readonly IReadOnlyList<WenshuObserved> Observed;
        internal readonly IReadOnlyDictionary<uint,New_CanonicalCreatureState.CombatHealthLease> Health;
        internal IReadOnlyList<MobileWenshuCell> Cells {get;}
        internal int OriginNativeX {get;}
        internal int OriginNativeY {get;}
        internal int StageOrdinal {get;}
        internal int RootSkill {get;}
        internal MobileWenshuWorldProof(object scope,MobilePlayerSenderLease lease,
            NewMobileRuntimeRegistry.SourcePointReader reader,NewMobileCurrentSourcePoint caster,
            New_MobileWorldRegionOwner world,IReadOnlyList<WenshuObserved> observed,
            IReadOnlyDictionary<uint,New_CanonicalCreatureState.CombatHealthLease> health,
            IReadOnlyList<MobileWenshuCell> cells,int x,int y,int stage,int rootSkill)
        {Scope=scope;Lease=lease;CasterReader=reader;Caster=caster;World=world;Observed=observed;Health=health;Cells=cells;OriginNativeX=x;OriginNativeY=y;StageOrdinal=stage;RootSkill=rootSkill;}
    }

    // Call at actual stage dispatch. ReferenceFrame1 selected-target origin is
    // projected from its current root; request.TargetPosition never supplies it.
    private MobileWenshuWorldProof PrepareMobileWenshuWorld(Peer peer,uint aimUid,int stageOrdinal,int rootSkill=39)
    {
        var target=PracticeTarget(peer,3,aimUid);
        var point=target.Creature.InspectProjectedState().SourcePoint;
        return PrepareMobileWenshuWorldAt(peer,point.ClassifiedNativeX,point.ClassifiedNativeY,stageOrdinal,rootSkill);
    }

    // Later visits use the immutable origin already retained by the real cast
    // ledger. No wire packet can invoke this overload or inject a world proof.
    private MobileWenshuWorldProof PrepareMobileWenshuWorldAt(Peer peer,int nativeX,int nativeY,int stageOrdinal,int rootSkill=39)
    {
        if(!System.Threading.Monitor.IsEntered(_gate))throw new InvalidOperationException("wenshu_host_gate_required");
        if(!MobileMissileCapability(peer,rootSkill))throw new InvalidOperationException("mobile_missile_capability");
        if(MobilePracticeAdmission(peer,true) is {} denial)throw new InvalidOperationException(denial);
        if(peer.MobileWorld is not {Ready:true,PlayerConnection:{} lease} scope||scope.Instance.MapId!=8)
            throw new InvalidOperationException("wenshu_actual_field_scope_required");
        if(!ReferenceEquals(ValidateMobilePlayerSender(lease),peer))throw new InvalidOperationException("wenshu_caster_lease");
        var entries=(_mobileOrdinaryMaps??throw new InvalidOperationException("wenshu_world_missing")).ForMap(8)
            .Where(e=>MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,e.Subject.SourceNpcId,true,true)).ToArray();
        if(entries.Length is not (1 or 3 or 29)||entries.Select(e=>e.Subject.SourceNpcId).Distinct().Count()!=entries.Length)
            throw new NotSupportedException("wenshu_actual_practice_owner_required");
        var world=entries[0].LoadedWorld??throw new InvalidOperationException("wenshu_typed_world_required");
        if(world.IsRetired||entries.Any(e=>!ReferenceEquals(e.LoadedWorld,world)||!ReferenceEquals(e.PlayerRegistry,scope.Registry)||e.Instance!=scope.Instance))
            throw new InvalidOperationException("wenshu_mixed_world_owner");
        if(!ReferenceEquals(world,_mobileWenshuMirrorWorld))
        {_mobileWenshuMembers.Clear();_mobileWenshuMirrorWorld=world;}
        _mobileWenshuMembers.RemoveAll(e=>!entries.Contains(e));
        foreach(var entry in entries)if(!_mobileWenshuMembers.Contains(entry))_mobileWenshuMembers.Add(entry);
        var reader=scope.Registry.CreateSourcePointReader(scope.Runtime!,world);var caster=reader.Capture();
        if(caster.Metric.Resources.Hp<=0||caster.Metric.State.Moving||world.LocateNativePoint(nativeX,nativeY) is null)
            throw new InvalidOperationException("wenshu_caster_or_origin_unavailable");
        var projection=caster.ComputedPoint.Projection;
        var originMetric=new MetricPoint(projection.MetricAnchor.X+(nativeX-(double)projection.AnchorNativeX)/32*MetricProjection.MetricUnitsPerScriptX,
            projection.MetricAnchor.Z+(nativeY-(double)projection.AnchorNativeY)/32*MetricProjection.MetricUnitsPerScriptY);
        if(!world.Navigation.Contains(originMetric))throw new NotSupportedException("wenshu_new_navigation_origin_blocked");
        var observed=new List<WenshuObserved>();
        var proofs=new Dictionary<uint,New_CanonicalCreatureState.CombatHealthLease>();
        var stamps=new Dictionary<uint,MobilePracticeTargetStamp>();
        foreach(var entry in _mobileWenshuMembers)
        {
            var snap=entry.Creature.Capture();var spatial=entry.Creature.InspectProjectedState();var actual=entry.Creature.InspectRuntime();
            if(!snap.Live||!actual.PoolResolvesSame||!actual.SameFifo||!actual.AttributeOwnerIsSelf||
                !ReferenceEquals(snap.CreationIdentity,entry.CreationIdentity)||!ReferenceEquals(actual.RootLifetime,spatial.RootLifetime)||
                !ReferenceEquals(spatial.SourcePoint.Projection.World,world)||actual.Kind!=0||snap.ResourceState.MaxHp!=144)
                throw new InvalidOperationException("wenshu_actual_ordinary_owner");
            observed.Add(new(entry,spatial.RootLifetime,entry.CreationIdentity,snap.Revision,checked((int)snap.ResourceState.Hp),snap.IsDead,actual.Action,
                spatial.SourcePoint.ClassifiedNativeX,spatial.SourcePoint.ClassifiedNativeY));
            if(snap.IsDead||actual.Action is 5 or 6)continue;
            if(!scope.OrdinaryEntries.Contains(entry)||!scope.Knows(snap.Guid.Uid,entry.CreationIdentity)||
                !MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,snap.Guid.Uid,peer.CombatDensityAccepted,peer.CombatFieldAccepted))continue;
            // Original6D22AA excludes5/6 and E25852/E2643D excludes15;
            // action1 is not an original rejection. Admit only our actual typed
            // wander movement owner, with a coherent committed motion snapshot.
            bool movingWander=actual.Action==1&&MobileCombatWanderAccepted(peer,snap.Guid.Uid)&&
                entry.Creature.PracticeWanderEnabled&&snap.Move.IsMoving;
            if((actual.Action!=0&&!movingWander)||snap.ResourceState.Hp<=0||
                (entry.Creature.PracticeWanderEnabled&&snap.Move.IsMoving!=(actual.Action==1)))
                throw new NotSupportedException("wenshu_live_ordinary_action_owner");
            var hp=entry.Creature.PrepareCombatHealth(snap.CreationIdentity,snap.Revision);
            proofs.Add(snap.Guid.Uid,hp);stamps.Add(snap.Guid.Uid,PracticeStamp(hp));
        }
        int width=MobilePracticeMissileSource.Allocation(rootSkill,stageOrdinal,0).Width;
        int cx=nativeX>>5,cy=nativeY>>5;var cells=new List<MobileWenshuCell>();
        for(int dx=-width/2;dx<(width+1)/2;dx++)for(int dy=-width/2;dy<(width+1)/2;dy++)
        {
            int x=checked(cx+dx),y=checked(cy+dy);
            // Outside a loaded source rectangle is a real empty enumeration cell,
            // not fabricated passable terrain. Origin terrain was checked above.
            var candidates=world.LocateNativePoint(checked(x*32),checked(y*32)) is null
                ?Array.Empty<MobilePracticeTargetStamp>()
                :observed.Where(o=>(o.NativeX>>5)==x&&(o.NativeY>>5)==y&&stamps.ContainsKey(o.Entry.Subject.SourceNpcId))
                    .Take(4).Select(o=>stamps[o.Entry.Subject.SourceNpcId]).ToArray();
            cells.Add(new(x,y,Array.AsReadOnly(candidates)));
        }
        var proof=new MobileWenshuWorldProof(scope,lease,reader,caster,world,observed.AsReadOnly(),
            new System.Collections.ObjectModel.ReadOnlyDictionary<uint,New_CanonicalCreatureState.CombatHealthLease>(proofs),cells.AsReadOnly(),nativeX,nativeY,stageOrdinal,rootSkill);
        ValidateMobileWenshuWorld(peer,proof);return proof;
    }

    // Before whole-store commit and before applying its outcomes. The caller must
    // not reuse this aggregate validator after applying the first target's HP;
    // each prepared target capability independently guards its one final apply.
    private void ValidateMobileWenshuWorld(Peer peer,MobileWenshuWorldProof proof)
    {
        if(!System.Threading.Monitor.IsEntered(_gate)||!MobileMissileCapability(peer,proof.RootSkill)||!ReferenceEquals(peer.MobileWorld,proof.Scope)||
            proof.Lease.Retired||!ReferenceEquals(proof.Lease.Host,this)||!ReferenceEquals(proof.Lease.Peer,peer)||
            peer.Stop.IsCancellationRequested||peer.WholeSelectionEpoch!=proof.Lease.SelectionEpoch||
            peer.MobileWorld is not {Ready:true,Runtime:{} runtime} current||
            !ReferenceEquals(current.PlayerConnection,proof.Lease)||!ReferenceEquals(current.Registry,proof.Lease.Registry)||
            !ReferenceEquals(runtime,proof.Lease.Runtime)||!proof.Lease.Registry.IsLive(runtime)||
            !proof.Lease.Registry.IsPlayerConnectionCurrent(runtime,proof.Lease,proof.Lease.Link)||proof.World.IsRetired||
            !ReferenceEquals(_mobileWenshuMirrorWorld,proof.World))throw new InvalidOperationException("wenshu_world_proof_retired");
        var now=proof.CasterReader.Capture();
        if(!ReferenceEquals(now.RootLifetime,proof.Caster.RootLifetime)||now.Metric.RootRevision!=proof.Caster.Metric.RootRevision||
            now.Metric.State.Revision!=proof.Caster.Metric.State.Revision||now.Metric.State.Position!=proof.Caster.Metric.State.Position||
            now.Metric.Resources.Hp<=0||now.Metric.State.Moving)throw new InvalidOperationException("wenshu_caster_proof_changed");
        foreach(var o in proof.Observed)
        {
            if(!ReferenceEquals(_mobileOrdinaryMaps?.FindSource(o.Entry.Subject.SourceNpcId),o.Entry))throw new InvalidOperationException("wenshu_member_replaced");
            var s=o.Entry.Creature.Capture();var p=o.Entry.Creature.InspectProjectedState();var a=o.Entry.Creature.InspectRuntime();
            if(!s.Live||!ReferenceEquals(s.CreationIdentity,o.Creation)||!ReferenceEquals(p.RootLifetime,o.Root)||
                s.Revision!=o.Revision||s.ResourceState.Hp!=o.Hp||s.IsDead!=o.Dead||a.Action!=o.Action||
                p.SourcePoint.ClassifiedNativeX!=o.NativeX||p.SourcePoint.ClassifiedNativeY!=o.NativeY)
                throw new InvalidOperationException("wenshu_candidate_proof_changed");
        }
        foreach(var hp in proof.Health.Values)
        {
            if(peer.MobileWorld is not {} scope||!scope.Knows(hp.Guid.Uid,hp.CreationIdentity)||
                !MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,hp.Guid.Uid,peer.CombatDensityAccepted,peer.CombatFieldAccepted))
                throw new InvalidOperationException("wenshu_visible_candidate_retired");
            hp.Owner.ValidateCombatHealth(hp);
        }
    }
}
