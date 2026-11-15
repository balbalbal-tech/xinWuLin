using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class OrdinaryLoafDiscardEnvelope
{
 internal static bool Hex(string? s,int length)=>s is not null&&s.Length==length&&s.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c));
 private static bool Code(string? s)=>s is{Length:<=128}&&s.All(c=>char.IsAsciiLetterOrDigit(c)||c=='_');
 internal static bool CommandValid(OrdinaryLoafDiscardCommand? c)=>c is not null&&c.Generation>0&&c.ExpectedPlayerRevision>0&&c.ExpectedPlayerRevision<long.MaxValue&&c.ExpectedActorRevision>0&&c.ExpectedActorRevision<long.MaxValue&&c.ExpectedDiscardRevision is>=0 and<OrdinaryLoafDiscardContract.MaximumReceipts&&c.InstanceId>0&&c.ItemGeneration==1&&c.BagCell is>=0 and<OrdinaryLoafDiscardContract.BagCells;
 internal static bool IntentValid(OrdinaryLoafDiscardIntent? q)=>q is not null&&CommandValid(q.Command)&&Hex(q.AdmissionToken,64)&&Hex(q.MovementSession,32)&&q.PositionRevision==q.Command.ExpectedPlayerRevision&&q.GsMap is 100 or 204;
 internal static bool Valid(OrdinaryLoafDiscardState s)=>s.CharacterId>0&&s.Generation>0&&s.ActorRevision>0&&s.PlayerRevision>0&&s.PositionRevision==s.PlayerRevision&&s.GsMap is 100 or 204&&Hex(s.MovementSession,32)&&s.AdmissionToken is not null&&(s.AdmissionToken.Length==0||Hex(s.AdmissionToken,64))&&Code(s.Code)&&s.DiscardRevision is>=0 and<=OrdinaryLoafDiscardContract.MaximumReceipts&&s.Items is{Count:<=OrdinaryLoafDiscardContract.BagCells}&&s.Items.All(i=>i is not null&&i.InstanceId>0&&i.Generation==1&&i.BagCell is>=0 and<OrdinaryLoafDiscardContract.BagCells)&&s.Items.Select(i=>i.InstanceId).Distinct().Count()==s.Items.Count&&s.Items.Select(i=>i.BagCell).Distinct().Count()==s.Items.Count&&(!s.CanDiscard||s.Saved&&s.Completed282&&s.Code.Length==0&&Hex(s.AdmissionToken,64)&&s.DiscardRevision<OrdinaryLoafDiscardContract.MaximumReceipts&&s.Items.Count>0);
 private static bool Shape(JsonElement e,string[] required,params string[] optional)
 {
  if(e.ValueKind!=JsonValueKind.Object)return false;
  HashSet<string> seen=[];
  foreach(var p in e.EnumerateObject())if(!seen.Add(p.Name)||!required.Contains(p.Name)&&!optional.Contains(p.Name))return false;
  return required.All(seen.Contains);
 }
 private static bool CommandShape(JsonElement e)=>Shape(e,["generation","expectedPlayerRevision","expectedActorRevision","expectedDiscardRevision","instanceId","itemGeneration","bagCell"]);
 private static bool IntentShape(JsonElement e)=>Shape(e,["admissionToken","movementSession","positionRevision","gsMap","command"])&&CommandShape(e.GetProperty("command"));
 private static bool StateShape(JsonElement e)
 {
  if(!Shape(e,["characterId","generation","actorRevision","playerRevision","positionRevision","gsMap","movementSession","admissionToken","saved","completed282","canDiscard","discardRevision","code","items"])||e.GetProperty("items").ValueKind!=JsonValueKind.Array)return false;
  var items=e.GetProperty("items");return items.GetArrayLength()<=OrdinaryLoafDiscardContract.BagCells&&items.EnumerateArray().All(i=>Shape(i,["instanceId","generation","bagCell"]));
 }
 internal static bool TryRead(Packet packet,out OrdinaryLoafDiscardReply reply)
 {
  reply=null!;
  try
  {
   if(packet.Opcode!=OrdinaryLoafDiscardOp.Reply||packet.Payload.Length>OrdinaryLoafDiscardContract.ReplyBytes)return false;
   using var doc=JsonDocument.Parse(packet.Payload);var root=doc.RootElement;
   if(!Shape(root,["version","requestId","requestOpcode","accepted","saved","wasReplay","outcome","code"],"state","acknowledgement"))return false;
   if(root.TryGetProperty("state",out var state)&&state.ValueKind!=JsonValueKind.Null&&!StateShape(state))return false;
   if(root.TryGetProperty("acknowledgement",out var ack)&&ack.ValueKind!=JsonValueKind.Null&&
    (!Shape(ack,["originalRequestId","intent","discardRevision","playerRevision","actorRevision"])||!IntentShape(ack.GetProperty("intent"))))return false;
   var r=packet.Json<OrdinaryLoafDiscardReply>();
   if(r.Version!=1||!Hex(r.RequestId,32)||!Code(r.Code)||r.RequestOpcode is not(OrdinaryLoafDiscardOp.Read or OrdinaryLoafDiscardOp.Discard or OrdinaryLoafDiscardOp.Check)||r.State is{} s&&!Valid(s))return false;
   if(r.Outcome is not("read" or "committed" or "not_committed" or "rejected" or "unknown")||r.Accepted!=(r.Outcome is "read" or "committed" or "not_committed")||r.WasReplay&&r.Outcome!="committed")return false;
   if(r.Outcome=="read"&&(r.RequestOpcode!=OrdinaryLoafDiscardOp.Read||r.State is null)||r.Outcome=="committed"&&r.RequestOpcode==OrdinaryLoafDiscardOp.Read||r.Outcome=="not_committed"&&r.RequestOpcode!=OrdinaryLoafDiscardOp.Check)return false;
   if(r.Outcome is "committed" or "not_committed"&&(!r.Saved||r.State is{Saved:false}))return false;
   if(r.Outcome is "committed" or "not_committed")
   {
    if(r.Acknowledgement is not{} a||!Hex(a.OriginalRequestId,32)||!IntentValid(a.Intent)||r.RequestOpcode==OrdinaryLoafDiscardOp.Discard&&a.OriginalRequestId!=r.RequestId)return false;
    var c=a.Intent.Command;
    if(r.Outcome=="committed")
    {
     if(a.DiscardRevision!=c.ExpectedDiscardRevision+1||a.PlayerRevision!=c.ExpectedPlayerRevision+1||a.ActorRevision!=c.ExpectedActorRevision+1)return false;
     if(r.State is{} current&&(current.Generation!=c.Generation||current.PlayerRevision<a.PlayerRevision||current.ActorRevision<a.ActorRevision||current.DiscardRevision<a.DiscardRevision||current.Items.Any(i=>i.InstanceId==c.InstanceId)))return false;
    }
    else if(a.DiscardRevision!=0||a.PlayerRevision!=0||a.ActorRevision!=0)return false;
   }
   else if(r.Acknowledgement is not null)return false;
   reply=r;return true;
  }
  catch(Exception e)when(e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException){return false;}
 }
}
