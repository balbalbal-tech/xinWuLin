using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// One serialized listener lifetime only. No durable receipt or cold-start attestation.
// Eviction is a memory budget: old unresolved clients remain conservatively locked.
internal sealed class NewOrdinaryCharacterSelectionRetirements
{
 internal const int MaximumRecords=1024;
 readonly Dictionary<(string Session,long Request),NewCharacterSelectionRetirementRequest> retired=new();
 readonly Queue<(string Session,long Request)> order=new();
 internal void DisposeAndRecord(INewCharacterRootSession gameplay,NewCharacterSelectionRetirementRequest scope)
 {
  gameplay.Dispose(); // If uncertain/failing, no proof can be recorded.
  RecordRetired(scope);
 }
 internal void RecordRetired(NewCharacterSelectionRetirementRequest scope)
 {
  if(!NewOrdinaryCharacterLobbyProtocol.Shape(scope))throw new InvalidDataException("selection_retirement_scope");
  var key=(scope.SessionId,scope.SelectRequestId);
  if(retired.TryGetValue(key,out var previous)){if(previous!=scope)throw new InvalidDataException("selection_retirement_conflict");return;}
  retired.Add(key,scope);order.Enqueue(key);
  while(order.Count>MaximumRecords)retired.Remove(order.Dequeue());
 }
 internal NewCharacterSelectionRetirementProof? Prove(NewCharacterSelectionRetirementRequest? requested,string authenticatedSession,NewCharacterDirectoryListing listing)
 {
  if(requested is null)return null;
  if(!NewOrdinaryCharacterLobbyProtocol.Shape(requested))throw new InvalidDataException("selection_retirement_request");
  if(requested.DirectoryId!=listing.DirectoryId||requested.DirectoryRevision>listing.Revision||requested.SessionId==authenticatedSession||
   !listing.Rows.Any(x=>x.SlotId==requested.SlotId)||!retired.TryGetValue((requested.SessionId,requested.SelectRequestId),out var actual)||actual!=requested)return null;
  return new(1,NewOrdinaryCharacterLobbyProtocol.SelectionRetirementMode,actual.DirectoryId,actual.DirectoryRevision,actual.SessionId,actual.SelectRequestId,actual.SlotId,authenticatedSession);
 }
}
