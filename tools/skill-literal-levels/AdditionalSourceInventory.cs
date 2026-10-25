using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

// Authoring-only expansion. Source data never enters runtime skill admission catalogs.
internal static class AdditionalSourceInventory
{
    internal const string PathInRepository = "config/skill-configuration/literal-sources.batch-02.v1.json";
    internal const string Sha256 = "364f36f81bad8cacbe55042f1c92a8333233cbc1f02e7a18c3114830c646748f";
    internal const string Batch03Path = "config/skill-configuration/literal-sources.batch-03.v1.json";
    internal const string Batch03Sha256 = "14cdb23b77a989bd15c2b8e3a6bacfdef06c668631ad7f4e756c3a2a18b22f1b";
    internal static void Add(string root, Dictionary<string, JsonElement> pins, Dictionary<string, byte[]> scripts, int batch = 2)
    {
        if (batch is not (2 or 3)) throw new ArgumentOutOfRangeException(nameof(batch));
        string bundlePath = batch == 2 ? PathInRepository : Batch03Path;
        string bundleSha256 = batch == 2 ? Sha256 : Batch03Sha256;
        string directory = batch == 2 ? "script/skill/少林武僧" : "script/skill/少林禅僧";
        int expectedCount = batch == 2 ? 31 : 35;
        string path = Path.Combine(root, bundlePath);
        for (FileSystemInfo? entry = new FileInfo(path); entry is not null; entry = entry is FileInfo file ? file.Directory : ((DirectoryInfo)entry).Parent)
            if (entry.LinkTarget is not null) throw new InvalidDataException("literal_inventory_symlink");
        using var stream = File.OpenRead(path);
        if (stream.Length is < 1 or > 524288) throw new InvalidDataException("literal_inventory_budget");
        byte[] bytes = new byte[checked((int)stream.Length)]; stream.ReadExactly(bytes);
        if (LiteralLevelBatch.Hash(bytes) != bundleSha256) throw new InvalidDataException("literal_inventory_sha256");
        using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 8 }); var d = document.RootElement;
        if (d.GetProperty("schemaVersion").GetInt32() != 1 || d.GetProperty("authority").GetString() != "source-bytes-not-runtime-admission" ||
            d.GetProperty("repository").GetString() != "balbalbal-tech/gs" || d.GetProperty("commit").GetString() != "5988037fa7f800370581c30c23d3b12a37655a9c" ||
            d.GetProperty("encoding").GetString() != "gb18030" || d.GetProperty("directory").GetString() != directory || d.GetProperty("scripts").GetArrayLength() != expectedCount)
            throw new InvalidDataException("literal_inventory_identity");
        foreach (var row in d.GetProperty("scripts").EnumerateArray())
        {
            string upstream = row.GetProperty("upstreamPath").GetString()!, blob = row.GetProperty("gitBlob").GetString()!, sha256 = row.GetProperty("sha256").GetString()!;
            int size = row.GetProperty("bytes").GetInt32();
            if (!upstream.StartsWith(directory + "/", StringComparison.Ordinal) || upstream.Split('/').Any(x => x is ".." or "." || x.Length == 0) || upstream.Contains('\\') || size is < 1 or > 262144)
                throw new InvalidDataException("literal_inventory_path_or_size");
            byte[] source = Convert.FromBase64String(row.GetProperty("base64").GetString()!);
            string actualBlob = Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes("blob " + source.Length.ToString(CultureInfo.InvariantCulture) + "\0").Concat(source).ToArray())).ToLowerInvariant();
            if (source.Length != size || LiteralLevelBatch.Hash(source) != sha256 || actualBlob != blob) throw new InvalidDataException("literal_inventory_source_identity");
            var pin = JsonSerializer.SerializeToElement(new { sourceBundle = bundlePath, upstreamPath = upstream, gitBlob = blob, sha256, bytes = size });
            // TryAdd prevents redefinition of an existing runtime inventory's source path.
            if (!pins.TryAdd(upstream, pin) || !scripts.TryAdd("\\" + upstream.Replace('/', '\\'), source)) throw new InvalidDataException("literal_inventory_duplicate_path");
        }
    }
}
