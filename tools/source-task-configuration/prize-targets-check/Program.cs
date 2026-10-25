using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;

if (args.Length != 2) throw new ArgumentException("Expected StarterStory/Resources and output JSON paths");
var encoding = CodePagesEncodingProvider.Instance.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback)!;
int checks = 0;
void Check(bool value, string label) { checks++; if (!value) throw new Exception("FAIL " + label); }
void Reject(Action action, string label)
{ try { action(); } catch (InvalidDataException) { checks++; return; } throw new Exception("FAIL not rejected: " + label); }
byte[] Bytes(string path) => File.ReadAllBytes(Path.Combine(args[0], "original", path));
var main = Bytes("settings/gtask/gtask_main.txt"); var prize = Bytes("settings/gtask/gtask_prize.txt");
var head = Bytes("script/task/global_task/gtask_head.lua");
var source = GsTaskPrizeTargetSourceIndex.Pinned(main, prize, head);
var catalog = StarterStoryCatalog.Load(args[0]);
Check(source.Tasks.Count == 1272 && source.Declarations.Count == 25, "pinned corpus counts");
Check(source.Declarations.Count(x => x.Kind == "TaskNext") == 4 && source.Declarations.Count(x => x.Kind == "Rand") == 21, "source type counts");
Check(catalog.Definitions.Keys.Order().SequenceEqual(new[] { 261, 262, 263 }), "shipping admission unchanged");
Check(!catalog.SourceAdmission!.AcceptItemAvailabilityEnabled, "existing accept Item opt-in stays off");
Check(!source.RuntimeEnabled && !source.TransactionAuthority && !source.SyntheticFixture && source.HandlerDocumentSha256 == GsTaskPrizeTargetSourceIndex.HeadSha256, "pinned source-only authority");
var targetRefs = source.Tasks.SelectMany(t => t.Expressions.SelectMany(e => e.References.Where(r => r.TargetDeclarations.Count > 0)
    .Select(r => new { TaskId = t.MainRow.SourceId, t.MainRow.PhysicalLine, e.Phase, e.SourceColumn, e.RawExpression, Reference = r }))).ToArray();
Check(targetRefs.Length == 9 && targetRefs.All(r => r.SourceColumn == 7 && r.Phase == "acceptActions"), "nine accept-action lexical references, no finish references");
Check(targetRefs.Select(r => r.TaskId).SequenceEqual(new[] { 46, 47, 102, 258, 259, 260, 61, 68, 75 }), "physical source task reference order");
Check(source.FindPrize(133).Single().Targets.Count == 135, "135-target Rand not dropped by 32-reference policy");
Check(source.FindPrize(102).Single().Targets.Count == 1 && source.FindPrize(102).Single().Targets[0].TargetTaskId is null && !source.FindPrize(102).Single().ConfigurationSupported, "empty Rand remains unsupported");
Check(source.Declarations.Where(d => d.Kind == "TaskNext").All(d => !d.ConfigurationSupported && d.Targets.Count == 1 && d.Targets[0].CandidateMainRows.Count == 0), "four TaskNext missing in this catalog");
foreach (var task in source.Tasks)
{
    var row = catalog.SourceAdmission.SourceReferences.FindRows("main", task.MainRow.SourceId).Single(r => r.Line == task.MainRow.PhysicalLine);
    Check(row.Cells.SequenceEqual(task.MainRow.RawCells), "raw main cells unchanged");
    Check(!task.RuntimeEnabled && !task.TransactionAuthority, "task view not admitted");
    Check(task.Expressions.Select(e => e.SourceColumn).SequenceEqual(new[] { 7, 8 }), "only source-proven action and reward columns");
    foreach (var e in task.Expressions)
    {
        var reference = catalog.SourceAdmission.SourceReferences.Tasks.Single(t => t.MainRow.Line == row.Line).Expressions.Single(x => x.SourceColumn == e.SourceColumn);
        Check(e.RawExpression == reference.RawExpression && e.References.Count == reference.Tokens.Count, "every lexical prize reference retained");
        for (int i = 0; i < e.References.Count; i++)
        {
            var actual = e.References[i].SourceReference; var expected = reference.Tokens[i];
            Check(actual.RawToken == expected.RawToken && actual.CharacterOffset == expected.CharacterOffset && actual.CharacterLength == expected.CharacterLength &&
                actual.SourceId == expected.SourceId && actual.Resolution == expected.Resolution &&
                actual.CandidateRows.Select(r => r.Line).SequenceEqual(expected.CandidateRows.Select(r => r.Line)), "source token and all candidate rows retained");
        }
    }
}
foreach (var declaration in source.Declarations)
{
    Check(!declaration.RuntimeEnabled && !declaration.TransactionAuthority && declaration.Selection.Contains("no-random-draw"), "declaration never selected/accepted");
    Check(declaration.PrizeRow.RawCells.SequenceEqual(catalog.SourceAdmission.SourceReferences.FindRows("prize", declaration.PrizeRow.SourceId).Single(r => r.Line == declaration.PrizeRow.PhysicalLine).Cells), "prize cells retained");
    for (int i = 0; i < declaration.Targets.Count; i++)
    {
        var target = declaration.Targets[i];
        Check(target.Ordinal == i && target.RawTarget == declaration.RawTargetTokens[i], "target raw order retained");
        Check(target.CandidateMainRows.All(r => r.SourceId == target.TargetTaskId), "target candidates exact ID no alias");
        Check(target.TargetTaskId is null || target.CandidateMainRows.Select(r => r.PhysicalLine).SequenceEqual(
            catalog.SourceAdmission.SourceReferences.FindRows("main", target.TargetTaskId.Value).Select(r => r.Line)), "all main candidates retained");
    }
}
Check(source.FindTask(int.MaxValue).Count == 0 && source.FindPrize(int.MaxValue).Count == 0, "unknown ID remains empty scope");
foreach (string name in new[] { "main", "prize", "head" })
{
    var corrupt = (name == "main" ? main : name == "prize" ? prize : head).ToArray(); corrupt[0] ^= 0xff;
    Reject(() => GsTaskPrizeTargetSourceIndex.Pinned(name == "main" ? corrupt : main, name == "prize" ? corrupt : prize, name == "head" ? corrupt : head), "pinned byte tamper " + name);
}
string Main(int id, string accept = "", string finish = "") => string.Join('\t', new[] { "fixture", id.ToString(), "0", "n", "n", "", "", accept, finish, "", "", "-1", "-1", "" });
string Prize(int id, string kind, string target, string weight = "") => string.Join('\t', new[] { id.ToString(), kind, target, weight, "", "", "", "", "comment", "" });
GsTaskPrizeTargetSourceIndex Fixture(string[] mains, params string[] prizes) => GsTaskPrizeTargetSourceIndex.Fixture(encoding.GetBytes(string.Join("\r\n", mains) + "\r\n"), encoding.GetBytes(string.Join("\r\n", prizes) + "\r\n"));
var duplicate = Fixture([Main(1, "1&1|9"), Main(2), Main(2)], Prize(1, "Rand", "2;2;3", "1;0;2"), Prize(1, "TaskNext", "2"));
Check(duplicate.SyntheticFixture && duplicate.HandlerDocumentSha256 is null && duplicate.Declarations.All(d => d.PrizeRow.Origin == "synthetic-source-fixture"), "fixture cannot claim pinned source");
Check(duplicate.FindPrize(1).Count == 2 && duplicate.FindTask(2).Count == 2, "duplicate source rows no selected winner");
Check(duplicate.FindPrize(1)[0].Targets[0].CandidateMainRows.Count == 2 && !duplicate.FindPrize(1)[0].ConfigurationSupported, "ambiguous targets block declaration");
Check(duplicate.FindPrize(1)[0].Targets[2].Resolution == "missing-main-row-in-pinned-catalog", "missing target scope explicit");
Check(duplicate.FindPrize(1)[0].Targets.Select(t => t.Identity).Distinct().Count() == 3, "duplicate target occurrences have distinct identity");
var repeated = duplicate.FindTask(1).Single().Expressions[0].References;
Check(repeated.Count == 3 && repeated[0].TargetDeclarations.Count == 2 && repeated[1].TargetDeclarations.Count == 2 && repeated[2].SourceReference.Resolution == "missing-source-row", "duplicate prize refs and unselected OR branch preserved");
Check(repeated.Select(r => r.Identity).Distinct().Count() == 3, "repeated prize occurrences have distinct identity");
var leading = Fixture([Main(1), Main(2)], Prize(1, "Rand", "02;2", "00;05"), Prize(2, "TaskNext", "02"));
Check(leading.Declarations.All(d => d.ConfigurationSupported) && leading.FindPrize(1)[0].DeclaredWeightSum == 5 && leading.FindPrize(1)[0].Targets[0].RawTarget == "02" && leading.FindPrize(1)[0].Targets[0].RawWeight == "00", "leading zeros and zero weight preserved without random draw");
foreach (var pair in new[] { ("", ""), ("2;", "1;1"), ("2", ""), ("2", "-1"), ("2", "+1"), ("2", " 1"), ("2", "1.0"), ("2", "0"), ("2", "2147483648"), ("2;2", "2147483647;1"), ("2;2", "1"), ("2", "1;2"), ("0", "1"), ("-2", "1"), ("2147483648", "1"), ("2+1", "1") })
    Check(!Fixture([Main(2)], Prize(1, "Rand", pair.Item1, pair.Item2)).Declarations[0].ConfigurationSupported, "strict bounded Rand subset " + pair);
Check(!Fixture([Main(1), Main(2)], Prize(1, "TaskNext", "1;2")).Declarations[0].ConfigurationSupported &&
    Fixture([Main(1), Main(2)], Prize(1, "TaskNext", "1;2")).Declarations[0].Targets[0].TargetTaskId is null, "TaskNext semicolon is not a target list");
var budget = Fixture([Main(1)], Prize(1, "Rand", string.Join(';', Enumerable.Repeat("1", 257)), string.Join(';', Enumerable.Repeat("1", 257)))).Declarations[0];
Check(!budget.ConfigurationSupported && budget.Targets.Count == 0 && budget.RawTargetTokens.Count == 257, "overbudget preserves raw list without partial supported links");
var malformed = Fixture([Main(1, "1++2")], Prize(1, "TaskNext", "1"));
Check(malformed.FindTask(1).Single().Expressions[0].Syntax.Status == "unsupported-or-malformed-syntax-not-admission" && malformed.FindTask(1).Single().Expressions[0].References.Count == 2, "malformed action expression retains lexical evidence not execution");
var mutableMain = encoding.GetBytes(Main(1) + "\n"); var mutablePrize = encoding.GetBytes(Prize(1, "TaskNext", "1") + "\n");
var immutable = GsTaskPrizeTargetSourceIndex.Fixture(mutableMain, mutablePrize); var original = immutable.Declarations[0].PrizeRow.RawRowSha256;
mutableMain[0] ^= 1; mutablePrize[0] ^= 1;
Check(immutable.Declarations[0].PrizeRow.RawRowSha256 == original && immutable.Declarations[0].Targets[0].CandidateMainRows[0].RawCells[0] == "fixture", "copied bytes immune to later mutation");
Reject(() => GsTaskPrizeTargetSourceIndex.Fixture(new byte[GsTaskPrizeTargetSourceIndex.MaximumSourceBytes + 1], prize), "source byte budget");
Reject(() => GsTaskPrizeTargetSourceIndex.Fixture(encoding.GetBytes(string.Join('\n', Enumerable.Repeat("x", 4097))), prize), "physical line budget");
Reject(() => GsTaskPrizeTargetSourceIndex.Fixture(encoding.GetBytes("fixture\t1\n"), prize), "numeric row column shape");
var targetTokens = source.Declarations.SelectMany(d => d.Targets).ToArray();
var output = new
{
    schemaVersion = 1, classification = "source-only-task-prize-target-declarations-not-execution",
    source.MainDocumentSha256, source.PrizeDocumentSha256, source.HandlerDocumentSha256,
    source.RuntimeEnabled, source.TransactionAuthority, source.MissingTargetMeaning,
    summary = new { mainRows = source.Tasks.Count, declarationRows = source.Declarations.Count,
        configurationSupportedDeclarations = source.Declarations.Count(d => d.ConfigurationSupported),
        targetTokens = targetTokens.Length, parsedTargetTokens = targetTokens.Count(t => t.TargetTaskId is not null),
        missingTargetOccurrences = targetTokens.Count(t => t.Resolution == "missing-main-row-in-pinned-catalog"),
        distinctMissingTargets = targetTokens.Where(t => t.Resolution == "missing-main-row-in-pinned-catalog").Select(t => t.TargetTaskId).Distinct().Count(),
        lexicalTaskReferences = targetRefs.Length, shippingAdmissions = catalog.Definitions.Keys.Order().ToArray(), checks },
    declarations = source.Declarations, taskReferences = targetRefs
};
File.WriteAllText(args[1], JsonSerializer.Serialize(output, new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
Console.WriteLine(JsonSerializer.Serialize(output.summary));
