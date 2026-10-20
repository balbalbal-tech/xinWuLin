namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewMobileRuntimeRegistry
{
    // The ordinary Host proves GS51/Unity11058 and commits before applying this.
    public MetricManaPreparation PrepareIndraMana(NewMobileRuntimeHandle handle,long expectedRootRevision,int expectedMp,int expectedMaxMp)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareIndraMana(expectedRootRevision,expectedMp,expectedMaxMp));
        }
    }
}
