using System.Collections.Immutable;
namespace Jianxia2.Client.UI;
// Local presentation model. OpaqueId is server-directory identity, never a path/token/RoleIndex.
public sealed record NewRoleSelectionRow(string OpaqueId,string Name,int Career);
public enum NewRoleSelectionPhase { Ready, Waiting, OutcomeUnknown, Unavailable }
public sealed record NewRoleSelectionSnapshot(object DisplayOwner,long DirectoryRevision,NewRoleSelectionPhase Phase,ImmutableArray<NewRoleSelectionRow> Rows,string Notice);
public interface INewSourceRoleSelectionAdapter
{
 NewRoleSelectionSnapshot? Current{get;}
 bool IsCurrent(NewRoleSelectionSnapshot snapshot);
 bool CanSelect(NewRoleSelectionSnapshot snapshot,string opaqueId);
 void RequestSelect(NewRoleSelectionSnapshot snapshot,string opaqueId);
 // Only an exact old Select request definitive result or proven-never-sent.
 // New directory revision, Close, socket failure, timeout or new view owner is not proof.
 bool HasDefinitiveOutcome(NewRoleSelectionSnapshot issuedSnapshot);
 void CancelPresentation(NewRoleSelectionSnapshot snapshot);
}
public sealed class NewSourceRoleSelectionResourceException(string message,Exception inner):Exception(message,inner);
