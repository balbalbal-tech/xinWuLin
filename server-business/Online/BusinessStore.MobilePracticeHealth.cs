using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;

internal sealed record MobilePracticeHealthChange(uint CharacterId,int CharacterGeneration,
    int HpBefore,int MaxHp,int HpAfter,long PlayerRevision,long ActorRevision,long MetricRevision)
{
    internal int AppliedDamage=>HpBefore-HpAfter;
}
internal sealed partial class BusinessStore
{
    // NEW nonlethal practice-only mirror stage. Host owns the actual source
    // attack receipt, exact runtime capability and whole-proposal publication.
    internal MobilePracticeHealthChange StageMobilePracticeHealth(OnlineState next,uint id,int generation,
        long now,int expectedHp,int expectedMaxHp,int hpAfter)
    {
        var metric=RequireMobilePracticeProposal(next,id,generation,now);
        if(metric.PracticeSkill is null)throw new InvalidOperationException("mobile_practice_not_learned");
        var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];
        if(expectedMaxHp!=100||expectedHp<1||expectedHp>expectedMaxHp||hpAfter<1||hpAfter>expectedHp||
            p.Hp!=expectedHp||p.MaxHp!=expectedMaxHp||metric.Resources.Hp!=expectedHp||metric.Resources.MaxHp!=expectedMaxHp)
            throw new InvalidOperationException("mobile_practice_health_expected_owner");
        if(p.Revision>=AdventureInitialPolicy.MaximumRevision||metric.Revision>=AdventureInitialPolicy.MaximumRevision||a.Revision==long.MaxValue)
            throw new InvalidOperationException("mobile_practice_revision_capacity");
        p.Hp=hpAfter;p.Revision++;a.Revision++;
        next.MobileMetricRecords[id]=metric with {Revision=metric.Revision+1,Resources=metric.Resources with{Hp=hpAfter}};
        MobilePracticeSkillPolicy.Validate(next);
        return new(id,generation,expectedHp,expectedMaxHp,hpAfter,p.Revision,a.Revision,metric.Revision+1);
    }
}
