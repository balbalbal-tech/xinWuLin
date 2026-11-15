using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private string Ordinary36UpgradeCode(Peer peer)
    {
        if(peer.MobileBootstrap||!OrdinaryCombatOwner(peer,out uint id)||!Ordinary36UpgradePolicy.OwnerDomain(_store.State,id))return "ordinary36_owner_required";
        string code=OrdinaryCombatAdmission(peer,true);if(code.Length>0)return code;
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
        if(!_store.State.ActiveSkills.TryGetValue(id,out var s)||s.SecondLesson is null||!SecondCombatLessonPolicy.OwnershipValid(s))return "ordinary36_two_lessons_required";
        if(p.Ordinary36Upgrade is not null||s.Ordinary36Upgrade is not null)return "ordinary36_already_upgraded";
        if(p.Ordinary35Upgrade is null||s.Ordinary35Upgrade is null||a.CashHistory is null||s.Learned.GetValueOrDefault(36)?.EffectiveLevel!=1)return "ordinary36_paid35_owner_required";
        if(!Ordinary36UpgradePolicy.NoPendingActivity(p,s))return "active_cast_pending";
        if(a.Level<18)return "ordinary36_player_level_required";
        if(p.Experience<2000)return "ordinary36_experience_required";
        if(a.Economy?.Cash is not{} cash||cash<1000)return "ordinary36_cash_required";
        return "";
    }
    private Ordinary36UpgradeView? Ordinary36UpgradeViewFor(Peer peer,uint id,CombatLessonContact? contact)
    {
        if(peer.MobileBootstrap||!_store.State.ActiveSkills.TryGetValue(id,out var owner)||owner.OrdinaryTraining is null)return null;
        bool completed=_store.State.AdventurePlayers[id].Ordinary36Upgrade is not null;
        string code=completed?"ordinary36_already_upgraded":Ordinary36UpgradeCode(peer);
        bool ready=code==""&&contact is{Upgrade36:true};
        return new(1,Ordinary36UpgradeContract.Id,completed?2:1,2,18,2000,1000,completed,ready,code,owner.Revision,
            ready?contact!.Token:"",ready?contact!.Expires:0);
    }
    private void HandleOrdinary36Upgrade(Peer peer,Packet packet,string requestId)
    {
        bool accepted=false,replay=false;string code;
        if(packet.Opcode==Ordinary36UpgradeOp.Open)
        {
            var r=Read<OrdinaryCombatOpenRequest>(packet);code=Ordinary36UpgradeCode(peer);
            if(r.LessonSkillId is not null)code="ordinary36_only_skill36";
            if(code==""&&OrdinaryCombatOwner(peer,out uint id))
            {
                var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];var m=_adventureMovement!.State(id,peer.Id)!;
                if(r.Generation!=a.Generation||r.MovementSession!=m.Session||r.PositionRevision!=m.PositionRevision)code="ordinary_combat_contact_fence_stale";
                else{_combatLessonContacts[peer.Id]=new(id,a.Generation,peer.Id,m.Session,m.PositionRevision,a.Revision,p.Revision,
                    Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant(),checked(Now+60000),_time.GetTimestamp(),36,false,true);accepted=true;}
            }
        }
        else (accepted,replay,code)=CommitOrdinary36Upgrade(peer,Read<Ordinary36UpgradeRequest>(packet));
        Send(peer,OrdinaryCombatOp.Reply,new OrdinaryCombatReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=accepted,Saved=AllBusinessSaved,
            WasReplay=replay,Code=code,State=peer.MobileBootstrap?null:OrdinaryCombatView(peer)});
        if(accepted&&!replay&&packet.Opcode==Ordinary36UpgradeOp.Commit)
        {InvalidateStarterSessions(peer);State(peer,"");Send(peer,ActiveSkillOp.Changed,ActiveSkillView(peer,peer.Character!.Value));PublishAdventureWorlds();}
    }
    private (bool Accepted,bool Replay,string Code) CommitOrdinary36Upgrade(Peer peer,Ordinary36UpgradeRequest request)
    {
        if(peer.MobileBootstrap||!OrdinaryCombatOwner(peer,out uint id)||!Ordinary36UpgradePolicy.OwnerDomain(_store.State,id))return(false,false,"ordinary36_owner_required");
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
        string hash=Ordinary36UpgradePolicy.Hash(request with{RequestId=""});
        if(p.Ordinary36Upgrade is{} prior)return prior.RequestId==request.RequestId?
            prior.RequestSha256==hash?(true,true,"ordinary36_replayed"):(false,false,"ordinary_combat_request_conflict"):(false,false,"ordinary36_already_upgraded");
        string code=Ordinary36UpgradeCode(peer);if(code!="")return(false,false,code);
        var owner=_store.State.ActiveSkills[id];var contact=_combatLessonContacts.GetValueOrDefault(peer.Id);var movement=_adventureMovement!.State(id,peer.Id)!;
        if(request.Version!=1||request.LessonSkillId is not null||!Jianxia2.BusinessHost.OrdinaryGrowth.OrdinaryGrowthPolicy.RequestValid(request.RequestId)||
            request.RequestId==p.Ordinary35Upgrade!.RequestId||request.RequestId==owner.OrdinaryTraining!.RequestId||request.RequestId==owner.SecondLesson!.Receipt.RequestId)return(false,false,"ordinary_combat_request_conflict");
        if(request.Generation!=a.Generation||request.ExpectedActorRevision!=a.Revision||request.ExpectedPlayerRevision!=p.Revision||request.ExpectedCombatRevision!=owner.Revision)
            return(false,false,"ordinary_combat_revision_stale");
        if(contact is not{Upgrade36:true}||contact.CharacterId!=id||contact.Generation!=a.Generation||contact.Owner!=peer.Id||contact.Expires<=Now||
            _time.GetElapsedTime(contact.Started,_time.GetTimestamp()).TotalSeconds is <0 or >=60||contact.Token!=request.LearningToken||
            contact.MovementSession!=request.MovementSession||request.MovementSession!=movement.Session||contact.PositionRevision!=request.PositionRevision||
            request.PositionRevision!=movement.PositionRevision||contact.ActorRevision!=a.Revision||contact.PlayerRevision!=p.Revision)return(false,false,"ordinary_combat_contact_expired");
        if(Now<SecondCombatLessonPolicy.LatestRecordedTime(p,owner))return(false,false,"ordinary_combat_clock_regressed");
        if(p.Revision>=AdventureInitialPolicy.MaximumRevision-8||a.Revision>=AdventureInitialPolicy.MaximumRevision-8||owner.Revision>=999_992||_store.State.ActiveSkillWorld!.Revision>=999_999_992)
            return(false,false,"ordinary_combat_revision_capacity");
        int published=0;bool handedOff=false;
        try
        {
            BusinessStore.Validate(_store.State);
            var next=SecondCombatLessonPolicy.Copy(_store.State);var np=next.AdventurePlayers[id];var na=next.Gameplay.Actors[id];var ns=next.ActiveSkills[id];
            var receipt=new StoredOrdinary36Upgrade{RequestId=request.RequestId,RequestSha256=hash,Intent=request with{RequestId=""},CharacterId=id,Generation=a.Generation,
                CreationSha256=p.PolicySha256,AcceptedUnixMs=Now,ExpectedActorRevision=a.Revision,ExpectedPlayerRevision=p.Revision,ExpectedCombatRevision=owner.Revision,
                CastSequenceCut=owner.LastCastSequence,MovementSession=request.MovementSession,PositionRevision=request.PositionRevision,LearningToken=request.LearningToken,
                ExperienceBefore=p.Experience,ExperienceAfter=checked(p.Experience-2000),CashBefore=a.Economy!.Cash!.Value,CashAfter=checked(a.Economy.Cash.Value-1000),
                PrefixPlayer=SecondCombatLessonPolicy.Copy(p),PrefixActor=SecondCombatLessonPolicy.Copy(a),PrefixOwner=SecondCombatLessonPolicy.Copy(owner),
                PrefixPlayerSha256=Ordinary36UpgradePolicy.Hash(p),PrefixActorSha256=Ordinary36UpgradePolicy.Hash(a),PrefixOwnerSha256=Ordinary36UpgradePolicy.Hash(owner)};
            np.Ordinary36Upgrade=receipt;np.Experience=receipt.ExperienceAfter;na.Economy!.Cash=receipt.CashAfter;
            ns.Ordinary36Upgrade=Ordinary36UpgradePolicy.Reference(receipt);ns.Learned[36]=new(36,2,2);
            np.Revision++;na.Revision++;ns.Revision++;next.ActiveSkillWorld!.Revision++;
            BusinessStore.Validate(next);
            if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(_store.State))||!OnlineSnapshotCapacity.CanAdmitActiveSkill(next,2*ActiveSkillService.SnapshotReserveBytes))
                return(false,false,"ordinary_combat_snapshot_capacity");
            code=Ordinary36UpgradeCode(peer);if(code!="")return(false,false,code);
            handedOff=true;
            // Reuse the existing ordinary-lesson fenced whole-state writer.
            _store.CommitSecondCombatLesson(next,()=>
            {
                if(++published!=1){_ordinaryCombatFaulted=true;return;}
                p.Ordinary36Upgrade=np.Ordinary36Upgrade;p.Experience=np.Experience;p.Revision=np.Revision;
                a.Economy!.Cash=na.Economy!.Cash;a.Revision=na.Revision;
                owner.Ordinary36Upgrade=ns.Ordinary36Upgrade;owner.Learned=ns.Learned;owner.Revision=ns.Revision;_store.State.ActiveSkillWorld!.Revision=next.ActiveSkillWorld.Revision;
            },()=>
            {
                if(!OrdinaryCombatOwner(peer,out uint live)||live!=id||!ReferenceEquals(_store.State.AdventurePlayers[id],p)||!ReferenceEquals(_store.State.Gameplay.Actors[id],a)||
                    !ReferenceEquals(_store.State.ActiveSkills[id],owner)||!ReferenceEquals(_combatLessonContacts.GetValueOrDefault(peer.Id),contact)||
                    a.Revision!=request.ExpectedActorRevision||p.Revision!=request.ExpectedPlayerRevision||owner.Revision!=request.ExpectedCombatRevision||
                    _adventureMovement.State(id,peer.Id) is not{} heldMovement||heldMovement.Session!=request.MovementSession||heldMovement.PositionRevision!=request.PositionRevision||
                    contact.Expires<=Now||_time.GetElapsedTime(contact.Started,_time.GetTimestamp()).TotalSeconds is <0 or >=60||Ordinary36UpgradeCode(peer)!="")
                    throw new InvalidOperationException("ordinary36_upgrade_context_changed");
            });
            if(published!=1||_ordinaryCombatFaulted){_ordinaryCombatFaulted=true;return(false,false,"ordinary_combat_commit_contract_failed");}
            _adventureMovement.ObserveStoppedRevision(id,peer.Id,a.Generation,request.ExpectedPlayerRevision,p.Revision,p.Position);
            _combatLessonContacts.Remove(peer.Id);return(true,false,"");
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException)
        {if(published!=0||_store.SecondLessonUnpublished)_ordinaryCombatFaulted=true;return(false,false,_ordinaryCombatFaulted?"ordinary_combat_commit_contract_failed":"ordinary_combat_save_failed");}
        catch{if(handedOff)_ordinaryCombatFaulted=true;throw;}
    }
}
