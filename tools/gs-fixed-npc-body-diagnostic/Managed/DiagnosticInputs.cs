using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Candidates.FixedNpcDisplay;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Shared.SourceWorld.FixedNpcs;
namespace Jianxia2.Diagnostics.FixedNpcBody;

public sealed record DiagnosticCamera(double X, double Y, double Z, double TargetX, double TargetY, double TargetZ, double OrthographicSize);
public sealed record LoadedDiagnosticFixture(DiagnosticBodyRequest Request, FixedNpcDisplayPlan Plan, string AssetDirectory,
    DiagnosticCamera Camera, string LauncherSha256, int WitnessCount);

// This launcher JSON has a separate pin supplied by the frozen deployment entry.
// It is local test wiring, not a new network schema or a self-authorizing NPC profile.
public static class DiagnosticInputs
{
    public static LoadedDiagnosticFixture Load(string launcherPath, string trustedLauncherSha256)
    {
        string directory = Path.GetDirectoryName(DiagnosticPaths.NoLinks(launcherPath))!;
        byte[] bytes = Read(directory, Path.GetFileName(launcherPath), 32768);
        if (trustedLauncherSha256.Length != 64 || Sha(bytes) != trustedLauncherSha256) throw Bad("launcher_identity");
        using var doc = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 8 });
        var root = Exact(doc.RootElement, "schema", "profilePath", "profileSha256", "profileId", "seedFixtureRoot", "sourcePlanIdentity", "originIdentity", "sourceRoots", "assetDirectory", "assetManifestWitnessKey", "camera");
        if (Text(root, "schema") != "NEW-isolated-fixed-body-launch-v1") throw Bad("schema");
        string Resolve(string relative) => DiagnosticPaths.NoLinks(Path.Combine(directory, relative));
        string profilePath = Resolve(Text(root, "profilePath"));
        var profile = ReviewedSelectedBodyProfile.Parse(new(Text(root, "profileSha256"), Text(root, "profileId")),
            Read(Path.GetDirectoryName(profilePath)!, Path.GetFileName(profilePath), ReviewedSelectedBodyProfile.MaximumManifestBytes));
        var sourceRoots = root.GetProperty("sourceRoots");
        if (sourceRoots.ValueKind != JsonValueKind.Object || sourceRoots.EnumerateObject().Count() is < 1 or > 8) throw Bad("source_roots");
        var aliases = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var p in sourceRoots.EnumerateObject())
        {
            if (p.Name.Length is < 1 or > 32 || p.Name.Any(c => !char.IsAsciiLetterOrDigit(c)) || p.Value.ValueKind != JsonValueKind.String ||
                !aliases.TryAdd(p.Name, Resolve(p.Value.GetString()!))) throw Bad("source_alias");
        }
        var sourceFiles = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (var pin in profile.SourcePins)
        {
            int separator = pin.Key.IndexOf('/');
            if (separator <= 0 || pin.Key[(separator + 1)..] != pin.Path || !aliases.TryGetValue(pin.Key[..separator], out string? path)) throw Bad("source_path_alias");
            sourceFiles.Add(pin.Key, Read(path, pin.Path, pin.ByteCount));
        }
        var evidence = FixedNpcDisplayEvidenceCatalog.FromVerifiedSelectedBodySources(profile, sourceFiles);
        string fixtureRoot = Resolve(Text(root, "seedFixtureRoot"));
        using var fixturePins = JsonDocument.Parse(Read(fixtureRoot, "fixtures/source-inputs.json", 65536));
        var pins = fixturePins.RootElement.GetProperty("pins");
        if (pins.GetArrayLength() is < 1 or > 256) throw Bad("seed_pin_count");
        var files = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (var pin in pins.EnumerateArray())
        {
            byte[] data = Read(fixtureRoot, pin.GetProperty("file").GetString()!, 32 * 1024 * 1024);
            if (pin.TryGetProperty("gzip", out var gz) && gz.GetBoolean())
            {
                using var input = new GZipStream(new MemoryStream(data), CompressionMode.Decompress);
                data = ReadBounded(input, 32 * 1024 * 1024);
            }
            files.Add(pin.GetProperty("path").GetString()!, data);
        }
        var mount = new Recovered_GsFileSource([], files.Select(x => new Recovered_LooseMemoryFile(SourceFixedNpcBytes.Gbk.GetBytes(x.Key), x.Value, "immutable-fixed-npc-diagnostic-input")));
        var catalog = New_GsSpawnCatalogReader.Read(mount, 100, SourceFixedNpcPlanner.PinnedRevisionSha1);
        var source = SourceFixedNpcPlanner.Compile(catalog, files);
        if (source.IdentitySha256 != Text(root, "sourcePlanIdentity")) throw Bad("seed_plan_identity");
        string assetRoot = Resolve(Text(root, "assetDirectory"));
        DiagnosticPaths.RejectOptionalLoaderManifest(assetRoot);
        string manifestKey = Text(root, "assetManifestWitnessKey");
        if (!sourceFiles.TryGetValue(manifestKey, out var expectedManifest) || !Read(assetRoot, "manifest.json", 16 * 1024 * 1024).SequenceEqual(expectedManifest))
            throw Bad("loader_manifest_identity");
        const string prefix = "res://assets/characters/";
        var resourceFiles = evidence.Descriptors.SelectMany(x => x.BodyFiles).DistinctBy(x => x.Path).ToDictionary(
            x => x.Path, x => x.Path.StartsWith(prefix, StringComparison.Ordinal) ? Read(assetRoot, x.Path[prefix.Length..], x.ByteCount!.Value) : throw Bad("body_resource_root"), StringComparer.Ordinal);
        var plan = FixedNpcDisplayPlanner.Plan(source, evidence, new(evidence.ConfiguredMappings), resourceFiles);
        var request = DiagnosticBodyRequest.Create(plan, Text(root, "originIdentity"));
        var c = Exact(root.GetProperty("camera"), "x", "y", "z", "targetX", "targetY", "targetZ", "orthographicSize");
        double N(string name) { double n = c.GetProperty(name).GetDouble(); if (!double.IsFinite(n) || Math.Abs(n) > 100) throw Bad("camera_number"); return n; }
        var camera = new DiagnosticCamera(N("x"), N("y"), N("z"), N("targetX"), N("targetY"), N("targetZ"), N("orthographicSize"));
        if (camera.OrthographicSize is <= 0 or > 20 || (camera.X == camera.TargetX && camera.Z == camera.TargetZ)) throw Bad("camera_pose");
        return new(request, plan, assetRoot, camera, trustedLauncherSha256, profile.SourcePins.Count);
    }
    private static JsonElement Exact(JsonElement value, params string[] names)
    {
        if (value.ValueKind != JsonValueKind.Object) throw Bad("object");
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var p in value.EnumerateObject()) if (!names.Contains(p.Name) || !seen.Add(p.Name)) throw Bad("member");
        if (!seen.SetEquals(names)) throw Bad("missing_member");
        return value;
    }
    private static string Text(JsonElement value, string key)
    { var p = value.GetProperty(key); string? s = p.ValueKind == JsonValueKind.String ? p.GetString() : null; return s is { Length: > 0 and <= 1024 } && !s.Any(char.IsControl) ? s : throw Bad("text"); }
    private static string Sha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static byte[] Read(string root, string relative, int maximum)
    {
        if (maximum is < 1 or > 32 * 1024 * 1024 || Path.IsPathRooted(relative) || relative.Contains('\\') || relative.Contains(':') || relative.Split('/').Any(x => x is "" or "." or "..")) throw Bad("read_path");
        root = DiagnosticPaths.NoLinks(root); string path = DiagnosticPaths.NoLinks(Path.Combine(root, relative));
        for (string? p = path; p is not null && p.Length >= root.Length; p = Path.GetDirectoryName(p))
            if ((File.GetAttributes(p) & FileAttributes.ReparsePoint) != 0) throw Bad("read_symlink");
        using var input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (input.Length is < 1 || input.Length > maximum) throw Bad("read_budget");
        return ReadBounded(input, maximum);
    }
    private static byte[] ReadBounded(Stream input, int maximum)
    {
        using var output = new MemoryStream(); byte[] buffer = new byte[65536];
        for (;;) { int n = input.Read(buffer, 0, (int)Math.Min(buffer.Length, maximum + 1L - output.Length)); if (n == 0) break;
            output.Write(buffer, 0, n); if (output.Length > maximum) throw Bad("expanded_budget"); }
        return output.ToArray();
    }
    private static InvalidDataException Bad(string reason) => new("fixed_npc_body_inputs_" + reason);
}
