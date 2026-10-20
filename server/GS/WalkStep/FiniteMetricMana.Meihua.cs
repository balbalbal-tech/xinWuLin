namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class FiniteWalkAuthority
{
    // Exact GS2374/L1 source cost, not arbitrary requested MP or display MP0.
    internal MetricManaPreparation PrepareMeihua2374Mana(long revision,int mp,int maxMp)=>
        PrepareMetricManaExact(revision,mp,maxMp,checked(mp-1),1);
}
