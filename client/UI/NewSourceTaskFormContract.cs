namespace Jianxia2.Client.UI;

// Local presentation contract, NOT a wire protocol or a quest capability.
// The controller admits protocol/source/owner first and retains the actual token.
public enum NewSourceTaskFormAction { Accept, Submit, BeginTalk, Inspect, Explore }
public sealed record NewSourceTaskFormSnapshot(object DisplayOwner,long DisplayRevision,uint QuestId,
    string Title,string ConditionText,string KnownRewardText,string? SourceDescription,
    NewSourceTaskFormAction? Action,bool CanExecute,bool Waiting,bool OutcomeUnknown);
public interface INewSourceTaskFormAdapter
{
    // Stable immutable object until the controller replaces its admitted snapshot.
    // DisplayOwner belongs to a real authenticated owner lease, not each reopen.
    NewSourceTaskFormSnapshot? Current { get; }
    bool IsCurrent(NewSourceTaskFormSnapshot snapshot);
    // Exact request has an admitted definitive outcome, this exact snapshot
    // never produced a request/send, or its strictly readonly Inspect has been
    // retired. A readonly failure/timeout/close settles ONLY that read request.
    // It is NEVER proof for Execute/ACK; a new ready display, timeout, close,
    // cancellation or reconnect cannot resolve an uncertain mutation.
    bool HasDefinitiveOutcome(NewSourceTaskFormSnapshot snapshot);
    // Must recheck exact owner/root/capability, consume once, and retain uncertain
    // outcomes outside this view. The renderer cannot create or reset authority.
    void Request(NewSourceTaskFormSnapshot snapshot,NewSourceTaskFormAction action);
    // Presentation cancellation only, never quest completion/deletion or unlock.
    void Dismiss(NewSourceTaskFormSnapshot snapshot);
}
