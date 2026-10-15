using Jianxia2.MobileWorldRegions;

namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    internal sealed record SourcePointRead(object Binding, uint SpeedEpoch,
        NewMobileMetricSnapshot Metric, New_MobileSourcePointSample Point);

    // Called inside the Registry gate; all current spatial/metric facts are read
    // again inside the authority gate. No input coordinates or commit permit.
    internal SourcePointRead ReadSourcePointOwned(New_MobileSourcePointProjection projection,
        object expectedRoot, object? expectedBinding = null, uint? expectedSpeedEpoch = null)
    {
        lock (state.Gate)
        {
            RefuseReentry(); RequireLiveHeldBinding(); ReadCurrentMetricWorld();
            var binding = metricSpatial ?? throw new InvalidOperationException("metric_spatial_binding_required");
            if (binding.Revoked || !ReferenceEquals(heldRoot, expectedRoot) ||
                (expectedBinding is not null && !ReferenceEquals(binding, expectedBinding)) ||
                (expectedSpeedEpoch.HasValue && binding.SpeedEpoch != expectedSpeedEpoch.Value) ||
                !ReferenceEquals(binding.Navigation, projection.World.Navigation) ||
                !ReferenceEquals(binding.Navigation.Map, projection.World.Map))
                throw new InvalidOperationException("exact_current_source_point_binding_required");
            var current = CaptureMetricCore();
            var point = projection.Classify(binding.Navigation, current.State.Position)
                ?? throw new NotSupportedException("current_metric_source_point_outside_supported_wor");
            return new(binding, binding.SpeedEpoch, current, point);
        }
    }
}
