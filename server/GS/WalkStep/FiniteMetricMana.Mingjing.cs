namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class FiniteWalkAuthority
{
    // Exact GS2367/L1 source cost, not arbitrary requested MP or display MP0.
    internal MetricManaPreparation PrepareMingjing2367Mana(long revision,int mp,int maxMp)=>
        PrepareMetricManaExact(revision,mp,maxMp,checked(mp-10),10);
}
