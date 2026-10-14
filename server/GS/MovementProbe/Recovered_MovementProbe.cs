namespace Jianxia2.Server.GS.MovementProbe;

// Source ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.
// 0x6da1f2..0x6da482; SHA256 fab160c4508e01b873503cd66b24ee20004a10551451685d423a4a6fc644bf5e.
public static class Recovered_MovementProbe
{
    // NEW finite support domain; not a claim that every such delta is a legal GS movement step.
    public const int MaxDeltaFixed = 31 * 1024;

    public static ProbeResult Probe(ProbeInput input, IReadOnlyMovementTerrain terrain)
    {
        if (terrain is null) return Invalid("A stable terrain snapshot is required.");
        int regionCount;
        try { regionCount = terrain.RegionCount; }
        catch (MovementTerrainUnavailableException)
        { return Unsupported(0, "Terrain provider could not supply a stable region count."); }
        if (regionCount <= 0) return Invalid("RegionCount must be positive.");
        if (input.RegionIndex < 0 || input.RegionIndex >= regionCount)
            return Invalid("Initial region index is outside the supplied array.");
        if (input.GridX is < 0 or > 15 || input.GridY is < 0 or > 31)
            return Invalid("Initial grid must be X=0..15, Y=0..31.");
        if (input.FixedX is < 0 or > 32768 || input.FixedY is < 0 or > 32768)
            return Invalid("Initial fixed offsets must be 0..32768 inclusive.");
        if (input.DeltaFixedX is < -MaxDeltaFixed or > MaxDeltaFixed ||
            input.DeltaFixedY is < -MaxDeltaFixed or > MaxDeltaFixed)
            return Invalid("Each delta must be -31744..31744 inclusive.");

        int region = input.RegionIndex, x = input.GridX, y = input.GridY;
        // 0x6da222..0x6da22b. NEW domain guarantees no signed addition overflow.
        int fx = input.FixedX + input.DeltaFixedX, fy = input.FixedY + input.DeltaFixedY;
        // 0x6da230..0x6da290: X before Y; >=32768 crosses here, unlike commit's >32768.
        // NEW domain reduces each source loop to at most one iteration.
        if (fx < 0) { fx += 32768; --x; }
        if (fx > 32767) { fx -= 32768; ++x; }
        if (fy < 0) { fy += 32768; --y; }
        if (fy > 32767) { fy -= 32768; ++y; }

        // 0x6da294..0x6da40a: each Y neighbor is read from the region selected by X.
        ProbeResult? stop;
        if (x < 0)
        {
            stop = Cross(terrain, regionCount, ref region, NeighborAxis.NegativeX, 0x6da2ac, 0x6da2b7);
            if (stop.HasValue) return stop.Value;
            x += 16;
        }
        if (x > 15)
        {
            stop = Cross(terrain, regionCount, ref region, NeighborAxis.PositiveX, 0x6da30a, 0x6da315);
            if (stop.HasValue) return stop.Value;
            x -= 16;
        }
        if (y < 0)
        {
            stop = Cross(terrain, regionCount, ref region, NeighborAxis.NegativeY, 0x6da369, 0x6da374);
            if (stop.HasValue) return stop.Value;
            y += 32;
        }
        if (y > 31)
        {
            stop = Cross(terrain, regionCount, ref region, NeighborAxis.PositiveY, 0x6da3c7, 0x6da3d2);
            if (stop.HasValue) return stop.Value;
            y -= 32;
        }

        var target = new ProbeTarget(region, x, y, fx, fy);
        // 0x6da448 dynamic leaf; supported results already fit AL's zero-extension at 0x6da44d.
        var barrier = Recovered_DynamicBarrier.Query(target, terrain);
        if (barrier.Status != ProbeStatus.SourceReturn) return barrier;
        // 0x6da453..0x6da471: exact same region/grid triple, NOT an identity/ignore-self test.
        if (region == input.RegionIndex && x == input.GridX && y == input.GridY && barrier.SourceCode == 4)
            return new(ProbeStatus.SourceReturn, 0, 0x6da471, "Source same-region/grid 4-to-0 rule.", target);
        return new(ProbeStatus.SourceReturn, barrier.SourceCode, 0x6da478, "Source probe return.", target);
    }

    private static ProbeResult? Cross(IReadOnlyMovementTerrain terrain, int regionCount,
        ref int region, NeighborAxis axis, int readSite, int missingSite)
    {
        Observed<int> neighbor;
        try { neighbor = terrain.ReadNeighbor(region, axis); }
        catch (MovementTerrainUnavailableException)
        { return Unsupported(readSite, "Terrain provider could not supply a stable neighbor observation."); }
        if (!neighbor.IsKnown) return Unsupported(readSite, "Required neighbor field is unknown.");
        // Source checks exactly -1. Other negative/out-of-array values are NEW Unsupported.
        if (neighbor.Value == -1)
            return new(ProbeStatus.SourceReturn, 255, missingSite, "Source neighbor sentinel -1.", null);
        if (neighbor.Value < 0 || neighbor.Value >= regionCount)
            return Unsupported(readSite, "Neighbor index is outside the supplied region array.");
        // Repeated source neighbor loads collapse only under the NEW stable snapshot contract.
        region = neighbor.Value;
        return null;
    }

    private static ProbeResult Invalid(string reason) => new(ProbeStatus.InvalidInput, null, 0, reason, null);
    private static ProbeResult Unsupported(int site, string reason) => new(ProbeStatus.Unsupported, null, site, reason, null);
}
