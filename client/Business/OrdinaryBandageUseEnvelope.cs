using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class OrdinaryBandageUseEnvelope
{
 internal static bool TryRead(Packet packet,out OrdinaryBandageUseReply reply)
 {
  reply=null!;
  try
  {
   if(packet.Opcode!=OrdinaryBandageUseOp.Reply)return false;
   using var doc=JsonDocument.Parse(packet.Payload);
   if(!AdventureEnvelope.Object(doc.RootElement,"version","requestId","requestOpcode","accepted","saved","wasReplay","outcome","code","ack","state"))return false;
   var r=packet.Json<OrdinaryBandageUseReply>();
   if(r.Version!=1||r.RequestId is not{Length:>0 and<=128}||r.Code is not{Length:<=256}||r.RequestOpcode is not(OrdinaryBandageUseOp.Read or OrdinaryBandageUseOp.Use or OrdinaryBandageUseOp.Check)||
    r.Outcome is not("unknown" or "rejected" or "read" or "committed" or "not_committed")||r.State is{} s&&!Valid(s))return false;
   if(r.Accepted!=(r.Outcome is "read" or "committed")||r.WasReplay&&r.Outcome!="committed"||
    r.Outcome=="read"&&r.RequestOpcode!=OrdinaryBandageUseOp.Read||r.Outcome=="committed"&&r.RequestOpcode==OrdinaryBandageUseOp.Read||
    r.Outcome=="not_committed"&&r.RequestOpcode!=OrdinaryBandageUseOp.Check)return false;
   if(r.Accepted&&(r.State is null||!r.Saved||r.Outcome is not("read" or "committed")))return false;
   if(r.Outcome=="committed")
   {
    var a=r.Ack;if(!r.Accepted||!r.Saved||a is null||a.RequestId!=r.RequestId||a.Command is null||a.UseRevision!=a.Command.ExpectedUseRevision+1||a.Command.HpBefore is<1 or>=100||a.Command.MaxHp!=100||a.Restored!=Math.Min(20,100-a.Command.HpBefore)||a.HpAfter!=a.Command.HpBefore+a.Restored)return false;
   }
   else if(r.Ack is not null)return false;
   reply=r;return true;
  }
  catch(Exception e)when(e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException){return false;}
 }
 internal static bool Valid(OrdinaryBandageUseState s)=>s.CharacterId>0&&s.Generation>0&&s.ActorRevision>0&&s.PlayerRevision>0&&s.PositionRevision==s.PlayerRevision&&
  s.MovementSession is{Length:32}&&s.MovementSession.All(char.IsAsciiHexDigit)&&s.Policy==OrdinaryBandageUseContract.Policy&&s.Version==1&&s.Hp is>=0 and<=100&&s.MaxHp==100&&
  s.UseRevision is>=0 and<=128&&s.Code is{Length:<=256}&&s.Items is{Count:<=64}&&s.Items.All(i=>i is not null&&i.InstanceId>0&&i.Generation==1&&i.BagCell is>=0 and<64&&i.Name is{Length:>0 and<=128})&&
  s.Items.Select(i=>i.InstanceId).Distinct().Count()==s.Items.Count&&s.Items.Select(i=>i.BagCell).Distinct().Count()==s.Items.Count&&
  (!s.CanUse||s.Saved&&s.Hp is>=1 and<100&&s.UseRevision<128&&s.Items.Count>0&&s.Code=="");
}
