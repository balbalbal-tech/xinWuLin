using System.Globalization;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.StarterStory;

if (args.Length != 2) throw new ArgumentException("Expected StarterStory/Resources and output JSON paths");
var encoding = CodePagesEncodingProvider.Instance.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback)!;
int checks = 0;
void Check(bool value, string label) { checks++; if (!value) throw new Exception("FAIL " + label); }
void Reject(Action action, string label)
{ try { action(); } catch (InvalidDataException) { checks++; return; } throw new Exception("FAIL not rejected: " + label); }
IReadOnlyList<GsTaskSourceRow> Rows(string table, byte[] bytes, string origin)
{
    int key = table == "main" ? 1 : 0;
    return Array.AsReadOnly(encoding.GetString(bytes).Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n')
        .Select((line, i) => (cells: line.Split('\t'), line: i + 1))
        .Where(x => x.cells.Length > key && x.cells[key].Length > 0 && x.cells[key].All(char.IsAsciiDigit) && int.TryParse(x.cells[key], NumberStyles.None, CultureInfo.InvariantCulture, out _))
        .Select(x => new GsTaskSourceRow(table, x.line, int.Parse(x.cells[key], CultureInfo.InvariantCulture), Array.AsReadOnly(x.cells), origin)).ToArray());
}
var tables = new Dictionary<string, IReadOnlyList<GsTaskSourceRow>>(); var bytes = new Dictionary<string, byte[]>();
foreach (string table in new[] { "main", "condition", "prize", "dialog" })
{
    bytes[table] = File.ReadAllBytes(Path.Combine(args[0], "original", "settings", "gtask", "gtask_" + table + ".txt"));
    tables[table] = Rows(table, bytes[table], "original-gs-pinned");
}
var configured = SourceTaskConfiguration.LoadFile(Path.Combine(args[0], "source-task-configuration.v1.json.gz"), tables);
var evidence = GsTaskFinishSourceEvidence.Pinned(bytes["main"], bytes["condition"]);
var reference = new GsTaskReferenceIndex(configured);
var prizes = GsTaskItemPrizeDeclarationIndex.Pinned(bytes["prize"], configured["prize"]);
var canonical = SourceItemConfiguration.Current; var native = SourceNativeItemTemplateKeyConfiguration.Current;
var plans = configured["main"].Select(row => GsTaskFinishConsumptionPlan.Compile(row, reference, evidence)).ToArray();
var queries = plans.Select(plan => GsTaskFinishItemSourceLinks.Read(plan, prizes)).ToArray();
var links = queries.SelectMany(q => q.Items).ToArray();
Check(plans.Length == 1272 && plans.Count(p => p.Supported) == 1268, "existing plan support boundary unchanged");
Check(queries.Count(q => q.Items.Count > 0) == 634 && links.Length == 746 && links.Select(x => x.SourceOccurrence.SourceId).Distinct().Count() == 654, "finish occurrence domain");
Check(links.Select(x => x.RawTuple).Distinct().Count() == 563, "finish exact raw tuples");
Check(prizes.Declarations.Count == 386 && prizes.UnsupportedDeclarations.Count == 9 && prizes.Declarations.Count(x => x.RawTuple.HasValue) == 377, "all prize Item rows including unsupported retained");
Check(prizes.UnsupportedDeclarations.Select(x => x.SourceRow.SourceId).SequenceEqual(new[] { 4011, 5160, 5161, 5162, 5163, 5164, 5165, 5346, 5347 }), "nine unsupported prize source IDs");
foreach (var query in queries)
{
    Check(ReferenceEquals(query.SourcePlan, plans.Single(p => p.MainRow!.PhysicalLine == query.SourcePlan.MainRow!.PhysicalLine)), "plan object and unsupported diagnostics retained");
    Check(query.Items.Select(x => x.SourceOccurrence.Identity).SequenceEqual(query.SourcePlan.Occurrences.Where(x => x.Kind == GsTaskFinishLeafKind.ItemDeleteRequest).Select(x => x.Identity)), "occurrence order and identities retained");
    Check(!query.RuntimeEnabled && !query.TransactionAuthority && ReferenceEquals(query.PrizeDeclarations, prizes), "query has no authority and retains full prize index");
    foreach (var link in query.Items)
    {
        var raw = link.RawTuple; var occurrence = link.SourceOccurrence; var request = occurrence.ItemDeleteRequest!;
        Check(raw == new SourceItemKey(request.Genre, request.Detail, request.Particular), "raw request tuple not normalized");
        Check(ReferenceEquals(link.ExactCanonicalCandidates, canonical.FindAll(raw)), "canonical original ordered candidate list");
        Check(ReferenceEquals(link.ExactParsedInitializerDeclarations, native.FindParsedDeclarations(new(raw.Genre, raw.Detail, raw.Particular))), "parsed native original ordered list");
        Check(link.ExactRawToStoredComparisonKey is { } key && key.AsTuple == new SourceDropItemTuple(raw.Genre, raw.Detail, raw.Particular) &&
            ReferenceEquals(link.ExactRawToStoredInitializerDeclarations, native.FindStoredDeclarations(key)), "stored equality is exact representable raw identity, original ordered list");
        Check(ReferenceEquals(link.MatchingPrizeSourceDeclarations, prizes.FindRawTupleDeclarations(raw)), "prize original physical ordered declarations");
        Check(!link.RuntimeEnabled && !link.TransactionAuthority && link.ActualAvailability == SourceNativeItemUnprovenOutcome.Unknown, "no availability/transaction claim");
        Check(link.ExactParsedInitializerDeclarations.All(x => !x.RuntimeEnabled && x.LoadSuccess == SourceNativeItemUnprovenOutcome.Unknown && x.NativeDuplicateOutcome == SourceNativeItemUnprovenOutcome.Unknown), "native declarations never native success/winners");
        Check(link.MatchingPrizeSourceDeclarations.All(x => !x.RuntimeEnabled && !x.TransactionAuthority && x.RawTuple == raw && x.SourceRow.SourceSha256 == GsTaskItemPrizeDeclarationIndex.SourceSha256), "matching source tuple only not quantity/award/availability");
    }
}
foreach (int task in new[] { 924, 949 })
{
    var query = queries.Single(q => q.SourcePlan.MainRow!.SourceId == task);
    Check(!query.SourcePlan.Supported && query.SourcePlan.Diagnostics.Any(x => x.Contains("missing-source-row", StringComparison.Ordinal)) && query.Items.Count == 2, "matched leaves do not upgrade blocked plan " + task);
}
Dictionary<string, int> Counts(IEnumerable<int> counts) => counts.GroupBy(x => x == 0 ? "NoMatch" : x == 1 ? "OneSourceCandidate" : "MultipleSourceCandidates").ToDictionary(g => g.Key, g => g.Count());
var canonicalCounts = Counts(links.Select(x => x.ExactCanonicalCandidates.Count));
var nativeCounts = Counts(links.Select(x => x.ExactParsedInitializerDeclarations.Count));
var storedCounts = Counts(links.Select(x => x.ExactRawToStoredInitializerDeclarations.Count));
var prizeCounts = Counts(links.Select(x => x.MatchingPrizeSourceDeclarations.Count));
Check(canonicalCounts["OneSourceCandidate"] == 254 && canonicalCounts["MultipleSourceCandidates"] == 479 && canonicalCounts["NoMatch"] == 13, "finish canonical cardinalities");
Check(nativeCounts["OneSourceCandidate"] == 733 && nativeCounts["NoMatch"] == 13 && nativeCounts.Count == 2, "finish native parsed declaration cardinalities");
Check(storedCounts.OrderBy(x => x.Key).SequenceEqual(nativeCounts.OrderBy(x => x.Key)), "source corpus raw-to-stored equality cardinalities");
Check(prizeCounts["OneSourceCandidate"] == 204 && prizeCounts["MultipleSourceCandidates"] == 26 && prizeCounts["NoMatch"] == 516, "finish prize declaration cardinalities");
Check(links.Where(x => x.MatchingPrizeSourceDeclarations.Count > 0).Select(x => x.SourceOccurrence.SourceId).Distinct().Count() == 164, "matching prize referenced ID domain");
var conditionTuples = configured["condition"].Where(r => r.Cells[1] == "Item").Select(r => new SourceItemKey(int.Parse(r.Cells[2]), int.Parse(r.Cells[3]), int.Parse(r.Cells[4]))).ToArray();
var allCanonical = Counts(conditionTuples.Select(k => canonical.FindAll(k).Count));
var allNative = Counts(conditionTuples.Select(k => native.FindParsedDeclarations(new(k.Genre, k.Detail, k.Particular)).Count));
var allPrizes = Counts(conditionTuples.Select(k => prizes.FindRawTupleDeclarations(k).Count));
Check(conditionTuples.Length == 893 && conditionTuples.Distinct().Count() == 759 && allCanonical["OneSourceCandidate"] == 272 && allCanonical["MultipleSourceCandidates"] == 614 && allCanonical["NoMatch"] == 7, "all condition domain kept separate");
Check(allNative["OneSourceCandidate"] == 886 && allNative["NoMatch"] == 7 && allPrizes["OneSourceCandidate"] == 252 && allPrizes["MultipleSourceCandidates"] == 24 && allPrizes["NoMatch"] == 617, "all condition native/prize audit only");
// Strict prize provenance, complete coverage and physical order.
byte[] corrupt = bytes["prize"].ToArray(); corrupt[0] ^= 1;
Reject(() => GsTaskItemPrizeDeclarationIndex.Pinned(corrupt, configured["prize"]), "changed pinned source bytes");
Reject(() => GsTaskItemPrizeDeclarationIndex.Pinned(bytes["prize"], configured["prize"].Skip(1).ToArray()), "filtered prize rows");
Reject(() => GsTaskItemPrizeDeclarationIndex.Pinned(bytes["prize"], configured["prize"].Reverse().ToArray()), "reordered prize rows");
var changedRows = configured["prize"].ToArray(); changedRows[0] = changedRows[0] with { Origin = "synthetic-source-fixture" };
Reject(() => GsTaskItemPrizeDeclarationIndex.Pinned(bytes["prize"], changedRows), "wrong prize origin");
Reject(() => GsTaskItemPrizeDeclarationIndex.Fixture(new byte[GsTaskItemPrizeDeclarationIndex.MaximumSourceBytes + 1], []), "prize byte budget");
GsTaskFinishConsumptionPlan PlanFixture(string expression, int genre, int detail, int particular)
{
    string[] main = ["fixture", "1", "0", "n", "n", "", expression, "", "", "", "", "-1", "-1", ""];
    string[] item = ["1", "Item", genre.ToString(CultureInfo.InvariantCulture), detail.ToString(CultureInfo.InvariantCulture), particular.ToString(CultureInfo.InvariantCulture), "3", "", "", "", ""];
    byte[] m = encoding.GetBytes(string.Join('\t', main) + "\r\n"), c = encoding.GetBytes(string.Join('\t', item) + "\r\n");
    var t = new Dictionary<string, IReadOnlyList<GsTaskSourceRow>> { ["main"] = Rows("main", m, "synthetic-source-fixture"), ["condition"] = Rows("condition", c, "synthetic-source-fixture"), ["prize"] = [], ["dialog"] = [] };
    return GsTaskFinishConsumptionPlan.Compile(t["main"][0], new GsTaskReferenceIndex(t), GsTaskFinishSourceEvidence.Fixture(m, c));
}
string PrizeRow(int id, string raw) => string.Join('\t', new[] { id.ToString(CultureInfo.InvariantCulture), "Item", raw, "fixture", "", "", "", "", "", "" });
byte[] fixtureBytes = encoding.GetBytes(string.Join("\r\n", new[] { PrizeRow(1, "2,95,638,1,not_evaluated_tail"), PrizeRow(2, "2,95,638,99"), PrizeRow(3, ""), PrizeRow(4, "2,95,638,0"), PrizeRow(5, "2,95,638,-1"), PrizeRow(6, "2,95,638,2147483648"), PrizeRow(7, "2,95,638+1,1") }) + "\r\n");
var fixtureRows = Rows("prize", fixtureBytes, "synthetic-source-fixture");
var fixturePrizes = GsTaskItemPrizeDeclarationIndex.Fixture(fixtureBytes, fixtureRows);
var duplicatePlan = PlanFixture("1&1", 2, 95, 638);
var duplicates = GsTaskFinishItemSourceLinks.Read(duplicatePlan, fixturePrizes);
Check(duplicates.Items.Count == 2 && duplicates.Items[0].SourceOccurrence.Identity != duplicates.Items[1].SourceOccurrence.Identity && duplicates.Items.All(x => x.MatchingPrizeSourceDeclarations.Count == 2), "repeated Item occurrences and multiple prize declarations not merged");
Check(fixturePrizes.Declarations.Count == 7 && fixturePrizes.UnsupportedDeclarations.Count == 5 && fixturePrizes.Declarations[0].RawTail.SequenceEqual(new[] { "not_evaluated_tail" }), "unsupported arguments and uninterpreted tail preserved");
Check(duplicates.Items[0].SourceOccurrence.ItemDeleteRequest!.Quantity == 3 && duplicates.Items[0].MatchingPrizeSourceDeclarations.Select(x => x.DeclaredQuantity).SequenceEqual(new int?[] { 1, 99 }), "quantity mismatch does not imply sufficient inventory or hide tuple declarations");
var wide = GsTaskFinishItemSourceLinks.Read(PlanFixture("1", 258, 95, 638), fixturePrizes).Items.Single();
Check(wide.RawTuple.Genre == 258 && wide.ExactRawToStoredComparisonKey is null && wide.ExactRawToStoredInitializerDeclarations.Count == 0, "no byte wrap for task raw tuple");
var noForce = GsTaskFinishItemSourceLinks.Read(PlanFixture("1", 2, 14, 1234), fixturePrizes).Items.Single();
Check(noForce.RawTuple.Particular == 1234 && noForce.ExactRawToStoredComparisonKey!.Value.Particular == 1234, "DROP forced-particular projection not applied to task");
var blockedFixture = GsTaskFinishItemSourceLinks.Read(PlanFixture("1&99", 2, 95, 638), fixturePrizes);
Check(!blockedFixture.SourcePlan.Supported && blockedFixture.Items.Count == 1 && blockedFixture.Items[0].MatchingPrizeSourceDeclarations.Count == 2, "source matches do not repair missing other branch");
string savedArguments = fixturePrizes.Declarations[0].RawArguments; fixtureBytes[0] ^= 1;
Check(fixturePrizes.Declarations[0].RawArguments == savedArguments && fixturePrizes.DocumentSha256 != GsTaskFinishSourceEvidence.Hash(fixtureBytes), "prize byte snapshot remains immutable");

object Canonical(ConfiguredSourceItemDescriptor c) => new { c.Key, c.SourcePath, c.PhysicalLine, c.SourceSha256, c.GitBlob, c.RawRowSha256 };
object Native(SourceNativeItemTemplateKeyRow n) => new { n.Source.SourcePath, n.Source.SourceSha256, n.Source.GitBlobSha1, n.Source.InitializerOrder, n.PhysicalLine, n.RawRowSha256,
    n.ParsedInt32Tuple, n.InitializerStoredKey, n.CanonicalSourceKey, existingDropSpecificProjection = n.DownstreamLookupProjection,
    loadSuccess = n.LoadSuccess.ToString(), rowEligibility = n.RowEligibility.ToString(), nativeDuplicateOutcome = n.NativeDuplicateOutcome.ToString(), n.RuntimeEnabled };
object Prize(GsTaskItemPrizeDeclaration p) => new { p.SourceRow, p.RawArguments, p.RawArgumentTokens, p.RawTail, status = p.Status.ToString(), p.RawTuple, p.DeclaredQuantity, p.Reason, p.Availability, p.RuntimeEnabled, p.TransactionAuthority };
var summary = new { status = "PASS-source-links-only-disabled", checks, sourceMainRows = plans.Length, finishItemMainRows = queries.Count(q => q.Items.Count > 0), finishItemOccurrences = links.Length,
    finishUniqueConditionIds = links.Select(x => x.SourceOccurrence.SourceId).Distinct().Count(), finishDistinctRawTuples = links.Select(x => x.RawTuple).Distinct().Count(),
    finishCanonicalCardinality = canonicalCounts, finishNativeParsedCardinality = nativeCounts, finishNativeRawToStoredDiagnosticEquality = storedCounts, finishPrizeCardinality = prizeCounts,
    allItemConditionRows = conditionTuples.Length, allConditionCanonicalCardinality = allCanonical, allConditionNativeParsedCardinality = allNative, allConditionPrizeCardinality = allPrizes,
    prizeItemRows = prizes.Declarations.Count, supportedPrizeTuplePrefixes = prizes.Declarations.Count - prizes.UnsupportedDeclarations.Count, unsupportedPrizeRows = prizes.UnsupportedDeclarations.Count,
    blockedMainIds = plans.Where(p => !p.Supported).Select(p => p.MainRow!.SourceId), runtimeEnabled = false, transactionAuthority = false, inventoryRead = false, gameplayExecuted = false, originalExecuted = false, shippingBindingsChanged = false };
var rows = queries.Select(q => new { q.SourcePlan.MainRow, q.SourcePlan.RawExpression, planSupported = q.SourcePlan.Supported, q.SourcePlan.Diagnostics,
    q.ItemCorpus, q.RuntimeEnabled, q.TransactionAuthority, q.MissingCanonicalMeaning, q.MissingNativeMeaning, q.MissingPrizeMeaning,
    items = q.Items.Select(i => new { i.SourceOccurrence, i.RawTuple, canonicalCardinality = i.CanonicalCardinality.ToString(), canonicalCandidates = i.ExactCanonicalCandidates.Select(Canonical),
        nativeParsedCardinality = i.NativeParsedCardinality.ToString(), nativeParsedDeclarations = i.ExactParsedInitializerDeclarations.Select(Native),
        i.ExactRawToStoredComparisonKey, i.StoredEqualityMeaning, nativeStoredEqualityCardinality = i.NativeStoredEqualityCardinality.ToString(), nativeStoredEqualityDeclarations = i.ExactRawToStoredInitializerDeclarations.Select(Native),
        prizeCardinality = i.PrizeDeclarationCardinality.ToString(), matchingPrizeDeclarations = i.MatchingPrizeSourceDeclarations.Select(p => new { p.SourceRow.SourceId, p.SourceRow.PhysicalLine, p.SourceRow.RawRowSha256 }),
        actualAvailability = i.ActualAvailability.ToString(), i.RuntimeEnabled, i.TransactionAuthority }) });
File.WriteAllText(args[1], JsonSerializer.Serialize(new { summary, prizeDeclarations = prizes.Declarations.Select(Prize), plans = rows }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
Console.WriteLine(JsonSerializer.Serialize(summary));
