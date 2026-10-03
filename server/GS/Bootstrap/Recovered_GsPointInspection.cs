using System.Collections.ObjectModel;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.WorldMap;

namespace Jianxia2.Server.GS.Bootstrap;

/// <summary>Exact signed32 GS integers, already in the query API's units. No scaling.</summary>
public readonly record struct GsInspectionPoint(int GsX, int GsY);
public sealed class GsPointInspectionRequest
{
    public const int MaxPoints = 64;
    public ReadOnlyCollection<GsInspectionPoint> Points { get; }
    public GsPointInspectionRequest(IEnumerable<GsInspectionPoint> points)
    {
        ArgumentNullException.ThrowIfNull(points);
        var copy = points.Take(MaxPoints + 1).ToArray();
        if (copy.Length is < 1 or > MaxPoints) throw new ArgumentException("Supply1..64 explicit GS integer point pairs");
        Points = Array.AsReadOnly(copy);
    }
}
public sealed record GsPointInspectionReport(bool Requested, bool PointInspectionSucceeded, bool Complete, string Status,
    int MapId, bool? AssignmentMatched, bool DescriptorAvailable, IReadOnlyList<MapResourceObservation> MetadataSources,
    IReadOnlyList<GsInspectionPoint> RequestedPoints, IReadOnlyList<Recovered_MapPointQuery> Results,
    Recovered_WorldMapCacheStatistics Cache, Recovered_MapMovementExecution Movement, bool WorldCreated, bool ScriptExecuted,
    IReadOnlyList<string> Boundaries);

/// <summary>Only Bootstrap supplies the descriptor obtained during this same byte-source inspection.</summary>
internal static class Recovered_GsPointInspection
{
    internal static GsPointInspectionReport Inspect(Recovered_GsFileSource source, Recovered_MapDescriptor? descriptor,
        MapInspectionReport map, GsPointInspectionRequest request)
    {
        var results = new List<Recovered_MapPointQuery>(); Recovered_WorldMapCacheStatistics cache = default;
        GsPointInspectionReport Report(bool success, bool complete, string status) => new(true, success, complete, status,
            map.MapId, map.AssignmentMatched, descriptor is not null, map.Resources, request.Points, results.AsReadOnly(), cache,
            Recovered_MapMovementExecution.NotPerformed, false, false, Array.AsReadOnly(new[] {
                "original GS signed32 integer coordinates supplied directly; no Lua<<5 or Unity conversion",
                "descriptor from same actual map_list/worldset/wor byte reads and explicit accepted assignment; no report JSON input",
                "Barrier and MapTrap knowledge remain independent; code0 is an original return code, not movement permission",
                "no explicit prior import; short present file preserves Known barrier0 and MissingPrior MapTrap",
                "catalog member miss means NotObserved, not original OS open failure or invented cleared grids",
                "NEW request cap64; per-request cache64 entries/262144 owned grid bytes; cache never persists across requests",
                "existing member acceptance8MiB is post bounded PAK decode32MiB; at most64 point source reads, not a total allocation/work cap",
                "existing Map100 integration metadata gate includes2048-region candidate cap; over-limit descriptor is not published",
                "metadata/full-map inspection has separate existing budgets and results; valid descriptor survives unrelated region rejection",
                "no movement, entities, callbacks, script execution, network or path planning"
            }));
        if (map.AssignmentMatched == false) return Report(false, true, "not_assigned_to_explicit_indices; points_not_queried");
        if (descriptor is null) return Report(false, false, "source_descriptor_unavailable; points_not_queried");
        var query = new Recovered_WorldMapQuery(descriptor, source, maxCacheEntries: GsPointInspectionRequest.MaxPoints,
            maxOwnedGridBytes: GsPointInspectionRequest.MaxPoints * 4096L);
        foreach (var point in request.Points) results.Add(query.QueryGsPoint(point.GsX, point.GsY));
        cache = query.CacheStatistics;
        bool allKnown = results.All(r => r.Status is Recovered_MapQueryStatus.Resolved or Recovered_MapQueryStatus.OutsideMap);
        return Report(allKnown, true, allKnown ? "requested_static_query_results_available; movement_not_performed" : "query_results_include_unknown_rejected_or_unsupported_fields");
    }
}
