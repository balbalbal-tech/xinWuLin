namespace Jianxia2.BusinessHost.ConfiguredWorld;

// NEW scheduling tolerance, not an original GS animation/event offset.
// Keep impact admission and background retirement on the same inclusive boundary.
internal static class NewFieldWindupImpactWindow
{
    internal const int MaximumLatenessMilliseconds = 250;

    internal static bool IsExpired(long now, long due) =>
        now >= due && unchecked((ulong)now - (ulong)due) > MaximumLatenessMilliseconds;

    internal static bool CanImpact(long now, long due) =>
        now >= due && !IsExpired(now, due);
}
