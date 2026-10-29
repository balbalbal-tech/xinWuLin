using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

// NEW ConfiguredWorld read-only inventory partition, not old Mobile item/equipment authority.
// Cold candidate: opcode allocation/Host registration require the separate integration review.
public static class NewConfiguredInventoryRead
{
 public const string Mode="NEW-configured-root-inventory-readonly-v1",Option="--configured-world-inventory-read";
 public const ushort Request=63051,Reply=63052;
 public const int Version=1,MaximumEntries=4096,EntriesPerPage=64,MaximumPages=64,MaximumKeyCharacters=128,MaximumPageBytes=60*1024,MaximumRequestBytes=4096,MaximumSnapshotBytes=4*1024*1024,LifetimeMilliseconds=10000;
 private static readonly JsonSerializerOptions Options=new(JsonSerializerDefaults.Web){PropertyNameCaseInsensitive=false,NumberHandling=JsonNumberHandling.Strict,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=12};
 public static string? Negotiate(string? requested,bool serverEnabled,string? manualLevelMode)
 {if(requested is null)return null;if(requested!=Mode||!serverEnabled||manualLevelMode!=NewConfiguredManualLevelProtocol.Mode)throw Bad("negotiation");return Mode;}
 public static NewInventoryReadRequest DecodeRequest(ReadOnlyMemory<byte> bytes)
 {var r=Decode<NewInventoryReadRequest>(bytes,MaximumRequestBytes);if(!RequestShape(r))throw Bad("request_shape");return r;}
 public static NewInventoryReadReply DecodeReply(ReadOnlyMemory<byte> bytes)
 {var r=Decode<NewInventoryReadReply>(bytes,MaximumPageBytes);if(!ReplyShape(r))throw Bad("reply_shape");return r;}
 public static byte[] EncodeRequest(NewInventoryReadRequest r)
 {if(!RequestShape(r))throw Bad("request_shape");return Encode(r,MaximumRequestBytes);}
 public static byte[] EncodeReply(NewInventoryReadReply r)
 {if(!ReplyShape(r))throw Bad("reply_shape");return Encode(r,MaximumPageBytes);}
 private static byte[] Encode<T>(T value,int max)
 {var bytes=JsonSerializer.SerializeToUtf8Bytes(value,Options);if(bytes.Length>max||bytes.Length>FrameCodec.MaxPayload)throw Bad("encoded_frame_budget");return bytes;}
 private static T Decode<T>(ReadOnlyMemory<byte> input,int max)
 {
  if(input.Length<1||input.Length>max||input.Length>FrameCodec.MaxPayload)throw Bad("wire_budget");var bytes=input.ToArray();using var d=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=12});
  if(d.RootElement.ValueKind!=JsonValueKind.Object)throw Bad("object");Unique(d.RootElement);return JsonSerializer.Deserialize<T>(bytes,Options)??throw Bad("null");
 }
 private static void Unique(JsonElement e)
 {if(e.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw Bad("duplicate_field");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())Unique(v);}
 public static bool ValidRawKey(string? key)
 {
  if(string.IsNullOrWhiteSpace(key)||key.Length>MaximumKeyCharacters)return false;
  for(int i=0;i<key.Length;i++){if(char.IsControl(key[i]))return false;if(char.IsHighSurrogate(key[i])){if(++i>=key.Length||!char.IsLowSurrogate(key[i]))return false;}else if(char.IsLowSurrogate(key[i]))return false;}return true;
 }
 private static bool Hex(string? s)=>s is not null&&s.Length==64&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 public static bool OwnerShape(NewInventoryReadRequestOwner? o)=>o is not null&&ValidRawKey(o.CharacterId)&&o.ConnectionGeneration>0&&o.MapId>0&&o.MapEpoch>0&&o.WorldRevision>0;
 public static bool RequestShape(NewInventoryReadRequest? r)=>r is not null&&r.Version==Version&&r.Mode==Mode&&r.RequestId>0&&OwnerShape(r.Owner);
 public static bool SameOwner(NewInventoryReadRequestOwner a,NewInventoryReadScope b)=>a.CharacterId==b.CharacterId&&a.ConnectionGeneration==b.ConnectionGeneration&&a.MapId==b.MapId&&a.MapEpoch==b.MapEpoch;
 public static bool ScopeShape(NewInventoryReadScope? s)=>s is not null&&ValidRawKey(s.CharacterId)&&s.ConnectionGeneration>0&&s.MapId>0&&s.MapEpoch>0&&s.WorldRevision>0&&s.StoreRevision>=0&&Hex(s.AggregateSha256)&&Hex(s.InventorySha256);
 public static int PageCount(int entries)
 {if(entries<0||entries>MaximumEntries)throw Bad("entry_budget");return Math.Max(1,(entries+EntriesPerPage-1)/EntriesPerPage);}
 private static bool RowsShape(ImmutableArray<NewInventoryReadRow> rows,int max)
 {if(rows.IsDefault||rows.Length>max)return false;string? last=null;foreach(var r in rows){if(r is null||!ValidRawKey(r.RawKey)||r.Quantity<=0||(last is not null&&StringComparer.Ordinal.Compare(last,r.RawKey)>=0))return false;last=r.RawKey;}return true;}
 public static bool ReplyShape(NewInventoryReadReply? r)
 {
  if(r is null||r.Version!=Version||r.Mode!=Mode||r.RequestId<=0||!OwnerShape(r.RequestOwner))return false;
  if(r.Status=="Rejected")return (r.Code is "not_negotiated" or "not_ready" or "request_scope" or "stale_request")&&r.Scope is null&&r.Page is null;
  if(r.Status!="Page"||r.Code!="ok"||!ScopeShape(r.Scope)||!SameOwner(r.RequestOwner,r.Scope!)||r.Scope!.WorldRevision<r.RequestOwner.WorldRevision||r.Page is not{} p||p.TotalEntries<0||p.TotalEntries>MaximumEntries||p.PartCount!=PageCount(p.TotalEntries)||p.PartIndex<0||p.PartIndex>=p.PartCount)return false;
  int expected=Math.Min(EntriesPerPage,Math.Max(0,p.TotalEntries-p.PartIndex*EntriesPerPage));return RowsShape(p.Entries,EntriesPerPage)&&p.Entries.Length==expected;
 }
 // Match actual QuestModel.OrdinalInventoryConverter: default UTF8 JSON escaping, ordinal keys,
 // JSON object of rawKey:int. No normalization, key translation or item-ID inference.
 // The actual Store/Shared hash equivalence remains an explicit required integration test.
 public static string InventorySha256(ImmutableArray<NewInventoryReadRow> rows)
 {
  if(!RowsShape(rows,MaximumEntries))throw Bad("inventory_rows");using var stream=new MemoryStream();
  using(var writer=new Utf8JsonWriter(stream)){writer.WriteStartObject();foreach(var row in rows)writer.WriteNumber(row.RawKey,row.Quantity);writer.WriteEndObject();}
  if(stream.Length>MaximumSnapshotBytes)throw Bad("snapshot_budget");return Convert.ToHexString(SHA256.HashData(stream.ToArray())).ToLowerInvariant();
 }
 // All replies must already belong to the caller's authenticated pending transport/request.
 // This method additionally rejects mixed roots/owners/requests, missing/duplicate pages and rows.
 // Call only after the caller's monotonic deadline/transport fence has passed.
 public static NewInventoryReadSnapshot Complete(IReadOnlyList<NewInventoryReadReply> replies)
 {
  if(replies is null||replies.Count<1||replies.Count>MaximumPages)throw Bad("page_budget");var first=replies[0];if(!ReplyShape(first)||first.Status!="Page")throw Bad("not_complete_snapshot");
  var page=first.Page!;if(replies.Count!=page.PartCount)throw Bad("missing_pages");var ordered=new NewInventoryReadReply?[page.PartCount];long bytes=0;
  foreach(var r in replies)
  {
   if(!ReplyShape(r)||r.Status!="Page"||r.RequestId!=first.RequestId||r.RequestOwner!=first.RequestOwner||r.Scope!=first.Scope||r.Page!.TotalEntries!=page.TotalEntries||r.Page.PartCount!=page.PartCount||ordered[r.Page.PartIndex] is not null)throw Bad("mixed_or_duplicate_pages");
   bytes+=EncodeReply(r).Length;if(bytes>MaximumSnapshotBytes)throw Bad("snapshot_budget");ordered[r.Page.PartIndex]=r;
  }
  var rows=ImmutableArray.CreateBuilder<NewInventoryReadRow>(page.TotalEntries);foreach(var r in ordered){if(r is null)throw Bad("missing_pages");rows.AddRange(r.Page!.Entries);}var all=rows.ToImmutable();
  if(all.Length!=page.TotalEntries||InventorySha256(all)!=first.Scope!.InventorySha256)throw Bad("inventory_digest");return new(first.Scope,all);
 }
 private static InvalidDataException Bad(string code)=>new("configured_inventory_wire_"+code);
}
public sealed record NewInventoryReadRequestOwner(string CharacterId,long ConnectionGeneration,uint MapId,long MapEpoch,long WorldRevision);
public sealed record NewInventoryReadRequest(int Version,string Mode,long RequestId,NewInventoryReadRequestOwner Owner);
public sealed record NewInventoryReadRow(string RawKey,int Quantity);
public sealed record NewInventoryReadScope(string CharacterId,long ConnectionGeneration,uint MapId,long MapEpoch,long WorldRevision,long StoreRevision,string AggregateSha256,string InventorySha256);
public sealed record NewInventoryReadPage(int TotalEntries,int PartIndex,int PartCount,ImmutableArray<NewInventoryReadRow> Entries);
public sealed record NewInventoryReadReply(int Version,string Mode,long RequestId,NewInventoryReadRequestOwner RequestOwner,string Status,string Code,NewInventoryReadScope? Scope=null,NewInventoryReadPage? Page=null);
public sealed record NewInventoryReadSnapshot(NewInventoryReadScope Scope,ImmutableArray<NewInventoryReadRow> Entries);
