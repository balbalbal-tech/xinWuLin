using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public sealed record NewMobileMetricPendingObservation(ulong Token,int Kind,MetricPoint Target,long InsertVersion);
// Observation only: even all-known idle/empty fields do not authorize transfer.
public sealed record NewMobileTransferReadiness(
    object? RootLifetime,object FifoLifetime,object? BindingLifetime,
    Known<uint> SourceIdentity,Known<int> SourceSlot,long RootRevision,
    bool RegistrationLive,bool RootDisposed,Known<uint> BindingEpoch,
    RawQueueSnapshot SourceFifo,Known<int> SourceAction,
    Known<Recovered_RawNpcCommand> SourceCurrent,Known<Recovered_RawNpcCommand> SourceSuccessful,
    bool HasPendingAuthorityPlan,bool HasAcceptedSpatialFrame,
    Known<IReadOnlyList<NewMobileMetricPendingObservation>> MetricPending,
    Known<ulong?> MetricCurrentToken,Known<ulong?> MetricRouteToken,
    Known<bool> MetricMoving,Known<bool> LedgerMatchesFifo,
    Known<bool> CompletedTransferStop,
    IReadOnlyList<string> Blockers);

public sealed partial class FiniteWalkAuthority
{
    internal NewMobileTransferReadiness CaptureTransferReadiness()
    {
        lock(state.Gate)
        {
            RefuseReentry();
            var fifo=state.Queue.Capture();
            bool available=metric is not null&&registrationLive&&!heldDisposed&&metricSpatial is {Revoked:false};
            Known<IReadOnlyList<NewMobileMetricPendingObservation>> ledger=default;
            Known<ulong?> current=default,route=default;
            Known<bool> moving=default,matches=default;
            var blockers=new List<string>{"transfer_commit_not_implemented","completed_transfer_stop_unknown"};
            if(available)
            {
                var entries=metricLedger.Values.OrderBy(x=>x.InsertVersion).Select(x=>new NewMobileMetricPendingObservation(x.Token,x.Kind,x.Target,x.InsertVersion)).ToArray();
                ledger=Known<IReadOnlyList<NewMobileMetricPendingObservation>>.Of(Array.AsReadOnly(entries));
                current=Known<ulong?>.Of(metricCurrent?.Token);route=Known<ulong?>.Of(metricRouteToken);moving=Known<bool>.Of(metric!.Moving);
                bool exact=entries.Length==fifo.Count;
                for(int i=0;exact&&i<entries.Length;i++)
                {
                    var raw=fifo.Pending[i];var q=entries[i];
                    exact=raw.KindAt0x00==q.Kind&&raw.OperandAt0x04==unchecked((int)(uint)q.Token)&&raw.OperandAt0x08==unchecked((int)(uint)(q.Token>>32))&&raw.OperandAt0x0c==0&&raw.OperandAt0x10==0x4d455452&&raw.OperandAt0x14==1;
                }
                matches=Known<bool>.Of(exact);
                if(!exact)blockers.Add("metric_ledger_fifo_mismatch");
                if(entries.Length>0)blockers.Add("old_map_pending_tokens_unresolved");
                if(metricCurrent is not null&&!ReferenceEquals(metricCurrent,metricCompletedCurrent))blockers.Add("old_map_current_metadata_unresolved");
                if(metricRouteToken is not null||metric.Moving)blockers.Add("old_map_route_unresolved");
            }
            else blockers.Add("metric_metadata_unknown");
            if(fifo.Count>0)blockers.Add("source_fifo_nonempty");
            if(!state.Data.Action140.IsKnown)blockers.Add("source_action_unknown");
            else if(state.Data.Action140.Value!=0)blockers.Add("source_action_not_idle");
            if(pending is not null)blockers.Add("authority_plan_pending");
            if(metricSpatialTransfer is not null)blockers.Add("spatial_transfer_prepared");
            if(metricFrame is not null)blockers.Add("spatial_frame_pending");
            if(!registrationLive||heldDisposed)blockers.Add("registration_not_live");
            // A current action0 observation is not evidence that immediate13 ran,
            // completed the companion branch or wrote the required callback tuple.
            return new(heldRoot,state.Queue,metricSpatial,state.Data.SourceId,
                heldRoot is not null&&!heldDisposed?Known<int>.Of(heldRoot.CurrentIndexAt0c):default,
                revision,registrationLive,heldDisposed,
                metricSpatial is {Revoked:false} b?Known<uint>.Of(b.SpeedEpoch):default,
                fifo,state.Data.Action140,state.Data.C,state.Data.S,pending is not null||metricSpatialTransfer is not null,metricFrame is not null,
                ledger,current,route,moving,matches,default,Array.AsReadOnly(blockers.ToArray()));
        }
    }
}
