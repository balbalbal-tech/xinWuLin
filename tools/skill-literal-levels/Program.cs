using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;

if (args.Length > 0 && args[0] is "--write-opaque-inventory" or "--verify-opaque-inventory")
{ OpaqueInventoryCompiler.Run(args); return; }

if (args.Length > 0 && args[0] is "--write-inventory" or "--verify-inventory")
{ PinnedInventoryCompiler.Run(args); return; }

if (args.Length != 3 || args[0] is not ("--write" or "--verify" or "--write-batch02" or "--verify-batch02" or "--write-batch03" or "--verify-batch03"))
    throw new ArgumentException("Usage: SkillLiteralLevels --write|--verify|--write-batch02|--verify-batch02|--write-batch03|--verify-batch03 <repository-root> <batch.json>");
string root = Path.GetFullPath(args[1]), destination = Path.GetFullPath(args[2]);
byte[] expected = LiteralLevelBatch.Generate(root, args[0].EndsWith("-batch03", StringComparison.Ordinal) ? 3 : args[0].EndsWith("-batch02", StringComparison.Ordinal) ? 2 : 1);
if (args[0] is "--write" or "--write-batch02" or "--write-batch03")
{
    Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
    using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None);
    output.Write(expected);
}
else
{
    // Strict source-backed import: regenerated canonical bytes bind every field, source path,
    // level, unsupported reason and record. No tolerant/stale/unpinned JSON is accepted.
    LiteralLevelBatch.Verify(destination, expected);
}
using var document = JsonDocument.Parse(expected);
Console.WriteLine(JsonSerializer.Serialize(new { status = "LITERAL_LEVEL_BATCH_SOURCE_INTEGRITY_PASS", operation = args[0], coverage = document.RootElement.GetProperty("coverage"), sha256 = LiteralLevelBatch.Hash(expected), bytes = expected.Length, luaExecuted = false, runtimeAdmissionChanged = false }));

internal static class LiteralLevelBatch
{
    private const string ManifestPath = "config/runtime-skill-costs.json";
    private const string ManifestSha256 = "9b14a89bf32ca3cf7c43813ce9be7de9de5d2fb61b4a6c5ca578ae5765777aed";
    private const string Commit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    internal static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    internal static void Verify(string path, byte[] expected)
    {
        NoLinks(path); using var file = File.OpenRead(path);
        if (file.Length != expected.Length || file.Length > 8 * 1024 * 1024) throw new InvalidDataException("literal_level_batch_size");
        byte[] actual = new byte[checked((int)file.Length)]; file.ReadExactly(actual);
        if (!actual.AsSpan().SequenceEqual(expected)) throw new InvalidDataException("literal_level_batch_source_or_record_identity");
    }
    internal static byte[] Generate(string root, int batch = 1)
    {
        if (batch is < 1 or > 3) throw new ArgumentOutOfRangeException(nameof(batch));
        NoLinks(root);
        byte[] manifestBytes = Bounded(Path.Combine(root, ManifestPath), 65536);
        if (Hash(manifestBytes) != ManifestSha256) throw new InvalidDataException("literal_level_inventory_pin");
        using var manifest = JsonDocument.Parse(manifestBytes); var cfg = manifest.RootElement;
        if (cfg.GetProperty("sourceProfile").GetString() != "original-gs" || cfg.GetProperty("originalGsCommit").GetString() != Commit) throw new InvalidDataException("literal_level_inventory_authority");
        string sourceRoot = Path.Combine(root, "config/runtime-skill-sources");
        byte[] Pinned(JsonElement pin)
        {
            string local = pin.GetProperty("localPath").GetString()!;
            if (Path.IsPathRooted(local) || local.Split('/').Any(x => x is "." or "..")) throw new InvalidDataException("literal_level_source_path");
            string path = Path.GetFullPath(Path.Combine(sourceRoot, local));
            if (!path.StartsWith(Path.GetFullPath(sourceRoot) + Path.DirectorySeparatorChar, StringComparison.Ordinal)) throw new InvalidDataException("literal_level_source_escape");
            byte[] bytes = Bounded(path, 2 * 1024 * 1024);
            string blob = Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes("blob " + bytes.Length.ToString(CultureInfo.InvariantCulture) + "\0").Concat(bytes).ToArray())).ToLowerInvariant();
            if (bytes.Length != pin.GetProperty("bytes").GetInt32() || Hash(bytes) != pin.GetProperty("sha256").GetString() || blob != pin.GetProperty("gitBlob").GetString()) throw new InvalidDataException("literal_level_source_pin");
            return bytes;
        }
        byte[] table = Pinned(cfg.GetProperty("table")), helper = Pinned(cfg.GetProperty("helper"));
        var pins = cfg.GetProperty("rows").EnumerateArray().Select(r => r.GetProperty("source").Clone())
            .ToDictionary(p => p.GetProperty("upstreamPath").GetString()!, StringComparer.Ordinal);
        var scripts = pins.ToDictionary(p => "\\" + p.Key.Replace('/', '\\'), p => Pinned(p.Value), StringComparer.Ordinal);
        for (int additional = 2; additional <= batch; additional++) AdditionalSourceInventory.Add(root, pins, scripts, additional);
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding = Encoding.GetEncoding("gb18030", EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        var lines = new List<byte[]>(); int start = 0;
        for (int i = 0; i <= table.Length; i++) if (i == table.Length || table[i] == 10)
        { int count = i - start; if (count > 0 && table[i - 1] == 13) count--; lines.Add(table.AsSpan(start, count).ToArray()); start = i + 1; }
        var columns = encoding.GetString(lines[0]).Split('\t');
        int Column(string name) => columns.Select((v, i) => (v, i)).Single(p => p.v == name).i;
        if (columns.Length != 61) throw new InvalidDataException("literal_level_table_columns");
        int scriptColumn = Column("LvlSetScript"), maximumColumn = Column("MaxLevel");
        var ids = new HashSet<int>(); var unavailable = new List<int>(); var rows = new List<object>();
        int parsedLevels = 0, unsupportedLevels = 0, fullyParsedRows = 0, unsupportedRows = 0;
        for (int i = 1; i < lines.Count; i++)
        {
            if (lines[i].Length == 0) continue;
            var fields = encoding.GetString(lines[i]).Split('\t');
            if (fields.Length != 61 || !int.TryParse(fields[0], NumberStyles.None, CultureInfo.InvariantCulture, out int id) || id < 1 || !ids.Add(id)) throw new InvalidDataException("literal_level_table_row");
            string rawPath = fields[scriptColumn];
            if (!scripts.TryGetValue(rawPath, out var script)) { unavailable.Add(id); continue; }
            // Exact byte-decoded path equality, including case; no fuzzy path discovery.
            string upstream = pins.Keys.Single(p => "\\" + p.Replace('/', '\\') == rawPath);
            int? maximum = int.TryParse(fields[maximumColumn], NumberStyles.None, CultureInfo.InvariantCulture, out int value) && value is > 0 and <= 1000 ? value : null;
            var levels = new List<object>(); bool rowUnsupported = !maximum.HasValue;
            if (maximum.HasValue)
                for (int level = 1; level <= maximum.Value; level++)
                {
                    string status = "literal-helper-line-data-only", reason = ""; object[] records = [];
                    try
                    {
                        records = SourceSkillLiteralReader.ReadLevelMillionV1(helper, script, level, maximum.Value)
                            .Select(r => (object)new { category = r.Category, index = r.Index, value = r.Value }).ToArray(); parsedLevels++;
                    }
                    catch (NotSupportedException e) { status = "unsupported-literal-subset"; reason = e.Message; unsupportedLevels++; rowUnsupported = true; }
                    levels.Add(new { level, status, reason, records });
                }
            if (rowUnsupported) unsupportedRows++; else fullyParsedRows++;
            rows.Add(new { sourceSkillId = id, sourceLine = i + 1, rawRowSha256 = Hash(lines[i]), maxLevel = maximum, rawLevelScript = rawPath,
                script = pins[upstream], status = maximum.HasValue ? "materialized-source-script" : "unsupported-source-level-domain", levels,
                execution = "not-admitted-by-this-data", tableDefaultMerge = "not-performed-native-precedence-not-established" });
        }
        if (ids.Count != 2895 || scripts.Count != (batch == 3 ? 92 : batch == 2 ? 57 : 26)) throw new InvalidDataException("literal_level_source_coverage");
        var result = new { schemaVersion = 1, authority = "source-literal-level-configuration-not-runtime-admission", sourceRepository = "balbalbal-tech/gs", sourceCommit = Commit,
            sourceInventory = new { path = ManifestPath, sha256 = ManifestSha256, purpose = "available-pinned-script-inventory-not-runtime-allowlist-for-export" },
            table = cfg.GetProperty("table").Clone(), helper = cfg.GetProperty("helper").Clone(),
            parser = "integer-points-default-or-explicit-Line-pinned-helper-v1", runtimeAdmissionChanged = false,
            coverage = new { masterRows = ids.Count, availableScripts = scripts.Count, materializedRows = rows.Count, parsedLevels, unsupportedLevels, remainingRows = unavailable.Count },
            remainingStatus = "source-script-not-materialized-in-this-batch-not-a-semantic-or-playability-verdict", remainingSourceSkillIds = unavailable.OrderBy(x => x).ToArray(), rows };
        byte[] output = JsonSerializer.SerializeToUtf8Bytes(result);
        if (batch >= 2)
        {
            var node = System.Text.Json.Nodes.JsonNode.Parse(output)!;
            node["coverage"]!["fullyParsedRows"] = fullyParsedRows;
            node["coverage"]!["rowsWithUnsupportedLevels"] = unsupportedRows;
            node["additionalSourceInventory"] = JsonSerializer.SerializeToNode(new { path = AdditionalSourceInventory.PathInRepository, sha256 = AdditionalSourceInventory.Sha256, additionalScripts = 31, encoding = "base64-of-original-gb18030-bytes" });
            if (batch == 3) node["thirdSourceInventory"] = JsonSerializer.SerializeToNode(new { path = AdditionalSourceInventory.Batch03Path, sha256 = AdditionalSourceInventory.Batch03Sha256, additionalScripts = 35, encoding = "base64-of-original-gb18030-bytes" });
            output = JsonSerializer.SerializeToUtf8Bytes(node);
        }
        if (output.Length > 8 * 1024 * 1024) throw new InvalidDataException("literal_level_output_budget");
        return output;
    }
    private static byte[] Bounded(string path, int maximum)
    {
        NoLinks(path); using var stream = File.OpenRead(path);
        if (stream.Length is <= 0 || stream.Length > maximum) throw new InvalidDataException("literal_level_input_budget");
        byte[] bytes = new byte[checked((int)stream.Length)]; stream.ReadExactly(bytes); return bytes;
    }
    private static void NoLinks(string path)
    {
        for (FileSystemInfo? entry = File.Exists(path) ? new FileInfo(path) : new DirectoryInfo(path); entry is not null; entry = entry is FileInfo f ? f.Directory : ((DirectoryInfo)entry).Parent)
            if (entry.LinkTarget is not null) throw new InvalidDataException("literal_level_symlink");
    }
}
