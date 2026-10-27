using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using Jianxia2.BusinessHost.SourceItems;

namespace Jianxia2.BusinessHost.StarterStory;

internal enum GsTaskItemPrizeDeclarationStatus { SourceTupleQuantityPrefix, UnsupportedArguments }
internal sealed record GsTaskItemPrizeDeclaration(GsTaskFinishRowEvidence SourceRow,
    string RawArguments, IReadOnlyList<string> RawArgumentTokens, IReadOnlyList<string> RawTail,
    GsTaskItemPrizeDeclarationStatus Status, SourceItemKey? RawTuple, int? DeclaredQuantity, string Reason)
{
    internal bool RuntimeEnabled => false;
    internal bool TransactionAuthority => false;
    internal string Availability => "unknown-source-declaration-not-awarded-or-available-inventory";
}

// Schema-validated local source declarations, NOT execution, grant admission, a producer
// graph, or proof that any task containing the prize is accepted/completed.
internal sealed class GsTaskItemPrizeDeclarationIndex
{
    internal const string SourcePath = "settings/gtask/gtask_prize.txt";
    internal const string SourceSha256 = "2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f";
    internal const int MaximumSourceBytes = 2_097_152, MaximumPhysicalLines = 4096;
    internal IReadOnlyList<GsTaskItemPrizeDeclaration> Declarations { get; }
    internal IReadOnlyList<GsTaskItemPrizeDeclaration> UnsupportedDeclarations { get; }
    internal string DocumentSha256 { get; }
    internal bool SyntheticFixture { get; }
    internal bool RuntimeEnabled => false;
    internal bool TransactionAuthority => false;
    private readonly IReadOnlyDictionary<SourceItemKey, IReadOnlyList<GsTaskItemPrizeDeclaration>> byTuple;
    private GsTaskItemPrizeDeclarationIndex(byte[] source, IReadOnlyList<GsTaskSourceRow> sourceRows, bool fixture)
    {
        ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(sourceRows);
        if (source.Length is < 1 or > MaximumSourceBytes || sourceRows.Count > MaximumPhysicalLines) throw Bad("source_budget");
        byte[] bytes = source.ToArray(); SyntheticFixture = fixture;
        DocumentSha256 = GsTaskFinishSourceEvidence.Hash(bytes);
        // Legacy Pinned path no longer attests source bytes. DocumentSha256 is actual metadata.
        bool utf8=bytes.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf});if(utf8)bytes=bytes[3..];
        var encoding=utf8 ? new UTF8Encoding(false,true) : CodePagesEncodingProvider.Instance.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback)!;
        var numeric = new List<GsTaskFinishRowEvidence>(); int physicalLine = 0;
        for (int start = 0; start < bytes.Length;)
        {
            int lf = Array.IndexOf(bytes, (byte)'\n', start), end = lf < 0 ? bytes.Length : lf;
            int contentEnd = end > start && bytes[end - 1] == '\r' ? end - 1 : end;
            if (++physicalLine > MaximumPhysicalLines) throw Bad("physical_line_budget");
            var raw = bytes.AsSpan(start, contentEnd - start); string text = encoding.GetString(raw);
            if (text.Contains('\r') || !encoding.GetBytes(text).AsSpan().SequenceEqual(raw)) throw Bad("encoding");
            var cells = text.Split('\t');
            if (cells.Length > 0 && cells[0].Length > 0 && cells[0].All(char.IsAsciiDigit) &&
                int.TryParse(cells[0], NumberStyles.None, CultureInfo.InvariantCulture, out int id))
            {
                if (id <= 0 || cells.Length != 10 || cells.Sum(c => c.Length) > 8192) throw Bad("row_shape");
                numeric.Add(new((fixture ? "synthetic-fixture/" : "") + SourcePath, DocumentSha256,
                    physicalLine, id, GsTaskFinishSourceEvidence.Hash(raw), Array.AsReadOnly(cells),
                    fixture ? "synthetic-source-fixture" : "local-gs-schema-validated"));
            }
            start = lf < 0 ? bytes.Length : lf + 1;
        }
        // The passed GsTaskSourceRows must represent the complete schema-validated numeric
        // table in physical order, not a filtered prize subset or chosen winner.
        if ((!fixture && numeric.Count==0) || numeric.Count != sourceRows.Count) throw Bad("row_coverage");
        for (int i = 0; i < numeric.Count; i++)
        {
            var expected = numeric[i]; var row = sourceRows[i];
            if (row is null || row.Table != "prize" || row.Line != expected.PhysicalLine || row.Id != expected.SourceId ||
                (fixture ? row.Origin != expected.Origin : row.Origin is not ("original-gs-pinned" or "local-gs-schema-validated")) || row.Cells is null || !row.Cells.SequenceEqual(expected.RawCells)) throw Bad("row_provenance");
        }
        var declarations = new List<GsTaskItemPrizeDeclaration>();
        foreach (var row in numeric.Where(r => r.RawCells[1] == "Item"))
        {
            string raw = row.RawCells[2]; string[] arguments = raw.Split(',');
            SourceItemKey? tuple = null; int? quantity = null;
            var status = GsTaskItemPrizeDeclarationStatus.UnsupportedArguments;
            string reason = "unsupported-or-missing-nonnegative-int32-tuple-positive-quantity-prefix";
            // Only a syntactic prefix declaration: tail, name, expiry, Lua and
            // gf_AddItemEx behavior remain uninterpreted and never executed.
            if (arguments.Length is >= 4 and <= 32 && Integer(arguments[0], 0, out int genre) &&
                Integer(arguments[1], 0, out int detail) && Integer(arguments[2], 0, out int particular) &&
                Integer(arguments[3], 1, out int count))
            { tuple = new(genre, detail, particular); quantity = count; status = GsTaskItemPrizeDeclarationStatus.SourceTupleQuantityPrefix; reason = ""; }
            declarations.Add(new(row, raw, Array.AsReadOnly(arguments), Array.AsReadOnly(arguments.Skip(4).ToArray()), status, tuple, quantity, reason));
        }
        Declarations = declarations.AsReadOnly();
        UnsupportedDeclarations = Array.AsReadOnly(declarations.Where(x => x.Status == GsTaskItemPrizeDeclarationStatus.UnsupportedArguments).ToArray());
        byTuple = new ReadOnlyDictionary<SourceItemKey, IReadOnlyList<GsTaskItemPrizeDeclaration>>(declarations.Where(x => x.RawTuple.HasValue)
            .GroupBy(x => x.RawTuple!.Value).ToDictionary(g => g.Key, g => (IReadOnlyList<GsTaskItemPrizeDeclaration>)Array.AsReadOnly(g.ToArray())));
    }
    internal static GsTaskItemPrizeDeclarationIndex Pinned(byte[] bytes, IReadOnlyList<GsTaskSourceRow> rows) => new(bytes, rows, false);
    internal static GsTaskItemPrizeDeclarationIndex Fixture(byte[] bytes, IReadOnlyList<GsTaskSourceRow> rows) => new(bytes, rows, true);
    internal IReadOnlyList<GsTaskItemPrizeDeclaration> FindRawTupleDeclarations(SourceItemKey tuple) =>
        byTuple.TryGetValue(tuple, out var found) ? found : Array.Empty<GsTaskItemPrizeDeclaration>();
    private static bool Integer(string text, int minimum, out int value) => text.Length > 0 && text.All(char.IsAsciiDigit)
        ? int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value) && value >= minimum : Fail(out value);
    private static bool Fail(out int value) { value = 0; return false; }
    private static InvalidDataException Bad(string reason) => new("task_item_prize_declarations_" + reason);
}

internal enum GsTaskSourceCandidateCardinality { NoMatch, OneSourceCandidate, MultipleSourceCandidates }
internal sealed record GsTaskFinishItemSourceLink(GsTaskFinishOccurrence SourceOccurrence, SourceItemKey RawTuple,
    IReadOnlyList<ConfiguredSourceItemDescriptor> ExactCanonicalCandidates,
    IReadOnlyList<SourceNativeItemTemplateKeyRow> ExactParsedInitializerDeclarations,
    SourceNativeItemStoredKey? ExactRawToStoredComparisonKey,
    IReadOnlyList<SourceNativeItemTemplateKeyRow> ExactRawToStoredInitializerDeclarations,
    IReadOnlyList<GsTaskItemPrizeDeclaration> MatchingPrizeSourceDeclarations)
{
    internal GsTaskSourceCandidateCardinality CanonicalCardinality => Cardinality(ExactCanonicalCandidates.Count);
    internal GsTaskSourceCandidateCardinality NativeParsedCardinality => Cardinality(ExactParsedInitializerDeclarations.Count);
    internal GsTaskSourceCandidateCardinality NativeStoredEqualityCardinality => Cardinality(ExactRawToStoredInitializerDeclarations.Count);
    internal GsTaskSourceCandidateCardinality PrizeDeclarationCardinality => Cardinality(MatchingPrizeSourceDeclarations.Count);
    internal string StoredEqualityMeaning => ExactRawToStoredComparisonKey.HasValue
        ? "diagnostic-exact-raw-tuple-equality-to-initializer-stored-key-not-DelItem-dispatch-or-lookup-success"
        : "raw-tuple-outside-stored-8-8-16-domain-no-truncation-or-DROP-normalization-applied";
    internal bool RuntimeEnabled => false;
    internal bool TransactionAuthority => false;
    internal SourceNativeItemUnprovenOutcome ActualAvailability => SourceNativeItemUnprovenOutcome.Unknown;
    private static GsTaskSourceCandidateCardinality Cardinality(int count) => count == 0 ? GsTaskSourceCandidateCardinality.NoMatch :
        count == 1 ? GsTaskSourceCandidateCardinality.OneSourceCandidate : GsTaskSourceCandidateCardinality.MultipleSourceCandidates;
}

// Thin bridge over bounded local source indexes, not original-byte authentication. SourcePlan is retained
// even when unsupported; a matched leaf never upgrades the enclosing plan/task.
internal sealed class GsTaskFinishItemSourceLinks
{
    internal GsTaskFinishConsumptionPlan SourcePlan { get; }
    internal SourceDropItemCorpusIdentity ItemCorpus { get; }
    internal GsTaskItemPrizeDeclarationIndex PrizeDeclarations { get; }
    internal IReadOnlyList<GsTaskFinishItemSourceLink> Items { get; }
    internal bool RuntimeEnabled => false;
    internal bool TransactionAuthority => false;
    internal string MissingCanonicalMeaning => "no-exact-raw-tuple-in-decoded-numeric-canonical-rows-opaque-unavailable-sources-unknown";
    internal string MissingNativeMeaning => "no-supported-key-declaration-in-29-common-loader-tables-not-proven-native-lookup-failure";
    internal string MissingPrizeMeaning => "no-matching-tuple-prefix-in-supported-prize-source-declarations-not-proof-of-unobtainability";
    private GsTaskFinishItemSourceLinks(GsTaskFinishConsumptionPlan plan, SourceDropItemCorpusIdentity corpus,
        GsTaskItemPrizeDeclarationIndex prize, List<GsTaskFinishItemSourceLink> items)
    { SourcePlan = plan; ItemCorpus = corpus; PrizeDeclarations = prize; Items = items.AsReadOnly(); }
    internal static GsTaskFinishItemSourceLinks Read(GsTaskFinishConsumptionPlan plan, GsTaskItemPrizeDeclarationIndex prize)
    {
        ArgumentNullException.ThrowIfNull(plan); ArgumentNullException.ThrowIfNull(prize);
        var canonical = SourceItemConfiguration.Current;
        var native = SourceNativeItemTemplateKeyConfiguration.Current;
        var document = canonical.Document; var coverage = document.GetProperty("coverage");
        var corpus = new SourceDropItemCorpusIdentity(document.GetProperty("repository").GetString()!, document.GetProperty("commit").GetString()!,
            SourceItemConfiguration.TrustedRawSha256, coverage.GetProperty("decodedFiles").GetInt32(), coverage.GetProperty("opaqueByteFiles").GetInt32(),
            coverage.GetProperty("unavailableFiles").GetInt32(), canonical.NumericDescriptorRows);
        var links = new List<GsTaskFinishItemSourceLink>();
        foreach (var occurrence in plan.Occurrences)
        {
            if (occurrence.Kind != GsTaskFinishLeafKind.ItemDeleteRequest) continue;
            var request = occurrence.ItemDeleteRequest ?? throw new InvalidDataException("task_finish_item_link_missing_request");
            var tuple = new SourceItemKey(request.Genre, request.Detail, request.Particular);
            var parsed = native.FindParsedDeclarations(new(tuple.Genre, tuple.Detail, tuple.Particular));
            // Diagnostic equality only. A task query is NOT a recovered DROP lookup:
            // do not narrow/wrap/force the task tuple or normalize both join sides.
            SourceNativeItemStoredKey? stored = tuple.Genre is >= 0 and <= byte.MaxValue && tuple.Detail is >= 0 and <= byte.MaxValue &&
                tuple.Particular is >= 0 and <= ushort.MaxValue ? new((byte)tuple.Genre, (byte)tuple.Detail, (ushort)tuple.Particular) : null;
            var storedCandidates = stored.HasValue ? native.FindStoredDeclarations(stored.Value) : Array.Empty<SourceNativeItemTemplateKeyRow>();
            links.Add(new(occurrence, tuple, canonical.FindAll(tuple), parsed, stored, storedCandidates, prize.FindRawTupleDeclarations(tuple)));
        }
        return new(plan, corpus, prize, links);
    }
}
