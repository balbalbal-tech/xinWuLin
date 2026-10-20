namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewMobileRuntimeRegistry
{
    // The ordinary Host proves GS2458/Unity11926 and commits before applying this.
    public MetricManaPreparation PrepareYangyanMana(NewMobileRuntimeHandle handle,long expectedRootRevision,int expectedMp,int expectedMaxMp)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareYangyanMana(expectedRootRevision,expectedMp,expectedMaxMp));
        }
    }
}
