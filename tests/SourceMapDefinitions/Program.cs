using System.Collections;
using System.Text;
using System.Text.Json;
using Jianxia2.SourceMapDefinitions;

if (args.Length != 2) throw new ArgumentException("Expected input root and result path.");
string root = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]);
var paths = new[] { Path.Combine(root, "raw", "maps__map_list.ini"), Path.Combine(root, "raw", "servercfg.ini"),
    Path.Combine(root, "raw", "maps__worldset_1.ini"), Path.Combine(root, "effective-map-catalog.json") };
byte[][] original = paths.Select(File.ReadAllBytes).ToArray();
int checks = 0, rejections = 0;
void Check(bool condition, string name) { checks++; if (!condition) throw new InvalidOperationException("FAIL:" + name); }
void Reject(Action action, string name, Type? type = null)
{
    try { action(); } catch (Exception e) when ((type ?? typeof(SourceMapDefinitionException)).IsInstanceOfType(e))
    { checks++; rejections++; return; }
    throw new InvalidOperationException("EXPECTED_REJECTION:" + name);
}
SourceMapDefinitionInputs Inputs(byte[][] b) => new(b[0], b[1], b[2], b[3]);
SourceMapDefinitionPlan Compile() => SourceMapDefinitionCompiler.Compile(Inputs(original));
var plan = Compile();
Check(plan.Maps.Count == 693, "693-source-ids");
Check(plan.Maps.Select(m => m.SourceGsMapId).Distinct().Count() == 693, "unique-source-ids");
Check(plan.StemGroups.Count == 255, "255-distinct-stems");
Check(plan.StemGroups.Sum(g => g.SourceGsMapIds.Count) == 693, "all-map-memberships-retained");
Check(plan.StemGroups.Select(g => g.IdentitySha256).Distinct().Count() == 255, "unique-stem-identities");
Check(plan.ServerSelectedCandidateCount == 318, "318-not317-selected-candidates");
Check(plan.Maps.Where(m => m.WorldsetSelection.SelectedCandidate).Select(m => m.SourceStem).Distinct().Count() == 158, "selected-stems");
Check(plan.InputWitnesses.Count == 4, "four-inputs");
Check(plan.InputWitnesses.Count(w => w.Kind == SourceMapInputKind.OriginalGsBytes && w.OriginalGitBlob is not null) == 3, "three-original-inputs");
Check(plan.InputWitnesses.Count(w => w.Kind == SourceMapInputKind.DerivedOfflineCatalog && w.OriginalGitBlob is null) == 1, "one-derived-input-not-original");
Check(!plan.RuntimeActivation && plan.AllOriginalRegionsParsed == SourceMapKnowledge.Unknown, "plan-capability-boundary");
Check(plan.Maps.Count(m => m.Wor.Observation == SourceMapFileObservation.LocatedByPinnedDerivedCatalog) == 654, "wor-count");
Check(plan.Maps.Count(m => m.Ini.Observation == SourceMapFileObservation.LocatedByPinnedDerivedCatalog) == 653, "ini-count");
Check(plan.Maps.Count(m => m.DynamicDat.Observation == SourceMapFileObservation.LocatedByPinnedDerivedCatalog) == 158, "dat-located-count");
Check(plan.Maps.Where(m => m.DynamicDat.ObservedSha256 is not null).Select(m => m.DynamicDat.ExpectedVirtualPath).Distinct().Count() == 112, "dat-paths-not-map-count");
Check(plan.Maps.Count(m => m.CatalogDecodedDynamicSorts > 0) == 157, "decoded-not-located-count");
Check(plan.Maps.Count(m => m.FixedRegions.CatalogDecodedFixedRecordLowerBound > 0) == 108, "fixed-map-count");
Check(plan.Maps.Count(m => m.CatalogDecodedDynamicSorts > 0 || m.FixedRegions.CatalogDecodedFixedRecordLowerBound > 0) == 201, "parsed-record-map-union");
Check(plan.Maps.Sum(m => m.CatalogDecodedDynamicSorts) == 461, "dynamic-record-count");
Check(plan.Maps.Sum(m => m.CatalogDynamicCandidateAnchors) == 32933, "anchor-count");
Check(plan.Maps.Sum(m => m.FixedRegions.CatalogDecodedFixedRecordLowerBound) == 3814, "fixed-lower-bound");
Check(plan.Maps.Sum(m => m.FixedRegions.CatalogUnresolvedObservations) == 8692, "unresolved-not-discarded");
Check(plan.Maps.Count(m => m.FixedRegions.CatalogUnresolvedObservations > 0) == 21, "unresolved-map-count");
Check(plan.Maps.Where(m => m.WorldsetSelection.SelectedCandidate).Sum(m => m.FixedRegions.CatalogUnresolvedObservations) == 1023, "selected-unresolved");
var city = plan.Find(100) ?? throw new Exception("missing100");
var west = plan.Find(105) ?? throw new Exception("missing105");
Check(city.SourceStem == "江南区\\泉州", "100-stem");
Check(city.DeclaredNpcSorts == 0 && city.DynamicRequirement == SourceMapDynamicRequirement.NotRequiredByDeclaredZeroSorts, "100-zero-dynamic-sorts");
Check(city.DynamicDat.Observation == SourceMapFileObservation.NotLocatedByPinnedDerivedCatalog, "100-no-dynamic-dat");
Check(city.FixedRegions.CatalogDecodedFixedRecordLowerBound == 38, "100-fixed-without-dynamic-dat");
Check(city.FixedRegions.Rect?.CandidatePathCount == 540 && city.FixedRegions.CatalogPresentPaths == 301 && city.FixedRegions.CatalogMissingPaths == 239, "100-region-observations");
Check(city.FixedRegions.EnumerateCandidatePaths().Count() == 540, "100-lazy-candidate-count");
Check(city.FixedRegions.EnumerateCandidatePaths().First() == "\\maps\\江南区\\泉州\\v_085\\076_Region_S.dat", "100-first-path");
Check(city.FixedRegions.EnumerateCandidatePaths().Last() == "\\maps\\江南区\\泉州\\v_102\\105_Region_S.dat", "100-last-path");
Check(west.SourceStem == "江南区\\泉州府西" && west.DeclaredNpcSorts == 5, "105-config");
Check(west.CatalogDecodedDynamicSorts == 5 && west.CatalogDynamicCandidateAnchors == 138, "105-dynamic");
Check(west.FixedRegions.CatalogDecodedFixedRecordLowerBound == 10, "105-fixed");
Check(west.FixedRegions.Rect?.CandidatePathCount == 255, "105-region-count");
Check(city.MobileMapId is null && west.MobileMapId is null && city.ClientResourceMapId is null && west.ClientResourceMapId is null, "no-mobile-inference-even-priority-maps");
var annotated = plan.Find(885) ?? throw new Exception("missing885");
Check(annotated.WorldsetSelection.SelectedCandidate && annotated.WorldsetSelection.DecimalPrefixValue == 1, "885-prefix-selected");
Check(annotated.WorldsetSelection.TrimmedValue == "1;;;杀     懿", "885-annotation-retained");
Check(annotated.WorldsetSelection.SourceLine == 174 && annotated.WorldsetSelection.RawLine!.Contains("World_885=1;;;", StringComparison.Ordinal), "885-source-line");
var repeated1 = plan.Find(331) ?? throw new Exception("missing331");
var repeated2 = plan.Find(8024) ?? throw new Exception("missing8024");
Check(repeated1.SourceStemIdentitySha256 == repeated2.SourceStemIdentitySha256 && repeated1.IdentitySha256 != repeated2.IdentitySha256, "shared-stem-separate-map-identities");
Check(repeated1.FixedRegions.CatalogUnresolvedObservations == 206 && repeated2.FixedRegions.CatalogUnresolvedObservations == 206, "reused-coverage-observations-retained");
var malformed = plan.Find(5079) ?? throw new Exception("missing5079");
Check(malformed.DynamicDat.ObservedByteCount == 2 && malformed.CatalogDecodedDynamicSorts == 0, "malformed-dat-located-not-parsed");
Check(malformed.CatalogDiagnostics.Any(x => x.StartsWith("dynamic parse:", StringComparison.Ordinal)), "malformed-diagnostic-retained");
Check(malformed.FixedRegions.CatalogUnresolvedObservations == 398, "malformed-map-unknown-regions");
Check(plan.Find(-1) is null && plan.Find(int.MaxValue) is null, "no-fallback-map");
foreach (var map in plan.Maps)
{
    Check(map.MobileMapId is null && map.ClientResourceMapId is null, "no-client-map-guess-" + map.SourceGsMapId);
    Check(map.ClientResources == SourceMapKnowledge.Unknown && map.CoordinateProjection == SourceMapKnowledge.Unknown, "unknown-client-projection-" + map.SourceGsMapId);
    Check(!map.RuntimeActivation && !map.WorldsetSelection.LiveMapLoaded && !map.OriginalRegionPayloadsParsedByThisCompile, "no-runtime-claim-" + map.SourceGsMapId);
    Check(map.FixedRegions.IndividualRegionBytePins == SourceMapKnowledge.Unknown && map.FixedRegions.FullEffectiveCoverageVerified == SourceMapKnowledge.Unknown, "no-region-certification-" + map.SourceGsMapId);
    Check(!map.Wor.OriginalPayloadVerifiedByThisCompile && !map.Ini.OriginalPayloadVerifiedByThisCompile && !map.DynamicDat.OriginalPayloadVerifiedByThisCompile, "derived-not-original-payload-" + map.SourceGsMapId);
    Check(map.SourceGsMapId >= 0 && map.IdentitySha256.Length == 64 && map.SourceStemIdentitySha256.Length == 64, "identity-domain-" + map.SourceGsMapId);
    Check(map.MapListSourceLine > 0 && map.MapListRawLine.StartsWith(map.SourceGsMapId + "=", StringComparison.Ordinal), "source-map-line-" + map.SourceGsMapId);
}
foreach (var group in plan.StemGroups)
    Check(group.SourceGsMapIds.All(id => plan.Find(id)?.SourceStem == group.SourceStem), "stem-membership");
foreach (var type in new[] { typeof(SourceMapDefinitionPlan), typeof(SourceMapDefinition), typeof(SourceMapFileBinding),
    typeof(SourceMapFixedRegionBinding), typeof(SourceMapRegionRect), typeof(SourceMapStemGroup), typeof(SourceMapWorldsetSelection), typeof(SourceMapInputWitness) })
{
    Check(type.IsSealed, "sealed-output:" + type.Name);
    Check(type.GetConstructors().Length == 0, "no-public-output-constructor:" + type.Name);
    Check(type.GetProperties().All(p => p.SetMethod is null), "no-output-setter:" + type.Name);
}
Reject(() => ((IList)plan.Maps).Clear(), "maps-read-only", typeof(NotSupportedException));
Reject(() => ((IList)plan.StemGroups).Clear(), "groups-read-only", typeof(NotSupportedException));
Reject(() => ((IList)plan.StemGroups[0].SourceGsMapIds).Clear(), "group-ids-read-only", typeof(NotSupportedException));
Reject(() => ((IList)plan.InputWitnesses).Clear(), "witnesses-read-only", typeof(NotSupportedException));
Reject(() => ((IList)malformed.CatalogDiagnostics).Clear(), "diagnostics-read-only", typeof(NotSupportedException));
Reject(() => ((IList)SourceMapDefinitionCompiler.RequiredInputs).Clear(), "required-pins-read-only", typeof(NotSupportedException));
string identity = plan.IdentitySha256; var second = Compile();
Check(second.IdentitySha256 == identity && second.Maps.Select(x => x.IdentitySha256).SequenceEqual(plan.Maps.Select(x => x.IdentitySha256)), "deterministic-compilation");
for (int index = 0; index < 4; index++)
{
    foreach (int offset in new[] { 0, original[index].Length / 2, original[index].Length - 1 })
    {
        byte[][] altered = original.Select(x => x.ToArray()).ToArray(); altered[index][offset] ^= 1;
        Reject(() => SourceMapDefinitionCompiler.Compile(Inputs(altered)), "tamper-input-" + index + "-at-" + offset);
    }
    byte[][] truncated = original.Select(x => x.ToArray()).ToArray(); truncated[index] = truncated[index][..^1];
    Reject(() => SourceMapDefinitionCompiler.Compile(Inputs(truncated)), "truncated-input-" + index);
    byte[][] absent = original.Select(x => x.ToArray()).ToArray(); absent[index] = [];
    Reject(() => SourceMapDefinitionCompiler.Compile(Inputs(absent)), "missing-input-" + index);
    byte[][] extended = original.Select(x => x.ToArray()).ToArray(); extended[index] = extended[index].Concat(new byte[] { 0 }).ToArray();
    Reject(() => SourceMapDefinitionCompiler.Compile(Inputs(extended)), "extended-input-" + index);
}
byte[][] mutable = original.Select(x => x.ToArray()).ToArray();
var retained = SourceMapDefinitionCompiler.Compile(Inputs(mutable));
foreach (var bytes in mutable) Array.Fill(bytes, (byte)0);
Check(retained.IdentitySha256 == identity && retained.Find(885)!.WorldsetSelection.SelectedCandidate && retained.Find(100)!.FixedRegions.CatalogDecodedFixedRecordLowerBound == 38, "no-caller-mutation-alias");
Check(SourceMapDefinitionCompiler.DecimalPrefix("1;;;annotation") == 1, "prefix-annotation");
Check(SourceMapDefinitionCompiler.DecimalPrefix(" \t+1 x") == 1, "prefix-whitespace-sign");
Check(SourceMapDefinitionCompiler.DecimalPrefix("-2147483648x") == int.MinValue, "prefix-int-min");
Check(SourceMapDefinitionCompiler.DecimalPrefix("2147483647;") == int.MaxValue, "prefix-int-max");
Check(SourceMapDefinitionCompiler.DecimalPrefix("１") is null && SourceMapDefinitionCompiler.DecimalPrefix("") is null && SourceMapDefinitionCompiler.DecimalPrefix(";1") is null, "prefix-not-fabricated");
Reject(() => SourceMapDefinitionCompiler.DecimalPrefix("2147483648"), "positive-prefix-overflow");
Reject(() => SourceMapDefinitionCompiler.DecimalPrefix("-2147483649"), "negative-prefix-overflow");
foreach (string stem in new[] { "", "\\root", "../escape", "a\\..\\b", "a\\.\\b", "a\\\\b", "a:b", "a\0b", "a\\ b" })
    Reject(() => SourceMapDefinitionCompiler.ValidateStem(stem), "unsafe-stem:" + stem);
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var strictGbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
byte[] mixedComments = [(byte)';', 0x81, (byte)'\n', .. Encoding.ASCII.GetBytes("[List]\n100=a")];
var mixedParsed = SourceMapDefinitionCompiler.ParseOriginalIni(mixedComments, strictGbk);
Check(mixedParsed[("List", "100")].Line == 3 && mixedParsed[("List", "100")].Value == "a", "mixed-comment-preserves-lines");
byte[] invalidActive = [.. Encoding.ASCII.GetBytes("[List]\n100="), 0x81];
Reject(() => SourceMapDefinitionCompiler.ParseOriginalIni(invalidActive, strictGbk), "invalid-active-line-no-replacement", typeof(DecoderFallbackException));
Reject(() => SourceMapDefinitionCompiler.ParseIni("[List]\n100=a\n100=b"), "duplicate-ini-key");
Reject(() => SourceMapDefinitionCompiler.ParseIni("100=a"), "missing-section");
Reject(() => SourceMapDefinitionCompiler.ParseIni("[List\n100=a"), "malformed-section");
using (var duplicate = JsonDocument.Parse("{\"a\":{\"x\":1,\"x\":2}}"))
    Reject(() => SourceMapDefinitionCompiler.RequireUniqueJsonProperties(duplicate.RootElement), "nested-duplicate-json");
// Added after environment recovery. This is an explicit regression check against the prior actual
// plan identity, NOT a reuse of the lost historical pass result for these rebuilt sources.
Check(identity == "f2495470ad8562181f91a73e151835ddf6d5c55a4e37509405dc586b4d5768e0", "recovered-plan-matches-prior-data-identity");
Directory.CreateDirectory(Path.GetDirectoryName(output)!);
var result = new {
    status = "PASS_REBUILT_INDEPENDENT_MAP_DEFINITION_DATA_PLAN_NOT_RUNTIME", checks, requiredRejections = rejections,
    mapIds = plan.Maps.Count, sourceStems = plan.StemGroups.Count, selectedCandidates = plan.ServerSelectedCandidateCount,
    derivedCatalogOriginalRegionPayloadsVerified = false, runtimeActivated = false, clientMappingsAssigned = false,
    originalGsExecuted = false, regionPayloadsDecoded = false, planIdentitySha256 = identity,
    inputWitnesses = plan.InputWitnesses.Select(w => new { w.LogicalName, kind = w.Kind.ToString(), w.ByteCount, w.Sha256, w.OriginalGitBlob }),
    boundary = "Three original source files verified; derived file bindings and region counts stay observations, never all-region certification or runtime admission."
};
File.WriteAllText(output, JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }) + "\n", new UTF8Encoding(false));
Console.WriteLine(JsonSerializer.Serialize(new { result.status, checks, requiredRejections = rejections, mapIds = 693, stems = 255, selected = 318, identity }));
