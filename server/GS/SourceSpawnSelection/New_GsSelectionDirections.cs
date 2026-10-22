namespace Jianxia2.Server.GS.SourceSpawnSelection;

/// <summary>Exact initialized 64-entry native integer tables, not trigonometric approximations.</summary>
public static class New_GsSelectionDirections
{
    public const string DXLittleEndianSha256 = "b0adf8feaa4796cd6a98e2086a1080b604c4f7d43781481c7ef58b6f33d2befc";
    private static readonly int[] dx =
    [
        0, -100, -199, -297, -391, -482, -568, -649,
        -724, -791, -851, -903, -946, -979, -1004, -1019,
        -1024, -1019, -1004, -979, -946, -903, -851, -791,
        -724, -649, -568, -482, -391, -297, -199, -100,
        0, 100, 199, 297, 391, 482, 568, 649,
        724, 791, 851, 903, 946, 979, 1004, 1019,
        1024, 1019, 1004, 979, 946, 903, 851, 791,
        724, 649, 568, 482, 391, 297, 199, 100
    ];
    public const string DYLittleEndianSha256 = "25847432cef7b298d7ca158abf6f64d3efc227498b106e6afca060f29ca258d8";
    private static readonly int[] dy =
    [
        1024, 1019, 1004, 979, 946, 903, 851, 791,
        724, 649, 568, 482, 391, 297, 199, 100,
        0, -100, -199, -297, -391, -482, -568, -649,
        -724, -791, -851, -903, -946, -979, -1004, -1019,
        -1024, -1019, -1004, -979, -946, -903, -851, -791,
        -724, -649, -568, -482, -391, -297, -199, -100,
        0, 100, 199, 297, 391, 482, 568, 649,
        724, 791, 851, 903, 946, 979, 1004, 1019
    ];
    public static New_GsSelectionPoint Raw(int direction)
    {
        if (direction < 0 || direction >= 64) throw new ArgumentOutOfRangeException(nameof(direction));
        return new(dx[direction], dy[direction]);
    }
    public static New_GsSelectionPoint Offset(int direction, int step)
    {
        var raw = Raw(direction);
        if (step < 1 || step > 249) throw new ArgumentOutOfRangeException(nameof(step));
        // Explicit unchecked int32 operations then signed arithmetic right shift. Do not use / 1024.
        return new(unchecked(2 * raw.X * step) >> 10, unchecked(2 * raw.Y * step) >> 10);
    }
}
