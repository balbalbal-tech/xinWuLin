using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.Training;
namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed partial class ActiveSkillService
{
    internal const string Policy="new-gs35-l1-primary-type1-fetter-host-v1";
    internal const string Provenance="NEW isolated GS35 L1 primary-stage QA: explicit mature sect1/route4/skill34+35 and finite stats; source X95/Type1/Series7/gas/state103 formulas. NEW target10001 stats, city test permission, timing400ms/cooldown1400ms, dedicated LCG schedule, 2s fetter expiry and no awards. No original acquisition, full35-177-178, AI, missile/map, interruption or native scheduler parity.";
    internal const int ImpactDelayMs=400,CooldownMs=1400,FetterDurationMs=2000;
    internal const int MaximumQaOwners=4,SnapshotReserveBytes=64*1024,WholeSnapshotReserveBytes=384*1024;
    private readonly OnlineState state;
    private readonly Action save;
    private readonly TimeProvider time;
    private LegacyGs35L1Parameters? legacySource;
    // Runtime-only service ownership; this accessor cannot read files or parse.
    private LegacyGs35L1Parameters PreparedLegacySource=>legacySource??=
        LegacyGs35OriginalParameters.Prepared??throw new InvalidOperationException("active_legacy_source_not_prepared");
    private readonly HashSet<uint> recoveryNotices=[];
    private HashSet<uint> wholeMutationNotices=[];
    private readonly HashSet<uint> failedCheckpointOwners=[];
    internal bool IsSaved{get;private set;}=true;
    private long Now=>time.GetUtcNow().ToUnixTimeMilliseconds();
    internal ActiveSkillService(OnlineState state,Action save,TimeProvider time,uint? initialSeed)
    {
        this.state=state;this.save=save;this.time=time;
        if(state.ActiveSkillWorld is null&&initialSeed is null)throw new InvalidDataException("active_explicit_qa_seed_required");
        // Existing legacy ownership is prepared before even the first world
        // assignment/save. Empty and whole-only services acquire no dependency.
        if(state.ActiveSkills is not null&&state.ActiveSkills.Values.Any(s=>s is{Whole:null}))
            legacySource=LegacyGs35OriginalParameters.Current;
        if(state.ActiveSkillWorld is null)
        {
            state.ActiveSkillWorld=new(){RandomSeed=initialSeed!.Value};save();
        }
        Validate(state);
    }
    internal bool Checkpoint()
    {
        // A prepared impact failure leaves the canonical graph untouched. Never
        // checkpoint that older graph over an unknown/new durable replacement.
        if(wholeProposalApplying||pendingWholeProposal is not null||wholeProposalCommitFaulted||wholeLifecyclePending)return false;
        if(IsSaved)return true;
        try{save();IsSaved=true;wholeUnsavedAdmission=null;recoveryNotices.UnionWith(failedCheckpointOwners);failedCheckpointOwners.Clear();return true;}
        catch(Exception e)when(e is IOException or UnauthorizedAccessException){failedCheckpointOwners.UnionWith(state.ActiveSkills.Keys);return false;}
    }
    private void Commit(){IsSaved=false;_ = Checkpoint();}
    internal IReadOnlySet<uint> TakeWholeMutationNotices(){if(wholeProposalApplying)throw new InvalidOperationException("whole_proposal_notice_reentry");var result=wholeMutationNotices.ToHashSet();wholeMutationNotices.Clear();return result;}
    internal IReadOnlySet<uint> TakeRecoveryNotices(){if(wholeProposalApplying)throw new InvalidOperationException("whole_proposal_notice_reentry");var result=recoveryNotices.ToHashSet();recoveryNotices.Clear();return result;}
    internal bool HasPending(uint id)=>state.ActiveSkills.TryGetValue(id,out var s)&&s.PendingCastId.Length!=0;
    internal bool HasCastSequence(uint id,long sequence)=>state.ActiveSkills.TryGetValue(id,out var s)&&sequence<=s.LastCastSequence;
    private string ProfileCode(uint id)
    {
        if(!state.ActiveSkills.TryGetValue(id,out var s)||!state.AdventurePlayers.TryGetValue(id,out var p))return "active_profile_not_admitted";
        if(s.Whole is not null)return WholeProfileCode(id,s);
        if(p.CombatResources is null)return "active_resources_unknown";
        if(p.Hp<=0)return "active_caster_not_alive";
        if(p.Sect!=1||p.Route!=4||state.Gameplay.Actors[id].Level!=12)return "active_school_profile_changed";
        if(s.Learned.GetValueOrDefault(35) is not{BaseLevel:1,EffectiveLevel:1}||s.Learned.GetValueOrDefault(34) is not{BaseLevel:1,EffectiveLevel:1})return "active_skill_profile_changed";
        if(p.Inventory.Equipment.Count!=0)return "active_equipment_profile_unsupported";
        return "";
    }
    internal ActiveSkillState Snapshot(uint id)
    {
        var a=state.Gameplay.Actors[id];state.AdventurePlayers.TryGetValue(id,out var p);state.ActiveSkills.TryGetValue(id,out var s);
        var rangeContext=CaptureRootRangeContext(p,s);
        bool supportedMap=p?.Position.Map==100;
        var t=supportedMap?s?.Target:null;var pending=s?.Casts.SingleOrDefault(c=>c.CastId==s.PendingCastId);
        return WithRootRanges(new(){CharacterId=id,Generation=a.Generation,Revision=s?.Revision??0,PlayerRevision=p?.Revision??0,
            Enabled=s is not null&&supportedMap,IsolatedQaProfile=s is not null&&s.OrdinaryTraining is null,Saved=IsSaved,Code=supportedMap?ProfileCode(id):"map_operation_unavailable",
            CompatibilityPolicy=s?.Policy??"",Provenance=s?.SecondLesson is null?s?.Provenance??"":s.Provenance+" "+OrdinaryCombat.SecondCombatLessonPolicy.Provenance,
            Hp=p?.Hp??0,MaxHp=p?.MaxHp??0,Gas=p?.CombatResources?.Gas,MaxGas=p?.CombatResources?.MaxGas,
            SkillId=s is null?0:35,SkillLevel=s?.Learned.GetValueOrDefault(35)?.EffectiveLevel??0,
            LearnedSkills=s?.SecondLesson is null?null:s.Learned.Values.OrderBy(x=>x.Id).ToArray(),
            EarlyGasRecovery=s?.EarlyGasRecovery is{} early?new OrdinaryEarlyGasRecoveryView(early.Intent,early.AcceptedUnixMs,early.GasBefore,early.GasAfter):null,
            GasRecoveries=s?.GasRecoveries is null?null:OrdinaryGasRecoveryPolicy.Receipts(s.GasRecoveries).Select(r=>new OrdinaryGasRecoveryView(r.Intent.CastSequenceCut,r.AcceptedUnixMs,r.Intent.ExpectedActorRevision,r.Intent.ExpectedPlayerRevision,r.Intent.ExpectedCombatRevision,r.GasBefore,r.GasAfter)).ToArray(),
            DummyRenewals=s?.DummyRenewals is null?null:OrdinaryDummyRenewalPolicy.Receipts(s).Select(r=>new OrdinaryDummyRenewalView(r.Intent.TargetGeneration+1,r.Intent.CastSequenceCut,r.AcceptedUnixMs,r.Intent.ExpectedActorRevision,r.Intent.ExpectedPlayerRevision,r.Intent.ExpectedCombatRevision)).ToArray(),
            CasterPosition=p is null?new():FactionTravel.AdventureMapCatalog.Project(rangeContext?.Position??p.Position),NextCastSequence=(s?.LastCastSequence??0)+1,
            CooldownUntilMs=s?.CooldownUntilMs??0,ServerTimeMs=Now,PendingCastId=s?.PendingCastId??"",PendingImpactAtMs=s?.Whole is not null?WholeNextDue(s):pending?.ImpactAtMs??0,
            RabbitTargets=supportedMap?RabbitTargetSnapshots(state,id):[],PracticeTargets=supportedMap?PracticeTargetSnapshots(state,id):null,LastEventId=s?.LastEventId??0,Target=t is null?null:new(t.Id,t.Generation,t.Revision,t.ModelResource,t.Hp,t.MaxHp,t.Lifecycle,
                AdventureNavigation.Project(rangeContext?.TargetPosition??t.Position),t.FetterCount,t.StateFlags,t.FetterDeadlineMs),Events=!supportedMap?[]:s?.Whole is not null?WholeSnapshotEvents(s):s?.Events.TakeLast(32).ToArray()??[]},rangeContext);
    }
    private ActiveSkillReply Reply(uint id,bool accepted,string code,IReadOnlyList<ActiveSkillEvent>? events=null,bool replay=false)=>
        new(){Accepted=accepted,Saved=IsSaved,Code=code,State=Snapshot(id),Events=events??[],WasReplay=replay};
    private static string Fingerprint(ActiveSkillCastRequest request)=>Convert.ToHexString(SHA256.HashData(
        JsonSerializer.SerializeToUtf8Bytes(request with{RequestId=""}))).ToLowerInvariant();
    internal ActiveSkillReply Cast(uint id,ActiveSkillCastRequest request)
    {
        // Fail an unprepared ownership invariant before Checkpoint, never amid
        // a live transition. Normal constructor/admission paths prepare first.
        if(state.ActiveSkills.TryGetValue(id,out var prepared)&&prepared is{Whole:null})_ = PreparedLegacySource;
        bool checkpoint=Checkpoint();
        if(!state.ActiveSkills.TryGetValue(id,out var s))return Reply(id,false,"active_profile_not_admitted");
        if(s.Whole is not null)
        {
            if(wholeProposalContexts.TryGetValue(id,out var context) &&
                (context.Session is null || readWholeHostSession!(id)!=context.Session))return Reply(id,false,"whole_proposal_session_stale");
            var reply=CastWhole(id,s,request,checkpoint);
            return reply;
        }
        string fingerprint=Fingerprint(request);
        if(request.CastSequence<=s.LastCastSequence)
        {
            var previous=s.Casts.SingleOrDefault(c=>c.Intent.CastSequence==request.CastSequence);
            if(previous is null)return Reply(id,false,"active_cast_sequence_retired");
            if(previous.IntentSha256!=fingerprint)return Reply(id,false,"active_cast_sequence_conflict");
            return Reply(id,true,IsSaved?"active_replayed":"active_save_pending",previous.Events.ToArray(),true);
        }
        if(!checkpoint)return Reply(id,false,"active_save_pending");
        string code=ProfileCode(id);if(code.Length!=0)return Reply(id,false,code);
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];var t=s.Target;
        if(request.SkillId!=35||request.SkillLevel!=1)return Reply(id,false,"active_only_gs35_l1_primary_supported");
        if(request.CastSequence!=s.LastCastSequence+1)return Reply(id,false,"active_cast_sequence_gap");
        if(s.LastCastSequence>=32)return Reply(id,false,"active_round_cast_capacity");
        if(request.ExpectedRevision!=s.Revision||request.CasterGeneration!=s.Generation)return Reply(id,false,"active_revision_conflict");
        if(request.TargetId!=t.Id||request.TargetGeneration!=t.Generation||request.TargetRevision!=t.Revision)return Reply(id,false,"active_target_fence_conflict");
        if(t.Lifecycle!="alive"||t.Hp<=0)return Reply(id,false,"active_target_dead");
        if(s.PendingCastId.Length!=0)return Reply(id,false,"active_cast_pending");
        if(Now<s.CooldownUntilMs)return Reply(id,false,"active_cooldown");
        if(!InRange(p.Position,t.Position))return Reply(id,false,"active_new_target_range_policy");
        if(s.Revision>=AdventureInitialPolicy.MaximumRevision-8||t.Revision>=AdventureInitialPolicy.MaximumRevision-8||
            p.Revision>=AdventureInitialPolicy.MaximumRevision-8||a.Revision>=AdventureInitialPolicy.MaximumRevision-8||s.LastCastSequence>=1_000_000)
            return Reply(id,false,"active_revision_capacity");
        int gasBefore=p.CombatResources!.Gas;
        // Source declares point1; missing percent is NOT a native default proof.
        // NEW finite profile explicitly supplies resolved percent0/reduction0.
        int cost=ActiveSkillArithmetic.GasCost(1,p.CombatResources.GasReductionSlot10e,0,gasBefore);
        if(cost>gasBefore)return Reply(id,false,"active_gas_insufficient");
        if(!OnlineSnapshotCapacity.CanAdmit(state,2*SnapshotReserveBytes)||!OnlineSnapshotCapacity.CanAdmitActiveSkill(state,2*SnapshotReserveBytes,s.Target.FetterCount==0?SnapshotReserveBytes:0))return Reply(id,false,"active_snapshot_capacity");
        // Finite-domain arithmetic preflight. No random state or authority writes.
        var parameters=PreparedLegacySource;
        _ = ActiveSkillArithmetic.ResolveFactor(100,t.Hp,state.ActiveSkillWorld!.RandomSeed,parameters.Damage.Coefficients.X);
        long now=Now;
        var cast=new StoredActiveCast{CastId=$"35-{id}-{s.Generation}-{request.CastSequence}",Intent=request with{RequestId=""},IntentSha256=fingerprint,
            AcceptedMs=now,ImpactAtMs=checked(now+ImpactDelayMs),CasterPosition=p.Position,GasBefore=gasBefore,GasAfter=gasBefore-Math.Max(cost,0)};
        p.CombatResources.Gas=cast.GasAfter;p.Revision++;a.Revision++;
        s.Revision++;s.LastCastSequence=request.CastSequence;s.PendingCastId=cast.CastId;s.CooldownUntilMs=checked(now+CooldownMs);
        s.Casts.Add(cast);while(s.Casts.Count>32)s.Casts.RemoveAt(0);
        Emit(s,cast,"Cast","casting",0,t.Hp,t.Hp,now);state.ActiveSkillWorld.Revision++;
        Commit();return Reply(id,true,IsSaved?"":"active_save_pending",cast.Events.ToArray());
    }
    // Explicit NEW conversion from our Q16 script-space authority to nominal
    // native units. This is not a recovered GS world/collision implementation.
    internal static bool InRange(AdventurePosition a,AdventurePosition t)
    {
        if(a.Map!=t.Map)return false;
        checked
        {
            long x=(a.XQ16-t.XQ16)*32/AdventurePosition.Scale,y=(a.YQ16-t.YQ16)*32/AdventurePosition.Scale;
            if(Math.Abs(x)>145||Math.Abs(y)>145)return false;
            int square=(int)(x*x+y*y);int distance=(int)Math.Sqrt((double)(float)square);
            return distance<=144;
        }
    }
    private ActiveSkillEvent Emit(StoredActiveSkillOwner s,StoredActiveCast cast,string kind,string lifecycle,int damage,int before,int after,long now)
    {
        var t=s.Target;
        var e=new ActiveSkillEvent(++s.LastEventId,cast.CastId,kind,35,35,1,11069,s.CharacterId,s.Generation,t.Id,t.Generation,
            s.Revision,lifecycle,now,damage,before,after,cast.GasBefore,cast.GasAfter,t.FetterCount,t.StateFlags,t.FetterDeadlineMs,Policy);
        s.Events.Add(e);while(s.Events.Count>128)s.Events.RemoveAt(0);
        cast.Events.Add(e);return e;
    }
    internal IReadOnlySet<uint> Tick()
    {
        // No source IO is permitted after checkpoint, expiry or owner mutation.
        if(state.ActiveSkills.Values.Any(s=>s is{Whole:null}))_ = PreparedLegacySource;
        HashSet<uint> changed=[];if(!Checkpoint())return changed;long now=Now;
        foreach(var (id,s) in state.ActiveSkills.OrderBy(x=>x.Key))
        {
            if(s.Whole is not null){if(wholeProposalContexts.ContainsKey(id))continue;if(TickWhole(id,s,now))changed.Add(id);continue;}
            var parameters=PreparedLegacySource;
            var t=s.Target;
            var expired=t.Fetters.Where(f=>f.DeadlineMs<=now).ToArray();
            if(expired.Length!=0)
            {
                s.Revision++;t.Revision++;
                foreach(var effect in expired)
                {
                    t.Fetters.Remove(effect);t.FetterCount=Math.Max(t.FetterCount-1,0);
                    if(t.FetterCount==0){t.StateFlags&=~2;t.FetterDeadlineMs=0;}
                    var source=s.Casts.Single(c=>c.CastId==effect.CastId);
                    Emit(s,source,"FetterExpired",t.Lifecycle,0,t.Hp,t.Hp,now);
                }
                changed.Add(id);
            }
            if(s.PendingCastId.Length==0)continue;
            var cast=s.Casts.Single(c=>c.CastId==s.PendingCastId);if(cast.ImpactAtMs>now)continue;
            s.Revision++;t.Revision++;s.PendingCastId="";
            var p=state.AdventurePlayers[id];
            if(ProfileCode(id).Length!=0||p.Position!=cast.CasterPosition||t.Lifecycle!="alive"||!InRange(p.Position,t.Position))
            {cast.Status="interrupted";Emit(s,cast,"Interrupted","interrupted",0,t.Hp,t.Hp,now);changed.Add(id);continue;}
            var world=state.ActiveSkillWorld!;cast.SeedBefore=world.RandomSeed;
            // NEW draw schedule, while each probability draw is the recovered LCG.
            cast.HitRate=TrainingArithmetic.HitRate(new(100,50,0,0,10,10,5,95));
            var hit=TrainingArithmetic.DrawProbability(world.RandomSeed,cast.HitRate.Value);world.RandomSeed=hit.NextSeed;cast.HitDraw=hit.Draw;
            if(!hit.Passed){cast.Status="miss";Emit(s,cast,"Miss","alive",0,t.Hp,t.Hp,now);}
            else
            {
                int attack=TrainingArithmetic.SampleAttack(new(100,100,0,0,AttackOverride.None));
                // Source damage_life P=(0*attack/100 +20*effectiveLevelDiff +0*level/100)*100/100+100.
                // QA actor/target are explicitly equal level12, hence levelDiff0.
                cast.FactorProbability=TrainingArithmetic.Probability(new(parameters.Damage.PA,parameters.Damage.PB,parameters.Damage.PC,parameters.Damage.PD,parameters.Damage.PX,attack,0,1));
                var factor=TrainingArithmetic.DrawProbability(world.RandomSeed,cast.FactorProbability.Value);world.RandomSeed=factor.NextSeed;cast.FactorDraw=factor.Draw;
                if(!factor.Passed){cast.Status="miss";Emit(s,cast,"Miss","alive",0,t.Hp,t.Hp,now);}
                else
                {
                    var damage=ActiveSkillArithmetic.ResolveFactor(attack,t.Hp,world.RandomSeed,parameters.Damage.Coefficients.X);world.RandomSeed=damage.NextSeed;cast.DamageTrace=damage;
                    t.Hp=damage.HpAfter;cast.Status="resolved";
                    Emit(s,cast,"Damage",t.Hp==0?"hp-zero":"alive",damage.Damage,damage.HpBefore,damage.HpAfter,now);
                    if(damage.Damage>0)Emit(s,cast,"Hurt",t.Hp==0?"hp-zero":"alive",damage.Damage,damage.HpBefore,damage.HpAfter,now);
                    // Source main stage state103 has P25. Native state admission
                    // order/resist remains unknown: this NEW host evaluates after
                    // damage using explicit fixture immunity0, even on lethal hit.
                    var fetter=TrainingArithmetic.DrawProbability(world.RandomSeed,parameters.FetterProbability);world.RandomSeed=fetter.NextSeed;cast.FetterDraw=fetter.Draw;
                    if(fetter.Passed&&t.Hp>0)
                    {
                        long deadline=checked(now+FetterDurationMs);t.Fetters.Add(new(cast.CastId,deadline));
                        t.FetterCount=Math.Max(checked(t.FetterCount+1),1);t.StateFlags|=2;t.FetterDeadlineMs=Math.Max(t.FetterDeadlineMs,deadline);
                        Emit(s,cast,"FetterApplied","alive",0,t.Hp,t.Hp,now);
                    }
                    if(t.Hp==0)
                    {
                        // NEW terminal policy with explicit no rewards/callbacks.
                        t.Lifecycle="dead";t.Fetters.Clear();t.FetterCount=0;t.StateFlags&=~2;t.FetterDeadlineMs=0;
                        Emit(s,cast,"Death","dead",0,0,0,now);
                    }
                }
            }
            cast.SeedAfter=world.RandomSeed;changed.Add(id);
        }
        if(changed.Count!=0){state.ActiveSkillWorld!.Revision++;Commit();}
        return changed;
    }
}
