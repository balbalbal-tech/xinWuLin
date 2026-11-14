using System.Text.Json;
using System.Text.RegularExpressions;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal static class FactionTravelAssets
{
    internal const string GuideKey = "sect-guide", ReturnKey = "jing-yuan", XuanciKey = "xuan-ci", XuanmingKey = "xuan-ming", HuogongKey = "huo-gong-tou";
    private static readonly Regex Texture = new("^res://assets/maps/textures/[A-Za-z0-9_-]+\\.png$", RegexOptions.CultureInvariant);
    private static readonly Regex ModelTexture = new("^textures/[0-9a-f]{16}\\.png$", RegexOptions.CultureInvariant);
    internal static bool IsTravelNpc(string key) => key is GuideKey or ReturnKey;
    internal static uint SourceSpawnId(AdventureVisibleNpc npc) => npc.Key switch
    { GuideKey => 22611, ReturnKey => 15286, XuanciKey => 15280, XuanmingKey => 15285, HuogongKey => 15288, _ => 0 };
    internal static bool NpcValid(AdventureVisibleNpc npc, int gsMap) =>
        npc.HeadingDegrees == 180 && ((gsMap, npc.Key, npc.Name, npc.ModelResource) switch
        {
            (100, GuideKey, "门派接引人", "npc_10041") => npc.Position == new Vec3(77.80000305175781f, 0, 53.099998474121094f),
            (204, ReturnKey, "净圆", "npc_10048") => npc.Position == new Vec3(73.77429962158203f, 0, 52.20989990234375f),
            (204, XuanciKey, "玄慈", "npc_10018") => npc.Position == new Vec3(102.88800048828125f, 0, 70.89469909667969f),
            // Exact existing client tuple; optional NEW293 interaction remains server-advertised.
            (204, XuanmingKey, "玄明", "npc_10052") => (!npc.CanContact || npc.InteractionImplemented) &&
                npc.Position == new Vec3(84.71839904785156f, 0, 75.4999008178711f),
            (204, HuogongKey, "伙工头", "npc_10048") => (!npc.CanContact || npc.InteractionImplemented) &&
                npc.Position == new Vec3(45.9552001953125f,0,56.35770034790039f),
            _ => false
        });
    internal static string VerifyMap(string project, AdventureMapProfile profile, CancellationToken stop)
    {
        if (profile == AdventureMapProfiles.CombatTest) return CombatTestMapAssets.VerifyMap(project, stop);
        if (profile == AdventureMapProfiles.Quanzhou) return StationAssets.Verify(project, stop).MapPath;
        if (profile != AdventureMapProfiles.Shaolin) throw new InvalidDataException("travel_unknown_map");
        string root = Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar);
        string folder = "assets/maps/10007_shaolin/";
        byte[] map = AssetFile.Read(root, folder + "map.json", stop);
        byte[] nav = AssetFile.Read(root, folder + "navigation.json.gz", stop);
        byte[] ground=AssetFile.Read(root, folder + "ground.json.gz", stop);
        byte[] rendering=AssetFile.Read(root, folder + "rendering.json.gz", stop);
        using var document = JsonDocument.Parse(Jianxia2.Shared.ConfiguredWorld.NewConfiguredJsonInput.Snapshot(map)); var data = document.RootElement;
        using var navigation=NewMapBundleIdentityContract.ParseSidecar(nav);
        using var groundDocument=NewMapBundleIdentityContract.ParseSidecar(ground);
        using var renderDocument=NewMapBundleIdentityContract.ParseSidecar(rendering);
        NewMapBundleIdentityContract.Validate(data,navigation.RootElement,groundDocument.RootElement,renderDocument.RootElement,expectedResourceId:checked((uint)profile.ClientMap));
        if(!NavigationMesh.FromJson(navigation.RootElement.GetProperty("navigation")).IsNative)throw new InvalidDataException("travel_navigation_kind");
        long bytes = map.Length; int textures = 0;
        foreach (var entry in data.GetProperty("textures").EnumerateObject())
        {
            stop.ThrowIfCancellationRequested(); string path = entry.Value.GetProperty("path").GetString() ?? "";
            if (!Texture.IsMatch(path)) throw new InvalidDataException("travel_texture_path");
            bytes += AssetFile.Read(root, path[6..], stop).Length;
            if (++textures > 881 || bytes > 96L * 1024 * 1024) throw new InvalidDataException("travel_asset_budget");
        }
        if (textures == 0) throw new InvalidDataException("travel_texture_closure");
        _ = AssetFile.Read(root, "assets/fonts/simhei.ttf", stop);
        return profile.MapPath;
    }
    internal static void VerifyNpcs(string project, int gsMap, CancellationToken stop)
    {
        if (gsMap == 105) return; // No ordinary NPCs; server CombatTest snapshot owns monsters.
        string[] models = gsMap switch { 100 => ["npc_10041"], 204 => ["npc_10018", "npc_10048", "npc_10052"], _ => throw new InvalidDataException("travel_unknown_map") };
        foreach (string model in models) VerifyModel(project, model, stop);
    }
    private static void VerifyModel(string project, string model, CancellationToken stop)
    {
        string root = Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar);
        string folder = "assets/characters/";
        using var doc = JsonDocument.Parse(AssetFile.Read(root, folder + model + ".gltf", stop));
        var buffers = doc.RootElement.GetProperty("buffers");
        if (buffers.GetArrayLength() != 1 || buffers[0].GetProperty("uri").GetString() != model + ".bin") throw new InvalidDataException("travel_model_buffer");
        if (AssetFile.Read(root, folder + model + ".bin", stop).Length != buffers[0].GetProperty("byteLength").GetInt64()) throw new InvalidDataException("travel_model_length");
        if (doc.RootElement.TryGetProperty("images", out var images))
        {
            if (images.GetArrayLength() > 16) throw new InvalidDataException("travel_model_images");
            foreach (var image in images.EnumerateArray())
            {
                string path = image.GetProperty("uri").GetString() ?? "";
                if (!ModelTexture.IsMatch(path)) throw new InvalidDataException("travel_model_image_path");
                _ = AssetFile.Read(root, folder + path, stop);
            }
        }
    }
}
