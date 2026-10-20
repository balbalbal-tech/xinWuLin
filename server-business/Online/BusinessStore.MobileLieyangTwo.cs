using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

// New named plan, never the old two source-frame followup slots or42 journal.
internal sealed record StoredMobileLieyangTwoPlan(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,
    [property:JsonRequired] StoredMobileLieyangImpact[] Impacts);
internal sealed record StoredMobileLieyangImpact(
    [property:JsonRequired] int Ordinal,[property:JsonRequired] int SourceSkillId,
    [property:JsonRequired] long ElapsedFromAcceptanceMs,[property:JsonRequired] StoredMobileBladeRootImpact Impact);
internal static class MobileLieyangTwoPolicy
{
    internal static StoredMobileLieyangTwoPlan Create()=>new(1,LieyangSource.SchedulePolicy,[]);
    internal static bool Is(StoredMobileTumoCast c)=>MobileAggregatedQiExtensionContract.IsLieyangFamily(c.DefinitionId);
    internal static bool Complete(StoredMobileLieyangTwoPlan? p)=>p is{Impacts.Length:>0 and <=2}&&
        (p.Impacts.Length==2||p.Impacts[^1].Impact.Trace.HpAfter==0);
    internal static void Validate(StoredMobileTumoCast c,uint uid,MobileBladeTargetHealthPolicy health)
    {
        if(!Is(c)){if(c.LieyangTwo is not null)throw new InvalidDataException("lieyang_plan_forbidden");return;}
        if(c.LieyangTwo is not{Version:1,PolicyId:LieyangSource.SchedulePolicy,Impacts.Length:<=2} p||
            c.SourceSkillId!=1056||c.DisplaySkillId!=11931||c.SkillLevel!=1||c.PhysicalAttack is null||
            c.MagicAttack is not null||c.WuyingThree is not null||c.RootImpact is not null||c.FollowupImpact is not null||
            c.FirstImpactAcceptedCoreFrame is not null||c.FollowupDueAcceptedCoreFrame is not null||c.FollowupSkipReason is not null||
            c.OrdinaryAttack is not null||c.OrdinaryMissile is not null)
            throw new InvalidDataException("lieyang_plan_shape");
        StoredMobileLieyangImpact? prior=null;
        foreach(var (e,index) in p.Impacts.Select((x,i)=>(x,i)))
        {
            var source=LieyangSource.CandidateImpact(index+1);
            if(e is null||e.Ordinal!=index+1||e.SourceSkillId!=source.SourceSkillId||e.ElapsedFromAcceptanceMs<source.OffsetMilliseconds||
                e.Impact is not{} impact||impact.Trace is not{} trace||impact.ResolvedMs<c.AcceptedMs||
                c.Status!="pending"&&impact.ResolvedMs>c.EndedMs||impact.AcceptedCoreFrame is not null||impact.OrdinaryCollision is not null||
                impact.MapId!=8||impact.TargetUid!=uid||impact.TargetSessionEpoch!=c.TargetSessionEpoch||impact.TargetCreation!=c.TargetCreation||
                impact.TargetRevision<1||impact.TargetHealth!=c.TargetHealth||impact.MaximumHp!=health.MaxHp||trace.HpBefore<1||
                trace.SourceSkillId!=source.SourceSkillId||trace.DisplaySkillId!=11931||trace.SkillLevel!=1||
                trace.Contract!=LieyangRootCombatArithmetic.Contract||trace.PhysicalAttack is null)
                throw new InvalidDataException("lieyang_impact_binding");
            if(prior is{} before&&(before.Impact.Trace.HpAfter==0||e.ElapsedFromAcceptanceMs<before.ElapsedFromAcceptanceMs||
                impact.ResolvedMs<before.Impact.ResolvedMs||impact.Frame<before.Impact.Frame||impact.TargetRevision<before.Impact.TargetRevision||
                before.Impact.Trace.Damage>0&&impact.TargetRevision==before.Impact.TargetRevision))
                throw new InvalidDataException("lieyang_prefix_lifetime_or_order");
            if(trace!=LieyangRootCombatArithmetic.Resolve(e.Ordinal,c.PhysicalAttack,trace.HpBefore,trace.SeedBefore,trace.PhysicalAttack.ExternalSeedBefore,health,c.DachengPassive))
                throw new InvalidDataException("lieyang_source_arithmetic");
            prior=e;
        }
        if(c.Status=="resolved"&&!Complete(p))throw new InvalidDataException("lieyang_incomplete_resolved");
    }
    internal static StoredMobileLieyangTwoPlan Append(StoredMobileTumoCast c,int ordinal,long elapsed,StoredMobileBladeRootImpact impact,uint uid,MobileBladeTargetHealthPolicy health)
    {
        Validate(c,uid,health);var p=c.LieyangTwo;
        if(!Is(c)||p is null||c.Status!="pending"||Complete(p)||ordinal!=p.Impacts.Length+1||ordinal is <1 or >2)
            throw new InvalidOperationException("lieyang_append_stale_or_duplicate");
        var next=p with{Impacts=[..p.Impacts,new(ordinal,LieyangSource.CandidateImpact(ordinal).SourceSkillId,elapsed,impact)]};
        Validate(c with{LieyangTwo=next},uid,health);return next;
    }
}
