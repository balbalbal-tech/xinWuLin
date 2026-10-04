namespace Jianxia2.Server.GS.LuaFreshTable;

public sealed partial class Recovered_StringAtF8ed61
{
    internal void Recovered_KeywordStoreAtF9d611(Recovered_BucketStorageOwner owner, int sourceIndex)
    {
        RequireLive();
        if (!ReferenceEquals(Owner, owner) || sourceIndex is < 0 or > 17)
            throw new InvalidOperationException("NEW owned keyword-store admission failed.");
        // f9d607 DWORD add 3; f9d60a zero-extends AL; f9d611 writes the DWORD at +20.
        Write32(32, unchecked((byte)(sourceIndex + 3)));
    }
}

public enum New_KeywordInitializationOutcome { NormalLoopEffectsCompleted, StoppedBeforeCurrentMarker }
/// <summary>NEW value receipt for this finite loop, not a VM, native pointer, or registry-ready result.</summary>
public readonly record struct New_KeywordInitializationResult(
    New_KeywordInitializationOutcome Outcome,
    int CompletedMarkerWrites,
    int SourceLoopIndex,
    New_StringInternResult LastIntern,
    New_StringResizeOperation? PendingResize)
{
    public bool NativeExecutionOccurred => false;
    /// <summary>NEW terminal abandonment of the actual unfinished resize; all inserted strings and markers remain held.</summary>
    public void NewAbandonIncompleteResize(Recovered_BucketStorageOwner owner)
    {
        if (Outcome != New_KeywordInitializationOutcome.StoppedBeforeCurrentMarker || PendingResize is null)
            throw new InvalidOperationException("This receipt has no unfinished resize to abandon.");
        PendingResize.NewAbandon(owner);
    }
}

/// <summary>Exact f9d5c4 finite loop over the ELF pointer table at 1c1e480. NEW exclusive managed owner domain.</summary>
public static class Recovered_KeywordInitializationAtF9d5c4
{
    public static New_KeywordInitializationResult Apply(Recovered_BucketStorageOwner owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        New_StringInternResult last = default;
        int index = 0; // f9d5d0: DWORD i=0; initial jump to signed compare at f9d618.
        while (index <= 0x11)
        {
            ReadOnlySpan<byte> terminated = SourceCString(index);
            int length = terminated.IndexOf((byte)0); // bounded equivalent of f8f065 strlen for these exact supplied literals.
            var start = owner.NewBeginStringAtF8ed61(terminated[..length]);
            last = start.Operation is null ? start.Result : start.Operation.NewAdvance(owner);
            if (last.Outcome is not (New_StringInternOutcome.ExistingObjectReturned or New_StringInternOutcome.NewObjectReturned))
                return new(New_KeywordInitializationOutcome.StoppedBeforeCurrentMarker, index, index, last, start.Operation);
            // Same actual intern result; any required resize has normally returned before this source store.
            last.ManagedNormalReturn!.Recovered_KeywordStoreAtF9d611(owner, index);
            index = unchecked(index + 1); // f9d614 DWORD increment; the proved loop exits at 18.
        }
        return new(New_KeywordInitializationOutcome.NormalLoopEffectsCompleted, index, index, last, null);
    }

    private static ReadOnlySpan<byte> SourceCString(int index) => index switch
    {
        0 => "and\0"u8, 1 => "break\0"u8, 2 => "do\0"u8, 3 => "else\0"u8,
        4 => "elseif\0"u8, 5 => "end\0"u8, 6 => "for\0"u8, 7 => "function\0"u8,
        8 => "if\0"u8, 9 => "local\0"u8, 10 => "nil\0"u8, 11 => "not\0"u8,
        12 => "or\0"u8, 13 => "repeat\0"u8, 14 => "return\0"u8, 15 => "then\0"u8,
        16 => "until\0"u8, 17 => "while\0"u8,
        _ => throw new ArgumentOutOfRangeException(nameof(index))
    };
}
