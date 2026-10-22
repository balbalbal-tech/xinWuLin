using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using Jianxia2.MobileMetric;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private bool RootBasicEmpty(MobileSelection scope)=>MobileBladeRootCombatEnabled&&
        MobileTumoEquipmentPolicy.CurrentWeapon(_store.State,scope.Character) is null;
    private bool RootOrdinaryEquipment(MobileSelection scope,MobileBladeActionDefinition definition)=>
        MobileBladeBasicAttackContract.IsDefinitionShapeValid(definition)?RootBasicEmpty(scope):
        MobileBladeBladeBasicAttackContract.IsDefinitionShapeValid(definition)?(OrdinaryBladeRootCombatArithmetic.IsEquipped(_store.State,scope.Character)||ConfiguredCombatReady(scope)):
        MobileBladeGloveBasicAttackContract.IsDefinitionShapeValid(definition)?OrdinaryGloveRootCombatArithmetic.IsEquipped(_store.State,scope.Character):
        MobileBladeStaffBasicAttackContract.IsDefinitionShapeValid(definition)&&OrdinaryStaffRootCombatArithmetic.IsEquipped(_store.State,scope.Character);
    private static bool RootOrdinaryCapability(Peer peer,MobileBladeActionDefinition definition)=>
        MobileBladeBasicAttackContract.IsDefinitionShapeValid(definition)?peer.BladeRootBasicAttackAccepted:
        MobileBladeBladeBasicAttackContract.IsDefinitionShapeValid(definition)?peer.BladeRootBladeBasicAttackAccepted:
        MobileBladeGloveBasicAttackContract.IsDefinitionShapeValid(definition)?peer.BladeRootGloveBasicAttackAccepted:
        MobileBladeStaffBasicAttackContract.IsDefinitionShapeValid(definition)&&peer.BladeRootStaffBasicAttackAccepted;
    private bool RootBasicReady(Peer peer,MobileSelection scope,long now,MobileBladeActionDefinition definition)=>RootOrdinaryCapability(peer,definition)&&
        AllBusinessSaved&&scope.SpeedReady&&scope.Map.MobileMapId==8&&TumoIdle(scope)&&RootOrdinaryEquipment(scope,definition)&&
        _store.State.MobileTumoCasts![scope.Character] is{} owner&&owner.Casts.Count<MobileTumoDemoPolicy.MaximumCasts&&
        owner.Casts.LastOrDefault()?.Status!="pending"&&now>=MobileTumoDemoPolicy.MaximumAcceptedMs(_store.State,scope.Character);
    // Closed source74/source71/source1 adapters freeze the initially selected target's source point,
    // exactly as the sealed ordinary attack adapter. It never searches a target.
    private MobileWenshuOrigin RootBasicTargetPoint(MobileSelection scope,MobileOrdinaryMapEntry entry)
    {
        var world=entry.LoadedWorld??throw new InvalidOperationException("root_basic_source_world");
        var snap=entry.Creature.Capture();var spatial=entry.Creature.InspectProjectedState();var actual=entry.Creature.InspectRuntime();
        bool moving=actual.Action==1&&entry.Subject.SourceNpcId==28732&&entry.Creature.RootEnemyChaseEnabled&&snap.Move.IsMoving;
        if(world.IsRetired||!scope.OrdinaryEntries.Contains(entry)||!scope.Knows(entry.Subject.SourceNpcId,entry.CreationIdentity)||
            entry.Instance!=scope.Instance||!ReferenceEquals(entry.PlayerRegistry,scope.Registry)||!snap.Live||snap.IsDead||snap.ResourceState.Hp<=0||
            !ReferenceEquals(snap.CreationIdentity,entry.CreationIdentity)||actual.Kind!=0||(actual.Action!=0&&!moving)||!actual.PoolResolvesSame||!actual.SameFifo||!actual.AttributeOwnerIsSelf||
            !ReferenceEquals(spatial.RootLifetime,actual.RootLifetime)||!ReferenceEquals(spatial.SourcePoint.Projection.World,world))
            throw new InvalidOperationException("root_basic_source_current_target");
        int x=spatial.SourcePoint.ClassifiedNativeX,y=spatial.SourcePoint.ClassifiedNativeY;
        var region=world.LocateNativePoint(x,y)??throw new InvalidOperationException("root_basic_source_region");
        var caster=scope.Registry.CreateSourcePointReader(scope.Runtime!,world).Capture();
        if(caster.Metric.Resources.Hp<=0||caster.Metric.State.Moving)throw new InvalidOperationException("root_basic_source_caster");
        var projection=caster.ComputedPoint.Projection;
        var metric=new MetricPoint(projection.MetricAnchor.X+(x-(double)projection.AnchorNativeX)/32*MetricProjection.MetricUnitsPerScriptX,
            projection.MetricAnchor.Z+(y-(double)projection.AnchorNativeY)/32*MetricProjection.MetricUnitsPerScriptY);
        if(!world.Navigation.Contains(metric))throw new InvalidOperationException("root_basic_source_navigation");
        return new(8,region.RegionArrayIndex,x,y);
    }
    private void TickMobileRootBasicAttack()
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("root_basic_core_gate");
        if(!MobileBladeRootCombatEnabled||!AllBusinessSaved||_unpublishedRecoveryRequired)return;
        foreach(var peer in _peers.Values.ToArray())
        {
            if(!TumoOwner(peer,out var scope)||
                TumoSessionFor(peer).Cast is not{} cast||!MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(cast.Definition)||!RootOrdinaryCapability(peer,cast.Definition)||
                _store.State.MobileTumoCasts![scope.Character].Casts.LastOrDefault() is not{Status:"pending",OrdinaryMissile:{} missile} root||
                missile.RetiredFrame is not null)continue;
            try
            {
                // Receive/leave/death barriers run before this accepted source visit.
                if(peer.IsClosing||!RootOrdinaryEquipment(scope,cast.Definition)||!TumoIdle(scope)||cast.MovementSerial!=TumoSessionFor(peer).MovementSerial)continue;
                long frame=_mobileCore!.Frame;
                var action=MobileBladeStaffBasicAttackContract.IsDefinitionShapeValid(cast.Definition)?
                    StaffBasicAttackMissileSource.InspectTick(missile.DispatchFrame,frame,missile.ActivatedFrame,root.RootImpact?.OrdinaryCollision?.CoreFrame):
                    MobileBladeBladeBasicAttackContract.IsDefinitionShapeValid(cast.Definition)?
                    BladeBasicAttackMissileSource.InspectTick(missile.DispatchFrame,frame,missile.ActivatedFrame,root.RootImpact?.OrdinaryCollision?.CoreFrame):
                    BasicAttackMissileSource.InspectTick(missile.DispatchFrame,frame,missile.ActivatedFrame,root.RootImpact?.OrdinaryCollision?.CoreFrame);
                if(action==BasicAttackMissileSource.TickAction.Wait)continue;
                if(action==BasicAttackMissileSource.TickAction.Activate)
                {CommitTumo(peer,next=>MobileTumoDemoPolicy.StageOrdinaryActivate(next,scope.Character,root.Sequence,Now,frame));PublishMobileTumoState(peer);continue;}
                if(action==BasicAttackMissileSource.TickAction.Retire)
                {CommitTumo(peer,next=>MobileTumoDemoPolicy.StageOrdinaryRetire(next,scope.Character,root.Sequence,Now,frame));PublishMobileTumoState(peer);continue;}
                if(!TumoHeldTargetCurrent(scope,cast,false))continue;
                var point=RootBasicTargetPoint(scope,cast.Target);
                if(MobileBladeStaffBasicAttackContract.IsDefinitionShapeValid(cast.Definition))
                {
                    // Original5x5 cell geometry; NEW candidate domain remains only this held target.
                    if(!StaffBasicAttackMissileSource.ContainsSelectedCollision(missile.Origin,point))continue;
                }
                else if(point.Region!=missile.Origin.Region||(point.NativeX>>5)!=(missile.Origin.NativeX>>5)||(point.NativeY>>5)!=(missile.Origin.NativeY>>5))continue;
                CommitAndPublishBladeRootImpact(peer,scope,cast,root,1,point,frame);
            }
            catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException)
            {if(_store.WholeTransitionUnpublished||_unpublishedRecoveryRequired)EnterMobileGlobalRecovery();else peer.Close(MobileCloseReason.InternalException);}
        }
    }
}
