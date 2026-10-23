namespace Jianxia2.Server.GS.SourceSpawnSelection;

public readonly record struct SourceAnchor(int X, int Y);
public readonly record struct SelectorRandomDraw(uint Before, uint After, uint Bound, uint Value);
public sealed record SourceSelectionResult(int AnchorIndex, SourceAnchor Anchor, SourceAnchor Selected,
    int Direction64, int AcceptedProbeSteps, int TerrainQueries, IReadOnlyList<SelectorRandomDraw> RandomDraws);

/// <summary>Pure finite translation of original 6dca70..6dce52, NOT a world admission API.
/// The caller owns the actual shared RNG state and per-DAT anchor counters across calls.
/// Terrain is the original byte-valued query including occupancy, never a Unity/nav boolean.
/// Unknown terrain throws without rolling back prior RNG/counter consumption. No seed is invented.</summary>
public static class Recovered_InitialPointSelector
{
    // Original g_nCos / g_nSin 64 DWORD tables, independently checked against existing SourceDirectionMath.
    private static readonly int[] Cos = [0,-100,-199,-297,-391,-482,-568,-649,-724,-791,-851,-903,-946,-979,-1004,-1019,-1024,-1019,-1004,-979,-946,-903,-851,-791,-724,-649,-568,-482,-391,-297,-199,-100,0,100,199,297,391,482,568,649,724,791,851,903,946,979,1004,1019,1024,1019,1004,979,946,903,851,791,724,649,568,482,391,297,199,100];
    private static readonly int[] Sin = [1024,1019,1004,979,946,903,851,791,724,649,568,482,391,297,199,100,0,-100,-199,-297,-391,-482,-568,-649,-724,-791,-851,-903,-946,-979,-1004,-1019,-1024,-1019,-1004,-979,-946,-903,-851,-791,-724,-649,-568,-482,-391,-297,-199,-100,0,100,199,297,391,482,568,649,724,791,851,903,946,979,1004,1019];

    public static SourceSelectionResult Select(IReadOnlyList<SourceAnchor> anchors, int nativeAnchorNumberOperand,
        int[] anchorUseCounts, ref uint sharedRandomState, Func<int, int, byte?> originalTerrain)
    {
        ArgumentNullException.ThrowIfNull(anchors); ArgumentNullException.ThrowIfNull(anchorUseCounts);
        ArgumentNullException.ThrowIfNull(originalTerrain);
        // Native count is signed short. Invalid pointers/counts have no safe native outcome; reject explicitly.
        if (anchors.Count is <1 or >short.MaxValue || anchorUseCounts.Length != anchors.Count)
            throw new ArgumentException("source_selector_anchor_count");
        var snapshot = anchors.ToArray();
        // The finite implementation excludes native signed coordinate overflow, not clamps/relocates it.
        if (snapshot.Any(p => p.X < int.MinValue + 498 || p.X > int.MaxValue - 498 ||
            p.Y < int.MinValue + 498 || p.Y > int.MaxValue - 498))
            throw new ArgumentOutOfRangeException(nameof(anchors), "source_selector_coordinate_domain");
        var draws = new List<SelectorRandomDraw>(2); int queries = 0;
        byte Terrain(int x, int y)
        { queries++; return originalTerrain(x, y) ?? throw new InvalidOperationException("source_selector_terrain_unknown"); }
        int selected = -1;
        if (snapshot.Length <= nativeAnchorNumberOperand)
        {
            for (int i = 0; i < snapshot.Length; i++)
            {
                if (anchorUseCounts[i] != 0) continue;
                byte value = Terrain(snapshot[i].X, snapshot[i].Y);
                if (value is 0 or 4) { selected = i; break; }
            }
        }
        if (selected < 0) selected = (int)Next(ref sharedRandomState, (uint)snapshot.Length, draws);
        // Native increments before direction RNG and before all probe queries. No rollback on later failure.
        anchorUseCounts[selected] = unchecked(anchorUseCounts[selected] + 1);
        int direction = (int)Next(ref sharedRandomState, 64, draws);
        SourceAnchor anchor = snapshot[selected]; int lastX = 0, lastY = 0, accepted = 0;
        for (int step = 1; step <= 249; step++)
        {
            int dx = (Cos[direction] * 2 * step) >> 10;
            int dy = (Sin[direction] * 2 * step) >> 10;
            if (Terrain(anchor.X + dx, anchor.Y + dy) != 0) break;
            lastX = dx; lastY = dy; accepted = step;
        }
        return new(selected, anchor, new(anchor.X + lastX, anchor.Y + lastY), direction, accepted, queries, draws.AsReadOnly());
    }

    // f628c6 exact uint32 wrap and unsigned remainder; bound 0 does not advance state.
    public static uint Next(ref uint state, uint bound, ICollection<SelectorRandomDraw>? trace = null)
    {
        uint before = state;
        if (bound != 0) state = unchecked(state * 0xf25U + 0x7385U);
        uint value = bound == 0 ? 0 : state % bound;
        trace?.Add(new(before, state, bound, value)); return value;
    }
}
