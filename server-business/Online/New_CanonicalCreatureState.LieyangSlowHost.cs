using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
internal sealed partial class New_CanonicalCreatureState
{
    internal MobileLieyangSlowTarget EnsureOrdinaryLieyangSlow(object expectedCreation,long expectedRevision,long targetCreation,string session)
    {
        if(lieyangSlowTarget is null)BindLieyangSlow(expectedCreation,expectedRevision,targetCreation,session);
        if(!live||!ReferenceEquals(expectedCreation,creation)||expectedRevision!=revision||lieyangSlowTarget is not{} target||
            target.Creation!=targetCreation||target.Session!=session)throw new InvalidOperationException("lieyang_slow_ordinary_creation");
        return target;
    }
    internal void ValidateLieyangSlowEnqueue(LieyangSlowChange change)
    {
        // No clock re-read between recipients. The entire validated transition is
        // queued first; Complete then observes a deadline crossed during enqueue.
        if(change is null||!change.Validated||change.Consumed||!live||!ReferenceEquals(change.Owner,this)||
            !ReferenceEquals(change.Creation,creation)||change.Target!=lieyangSlowTarget||
            !lieyangSlowPending.TryPeek(out var current)||!ReferenceEquals(change,current)||change.BeforeVersion!=lieyangSlowResolvedVersion)
            throw new InvalidOperationException("lieyang_slow_wire_held_change");
    }
}
