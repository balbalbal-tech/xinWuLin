using System.Collections.ObjectModel;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    // Explicit NEW practice lifecycle. This marker never authorizes native
    // Player death business, original command9, or ordinary-NPC corpse handling.
    private bool metricPracticeDead;
    internal sealed class MetricLifePreparation
    {
        internal readonly FiniteWalkAuthority Authority;
        internal readonly object Root, Binding, SourceWorld;
        internal readonly MetricState BeforeMetric, AfterMetric;
        internal readonly WalkInitialState Before, After;
        internal readonly long Revision, QueueVersion;
        internal readonly ulong WorldRevision, ExecutionSequence, AfterSequence;
        internal readonly bool WasDead, DeadAfter;
        internal bool Applied;
        internal MetricLifePreparation(FiniteWalkAuthority a, MetricState afterMetric, WalkInitialState after,
            ulong afterSequence, bool deadAfter)
        { Authority=a;Root=a.heldRoot!;Binding=a.metricSpatial!;SourceWorld=a.metricSourceWorldOwner!;BeforeMetric=a.metric!;AfterMetric=afterMetric;
          Before=a.state.Data;After=after;Revision=a.revision;QueueVersion=a.state.Queue.MutationVersion;
          WorldRevision=a.metricWorldRevision;ExecutionSequence=a.metricExecutionSequence;AfterSequence=afterSequence;
          WasDead=a.metricPracticeDead;DeadAfter=deadAfter; }
        internal int HpBefore=>Before.Attributes[2];
        internal int HpAfter=>After.Attributes[2];
        internal int MaxHp=>Before.Attributes[1];
    }
    private void RequireMetricLifeBoundary()
    {
        RefuseReentry();RequireLiveHeldBinding();ReadCurrentMetricWorld();ValidateMetricLedger();
        if(metricSourceWorldOwner is null || ReadMetricSourceWorldSlot() is not { IsKnown:true })
            throw new InvalidOperationException("metric_practice_life_source_world_missing");
        if(!metricRepeated || heldRoot is null || metric is null || metricSpatial is not {Revoked:false} ||
            metricSpatialTransfer is not null || metricFrame is not null || pending is not null || state.Visiting ||
            state.Data.Kind15C!=Known<int>.Of(1) ||
            state.Data.Flags138!=Known<int>.Of(metricPracticeDead?0x202:0x200) ||
            !state.Data.Flags1448.IsKnown || !state.Data.Action140.IsKnown ||
            state.Data.Action140.Value is not (0 or 1) || !state.Data.Attributes.ContainsKey(0xc2))
            throw new InvalidOperationException("metric_practice_life_boundary");
        if(metricPracticeDead && (state.Data.Attributes[2]!=0 || metric.Moving || state.Queue.Count!=0 ||
            metricCurrent is not null || metricRouteToken is not null || state.Data.Action140.Value!=0))
            throw new InvalidOperationException("metric_practice_dead_owner_mismatch");
    }
    internal MetricLifePreparation PrepareMetricLife(long expectedRevision,int hp,int maxHp,bool revive)
        =>PrepareMetricLifeCore(expectedRevision,hp,maxHp,revive,false);
    internal MetricLifePreparation PrepareRootEnemyLife(long expectedRevision,int hp,int maxHp,bool revive)
        =>PrepareMetricLifeCore(expectedRevision,hp,maxHp,revive,true);
    private MetricLifePreparation PrepareMetricLifeCore(long expectedRevision,int hp,int maxHp,bool revive,bool rootEnemy)
    {
        lock(state.Gate)
        {
            RequireMetricLifeBoundary();
            if(revision!=expectedRevision || metricPracticeDead!=revive || maxHp!=(rootEnemy?105:100) ||
                state.Data.Attributes[1]!=maxHp || state.Data.Attributes[2]!=hp ||
                (revive?hp!=0:hp<1||hp>maxHp))
                throw new InvalidOperationException("metric_practice_life_expected_owner");
            _=checked(revision+1);_=checked(metricWorldRevision+1);
            ulong sequence=checked(Math.Max(metricExecutionSequence,metric!.LastCommandSequence)+1);
            if(!MetricAction.TryStop(metric,new(metric.Lifetime,sequence,1),out var stop,out var code))
                throw new InvalidOperationException(code);
            // NEW transactional stop projection; not a claimed execution of
            // 5AAEC6 companion/business callbacks. Position/facing are retained.
            var attrs=new Dictionary<int,int>(state.Data.Attributes){[2]=revive?(rootEnemy?53:50):0,
                [0xc2]=state.Data.Attributes[0xc2]&~1};
            var after=state.Data with { Attributes=new ReadOnlyDictionary<int,int>(attrs),
                Flags138=Known<int>.Of(revive?0x200:0x202),
                Flags1448=Known<int>.Of(state.Data.Flags1448.Value&~0x1000000),
                Action140=Known<int>.Of(0),Callback148=Known<ulong>.Of(0x5bc85e),Callback150=Known<long>.Of(0),
                DispatchFlag158=Known<byte>.Of(1),
                C=Known<Recovered_RawNpcCommand>.Of(default),D=Known<Recovered_RawNpcCommand>.Of(default),
                S=Known<Recovered_RawNpcCommand>.Of(default) };
            return new(this,stop!.Proposed,after,sequence,!revive);
        }
    }
    internal void ValidateMetricLife(MetricLifePreparation p)
    {
        lock(state.Gate)
        {
            ArgumentNullException.ThrowIfNull(p);RequireMetricLifeBoundary();
            if(p.Applied || !ReferenceEquals(p.Authority,this) || !ReferenceEquals(p.Root,heldRoot) ||
                !ReferenceEquals(p.Binding,metricSpatial) || !ReferenceEquals(p.SourceWorld,metricSourceWorldOwner) || !ReferenceEquals(p.BeforeMetric,metric) ||
                !ReferenceEquals(p.Before,state.Data) || p.Revision!=revision ||
                p.QueueVersion!=state.Queue.MutationVersion || p.WorldRevision!=metricWorldRevision ||
                p.ExecutionSequence!=metricExecutionSequence || p.WasDead!=metricPracticeDead)
                throw new InvalidOperationException("metric_practice_life_stale");
        }
    }
    internal void ApplyMetricLife(MetricLifePreparation p)
    {
        lock(state.Gate)
        {
            ValidateMetricLife(p);
            state.Queue.Recovered_ClearCursors();metricLedger.Clear();metricCurrent=null;metricCompletedCurrent=null;
            metricRouteToken=null;metricEvents.Clear();metricExecutionSequence=p.AfterSequence;
            state.Data=p.After;metric=p.AfterMetric;metricPracticeDead=p.DeadAfter;
            revision++;metricWorldRevision++;p.Applied=true;
        }
    }
    internal void InitializeUnpublishedPracticeDead()
    {
        lock(state.Gate)
        {
            if(metric is null || metric.Moving || metric.LastCommandSequence!=0 || metricLedger.Count!=0 ||
                metricCurrent is not null || metricPracticeDead || state.Data.Attributes[2]!=1)
                throw new InvalidOperationException("metric_practice_dead_cold_not_fresh");
            // The root has not been published. The existing fresh writer builds
            // its positive-HP base, then this typed transition installs persisted 0.
            ApplyMetricLife(PrepareMetricLife(revision,1,100,false));
        }
    }
    // Named Root105 cold initialization. Old Practice100 admission stays exact.
    internal void InitializeUnpublishedRootEnemyDead()
    {
        lock(state.Gate)
        {
            if(metric is null || metric.Moving || metric.LastCommandSequence!=0 || metricLedger.Count!=0 ||
                metricCurrent is not null || metricPracticeDead || state.Data.Attributes[2]!=1 || state.Data.Attributes[1]!=105)
                throw new InvalidOperationException("metric_root_enemy_dead_cold_not_fresh");
            ApplyMetricLife(PrepareRootEnemyLife(revision,1,105,false));
        }
    }
    private NewMobileMetricHeartbeatResult ContinuePracticeDeadHold(AcceptedCoreFrame frame,FiniteHeartbeatObservations observations)
    {
        RequireMetricLifeBoundary();
        if(!metricPracticeDead || frame.Context.Frame is <1 or >uint.MaxValue ||
            !ReferenceEquals(observations.RootLifetime,heldRoot) || observations.ExpectedRevision!=revision ||
            observations.Player is not {} player || !ReferenceEquals(player.PlayerLifetime,player.PoolSlotPlayerLifetime))
            throw new InvalidOperationException("metric_practice_dead_hold_identity");
        var heartbeat=new FiniteHeartbeatResult(FiniteHeartbeatDisposition.NewPracticeDeadHold,0,
            "NEW practice dead hold; no source Player death/idle/maintenance executed",null,null,null,
            Array.Empty<FiniteHeartbeatTrace>(),Capture());
        return new(heartbeat,CaptureMetricCore(),Array.Empty<NewMobileMetricEvent>());
    }
}
