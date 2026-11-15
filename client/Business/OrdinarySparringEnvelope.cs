using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class OrdinarySparringEnvelope
{
 internal static bool Id(string? v)=>v is{Length:32}&&v.All(char.IsAsciiHexDigit);
 private static int SparringDamage(OrdinarySparringState s)=>s.SparringCounterDamageTotal??5*Math.Min(s.HitCount,4);
 private static int RetaliationDamage(OrdinarySparringState s)=>s.RetaliationDamageTotal??0;
 private static bool Health(OrdinarySparringState s)=>s.LethalHealth is{} h?
  s.Enrolled&&s.SparringCounterDamageTotal.HasValue&&h.MatchesHp(s.PlayerHp)&&
   h.SparringDamageTotal==SparringDamage(s)&&h.RetaliationDamageTotal==RetaliationDamage(s)&&h.BandageRecoveredHpTotal==s.RecoveredHpTotal:
  s.RecoveredHpTotal>=0&&s.RecoveredHpTotal<=SparringDamage(s)+RetaliationDamage(s)&&s.PlayerHp is>=1 and<=100&&
   s.PlayerHp==100-SparringDamage(s)-RetaliationDamage(s)+s.RecoveredHpTotal;
 internal static bool Valid(OrdinarySparringState? s)
 {
  if(s is null||s.Version!=1||s.PolicyId!=OrdinarySparringContract.Policy||s.CharacterId==0||s.Generation<1||s.ActorRevision<1||s.PlayerRevision<1||s.PositionRevision!=s.PlayerRevision||!Id(s.MovementSession)||
   s.HitCount is<0 or>5||s.PlayerMaxHp!=100||s.SparringCounterDamageTotal.HasValue!=s.RetaliationDamageTotal.HasValue||
   SparringDamage(s)<0||SparringDamage(s)>5*Math.Min(s.HitCount,4)||RetaliationDamage(s) is<0 or>320||
   s.LethalHealth is null&&RetaliationDamage(s)==0&&SparringDamage(s)!=5*Math.Min(s.HitCount,4)||!s.Enrolled&&RetaliationDamage(s)!=0||
   !Health(s)||s.PlayerHp==0&&(s.CanBegin||s.CanAttack)||s.Code is null||s.Code.Length>256||s.ServerUnixMs<0||s.NextAttackUnixMs<0||s.Completed!=(s.HitCount==5)||
   !s.Enrolled&&(s.HitCount!=0||s.Target is not null||s.NextAttackUnixMs!=0||s.CanAttack)||s.CanBegin&&(!s.Saved||s.Enrolled||s.Code!="")||s.CanAttack&&(!s.Saved||!s.Enrolled||s.Completed||s.Code!=""||s.ServerUnixMs<s.NextAttackUnixMs))return false;
  return !s.Enrolled||s.Target is{} t&&Id(t.EncounterId)&&t.Generation==1&&t.Position.IsFinite&&t.MaxHp==50&&t.Hp==50-s.HitCount*10;
 }
 internal static bool Follows(OrdinarySparringState next,OrdinarySparringState? before)
 {
  if(!Valid(next))return false;if(before is null)return true;
  return next.CharacterId==before.CharacterId&&next.Generation==before.Generation&&next.ActorRevision>=before.ActorRevision&&next.PlayerRevision>=before.PlayerRevision&&next.PositionRevision>=before.PositionRevision&&
   (!before.Enrolled||next.Enrolled&&next.Target!.EncounterId==before.Target!.EncounterId&&next.Target.Generation==before.Target.Generation&&next.Target.Position==before.Target.Position)&&next.HitCount>=before.HitCount&&
   next.RecoveredHpTotal>=before.RecoveredHpTotal&&
   (before.LethalHealth is null||next.LethalHealth is not null)&&
   (next.LethalHealth is null||next.LethalHealth.Follows(before.LethalHealth))&&
   (!before.SparringCounterDamageTotal.HasValue||next.SparringCounterDamageTotal.HasValue)&&
   SparringDamage(next)>=SparringDamage(before)&&RetaliationDamage(next)>=RetaliationDamage(before)&&
   ((next.LethalHealth==before.LethalHealth&&next.Enrolled==before.Enrolled&&next.HitCount==before.HitCount&&next.RecoveredHpTotal==before.RecoveredHpTotal&&SparringDamage(next)==SparringDamage(before)&&RetaliationDamage(next)==RetaliationDamage(before))||next.ActorRevision>before.ActorRevision&&next.PlayerRevision>before.PlayerRevision);
 }
 internal static bool TryRead(Packet packet,out OrdinarySparringReply? reply)
 {
  reply=null;try
  {
   if(packet.Opcode!=OrdinarySparringOp.Reply||packet.Payload.Length>16384)return false;
   using var doc=JsonDocument.Parse(packet.Payload);
   if(!AdventureEnvelope.Object(doc.RootElement,"version","requestId","requestOp","accepted","saved","wasReplay","code","state"))return false;
   var r=packet.Json<OrdinarySparringReply>();
   if(r.Version!=1||!Id(r.RequestId)||r.RequestOp is not(OrdinarySparringOp.Read or OrdinarySparringOp.Begin or OrdinarySparringOp.Attack)||r.Code is null||r.Code.Length>256||r.Accepted&&r.State is null||r.State is{} s&&(!Valid(s)||s.Saved!=r.Saved))return false;
   reply=r;return true;
  }
  catch(Exception e)when(e is JsonException or InvalidOperationException or FormatException or OverflowException){return false;}
 }
}
