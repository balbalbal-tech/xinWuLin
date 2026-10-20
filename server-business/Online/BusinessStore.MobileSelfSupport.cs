using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;

internal static class MobileSelfSupportPolicy
{
    internal static StoredMobileSelfSupport? Find(OnlineState state,uint id)=>state.MobileMetricRecords.GetValueOrDefault(id)?.SelfSupport;
    internal static long Deaths(OnlineState state,uint id)=>state.MobileMetricRecords[id].RootEnemyCombat?.Deaths.Count??0;
    internal static void Validate(OnlineState state)
    {
        foreach(var(id,m) in state.MobileMetricRecords)
        {
            if(m.SelfSupport is not{} s)continue;
            if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||!state.AdventurePlayers.TryGetValue(id,out var p)||p.CharacterGeneration!=m.CharacterGeneration)
                throw new InvalidDataException("support_owner_domain");
            MobileSelfSupportLedger.Validate(s,id,p.CharacterGeneration);
            foreach(var c in s.Casts)
                if(c.AcceptedMs<p.CreatedUtc.ToUnixTimeMilliseconds()||c.PlayerRevision>p.Revision||c.ActorRevision>state.Gameplay.Actors[id].Revision||c.MetricRevision>m.Revision||
                    c.DeathCount>Deaths(state,id))throw new InvalidDataException("support_owner_revision");
        }
    }
    internal static MobileSelfSupportCast StageAccept(OnlineState next,uint id,int generation,string operation,string hash,uint serial,
        long now,string session,int map,int mp,int maxMp)
    {
        Validate(next);
        if(!MobileBladeRootCombatPolicy.WorldEnabled(next)||!MobileTumoDemoPolicy.Eligible(next,id)||!next.MobileMetricRecords.TryGetValue(id,out var m)||m.CharacterGeneration!=generation||
            !next.AdventurePlayers.TryGetValue(id,out var p)||p.CharacterGeneration!=generation||!MobileSelfSupportLedger.Session(session)||!MobileSelfSupportLedger.Token(operation)||!MobileSelfSupportLedger.Token(hash)||serial==0||
            MobileMetricStorePolicy.MapOf(m).MobileMapId!=map||map is not(25 or 8))throw new InvalidOperationException("support_owner_scope");
        var owner=m.SelfSupport??new(MobileSelfSupportContract.PolicyId,MobileSelfSupportContract.SourceRowSha256,id,generation,[]);
        if(owner.Casts.SingleOrDefault(c=>c.OperationId==operation) is{} replay)
        {if(replay.RequestHash!=hash)throw new InvalidOperationException("support_replay_conflict");return replay;}
        if(MobileWuxiangLedger.BlocksOtherSupport(m.Wuxiang,now,session,map,Deaths(next,id)))
            throw new InvalidOperationException("support_wuxiang_busy");
        if(p.Hp<=0||m.Resources.Hp<=0||MobileRootEnemyCombatPolicy.IsDead(m))throw new InvalidOperationException("support_dead");
        if(owner.Casts.Count>=MobileSelfSupportContract.MaximumCasts||owner.Casts.LastOrDefault()?.Status=="pending"||next.MobileTumoCasts![id].Casts.LastOrDefault()?.Status=="pending")throw new InvalidOperationException("support_busy");
        if(!MobileSelfSupportContract.WeaponAllowed(MobileTumoEquipmentPolicy.View(next,id)))throw new InvalidOperationException("support_real_blade_required");
        if(now<MobileSelfSupportLedger.ReadyAt(owner)||now<MobileTumoDemoPolicy.MaximumAcceptedMs(next,id)||now<p.CreatedUtc.ToUnixTimeMilliseconds()||now>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-MobileSelfSupportContract.CooldownMs)
            throw new InvalidOperationException("support_cooldown_or_clock");
        if(mp<MobileSelfSupportContract.ManaCost||m.Resources.Mp!=mp||m.Resources.MaxMp!=maxMp||maxMp!=110)throw new InvalidOperationException("support_mana");
        var a=next.Gameplay.Actors[id];
        if(p.Revision>=AdventureInitialPolicy.MaximumRevision||m.Revision>=AdventureInitialPolicy.MaximumRevision||a.Revision==long.MaxValue)throw new InvalidOperationException("support_revision_capacity");
        var receipt=new MobileSelfSupportCast(owner.Casts.Count+1L,serial,operation,hash,session,map,now,Deaths(next,id),mp,mp-MobileSelfSupportContract.ManaCost,maxMp,
            p.Revision+1,a.Revision+1,m.Revision+1,"pending",null,"");
        p.Revision++;a.Revision++;
        next.MobileMetricRecords[id]=m with{Revision=m.Revision+1,Resources=m.Resources with{Mp=receipt.MpAfter},SelfSupport=owner with{Casts=[..owner.Casts,receipt]}};
        return receipt;
    }
    internal static MobileSelfSupportCast StageEnd(OnlineState next,uint id,long sequence,long now,string reason)
    {
        var m=next.MobileMetricRecords[id];var owner=m.SelfSupport??throw new InvalidOperationException("support_owner_missing");
        var c=owner.Casts.Last();
        if(c.Sequence!=sequence||c.Status!="pending"||now<c.AcceptedMs)throw new InvalidOperationException("support_end_stale");
        var p=next.AdventurePlayers[id];
        if(p.Revision>=AdventureInitialPolicy.MaximumRevision||m.Revision>=AdventureInitialPolicy.MaximumRevision)throw new InvalidOperationException("support_revision_capacity");
        if(reason!="completed")now=MobileSelfSupportLedger.CancellationEndedMs(c,now,
            m.RootEnemyCombat?.Counters.Select(r=>r.SelfSupport)??Enumerable.Empty<MobileSelfSupportMitigation?>());
        var ended=c with{Status=reason=="completed"?"completed":"cancelled",EndedMs=now,Reason=reason};
        p.Revision++;
        next.MobileMetricRecords[id]=m with{Revision=m.Revision+1,SelfSupport=owner with{Casts=[..owner.Casts.Take(owner.Casts.Count-1),ended]}};
        Validate(next);return ended;
    }
}
