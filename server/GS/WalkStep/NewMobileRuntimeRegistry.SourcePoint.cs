using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;

namespace Jianxia2.Server.GS.WalkStep;

// Read-only historical observation. This is not a transfer/membership commit token.
public sealed record NewMobileCurrentSourcePoint(object RootLifetime, object SpatialBindingLifetime, string RootIdentity,
    uint SourceId, long SlotGeneration, MetricLifetime MetricLifetime, uint SpeedEpoch,
    NewMobileMetricSnapshot Metric, New_MobileSourcePointSample ComputedPoint)
{
    public string Provenance => "NEW-current-registry-metric-source-point-observation-v1";
}

public sealed partial class NewMobileRuntimeRegistry
{
    public sealed class SourcePointReader
    {
        internal readonly NewMobileRuntimeRegistry Registry;
        internal readonly NewMobileRuntimeHandle Handle;
        internal readonly New_MobileSourcePointProjection Projection;
        internal readonly object Root, Binding;
        internal readonly uint Epoch;
        internal readonly MetricLifetime Lifetime;
        internal SourcePointReader(NewMobileRuntimeRegistry registry, NewMobileRuntimeHandle handle,
            New_MobileSourcePointProjection projection, object root, FiniteWalkAuthority.SourcePointRead initial)
        {
            Registry=registry; Handle=handle; Projection=projection; Root=root;
            Binding=initial.Binding; Epoch=initial.SpeedEpoch; Lifetime=initial.Metric.State.Lifetime;
        }
        public NewMobileCurrentSourcePoint Capture() => Registry.ReadSourcePoint(this);
    }

    public SourcePointReader CreateSourcePointReader(NewMobileRuntimeHandle handle, New_MobileWorldRegionOwner world)
    {
        ArgumentNullException.ThrowIfNull(world);
        lock (gate)
        {
            var entry=Resolve(handle);
            if (!IsMetric || !ReferenceEquals(navigation,world.Navigation) ||
                !ReferenceEquals(navigation!.Map,world.Map))
                throw new InvalidOperationException("exact_registry_navigation_world_required");
            var projection=New_MobileSourcePointProjection.CreateFiniteNewPolicy(world);
            var initial=entry.Authority.ReadSourcePointOwned(projection,entry.Root);
            RequireSourcePointLifetime(handle,initial.Metric.State.Lifetime);
            return new(this,handle,projection,entry.Root,initial);
        }
    }

    private NewMobileCurrentSourcePoint ReadSourcePoint(SourcePointReader reader)
    {
        lock (gate)
        {
            if (!ReferenceEquals(reader.Registry,this)) throw new InvalidOperationException("foreign_source_point_reader");
            var entry=Resolve(reader.Handle);
            if (!ReferenceEquals(entry.Root,reader.Root) || !ReferenceEquals(navigation,reader.Projection.World.Navigation) ||
                !ReferenceEquals(navigation!.Map,reader.Projection.World.Map))
                throw new InvalidOperationException("source_point_reader_owner_changed");
            var current=entry.Authority.ReadSourcePointOwned(reader.Projection,entry.Root,reader.Binding,reader.Epoch);
            RequireSourcePointLifetime(reader.Handle,current.Metric.State.Lifetime);
            if (current.Metric.State.Lifetime != reader.Lifetime)
                throw new InvalidOperationException("source_point_metric_lifetime_changed");
            var h=reader.Handle;
            return new(entry.Root,current.Binding,h.Identity,h.SourceId,h.SlotGeneration,current.Metric.State.Lifetime,
                current.SpeedEpoch,current.Metric,current.Point);
        }
    }
    private static void RequireSourcePointLifetime(NewMobileRuntimeHandle handle, MetricLifetime lifetime)
    {
        var input=handle.Input;
        var expected=new MetricLifetime(ulong.Parse(input.CharacterId,System.Globalization.CultureInfo.InvariantCulture),
            checked((ulong)input.CharacterGeneration),checked((ulong)input.SelectionEpoch));
        if (lifetime != expected) throw new InvalidOperationException("exact_handle_metric_lifetime_required");
    }

}
