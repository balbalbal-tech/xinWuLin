using System.Collections.ObjectModel;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    internal NewMobileMetricHeartbeatResult NewContinuePracticeWander(AcceptedCoreFrame frame,FiniteHeartbeatObservations observations,Action<int,NewMobileMetricSnapshot>? callback)
    {
        lock(state.Gate)
        {
            if(ordinaryWanderPoint is null||heldRoot is null)throw new InvalidOperationException("ordinary_wander_missing");
            return ContinueHeldMetricWithActualStop(frame,observations,callback,new ActualOrdinaryWanderStop(this,heldRoot));
        }
    }
    private sealed class ActualOrdinaryWanderStop(FiniteWalkAuthority authority,Recovered_NpcFreshConstruction root):IExternal_CompanionStopPrefix
    {
        public uint ReadNpc32(int offset)
        {
            if(!Monitor.IsEntered(authority.state.Gate)||!ReferenceEquals(root,authority.heldRoot)||!authority.registrationLive||
                authority.ordinaryWanderPoint is null||offset!=0x138)throw new InvalidOperationException("ordinary_stop_actual_owner");
            return root.ReadKnownDword(offset);
        }
        public ulong ResolvePlayer4d4f3c(int index)=>throw new NotSupportedException("ordinary_stop_player_branch");
        public byte ReadPlayer8(ulong player,int offset)=>throw new NotSupportedException("ordinary_stop_player_branch");
        public uint ReadPlayer32(ulong player,int offset)=>throw new NotSupportedException("ordinary_stop_player_branch");
    }
    private New_MobileSourcePointSample? ordinaryWanderPoint;
    private Known<MovementContext> ordinaryWanderContext;
    internal bool NewPracticeWanderHasMotion=>ordinaryWanderPoint is not null&&metric is not null;
    internal void NewBindPracticeWander(Recovered_NpcFreshConstruction expected,New_MobileSourcePointSample point,MetricLifetime lifetime,MetricFacing facing)
        =>BindOrdinaryMotion(expected,point,lifetime,facing,false);
    private bool ordinaryRootEnemyChase;
    internal void NewBindRootEnemyChase(Recovered_NpcFreshConstruction expected,New_MobileSourcePointSample point,MetricLifetime lifetime,MetricFacing facing)
        =>BindOrdinaryMotion(expected,point,lifetime,facing,true);
    private void BindOrdinaryMotion(Recovered_NpcFreshConstruction expected,New_MobileSourcePointSample point,MetricLifetime lifetime,MetricFacing facing,bool rootChase)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            if(!ordinaryDeathEnabled||metric is not null||ordinaryWanderPoint is not null||!ReferenceEquals(expected,heldRoot)||
                expected.CurrentIdentityAt08 is not (28732 or 28733 or 28734 or 28735 or 28736 or 28742 or 28743 or 28744 or 28745 or 28746 or 28747 or 28748 or 28782 or 28783 or 28784 or 28785 or 28787 or 28788 or 28789 or 28790 or 28791 or 28817 or 28818 or 28819 or 28820 or 28821 or 28824 or 28825 or 28826)||point.Projection.World.Map.MobileMapId!=8||!state.Data.Location.IsKnown||!state.Data.Context.IsKnown)
                throw new InvalidOperationException("ordinary_wander_binding");
            if(rootChase&&(expected.CurrentIdentityAt08!=28732||state.Data.Attributes[1] !=Jianxia2.Shared.MobileBladeRootEnduranceContract.TargetHealth.MaxHp))throw new InvalidOperationException("root_enemy_motion_health_domain");
            ordinaryRootEnemyChase=rootChase;
            var initial=state.Data.Location;
            ordinaryWanderContext=state.Data.Context;
            NewInitializeOrdinaryMetricSpeed(expected);
            BindMetric(point.Projection.World.Navigation,lifetime,point.Metric,facing,1,repeated:true);
            BindMetricSourceWorldSlot(point.Projection.World);
            ordinaryWanderPoint=point;
            state.Data=state.Data with{Location=initial,Context=ordinaryWanderContext};
            NewSyncPracticeWanderPoint();
        }
    }
    internal New_MobileSourcePointSample NewReadPracticeWanderPoint()
    {lock(state.Gate){RefuseReentry();RequireLiveHeldBinding();return ordinaryWanderPoint??throw new InvalidOperationException("ordinary_wander_missing");}}
    private New_MobileSourcePointSample ClassifyOrdinaryWander(MetricPoint point)
    {
        var old=ordinaryWanderPoint??throw new InvalidOperationException("ordinary_wander_missing");
        var next=old.Projection.Classify(old.Projection.World.Navigation,point);
        if(next is null||!ReferenceEquals(next.Location.Region,old.Location.Region))
            throw new InvalidOperationException("ordinary_wander_same_region_required");
        return next;
    }
    internal bool NewQueuePracticeWander(MetricPoint target)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();ReadCurrentMetricWorld();ValidateMetricLedger();
            if(ordinaryWanderPoint is null||metric is null||metric.Moving||state.Queue.Count!=0||state.Data.Action140!=Known<int>.Of(0)||
                state.Data.Flags138!=Known<int>.Of(0)||state.Data.Attributes[2]<=0||target==metric.Position)return false;
            if(!metricNavigation!.TryPlan(metric.Position,target,out var route,out _))return false;
            foreach(var p in route!.Waypoints)
            {
                var classified=ordinaryWanderPoint.Projection.Classify(metricNavigation,p);
                if(classified is null||!ReferenceEquals(classified.Location.Region,ordinaryWanderPoint.Location.Region))return false;
            }
            return QueueMetric(1,target,false).Accepted;
        }
    }
    // Synchronous actual owner update after the accepted metric step. This is a
    // NEW same-region projection, not a native terrain or cross-region writer.
    internal void NewSyncPracticeWanderPoint()
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();ReadCurrentMetricWorld();
            var next=ClassifyOrdinaryWander(metric!.Position);var old=state.Data.Location.Value;var l=next.Location;
            var w=world.Capture();
            if(!ordinaryDeathEnabled||ordinaryOccupancyRemoved||!state.Data.Location.IsKnown||w.Region!=l.RegionArrayIndex||
                w.Map!=next.Projection.World.WorldIndex||w.CopyOverlay(0x1170)[old.CellY*16+old.CellX]!=1)
                throw new InvalidOperationException("ordinary_wander_occupancy_owner");
            int direction=((int)Math.Round(Math.Atan2(metric.Facing.X,metric.Facing.Z)*32/Math.PI,MidpointRounding.AwayFromZero)%64+64)%64;
            var location=new SourceLocation(w.Map,l.RegionArrayIndex,l.CellX,l.CellY,l.OffsetXQ10,l.OffsetYQ10,checked((sbyte)direction),
                next.ClassifiedNativeX-(l.OffsetXQ10>>10),next.ClassifiedNativeY-(l.OffsetYQ10>>10));
            bool changed=state.Data.Location.Value!=location;
            world.ReserveRevision(changed);if(changed)_=checked(revision+1);
            if(changed)
            {
                world.CommitByte(0x1170+old.CellY*16+old.CellX,0);
                world.CommitByte(0x1170+l.CellY*16+l.CellX,1);
                world.CommitRevision(true);revision++;
            }
            state.Data=state.Data with{Location=Known<SourceLocation>.Of(location),Context=ordinaryWanderContext};
            ordinaryWanderPoint=next;
        }
    }
    internal NewMobileMetricSnapshot? NewSetPracticeWanderHealth(Recovered_NpcFreshConstruction expected,int hp,int maxHp,sbyte? lastHit)
        =>SetOrdinaryMotionHealth(expected,hp,maxHp,lastHit,false);
    internal NewMobileMetricSnapshot? NewSetRootEnemyChaseHealth(Recovered_NpcFreshConstruction expected,int hp,int maxHp,sbyte? lastHit)
        =>SetOrdinaryMotionHealth(expected,hp,maxHp,lastHit,true);
    private NewMobileMetricSnapshot? SetOrdinaryMotionHealth(Recovered_NpcFreshConstruction expected,int hp,int maxHp,sbyte? lastHit,bool rootChase)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();ReadCurrentMetricWorld();ValidateMetricLedger();
            if(ordinaryWanderPoint is null||!ReferenceEquals(expected,heldRoot)||!ordinaryDeathEnabled||state.Visiting||pending is not null||metricFrame is not null||
                state.Data.Flags138!=Known<int>.Of(0)||state.Data.Kind15C!=Known<int>.Of(0)||!state.Data.Action140.IsKnown||state.Data.Action140.Value is not(0 or 1)||
                rootChase!=ordinaryRootEnemyChase||hp<0||hp>maxHp||state.Data.Attributes[1]!=maxHp||state.Data.Attributes[2]<=0||
                (rootChase?(expected.CurrentIdentityAt08!=28732||maxHp !=Jianxia2.Shared.MobileBladeRootEnduranceContract.TargetHealth.MaxHp):maxHp!=144))
                throw new InvalidOperationException("ordinary_wander_health_boundary");
            if(hp==0&&lastHit is not(>=0 and <64))throw new InvalidOperationException("ordinary_wander_last_hit");
            _=checked(revision+2);
            var attrs=new ReadOnlyDictionary<int,int>(new Dictionary<int,int>(state.Data.Attributes){[1]=maxHp,[2]=hp});
            if(hp>0){state.Data=state.Data with{Attributes=attrs};revision++;return null;}
            ulong sequence=checked(Math.Max(metricExecutionSequence,metric!.LastCommandSequence)+1);
            _=checked(metricWorldRevision+1);
            if(!MetricAction.TryStop(metric,new(metric.Lifetime,sequence,1),out var stopped,out var code))throw new InvalidOperationException(code);
            // Lethal-only NEW stop, preserving actual position/facing/counters.
            // No source companion callbacks or source stop notification claimed.
            metric=stopped!.Proposed;metricMembers[heldRoot!]=metric.Position;metricWorldRevision++;
            state.Queue.Recovered_ClearCursors();metricLedger.Clear();metricCurrent=null;metricCompletedCurrent=null;metricOrdinaryCurrentSpeed=0;metricRouteToken=null;metricEvents.Clear();metricExecutionSequence=sequence;
            state.Data=state.Data with{Action140=Known<int>.Of(0),Callback148=Known<ulong>.Of(0x5bc85e),Callback150=Known<long>.Of(0),
                Flags1448=Known<int>.Of(state.Data.Flags1448.Value&~0x1000000),DispatchFlag158=Known<byte>.Of(1),
                Attributes=new ReadOnlyDictionary<int,int>(new Dictionary<int,int>(state.Data.Attributes){[0xc2]=state.Data.Attributes[0xc2]&~1}),
                C=Known<Recovered_RawNpcCommand>.Of(default),D=Known<Recovered_RawNpcCommand>.Of(default),S=Known<Recovered_RawNpcCommand>.Of(default)};
            NewSyncPracticeWanderPoint();
            var final=CaptureMetricCore();
            RetireMetric();metric=null;metricSourceWorldOwner=null;
            NewSetStationaryOrdinaryHealth(expected,hp,maxHp,lastHit);
            return final;
        }
    }
}
