using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.MobileRegionSampling;

namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    // NEW spatial lifetime only. MetricState, command metadata, sequence counters
    // and the real source FIFO remain owned by the persistent authority.
    private sealed class MetricSpatialBinding
    {
        internal readonly MetricNavigation Navigation;
        internal readonly uint SpeedEpoch;
        internal readonly Dictionary<object,MetricPoint> Members=new();
        internal readonly MetricSpatialAdapter Adapter;
        internal AcceptedCoreFrame? Frame;
        internal Action<int,NewMobileMetricSnapshot>? EstablishedCallback;
        internal bool Revoked {get;private set;}

        internal MetricSpatialBinding(FiniteWalkAuthority authority,MetricNavigation navigation,
            uint speedEpoch,object root,MetricPoint point)
        {
            Navigation=navigation;SpeedEpoch=speedEpoch;Members.Add(root,point);
            Adapter=new MetricSpatialAdapter(authority,this);
        }
        internal void Revoke()
        {
            Revoked=true;Members.Clear();Frame=null;EstablishedCallback=null;
        }
    }

    private MetricSpatialBinding? metricSpatial;
    private MetricNavigation? metricNavigation => metricSpatial is {Revoked:false} b?b.Navigation:null;
    private MetricSpatialAdapter? metricAdapter => metricSpatial is {Revoked:false} b?b.Adapter:null;
    private uint metricSpeedEpoch => metricSpatial is {Revoked:false} b?b.SpeedEpoch:0;
    private Dictionary<object,MetricPoint> metricMembers =>
        (metricSpatial??throw new InvalidOperationException("Metric spatial binding required.")).Members;
    private AcceptedCoreFrame? metricFrame
    {
        get=>metricSpatial?.Frame;
        set {if(metricSpatial is {} b)b.Frame=value;else if(value is not null)throw new InvalidOperationException("Metric spatial binding required.");}
    }
    private Action<int,NewMobileMetricSnapshot>? metricEstablishedCallback
    {
        get=>metricSpatial?.EstablishedCallback;
        set {if(metricSpatial is {Revoked:false} b)b.EstablishedCallback=value;else if(value is not null)throw new InvalidOperationException("Live metric spatial binding required.");}
    }
    // Intentionally no detach/rebind API. Terminal RetireMetric also destroys NEW
    // token metadata, so it cannot implement reversible transfer. A future transfer
    // must adapt the actually accepted case13 stop and resolve old-map tokens;
    // rejected case13 must not be treated as a successful route retirement.
}
