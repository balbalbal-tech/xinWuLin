namespace Jianxia2.BusinessHost;
internal static partial class MobilePracticeSkillPolicy
{
    internal static void RequireOwner(OnlineState s,uint id,int generation)
    {
        if(!s.MobileMetricRecords.TryGetValue(id,out var m)||m.GrowthPolicy!=MobileMetricGrowthPolicy.Id||
            !s.AdventurePlayers.TryGetValue(id,out var p)||p.CharacterGeneration!=generation||
            !s.Gameplay.Actors.TryGetValue(id,out var a)||a.Generation!=generation||a.Level!=2||a.Potential!=3||
            !MobileMetricGrowthPolicy.Eligible(s,id)||p.OrdinaryGrowth?.Receipts is not{Count:1}||
            p.OrdinaryGrowth.Receipts[0].Cost!=10||p.OrdinaryGrowth.Receipts[0].TargetLevel!=2)
            throw new InvalidDataException("mobile_practice_actual_level2_growth_required");
    }
}
