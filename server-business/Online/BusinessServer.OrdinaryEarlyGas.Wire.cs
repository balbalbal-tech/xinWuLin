using System.Security.Cryptography;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private bool EarlyGasReadOwner(Peer peer,out uint id)
    {
        id=0;
        return !peer.MobileBootstrap&&OrdinaryCombatOwner(peer,out id)&&
            Jianxia2.BusinessHost.OrdinaryCombat.Ordinary35UpgradePolicy.OwnerDomain(_store.State,id)&&
            _store.State.ActiveSkills.TryGetValue(id,out var s)&&s.OrdinaryTraining is not null&&
            _store.State.AdventurePlayers[id].Position.Map is 100 or 204&&
            !peer.TravelTerminal&&_adventureMovement?.State(id,peer.Id) is{} movement&&
            _travelSelections.TryGetValue(peer.Id,out var selection)&&selection.Generation==s.Generation&&
            selection.Session==movement.Session&&(!selection.Enabled||selection.Ready);
    }
    private OrdinaryEarlyGasCommand EarlyGasCurrentCommand(Peer peer,uint id)
    {
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];var s=_store.State.ActiveSkills[id];
        var m=_adventureMovement!.State(id,peer.Id)!;
        return new(){Generation=a.Generation,MovementSession=m.Session,PositionRevision=p.Revision,ExpectedActorRevision=a.Revision,
            ExpectedPlayerRevision=p.Revision,ExpectedCombatRevision=s.Revision,CastSequenceCut=s.LastCastSequence,
            TargetId=s.Target.Id,TargetGeneration=s.Target.Generation,TargetRevision=s.Target.Revision};
    }
    private OrdinaryEarlyGasState? EarlyGasView(Peer peer)
    {
        if(!EarlyGasReadOwner(peer,out uint id))return null;
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];var s=_store.State.ActiveSkills[id];
        var m=_adventureMovement!.State(id,peer.Id)!;string code=OrdinaryEarlyGasCode(peer,id);
        var q=EarlyGasCurrentCommand(peer,id);var admission=_earlyGasAdmissions.GetValueOrDefault(peer.Id);
        bool ready=code.Length==0&&admission is not null&&EarlyGasAdmitted(peer,id,admission.Token,q);
        return new(){Version=1,PolicyId=OrdinaryEarlyGasContract.Policy,CharacterId=id,Generation=a.Generation,
            MovementSession=m.Session,GsMap=p.Position.Map,PlayerRevision=p.Revision,ActorRevision=a.Revision,CombatRevision=s.Revision,
            PositionRevision=m.PositionRevision,Saved=AllBusinessSaved&&m.Saved,Gas=p.CombatResources!.Gas,MaxGas=10,
            Used=s.EarlyGasRecovery is not null,CanRecover=ready,Code=code,AdmissionToken=ready?admission!.Token:"",Command=ready?q:null};
    }
    private void HandleOrdinaryEarlyGas(Peer peer,Packet packet,string requestId)
    {
        if(packet.Payload.Length>OrdinaryEarlyGasContract.RequestBytes)throw new InvalidDataException("early_gas_request_size");
        if(ObserveUnpublishedRecovery()){SendRecoveryResult(peer,packet.Opcode,requestId);return;}
        bool accepted=false,replay=false;string outcome="rejected",code="early_gas_owner_required";
        OrdinaryEarlyGasAcknowledgement? acknowledgement=null;
        if(EarlyGasReadOwner(peer,out uint id))
        {
            if(!AllBusinessSaved)code="active_save_pending";
            else
            {
                // No absence result can be emitted from an unvalidated or unpublished root.
                BusinessStore.Validate(_store.State);
                if(packet.Opcode==OrdinaryEarlyGasOp.Read)
                {
                    var q=Read<OrdinaryEarlyGasReadRequest>(packet);var m=_adventureMovement!.State(id,peer.Id)!;
                    if(q.Version!=1||q.Generation!=_store.State.Gameplay.Actors[id].Generation||q.MovementSession!=m.Session)code="early_gas_read_stale";
                    else
                    {
                        RetireOrdinaryEarlyGas(peer.Id,id);code=OrdinaryEarlyGasCode(peer,id);
                        if(code.Length==0)_earlyGasAdmissions[peer.Id]=new(id,q.Generation,
                            Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant(),EarlyGasCurrentCommand(peer,id),_time.GetTimestamp());
                        accepted=true;outcome="read";
                    }
                }
                else if(packet.Opcode==OrdinaryEarlyGasOp.Recover)
                {
                    var q=Read<OrdinaryEarlyGasRecoverRequest>(packet);var result=CommitOrdinaryEarlyGas(peer,q);
                    accepted=result.Accepted;replay=result.Replay;code=result.Code;
                    if(accepted){outcome="committed";acknowledgement=EarlyGasAck(q.RequestId,q.AdmissionToken,q.Command);}
                }
                else if(packet.Opcode==OrdinaryEarlyGasOp.Check)
                {
                    var q=Read<OrdinaryEarlyGasCheckRequest>(packet);var s=_store.State.ActiveSkills[id];
                    if(q.Version!=1||!OrdinaryGrowthPolicy.RequestValid(q.OriginalRequestId)||!EarlyGasCommandShape(q.Command)||q.Command.Generation!=s.Generation)
                        code="early_gas_check_invalid";
                    else
                    {
                        var prior=s.EarlyGasRecovery;
                        if(prior is not null&&prior.RequestId==q.OriginalRequestId&&prior.RequestSha256!=OrdinaryEarlyGasRecoveryPolicy.Hash(q.Command))code="early_gas_request_conflict";
                        else
                        {
                            // Same Host gate as Recover: revoke every admission for this exact owner before proving absence.
                            RetireOrdinaryEarlyGas(peer.Id,id);accepted=true;replay=prior?.RequestId==q.OriginalRequestId;
                            outcome=replay?"committed":"not_committed";code="";acknowledgement=EarlyGasAck(q.OriginalRequestId,q.AdmissionToken,q.Command);
                        }
                    }
                }
            }
        }
        if(ObserveUnpublishedRecovery()){SendRecoveryResult(peer,packet.Opcode,requestId);return;}
        var view=EarlyGasView(peer);
        Send(peer,OrdinaryEarlyGasOp.Reply,new OrdinaryEarlyGasReply{RequestId=requestId,RequestOp=packet.Opcode,
            Accepted=accepted,Saved=view?.Saved??AllBusinessSaved,WasReplay=replay,Outcome=outcome,Code=code,State=view,Acknowledgement=acknowledgement});
        // A read also refreshes the actor cache: walking advances player/actor cuts
        // without publishing BusinessOp.State. This is projection only, not credit.
        if(accepted&&outcome=="read")State(peer,"");
        // Reconciliation republishes authority, never repeats the durable credit.
        if(accepted&&outcome=="committed")
        {State(peer,"");Send(peer,ActiveSkillOp.Changed,ActiveSkillView(peer,id));PublishAdventureWorlds();}
    }
    private static OrdinaryEarlyGasAcknowledgement EarlyGasAck(string id,string token,OrdinaryEarlyGasCommand command)=>
        new(){OriginalRequestId=id,OriginalOp=OrdinaryEarlyGasOp.Recover,AdmissionToken=token,Command=command};
}
