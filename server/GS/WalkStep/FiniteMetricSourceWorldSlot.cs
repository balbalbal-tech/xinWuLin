using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    private New_MobileWorldRegionOwner? metricSourceWorldOwner;
    private static void RequireSourceWorldLive(New_MobileWorldRegionOwner world)
    {
        if(world.IsRetired)throw new InvalidOperationException("mobile_world_region_owner_retired");
    }
    // Null means the pre-metric source location still supplies this byte range.
    // A present unknown value means metric mode has no admitted loaded world.
    private Known<int>? ReadMetricSourceWorldSlot()
    {
        if(metric is null)return null;
        if(metricSourceWorldOwner is null)return default(Known<int>);
        RequireSourceWorldLive(metricSourceWorldOwner);
        if(!ReferenceEquals(metricNavigation,metricSourceWorldOwner.Navigation))
            throw new InvalidOperationException("metric_source_world_navigation_changed");
        return Known<int>.Of(metricSourceWorldOwner.WorldIndex);
    }
    internal void BindMetricSourceWorldSlot(New_MobileWorldRegionOwner world)
    {
        ArgumentNullException.ThrowIfNull(world);
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();ReadCurrentMetricWorld();RequireSourceWorldLive(world);
            if(metricSourceWorldOwner is not null||!ReferenceEquals(metricNavigation,world.Navigation)||
               !ReferenceEquals(metricNavigation!.Map,world.Map))
                throw new InvalidOperationException("metric_source_world_binding_identity");
            metricSourceWorldOwner=world;
        }
    }
    private void ValidateMetricWorldSlotTransfer(MetricNavigation destination,New_MobileWorldRegionOwner? world)
    {
        if(metricSourceWorldOwner is null&&world is null)return; // older unbound profiles remain unknown
        if(metricSourceWorldOwner is null||world is null)
            throw new InvalidOperationException("metric_transfer_source_world_binding_mismatch");
        RequireSourceWorldLive(metricSourceWorldOwner);RequireSourceWorldLive(world);
        if(!ReferenceEquals(metricNavigation,metricSourceWorldOwner.Navigation)||
           !ReferenceEquals(destination,world.Navigation)||!ReferenceEquals(destination.Map,world.Map)||
           ReferenceEquals(metricSourceWorldOwner,world))
            throw new InvalidOperationException("metric_transfer_source_world_identity");
    }
}
