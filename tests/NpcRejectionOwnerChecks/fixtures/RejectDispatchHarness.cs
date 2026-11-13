using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;

// Only the Main dispatch prefix is production in the two derived classes.
// Multi-component CancelRecordedTaskNavigation/CloseNpc and observers are boundaries.
// These boundaries delegate to the complete real Nav.Cancel and NpcState.Cancel.
abstract class RejectDispatchHarness
{
    public readonly NewConfiguredNpcReadClientState npcClient;
    public readonly NewRecordedTaskNavigationIntent taskNavigation;
    public readonly List<string> Trace=new();
    protected readonly Observer npcApproach,guideDestination;
    public readonly Status status=new();
    public sealed class Status {public string Text="navigation_waiting";}
    protected sealed class Observer(List<string> trace,string name)
    {
        public readonly List<NewConfiguredWorldRejected> Received=new();
        public bool ObserveRejected(NewConfiguredWorldRejected value)
        {Received.Add(value);trace.Add(name);return false;} // boundary; return is unused by Main
    }
    public int NavigationCancelCalls,NpcCloseCalls,GenericContinuationCalls;
    protected RejectDispatchHarness(NewConfiguredNpcReadClientState state,NewRecordedTaskNavigationIntent navigation)
    {npcClient=state;taskNavigation=navigation;npcApproach=new(Trace,"npc_observer");guideDestination=new(Trace,"guide_observer");}
    protected void CancelRecordedTaskNavigation(){Trace.Add("navigation_cancel");NavigationCancelCalls++;taskNavigation.Cancel();}
    protected void CloseNpc(){Trace.Add("npc_close");NpcCloseCalls++;npcClient.Cancel();}
    protected void GenericContinuation(){Trace.Add("generic_continuation");GenericContinuationCalls++;}
    public abstract void Receive(NewConfiguredWorldRejected rejected);
}
