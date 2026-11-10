using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;
public sealed record NewDefault1267Page([property:JsonRequired]int Index,[property:JsonRequired]int Count,[property:JsonRequired]uint GroupId,[property:JsonRequired]uint DialogueId,[property:JsonRequired]string Text,[property:JsonRequired]string TextIdentity,[property:JsonRequired]string AcknowledgeToken);
public sealed record NewDefault1267Reply([property:JsonRequired]int Version,[property:JsonRequired]string Mode,[property:JsonRequired]uint QuestId,[property:JsonRequired]string ManifestIdentity,[property:JsonRequired]string BindingIdentity,[property:JsonRequired]string CharacterId,[property:JsonRequired]long ConnectionGeneration,[property:JsonRequired]long MapEpoch,[property:JsonRequired]long RequestId,[property:JsonRequired]string Status,[property:JsonRequired]string Code,[property:JsonRequired]long RootRevision,[property:JsonRequired]string RootSha256,[property:JsonRequired]string Phase,[property:JsonRequired]int Progress,[property:JsonRequired]long TotalExperience,[property:JsonRequired]string ReceiptId,[property:JsonRequired]bool PersistenceAcknowledged,[property:JsonRequired]string CapabilityToken,[property:JsonRequired]int RemainingMilliseconds,[property:JsonRequired]NewDefault1267Page? Page);
public static class NewDefault1267ReplyCodec
{
 static readonly string[] SourcePages={"c5d2280a1882d48f80002781aeb2a0af75ce61811fd78207b8c615a2fbf13df6","2907aefe929d5e7af25d25d585c7fd865a02e0847ac66500196bf34fd43c65fe","7987e73b8e1acda64cfda9ed24fc217e74d803d3973e260345baa05ebb91092c","881113780d8f679b55b34e2b0705020595c4d9e29fe3f20dcb3cfc7814f927c7"};
 static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,PropertyNameCaseInsensitive=false,MaxDepth=12};
 public static bool Shape(NewDefault1267Reply? r,NewDefault1267Negotiation n,long expectedRequestId)
 {
  if(!NewDefault1267Protocol.NegotiationShape(n)||r is null||r.Version!=1||r.Mode!=NewDefault1267Protocol.Mode||r.QuestId!=1267||r.ManifestIdentity!=n.ManifestIdentity||r.BindingIdentity!=n.BindingIdentity||r.CharacterId!=n.CharacterId||r.ConnectionGeneration!=n.ConnectionGeneration||r.MapEpoch!=n.MapEpoch||expectedRequestId<1||r.RequestId!=expectedRequestId||r.RootRevision<0||!NewDefault1267Protocol.Hex(r.RootSha256,64)||r.TotalExperience<0||r.Code is null||r.Code.Length>160)return false;
  if(r.Status is not("Rejected" or "Snapshot" or "Page" or "Capability" or "Committed" or "Cancelled")||r.Phase is not("NotAccepted" or "Active" or "Ready" or "Completed")||r.Progress!=(r.Phase is "Ready" or "Completed"?1:0)||r.PersistenceAcknowledged!=(r.Status=="Committed")||(r.Phase=="Completed"?!NewDefault1267Protocol.Hex(r.ReceiptId,64):r.ReceiptId!=""))return false;
  if(r.Status=="Capability"){if(!NewDefault1267Protocol.Hex(r.CapabilityToken,64)||r.RemainingMilliseconds is <=0 or >10000)return false;}else if(r.CapabilityToken!=""||r.RemainingMilliseconds!=0)return false;
  if(r.Status=="Page")
  {
   var p=r.Page;if(p is null||r.Phase!="NotAccepted"||p.Count!=4||p.Index is <0 or >3||p.TextIdentity!=SourcePages[p.Index]||p.GroupId!=1267100||p.DialogueId!=1267100+(uint)p.Index||string.IsNullOrWhiteSpace(p.Text)||p.Text.Length>4096||!NewDefault1267Protocol.Hex(p.TextIdentity,64)||!NewDefault1267Protocol.Hex(p.AcknowledgeToken,64)||p.TextIdentity!=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(p.Text))).ToLowerInvariant())return false;
   // SourcePages are from the pinned NPC artifact publisher1267 accept group0.
  }else if(r.Page is not null)return false;
  return true;
 }
 public static byte[] Encode(NewDefault1267Reply r,NewDefault1267Negotiation n,long expectedRequestId){if(!Shape(r,n,expectedRequestId))throw new InvalidDataException("default1267_reply_shape");var b=JsonSerializer.SerializeToUtf8Bytes(r,Json);if(b.Length>16384)throw new InvalidDataException("default1267_reply_budget");return b;}
 public static NewDefault1267Reply Decode(ReadOnlyMemory<byte> bytes,NewDefault1267Negotiation n,long expectedRequestId)
 {
  if(bytes.Length is <1 or >16384)throw new InvalidDataException("default1267_reply_budget");using var d=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=12});Unique(d.RootElement);var r=JsonSerializer.Deserialize<NewDefault1267Reply>(bytes.Span,Json);if(!Shape(r,n,expectedRequestId))throw new InvalidDataException("default1267_reply_scope");return r!;
 }
 static void Unique(JsonElement e){if(e.ValueKind==JsonValueKind.Object){var seen=new HashSet<string>(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){if(!seen.Add(p.Name))throw new InvalidDataException("default1267_reply_duplicate");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())Unique(v);}
}
