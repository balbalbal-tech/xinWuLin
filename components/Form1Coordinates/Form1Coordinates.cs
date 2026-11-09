namespace Jianxia2.SourceComponents;

public enum Form1Disposition { LoopComplete, DirectionObservationMissing, SkipNegativeCoordinate, SpawnBoundary }
public readonly record struct Form1Step(Form1Disposition Disposition, int? X, int? Y);

/// <summary>Original 6a4197..6a4241 arithmetic/control leaf only. No table default,
/// trig lookup, actor, allocation, collision, scheduler or runtime admission.</summary>
public static class Form1Coordinates
{
    public static Form1Step Inspect(int count, int ordinal, int originX, int originY,
        int observedSpacing, int? observed5d787e, int? observed5d7854)
    {
        // Original loop starts at zero. Negative ordinal is outside this API's domain.
        if (ordinal < 0) throw new ArgumentOutOfRangeException(nameof(ordinal));
        if (ordinal >= count) return new(Form1Disposition.LoopComplete, null, null);
        if (observed5d787e is not int dx || observed5d7854 is not int dy)
            return new(Form1Disposition.DirectionObservationMissing, null, null);
        unchecked
        {
            int x = originX + ((observedSpacing * ordinal * dx) >> 10);
            int y = originY + ((observedSpacing * ordinal * dy) >> 10);
            return new(x < 0 || y < 0 ? Form1Disposition.SkipNegativeCoordinate : Form1Disposition.SpawnBoundary, x, y);
        }
    }
    // Original 6a4223..6a422a: failure ends this form; it is not a retry-next gate.
    public static bool StopAfterObservedSpawn(int returnedIndex) => returnedIndex <= 0;
}
