using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private sealed record EarlyGasAdmission(uint Character,int Generation,string Token,OrdinaryEarlyGasCommand Command,long Started);
    private readonly Dictionary<long,EarlyGasAdmission> _earlyGasAdmissions=[];
    private void RetireOrdinaryEarlyGas(long peer,uint? character=null)
    {if(_earlyGasAdmissions.TryGetValue(peer,out var a)&&(!character.HasValue||a.Character==character))_earlyGasAdmissions.Remove(peer);}
    private static bool EarlyGasCommandShape(OrdinaryEarlyGasCommand? q)=>q is not null&&q.Generation>0&&
        q.MovementSession is{Length:32}&&q.MovementSession.All(char.IsAsciiHexDigit)&&q.ExpectedActorRevision>0&&
        q.ExpectedPlayerRevision>0&&q.PositionRevision==q.ExpectedPlayerRevision&&q.ExpectedCombatRevision>0&&
        q.CastSequenceCut is >0 and <32&&q.TargetId>0&&q.TargetGeneration>0&&q.TargetRevision>0;
    private bool EarlyGasAdmitted(Peer peer,uint id,string token,OrdinaryEarlyGasCommand q)=>
        _earlyGasAdmissions.TryGetValue(peer.Id,out var a)&&a.Character==id&&a.Generation==q.Generation&&a.Token==token&&
        a.Command==q&&_time.GetElapsedTime(a.Started,_time.GetTimestamp()).TotalSeconds is >=0 and <60;
    private string OrdinaryEarlyGasCode(Peer peer,uint id)
    {
        if(peer.MobileBootstrap||_ordinaryCombatFaulted||_store.SecondLessonUnpublished)return "early_gas_owner_unavailable";
        string code=OrdinaryCombatAdmission(peer,false);if(code.Length!=0)return code;
        if(!OrdinaryCombatOwner(peer,out uint actual)||actual!=id)return "ordinary_combat_owner_required";
        if(_adventureMovement?.ReadRoute(id,peer.Id) is not{AuthorityMatches:true,RemainingWaypoints.Count:0})return "early_gas_movement_authority_stale";
        return OrdinaryEarlyGasRecoveryStage.Code(_store.State,id,Now);
    }
    private (bool Accepted,bool Replay,string Code) CommitOrdinaryEarlyGas(Peer peer,OrdinaryEarlyGasRecoverRequest request)
    {
        if(peer.MobileBootstrap||!OrdinaryCombatOwner(peer,out uint id)||!_store.State.ActiveSkills.TryGetValue(id,out var owner))return(false,false,"ordinary_combat_owner_required");
        if(request.Version!=1||!OrdinaryGrowthPolicy.RequestValid(request.RequestId))return(false,false,"gas_request_invalid");
        var command=request.Command;
        if(!EarlyGasCommandShape(command))return(false,false,"early_gas_command_invalid");
        string hash=OrdinaryEarlyGasRecoveryPolicy.Hash(command);
        BusinessStore.Validate(_store.State);
        var prior=owner.EarlyGasRecovery;
        if(prior is not null)return prior.RequestId==request.RequestId&&prior.RequestSha256==hash?(true,true,AllBusinessSaved?"":"active_save_pending"):(false,false,"gas_request_conflict");
        if(!EarlyGasAdmitted(peer,id,request.AdmissionToken,command))return(false,false,"early_gas_admission_stale");
        if(_activeSkills?.Checkpoint()!=true)return(false,false,"active_save_pending");
        string code=OrdinaryEarlyGasCode(peer,id);if(code.Length!=0)return(false,false,code);
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];var movement=_adventureMovement!.State(id,peer.Id)!;
        bool Cuts()=>command.Generation==a.Generation&&command.ExpectedActorRevision==a.Revision&&command.ExpectedPlayerRevision==p.Revision&&
            command.ExpectedCombatRevision==owner.Revision&&command.TargetId==owner.Target.Id&&command.TargetGeneration==owner.Target.Generation&&
            command.TargetRevision==owner.Target.Revision&&command.CastSequenceCut==owner.LastCastSequence&&command.PositionRevision==movement.PositionRevision&&
            command.PositionRevision==p.Revision&&command.MovementSession==movement.Session;
        if(!Cuts())return(false,false,"gas_revision_stale");
        int published=0;bool handoff=false;
        try
        {
            BusinessStore.Validate(_store.State);
            var next=SecondCombatLessonPolicy.Copy(_store.State);var receipt=OrdinaryEarlyGasRecoveryStage.PrepareReceipt(next,id,request.RequestId,command,Now);
            var staged=next.ActiveSkills[id];staged.EarlyGasRecovery=receipt;
            next.AdventurePlayers[id].CombatResources!.Gas=receipt.GasAfter;
            staged.Revision++;next.AdventurePlayers[id].Revision++;next.Gameplay.Actors[id].Revision++;next.ActiveSkillWorld!.Revision++;
            BusinessStore.Validate(next);
            if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(_store.State))||
                !OnlineSnapshotCapacity.CanAdmitActor(next,0)||!OnlineSnapshotCapacity.CanAdmitActiveSkill(next,2*ActiveSkillService.SnapshotReserveBytes))return(false,false,"gas_snapshot_capacity");
            code=OrdinaryEarlyGasCode(peer,id);if(code.Length!=0||!Cuts())return(false,false,code.Length>0?code:"gas_revision_stale");
            var ns=next.ActiveSkills[id];var np=next.AdventurePlayers[id];var na=next.Gameplay.Actors[id];
            handoff=true;
            _store.CommitSecondCombatLesson(next,()=>
            {
                if(++published!=1){_ordinaryCombatFaulted=true;return;}
                owner.EarlyGasRecovery=ns.EarlyGasRecovery;owner.Revision=ns.Revision;p.CombatResources!.Gas=np.CombatResources!.Gas;
                p.Revision=np.Revision;a.Revision=na.Revision;_store.State.ActiveSkillWorld!.Revision=next.ActiveSkillWorld!.Revision;
            },()=>
            {
                if(!OrdinaryCombatOwner(peer,out uint live)||live!=id||!ReferenceEquals(_store.State.AdventurePlayers[id],p)||
                    !ReferenceEquals(_store.State.Gameplay.Actors[id],a)||!ReferenceEquals(_store.State.ActiveSkills[id],owner)||!Cuts()||!EarlyGasAdmitted(peer,id,request.AdmissionToken,command)||
                    _adventureMovement.State(id,peer.Id) is not{} current||current.Moving||!current.Saved||current.Session!=command.MovementSession||
                    current.PositionRevision!=command.PositionRevision||OrdinaryEarlyGasCode(peer,id)!="")throw new InvalidOperationException("gas_context_changed");
            });
            if(published!=1||_ordinaryCombatFaulted){_ordinaryCombatFaulted=true;return(false,false,"ordinary_combat_commit_contract_failed");}
            if(!_adventureMovement.ObserveStoppedRevision(id,peer.Id,a.Generation,command.ExpectedPlayerRevision,p.Revision,p.Position))
            {
                // Preserve the already committed receipt; never roll it back or retry it.
                _adventureMovement.Unbind(id,peer.Id);_ordinaryCombatFaulted=true;
                ObserveUnpublishedRecovery();
                return(true,false,""); // Handler emits only the sticky cold-recovery result.
            }
            _combatLessonContacts.Remove(peer.Id);RetireOrdinaryEarlyGas(peer.Id,id);return(true,false,"");
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException)
        {if(published!=0||_store.SecondLessonUnpublished)_ordinaryCombatFaulted=true;return(false,false,_ordinaryCombatFaulted?"ordinary_combat_commit_contract_failed":"ordinary_combat_save_failed");}
        catch{if(handoff)_ordinaryCombatFaulted=true;throw;}
    }
}
