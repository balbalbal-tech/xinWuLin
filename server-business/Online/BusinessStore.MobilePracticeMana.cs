using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;

internal sealed record MobilePracticeManaChange(uint CharacterId,int CharacterGeneration,
    int MpBefore,int MaxMp,int MpAfter,long PlayerRevision,long ActorRevision,long MetricRevision)
{
    internal int Cost=>MpBefore-MpAfter;
}
internal sealed partial class BusinessStore
{
    // Private proposal only. The actual GS46 root debit receipt must be added by
    // the Host before whole validation/save. Never standalone resource grant.
    internal MobilePracticeManaChange StageMobilePracticeMana(OnlineState next,uint id,int generation,
        long now,int expectedMp,int expectedMaxMp)
    {
        var metric=RequireMobilePracticeProposal(next,id,generation,now);
        if(metric.PracticeSkill is null||MobilePlayerDeathPolicy.IsDead(metric)||metric.Resources.Hp<1)
            throw new InvalidOperationException("mobile_practice_mana_alive_owner");
        var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];
        if(expectedMaxMp is <1 or >1000000||expectedMp<8||expectedMp>expectedMaxMp||
            metric.Resources.Mp!=expectedMp||metric.Resources.MaxMp!=expectedMaxMp||p.Hp!=metric.Resources.Hp)
            throw new InvalidOperationException("mobile_practice_mana_expected_owner");
        if(p.Revision>=AdventureInitialPolicy.MaximumRevision||metric.Revision>=AdventureInitialPolicy.MaximumRevision||a.Revision==long.MaxValue)
            throw new InvalidOperationException("mobile_practice_revision_capacity");
        int after=checked(expectedMp-8);
        p.Revision++;a.Revision++;
        next.MobileMetricRecords[id]=metric with{Revision=metric.Revision+1,Resources=metric.Resources with{Mp=after}};
        return new(id,generation,expectedMp,expectedMaxMp,after,p.Revision,a.Revision,metric.Revision+1);
    }
}
