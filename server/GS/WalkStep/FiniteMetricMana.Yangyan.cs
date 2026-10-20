namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class FiniteWalkAuthority
{
    // Original GS2458/L1 cost1. No caller-selectable amount; not an ownership grant.
    internal MetricManaPreparation PrepareYangyanMana(long expectedRevision,int mp,int maxMp)=>
        PrepareMetricManaExact(expectedRevision,mp,maxMp,checked(mp-1),1);
}
