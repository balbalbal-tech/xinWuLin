using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

// NEW recorded-fact observation only. No original GS opcode, task authority or capability.
public static class NewRecordedQuestLogProtocol
{
 public const string Mode="NEW-ordinary-recorded-quest-log-readonly-v2";
 public const ushort Request=63067,Reply=63068;
 public const int Version=1,MaximumRows=6,MaximumRequestBytes=4096,MaximumReplyBytes=16384,LifetimeMilliseconds=10000;
 private static readonly JsonSerializerOptions Options=new(JsonSerializerDefaults.Web){PropertyNameCaseInsensitive=false,NumberHandling=JsonNumberHandling.Strict,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=12};
 public static bool Hex(string? value)=>value is{Length:64}&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 private static bool Text(string? value,int max)=>value is{Length:>0}&&value.Length<=max&&!value.Any(char.IsControl);
 public static bool OwnerShape(NewRecordedQuestLogOwner? o)=>o is not null&&Text(o.CharacterId,128)&&o.ConnectionGeneration>0&&o.MapId>0&&o.MapEpoch>0&&o.WorldRevision>0&&o.LifeSequence>0;
 public static bool RequestShape(NewRecordedQuestLogRequest? r)=>r is not null&&r.Version==Version&&r.Mode==Mode&&r.RequestId>0&&r.ViewGeneration>0&&OwnerShape(r.Owner);
 public static bool ScopeShape(NewRecordedQuestLogScope? s)=>s is not null&&OwnerShape(s.Owner)&&s.StoreRevision>=0&&Hex(s.AggregateSha256)&&Hex(s.DeploymentSha256);
 public static bool SameEntry(NewRecordedQuestLogOwner a,NewRecordedQuestLogOwner b)=>a.CharacterId==b.CharacterId&&a.ConnectionGeneration==b.ConnectionGeneration&&a.MapId==b.MapId&&a.MapEpoch==b.MapEpoch&&a.LifeSequence==b.LifeSequence;
 public static bool RowShape(NewRecordedQuestLogRow? r)
 {
  if(r is null||r.ExecutionEnabled||r.QuestId is <1204 or >1209||!Hex(r.DefinitionSourceSha256)||!Text(r.Reason,512))return false;
  string primitive=r.QuestId switch{1204 or 1207=>"Talk",1205 or 1208=>"Kill",1206 or 1209=>"Guide",_=>""};int count=primitive=="Kill"?3:1;
  if(r.Primitive!=primitive||r.TargetCount!=count)return false;
  return r.Category switch{"Accepted"=>r.Progress>=0&&r.Progress<count&&!r.RewardReceiptVerified,"AwaitingSubmit"=>r.Progress==count&&!r.RewardReceiptVerified,"Completed"=>r.Progress==count&&r.RewardReceiptVerified,"UnsupportedOrUnknown"=>r.Progress==-1&&!r.RewardReceiptVerified,_=>false};
 }
 public static bool ReplyShape(NewRecordedQuestLogReply? r)
 {
  if(r is null||r.Version!=Version||r.Mode!=Mode||r.RequestId<=0||r.ViewGeneration<=0||r.ExecutionEnabled||!Text(r.Code,128)||r.Rows is null||r.Rows.Length>MaximumRows)return false;
  if(!r.Accepted)return r.Scope is null&&r.Rows.Length==0;
  return ScopeShape(r.Scope)&&r.Rows.All(RowShape)&&r.Rows.Select(x=>x.QuestId).SequenceEqual(r.Rows.Select(x=>x.QuestId).Distinct().Order());
 }
 public static NewRecordedQuestLogRequest DecodeRequest(ReadOnlyMemory<byte> bytes){var r=Decode<NewRecordedQuestLogRequest>(bytes,MaximumRequestBytes);if(!RequestShape(r))throw Bad("request_shape");return r;}
 public static NewRecordedQuestLogReply DecodeReply(ReadOnlyMemory<byte> bytes){var r=Decode<NewRecordedQuestLogReply>(bytes,MaximumReplyBytes);if(!ReplyShape(r))throw Bad("reply_shape");return r;}
 public static byte[] EncodeRequest(NewRecordedQuestLogRequest r){if(!RequestShape(r))throw Bad("request_shape");return Encode(r,MaximumRequestBytes);}
 public static byte[] EncodeReply(NewRecordedQuestLogReply r){if(!ReplyShape(r))throw Bad("reply_shape");return Encode(r,MaximumReplyBytes);}
 private static byte[] Encode<T>(T value,int max){var b=JsonSerializer.SerializeToUtf8Bytes(value,Options);if(b.Length>max)throw Bad("budget");return b;}
 private static T Decode<T>(ReadOnlyMemory<byte> bytes,int max)
 {
  if(bytes.Length<1||bytes.Length>max)throw Bad("budget");using var d=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=12});if(d.RootElement.ValueKind!=JsonValueKind.Object)throw Bad("object");Unique(d.RootElement);return JsonSerializer.Deserialize<T>(bytes.Span,Options)??throw Bad("null");
 }
 private static void Unique(JsonElement e){if(e.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw Bad("duplicate_field");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())Unique(v);}
 private static InvalidDataException Bad(string code)=>new("recorded_quest_log_"+code);
}
public sealed record NewRecordedQuestLogOwner(string CharacterId,long ConnectionGeneration,uint MapId,long MapEpoch,long WorldRevision,long LifeSequence);
public sealed record NewRecordedQuestLogRequest(int Version,string Mode,long RequestId,long ViewGeneration,NewRecordedQuestLogOwner Owner);
public sealed record NewRecordedQuestLogScope(NewRecordedQuestLogOwner Owner,long StoreRevision,string AggregateSha256,string DeploymentSha256);
public sealed record NewRecordedQuestLogRow(uint QuestId,string Primitive,string Category,int Progress,int TargetCount,string DefinitionSourceSha256,bool RewardReceiptVerified,string Reason,bool ExecutionEnabled=false);
public sealed record NewRecordedQuestLogReply(int Version,string Mode,long RequestId,long ViewGeneration,bool Accepted,string Code,NewRecordedQuestLogScope? Scope,NewRecordedQuestLogRow[] Rows,bool ExecutionEnabled=false);
