using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.MobileRegionSampling;

namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    internal NewMobileMetricSnapshot? NewFaceIdleOrdinaryMetric(AcceptedCoreFrame frame,Func<NewMobileMetricSnapshot?> resolveTarget)
    {
        ArgumentNullException.ThrowIfNull(frame);ArgumentNullException.ThrowIfNull(resolveTarget);
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();ReadCurrentMetricWorld();ValidateMetricLedger();
            // Bounded ordinary idle domain. Native Location/94 deliberately remain
            // unknown; the actual metric state supplies the NEW spatial adapter.
            if(metric is null||metric.Moving||state.Queue.Count!=0||state.Data.Kind15C!=Known<int>.Of(0)||
                state.Data.OwnerIndex!=Known<int>.Of(0)||state.Data.Action140!=Known<int>.Of(0)||
                !state.Data.Flags1448.IsKnown||(state.Data.Flags1448.Value&0x04000000)!=0)return null;
            if(revision==long.MaxValue||metric.Revision==ulong.MaxValue||metricWorldRevision==ulong.MaxValue)
                throw new OverflowException("ordinary_immediate_face_revision");
            var before=metric;var expectedRootRevision=++revision;
            // Source5ab1b0 common prefix, before target lookup. The controlled Host
            // holds one accepted-frame gate, so both fresh reads see that frame.
            heldRoot!.NewCommitImmediateCommandStamps(owner,()=>checked((uint)frame.Context.Frame));
            var target=resolveTarget();
            if(target is null||!target.State.Lifetime.IsValid)return null;
            if(!ReferenceEquals(metric,before)||revision!=expectedRootRevision)throw new InvalidOperationException("ordinary_face_reentry");
            double dx=target.State.Position.X-before.Position.X,dz=target.State.Position.Z-before.Position.Z;
            double distance=Math.Sqrt(dx*dx+dz*dz);
            if(!double.IsFinite(distance)||distance==0)return null; // Bounded domain: no source -1 direction.
            // Explicit NEW Unity-plane input bridge. Original GS uses cell centres;
            // these are unit vectors at 1/1024 resolution, not native coordinates.
            int Direction(double x,double z)=>SourceDirectionMath.Quantize(0,0,
                checked((int)Math.Round(x*1024,MidpointRounding.AwayFromZero)),
                checked((int)Math.Round(z*1024,MidpointRounding.AwayFromZero)));
            int direction=Direction(dx/distance,dz/distance);
            if(direction==Direction(before.Facing.X,before.Facing.Z))return null; //5abd76 changed-only
            double x=SourceDirectionMath.XComponent(direction),z=SourceDirectionMath.YComponent(direction);
            double length=Math.Sqrt(x*x+z*z);var facing=new MetricFacing(x/length,z/length);
            if(!MetricAction.TryFaceIdle(before,facing,out var plan))throw new InvalidOperationException("ordinary_face_plan");
            // One actual immutable metric commit; no position/FIFO/action/cursor change.
            metric=plan!.Proposed;metricWorldRevision++;
            return CaptureMetricCore(); //5abda3 result1 -> caller's PC27 adaptation
        }
    }
}
