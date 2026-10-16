using Jianxia2.MobileMetric;
namespace Jianxia2.BusinessHost;
internal sealed partial class New_CanonicalCreatureState
{
    internal bool PracticeWanderEnabled {get;}
    internal bool TryQueuePracticeWander(object expectedCreation,long expectedRevision,MetricPoint target)
    {
        if(!PracticeWanderEnabled||!live||!ReferenceEquals(expectedCreation,creation)||expectedRevision!=revision)
            throw new InvalidOperationException("ordinary_wander_stale_owner");
        if(runtime.CaptureHealth().IsDead)return false;
        _=checked(revision+1);
        if(!runtime.TryQueuePracticeWander(target))return false;
        revision++;return true;
    }
}
