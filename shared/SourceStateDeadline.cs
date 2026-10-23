namespace Jianxia2.Shared;

/// <summary>Pure instruction-level clock arithmetic, not a state scheduler or item-use permission.</summary>
public static class SourceStateDeadline
{
    /// <summary>Only the original positive-duration timed-list branch. Zero and negative modes are not modeled.</summary>
    public static uint CreateTimedDeadline(uint logicalCounter, int positiveDuration)
    {
        if (positiveDuration <= 0)
            throw new System.ArgumentOutOfRangeException(nameof(positiveDuration));
        return unchecked(logicalCounter + (uint)positiveDuration);
    }

    /// <summary>Original unsigned strict comparison; intentionally NOT wrap-aware timer ordering.</summary>
    public static bool IsPastDeadline(uint deadline, uint logicalCounter) => deadline < logicalCounter;

    /// <summary>Raw 32-bit subtraction interpreted as signed, without clamping or milliseconds conversion.</summary>
    public static int RemainingRaw(uint deadline, uint logicalCounter) => unchecked((int)(deadline - logicalCounter));
}
