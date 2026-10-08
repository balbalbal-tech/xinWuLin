using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Server.GS.PassiveAdmission1228;
using Jianxia2.Server.GS.PassiveRegeneration1228;
namespace Jianxia2.BusinessHost.CombatSkills;

internal sealed partial class CombatSkillService
{
    internal const string WorldPolicy="new-shared-gs18hz-saved-epoch-no-offline-catchup-v1";
    internal const string QaProfile="new-isolated1228-source-rules-real-host-qa-v1";
    internal const string QaContact="new-isolated-qa-contact-no-original-npc-placement";
    internal const string QaProvenance="NEW isolated QA character conditions and native profile; actual source teacher rules, learned registry, shared clock/LCG and StoredAdventurePlayer HP. Not an original user save or production initial values. Native fixtures remain OracleFixture.";
    private readonly OnlineState state;
    private readonly Action save;
    private readonly CombatTeacher1228 teacher;
    private readonly Pinned1228Catalog catalog;
    private readonly StoredCombatSkillWorld world;
    private readonly Recovered_GlobalLcg random;
    private readonly CombatSharedFrames frames;
    private readonly Action<CombatHpRevision>? hpRevisionCommitted;
    private readonly Dictionary<uint,New_Passive1228Owner> owners=[];
    private readonly HashSet<uint> failedCheckpointActors=[];
    private readonly HashSet<uint> recoveredCheckpointActors=[];
    private bool faulted;
    internal bool IsSaved{get;private set;}=true;
    internal bool Faulted=>faulted;
    internal Action<string>? BeforePortEffect{get;set;}
    internal CombatSkillService(OnlineState state,string root,Action save,TimeProvider time,bool isolatedQa,uint? firstSeed,
        Action<CombatHpRevision>? hpRevisionCommitted=null)
    {
        if(!isolatedQa)throw new InvalidDataException("combat_original_world_contact_and_native_profile_unavailable");
        this.state=state;this.save=save;this.hpRevisionCommitted=hpRevisionCommitted;
        catalog=Pinned1228Catalog.Load(Path.Combine(root,"native"));teacher=new(Path.Combine(root,"teacher"));
        if(state.CombatSkillWorld is null)
        {
            if(firstSeed is null)throw new InvalidDataException("combat_explicit_qa_initial_seed_required");
            state.CombatSkillWorld=new(){GlobalRandomSeed=firstSeed.Value};save();
        }
        world=state.CombatSkillWorld;
        random=new(CombatSkillProfiles.Fixture(world.GlobalRandomSeed,"Persisted shared QA LCG; initial seed explicitly supplied, not original startup seed"),ExecutionPurpose.OracleFixture);
        frames=new(time,world.SharedFrame);Validate(state);
        foreach(var (id,stored) in state.CombatSkills)owners.Add(id,Restore(stored));
    }
    private static New_Passive1228Owner Restore(StoredCombatSkills stored)=>New_Passive1228Owner.Restore(stored.Owner,
        CombatSkillProfiles.Ownership(stored.CharacterId,stored.Generation),
        CombatSkillProfiles.Host(true,"Validated one managed aggregate and one optional active record; exact persisted checkpoint, no reapplication"),ExecutionPurpose.OracleFixture);

    internal bool Checkpoint()
    {
        if(faulted)return false;
        if(IsSaved)return true;
        try
        {
            save();IsSaved=true;
            recoveredCheckpointActors.UnionWith(failedCheckpointActors);failedCheckpointActors.Clear();
            return true;
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException)
        {
            // A whole-world save affects the Saved flag of every admitted
            // owner, even for a full-HP command or a clock-only checkpoint.
            failedCheckpointActors.UnionWith(state.CombatSkills.Keys);return false;
        }
    }
    // Retained across any early/pre-command Checkpoint. Only the host's actual
    // publication path drains it, so a recovery cannot be swallowed by a poll
    // that produces no new HP or combat revision.
    internal IReadOnlySet<uint> TakeRecoveredCheckpointActors()
    {var recovered=recoveredCheckpointActors.ToHashSet();recoveredCheckpointActors.Clear();return recovered;}
    private void SaveCompletedSlice(){IsSaved=false;_ = Checkpoint();}
    private static void Bump(StoredCombatSkills s,StoredAdventurePlayer p,Jianxia2.BusinessScripts.LearningActor a)
    {s.Revision=checked(s.Revision+1);p.Revision=checked(p.Revision+1);a.Revision=checked(a.Revision+1);}
    private string ProfileCode(uint id)
    {
        if(faulted)return "combat_incomplete_slice_requires_operator_resolution";
        if(!state.AdventurePlayers.TryGetValue(id,out var p)||!state.CombatSkills.TryGetValue(id,out var stored))return "combat_profile_not_admitted";
        if(stored.Profile!=QaProfile||stored.ContactAuthority!=QaContact)return "combat_contact_not_admitted";
        if(stored.Native.SkillLevelModifier1228?.Value is not {Present:false,Value:null})return "combat_modifier_profile_unsupported";
        if(p.Hp<=0)return "combat_hp_zero_death_path_unclosed";
        if(p.Inventory.Equipment.Count!=0)return "combat_equipped_profile_unsupported";
        return "";
    }
    internal CombatSkillState Snapshot(uint id)
    {
        var a=state.Gameplay.Actors[id];state.AdventurePlayers.TryGetValue(id,out var p);state.CombatSkills.TryGetValue(id,out var s);
        string code=ProfileCode(id);var owner=s?.Owner.State;
        var quote=p is null?null:teacher.Quote(state,id,s);
        if(quote is not null&&code.Length!=0)quote=quote with{CanLearn=false,Code=code};
        return new(){CharacterId=id,Generation=a.Generation,Revision=s?.Revision??0,PlayerRevision=p?.Revision??0,
            Enabled=s is not null,IsolatedQaProfile=s is not null,ContactAuthority=s?.ContactAuthority??"",Provenance=s?.Provenance??"",
            Saved=IsSaved&&!faulted,Code=code,SharedFrame=world.SharedFrame,GlobalRandomSeed=s is null?0:world.GlobalRandomSeed,
            Hp=p?.Hp??0,MaxHp=p?.MaxHp??0,Experience=p?.Experience??0,Cash=a.Economy?.Cash,Sect=p?.Sect??0,Route=p?.Route??0,
            PlayerLevel=a.Level,Learned=s?.Learned.OrderBy(k=>k.Key).Select(k=>k.Value).ToArray()??[],
            PassiveActive=owner?.Record?.Active==true,EffectsEnabled=owner?.EffectsEnabled??false,
            PointContribution=owner?.Aggregate.Point??0,PercentContribution=owner?.Aggregate.Percent??0,
            LastHealFrame=s?.LastHealFrame??0,LastHealBefore=s?.LastHealBefore??0,LastHealAfter=s?.LastHealAfter??0,Quote=quote};
    }
    internal CombatSkillReply Command(uint id,ushort opcode,CombatSkillRequest request)
    {
        CombatSkillReply Reply(bool accepted,string code,IReadOnlyList<CombatSkillEffect>? effects=null)=>new()
            {Accepted=accepted,Saved=IsSaved&&!faulted,Code=code,State=Snapshot(id),Effects=effects??[]};
        if(!Checkpoint())return Reply(false,"combat_save_pending");
        string profileCode=ProfileCode(id);if(profileCode.Length!=0)return Reply(false,profileCode);
        var stored=state.CombatSkills[id];var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];
        if(request.SkillId!=1228)return Reply(false,"combat_skill_outside_supported_slice");
        if(request.ExpectedRevision!=stored.Revision)return Reply(false,"combat_revision_conflict");
        if(stored.Revision>=AdventureInitialPolicy.MaximumRevision-2||p.Revision>=AdventureInitialPolicy.MaximumRevision-2||a.Revision>=AdventureInitialPolicy.MaximumRevision-2)
            return Reply(false,"combat_revision_capacity");
        var input=CombatSkillProfiles.Ownership(id,stored.Generation);var owner=owners[id];List<CombatSkillEffect> effects=[];
        stored.LastOperationOrder=[];
        try
        {
            if(opcode==CombatSkillOp.LearnOrUpgrade)
            {
                var quote=teacher.Quote(state,id,stored);if(!quote.CanLearn)return Reply(false,quote.Code);
                if(!stored.Learned.ContainsKey(1228)&&stored.Learned.Count>=64)return Reply(false,"combat_learned_capacity");
                var profile=CurrentProfile(id);
                // NEW finite-domain preflight uses a throwaway clone and no-op
                // sink. No global RNG, costs, context or learned state changes.
                try{_ = New_FiniteSelfAdmission.Evaluate(catalog,profile,quote.NextLevel,
                    new(CombatSkillProfiles.Fixture(random.Seed,"Nonmutating finite-profile preflight clone"),ExecutionPurpose.OracleFixture),new DryPort(),ExecutionPurpose.OracleFixture);}
                catch(Unsupported1228Input ex){return Reply(false,ex.Code);}
                long beforeExp=p.Experience;p.Experience=checked(p.Experience-quote.ExperienceCost);
                effects.Add(new("ModifyExp",beforeExp,p.Experience,"Source yeslearn first effect"));stored.LastOperationOrder.Add("ModifyExp");
                long cash=a.Economy!.Cash!.Value;a.Economy.Cash=checked(cash-quote.CashCost);
                effects.Add(new("Pay",cash,a.Economy.Cash.Value,"Source yeslearn second effect"));stored.LastOperationOrder.Add("Pay");
                int previous=stored.Learned.GetValueOrDefault(1228)?.BaseLevel??0;
                var levels=Recovered_Level1228.Resolve(quote.NextLevel,profile.SkillLevelModifier1228,ExecutionPurpose.OracleFixture);
                stored.Learned[1228]=new(1228,quote.NextLevel,levels.ReturnedEffective);
                var nativeState=owner.State with{Learned=new(quote.NextLevel,levels.ReturnedEffective)};
                stored.LastOperationOrder.Add(previous==0?"LearnSkill:insert-learned":"LevelUpSkill:write-base-and-effective");
                // Native setter prefix differs from direct RefreshExisting: it
                // retains the changed learned level and removes the old record
                // BEFORE receiver admission. Native rejection never refunds
                // these source-ordered effects or restores the previous record.
                if(previous!=0)
                {
                    if(nativeState.Record is {Active:true} old)
                        nativeState=nativeState with{Aggregate=Recovered_RegenerationMath.SourceApply(nativeState.Aggregate,old.Values,true)};
                    nativeState=nativeState with{Record=null};stored.LastOperationOrder.Add("setter:remove-old-record-before-receiver");
                }
                stored.Owner=stored.Owner with{State=nativeState};owner=Restore(stored);owners[id]=owner;
                var port=new ActorPort(this,stored,p,owner,0);
                var admission=New_FiniteSelfAdmission.Evaluate(catalog,profile,quote.NextLevel,random,port,ExecutionPurpose.OracleFixture);
                if(admission.Disposition==ReceiverDisposition.Admitted)
                {
                    int recordLevel=previous==0?quote.NextLevel:levels.ReturnedEffective;
                    var activation=admission.Activation! with{EffectiveLevel=CombatSkillProfiles.Fixture(recordLevel,"Native initial requested versus subsequent effective record level")};
                    owner.RefreshRecord(recordLevel,input,activation);stored.LastOperationOrder.Add("receiver:apply-record");
                }
                else stored.LastOperationOrder.Add("receiver:native-rejected:"+admission.Reason);
                // The outer Type3 wrapper returns1 even for receiver rejection.
                port.SetEmptySkillEffectCallbackPlayerIndex(profile.PlayerIndex!.Value);
                port.SetEmptySkillEffectCallbackScriptIdentity(New_ExistingPassiveAdapter.CommonEffectScriptIdentity);
                stored.LastOperationOrder.Add("afterlearnskill:1228-empty");
                effects.Add(new(previous==0?"LearnSkill":"LevelUpSkill",previous,quote.NextLevel,admission.Reason));
            }
            else
            {
                OwnerResult result=opcode switch
                {
                    CombatSkillOp.Remove=>owner.Forget(input),CombatSkillOp.Suspend=>owner.Suspend(input),CombatSkillOp.Resume=>owner.Resume(input),
                    _=>throw new InvalidOperationException("combat_opcode")
                };
                if(opcode==CombatSkillOp.Remove)
                {stored.Learned.Remove(1228);if(result.NativeApiSuccess==false)return Reply(false,"combat_skill_not_learned");}
                stored.LastOperationOrder.Add("NEW-QA:"+result.Disposition);
                effects.Add(new(result.Disposition,0,0,"Explicit NEW QA lifecycle/contact command; not an original teacher option"));
            }
            stored.Owner=owner.Capture();world.GlobalRandomSeed=random.Seed;world.Revision=checked(world.Revision+1);Bump(stored,p,a);SaveCompletedSlice();
            return Reply(true,IsSaved?"":"combat_save_pending",effects);
        }
        catch
        {
            // Unexpected port failures retain source prefixes. Never replay or
            // roll back the costs/RNG/context; the host freezes further writes.
            stored.Owner=owner.Capture();world.GlobalRandomSeed=random.Seed;IsSaved=false;faulted=true;throw;
        }
    }

    private NativeSelfProfile CurrentProfile(uint id)=>state.CombatSkills[id].Native with
        {CurrentHpSlot2=CombatSkillProfiles.Host(state.AdventurePlayers[id].Hp,"Current authoritative StoredAdventurePlayer.Hp under BusinessServer._gate")};
    private sealed class DryPort:ISelfAdmissionActorPort
    {public void ResetTriggerIterator(){}public void SetLastSourceUniqueId1240(int uniqueId){}}

    internal IReadOnlySet<uint> Tick(IReadOnlySet<uint> online)
    {
        HashSet<uint> changed=[];if(!Checkpoint())return changed;
        int count=frames.Pump(frame=>
        {
            if(frame<=world.SharedFrame)throw new InvalidOperationException("combat_global_frame_repeated");
            world.SharedFrame=frame;
            foreach(uint id in online.Order())
            {
                if(!state.CombatSkills.TryGetValue(id,out var stored)||ProfileCode(id).Length!=0)continue;
                if(stored.LastConsumedFrame>=frame)throw new InvalidOperationException("combat_actor_frame_repeated");
                var p=state.AdventurePlayers[id];var owner=owners[id];
                if(stored.Revision>=AdventureInitialPolicy.MaximumRevision-2||p.Revision>=AdventureInitialPolicy.MaximumRevision-2)
                    throw new InvalidOperationException("combat_revision_capacity");
                var port=new ActorPort(this,stored,p,owner,frame);
                try
                {
                    int before=p.Hp;
                    New_HpHostBoundary.Apply(port,ExecutionPurpose.OracleFixture);
                    stored.LastConsumedFrame=frame;
                    if(before!=p.Hp)
                    {
                        stored.LastHealFrame=frame;stored.LastHealBefore=before;stored.LastHealAfter=p.Hp;
                        long previousRevision=p.Revision;
                        Bump(stored,p,state.Gameplay.Actors[id]);
                        hpRevisionCommitted?.Invoke(new(id,p.CharacterGeneration,previousRevision,p.Revision,p.Position,before,p.Hp));
                        changed.Add(id);
                    }
                }
                catch{faulted=true;IsSaved=false;throw;}
            }
            return true;
        });
        if(count>0){world.Revision=checked(world.Revision+1);SaveCompletedSlice();}
        return changed;
    }

    private sealed class ActorPort(CombatSkillService service,StoredCombatSkills stored,StoredAdventurePlayer player,New_Passive1228Owner owner,int frame):IExistingPassiveActorPort
    {
        public int CurrentHp=>player.Hp;
        public void ResetTriggerIterator(){service.BeforePortEffect?.Invoke("trigger-reset");stored.TriggerIteratorResets=checked(stored.TriggerIteratorResets+1);stored.LastOperationOrder.Add("trigger:reset");}
        public void SetLastSourceUniqueId1240(int uniqueId){service.BeforePortEffect?.Invoke("source-uid");stored.LastSourceUniqueId=uniqueId;stored.LastOperationOrder.Add("source:uid1240");}
        public void SetEmptySkillEffectCallbackPlayerIndex(int playerIndex){service.BeforePortEffect?.Invoke("callback-player-index");stored.CallbackPlayerIndex=playerIndex;stored.LastOperationOrder.Add("callback:PlayerIndex");}
        public void SetEmptySkillEffectCallbackScriptIdentity(string path){service.BeforePortEffect?.Invoke("callback-script-identity");stored.CallbackScriptIdentity=path;stored.LastOperationOrder.Add("callback:script-identity");}
        public HpInputs ObserveRegenerationInputs()=>new(
            CombatSkillProfiles.Host(player.Hp,"Current StoredAdventurePlayer.Hp"),CombatSkillProfiles.Host(player.MaxHp,"Current StoredAdventurePlayer.MaxHp"),
            CombatSkillProfiles.Host(owner.State.Aggregate.Point,"Actual copied owner point aggregate"),CombatSkillProfiles.Host(owner.State.Aggregate.Percent,"Actual copied owner percent aggregate"),
            stored.CantRestoreLife,stored.Slot188,stored.Slot189,stored.DeadFlag80,CombatSkillProfiles.Host(frame,"Accepted reviewed KCoreServerShell shared frame + persisted NEW epoch"),
            stored.DeathQueueResolved,stored.EarlierHeartbeatResolved,CombatSkillProfiles.Host(true,"Same exclusive BusinessServer gate; no I/O between ordered HP writes"),
            CombatSkillProfiles.Host(frame>stored.LastConsumedFrame,"Monotonic global pump and persisted actor last-consumed frame"));
        public void WriteHp(HpWrite write)
        {
            if(player.Hp!=write.Before)throw new InvalidOperationException("combat_hp_interleaving");
            service.BeforePortEffect?.Invoke("hp:"+write.Operation);
            player.Hp=write.After;
            // Do not validate/save here: source intermediate HP may exceed max.
            // Save occurs only after every source write and the late clamp.
        }
    }
}
