using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.SourceItems;
using System.Text;
using System.Text.Json;

int checks = 0;
void Require(bool condition, string why) { if (!condition) throw new Exception(why); checks++; }
string Id(SourceNativeItemTemplateKeyRow row) => row.Source.SourcePath + ":" + row.PhysicalLine;
using var sourceAudit = JsonDocument.Parse(File.ReadAllBytes(args[0]));
Require(sourceAudit.RootElement.GetProperty("status").GetString() == "PASS", "independent byte audit passed");
var shapes = sourceAudit.RootElement.GetProperty("tableShapes").EnumerateArray().ToDictionary(x => x.GetProperty("sourcePath").GetString()!, StringComparer.Ordinal);
var expectedRows = sourceAudit.RootElement.GetProperty("unsupportedRows").EnumerateArray().ToArray();
var legacy = SourceNativeItemTemplateKeyConfiguration.Current;
var originalRows = legacy.Rows.ToArray();
var originalRaw = originalRows.Select(r => r.RawConfiguration.GetRawText()).ToArray();
var originalParsed = originalRows.Select(r => r.ParsedInt32Tuple).ToArray();
var originalStored = originalRows.Select(r => r.InitializerStoredKey).ToArray();
var prelude = SourceNativeItemKeyPreludeV2.Read(legacy);
Require(SourceNativeItemKeyPreludeV2.Version == 2 && !prelude.RuntimeEnabled && ReferenceEquals(prelude.LegacyDeclarations, legacy), "separate v2 view");
Require(prelude.TableShapes.Count == 29 && prelude.Rows.Count == 127, "bounded fixed slice");
Require(prelude.Rows.Select(r => Id(r.RawDeclaration)).SequenceEqual(legacy.Rows.Where(r => r.Status == SourceNativeItemDeclarationStatus.UnsupportedKeyFields).Select(Id)), "all 127 unsupported identities and order retained");
foreach (var shape in prelude.TableShapes)
{
    var expected = shapes[shape.Source.SourcePath];
    Require(shape.ParsedHeightIncludingHeader == expected.GetProperty("height").GetInt32() && shape.ParsedWidth == expected.GetProperty("width").GetInt32() && shape.DataRowStart == 2 && shape.DataRowEndInclusive == shape.ParsedHeightIncludingHeader, "shape independently scanned from exact original bytes");
    Require(shape.LoadSuccess == SourceNativeItemUnprovenOutcome.Unknown && shape.Precondition == SourceNativeItemKeyPreludeV2.PinnedBytesPrecondition, "conditional shape not runtime load");
}
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var encoding = Encoding.GetEncoding("gb18030", EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
int nameSkipped = 0, genreSkipped = 0, defaultIntegerOutputs = 0, integerCallsReached = 0;
for (int i = 0; i < prelude.Rows.Count; i++)
{
    var row = prelude.Rows[i]; var expected = expectedRows[i];
    Require(Id(row.RawDeclaration) == expected.GetProperty("sourcePath").GetString() + ":" + expected.GetProperty("physicalLine").GetInt32() && row.RawDeclaration.RawRowSha256 == expected.GetProperty("rawRowSha256").GetString(), "independent unsupported origin");
    Require(row.Skip.ToString() == expected.GetProperty("skip").GetString(), "independent earliest skip");
    Require(!row.RuntimeEnabled && !row.KeyStoresReached && row.RowEligibility == SourceNativeItemUnprovenOutcome.Unknown && row.LoadSuccess == SourceNativeItemUnprovenOutcome.Unknown && row.NativeDuplicateOutcome == SourceNativeItemUnprovenOutcome.Unknown, "only conditional prelude skip, no key/winner/load");
    Require(row.RawDeclaration.ParsedInt32Tuple is null && row.RawDeclaration.InitializerStoredKey is null && row.RawDeclaration.DownstreamLookupProjection is null, "legacy unsupported row not promoted");
    var cells = row.RawDeclaration.RawConfiguration.GetProperty("cells").EnumerateArray().Select(x => x.GetString()!).ToArray();
    var expectedCalls = expected.GetProperty("calls").EnumerateArray().ToArray();
    Require(row.GetterSequence.Count == 4, "four ordered observations including not-reached");
    for (int c = 0; c < 4; c++)
    {
        var call = row.GetterSequence[c]; var e = expectedCalls[c];
        int? ExpectedInt(string property) => e.GetProperty(property).ValueKind == JsonValueKind.Null ? null : e.GetProperty(property).GetInt32();
        Require(call.PhysicalColumn == c + 1 && call.SourceCell == (cells.Length > c ? cells[c] : null), "raw field unchanged");
        Require(call.ReturnStatus == ExpectedInt("returnStatus") && call.Int32Output == ExpectedInt("int32Output") && call.CallerDefaultWritten == e.GetProperty("callerDefaultWritten").GetBoolean(), "return status/output/default are separate");
        Require((call.Execution == SourceNativeItemGetterExecutionV2.Reached) == call.ReturnStatus.HasValue, "short circuit reachability");
        string? stringHex = call.StringOutput is null ? null : Convert.ToHexString(encoding.GetBytes(call.StringOutput)).ToLowerInvariant();
        Require(stringHex == e.GetProperty("stringOutputHex").GetString(), "bounded name output bytes");
        Require(call.GetterAddress == (c == 0 ? 0xf5add4u : 0xf5afd8u) && call.CallerNegativeStatusBranch == new uint[] { 0x78a385, 0x78a3ca, 0x78a41b, 0x78a46c }[c], "concrete getter and caller branch");
        if (c > 0 && call.ReturnStatus.HasValue) integerCallsReached++;
        if (call.Int32Output == 0) { defaultIntegerOutputs++; Require(call.ReturnStatus == -1 && c == 1, "zero output is negative status skip before any key store"); }
    }
    if (row.Skip == SourceNativeItemPreludeSkipV2.EmptyNameColumn1)
    {
        nameSkipped++;
        Require(row.GetterSequence[0].ReturnStatus == -1 && row.GetterSequence.Skip(1).All(c => c.ReturnStatus is null), "name failure stops all key getters");
    }
    else
    {
        genreSkipped++;
        Require(row.GetterSequence[0].ReturnStatus == 1 && row.GetterSequence[1].ReturnStatus == -1 && row.GetterSequence.Skip(2).All(c => c.ReturnStatus is null), "genre failure stops detail/particular");
    }
}
Require(nameSkipped == 123 && genreSkipped == 4 && integerCallsReached == 4 && defaultIntegerOutputs == 4, "exact return-status coverage");
var four = prelude.Rows.Where(r => r.Skip == SourceNativeItemPreludeSkipV2.EmptyGenreColumn2).Select(r => Id(r.RawDeclaration)).ToArray();
Require(four.SequenceEqual(new[] { "settings/item/weapon.txt:252", "settings/item/weapon.txt:727", "settings/item/weapon.txt:973", "settings/item/ring.txt:60" }), "four concrete default-output rows");
Require(prelude.Rows.Single(r => Id(r.RawDeclaration) == "settings/item/book.txt:2").GetterSequence.Skip(1).All(c => c.ReturnStatus is null), "book noncanonical numeric annotation never converted");
for (int i = 0; i < originalRows.Length; i++)
{
    Require(ReferenceEquals(legacy.Rows[i], originalRows[i]) && legacy.Rows[i].RawConfiguration.GetRawText() == originalRaw[i] && legacy.Rows[i].ParsedInt32Tuple == originalParsed[i] && legacy.Rows[i].InitializerStoredKey == originalStored[i], "all V1 raw row identities/content/tuples unchanged");
}
Require(legacy.DeclaredRows == 30216 && legacy.UnsupportedRows == 127 && legacy.Rows.Count(r => r.ParsedInt32Tuple.HasValue && r.CanonicalSourceKey is null) == 84, "V1 aggregate unchanged");
var repeated = SourceNativeItemKeyPreludeV2.Read(legacy);
Require(repeated.Rows.Select(r => Id(r.RawDeclaration)).SequenceEqual(prelude.Rows.Select(r => Id(r.RawDeclaration))), "repeat deterministic, no load state");

SourceMonsterReferenceContentResult Ref(SourceMonsterReferencedFile file) => new("source-row:cell:37", file.RawReference, SourceMonsterReferenceContentStatus.VerifiedContentUnsupportedExecution, file);
var references = SourceMonsterReferencedContent.LoadIndex(Path.GetFullPath(args[1]), "751b45eee5d4a10c1c442fe0d3c3b18f6797ba6ce8b5a00c5a17d1f4ab90936d");
int files = 0, rows = 0, canonicalCandidates = 0, unmatched = 0, declarationMatches = 0;
foreach (var file in references.Files.Values.Where(f => f.SourceRepositoryPath.StartsWith("settings/droprate/", StringComparison.Ordinal)))
{
    var exact = SourceMonsterDropIniReader.ReadReference(Ref(file)).ReadItemReferences();
    var before = exact.ReadNativeInitializerKeys();
    var candidateObjects = exact.Rows.Select(r => r.Candidates.ToArray()).ToArray();
    var after = exact.ReadNativeInitializerKeys();
    files++;
    Require(ReferenceEquals(before.ExactQuery, exact) && ReferenceEquals(after.ExactQuery, exact) && ReferenceEquals(before.Declarations, prelude.LegacyDeclarations), "same unmodified exact/V1 query");
    for (int i = 0; i < exact.Rows.Count; i++)
    {
        rows++;
        Require(ReferenceEquals(before.Rows[i].ExactReference, exact.Rows[i]) && ReferenceEquals(after.Rows[i].ExactReference, exact.Rows[i]) && exact.Rows[i].Candidates.Count == candidateObjects[i].Length, "exact row/candidate count untouched");
        for (int c = 0; c < candidateObjects[i].Length; c++) Require(ReferenceEquals(exact.Rows[i].Candidates[c], candidateObjects[i][c]), "canonical candidate object/order preserved");
        Require(before.Rows[i].ExactParsedDeclarations.SequenceEqual(after.Rows[i].ExactParsedDeclarations) && before.Rows[i].LookupStoredKeyDeclarations.SequenceEqual(after.Rows[i].LookupStoredKeyDeclarations), "declaration joins unchanged");
        canonicalCandidates += exact.Rows[i].Candidates.Count;
        declarationMatches += before.Rows[i].LookupStoredKeyDeclarations.Count;
        if (exact.Rows[i].Status == SourceDropItemReferenceStatus.NoDecodedCanonicalMatch) unmatched++;
    }
}
Require(files == 383 && rows == 2115 && canonicalCandidates == 2672 && unmatched == 13 && declarationMatches == 2100, "383 INIs baseline preserved");
Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", version = 2, checks, tables = prelude.TableShapes.Count, physicalRowsIncludingHeaders = prelude.TableShapes.Sum(t => t.ParsedHeightIncludingHeader), legacyUnsupportedRows = prelude.Rows.Count, nameSkipped, genreSkipped, integerCallsReached, defaultIntegerOutputs, numericConversionReached = 0, newStoredKeys = 0, fourDefaultOutputRows = four, files, rows, canonicalCandidates, unmatched, declarationMatches, runtimeEnabled = false, originalExecuted = false, scope = "conditional exact-byte getter prelude; existing declaration/query semantics unchanged; no runtime load, full row eligibility or native winner" }));
