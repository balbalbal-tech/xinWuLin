namespace Jianxia2.Client.UI;

// Presentation only. Controller creates this after a strict admitted server
// Inspect reply (Active/Ready only) and binds it to its actual owner. Completed or
// unaccepted tasks are not tracker rows. No RPC, capability or reward.
public sealed record NewSourceTaskTrackerSnapshot(object DisplayOwner,long DisplayRevision,uint QuestId,string Phase,string Title,string ConfirmedObjective)
{public string DefinitionSourceSha256{get;init;}="";}
public interface INewSourceTaskTrackerAdapter
{
 NewSourceTaskTrackerSnapshot? Current{get;}
 bool IsCurrent(NewSourceTaskTrackerSnapshot snapshot);
 bool CanInspect(NewSourceTaskTrackerSnapshot snapshot);
 // Must recheck current source NPC contact/alive/world/owner and pending mutation.
 // This callback may approach the same-map source NPC, then issue readonly Inspect. No task Execute/ACK.
 void RequestInspect(NewSourceTaskTrackerSnapshot snapshot);
}

public sealed class NewSourceTaskTrackerResourceException:Exception
{public NewSourceTaskTrackerResourceException(string message,Exception inner):base(message,inner){}}
