using Jianxia2.BusinessHost.ActiveSkills;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal static class MobileWuxiangStorePolicy
{
    internal static WuxiangResources Resources(StoredMobileMetric m)=>new(m.Revision,m.Resources.Hp,m.Resources.Mp);
    internal static void Validate(OnlineState state)
    {
        foreach(var(id,m) in state.MobileMetricRecords)
        {
            if(m.Wuxiang is not{} ledger)continue;
            MobileWuxiangLedger.Validate(ledger);
            if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||ledger.Character!=id||ledger.Generation!=m.CharacterGeneration||
                !state.AdventurePlayers.TryGetValue(id,out var p)||p.CharacterGeneration!=ledger.Generation||
                p.Hp!=m.Resources.Hp||p.MaxHp!=105||m.Resources.MaxHp!=105||m.Resources.MaxMp!=110)
                throw new InvalidDataException("wuxiang_persistent_owner");
            int witnesses=0;
            foreach(var c in ledger.Casts)
            {
                WuxiangSnapshotProducer.ValidateHistorical(state,id,c.Inputs);
                if(c.AcceptedMs<p.CreatedUtc.ToUnixTimeMilliseconds()||c.Scope.DeathEpoch>(m.RootEnemyCombat?.Deaths.Count??0)||
                    MobileWuxiangLedger.TailRevision(c)>m.Revision)
                    throw new InvalidDataException("wuxiang_persistent_revision");
                foreach(var w in c.Counters)
                {
                    var counter=m.RootEnemyCombat?.Counters.SingleOrDefault(r=>r.Sequence==w.CounterSequence)
                        ??throw new InvalidDataException("wuxiang_missing_actual_counter");
                    ValidateCounter(m,counter,m.RootEnemyCombat!.Deaths.Count(x=>x.CounterSequence<counter.Sequence));
                    if(!Same(counter.Wuxiang,w))throw new InvalidDataException("wuxiang_counter_bijection");
                    witnesses++;
                }
            }
            if(witnesses!=(m.RootEnemyCombat?.Counters.Count(r=>r.Wuxiang is not null)??0))
                throw new InvalidDataException("wuxiang_orphan_counter");
        }
    }
    private static bool Same<T>(T a,T b)=>JsonSerializer.Serialize(a,BusinessStore.Json)==JsonSerializer.Serialize(b,BusinessStore.Json);
    internal static string CounterHash(long sequence,long cause,int ordinal,long now,MobileRootEnemySnapshot source,uint seed,int hp,
        long elapsed,MobileRootEnemyChaseEvidence? chase,int raw)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new{
            Policy=MobileWuxiangContract.CounterDomain,Sequence=sequence,Cause=cause,Ordinal=ordinal,Time=now,Source=source,
            Seed=seed,Hp=hp,Elapsed=elapsed,Chase=chase,Raw=raw
        },BusinessStore.Json))).ToLowerInvariant();
    internal static void ValidateCounter(StoredMobileMetric m,MobileRootEnemyCounterReceipt r,int deathEpoch)
    {
        var w=r.Wuxiang??throw new InvalidDataException("wuxiang_counter_witness_required");
        var ledger=m.Wuxiang??throw new InvalidDataException("wuxiang_counter_ledger_required");
        MobileWuxiangLedger.Validate(ledger);
        var cast=ledger.Casts.SingleOrDefault(x=>x.Sequence==w.CastSequence)
            ??throw new InvalidDataException("wuxiang_counter_cast_required");
        var trace=MobileNpc701RootSource.Resolve(r.HpBefore,r.SeedBefore);
        if(r.SelfSupport is not null||w.CounterSequence!=r.Sequence||w.Domain!=MobileWuxiangContract.CounterDomain||
            !cast.Counters.Any(x=>Same(x,w))||cast.Scope.DeathEpoch!=deathEpoch||
            cast.Scope.Character!=m.CharacterId||cast.Scope.Generation!=m.CharacterGeneration||
            w.AtMs!=r.AcceptedMs||w.RawDamage!=trace.RawDamage||w.Before.Hp!=r.HpBefore||w.After.Hp!=r.HpAfter||
            w.AppliedDamage!=r.AppliedDamage||w.After.Revision>m.Revision||
            w.CounterHash!=CounterHash(r.Sequence,r.CauseSequence,r.FirstPositiveOrdinal,r.AcceptedMs,r.Source,r.SeedBefore,r.HpBefore,r.ElapsedMilliseconds,r.Chase,trace.RawDamage))
            throw new InvalidDataException("wuxiang_actual_counter_mismatch");
    }
    private static StoredMobileMetric Require(OnlineState state,uint id,WuxiangContext c,bool requireEquipped=true)
    {
        Validate(state);
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||!state.MobileMetricRecords.TryGetValue(id,out var m)||
            !state.AdventurePlayers.TryGetValue(id,out var p)||!state.Gameplay.Actors.TryGetValue(id,out var a)||
            c.Scope.Character!=id||c.Scope.Generation!=p.CharacterGeneration||m.CharacterGeneration!=p.CharacterGeneration||
            c.Scope.Map!=MobileMetricStorePolicy.MapOf(m).MobileMapId||c.Scope.DeathEpoch!=(m.RootEnemyCombat?.Deaths.Count??0)||
            c.Resources!=Resources(m)||p.Hp!=m.Resources.Hp||p.MaxHp!=105||m.Resources.MaxHp!=105||m.Resources.MaxMp!=110||
            p.Revision>=AdventureInitialPolicy.MaximumRevision||m.Revision>=AdventureInitialPolicy.MaximumRevision||a.Revision==long.MaxValue)
            throw new InvalidOperationException("wuxiang_persistent_context_changed");
        if(requireEquipped&&WuxiangSnapshotProducer.FromOwner(state,id,1).Inputs!=c.Inputs)
            throw new InvalidOperationException("wuxiang_persistent_current_source");
        return m;
    }
    internal static WuxiangTransition StageBegin(OnlineState next,uint id,WuxiangContext c,WuxiangRequest r)
    {
        var m=Require(next,id,c);
        if(next.MobileTumoCasts![id].Casts.LastOrDefault()?.Status=="pending"||
            m.SelfSupport?.Casts.LastOrDefault() is{} support&&(support.Status=="pending"||
                MobileSelfSupportLedger.Active(support,r.NowMs,c.Scope.Session,c.Scope.Map,checked((int)c.Scope.DeathEpoch))))
            throw new InvalidOperationException("wuxiang_other_cast_or_jinzhong");
        return Stage(next,id,m,MobileWuxiangLedger.Begin(m.Wuxiang,c,r));
    }
    internal static WuxiangTransition StageActivate(OnlineState next,uint id,long sequence,WuxiangContext c,long now)
    {var m=Require(next,id,c);return Stage(next,id,m,MobileWuxiangLedger.Activate(m.Wuxiang??throw new InvalidOperationException("wuxiang_missing_ledger"),sequence,c,now));}
    internal static WuxiangTransition StageEnd(OnlineState next,uint id,long sequence,WuxiangContext c,long now,string reason)
    {var m=Require(next,id,c,false);return Stage(next,id,m,MobileWuxiangLedger.End(m.Wuxiang??throw new InvalidOperationException("wuxiang_missing_ledger"),sequence,c,now,reason));}
    // Called only from the already validated actual StageCounter. This returns
    // a proposal without incrementing resources; that counter's Publish owns the
    // sole durable revision/HP change and atomically attaches this ledger.
    internal static WuxiangTransition? ProposeCounter(OnlineState state,uint id,WuxiangContext c,long now,
        long sequence,long cause,int ordinal,MobileRootEnemySnapshot source,uint seed,int hp,long elapsed,
        MobileRootEnemyChaseEvidence? chase,int raw)
    {
        var m=Require(state,id,c);
        if(m.Wuxiang?.Casts.LastOrDefault() is not{} cast)return null;
        if(hp!=m.Resources.Hp)throw new InvalidOperationException("wuxiang_counter_actual_hp");
        return MobileWuxiangLedger.Absorb(m.Wuxiang,cast.Sequence,c,now,sequence,
            CounterHash(sequence,cause,ordinal,now,source,seed,hp,elapsed,chase,raw),MobileWuxiangContract.CounterDomain,raw);
    }
    private static WuxiangTransition Stage(OnlineState next,uint id,StoredMobileMetric before,WuxiangTransition t)
    {
        if(t.Replay)return t;
        if(t.Before!=Resources(before)||t.After.Revision!=before.Revision+1||t.Witness is not null)
            throw new InvalidDataException("wuxiang_persistent_transition_revision");
        var p=next.AdventurePlayers[id];p.Hp=t.After.Hp;p.Revision=checked(p.Revision+1);
        next.Gameplay.Actors[id].Revision=checked(next.Gameplay.Actors[id].Revision+1);
        next.MobileMetricRecords[id]=before with{Revision=t.After.Revision,Wuxiang=t.Ledger,
            Resources=before.Resources with{Hp=t.After.Hp,Mp=t.After.Mp}};
        Validate(next);return t;
    }
}
internal sealed partial class BusinessStore
{
    // Counter commits use existing CommitRootEnemy, whose publication includes
    // the same metric. This named adapter is only accept/activate/terminal.
    internal void CommitMobileWuxiangProposal(uint id,OnlineState proposal,WuxiangTransition t,
        Action validateRuntime,Action applyRuntime)
    {
        ArgumentNullException.ThrowIfNull(validateRuntime);ArgumentNullException.ThrowIfNull(applyRuntime);
        if(t.Replay||t.Witness is not null)throw new InvalidOperationException("wuxiang_proposal_has_no_commit_capability");
        if(!MobileTumoDemoEnabled||!MobileBladeRootCombatPolicy.WorldEnabled(State)||
            HasPreparedWholeHold||WholeTransitionUnpublished||WholeTransitionReplacementAttempted||
            !State.MobileMetricRecords.TryGetValue(id,out var old)||MobileWuxiangStorePolicy.Resources(old)!=t.Before||
            !proposal.MobileMetricRecords.TryGetValue(id,out var staged)||MobileWuxiangStorePolicy.Resources(staged)!=t.After||
            staged.Wuxiang!=t.Ledger||t.Ledger.Character!=id)
            throw new InvalidOperationException("wuxiang_commit_current_owner_required");
        MobileWuxiangStorePolicy.Validate(proposal);Validate(proposal);
        string before=PreparedWholeTransition.Fingerprint(State);
        var player=State.AdventurePlayers[id];var actor=State.Gameplay.Actors[id];
        var nextPlayer=proposal.AdventurePlayers[id];long nextActorRevision=proposal.Gameplay.Actors[id].Revision;
        void ValidateOwner()
        {
            if(!ReferenceEquals(State.MobileMetricRecords[id],old)||!ReferenceEquals(State.AdventurePlayers[id],player)||
                !ReferenceEquals(State.Gameplay.Actors[id],actor))throw new InvalidOperationException("wuxiang_commit_owner_replaced");
            validateRuntime();
        }
        try
        {
            WritePreparedWholeTransition(proposal,before,ValidateOwner);
            applyRuntime();
            State.MobileMetricRecords[id]=staged;player.Hp=nextPlayer.Hp;player.Revision=nextPlayer.Revision;actor.Revision=nextActorRevision;
            CompletePreparedWholePublication();
        }
        catch(Exception e)
        {
            if(WholeTransitionReplacementAttempted||WholeTransitionUnpublished)
            {LatchWholeTransitionRecoveryRequired();throw new InvalidOperationException("wuxiang_cold_reload_required",e);}
            CompletePreparedWholePublication();throw;
        }
    }
}
