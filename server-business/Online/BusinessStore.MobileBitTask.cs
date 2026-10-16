namespace Jianxia2.BusinessHost;
internal sealed partial class BusinessStore
{
    internal static bool IsMobileBitTaskKey(int key)=>key==3123;
    // NEW finite durable adapter for the original bit_task_support task only.
    // Source callback and notification order remains in Recovered_PlayerTaskSetter.
    internal void CommitMobileBitTask(uint character,long generation,long revision,int expected,int value,Action validateOwner)
        =>CommitMobileTaskValue(character,generation,revision,3123,expected,value,validateOwner);
}
