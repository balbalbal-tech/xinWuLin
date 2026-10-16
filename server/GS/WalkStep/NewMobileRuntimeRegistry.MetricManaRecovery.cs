namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    public sealed class MetricManaRecoveryPreparation
    {
        internal readonly NewMobileRuntimeRegistry Registry;
        internal readonly NewMobileRuntimeHandle Handle;
        internal readonly object Entry, Connection;
        internal readonly FiniteWalkAuthority.MetricManaRecoveryPreparation Preparation;
        internal MetricManaRecoveryPreparation(NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle handle,
            object entry,object connection,FiniteWalkAuthority.MetricManaRecoveryPreparation preparation)
        {Registry=registry;Handle=handle;Entry=entry;Connection=connection;Preparation=preparation;}
        public long RootRevision=>Preparation.Revision;
        public int MpBefore=>Preparation.MpBefore;
        public int MaxMp=>Preparation.MaxMp;
        public int MpAfter=>Preparation.MpAfter;
        public int Recovered=>Preparation.Recovered;
    }
    public MetricManaRecoveryPreparation PrepareMetricManaRecovery(NewMobileRuntimeHandle handle,long expectedRootRevision,
        int expectedMp,int expectedMaxMp,int mpAfter)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_recovery_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareMetricManaRecovery(expectedRootRevision,expectedMp,expectedMaxMp,mpAfter));
        }
    }
    private Entry RequireMetricManaRecoveryPreparation(MetricManaRecoveryPreparation p)
    {
        ArgumentNullException.ThrowIfNull(p);
        if(!ReferenceEquals(p.Registry,this))throw new InvalidOperationException("metric_mana_recovery_foreign_registry");
        var e=Resolve(p.Handle);
        if(!ReferenceEquals(e,p.Entry)||!ReferenceEquals(e.Player.ConnectionRegistration,p.Connection))
            throw new InvalidOperationException("metric_mana_recovery_connection_retired");
        e.Authority.ValidateMetricManaRecovery(p.Preparation);return e;
    }
    public void ValidateMetricManaRecovery(MetricManaRecoveryPreparation preparation)
    {lock(gate){_=RequireMetricManaRecoveryPreparation(preparation);}}
    // Only after the matching durable whole-proposal commit. Failure must be
    // handled by the Host's existing global recovery boundary before success IO.
    public void ApplyMetricManaRecovery(MetricManaRecoveryPreparation preparation)
    {lock(gate){var e=RequireMetricManaRecoveryPreparation(preparation);e.Authority.ApplyMetricManaRecovery(preparation.Preparation);}}
}
