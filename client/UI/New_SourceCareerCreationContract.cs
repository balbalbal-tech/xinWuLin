namespace Jianxia2.Client.UI;
// Presentation only: these are not network opcodes or root-selection capabilities.
public enum NewCareerCreationPhase { Ready, Waiting, OutcomeUnknown, Unavailable }
public sealed record NewCareerCreationSnapshot(object DisplayOwner,long DisplayRevision,NewCareerCreationPhase Phase,string Notice,string NamePolicyId)
{
 // Local exact issued draft, not a claim that the server committed a character.
 public string? IssuedName{get;init;}
 public int? IssuedCareer{get;init;}
}
public interface INewSourceCareerCreationAdapter
{
 NewCareerCreationSnapshot? Current { get; }
 bool IsCurrent(NewCareerCreationSnapshot snapshot);
 bool CanCreate(NewCareerCreationSnapshot snapshot,int career,string name);
 void RequestCreate(NewCareerCreationSnapshot snapshot,int career,string name);
 // Must prove the old exact request is settled (or definitely never sent).
 // A new UI snapshot, socket failure, timeout or Close is not proof.
 bool HasDefinitiveOutcome(NewCareerCreationSnapshot issuedSnapshot);
 void CancelPresentation(NewCareerCreationSnapshot snapshot);
}
public sealed class NewSourceCareerCreationResourceException(string message,Exception inner):Exception(message,inner);
