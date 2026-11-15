using Jianxia2.BusinessHost.OrdinaryRetaliation;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
 private static bool OrdinaryRetaliationOpcode(ushort op)=>op is OrdinaryRetaliationOp.Read or OrdinaryRetaliationOp.Start or OrdinaryRetaliationOp.Pause or OrdinaryRetaliationOp.Resume or OrdinaryRetaliationOp.Close or OrdinaryRetaliationOp.Check;
 private RetaliationCaller? RetaliationCallerFor(Peer peer)
  =>OrdinaryCombatOwner(peer,out uint id)?new(id,_store.State.AdventurePlayers[id].CharacterGeneration,peer.Account!,peer.Id):null;
 private long RetaliationMonotonicMs=>checked((long)(_time.GetTimestamp()*1000.0/_time.TimestampFrequency));
 private void HandleOrdinaryRetaliation(Peer peer,Packet packet,string requestId)
 {
  var c=RetaliationCallerFor(peer);
  if(_ordinaryRetaliation is null||c is null){Result(peer,packet.Opcode,requestId,false,"retaliation_owner_required");return;}
  if(packet.Payload.Length>OrdinaryRetaliationContract.RequestBytes)throw new InvalidDataException("retaliation_request_size");
  long before=_store.State.AdventurePlayers[c.CharacterId].Revision;string sessionId="",token="",original="",outcome="rejected";long sequence=0;PracticeTargetRef? target=null;
  OrdinaryRetaliationAcknowledgement? ack=null;RetaliationResult result;
  var m=_adventureMovement?.State(c.CharacterId,peer.Id);
  bool Scope(int generation,string movementSession)=>generation==c.Generation&&m is not null&&m.Session==movementSession;
  if(packet.Opcode==OrdinaryRetaliationOp.Read)
  {
   var q=Read<OrdinaryRetaliationReadRequest>(packet);sessionId=q.SessionId;target=q.Target;
   if(!Scope(q.Generation,q.MovementSession)){Result(peer,packet.Opcode,requestId,false,"retaliation_scope_stale");return;}
   token=_ordinaryRetaliation.ReadAdmission(c);outcome="read";result=new(true,AllBusinessSaved,"",sessionId);
  }
  else if(packet.Opcode is OrdinaryRetaliationOp.Pause or OrdinaryRetaliationOp.Resume)
  {
   var q=Read<OrdinaryRetaliationControlRequest>(packet);sessionId=q.SessionId;sequence=q.ControlSequence;
   if(q.Generation!=c.Generation||(packet.Opcode==OrdinaryRetaliationOp.Resume&&(!Scope(q.Generation,q.MovementSession)||m!.PositionRevision!=q.PositionRevision)))
   {Result(peer,packet.Opcode,requestId,false,"retaliation_scope_stale");return;}
   result=packet.Opcode==OrdinaryRetaliationOp.Pause?_ordinaryRetaliation.Pause(c,sessionId,sequence):
    _ordinaryRetaliation.Resume(c,sessionId,sequence,q.PlayerBefore,q.ActorBefore,q.MovementSession,RetaliationMonotonicMs);
   outcome=result.Accepted?"control":"rejected";
  }
  else
  {
   OrdinaryRetaliationCommand q;ushort operation;string nonce;
   bool check=packet.Opcode==OrdinaryRetaliationOp.Check;
   if(check){var request=Read<OrdinaryRetaliationCheckRequest>(packet);q=request.Command;operation=request.OriginalOp;nonce=request.OriginalRequestId;token=request.AdmissionToken;original=nonce;}
   else{var request=Read<OrdinaryRetaliationMutationRequest>(packet);q=request.Command;operation=packet.Opcode;nonce=requestId;token=request.AdmissionToken;}
   if(q is null||q.Generation!=c.Generation||operation is not(OrdinaryRetaliationOp.Start or OrdinaryRetaliationOp.Close)||
    !check&&(!Scope(q.Generation,q.MovementSession)||m!.PositionRevision!=q.PositionRevision))
   {Result(peer,packet.Opcode,requestId,false,"retaliation_scope_stale");return;}
   sessionId=q.SessionId;target=q.Target;
   if(operation==OrdinaryRetaliationOp.Start)
   {
    if(q.Target is null||q.SessionId.Length!=0){Result(peer,packet.Opcode,requestId,false,"retaliation_start_shape");return;}
    var request=new RetaliationStart(nonce,q.PlayerBefore,q.ActorBefore,q.Target,token);
    result=check?_ordinaryRetaliation.CheckStart(c,request):_ordinaryRetaliation.Start(c,request);
   }
   else
   {
    if(q.Target is not null){Result(peer,packet.Opcode,requestId,false,"retaliation_close_shape");return;}
    var request=new RetaliationEnd(nonce,q.SessionId,q.PlayerBefore,q.ActorBefore,token);
    result=check?_ordinaryRetaliation.CheckClose(c,request):_ordinaryRetaliation.Close(c,request);
   }
   if(result.Accepted||result.Code=="retaliation_not_committed")
    ack=new(){OriginalRequestId=nonce,OriginalOp=operation,AdmissionToken=token,Command=q,SessionId=result.SessionId};
   outcome=result.Accepted?"committed":result.Code=="retaliation_not_committed"?"not_committed":result.Saved?"rejected":"unknown";
   sessionId=result.SessionId.Length>0?result.SessionId:sessionId;
   if(!check&&result.Accepted&&!result.Replayed&&!PublishRetaliationMutation(peer,c,before))return;
  }
  if(ObserveUnpublishedRecovery())return;
  var view=_ordinaryRetaliation.View(c,sessionId,target,token);
  bool stopped=packet.Opcode==OrdinaryRetaliationOp.Pause&&result.Accepted&&view is not null&&view.SessionId==sessionId&&view.ActiveSessionId!=sessionId;
  Send(peer,OrdinaryRetaliationOp.Reply,new OrdinaryRetaliationReply{RequestId=requestId,RequestOp=packet.Opcode,Accepted=result.Accepted,Saved=result.Saved&&AllBusinessSaved,
   WasReplay=result.Replayed,Outcome=outcome,OriginalRequestId=original,ControlSequence=sequence,RequestedSessionId=sessionId,RequestedSessionStopped=stopped,
   Code=result.Code,State=view,Acknowledgement=ack});
  // Walking advances actor cuts without BusinessOp.State; Read must refresh that cache.
  if(packet.Opcode==OrdinaryRetaliationOp.Read&&result.Accepted)State(peer,"");
 }
}
