using System.IO.Compression;
using System.Text.Json;

// Separate authoring syntax preservation. Never supplies runtime skill records.
internal static class OpaqueInventoryCompiler
{
    internal static void Run(string[] args)
    {
        if (args.Length != 5 || args[0] is not ("--write-opaque-inventory" or "--verify-opaque-inventory"))
            throw new ArgumentException("Usage: SkillLiteralLevels --write-opaque-inventory|--verify-opaque-inventory <repository-root> <relative-source-bundle.json> <trusted-bundle-sha256> <output.json>");
        byte[] data = Generate(Path.GetFullPath(args[1]), args[2], args[3]);
        string output = Path.GetFullPath(args[4]); NoLinks(output);
        bool gzip = output.EndsWith(".json.gz", StringComparison.Ordinal);
        byte[] carrier = data;
        if (gzip)
        {
            using var buffer = new MemoryStream();
            using (var compressor = new GZipStream(buffer, CompressionLevel.SmallestSize, leaveOpen: true)) compressor.Write(data);
            carrier = buffer.ToArray();
            // .NET gzip emits MTIME=0: canonical authoring data must never contain a clock value.
            if (carrier.Length < 18 || carrier[4] != 0 || carrier[5] != 0 || carrier[6] != 0 || carrier[7] != 0)
                throw new InvalidDataException("opaque_gzip_timestamp_header");
        }
        // Match the existing strict verifier's file bound before creating any output.
        if (carrier.Length > 8 * 1024 * 1024) throw new InvalidDataException("opaque_carrier_budget_split_inventory");
        if (args[0] == "--write-opaque-inventory")
        {
            Directory.CreateDirectory(Path.GetDirectoryName(output)!);
            using var stream = new FileStream(output, FileMode.CreateNew, FileAccess.Write, FileShare.None); stream.Write(carrier);
        }
        else LiteralLevelBatch.Verify(output, carrier);
        using var document = JsonDocument.Parse(data);
        Console.WriteLine(JsonSerializer.Serialize(new { status = "OPAQUE_SOURCE_SYNTAX_INTEGRITY_PASS", operation = args[0], coverage = document.RootElement.GetProperty("coverage"), format = gzip ? "canonical-gzip-json-v1" : "canonical-json-v1", bytes = carrier.Length, sha256 = LiteralLevelBatch.Hash(carrier), uncompressedBytes = data.Length, uncompressedSha256 = LiteralLevelBatch.Hash(data), opaqueTokenNumericEvaluationPerformed = false, runtimeAdmissionChanged = false }));
    }
    internal static byte[] Generate(string root, string bundlePath, string trustedBundleSha256)
    {
        // Reuse the complete original-index/master/helper/body gate, unchanged. This also
        // records existing computed-level statuses without reclassifying unsupported levels.
        byte[] computed = PinnedInventoryCompiler.Generate(root, bundlePath, trustedBundleSha256);
        using var computedDocument = JsonDocument.Parse(computed); var level = computedDocument.RootElement;
        string file = Path.GetFullPath(Path.Combine(root, bundlePath)); NoLinks(file);
        using var input = File.OpenRead(file);
        if (input.Length is < 1 or > 2 * 1024 * 1024) throw new InvalidDataException("opaque_bundle_budget");
        byte[] bundleBytes = new byte[checked((int)input.Length)]; input.ReadExactly(bundleBytes);
        if (LiteralLevelBatch.Hash(bundleBytes) != trustedBundleSha256) throw new InvalidDataException("opaque_bundle_changed_after_validation");
        using var bundleDocument = JsonDocument.Parse(bundleBytes);
        var validated = level.GetProperty("rows").EnumerateArray().GroupBy(r => r.GetProperty("script").GetProperty("upstreamPath").GetString()!, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.ToArray(), StringComparer.Ordinal);
        var scripts = new List<JsonElement>(); int preserved = 0, unsupported = 0, opaqueScripts = 0, integerTokens = 0, opaqueTokens = 0, outputBudget = 0;
        foreach (var source in bundleDocument.RootElement.GetProperty("scripts").EnumerateArray().OrderBy(s => s.GetProperty("upstreamPath").GetString(), StringComparer.Ordinal))
        {
            string path = source.GetProperty("upstreamPath").GetString()!;
            if (!validated.TryGetValue(path, out var rows)) throw new InvalidDataException("opaque_source_not_validated");
            byte[] bytes = Convert.FromBase64String(source.GetProperty("base64").GetString()!);
            var pin = rows[0].GetProperty("script");
            if (bytes.Length != pin.GetProperty("bytes").GetInt32() || LiteralLevelBatch.Hash(bytes) != pin.GetProperty("sha256").GetString()) throw new InvalidDataException("opaque_body_changed_after_validation");
            SourceLiteralSyntax.Result? syntax = null; string status = "source-literal-syntax-preserved-not-evaluated", reason = "";
            try
            {
                syntax = SourceLiteralSyntax.Read(bytes); preserved++;
                int count = syntax.IntegerTokens.Count(t => t.Status == "source-present-numeric-opaque-outside-runtime-literal-bound");
                integerTokens += syntax.IntegerTokens.Count; opaqueTokens += count; if (count != 0) opaqueScripts++;
            }
            catch (NotSupportedException e) { unsupported++; status = "unsupported-source-syntax-raw-body-retained-in-inventory"; reason = e.Message; }
            var record = JsonSerializer.SerializeToElement(new { script = pin, sourceSkillIds = rows.Select(r => r.GetProperty("sourceSkillId").GetInt32()).OrderBy(x => x).ToArray(),
                status, reason, syntax, numericEvaluation = "not-performed", packedScalarInterpretation = "not-performed", execution = "not-admitted-by-this-data" });
            outputBudget += System.Text.Encoding.UTF8.GetByteCount(record.GetRawText());
            if (outputBudget > 12 * 1024 * 1024) throw new InvalidDataException("opaque_output_budget_split_inventory");
            scripts.Add(record);
        }
        var result = new { schemaVersion = 1, authority = "source-syntax-opaque-tokens-not-numeric-evaluation-or-runtime-admission", sourceRepository = level.GetProperty("sourceRepository"), sourceCommit = level.GetProperty("sourceCommit"),
            selectionScope = "this-inventory-only-not-cumulative", inventory = level.GetProperty("inventory"), sourceIndex = level.GetProperty("sourceIndex"), table = level.GetProperty("table"), helper = level.GetProperty("helper"),
            spanConvention = "zero-based-original-byte-offset-and-byte-length-Latin1-one-byte-view", integerRepresentation = "exact-original-ASCII-decimal-lexeme-string-no-numeric-conversion", syntaxParser = "strict-Include-SKILL-table-integer-string-Line-symbol-v1",
            computedLevelData = new { sha256 = LiteralLevelBatch.Hash(computed), unchangedCoverage = level.GetProperty("coverage"), status = "unchanged-existing-bounded-runtime-reader-results-not-reclassified" },
            coverage = new { availableScripts = scripts.Count, syntaxPreservedScripts = preserved, unsupportedSyntaxScripts = unsupported, scriptsWithOpaqueIntegers = opaqueScripts, preservedIntegerTokens = integerTokens, opaqueIntegerTokens = opaqueTokens },
            opaqueTokenNumericEvaluationPerformed = false, runtimeAdmissionChanged = false, scripts };
        byte[] output = JsonSerializer.SerializeToUtf8Bytes(result);
        if (output.Length > 16 * 1024 * 1024) throw new InvalidDataException("opaque_output_budget_split_inventory");
        return output;
    }
    private static void NoLinks(string path)
    {
        for (FileSystemInfo? entry = File.Exists(path) ? new FileInfo(path) : new DirectoryInfo(path); entry is not null; entry = entry is FileInfo file ? file.Directory : ((DirectoryInfo)entry).Parent)
            if (entry.LinkTarget is not null) throw new InvalidDataException("opaque_symlink");
    }
}
