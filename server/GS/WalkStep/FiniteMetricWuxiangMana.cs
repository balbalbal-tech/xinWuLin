namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class FiniteWalkAuthority
{
    // Exact GS53 L1 MP100, independent of medicine and GS26.
    internal MetricManaPreparation PrepareWuxiangMana(long revision,int mp,int maxMp)
    {
        lock(state.Gate)
        {
            if(maxMp!=110||!state.Data.Attributes.TryGetValue(1,out int maxHp)||maxHp!=105)
                throw new InvalidOperationException("wuxiang_root105_110_required");
            return PrepareMetricManaExact(revision,mp,maxMp,checked(mp-100),100);
        }
    }
}
public sealed partial class NewMobileRuntimeRegistry
{
    public MetricManaPreparation PrepareWuxiangMana(NewMobileRuntimeHandle handle,long revision,int mp,int maxMp)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("wuxiang_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareWuxiangMana(revision,mp,maxMp));
        }
    }
}
