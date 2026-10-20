namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class FiniteWalkAuthority
{
    // Original GS51/L1 cost65. No caller-selectable amount; not an ownership grant.
    internal MetricManaPreparation PrepareIndraMana(long expectedRevision,int mp,int maxMp)=>
        PrepareMetricManaExact(expectedRevision,mp,maxMp,checked(mp-65),65);
}
