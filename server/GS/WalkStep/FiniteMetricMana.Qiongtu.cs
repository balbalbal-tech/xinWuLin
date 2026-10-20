namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class FiniteWalkAuthority
{
    // Exact GS2336/L1 source cost, not arbitrary requested MP or display MP0.
    internal MetricManaPreparation PrepareQiongtu2336Mana(long revision,int mp,int maxMp)=>
        PrepareMetricManaExact(revision,mp,maxMp,checked(mp-1),1);
}
