using Jianxia2.MobileMetric;
namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewOrdinaryNpcRuntime
{
    public string InspectPracticeChasePlan(MetricPoint target)
    {
        lock(gate){RequireLive();return authority.NewInspectPracticeChasePlan(target);}
    }
    public NewMobileMetricSnapshot? StopPracticeChase()
    {
        lock(gate)
        {
            RequireLive();
            if(!practiceWander||blocked||!authority.NewPracticeWanderHasMotion)
                throw new InvalidOperationException("ordinary_chase_motion_owner_required");
            return authority.NewStopPracticeChase(root);
        }
    }
    public NewMobileMetricQueueInspection InspectPracticeChaseQueue()
    {
        lock(gate){RequireLive();return authority.InspectMetricQueue();}
    }
}
