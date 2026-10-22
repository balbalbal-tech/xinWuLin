using Jianxia2.MobileMetric;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private sealed record MobileBasicTargetProof(MobileOrdinaryMapEntry Entry,New_CanonicalCreatureState.CombatHealthLease Health,MobileWenshuOrigin Point,Action Validate);
    private MobileBasicTargetProof PrepareMobileBasicTarget(Peer peer,uint uid,bool checkRange)
    {
        if(!Monitor.IsEntered(_gate)||MobileBasicAdmission(peer,true) is not null)throw new InvalidOperationException("basic_target_owner");
        var scope=peer.MobileWorld!;var lease=scope.PlayerConnection!;
        if(!MobileBasicTargetAllowed(peer,uid))throw new InvalidOperationException("basic_target_capability");
        var entry=_mobileOrdinaryMaps?.Find(scope.Instance.MapId,uid)??throw new InvalidOperationException("basic_target_missing");
        var world=entry.LoadedWorld??throw new InvalidOperationException("basic_target_world");
        var snap=entry.Creature.Capture();var spatial=entry.Creature.InspectProjectedState();var actual=entry.Creature.InspectRuntime();
        bool moving=actual.Action==1&&MobileCombatWanderAccepted(peer,uid)&&entry.Creature.PracticeWanderEnabled&&snap.Move.IsMoving;
        if(entry.Role!=MobileConfiguredSpawnRole.CombatMonster||world.IsRetired||!scope.OrdinaryEntries.Contains(entry)||!scope.Knows(uid,entry.CreationIdentity)||
            !ReferenceEquals(entry.PlayerRegistry,scope.Registry)||entry.Instance!=scope.Instance||!snap.Live||snap.IsDead||
            !ReferenceEquals(snap.CreationIdentity,entry.CreationIdentity)||!actual.PoolResolvesSame||!actual.SameFifo||!actual.AttributeOwnerIsSelf||
            actual.Kind!=0||(actual.Action!=0&&!moving)||snap.ResourceState.Hp<=0||snap.ResourceState.MaxHp!=(MobileGsNpcHealthDomain?.MaxHp??144)||entry.Creature.GsHealthDomain!=MobileGsNpcHealthDomain||entry.Creature.GsLifecycleDomain!=MobileGsNpcLifecycleDomain||
            !ReferenceEquals(spatial.RootLifetime,actual.RootLifetime)||!ReferenceEquals(spatial.SourcePoint.Projection.World,world))
            throw new InvalidOperationException("basic_target_current_owner");
        var reader=scope.Registry.CreateSourcePointReader(scope.Runtime!,world);var caster=reader.Capture();
        if(caster.Metric.Resources.Hp<=0||caster.Metric.State.Moving||checkRange&&!PracticeNear(MetricWire(caster.Metric.State.Position),snap.Position,3))
            throw new InvalidOperationException("basic_target_range"); // GS96 / existing NEW32-coordinate adapter.
        int x=spatial.SourcePoint.ClassifiedNativeX,y=spatial.SourcePoint.ClassifiedNativeY;
        var region=world.LocateNativePoint(x,y)??throw new InvalidOperationException("basic_target_source_region");
        var projection=caster.ComputedPoint.Projection;
        var metric=new MetricPoint(projection.MetricAnchor.X+(x-(double)projection.AnchorNativeX)/32*MetricProjection.MetricUnitsPerScriptX,
            projection.MetricAnchor.Z+(y-(double)projection.AnchorNativeY)/32*MetricProjection.MetricUnitsPerScriptY);
        if(!world.Navigation.Contains(metric))throw new NotSupportedException("basic_target_navigation");
        var hp=entry.Creature.PrepareCombatHealth(snap.CreationIdentity,snap.Revision);
        void Validate()
        {
            if(!Monitor.IsEntered(_gate)||!MobileBasicFor(peer)||peer.IsClosing||peer.Stop.IsCancellationRequested||lease.Retired||
                !ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.PlayerConnection,lease)||peer.WholeSelectionEpoch!=lease.SelectionEpoch||
                !scope.Registry.IsLive(scope.Runtime!)||!scope.Registry.IsPlayerConnectionCurrent(scope.Runtime!,lease,lease.Link)||
                !ReferenceEquals(_mobileOrdinaryMaps?.Find(scope.Instance.MapId,uid),entry)||world.IsRetired||!scope.Knows(uid,entry.CreationIdentity))
                throw new InvalidOperationException("basic_target_proof_retired");
            var current=reader.Capture();var target=entry.Creature.InspectProjectedState();var owner=entry.Creature.InspectRuntime();
            if(!ReferenceEquals(current.RootLifetime,caster.RootLifetime)||current.Metric.RootRevision!=caster.Metric.RootRevision||
                current.Metric.State.Revision!=caster.Metric.State.Revision||current.Metric.State.Position!=caster.Metric.State.Position||
                current.Metric.State.Moving||current.Metric.Resources.Hp<=0||!ReferenceEquals(target.RootLifetime,spatial.RootLifetime)||
                owner.Action!=actual.Action||target.SourcePoint.ClassifiedNativeX!=x||target.SourcePoint.ClassifiedNativeY!=y)
                throw new InvalidOperationException("basic_target_proof_changed");
            entry.Creature.ValidateCombatHealth(hp);
        }
        Validate();return new(entry,hp,new(8,region.RegionArrayIndex,x,y),Validate);
    }
}
