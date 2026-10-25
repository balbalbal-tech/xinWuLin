using Jianxia2.BusinessHost.SourceItems;

namespace Jianxia2.BusinessHost;

public sealed record SourceNativeItemInitializerKeyReference(SourceDropItemReference ExactReference,
    SourceNativeItemLookupProjection? DropLookupProjection,
    IReadOnlyList<SourceNativeItemTemplateKeyRow> ExactParsedDeclarations,
    IReadOnlyList<SourceNativeItemTemplateKeyRow> LookupStoredKeyDeclarations)
{
    public SourceNativeItemUnprovenOutcome LoadSuccess => SourceNativeItemUnprovenOutcome.Unknown;
    public SourceNativeItemUnprovenOutcome NativeDuplicateOutcome => SourceNativeItemUnprovenOutcome.Unknown;
    public bool RuntimeEnabled => false;
}
public sealed record SourceNativeItemInitializerKeyQuery(SourceMonsterDropItemReferenceQuery ExactQuery,
    SourceNativeItemTemplateKeyConfiguration Declarations, IReadOnlyList<SourceNativeItemInitializerKeyReference> Rows)
{
    public bool RuntimeEnabled => false;
    public string UnsupportedReason => "initializer_key_declaration_join_only_not_native_lookup_success_winner_or_item_admission";
    public string MissingMatchMeaning => "no_supported_declaration_in_these_29_common_loader_tables_not_proof_of_native_lookup_failure";
}
public static class SourceNativeItemInitializerKeyReader
{
    // Independent view. The exact query, row and candidate objects are never replaced, filtered or reordered.
    public static SourceNativeItemInitializerKeyQuery ReadNativeInitializerKeys(this SourceMonsterDropItemReferenceQuery exact)
    {
        ArgumentNullException.ThrowIfNull(exact);
        var configuration = SourceNativeItemTemplateKeyConfiguration.Current;
        var result = new List<SourceNativeItemInitializerKeyReference>();
        foreach (var row in exact.Rows)
        {
            var projection = row.Key?.ProjectNativeLookupKey();
            var parsed = row.Key is { } raw ? configuration.FindParsedDeclarations(raw) : Array.Empty<SourceNativeItemTemplateKeyRow>();
            // Native comparison is normalized DROP lookup key versus the initializer's STORED key.
            // Never normalize both sides: declaration.DownstreamLookupProjection is a separate diagnostic view.
            var stored = projection is { } p ? configuration.FindStoredDeclarations(new(
                checked((byte)p.LookupTuple.Genre), checked((byte)p.LookupTuple.Detail), checked((ushort)p.LookupTuple.Particular)))
                : Array.Empty<SourceNativeItemTemplateKeyRow>();
            result.Add(new(row, projection, parsed, stored));
        }
        return new(exact, configuration, Array.AsReadOnly(result.ToArray()));
    }
}
