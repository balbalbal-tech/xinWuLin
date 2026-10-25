using System.IO.Compression;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;

// Authoring-only, data-selected batches. The original fixed-commit script index is the
// trust anchor for bodies; a caller-supplied bundle digest cannot authorize invented sources.
internal static class PinnedInventoryCompiler
{
    private const string Commit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    private const string IndexPath = "config/skills/source-script-index-v1.json";
    private const string IndexSha = "0a3d2228f6fdf29436847073a1d729f634d3c92ab3e56b38ec551aad2254bd0c";
    private const string TablePath = "config/runtime-skill-sources/native/skills.txt";
    private const string TableSha = "6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5";
    private const string HelperPath = "config/runtime-skill-sources/native/skillfunctions.lua";
    private const string HelperSha = "1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818";
    internal static void Run(string[] args)
    {
        if (args.Length != 5) throw new ArgumentException("Usage: SkillLiteralLevels --write-inventory|--verify-inventory <repository-root> <relative-source-bundle.json> <trusted-bundle-sha256> <output.json>");
        string root = Path.GetFullPath(args[1]), output = Path.GetFullPath(args[4]);
        byte[] data = Generate(root, args[2], args[3]);
        bool gzip = output.EndsWith(".json.gz", StringComparison.Ordinal);
        byte[] carrier = data;
        if (gzip)
        {
            using var buffer = new MemoryStream();
            using (var compressor = new GZipStream(buffer, CompressionLevel.SmallestSize, leaveOpen: true)) compressor.Write(data);
            carrier = buffer.ToArray();
            if (carrier.Length < 18 || carrier[4] != 0 || carrier[5] != 0 || carrier[6] != 0 || carrier[7] != 0)
                throw new InvalidDataException("inventory_gzip_timestamp_header");
        }
        if (carrier.Length > 8 * 1024 * 1024) throw new InvalidDataException("inventory_carrier_budget_split_batch");
        if (args[0] == "--write-inventory")
        {
            NoLinks(output); Directory.CreateDirectory(Path.GetDirectoryName(output)!);
            using var stream = new FileStream(output, FileMode.CreateNew, FileAccess.Write, FileShare.None); stream.Write(carrier);
        }
        else LiteralLevelBatch.Verify(output, carrier);
        using var d = JsonDocument.Parse(data);
        Console.WriteLine(JsonSerializer.Serialize(new { status = "PINNED_INVENTORY_SOURCE_INTEGRITY_PASS", operation = args[0], coverage = d.RootElement.GetProperty("coverage"), format = gzip ? "canonical-gzip-json-v1" : "canonical-json-v1", bytes = carrier.Length, sha256 = LiteralLevelBatch.Hash(carrier), uncompressedBytes = data.Length, uncompressedSha256 = LiteralLevelBatch.Hash(data), luaExecuted = false, runtimeAdmissionChanged = false }));
    }
    internal static byte[] Generate(string root, string bundlePath, string trustedBundleSha256)
    {
        if (trustedBundleSha256.Length != 64 || trustedBundleSha256.Any(c => c is not (>= '0' and <= '9' or >= 'a' and <= 'f')))
            throw new InvalidDataException("inventory_digest_required");
        string Local(string relative)
        {
            if (Path.IsPathRooted(relative) || relative.Contains('\\') || relative.Split('/').Any(x => x is ".." or "." || x.Length == 0)) throw new InvalidDataException("inventory_relative_path");
            string path = Path.GetFullPath(Path.Combine(root, relative));
            if (!path.StartsWith(Path.GetFullPath(root) + Path.DirectorySeparatorChar, StringComparison.Ordinal)) throw new InvalidDataException("inventory_path_escape");
            return path;
        }
        byte[] indexBytes = Pinned(Local(IndexPath), 2 * 1024 * 1024, IndexSha);
        byte[] table = Pinned(Local(TablePath), 2 * 1024 * 1024, TableSha);
        byte[] helper = Pinned(Local(HelperPath), 65536, HelperSha);
        byte[] bundleBytes = Pinned(Local(bundlePath), 2 * 1024 * 1024, trustedBundleSha256);
        using var indexDocument = JsonDocument.Parse(indexBytes, new JsonDocumentOptions { MaxDepth = 16 }); var index = indexDocument.RootElement;
        using var bundleDocument = JsonDocument.Parse(bundleBytes, new JsonDocumentOptions { MaxDepth = 8 }); var bundle = bundleDocument.RootElement;
        Unique(bundle);
        if (index.GetProperty("source").GetProperty("repository").GetString() != "balbalbal-tech/gs" || index.GetProperty("source").GetProperty("commit").GetString() != Commit ||
            index.GetProperty("authority").GetString() != "source-index-only-not-execution-admission") throw new InvalidDataException("inventory_original_index_authority");
        if (bundle.GetProperty("schemaVersion").GetInt32() != 1 || bundle.GetProperty("authority").GetString() != "source-bytes-not-runtime-admission" ||
            bundle.GetProperty("repository").GetString() != "balbalbal-tech/gs" || bundle.GetProperty("commit").GetString() != Commit || bundle.GetProperty("encoding").GetString() != "gb18030")
            throw new InvalidDataException("inventory_bundle_authority");
        string directory = bundle.GetProperty("directory").GetString()!;
        if (!(directory == "script/skill" || directory.StartsWith("script/skill/", StringComparison.Ordinal)) || directory.Split('/').Any(x => x is "." or ".." || x.Length == 0) || directory.Contains('\\')) throw new InvalidDataException("inventory_directory");
        var originals = index.GetProperty("scripts").EnumerateArray().ToDictionary(s => s.GetProperty("path").GetString()!, StringComparer.Ordinal);
        var references = index.GetProperty("references").EnumerateArray().ToDictionary(r => r.GetProperty("sourceSkillId").GetInt32());
        var selected = new Dictionary<string, (byte[] Bytes, JsonElement Pin)>(StringComparer.Ordinal);
        var entries = bundle.GetProperty("scripts");
        if (entries.ValueKind != JsonValueKind.Array || entries.GetArrayLength() is < 1 or > 256) throw new InvalidDataException("inventory_script_count_budget");
        foreach (var entry in entries.EnumerateArray())
        {
            string upstream = entry.GetProperty("upstreamPath").GetString()!;
            int size = entry.GetProperty("bytes").GetInt32();
            if (!upstream.StartsWith(directory + "/", StringComparison.Ordinal) || !originals.TryGetValue(upstream, out var original) || size is < 1 or > 262144 ||
                original.GetProperty("bytes").GetInt32() != size || original.GetProperty("gitBlob").GetString() != entry.GetProperty("gitBlob").GetString())
                throw new InvalidDataException("inventory_original_script_identity");
            byte[] bytes = Convert.FromBase64String(entry.GetProperty("base64").GetString()!);
            string blob = Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes("blob " + bytes.Length.ToString(CultureInfo.InvariantCulture) + "\0").Concat(bytes).ToArray())).ToLowerInvariant();
            string sha = LiteralLevelBatch.Hash(bytes);
            if (bytes.Length != size || blob != original.GetProperty("gitBlob").GetString() || sha != entry.GetProperty("sha256").GetString()) throw new InvalidDataException("inventory_original_script_bytes");
            var pin = JsonSerializer.SerializeToElement(new { upstreamPath = upstream, gitBlob = blob, sha256 = sha, bytes = size });
            if (!selected.TryAdd(upstream, (bytes, pin))) throw new InvalidDataException("inventory_duplicate_script");
        }
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding = Encoding.GetEncoding("gb18030", EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        var lines = new List<byte[]>(); int start = 0;
        for (int i = 0; i <= table.Length; i++) if (i == table.Length || table[i] == 10)
        { int length = i - start; if (length > 0 && table[i - 1] == 13) length--; lines.Add(table.AsSpan(start, length).ToArray()); start = i + 1; }
        var header = encoding.GetString(lines[0]).Split('\t');
        if (header.Length != 61 || header[0] != "ID" || header[2] != "MaxLevel" || header[46] != "LvlSetScript") throw new InvalidDataException("inventory_master_columns");
        var rows = new List<object>(); var omitted = new List<int>(); var seen = new HashSet<int>(); var used = new HashSet<string>(StringComparer.Ordinal);
        int parsedLevels = 0, unsupportedLevels = 0, fullyParsedRows = 0, blockedRows = 0, totalLevels = 0, estimatedRecordBytes = 0;
        for (int line = 1; line < lines.Count; line++)
        {
            if (lines[line].Length == 0) continue;
            var fields = encoding.GetString(lines[line]).Split('\t');
            if (fields.Length != 61 || !int.TryParse(fields[0], NumberStyles.None, CultureInfo.InvariantCulture, out int id) || id < 1 || !seen.Add(id) || !references.TryGetValue(id, out var reference)) throw new InvalidDataException("inventory_master_row");
            string? path = reference.TryGetProperty("path", out var pathField) && pathField.ValueKind == JsonValueKind.String ? pathField.GetString() : null;
            if (path is null || !selected.TryGetValue(path, out var source)) { omitted.Add(id); continue; }
            if (reference.GetProperty("status").GetString() != "indexed-not-downloaded-not-executed" || reference.GetProperty("sourcePath").GetString() != fields[46] || fields[46] != "\\" + path.Replace('/', '\\') ||
                !originals[path].GetProperty("sourceSkillIds").EnumerateArray().Any(x => x.GetInt32() == id)) throw new InvalidDataException("inventory_exact_master_reference");
            int? maximum = fields[2].Length == 0 ? null : int.TryParse(fields[2], NumberStyles.None, CultureInfo.InvariantCulture, out int n) && n > 0 ? n : throw new InvalidDataException("inventory_maximum");
            int? indexedMaximum = reference.GetProperty("maxLevel").ValueKind == JsonValueKind.Null ? null : reference.GetProperty("maxLevel").GetInt32();
            if (maximum != indexedMaximum) throw new InvalidDataException("inventory_level_reference");
            var levels = new List<object>(); bool blocked = !maximum.HasValue || maximum.Value > 1000;
            if (!blocked)
            {
                totalLevels += maximum!.Value;
                if (totalLevels > 10000) throw new InvalidDataException("inventory_level_budget_split_batch");
                for (int level = 1; level <= maximum.Value; level++)
                {
                    string status = "literal-helper-line-data-only", reason = ""; object[] records = [];
                    try
                    {
                        var values = SourceSkillLiteralReader.ReadLevelMillionV1(helper, source.Bytes, level, maximum.Value);
                        estimatedRecordBytes += values.Sum(r => Encoding.UTF8.GetByteCount(r.Category) + Encoding.UTF8.GetByteCount(r.Value) + 128) + 256;
                        if (estimatedRecordBytes > 6 * 1024 * 1024) throw new InvalidDataException("inventory_record_budget_split_batch");
                        records = values.Select(r => (object)new { category = r.Category, index = r.Index, value = r.Value }).ToArray(); parsedLevels++;
                    }
                    catch (NotSupportedException e) { blocked = true; unsupportedLevels++; status = "unsupported-literal-subset"; reason = e.Message; }
                    levels.Add(new { level, status, reason, records });
                }
            }
            used.Add(path); if (blocked) blockedRows++; else fullyParsedRows++;
            rows.Add(new { sourceSkillId = id, sourceLine = line + 1, rawRowSha256 = LiteralLevelBatch.Hash(lines[line]), maxLevel = maximum, rawLevelScript = fields[46], script = source.Pin,
                status = maximum.HasValue && maximum.Value <= 1000 ? "materialized-source-script" : "unsupported-source-level-domain", levels,
                execution = "not-admitted-by-this-data", tableDefaultMerge = "not-performed-native-precedence-not-established" });
        }
        if (seen.Count != 2895 || used.Count != selected.Count) throw new InvalidDataException("inventory_master_or_used_script_coverage");
        var result = new { schemaVersion = 1, authority = "source-literal-level-inventory-not-runtime-admission", sourceRepository = "balbalbal-tech/gs", sourceCommit = Commit,
            selectionScope = "this-inventory-only-not-cumulative", inventory = new { path = bundlePath, sha256 = trustedBundleSha256 }, sourceIndex = new { path = IndexPath, sha256 = IndexSha },
            table = new { path = TablePath, sha256 = TableSha }, helper = new { path = HelperPath, sha256 = HelperSha }, parser = "integer-points-default-or-explicit-Line-pinned-helper-v1", runtimeAdmissionChanged = false,
            coverage = new { masterRows = seen.Count, availableScripts = selected.Count, materializedRows = rows.Count, fullyParsedRows, rowsWithUnsupportedLevels = blockedRows, parsedLevels, unsupportedLevels, outsideThisInventoryRows = omitted.Count },
            outsideThisInventoryStatus = "not-in-this-inventory-not-a-global-coverage-or-playability-verdict", outsideThisInventorySourceSkillIds = omitted.OrderBy(x => x).ToArray(), rows };
        byte[] output = JsonSerializer.SerializeToUtf8Bytes(result);
        if (output.Length > 8 * 1024 * 1024) throw new InvalidDataException("inventory_output_budget_split_batch");
        return output;
    }
    private static byte[] Pinned(string path, int maximum, string sha)
    {
        NoLinks(path); using var stream = File.OpenRead(path);
        if (stream.Length is < 1 || stream.Length > maximum) throw new InvalidDataException("inventory_input_budget");
        byte[] bytes = new byte[checked((int)stream.Length)]; stream.ReadExactly(bytes);
        if (LiteralLevelBatch.Hash(bytes) != sha) throw new InvalidDataException("inventory_input_digest"); return bytes;
    }
    private static void NoLinks(string path)
    {
        for (FileSystemInfo? entry = File.Exists(path) ? new FileInfo(path) : new DirectoryInfo(path); entry is not null; entry = entry is FileInfo file ? file.Directory : ((DirectoryInfo)entry).Parent)
            if (entry.LinkTarget is not null) throw new InvalidDataException("inventory_symlink");
    }
    private static void Unique(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        { var seen = new HashSet<string>(StringComparer.Ordinal); foreach (var p in value.EnumerateObject()) { if (!seen.Add(p.Name)) throw new InvalidDataException("inventory_duplicate_property"); Unique(p.Value); } }
        else if (value.ValueKind == JsonValueKind.Array) foreach (var item in value.EnumerateArray()) Unique(item);
    }
}
