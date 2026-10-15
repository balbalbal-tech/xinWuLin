using Jianxia2.BusinessHost.ActiveSkills;
namespace Jianxia2.BusinessHost;
internal sealed partial class BusinessStore
{
    internal static bool IsMobileTaskOverrideKey(int key)=>key is 825 or 826 or 2597 or 2598;
    // NEW durable override transaction. The caller is the exact live Host owner;
    // this is not the original immediate-memory SetSaveVal operation.
    internal void CommitMobileTaskOverride(uint character,long generation,long revision,int key,int expected,int value,Action validateOwner)
    {
        if(!IsMobileTaskOverrideKey(key))throw new ArgumentOutOfRangeException(nameof(key));
        CommitMobileTaskValue(character,generation,revision,key,expected,value,validateOwner);
    }
    internal static bool IsMobileChatTaskKey(int key)=>key==2012;
    internal void CommitMobileChatTask(uint character,long generation,long revision,int expected,int value,Action validateOwner)
        =>CommitMobileTaskValue(character,generation,revision,2012,expected,value,validateOwner);
    private void CommitMobileTaskValue(uint character,long generation,long revision,int key,int expected,int value,Action validateOwner)
    {
        ArgumentNullException.ThrowIfNull(validateOwner);
        if(HasPreparedWholeHold||WholeTransitionUnpublished)throw new InvalidOperationException("mobile_task_write_pending");
        validateOwner();
        var live=State.AdventurePlayers[character];
        if(live.TaskInitializationVersion!=1||live.CharacterGeneration!=generation||live.Revision!=revision||
            (live.Tasks.TryGetValue(key,out var previous)?previous:0)!=expected)
            throw new InvalidOperationException("mobile_task_write_stale_value");
        var before=PreparedWholeTransition.Fingerprint(State);var next=CloneMetricState();
        var changed=next.AdventurePlayers[character];
        changed.Tasks[key]=value;changed.Revision=checked(revision+1);
        try
        {
            WritePreparedWholeTransition(next,before,validateOwner);
            // Both allocations happened in the private proposal, before replacement.
            live.Tasks=changed.Tasks;live.Revision=changed.Revision;
            CompletePreparedWholePublication();
        }
        catch
        {
            if(!WholeTransitionReplacementAttempted&&!WholeTransitionUnpublished)CompletePreparedWholePublication();
            else LatchWholeTransitionRecoveryRequired();
            throw;
        }
    }
}
