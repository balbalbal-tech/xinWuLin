namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewMobileRuntimeRegistry
{
    public MetricManaPreparation PrepareBawang107Mana(NewMobileRuntimeHandle handle,long revision,int mp,int maxMp)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareBawang107Mana(revision,mp,maxMp));
        }
    }
}
