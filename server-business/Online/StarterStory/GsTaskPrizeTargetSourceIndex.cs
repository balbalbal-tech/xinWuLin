using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;

namespace Jianxia2.BusinessHost.StarterStory;

internal sealed record GsTaskPrizeTargetToken(int Ordinal, string Identity, string RawTarget,
    int? TargetTaskId, string? RawWeight, int? DeclaredWeight,
    string Resolution, IReadOnlyList<GsTaskFinishRowEvidence> CandidateMainRows);
internal sealed record GsTaskPrizeTargetDeclaration(GsTaskFinishRowEvidence PrizeRow,
    string Kind, string SourceHandler, IReadOnlyList<string> RawTargetTokens,
    IReadOnlyList<string> RawWeightTokens, IReadOnlyList<GsTaskPrizeTargetToken> Targets,
    long? DeclaredWeightSum, IReadOnlyList<string> Diagnostics)
{
    // Supported means only a bounded source declaration with uniquely linked raw
    // main rows. It is not task availability, execution, probability or admission.
    public bool ConfigurationSupported => Diagnostics.Count == 0;
    public bool RuntimeEnabled => false;
    public bool TransactionAuthority => false;
    public string Selection => "unknown-no-random-draw-or-target-selected";
}
internal sealed record GsTaskPrizeTargetReference(int Ordinal, string Identity,
    GsTaskReferenceToken SourceReference, IReadOnlyList<GsTaskPrizeTargetDeclaration> TargetDeclarations);
internal sealed record GsTaskPrizeTargetExpression(string Phase, int SourceColumn,
    string? RawExpression, GsTaskExpressionSyntax Syntax,
    IReadOnlyList<GsTaskPrizeTargetReference> References);
internal sealed record GsTaskPrizeTargetTaskView(GsTaskFinishRowEvidence MainRow,
    IReadOnlyList<GsTaskPrizeTargetExpression> Expressions)
{
    public bool RuntimeEnabled => false;
    public bool TransactionAuthority => false;
    public string ReferenceMeaning => "lexical-source-references-not-reachable-or-executed-branches";
}

// Local source-only TaskNext/Rand declaration links. Bytes are not authenticated;
// handler labels describe a historical model, not verified current Lua semantics. No Script/Command interpretation, traversal, random
// draw, task acceptance, state callback or live configuration registration exists.
internal sealed class GsTaskPrizeTargetSourceIndex
{
    internal const string HeadSha256 = "5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026";
    internal const int MaximumSourceBytes = 2_097_152, MaximumPhysicalLines = 4096, MaximumTargets = 256;
    internal IReadOnlyList<GsTaskPrizeTargetDeclaration> Declarations { get; }
    internal IReadOnlyList<GsTaskPrizeTargetTaskView> Tasks { get; }
    internal bool SyntheticFixture { get; }
    internal bool RuntimeEnabled => false;
    internal bool TransactionAuthority => false;
    internal string MainDocumentSha256 { get; }
    internal string PrizeDocumentSha256 { get; }
    internal string? HandlerDocumentSha256 { get; }
    internal string MissingTargetMeaning => "no-matching-main-row-in-local-task-catalog-not-global-task-absence";
    private readonly IReadOnlyDictionary<int, IReadOnlyList<GsTaskPrizeTargetDeclaration>> byPrizeId;
    private readonly IReadOnlyDictionary<int, IReadOnlyList<GsTaskPrizeTargetTaskView>> byTaskId;
    private sealed record SourceTable(IReadOnlyList<GsTaskSourceRow> Rows,
        IReadOnlyList<GsTaskFinishRowEvidence> Evidence, string Sha256);

    private GsTaskPrizeTargetSourceIndex(byte[] mainBytes, byte[] prizeBytes, byte[]? headBytes, bool fixture)
    {
        SyntheticFixture = fixture;
        ArgumentNullException.ThrowIfNull(mainBytes); ArgumentNullException.ThrowIfNull(prizeBytes);
        if (mainBytes.Length is < 1 or > MaximumSourceBytes || prizeBytes.Length is < 1 or > MaximumSourceBytes)
            throw Bad("source_budget");
        mainBytes = mainBytes.ToArray(); prizeBytes = prizeBytes.ToArray();
        MainDocumentSha256 = GsTaskFinishSourceEvidence.Hash(mainBytes);
        PrizeDocumentSha256 = GsTaskFinishSourceEvidence.Hash(prizeBytes);
        if (!fixture)
        {
            ArgumentNullException.ThrowIfNull(headBytes);
            if (headBytes.Length is < 1 or > MaximumSourceBytes) throw Bad("handler_source_budget");
            HandlerDocumentSha256 = GsTaskFinishSourceEvidence.Hash(headBytes.ToArray());
            // Actual handler digest is metadata only; no current handler semantics are inferred.
        }
        var main = ReadTable("main", mainBytes, fixture);
        var prize = ReadTable("prize", prizeBytes, fixture);
        var mainById = main.Evidence.GroupBy(x => x.SourceId).ToDictionary(g => g.Key,
            g => (IReadOnlyList<GsTaskFinishRowEvidence>)Array.AsReadOnly(g.ToArray()));
        var declarations = new List<GsTaskPrizeTargetDeclaration>();
        foreach (var row in prize.Evidence.Where(r => r.RawCells[1] is "TaskNext" or "Rand"))
        {
            bool random = row.RawCells[1] == "Rand";
            // These are a strict NEW integer subset of tonumber/split inputs.
            // Empty/malformed values remain visible; no native coercion is inferred.
            string[] targets = random ? row.RawCells[2].Split(';') : [row.RawCells[2]];
            string[] weights = random ? row.RawCells[3].Split(';') : [];
            var diagnostics = new List<string>();
            var links = new List<GsTaskPrizeTargetToken>();
            if (targets.Length > MaximumTargets || weights.Length > MaximumTargets)
                diagnostics.Add("target-list-budget");
            if (random && targets.Length != weights.Length) diagnostics.Add("Rand-target-weight-count-mismatch");
            long sum = 0; bool weightsValid = random && weights.Length <= MaximumTargets;
            if (random)
                foreach (string token in weights.Take(MaximumTargets))
                    if (Integer(token, 0) is int weight) sum += weight;
                    else { weightsValid = false; diagnostics.Add("unsupported-Rand-weight-token"); }
            if (random && weightsValid && sum is < 1 or > int.MaxValue)
            { diagnostics.Add("Rand-weight-sum-outside-positive-int32-subset"); weightsValid = false; }
            // Retain complete raw lists even when bounded projection refuses them.
            // No truncated target list is presented as a supported declaration.
            if (targets.Length <= MaximumTargets && weights.Length <= MaximumTargets)
                for (int i = 0; i < targets.Length; i++)
                {
                    int? id = Integer(targets[i], 1);
                    string? rawWeight = random && i < weights.Length ? weights[i] : null;
                    int? weight = rawWeight is null ? null : Integer(rawWeight, 0);
                    IReadOnlyList<GsTaskFinishRowEvidence> candidates = id is int key && mainById.TryGetValue(key, out var found)
                        ? found : Array.Empty<GsTaskFinishRowEvidence>();
                    string resolution = id is null ? "unsupported-target-token" : candidates.Count == 0
                        ? "missing-main-row-in-local-catalog" : candidates.Count == 1
                        ? "one-main-source-row-not-admission" : "ambiguous-main-source-rows-no-winner";
                    if (id is null || candidates.Count != 1) diagnostics.Add(resolution + ":ordinal=" + i);
                    string identity = Identity(row, MainDocumentSha256, "target", i.ToString(CultureInfo.InvariantCulture), targets[i], rawWeight ?? "<not-present>");
                    links.Add(new(i, identity, targets[i], id, rawWeight, weight, resolution, candidates));
                }
            declarations.Add(new(row, row.RawCells[1], random ? "historical-model:tGtPrize.rand_task" : "historical-model:tGtPrize.task_next",
                Array.AsReadOnly(targets), Array.AsReadOnly(weights), links.AsReadOnly(),
                random && weightsValid ? sum : null, Array.AsReadOnly(diagnostics.Distinct(StringComparer.Ordinal).ToArray())));
        }
        Declarations = declarations.AsReadOnly();
        byPrizeId = new ReadOnlyDictionary<int, IReadOnlyList<GsTaskPrizeTargetDeclaration>>(declarations.GroupBy(x => x.PrizeRow.SourceId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<GsTaskPrizeTargetDeclaration>)Array.AsReadOnly(g.ToArray())));
        // Reuse the existing lexical reference reader. Only the two source-proven
        // action/reward columns are projected; cancel semantics are not invented.
        var references = new GsTaskReferenceIndex(new Dictionary<string, IReadOnlyList<GsTaskSourceRow>>
            { ["main"] = main.Rows, ["prize"] = prize.Rows, ["condition"] = [], ["dialog"] = [] });
        var tasks = new List<GsTaskPrizeTargetTaskView>();
        for (int n = 0; n < references.Tasks.Count; n++)
        {
            var expressions = new List<GsTaskPrizeTargetExpression>();
            foreach (var expression in references.Tasks[n].Expressions.Where(x => x.SourceColumn is 7 or 8))
            {
                var occurrences = new List<GsTaskPrizeTargetReference>();
                for (int ordinal = 0; ordinal < expression.Tokens.Count; ordinal++)
                {
                    var token = expression.Tokens[ordinal];
                    var targetDeclarations = token.SourceId is int id ? FindPrize(id) : Array.Empty<GsTaskPrizeTargetDeclaration>();
                    occurrences.Add(new(ordinal, Identity(main.Evidence[n], PrizeDocumentSha256, "prize-reference",
                        expression.SourceColumn.ToString(CultureInfo.InvariantCulture), ordinal.ToString(CultureInfo.InvariantCulture),
                        token.CharacterOffset.ToString(CultureInfo.InvariantCulture), token.RawToken), token, targetDeclarations));
                }
                expressions.Add(new(expression.Phase, expression.SourceColumn, expression.RawExpression,
                    expression.SyntaxTree, occurrences.AsReadOnly()));
            }
            tasks.Add(new(main.Evidence[n], expressions.AsReadOnly()));
        }
        Tasks = tasks.AsReadOnly();
        byTaskId = new ReadOnlyDictionary<int, IReadOnlyList<GsTaskPrizeTargetTaskView>>(tasks.GroupBy(x => x.MainRow.SourceId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<GsTaskPrizeTargetTaskView>)Array.AsReadOnly(g.ToArray())));
    }
    internal static GsTaskPrizeTargetSourceIndex Pinned(byte[] main, byte[] prize, byte[] head) => new(main, prize, head, false);
    internal static GsTaskPrizeTargetSourceIndex Fixture(byte[] main, byte[] prize) => new(main, prize, null, true);
    internal IReadOnlyList<GsTaskPrizeTargetDeclaration> FindPrize(int id) => byPrizeId.TryGetValue(id, out var found) ? found : Array.Empty<GsTaskPrizeTargetDeclaration>();
    internal IReadOnlyList<GsTaskPrizeTargetTaskView> FindTask(int id) => byTaskId.TryGetValue(id, out var found) ? found : Array.Empty<GsTaskPrizeTargetTaskView>();
    private static int? Integer(string text, int minimum) => text.Length > 0 && text.All(char.IsAsciiDigit) &&
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int value) && value >= minimum ? value : null;
    private static string Identity(GsTaskFinishRowEvidence row, params string[] components) =>
        GsTaskFinishSourceEvidence.Hash(Encoding.UTF8.GetBytes(string.Join('\n', new[]
            { row.SourcePath, row.SourceSha256, row.PhysicalLine.ToString(CultureInfo.InvariantCulture), row.RawRowSha256 }.Concat(components))));
    private static SourceTable ReadTable(string table, byte[] input, bool fixture)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (input.Length is < 1 or > MaximumSourceBytes) throw Bad("source_budget");
        byte[] bytes = input.ToArray(); string hash = GsTaskFinishSourceEvidence.Hash(bytes);
        bool utf8=bytes.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf});if(utf8)bytes=bytes[3..];
        var encoding=utf8 ? new UTF8Encoding(false,true) : CodePagesEncodingProvider.Instance.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback)!;
        var rows = new List<GsTaskSourceRow>(); var evidence = new List<GsTaskFinishRowEvidence>();
        int line = 0, key = table == "main" ? 1 : 0;
        string path = (fixture ? "synthetic-fixture/" : "") + "settings/gtask/gtask_" + table + ".txt";
        string origin = fixture ? "synthetic-source-fixture" : "local-gs-schema-validated";
        for (int start = 0; start < bytes.Length;)
        {
            if (++line > MaximumPhysicalLines) throw Bad("physical_line_budget");
            int lf = Array.IndexOf(bytes, (byte)'\n', start), end = lf < 0 ? bytes.Length : lf;
            int contentEnd = end > start && bytes[end - 1] == '\r' ? end - 1 : end;
            var raw = bytes.AsSpan(start, contentEnd - start); string text;
            try { text = encoding.GetString(raw); }
            catch (DecoderFallbackException error) { throw new InvalidDataException("task_prize_target_source_encoding", error); }
            if (text.Contains('\r') || !encoding.GetBytes(text).AsSpan().SequenceEqual(raw)) throw Bad("source_encoding");
            string[] cells = text.Split('\t');
            if (cells.Length > key && cells[key].Length > 0 && cells[key].All(char.IsAsciiDigit))
            {
                if (Integer(cells[key], 1) is not int id || (table == "main" ? cells.Length is not (13 or 14) : cells.Length != 10) ||
                    cells.Sum(x => x.Length) > 8192) throw Bad("source_row_shape");
                var copied = Array.AsReadOnly(cells);
                rows.Add(new(table, line, id, copied, origin));
                evidence.Add(new(path, hash, line, id, GsTaskFinishSourceEvidence.Hash(raw), copied, origin));
            }
            start = lf < 0 ? bytes.Length : lf + 1;
        }
        if(!fixture&&rows.Count==0)throw Bad("source_table_structure");
        return new(rows.AsReadOnly(), evidence.AsReadOnly(), hash);
    }
    private static InvalidDataException Bad(string reason) => new("task_prize_target_source_" + reason);
}
