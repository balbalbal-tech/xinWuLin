using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

// NEW request/reply allocation reviewed separately. No Host registration or default activation here.
public enum NewPreparedStrikeOperation { Open,Prepare,Cancel,Read }
public sealed record NewPreparedStrikeRouteRequest([property:JsonRequired]int Version,[property:JsonRequired]string Mode,[property:JsonRequired]long RequestId,[property:JsonRequired]NewPreparedStrikeOperation Operation,NewPreparedStrikeStart? Start,NewPreparedStrikeControl? Control);
public sealed record NewPreparedStrikeRouteReply(long RequestId,bool Accepted,string Code,NewPreparedStrikeScope? Scope,NewPreparedStrikeState? State)
{ public int Version=>1;public string Mode=>NewConfiguredPreparedStrikeProtocol.Mode; }
public sealed record NewPreparedStrikeRouteEvent(NewPreparedStrikeState State,bool RequiresCommittedReconciliation);
public static class NewConfiguredPreparedStrikeRouteProtocol
{
 public const ushort Request=63071,Reply=63072;
 public const int MaximumRequestBytes=2048;
 static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=8,NumberHandling=JsonNumberHandling.Strict};
 public static NewPreparedStrikeRouteRequest Decode(ReadOnlySpan<byte> bytes)
 {
  if(bytes.Length is <2 or >MaximumRequestBytes)throw new InvalidDataException("prepared_route_budget");
  try
  {
   using var document=JsonDocument.Parse(bytes.ToArray(),new JsonDocumentOptions{MaxDepth=8});Unique(document.RootElement);
   var request=JsonSerializer.Deserialize<NewPreparedStrikeRouteRequest>(bytes,Json)??throw new InvalidDataException("prepared_route_null");Validate(request);return request;
  }
  catch(Exception e)when(e is JsonException or ArgumentException){throw new InvalidDataException("prepared_route_json",e);}
 }
 public static byte[] Encode(NewPreparedStrikeRouteRequest request){Validate(request);byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(request,Json);if(bytes.Length>MaximumRequestBytes)throw new InvalidDataException("prepared_route_budget");return bytes;}
 public static void Validate(NewPreparedStrikeRouteRequest request)
 {
  ArgumentNullException.ThrowIfNull(request);
  if(request.Version!=1||request.Mode!=NewConfiguredPreparedStrikeProtocol.Mode||request.RequestId<1||!Enum.IsDefined(request.Operation))throw new InvalidDataException("prepared_route_identity");
  switch(request.Operation)
  {
   case NewPreparedStrikeOperation.Open:if(request.Start is not null||request.Control is not null)throw new InvalidDataException("prepared_open_body");break;
   case NewPreparedStrikeOperation.Prepare:if(request.Start is null||request.Control is not null)throw new InvalidDataException("prepared_start_body");NewConfiguredPreparedStrikeProtocol.Validate(request.Start);break;
   default:if(request.Control is null||request.Start is not null)throw new InvalidDataException("prepared_control_body");NewConfiguredPreparedStrikeProtocol.Validate(request.Control);break;
  }
 }
 static void Unique(JsonElement element)
 {
  if(element.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var property in element.EnumerateObject()){if(!names.Add(property.Name))throw new InvalidDataException("prepared_route_duplicate");Unique(property.Value);}}
  else if(element.ValueKind==JsonValueKind.Array)foreach(var item in element.EnumerateArray())Unique(item);
 }
}
