using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;
internal sealed partial class New_CanonicalCreatureState
{
    internal string InspectPracticeChasePlan(MetricPoint target)=>runtime.InspectPracticeChasePlan(target);
    internal WalkNotice? StopPracticeChase(object expectedCreation,long expectedRevision)
    {
        if(!PracticeWanderEnabled||!live||!ReferenceEquals(expectedCreation,creation)||expectedRevision!=revision)
            throw new InvalidOperationException("ordinary_chase_stale_owner");
        _=checked(revision+1);
        var stopped=runtime.StopPracticeChase();
        if(stopped is null)return null;
        revision++;return new(this,creation,regionOwner,Guid,instance,1,stopped);
    }
    internal NewMobileMetricQueueInspection InspectPracticeChaseQueue()=>runtime.InspectPracticeChaseQueue();
}
