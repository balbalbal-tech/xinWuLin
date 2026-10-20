namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class FiniteWalkAuthority
{
    // Explicit NEW cost1 support capability. No caller-controlled debit amount.
    internal MetricManaPreparation PrepareSelfSupportMana(long revision,int mp,int maxMp)=>
        PrepareMetricManaExact(revision,mp,maxMp,checked(mp-1),1);
}
public sealed partial class NewMobileRuntimeRegistry
{
    public MetricManaPreparation PrepareSelfSupportMana(NewMobileRuntimeHandle handle,long revision,int mp,int maxMp)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareSelfSupportMana(revision,mp,maxMp));
        }
    }
}
