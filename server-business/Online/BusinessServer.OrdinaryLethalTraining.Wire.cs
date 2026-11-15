using Jianxia2.BusinessHost.OrdinaryLethalTraining;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
 private static bool OrdinaryLethalTrainingOpcode(ushort op)=>op is OrdinaryLethalTrainingOp.Read or OrdinaryLethalTrainingOp.Begin or OrdinaryLethalTrainingOp.Pause or OrdinaryLethalTrainingOp.Resume or OrdinaryLethalTrainingOp.End or OrdinaryLethalTrainingOp.Revive or OrdinaryLethalTrainingOp.Check;
 private void HandleOrdinaryLethalTraining(Peer peer,Packet packet,string requestId)
 {
  var c=LethalCallerFor(peer);
  if(_ordinaryLethalTraining is null||c is null){Result(peer,packet.Opcode,requestId,false,"lethal_owner_required");return;}
  if(packet.Payload.Length>OrdinaryLethalTrainingContract.RequestBytes)throw new InvalidDataException("lethal_request_size");
  var p=_store.State.AdventurePlayers[c.CharacterId];long before=p.Revision;int beforeHp=p.Hp;string encounter="",token="",original="";long sequence=0;
  PracticeTargetRef? target=null;OrdinaryLethalTrainingAcknowledgement? ack=null;LethalResult result;
  var m=_adventureMovement?.State(c.CharacterId,peer.Id);
  bool Scope(int generation,string session)=>generation==c.Generation&&m is not null&&m.Session==session;
  if(packet.Opcode==OrdinaryLethalTrainingOp.Read)
  {
   var q=Read<OrdinaryLethalTrainingReadRequest>(packet);encounter=q.EncounterId;target=q.Target;
   if(!Scope(q.Generation,q.MovementSession)||encounter!=""&&p.LethalTraining?.Birth.EncounterId!=encounter)
   {Result(peer,packet.Opcode,requestId,false,"lethal_scope_stale");return;}
   token=_ordinaryLethalTraining.ReadAdmission(c);result=new(true,AllBusinessSaved,"read","");
  }
  else if(packet.Opcode is OrdinaryLethalTrainingOp.Pause or OrdinaryLethalTrainingOp.Resume)
  {
   var q=Read<OrdinaryLethalTrainingControlRequest>(packet);encounter=q.EncounterId;sequence=q.ControlSequence;
   int life=p.LethalTraining?.Revive is not null?2:1;
   if(q.Generation!=c.Generation||q.LifeSequence!=life||packet.Opcode==OrdinaryLethalTrainingOp.Resume&&
    (!Scope(q.Generation,q.MovementSession)||q.PositionRevision!=q.PlayerBefore||m!.PositionRevision!=q.PositionRevision))
   {Result(peer,packet.Opcode,requestId,false,"lethal_scope_stale");return;}
   result=packet.Opcode==OrdinaryLethalTrainingOp.Pause?_ordinaryLethalTraining.Pause(c,encounter,sequence):
    _ordinaryLethalTraining.Resume(c,encounter,sequence,q.PlayerBefore,q.ActorBefore,q.MovementSession,RetaliationMonotonicMs);
  }
  else
  {
   bool check=packet.Opcode==OrdinaryLethalTrainingOp.Check;OrdinaryLethalTrainingCommand q;ushort op;string nonce;
   if(check){var query=Read<OrdinaryLethalTrainingCheckRequest>(packet);q=query.Command;op=query.OriginalOp;nonce=query.OriginalRequestId;original=nonce;token=query.AdmissionToken;}
   else{var wireRequest=Read<OrdinaryLethalTrainingMutationRequest>(packet);q=wireRequest.Command;op=packet.Opcode;nonce=requestId;token=wireRequest.AdmissionToken;}
   if(q is null||q.Generation!=c.Generation||q.PositionRevision!=q.PlayerBefore||q.MovementSession is not{Length:32}||!q.MovementSession.All(char.IsAsciiHexDigit)||
    op is not(OrdinaryLethalTrainingOp.Begin or OrdinaryLethalTrainingOp.End or OrdinaryLethalTrainingOp.Revive)||
    !check&&(!Scope(q.Generation,q.MovementSession)||m!.PositionRevision!=q.PositionRevision))
   {Result(peer,packet.Opcode,requestId,false,"lethal_scope_stale");return;}
   var kind=op==OrdinaryLethalTrainingOp.Begin?LethalMutationKind.Begin:op==OrdinaryLethalTrainingOp.End?LethalMutationKind.End:LethalMutationKind.Revive;
   var request=new LethalMutation(kind,nonce,token,q.PlayerBefore,q.ActorBefore,q.EncounterId,q.LifeSequence,q.DeathId,q.Target);
   encounter=q.EncounterId;target=q.Target;result=check?_ordinaryLethalTraining.Check(c,request):_ordinaryLethalTraining.Execute(c,request);
   if(result.Outcome is "committed" or "not_committed")ack=new(){OriginalRequestId=nonce,OriginalOp=op,AdmissionToken=token,Command=q,EncounterId=result.EncounterId};
   if(result.EncounterId!="")encounter=result.EncounterId;
   if(!check&&result.Accepted&&!result.Replayed&&!PublishLethalMutation(peer,c,before,beforeHp))return;
  }
  if(ObserveUnpublishedRecovery())return;
  var view=_ordinaryLethalTraining.View(c,target,token);
  Send(peer,OrdinaryLethalTrainingOp.Reply,new OrdinaryLethalTrainingReply{RequestId=requestId,RequestOp=packet.Opcode,Accepted=result.Accepted,Saved=result.Saved&&AllBusinessSaved&&(view?.Saved??false),
   WasReplay=result.Replayed,Outcome=result.Outcome,OriginalRequestId=original,ControlSequence=sequence,RequestedEncounterId=encounter,
   RequestedEncounterStopped=packet.Opcode==OrdinaryLethalTrainingOp.Pause&&result.Accepted&&view is not null&&view.EncounterId==encounter&&view.ActiveEncounterId!=encounter,
   Code=result.Code,State=view,Acknowledgement=ack});
  // Refresh authority after Read without starting, resuming, or reviving the encounter.
  if(packet.Opcode==OrdinaryLethalTrainingOp.Read&&result.Accepted)State(peer,"");
 }
}
