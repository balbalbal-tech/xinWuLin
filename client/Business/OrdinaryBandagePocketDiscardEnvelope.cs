using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class OrdinaryBandagePocketDiscardEnvelope
{
 private static bool Id(string? s)=>s is{Length:>0 and<=64}&&s.All(c=>char.IsAsciiLetterOrDigit(c)||c is '_' or '-' or '.');
 private static bool Token(string? s)=>s is{Length:32}&&s.All(char.IsAsciiHexDigit);
 internal static bool TryRead(Packet packet,out OrdinaryBandagePocketDiscardReply reply)
 {
  reply=null!;
  try
  {
   if(packet.Opcode!=OrdinaryBandagePocketDiscardOp.Reply||packet.Payload.Length>32768)return false;
   using var doc=JsonDocument.Parse(packet.Payload);
   if(!AdventureEnvelope.Object(doc.RootElement,"version","requestId","requestOpcode","accepted","saved","wasReplay","outcome","code","acknowledgement","state"))return false;
   var r=packet.Json<OrdinaryBandagePocketDiscardReply>();
   if(r.Version!=1||!Id(r.RequestId)||r.Code is not{Length:<=256}||r.Code.Any(char.IsControl)||r.RequestOpcode is not(OrdinaryBandagePocketDiscardOp.Open or OrdinaryBandagePocketDiscardOp.Discard or OrdinaryBandagePocketDiscardOp.Check)||r.Outcome is not("unknown" or "rejected" or "read" or "committed" or "not_committed")||r.State is{} s&&!Valid(s))return false;
   if(r.Accepted!=(r.Outcome is "read" or "committed")||r.WasReplay&&r.Outcome!="committed"||r.Outcome=="read"&&r.RequestOpcode!=OrdinaryBandagePocketDiscardOp.Open||r.Outcome=="committed"&&r.RequestOpcode==OrdinaryBandagePocketDiscardOp.Open||r.Outcome=="not_committed"&&r.RequestOpcode!=OrdinaryBandagePocketDiscardOp.Check)return false;
   if(r.Outcome is "read" or "committed" or "not_committed"&&!r.Saved)return false;
   if(r.Outcome=="read"&&r.State is null)return false;
   if(r.Outcome=="committed")
   {
    if(r.Acknowledgement is not{} a||!Id(a.RequestId)||!OrdinaryBandageDiscardRules.Shape(a.Command)||a.DiscardRevision!=a.Command.ExpectedDiscardRevision+1||r.RequestOpcode==OrdinaryBandagePocketDiscardOp.Discard&&a.RequestId!=r.RequestId)return false;
   }
   else if(r.Acknowledgement is not null)return false;
   reply=r;return true;
  }
  catch(Exception e)when(e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException){return false;}
 }
 internal static bool Valid(OrdinaryBandagePocketDiscardState s)=>s.CharacterId>0&&s.Generation>0&&s.ActorRevision>0&&s.PlayerRevision>0&&s.PositionRevision==s.PlayerRevision&&s.GsMap is 100 or 204&&Token(s.MovementSession)&&s.Session is not null&&(s.Session.Length==0||Token(s.Session))&&s.Code is{Length:<=256}&&!s.Code.Any(char.IsControl)&&s.DiscardRevision is>=0 and<=64&&s.Items is{Count:<=64}&&s.Items.All(i=>i is not null&&i.InstanceId>0&&i.Generation==1&&i.BagCell is>=0 and<64&&i.Name is{Length:>0 and<=128}&&!i.Name.Any(char.IsControl))&&s.Items.Select(i=>i.InstanceId).Distinct().Count()==s.Items.Count&&s.Items.Select(i=>i.BagCell).Distinct().Count()==s.Items.Count&&(!s.CanDiscard||s.Saved&&Token(s.Session)&&s.DiscardRevision<64&&s.Items.Count>0&&s.Code.Length==0);
}
