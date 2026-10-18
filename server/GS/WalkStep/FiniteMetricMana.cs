using System.Collections.ObjectModel;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    // Exact live Player MP8 (GS46) and NEW isolated MP1 (GS2359 demo) capabilities.
    // Only attrs15 changes; original regeneration counters and movement are retained.
    internal sealed class MetricManaPreparation
    {
        internal readonly FiniteWalkAuthority Authority;
        internal readonly object Root, Binding, Metric, Data;
        internal readonly long Revision, QueueVersion;
        internal readonly ulong WorldRevision;
        internal readonly int MpBefore, MaxMp, MpAfter;
        internal int Cost=>MpBefore-MpAfter;
        internal readonly WalkInitialState After;
        internal bool Applied;
        internal MetricManaPreparation(FiniteWalkAuthority authority, object root, object binding,
            object metric, object data, long revision, long queueVersion, ulong worldRevision,
            int before, int max, int after, WalkInitialState replacement)
        { Authority=authority;Root=root;Binding=binding;Metric=metric;Data=data;Revision=revision;
          QueueVersion=queueVersion;WorldRevision=worldRevision;MpBefore=before;MaxMp=max;MpAfter=after;After=replacement; }
    }
    private void RequireMetricManaBoundary()
    {
        RequireMetricLifeBoundary();
        if(metricPracticeDead || state.Data.Flags138!=Known<int>.Of(0x200) ||
            !state.Data.Attributes.TryGetValue(2,out int hp) || hp<1)
            throw new InvalidOperationException("metric_mana_alive_boundary");
    }
    internal MetricManaPreparation PrepareMetricMana(long expectedRevision,int mp,int maxMp,int mpAfter)=>
        PrepareMetricManaExact(expectedRevision,mp,maxMp,mpAfter,8);
    internal MetricManaPreparation PrepareTumoDemoMana(long expectedRevision,int mp,int maxMp)=>
        PrepareMetricManaExact(expectedRevision,mp,maxMp,checked(mp-1),1);
    // Exact source GS24 level1 cost2; Host catalog/wholecommit authority is separate.
    internal MetricManaPreparation PrepareZhanmoMana(long expectedRevision,int mp,int maxMp)=>
        PrepareMetricManaExact(expectedRevision,mp,maxMp,checked(mp-2),2);
    // Exact source GS27 level1 cost5; Host catalog/wholecommit authority is separate.
    internal MetricManaPreparation PrepareRanmuMana(long expectedRevision,int mp,int maxMp)=>
        PrepareMetricManaExact(expectedRevision,mp,maxMp,checked(mp-5),5);
    // Exact source GS25 level1 cost3; Host catalog/wholecommit authority is separate.
    internal MetricManaPreparation PrepareFengmoMana(long expectedRevision,int mp,int maxMp)=>
        PrepareMetricManaExact(expectedRevision,mp,maxMp,checked(mp-3),3);
    // Exact source GS28 level1 cost6; Host catalog/wholecommit authority is separate.
    internal MetricManaPreparation PrepareWuchangMana(long expectedRevision,int mp,int maxMp)=>
        PrepareMetricManaExact(expectedRevision,mp,maxMp,checked(mp-6),6);
    // Exact source GS31 level1 cost14; Host catalog/wholecommit authority is separate.
    internal MetricManaPreparation PrepareDamoMana(long expectedRevision,int mp,int maxMp)=>
        PrepareMetricManaExact(expectedRevision,mp,maxMp,checked(mp-14),14);
    private MetricManaPreparation PrepareMetricManaExact(long expectedRevision,int mp,int maxMp,int mpAfter,int exactCost)
    {
        lock(state.Gate)
        {
            RequireMetricManaBoundary();
            if(revision!=expectedRevision || maxMp is <1 or >1000000 || mp<exactCost || mp>maxMp || mpAfter!=mp-exactCost ||
                !state.Data.Attributes.TryGetValue(14,out int actualMax) || actualMax!=maxMp ||
                !state.Data.Attributes.TryGetValue(15,out int actualMp) || actualMp!=mp)
                throw new InvalidOperationException("metric_mana_expected_owner");
            _=checked(revision+1);
            var after=state.Data with {Attributes=new ReadOnlyDictionary<int,int>(new Dictionary<int,int>(state.Data.Attributes){[15]=mpAfter})};
            return new(this,heldRoot!,metricSpatial!,metric!,state.Data,revision,state.Queue.MutationVersion,
                metricWorldRevision,mp,maxMp,mpAfter,after);
        }
    }
    internal void ValidateMetricMana(MetricManaPreparation p)
    {
        lock(state.Gate)
        {
            ArgumentNullException.ThrowIfNull(p);RequireMetricManaBoundary();
            if(p.Applied || !ReferenceEquals(p.Authority,this) || !ReferenceEquals(p.Root,heldRoot) ||
                !ReferenceEquals(p.Binding,metricSpatial) || !ReferenceEquals(p.Metric,metric) ||
                !ReferenceEquals(p.Data,state.Data) || p.Revision!=revision ||
                p.QueueVersion!=state.Queue.MutationVersion || p.WorldRevision!=metricWorldRevision ||
                state.Data.Attributes[14]!=p.MaxMp || state.Data.Attributes[15]!=p.MpBefore)
                throw new InvalidOperationException("metric_mana_preparation_stale");
        }
    }
    internal void ApplyMetricMana(MetricManaPreparation p)
    {
        lock(state.Gate)
        {
            ValidateMetricMana(p);
            // HeldCurrentBridge reads these attributes for the actual root.
            state.Data=p.After;revision++;p.Applied=true;
        }
    }
}
