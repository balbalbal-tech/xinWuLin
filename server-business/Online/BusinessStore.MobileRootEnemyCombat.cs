using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed record MobileRootEnemySnapshot(
    [property:JsonRequired] uint MapId,[property:JsonRequired] uint Uid,
    [property:JsonRequired] uint PrototypeId,[property:JsonRequired] uint ModelId,
    [property:JsonRequired] string SessionEpoch,[property:JsonRequired] long CreationGeneration,
    [property:JsonRequired] long Revision,[property:JsonRequired] int Hp,[property:JsonRequired] int MaxHp);
// Optional provenance of the independent NEW chase movement policy. Old null receipts retain stationary identity.
internal sealed record MobileRootEnemyChaseEvidence(
    [property:JsonRequired] string PolicyId,[property:JsonRequired] int Version,[property:JsonRequired] int PlanCount,
    [property:JsonRequired] long LastPlanCoreFrame,[property:JsonRequired] long StopCoreFrame,[property:JsonRequired] ulong StopCommandSequence,
    [property:JsonRequired] string NpcXBits,[property:JsonRequired] string NpcZBits,[property:JsonRequired] string TargetXBits,[property:JsonRequired] string TargetZBits,
    [property:JsonRequired] long TargetCreationGeneration,[property:JsonRequired] string TargetMovementSession);
internal sealed record MobileRootEnemyCounterReceipt(
    [property:JsonRequired] long Sequence,[property:JsonRequired] long CauseSequence,
    [property:JsonRequired] int FirstPositiveOrdinal,[property:JsonRequired] long AcceptedMs,
    [property:JsonRequired] int Attempt,[property:JsonRequired] long ElapsedMilliseconds,
    [property:JsonRequired] MobileRootEnemySnapshot Source,
    [property:JsonRequired] string SourceSha256,[property:JsonRequired] string ProfileSha256,
    [property:JsonRequired] int HpBefore,[property:JsonRequired] int HpAfter,[property:JsonRequired] int AppliedDamage,
    [property:JsonRequired] uint SeedBefore,[property:JsonRequired] MobileNpc701PracticeTrace Trace,
    [property:JsonRequired] long? DeathSequence,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] MobileRootEnemyChaseEvidence? Chase=null,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] MobileSelfSupportMitigation? SelfSupport=null,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] WuxiangCounterWitness? Wuxiang=null);
internal sealed record MobileRootEnemyDeathReceipt(
    [property:JsonRequired] long Sequence,[property:JsonRequired] long CounterSequence,
    [property:JsonRequired] long AcceptedMs,[property:JsonRequired] long AfterCastSequence,[property:JsonRequired] long? CancelledCastSequence,
    [property:JsonRequired] MobilePlayerLifeSnapshot Before,[property:JsonRequired] MobilePlayerLifeSnapshot After);
internal sealed record MobileRootEnemyReviveReceipt(
    [property:JsonRequired] long DeathSequence,[property:JsonRequired] int Method,[property:JsonRequired] long AcceptedMs,
    [property:JsonRequired] MobilePlayerLifeSnapshot Before,[property:JsonRequired] MobilePlayerLifeSnapshot After);
internal sealed record StoredMobileRootEnemyCombat(
    [property:JsonRequired] string PolicyId,[property:JsonRequired] int Version,
    [property:JsonRequired] uint CharacterId,[property:JsonRequired] int Generation,[property:JsonRequired] long Revision,
    [property:JsonRequired] uint InitialSeed,[property:JsonRequired] uint Seed,
    [property:JsonRequired] IReadOnlyList<MobileRootEnemyCounterReceipt> Counters,
    [property:JsonRequired] IReadOnlyList<MobileRootEnemyDeathReceipt> Deaths,
    [property:JsonRequired] IReadOnlyList<MobileRootEnemyReviveReceipt> Revives);

internal static class MobileRootEnemyCombatPolicy
{
    internal const int MaximumCounters=1024;
    internal const string DeathReason="root_enemy_player_death";
    internal static bool IsDead(StoredMobileMetric m)=>m.RootEnemyCombat is{} d&&d.Deaths is not null&&d.Revives is not null&&d.Deaths.Count==d.Revives.Count+1;
    internal static bool ValidHealth(StoredMobileMetric m,int hp,int maxHp)=>
        m.RootEnemyCombat is not{} d?hp>0&&hp<=maxHp:
        d.PolicyId==MobileBladeEnemyCombatContract.PolicyId&&d.Version==1&&d.CharacterId==m.CharacterId&&d.Generation==m.CharacterGeneration&&
        maxHp==MobileBladeEnemyCombatContract.MaximumHp&&(IsDead(m)?hp==0:hp>0&&hp<=maxHp);
    private static bool Same<T>(T a,T b)=>JsonSerializer.Serialize(a,BusinessStore.Json)==JsonSerializer.Serialize(b,BusinessStore.Json);
    private static MobilePlayerLifeSnapshot Capture(StoredMobileMetric m)=>MobilePlayerDeathPolicy.Capture(m);
    private static bool SameDead(MobilePlayerLifeSnapshot a,MobilePlayerLifeSnapshot b)=>
        (a with{Resources=b.Resources})==b&&a.Resources.Hp==b.Resources.Hp&&a.Resources.MaxHp==b.Resources.MaxHp&&
        a.Resources.Mp==b.Resources.Mp&&a.Resources.MaxMp==b.Resources.MaxMp&&a.Resources.Third==b.Resources.Third&&a.Resources.MaxThird==b.Resources.MaxThird;
    private static void Snapshot(MobilePlayerLifeSnapshot s)
    {
        if(s is null||s.Resources is not{} r||r.MaxHp!=105||r.Hp is <0 or >105||r.MaxMp!=110||r.Mp<0||r.Mp>r.MaxMp||
           r.MaxThird<1||r.Third<0||r.Third>r.MaxThird||
           s.WorldPolicy is not("new-mobile-owned-navmesh10025-portal25-8-radius2-v1" or "new-mobile-owned-navmesh10008-portal25-8-radius2-v1"))
            throw new InvalidDataException("root_enemy_life_snapshot");
        _=MobileMetricStorePolicy.Number(s.XBits);_=MobileMetricStorePolicy.Number(s.ZBits);
        if(!new Jianxia2.MobileMetric.MetricFacing(MobileMetricStorePolicy.Number(s.FacingXBits),MobileMetricStorePolicy.Number(s.FacingZBits)).IsValid)
            throw new InvalidDataException("root_enemy_life_facing");
    }
    private static StoredMobileBladeRootImpact Cause(OnlineState state,uint id,long sequence,int ordinal,MobileRootEnemySnapshot source)
    {
        var root=state.MobileTumoCasts?.GetValueOrDefault(id)?.Casts.SingleOrDefault(c=>c.Sequence==sequence);
        var impact=MobileBladeRootCombatPolicy.ImpactAt(root,ordinal);
        if(root is null||impact is null||impact.Trace.Damage<=0||impact.Trace.HpAfter<=0||MobileBladeRootCombatPolicy.FirstPositiveBefore(root,ordinal)||
           source is null||source.MapId!=8||source.Uid!=28732||source.PrototypeId!=1183||source.ModelId!=4058||
           source.SessionEpoch!=impact.TargetSessionEpoch||!MobileBladeRootCombatPolicy.IsEpoch(source.SessionEpoch)||
           source.CreationGeneration!=impact.TargetCreation||source.Revision<impact.TargetRevision||source.Hp<1||source.Hp>source.MaxHp||
           source.MaxHp!=impact.MaximumHp||impact.TargetUid!=source.Uid||impact.MapId!=source.MapId)
            throw new InvalidDataException("root_enemy_actual_positive_cause");
        return impact;
    }
    private static void ValidateChase(MobileRootEnemyChaseEvidence? chase,MobileRootEnemyCounterReceipt? previous,bool sameCause)
    {
        if(chase is null)
        {
            if(sameCause&&previous?.Chase is not null)throw new InvalidDataException("root_enemy_chase_downgrade");
            return;
        }
        if(chase.PolicyId!=MobileBladeEnemyChaseContract.PolicyId||chase.Version!=MobileBladeEnemyChaseContract.PolicyVersion||
           chase.PlanCount<1||chase.PlanCount>MobileBladeEnemyChaseContract.MaximumPlans||chase.LastPlanCoreFrame<1||
           chase.StopCoreFrame<chase.LastPlanCoreFrame||chase.StopCommandSequence==0||chase.TargetCreationGeneration<1||
           !MobileBladeObserverContract.IsEpoch(chase.TargetMovementSession))
            throw new InvalidDataException("root_enemy_chase_evidence");
        double dx=MobileMetricStorePolicy.Number(chase.NpcXBits)-MobileMetricStorePolicy.Number(chase.TargetXBits);
        double dz=MobileMetricStorePolicy.Number(chase.NpcZBits)-MobileMetricStorePolicy.Number(chase.TargetZBits);
        double distanceSquared=dx*dx+dz*dz;
        if(!double.IsFinite(distanceSquared)||distanceSquared>MobileBladeEnemyChaseContract.RangeMetres*MobileBladeEnemyChaseContract.RangeMetres)
            throw new InvalidDataException("root_enemy_chase_counter_range");
        if(sameCause&&previous?.Chase is{} prior&&
           (chase.TargetCreationGeneration!=prior.TargetCreationGeneration||chase.TargetMovementSession!=prior.TargetMovementSession||
            chase.PlanCount<prior.PlanCount||chase.StopCoreFrame<prior.StopCoreFrame||chase.StopCommandSequence<prior.StopCommandSequence||
            (chase.PlanCount==prior.PlanCount?chase.LastPlanCoreFrame!=prior.LastPlanCoreFrame:
             chase.LastPlanCoreFrame-prior.LastPlanCoreFrame<MobileBladeEnemyChaseContract.ReplanCoreFrames||chase.StopCommandSequence<=prior.StopCommandSequence)))
            throw new InvalidDataException("root_enemy_chase_identity_or_progress");
    }
    internal static void Validate(OnlineState state)
    {
        foreach(var (id,m) in state.MobileMetricRecords)
        {
            if(m?.RootEnemyCombat is not{} d)continue;
            if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||d.PolicyId!=MobileBladeEnemyCombatContract.PolicyId||d.Version!=1||
               d.CharacterId!=id||d.Generation!=m.CharacterGeneration||!state.AdventurePlayers.TryGetValue(id,out var p)||p.CharacterGeneration!=d.Generation||
               d.Counters is not{Count:>=1 and <=MaximumCounters}||d.Deaths is null||d.Revives is null||d.Revives.Count>d.Deaths.Count||
               d.Deaths.Count-d.Revives.Count>1||d.Revision!=1L+d.Counters.Count+d.Revives.Count||!ValidHealth(m,p.Hp,p.MaxHp)||
               m.Resources.Hp!=p.Hp||m.Resources.MaxHp!=p.MaxHp||m.PracticeSkill is not null||m.PlayerDeath is not null||m.Retaliations is not null)
                throw new InvalidDataException("root_enemy_ledger_owner");
            uint seed=d.InitialSeed;long priorTime=0,priorCause=0;int attempt=0;long elapsed=0;MobileRootEnemyCounterReceipt? previous=null;
            foreach(var r in d.Counters)
            {
                if(r is null)throw new InvalidDataException("root_enemy_counter_null");
                var impact=Cause(state,id,r.CauseSequence,r.FirstPositiveOrdinal,r.Source);
                ValidateChase(r.Chase,previous,r.CauseSequence==priorCause);
                if(r.CauseSequence!=priorCause){attempt=0;elapsed=0;}
                if(r.Sequence<1||r.Sequence>d.Counters.Count||!ReferenceEquals(r,d.Counters[checked((int)r.Sequence-1)])||
                   r.CauseSequence<priorCause||r.AcceptedMs<priorTime||r.AcceptedMs<impact.ResolvedMs||
                   r.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-40000||
                   r.Attempt!=attempt+1||r.Attempt>32||r.ElapsedMilliseconds<elapsed+1000||r.ElapsedMilliseconds>40000||
                   r.SourceSha256!=MobileNpc701RootSource.SourceSha256||r.ProfileSha256!=(r.Chase is null?MobileNpc701RootSource.ProfileSha256:MobileNpc701RootSource.ChaseProfileSha256)||
                   r.HpBefore is <1 or >105||r.HpAfter<0||r.HpAfter>r.HpBefore||r.SeedBefore!=seed)
                    throw new InvalidDataException("root_enemy_counter_identity");
                var trace=MobileNpc701RootSource.Resolve(r.HpBefore,seed);
                int applied=trace.RawDamage;
                if(r.SelfSupport is{} support)
                {
                    MobileSelfSupportLedger.ValidateMitigation(m.SelfSupport,support,r.AcceptedMs,trace.RawDamage,support.AppliedDamage);
                    if(support.DeathCount!=d.Deaths.Count(x=>x.CounterSequence<r.Sequence))throw new InvalidDataException("support_death_scope");
                    applied=support.AppliedDamage;
                }
                if(r.Wuxiang is{} shield)
                {
                    MobileWuxiangStorePolicy.ValidateCounter(m,r,d.Deaths.Count(x=>x.CounterSequence<r.Sequence));
                    applied=shield.AppliedDamage;
                }
                if(!Same(trace,r.Trace)||r.AppliedDamage!=applied||r.HpAfter!=r.HpBefore-applied||
                   (r.HpAfter==0?r.DeathSequence is null||d.Deaths.Count(x=>x.Sequence==r.DeathSequence&&x.CounterSequence==r.Sequence)!=1:r.DeathSequence is not null))
                    throw new InvalidDataException("root_enemy_counter_replay");
                seed=trace.NextSeed;priorTime=r.AcceptedMs;priorCause=r.CauseSequence;attempt=r.Attempt;elapsed=r.ElapsedMilliseconds;previous=r;
            }
            if(seed!=d.Seed)throw new InvalidDataException("root_enemy_rng_tail");
            long priorCounter=0,lifeTime=0;
            for(int i=0;i<d.Deaths.Count;i++)
            {
                var death=d.Deaths[i]??throw new InvalidDataException("root_enemy_death_null");Snapshot(death.Before);Snapshot(death.After);
                var counter=d.Counters.SingleOrDefault(c=>c.Sequence==death.CounterSequence);
                if(death.Sequence!=i+1||death.CounterSequence<=priorCounter||death.AcceptedMs<lifeTime||counter is null||
                   counter.DeathSequence!=death.Sequence||counter.AcceptedMs!=death.AcceptedMs||counter.HpAfter!=0||
                   death.AfterCastSequence<counter.CauseSequence||death.AfterCastSequence>state.MobileTumoCasts![id].Casts.Count||
                   death.Before.Resources.Hp!=counter.HpBefore||death.After!=(death.Before with{Resources=death.Before.Resources with{Hp=0}}))
                    throw new InvalidDataException("root_enemy_death_cause");
                if(death.CancelledCastSequence is{} cancelled)
                {
                    var cast=state.MobileTumoCasts![id].Casts.SingleOrDefault(c=>c.Sequence==cancelled);
                    if(cancelled!=death.AfterCastSequence||cast is null||cast.Status!="cancelled"||cast.Reason!=DeathReason||cast.EndedMs!=Math.Max(death.AcceptedMs,cast.AcceptedMs))
                        throw new InvalidDataException("root_enemy_death_cancel");
                }
                if(i<d.Revives.Count)
                {
                    var revive=d.Revives[i]??throw new InvalidDataException("root_enemy_revive_null");Snapshot(revive.Before);Snapshot(revive.After);
                    if(revive.DeathSequence!=death.Sequence||revive.Method!=2||revive.AcceptedMs<death.AcceptedMs||
                       revive.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-40000||!SameDead(revive.Before,death.After)||
                       revive.After!=(revive.Before with{Resources=revive.Before.Resources with{Hp=53}}))
                        throw new InvalidDataException("root_enemy_revive_receipt");
                    lifeTime=revive.AcceptedMs;
                    if(d.Counters.Any(c=>c.Sequence>death.CounterSequence&&(c.AcceptedMs<revive.AcceptedMs||c.CauseSequence<=death.AfterCastSequence||
                       Cause(state,id,c.CauseSequence,c.FirstPositiveOrdinal,c.Source).ResolvedMs<revive.AcceptedMs))||
                       state.MobileTumoCasts![id].Casts.Any(c=>c.Sequence>death.AfterCastSequence&&c.AcceptedMs<revive.AcceptedMs))
                        throw new InvalidDataException("root_enemy_counter_while_dead");
                }
                else if(d.Counters[^1].Sequence!=death.CounterSequence)throw new InvalidDataException("root_enemy_counter_after_death");
                priorCounter=death.CounterSequence;
            }
            if(IsDead(m)&&(!SameDead(Capture(m),d.Deaths[^1].After)||state.MobileTumoCasts![id].Casts.Count!=d.Deaths[^1].AfterCastSequence||state.MobileTumoCasts![id].Casts.LastOrDefault()?.Status=="pending"))
                throw new InvalidDataException("root_enemy_dead_state_changed");
        }
    }
    private static StoredMobileMetric Require(OnlineState next,uint id,int generation,long now)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(next)||!next.MobileMetricRecords.TryGetValue(id,out var m)||
           m.CharacterGeneration!=generation||!next.AdventurePlayers.TryGetValue(id,out var p)||p.CharacterGeneration!=generation||
           m.Resources.Hp!=p.Hp||m.Resources.MaxHp!=105||p.MaxHp!=105||now<0||now>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-40000)
            throw new InvalidOperationException("root_enemy_owner");
        Validate(next);return m;
    }
    internal static MobileRootEnemyCounterReceipt StageCounter(OnlineState next,uint id,int generation,long now,long causeSequence,int firstPositiveOrdinal,
        MobileRootEnemySnapshot source,uint seed,int actualHp,int maxHp,long engagementElapsedMs,MobileRootEnemyChaseEvidence? chase=null,MobileSelfSupportMitigation? support=null,WuxiangContext? shieldContext=null)
    {
        var m=Require(next,id,generation,now);
        if(IsDead(m)||actualHp is <1 or >105||maxHp!=105||m.Resources.Hp!=actualHp)
            throw new InvalidOperationException("root_enemy_expected_alive_health");
        var impact=Cause(next,id,causeSequence,firstPositiveOrdinal,source);
        var d=m.RootEnemyCombat??new(MobileBladeEnemyCombatContract.PolicyId,1,id,generation,1,seed,seed,[],[],[]);
        var prior=d.Counters.LastOrDefault();bool same=prior?.CauseSequence==causeSequence;
        ValidateChase(chase,prior,same);
        int attempt=same?checked(prior!.Attempt+1):1;long elapsed=same?prior!.ElapsedMilliseconds:0;
        if(d.Counters.Count>=MaximumCounters||seed!=d.Seed||causeSequence<(prior?.CauseSequence??0)||now<(prior?.AcceptedMs??0)||now<impact.ResolvedMs||
           attempt>32||engagementElapsedMs<elapsed+1000||engagementElapsedMs>40000||
           d.Revives.Count>0&&(now<d.Revives[^1].AcceptedMs||causeSequence<=d.Deaths[^1].AfterCastSequence||impact.ResolvedMs<d.Revives[^1].AcceptedMs))
            throw new InvalidOperationException("root_enemy_counter_clock_capacity_or_seed");
        var trace=MobileNpc701RootSource.Resolve(actualHp,seed);int applied=trace.RawDamage;
        if(support is not null)
        {
            MobileSelfSupportLedger.ValidateMitigation(m.SelfSupport,support,now,trace.RawDamage,support.AppliedDamage);
            if(support.DeathCount!=d.Deaths.Count)throw new InvalidOperationException("support_death_scope");
            applied=support.AppliedDamage;
        }
        var shield=shieldContext is null?null:MobileWuxiangStorePolicy.ProposeCounter(next,id,shieldContext,now,
            d.Counters.Count+1L,causeSequence,firstPositiveOrdinal,source,seed,actualHp,engagementElapsedMs,chase,trace.RawDamage);
        if(shield is not null)
        {
            if(shield.Replay||support is not null||shield.Witness is null||shield.Before!=MobileWuxiangStorePolicy.Resources(m))
                throw new InvalidOperationException("wuxiang_counter_exclusive_proposal");
            applied=shield.Witness.AppliedDamage;
            next.MobileMetricRecords[id]=m with{Wuxiang=shield.Ledger};
        }
        int after=actualHp-applied;
        long? deathSequence=after==0?d.Deaths.Count+1L:null;
        int increments=after==0&&next.MobileTumoCasts![id].Casts.LastOrDefault() is{Status:"pending"}?2:1;
        if(m.Revision>AdventureInitialPolicy.MaximumRevision-increments||next.AdventurePlayers[id].Revision>AdventureInitialPolicy.MaximumRevision-increments||next.Gameplay.Actors[id].Revision==long.MaxValue)
            throw new InvalidOperationException("root_enemy_revision_capacity");
        var receipt=new MobileRootEnemyCounterReceipt(d.Counters.Count+1L,causeSequence,firstPositiveOrdinal,now,attempt,engagementElapsedMs,source,
            MobileNpc701RootSource.SourceSha256,chase is null?MobileNpc701RootSource.ProfileSha256:MobileNpc701RootSource.ChaseProfileSha256,actualHp,after,applied,seed,trace,deathSequence,chase,support,shield?.Witness);
        var deaths=d.Deaths;
        if(after==0)
        {
            var before=Capture(m);long? cancelled=null;
            if(next.MobileTumoCasts![id].Casts.LastOrDefault() is{Status:"pending"} pending)
            {MobileTumoDemoPolicy.StageEnd(next,id,pending.Sequence,Math.Max(now,pending.AcceptedMs),true,DeathReason);cancelled=pending.Sequence;}
            deaths=[..deaths,new MobileRootEnemyDeathReceipt(deathSequence!.Value,receipt.Sequence,now,next.MobileTumoCasts![id].Casts.Count,cancelled,before,before with{Resources=before.Resources with{Hp=0}})];
        }
        var updated=d with{Revision=checked(d.Revision+1),Seed=trace.NextSeed,Counters=[..d.Counters,receipt],Deaths=deaths};
        Publish(next,id,updated,after);
        if(shield is not null)MobileWuxiangStorePolicy.Validate(next);
        if(after==0&&next.MobileMetricRecords[id].SelfSupport?.Casts.LastOrDefault() is{Status:"pending"} self)
            MobileSelfSupportPolicy.StageEnd(next,id,self.Sequence,Math.Max(now,self.AcceptedMs),"death");
        return receipt;
    }
    internal static MobileRootEnemyReviveReceipt StageRevive(OnlineState next,uint id,int generation,long now,long deathSequence,int method=2)
    {
        var m=Require(next,id,generation,now);var d=m.RootEnemyCombat;
        if(d is null||!IsDead(m)||d.Deaths[^1].Sequence!=deathSequence||method!=2||now<d.Deaths[^1].AcceptedMs)
            throw new InvalidOperationException("root_enemy_revive_expected_death");
        var before=Capture(m);var receipt=new MobileRootEnemyReviveReceipt(deathSequence,method,now,before,before with{Resources=before.Resources with{Hp=53}});
        Publish(next,id,d with{Revision=checked(d.Revision+1),Revives=[..d.Revives,receipt]},53);return receipt;
    }
    private static void Publish(OnlineState next,uint id,StoredMobileRootEnemyCombat ledger,int hp)
    {
        var m=next.MobileMetricRecords[id];var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];
        if(m.Revision>=AdventureInitialPolicy.MaximumRevision||p.Revision>=AdventureInitialPolicy.MaximumRevision||a.Revision==long.MaxValue)
            throw new InvalidOperationException("root_enemy_revision_capacity");
        next.MobileMetricRecords[id]=m with{Revision=checked(m.Revision+1),Resources=m.Resources with{Hp=hp},RootEnemyCombat=ledger};
        p.Hp=hp;p.Revision++;a.Revision++;
    }
}
