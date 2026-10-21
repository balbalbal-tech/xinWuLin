namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    // Independently named NEW GS45 trial. The Host proves learning, source-owned
    // equipment and continuous10s; this live root capability never changes idle counters.
    internal MetricManaRecoveryPreparation PrepareChanyuanManaRecovery(long rootRevision,int mp,int maxMp)
    {
        lock(state.Gate)
        {
            if(!IsMetricSpatialTransferReady())throw new InvalidOperationException("chanyuan_actual_idle_required");
            if(mp<0||maxMp is <1 or >1000000||mp>=maxMp)
                throw new InvalidOperationException("chanyuan_mana_deficit_required");
            return PrepareMetricManaRecovery(rootRevision,mp,maxMp,mp+Math.Min(40,maxMp-mp));
        }
    }
}

public sealed partial class NewMobileRuntimeRegistry
{
    public sealed class ChanyuanManaRecoveryPreparation
    {
        internal readonly NewMobileRuntimeRegistry Registry;
        internal readonly NewMobileRuntimeHandle Handle;
        internal readonly MetricManaRecoveryPreparation Inner;
        internal ChanyuanManaRecoveryPreparation(NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle handle,MetricManaRecoveryPreparation inner)
        {Registry=registry;Handle=handle;Inner=inner;}
        public long RootRevision=>Inner.RootRevision;
        public int MpBefore=>Inner.MpBefore;
        public int MpAfter=>Inner.MpAfter;
        public int MaxMp=>Inner.MaxMp;
        public int Recovered=>Inner.Recovered;
    }
    public ChanyuanManaRecoveryPreparation PrepareChanyuanManaRecovery(NewMobileRuntimeHandle handle,long rootRevision,int mp,int maxMp)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("chanyuan_connection_missing");
            var inner=new MetricManaRecoveryPreparation(this,handle,e,connection,e.Authority.PrepareChanyuanManaRecovery(rootRevision,mp,maxMp));
            return new(this,handle,inner);
        }
    }
    public void ValidateChanyuanManaRecovery(ChanyuanManaRecoveryPreparation preparation)
    {
        lock(gate)
        {
            ArgumentNullException.ThrowIfNull(preparation);
            if(!ReferenceEquals(preparation.Registry,this))throw new InvalidOperationException("chanyuan_foreign_registry");
            var e=RequireMetricManaRecoveryPreparation(preparation.Inner);
            if(!e.Authority.IsMetricSpatialTransferReady())throw new InvalidOperationException("chanyuan_prepared_idle_changed");
        }
    }
    // The Store's matching durable wholeCommit must precede this call.
    public void ApplyChanyuanManaRecovery(ChanyuanManaRecoveryPreparation preparation)
    {
        lock(gate)
        {
            ValidateChanyuanManaRecovery(preparation);
            ApplyMetricManaRecovery(preparation.Inner);
        }
    }
}
