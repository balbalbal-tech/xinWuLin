using System.Globalization;

namespace Jianxia2.Client.UI;

// Original map_info -> scene_info -> auto_map_setting. Bounded NEW display
// adapter: no image/name fallback, no gameplay requests, no coordinate producer.
public sealed record MobileMinimapMap(uint MapId, string Name, double MinX, double MinZ,
    double MaxX, double MaxZ, int Width, int Height)
{
    public string TexturePath => $"res://assets/ui/source/minimap/{MapId}.png";
    public static MobileMinimapMap? Resolve(uint mapId) => mapId switch
    {
        25 => new(25, "泉州", .25587499141693115, .7290459871292114,
            153.86099243164062, 92.9281997680664, 2880, 1728),
        8 => new(8, "泉州府西", -.3566470146179199, -.38276299834251404,
            77.22129821777344, 72.17669677734375, 1440, 1344),
        _ => null
    };
}

public sealed record MobileMinimapProjection(MobileMinimapMap Map, double CropX, double CropY,
    double MarkerX, double MarkerY, string Caption)
{
    // Original MiniMapForm ShowRoleMap246x206. MiniMapForm doubles MapSetting.
    public const int ViewWidth = 246, ViewHeight = 206;
    public static MobileMinimapProjection? Project(uint mapId, double x, double z, bool current)
    {
        if (!current || MobileMinimapMap.Resolve(mapId) is not { } map ||
            !double.IsFinite(x) || !double.IsFinite(z) || x < map.MinX || x > map.MaxX || z < map.MinZ || z > map.MaxZ)
            return null;
        // WorldPos2LocPos + RefreshHeroPos are algebraically this edge-clamped
        // local crop. Unity's up-origin Z becomes Godot's down-origin image Y.
        double px = (x - map.MinX) / (map.MaxX - map.MinX) * map.Width;
        double py = (1 - (z - map.MinZ) / (map.MaxZ - map.MinZ)) * map.Height;
        double cx = Math.Clamp(px - ViewWidth / 2d, 0, map.Width - ViewWidth);
        double cy = Math.Clamp(py - ViewHeight / 2d, 0, map.Height - ViewHeight);
        string caption = map.Name + "\nX " + Math.Round(x).ToString(CultureInfo.InvariantCulture) +
            " / Z " + Math.Round(z).ToString(CultureInfo.InvariantCulture) + " · 本机呈现";
        return new(map, cx, cy, px - cx, py - cy, caption);
    }
}
