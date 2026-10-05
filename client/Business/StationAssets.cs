using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// A NEW finite presentation binding. Neither these client coordinates nor the
// original client navigation/radius fields become server gameplay authority.
internal sealed record StationAssets(string MapPath, string ModelPath, string Title,
    float X, float Y, float Z, float Heading, float Scale)
{
    internal const string ConfigPath = "res://Business/presentation-station.json";
    internal const string SourceFont = "res://assets/fonts/simhei.ttf";
    internal static bool Eligible(BusinessActorState state) => state.CanContactLiFengShou &&
        state.CharacterId != 0 && state.Generation > 0 && state.GsMap == 100 && state.X == 1607 && state.Y == 2970 &&
        state.PresentationStation is { } p && p.Id == BusinessPresentationContract.StationId &&
        p.Version == BusinessPresentationContract.Version && p.ConfigurationSha256 == BusinessPresentationContract.ConfigurationSha256;

    // Local package files are trusted and must not be modified while loading.
    // Hash checks are integrity/compatibility checks, not a malicious-local-user
    // isolation mechanism. No bytes or diagnostics are sent to the server.
    internal static StationAssets Verify(string projectDirectory, CancellationToken stop)
    {
        var root = Path.GetFullPath(projectDirectory).TrimEnd(Path.DirectorySeparatorChar);
        byte[] config = Read(root, ConfigPath, 32 * 1024, stop);
        if (Hash(config) != BusinessPresentationContract.ConfigurationSha256) throw new InvalidDataException("presentation_configuration_mismatch");
        using var doc = JsonDocument.Parse(config); var c = doc.RootElement;
        var s = c.GetProperty("semantic"); var p = c.GetProperty("presentation");
        if (c.GetProperty("version").GetInt32() != 1 || c.GetProperty("id").GetString() != BusinessPresentationContract.StationId ||
            s.GetProperty("npcKey").GetString() != "gs-script:100:1607:2970:li-feng-shou" || s.GetProperty("npcGeneration").GetInt32() != 1 ||
            s.GetProperty("gsMap").GetInt32() != 100 || s.GetProperty("gsX").GetInt32() != 1607 || s.GetProperty("gsY").GetInt32() != 2970 || p.GetProperty("clientMap").GetInt32() != 10025)
            throw new InvalidDataException("presentation_semantic_binding_mismatch");
        string map = p.GetProperty("mapPath").GetString()!, model = p.GetProperty("npcModel").GetString()!;
        if (map != "res://assets/maps/10025_quanzhou/map.json" || model != "res://assets/characters/npc_10088.gltf") throw new InvalidDataException("presentation_resource_binding_mismatch");
        byte[]? mapBytes = null; long total = 0; int assets = 0;
        foreach (var f in c.GetProperty("assets").EnumerateArray())
        {
            stop.ThrowIfCancellationRequested(); string name = f.GetProperty("path").GetString()!;
            int size = f.GetProperty("bytes").GetInt32(); if (size <= 0 || size > 48 * 1024 * 1024) throw new InvalidDataException("presentation_asset_size_limit");
            byte[] bytes = Read(root, name, size, stop);
            if (bytes.Length != size || Hash(bytes) != f.GetProperty("sha256").GetString()) throw new InvalidDataException("presentation_asset_hash_mismatch");
            total += bytes.Length; assets++; if (name == map) mapBytes = bytes;
        }
        if (assets != 8 || mapBytes is null) throw new InvalidDataException("presentation_asset_manifest_mismatch");
        using var mapDoc = JsonDocument.Parse(mapBytes); int textures = 0;
        foreach (var texture in mapDoc.RootElement.GetProperty("textures").EnumerateObject())
        {
            stop.ThrowIfCancellationRequested(); var t = texture.Value; string name = t.GetProperty("path").GetString()!;
            if (!name.StartsWith("res://assets/maps/textures/", StringComparison.Ordinal) || !name.EndsWith(".png", StringComparison.Ordinal)) throw new InvalidDataException("presentation_texture_path_mismatch");
            byte[] bytes = Read(root, name, 16 * 1024 * 1024, stop);
            if (Hash(bytes) != t.GetProperty("sha256").GetString()) throw new InvalidDataException("presentation_texture_hash_mismatch");
            total += bytes.Length; if (++textures > 887 || total > 80 * 1024 * 1024) throw new InvalidDataException("presentation_resource_budget_exceeded");
        }
        if (textures != 887 || total != 74751853) throw new InvalidDataException("presentation_resource_closure_mismatch");
        if (Hash(Read(root, SourceFont, 16 * 1024 * 1024, stop)) != "aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8") throw new InvalidDataException("presentation_font_mismatch");
        float x = p.GetProperty("clientX").GetSingle(), y = p.GetProperty("clientY").GetSingle(), z = p.GetProperty("clientZ").GetSingle(), heading = p.GetProperty("heading").GetSingle(), scale = p.GetProperty("scale").GetSingle();
        if (!float.IsFinite(x) || !float.IsFinite(y) || !float.IsFinite(z) || !float.IsFinite(heading) || !float.IsFinite(scale) || scale <= 0 || scale > 100) throw new InvalidDataException("presentation_value_invalid");
        return new(map, model, p.GetProperty("npcTitle").GetString()!, x, y, z, heading, scale);
    }
    private static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static byte[] Read(string root, string resource, int limit, CancellationToken stop)
    {
        if (!resource.StartsWith("res://", StringComparison.Ordinal) || resource.Contains('\\') || resource[6..].Split('/').Any(x => x is "" or "." or "..")) throw new InvalidDataException("presentation_path_invalid");
        string path = Path.GetFullPath(Path.Combine(root, resource[6..]));
        if (!path.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal)) throw new InvalidDataException("presentation_path_escape");
        for (string? at = path; at is not null && at.Length >= root.Length; at = Path.GetDirectoryName(at))
            if ((File.GetAttributes(at) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException("presentation_symlink_refused");
        using var input = new FileStream(path, FileMode.Open, System.IO.FileAccess.Read, FileShare.Read); using var output = new MemoryStream();
        byte[] buffer = new byte[64 * 1024];
        for (;;) { stop.ThrowIfCancellationRequested(); int read = input.Read(buffer, 0, Math.Min(buffer.Length, checked(limit + 1 - (int)output.Length))); if (read == 0) break; output.Write(buffer, 0, read); if (output.Length > limit) throw new InvalidDataException("presentation_file_too_large"); }
        return output.ToArray();
    }
}
