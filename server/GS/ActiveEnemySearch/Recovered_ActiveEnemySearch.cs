namespace Jianxia2.Server.GS.ActiveEnemySearch;

/// <summary>Pure reduction of supplied ORIGINAL region-list observations for
/// e0a656 -> 641c32 -> 641ab4 -> 6422fe. Not a live world search or virtual callback.
/// Callers must not treat a successful result as a source-ownership capability.</summary>
public static class Recovered_ActiveEnemySearch
{
    public static SearchResult Evaluate(Table5SearchObservations input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var strategy = Recovered_Table5Strategy.Resolve(input.TableAi);
        if (strategy.Strategy is null) return Unsupported(strategy.BoundaryPc, strategy.Detail);
        // NEW representation guard: only a full current-region plus eight native
        // neighbor slots can represent 641ab4. Negative neighbor indices are skipped.
        if (input.CurrentRegion is null || input.EightNeighborsInNativeOrder is null ||
            input.EightNeighborsInNativeOrder.Count != 8)
            return Unsupported(0x641ab4, "Incomplete region observation shape; expected current plus eight neighbors.");
        try
        {
            int vision = Read(input.VisionF10, 0xe0a675, "source +f10");
            int currentIndex = Read(input.CurrentRegion7C, 0x641b01, "source +7c");
            int suppliedIndex = Read(input.CurrentRegion.RegionIndex, 0x641b01, "current region index");
            if (currentIndex < 0 || suppliedIndex != currentIndex)
                return Unsupported(0x641b01, "NEW observation guard: current region is invalid or mismatched.");
            SearchCandidate? winner = null;
            int best = 0xffff;
            VisitRegion(input.CurrentRegion);
            foreach (var neighbor in input.EightNeighborsInNativeOrder)
            {
                if (neighbor is null) return Unsupported(0x641b78, "Unknown neighbor slot.");
                if (Read(neighbor.RegionIndex, 0x641b78, "neighbor region index") < 0) continue;
                VisitRegion(neighbor);
            }
            if (winner is null) return NoEnemy(0xe0a69e, "No candidate passed the original list filters.");
            // Deliberately AFTER nearest selection: this is not a list filter and
            // must not fall back to a farther candidate when the closest has 80000.
            if ((Read(winner.Flags1448, 0xe0a6ac, "selected target +1448") & 0x80000) != 0)
                return NoEnemy(0xe0a6b3, "Nearest candidate rejected by post-selection 80000; no fallback.");
            int index = Read(winner.Index0C, 0xe0a6cc, "selected target +0c");
            if (index == 0) return NoEnemy(0xe0a6d8, "Selected target returned source index zero; no fallback.");
            return new(SearchDisposition.Selected, 0xe0a6d8, index, best, winner,
                "Original search leaf result only; not acquisition or live-owner success.");

            void VisitRegion(SearchRegionObservation region)
            {
                if (!Read(region.CompleteOriginalOrder, 0x642364, "complete original-order region list") || region.Candidates is null)
                    throw new UnknownInput(0x642364, "Region list is incomplete or missing; no partial success.");
                // 6422fe obtains source coordinates even for an empty list.
                var sourcePoint = Read(input.Coordinates5FFC8A, 0x642358, "source 5ffc8a coordinates");
                SearchCandidate? local = null;
                int localBest = 0xffff;
                foreach (var candidate in region.Candidates)
                {
                    if (candidate is null) throw new UnknownInput(0x64238c, "Unknown pool lookup observation.");
                    if (Read(candidate.PoolPointerIsNull, 0x642395, "pool pointer")) continue;
                    if (Read(candidate.Uid08, 0x6423a7, "target +08 UID") == 0) continue;
                    int kind = Read(input.Kind15C, 0x6423be, "source +15c kind");
                    int relation = kind == 13
                        ? Read(candidate.Relation4C8F0A, 0x6423f7, "indexed relation helper 4c8f0a")
                        : Read(candidate.Relation4C8DC8, 0x642417, "pointer relation helper 4c8dc8");
                    if ((relation & 8) == 0) continue;
                    uint flags = Read(candidate.Flags1448, 0x5d0b18, "target +1448");
                    if ((flags & 8) != 0) continue;
                    if (!Read(candidate.AiPointerFA0IsNull, 0x5d0b3a, "target EF8 AI pointer") &&
                        Read(candidate.AiVirtual20AtZero, 0x5d0b68, "target AI virtual +20(0) result") == 0) continue;
                    int action = Read(candidate.Action140, 0x642463, "target +140 action");
                    if (action is 5 or 6) continue;
                    if ((Read(candidate.AttributeC2, 0x6424a5, "target attribute c2") & 1) != 0) continue;
                    var targetPoint = Read(candidate.Coordinates5FFC8A, 0x6424c9, "target 5ffc8a coordinates");
                    int distance = NativeManhattan(sourcePoint, targetPoint);
                    if (distance >= vision || distance >= localBest) continue;
                    localBest = distance;
                    local = candidate;
                }
                // Each region has its own 0xffff initial best; cross-region ties
                // retain the current/earlier region, exactly 641bfe..641c0c.
                if (localBest < best) { best = localBest; winner = local; }
            }
        }
        catch (UnknownInput ex) { return Unsupported(ex.Pc, ex.Message); }
    }

    // Machine instructions use wrapped signed int32 sub/abs/add, not Math.Abs,
    // checked arithmetic, long arithmetic, or a Euclidean circle.
    public static int NativeManhattan(SearchPoint a, SearchPoint b)
    {
        unchecked
        {
            int x = a.X - b.X, y = a.Y - b.Y;
            int sx = x >> 31, sy = y >> 31;
            return ((x ^ sx) - sx) + ((y ^ sy) - sy);
        }
    }
    private static T Read<T>(SearchObserved<T> value, uint pc, string name) =>
        value.IsKnown ? value.Value : throw new UnknownInput(pc, "Unknown " + name + ".");
    private static SearchResult Unsupported(uint pc, string detail) => new(SearchDisposition.Unsupported, pc, 0, null, null, detail);
    private static SearchResult NoEnemy(uint pc, string detail) => new(SearchDisposition.NoEnemy, pc, 0, null, null, detail);
    private sealed class UnknownInput(uint pc, string message) : Exception(message) { public uint Pc { get; } = pc; }
}
