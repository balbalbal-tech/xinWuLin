using Jianxia2.BusinessHost.OrdinaryLoafDiscard;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
 // Dedicated ordinary-family routing; no new startup mode or source-resource permission.
 private OrdinaryLoafDiscardService? _ordinaryLoafDiscard;
 private void PruneLoafDiscardAdmissions()=>_ordinaryLoafDiscard?.Prune((peerId,id)=>
  _peers.TryGetValue(peerId,out var peer)&&LoafDiscardOwner(peer,out uint current)&&current==id?_adventureMovement?.State(id,peerId):null);
 private bool LoafDiscardOwner(Peer peer,out uint id)
 {
  id=0;
  return !peer.MobileBootstrap&&!peer.TravelTerminal&&OrdinaryCombatOwner(peer,out id)&&
   Ordinary36UpgradePolicy.OwnerDomain(_store.State,id)&&_store.State.CombatTestWorld?.Players.ContainsKey(id)!=true&&
   _store.State.AdventurePlayers[id].Position.Map is 100 or 204&&_adventureMovement?.State(id,peer.Id)is{} m&&
   _travelSelections.TryGetValue(peer.Id,out var s)&&s.Generation==m.CharacterGeneration&&s.Session==m.Session&&(!s.Enabled||s.Ready);
 }
 private string LoafDiscardAuthority(Peer peer,uint expectedId,AdventureMovementState expected,bool full)
 {
  if(!LoafDiscardOwner(peer,out uint id)||id!=expectedId)return "loaf_discard_owner";
  if(_ordinaryCombatFaulted||_store.SecondLessonUnpublished)return "loaf_discard_recovery_required";
  if(!full)return "";
  if(!AllBusinessSaved)return "loaf_discard_save_pending";
  if(_adventureMovement?.State(id,peer.Id)is not{} current||current!=expected||current.Moving||!current.Saved||
   _adventureMovement.ReadRoute(id,peer.Id)is not{AuthorityMatches:true,RemainingWaypoints.Count:0})return "loaf_discard_position_stale";
  var p=_store.State.AdventurePlayers[id];
  if(_store.State.ActiveSkills.TryGetValue(id,out var active)&&!Ordinary36UpgradePolicy.NoPendingActivity(p,active))return "loaf_discard_activity_pending";
  return "";
 }
 private void HandleOrdinaryLoafDiscard(Peer peer,Packet packet,string requestId)
 {
  if(requestId is not{Length:32}||requestId.Any(c=>!char.IsAsciiHexDigit(c)||char.IsAsciiLetterUpper(c)))throw new InvalidDataException("loaf_discard_request_id");
  if(!OrdinaryLoafDiscardWireBudget.FitsMaximumReply())throw new InvalidOperationException("loaf_discard_wire_budget");
  if(packet.Payload.Length>OrdinaryLoafDiscardContract.RequestBytes)throw new InvalidDataException("loaf_discard_request_size");
  if(ObserveUnpublishedRecovery()){SendRecoveryResult(peer,packet.Opcode,requestId);return;}
  // Decode before the fault boundary: malformed external packets are not evidence of a damaged root.
  var read=packet.Opcode==OrdinaryLoafDiscardOp.Read?Read<OrdinaryLoafDiscardReadRequest>(packet):null;
  var check=packet.Opcode==OrdinaryLoafDiscardOp.Check?Read<OrdinaryLoafDiscardCheckRequest>(packet):null;
  var discard=packet.Opcode==OrdinaryLoafDiscardOp.Discard?Read<OrdinaryLoafDiscardRequest>(packet):null;
  if(read is null&&check is null&&discard is null)throw new InvalidDataException("loaf_discard_opcode");
  LoafDiscardResult result=new(false,AllBusinessSaved,"loaf_discard_owner","rejected");
  OrdinaryLoafDiscardState? view=null;
  try
  {
   if(_ordinaryLoafDiscard is not null&&LoafDiscardOwner(peer,out uint id)&&StorageCallerFor(peer)is{} oldCaller&&_adventureMovement?.State(id,peer.Id)is{} movement)
   {
    var caller=new LoafDiscardCaller(id,oldCaller.Generation,oldCaller.Account,peer.Id);
    string Authority(bool full)=>LoafDiscardAuthority(peer,id,movement,full);
    long before=_store.State.AdventurePlayers[id].Revision;
    if(packet.Opcode==OrdinaryLoafDiscardOp.Read)result=_ordinaryLoafDiscard.Read(caller,movement,Authority,read!);
    else if(packet.Opcode==OrdinaryLoafDiscardOp.Check)result=_ordinaryLoafDiscard.Check(caller,movement,Authority,check!);
    else if(packet.Opcode==OrdinaryLoafDiscardOp.Discard)result=_ordinaryLoafDiscard.Discard(caller,movement,Authority,discard!);
    else throw new InvalidDataException("loaf_discard_opcode");
    if(_ordinaryLoafDiscard.Faulted)_ordinaryCombatFaulted=true;
    if(result.Accepted&&result.Outcome=="committed"&&!result.WasReplay&&packet.Opcode==OrdinaryLoafDiscardOp.Discard)
    {
     var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
     if(!LoafDiscardOwner(peer,out uint currentId)||currentId!=id||!_adventureMovement.ObserveStoppedRevision(id,peer.Id,a.Generation,before,p.Revision,p.Position))
     {
      // Already durable: freeze authority, preserve the receipt, and never return a retryable rejection.
      _adventureMovement.Unbind(id,peer.Id);_ordinaryLoafDiscard.Retire(peer.Id,id);_ordinaryCombatFaulted=true;
     }
    }
    if(ObserveUnpublishedRecovery()){SendRecoveryResult(peer,packet.Opcode,requestId);return;}
    if(_adventureMovement.State(id,peer.Id)is{} current)
    {movement=current;view=_ordinaryLoafDiscard.View(caller,movement,Authority);}
   }
  }
  catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException or OverflowException or System.Text.Json.JsonException)
  {
   // An unvalidated root or a failed commit cannot prove absence or ordinary rejection.
   _ordinaryCombatFaulted=true;ObserveUnpublishedRecovery();SendRecoveryResult(peer,packet.Opcode,requestId);return;
  }
  catch
  {
   if(_ordinaryLoafDiscard?.Faulted==true){_ordinaryCombatFaulted=true;ObserveUnpublishedRecovery();SendRecoveryResult(peer,packet.Opcode,requestId);return;}
   throw;
  }
  if(ObserveUnpublishedRecovery()){SendRecoveryResult(peer,packet.Opcode,requestId);return;}
  var reply=new OrdinaryLoafDiscardReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=result.Accepted,Saved=result.Saved&&AllBusinessSaved,WasReplay=result.WasReplay,Outcome=result.Outcome,Code=result.Code,State=view,Acknowledgement=result.Ack};
  // The family width bound is checked before any commit; assert the actual current reply too.
  if(WireJson.Encode(reply).Length>Math.Min(OrdinaryLoafDiscardContract.ReplyBytes,FrameCodec.MaxPayload))
  {_ordinaryCombatFaulted=true;ObserveUnpublishedRecovery();SendRecoveryResult(peer,packet.Opcode,requestId);return;}
  // Read synchronizes the actor before its typed cut; never issues a mutation.
  if(result.Accepted&&result.Outcome=="read")State(peer,"");
  Send(peer,OrdinaryLoafDiscardOp.Reply,reply);
  if(result.Accepted&&result.Outcome=="committed")PublishCraftMutation(peer);
 }
}
