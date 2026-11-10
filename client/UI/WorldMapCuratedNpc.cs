namespace Jianxia2.Client.UI;

// Original left-list eligibility and current catalog role are separate.
// Source758 across79 maps; only757 exact current Npc-role matches are indexed.
// NEW readonly presentation, never a runtime population or interaction grant.
public static class WorldMapCuratedNpc
{
    // Historical Quanzhou constants retained for callers documenting the old subset.
    public const uint RecoveredMapId=25;
    public const int SourceCandidateCount=51;
    public static int IndexedCandidateCount=>WorldMapCuratedSourceIndex.Rows.Length;
    private static readonly IReadOnlyDictionary<uint,WorldMapCuratedSourceIndex.Row> BySpawn=
        WorldMapCuratedSourceIndex.Rows.ToDictionary(row=>row.Spawn);
    private static readonly IReadOnlyDictionary<uint,int> IndexedCounts=
        WorldMapCuratedSourceIndex.Rows.GroupBy(row=>row.Map).ToDictionary(group=>group.Key,group=>group.Count());
    public static int SourceCandidateCountFor(uint mapId)=>WorldMapCuratedSourceIndex.OriginalCandidateCounts.TryGetValue(mapId,out int count)?count:0;
    public static int IndexedCandidateCountFor(uint mapId)=>IndexedCounts.TryGetValue(mapId,out int count)?count:0;
    public static bool Supported(uint mapId)=>IndexedCounts.ContainsKey(mapId);
    public static IReadOnlyList<WorldMapCatalogNpc> Find(WorldMapCatalog catalog,uint mapId,string? text="")
    {
        ArgumentNullException.ThrowIfNull(catalog);
        if(!Supported(mapId))return Array.AsReadOnly(Array.Empty<WorldMapCatalogNpc>());
        string query=text?.Trim()??"";
        return Array.AsReadOnly(catalog.Npcs.Where(row=>row.MapId==mapId&&row.SourceNpc&&!row.Monster&&
            BySpawn.TryGetValue(row.SpawnId,out var source)&&source.Map==row.MapId&&row.PrototypeId==source.Prototype&&row.Name==source.Name&&
            row.X==source.X&&row.Z==source.Z&&WorldMapEntityQuery.Matches(row,query))
            .OrderBy(row=>BySpawn[row.SpawnId].Order).ThenBy(row=>row.SpawnId).ToArray());
        // Stable spawn-ID tie ordering is NEW; no name/order grouping drops instances.
    }
}
