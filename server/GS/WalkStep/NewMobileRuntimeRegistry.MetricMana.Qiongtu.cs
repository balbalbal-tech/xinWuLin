namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewMobileRuntimeRegistry
{
    public MetricManaPreparation PrepareQiongtu2336Mana(NewMobileRuntimeHandle handle,long revision,int mp,int maxMp)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareQiongtu2336Mana(revision,mp,maxMp));
        }
    }
}
