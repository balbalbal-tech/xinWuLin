namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class FiniteWalkAuthority
{
    internal MetricManaPreparation PrepareConfiguredSkillMana(long revision,int mp,int maxMp,ConfiguredSkillManaDebit debit)
    {
        ArgumentNullException.ThrowIfNull(debit);debit.Validate();
        return PrepareMetricManaExact(revision,mp,maxMp,checked(mp-debit.Cost),debit.Cost);
    }
}
