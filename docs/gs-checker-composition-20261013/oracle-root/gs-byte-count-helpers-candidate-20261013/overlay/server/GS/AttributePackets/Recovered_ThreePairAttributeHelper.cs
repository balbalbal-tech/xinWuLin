namespace Jianxia2.Server.GS.AttributePackets;

/// <summary>
/// Complete normal-state pure helper at GS 0x53326c..0x53344a (exclusive).
/// Source byte SHA256: 037b7d077445fe053e3cc17352d6528d622e137197f747ef3f42acaa268c9050.
/// Explicit managed storage only; no checker, getter, caller diff, sender or reset.
/// Caller serializes access and supplies distinct cache/count/pair storage.
/// </summary>
public static class Recovered_ThreePairAttributeHelper
{
    public const int PendingCapacity = 5;
    public const ulong OriginalFunctionAddress = 0x53326c;

    /// <summary>
    /// Return native 1 on append, native 0 on normal selector/capacity rejection.
    /// Cache corresponds to checker+0xa8, count to signed BYTE+0x1bc, and pairs
    /// to +0x1a8. Full 64-bit cache is written, but only bits 0..47 are appended.
    /// There is deliberately no equality test: caller 0x52fc68 owns that test.
    /// NEW managed-domain guards throw before mutation for corrupt count/storage;
    /// these exceptions are not recovered native behavior or a native return code.
    /// </summary>
    public static int Recovered_Append(
        int rawSelector,
        ulong rawValue,
        ref ulong rawCacheAt0xa8,
        Span<Recovered_RawAttributePair> pendingSlots,
        ref int pendingCount)
    {
        if (pendingCount is < 0 or > PendingCapacity)
            throw new InvalidOperationException("NEW safety guard: pending count must be in 0..5.");
        if (pendingSlots.Length != PendingCapacity)
            throw new ArgumentException("NEW safety guard: exactly five physical pending slots are required.", nameof(pendingSlots));

        // 0x533286/288: signed-byte count > 4 returns 0.
        if (pendingCount > 4) return 0;
        // 0x533297/29a compares the entire DWORD selector, not only its low WORD.
        if (rawSelector != 0x0f) return 0;
        // 0x5332ae..2bc: strict excess capacity, even though only three pairs follow.
        if (5 - pendingCount <= 3) return 0;

        // Source logical order: full cache, pair, count, pair, count, pair, count.
        // This is not a JIT machine-store/WORD-granularity or concurrency guarantee.
        rawCacheAt0xa8 = rawValue; // 0x5332ca
        pendingSlots[pendingCount] = new(0x0a, (ushort)((rawValue & 0x0000ffff00000000UL) >> 32));
        pendingCount++; // 0x533346
        pendingSlots[pendingCount] = new(0x0e, (ushort)((rawValue & 0x00000000ffff0000UL) >> 16));
        pendingCount++; // 0x5333b9
        pendingSlots[pendingCount] = new((ushort)rawSelector, (ushort)(rawValue & 0xffffUL));
        pendingCount++; // 0x53342f
        return 1; // 0x533435
    }

    public const int CheckerDataViewBytes = 0x1c0;

    /// <summary>
    /// ADDITIVE borrowed 448-byte checker view. Writes full64 cache, then three
    /// ordered type/value/BYTE-count commits directly into the supplied storage.
    /// Preserves every other byte, including stale pairs and +1bd..+1bf padding.
    /// NEW length/count guards apply only to normal count0..5; they do not model
    /// corrupt native objects. Serialized synchronous access, no external mutation.
    /// </summary>
    public static int Recovered_Append(int rawSelector, ulong rawValue, Span<byte> checker)
    {
        if (checker.Length != CheckerDataViewBytes)
            throw new ArgumentException("NEW safety guard: checker view must be exactly 0x1c0 bytes.", nameof(checker));
        if (checker[0x1bc] > PendingCapacity)
            throw new InvalidOperationException("NEW safety guard: raw pending count must be in 0..5.");
        if (checker[0x1bc] > 4) return 0;
        if (rawSelector != 0x0f) return 0;
        if (PendingCapacity - checker[0x1bc] <= 3) return 0;

        // Native source logical order, not a JIT atomicity/concurrency contract.
        System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(checker[0xa8..], rawValue);
        Recovered_WritePendingPair(checker, 0x0a, unchecked((ushort)(rawValue >> 32)));
        Recovered_WritePendingPair(checker, 0x0e, unchecked((ushort)(rawValue >> 16)));
        Recovered_WritePendingPair(checker, unchecked((ushort)rawSelector), unchecked((ushort)rawValue));
        return 1;
    }

    private static void Recovered_WritePendingPair(Span<byte> checker, ushort type, ushort value)
    {
        System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(checker[(0x1a8 + 4 * checker[0x1bc])..], type);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(checker[(0x1aa + 4 * checker[0x1bc])..], value);
        checker[0x1bc] = unchecked((byte)(checker[0x1bc] + 1));
    }
}
