using Jianxia2.BusinessHost.OrdinaryStorage;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
 private bool ReplayPocketDiscard(Peer peer,Packet packet,string id){if(!OrdinaryBandagePocketDiscardOpcode(packet.Opcode))return false;HandleOrdinaryBandagePocketDiscard(peer,packet,id);return true;}
 private static bool OrdinaryBandagePocketDiscardOpcode(ushort op)=>op is OrdinaryBandagePocketDiscardOp.Open or OrdinaryBandagePocketDiscardOp.Discard or OrdinaryBandagePocketDiscardOp.Check;
 private bool PocketDiscardIdentity(Peer peer,out uint id)
 {
  id=0;return !peer.MobileBootstrap&&OrdinaryCombatOwner(peer,out id)&&OrdinaryCombat.Ordinary36UpgradePolicy.OwnerDomain(_store.State,id)&&_store.State.CombatTestWorld?.Players.ContainsKey(id)!=true;
 }
 private string PocketDiscardAdmission(Peer peer,AdventureMovementState expected,bool full)
 {
  if(!PocketDiscardIdentity(peer,out uint id))return "pocket_discard_owner";
  if(!AllBusinessSaved)return "pocket_discard_recovery_required";
  if(!full)return "";
  string code=OrdinaryCombatAdmission(peer,false);if(code.Length!=0)return code;
  var current=_adventureMovement?.State(id,peer.Id);
  if(current is null||current!=expected||current.GsMap is not (100 or 204)||current.Moving||!current.Saved)return "pocket_discard_position_stale";
  var p=_store.State.AdventurePlayers[id];
  if(_store.State.ActiveSkills.TryGetValue(id,out var active)&&!OrdinaryCombat.Ordinary36UpgradePolicy.NoPendingActivity(p,active))return "pocket_discard_activity_pending";
  return "";
 }
 private void HandleOrdinaryBandagePocketDiscard(Peer peer,Packet packet,string requestId)
 {
  PocketDiscardResult result=new(false,AllBusinessSaved,"pocket_discard_owner");OrdinaryBandagePocketDiscardState? view=null;
  // Like other mutations this handler runs synchronously under the Host packet gate.
  // Exact selected-owner authority is checked again by the service immediately before commit.
  if(_ordinaryStorage is not null&&PocketDiscardIdentity(peer,out uint id)&&StorageCallerFor(peer)is{} caller&&_adventureMovement?.State(id,peer.Id)is{} movement)
  {
   string Authority(bool full)=>PocketDiscardAdmission(peer,movement,full);
   if(packet.Opcode==OrdinaryBandagePocketDiscardOp.Open){Read<EmptyRequest>(packet);result=_ordinaryStorage.OpenPocketDiscard(caller,movement,Authority);}
   else if(packet.Opcode==OrdinaryBandagePocketDiscardOp.Check)result=_ordinaryStorage.CheckPocketDiscard(caller,movement,Authority,Read<OrdinaryBandagePocketDiscardCheck>(packet));
   else result=_ordinaryStorage.DiscardPocketBandage(caller,movement,Authority,Read<OrdinaryBandagePocketDiscardRequest>(packet));
   if(_adventureMovement?.State(id,peer.Id)is{} current){movement=current;view=_ordinaryStorage.PocketDiscardView(caller,movement,Authority);}
  }
  // Publish the authoritative actor before the read reply; client freshness stays strict.
  if(result.Accepted&&result.Saved&&AllBusinessSaved&&packet.Opcode==OrdinaryBandagePocketDiscardOp.Open)State(peer,"");
  Send(peer,OrdinaryBandagePocketDiscardOp.Reply,new OrdinaryBandagePocketDiscardReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=result.Accepted,Saved=result.Saved&&AllBusinessSaved,WasReplay=result.WasReplay,Outcome=result.Outcome,Code=result.Code,Acknowledgement=result.Ack,State=view});
  if(result.Accepted&&!result.WasReplay&&packet.Opcode==OrdinaryBandagePocketDiscardOp.Discard)PublishCraftMutation(peer);
 }
}
