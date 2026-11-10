using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

// NEW request/reply allocation reviewed separately. No Host registration or default activation here.
public enum NewObservedPreparedStrikeOperation { Open,Prepare,Cancel,Read }
public sealed record NewObservedPreparedStrikeRouteRequest([property:JsonRequired]int Version,[property:JsonRequired]string Mode,[property:JsonRequired]long RequestId,[property:JsonRequired]NewObservedPreparedStrikeOperation Operation,NewObservedPreparedStrikeStart? Start,NewObservedPreparedStrikeControl? Control);
public sealed record NewObservedPreparedStrikeRouteReply(long RequestId,bool Accepted,string Code,NewObservedPreparedStrikeScope? Scope,NewObservedPreparedStrikeState? State)
{ public int Version=>1;public string Mode=>NewConfiguredObservedPreparedStrikeProtocol.Mode; }
public sealed record NewObservedPreparedStrikeRouteEvent(NewObservedPreparedStrikeState State,bool RequiresCommittedReconciliation);
public static class NewConfiguredObservedPreparedStrikeRouteProtocol
{
 public const ushort Request=63073,Reply=63074;
 public const int MaximumRequestBytes=2048;
 static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=8,NumberHandling=JsonNumberHandling.Strict};
 public static NewObservedPreparedStrikeRouteRequest Decode(ReadOnlySpan<byte> bytes)
 {
  if(bytes.Length is <2 or >MaximumRequestBytes)throw new InvalidDataException("prepared_route_budget");
  try
  {
   using var document=JsonDocument.Parse(bytes.ToArray(),new JsonDocumentOptions{MaxDepth=8});Unique(document.RootElement);
   var request=JsonSerializer.Deserialize<NewObservedPreparedStrikeRouteRequest>(bytes,Json)??throw new InvalidDataException("prepared_route_null");Validate(request);return request;
  }
  catch(Exception e)when(e is JsonException or ArgumentException){throw new InvalidDataException("prepared_route_json",e);}
 }
 public static byte[] Encode(NewObservedPreparedStrikeRouteRequest request){Validate(request);byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(request,Json);if(bytes.Length>MaximumRequestBytes)throw new InvalidDataException("prepared_route_budget");return bytes;}
 public static void Validate(NewObservedPreparedStrikeRouteRequest request)
 {
  ArgumentNullException.ThrowIfNull(request);
  if(request.Version!=1||request.Mode!=NewConfiguredObservedPreparedStrikeProtocol.Mode||request.RequestId<1||!Enum.IsDefined(request.Operation))throw new InvalidDataException("prepared_route_identity");
  switch(request.Operation)
  {
   case NewObservedPreparedStrikeOperation.Open:if(request.Start is not null||request.Control is not null)throw new InvalidDataException("prepared_open_body");break;
   case NewObservedPreparedStrikeOperation.Prepare:if(request.Start is null||request.Control is not null)throw new InvalidDataException("prepared_start_body");NewConfiguredObservedPreparedStrikeProtocol.Validate(request.Start);break;
   default:if(request.Control is null||request.Start is not null)throw new InvalidDataException("prepared_control_body");NewConfiguredObservedPreparedStrikeProtocol.Validate(request.Control);break;
  }
 }
 static void Unique(JsonElement element)
 {
  if(element.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var property in element.EnumerateObject()){if(!names.Add(property.Name))throw new InvalidDataException("prepared_route_duplicate");Unique(property.Value);}}
  else if(element.ValueKind==JsonValueKind.Array)foreach(var item in element.EnumerateArray())Unique(item);
 }
}
