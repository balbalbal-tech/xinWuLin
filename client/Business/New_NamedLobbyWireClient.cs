using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

public enum NewNamedLobbyReplyDisposition { Ignored, Admitted, RetiredReadonly }

// Reference-owned handoff, not a credential or a serializable world authorization.
public sealed class NewNamedLobbyHandoff
{
 public string SelectionId{get;}public NewCharacterDirectoryRow Character{get;}
 internal object Lease{get;}internal NewNamedLobbyRequest Request{get;}internal bool Consumed;internal bool CombinedJoin=false;internal string? MultiPartIdentity=null;
 internal NewNamedLobbyHandoff(object lease,NewNamedLobbyRequest request,NewCharacterLobbySelectionResult value)
 {Lease=lease;Request=request;SelectionId=value.SelectionId;Character=value.Character;}
}
// No socket or Main here. The transport owner sends returned packets on the exact supplied lease.
// Call Disconnect on ambiguous send/timeout. Never replace it with a definitive rejection.
public sealed partial class NewNamedLobbyWireClient
{
 sealed record Flight(object Lease,NewCharacterLobbyRequest Packet,NewNamedLobbyRequest? Local);
 sealed record SelectionRecovery(NewNamedLobbyRequest Local,NewCharacterSelectionRetirementRequest Scope);
 SelectionRecovery? selectionRecovery;
 readonly Action<object,NewCharacterLobbyRequest> send;
 readonly Dictionary<long,Flight> flights=new();
 readonly HashSet<long> retiredReadonly=new();
 readonly Queue<long> retiredReadonlyTimeouts=new();
 object? lease;string? session;long sequence;bool authenticated,entered,enteredMultiPart,enteredCombined;
 NewCharacterDirectoryListing? listing;NewNamedLobbyHandoff? handoff;
 public NewNamedLobbyClientState State{get;}
 public bool IsAuthenticated=>authenticated;
 public bool EnteredWorld=>entered&&!enteredMultiPart&&!enteredCombined;
 public bool EnteredCombined=>entered&&enteredCombined;
 public bool EnteredMultiPart=>entered&&enteredMultiPart;
 public NewNamedLobbyHandoff? AwaitingGameplay=>handoff;
 public NewNamedLobbyWireClient(Action<object,NewCharacterLobbyRequest> send)
 {this.send=send;State=new(DispatchLocal);}
 public void Authenticate(object transportLease,string credential)
 {
  ArgumentNullException.ThrowIfNull(transportLease);
  if(lease is not null)throw new InvalidOperationException("lobby_disconnect_before_authentication");
  if(selectionRecovery is not null&&(!ReferenceEquals(State.PendingMutation,selectionRecovery.Local)||selectionRecovery.Local.Settled))selectionRecovery=null;
  var hint=selectionRecovery is {Local:{Unknown:true,Action:NewNamedLobbyAction.Select}} recovery?recovery.Scope:null;
  var packet=new NewCharacterLobbyRequest(1,NewOrdinaryCharacterLobbyProtocol.Mode,1,NewCharacterLobbyOperation.Authenticate,Credential:credential){RetireSelection=hint};
  if(!NewOrdinaryCharacterLobbyProtocol.Shape(packet))throw new InvalidDataException("lobby_auth_input");
  lease=transportLease;sequence=1;entered=false;enteredMultiPart=false;enteredCombined=false;Send(packet,null);
 }
 public void Disconnect(object transportLease)
 {
  if(!ReferenceEquals(lease,transportLease))return;
  State.Disconnect();lease=null;session=null;authenticated=false;entered=false;enteredMultiPart=false;enteredCombined=false;handoff=null;listing=null;flights.Clear();retiredReadonly.Clear();retiredReadonlyTimeouts.Clear();
 }
 void Send(NewCharacterLobbyRequest packet,NewNamedLobbyRequest? local)
 {
  var current=lease??throw new InvalidOperationException("lobby_no_transport");
  flights.Add(packet.RequestId,new(current,packet,local));
  // Registration precedes calling transport. A throw may mean bytes were partially sent.
  if(local is not null)State.ObserveSendAccepted(local);
  try{send(current,packet);}catch{Disconnect(current);throw;}
 }
 void DispatchLocal(NewNamedLobbyRequest request)
 {
  if(!authenticated||lease is null||handoff is not null||!ReferenceEquals(request.Owner,lease))throw new InvalidOperationException("lobby_not_admitted");
  var op=request.Action switch{NewNamedLobbyAction.List=>NewCharacterLobbyOperation.List,NewNamedLobbyAction.Create=>NewCharacterLobbyOperation.ConfirmCreate,NewNamedLobbyAction.Outcome=>NewCharacterLobbyOperation.Outcome,NewNamedLobbyAction.Select=>NewCharacterLobbyOperation.Select,_=>throw new InvalidDataException("lobby_local_action")};
  var packet=new NewCharacterLobbyRequest(1,NewOrdinaryCharacterLobbyProtocol.Mode,++sequence,op,SessionId:session,DirectoryId:request.DirectoryId,
   DirectoryRevision:op is NewCharacterLobbyOperation.ConfirmCreate or NewCharacterLobbyOperation.Select?request.DirectoryRevision:null,
   OperationId:op is NewCharacterLobbyOperation.ConfirmCreate or NewCharacterLobbyOperation.Outcome?request.OperationId:null,
   Name:request.Name,Career:request.Career,SlotId:request.Selection?.SlotId);
  if(!NewOrdinaryCharacterLobbyProtocol.Shape(packet))throw new InvalidDataException("lobby_outgoing_shape");
  if(op==NewCharacterLobbyOperation.Select)
   selectionRecovery=new(request,new(1,NewOrdinaryCharacterLobbyProtocol.SelectionRetirementMode,request.DirectoryId,request.DirectoryRevision,session!,packet.RequestId,request.Selection!.SlotId));
  Send(packet,request);
 }
 // Exact local retirement IDs are only timeout bookkeeping, never mutation outcomes.
 public long[] TakeRetiredReadonlyTimeouts(object transportLease)
 {
  if(!ReferenceEquals(lease,transportLease))return [];
  var ids=retiredReadonlyTimeouts.ToArray();retiredReadonlyTimeouts.Clear();return ids;
 }
 public bool Admit(object transportLease,ReadOnlyMemory<byte> payload)=>AdmitWithDisposition(transportLease,payload)==NewNamedLobbyReplyDisposition.Admitted;
 public NewNamedLobbyReplyDisposition AdmitWithDisposition(object transportLease,ReadOnlyMemory<byte> payload)
 {
  if(!ReferenceEquals(lease,transportLease))return NewNamedLobbyReplyDisposition.Ignored;
  try
  {
   var before=State.PendingRead;var decoded=NewOrdinaryCharacterLobbyProtocol.DecodeResult(payload);
   var disposition=AdmitDecoded(transportLease,decoded);
   // Only an actually admitted reply's state transition proves retirement of a
   // DIFFERENT exact readonly request. No timer expiry/Admit(false) inference.
   if(disposition==NewNamedLobbyReplyDisposition.Admitted&&before is not null&&!ReferenceEquals(before,State.PendingRead)&&ReferenceEquals(before.Owner,transportLease)&&before.Action is NewNamedLobbyAction.List or NewNamedLobbyAction.Outcome)
    foreach(var pair in flights.Where(x=>x.Key!=decoded.RequestId&&ReferenceEquals(x.Value.Lease,transportLease)&&ReferenceEquals(x.Value.Local,before)))
     if(retiredReadonly.Add(pair.Key))retiredReadonlyTimeouts.Enqueue(pair.Key);
   return disposition;
  }
  catch{Disconnect(transportLease);throw;}
 }
 NewNamedLobbyReplyDisposition AdmitDecoded(object transportLease,NewCharacterLobbyResult result)
 {
  if(!flights.TryGetValue(result.RequestId,out var flight)||!ReferenceEquals(flight.Lease,transportLease))return NewNamedLobbyReplyDisposition.Ignored;
  if(result.Operation!=flight.Packet.Operation)throw new InvalidDataException("lobby_reply_operation");
  bool auth=result.Operation==NewCharacterLobbyOperation.Authenticate;
  if(!auth&&result.SessionId!=session)throw new InvalidDataException("lobby_reply_session");
  if(!result.Accepted)
  {
   if(auth){Disconnect(transportLease);return NewNamedLobbyReplyDisposition.Admitted;}
   var local=flight.Local!;
   if(result.Code=="outcome_unknown"){State.AmbiguousFailure(local);Disconnect(transportLease);return NewNamedLobbyReplyDisposition.Admitted;}
   bool preCreate=result.Operation==NewCharacterLobbyOperation.ConfirmCreate&&result.Code is "create_rejected" or "name_requires_nfc" or "name_invalid_whitespace" or "name_invalid_text" or "name_length_1_16" or "name_letters_digits_space_only" or "career_not_supported";
   bool preSelect=result.Operation==NewCharacterLobbyOperation.Select&&result.Code=="selection_rejected";
   if(preCreate||preSelect)State.AdmitPreExecutionRejection(local);
   else State.AmbiguousFailure(local);
   flights.Remove(result.RequestId);return NewNamedLobbyReplyDisposition.Admitted;
  }
  if(auth)
  {
   var retirement=result.RetiredSelection;
   SelectionRecovery? recovered=null;
   if(retirement is not null)
   {
    recovered=selectionRecovery;var hint=flight.Packet.RetireSelection;
    if(hint is null||recovered is null||hint!=recovered.Scope||
     !ReferenceEquals(State.PendingMutation,recovered.Local)||!recovered.Local.Unknown||recovered.Local.Settled||recovered.Local.Action!=NewNamedLobbyAction.Select||
     retirement.Version!=hint.Version||retirement.Mode!=hint.Mode||retirement.DirectoryId!=hint.DirectoryId||retirement.DirectoryRevision!=hint.DirectoryRevision||
     retirement.RetiredSessionId!=hint.SessionId||retirement.SelectRequestId!=hint.SelectRequestId||retirement.SlotId!=hint.SlotId||retirement.AuthenticatedSessionId!=result.SessionId)
     throw new InvalidDataException("lobby_selection_retirement_scope");
   }
   State.BindAuthenticatedDirectory(transportLease,result.Listing!);
   if(recovered is not null)
   {
    if(!State.AdmitRetiredSelection(recovered.Local,transportLease))throw new InvalidDataException("lobby_selection_retirement_owner");
    selectionRecovery=null;
   }
   session=result.SessionId;listing=result.Listing! with{Rows=result.Listing!.Rows.ToArray()};authenticated=true;State.ShowSelector();
  }
  else switch(result.Operation)
  {
   case NewCharacterLobbyOperation.List:
    if(!State.AdmitListing(flight.Local!,result.Listing!))return RetireReadonly(flight,result);
    listing=result.Listing! with{Rows=result.Listing!.Rows.ToArray()};break;
   case NewCharacterLobbyOperation.ConfirmCreate:
   case NewCharacterLobbyOperation.Outcome:
    if(!State.AdmitCreationOutcome(flight.Local!,result.Creation!))return result.Operation==NewCharacterLobbyOperation.Outcome?RetireReadonly(flight,result):NewNamedLobbyReplyDisposition.Ignored;break;
   case NewCharacterLobbyOperation.Select:
    var request=flight.Local!;var value=result.Selection!;
    var expected=listing?.Rows.SingleOrDefault(x=>x.SlotId==request.Selection!.SlotId);
    if(!ReferenceEquals(State.PendingMutation,request)||!ReferenceEquals(request.Owner,transportLease)||value.DirectoryId!=request.DirectoryId||value.DirectoryRevision!=request.DirectoryRevision||value.Character!=expected||handoff is not null)throw new InvalidDataException("lobby_selected_scope");
    if(!State.AwaitSelectedGameplay(request))return NewNamedLobbyReplyDisposition.Ignored;handoff=new(transportLease,request,value);break;
   default:throw new InvalidDataException("lobby_reply_action");
  }
  flights.Remove(result.RequestId);return NewNamedLobbyReplyDisposition.Admitted;
 }
 // Reached only after actual codec, current transport, request/op and SessionId checks.
 // This is a transport receipt for a retired readonly flight, NOT a state admission.
 private NewNamedLobbyReplyDisposition RetireReadonly(Flight flight,NewCharacterLobbyResult result)
 {
  var local=flight.Local;
  if(!retiredReadonly.Contains(result.RequestId)||local is null||!ReferenceEquals(local.Owner,lease)||ReferenceEquals(State.PendingRead,local)||local.Action is not(NewNamedLobbyAction.List or NewNamedLobbyAction.Outcome))return NewNamedLobbyReplyDisposition.Ignored;
  if(local.Action==NewNamedLobbyAction.List)
  {
   if(result.Operation!=NewCharacterLobbyOperation.List||result.Listing is not{} list||list.DirectoryId!=local.DirectoryId||list.Revision<local.DirectoryRevision)throw new InvalidDataException("lobby_retired_list_scope");
  }
  else
  {
   if(result.Operation!=NewCharacterLobbyOperation.Outcome||result.Creation is not{} outcome||outcome.DirectoryId!=local.DirectoryId||outcome.OperationId!=local.OperationId||outcome.State!="Committed"&&outcome.Revision<local.DirectoryRevision)throw new InvalidDataException("lobby_retired_outcome_scope");
  }
  flights.Remove(result.RequestId);retiredReadonly.Remove(result.RequestId);return NewNamedLobbyReplyDisposition.RetiredReadonly;
 }
 public NewConfiguredWorldJoinRequest? ConsumeGameplayJoin(object transportLease,NewNamedLobbyHandoff value,NewConfiguredWorldJoinRequest normalRequest)
 {
  if(!ReferenceEquals(lease,transportLease)||!ReferenceEquals(handoff,value)||!ReferenceEquals(value.Lease,transportLease)||value.Consumed)return null;
  if(normalRequest.AccessToken.Length!=0||normalRequest.DirectorySelectionId is not null||normalRequest.Version!=NewConfiguredWorldContract.Version||normalRequest.Profile!=NewConfiguredWorldContract.Profile)throw new InvalidDataException("lobby_join_request");
  value.Consumed=true;return normalRequest with{DirectorySelectionId=value.SelectionId};
 }
 // Caller MUST first run the existing normal gameplay contract admission. This adds lobby
 // selection/character/lease correlation; it is not a substitute for world capability checks.
 public bool ObserveAdmittedGameplayJoin(object transportLease,NewNamedLobbyHandoff value,NewConfiguredWorldJoinResult admitted)
 {
  if(!ReferenceEquals(lease,transportLease)||!ReferenceEquals(handoff,value)||!value.Consumed||value.MultiPartIdentity is not null||entered)return false;
  if(!admitted.Accepted||admitted.Position is null||admitted.OrdinaryPlayerLifeCharacterId!=value.Character.CharacterId)throw new InvalidDataException("lobby_gameplay_join_selection");
  NewConfiguredWorldContract.Validate(admitted.Position);
  if(!State.AdmitSelectedGameplay(value.Request))return false;
  selectionRecovery=null;entered=true;authenticated=false;flights.Clear();retiredReadonly.Clear();retiredReadonlyTimeouts.Clear();handoff=null;return true;
 }
}
