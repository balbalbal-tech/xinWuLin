using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private (bool Accepted,bool Replay,string Code) LearnSecondCombatLesson(Peer peer,OrdinaryCombatLearnRequest r)
    {
        if(!OrdinaryCombatOwner(peer,out uint id))return(false,false,"ordinary_combat_owner_required");
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
        if(!_store.State.ActiveSkills.TryGetValue(id,out var owner)||owner.OrdinaryTraining is null||!SecondCombatLessonPolicy.OwnershipValid(owner))
            return(false,false,"ordinary_combat_first_lesson_required");
        string hash=AdventureInitialPolicy.Digest(JsonSerializer.Serialize(r with{RequestId=""},BusinessStore.Json));
        if(owner.SecondLesson is{} old)
            return old.Receipt.RequestId==r.RequestId?old.Receipt.RequestSha256==hash?(true,true,"ordinary_combat_learn_replayed"):(false,false,"ordinary_combat_request_conflict"):(false,false,"ordinary_combat_already_learned");
        if(owner.OrdinaryTraining.RequestId==r.RequestId)return(false,false,"ordinary_combat_request_conflict");
        string code=OrdinaryCombatAdmission(peer,true);if(code.Length>0)return(false,false,code);
        if(r.Generation!=a.Generation||r.ExpectedActorRevision!=a.Revision||r.ExpectedPlayerRevision!=p.Revision)return(false,false,"ordinary_combat_revision_stale");
        var contact=_combatLessonContacts.GetValueOrDefault(peer.Id);var movement=_adventureMovement!.State(id,peer.Id)!;
        if(contact is null||contact.SkillId!=36||contact.CharacterId!=id||contact.Generation!=a.Generation||contact.Owner!=peer.Id||contact.Expires<=Now||
            _time.GetElapsedTime(contact.Started,_time.GetTimestamp()).TotalSeconds is <0 or >=60||contact.Token!=r.LearningToken||contact.MovementSession!=r.MovementSession||
            r.MovementSession!=movement.Session||contact.PositionRevision!=r.PositionRevision||r.PositionRevision!=movement.PositionRevision||
            contact.ActorRevision!=a.Revision||contact.PlayerRevision!=p.Revision)return(false,false,"ordinary_combat_contact_expired");
        if(!OrdinaryCombatTrainingPolicy.IsResourceShapeValid(p.CombatResources)||owner.Whole is null)return(false,false,"ordinary_combat_resource_owner_conflict");
        if(Now<SecondCombatLessonPolicy.LatestRecordedTime(p,owner))return(false,false,"ordinary_combat_clock_regressed");
        if(p.Revision>=AdventureInitialPolicy.MaximumRevision-8||a.Revision>=AdventureInitialPolicy.MaximumRevision-8||owner.Revision>=AdventureInitialPolicy.MaximumRevision-8||
            _store.State.ActiveSkillWorld!.Revision>=1_000_000_000-8)return(false,false,"ordinary_combat_revision_capacity");
        int published=0;bool handedOff=false;
        try
        {
            BusinessStore.Validate(_store.State);
            var next=SecondCombatLessonPolicy.Copy(_store.State);var np=next.AdventurePlayers[id];var na=next.Gameplay.Actors[id];var ns=next.ActiveSkills[id];
            var receipt=new StoredOrdinaryCombatLesson{PolicyId=SecondCombatLessonPolicy.Id,CombatNamespace=SecondCombatLessonPolicy.Namespace,
                CharacterId=id,Generation=a.Generation,CreationSha256=p.PolicySha256,RequestId=r.RequestId,RequestSha256=hash,Intent=r with{RequestId=""},
                ExpectedActorRevision=a.Revision,ExpectedPlayerRevision=p.Revision,LearnedUnixMs=Now,Training273CompletionRevision=p.StarterTraining!.Completion!.PlayerRevision,
                LearnedPosition=p.Position,SectAtLearning=p.Sect,RouteAtLearning=p.Route,HpAtLearning=p.Hp,ExperienceAtLearning=p.Experience,PotentialAtLearning=a.Potential!.Value,CashAtLearning=a.Economy!.Cash!.Value};
            ns.SecondLesson=SecondCombatLessonPolicy.Capture(np,na,ns,receipt);ns.Learned.Add(36,new(36,1,1));
            ns.Revision++;np.Revision++;na.Revision++;next.ActiveSkillWorld!.Revision++;
            // No resource creation/refill, seed draw, target reset or sequence reset.
            BusinessStore.Validate(next);
            if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(_store.State))||
                !OnlineSnapshotCapacity.CanAdmitActiveSkill(next,2*ActiveSkillService.SnapshotReserveBytes))return(false,false,"ordinary_combat_snapshot_capacity");
            code=OrdinaryCombatAdmission(peer,true);if(code.Length>0)return(false,false,code);
            handedOff=true;_store.CommitSecondCombatLesson(next,()=>
            {
                if(++published!=1){_ordinaryCombatFaulted=true;return;}
                owner.SecondLesson=ns.SecondLesson;owner.Learned=ns.Learned;owner.Revision=ns.Revision;
                p.Revision=np.Revision;a.Revision=na.Revision;_store.State.ActiveSkillWorld!.Revision=next.ActiveSkillWorld.Revision;
            },()=>
            {
                var currentMovement=_adventureMovement.State(id,peer.Id);
                if(!OrdinaryCombatOwner(peer,out uint currentId)||currentId!=id||!ReferenceEquals(_store.State.AdventurePlayers[id],p)||
                    !ReferenceEquals(_store.State.Gameplay.Actors[id],a)||!ReferenceEquals(_store.State.ActiveSkills[id],owner)||
                    !ReferenceEquals(_combatLessonContacts.GetValueOrDefault(peer.Id),contact)||currentMovement?.Session!=r.MovementSession||
                    currentMovement.PositionRevision!=r.PositionRevision||currentMovement.Moving||p.Revision!=r.ExpectedPlayerRevision||a.Revision!=r.ExpectedActorRevision||
                    contact.Expires<=Now||_time.GetElapsedTime(contact.Started,_time.GetTimestamp()).TotalSeconds is <0 or >=60)
                    throw new InvalidOperationException("second_lesson_context_changed");
            });
            if(published!=1||_ordinaryCombatFaulted){_ordinaryCombatFaulted=true;return(false,false,"ordinary_combat_commit_contract_failed");}
            _adventureMovement.ObserveStoppedRevision(id,peer.Id,a.Generation,r.ExpectedPlayerRevision,p.Revision,p.Position);
            _combatLessonContacts.Remove(peer.Id);return(true,false,"");
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException)
        {if(published!=0||_store.SecondLessonUnpublished)_ordinaryCombatFaulted=true;return(false,false,_ordinaryCombatFaulted?"ordinary_combat_commit_contract_failed":"ordinary_combat_save_failed");}
        catch{if(handedOff)_ordinaryCombatFaulted=true;throw;}
    }
}
