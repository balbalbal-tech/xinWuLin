using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class OrdinaryLethalTrainingEnvelope
{
 internal static bool Id(string? value)=>value is{Length:32}&&value.All(char.IsAsciiHexDigit);
 private static bool OptionalId(string? value)=>value is not null&&(value.Length==0||Id(value));
 internal static bool Command(OrdinaryLethalTrainingCommand? c,ushort op)=>c is not null&&c.Generation>0&&Id(c.MovementSession)&&c.PlayerBefore>0&&c.ActorBefore>0&&c.PositionRevision==c.PlayerBefore&&c.LifeSequence==1&&
  (op==OrdinaryLethalTrainingOp.Begin?c.EncounterId==""&&c.DeathId==""&&ActiveSkillEnvelope.ValidPracticeReference(c.Target):
   op is OrdinaryLethalTrainingOp.End or OrdinaryLethalTrainingOp.Revive&&Id(c.EncounterId)&&c.Target is null&&
   (op==OrdinaryLethalTrainingOp.Revive?Id(c.DeathId):c.DeathId==""));
 internal static bool Valid(OrdinaryLethalTrainingState s)=>s.Version==1&&s.PolicyId==OrdinaryLethalTrainingContract.Policy&&s.CharacterId>0&&s.Generation>0&&s.PlayerRevision>0&&s.ActorRevision>0&&s.PositionRevision==s.PlayerRevision&&s.GsMap is 100 or 204&&Id(s.MovementSession)&&OptionalId(s.AdmissionToken)&&OptionalId(s.EncounterId)&&OptionalId(s.ActiveEncounterId)&&s.ControlHighWater>=0&&s.HitCount is>=0 and<=20&&s.PlayerMaxHp==100&&s.PlayerHp is>=0 and<=100&&s.Code is{Length:<=256}&&!s.Code.Any(char.IsControl)&&
  s.Status is "none" or "active" or "paused" or "ended" or "revived" or "dead" or "exhausted" or "unknown"&&
  (s.Target is null||ActiveSkillEnvelope.ValidPracticeReference(s.Target)&&s.Target.CharacterId==s.CharacterId&&s.Target.CharacterGeneration==s.Generation)&&
  (s.EncounterId.Length!=0?s.Target is not null:s.HitCount==0&&s.Status is "none" or "unknown")&&
  (s.Status!="active"||s.PlayerHp>0&&s.LifeSequence==1&&s.EncounterId.Length>0&&s.ActiveEncounterId==s.EncounterId)&&
  (s.ActiveEncounterId.Length==0||s.Status=="active"&&s.ActiveEncounterId==s.EncounterId)&&
  (s.LifeSequence is 1 or 2)&&OptionalId(s.DeathId)&&
  (s.DeathId.Length==0||s.HitCount>0&&s.Status is "dead" or "revived" or "unknown")&&
  (s.EncounterId.Length>0||s.LifeSequence==1&&s.DeathId=="")&&
  (s.Status!="dead"||s.PlayerHp==0&&s.LifeSequence==1&&Id(s.DeathId)&&s.ActiveEncounterId=="")&&
  (s.Status!="revived"||s.LifeSequence==2&&Id(s.DeathId)&&s.PlayerHp>0&&s.ActiveEncounterId=="")&&
  (s.LifeSequence!=2||s.Status=="revived")&&
  (s.PlayerHp!=0||s.Status is "dead" or "unknown")&&
  (!(s.CanBegin||s.CanResume||s.CanEnd||s.CanRevive)||s.Saved)&&
  (!s.CanBegin||s.EncounterId==""&&s.PlayerHp>0&&s.Target is not null&&Id(s.AdmissionToken)&&s.GsMap==100)&&
  (!s.CanPause||Id(s.EncounterId)&&s.ActiveEncounterId==s.EncounterId)&&
  (!s.CanResume||Id(s.EncounterId)&&s.Status=="paused"&&s.PlayerHp>0&&s.GsMap==100)&&
  (!s.CanEnd||Id(s.EncounterId)&&Id(s.AdmissionToken)&&s.PlayerHp>0&&s.Status is "active" or "paused" or "exhausted")&&
  (!s.CanRevive||Id(s.EncounterId)&&Id(s.AdmissionToken)&&s.Status=="dead"&&s.LifeSequence==1&&Id(s.DeathId));
 internal static bool Follows(OrdinaryLethalTrainingState s,OrdinaryLethalTrainingState? old)
 {
  if(!Valid(s))return false;
  if(old is null)return true;
  if(s.CharacterId!=old.CharacterId||s.Generation!=old.Generation||s.PlayerRevision<old.PlayerRevision||s.ActorRevision<old.ActorRevision||s.ControlHighWater<old.ControlHighWater)return false;
  if(old.EncounterId.Length>0&&s.EncounterId!=old.EncounterId)return false;
  if(s.EncounterId==old.EncounterId&&s.EncounterId.Length>0&&(s.Target!=old.Target||s.HitCount<old.HitCount||s.LifeSequence<old.LifeSequence||old.DeathId.Length>0&&s.DeathId!=old.DeathId||old.Status is "ended" or "revived"&&s.Status!=old.Status))return false;
  if(s.EncounterId==old.EncounterId&&s.EncounterId.Length>0&&
   (s.HitCount!=old.HitCount||s.LifeSequence!=old.LifeSequence||s.DeathId!=old.DeathId||s.PlayerHp!=old.PlayerHp)&&
   (s.PlayerRevision<=old.PlayerRevision||s.ActorRevision<=old.ActorRevision))return false;
  return true;
 }
 internal static bool TryReply(Packet packet,out OrdinaryLethalTrainingReply r)
 {
  r=null!;try
  {
   if(packet.Opcode!=OrdinaryLethalTrainingOp.Reply||packet.Payload.Length>OrdinaryLethalTrainingContract.ReplyBytes)return false;
   using var json=JsonDocument.Parse(packet.Payload);
   if(!AdventureEnvelope.Object(json.RootElement,"version","requestId","requestOp","accepted","saved","wasReplay","outcome","originalRequestId","controlSequence","requestedEncounterId","requestedEncounterStopped","code","state","acknowledgement"))return false;
   r=packet.Json<OrdinaryLethalTrainingReply>();
   if(r.Version!=1||!Id(r.RequestId)||r.RequestOp<OrdinaryLethalTrainingOp.Read||r.RequestOp>OrdinaryLethalTrainingOp.Check||r.Code is not{Length:<=256}||r.Code.Any(char.IsControl)||!OptionalId(r.OriginalRequestId)||!OptionalId(r.RequestedEncounterId)||r.ControlSequence<0||r.State is{} s&&(!Valid(s)||s.Saved!=r.Saved))return false;
   if(r.Outcome is not("read" or "committed" or "not_committed" or "control" or "rejected" or "unknown")||r.Accepted!=(r.Outcome is "read" or "committed" or "control")||r.WasReplay&&r.Outcome!="committed")return false;
   if(r.Outcome=="read"&&(r.RequestOp!=OrdinaryLethalTrainingOp.Read||r.State is null)||r.Outcome=="control"&&(r.RequestOp is not(OrdinaryLethalTrainingOp.Pause or OrdinaryLethalTrainingOp.Resume)||r.State is null)||r.RequestedEncounterStopped&&(r.RequestOp!=OrdinaryLethalTrainingOp.Pause||r.Outcome!="control"||!Id(r.RequestedEncounterId)))return false;
   if(r.Outcome is "committed" or "not_committed")
   {
    if(r.RequestOp is not(OrdinaryLethalTrainingOp.Begin or OrdinaryLethalTrainingOp.End or OrdinaryLethalTrainingOp.Revive or OrdinaryLethalTrainingOp.Check)||r.Outcome=="not_committed"&&r.RequestOp!=OrdinaryLethalTrainingOp.Check||!r.Saved||r.Acknowledgement is not{} a||!Id(a.OriginalRequestId)||!Id(a.AdmissionToken)||!Command(a.Command,a.OriginalOp)||!OptionalId(a.EncounterId)||r.Outcome=="committed"&&!Id(a.EncounterId))return false;
   }
   else if(r.Acknowledgement is not null)return false;
   return true;
  }
  catch(Exception e)when(e is JsonException or InvalidOperationException or FormatException or OverflowException){r=null!;return false;}
 }
 internal static bool TryChanged(Packet packet,out OrdinaryLethalTrainingState s)
 {
  s=null!;try
  {
   if(packet.Opcode!=OrdinaryLethalTrainingOp.Changed||packet.Payload.Length>OrdinaryLethalTrainingContract.ReplyBytes)return false;
   using var json=JsonDocument.Parse(packet.Payload);
   if(!AdventureEnvelope.Object(json.RootElement,"version","requestId","state"))return false;
   var r=packet.Json<OrdinaryLethalTrainingChanged>();if(r.Version!=1||r.State is null||!Valid(r.State))return false;s=r.State;return true;
  }
  catch(Exception e)when(e is JsonException or InvalidOperationException or FormatException or OverflowException){return false;}
 }
}
