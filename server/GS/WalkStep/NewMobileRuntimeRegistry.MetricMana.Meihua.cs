namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewMobileRuntimeRegistry
{
    public MetricManaPreparation PrepareMeihua2374Mana(NewMobileRuntimeHandle handle,long revision,int mp,int maxMp)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareMeihua2374Mana(revision,mp,maxMp));
        }
    }
}
