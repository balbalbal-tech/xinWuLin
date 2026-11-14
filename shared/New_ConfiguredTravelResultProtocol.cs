using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

// NEW opt-in, same-connection observation. Not cancellation or reconnect exactly-once.
public static class NewConfiguredTravelResultProtocol
{
 public const string Mode="NEW-ordinary-travel-result-v1",Option="--new-travel-result";
 public const int Version=1,MaximumBytes=8192;
 public const ushort Request=63077,Result=63078;
 static InvalidDataException Bad(string code)=>new("travel_result_"+code);
 public static bool Hex(string? value,int length)=>value is not null&&value.Length==length&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 public static void Validate(NewTravelAgreement a)
 {
  if(a is null||a.Version!=Version||a.Mode!=Mode||!Hex(a.ScopeId,32)||string.IsNullOrWhiteSpace(a.CharacterId)||a.CharacterId.Length>128||a.CharacterId.Any(char.IsControl)||a.ConnectionGeneration<1||!Hex(a.CatalogSha256,64)||!Hex(a.PopulationSha256,64)||!Hex(a.RegistrySha256,64))throw Bad("agreement");
 }
 public static void Validate(NewTravelCorrelatedRequest r)
 {
  if(r is null)throw Bad("null_request");Validate(r.Agreement);NewConfiguredOrdinaryPlayerLifeProtocol.Validate(r.Owner);
  if(r.RequestId<1||r.LifeSequence<1||r.WorldRevision<1||r.Owner.CharacterId!=r.Agreement.CharacterId||r.Owner.ConnectionGeneration!=r.Agreement.ConnectionGeneration||r.Target is null||string.IsNullOrWhiteSpace(r.Target.PortalKey)||r.Target.PortalKey.Length>256||r.Target.PortalKey.Any(char.IsControl)||r.Target.SpawnId==0||r.Target.PrototypeId==0||r.Target.TargetMapId==0||r.Target.TargetRuntimeMapId!=NewConfiguredWorldContract.RuntimeMapId(r.Target.TargetMapId))throw Bad("request");
 }
 public static void Validate(NewTravelCorrelatedResult r)
 {
  if(r is null)throw Bad("null_result");Validate(r.Request);
  if(!Enum.IsDefined(r.Outcome)||r.Code is not{Length:>0 and <=96}||r.Code.Any(c=>!(char.IsAsciiLetterOrDigit(c)||c=='_')))throw Bad("result");
  if(r.Outcome==NewTravelOutcome.Committed)
  {
   if(r.Destination is not{} p)throw Bad("committed_position");NewConfiguredWorldContract.Validate(p);
   if(r.Request.Owner.MapEpoch==long.MaxValue||r.Request.WorldRevision==long.MaxValue||p.ClientMapId!=r.Request.Target.TargetMapId||p.RuntimeMapId!=r.Request.Target.TargetRuntimeMapId||p.MapEpoch!=r.Request.Owner.MapEpoch+1||p.Revision!=r.Request.WorldRevision+1)throw Bad("committed_identity");
  }
  else if(r.Destination is not null)throw Bad("uncommitted_position");
 }
 public static T Decode<T>(ReadOnlyMemory<byte> bytes)
 {
  if(typeof(T)!=typeof(NewTravelCorrelatedRequest)&&typeof(T)!=typeof(NewTravelCorrelatedResult))throw Bad("type");
  if(bytes.Length is <1 or >MaximumBytes)throw Bad("budget");using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=12});Unique(doc.RootElement);
  var value=JsonSerializer.Deserialize<T>(bytes.Span,NewConfiguredWorldContract.Json)??throw Bad("null");
  if(value is NewTravelCorrelatedRequest q)Validate(q);else if(value is NewTravelCorrelatedResult r)Validate(r);return value;
 }
 static void Unique(JsonElement value)
 {
  if(value.ValueKind==JsonValueKind.Object){var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in value.EnumerateObject()){if(!seen.Add(p.Name))throw Bad("duplicate_property");Unique(p.Value);}}
  else if(value.ValueKind==JsonValueKind.Array)foreach(var v in value.EnumerateArray())Unique(v);
 }
}
public sealed record NewTravelAgreement([property:JsonRequired] int Version,[property:JsonRequired] string Mode,[property:JsonRequired] string ScopeId,[property:JsonRequired] string CharacterId,[property:JsonRequired] long ConnectionGeneration,[property:JsonRequired] string CatalogSha256,[property:JsonRequired] string PopulationSha256,[property:JsonRequired] string RegistrySha256);
public sealed record NewTravelTarget([property:JsonRequired] string PortalKey,[property:JsonRequired] uint SpawnId,[property:JsonRequired] uint PrototypeId,[property:JsonRequired] uint TargetMapId,[property:JsonRequired] int TargetRuntimeMapId,[property:JsonRequired] uint TeleportPointId);
public sealed record NewTravelCorrelatedRequest([property:JsonRequired] NewTravelAgreement Agreement,[property:JsonRequired] long RequestId,[property:JsonRequired] NewOrdinaryPlayerLifeScope Owner,[property:JsonRequired] long LifeSequence,[property:JsonRequired] long WorldRevision,[property:JsonRequired] NewTravelTarget Target);
public enum NewTravelOutcome { NotCommitted=1,OutcomeUnknown=2,Committed=3 }
public sealed record NewTravelCorrelatedResult([property:JsonRequired] NewTravelCorrelatedRequest Request,[property:JsonRequired] NewTravelOutcome Outcome,[property:JsonRequired] string Code,[property:JsonRequired] NewConfiguredWorldPosition? Destination=null);
