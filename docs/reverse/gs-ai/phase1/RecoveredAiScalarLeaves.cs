// Isolated pure projections; never bound to production actors, clocks, RNG or commands.
namespace GsAiStaticRecovery;
public static class RecoveredAiScalarLeaves
{
    // 58b3af..58b3c5, unsigned wrapped strict greater.
    public static bool IsScheduleDue(uint firstClock, uint stamp, uint intervalBits)
        => unchecked(firstClock - stamp) > intervalBits;
    // e0b530..e0b557, native abs preserves int.MinValue.
    public static int AbsWrap(int value) => unchecked((value ^ (value >> 31)) - (value >> 31));
    // e0b65c..e0b68b, multiplication wraps BEFORE signed division by3.
    public static int StandOff(int observedCurrentSkillRange)
    {
        int n = unchecked(observedCurrentSkillRange * 2) / 3;
        return n <= 39 ? 40 : n;
    }
    public static bool ReachesApproachPointBoundary(int ax,int ay,int bx,int by,int range)
    {
        int threshold=unchecked(StandOff(range)+16);
        return AbsWrap(unchecked(ax-bx))>threshold || AbsWrap(unchecked(ay-by))>threshold;
    }
    // e0a522..e0a576; one axis, not a nav-valid destination.
    public static int EscapeAxis(int actor,int other)
    {
        int v=unchecked(actor*2-other);
        return unchecked(v+(v>actor?200:-200));
    }
    // e0909e..e090dc; limit is not assigned wall-clock seconds here.
    public static bool RestoresBaseline(int timerF64,int observedFrame,int observedConfig126F94)
        => timerF64>0 && unchecked(observedFrame-timerF64)>unchecked(observedConfig126F94*18);
    // 6424ce..642514; an arithmetic/filter leaf, not an actor-list scan.
    public static bool ReplacesCandidate(int ax,int ay,int bx,int by,int vision,int bestDistance)
    {
        int d=unchecked(AbsWrap(unchecked(ax-bx))+AbsWrap(unchecked(ay-by)));
        return d<vision && d<bestDistance;
    }
    // 6d9a53..6d9a74: individual fixed-point conversion before sum.
    public static int WorldAxis(int regionOrigin,int cell,int fraction)
        => unchecked(regionOrigin+(cell<<5)+(fraction>>10));
    // 4ca13c..4ca1b9: difference FIRST, then signed shift. Not WorldAxis(a)-WorldAxis(b).
    public static int SameRegionAxisDelta(int cellA,int cellB,int fracA,int fracB)
        => unchecked(((cellA-cellB)<<5)+((fracA-fracB)>>10));
    public static int SquaredDistanceBits(int dx,int dy) => unchecked(dx*dx+dy*dy);
}
