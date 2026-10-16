using Jianxia2.MobileMetric;
namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewOrdinaryNpcRuntime
{
    private readonly bool practiceWander;
    private NewMobileMetricSnapshot? retiredWanderMotion;
    private static MetricFacing NativeFacing(sbyte direction)
    {
        // Existing mobile cardinal projection; only configured initial headings.
        return direction switch {0=>new(0,1),16=>new(1,0),32=>new(0,-1),48=>new(-1,0),_=>throw new InvalidOperationException("ordinary_wander_heading")};
    }
    public bool TryQueuePracticeWander(MetricPoint target)
    {
        lock(gate)
        {
            RequireLive();
            if(!practiceWander||blocked||!authority.NewPracticeWanderHasMotion)return false;
            return authority.NewQueuePracticeWander(target);
        }
    }
}
