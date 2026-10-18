namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    public sealed class MetricManaPreparation
    {
        internal readonly NewMobileRuntimeRegistry Registry;
        internal readonly NewMobileRuntimeHandle Handle;
        internal readonly object Entry, Connection;
        internal readonly FiniteWalkAuthority.MetricManaPreparation Preparation;
        internal MetricManaPreparation(NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle handle,
            object entry,object connection,FiniteWalkAuthority.MetricManaPreparation preparation)
        {Registry=registry;Handle=handle;Entry=entry;Connection=connection;Preparation=preparation;}
        public long RootRevision=>Preparation.Revision;
        public int MpBefore=>Preparation.MpBefore;
        public int MaxMp=>Preparation.MaxMp;
        public int MpAfter=>Preparation.MpAfter;
        public int Cost=>Preparation.Cost;
    }
    public MetricManaPreparation PrepareMetricMana(NewMobileRuntimeHandle handle,long expectedRootRevision,
        int expectedMp,int expectedMaxMp,int cost=8)
    {
        lock(gate)
        {
            if(cost!=8)throw new InvalidOperationException("metric_mana_cost_domain");
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareMetricMana(expectedRootRevision,expectedMp,expectedMaxMp,checked(expectedMp-cost)));
        }
    }
    // NEW bounded cost1 capability. The Host separately requires the fresh
    // Tumo profile and commits its durable debit receipt before ApplyMetricMana.
    // No caller-selectable cost and no change to the existing cost8 entry.
    public MetricManaPreparation PrepareTumoDemoMana(NewMobileRuntimeHandle handle,long expectedRootRevision,
        int expectedMp,int expectedMaxMp)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareTumoDemoMana(expectedRootRevision,expectedMp,expectedMaxMp));
        }
    }
    // Named GS24 level1 cost2. This cannot select a generic debit amount and
    // does not grant a skill. The admitted Host definition/wholecommit owns use.
    public MetricManaPreparation PrepareZhanmoMana(NewMobileRuntimeHandle handle,long expectedRootRevision,
        int expectedMp,int expectedMaxMp)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareZhanmoMana(expectedRootRevision,expectedMp,expectedMaxMp));
        }
    }
    // Named GS27 level1 cost5, without a caller-selectable debit amount.
    // The admitted Host definition and matching durable proposal own its use.
    public MetricManaPreparation PrepareRanmuMana(NewMobileRuntimeHandle handle,long expectedRootRevision,
        int expectedMp,int expectedMaxMp)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareRanmuMana(expectedRootRevision,expectedMp,expectedMaxMp));
        }
    }
    // Named GS25 level1 cost3, without a caller-selectable debit amount.
    // The admitted Host definition and matching durable proposal own its use.
    public MetricManaPreparation PrepareFengmoMana(NewMobileRuntimeHandle handle,long expectedRootRevision,
        int expectedMp,int expectedMaxMp)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareFengmoMana(expectedRootRevision,expectedMp,expectedMaxMp));
        }
    }
    // Named GS28 level1 cost6, without a caller-selectable debit amount.
    // The admitted Host definition and matching durable proposal own its use.
    public MetricManaPreparation PrepareWuchangMana(NewMobileRuntimeHandle handle,long expectedRootRevision,
        int expectedMp,int expectedMaxMp)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareWuchangMana(expectedRootRevision,expectedMp,expectedMaxMp));
        }
    }
    // Named GS31 level1 cost14, without a caller-selectable debit amount.
    // The admitted Host definition and matching durable proposal own its use.
    public MetricManaPreparation PrepareDamoMana(NewMobileRuntimeHandle handle,long expectedRootRevision,
        int expectedMp,int expectedMaxMp)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareDamoMana(expectedRootRevision,expectedMp,expectedMaxMp));
        }
    }
    private Entry RequireMetricManaPreparation(MetricManaPreparation p)
    {
        ArgumentNullException.ThrowIfNull(p);
        if(!ReferenceEquals(p.Registry,this))throw new InvalidOperationException("metric_mana_foreign_registry");
        var e=Resolve(p.Handle);
        if(!ReferenceEquals(e,p.Entry)||!ReferenceEquals(e.Player.ConnectionRegistration,p.Connection))
            throw new InvalidOperationException("metric_mana_connection_retired");
        e.Authority.ValidateMetricMana(p.Preparation);return e;
    }
    public void ValidateMetricMana(MetricManaPreparation preparation)
    {lock(gate){_=RequireMetricManaPreparation(preparation);}}
    // Only after the matching durable whole-proposal commit. Failure must be
    // handled by the Host's existing global recovery boundary before success IO.
    public void ApplyMetricMana(MetricManaPreparation preparation)
    {lock(gate){var e=RequireMetricManaPreparation(preparation);e.Authority.ApplyMetricMana(preparation.Preparation);}}
}
