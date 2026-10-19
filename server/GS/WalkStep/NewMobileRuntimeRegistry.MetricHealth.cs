namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    public sealed class MetricHealthPreparation
    {
        internal readonly NewMobileRuntimeRegistry Registry;
        internal readonly NewMobileRuntimeHandle Handle;
        internal readonly object Entry, Connection;
        internal readonly FiniteWalkAuthority.MetricHealthPreparation Preparation;
        internal MetricHealthPreparation(NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle handle,
            object entry,object connection,FiniteWalkAuthority.MetricHealthPreparation preparation)
        {Registry=registry;Handle=handle;Entry=entry;Connection=connection;Preparation=preparation;}
        public long RootRevision=>Preparation.Revision;
        public int HpBefore=>Preparation.HpBefore;
        public int MaxHp=>Preparation.MaxHp;
        public int HpAfter=>Preparation.HpAfter;
    }
    public MetricHealthPreparation PrepareMetricHealth(NewMobileRuntimeHandle handle,long expectedRootRevision,
        int expectedHp,int expectedMaxHp,int hpAfter)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_health_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareMetricHealth(expectedRootRevision,expectedHp,expectedMaxHp,hpAfter));
        }
    }
    public MetricHealthPreparation PrepareRootEnemyHealth(NewMobileRuntimeHandle handle,long expectedRootRevision,
        int expectedHp,int expectedMaxHp,int hpAfter)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("root_enemy_health_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareRootEnemyHealth(expectedRootRevision,expectedHp,expectedMaxHp,hpAfter));
        }
    }
    private Entry RequireMetricHealthPreparation(MetricHealthPreparation p)
    {
        ArgumentNullException.ThrowIfNull(p);
        if(!ReferenceEquals(p.Registry,this))throw new InvalidOperationException("metric_health_foreign_registry");
        var e=Resolve(p.Handle);
        if(!ReferenceEquals(e,p.Entry)||!ReferenceEquals(e.Player.ConnectionRegistration,p.Connection))
            throw new InvalidOperationException("metric_health_connection_retired");
        e.Authority.ValidateMetricHealth(p.Preparation);return e;
    }
    public void ValidateMetricHealth(MetricHealthPreparation preparation)
    {lock(gate){_=RequireMetricHealthPreparation(preparation);}}
    // Only after the matching durable whole-proposal commit. Failure must be
    // handled by the Host's existing global recovery boundary before success IO.
    public void ApplyMetricHealth(MetricHealthPreparation preparation)
    {lock(gate){var e=RequireMetricHealthPreparation(preparation);e.Authority.ApplyMetricHealth(preparation.Preparation);}}
}
