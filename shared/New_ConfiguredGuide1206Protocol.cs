using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

// NEW reviewed Guide1206/1209 fresh foundation. Requires paired source identity and Host registration.
// Quest identity is mandatory even where two source pages have identical text.
public static class NewConfiguredGuide1206
{
 public const string Mode="NEW-configured-source-guides1206-1209-fresh-v2";
 public const string ManualLevelNotice="NEW Guide1206/1209: server source-bound arrival, zero-XP visit, one same-root submission reward.";
 public const ushort Request=63061,Reply=63062;
 public const int Version=1,LifetimeMilliseconds=10000,ReadingLifetimeMilliseconds=300000,MaximumQuests=16,MaximumPages=16,MaximumTextChars=4096;
 // NEW: a read-only seven-page delivery has one absolute five-minute deadline.
 // Mutation capabilities and pending request timeouts remain ten seconds.
 private static readonly JsonSerializerOptions WireOptions=new(JsonSerializerDefaults.Web){PropertyNameCaseInsensitive=false,NumberHandling=JsonNumberHandling.Strict,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=16};
 public static NewGuide1206Request DecodeRequest(ReadOnlyMemory<byte> bytes)
 {var r=Decode<NewGuide1206Request>(bytes,8192);if(!RequestShape(r))throw new InvalidDataException("guide1206_request_shape");return r;}
 public static NewGuide1206Reply DecodeReply(ReadOnlyMemory<byte> bytes)
 {var r=Decode<NewGuide1206Reply>(bytes,FrameCodec.MaxPayload);if(!ReplyShape(r))throw new InvalidDataException("guide1206_reply_shape");return r;}
 private static T Decode<T>(ReadOnlyMemory<byte> input,int limit)
 {
  if(input.Length<1||input.Length>limit)throw new InvalidDataException("guide1206_wire_budget");byte[] owned=input.ToArray();
  // Network bytes are not resource snapshots: no BOM normalization/canonical rewrite.
  using var d=JsonDocument.Parse(owned,new JsonDocumentOptions{MaxDepth=16});if(d.RootElement.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("guide1206_wire_object");Unique(d.RootElement);
  return JsonSerializer.Deserialize<T>(owned,WireOptions)??throw new InvalidDataException("guide1206_wire_null");
 }
 private static void Unique(JsonElement e)
 {if(e.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("guide1206_wire_duplicate");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())Unique(v);}
 public static bool Hex(string? value,int length)=>value is not null&&value.Length==length&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 public static bool RequestShape(NewGuide1206Request? r)
 {
  if(r is null||r.Version!=Version||r.Mode!=Mode||!Hex(r.BindingIdentity,64)||!NewReviewedGuideTaskPolicy.IsGuide(r.QuestId)||r.RequestId<=0||!Enum.IsDefined(r.Operation)||!ScopeShape(r.Scope,r.Operation==NewGuide1206Operation.Inspect)||r.Scope.QuestId!=r.QuestId||r.CancelThroughRequestId<0||r.CancelThroughRequestId>r.RequestId)return false;
  bool empty=r.Action==""&&r.Token==""&&r.DeliveryId==""&&r.GroupId==0&&r.ConditionIndex==0&&r.DialogueId==0&&r.PageIndex==0&&r.CompletionNonce=="";
  return r.Operation switch
  {
   NewGuide1206Operation.Inspect=>empty&&r.CancelThroughRequestId==0,
   NewGuide1206Operation.Cancel=>empty,
   NewGuide1206Operation.Execute=>(r.Action is "Accept" or "Submit")&&Hex(r.Token,64)&&r.DeliveryId==""&&r.GroupId==0&&r.ConditionIndex==0&&r.DialogueId==0&&r.PageIndex==0&&r.CompletionNonce==""&&r.CancelThroughRequestId==0,
   NewGuide1206Operation.Acknowledge=>r.Action=="Accept"&&r.Token==""&&Hex(r.DeliveryId,32)&&NewReviewedGuideTaskPolicy.PageIdentity(r.QuestId,r.GroupId,r.DialogueId,r.PageIndex)&&r.ConditionIndex==0&&Hex(r.CompletionNonce,64)&&r.CancelThroughRequestId==0,
   _=>false
  };
 }
 // Only initial Inspect may ask the trusted backend to capture its current root.
 // Every capability reply and Execute/ACK/Cancel binds an explicit CAS root.
 public static bool ScopeShape(NewGuide1206Scope? s,bool captureRoot=false)=>s is not null&&NewReviewedGuideTaskPolicy.IsGuide(s.QuestId)&&!string.IsNullOrWhiteSpace(s.CharacterId)&&s.CharacterId.Length<=128&&s.ConnectionGeneration>0&&s.MapId>0&&s.MapEpoch>0&&s.WorldRevision>=0&&s.EntityId>0&&s.SpawnId>0&&s.PrototypeId>0&&s.Generation>0&&Hex(s.SourceSha256,64)&&((s.RootRevision>=0&&Hex(s.RootSha256,64))||(captureRoot&&s.RootRevision==-1&&s.RootSha256==""));
 public static bool ReplyShape(NewGuide1206Reply? r)
 {
  if(r is null||r.Version!=Version||r.Mode!=Mode||!Hex(r.BindingIdentity,64)||!NewReviewedGuideTaskPolicy.IsGuide(r.QuestId)||r.RequestId<=0||r.Code is null||r.Code.Length>160||r.Status is not("Rejected" or "Snapshot" or "Capability" or "Page" or "Committed" or "Cancelled")||r.PersistenceAcknowledged!=(r.Status=="Committed"))return false;
  if(r.Scope is not null&&(!ScopeShape(r.Scope)||r.Scope.QuestId!=r.QuestId))return false;
  if(r.Status!="Rejected"&&(r.Scope is null||r.Snapshot is null))return false;
  if(r.Snapshot is { } s&&(s.QuestId!=r.QuestId||s.Phase is not("NotAccepted" or "Active" or "Ready" or "Completed")||s.Progress!=(s.Phase is "Ready" or "Completed"?1:0)||s.RootExperience<0||s.GenericExperience<0||s.Level<1||s.Career is <0 or >22||(s.Phase=="Completed"?!Hex(s.RewardReceiptId,64):s.RewardReceiptId!="")))return false;
  if(r.Capability is { } c&&(r.Status!="Capability"||c.QuestId!=r.QuestId||c.Action is not("Accept" or "Submit")||!Hex(c.Token,64)||c.RemainingMilliseconds is <=0 or >LifetimeMilliseconds))return false;
  if((r.Status=="Capability")!=(r.Capability is not null)||(r.Status=="Page")!=(r.Page is not null))return false;
  if(r.Page is { } p&&(p.QuestId!=r.QuestId||!Hex(p.DeliveryId,32)||p.ConditionIndex!=0||!NewReviewedGuideTaskPolicy.PageIdentity(p.QuestId,p.GroupId,p.DialogueId,p.Index,p.Count)||string.IsNullOrWhiteSpace(p.Text)||p.Text.Length>MaximumTextChars||!Hex(p.TextSha256,64)||p.TextSha256!=NewReviewedGuideTaskPolicy.RequirePageTextSha256(p.QuestId,p.Index)||p.TextSha256!=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(p.Text))).ToLowerInvariant()||!Hex(p.CompletionNonce,64)||p.RemainingMilliseconds is <=0 or >ReadingLifetimeMilliseconds))return false;
  return true;
 }
}
public enum NewGuide1206Operation {Inspect,Execute,Acknowledge,Cancel}
public sealed record NewGuide1206Scope(uint QuestId,string CharacterId,long ConnectionGeneration,uint MapId,long MapEpoch,long WorldRevision,uint EntityId,uint SpawnId,uint PrototypeId,long Generation,string SourceSha256,long RootRevision,string RootSha256);
public sealed record NewGuide1206Request(int Version,string Mode,string BindingIdentity,uint QuestId,long RequestId,NewGuide1206Operation Operation,NewGuide1206Scope Scope,string Action="",string Token="",string DeliveryId="",int ConditionIndex=0,uint GroupId=0,uint DialogueId=0,int PageIndex=0,string CompletionNonce="",long CancelThroughRequestId=0);
public sealed record NewGuide1206Capability(uint QuestId,string Action,string Token,int RemainingMilliseconds);
public sealed record NewGuide1206Page(uint QuestId,string DeliveryId,int ConditionIndex,uint GroupId,uint DialogueId,int Index,int Count,string Text,string TextSha256,string CompletionNonce,int RemainingMilliseconds);
public sealed record NewGuide1206Snapshot(uint QuestId,string Phase,int Progress,long GenericExperience,long RootExperience,int Level,int Career,string RewardReceiptId);
public sealed record NewGuide1206Reply(int Version,string Mode,string BindingIdentity,uint QuestId,long RequestId,string Status,string Code,NewGuide1206Scope? Scope=null,NewGuide1206Snapshot? Snapshot=null,NewGuide1206Capability? Capability=null,NewGuide1206Page? Page=null,bool PersistenceAcknowledged=false);
