using Jianxia2.Shared.ConfiguredWorld;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Client.Business;

// NEW explicit schema14 v2 client. Uses the real observed-context Host route, not original skill701.
// Socket completion is not settlement. Unknown stays locked until the owning session is retired.
public sealed record NewObservedPreparedStrikeClientOwner(object Transport,int Generation,int ReceiveGeneration,NewObservedPreparedStrikeScope Scope);
public sealed class NewObservedPreparedStrikeClientState
{
 private NewObservedPreparedStrikeClientOwner? owner;
 private long requestSequence,preparationSequence,activePreparation,attackSequence,pendingRequest;
 private NewObservedPreparedStrikeOperation pendingOperation;
 private bool terminal;
 public bool Enabled {get;private set;}
 public bool Opened {get;private set;}
 public bool Unknown {get;private set;}
 public bool Busy=>pendingRequest>0||activePreparation>0&&!terminal||Unknown;
 public string Code {get;private set;}="retired";
 // Decode validates the actual wire envelope, not read-only computed Mode/Version properties.
 public static NewObservedPreparedStrikeRouteReply Decode(ReadOnlySpan<byte> bytes)
 {
  if(bytes.Length is <2 or >4096)throw new InvalidDataException("observed_prepared_client_reply_budget");
  try
  {
   using var doc=JsonDocument.Parse(bytes.ToArray(),new JsonDocumentOptions{MaxDepth=8});Unique(doc.RootElement);
   var root=doc.RootElement;
   if(root.ValueKind!=JsonValueKind.Object||root.GetProperty("version").GetInt32()!=1||root.GetProperty("mode").GetString()!=NewConfiguredObservedPreparedStrikeProtocol.Mode||
    !root.TryGetProperty("requestId",out _)||!root.TryGetProperty("accepted",out _)||!root.TryGetProperty("code",out _)||!root.TryGetProperty("scope",out _)||!root.TryGetProperty("state",out _))throw new InvalidDataException("observed_prepared_client_wire_fields");
   return JsonSerializer.Deserialize<NewObservedPreparedStrikeRouteReply>(bytes,new JsonSerializerOptions(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=8})??throw new InvalidDataException("observed_prepared_client_wire_null");
  }
  catch(Exception e)when(e is JsonException or InvalidOperationException or KeyNotFoundException or FormatException){throw new InvalidDataException("observed_prepared_client_wire_invalid",e);}
 }
 private static void Unique(JsonElement node)
 {
  if(node.ValueKind==JsonValueKind.Object){var keys=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in node.EnumerateObject()){if(!keys.Add(p.Name))throw new InvalidDataException("observed_prepared_client_wire_duplicate");Unique(p.Value);}}
  else if(node.ValueKind==JsonValueKind.Array)foreach(var v in node.EnumerateArray())Unique(v);
 }
 public static string? RequestedMode(bool enabled,bool legacyEnabled)
 {
  if(enabled&&legacyEnabled)throw new InvalidDataException("observed_prepared_client_mutually_exclusive");
  return enabled?NewConfiguredObservedPreparedStrikeProtocol.Mode:null;
 }
 public static void ValidateJoin(bool enabled,bool legacyEnabled,string? acceptedMode)
 {
  if(acceptedMode!=RequestedMode(enabled,legacyEnabled))throw new InvalidDataException("observed_prepared_client_join_mode");
 }
 // FieldAiNow is milliseconds. This is a response deadline, not the 300ms preparation duration.
 public const double ResponseTimeoutMilliseconds=30_000d;
 public static bool ResponseExpired(double nowMilliseconds,double sentMilliseconds)=>
  !double.IsFinite(nowMilliseconds)||!double.IsFinite(sentMilliseconds)||nowMilliseconds<sentMilliseconds||
  nowMilliseconds-sentMilliseconds>=ResponseTimeoutMilliseconds;
 public static void ValidateJoinCapabilities(bool enabled,bool legacyEnabled,NewConfiguredWorldJoinResult join)
 {
  ArgumentNullException.ThrowIfNull(join);ValidateJoin(enabled,legacyEnabled,join.ObservedPreparedStrikeMode);
  if(!enabled)return;
  if(!join.Accepted||join.Position is not{} p||join.Default1267 is not null||join.FieldAiMode is not null||join.PlayerHealthMode is not null||
   join.CombatMode!=NewConfiguredAll31CombatProtocol.Mode||join.ManualLevelMode!=NewConfiguredManualLevelProtocol.Mode||
   join.GuideConnectionGeneration is not >0||join.OrdinaryPlayerLifeConnectionGeneration!=join.GuideConnectionGeneration||
   join.OrdinaryPlayerLifeMode!=NewConfiguredOrdinaryPlayerLifeProtocol.Mode||join.OrdinaryPoseMode!=NewConfiguredOrdinaryPoseProtocol.Mode||
   join.OrdinaryReactionMode!=NewConfiguredOrdinaryReactionProtocol.Mode||join.OrdinaryReactionCharacterId!=join.OrdinaryPlayerLifeCharacterId||
   join.OrdinaryPlayerLifeCharacterId is not{Length:>0 and <=128} character||join.All31CombatInstanceId is not{} instance)
   throw new InvalidDataException("observed_prepared_client_join_capabilities");
  // Reuse the real shared ordinary owner contract; no guessed life sequence or fallback identity.
  NewConfiguredOrdinaryPlayerLifeProtocol.Validate(new NewOrdinaryPlayerLifeScope(character,join.GuideConnectionGeneration.Value,
   p.ClientMapId,p.RuntimeMapId,p.MapEpoch,instance));
 }
 public bool Matches(NewObservedPreparedStrikeClientOwner current)=>owner is{} old&&ReferenceEquals(old.Transport,current.Transport)&&old.Generation==current.Generation&&old.ReceiveGeneration==current.ReceiveGeneration&&old.Scope==current.Scope;
 public NewObservedPreparedStrikeRouteRequest Open(NewObservedPreparedStrikeClientOwner current,bool explicitEnable)
 {
  if(owner is not null&&(Unknown||Busy||Matches(current)))throw new InvalidOperationException("observed_prepared_client_reopen_locked");
  Retire();if(!explicitEnable)throw new InvalidOperationException("observed_prepared_client_disabled");
  NewConfiguredObservedPreparedStrikeProtocol.Validate(current.Scope);if(current.Transport is null||current.Generation<1||current.ReceiveGeneration<1)throw new InvalidDataException("observed_prepared_client_owner");
  owner=current;Enabled=true;Code="Opening";return Request(NewObservedPreparedStrikeOperation.Open,null,null);
 }
 private NewObservedPreparedStrikeRouteRequest Request(NewObservedPreparedStrikeOperation operation,NewObservedPreparedStrikeStart? start,NewObservedPreparedStrikeControl? control)
 {pendingOperation=operation;pendingRequest=checked(++requestSequence);return new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,pendingRequest,operation,start,control);}
 public NewObservedPreparedStrikeRouteRequest Prepare(NewObservedPreparedStrikeClientOwner current,NewConfiguredAll31Attack reserved)
 {
  if(!Matches(current)||!Opened||Busy)throw new InvalidOperationException("observed_prepared_client_not_ready");
  long next=checked(preparationSequence+1);
  var start=new NewObservedPreparedStrikeStart(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,NewConfiguredObservedPreparedStrikeProtocol.Slot,next,current.Scope,reserved);
  NewConfiguredObservedPreparedStrikeProtocol.Validate(start);
  activePreparation=preparationSequence=next;attackSequence=reserved.RequestSequence;terminal=false;Code="AwaitingPrepare";return Request(NewObservedPreparedStrikeOperation.Prepare,start,null);
 }
 public NewObservedPreparedStrikeRouteRequest? Cancel(NewObservedPreparedStrikeClientOwner current)
 {
  if(!Matches(current)||!Opened||Unknown||pendingRequest>0||activePreparation<1||terminal)return null;
  Code="AwaitingCancel";return Request(NewObservedPreparedStrikeOperation.Cancel,null,new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,activePreparation,current.Scope));
 }
 public NewObservedPreparedStrikeState? Accept(NewObservedPreparedStrikeClientOwner current,NewObservedPreparedStrikeRouteReply reply)
 {
  if(!Matches(current))return null;
  try
  {
   if(Unknown)throw new InvalidDataException("observed_prepared_client_unknown_locked");
   if(reply.Version!=1||reply.Mode!=NewConfiguredObservedPreparedStrikeProtocol.Mode||reply.RequestId<0||reply.Code is not{Length:>0 and <=96}||reply.Code.Any(char.IsControl))throw new InvalidDataException("observed_prepared_client_reply_identity");
   // A well-formed old scope is retired data, never a current operation or an unlock.
   if(reply.Scope is not null){NewConfiguredObservedPreparedStrikeProtocol.Validate(reply.Scope);if(reply.Scope!=current.Scope)return null;}
   if(reply.RequestId!=0&&reply.RequestId!=pendingRequest)return null;
   if(pendingRequest>0&&pendingOperation==NewObservedPreparedStrikeOperation.Open)
   {
    if(reply.RequestId!=pendingRequest||reply.State is not null)throw new InvalidDataException("observed_prepared_client_open_reply");
    pendingRequest=0;
    if(!reply.Accepted&&reply.Code=="Rejected:server_disabled"&&reply.Scope is null){Enabled=false;Code=reply.Code;return null;}
    if(!reply.Accepted||reply.Code!="Opened"||reply.Scope!=current.Scope)throw new InvalidDataException("observed_prepared_client_open_scope");
    Opened=true;Code="Opened";return null;
   }
   if(!Opened||reply.Scope!=current.Scope||reply.State is not{} state)throw new InvalidDataException("observed_prepared_client_state_missing");
   NewConfiguredObservedPreparedStrikeProtocol.Validate(state);
   if(state.Scope!=current.Scope||state.PreparationSequence!=activePreparation||state.AttackSequence!=attackSequence)throw new InvalidDataException("observed_prepared_client_state_scope");
   bool envelope=reply.RequestId==0
    ? (state.Phase is "Committed" or "Rejected" or "Cancelled" or "OutcomeUnknown")&&
      reply.Code==state.Code&&reply.Accepted==(state.Phase is "Committed" or "Cancelled")
    : reply.Accepted&&(pendingOperation==NewObservedPreparedStrikeOperation.Prepare
      ? reply.Code=="Preparing"&&state.Phase=="Preparing"
      : pendingOperation==NewObservedPreparedStrikeOperation.Cancel&&
        (reply.Code=="Cancelled"&&state.Phase=="Cancelled"||reply.Code=="Terminal"&&state.Phase is "Committed" or "Rejected" or "Cancelled"));
   if(!envelope)throw new InvalidDataException("observed_prepared_client_operation_envelope");
   if(terminal)return null; // Never import a duplicate terminal result into the ordinary reservation twice.
   if(reply.RequestId>0)pendingRequest=0;
   Code=state.Code;
   if(state.Phase=="OutcomeUnknown")throw new InvalidDataException("observed_prepared_client_outcome_unknown");
   if(state.Phase is "Committed" or "Rejected" or "Cancelled"){terminal=true;pendingRequest=0;}
   return state;
  }
  catch{Unknown=true;Code="OutcomeUnknown:reply";throw;}
 }
 public void MarkUnconfirmed(){if(Enabled){Unknown=true;Code="OutcomeUnknown:transport";}}
 public void Retire(){owner=null;Enabled=Opened=Unknown=false;pendingRequest=activePreparation=attackSequence=0;terminal=true;Code="retired";}
}
