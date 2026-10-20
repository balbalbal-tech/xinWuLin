namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class FiniteWalkAuthority
{
    // Exact original GS116/L1 and GS722/L1 costs. No caller-selectable amount.
    internal MetricManaPreparation PrepareStick116Mana(long revision,int mp,int maxMp)=>
        PrepareMetricManaExact(revision,mp,maxMp,checked(mp-3),3);
    internal MetricManaPreparation PrepareSpear722Mana(long revision,int mp,int maxMp)=>
        PrepareMetricManaExact(revision,mp,maxMp,checked(mp-3),3);
}
