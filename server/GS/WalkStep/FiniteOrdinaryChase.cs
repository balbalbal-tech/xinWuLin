using System.Collections.ObjectModel;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class FiniteWalkAuthority
{
    // Read-only diagnosis of the SAME real Wander admission boundaries. This
    // never establishes a command; NewQueuePracticeWander remains the authority.
    internal string NewInspectPracticeChasePlan(MetricPoint target)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();ReadCurrentMetricWorld();ValidateMetricLedger();
            if(ordinaryWanderPoint is null||metric is null||metric.Moving||state.Queue.Count!=0||state.Data.Action140!=Known<int>.Of(0)||
                state.Data.Flags138!=Known<int>.Of(0)||state.Data.Attributes[2]<=0||target==metric.Position)return $"wander_owner_not_idle action={state.Data.Action140} moving={metric?.Moving} queue={state.Queue.Count} flags138={state.Data.Flags138} hp={state.Data.Attributes[2]}";
            if(!metricNavigation!.TryPlan(metric.Position,target,out var route,out var navigationCode))return "navigation:"+navigationCode;
            foreach(var point in route!.Waypoints)
            {
                var classified=ordinaryWanderPoint.Projection.Classify(metricNavigation,point);
                if(classified is null)return "source_projection_rejected";
                if(!ReferenceEquals(classified.Location.Region,ordinaryWanderPoint.Location.Region))return "source_region_crossing";
            }
            if(metricPracticeDead)return "metric_practice_dead";
            if(metricSpeedEpoch!=1)return "metric_epoch_or_mode";
            var prefix=RejectMetricQueuedSourcePrefix(false,null);if(prefix is not null)return prefix;
            try{RequireMirror(target);foreach(var point in route.Waypoints)RequireMirror(point);}
            catch(InvalidOperationException){return "metric_mirror_domain";}
            return "ready";
        }
    }
    // NEW live stop for the actual finite practice owner, not native command3
    // execution or retirement. Preserve resources, position, facing and occupancy.
    internal NewMobileMetricSnapshot? NewStopPracticeChase(Recovered_NpcFreshConstruction expected)
        =>StopOrdinaryChase(expected,false,false);
    internal NewMobileMetricSnapshot? NewStopRootEnemyChase(Recovered_NpcFreshConstruction expected,bool requireCommand)
        =>StopOrdinaryChase(expected,true,requireCommand);
    private NewMobileMetricSnapshot? StopOrdinaryChase(Recovered_NpcFreshConstruction expected,bool rootChase,bool requireCommand)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();ReadCurrentMetricWorld();ValidateMetricLedger();
            if(rootChase!=ordinaryRootEnemyChase||ordinaryWanderPoint is null||metric is null||!ReferenceEquals(expected,heldRoot)||
                !ordinaryDeathEnabled||ordinaryOccupancyRemoved||state.Visiting||pending is not null||metricFrame is not null||
                state.Data.Kind15C!=Known<int>.Of(0)||state.Data.Flags138!=Known<int>.Of(0)||
                !state.Data.Action140.IsKnown||state.Data.Action140.Value is not (0 or 1)||
                state.Data.Attributes[2]<=0||!state.Data.Flags1448.IsKnown)
                throw new InvalidOperationException("ordinary_chase_live_stop_boundary");
            if(!requireCommand&&!metric.Moving&&state.Queue.Count==0&&metricCurrent is null&&metricRouteToken is null)return null;
            _=checked(revision+1);_=checked(metricWorldRevision+1);
            ulong sequence=checked(Math.Max(metricExecutionSequence,metric.LastCommandSequence)+1);
            if(!MetricAction.TryStop(metric,new(metric.Lifetime,sequence,1),out var stopped,out var code))
                throw new InvalidOperationException(code);
            var attrs=new ReadOnlyDictionary<int,int>(new Dictionary<int,int>(state.Data.Attributes){[0xc2]=state.Data.Attributes[0xc2]&~1});
            var after=state.Data with {Action140=Known<int>.Of(0),Callback148=Known<ulong>.Of(0x5bc85e),Callback150=Known<long>.Of(0),
                Flags1448=Known<int>.Of(state.Data.Flags1448.Value&~0x1000000),DispatchFlag158=Known<byte>.Of(1),Attributes=attrs,
                C=Known<Recovered_RawNpcCommand>.Of(default),D=Known<Recovered_RawNpcCommand>.Of(default),S=Known<Recovered_RawNpcCommand>.Of(default)};
            // All fallible preparation precedes the live owner mutation.
            metric=stopped!.Proposed;metricMembers[heldRoot!]=metric.Position;metricWorldRevision++;
            state.Queue.Recovered_ClearCursors();metricLedger.Clear();metricCurrent=null;metricCompletedCurrent=null;
            metricOrdinaryCurrentSpeed=0;metricRouteToken=null;metricEvents.Clear();metricExecutionSequence=sequence;
            state.Data=after;revision++;
            ValidateMetricLedger();return CaptureMetricCore();
        }
    }
}
