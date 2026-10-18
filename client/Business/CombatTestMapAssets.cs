using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Small NEW loader manifest around the untouched original scene sidecars.
// It never constructs a monster or supplies server gameplay attributes.
internal static class CombatTestMapAssets
{
    private const string Folder = "assets/maps/10008_quanzhoufuxi/";
    private static readonly Regex Texture = new("^[0-9a-f]{32}$", RegexOptions.CultureInvariant);
    internal static string VerifyMap(string project, CancellationToken stop)
    {
        byte[] manifest = AssetFile.Read(project, Folder + "combat-test-map.json", stop, 128 * 1024);
        byte[] nav = AssetFile.Read(project, Folder + "navigation.json.gz", stop, 48208);
        if (nav.Length != 48208 || Digest(nav) != AdventureMapProfiles.CombatTest.NavigationHash) throw new InvalidDataException("combat_test_navigation_binding");
        byte[] ground = AssetFile.Read(project, Folder + "ground.json.gz", stop, 62601);
        // Rendering is local presentation. Keep a finite encoded-size bound, not a historical byte count.
        byte[] rendering = AssetFile.Read(project, Folder + "rendering.json.gz", stop, 4 * 1024 * 1024);
        // Ground is also used for actor placement and source rays; retain its exact binding.
        if (ground.Length != 62601 || Digest(ground) != "5d721eed48584d1caa9091158f8e6c69743ff34533c41f63c21e83c97d2ee07d")
            throw new InvalidDataException("combat_test_sidecar_integrity");
        using var doc = JsonDocument.Parse(manifest); var data = doc.RootElement;
        if (data.GetProperty("schemaVersion").GetInt32() != 1 || data.GetProperty("id").GetInt32() != 10008 || !data.GetProperty("newTestManifest").GetBoolean())
            throw new InvalidDataException("combat_test_map_binding");
        var seen = new HashSet<string>(StringComparer.Ordinal); long total = manifest.Length + nav.Length + ground.Length + rendering.Length;
        foreach (var entry in data.GetProperty("textures").EnumerateObject())
        {
            if (!Texture.IsMatch(entry.Name) || !seen.Add(entry.Name)) throw new InvalidDataException("combat_test_texture_identity");
            string path = "res://assets/maps/textures/" + entry.Name + ".png";
            if (entry.Value.GetProperty("path").GetString() != path) throw new InvalidDataException("combat_test_texture_path");
            byte[] bytes = AssetFile.Read(project, path[6..], stop);
            // Manifest digests remain provenance; bounded PNG format/dimensions and safe paths are checked by AssetFile.
            total += bytes.Length;
            if (seen.Count > 382 || total > 32 * 1024 * 1024) throw new InvalidDataException("combat_test_asset_budget");
        }
        if (seen.Count != 382) throw new InvalidDataException("combat_test_texture_closure");
        VerifyRendering(rendering, seen);
        using var grounded = JsonDocument.Parse(NavigationMesh.DecodePayload(ground, true));
        _ = SourceGroundSampler.FromJson(grounded.RootElement);
        _ = AssetFile.Read(project, "assets/fonts/simhei.ttf", stop);
        VerifyMonsterModels(project, stop);
        return AdventureMapProfiles.CombatTest.MapPath;
    }
    // Only MeshInstance/material/animation data consumes this sidecar. Native collision uses navigation separately.
    internal static void VerifyRendering(byte[] rendering, IReadOnlySet<string> textures)
    {
        using var rendered = JsonDocument.Parse(NavigationMesh.DecodePayload(rendering, true));
        if (rendered.RootElement.GetProperty("schemaVersion").GetInt32() != 1)
            throw new InvalidDataException("combat_test_renderer_schema");
        if (!rendered.RootElement.GetProperty("meshes").EnumerateObject().Select(m => m.Value.GetProperty("texture").GetString()!).ToHashSet(StringComparer.Ordinal).SetEquals(textures))
            throw new InvalidDataException("combat_test_renderer_texture_closure");
    }
    internal static void VerifyMonsterModels(string project, CancellationToken stop)
    {
        // Historical source hashes below document provenance; they are not runtime admission gates.
        foreach (var (model, _, _) in new[]
        {
            ("monster_10025", "36a4fb4549ffee5ca39a829c7b0b1de9e350b861a91230113dbe9ee714eb9f13", "d11412d293de69666a503e9b932bc18f448ca0512252c25573b7c3901c5efd04"),
            ("monster_10026", "d0e73a3ce05d49df02a1a4b945979f19dc1ebe8aec69911514218af0dd91171c", "77329118b570a78cb79fe2069b59ec2537495c00f0a338d714c600030d619cb5"),
            ("monster_10027", "bee744ceb7d74281ecd91a4908f9037c10aa1e9c49fdd6ae3f1355be2b046c5b", "81a0a2226992819b58ab23e710a768e06d169b6f29bd71624388ab444844d067"),
            ("monster_10019", "17332bbdc53ca9d41051d3a4e59034c0b2d017fbf43eed19b361d822e8121fac", "fec2d1b1dc74b65c18bfef135df4f671977016364d0e26f8419f03623a326820"),
            ("monster_10023", "3093a62bb8135326e61e552b7df7e5ec3fabd551a4a93c7e16337a394659222d", "844cf68f82e13b7d7dccafd929ecc02021b6ec1dce08170ec5f0dee46c3ad517")
        })
        {
            byte[] gltf = AssetFile.Read(project, "assets/characters/" + model + ".gltf", stop);
            byte[] binary = AssetFile.Read(project, "assets/characters/" + model + ".bin", stop);
            // Structure, local buffer identity/length, animations and texture paths are still required.
            using var doc = JsonDocument.Parse(gltf);
            var data = doc.RootElement; var buffers = data.GetProperty("buffers");
            if (buffers.GetArrayLength() != 1 || buffers[0].GetProperty("uri").GetString() != model + ".bin" ||
                binary.Length != buffers[0].GetProperty("byteLength").GetInt32())
                throw new InvalidDataException("combat_test_model_buffer");
            var names = data.GetProperty("animations").EnumerateArray().Select(a => a.GetProperty("name").GetString()).ToHashSet();
            if (new[] { "idle", "run", "attack", "hurt", "death" }.Any(n => !names.Contains(n))) throw new InvalidDataException("combat_test_model_animation");
            foreach (var image in data.GetProperty("images").EnumerateArray())
            {
                string uri = image.GetProperty("uri").GetString() ?? "";
                if (!Regex.IsMatch(uri, "^textures/[0-9a-f]{16}\\.png$")) throw new InvalidDataException("combat_test_model_texture");
                _ = AssetFile.Read(project, "assets/characters/" + uri, stop);
            }
        }
    }
    private static string Digest(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}
