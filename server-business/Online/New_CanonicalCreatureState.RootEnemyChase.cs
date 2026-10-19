using Jianxia2.MobileMetric;
namespace Jianxia2.BusinessHost;
internal sealed partial class New_CanonicalCreatureState
{
    internal bool RootEnemyChaseEnabled {get;}
    internal bool TryQueueRootEnemyChase(object expectedCreation,long expectedRevision,MetricPoint target)
    {
        if(!RootEnemyChaseEnabled||!live||!ReferenceEquals(expectedCreation,creation)||expectedRevision!=revision)
            throw new InvalidOperationException("root_enemy_chase_stale_owner");
        if(runtime.CaptureHealth().IsDead)return false;
        _=checked(revision+1);
        if(!runtime.TryQueueRootEnemyChase(target))return false;
        revision++;return true;
    }
    internal WalkNotice? StopRootEnemyChase(object expectedCreation,long expectedRevision,bool requireCommand=false)
    {
        if(!RootEnemyChaseEnabled||!live||!ReferenceEquals(expectedCreation,creation)||expectedRevision!=revision)
            throw new InvalidOperationException("root_enemy_chase_stale_stop");
        _=checked(revision+1);
        var stopped=runtime.StopRootEnemyChase(requireCommand);
        if(stopped is null)return null;
        revision++;return new(this,creation,regionOwner,Guid,instance,1,stopped);
    }
}
