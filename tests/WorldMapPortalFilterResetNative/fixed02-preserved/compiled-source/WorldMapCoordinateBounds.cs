using System.Globalization;
namespace Jianxia2.Client.UI;

// Display the exact source bounds used by the coordinate-input predicate.
// This formats guidance only: it never clamps a target or grants movement.
public static class WorldMapCoordinateBounds
{
    public static string Describe(OriginalWorldMapLocalMap map)
    {
        static string Exact(double value)=>value.ToString("R",CultureInfo.InvariantCulture);
        return $"X {Exact(map.MinX)}～{Exact(map.MaxX)} / Z {Exact(map.MinZ)}～{Exact(map.MaxZ)}";
    }
}
