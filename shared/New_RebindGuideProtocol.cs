using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;
public enum NewRebindGuideOperation:byte{Begin1267,Acknowledge,Accept1267,Cancel,Visit1267,BeginSubmit1267,Submit1267,Begin1268,Accept1268,Visit1268,BeginSubmit1268,Submit1268,Begin1269,Accept1269,Visit1269,BeginSubmit1269,Submit1269,InspectTasks,Restore}
public enum NewRebindGuideCode:byte{Ready,Pages,Acknowledged,Applied,Cancelled,Rejected,OutcomeUnknown,Visited,SubmitReady,Submitted,TaskState,Restored}
public sealed record NewRebindGuideRequest(int Version,string Mode,string SessionIdentity,string Nonce,long RequestId,NewRebindGuideOperation Operation,long StoreRevision,string RootSha256,long EntityId,int Page,uint Group,uint Dialogue,string TextSha256);
public sealed record NewRebindGuidePage(uint Group,uint Dialogue,string Text,string TextSha256);
public sealed record NewRebindGuideReply(int Version,string Mode,string SessionIdentity,string Nonce,long RequestId,NewRebindGuideCode Code,long StoreRevision,string RootSha256,NewRebindGuidePage[] Pages,string ReceiptId="",NewRebindGuideTaskState[]? Tasks=null);
public enum NewRebindGuidePhase:byte{NotStarted,Active,Ready,Completed}
// Read-only display facts, never an acceptance, contact, movement or reward capability.
public sealed record NewRebindGuideTaskState(uint QuestId,string SourceSha256,string Title,NewRebindGuidePhase Phase,int Progress,string InstanceId,string ReceiptId);
// Opt-in only. No client pose, level, item, XP, source record or arbitrary quest ID.
public static class NewRebindGuideProtocol
{
 public const int Version=7;
 public const ushort RequestOpcode=63146,ReplyOpcode=63147;
 public const string Mode="NEW-rebind-guide1267-1269-explicit-restore-v7";
 static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=5};
 static bool Hex(string? s)=>s is{Length:64}&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 static bool TaskShape(NewRebindGuideTaskState? t,uint expected)
 {
  if(t is null||t.QuestId!=expected||!Hex(t.SourceSha256)||string.IsNullOrWhiteSpace(t.Title)||t.Title.Length>256||!Enum.IsDefined(t.Phase))return false;
  if(t.Phase==NewRebindGuidePhase.NotStarted)return t.Progress==0&&t.InstanceId==""&&t.ReceiptId=="";
  if(t.InstanceId is not{Length:32}||!t.InstanceId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f'))return false;
  return t.Progress==(t.Phase==NewRebindGuidePhase.Active?0:1)&&(t.Phase==NewRebindGuidePhase.Completed?Hex(t.ReceiptId):t.ReceiptId=="");
 }
 static bool TasksShape(NewRebindGuideReply r)=>r.Code==NewRebindGuideCode.TaskState?r.Tasks is{Length:3}&&r.Tasks.Select((t,i)=>TaskShape(t,(uint)(1267+i))).All(x=>x)&&r.Pages is{Length:0}:r.Tasks is null;
 static bool Shape(NewRebindGuideRequest r)=>r.Version==Version&&r.Mode==Mode&&Hex(r.SessionIdentity)&&Hex(r.Nonce)&&r.RequestId>0&&Enum.IsDefined(r.Operation)&&r.StoreRevision>=0&&Hex(r.RootSha256)&&(r.Operation is NewRebindGuideOperation.Begin1267 or NewRebindGuideOperation.BeginSubmit1267 or NewRebindGuideOperation.Begin1268 or NewRebindGuideOperation.BeginSubmit1268 or NewRebindGuideOperation.Begin1269 or NewRebindGuideOperation.BeginSubmit1269?r.EntityId>0&&r.Page==0&&r.Group==0&&r.Dialogue==0&&r.TextSha256=="":r.Operation==NewRebindGuideOperation.Acknowledge?r.EntityId==0&&r.Page is >=0 and <4&&r.Group>0&&r.Dialogue>0&&Hex(r.TextSha256):r.EntityId==0&&r.Page==0&&r.Group==0&&r.Dialogue==0&&r.TextSha256=="");
 public static byte[] Encode(NewRebindGuideRequest r){if(!Shape(r))throw new InvalidDataException("rebind_task_request_shape");return JsonSerializer.SerializeToUtf8Bytes(r,Json);}
 public static NewRebindGuideRequest Decode(ReadOnlySpan<byte> bytes){if(bytes.Length is 0 or >2048)throw new InvalidDataException("rebind_task_request_size");var r=JsonSerializer.Deserialize<NewRebindGuideRequest>(bytes,Json)??throw new InvalidDataException("rebind_task_request_null");if(!bytes.SequenceEqual(Encode(r)))throw new InvalidDataException("rebind_task_request_canonical");return r;}
 public static byte[] EncodeReply(NewRebindGuideReply r){if(r.Version!=Version||r.Mode!=Mode||!Hex(r.SessionIdentity)||!Hex(r.Nonce)||r.RequestId<0||!Enum.IsDefined(r.Code)||!TasksShape(r)||(r.Code==NewRebindGuideCode.Submitted?!Hex(r.ReceiptId):r.ReceiptId!="")||r.Pages is null||(r.Code==NewRebindGuideCode.Restored&&r.Pages.Length!=0)||r.Pages.Length>4||r.Pages.Any(p=>p is null||p.Text is null||p.Text.Length>4096||!Hex(p.TextSha256))||(r.Code==NewRebindGuideCode.OutcomeUnknown?r.StoreRevision!=-1||r.RootSha256!="":r.StoreRevision<0||!Hex(r.RootSha256)))throw new InvalidDataException("rebind_task_reply_shape");var bytes=JsonSerializer.SerializeToUtf8Bytes(r,Json);if(bytes.Length>32768)throw new InvalidDataException("rebind_task_reply_size");return bytes;}
 public static NewRebindGuideReply DecodeReply(ReadOnlySpan<byte> bytes){if(bytes.Length is 0 or >32768)throw new InvalidDataException("rebind_task_reply_size");var r=JsonSerializer.Deserialize<NewRebindGuideReply>(bytes,Json)??throw new InvalidDataException("rebind_task_reply_null");if(!bytes.SequenceEqual(EncodeReply(r)))throw new InvalidDataException("rebind_task_reply_canonical");return r;}
}
