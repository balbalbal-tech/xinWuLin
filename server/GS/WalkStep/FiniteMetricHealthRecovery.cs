using System.Collections.ObjectModel;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    // Exact live Player health increase capability. The admitted medicine policy
    // owns the source arithmetic; this capability only commits its proved result.
    // Only attrs2 changes; original regeneration counters and movement are retained.
    internal sealed class MetricHealthRecoveryPreparation
    {
        internal readonly FiniteWalkAuthority Authority;
        internal readonly object Root, Binding, Metric, Data;
        internal readonly long Revision, QueueVersion;
        internal readonly ulong WorldRevision;
        internal readonly int HpBefore, MaxHp, HpAfter;
        internal int Recovered=>HpAfter-HpBefore;
        internal readonly WalkInitialState After;
        internal bool Applied;
        internal MetricHealthRecoveryPreparation(FiniteWalkAuthority authority, object root, object binding,
            object metric, object data, long revision, long queueVersion, ulong worldRevision,
            int before, int max, int after, WalkInitialState replacement)
        { Authority=authority;Root=root;Binding=binding;Metric=metric;Data=data;Revision=revision;
          QueueVersion=queueVersion;WorldRevision=worldRevision;HpBefore=before;MaxHp=max;HpAfter=after;After=replacement; }
    }
    internal MetricHealthRecoveryPreparation PrepareMetricHealthRecovery(long expectedRevision,int hp,int maxHp,int hpAfter)
        =>PrepareMetricHealthRecoveryCore(expectedRevision,hp,maxHp,hpAfter,false);
    // Named Root105 medicine boundary. The old Practice100 entry is unchanged.
    internal MetricHealthRecoveryPreparation PrepareRootMedicineHealthRecovery(long expectedRevision,int hp,int maxHp,int hpAfter)
        =>PrepareMetricHealthRecoveryCore(expectedRevision,hp,maxHp,hpAfter,true);
    private MetricHealthRecoveryPreparation PrepareMetricHealthRecoveryCore(long expectedRevision,int hp,int maxHp,int hpAfter,bool rootMedicine)
    {
        lock(state.Gate)
        {
            RequireMetricManaBoundary();
            if(!state.Data.Attributes.TryGetValue(0x9b,out int inversion)||inversion!=0)
                throw new InvalidOperationException("metric_health_recovery_unsupported_attr9b");
            if(revision!=expectedRevision || maxHp!=(rootMedicine?105:100) || hp<1 || hp>=maxHp || hpAfter<=hp || hpAfter>maxHp ||
                !state.Data.Attributes.TryGetValue(1,out int actualMax) || actualMax!=maxHp ||
                !state.Data.Attributes.TryGetValue(2,out int actualHp) || actualHp!=hp)
                throw new InvalidOperationException("metric_health_recovery_expected_owner");
            _=checked(revision+1);
            var after=state.Data with {Attributes=new ReadOnlyDictionary<int,int>(new Dictionary<int,int>(state.Data.Attributes){[2]=hpAfter})};
            return new(this,heldRoot!,metricSpatial!,metric!,state.Data,revision,state.Queue.MutationVersion,
                metricWorldRevision,hp,maxHp,hpAfter,after);
        }
    }
    internal void ValidateMetricHealthRecovery(MetricHealthRecoveryPreparation p)
    {
        lock(state.Gate)
        {
            ArgumentNullException.ThrowIfNull(p);RequireMetricManaBoundary();
            if(!state.Data.Attributes.TryGetValue(0x9b,out int inversion)||inversion!=0)
                throw new InvalidOperationException("metric_health_recovery_unsupported_attr9b");
            if(p.Applied || !ReferenceEquals(p.Authority,this) || !ReferenceEquals(p.Root,heldRoot) ||
                !ReferenceEquals(p.Binding,metricSpatial) || !ReferenceEquals(p.Metric,metric) ||
                !ReferenceEquals(p.Data,state.Data) || p.Revision!=revision ||
                p.QueueVersion!=state.Queue.MutationVersion || p.WorldRevision!=metricWorldRevision ||
                state.Data.Attributes[1]!=p.MaxHp || state.Data.Attributes[2]!=p.HpBefore)
                throw new InvalidOperationException("metric_health_recovery_preparation_stale");
        }
    }
    internal void ApplyMetricHealthRecovery(MetricHealthRecoveryPreparation p)
    {
        lock(state.Gate)
        {
            ValidateMetricHealthRecovery(p);
            // HeldCurrentBridge reads these attributes for the actual root.
            state.Data=p.After;revision++;p.Applied=true;
        }
    }
}
