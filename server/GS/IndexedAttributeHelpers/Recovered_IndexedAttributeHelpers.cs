using System.Buffers.Binary;

namespace Jianxia2.Server.GS.IndexedAttributeHelpers;

/// <summary>
/// Two original indexed append helpers on one caller-owned little-endian data
/// view, compatible in size/offsets with the separate reset core. No constructor,
/// getter, dedup, sender, scheduler, reset, transport or native pointer mapping.
/// Caller owns and serializes this view; no concurrent/external mutation allowed.
/// The single-span API has no separate cache/pair/count parameters to alias.
/// Source logical write order is preserved, not JIT store/concurrency semantics.
/// </summary>
public static class Recovered_IndexedAttributeHelpers
{
    public const int CheckerDataViewBytes = 0x1c0;
    public const int PendingCapacity = 5;

    /// <summary>
    /// 0x5330c8 at the original ELF's DEFAULT globals: base +0x1e955a8=0x72,
    /// inclusive limit +0x1e955ac=10. No claim that native globals never change.
    /// Full DWORD subtraction wraps before the signed comparison. Helper accepts
    /// index 0..10; known caller 0x5317d4 supplies only 0..9 at its defaults.
    /// Index 10 deliberately writes +0x17c, overlapping broadcast cache index 0.
    /// Native normal rejection returns 0 without mutation; success returns 1.
    /// NEW invalid-length/count exceptions are not native invalid-state behavior.
    /// </summary>
    public static int Recovered_Append5330c8DefaultGlobals(
        int rawSelector, uint rawValue, Span<byte> checker)
    {
        New_ValidateViewAndCount(checker);
        int count = checker[0x1bc];
        if (count > 4) return 0; // 0x5330e1/0x5330e3, normal count 0..5
        int index = unchecked(rawSelector - 0x72); // 0x5330f2..0x5330fe
        if (index < 0 || index > 10) return 0; // 0x533101..0x533110

        ushort lowValue = unchecked((ushort)rawValue);
        Write16(checker, 0x168 + 2 * index, lowValue); // 0x533132
        Write16(checker, 0x1a8 + 4 * count, unchecked((ushort)rawSelector)); // 0x53315b
        Write16(checker, 0x1aa + 4 * count, lowValue); // 0x533186
        checker[0x1bc] = (byte)(count + 1); // 0x53319d
        return 1; // 0x5331a3
    }

    /// <summary>
    /// 0x5331aa in its proven caller domain: SIGNED index 0..17, not a wire type.
    /// Uses the original ELF's eighteen DWORD table entries in cache-index order,
    /// not caller check order. Runtime table changes are outside this snapshot.
    /// Native body does NOT validate index and writes cache BEFORE table access;
    /// out-of-range native input may corrupt memory before any table fault.
    /// NEW safety guard throws before writes for index outside 0..17 (even when
    /// count=5). That protection is a managed difference, not recovered behavior.
    /// Normal count5 returns 0 unchanged; success writes cache, then reads type,
    /// then writes pending type/value and count, returning 1. No equality check.
    /// </summary>
    public static int Recovered_Append5331aaDefaultTable(
        int rawIndex, uint rawValue, Span<byte> checker)
    {
        New_ValidateViewAndCount(checker);
        if (rawIndex is < 0 or > 17)
            throw new ArgumentOutOfRangeException(nameof(rawIndex), "NEW safety guard: broadcast index must be 0..17.");
        int count = checker[0x1bc];
        if (count > 4) return 0; // 0x5331c3/0x5331c5

        ushort lowValue = unchecked((ushort)rawValue);
        Write16(checker, 0x17c + 2 * rawIndex, lowValue); // 0x5331e7
        uint rawType = DefaultBroadcastTypes[rawIndex]; // 0x533200..0x53320a
        Write16(checker, 0x1a8 + 4 * count, unchecked((ushort)rawType)); // 0x53321d
        Write16(checker, 0x1aa + 4 * count, lowValue); // 0x533248
        checker[0x1bc] = (byte)(count + 1); // 0x53325f
        return 1; // 0x533265
    }

    // Original DWORD table VA 0x1e95560; GOT 0x1e8d988 resolves here.
    // Static original ELF snapshot only; no configurable/mutable table supplied.
    private static ReadOnlySpan<uint> DefaultBroadcastTypes =>
    [0x1e, 0x1f, 0x2c, 0x20, 0x21, 0x22, 0x23, 0x50, 0x3c,
     0x54, 0x55, 0x45, 0x52, 0x64, 0x66, 0x67, 0x80, 0x81];

    private static void Write16(Span<byte> checker, int offset, ushort value)
        => BinaryPrimitives.WriteUInt16LittleEndian(checker[offset..], value);

    private static void New_ValidateViewAndCount(Span<byte> checker)
    {
        if (checker.Length != CheckerDataViewBytes)
            throw new ArgumentException("NEW safety guard: checker view must be exactly 0x1c0 bytes.", nameof(checker));
        // Native signed-byte negative patterns are unsafe, not safe rejections.
        if (checker[0x1bc] > PendingCapacity)
            throw new InvalidOperationException("NEW safety guard: raw pending count must be 0..5.");
    }
}
