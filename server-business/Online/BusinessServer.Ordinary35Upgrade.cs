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
    private string Ordinary35UpgradeCode(Peer peer)
    {
        if(peer.MobileBootstrap||!OrdinaryCombatOwner(peer,out uint id)||!Ordinary35UpgradePolicy.OwnerDomain(_store.State,id))return "ordinary35_owner_required";
        string code=OrdinaryCombatAdmission(peer,true);if(code.Length>0)return code;
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
        if(!_store.State.ActiveSkills.TryGetValue(id,out var s)||s.SecondLesson is null||!SecondCombatLessonPolicy.OwnershipValid(s))return "ordinary35_two_lessons_required";
        if(p.Ordinary35Upgrade is not null||s.Ordinary35Upgrade is not null)return "ordinary35_already_upgraded";
        if(a.CashHistory is not null)return "ordinary35_cash_anchor_exists";
        if(s.Whole is null||s.PendingCastId!=""||s.Whole.Casts.Any(c=>c.Status!="completed"))return "ordinary_combat_cast_pending";
        if(a.Level<15)return "ordinary35_player_level_required";
        if(p.Experience<1500)return "ordinary35_experience_required";
        if(a.Economy?.Cash is not{} cash||cash<750)return "ordinary35_cash_required";
        return "";
    }
    private Ordinary35UpgradeView? Ordinary35UpgradeViewFor(Peer peer,uint id,CombatLessonContact? contact)
    {
        if(peer.MobileBootstrap||!_store.State.ActiveSkills.TryGetValue(id,out var owner)||owner.OrdinaryTraining is null)return null;
        bool completed=_store.State.AdventurePlayers[id].Ordinary35Upgrade is not null;
        string code=completed?"ordinary35_already_upgraded":Ordinary35UpgradeCode(peer);
        bool ready=code==""&&contact is{Upgrade35:true};
        return new(1,Ordinary35UpgradeContract.Id,completed?2:1,2,15,1500,750,completed,ready,code,owner.Revision,
            ready?contact!.Token:"",ready?contact!.Expires:0);
    }
    private void HandleOrdinary35Upgrade(Peer peer,Packet packet,string requestId)
    {
        bool accepted=false,replay=false;string code;
        if(packet.Opcode==Ordinary35UpgradeOp.Open)
        {
            var r=Read<OrdinaryCombatOpenRequest>(packet);code=Ordinary35UpgradeCode(peer);
            if(r.LessonSkillId is not null)code="ordinary35_only_skill35";
            if(code==""&&OrdinaryCombatOwner(peer,out uint id))
            {
                var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];var m=_adventureMovement!.State(id,peer.Id)!;
                if(r.Generation!=a.Generation||r.MovementSession!=m.Session||r.PositionRevision!=m.PositionRevision)code="ordinary_combat_contact_fence_stale";
                else{_combatLessonContacts[peer.Id]=new(id,a.Generation,peer.Id,m.Session,m.PositionRevision,a.Revision,p.Revision,
                    Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant(),checked(Now+60000),_time.GetTimestamp(),35,true);accepted=true;}
            }
        }
        else (accepted,replay,code)=CommitOrdinary35Upgrade(peer,Read<Ordinary35UpgradeRequest>(packet));
        Send(peer,OrdinaryCombatOp.Reply,new OrdinaryCombatReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=accepted,Saved=AllBusinessSaved,
            WasReplay=replay,Code=code,State=peer.MobileBootstrap?null:OrdinaryCombatView(peer)});
        if(accepted&&!replay&&packet.Opcode==Ordinary35UpgradeOp.Commit)
        {InvalidateStarterSessions(peer);State(peer,"");Send(peer,ActiveSkillOp.Changed,ActiveSkillView(peer,peer.Character!.Value));PublishAdventureWorlds();}
    }
    private (bool Accepted,bool Replay,string Code) CommitOrdinary35Upgrade(Peer peer,Ordinary35UpgradeRequest request)
    {
        if(peer.MobileBootstrap||!OrdinaryCombatOwner(peer,out uint id)||!Ordinary35UpgradePolicy.OwnerDomain(_store.State,id))return(false,false,"ordinary35_owner_required");
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
        string hash=Ordinary35UpgradePolicy.Hash(request with{RequestId=""});
        if(p.Ordinary35Upgrade is{} prior)return prior.RequestId==request.RequestId?
            prior.RequestSha256==hash?(true,true,"ordinary35_replayed"):(false,false,"ordinary_combat_request_conflict"):(false,false,"ordinary35_already_upgraded");
        string code=Ordinary35UpgradeCode(peer);if(code!="")return(false,false,code);
        var owner=_store.State.ActiveSkills[id];var contact=_combatLessonContacts.GetValueOrDefault(peer.Id);var movement=_adventureMovement!.State(id,peer.Id)!;
        if(request.Version!=1||request.LessonSkillId is not null||!Jianxia2.BusinessHost.OrdinaryGrowth.OrdinaryGrowthPolicy.RequestValid(request.RequestId)||
            request.RequestId==owner.OrdinaryTraining!.RequestId||request.RequestId==owner.SecondLesson!.Receipt.RequestId)return(false,false,"ordinary_combat_request_conflict");
        if(request.Generation!=a.Generation||request.ExpectedActorRevision!=a.Revision||request.ExpectedPlayerRevision!=p.Revision||request.ExpectedCombatRevision!=owner.Revision)
            return(false,false,"ordinary_combat_revision_stale");
        if(contact is not{Upgrade35:true}||contact.CharacterId!=id||contact.Generation!=a.Generation||contact.Owner!=peer.Id||contact.Expires<=Now||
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
            var receipt=new StoredOrdinary35Upgrade{RequestId=request.RequestId,RequestSha256=hash,Intent=request with{RequestId=""},CharacterId=id,Generation=a.Generation,
                CreationSha256=p.PolicySha256,AcceptedUnixMs=Now,ExpectedActorRevision=a.Revision,ExpectedPlayerRevision=p.Revision,ExpectedCombatRevision=owner.Revision,
                CastSequenceCut=owner.LastCastSequence,MovementSession=request.MovementSession,PositionRevision=request.PositionRevision,LearningToken=request.LearningToken,
                ExperienceBefore=p.Experience,ExperienceAfter=checked(p.Experience-1500),CashBefore=a.Economy!.Cash!.Value,CashAfter=checked(a.Economy.Cash.Value-750),
                PrefixPlayer=SecondCombatLessonPolicy.Copy(p),PrefixActor=SecondCombatLessonPolicy.Copy(a),PrefixOwner=SecondCombatLessonPolicy.Copy(owner),
                PrefixPlayerSha256=Ordinary35UpgradePolicy.Hash(p),PrefixActorSha256=Ordinary35UpgradePolicy.Hash(a),PrefixOwnerSha256=Ordinary35UpgradePolicy.Hash(owner)};
            np.Ordinary35Upgrade=receipt;np.Ordinary35CashCheckpoints=[];np.Experience=receipt.ExperienceAfter;na.Economy!.Cash=receipt.CashAfter;
            ns.Ordinary35Upgrade=Ordinary35UpgradePolicy.Reference(receipt);ns.Learned[35]=new(35,2,2);
            np.Revision++;na.Revision++;ns.Revision++;next.ActiveSkillWorld!.Revision++;
            na.CashHistory=NpcCashLedger.Anchor(id,a.Generation,na.Revision,receipt.CashAfter,next.Gameplay.NextSequence,Ordinary35UpgradePolicy.Hash(receipt));
            BusinessStore.Validate(next);
            if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(_store.State))||!OnlineSnapshotCapacity.CanAdmitActiveSkill(next,2*ActiveSkillService.SnapshotReserveBytes))
                return(false,false,"ordinary_combat_snapshot_capacity");
            code=Ordinary35UpgradeCode(peer);if(code!="")return(false,false,code);
            handedOff=true;
            // Reuse the existing ordinary-lesson fenced whole-state writer.
            _store.CommitSecondCombatLesson(next,()=>
            {
                if(++published!=1){_ordinaryCombatFaulted=true;return;}
                p.Ordinary35Upgrade=np.Ordinary35Upgrade;p.Ordinary35CashCheckpoints=np.Ordinary35CashCheckpoints;p.Experience=np.Experience;p.Revision=np.Revision;
                a.Economy!.Cash=na.Economy!.Cash;a.CashHistory=na.CashHistory;a.Revision=na.Revision;
                owner.Ordinary35Upgrade=ns.Ordinary35Upgrade;owner.Learned=ns.Learned;owner.Revision=ns.Revision;_store.State.ActiveSkillWorld!.Revision=next.ActiveSkillWorld.Revision;
            },()=>
            {
                if(!OrdinaryCombatOwner(peer,out uint live)||live!=id||!ReferenceEquals(_store.State.AdventurePlayers[id],p)||!ReferenceEquals(_store.State.Gameplay.Actors[id],a)||
                    !ReferenceEquals(_store.State.ActiveSkills[id],owner)||!ReferenceEquals(_combatLessonContacts.GetValueOrDefault(peer.Id),contact)||
                    a.Revision!=request.ExpectedActorRevision||p.Revision!=request.ExpectedPlayerRevision||owner.Revision!=request.ExpectedCombatRevision||
                    _adventureMovement.State(id,peer.Id) is not{} heldMovement||heldMovement.Session!=request.MovementSession||heldMovement.PositionRevision!=request.PositionRevision||
                    contact.Expires<=Now||_time.GetElapsedTime(contact.Started,_time.GetTimestamp()).TotalSeconds is <0 or >=60||Ordinary35UpgradeCode(peer)!="")
                    throw new InvalidOperationException("ordinary35_upgrade_context_changed");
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
