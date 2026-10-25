using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.SourceItems;
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

int checks = 0;
void Require(bool condition, string message) { if (!condition) throw new Exception(message); checks++; }
string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
string Id(SourceNativeItemTemplateKeyRow row) => row.Source.SourcePath + ":" + row.PhysicalLine;
using var audit = JsonDocument.Parse(File.ReadAllBytes(args[1]));
Require(audit.RootElement.GetProperty("status").GetString() == "PASS", "independent audit passed");
var expectedTables = audit.RootElement.GetProperty("tables").EnumerateArray().ToDictionary(t => t.GetProperty("sourcePath").GetString()!, StringComparer.Ordinal);
var configuration = SourceNativeItemTemplateKeyConfiguration.Current;
Require(configuration.Tables.Count == 29 && configuration.Rows.Count == 30343 && configuration.DeclaredRows == 30216 && configuration.UnsupportedRows == 127, "bounded coverage");
Require(configuration.Tables.Sum(t => t.Source.PhysicalRowsIncludingHeader) == 30372, "headers counted separately");
Require(configuration.Tables.Select(t => t.InitializerCall).SequenceEqual(SourceDropItemInitializerReader.Calls.Where(c => c.LoaderAddress == 0x78a288)), "common loader order");
Require(!configuration.RuntimeEnabled && configuration.Tables.All(t => t.Source.SourcePath != "settings/item/surface.txt"), "different loader excluded");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var encoding = Encoding.GetEncoding("gb18030", EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
int canonicalNull = 0, forced = 0, partialUnsupported = 0;
var rawIndex = new Dictionary<SourceDropItemTuple, List<SourceNativeItemTemplateKeyRow>>();
var storedIndex = new Dictionary<SourceNativeItemStoredKey, List<SourceNativeItemTemplateKeyRow>>();
foreach (var table in configuration.Tables)
{
    var pin = table.Source;
    var expected = expectedTables[pin.SourcePath];
    Require(expected.GetProperty("sha256").GetString() == pin.SourceSha256 && expected.GetProperty("gitBlob").GetString() == pin.GitBlobSha1 && expected.GetProperty("bytes").GetInt32() == pin.SourceBytes, "independent source pins");
    Require(expected.GetProperty("physicalRows").GetInt32() == table.Rows.Count + 1 && expected.GetProperty("supportedRows").GetInt32() == pin.DeclaredRows && expected.GetProperty("unsupportedRows").GetInt32() == pin.UnsupportedRows, "independent table counts");
    Require(expected.GetProperty("lineEnding").GetString() == pin.LineEnding && expected.GetProperty("finalLineEnding").GetBoolean() == pin.FinalLineEnding, "physical newline pins");
    Require(table.RawHeader.GetProperty("physicalLine").GetInt32() == 1 && table.RawHeader.GetProperty("cells").EnumerateArray().Select(c => c.GetString()).SequenceEqual(table.SourceColumns), "header separate");
    var rawLines = new List<byte[]> { encoding.GetBytes(string.Join("\t", table.RawHeader.GetProperty("cells").EnumerateArray().Select(c => c.GetString()))) };
    Require(Hash(rawLines[0]) == table.RawHeader.GetProperty("rawRowSha256").GetString(), "header row bytes");
    for (int i = 0; i < table.Rows.Count; i++)
    {
        var row = table.Rows[i];
        Require(ReferenceEquals(row.Source, pin) && ReferenceEquals(row.InitializerCall, table.InitializerCall) && row.PhysicalLine == i + 2, "origin order identity");
        Require(!row.RuntimeEnabled && row.LoadSuccess == SourceNativeItemUnprovenOutcome.Unknown && row.RowEligibility == SourceNativeItemUnprovenOutcome.Unknown && row.NativeDuplicateOutcome == SourceNativeItemUnprovenOutcome.Unknown, "no native outcomes inferred");
        var raw = row.RawConfiguration;
        var cells = raw.GetProperty("cells").EnumerateArray().Select(c => c.GetString()!).ToArray();
        byte[] rawBytes = encoding.GetBytes(string.Join("\t", cells));
        rawLines.Add(rawBytes);
        Require(Hash(rawBytes) == row.RawRowSha256 && row.RawRowSha256 == raw.GetProperty("rawRowSha256").GetString(), "row bytes and raw identity");
        var independentFields = new int?[3];
        for (int field = 0; field < 3; field++)
        {
            int column = field + 2;
            var f = row.SourceFields[field];
            string? text = cells.Length >= column ? cells[column - 1] : null;
            Require(f.PhysicalColumn == column && f.RawText == text, "positional raw source fields");
            if (!string.IsNullOrEmpty(text) && text.All(c => c >= 48 && c <= 57) && long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out long value) && value <= int.MaxValue)
                independentFields[field] = (int)value;
            Require(f.ParsedInt32 == independentFields[field] && (f.Status == SourceNativeItemKeyFieldStatus.PinnedUnsignedAsciiInt32) == independentFields[field].HasValue, "independent numeric domain");
        }
        SourceDropItemTuple? independentKey = independentFields.All(x => x.HasValue) ? new(independentFields[0]!.Value, independentFields[1]!.Value, independentFields[2]!.Value) : null;
        Require(row.ParsedInt32Tuple == independentKey, "independent parsed tuple");
        if (independentKey is not { } k)
        {
            Require(row.Status == SourceNativeItemDeclarationStatus.UnsupportedKeyFields && row.InitializerStoredKey is null && row.DownstreamLookupProjection is null, "unsupported preserved without zero tuple");
            if (independentFields.Any(x => x.HasValue)) partialUnsupported++;
            continue;
        }
        var stored = new SourceNativeItemStoredKey((byte)(k.Genre & 0xff), (byte)(k.Detail & 0xff), (ushort)(k.Particular & 0xffff));
        bool force = (stored.Genre == 2 && stored.Detail == 14) || (stored.Genre == 1 && stored.Detail == 6);
        var lookup = stored.AsTuple with { Particular = force ? 1 : stored.Particular };
        Require(row.Status == SourceNativeItemDeclarationStatus.DeclaredKey && row.InitializerStoredKey == stored && row.DownstreamLookupProjection!.OriginalTuple == k && row.DownstreamLookupProjection.TruncatedTuple == stored.AsTuple && row.DownstreamLookupProjection.LookupTuple == lookup && row.DownstreamLookupProjection.ParticularForced == force, "raw/stored/lookup views distinct and independently checked");
        if (force) forced++;
        if (!rawIndex.TryGetValue(k, out var byRaw)) rawIndex.Add(k, byRaw = []);
        byRaw.Add(row);
        if (!storedIndex.TryGetValue(stored, out var byStored)) storedIndex.Add(stored, byStored = []);
        byStored.Add(row);
        if (row.CanonicalSourceKey is null)
        {
            canonicalNull++;
            Require(raw.GetProperty("sourceKey").ValueKind == JsonValueKind.Null, "canonical null preserved");
        }
        else Require(row.CanonicalSourceKey == k, "canonical nonnull tuple unchanged");
    }
    var separator = pin.LineEnding == "LF" ? new byte[] { 10 } : new byte[] { 13, 10 };
    using var output = new MemoryStream();
    for (int i = 0; i < rawLines.Count; i++) { if (i > 0) output.Write(separator); output.Write(rawLines[i]); }
    if (pin.FinalLineEnding) output.Write(separator);
    var source = output.ToArray();
    Require(source.Length == pin.SourceBytes && Hash(source) == pin.SourceSha256, "independent full source reconstruction");
    byte[] prefix = Encoding.ASCII.GetBytes($"blob {source.Length}\0");
    Require(Convert.ToHexString(SHA1.HashData(prefix.Concat(source).ToArray())).ToLowerInvariant() == pin.GitBlobSha1, "independent full source git blob");
}
Require(canonicalNull == 84 && forced == 2 && partialUnsupported > 0, "additional keys and partial rows");
var additions = configuration.Tables.Where(t => t.Rows.Any(r => r.ParsedInt32Tuple.HasValue && r.CanonicalSourceKey is null))
    .ToDictionary(t => t.Source.SourcePath, t => t.Rows.Count(r => r.ParsedInt32Tuple.HasValue && r.CanonicalSourceKey is null));
Require(additions.Count == 4 && additions["settings/item/cape.txt"] == 17 && additions["settings/item/foot.txt"] == 14 && additions["settings/item/badge.txt"] == 17 && additions["settings/item/activity_item.txt"] == 36, "four nonstandard-header tables");
Require(rawIndex.Count == 30216 && storedIndex.Count == 30216, "no duplicate/narrowing collisions in pinned domain only");
foreach (var pair in rawIndex) Require(configuration.FindParsedDeclarations(pair.Key).SequenceEqual(pair.Value), "parsed index order complete");
foreach (var pair in storedIndex) Require(configuration.FindStoredDeclarations(pair.Key).SequenceEqual(pair.Value), "stored index order complete");
var expectedUnsupported = audit.RootElement.GetProperty("unsupportedRows").EnumerateArray().Select(x => x.GetProperty("sourcePath").GetString() + ":" + x.GetProperty("physicalLine").GetInt32()).ToArray();
Require(configuration.Rows.Where(r => r.Status == SourceNativeItemDeclarationStatus.UnsupportedKeyFields).Select(Id).SequenceEqual(expectedUnsupported), "all unsupported row identities independently retained");
// Check the deliberately narrow parser contract without widening the authenticated corpus.
var parser = typeof(SourceNativeItemTemplateKeyConfiguration).GetMethod("ReadField", BindingFlags.NonPublic | BindingFlags.Static)!;
foreach (string raw in new[] { "", "-1", "+1", " 1", "1 ", "1x", "0x10", "１", "2147483648", "9999999999999999999999" })
{
    var f = (SourceNativeItemKeyField)parser.Invoke(null, new object[] { 2, new[] { "name", raw } })!;
    Require(f.RawText == raw && f.ParsedInt32 is null && f.Status == SourceNativeItemKeyFieldStatus.UnsupportedIntegerDomain, "unsupported text not zero filled or called native rejected");
}
foreach (var sample in new[] { ("0", 0), ("00012", 12), ("2147483647", int.MaxValue) })
{
    var f = (SourceNativeItemKeyField)parser.Invoke(null, new object[] { 2, new[] { "name", sample.Item1 } })!;
    Require(f.ParsedInt32 == sample.Item2 && f.Status == SourceNativeItemKeyFieldStatus.PinnedUnsignedAsciiInt32, "bounded int32 success");
}
var missing = (SourceNativeItemKeyField)parser.Invoke(null, new object[] { 4, new[] { "name", "0" } })!;
Require(missing.RawText is null && missing.ParsedInt32 is null && missing.Status == SourceNativeItemKeyFieldStatus.UnsupportedMissingColumn, "missing distinct from empty");

SourceMonsterReferenceContentResult Ref(SourceMonsterReferencedFile f) => new("source-row:cell:37", f.RawReference, SourceMonsterReferenceContentStatus.VerifiedContentUnsupportedExecution, f);
var references = SourceMonsterReferencedContent.LoadIndex(Path.GetFullPath(args[0]), "751b45eee5d4a10c1c442fe0d3c3b18f6797ba6ce8b5a00c5a17d1f4ab90936d");
int files = 0, dropRows = 0, canonicalCandidates = 0, canonicalUnmatched = 0, parsedMatches = 0, storedMatches = 0;
var newlyDeclared = new List<object>();
SourceMonsterDropItemReferenceQuery? witness = null;
foreach (var file in references.Files.Values.Where(f => f.SourceRepositoryPath.StartsWith("settings/droprate/", StringComparison.Ordinal)))
{
    var exact = SourceMonsterDropIniReader.ReadReference(Ref(file)).ReadItemReferences();
    var baseline = exact.Rows.Select(r => (Row: r, Key: r.Key, Status: r.Status, Candidates: r.Candidates.ToArray())).ToArray();
    var query = exact.ReadNativeInitializerKeys();
    files++;
    Require(ReferenceEquals(query.ExactQuery, exact) && ReferenceEquals(query.Declarations, configuration) && !query.RuntimeEnabled && query.Rows.Count == baseline.Length, "exact query identity preserved");
    for (int i = 0; i < query.Rows.Count; i++)
    {
        var row = query.Rows[i]; var old = baseline[i]; dropRows++;
        Require(ReferenceEquals(row.ExactReference, old.Row) && ReferenceEquals(exact.Rows[i], old.Row) && old.Row.Key == old.Key && old.Row.Status == old.Status && old.Row.Candidates.Count == old.Candidates.Length, "exact row identity and fields preserved");
        for (int j = 0; j < old.Candidates.Length; j++) Require(ReferenceEquals(old.Row.Candidates[j], old.Candidates[j]), "all exact candidate identities and order preserved");
        canonicalCandidates += old.Candidates.Length;
        if (old.Status == SourceDropItemReferenceStatus.NoDecodedCanonicalMatch) canonicalUnmatched++;
        Require(!row.RuntimeEnabled && row.LoadSuccess == SourceNativeItemUnprovenOutcome.Unknown && row.NativeDuplicateOutcome == SourceNativeItemUnprovenOutcome.Unknown, "query no runtime outcome");
        var parsed = old.Key is { } key && rawIndex.TryGetValue(key, out var foundRaw) ? foundRaw : [];
        List<SourceNativeItemTemplateKeyRow> stored = [];
        if (old.Key is { } dropKey)
        {
            byte g = (byte)(dropKey.Genre & 255), d = (byte)(dropKey.Detail & 255);
            ushort p = (ushort)(((g == 2 && d == 14) || (g == 1 && d == 6)) ? 1 : dropKey.Particular & 65535);
            storedIndex.TryGetValue(new(g, d, p), out var foundStored);
            stored = foundStored ?? [];
            Require(row.DropLookupProjection!.LookupTuple == new SourceDropItemTuple(g, d, p), "independent drop normalization");
        }
        else Require(row.DropLookupProjection is null, "unsupported drop key stays absent");
        Require(row.ExactParsedDeclarations.SequenceEqual(parsed) && row.LookupStoredKeyDeclarations.SequenceEqual(stored), "separate declaration joins and order match independent indexes");
        parsedMatches += parsed.Count; storedMatches += stored.Count;
        if (old.Status == SourceDropItemReferenceStatus.NoDecodedCanonicalMatch && parsed.Count > 0)
            newlyDeclared.Add(new { dropPath = file.SourceRepositoryPath, old.Row.DropRow.SectionNumber, old.Key, declarations = parsed.Select(r => new { r.Source.SourcePath, r.PhysicalLine, r.RawRowSha256 }) });
    }
    if (file.SourceRepositoryPath == "settings/droprate/npcdroprate027.ini")
    {
        witness = exact;
        Require(exact.Rows[0].Candidates.Count == 2 && exact.Rows[0].Candidates.Select(c => c.SourcePath).Order().SequenceEqual(new[] { "settings/item/other.txt", "settings/item/other1.txt" }), "drop027 canonical ambiguity retained");
        Require(query.Rows[0].ExactParsedDeclarations.Count == 1 && query.Rows[0].ExactParsedDeclarations[0].Source.SourcePath == "settings/item/other.txt", "initializer declaration is not canonical winner");
    }
}
Require(files == 383 && dropRows == 2115 && canonicalCandidates == 2672 && canonicalUnmatched == 13, "all 383 INIs preserve exact baseline");

// Synthetic typed-query arithmetic only; never replace authenticated source data or claim these are native rows.
var constructor = typeof(SourceMonsterDropItemReferenceQuery).GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic).Single();
SourceDropItemTuple[] syntheticKeys = [new(258, 1, 11), new(-254, 257, 65547), new(258, 270, -1),
    new(257, 262, 65535), new(-255, -250, int.MinValue), new(int.MinValue, int.MinValue, int.MinValue),
    new(int.MaxValue, int.MaxValue, int.MaxValue), new(2, 14, 99), new(1, 6, 99)];
int syntheticStoredMatches = 0;
foreach (var key in syntheticKeys)
{
    var originalRow = witness!.Rows[0].DropRow;
    var syntheticRow = originalRow with
    {
        Genre = originalRow.Genre with { Value = key.Genre },
        Detail = originalRow.Detail with { Value = key.Detail },
        Particular = originalRow.Particular with { Value = key.Particular }
    };
    var exactRow = new SourceDropItemReference(syntheticRow, key, SourceDropItemReferenceStatus.NoDecodedCanonicalMatch, Array.Empty<SourceDropItemCandidate>());
    var synthetic = (SourceMonsterDropItemReferenceQuery)constructor.Invoke(new object[] { witness.DropTable, witness.ItemCorpus, new List<SourceDropItemReference> { exactRow } });
    var query = synthetic.ReadNativeInitializerKeys();
    var result = query.Rows.Single();
    byte g = (byte)(key.Genre & 255), d = (byte)(key.Detail & 255);
    ushort p = (ushort)(((g == 2 && d == 14) || (g == 1 && d == 6)) ? 1 : key.Particular & 65535);
    storedIndex.TryGetValue(new(g, d, p), out var independentlyExpected);
    Require(ReferenceEquals(query.ExactQuery, synthetic) && ReferenceEquals(result.ExactReference, exactRow) && exactRow.Key == key && exactRow.Candidates.Count == 0, "synthetic raw query preserved");
    Require(result.ExactParsedDeclarations.Count == 0 && result.LookupStoredKeyDeclarations.SequenceEqual(independentlyExpected ?? []), "synthetic DROP normalization probes only declaration stored key");
    Require(result.DropLookupProjection!.OriginalTuple == key && result.DropLookupProjection.LookupTuple == new SourceDropItemTuple(g, d, p), "synthetic signed/force/narrowing join boundary");
    syntheticStoredMatches += result.LookupStoredKeyDeclarations.Count;
}
Require(syntheticStoredMatches == 7, "synthetic normalized stored matches, not canonical winner");

Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", checks, syntheticQueryCases = syntheticKeys.Length, syntheticStoredMatches, tables = configuration.Tables.Count, physicalRowsIncludingHeaders = 30372, physicalDataRows = configuration.Rows.Count, supportedRows = configuration.DeclaredRows, unsupportedRows = configuration.UnsupportedRows, canonicalNull, additions, forcedLookupRows = forced, partialUnsupported, rawDuplicateGroups = 0, narrowingCollisionGroups = 0, files, dropRows, canonicalCandidates, canonicalUnmatched, parsedMatches, storedMatches, newlyDeclared, runtimeEnabled = false, originalExecuted = false, scope = "pure authenticated configuration integrity only; no AI, drops, grant, save, original GS or gameplay execution" }));
