namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    public sealed class MetricHealthRecoveryPreparation
    {
        internal readonly NewMobileRuntimeRegistry Registry;
        internal readonly NewMobileRuntimeHandle Handle;
        internal readonly object Entry, Connection;
        internal readonly FiniteWalkAuthority.MetricHealthRecoveryPreparation Preparation;
        internal MetricHealthRecoveryPreparation(NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle handle,
            object entry,object connection,FiniteWalkAuthority.MetricHealthRecoveryPreparation preparation)
        {Registry=registry;Handle=handle;Entry=entry;Connection=connection;Preparation=preparation;}
        public long RootRevision=>Preparation.Revision;
        public int HpBefore=>Preparation.HpBefore;
        public int MaxHp=>Preparation.MaxHp;
        public int HpAfter=>Preparation.HpAfter;
        public int Recovered=>Preparation.Recovered;
    }
    public MetricHealthRecoveryPreparation PrepareMetricHealthRecovery(NewMobileRuntimeHandle handle,long expectedRootRevision,
        int expectedHp,int expectedMaxHp,int hpAfter)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_health_recovery_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareMetricHealthRecovery(expectedRootRevision,expectedHp,expectedMaxHp,hpAfter));
        }
    }
    public MetricHealthRecoveryPreparation PrepareRootMedicineHealthRecovery(NewMobileRuntimeHandle handle,long expectedRootRevision,
        int expectedHp,int expectedMaxHp,int hpAfter)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_health_recovery_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareRootMedicineHealthRecovery(expectedRootRevision,expectedHp,expectedMaxHp,hpAfter));
        }
    }
    private Entry RequireMetricHealthRecoveryPreparation(MetricHealthRecoveryPreparation p)
    {
        ArgumentNullException.ThrowIfNull(p);
        if(!ReferenceEquals(p.Registry,this))throw new InvalidOperationException("metric_health_recovery_foreign_registry");
        var e=Resolve(p.Handle);
        if(!ReferenceEquals(e,p.Entry)||!ReferenceEquals(e.Player.ConnectionRegistration,p.Connection))
            throw new InvalidOperationException("metric_health_recovery_connection_retired");
        e.Authority.ValidateMetricHealthRecovery(p.Preparation);return e;
    }
    public void ValidateMetricHealthRecovery(MetricHealthRecoveryPreparation preparation)
    {lock(gate){_=RequireMetricHealthRecoveryPreparation(preparation);}}
    // Only after the matching durable whole-proposal commit. Failure must be
    // handled by the Host's existing global recovery boundary before success IO.
    public void ApplyMetricHealthRecovery(MetricHealthRecoveryPreparation preparation)
    {lock(gate){var e=RequireMetricHealthRecoveryPreparation(preparation);e.Authority.ApplyMetricHealthRecovery(preparation.Preparation);}}
}
