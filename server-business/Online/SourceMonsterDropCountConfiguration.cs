namespace Jianxia2.BusinessHost;

public enum SourceMonsterDropCountParseStatus { ParsedBoundedSourceText, UnsupportedText }

/// <summary>A typed source-data view, not death eligibility or drop-issuance authority.</summary>
public sealed class SourceMonsterDropCountConfiguration
{
    public SourceMonsterFieldConfiguration Field { get; }
    public SourceMonsterDropCountParseStatus ParseStatus { get; }
    public int? PackedCount { get; }
    public int? LowerBound => PackedCount is int packed ? packed & 0xffff : null;
    public int? SignedUpperBound => PackedCount is int packed ? packed >> 16 : null;
    public bool? ConsumesCountDraw => LowerBound is int lower && SignedUpperBound is int upper ? upper > lower : null;
    public string? ParsingUnsupportedReason => ParseStatus == SourceMonsterDropCountParseStatus.UnsupportedText
        ? "drop_count_text_outside_bounded_ascii_int32_subset" : null;
    public bool RuntimeEnabled => false;
    public string ExecutionUnsupportedReason => "native_drop_eligibility_rng_ownership_and_item_transaction_not_bound";

    internal SourceMonsterDropCountConfiguration(SourceMonsterFieldConfiguration field, bool supported, int packed)
    {
        Field = field;
        ParseStatus = supported ? SourceMonsterDropCountParseStatus.ParsedBoundedSourceText : SourceMonsterDropCountParseStatus.UnsupportedText;
        PackedCount = supported ? packed : null;
    }

    /// <summary>Pure arithmetic preview. Supplied state is neither a native seed nor admission proof.</summary>
    public SourceMonsterDropRepetition.Result CalculateRepetition(uint suppliedState)
    {
        if (PackedCount is not int packed) throw new InvalidOperationException(ParsingUnsupportedReason);
        return SourceMonsterDropRepetition.Calculate(packed, suppliedState);
    }
}

public static class SourceMonsterDropCountReader
{
    public static SourceMonsterDropCountConfiguration ReadDropCount(this SourceMonsterConfiguration configuration, string sourceRowId)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return configuration.ReadBehavior(sourceRowId).ParsedDropCount;
    }

    // This lexical entry point does not certify a source row. ReadDropCount above retains
    // the strict imported configuration's exact row identity and header checks.
    public static SourceMonsterDropCountConfiguration ReadField(SourceMonsterFieldConfiguration field)
    {
        ArgumentNullException.ThrowIfNull(field);
        if (field.ColumnIndex != 38 || field.Header != "掉落物数量")
            throw new InvalidDataException("source_monster_drop_count_header");
        if (field.RawValue is null) throw new InvalidDataException("source_monster_drop_count_null_text");
        bool supported = SourceMonsterDropCountText.TryParse(field.RawValue, out int packed);
        return new(field, supported, packed);
    }
}
