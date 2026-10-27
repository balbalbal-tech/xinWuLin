using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessHost.StarterStory;

internal sealed record GsTaskFinishRowEvidence(string SourcePath, string SourceSha256,
    int PhysicalLine, int SourceId, string RawRowSha256, IReadOnlyList<string> RawCells, string Origin);

// Explicit bytes only: no files, catalog initialization, Lua or live-state callbacks.
// Raw-row hashes exclude CR/LF; document hashes include every original byte.
internal sealed class GsTaskFinishSourceEvidence
{
    internal const string MainSha256 = "7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926";
    internal const string ConditionSha256 = "07142c8fc043276b71d4c61b16cfaadc86f86006f7c07672938e90ecc93af025";
    internal const int MaximumSourceBytes = 2_097_152, MaximumPhysicalLines = 4096;
    private sealed record Document(string Path, string Sha256, IReadOnlyList<(string Text, string Hash)> Lines);
    private readonly Document main, condition;
    internal bool SyntheticFixture { get; }
    private GsTaskFinishSourceEvidence(byte[] mainBytes, byte[] conditionBytes, bool fixture)
    {
        SyntheticFixture = fixture;
        main = Read("settings/gtask/gtask_main.txt", mainBytes, !fixture);
        condition = Read("settings/gtask/gtask_condition.txt", conditionBytes, !fixture);
        // Historical source constants are provenance only; local bytes are not authenticated.
    }
    internal static GsTaskFinishSourceEvidence Pinned(byte[] main, byte[] condition) => new(main, condition, false);
    // Explicitly branded synthetic data; Pinned is a legacy name for bounded local data, not authentication.
    internal static GsTaskFinishSourceEvidence Fixture(byte[] main, byte[] condition) => new(main, condition, true);
    internal GsTaskFinishRowEvidence Bind(GsTaskSourceRow row)
    {
        if (row is null || row.Cells is null || row.Cells.Count > 32 || row.Cells.Any(x => x is null || x.Length > 8192) || row.Cells.Sum(x => x.Length) > 8192)
            throw Invalid("row_shape");
        var doc = row.Table switch { "main" => main, "condition" => condition, _ => throw Invalid("row_table") };
        int key = row.Table == "main" ? 1 : 0;
        string[] cells = row.Cells.ToArray();
        if (row.Line < 1 || row.Line > doc.Lines.Count || row.Id <= 0 || cells.Length <= key ||
            !int.TryParse(cells[key], NumberStyles.None, CultureInfo.InvariantCulture, out int id) || id != row.Id ||
            !cells.SequenceEqual(doc.Lines[row.Line - 1].Text.Split('\t')) ||
            (SyntheticFixture ? row.Origin != "synthetic-source-fixture" : row.Origin is not ("original-gs-pinned" or "local-gs-schema-validated")))
            throw Invalid("row_provenance");
        return new((SyntheticFixture ? "synthetic-fixture/" : "") + doc.Path, doc.Sha256, row.Line, row.Id,
            doc.Lines[row.Line - 1].Hash, Array.AsReadOnly(cells), SyntheticFixture ? "synthetic-source-fixture" : "local-gs-schema-validated");
    }
    private static Document Read(string path, byte[] input, bool requireNumeric)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (input.Length is < 1 or > MaximumSourceBytes) throw Invalid("source_budget");
        byte[] bytes = input.ToArray(); string ownedDocumentSha256 = Hash(bytes);
        bool utf8=bytes.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf});if(utf8)bytes=bytes[3..];
        var encoding=utf8 ? new UTF8Encoding(false,true) : CodePagesEncodingProvider.Instance.GetEncoding(936,
            EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback) ?? throw Invalid("encoding");
        var lines = new List<(string, string)>();
        for (int start = 0; start < bytes.Length;)
        {
            int lf = Array.IndexOf(bytes, (byte)'\n', start), end = lf < 0 ? bytes.Length : lf;
            int contentEnd = end > start && bytes[end - 1] == '\r' ? end - 1 : end;
            var raw = bytes.AsSpan(start, contentEnd - start);
            string text = encoding.GetString(raw);
            if (text.Contains('\r') || !encoding.GetBytes(text).AsSpan().SequenceEqual(raw)) throw Invalid("source_encoding");
            if (lines.Count == MaximumPhysicalLines) throw Invalid("source_line_budget");
            lines.Add((text, Hash(raw))); start = lf < 0 ? bytes.Length : lf + 1;
        }
        int key=path.EndsWith("gtask_main.txt",StringComparison.Ordinal)?1:0;
        if(requireNumeric&&!lines.Any(x=>x.Item1.Split('\t') is var cells&&cells.Length>key&&int.TryParse(cells[key],NumberStyles.None,CultureInfo.InvariantCulture,out int id)&&id>0))throw Invalid("source_table_structure");
        return new(path, ownedDocumentSha256, lines.AsReadOnly());
    }
    internal static string Hash(ReadOnlySpan<byte> bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static InvalidDataException Invalid(string code) => new("task_finish_consumption_" + code);
}

internal enum GsTaskFinishLeafKind { ItemDeleteRequest, ExperienceDebitRequest, SourceConstantTrue, Unsupported }
internal sealed record GsTaskFinishItemDeleteRequest(int Genre, int Detail, int Particular, int Quantity);
internal sealed record GsTaskFinishExperienceDebitRequest(int Amount);
internal sealed record GsTaskFinishOccurrence(int Ordinal, string Identity, int CharacterOffset, int CharacterLength,
    string RawToken, int SourceId, GsTaskFinishLeafKind Kind, string Reason,
    IReadOnlyList<GsTaskFinishRowEvidence> CandidateRows, GsTaskFinishItemDeleteRequest? ItemDeleteRequest,
    GsTaskFinishExperienceDebitRequest? ExperienceDebitRequest);

// Independent destructive-source AST; never reuse the availability AST, dedupe
// leaves, normalize into a multiset, or imply that a Boolean check consumes items.
internal abstract record GsTaskFinishNode;
internal sealed record GsTaskFinishEmptyTrue : GsTaskFinishNode;
internal sealed record GsTaskFinishLeaf(GsTaskFinishOccurrence Occurrence) : GsTaskFinishNode;
internal sealed record GsTaskFinishBinary(bool IsAnd, GsTaskFinishNode Left, GsTaskFinishNode Right) : GsTaskFinishNode;
internal sealed record GsTaskFinishTraceVisit(GsTaskFinishOccurrence Occurrence, bool? AssumedResult, string Status);
internal sealed record GsTaskFinishAssumptionTrace(bool? Result, string Status, IReadOnlyList<GsTaskFinishTraceVisit> Visits)
{
    internal bool RuntimeEnabled => false;
    internal bool TransactionAuthority => false;
}

// Configuration-only plan. No mutation, inventory/experience read, receipt,
// transaction, rollback guarantee, shipping binding or gameplay callsite exists.
internal sealed class GsTaskFinishConsumptionPlan
{
    internal const int MaximumCharacters = 512, MaximumReferences = 32, MaximumGroupDepth = 16, MaximumCandidateRows = 8;
    internal const int SourceColumn = 6; // one-based main column 7, copied to Lua data[10]
    internal bool RuntimeEnabled => false;
    internal bool TransactionAuthority => false;
    internal GsTaskFinishRowEvidence? MainRow { get; }
    internal string? RawExpression { get; }
    internal GsTaskFinishNode? Root { get; }
    internal IReadOnlyList<GsTaskFinishOccurrence> Occurrences { get; }
    internal IReadOnlyList<string> Diagnostics { get; }
    internal bool Supported => Diagnostics.Count == 0 && Root is not null;
    private GsTaskFinishConsumptionPlan(GsTaskFinishRowEvidence? main, string? raw, GsTaskFinishNode? root,
        List<GsTaskFinishOccurrence> occurrences, List<string> diagnostics)
    { MainRow = main; RawExpression = raw; Root = root; Occurrences = occurrences.AsReadOnly(); Diagnostics = diagnostics.AsReadOnly(); }

    internal static GsTaskFinishConsumptionPlan Compile(GsTaskSourceRow main,
        GsTaskReferenceIndex references, GsTaskFinishSourceEvidence evidence)
    {
        ArgumentNullException.ThrowIfNull(main); ArgumentNullException.ThrowIfNull(references); ArgumentNullException.ThrowIfNull(evidence);
        var diagnostics = new List<string>(); var occurrences = new List<GsTaskFinishOccurrence>();
        GsTaskFinishRowEvidence? source = null; GsTaskFinishNode? root = null;
        string? raw = null;
        try
        {
            if (main.Table != "main") throw Invalid("main_table");
            source = evidence.Bind(main);
            raw = source.RawCells.Count > SourceColumn ? source.RawCells[SourceColumn] : null;
            var candidates = references.FindRows("main", main.Id);
            if (candidates.Count != 1) throw Invalid("main_missing_or_ambiguous");
            var indexed = evidence.Bind(candidates[0]);
            if (indexed.SourcePath != source.SourcePath || indexed.SourceSha256 != source.SourceSha256 ||
                indexed.PhysicalLine != source.PhysicalLine || indexed.RawRowSha256 != source.RawRowSha256)
                throw Invalid("main_index_mismatch");
            if (raw is null) throw Invalid("missing_cell");
            if (raw.Length > MaximumCharacters) throw Invalid("character_budget");
            if (raw.Length == 0) root = new GsTaskFinishEmptyTrue();
            else
            {
                var parser = new Parser(raw, source, references, evidence, occurrences, diagnostics);
                root = parser.Sequence(0);
                if (!parser.AtEnd) throw Invalid("trailing_token");
            }
        }
        catch (InvalidDataException ex) { diagnostics.Add(ex.Message); }
        return new(source, raw, root, occurrences, diagnostics);
    }

    // This simulates requests ONLY under caller-supplied 1/nil result assumptions
    // keyed by exact occurrence identity. Missing results are unknown, not false.
    // It does not certify original availability, initialized g_GtCondition, native
    // deletion success, current Exp, atomicity, rollback, or task completion.
    internal GsTaskFinishAssumptionTrace TraceAssumptions(IReadOnlyDictionary<string, bool> assumedResults)
    {
        ArgumentNullException.ThrowIfNull(assumedResults);
        if (!Supported) return new(null, "unsupported-plan-no-trace", []);
        if (assumedResults.Count > MaximumReferences) throw Invalid("assumption_budget");
        var requestIds = Occurrences.Where(x => x.Kind is GsTaskFinishLeafKind.ItemDeleteRequest or
            GsTaskFinishLeafKind.ExperienceDebitRequest).Select(x => x.Identity).ToHashSet(StringComparer.Ordinal);
        // Validate every supplied key before tracing; never silently ignore stale/foreign assumptions.
        var assumptions = new Dictionary<string, bool>(StringComparer.Ordinal);
        foreach (var pair in assumedResults)
            if (!requestIds.Contains(pair.Key) || !assumptions.TryAdd(pair.Key, pair.Value)) throw Invalid("assumption_identity");
        var visits = new List<GsTaskFinishTraceVisit>();
        bool? Visit(GsTaskFinishNode node)
        {
            if (node is GsTaskFinishEmptyTrue) return true;
            if (node is GsTaskFinishLeaf leaf)
            {
                var occurrence = leaf.Occurrence;
                if (occurrence.Kind == GsTaskFinishLeafKind.SourceConstantTrue)
                { visits.Add(new(occurrence, true, "source-constant-true-not-availability")); return true; }
                bool? value = assumptions.TryGetValue(occurrence.Identity, out bool assumed) ? assumed : null;
                visits.Add(new(occurrence, value, value is null ? "request-result-unknown" : "assumed-request-result-not-executed"));
                return value;
            }
            var binary = (GsTaskFinishBinary)node;
            bool? left = Visit(binary.Left);
            if (left is null) return null; // unknown cannot authorize a speculative right branch
            if (binary.IsAnd ? !left.Value : left.Value) return left;
            return Visit(binary.Right);
        }
        bool? result = Visit(Root!);
        return new(result, result is null ? "unknown-explicit-assumption-required" : "hypothetical-only-no-effects", visits.AsReadOnly());
    }
    private sealed class Parser(string raw, GsTaskFinishRowEvidence main, GsTaskReferenceIndex references,
        GsTaskFinishSourceEvidence evidence, List<GsTaskFinishOccurrence> occurrences, List<string> diagnostics)
    {
        private int cursor;
        internal bool AtEnd => cursor == raw.Length;
        internal GsTaskFinishNode Sequence(int depth)
        {
            GsTaskFinishNode current = Operand(depth);
            // Verified Lua4 table: AND and OR both left/right 1; strict > parser.
            while (!AtEnd && raw[cursor] != ')')
            {
                char op = raw[cursor++];
                if (op is not ('&' or '|')) throw Invalid("unsupported_operator");
                current = new GsTaskFinishBinary(op == '&', current, Operand(depth));
            }
            return current;
        }
        private GsTaskFinishNode Operand(int depth)
        {
            if (AtEnd) throw Invalid("missing_operand");
            if (raw[cursor] == '(')
            {
                if (depth >= MaximumGroupDepth) throw Invalid("group_budget");
                cursor++; var group = Sequence(depth + 1);
                if (AtEnd || raw[cursor++] != ')') throw Invalid("missing_close_group");
                return group;
            }
            int start = cursor;
            while (!AtEnd && char.IsAsciiDigit(raw[cursor])) cursor++;
            string token = raw[start..cursor];
            if (token.Length == 0 || !int.TryParse(token, NumberStyles.None, CultureInfo.InvariantCulture, out int id) ||
                id <= 0 || id.ToString(CultureInfo.InvariantCulture) != token) throw Invalid("reference_domain");
            if (occurrences.Count == MaximumReferences) throw Invalid("reference_budget");
            int ordinal = occurrences.Count;
            var rows = references.FindRows("condition", id);
            var candidates = new List<GsTaskFinishRowEvidence>();
            string reason = rows.Count == 0 ? "missing-source-row" : rows.Count > 1 ? "ambiguous-source-rows" : "";
            // Resolve/validate all branches now, regardless of later short circuit.
            if (rows.Count > MaximumCandidateRows) throw Invalid("candidate_budget");
            foreach (var row in rows)
            {
                try
                {
                    if (row.Table != "condition" || row.Id != id) throw Invalid("condition_index_mismatch");
                    candidates.Add(evidence.Bind(row));
                }
                catch (InvalidDataException ex) { reason = ex.Message; }
            }
            var kind = GsTaskFinishLeafKind.Unsupported;
            GsTaskFinishItemDeleteRequest? item = null; GsTaskFinishExperienceDebitRequest? experience = null;
            if (reason.Length == 0)
            {
                var cells = candidates[0].RawCells;
                if (cells.Count != 10) reason = "condition-column-count";
                else if (cells[1] == "Item")
                {
                    if (!Integer(cells[2], 0, out int genre) || !Integer(cells[3], 0, out int detail) ||
                        !Integer(cells[4], 0, out int particular) || !Integer(cells[5], 1, out int quantity))
                        reason = "item-arguments-outside-bounded-integer-projection";
                    else { kind = GsTaskFinishLeafKind.ItemDeleteRequest; item = new(genre, detail, particular, quantity); }
                }
                else if (cells[1] == "Exp")
                {
                    if (!Integer(cells[2], 1, out int amount)) reason = "experience-amount-outside-bounded-positive-integer-projection";
                    else { kind = GsTaskFinishLeafKind.ExperienceDebitRequest; experience = new(amount); }
                }
                // Known tConditionType labels only, head.lua:1491-1507. The source
                // destructive fallback is 1; this does NOT evaluate their availability.
                else if (cells[1] is "TaskID" or "Lv" or "Tv" or "TvBit" or "ExTask" or "Killer" or "Sex" or
                    "CheckPlayerRoute" or "CheckTong" or "IsInTeam" or "Script" or "Meridian" or "Reborn" or "Equip")
                    kind = GsTaskFinishLeafKind.SourceConstantTrue;
                else reason = "unknown-condition-type";
            }
            if (kind == GsTaskFinishLeafKind.Unsupported) diagnostics.Add("occurrence:" + ordinal + ":" + reason);
            string identityInput = string.Join("\n", "finish-consumption-occurrence-v1", main.SourcePath, main.SourceSha256,
                main.PhysicalLine.ToString(CultureInfo.InvariantCulture), main.RawRowSha256, SourceColumn.ToString(CultureInfo.InvariantCulture),
                ordinal.ToString(CultureInfo.InvariantCulture), start.ToString(CultureInfo.InvariantCulture), token,
                string.Join(";", candidates.Select(x => x.SourceSha256 + ":" + x.PhysicalLine.ToString(CultureInfo.InvariantCulture) + ":" + x.RawRowSha256)));
            string identity = GsTaskFinishSourceEvidence.Hash(Encoding.UTF8.GetBytes(identityInput));
            var occurrence = new GsTaskFinishOccurrence(ordinal, identity, start, token.Length, token, id, kind, reason,
                candidates.AsReadOnly(), item, experience);
            occurrences.Add(occurrence); return new GsTaskFinishLeaf(occurrence);
        }
        private static bool Integer(string raw, int minimum, out int value) =>
            int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out value) && value >= minimum &&
            value.ToString(CultureInfo.InvariantCulture) == raw;
    }
    private static InvalidDataException Invalid(string code) => new("task_finish_consumption_" + code);
}
