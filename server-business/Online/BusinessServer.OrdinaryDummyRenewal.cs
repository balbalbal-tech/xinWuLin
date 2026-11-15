using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private string OrdinaryDummyRenewalCode(Peer peer,uint id)
    {
        if(peer.MobileBootstrap||_ordinaryCombatFaulted||_store.SecondLessonUnpublished)return "dummy_owner_unavailable";
        string code=OrdinaryCombatAdmission(peer,false);if(code.Length!=0)return code;
        if(!OrdinaryCombatOwner(peer,out uint actual)||actual!=id)return "ordinary_combat_owner_required";
        return OrdinaryDummyRenewalStage.Code(_store.State,id,Now);
    }
    private void HandleOrdinaryDummyRenewal(Peer peer,Packet packet,string requestId)
    {
        var request=Read<OrdinaryDummyRenewalRequest>(packet);
        var result=CommitOrdinaryDummyRenewal(peer,request);
        Send(peer,OrdinaryDummyRenewalOp.Reply,new OrdinaryCombatReply{RequestId=requestId,RequestOpcode=packet.Opcode,
            Accepted=result.Accepted,Saved=AllBusinessSaved,WasReplay=result.Replay,Code=result.Code,
            State=peer.MobileBootstrap?null:OrdinaryCombatView(peer)});
        if(result.Accepted&&!result.Replay){State(peer,"");PublishAdventureWorlds();}
    }
    private (bool Accepted,bool Replay,string Code) CommitOrdinaryDummyRenewal(Peer peer,OrdinaryDummyRenewalRequest request)
    {
        if(peer.MobileBootstrap||!OrdinaryCombatOwner(peer,out uint id)||!_store.State.ActiveSkills.TryGetValue(id,out var owner))return(false,false,"ordinary_combat_owner_required");
        if(request.Version!=1||!OrdinaryGrowthPolicy.RequestValid(request.RequestId))return(false,false,"dummy_request_invalid");
        string hash=OrdinaryDummyRenewalPolicy.Hash(request with{RequestId=""});
        var prior=OrdinaryDummyRenewalPolicy.Receipts(owner).SingleOrDefault(r=>r.RequestId==request.RequestId);
        if(prior is not null)return prior.RequestSha256==hash?(true,true,AllBusinessSaved?"":"active_save_pending"):(false,false,"dummy_request_conflict");
        if(_activeSkills?.Checkpoint()!=true)return(false,false,"active_save_pending");
        string code=OrdinaryDummyRenewalCode(peer,id);if(code.Length!=0)return(false,false,code);
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];var movement=_adventureMovement!.State(id,peer.Id)!;
        bool Cuts()=>request.Generation==a.Generation&&request.ExpectedActorRevision==a.Revision&&request.ExpectedPlayerRevision==p.Revision&&
            request.ExpectedCombatRevision==owner.Revision&&request.TargetId==owner.Target.Id&&request.TargetGeneration==owner.Target.Generation&&
            request.TargetRevision==owner.Target.Revision&&request.CastSequenceCut==owner.LastCastSequence&&request.PositionRevision==movement.PositionRevision&&
            request.PositionRevision==p.Revision&&request.MovementSession==movement.Session;
        if(!Cuts())return(false,false,"dummy_revision_stale");
        int published=0;bool handoff=false;
        try
        {
            BusinessStore.Validate(_store.State);
            var next=SecondCombatLessonPolicy.Copy(_store.State);OrdinaryDummyRenewalStage.Apply(next,id,request,Now);
            BusinessStore.Validate(next);
            if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(_store.State))||
                !OnlineSnapshotCapacity.CanAdmitActor(next,0)||!OnlineSnapshotCapacity.CanAdmitActiveSkill(next,2*ActiveSkillService.SnapshotReserveBytes))return(false,false,"dummy_snapshot_capacity");
            code=OrdinaryDummyRenewalCode(peer,id);if(code.Length!=0||!Cuts())return(false,false,code.Length>0?code:"dummy_revision_stale");
            var ns=next.ActiveSkills[id];var np=next.AdventurePlayers[id];var na=next.Gameplay.Actors[id];
            handoff=true;
            _store.CommitSecondCombatLesson(next,()=>
            {
                if(++published!=1){_ordinaryCombatFaulted=true;return;}
                owner.DummyRenewals=ns.DummyRenewals;owner.Target=ns.Target;owner.Revision=ns.Revision;
                p.Revision=np.Revision;a.Revision=na.Revision;_store.State.ActiveSkillWorld!.Revision=next.ActiveSkillWorld!.Revision;
            },()=>
            {
                if(!OrdinaryCombatOwner(peer,out uint live)||live!=id||!ReferenceEquals(_store.State.AdventurePlayers[id],p)||
                    !ReferenceEquals(_store.State.Gameplay.Actors[id],a)||!ReferenceEquals(_store.State.ActiveSkills[id],owner)||!Cuts()||
                    _adventureMovement.State(id,peer.Id) is not{} current||current.Moving||!current.Saved||current.Session!=request.MovementSession||
                    current.PositionRevision!=request.PositionRevision||OrdinaryDummyRenewalCode(peer,id)!="")throw new InvalidOperationException("dummy_context_changed");
            });
            if(published!=1||_ordinaryCombatFaulted){_ordinaryCombatFaulted=true;return(false,false,"ordinary_combat_commit_contract_failed");}
            _adventureMovement.ObserveStoppedRevision(id,peer.Id,a.Generation,request.ExpectedPlayerRevision,p.Revision,p.Position);
            _combatLessonContacts.Remove(peer.Id);return(true,false,"");
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException)
        {if(published!=0||_store.SecondLessonUnpublished)_ordinaryCombatFaulted=true;return(false,false,_ordinaryCombatFaulted?"ordinary_combat_commit_contract_failed":"ordinary_combat_save_failed");}
        catch{if(handoff)_ordinaryCombatFaulted=true;throw;}
    }
}
