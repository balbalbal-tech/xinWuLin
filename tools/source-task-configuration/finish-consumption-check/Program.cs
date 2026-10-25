using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Jianxia2.BusinessHost.StarterStory;

// Pure/configuration checks only. Never instantiate a service, store, Lua VM,
// original binary, world, player, inventory adapter, or gameplay flow.
if (args.Length != 2) throw new ArgumentException("Expected StarterStory/Resources and output JSON paths");
var encoding = CodePagesEncodingProvider.Instance.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback)!;
int checks = 0;
void Check(bool value, string label) { checks++; if (!value) throw new Exception("FAIL " + label); }
void Reject(Action action, string label)
{ try { action(); } catch (InvalidDataException) { checks++; return; } throw new Exception("FAIL not rejected: " + label); }
string Sha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
IReadOnlyList<GsTaskSourceRow> Rows(string table, byte[] bytes, string origin)
{
    int key = table == "main" ? 1 : 0;
    return Array.AsReadOnly(encoding.GetString(bytes).Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n')
        .Select((line, i) => (cells: line.Split('\t'), line: i + 1))
        .Where(x => x.cells.Length > key && x.cells[key].Length > 0 && x.cells[key].All(char.IsAsciiDigit) &&
            int.TryParse(x.cells[key], NumberStyles.None, CultureInfo.InvariantCulture, out _))
        .Select(x => new GsTaskSourceRow(table, x.line, int.Parse(x.cells[key], CultureInfo.InvariantCulture), Array.AsReadOnly(x.cells), origin)).ToArray());
}
string[] Condition(int id, string kind, params string[] arguments) =>
    new[] { id.ToString(CultureInfo.InvariantCulture), kind }.Concat(arguments).Concat(Enumerable.Repeat("", Math.Max(0, 8 - arguments.Length))).ToArray();
(GsTaskFinishConsumptionPlan Plan, GsTaskSourceRow Main, GsTaskReferenceIndex Index, GsTaskFinishSourceEvidence Evidence) Fixture(
    string? expression, string[][] conditions, bool duplicateMain = false)
{
    string[] mainCells = expression is null ? ["fixture", "999", "0", "npc", "npc", ""] :
        ["fixture", "999", "0", "npc", "npc", "", expression, "", "", "", "", "-1", "-1", ""];
    byte[] mainBytes = encoding.GetBytes(string.Join('\t', mainCells) + "\r\n" + (duplicateMain ? string.Join('\t', mainCells) + "\r\n" : ""));
    byte[] conditionBytes = encoding.GetBytes(conditions.Length == 0 ? "ID\tType\r\n" : string.Join("\r\n", conditions.Select(x => string.Join('\t', x))) + "\r\n");
    var tables = new Dictionary<string, IReadOnlyList<GsTaskSourceRow>> {
        ["main"] = Rows("main", mainBytes, "synthetic-source-fixture"),
        ["condition"] = Rows("condition", conditionBytes, "synthetic-source-fixture"), ["prize"] = [], ["dialog"] = [] };
    var index = new GsTaskReferenceIndex(tables); var evidence = GsTaskFinishSourceEvidence.Fixture(mainBytes, conditionBytes);
    var main = tables["main"][0]; return (GsTaskFinishConsumptionPlan.Compile(main, index, evidence), main, index, evidence);
}
GsTaskFinishAssumptionTrace Trace(GsTaskFinishConsumptionPlan plan, params (int Ordinal, bool Result)[] values) =>
    plan.TraceAssumptions(values.ToDictionary(x => plan.Occurrences[x.Ordinal].Identity, x => x.Result));
var item1 = Condition(1, "Item", "2", "95", "638", "1");
var item2 = Condition(2, "Item", "2", "95", "639", "2");
var item3 = Condition(3, "Item", "0", "0", "10012", "3");
var constant = Condition(4, "Lv", "999999");
var exp = Condition(5, "Exp", "100");
var all = new[] { item1, item2, item3, constant, exp };
var empty = Fixture("", []).Plan;
Check(empty.Supported && Trace(empty).Result == true && empty.Occurrences.Count == 0, "explicit empty true");
Check(!empty.RuntimeEnabled && !empty.TransactionAuthority && !Trace(empty).RuntimeEnabled && !Trace(empty).TransactionAuthority, "authority hard off");
Check(!Fixture(null, []).Plan.Supported, "missing cell is not empty true");
// Synthetic ONLY: current pinned finish Item expressions have no OR.
var left = Fixture("1|2&3", all).Plan;
Check(left.Root is GsTaskFinishBinary { IsAnd: true, Left: GsTaskFinishBinary { IsAnd: false } }, "Lua4 left fold AST");
var leftTrace = Trace(left, (0, true), (1, false), (2, false));
Check(leftTrace.Result == false && leftTrace.Visits.Select(x => x.Occurrence.Ordinal).SequenceEqual(new[] { 0, 2 }), "Lua4 (A|B)&C short circuit");
var grouped = Fixture("1|(2&3)", all).Plan;
Check(Trace(grouped, (0, true)).Result == true && Trace(grouped, (0, true)).Visits.Count == 1, "explicit grouping preserved");
var groupedLeft = Fixture("(1|2)&3", all).Plan;
Check(Trace(groupedLeft, (0, true), (2, false)).Result == false, "explicit left grouping");
var skipItem = Fixture("4|1", all).Plan; var skipped = Trace(skipItem);
Check(skipped.Result == true && skipped.Visits.Count == 1 && skipped.Visits[0].Occurrence.Kind == GsTaskFinishLeafKind.SourceConstantTrue, "constant true skips right Item without assumption");
var partial = Fixture("1&2&3", all).Plan; var partialTrace = Trace(partial, (0, true), (1, false), (2, true));
Check(partialTrace.Result == false && partialTrace.Visits.Count == 2 && partialTrace.Visits[0].AssumedResult == true && partialTrace.Visits[1].AssumedResult == false,
    "first assumed request success retained after later failure, no rollback claim");
Check(partialTrace.Visits.All(x => x.Status == "assumed-request-result-not-executed"), "requests are not effects");
var duplicates = Fixture("1&1", all).Plan; var duplicateTrace = Trace(duplicates, (0, true), (1, false));
Check(duplicates.Supported && duplicates.Occurrences.Count == 2 && duplicates.Occurrences[0].Identity != duplicates.Occurrences[1].Identity &&
    duplicates.Occurrences[0].CandidateRows[0].RawRowSha256 == duplicates.Occurrences[1].CandidateRows[0].RawRowSha256, "duplicate Item occurrences retained, distinct identity");
Check(duplicateTrace.Result == false && duplicateTrace.Visits.Count == 2, "duplicate requests not merged");
Check(Trace(duplicates, (0, true)).Result is null && Trace(duplicates, (0, true)).Visits.Count == 2, "per-occurrence not per-source-ID assumptions");
var experience = Fixture("5", all).Plan;
Check(experience.Supported && experience.Occurrences[0].ExperienceDebitRequest?.Amount == 100 && Trace(experience).Result is null, "Exp planned but current balance/result unknown");
Check(Trace(experience, (0, true)).Result == true && Trace(experience, (0, false)).Result == false, "Exp explicit hypothetical assumptions only");
Check(Trace(partial).Result is null && Trace(partial).Visits.Count == 1, "unknown halts non-speculative trace");
foreach (var fixture in new[] { Fixture("4|99", all).Plan, Fixture("4|6", all.Concat(new[] { Condition(6, "Unknown") }).ToArray()).Plan,
    Fixture("4|1", all.Concat(new[] { item1 }).ToArray()).Plan, Fixture("4|1", new[] { constant, Condition(1, "Item", "bad", "95", "638", "1") }).Plan })
{
    Check(!fixture.Supported && fixture.Occurrences.Any(x => x.Kind == GsTaskFinishLeafKind.Unsupported), "all source branches validate before trace");
    Check(Trace(fixture).Result is null && Trace(fixture).Visits.Count == 0, "unsupported branch blocks entire trace");
}
foreach (string raw in new[] { "0", "01", "-1", "2147483648", "1 ", "1&&2", "1|", "()", "(1", "1)", "1;2", "1+2", "1a2", new string('1', 513), string.Join('&', Enumerable.Repeat("1", 33)), new string('(', 17) + "1" + new string(')', 17) })
    Check(!Fixture(raw, all).Plan.Supported, "unsupported syntax/budget: " + raw[..Math.Min(raw.Length, 20)]);
Check(!Fixture("1", all, true).Plan.Supported, "ambiguous main ID");
Check(!Fixture("4|1", all.Concat(Enumerable.Repeat(item1, 8)).ToArray()).Plan.Supported, "ambiguity candidate budget");
Reject(() => GsTaskFinishSourceEvidence.Fixture(new byte[GsTaskFinishSourceEvidence.MaximumSourceBytes + 1], encoding.GetBytes("ID")), "source bytes budget");
Reject(() => GsTaskFinishSourceEvidence.Fixture(encoding.GetBytes(new string('\n', GsTaskFinishSourceEvidence.MaximumPhysicalLines + 1)), encoding.GetBytes("ID")), "physical lines budget");

Check(!Fixture("1", new[] { Condition(1, "Item", "2", "95", "638", "0") }).Plan.Supported, "zero quantity fail closed");
Check(!Fixture("5", new[] { Condition(5, "Exp", "-1") }).Plan.Supported, "negative Exp fail closed");
Check(!Fixture("5", new[] { Condition(5, "Exp", "1.5") }).Plan.Supported, "fractional Exp unsupported");
Reject(() => left.TraceAssumptions(new Dictionary<string, bool> { [new string('a', 64)] = true }), "foreign assumption identity");
Reject(() => skipItem.TraceAssumptions(new Dictionary<string, bool> { [skipItem.Occurrences[0].Identity] = false }), "cannot override source constant");
var bound = Fixture("1", all);
var altered = bound.Main with { Cells = Array.AsReadOnly(bound.Main.Cells.Select((x, i) => i == 6 ? "2" : x).ToArray()) };
Check(!GsTaskFinishConsumptionPlan.Compile(altered, bound.Index, bound.Evidence).Supported, "main provenance change");
Check(!GsTaskFinishConsumptionPlan.Compile(bound.Main with { Line = 0 }, bound.Index, bound.Evidence).Supported, "missing physical line");
Check(!GsTaskFinishConsumptionPlan.Compile(bound.Main with { Cells = null! }, bound.Index, bound.Evidence).Supported, "null cells fail closed before extraction");
Check(!GsTaskFinishConsumptionPlan.Compile(bound.Main with { Origin = "original-gs-pinned" }, bound.Index, bound.Evidence).Supported, "fixture cannot claim original source");
Check(Fixture("1", all).Plan.Occurrences[0].Identity == bound.Plan.Occurrences[0].Identity, "deterministic occurrence identity");
Check(Fixture("1", new[] { Condition(1, "Item", "2", "95", "638", "2") }).Plan.Occurrences[0].Identity != bound.Plan.Occurrences[0].Identity, "condition source bytes bind occurrence");


// Snapshot isolation: a caller's mutable cells and byte buffers cannot rewrite an existing plan.
var mutableMainCells = bound.Main.Cells.ToArray();
var mutableMain = bound.Main with { Cells = mutableMainCells };
var mutableTables = new Dictionary<string, IReadOnlyList<GsTaskSourceRow>> {
    ["main"] = new[] { mutableMain }, ["condition"] = bound.Index.FindRows("condition", 1), ["prize"] = [], ["dialog"] = [] };
var snapshot = GsTaskFinishConsumptionPlan.Compile(mutableMain, new GsTaskReferenceIndex(mutableTables), bound.Evidence);
mutableMainCells[6] = "999999";
Check(snapshot.Supported && snapshot.RawExpression == "1" && snapshot.MainRow!.RawCells[6] == "1" && snapshot.Occurrences[0].SourceId == 1, "source cells snapshot isolated");
Check(!GsTaskFinishConsumptionPlan.Compile(mutableMain, new GsTaskReferenceIndex(mutableTables), bound.Evidence).Supported, "subsequent modified input fails provenance");

string original = Path.Combine(args[0], "original");
var sourceBytes = new Dictionary<string, byte[]>(); var sourceTables = new Dictionary<string, IReadOnlyList<GsTaskSourceRow>>();
foreach (string table in new[] { "main", "condition", "prize", "dialog" })
{
    byte[] bytes = File.ReadAllBytes(Path.Combine(original, "settings", "gtask", "gtask_" + table + ".txt"));
    sourceBytes[table] = bytes; sourceTables[table] = Rows(table, bytes, "original-gs-pinned");
}
var pinned = GsTaskFinishSourceEvidence.Pinned(sourceBytes["main"], sourceBytes["condition"]);
var configured = SourceTaskConfiguration.LoadFile(Path.Combine(args[0], "source-task-configuration.v1.json.gz"), sourceTables);
Check(configured.All(t => t.Value.Count == sourceTables[t.Key].Count && t.Value.Zip(sourceTables[t.Key]).All(x =>
    x.First.Line == x.Second.Line && x.First.Id == x.Second.Id && x.First.Cells.SequenceEqual(x.Second.Cells))), "lossless configured versus pinned source rows");
Reject(() => GsTaskFinishSourceEvidence.Pinned(encoding.GetBytes("fake"), sourceBytes["condition"]), "pinned source hash enforced");
byte[] changed = sourceBytes["condition"].ToArray(); changed[0] ^= 1;
Reject(() => GsTaskFinishSourceEvidence.Pinned(sourceBytes["main"], changed), "changed condition source rejected");
var index = new GsTaskReferenceIndex(configured);
var plans = configured["main"].Select(x => GsTaskFinishConsumptionPlan.Compile(x, index, pinned)).ToArray();
var itemRows = configured["condition"].Where(x => x.Cells[1] == "Item").ToArray();
var itemPlans = plans.Where(x => x.Occurrences.Any(o => o.Kind == GsTaskFinishLeafKind.ItemDeleteRequest)).ToArray();
var itemOccurrences = itemPlans.SelectMany(x => x.Occurrences).Where(x => x.Kind == GsTaskFinishLeafKind.ItemDeleteRequest).ToArray();
Check(configured["main"].Count == 1272 && configured["condition"].Count == 1870 && itemRows.Length == 893, "independent source row counts");
Check(itemPlans.Length == 634 && itemOccurrences.Length == 746 && itemOccurrences.Select(x => x.SourceId).Distinct().Count() == 654, "finish Item main/occurrence/ID counts");
Check(itemPlans.Count(x => x.Supported) == 632 && itemPlans.All(x => !x.RawExpression!.Contains('|')), "632 supported Item plans, two missing-reference blockers, no current OR");
Check(plans.All(x => !x.RuntimeEnabled && !x.TransactionAuthority), "all current plans hard disabled");
Check(plans.Where(x => !x.Supported).Select(x => x.MainRow!.SourceId).OrderBy(x => x).SequenceEqual(new[] { 924, 949, 1007, 1009 }), "two missing conditions and two unknown Plate types fail closed");
Check(configured["condition"].All(x => x.Cells[1] != "Exp"), "no current Exp conditions, fixture only");
var itemIds = itemRows.Select(x => x.Id).ToHashSet();
Check(configured["main"].All(x => Regex.Matches(x.Cells[5], "[0-9]+").All(m => !itemIds.Contains(int.Parse(m.Value, CultureInfo.InvariantCulture)))), "zero accept Item references, no opt-in expansion");
Check(itemOccurrences.Select(x => x.Identity).Distinct().Count() == 746 && itemOccurrences.All(x => x.CandidateRows.Count == 1 && x.CandidateRows[0].PhysicalLine > 0 && x.CandidateRows[0].SourceSha256 == GsTaskFinishSourceEvidence.ConditionSha256), "every source occurrence has independent bound provenance");
foreach (var plan in plans.Where(x => x.Supported))
{
    var trace = Trace(plan);
    Check(plan.Occurrences.Any(x => x.Kind == GsTaskFinishLeafKind.ItemDeleteRequest) ? trace.Result is null : trace.Result == true, "source trace unknown versus constants");
}
var scriptPins = new Dictionary<string, string> {
    ["gtask_head.lua"] = "5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026",
    ["gtask_data.lua"] = "5249a533167622ba59b208a504c6c912b99ed759a8c24e1d3c6c8f75b95680c9" };
foreach (var pin in scriptPins) Check(Sha(File.ReadAllBytes(Path.Combine(original, "script", "task", "global_task", pin.Key))) == pin.Value, "Lua bytes preserved " + pin.Key);
var summary = new { status = "PASS-configuration-only-disabled", checks, sourceMainRows = configured["main"].Count,
    sourceConditionRows = configured["condition"].Count, sourceItemRows = itemRows.Length, finishItemMainRows = itemPlans.Length,
    finishItemOccurrences = itemOccurrences.Length, finishItemUniqueIds = itemOccurrences.Select(x => x.SourceId).Distinct().Count(),
    supportedPlans = plans.Count(x => x.Supported), unsupportedPlans = plans.Where(x => !x.Supported).Select(x => new { taskId = x.MainRow!.SourceId, x.Diagnostics }),
    currentFinishItemOrExpressions = 0, acceptItemReferences = 0, currentExpConditions = 0, orFixturesAreSynthetic = true,
    runtimeEnabled = false, transactionAuthority = false, gameplayExecuted = false, originalExecuted = false, shippingBindingsChanged = false,
    sourceHashes = sourceBytes.ToDictionary(x => x.Key, x => Sha(x.Value)), scriptPins };
var inventory = plans.Select(p => new { p.RuntimeEnabled, p.TransactionAuthority, p.Supported, p.MainRow, p.RawExpression, p.Diagnostics,
    occurrences = p.Occurrences.Select(o => new { o.Ordinal, o.Identity, o.CharacterOffset, o.CharacterLength, o.RawToken, o.SourceId,
        kind = o.Kind.ToString(), o.Reason, o.CandidateRows, o.ItemDeleteRequest, o.ExperienceDebitRequest }) });
File.WriteAllText(args[1], JsonSerializer.Serialize(new { summary, plans = inventory }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
Console.WriteLine(JsonSerializer.Serialize(summary));
