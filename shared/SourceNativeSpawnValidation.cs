namespace Jianxia2.Shared;

/// <summary>Exact signed truncation and cell decomposition, not proof that the native region can be used.</summary>
public readonly record struct SourceNativeGridCoordinates(int RegionX, int RegionY, int CellX, int CellY, int WithinCellX, int WithinCellY)
{
    public bool HasSafeCellIndex => CellX is >= 0 and < 16 && CellY is >= 0 and < 32;
    public static SourceNativeGridCoordinates From(SourceNativePoint point)
    {
        int rx = point.X / 512, ry = point.Y / 1024;
        // Divisors are positive: all products and differences are representable for the entire int32 input domain.
        int localX = point.X - rx * 512, localY = point.Y - ry * 1024;
        int cx = localX / 32, cy = localY / 32;
        return new(rx, ry, cx, cy, localX - cx * 32, localY - cy * 32);
    }
}
public readonly record struct SourceNativeRegionRect(int Left, int Top, int Right, int Bottom);
public enum SourceNativeLocationStatus { InRange, InvalidRegionRectangle, OutsideMap, UnsupportedSigned16RegionDelta, UnsafeOriginalCellIndex }
public readonly record struct SourceNativeLocation(SourceNativeLocationStatus Status, SourceNativeGridCoordinates Grid, int? RegionArrayIndex);

public static class SourceNativeSpawnValidation
{
    // Same NEW parser bound as Recovered_MapInputs.MaxRegions, not an original GS population limit.
    public const int MaxRegions = 100_000;
    public static SourceNativeLocation Locate(SourceNativePoint point, SourceNativeRegionRect rect)
    {
        var grid = SourceNativeGridCoordinates.From(point);
        long width = (long)rect.Right - rect.Left + 1, height = (long)rect.Bottom - rect.Top + 1;
        if (rect.Left < 0 || rect.Top < 0 || rect.Right > 65535 || rect.Bottom > 65535 || width <= 0 || height <= 0 || width * height > MaxRegions)
            return new(SourceNativeLocationStatus.InvalidRegionRectangle, grid, null);
        if (grid.RegionX < rect.Left || grid.RegionX > rect.Right || grid.RegionY < rect.Top || grid.RegionY > rect.Bottom)
            return new(SourceNativeLocationStatus.OutsideMap, grid, null);
        int dx = grid.RegionX - rect.Left, dy = grid.RegionY - rect.Top;
        if (dx > short.MaxValue || dy > short.MaxValue)
            return new(SourceNativeLocationStatus.UnsupportedSigned16RegionDelta, grid, null);
        return new(grid.HasSafeCellIndex ? SourceNativeLocationStatus.InRange : SourceNativeLocationStatus.UnsafeOriginalCellIndex,
            grid, checked((int)(dy * width + dx)));
    }

    /// <summary>Reject duplicate source origins, even if changed coordinates mint a new full identity. Same-cell points remain legal.</summary>
    public static void RequireDistinctOrigins(SourceSpawnMapIdentity expectedMap, IEnumerable<SourceNativeSpawnDescriptor> descriptors)
    {
        ArgumentNullException.ThrowIfNull(expectedMap); ArgumentNullException.ThrowIfNull(descriptors);
        var origins = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var descriptor in descriptors)
        {
            ArgumentNullException.ThrowIfNull(descriptor);
            if (descriptor.Map.IdentitySha256 != expectedMap.IdentitySha256)
                throw new SourceSpawnDescriptorException("foreign_source_map_or_manifest");
            if (origins.TryGetValue(descriptor.OriginIdentitySha256, out string? prior))
                throw new SourceSpawnDescriptorException(prior == descriptor.IdentitySha256 ? "duplicate_source_origin" : "conflicting_source_coordinates");
            origins.Add(descriptor.OriginIdentitySha256, descriptor.IdentitySha256);
        }
    }
}
