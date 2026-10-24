using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.RegionTopology;

namespace Jianxia2.MobileWorldRegions;

// NEW cross-version classification only. This never writes NPC location or membership.
public sealed class New_MobileSourcePointProjection
{
    public New_MobileWorldRegionOwner World { get; }
    public MetricPoint MetricAnchor { get; }
    public int AnchorScriptX { get; }
    public int AnchorScriptY { get; }
    public int AnchorNativeX { get; }
    public int AnchorNativeY { get; }
    public string PolicyId { get; }

    // Caller explicitly chooses the anchor pair. Same-map identity alone is NOT
    // evidence of corresponding entry points. Scale/axes reuse the NEW business
    // bridge's .32/- .16; neither is asserted to be an original GS/mobile transform.
    public New_MobileSourcePointProjection(New_MobileWorldRegionOwner world,
        MetricPoint metricAnchor, int sourceScriptX, int sourceScriptY, string policyId)
    {
        ArgumentNullException.ThrowIfNull(world);
        if (string.IsNullOrWhiteSpace(policyId)) throw new ArgumentException("explicit_new_anchor_policy_required");
        world.RequireLive();
        if (!world.Navigation.Contains(metricAnchor)) throw new ArgumentException("anchor_not_in_owned_navigation");
        var native = ScriptIntegerToNative(sourceScriptX, sourceScriptY);
        if (world.LocateNativePoint(native.X, native.Y) is null) throw new ArgumentException("anchor_outside_owned_wor");
        World = world; MetricAnchor = metricAnchor;
        AnchorScriptX = sourceScriptX; AnchorScriptY = sourceScriptY;
        AnchorNativeX = native.X; AnchorNativeY = native.Y; PolicyId = policyId;
    }

    public static New_MobileSourcePointProjection CreateFiniteNewPolicy(New_MobileWorldRegionOwner world)
    {
        ArgumentNullException.ThrowIfNull(world);
        const string singlePrefix=Jianxia2.Shared.SourceWorld.SourceSingleMapDisplayProfile.Profile+":";
        if(world.Map.IsSingleMapDomain)
        {
            var map=world.Map;
            string policy=map.WorldPolicy;
            if(!ReferenceEquals(world.Navigation.Map,map)||map.AllowsPortalTravel||
                !policy.StartsWith(singlePrefix,StringComparison.Ordinal)||policy.Length!=singlePrefix.Length+64||
                policy[singlePrefix.Length..].Any(c=>c is not (>= '0' and <= '9' or >= 'a' and <= 'f')))
                throw new InvalidOperationException("single_map_source_point_domain_identity");
            // The private immutable map was produced only by the strict domain compiler.
            // Its fresh-entry pair is distinct from any projection-reference NPC anchor.
            return new(world,new(map.BusinessAnchorX,map.BusinessAnchorZ),map.BusinessAnchorGsX,map.BusinessAnchorGsY,
                policy+"/NEW-compiled-fresh-entry-source-point-v1");
        }
        if(world.Map.WorldPolicy.StartsWith(singlePrefix,StringComparison.Ordinal))
            throw new InvalidOperationException("single_map_source_point_compiler_marker_required");
        if (world.Map.MobileMapId == 25 && world.Map.SourceGsMapId == 100)
            return new(world, new(world.Map.BusinessAnchorX, world.Map.BusinessAnchorZ),
                1607, 2970, "NEW-map25-existing-affine-source-anchor-v1");
        if (world.Map.MobileMapId == 8 && world.Map.SourceGsMapId == 105)
        {
            var arrival = MobileWalkPortal.ForMap(25);
            if (arrival.TargetMapId != 8 || arrival.TeleportPointId != 115)
                throw new NotSupportedException("finite_portal_anchor_identity_changed");
            return new(world, new(arrival.TargetX, arrival.TargetZ), 1594, 3198,
                "NEW-map8-portal115-selected-gs105-arrival-pair-v1");
        }
        throw new NotSupportedException("finite_source_point_map_unsupported");
    }

    // Original E4985B/E49876 integer subset only; no Lua floating conversion claimed.
    public static (int X, int Y) ScriptIntegerToNative(int x, int y)
        => (unchecked(x << 5), unchecked(y << 5));

    public New_MobileSourcePointSample? Classify(MetricNavigation actualNavigation, MetricPoint currentMetric)
    {
        World.RequireLive();
        if (!ReferenceEquals(actualNavigation, World.Navigation))
            throw new ArgumentException("foreign_navigation_owner");
        if (!actualNavigation.Contains(currentMetric)) return null;
        double x = AnchorNativeX + (currentMetric.X - MetricAnchor.X) / MetricProjection.MetricUnitsPerScriptX * 32;
        double y = AnchorNativeY + (currentMetric.Z - MetricAnchor.Z) / MetricProjection.MetricUnitsPerScriptY * 32;
        // NEW floor-to-native-unit quantization; not business Q16 or script floor.
        x = Math.Floor(x); y = Math.Floor(y);
        if (!double.IsFinite(x) || !double.IsFinite(y) || x < int.MinValue || x > int.MaxValue || y < int.MinValue || y > int.MaxValue) return null;
        int nx = (int)x, ny = (int)y;
        var location = World.LocateNativePoint(nx, ny);
        return location is null ? null : new(this, currentMetric, nx, ny, location);
    }
}

// Historical immutable sample, not a live lease or authenticated native motion.
// Consumers must revalidate the world lifetime and current metric before use.
public sealed record New_MobileSourcePointSample(New_MobileSourcePointProjection Projection,
    MetricPoint Metric, int ClassifiedNativeX, int ClassifiedNativeY,
    Recovered_NativeRegionLocation Location);
