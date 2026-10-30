using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;
// Negotiated only through optional Join OrdinaryMotionMode request/exact echo.
// This does not change the frozen lifecycle DTO or any old protocol opcode.
public static class NewConfiguredOrdinaryMotionTransport
{
 public const string Mode="NEW-ordinary-motion-lifecycle-v1";
 public const int Version=1,MaximumFrameBytes=4096;
 public const ushort Frame=63058;
 private static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web)
 {UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=5};
 public static NewConfiguredMotionLifecycle Decode(ReadOnlyMemory<byte> payload)
 {
  if(payload.Length is <1 or >MaximumFrameBytes)throw new InvalidDataException("ordinary_motion_frame_budget");
  using var doc=JsonDocument.Parse(payload,new JsonDocumentOptions{MaxDepth=5});
  Keys(doc.RootElement,"owner,worldRevision,motionSequence,commandSequence,phase,x,z");
  Keys(doc.RootElement.GetProperty("owner"),"connectionGeneration,mapId,mapEpoch");
  var value=JsonSerializer.Deserialize<NewConfiguredMotionLifecycle>(payload.Span,Json)??throw new InvalidDataException("ordinary_motion_null");
  if(value.Owner is null||value.Owner.ConnectionGeneration<1||value.Owner.MapId is 0 or >65535||value.Owner.MapEpoch<1||value.WorldRevision<1||value.MotionSequence<1||value.CommandSequence<1||!Enum.IsDefined(value.Phase)||!double.IsFinite(value.X)||!double.IsFinite(value.Z)||Math.Abs(value.X)>100000||Math.Abs(value.Z)>100000)throw new InvalidDataException("ordinary_motion_shape");
  return value;
 }
 private static void Keys(JsonElement element,string fields)
 {
  if(element.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("ordinary_motion_object");
  var names=new HashSet<string>(StringComparer.Ordinal);var expected=fields.Split(',').ToHashSet(StringComparer.Ordinal);
  foreach(var p in element.EnumerateObject())if(!names.Add(p.Name)||!expected.Contains(p.Name))throw new InvalidDataException("ordinary_motion_field");
  if(!names.SetEquals(expected))throw new InvalidDataException("ordinary_motion_field");
 }
}
