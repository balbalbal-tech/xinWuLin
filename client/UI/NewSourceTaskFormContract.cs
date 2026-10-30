namespace Jianxia2.Client.UI;

// Local presentation contract, NOT a wire protocol or a quest capability.
// The controller admits protocol/source/owner first and retains the actual token.
public enum NewSourceTaskFormAction { Accept, Submit, BeginTalk }
public sealed record NewSourceTaskFormSnapshot(object DisplayOwner,long DisplayRevision,uint QuestId,
    string Title,string ConditionText,string KnownRewardText,string? SourceDescription,
    NewSourceTaskFormAction? Action,bool CanExecute,bool Waiting,bool OutcomeUnknown);
public interface INewSourceTaskFormAdapter
{
    // Stable immutable object until the controller replaces its admitted snapshot.
    // DisplayOwner belongs to a real authenticated owner lease, not each reopen.
    NewSourceTaskFormSnapshot? Current { get; }
    bool IsCurrent(NewSourceTaskFormSnapshot snapshot);
    // Exact request has a definitive admitted reply/receipt, or the controller
    // proves this exact snapshot never produced a request/send. A new
    // ready display, timeout, close, cancellation or reconnect alone is NOT proof.
    bool HasDefinitiveOutcome(NewSourceTaskFormSnapshot snapshot);
    // Must recheck exact owner/root/capability, consume once, and retain uncertain
    // outcomes outside this view. The renderer cannot create or reset authority.
    void Request(NewSourceTaskFormSnapshot snapshot,NewSourceTaskFormAction action);
    // Presentation cancellation only, never quest completion/deletion or unlock.
    void Dismiss(NewSourceTaskFormSnapshot snapshot);
}
