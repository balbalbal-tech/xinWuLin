using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

public enum NewCharacterLobbyOperation { Authenticate=1,List=2,ConfirmCreate=3,Outcome=4,Select=5 }
public sealed record NewCharacterLobbyRequest(int Version,string Mode,long RequestId,NewCharacterLobbyOperation Operation,
 [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]string? Credential=null,
 [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]string? SessionId=null,
 [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]string? DirectoryId=null,
 [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]long? DirectoryRevision=null,
 [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]Guid? OperationId=null,
 [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]string? Name=null,
 [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]int? Career=null,
 [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]string? SlotId=null)
{
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NewCharacterSelectionRetirementRequest? RetireSelection {get;init;}
}
public sealed record NewCharacterSelectionRetirementRequest(int Version,string Mode,string DirectoryId,long DirectoryRevision,string SessionId,long SelectRequestId,string SlotId);
public sealed record NewCharacterSelectionRetirementProof(int Version,string Mode,string DirectoryId,long DirectoryRevision,string RetiredSessionId,long SelectRequestId,string SlotId,string AuthenticatedSessionId);
public sealed record NewCharacterLobbySelectionResult(string SelectionId,string DirectoryId,long DirectoryRevision,NewCharacterDirectoryRow Character);
public sealed record NewCharacterLobbyResult(int Version,string Mode,long RequestId,NewCharacterLobbyOperation Operation,bool Accepted,string Code,
 [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]string? SessionId=null,
 [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]NewCharacterDirectoryListing? Listing=null,
 [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]NewCharacterCreationOutcome? Creation=null,
 [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]NewCharacterLobbySelectionResult? Selection=null)
{
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NewCharacterSelectionRetirementProof? RetiredSelection {get;init;}
}
public static class NewOrdinaryCharacterLobbyProtocol
{
 public const int Version=1,MaximumRequestBytes=8192,MaximumRequestsPerSession=256;
 public const string Mode="NEW-ordinary-training-careers-lobby-v2",SelectionRetirementMode="NEW-ordinary-character-selection-retirement-v1";
 public const ushort Request=63059,Result=63060;
 public static NewCharacterLobbyRequest Decode(ReadOnlyMemory<byte> bytes)
 {
  if(bytes.Length is <2 or >MaximumRequestBytes)throw new InvalidDataException("lobby_request_budget");
  using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=8});if(doc.RootElement.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("lobby_request_object");
  static void Unique(JsonElement e){if(e.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("lobby_duplicate_field");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())Unique(v);}
  Unique(doc.RootElement);
  var r=JsonSerializer.Deserialize<NewCharacterLobbyRequest>(bytes.Span,NewConfiguredWorldContract.Json)??throw new InvalidDataException("lobby_null");
  if(!Shape(r))throw new InvalidDataException("lobby_shape");return r;
 }
 // create_rejected and the whitelisted name/career codes are pre-Confirm failures
 // for that exact request. An older
 // unknown mutation is not settled by another request's rejection or by NotFound.
 // outcome_unknown requires cold server directory reopen before any more mutation.
 public static NewCharacterLobbyResult DecodeResult(ReadOnlyMemory<byte> bytes)
 {
  if(bytes.Length is <2 or >32768)throw new InvalidDataException("lobby_result_budget");
  using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=12});
  static void Unique(JsonElement e){if(e.ValueKind==JsonValueKind.Object){var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in e.EnumerateObject()){if(!seen.Add(p.Name))throw new InvalidDataException("lobby_duplicate_result_field");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var x in e.EnumerateArray())Unique(x);}
  Unique(doc.RootElement);var r=JsonSerializer.Deserialize<NewCharacterLobbyResult>(bytes.Span,NewConfiguredWorldContract.Json)??throw new InvalidDataException("lobby_null_result");
  if(!Shape(r))throw new InvalidDataException("lobby_result_shape");return r;
 }
 static bool Id(string? value)=>Guid.TryParseExact(value,"N",out var id)&&id!=Guid.Empty;
 static bool Row(NewCharacterDirectoryRow row)=>Id(row.SlotId)&&row.CharacterId is{Length:>0 and <=128}&&row.Name is{Length:>0 and <=64}&&row.Career is 1 or 2 or 3&&row.NamePolicyId==NewOrdinaryCharacterDirectoryContract.NamePolicyId;
 static bool Listing(NewCharacterDirectoryListing x)=>x.Version==1&&Id(x.DirectoryId)&&x.Revision>=0&&x.Rows is{Length:<=16}&&x.Rows.All(r=>r is not null&&Row(r))&&x.Rows.Select(r=>r.SlotId).Distinct().Count()==x.Rows.Length;
 static bool Creation(NewCharacterCreationOutcome x)=>x.Version==1&&Id(x.DirectoryId)&&x.Revision>=0&&x.OperationId!=Guid.Empty&&(x.State=="Committed"?x.Revision>0&&x.Character is not null&&Row(x.Character):x.State is "Pending" or "NotFound"&&x.Character is null);
 public static bool Shape(NewCharacterSelectionRetirementRequest r)=>r.Version==1&&r.Mode==SelectionRetirementMode&&Id(r.DirectoryId)&&r.DirectoryRevision>=0&&Id(r.SessionId)&&r.SelectRequestId>1&&Id(r.SlotId);
 static bool Retirement(NewCharacterLobbyResult r)=>r.RetiredSelection is null||r.Operation==NewCharacterLobbyOperation.Authenticate&&r.Accepted&&r.Listing is not null&&r.RetiredSelection is var p&&
  Shape(new NewCharacterSelectionRetirementRequest(p.Version,p.Mode,p.DirectoryId,p.DirectoryRevision,p.RetiredSessionId,p.SelectRequestId,p.SlotId))&&p.AuthenticatedSessionId==r.SessionId&&p.RetiredSessionId!=r.SessionId&&p.DirectoryId==r.Listing.DirectoryId&&p.DirectoryRevision<=r.Listing.Revision&&r.Listing.Rows is not null&&r.Listing.Rows.Any(x=>x is not null&&x.SlotId==p.SlotId);
 public static bool Shape(NewCharacterLobbyResult r)
 {
  if(r.Version!=1||r.Mode!=Mode||r.RequestId<1||!Enum.IsDefined(r.Operation)||!Retirement(r))return false;
  if(!r.Accepted)
  {
   if(r.Listing is not null||r.Creation is not null||r.Selection is not null)return false;
   return r.Code switch
   {
    "authentication_required"=>r.Operation!=NewCharacterLobbyOperation.Authenticate&&r.SessionId is null,
    "authentication_rejected"=>r.Operation==NewCharacterLobbyOperation.Authenticate&&r.SessionId is null,
    "request_sequence" or "session_rejected"=>Id(r.SessionId),
    "directory_rejected"=>r.Operation!=NewCharacterLobbyOperation.Authenticate&&Id(r.SessionId),
    "create_rejected" or "outcome_unknown" or "name_requires_nfc" or "name_invalid_whitespace" or "name_invalid_text" or "name_length_1_16" or "name_letters_digits_space_only" or "career_not_supported"=>r.Operation==NewCharacterLobbyOperation.ConfirmCreate&&Id(r.SessionId),
    "selection_rejected"=>r.Operation==NewCharacterLobbyOperation.Select&&Id(r.SessionId),
    _=>false
   };
  }
  if(!Id(r.SessionId))return false;
  return r.Operation switch
  {
   NewCharacterLobbyOperation.Authenticate=>r.Code=="authenticated"&&r.Listing is not null&&Listing(r.Listing)&&r.Creation is null&&r.Selection is null,
   NewCharacterLobbyOperation.List=>r.Code=="listed"&&r.Listing is not null&&Listing(r.Listing)&&r.Creation is null&&r.Selection is null,
   NewCharacterLobbyOperation.ConfirmCreate=>r.Code=="created"&&r.Listing is null&&r.Selection is null&&r.Creation is not null&&Creation(r.Creation)&&r.Creation.State=="Committed",
   NewCharacterLobbyOperation.Outcome=>r.Code=="observed"&&r.Listing is null&&r.Selection is null&&r.Creation is not null&&Creation(r.Creation),
   NewCharacterLobbyOperation.Select=>r.Code=="selected_awaiting_gameplay_join"&&r.Listing is null&&r.Creation is null&&r.Selection is not null&&Id(r.Selection.SelectionId)&&Id(r.Selection.DirectoryId)&&r.Selection.DirectoryRevision>=0&&r.Selection.Character is not null&&Row(r.Selection.Character),
   _=>false
  };
 }
 public static bool Shape(NewCharacterLobbyRequest r)
 {
  if(r.Version!=Version||r.Mode!=Mode||r.RequestId<1||!Enum.IsDefined(r.Operation))return false;
  bool auth=r.Operation==NewCharacterLobbyOperation.Authenticate,create=r.Operation==NewCharacterLobbyOperation.ConfirmCreate,outcome=r.Operation==NewCharacterLobbyOperation.Outcome,select=r.Operation==NewCharacterLobbyOperation.Select;
  if(auth)return r.RequestId==1&&r.Credential is{Length:64}&&r.Credential.All(char.IsAsciiHexDigit)&&r.SessionId is null&&r.DirectoryId is null&&r.DirectoryRevision is null&&r.OperationId is null&&r.Name is null&&r.Career is null&&r.SlotId is null&&(r.RetireSelection is null||Shape(r.RetireSelection));
  return r.RetireSelection is null&&r.Credential is null&&Guid.TryParseExact(r.SessionId,"N",out _)&&Guid.TryParseExact(r.DirectoryId,"N",out _)&&
   ((create||select)?r.DirectoryRevision is >=0:r.DirectoryRevision is null)&&
   ((create||outcome)?r.OperationId is not null&&r.OperationId!=Guid.Empty:r.OperationId is null)&&
   (create?r.Name is{Length:>0 and <=64}&&r.Career is not null:r.Name is null&&r.Career is null)&&
   (select?Guid.TryParseExact(r.SlotId,"N",out _):r.SlotId is null);
 }
}
