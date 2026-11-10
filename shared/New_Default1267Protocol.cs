using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;
// Reserved candidate only; no Host registration or default startup toggle.
public static class NewDefault1267Protocol
{
 public const ushort Request=63075,Response=63076;
 public const int Version=1,Schema=22,MaximumBytes=8192;
 public const string Mode="NEW-default-world-guide1267-same-owner-v1";
 public const string Profile="NEW-default-world-training-guide1267-fresh-v1";
 public const string RewardPolicy="NEW-guide1267-deterministic650-once-v1-not-original-chance";
 static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,PropertyNameCaseInsensitive=false,NumberHandling=JsonNumberHandling.Strict,MaxDepth=12};
 public static NewDefault1267Request Decode(ReadOnlyMemory<byte> bytes,NewDefault1267Negotiation negotiated)
 {
  if(bytes.Length is <1 or >MaximumBytes||!NegotiationShape(negotiated))throw new InvalidDataException("default1267_not_negotiated");
  using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=12});Unique(doc.RootElement);
  var r=JsonSerializer.Deserialize<NewDefault1267Request>(bytes.Span,Json)??throw new InvalidDataException("default1267_request_null");
  if(!RequestShape(r,negotiated))throw new InvalidDataException("default1267_request_scope");return r;
 }
 static void Unique(JsonElement e){if(e.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("default1267_duplicate_key");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())Unique(v);}
 public static bool Hex(string? s,int n)=>s is not null&&s.Length==n&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 // This value must be constructed from the authenticated same-world owner by the
 // future Host adapter, never decoded from a client hello or an18 credential.
 public static bool NegotiationShape(NewDefault1267Negotiation? n)=>n is not null&&n.Version==Version&&n.Mode==Mode&&n.Schema==Schema&&n.Profile==Profile&&Hex(n.ManifestIdentity,64)&&Hex(n.BindingIdentity,64)&&!string.IsNullOrWhiteSpace(n.CharacterId)&&n.CharacterId.Length<=128&&n.ConnectionGeneration>0&&n.MapEpoch>0;
 public static bool RequestShape(NewDefault1267Request? r,NewDefault1267Negotiation n)
 {
  if(!NegotiationShape(n)||r is null||r.Version!=Version||r.Mode!=Mode||r.QuestId!=1267||r.BindingIdentity!=n.BindingIdentity||r.ManifestIdentity!=n.ManifestIdentity||r.CharacterId!=n.CharacterId||r.ConnectionGeneration!=n.ConnectionGeneration||r.MapEpoch!=n.MapEpoch||r.RequestId<1||r.RootRevision<0||!Hex(r.RootSha256,64))return false;
  return r.Operation switch{
   "Inspect" or "BeginAccept" or "BeginSubmit"=>r.EntityId>0&&r.Token==""&&r.PageIndex==-1,
   "Acknowledge"=>r.EntityId>0&&Hex(r.Token,64)&&r.PageIndex is >=0 and <4,
   "ExecuteAccept" or "ExecuteSubmit"=>r.EntityId>0&&Hex(r.Token,64)&&r.PageIndex==-1,
   "Cancel"=>r.EntityId==0&&r.Token==""&&r.PageIndex==-1,
   _=>false}; // no client Visit/position/level/reward operation
 }
}
public sealed record NewDefault1267Negotiation(int Version,string Mode,int Schema,string Profile,string ManifestIdentity,string BindingIdentity,string CharacterId,long ConnectionGeneration,long MapEpoch);
public sealed record NewDefault1267Request([property:JsonRequired]int Version,[property:JsonRequired]string Mode,[property:JsonRequired]uint QuestId,[property:JsonRequired]string ManifestIdentity,[property:JsonRequired]string BindingIdentity,[property:JsonRequired]string CharacterId,[property:JsonRequired]long ConnectionGeneration,[property:JsonRequired]long MapEpoch,[property:JsonRequired]long RequestId,[property:JsonRequired]long RootRevision,[property:JsonRequired]string RootSha256,[property:JsonRequired]string Operation,[property:JsonRequired]long EntityId,[property:JsonRequired]string Token,[property:JsonRequired]int PageIndex);
