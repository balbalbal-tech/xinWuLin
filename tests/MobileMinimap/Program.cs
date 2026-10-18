using System.Buffers.Binary;
using System.Security.Cryptography;
using Jianxia2.Client.UI;

if (args.Length != 1) throw new ArgumentException("full integrated source root required");
string root = Path.GetFullPath(args[0]); int checks = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); Console.WriteLine($"PASS {++checks} {name}"); }
bool Near(double a, double b) => Math.Abs(a - b) < .002;
foreach (uint id in new uint[] { 25, 8 })
{
    var map = MobileMinimapMap.Resolve(id)!;
    double x = (map.MinX + map.MaxX) / 2, z = (map.MinZ + map.MaxZ) / 2;
    var center = MobileMinimapProjection.Project(id, x, z, true)!;
    Check(Near(center.MarkerX, 123) && Near(center.MarkerY, 103), $"{id} source center follows hero");
    var bottomLeft = MobileMinimapProjection.Project(id, map.MinX, map.MinZ, true)!;
    var topRight = MobileMinimapProjection.Project(id, map.MaxX, map.MaxZ, true)!;
    Check(bottomLeft.CropX == 0 && Near(bottomLeft.CropY, map.Height - 206) && bottomLeft.MarkerX == 0 && Near(bottomLeft.MarkerY, 206), $"{id} original lower left edge with image Y inverse");
    Check(Near(topRight.CropX, map.Width - 246) && topRight.CropY == 0 && Near(topRight.MarkerX, 246) && topRight.MarkerY == 0, $"{id} original upper right edge");
    // Independently spell the source centered val2 branch, without reusing the
    // production clamp. These are pure positions, not network movement tests.
    double SourceAxis(double position, double low, double high, int extent, int clip)
    {
        double texPos = (position - (high + low) / 2) * extent / (high - low);
        double val2 = Math.Min(Math.Abs((extent - clip) / 2d) - Math.Abs(texPos), 0);
        if (texPos < 0) val2 = -val2;
        return -val2;
    }
    foreach (double t in new[] { 0d, .02, .25, .5, .75, .98, 1d })
    {
        double px = map.MinX + (map.MaxX - map.MinX) * t, pz = map.MinZ + (map.MaxZ - map.MinZ) * (1 - t);
        var v = MobileMinimapProjection.Project(id, px, pz, true)!;
        Check(Near(v.MarkerX - 123, SourceAxis(px, map.MinX, map.MaxX, map.Width, 246)) &&
            Near(-(v.MarkerY - 103), SourceAxis(pz, map.MinZ, map.MaxZ, map.Height, 206)), $"{id} source val2 equivalence {t}");
    }
    Check(MobileMinimapProjection.Project(id, map.MinX - .1, z, true) is null && MobileMinimapProjection.Project(id, x, map.MaxZ + .1, true) is null,
        $"{id} out of source bounds hidden, not clamped into a pretend location");
    Check(MobileMinimapProjection.Project(id, x, z, false) is null, $"{id} current owner gate hides view");
    Check(center.Caption.Contains("本机呈现") && center.Caption.StartsWith(map.Name) && map.TexturePath.EndsWith($"/{id}.png"), $"{id} exact source map and truthful position label");
}
Check(MobileMinimapMap.Resolve(9) is null && MobileMinimapProjection.Project(9, 1, 1, true) is null, "unknown map hidden");
Check(MobileMinimapProjection.Project(25, double.NaN, 1, true) is null && MobileMinimapProjection.Project(8, 1, double.PositiveInfinity, true) is null, "nonfinite coordinates hidden");
Check(MobileMinimapMap.Resolve(25)!.Width == 1440 * 2 && MobileMinimapMap.Resolve(8)!.Height == 672 * 2, "original MapSetting doubled, not PNG pixel dimensions");
foreach (var (path, hash, width, height) in new[] {
    ("client/assets/ui/source/minimap/25.png", "8450c9d8badc586abca5cf5994d91f98ba957c8e9d71ca8228b30894003e477e", 1024u, 512u),
    ("client/assets/ui/source/minimap/8.png", "5bb8a9c113bdf39a1cf4da91194b9b06aa936e193aa2c2cb6d0d56a46a46e780", 480u, 448u),
    ("client/assets/ui/source_icons.png", "0329f7e3ca3e45a7586e6105ede2308e1d1627cad6df9e97ae6bad7db72c26aa", 2048u, 2048u) })
{
    byte[] bytes = File.ReadAllBytes(Path.Combine(root, path));
    Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() == hash &&
        BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(16, 4)) == width && BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(20, 4)) == height,
        "exact original PNG and independent pixel scale " + path);
}
string business = File.ReadAllText(Path.Combine(root, "client/Business/BusinessMain.MobileBootstrap.cs"));
Check(business.Contains("_adventure.ApplyMobileMotion(presentationMotion)") && business.Contains("presentationMotion, owner.Phase == MobileBootstrapPhase.InMap") &&
    business.Contains("owner.TransitionMotion is null") && business.Contains("currentPath.HeroGuid == snapshot.Hero?.Guid"), "same current predicted motion as actor, never frozen82 or old transition");
string ui = File.ReadAllText(Path.Combine(root, "client/UI/GameUi.MobileMinimap.cs"));
Check(ui.Contains("ReferenceEquals(map, _mobileMinimapMap)") && ui.Contains("snapshot.ContainsCreation(hero.Guid, hero)") && ui.Contains("group.Visible = false"), "actual map and Hero creation guard, every observation clears stale display");
Check(ui.Contains("MouseFilter = MouseFilterEnum.Stop") && ui.Contains("ClipContents = true") && !ui.Contains("Pressed +=") && !ui.Contains("RequestRepeatedPath"), "read-only original crop consumes GUI clicks without movement binding");
string bootstrap = File.ReadAllText(Path.Combine(root, "client/UI/GameUi.MobileBootstrap.cs"));
Check(bootstrap.Contains("ResetMobileBootstrapHud() { ResetMobileMinimap();") && bootstrap.Contains("minimapMotionCurrent && geometryReady && heroReady"), "reset and rendering readiness clear markers");
Console.WriteLine($"MobileMinimap checks={checks}; pure source projection/resource/binding checks; no TCP or rendered HUD.");
