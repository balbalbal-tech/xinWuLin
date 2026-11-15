using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class OrdinaryRetaliationEnvelope
{
 internal static bool Id(string? value)=>value is{Length:32}&&value.All(char.IsAsciiHexDigit);
 private static bool OptionalId(string? value)=>value is not null&&(value.Length==0||Id(value));
 internal static bool Command(OrdinaryRetaliationCommand? c,ushort op)=>c is not null&&c.Generation>0&&Id(c.MovementSession)&&c.PlayerBefore>0&&c.ActorBefore>0&&c.PositionRevision==c.PlayerBefore&&
  (op==OrdinaryRetaliationOp.Start?c.SessionId==""&&ActiveSkillEnvelope.ValidPracticeReference(c.Target):op==OrdinaryRetaliationOp.Close&&Id(c.SessionId)&&c.Target is null);
 private static bool Health(OrdinaryRetaliationState s)=>s.LethalHealth is{} h?
  h.MatchesHp(s.PlayerHp)&&!s.CanStart&&!s.CanResume&&!s.CanPause&&!s.CanClose&&s.ActiveSessionId==""&&s.Status is "none" or "closed":
  s.PlayerHp is>=1 and<=100;
 internal static bool Valid(OrdinaryRetaliationState s)=>s.Version==1&&s.PolicyId==OrdinaryRetaliationContract.Policy&&s.CharacterId>0&&s.Generation>0&&s.PlayerRevision>0&&s.ActorRevision>0&&s.PositionRevision==s.PlayerRevision&&s.GsMap is 100 or 204&&Id(s.MovementSession)&&OptionalId(s.AdmissionToken)&&OptionalId(s.SessionId)&&OptionalId(s.ActiveSessionId)&&s.ControlHighWater>=0&&s.HitCount is>=0 and<=16&&s.PlayerMaxHp==100&&Health(s)&&s.Code is{Length:<=256}&&!s.Code.Any(char.IsControl)&&
  s.Status is "none" or "active" or "paused" or "closed" or "exhausted" or "unknown"&&
  (s.Target is null||ActiveSkillEnvelope.ValidPracticeReference(s.Target)&&s.Target.CharacterId==s.CharacterId&&s.Target.CharacterGeneration==s.Generation)&&
  (s.SessionId.Length!=0?s.Target is not null:s.HitCount==0&&s.Status is "none" or "unknown")&&
  (s.Status!="active"||s.SessionId.Length>0&&s.ActiveSessionId==s.SessionId)&&
  (!(s.CanStart||s.CanResume||s.CanClose)||s.Saved)&&
  (!s.CanStart||s.SessionId==""&&s.Target is not null&&Id(s.AdmissionToken)&&s.GsMap==100)&&
  (!s.CanPause||Id(s.SessionId)&&s.ActiveSessionId==s.SessionId)&&
  (!s.CanResume||Id(s.SessionId)&&s.Status=="paused"&&s.GsMap==100)&&
  (!s.CanClose||Id(s.SessionId)&&Id(s.AdmissionToken)&&s.Status is not("closed" or "unknown"));
 internal static bool Follows(OrdinaryRetaliationState s,OrdinaryRetaliationState? old)
 {
  if(!Valid(s))return false;
  if(old is null)return true;
  if(s.CharacterId!=old.CharacterId||s.Generation!=old.Generation||s.PlayerRevision<old.PlayerRevision||s.ActorRevision<old.ActorRevision||s.ControlHighWater<old.ControlHighWater)return false;
  if(old.LethalHealth is not null&&s.LethalHealth is null||s.LethalHealth is{} h&&!h.Follows(old.LethalHealth)||
   s.LethalHealth!=old.LethalHealth&&(s.PlayerRevision<=old.PlayerRevision||s.ActorRevision<=old.ActorRevision))return false;
  if(s.SessionId==old.SessionId&&s.SessionId.Length>0&&(s.Target!=old.Target||s.HitCount<old.HitCount||old.Status=="closed"&&s.Status!="closed"))return false;
  return true;
 }
 internal static bool TryReply(Packet packet,out OrdinaryRetaliationReply r)
 {
  r=null!;try
  {
   if(packet.Opcode!=OrdinaryRetaliationOp.Reply||packet.Payload.Length>OrdinaryRetaliationContract.ReplyBytes)return false;
   using var json=JsonDocument.Parse(packet.Payload);
   if(!AdventureEnvelope.Object(json.RootElement,"version","requestId","requestOp","accepted","saved","wasReplay","outcome","originalRequestId","controlSequence","requestedSessionId","requestedSessionStopped","code","state","acknowledgement"))return false;
   r=packet.Json<OrdinaryRetaliationReply>();
   if(r.Version!=1||!Id(r.RequestId)||r.RequestOp<OrdinaryRetaliationOp.Read||r.RequestOp>OrdinaryRetaliationOp.Check||r.Code is not{Length:<=256}||r.Code.Any(char.IsControl)||!OptionalId(r.OriginalRequestId)||!OptionalId(r.RequestedSessionId)||r.ControlSequence<0||r.State is{} s&&(!Valid(s)||s.Saved!=r.Saved))return false;
   if(r.Outcome is not("read" or "committed" or "not_committed" or "control" or "rejected" or "unknown")||r.Accepted!=(r.Outcome is "read" or "committed" or "control")||r.WasReplay&&r.Outcome!="committed")return false;
   if(r.Outcome=="read"&&(r.RequestOp!=OrdinaryRetaliationOp.Read||r.State is null)||r.Outcome=="control"&&(r.RequestOp is not(OrdinaryRetaliationOp.Pause or OrdinaryRetaliationOp.Resume)||r.State is null)||r.RequestedSessionStopped&&(r.RequestOp!=OrdinaryRetaliationOp.Pause||r.Outcome!="control"||!Id(r.RequestedSessionId)))return false;
   if(r.Outcome is "committed" or "not_committed")
   {
    if(r.RequestOp is not(OrdinaryRetaliationOp.Start or OrdinaryRetaliationOp.Close or OrdinaryRetaliationOp.Check)||r.Outcome=="not_committed"&&r.RequestOp!=OrdinaryRetaliationOp.Check||!r.Saved||r.Acknowledgement is not{} a||!Id(a.OriginalRequestId)||!Id(a.AdmissionToken)||!Command(a.Command,a.OriginalOp)||!OptionalId(a.SessionId)||r.Outcome=="committed"&&!Id(a.SessionId))return false;
   }
   else if(r.Acknowledgement is not null)return false;
   return true;
  }
  catch(Exception e)when(e is JsonException or InvalidOperationException or FormatException or OverflowException){r=null!;return false;}
 }
 internal static bool TryChanged(Packet packet,out OrdinaryRetaliationState s)
 {
  s=null!;try
  {
   if(packet.Opcode!=OrdinaryRetaliationOp.Changed||packet.Payload.Length>OrdinaryRetaliationContract.ReplyBytes)return false;
   using var json=JsonDocument.Parse(packet.Payload);
   if(!AdventureEnvelope.Object(json.RootElement,"version","requestId","state"))return false;
   var r=packet.Json<OrdinaryRetaliationChanged>();if(r.Version!=1||r.State is null||!Valid(r.State))return false;s=r.State;return true;
  }
  catch(Exception e)when(e is JsonException or InvalidOperationException or FormatException or OverflowException){return false;}
 }
}
