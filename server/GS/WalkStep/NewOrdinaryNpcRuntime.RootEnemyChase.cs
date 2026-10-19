using Jianxia2.MobileMetric;
namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewOrdinaryNpcRuntime
{
    private readonly bool rootEnemyChase;
    public bool TryQueueRootEnemyChase(MetricPoint target)
    {
        lock(gate){RequireLive();return rootEnemyChase&&!blocked&&authority.NewPracticeWanderHasMotion&&authority.NewQueuePracticeWander(target);}
    }
    public NewMobileMetricSnapshot? StopRootEnemyChase(bool requireCommand=false)
    {
        lock(gate)
        {
            RequireLive();
            if(!rootEnemyChase||blocked||!authority.NewPracticeWanderHasMotion)throw new InvalidOperationException("ordinary_root_enemy_chase_owner");
            return authority.NewStopRootEnemyChase(root,requireCommand);
        }
    }
}
