using Jianxia2.Shared.ConfiguredWorld;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Client.Business;

// NEW opt-in preparation lifecycle. Ownership is supplied only by authenticated client state.
public sealed record NewPreparedStrikeClientOwner(object Transport,int Generation,int ReceiveGeneration,NewPreparedStrikeScope Scope);
public sealed class NewPreparedStrikeClientState
{
 private NewPreparedStrikeClientOwner? owner;
 private long requestSequence,preparationSequence,activePreparation,attackSequence,pendingRequest;
 private NewPreparedStrikeOperation pendingOperation;
 private bool terminal;
 public bool Enabled {get;private set;}
 public bool Opened {get;private set;}
 public bool Unknown {get;private set;}
 public bool Busy=>pendingRequest>0||activePreparation>0&&!terminal||Unknown;
 public string Code {get;private set;}="retired";
 // Decode validates the actual wire envelope, not read-only computed Mode/Version properties.
 public static NewPreparedStrikeRouteReply Decode(ReadOnlySpan<byte> bytes)
 {
  if(bytes.Length is <2 or >4096)throw new InvalidDataException("prepared_client_reply_budget");
  try
  {
   using var doc=JsonDocument.Parse(bytes.ToArray(),new JsonDocumentOptions{MaxDepth=8});Unique(doc.RootElement);
   var root=doc.RootElement;
   if(root.ValueKind!=JsonValueKind.Object||root.GetProperty("version").GetInt32()!=1||root.GetProperty("mode").GetString()!=NewConfiguredPreparedStrikeProtocol.Mode||
    !root.TryGetProperty("requestId",out _)||!root.TryGetProperty("accepted",out _)||!root.TryGetProperty("code",out _)||!root.TryGetProperty("scope",out _)||!root.TryGetProperty("state",out _))throw new InvalidDataException("prepared_client_wire_fields");
   return JsonSerializer.Deserialize<NewPreparedStrikeRouteReply>(bytes,new JsonSerializerOptions(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=8})??throw new InvalidDataException("prepared_client_wire_null");
  }
  catch(Exception e)when(e is JsonException or InvalidOperationException or KeyNotFoundException or FormatException){throw new InvalidDataException("prepared_client_wire_invalid",e);}
 }
 private static void Unique(JsonElement node)
 {
  if(node.ValueKind==JsonValueKind.Object){var keys=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in node.EnumerateObject()){if(!keys.Add(p.Name))throw new InvalidDataException("prepared_client_wire_duplicate");Unique(p.Value);}}
  else if(node.ValueKind==JsonValueKind.Array)foreach(var v in node.EnumerateArray())Unique(v);
 }
 public bool Matches(NewPreparedStrikeClientOwner current)=>owner is{} old&&ReferenceEquals(old.Transport,current.Transport)&&old.Generation==current.Generation&&old.ReceiveGeneration==current.ReceiveGeneration&&old.Scope==current.Scope;
 public NewPreparedStrikeRouteRequest Open(NewPreparedStrikeClientOwner current,bool explicitEnable)
 {
  if(owner is not null&&(Unknown||Busy||Matches(current)))throw new InvalidOperationException("prepared_client_reopen_locked");
  Retire();if(!explicitEnable)throw new InvalidOperationException("prepared_client_disabled");
  NewConfiguredPreparedStrikeProtocol.Validate(current.Scope);if(current.Generation<1||current.ReceiveGeneration<1)throw new InvalidDataException("prepared_client_owner");
  owner=current;Enabled=true;Code="Opening";return Request(NewPreparedStrikeOperation.Open,null,null);
 }
 private NewPreparedStrikeRouteRequest Request(NewPreparedStrikeOperation operation,NewPreparedStrikeStart? start,NewPreparedStrikeControl? control)
 {pendingOperation=operation;pendingRequest=checked(++requestSequence);return new(1,NewConfiguredPreparedStrikeProtocol.Mode,pendingRequest,operation,start,control);}
 public NewPreparedStrikeRouteRequest Prepare(NewPreparedStrikeClientOwner current,NewConfiguredAll31Attack reserved)
 {
  if(!Matches(current)||!Opened||Busy)throw new InvalidOperationException("prepared_client_not_ready");
  activePreparation=checked(++preparationSequence);attackSequence=reserved.RequestSequence;terminal=false;
  var start=new NewPreparedStrikeStart(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,activePreparation,current.Scope,reserved);
  NewConfiguredPreparedStrikeProtocol.Validate(start);Code="AwaitingPrepare";return Request(NewPreparedStrikeOperation.Prepare,start,null);
 }
 public NewPreparedStrikeRouteRequest? Cancel(NewPreparedStrikeClientOwner current)
 {
  if(!Matches(current)||!Opened||Unknown||pendingRequest>0||activePreparation<1||terminal)return null;
  Code="AwaitingCancel";return Request(NewPreparedStrikeOperation.Cancel,null,new(1,NewConfiguredPreparedStrikeProtocol.Mode,activePreparation,current.Scope));
 }
 public NewPreparedStrikeState? Accept(NewPreparedStrikeClientOwner current,NewPreparedStrikeRouteReply reply)
 {
  if(!Matches(current))return null;
  try
  {
   if(Unknown)throw new InvalidDataException("prepared_client_unknown_locked");
   if(reply.Version!=1||reply.Mode!=NewConfiguredPreparedStrikeProtocol.Mode||reply.RequestId<0)throw new InvalidDataException("prepared_client_reply_identity");
   if(reply.RequestId!=0&&reply.RequestId!=pendingRequest)return null;
   if(pendingRequest>0&&pendingOperation==NewPreparedStrikeOperation.Open)
   {
    if(reply.RequestId!=pendingRequest||reply.State is not null)throw new InvalidDataException("prepared_client_open_reply");
    pendingRequest=0;
    if(!reply.Accepted&&reply.Code=="Rejected:server_disabled"&&reply.Scope is null){Enabled=false;Code=reply.Code;return null;}
    if(!reply.Accepted||reply.Code!="Opened"||reply.Scope!=current.Scope)throw new InvalidDataException("prepared_client_open_scope");
    Opened=true;Code="Opened";return null;
   }
   if(!Opened||reply.Scope!=current.Scope||reply.State is not{} state)throw new InvalidDataException("prepared_client_state_missing");
   NewConfiguredPreparedStrikeProtocol.Validate(state);
   if(state.Scope!=current.Scope||state.PreparationSequence!=activePreparation||state.AttackSequence!=attackSequence)throw new InvalidDataException("prepared_client_state_scope");
   bool envelope=reply.RequestId==0
    ? reply.Code==state.Code&&reply.Accepted==(state.Phase is "Committed" or "Cancelled")
    : reply.Accepted&&(pendingOperation==NewPreparedStrikeOperation.Prepare
      ? reply.Code=="Preparing"&&state.Phase=="Preparing"
      : pendingOperation==NewPreparedStrikeOperation.Cancel&&
        (reply.Code=="Cancelled"&&state.Phase=="Cancelled"||reply.Code=="Terminal"&&state.Phase is "Committed" or "Rejected" or "Cancelled"));
   if(!envelope)throw new InvalidDataException("prepared_client_operation_envelope");
   if(terminal)return null; // Never import a duplicate terminal result into the ordinary reservation twice.
   if(reply.RequestId>0)pendingRequest=0;
   Code=state.Code;
   if(state.Phase=="OutcomeUnknown")throw new InvalidDataException("prepared_client_outcome_unknown");
   if(state.Phase is "Committed" or "Rejected" or "Cancelled"){terminal=true;pendingRequest=0;}
   return state;
  }
  catch{Unknown=true;Code="OutcomeUnknown:reply";throw;}
 }
 public void MarkUnconfirmed(){if(Enabled){Unknown=true;Code="OutcomeUnknown:transport";}}
 public void Retire(){owner=null;Enabled=Opened=Unknown=false;pendingRequest=activePreparation=attackSequence=0;terminal=true;Code="retired";}
}
