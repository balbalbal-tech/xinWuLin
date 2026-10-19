using System.Collections.ObjectModel;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    // NEW nonlethal practice damage. This capability neither advances movement
    // nor calls the stationary ordinary-NPC health writer.
    internal sealed class MetricHealthPreparation
    {
        internal readonly FiniteWalkAuthority Authority;
        internal readonly object Root, Binding, Metric, Data;
        internal readonly long Revision, QueueVersion;
        internal readonly ulong WorldRevision;
        internal readonly int HpBefore, MaxHp, HpAfter;
        internal readonly WalkInitialState After;
        internal bool Applied;
        internal MetricHealthPreparation(FiniteWalkAuthority authority, object root, object binding,
            object metric, object data, long revision, long queueVersion, ulong worldRevision,
            int before, int max, int after, WalkInitialState replacement)
        { Authority=authority;Root=root;Binding=binding;Metric=metric;Data=data;Revision=revision;
          QueueVersion=queueVersion;WorldRevision=worldRevision;HpBefore=before;MaxHp=max;HpAfter=after;After=replacement; }
    }
    private void RequireMetricHealthBoundary()
    {
        RefuseReentry();RequireLiveHeldBinding();ReadCurrentMetricWorld();ValidateMetricLedger();
        if(!metricRepeated || metric is null || metricSpatial is not {Revoked:false} ||
            metricSpatialTransfer is not null || metricFrame is not null || pending is not null ||
            state.Data.Kind15C!=Known<int>.Of(1) || !state.Data.Flags138.IsKnown ||
            (state.Data.Flags138.Value&0x80)!=0)
            throw new InvalidOperationException("metric_health_boundary");
    }
    internal MetricHealthPreparation PrepareMetricHealth(long expectedRevision,int hp,int maxHp,int hpAfter)
        =>PrepareMetricHealthCore(expectedRevision,hp,maxHp,hpAfter,false);
    internal MetricHealthPreparation PrepareRootEnemyHealth(long expectedRevision,int hp,int maxHp,int hpAfter)
        =>PrepareMetricHealthCore(expectedRevision,hp,maxHp,hpAfter,true);
    private MetricHealthPreparation PrepareMetricHealthCore(long expectedRevision,int hp,int maxHp,int hpAfter,bool rootEnemy)
    {
        lock(state.Gate)
        {
            RequireMetricHealthBoundary();
            if(revision!=expectedRevision || maxHp!=(rootEnemy?105:100) || hp<1 || hp>maxHp || hpAfter<1 || hpAfter>hp ||
                !state.Data.Attributes.TryGetValue(1,out int actualMax) || actualMax!=maxHp ||
                !state.Data.Attributes.TryGetValue(2,out int actualHp) || actualHp!=hp)
                throw new InvalidOperationException("metric_health_expected_owner");
            _=checked(revision+1);
            var after=state.Data with {Attributes=new ReadOnlyDictionary<int,int>(new Dictionary<int,int>(state.Data.Attributes){[2]=hpAfter})};
            return new(this,heldRoot!,metricSpatial!,metric!,state.Data,revision,state.Queue.MutationVersion,
                metricWorldRevision,hp,maxHp,hpAfter,after);
        }
    }
    internal void ValidateMetricHealth(MetricHealthPreparation p)
    {
        lock(state.Gate)
        {
            ArgumentNullException.ThrowIfNull(p);RequireMetricHealthBoundary();
            if(p.Applied || !ReferenceEquals(p.Authority,this) || !ReferenceEquals(p.Root,heldRoot) ||
                !ReferenceEquals(p.Binding,metricSpatial) || !ReferenceEquals(p.Metric,metric) ||
                !ReferenceEquals(p.Data,state.Data) || p.Revision!=revision ||
                p.QueueVersion!=state.Queue.MutationVersion || p.WorldRevision!=metricWorldRevision ||
                state.Data.Attributes[1]!=p.MaxHp || state.Data.Attributes[2]!=p.HpBefore)
                throw new InvalidOperationException("metric_health_preparation_stale");
        }
    }
    internal void ApplyMetricHealth(MetricHealthPreparation p)
    {
        lock(state.Gate)
        {
            ValidateMetricHealth(p);
            // HeldCurrentBridge reads these attributes for the actual root.
            state.Data=p.After;revision++;p.Applied=true;
        }
    }
}
