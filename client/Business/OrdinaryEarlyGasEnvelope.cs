using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class OrdinaryEarlyGasEnvelope
{
 internal static bool Id(string? s)=>s is{Length:32}&&s.All(char.IsAsciiHexDigit);
 internal static bool Token(string? s)=>s is{Length:64}&&s.All(char.IsAsciiHexDigit);
 internal static bool Valid(OrdinaryEarlyGasState s)=>s.Version==1&&s.PolicyId==OrdinaryEarlyGasContract.Policy&&s.CharacterId>0&&s.Generation>0&&Id(s.MovementSession)&&s.GsMap is 100 or 204&&s.PlayerRevision>0&&s.ActorRevision>0&&s.CombatRevision>0&&s.PositionRevision==s.PlayerRevision&&s.Gas is>=0 and<=10&&s.MaxGas==10&&s.Code is{Length:<=256}&&!s.Code.Any(char.IsControl)&&s.AdmissionToken is not null&&(s.AdmissionToken.Length==0||Token(s.AdmissionToken))&&
  (s.Command is null||OrdinaryEarlyGasCreditEnvelope.CommandValid(s.Command)&&s.Command.Generation==s.Generation&&s.Command.MovementSession==s.MovementSession&&s.Command.ExpectedActorRevision==s.ActorRevision&&s.Command.ExpectedPlayerRevision==s.PlayerRevision&&s.Command.ExpectedCombatRevision==s.CombatRevision)&&
  (!s.CanRecover||s.Saved&&!s.Used&&s.Gas==0&&s.GsMap==100&&Token(s.AdmissionToken)&&s.Command is not null);
 internal static bool Follows(OrdinaryEarlyGasState s,OrdinaryEarlyGasState? old)=>Valid(s)&&(old is null||s.CharacterId==old.CharacterId&&s.Generation==old.Generation&&s.PlayerRevision>=old.PlayerRevision&&s.ActorRevision>=old.ActorRevision&&s.CombatRevision>=old.CombatRevision&&(!old.Used||s.Used));
 internal static bool TryReply(Packet packet,out OrdinaryEarlyGasReply r)
 {
  r=null!;try
  {
   if(packet.Opcode!=OrdinaryEarlyGasOp.Reply||packet.Payload.Length>OrdinaryEarlyGasContract.ReplyBytes)return false;
   using var doc=JsonDocument.Parse(packet.Payload);var root=doc.RootElement;
   if(!AdventureEnvelope.Object(root,"version","requestId","requestOp","accepted","saved","wasReplay","outcome","code","state","acknowledgement"))return false;
   var state=root.GetProperty("state");if(state.ValueKind!=JsonValueKind.Null)
   {
    if(!AdventureEnvelope.Object(state,"version","policyId","characterId","generation","movementSession","gsMap","playerRevision","actorRevision","combatRevision","positionRevision","saved","gas","maxGas","used","canRecover","code","admissionToken","command"))return false;
    var command=state.GetProperty("command");if(command.ValueKind!=JsonValueKind.Null&&!OrdinaryEarlyGasCreditEnvelope.CommandShape(command))return false;
   }
   var ack=root.GetProperty("acknowledgement");if(ack.ValueKind!=JsonValueKind.Null&&(!AdventureEnvelope.Object(ack,"originalRequestId","originalOp","admissionToken","command")||!OrdinaryEarlyGasCreditEnvelope.CommandShape(ack.GetProperty("command"))))return false;
   r=packet.Json<OrdinaryEarlyGasReply>();
   if(r.Version!=1||!Id(r.RequestId)||r.RequestOp is not(OrdinaryEarlyGasOp.Read or OrdinaryEarlyGasOp.Recover or OrdinaryEarlyGasOp.Check)||r.Code is not{Length:<=256}||r.Code.Any(char.IsControl)||r.State is{} s&&(!Valid(s)||s.Saved!=r.Saved))return false;
   if(r.Outcome is not("read" or "committed" or "not_committed" or "rejected")||r.Accepted!=(r.Outcome is "read" or "committed" or "not_committed")||r.WasReplay&&r.Outcome!="committed")return false;
   if(r.Outcome=="read")return r.RequestOp==OrdinaryEarlyGasOp.Read&&r.State is not null&&r.Acknowledgement is null;
   if(r.Outcome is "committed" or "not_committed")return r.Saved&&r.RequestOp is OrdinaryEarlyGasOp.Recover or OrdinaryEarlyGasOp.Check&&
    (r.Outcome!="not_committed"||r.RequestOp==OrdinaryEarlyGasOp.Check)&&r.Acknowledgement is{} a&&a.OriginalOp==OrdinaryEarlyGasOp.Recover&&Id(a.OriginalRequestId)&&Token(a.AdmissionToken)&&OrdinaryEarlyGasCreditEnvelope.CommandValid(a.Command)&&
    (r.Outcome!="committed"||r.State is{Used:true});
   return r.Acknowledgement is null;
  }
  catch(Exception e)when(e is JsonException or InvalidOperationException or FormatException or OverflowException){r=null!;return false;}
 }
}
