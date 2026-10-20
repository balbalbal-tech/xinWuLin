using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

[Flags]
internal enum WuxiangBusy { None=0, Attack=1, Medicine=2, Jinzhong=4, Recovery=8, OtherShield=16 }
internal enum WuxiangPhase { Pending=1, Active=2, Ended=3 }
internal sealed record WuxiangScope(
    [property:JsonRequired] uint Character,[property:JsonRequired] int Generation,
    [property:JsonRequired] string Session,[property:JsonRequired] int Map,
    [property:JsonRequired] long Epoch,[property:JsonRequired] long DeathEpoch);
internal sealed record WuxiangResources(
    [property:JsonRequired] long Revision,[property:JsonRequired] int Hp,[property:JsonRequired] int Mp);
// A serialized source stamp is evidence, not authority. The Host must capture it
// from the real owner and revalidate that owner immediately before wholeCommit.
internal sealed record WuxiangInputs(
    [property:JsonRequired] int CharacterLevel,[property:JsonRequired] int Route,
    [property:JsonRequired] int Vitality,[property:JsonRequired] ulong WeaponGuid,
    [property:JsonRequired] uint WeaponType,[property:JsonRequired] int GsWeaponMask,
    [property:JsonRequired] long EquipmentRevision,[property:JsonRequired] string OwnerWitnessSha256);
internal sealed record WuxiangContext(WuxiangScope Scope,WuxiangResources Resources,WuxiangInputs Inputs,
    bool LearnedLevelOne,bool AtRest,WuxiangBusy Busy);
internal sealed record WuxiangRequest(string OperationId,string RequestHash,uint Serial,
    uint Caster,uint Target,int Skill,long NowMs);
internal sealed record WuxiangActivation(
    [property:JsonRequired] long AtMs,[property:JsonRequired] long Revision,
    [property:JsonRequired] long ExpiresMs);
internal sealed record WuxiangCounterWitness(
    [property:JsonRequired] long CastSequence,[property:JsonRequired] long CounterSequence,
    [property:JsonRequired] string CounterHash,[property:JsonRequired] string Domain,
    [property:JsonRequired] long AtMs,[property:JsonRequired] WuxiangResources Before,
    [property:JsonRequired] WuxiangResources After,[property:JsonRequired] int RawDamage,
    [property:JsonRequired] int PoolBefore,[property:JsonRequired] int Absorbed,
    [property:JsonRequired] int AppliedDamage,[property:JsonRequired] int PoolAfter);
internal sealed record WuxiangCast(
    [property:JsonRequired] long Sequence,[property:JsonRequired] string OperationId,
    [property:JsonRequired] string RequestHash,[property:JsonRequired] uint Serial,
    [property:JsonRequired] WuxiangScope Scope,[property:JsonRequired] WuxiangInputs Inputs,
    [property:JsonRequired] long AcceptedMs,[property:JsonRequired] WuxiangResources Before,
    [property:JsonRequired] WuxiangResources After,[property:JsonRequired] int InitialPool,
    [property:JsonRequired] WuxiangPhase Phase,[property:JsonRequired] WuxiangActivation? Activation,
    [property:JsonRequired] IReadOnlyList<WuxiangCounterWitness> Counters,
    [property:JsonRequired] long? EndedMs,[property:JsonRequired] long? EndedRevision,
    [property:JsonRequired] string Reason);
internal sealed record StoredMobileWuxiang(
    [property:JsonRequired] string PolicyId,[property:JsonRequired] string SourceSha256,
    [property:JsonRequired] uint Character,[property:JsonRequired] int Generation,
    [property:JsonRequired] IReadOnlyList<WuxiangCast> Casts);
internal sealed record WuxiangTransition(StoredMobileWuxiang Ledger,WuxiangCast Cast,
    WuxiangResources Before,WuxiangResources After,WuxiangCounterWitness? Witness,bool Replay);

internal static class MobileWuxiangLedger
{
    private static readonly long Latest=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-MobileWuxiangContract.CooldownMs;
    internal static bool Hash(string? s)=>s is{Length:64}&&s.All(c=>c is >='0' and <='9' or >='a' and <='f');
    private static void Scope(WuxiangScope s)
    {
        if(s is null||s.Character==0||s.Generation<1||s.Session is not{Length:32}||
            !s.Session.All(char.IsAsciiHexDigit)||s.Map is not(8 or 25)||s.Epoch<1||s.DeathEpoch<0)
            throw new InvalidDataException("wuxiang_scope");
    }
    private static void Resources(WuxiangResources r)
    {
        if(r is null||r.Revision<1||r.Revision==long.MaxValue||r.Hp is <0 or >105||r.Mp is <0 or >110)
            throw new InvalidDataException("wuxiang_resources");
    }
    internal static int InitialPool(WuxiangInputs i)
    {
        if(i is null||i.CharacterLevel!=1||i.Route!=0||i.Vitality!=10||i.WeaponGuid==0||
            i.WeaponType!=MobileWuxiangContract.WeaponType||i.GsWeaponMask!=MobileWuxiangContract.GsWeaponMask||
            i.EquipmentRevision<1||!Hash(i.OwnerWitnessSha256))
            throw new InvalidDataException("wuxiang_source_projection_required");
        // GS L1 B300/Z1000. NEW current level1/route0 projection supplies B=10.
        // Pool consumption after current retaliation arithmetic is NEW, not
        // proof of native state_physical_damage_absorb settlement ordering.
        return checked(i.Vitality*300/100+1000);
    }
    private static void Clock(long now)
    {if(now<0||now>Latest)throw new InvalidOperationException("wuxiang_clock");}
    internal static int Remaining(WuxiangCast c)=>c.Counters.LastOrDefault()?.PoolAfter??c.InitialPool;
    internal static long TailRevision(WuxiangCast c)=>c.EndedRevision??c.Counters.LastOrDefault()?.After.Revision??c.Activation?.Revision??c.After.Revision;
    internal static long TailTime(WuxiangCast c)=>c.EndedMs??c.Counters.LastOrDefault()?.AtMs??c.Activation?.AtMs??c.AcceptedMs;
    internal static long ReadyAt(StoredMobileWuxiang? s)=>s?.Casts.LastOrDefault() is{} c?c.AcceptedMs+MobileWuxiangContract.CooldownMs:0;
    // Reverse gate for GS26/other support admission. The eventual Host View and
    // the authoritative StageAccept must both call it, not only counter dispatch.
    internal static bool BlocksOtherSupport(StoredMobileWuxiang? ledger,long now,string session,int map,long deathEpoch)
    {
        if(ledger is null)return false;
        Validate(ledger);
        if(ledger.Casts.LastOrDefault() is not{} c||c.Scope.Session!=session||c.Scope.Map!=map||c.Scope.DeathEpoch!=deathEpoch)
            return false;
        return c.Phase==WuxiangPhase.Pending||c.Phase==WuxiangPhase.Active&&c.Activation is{} a&&now<a.ExpiresMs&&Remaining(c)>0;
    }
    internal static void Validate(StoredMobileWuxiang s)
    {
        if(s is null||s.PolicyId!=MobileWuxiangContract.PolicyId||s.SourceSha256!=MobileWuxiangContract.SourceLuaSha256||
            s.Character==0||s.Generation<1||s.Casts is null||s.Casts.Count>MobileWuxiangContract.MaximumCasts)
            throw new InvalidDataException("wuxiang_identity");
        HashSet<string> operations=[],serials=[];HashSet<long> counterIds=[];
        long previousAccepted=-MobileWuxiangContract.CooldownMs,previousEnd=0,previousRevision=1,previousCounter=0;
        for(int n=0;n<s.Casts.Count;n++)
        {
            var c=s.Casts[n];if(c is null)throw new InvalidDataException("wuxiang_null_cast");
            Scope(c.Scope);Resources(c.Before);Resources(c.After);
            if(c.Sequence!=n+1||c.Scope.Character!=s.Character||c.Scope.Generation!=s.Generation||
                !Hash(c.OperationId)||!Hash(c.RequestHash)||!operations.Add(c.OperationId)||c.Serial==0||
                !serials.Add(c.Scope.Session+":"+c.Serial)||c.AcceptedMs<0||c.AcceptedMs>Latest||
                c.AcceptedMs<previousAccepted+MobileWuxiangContract.CooldownMs||c.AcceptedMs<previousEnd||
                c.Before.Revision<previousRevision||c.Before.Hp<=0||c.Before.Mp<MobileWuxiangContract.ManaCost||
                c.After!=c.Before with{Revision=c.Before.Revision+1,Mp=c.Before.Mp-MobileWuxiangContract.ManaCost}||
                c.InitialPool!=InitialPool(c.Inputs)||c.Counters is null||c.Counters.Count>MobileWuxiangContract.MaximumWitnesses||
                !Enum.IsDefined(c.Phase))
                throw new InvalidDataException("wuxiang_cast_shape");
            long rev=c.After.Revision,time=c.AcceptedMs;
            if(c.Activation is{} a)
            {
                if(a.AtMs<c.AcceptedMs+MobileWuxiangContract.CastMs||a.AtMs>=c.AcceptedMs+MobileWuxiangContract.CastMs+MobileWuxiangContract.DurationMs||
                    a.Revision<=rev||a.Revision==long.MaxValue||a.ExpiresMs!=c.AcceptedMs+MobileWuxiangContract.CastMs+MobileWuxiangContract.DurationMs)
                    throw new InvalidDataException("wuxiang_activation");
                rev=a.Revision;time=a.AtMs;
            }
            int pool=c.InitialPool;
            foreach(var w in c.Counters)
            {
                if(w is null)throw new InvalidDataException("wuxiang_null_counter");
                Resources(w.Before);Resources(w.After);
                int absorbed=Math.Min(pool,w.RawDamage);
                if(c.Activation is null||w.CastSequence!=c.Sequence||w.CounterSequence<=previousCounter||!counterIds.Add(w.CounterSequence)||
                    !Hash(w.CounterHash)||w.Domain!=MobileWuxiangContract.CounterDomain||w.AtMs<time||w.AtMs>=c.Activation.ExpiresMs||
                    w.Before.Revision<rev||w.Before.Hp<=0||w.RawDamage<=0||w.RawDamage>w.Before.Hp||pool<=0||
                    w.PoolBefore!=pool||w.Absorbed!=absorbed||w.AppliedDamage!=w.RawDamage-absorbed||w.PoolAfter!=pool-absorbed||
                    w.After!=w.Before with{Revision=w.Before.Revision+1,Hp=w.Before.Hp-w.AppliedDamage})
                    throw new InvalidDataException("wuxiang_counter_shape");
                pool=w.PoolAfter;rev=w.After.Revision;time=w.AtMs;previousCounter=w.CounterSequence;
            }
            if(c.Phase==WuxiangPhase.Pending&&(c.Activation is not null||c.Counters.Count!=0)||
                c.Phase==WuxiangPhase.Active&&c.Activation is null||
                c.Phase!=WuxiangPhase.Ended&&(c.EndedMs is not null||c.EndedRevision is not null||c.Reason!=""||n!=s.Casts.Count-1)||
                c.Phase==WuxiangPhase.Ended&&(c.EndedMs is null||c.EndedMs<time||c.EndedMs>Latest||
                    c.EndedRevision is null||c.EndedRevision<=rev||c.EndedRevision==long.MaxValue||
                    !EndReason(c.Reason)||c.Reason=="expired"&&(c.Activation is null||c.EndedMs<c.Activation.ExpiresMs)||
                    c.Reason=="depleted"&&(c.Activation is null||pool!=0)))
                throw new InvalidDataException("wuxiang_phase");
            previousAccepted=c.AcceptedMs;previousEnd=c.EndedMs??0;previousRevision=TailRevision(c);
        }
    }
    private static bool EndReason(string r)=>r is "movement" or "death" or "scope_retired" or "weapon_changed" or "cold_load" or "expired" or "depleted";
    private static void Owner(StoredMobileWuxiang ledger,WuxiangContext c)
    {
        Validate(ledger);Scope(c.Scope);Resources(c.Resources);
        if(ledger.Character!=c.Scope.Character||ledger.Generation!=c.Scope.Generation)
            throw new InvalidOperationException("wuxiang_owner");
    }
    internal static WuxiangTransition Begin(StoredMobileWuxiang? existing,WuxiangContext c,WuxiangRequest r)
    {
        Scope(c.Scope);Resources(c.Resources);Clock(r.NowMs);
        var ledger=existing??new(MobileWuxiangContract.PolicyId,MobileWuxiangContract.SourceLuaSha256,c.Scope.Character,c.Scope.Generation,[]);
        Owner(ledger,c);
        if(!Hash(r.OperationId)||!Hash(r.RequestHash)||r.Serial==0||r.Caster!=c.Scope.Character||r.Target!=r.Caster||r.Skill!=MobileWuxiangContract.GsSkillId)
            throw new InvalidOperationException("wuxiang_self_request");
        if(ledger.Casts.SingleOrDefault(x=>x.OperationId==r.OperationId) is{} replay)
        {
            if(replay.RequestHash!=r.RequestHash||replay.Serial!=r.Serial||replay.Scope!=c.Scope)
                throw new InvalidOperationException("wuxiang_replay_conflict");
            return Replay(ledger,replay,c.Resources);
        }
        if(ledger.Casts.Any(x=>x.Scope.Session==c.Scope.Session&&x.Serial==r.Serial))throw new InvalidOperationException("wuxiang_serial_conflict");
        if(c.Resources.Hp<=0)throw new InvalidOperationException("wuxiang_dead");
        if(!c.LearnedLevelOne)throw new InvalidOperationException("wuxiang_not_learned");
        if(!c.AtRest||c.Busy!=WuxiangBusy.None||ledger.Casts.LastOrDefault()?.Phase is WuxiangPhase.Pending or WuxiangPhase.Active)
            throw new InvalidOperationException("wuxiang_busy");
        if(c.Resources.Mp<MobileWuxiangContract.ManaCost)throw new InvalidOperationException("wuxiang_insufficient_mp");
        if(ledger.Casts.Count>=MobileWuxiangContract.MaximumCasts)throw new InvalidOperationException("wuxiang_capacity");
        if(r.NowMs<ReadyAt(ledger))throw new InvalidOperationException("wuxiang_cooldown");
        if(ledger.Casts.LastOrDefault() is{} last&&(r.NowMs<TailTime(last)||c.Resources.Revision<TailRevision(last)))
            throw new InvalidOperationException("wuxiang_stale_history");
        var after=c.Resources with{Revision=checked(c.Resources.Revision+1),Mp=c.Resources.Mp-MobileWuxiangContract.ManaCost};
        var cast=new WuxiangCast(ledger.Casts.Count+1,r.OperationId,r.RequestHash,r.Serial,c.Scope,c.Inputs,r.NowMs,c.Resources,after,
            InitialPool(c.Inputs),WuxiangPhase.Pending,null,[],null,null,"");
        var next=ledger with{Casts=Array.AsReadOnly(ledger.Casts.Append(cast).ToArray())};Validate(next);
        return new(next,cast,c.Resources,after,null,false);
    }
    internal static WuxiangTransition Activate(StoredMobileWuxiang ledger,long sequence,WuxiangContext c,long now)
    {
        Owner(ledger,c);Clock(now);var cast=Current(ledger,sequence);
        if(cast.Phase==WuxiangPhase.Ended)throw new InvalidOperationException("wuxiang_ended");
        if(cast.Activation is not null)return Replay(ledger,cast,c.Resources);
        Domain(cast,c);
        if(!c.AtRest||c.Busy!=WuxiangBusy.None||!c.LearnedLevelOne)throw new InvalidOperationException("wuxiang_activate_busy");
        long expires=cast.AcceptedMs+MobileWuxiangContract.CastMs+MobileWuxiangContract.DurationMs;
        if(now<cast.AcceptedMs+MobileWuxiangContract.CastMs||now>=expires)throw new InvalidOperationException("wuxiang_activate_clock");
        var after=c.Resources with{Revision=checked(c.Resources.Revision+1)};
        return Replace(ledger,cast with{Phase=WuxiangPhase.Active,Activation=new(now,after.Revision,expires)},c.Resources,after);
    }
    // Null means preserve the original retaliation unmodified. A miss (raw0)
    // creates no witness and cannot spend the pool. Host validates the raw trace.
    internal static WuxiangTransition? Absorb(StoredMobileWuxiang ledger,long sequence,WuxiangContext c,long now,
        long counterSequence,string counterHash,string domain,int rawDamage)
    {
        Owner(ledger,c);Clock(now);var cast=Current(ledger,sequence);
        if(counterSequence<=0||!Hash(counterHash)||rawDamage<0||rawDamage>105)throw new InvalidOperationException("wuxiang_counter_request");
        var replay=ledger.Casts.SelectMany(x=>x.Counters).SingleOrDefault(w=>w.CounterSequence==counterSequence);
        if(replay is not null)
        {
            if(replay.CastSequence!=sequence||replay.CounterHash!=counterHash||replay.RawDamage!=rawDamage||replay.Domain!=domain)
                throw new InvalidOperationException("wuxiang_counter_replay_conflict");
            return new(ledger,cast,c.Resources,c.Resources,replay,true);
        }
        if(cast.Phase!=WuxiangPhase.Active||cast.Activation is null||now>=cast.Activation.ExpiresMs||Remaining(cast)==0||
            c.Scope!=cast.Scope||c.Resources.Hp<=0||c.Inputs!=cast.Inputs||domain!=MobileWuxiangContract.CounterDomain||rawDamage==0)
            return null;
        Domain(cast,c);
        if(rawDamage>c.Resources.Hp||now<TailTime(cast)||cast.Counters.Count>=MobileWuxiangContract.MaximumWitnesses||
            counterSequence<=ledger.Casts.SelectMany(x=>x.Counters).Select(w=>w.CounterSequence).DefaultIfEmpty().Max())
            throw new InvalidOperationException("wuxiang_counter_order_or_capacity");
        int pool=Remaining(cast),absorbed=Math.Min(pool,rawDamage),applied=rawDamage-absorbed;
        var after=c.Resources with{Revision=checked(c.Resources.Revision+1),Hp=c.Resources.Hp-applied};
        var witness=new WuxiangCounterWitness(sequence,counterSequence,counterHash,domain,now,c.Resources,after,rawDamage,pool,absorbed,applied,pool-absorbed);
        return Replace(ledger,cast with{Counters=Array.AsReadOnly(cast.Counters.Append(witness).ToArray())},c.Resources,after,witness);
    }
    internal static WuxiangTransition End(StoredMobileWuxiang ledger,long sequence,WuxiangContext c,long now,string reason)
    {
        Owner(ledger,c);Clock(now);var cast=Current(ledger,sequence);
        if(!EndReason(reason))throw new InvalidOperationException("wuxiang_end_reason");
        if(cast.Phase==WuxiangPhase.Ended)return Replay(ledger,cast,c.Resources);
        if(c.Resources.Revision<TailRevision(cast)||now<TailTime(cast))throw new InvalidOperationException("wuxiang_end_order");
        var after=c.Resources with{Revision=checked(c.Resources.Revision+1)};
        return Replace(ledger,cast with{Phase=WuxiangPhase.Ended,EndedMs=now,EndedRevision=after.Revision,Reason=reason},c.Resources,after);
    }
    private static void Domain(WuxiangCast cast,WuxiangContext c)
    {
        if(c.Scope!=cast.Scope||c.Resources.Hp<=0||c.Inputs!=cast.Inputs||c.Resources.Revision<TailRevision(cast))
            throw new InvalidOperationException("wuxiang_current_source_scope_required");
    }
    private static WuxiangCast Current(StoredMobileWuxiang l,long sequence)=>l.Casts.LastOrDefault() is{} c&&c.Sequence==sequence
        ?c:throw new InvalidOperationException("wuxiang_stale_cast");
    private static WuxiangTransition Replay(StoredMobileWuxiang l,WuxiangCast cast,WuxiangResources current)=>new(l,cast,current,current,null,true);
    private static WuxiangTransition Replace(StoredMobileWuxiang l,WuxiangCast cast,WuxiangResources before,WuxiangResources after,WuxiangCounterWitness? witness=null)
    {
        var next=l with{Casts=Array.AsReadOnly(l.Casts.Take(l.Casts.Count-1).Append(cast).ToArray())};
        Validate(next);return new(next,cast,before,after,witness,false);
    }
}
