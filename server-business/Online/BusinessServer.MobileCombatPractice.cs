using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet=Jianxia2.Shared.Packet;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private Action? _mobilePracticeTargetValidator;
    private bool MobileEquipmentCombatEnabled=>MobileWeaponInstanceEnabled&&_mobileOptions?.EnableEquipmentCombat==true;
    private bool MobileCombatDaxumiEnabled=>MobileCombatWeituoEnabled&&_mobileOptions?.EnableCombatDaxumi==true;
    private bool MobileCombatWeituoEnabled=>MobileCombatPracticeEnabled&&_mobileOptions?.EnableCombatWeituo==true;
    private bool MobileMissileCapability(Peer peer,int root)=>root switch {41=>MobileCombatDaxumiEnabled&&peer.CombatDaxumiAccepted,38=>MobileCombatWeituoEnabled&&peer.CombatWeituoAccepted,39=>MobileCombatWenshuEnabled&&peer.CombatWenshuAccepted,_=>false};
    private static uint MobileMissileDisplay(int root)=>root switch {41=>11075u,38=>11072u,39=>11073u,_=>throw new InvalidDataException("mobile_missile_root")};
    private bool MobileCombatWenshuEnabled=>MobileCombatPracticeEnabled&&_mobileOptions?.EnableCombatWenshu==true;
    private bool MobileCombatFuhuEnabled=>MobileCombatPracticeEnabled&&_mobileOptions?.EnableCombatFuhu==true;
    private bool MobileCombatRemoteLifeEnabled=>MobileCombatReviveEnabled&&_mobileOptions?.EnableCombatRemoteLife==true;
    private bool MobileCombatReviveEnabled=>MobileCombatRetaliationEnabled&&_mobileOptions?.EnableCombatRevive==true;
    private bool MobileCombatRetaliationEnabled=>MobileCombatPracticeEnabled&&_mobileOptions?.EnableCombatRetaliation==true;
    private bool MobileCombatFieldEnabled=>MobileCombatDensityEnabled&&_mobileOptions?.EnableCombatField==true;
    private bool MobileCombatSecondEnabled=>MobileCombatPracticeEnabled&&_mobileOptions?.EnableCombatSecond==true;
    private bool MobileCombatDensityEnabled=>MobileCombatPracticeEnabled&&_mobileOptions?.EnableCombatDensity==true;
    private bool MobileCombatPracticeEnabled=>MobileStarter261Enabled&&_mobileOptions?.EnableCombatPractice==true;
    private bool AcceptMobileCombatPractice(Peer peer,bool requested)=>requested&&peer.Starter261Accepted&&MobileCombatPracticeEnabled;
    private sealed record MobilePracticeLesson(MobileStarter261Proof Proof,string Token,string Session,long PlayerRevision,long Started,long Expires,int SkillId=35);
    private readonly Dictionary<long,MobilePracticeLesson> _mobilePracticeLessons=[];
    private readonly Dictionary<long,(object Scope,string Token)> _mobilePracticeSessions=[];
    private string MobilePracticeSession(Peer peer)
    {
        var scope=peer.MobileWorld??throw new InvalidOperationException("mobile_practice_scope_missing");
        if(!_mobilePracticeSessions.TryGetValue(peer.Id,out var held)||!ReferenceEquals(held.Scope,scope))
            _mobilePracticeSessions[peer.Id]=held=(scope,Convert.ToHexString(RandomNumberGenerator.GetBytes(16)));
        return held.Token;
    }
    private string? MobilePracticeAdmission(Peer peer,bool idle)
    {
        if(MobileGsNpcHealthDomain is not null)return "mobile_gs_npc_health_basic_only";
        if(!MobileCombatPracticeEnabled||!peer.CombatPracticeAccepted||peer.Character is not uint id||
            !_store.State.AdventurePlayers.TryGetValue(id,out var player))return "mobile_practice_disabled_or_owner";
        if(MobileEquipmentCombatEnabled&&!peer.EquipmentCombatAccepted)return "mobile_equipment_combat_capability_required";
        if(MobilePlayerIsDead(peer))return "mobile_player_dead";
        if(idle&&_store.State.MobileMetricRecords[id].BasicAttack?.Casts.LastOrDefault() is {Status:"pending"})return "mobile_basic_attack_pending";
        var denial=MobileManualGrowthAdmission(peer,new(id,player.CharacterGeneration,peer.Account!,peer.Id),idle);
        if(denial is not null)return denial;
        if(_store.State.Gameplay.Actors[id].Level!=2)return "mobile_practice_requires_level2";
        if(OrdinaryGrowthService.TimerRevisionReserved(_store.State,id))return "mobile_practice_growth_timer_revision_reserved";
        return null;
    }
    private Action CaptureMobilePracticeLessonValidator(Peer peer)=>CaptureMobilePracticeContactValidator(peer,_mobilePracticeLessons[peer.Id],()=>_mobilePracticeLessons.GetValueOrDefault(peer.Id));
    private Action CaptureMobilePracticeContactValidator(Peer peer,MobilePracticeLesson lesson,Func<MobilePracticeLesson?> currentLesson)
    {
        // Resolve the full authority/contact gate before entering the Store hold.
                var proof=ResolveMobileStarter261(peer);
        if(!SameMobileStarter261(lesson.Proof,proof))
            throw new InvalidOperationException("mobile_practice_contact_changed");
        var scope=peer.MobileWorld!;var runtime=scope.Runtime!;var registry=scope.Registry;
        var entry=_mobileOrdinaryMaps!.FindSource(24849)!;
        var player=_store.State.AdventurePlayers[scope.Character];
        var actor=_store.State.Gameplay.Actors[scope.Character];
        return () =>
        {
            // CommitMobileManualGrowth separately validates the captured Player
            // lease/lifetime. Never call ordinary sender authority while held.
            double age=_time.GetElapsedTime(lesson.Started,_time.GetTimestamp()).TotalSeconds;
            if(!Monitor.IsEntered(_gate)||!double.IsFinite(age)||age<0||age>=60||
                !ReferenceEquals(currentLesson(),lesson)||
                !ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope,proof.Selection)||
                !ReferenceEquals(scope.PlayerConnection,proof.Lease)||proof.Lease.Retired||
                !ReferenceEquals(scope.Runtime,runtime)||!ReferenceEquals(scope.Registry,registry)||!registry.IsLive(runtime)||
                !ReferenceEquals(_mobileOrdinaryMaps?.FindSource(24849),entry)||
                !ReferenceEquals(_store.State.AdventurePlayers[scope.Character],player)||
                !ReferenceEquals(_store.State.Gameplay.Actors[scope.Character],actor)||actor.Revision!=proof.ActorRevision||
                string.Join(";",player.Tasks.OrderBy(p=>p.Key).Select(p=>$"{p.Key}:{p.Value}"))!=proof.Tasks)
                throw new InvalidOperationException("mobile_practice_contact_changed");
            var npc=entry.Creature.Capture();var root=entry.Creature.InspectRuntime();
            if(!npc.Live||npc.IsDead||!root.Live||root.IsDead||!root.PoolResolvesSame||
                !ReferenceEquals(root.RootLifetime,proof.Root)||!ReferenceEquals(entry.CreationIdentity,proof.Creation)||
                !ReferenceEquals(npc.CreationIdentity,proof.Creation)||
                entry.LoadedWorld is not {IsRetired:false} world||world.Descriptor.MapId!=100||
                !ReferenceEquals(entry.PlayerRegistry,registry)||entry.Instance!=scope.Instance||npc.Instance!=scope.Instance||
                npc.Guid!=ObjGuid.Create(24849,10)||!scope.OrdinaryEntries.Contains(entry)||!scope.Knows(24849,entry.CreationIdentity))
                throw new InvalidOperationException("mobile_practice_contact_changed");
            var metric=registry.CaptureMetric(runtime);var queue=registry.InspectMetricQueue(runtime);
            var point=metric.State.Position;double dx=point.X-npc.Position.X,dz=point.Z-npc.Position.Z;
            var mirror=MobileMetricStorePolicy.Mirror(point,scope.Map);
            if(metric.State.Moving||queue.PendingCount!=0||queue.RouteToken is not null||metric.Resources.Hp<=0||
                point!=proof.Position||!double.IsFinite(dx)||!double.IsFinite(dz)||dx*dx+dz*dz>4||
                player.Position!=mirror||actor.Map!=mirror.Map||actor.X!=mirror.ScriptX||actor.Y!=mirror.ScriptY)
                throw new InvalidOperationException("mobile_practice_contact_changed");
        };
    }
    private T CommitMobilePractice<T>(Peer peer,Func<OnlineState,T> stage,Action? validateTarget=null,bool requireIdle=true,bool allowDeadRevive=false,bool publishMedicineInventory=false)
    {
        if(!allowDeadRevive&&MobilePracticeAdmission(peer,requireIdle) is {} code)throw new InvalidOperationException(code);
        if(allowDeadRevive&&(!MobileCombatReviveEnabled||!peer.CombatReviveAccepted||!MobilePlayerIsDead(peer)||
            peer.MobileWorld is not {Ready:true,SpeedReady:true,PlayerConnection:{} deadLease}||
            !ReferenceEquals(ValidateMobilePlayerSender(deadLease),peer)))throw new InvalidOperationException("mobile_revive_owner_required");
        if(!AllBusinessSaved)throw new InvalidOperationException("mobile_practice_save_pending");
        var lease=peer.MobileWorld!.PlayerConnection!;
        if(_mobileGrowthLease is not null)throw new InvalidOperationException("mobile_practice_reentry");
        uint id=lease.Character;
        var player=_store.State.AdventurePlayers[id];var actor=_store.State.Gameplay.Actors[id];
        var before=_store.State.MobileMetricRecords[id];
        var proposal=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(_store.State,BusinessStore.Json),BusinessStore.Json)!;
        T result=stage(proposal);BusinessStore.Validate(proposal);
        if(proposal.MobileMetricRecords[id].Revision==before.Revision)return result;
        validateTarget?.Invoke();
        _mobileGrowthLease=lease;_mobilePracticeTargetValidator=validateTarget;
        try
        {
            CommitMobileManualGrowth(proposal,()=>
            {
                // Same held identities, all allocations completed before the write.
                player.Hp=proposal.AdventurePlayers[id].Hp;
                player.MaxHp=proposal.AdventurePlayers[id].MaxHp;
                if(publishMedicineInventory)player.Inventory=proposal.AdventurePlayers[id].Inventory;
                player.Revision=proposal.AdventurePlayers[id].Revision;
                actor.Revision=proposal.Gameplay.Actors[id].Revision;
                _store.State.MobileMetricRecords[id]=proposal.MobileMetricRecords[id];
            });
        }
        catch {if(_store.WholeTransitionUnpublished)EnterMobileGlobalRecovery();throw;}
        finally {_mobileGrowthLease=null;_mobilePracticeTargetValidator=null;}
        return result;
    }
    private long? MobilePracticeVisibleTargetGeneration(Peer peer,uint targetUid=28732)
    {
        var scope=peer.MobileWorld;var target=_mobileOrdinaryMaps?.Find(8,targetUid);
        if(!MobileBasicTargetAllowed(peer,targetUid)||scope is null||target is null||scope.Instance!=target.Instance||!scope.OrdinaryEntries.Contains(target)||
            !scope.Knows(targetUid,target.CreationIdentity))return null;
        var snapshot=target.Creature.Capture();
        return snapshot.Live&&ReferenceEquals(snapshot.CreationIdentity,target.CreationIdentity)?PracticeCreation(target.CreationIdentity):null;
    }
    private OrdinaryCombatState MobilePracticeView(Peer peer,string requestId="",string code="")
    {
        if(peer.Character is not uint id||!_store.State.AdventurePlayers.TryGetValue(id,out var p))
            return new(){RequestId=requestId,Code="mobile_practice_owner_required"};
        var actor=_store.State.Gameplay.Actors[id];var metric=_store.State.MobileMetricRecords[id];var skill=metric.PracticeSkill;
        string session=MobilePracticeSession(peer);
        bool contact=_mobilePracticeLessons.TryGetValue(peer.Id,out var menu)&&menu.Session==session&&
            _time.GetElapsedTime(menu.Started,_time.GetTimestamp()).TotalSeconds is >=0 and <60;
        if(contact)try{contact=SameMobileStarter261(menu!.Proof,ResolveMobileStarter261(peer));}catch(InvalidOperationException){contact=false;}
        int offered=contact?menu!.SkillId:35;
        var learned=skill is null?Array.Empty<CombatLearnedSkill>():new[]{35}.Concat(peer.CombatSecondAccepted&&skill.SecondLearning is not null?new[]{36}:Array.Empty<int>()).Concat(peer.CombatFuhuAccepted&&skill.FuhuLearning is not null?new[]{46}:Array.Empty<int>()).Concat(peer.CombatWenshuAccepted&&skill.WenshuLearning is not null?new[]{39}:Array.Empty<int>()).Concat(peer.CombatWeituoAccepted&&skill.WeituoLearning is not null?new[]{38}:Array.Empty<int>()).Concat(peer.CombatDaxumiAccepted&&skill.DaxumiLearning is not null?new[]{41}:Array.Empty<int>()).Select(x=>new CombatLearnedSkill(x,1,1)).ToArray();
        return new(){RequestId=requestId,CharacterId=id,Generation=p.CharacterGeneration,ActorRevision=actor.Revision,
            PlayerRevision=contact?menu!.PlayerRevision:p.Revision,Enabled=MobileCombatPracticeEnabled&&peer.CombatPracticeAccepted,
            Saved=AllBusinessSaved,EquipmentInspection=MobileEquipmentCombatEnabled&&peer.EquipmentCombatAccepted&&code.Length==0&&AllBusinessSaved?MobileEquipmentCombatPolicy.InspectKnown(_store.State,id,Now):null,BasicAttack=peer.CombatBasicAttackAccepted?MobileBasicView(peer):null,DaxumiAvailableUntilUnixMs=peer.CombatDaxumiAccepted?MobileDaxumiDeadline(peer):null,OfferedSkillId=contact&&offered!=35?offered:null,
            CanLearn=contact&&(!MobileEquipmentCombatEnabled||offered==35)&&MobilePracticeAdmission(peer,true) is null&&(offered==35?skill is null:(offered==36?peer.CombatSecondAccepted&&skill is {SecondLearning:null}:offered==46?peer.CombatFuhuAccepted&&skill is {FuhuLearning:null}:offered==41?peer.CombatDaxumiAccepted&&skill is {WeituoLearning:not null,DaxumiLearning:null}:offered==38?peer.CombatWeituoAccepted&&skill is {WeituoLearning:null}:offered==39&&peer.CombatWenshuAccepted&&skill is {WenshuLearning:null})&&skill is not null&&(skill.Casts.LastOrDefault() is not {} lastLearn||lastLearn.Status!="pending"&&Now>=lastLearn.CooldownUntilMs)),
            CanSupply=skill is not null&&contact&&skill.Gas<10&&skill.Casts.Count<32&&(skill.Supplies?.Count??0)<31&&
                skill.Casts.LastOrDefault() is {Status:not "pending"} supplyLast&&Now>=supplyLast.CooldownUntilMs&&MobilePracticeAdmission(peer,true) is null,
            Code=code,PolicyId=MobilePracticeSkillPolicy.ProfileFor(_store.State).Policy,CombatNamespace="new-mobile-practice/gs35-v1",
            Provenance=AppendMobilePracticeAvailability(peer,session,MobileEquipmentCombatEnabled?MobileEquipmentCombatPolicy.Provenance:peer.CombatFuhuAccepted?"NEW level2 practice lessons; GS46 L1 root formula and three dispatch byte draws; actual MP8; selected-target 633ms schedule; no Type2 subskill or original missile collision claim.":"NEW explicit level2 practice lesson; pinned GS35/177/178 formula reconstruction; independent Gas10; no task273 or original level12 acquisition claim."),
            ContactKey="yesou",LearningToken=contact?menu!.Token:"",ContactExpiresUnixMs=contact?menu!.Expires:0,
            MovementSession=session,PositionRevision=actor.Revision,Learned=learned,
            TargetCreationGeneration=MobilePracticeVisibleTargetGeneration(peer),
            Targets=MobileConfiguredPoolEnabled?_mobileConfiguredSpawns.Where(d=>d.Role==MobileConfiguredSpawnRole.CombatMonster).Select(d=>(Uid:d.RuntimeUid,Generation:MobilePracticeVisibleTargetGeneration(peer,d.RuntimeUid))).Where(v=>v.Generation.HasValue).Select(v=>new OrdinaryCombatTargetState(v.Uid,v.Generation!.Value)).ToArray():peer.CombatDensityAccepted?MobileOrdinaryDefinitions.ForMap(8,true,true,true,true,peer.CombatFieldAccepted).Where(d=>MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,d.SpawnId,true,peer.CombatFieldAccepted)).Select(d=>(Uid:d.SpawnId,Generation:MobilePracticeVisibleTargetGeneration(peer,d.SpawnId))).Where(v=>v.Generation.HasValue).Select(v=>new OrdinaryCombatTargetState(v.Uid,v.Generation!.Value)).ToArray():null,
            Combat=skill is null?null:new ActiveSkillState{CharacterId=id,Generation=p.CharacterGeneration,Revision=metric.Revision,
                PlayerRevision=p.Revision,Enabled=true,Saved=AllBusinessSaved,CompatibilityPolicy=MobilePracticeSkillPolicy.ProfileFor(_store.State).Policy,
                Gas=skill.Gas,MaxGas=10,SkillId=35,SkillLevel=1,LearnedSkills=learned,NextCastSequence=skill.Casts.Count+1,
                CooldownUntilMs=skill.Casts.LastOrDefault()?.CooldownUntilMs??0,ServerTimeMs=Now,
                PendingCastId=skill.Casts.LastOrDefault() is {Status:"pending"} last?last.OperationId:""}};
    }
    private void HandleMobilePracticeLesson(Peer peer,Packet packet,string requestId)
    {
        string? code=MobilePracticeAdmission(peer,false);
        if(packet.Opcode==OrdinaryCombatOp.StateRequest)
        {Read<EmptyRequest>(packet);Send(peer,OrdinaryCombatOp.State,MobilePracticeView(peer,requestId,peer.CombatBasicAttackAccepted?"":code??""));return;}
        bool accepted=false;
        try
        {
            if(code is not null)throw new InvalidOperationException(code);
            if(packet.Opcode==OrdinaryCombatOp.Open)
            {
                var request=Read<OrdinaryCombatOpenRequest>(packet);var view=MobilePracticeView(peer);
                if(MobileEquipmentCombatEnabled&&(request.LessonSkillId??35)!=35)throw new InvalidOperationException("mobile_equipment_combat_only_gs35");
                if((request.LessonSkillId??35) is not(35 or 36 or 46 or 39 or 38 or 41)||request.LessonSkillId==36&&!peer.CombatSecondAccepted||request.LessonSkillId==46&&!peer.CombatFuhuAccepted||request.LessonSkillId==39&&!peer.CombatWenshuAccepted||request.LessonSkillId==41&&!peer.CombatDaxumiAccepted||request.LessonSkillId==38&&!peer.CombatWeituoAccepted||request.Generation!=view.Generation||request.MovementSession!=view.MovementSession||request.PositionRevision!=view.ActorRevision)
                    throw new InvalidOperationException("mobile_practice_contact_stale");
                if(MobilePracticeAdmission(peer,true) is {} denied)throw new InvalidOperationException(denied);
                var proof=ResolveMobileStarter261(peer);
                _mobilePracticeLessons[peer.Id]=new(proof,Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),view.MovementSession,
                    _store.State.AdventurePlayers[view.CharacterId].Revision,_time.GetTimestamp(),checked(Now+60000),request.LessonSkillId??35);accepted=true;
            }
            else if(packet.Opcode==OrdinaryCombatOp.Rebuild)
            {
                var request=Read<OrdinaryCombatRebuildRequest>(packet);var view=MobilePracticeView(peer);
                uint targetUid=request.TargetUid??28732;
                if(request.Generation!=view.Generation||request.MovementSession!=view.MovementSession||
                    MobilePracticeVisibleTargetGeneration(peer,targetUid) is not long expected||request.TargetCreationGeneration!=expected)
                    throw new InvalidOperationException("mobile_practice_rebuild_receipt_stale");
                RebuildMobileCombatPracticeTarget(peer,expected,targetUid);accepted=true;
            }
            else if(packet.Opcode==OrdinaryCombatOp.Supply)
            {
                var request=Read<OrdinaryCombatSupplyRequest>(packet);var view=MobilePracticeView(peer);
                if(!view.CanSupply||request.LessonSkillId is not(null or 35)||request.Generation!=view.Generation||
                    request.MovementSession!=view.MovementSession||request.PositionRevision!=view.ActorRevision||
                    request.ExpectedActorRevision!=view.ActorRevision||request.ExpectedPlayerRevision!=view.PlayerRevision||request.LearningToken!=view.LearningToken)
                    throw new InvalidOperationException("mobile_practice_supply_receipt_stale");
                var proof=_mobilePracticeLessons[peer.Id].Proof;
                var contact=new MobilePracticeSupplyContact(MobilePracticeSession(peer),24849,PracticeCreation(proof.Creation));
                var validateLesson=CaptureMobilePracticeLessonValidator(peer);
                string operation=Guid.NewGuid().ToString("N");
                CommitMobilePractice(peer,next=>_store.StageMobilePracticeSupply(next,view.CharacterId,view.Generation,operation,Now,contact),validateLesson);
                _mobilePracticeLessons.Remove(peer.Id);accepted=true;
            }
            else if(packet.Opcode==OrdinaryCombatOp.Learn)
            {
                var request=Read<OrdinaryCombatLearnRequest>(packet);var view=MobilePracticeView(peer);
                if(!view.CanLearn||(request.LessonSkillId??35)!=(_mobilePracticeLessons.GetValueOrDefault(peer.Id)?.SkillId??35)||request.Generation!=view.Generation||
                    request.MovementSession!=view.MovementSession||request.PositionRevision!=view.ActorRevision||
                    request.ExpectedActorRevision!=view.ActorRevision||request.ExpectedPlayerRevision!=view.PlayerRevision||request.LearningToken!=view.LearningToken)
                    throw new InvalidOperationException("mobile_practice_learning_receipt_stale");
                string operation=Guid.NewGuid().ToString("N");
                uint seed=BitConverter.ToUInt32(RandomNumberGenerator.GetBytes(4)),bytes=BitConverter.ToUInt32(RandomNumberGenerator.GetBytes(4))&0xffffff;
                var validateLesson=CaptureMobilePracticeLessonValidator(peer);
                if(_mobilePracticeLessons[peer.Id].SkillId==36)
                {
                    if(!peer.CombatSecondAccepted)throw new InvalidOperationException("mobile_combat_second_disabled");
                    var contact=new MobilePracticeSupplyContact(MobilePracticeSession(peer),24849,PracticeCreation(_mobilePracticeLessons[peer.Id].Proof.Creation));
                    CommitMobilePractice(peer,next=>_store.StageMobilePracticeSecondLearn(next,view.CharacterId,view.Generation,operation,Now,contact),validateLesson);
                }
                else if(_mobilePracticeLessons[peer.Id].SkillId==46)
                {
                    if(!peer.CombatFuhuAccepted)throw new InvalidOperationException("mobile_combat_fuhu_disabled");
                    var contact=new MobilePracticeSupplyContact(MobilePracticeSession(peer),24849,PracticeCreation(_mobilePracticeLessons[peer.Id].Proof.Creation));
                    CommitMobilePractice(peer,next=>_store.StageMobilePracticeFuhuLearn(next,view.CharacterId,view.Generation,operation,Now,contact),validateLesson);
                }
                else if(_mobilePracticeLessons[peer.Id].SkillId==38)
                {
                    if(!peer.CombatWeituoAccepted)throw new InvalidOperationException("mobile_combat_weituo_disabled");
                    var contact=new MobilePracticeSupplyContact(MobilePracticeSession(peer),24849,PracticeCreation(_mobilePracticeLessons[peer.Id].Proof.Creation));
                    CommitMobilePractice(peer,next=>_store.StageMobilePracticeWeituoLearn(next,view.CharacterId,view.Generation,operation,Now,contact,seed),validateLesson);
                }
                else if(_mobilePracticeLessons[peer.Id].SkillId==41)
                {
                    if(!peer.CombatDaxumiAccepted)throw new InvalidOperationException("mobile_combat_daxumi_disabled");
                    var contact=new MobilePracticeSupplyContact(MobilePracticeSession(peer),24849,PracticeCreation(_mobilePracticeLessons[peer.Id].Proof.Creation));
                    CommitMobilePractice(peer,next=>_store.StageMobilePracticeDaxumiLearn(next,view.CharacterId,view.Generation,operation,Now,contact,seed),validateLesson);
                }
                else if(_mobilePracticeLessons[peer.Id].SkillId==39)
                {
                    if(!peer.CombatWenshuAccepted)throw new InvalidOperationException("mobile_combat_wenshu_disabled");
                    var contact=new MobilePracticeSupplyContact(MobilePracticeSession(peer),24849,PracticeCreation(_mobilePracticeLessons[peer.Id].Proof.Creation));
                    // Fresh independent NEW selection generator seed, not the existing damage or byte RNG.
                    CommitMobilePractice(peer,next=>_store.StageMobilePracticeWenshuLearn(next,view.CharacterId,view.Generation,operation,Now,contact,seed),validateLesson);
                }
                else CommitMobilePractice(peer,next=>_store.StageMobilePracticeLearn(next,view.CharacterId,view.Generation,operation,Now,seed,bytes),validateLesson);
                _mobilePracticeLessons.Remove(peer.Id);accepted=true;
            }
            else throw new InvalidOperationException("mobile_practice_opcode");
        }
        catch(Exception error) when(error is InvalidOperationException or InvalidDataException or OverflowException)
        {code=error.Message;if(_store.WholeTransitionUnpublished)EnterMobileGlobalRecovery();}
        if(peer.IsClosing)return;
        Send(peer,OrdinaryCombatOp.Reply,new OrdinaryCombatReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=accepted,
            Saved=AllBusinessSaved,Code=code??"",State=MobilePracticeView(peer,code:code??"")});
    }
}
