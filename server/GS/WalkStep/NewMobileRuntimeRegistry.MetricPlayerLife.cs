namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    public sealed class MetricLifePreparation
    {
        internal readonly NewMobileRuntimeRegistry Registry;
        internal readonly NewMobileRuntimeHandle Handle;
        internal readonly object Entry, Connection;
        internal readonly FiniteWalkAuthority.MetricLifePreparation Preparation;
        internal MetricLifePreparation(NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle handle,
            object entry,object connection,FiniteWalkAuthority.MetricLifePreparation preparation)
        {Registry=registry;Handle=handle;Entry=entry;Connection=connection;Preparation=preparation;}
        public long RootRevision=>Preparation.Revision;
        public int HpBefore=>Preparation.HpBefore;
        public int MaxHp=>Preparation.MaxHp;
        public int HpAfter=>Preparation.HpAfter;
        public bool IsDeadAfter=>Preparation.DeadAfter;
    }
    public MetricLifePreparation PrepareMetricDeath(NewMobileRuntimeHandle handle,long expectedRootRevision,
        int expectedHp,int expectedMaxHp)
    { return PrepareMetricLifeCore(handle,expectedRootRevision,expectedHp,expectedMaxHp,false); }
    public MetricLifePreparation PrepareMetricRevive(NewMobileRuntimeHandle handle,long expectedRootRevision)
    { return PrepareMetricLifeCore(handle,expectedRootRevision,0,100,true); }
    private MetricLifePreparation PrepareMetricLifeCore(NewMobileRuntimeHandle handle,long expectedRootRevision,
        int expectedHp,int expectedMaxHp,bool revive,bool rootEnemy=false)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_practice_life_connection_missing");
            if((e.Player.Flags8721C&2)!=0)throw new NotSupportedException("metric_practice_life_player_moving_flag");
            return new(this,handle,e,connection,rootEnemy?e.Authority.PrepareRootEnemyLife(expectedRootRevision,expectedHp,expectedMaxHp,revive):e.Authority.PrepareMetricLife(expectedRootRevision,expectedHp,expectedMaxHp,revive));
        }
    }
    public MetricLifePreparation PrepareRootEnemyDeath(NewMobileRuntimeHandle handle,long expectedRootRevision,int hp,int maxHp)
        =>PrepareMetricLifeCore(handle,expectedRootRevision,hp,maxHp,false,true);
    public MetricLifePreparation PrepareRootEnemyRevive(NewMobileRuntimeHandle handle,long expectedRootRevision)
        =>PrepareMetricLifeCore(handle,expectedRootRevision,0,105,true,true);
    private Entry RequireMetricLifePreparation(MetricLifePreparation p)
    {
        ArgumentNullException.ThrowIfNull(p);
        if(!ReferenceEquals(p.Registry,this))throw new InvalidOperationException("metric_practice_life_foreign_registry");
        var e=Resolve(p.Handle);
        if(!ReferenceEquals(e,p.Entry)||!ReferenceEquals(e.Player.ConnectionRegistration,p.Connection))
            throw new InvalidOperationException("metric_practice_life_connection_retired");
        if((e.Player.Flags8721C&2)!=0)throw new NotSupportedException("metric_practice_life_player_moving_flag");
        e.Authority.ValidateMetricLife(p.Preparation);return e;
    }
    public void ValidateMetricLife(MetricLifePreparation preparation)
    {lock(gate){_=RequireMetricLifePreparation(preparation);}}
    // Only after the matching durable whole-proposal commit. Failure must be
    // handled by the Host's existing global recovery boundary before success IO.
    public void ApplyMetricLife(MetricLifePreparation preparation)
    {lock(gate){var e=RequireMetricLifePreparation(preparation);e.Authority.ApplyMetricLife(preparation.Preparation);}}
}
