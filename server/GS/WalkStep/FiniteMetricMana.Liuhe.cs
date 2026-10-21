namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class FiniteWalkAuthority
{
    // Exact original GS110 L1 MP5. This is not a caller-supplied debit amount.
    internal MetricManaPreparation PrepareLiuhe110Mana(long revision,int mp,int maxMp)=>
        PrepareMetricManaExact(revision,mp,maxMp,checked(mp-5),5);
}
