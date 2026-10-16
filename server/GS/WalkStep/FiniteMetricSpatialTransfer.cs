using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    // Registry uses fixed shared-gate then authority-gate order for the complete commit.
    internal object MetricTransferGate=>state.Gate;
    internal sealed class MetricSpatialTransfer
    {
        internal readonly FiniteWalkAuthority Authority;
        internal readonly object Root,SourceBinding,SourceState,SourceData;
        internal readonly long Revision,QueueVersion;
        internal readonly ulong WorldRevision;
        internal readonly MetricState DestinationState;
        internal readonly object DestinationBinding;
        internal readonly New_MobileWorldRegionOwner? SourceWorld,DestinationWorld;
        internal MetricSpatialTransfer(FiniteWalkAuthority authority,object root,object binding,object metric,object data,
            long revision,long queueVersion,ulong worldRevision,MetricState destination,object destinationBinding,New_MobileWorldRegionOwner? sourceWorld,New_MobileWorldRegionOwner? destinationWorld)
        {Authority=authority;Root=root;SourceBinding=binding;SourceState=metric;SourceData=data;Revision=revision;QueueVersion=queueVersion;WorldRevision=worldRevision;DestinationState=destination;DestinationBinding=destinationBinding;SourceWorld=sourceWorld;DestinationWorld=destinationWorld;}
    }
    private MetricSpatialTransfer? metricSpatialTransfer;
    private MetricQueued? metricCompletedCurrent;
    private void CancelMetricSpatialTransfer()
    {
        if(metricSpatialTransfer is {} p)((MetricSpatialBinding)p.DestinationBinding).Revoke();
        metricSpatialTransfer=null;
    }
    // The readiness query and final preparation use exactly the same gate.
    // It does not retire commands, clear a FIFO or change the source action.
    private bool IdleSpatialTransferSourceReady()=>
        metricRepeated&&!metricPracticeDead&&heldRoot is not null&&metric is not null&&metricSpatial is {Revoked:false}&&
        state.Data.Action140.IsKnown&&state.Data.Action140.Value==0&&state.Queue.Count==0&&
        metricLedger.Count==0&&(metricCurrent is null||ReferenceEquals(metricCurrent,metricCompletedCurrent))&&
        metricRouteToken is null&&!metric.Moving&&pending is null&&metricFrame is null&&!state.Visiting;
    internal bool IsMetricSpatialTransferReady()
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();ReadCurrentMetricWorld();ValidateMetricLedger();
            return IdleSpatialTransferSourceReady();
        }
    }
    private void RequireIdleSpatialTransferSource()
    {
        RequireLiveHeldBinding();ReadCurrentMetricWorld();ValidateMetricLedger();
        if(!IdleSpatialTransferSourceReady())
            throw new InvalidOperationException("Idle transfer requires actual known idle action, empty original FIFO and no unresolved NEW command/current/route/visit.");
    }
    internal MetricSpatialTransfer PrepareMetricSpatialTransfer(MetricNavigation navigation,MetricPoint point,MetricFacing facing,ulong selectionEpoch,uint speedEpoch,New_MobileWorldRegionOwner? destinationWorld=null)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireIdleSpatialTransferSource();ArgumentNullException.ThrowIfNull(navigation);
            if(!metricNavigation!.Map.AllowsPortalTravel||!navigation.Map.AllowsPortalTravel||
               metricNavigation.Map.MobileMapId==navigation.Map.MobileMapId||
               metricNavigation.Map.MobileMapId is not (25 or 8)||navigation.Map.MobileMapId is not (25 or 8))
                throw new InvalidOperationException("Only explicit NEW portal25/8 spatial transfer is supported.");
            if(metricSpatialTransfer is not null)throw new InvalidOperationException("Spatial transfer already prepared.");
            if(speedEpoch<=metricSpeedEpoch||selectionEpoch<=metric!.Lifetime.SelectionEpoch)
                throw new InvalidOperationException("Fresh destination selection and speed epochs required.");
            ValidateMetricWorldSlotTransfer(navigation,destinationWorld);
            // Allocation/validation precedes the ownership commit; target membership
            // remains private inside the exact preparation until Commit.
            RequireMirror(point,navigation.Map);
            var destination=MetricState.RelocateIdle(metric,metric.Lifetime with {SelectionEpoch=selectionEpoch},point,facing,navigation);
            var binding=new MetricSpatialBinding(this,navigation,speedEpoch,heldRoot!,point);
            _=checked(revision+1);_=checked(metricWorldRevision+1);
            return metricSpatialTransfer=new(this,heldRoot!,metricSpatial!,metric,state.Data,revision,state.Queue.MutationVersion,metricWorldRevision,destination,binding,metricSourceWorldOwner,destinationWorld);
        }
    }
    internal void ValidateMetricSpatialTransfer(MetricSpatialTransfer preparation)
    {
        lock(state.Gate)
        {
            RefuseReentry();ArgumentNullException.ThrowIfNull(preparation);RequireIdleSpatialTransferSource();
            if(!ReferenceEquals(metricSpatialTransfer,preparation)||!ReferenceEquals(preparation.Authority,this)||
               !ReferenceEquals(preparation.Root,heldRoot)||!ReferenceEquals(preparation.SourceBinding,metricSpatial)||
               !ReferenceEquals(preparation.SourceState,metric)||!ReferenceEquals(preparation.SourceData,state.Data)||
               preparation.Revision!=revision||preparation.QueueVersion!=state.Queue.MutationVersion||preparation.WorldRevision!=metricWorldRevision)
                throw new InvalidOperationException("Exact unchanged spatial transfer preparation required.");
            if(!ReferenceEquals(preparation.SourceWorld,metricSourceWorldOwner))throw new InvalidOperationException("metric_source_world_changed");
            ValidateMetricWorldSlotTransfer(((MetricSpatialBinding)preparation.DestinationBinding).Navigation,preparation.DestinationWorld);
        }
    }
    internal void CommitMetricSpatialTransfer(MetricSpatialTransfer preparation)
    {
        lock(state.Gate)
        {
            ValidateMetricSpatialTransfer(preparation);
            var next=(MetricSpatialBinding)preparation.DestinationBinding;
            metricSpatial!.Revoke();
            metric=preparation.DestinationState;metricSpatial=next;
            metricSourceWorldOwner=preparation.DestinationWorld;
            revision++;metricWorldRevision++;metricEvents.Clear();metricSpatialTransfer=null;
            // Only exact metadata proven completed by a real typed metric commit
            // reaches this point. The source current/successful raw records stay.
            metricCurrent=null;metricCompletedCurrent=null;
            // Source Data/FIFO/C/S/attributes/A99, persistent command sequence and
            // event identities are deliberately untouched. This is NEW network
            // relocation, not evidence of native immediate13 or gameplay events.
        }
    }
    internal void AbortMetricSpatialTransfer(MetricSpatialTransfer preparation)
    {
        lock(state.Gate)
        {
            RefuseReentry();ArgumentNullException.ThrowIfNull(preparation);
            if(!ReferenceEquals(metricSpatialTransfer,preparation))return;
            ((MetricSpatialBinding)preparation.DestinationBinding).Revoke();metricSpatialTransfer=null;
        }
    }
}
