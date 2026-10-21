namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class FiniteWalkAuthority
{
    // Exact original GS107 L1 MP4. This is not a caller-supplied debit amount.
    internal MetricManaPreparation PrepareBawang107Mana(long revision,int mp,int maxMp)=>
        PrepareMetricManaExact(revision,mp,maxMp,checked(mp-4),4);
}
