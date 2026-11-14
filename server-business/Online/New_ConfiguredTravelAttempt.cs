using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// One instance per authenticated transport. Never reconstructed on a map/life change.
internal sealed class NewConfiguredTravelLedger(NewTravelAgreement agreement)
{
 readonly Dictionary<long,NewConfiguredTravelAttempt> entries=[];
 long highWater;
 internal NewTravelAgreement Agreement {get;}=agreement;
 internal bool TryReplay(NewTravelCorrelatedRequest request,out NewConfiguredTravelAttempt? attempt)
 {
  NewConfiguredTravelResultProtocol.Validate(request);
  if(request.Agreement!=Agreement)throw new InvalidDataException("travel_scope_mismatch");
  if(entries.TryGetValue(request.RequestId,out attempt))
  {if(attempt.Request!=request)throw new InvalidDataException("travel_id_fingerprint_conflict");return true;}
  if(request.RequestId<=highWater)throw new InvalidDataException("travel_retired_id");
  return false;
 }
 internal NewConfiguredTravelAttempt Reserve(NewTravelCorrelatedRequest request)
 {
  if(TryReplay(request,out _))throw new InvalidDataException("travel_duplicate_reserve");
  if(entries.Values.Any(a=>!a.Finalized))throw new InvalidDataException("travel_attempt_in_progress");
  highWater=request.RequestId;
  while(entries.Count>=32)entries.Remove(entries.Keys.Min());
  var attempt=new NewConfiguredTravelAttempt(request);entries.Add(request.RequestId,attempt);return attempt;
 }
}
internal sealed class NewConfiguredTravelAttempt(NewTravelCorrelatedRequest request)
{
 internal NewTravelCorrelatedRequest Request {get;}=request;
 internal bool Finalized {get;private set;}
 bool attempted;MapJournal? journal;NewConfiguredWorldPosition? destination;string? expectedKind;
 NewTravelCorrelatedResult? result;
 internal void BeforeMutation(NewConfiguredWorldPosition target)
 {if(attempted||Finalized)throw new InvalidDataException("travel_duplicate_attempt");destination=target;attempted=true;}
 // Called on the actual newly-created journal before the first core initialization commit.
 // Never invokes caller code and never alters the journal or constructor control flow.
 internal void Attach(MapJournal candidate,string kind,NewConfiguredWorldPosition target)
 {
  try{if(attempted&&journal is null&&destination==target&&kind is "Genesis" or "Resume"){journal=candidate;expectedKind=kind;}}catch{}
 }
 internal NewTravelCorrelatedResult Observe()
 {
  bool committed=false;
  try
  {
   var r=journal?.EntryCommitReceipt;var d=destination;var q=Request;
   committed=r is not null&&d is not null&&r.Kind==expectedKind&&r.Entry.Alive&&
    r.Entry.CharacterId==q.Agreement.CharacterId&&r.Entry.ConnectionGeneration==q.Agreement.ConnectionGeneration&&
    r.Entry.Position.MapId==(int)d.ClientMapId&&r.Entry.Position.MapEpoch==d.MapEpoch&&r.Entry.Position.Revision==d.Revision&&
    r.Entry.Position.X==d.X&&r.Entry.Position.Y==0&&r.Entry.Position.Z==d.Z&&r.CharacterId==q.Agreement.CharacterId&&
    r.MapId==d.ClientMapId&&r.MapEpoch==d.MapEpoch&&r.RuntimeMapId==(uint)d.RuntimeMapId&&
    NewConfiguredTravelResultProtocol.Hex(r.MutationSha256,64)&&NewConfiguredTravelResultProtocol.Hex(r.Checkpoint,64);
  }catch{ /* Unavailable evidence remains unknown, never noncommit. */ }
  if(result?.Outcome==NewTravelOutcome.Committed)return result;
  if(committed)
  {
   if(result?.Outcome==NewTravelOutcome.NotCommitted)throw new InvalidDataException("travel_terminal_conflict");
   result=new(Request,NewTravelOutcome.Committed,"destination_commit_confirmed",destination);
  }
  else if(result is null)result=new(Request,attempted?NewTravelOutcome.OutcomeUnknown:NewTravelOutcome.NotCommitted,
    attempted?"destination_outcome_unknown":"not_attempted");
  return result;
 }
 internal NewTravelCorrelatedResult Finish(){Finalized=true;return Observe();}
}
