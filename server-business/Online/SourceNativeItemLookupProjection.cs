namespace Jianxia2.BusinessHost;

public enum SourceNativeItemParticularReason
{
    LowWordPreserved,
    ForcedOneForTruncatedGenre2Detail14,
    ForcedOneForTruncatedGenre1Detail6
}

/// <summary>Evidence view of the key construction at GS 0x78c5c2, not a lookup or item admission.</summary>
public sealed record SourceNativeItemLookupProjection(SourceDropItemTuple OriginalTuple,
    SourceDropItemTuple TruncatedTuple,SourceDropItemTuple LookupTuple,SourceNativeItemParticularReason ParticularReason)
{
    public bool TruncationChanged => OriginalTuple!=TruncatedTuple;
    public bool ParticularForced => ParticularReason!=SourceNativeItemParticularReason.LowWordPreserved;
    public bool RuntimeEnabled => false;
    public string UnsupportedReason => "native_lookup_key_evidence_only_map_population_duplicates_dispatch_and_item_transactions_unproven";
}

public static class SourceNativeItemLookupProjector
{
    // Branch tests occur after BYTE narrowing; the fallback Particular assignment is WORD-sized.
    // This does not modify the exact source-tuple reference query or select a canonical row.
    public static SourceNativeItemLookupProjection ProjectNativeLookupKey(this SourceDropItemTuple original)
    {
        var truncated=new SourceDropItemTuple(unchecked((byte)original.Genre),unchecked((byte)original.Detail),unchecked((ushort)original.Particular));
        var reason=truncated.Genre==2&&truncated.Detail==14?SourceNativeItemParticularReason.ForcedOneForTruncatedGenre2Detail14:
            truncated.Genre==1&&truncated.Detail==6?SourceNativeItemParticularReason.ForcedOneForTruncatedGenre1Detail6:
            SourceNativeItemParticularReason.LowWordPreserved;
        var lookup=reason==SourceNativeItemParticularReason.LowWordPreserved?truncated:truncated with { Particular=1 };
        return new(original,truncated,lookup,reason);
    }
}
