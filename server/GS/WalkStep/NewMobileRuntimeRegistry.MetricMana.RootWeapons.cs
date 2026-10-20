namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewMobileRuntimeRegistry
{
    public MetricManaPreparation PrepareStick116Mana(NewMobileRuntimeHandle handle,long revision,int mp,int maxMp)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareStick116Mana(revision,mp,maxMp));
        }
    }
    public MetricManaPreparation PrepareSpear722Mana(NewMobileRuntimeHandle handle,long revision,int mp,int maxMp)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareSpear722Mana(revision,mp,maxMp));
        }
    }
}
