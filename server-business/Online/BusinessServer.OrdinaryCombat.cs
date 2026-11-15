using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.StarterTraining;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly bool _ordinaryCombatEnabled;
    private bool _ordinaryCombatFaulted;
    private sealed record CombatLessonContact(uint CharacterId,int Generation,long Owner,string MovementSession,long PositionRevision,
        long ActorRevision,long PlayerRevision,string Token,long Expires,long Started,int SkillId=35,bool Upgrade35=false,bool Upgrade36=false);
    private readonly Dictionary<long,CombatLessonContact> _combatLessonContacts=[];
    private static bool OrdinaryCombatOpcode(ushort op)=>OrdinaryBandageUseOpcode(op)||OrdinarySparringOpcode(op)||op is OrdinaryCombatOp.StateRequest or OrdinaryCombatOp.Open or OrdinaryCombatOp.Learn or OrdinaryCombatOp.Supply or OrdinaryCombatOp.Rebuild or Ordinary35UpgradeOp.Open or Ordinary35UpgradeOp.Commit or Ordinary36UpgradeOp.Open or Ordinary36UpgradeOp.Commit or OrdinaryDummyRenewalOp.Renew or OrdinaryGasRecoveryOp.Recover;
    private bool OrdinaryCombatOwner(Peer peer,out uint id)
    {
        id=peer.Character??0;
        return HasLiveIdentity(peer)&&peer.Account is not null&&peer.Character is not null&&
            _selected.TryGetValue(id,out long selected)&&selected==peer.Id&&_store.State.Characters.TryGetValue(id,out var c)&&c.Account==peer.Account&&
            c.ProvenanceKind==AdventureInitialPolicy.ProvenanceKind&&_store.State.AdventurePlayers.ContainsKey(id);
    }
    private string OrdinaryCombatAdmission(Peer peer,bool requireContact)
    {
        if(!_ordinaryCombatEnabled||_activeSkills is null)return "ordinary_combat_not_enabled";
        if(!OrdinaryCombatOwner(peer,out uint id))return "ordinary_combat_owner_required";
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
        if(!AdventureInitialPolicy.ProfileValid(p)||p.Gender!="male"||p.AppearanceId!=AdventureInitialPolicy.AppearanceId)return "ordinary_combat_male1_only";
        if(!OrdinaryProgression.OrdinaryProgressionPolicy.GrowthProfileValid(p)||_store.State.CombatSkills.ContainsKey(id))return "ordinary_combat_profile_unsupported";
        if(p.OrdinaryGrowth is null&&(a.Level!=1||a.Potential!=0))return "ordinary_combat_growth_history_unknown";
        if(Now<p.CreatedUtc.ToUnixTimeMilliseconds()||Now>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-60000)return "ordinary_combat_clock_invalid";
        if(p.Hp<=0||a.Travel is not{FightState:0})return "ordinary_combat_actor_unavailable";
        if(p.StarterTraining is not{TriggerCompleted:true,KillCount:3,Completion:not null})return "ordinary_combat_complete273_first";
        if(!OrdinaryCombatTrainingPolicy.IsEquipmentSupported(_store.State,p))return "ordinary_combat_equipment_unsupported";
        if(!AllBusinessSaved)return "ordinary_combat_save_pending";
        if(_store.PendingWantedMapEntry is not null)return "ordinary_combat_transition_pending";
        if(_ordinaryCrafting?.HasPending(id)==true||p.OrdinaryGrowth?.Receipts.LastOrDefault()?.Timer is{Completed:false})return "ordinary_combat_other_action_pending";
        if(_activeSkills.HasPending(id))return "ordinary_combat_cast_pending";
        if(_npc.HasOwnedInteraction(new(id,a.Generation)))return "ordinary_combat_other_interaction_active";
        var m=_adventureMovement?.State(id,peer.Id);
        if(m is null||m.Session.Length==0)return "ordinary_combat_movement_session_required";
        if(!m.Saved)return "ordinary_combat_save_pending";
        if(m.Moving||_adventureMovement?.IsFullyStopped(id,peer.Id)!=true)return "ordinary_combat_movement_active";
        if(requireContact&&_starterStory?.CanContact(p.Position,"martial-teacher")!=true)return "ordinary_combat_teacher_out_of_range";
        return "";
    }
    private ActiveSkillState ActiveSkillView(Peer peer,uint id)
    {
        var view=_activeSkills?.Snapshot(id)??new ActiveSkillState{CharacterId=id,Generation=_store.State.Gameplay.Actors[id].Generation,Code="active_skill_not_enabled"};
        var move=_adventureMovement?.State(id,peer.Id);
        return view with{RootRanges=RabbitHostEnabled?view.RootRanges:(view.RootRanges?.Where(h=>h.TargetKind!=1).ToArray() is{Length:>0} ranges?ranges:null),RabbitTargets=RabbitHostEnabled?view.RabbitTargets:[],Saved=view.Saved&&AllBusinessSaved,MovementSession=move?.Session??"",PositionRevision=move?.PositionRevision??0};
    }
    private OrdinaryCombatState? OrdinaryCombatView(Peer peer)
    {
        if(!OrdinaryCombatOwner(peer,out uint id))return null;
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];var move=_adventureMovement?.State(id,peer.Id);
        _store.State.ActiveSkills.TryGetValue(id,out var learned);
        bool owned=learned?.OrdinaryTraining is not null;
        var contact=_combatLessonContacts.GetValueOrDefault(peer.Id);
        bool valid=contact is not null&&contact.CharacterId==id&&contact.Generation==a.Generation&&contact.Expires>Now&&_time.GetElapsedTime(contact.Started,_time.GetTimestamp()).TotalSeconds is >=0 and <60&&
            contact.MovementSession==move?.Session&&contact.PositionRevision==move?.PositionRevision&&contact.ActorRevision==a.Revision&&contact.PlayerRevision==p.Revision;
        bool second=owned&&learned!.SecondLesson is null;bool selectedSecond=second&&valid&&contact!.SkillId==36;
        string code=owned&&!selectedSecond?"ordinary_combat_already_learned":OrdinaryCombatAdmission(peer,true);
        return new(){CharacterId=id,Generation=a.Generation,ActorRevision=a.Revision,PlayerRevision=p.Revision,Enabled=_ordinaryCombatEnabled,Saved=AllBusinessSaved,
            Upgrade35=Ordinary35UpgradeViewFor(peer,id,valid?contact:null),Upgrade36=Ordinary36UpgradeViewFor(peer,id,valid?contact:null),CanLearn=(!owned||selectedSecond)&&valid&&code.Length==0,OfferedSkillId=second?36:null,Code=code,PolicyId=OrdinaryCombatTrainingPolicy.Id,CombatNamespace=OrdinaryCombatTrainingPolicy.Namespace,
            Provenance=OrdinaryCombatTrainingPolicy.Provenance+(learned?.SecondLesson is null?"":" "+SecondCombatLessonPolicy.Provenance),MovementSession=move?.Session??"",PositionRevision=move?.PositionRevision??0,
            LearningToken=valid&&(!owned||selectedSecond)?contact!.Token:"",ContactExpiresUnixMs=valid&&(!owned||selectedSecond)?contact!.Expires:0,
            Learned=owned?learned!.Learned.Values.OrderBy(x=>x.Id).ToArray():[],Combat=owned?ActiveSkillView(peer,id):null};
    }
    private void HandleOrdinaryCombat(Peer peer,Packet packet,string requestId)
    {
        if(OrdinaryBandageUseOpcode(packet.Opcode)){HandleOrdinaryBandageUse(peer,packet,requestId);return;}
        if(OrdinarySparringOpcode(packet.Opcode)){HandleOrdinarySparring(peer,packet,requestId);return;}
        if(packet.Opcode==OrdinaryGasRecoveryOp.Recover){HandleOrdinaryGasRecovery(peer,packet,requestId);return;}
        if(packet.Opcode==OrdinaryDummyRenewalOp.Renew){HandleOrdinaryDummyRenewal(peer,packet,requestId);return;}
        if(packet.Opcode is Ordinary35UpgradeOp.Open or Ordinary35UpgradeOp.Commit){HandleOrdinary35Upgrade(peer,packet,requestId);return;}
        if(packet.Opcode is Ordinary36UpgradeOp.Open or Ordinary36UpgradeOp.Commit){HandleOrdinary36Upgrade(peer,packet,requestId);return;}
        if(peer.MobileBootstrap){HandleMobilePracticeLesson(peer,packet,requestId);return;}
        if(packet.Opcode==OrdinaryCombatOp.Rebuild)
        {Read<OrdinaryCombatRebuildRequest>(packet);Send(peer,OrdinaryCombatOp.Reply,new OrdinaryCombatReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=false,Saved=AllBusinessSaved,Code="mobile_practice_rebuild_only"});return;}
        if(packet.Opcode==OrdinaryCombatOp.Supply)
        {Read<OrdinaryCombatSupplyRequest>(packet);Send(peer,OrdinaryCombatOp.Reply,new OrdinaryCombatReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=false,Saved=AllBusinessSaved,Code="mobile_practice_supply_only"});return;}
        if(packet.Opcode==OrdinaryCombatOp.StateRequest)
        {Read<EmptyRequest>(packet);Send(peer,OrdinaryCombatOp.State,(OrdinaryCombatView(peer)??new OrdinaryCombatState{Code="ordinary_combat_owner_required"})with{RequestId=requestId});return;}
        bool accepted=false,replay=false;string code;
        if(packet.Opcode==OrdinaryCombatOp.Open)
        {
            var r=Read<OrdinaryCombatOpenRequest>(packet);code=r.LessonSkillId is not(null or 36)?"ordinary_combat_lesson_unsupported":OrdinaryCombatAdmission(peer,true);
            if(code.Length==0&&OrdinaryCombatOwner(peer,out uint id))
            {
                var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];var m=_adventureMovement!.State(id,peer.Id)!;
                if(r.Generation!=a.Generation||r.MovementSession!=m.Session||r.PositionRevision!=m.PositionRevision)code="ordinary_combat_contact_fence_stale";
                else if(r.LessonSkillId==36&&(!_store.State.ActiveSkills.TryGetValue(id,out var first)||first.OrdinaryTraining is null||!SecondCombatLessonPolicy.OwnershipValid(first)))code="ordinary_combat_first_lesson_required";
                else if(r.LessonSkillId==36&&_store.State.ActiveSkills[id].SecondLesson is not null||r.LessonSkillId is null&&_store.State.ActiveSkills.ContainsKey(id))code="ordinary_combat_already_learned";
                else{_combatLessonContacts[peer.Id]=new(id,a.Generation,peer.Id,m.Session,m.PositionRevision,a.Revision,p.Revision,Convert.ToHexString(RandomNumberGenerator.GetBytes(OrdinaryCombatContract.LearningTokenBytes)).ToLowerInvariant(),checked(Now+60000),_time.GetTimestamp(),r.LessonSkillId??35);accepted=true;}
            }
        }
        else
        {
            var r=Read<OrdinaryCombatLearnRequest>(packet);
            (accepted,replay,code)=LearnOrdinaryCombat(peer,r);
        }
        Send(peer,OrdinaryCombatOp.Reply,new OrdinaryCombatReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=accepted,Saved=AllBusinessSaved,WasReplay=replay,Code=code,State=OrdinaryCombatView(peer)});
        if(accepted&&packet.Opcode==OrdinaryCombatOp.Learn&&!replay)
        {InvalidateStarterSessions(peer);if(_quest283Enabled&&_store.State.AdventurePlayers[peer.Character!.Value].Quest283 is not null)PublishQuest283Changed(peer,peer.Character.Value);State(peer,"");Send(peer,ActiveSkillOp.Changed,ActiveSkillView(peer,peer.Character!.Value));PublishAdventureWorlds();}
    }
    private (bool Accepted,bool Replay,string Code) LearnOrdinaryCombat(Peer peer,OrdinaryCombatLearnRequest r)
    {
        if(r.LessonSkillId==36)return LearnSecondCombatLesson(peer,r);
        if(r.LessonSkillId is not null)return(false,false,"ordinary_combat_lesson_unsupported");
        if(!OrdinaryCombatOwner(peer,out uint id))return(false,false,"ordinary_combat_owner_required");
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
        string hash=AdventureInitialPolicy.Digest(JsonSerializer.Serialize(r with{RequestId=""},BusinessStore.Json));
        if(_store.State.ActiveSkills.TryGetValue(id,out var prior))
        {
            var old=prior.OrdinaryTraining;
            return old is not null&&old.RequestId==r.RequestId?
                old.RequestSha256==hash?(true,true,"ordinary_combat_learn_replayed"):(false,false,"ordinary_combat_request_conflict"):
                (false,false,"ordinary_combat_already_learned");
        }
        string code=OrdinaryCombatAdmission(peer,true);if(code.Length>0)return(false,false,code);
        if(r.Generation!=a.Generation||r.ExpectedActorRevision!=a.Revision||r.ExpectedPlayerRevision!=p.Revision)return(false,false,"ordinary_combat_revision_stale");
        var contact=_combatLessonContacts.GetValueOrDefault(peer.Id);var m=_adventureMovement!.State(id,peer.Id)!;
        if(contact is null||contact.CharacterId!=id||contact.Generation!=a.Generation||contact.Owner!=peer.Id||contact.Expires<=Now||_time.GetElapsedTime(contact.Started,_time.GetTimestamp()).TotalSeconds is <0 or >=60||
            contact.SkillId!=35||contact.Token!=r.LearningToken||contact.MovementSession!=r.MovementSession||r.MovementSession!=m.Session||
            contact.PositionRevision!=r.PositionRevision||r.PositionRevision!=m.PositionRevision||contact.ActorRevision!=a.Revision||contact.PlayerRevision!=p.Revision)
            return(false,false,"ordinary_combat_contact_expired");
        if(p.CombatResources is not null)return(false,false,"ordinary_combat_resource_owner_conflict");
        if(p.Revision>=AdventureInitialPolicy.MaximumRevision-8||a.Revision>=AdventureInitialPolicy.MaximumRevision-8||
            _store.State.ActiveSkillWorld!.Revision>=1_000_000_000-8)return(false,false,"ordinary_combat_revision_capacity");
        long now=Now;if(now<p.CreatedUtc.ToUnixTimeMilliseconds()||now>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-60000)return(false,false,"ordinary_combat_clock_invalid");
        int published=0;bool handedOff=false;
        try
        {
            BusinessStore.Validate(_store.State);
            var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(_store.State,BusinessStore.Json),BusinessStore.Json)!;
            var np=next.AdventurePlayers[id];var na=next.Gameplay.Actors[id];
            var lesson=new StoredOrdinaryCombatLesson{CharacterId=id,Generation=a.Generation,CreationSha256=p.PolicySha256,RequestId=r.RequestId,RequestSha256=hash,Intent=r with{RequestId=""},
                ExpectedActorRevision=a.Revision,ExpectedPlayerRevision=p.Revision,LearnedUnixMs=now,Training273CompletionRevision=p.StarterTraining!.Completion!.PlayerRevision,
                LearnedPosition=p.Position,SectAtLearning=p.Sect,RouteAtLearning=p.Route,HpAtLearning=p.Hp,ExperienceAtLearning=p.Experience,PotentialAtLearning=a.Potential!.Value,CashAtLearning=a.Economy!.Cash!.Value};
            uint probability=BitConverter.ToUInt32(RandomNumberGenerator.GetBytes(4));uint bytes=BitConverter.ToUInt32(RandomNumberGenerator.GetBytes(4))&0xffffff;
            next.ActiveSkills.Add(id,new(){CharacterId=id,Generation=a.Generation,Policy=OrdinaryCombatTrainingPolicy.Id,Provenance=OrdinaryCombatTrainingPolicy.Provenance,
                OrdinaryTraining=lesson,InitialGas=OrdinaryCombatTrainingPolicy.MaxGas,Learned=new(){[35]=new(35,1,1)},
                Whole=new(){Profile=OrdinaryCombatTrainingPolicy.Profile,InitialProbabilitySeed=probability,ProbabilitySeed=probability,InitialByteSeed=bytes,ByteSeed=bytes},
                Target=new(){Id=3_500_000_000L+id,Position=StarterTrainingPolicy.Position(3),MaxHp=OrdinaryCombatTrainingPolicy.TargetMaxHp,Hp=OrdinaryCombatTrainingPolicy.TargetMaxHp}});
            np.CombatResources=new(){Policy=OrdinaryCombatTrainingPolicy.Id,Gas=OrdinaryCombatTrainingPolicy.MaxGas,MaxGas=OrdinaryCombatTrainingPolicy.MaxGas,GasReductionSlot10e=0};
            np.Revision++;na.Revision++;next.ActiveSkillWorld!.Revision++;
            BusinessStore.Validate(next);
            if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(_store.State))||
                !OnlineSnapshotCapacity.CanAdmitActiveSkill(next,2*ActiveSkillService.SnapshotReserveBytes))return(false,false,"ordinary_combat_snapshot_capacity");
            code=OrdinaryCombatAdmission(peer,true);if(code.Length>0)return(false,false,code);
            handedOff=true;_store.CommitStarterStory(next,()=>
            {
                if(++published!=1){_ordinaryCombatFaulted=true;return;}
                p.CombatResources=np.CombatResources;p.Revision=np.Revision;a.Revision=na.Revision;
                _store.State.ActiveSkills.Add(id,next.ActiveSkills[id]);_store.State.ActiveSkillWorld!.Revision=next.ActiveSkillWorld.Revision;
            });
            if(published!=1||_ordinaryCombatFaulted){_ordinaryCombatFaulted=true;return(false,false,"ordinary_combat_commit_contract_failed");}
            _adventureMovement!.ObserveStoppedRevision(id,peer.Id,a.Generation,r.ExpectedPlayerRevision,p.Revision,p.Position);
            _combatLessonContacts.Remove(peer.Id);return(true,false,"");
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException)
        {if(handedOff||published!=0)_ordinaryCombatFaulted=true;return(false,false,_ordinaryCombatFaulted?"ordinary_combat_commit_contract_failed":"ordinary_combat_save_failed");}
        catch{if(handedOff)_ordinaryCombatFaulted=true;throw;}
    }
    private bool ReplayOrdinaryCombat(Peer peer,Packet packet,string requestId)
    {
        if(!OrdinaryCombatOpcode(packet.Opcode))return false;
        if(peer.MobileBootstrap)
        {
            if(packet.Opcode==OrdinaryCombatOp.StateRequest)Send(peer,OrdinaryCombatOp.State,MobilePracticeView(peer,requestId,"mobile_practice_replay_refresh"));
            else Send(peer,OrdinaryCombatOp.Reply,new OrdinaryCombatReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=false,WasReplay=true,Saved=AllBusinessSaved,Code="mobile_practice_replay_refresh",State=MobilePracticeView(peer)});
            return true;
        }
        if(packet.Opcode==OrdinaryCombatOp.Open)
        {Send(peer,OrdinaryCombatOp.Reply,new OrdinaryCombatReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=false,WasReplay=true,Saved=AllBusinessSaved,Code="ordinary_combat_open_replay_requires_refresh",State=OrdinaryCombatView(peer)});return true;}
        HandleOrdinaryCombat(peer,packet,requestId);return true;
    }
    private string OrdinaryCastFence(Peer peer,uint id,ActiveSkillCastRequest r)
    {
        if(!ActiveSkillService.IsOrdinaryOwner(_store.State,id))return "";
        var move=_adventureMovement?.State(id,peer.Id);
        if(move is null||r.MovementSession!=move.Session||r.PositionRevision!=move.PositionRevision)return "ordinary_combat_cast_movement_fence_stale";
        return OrdinaryCombatAdmission(peer,false);
    }
}
