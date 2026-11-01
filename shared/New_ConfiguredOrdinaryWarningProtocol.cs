using System.Text.Json;
namespace Jianxia2.Shared.ConfiguredWorld;

// NEW render-admission delay, not recovered GS combat timing. No client timestamp or damage input.
public static class NewConfiguredOrdinaryWarningProtocol
{
 public const string Mode="NEW-ordinary-render-ack-warning-v1";
 public const int Version=1,MaximumBytes=4096;
 public const ushort State=63063,Request=63064;
 public static void Validate(NewOrdinaryWarningIdentity id)
 {
  if(id is null)throw new InvalidDataException("ordinary_warning_identity");
  NewConfiguredOrdinaryPlayerLifeProtocol.Validate(id.Scope);
  if(id.LifeSequence<1||id.AttackerEntityId==0||id.AttackerGeneration<1||id.WarningSequence<1)throw new InvalidDataException("ordinary_warning_identity");
 }
 public static void Validate(NewOrdinaryWarningState value)
 {
  if(value is null||value.Version!=Version||value.Mode!=Mode||value.WorldRevision<1||value.AttackerRevision<1||value.Phase is not("Start" or "End"))throw new InvalidDataException("ordinary_warning_state");Validate(value.Identity);
 }
 public static void Validate(NewOrdinaryWarningRequest value)
 {
  if(value is null||value.Version!=Version||value.Mode!=Mode||value.Operation is not("RenderAdmitted" or "VisibilityCancel"))throw new InvalidDataException("ordinary_warning_request");Validate(value.Identity);
 }
 public static T Decode<T>(ReadOnlyMemory<byte> bytes)
 {
  if(typeof(T)!=typeof(NewOrdinaryWarningState)&&typeof(T)!=typeof(NewOrdinaryWarningRequest)||bytes.Length is <1 or >MaximumBytes)throw new InvalidDataException("ordinary_warning_packet");
  using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=8});Unique(doc.RootElement);
  var value=JsonSerializer.Deserialize<T>(bytes.Span,NewConfiguredWorldContract.Json)??throw new InvalidDataException("ordinary_warning_null");
  if(value is NewOrdinaryWarningState s)Validate(s);else if(value is NewOrdinaryWarningRequest r)Validate(r);return value;
 }
 static void Unique(JsonElement e)
 {
  if(e.ValueKind==JsonValueKind.Object){var keys=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in e.EnumerateObject()){if(!keys.Add(p.Name))throw new InvalidDataException("ordinary_warning_duplicate_property");Unique(p.Value);}}
  else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())Unique(v);
 }
}
public sealed record NewOrdinaryWarningIdentity(NewOrdinaryPlayerLifeScope Scope,long LifeSequence,uint AttackerEntityId,long AttackerGeneration,long WarningSequence);
public sealed record NewOrdinaryWarningState(int Version,string Mode,NewOrdinaryWarningIdentity Identity,long WorldRevision,long AttackerRevision,string Phase);
public sealed record NewOrdinaryWarningRequest(int Version,string Mode,NewOrdinaryWarningIdentity Identity,string Operation);
