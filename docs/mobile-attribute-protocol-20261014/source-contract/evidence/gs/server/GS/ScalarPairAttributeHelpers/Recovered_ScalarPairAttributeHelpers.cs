using System.Buffers.Binary;
using System.Runtime.InteropServices;
using Jianxia2.Server.GS.AttributePackets;

namespace Jianxia2.Server.GS.ScalarPairAttributeHelpers;

/// <summary>
/// Six recovered GS switch helpers, identified by original ELF virtual address.
/// Raw selector32/value32, cache-byte writes and pending pairs only. No getters,
/// comparison/dedup, initialization/reset, slots, senders or transport behavior.
/// Storage is supplied by the caller; this class does not construct a checker.
/// </summary>
public static class Recovered_ScalarPairAttributeHelpers
{
    public const int CacheWindowBase = 0xa8;
    public const int CacheWindowBytes = 0x14c - CacheWindowBase;
    public const int PendingCapacity = 5;

    // NEW managed API: cache is exactly the raw window [+0xa8,+0x14c), not a
    // complete native checker. Pending slots and count are separate owned storage.
    // Six entrypoints deliberately keep identical selectors in different functions
    // distinct. A full DWORD selector is used; there is no WORD pre-truncation.
    public static int Recovered_Append531ff6(int selector, uint value, Span<byte> cache,
        Span<Recovered_RawAttributePair> pendingSlots, ref int count)
        => Recovered_Append(selector, value, cache, pendingSlots, ref count, selector switch
        {
            0x0f => new(0xa8, CacheKind.SignExtended32To64, 0x0e),
            0x13 => new(0xb0, CacheKind.Dword, 0x12),
            0x17 => new(0xb4, CacheKind.Dword, 0x16),
            0x1a => new(0xb8, CacheKind.Dword),
            0x1b => new(0xbc, CacheKind.SplitByte),
            0x40 => new(0xbe, CacheKind.Word),
            0x41 => new(0xc0, CacheKind.Word),
            _ => default
        });

    public static int Recovered_Append532334(int selector, uint value, Span<byte> cache,
        Span<Recovered_RawAttributePair> pendingSlots, ref int count)
        => Recovered_Append(selector, value, cache, pendingSlots, ref count, selector switch
        {
            0x11 => new(0xc4, CacheKind.Dword, 0x10),
            0x15 => new(0xc8, CacheKind.Dword, 0x14),
            0x18 => new(0xcc, CacheKind.Dword),
            0x19 => new(0xd0, CacheKind.Dword),
            0x25 => new(0xd4, CacheKind.Dword, 0x24),
            0x27 => new(0xd8, CacheKind.Dword, 0x26),
            0x29 => new(0xdc, CacheKind.Dword, 0x28),
            0x2b => new(0xe0, CacheKind.Dword, 0x2a),
            _ => default
        });

    public static int Recovered_Append53284a(int selector, uint value, Span<byte> cache,
        Span<Recovered_RawAttributePair> pendingSlots, ref int count)
        => Recovered_Append(selector, value, cache, pendingSlots, ref count, selector switch
        {
            0x2f => new(0xe4, CacheKind.Word),
            0x30 => new(0xe6, CacheKind.Word),
            0x31 => new(0xe8, CacheKind.Word),
            0x32 => new(0xea, CacheKind.Word),
            0x33 => new(0xec, CacheKind.Word),
            0x39 => new(0xee, CacheKind.Word),
            0x3a => new(0xf0, CacheKind.Word),
            0x3b => new(0xf2, CacheKind.Word),
            _ => default
        });

    public static int Recovered_Append5329b2(int selector, uint value, Span<byte> cache,
        Span<Recovered_RawAttributePair> pendingSlots, ref int count)
        => Recovered_Append(selector, value, cache, pendingSlots, ref count, selector switch
        {
            0x34 => new(0xf4, CacheKind.Word),
            0x35 => new(0xf6, CacheKind.Word),
            0x36 => new(0xf8, CacheKind.Word),
            0x37 => new(0xfa, CacheKind.Word),
            0x38 => new(0xfc, CacheKind.Word),
            0x3d => new(0xfe, CacheKind.Word),
            0x3e => new(0x100, CacheKind.Word),
            0x3f => new(0x102, CacheKind.Word),
            0x4f => new(0x104, CacheKind.Word),
            _ => default
        });

    public static int Recovered_Append532b2e(int selector, uint value, Span<byte> cache,
        Span<Recovered_RawAttributePair> pendingSlots, ref int count)
        => Recovered_Append(selector, value, cache, pendingSlots, ref count, selector switch
        {
            0x42 => new(0x106, CacheKind.Word),
            0x43 => new(0x108, CacheKind.Word),
            0x44 => new(0x10c, CacheKind.Dword),
            0x47 => new(0x114, CacheKind.Dword, 0x46),
            0x48 => new(0x110, CacheKind.Word),
            0x4a => new(0x118, CacheKind.Word),
            0x4b => new(0x11a, CacheKind.Word),
            0x4d => new(0x11c, CacheKind.Word),
            0x4e => new(0x11e, CacheKind.Word),
            0x82 => new(0x120, CacheKind.Word),
            0x83 => new(0x122, CacheKind.Word),
            0x84 => new(0x124, CacheKind.Word),
            0x85 => new(0x126, CacheKind.Word),
            0x86 => new(0x12c, CacheKind.Word),
            0x87 => new(0x12e, CacheKind.Word),
            0x88 => new(0x130, CacheKind.Word),
            0x89 => new(0x128, CacheKind.Word),
            0x8a => new(0x12a, CacheKind.Word),
            _ => default
        });

    public static int Recovered_Append532e00(int selector, uint value, Span<byte> cache,
        Span<Recovered_RawAttributePair> pendingSlots, ref int count)
        => Recovered_Append(selector, value, cache, pendingSlots, ref count, selector switch
        {
            0x1c => new(0x134, CacheKind.Dword, 0x1d),
            0x59 => new(0x138, CacheKind.Word),
            0x5a => new(0x13a, CacheKind.Word),
            0x5b => new(0x13c, CacheKind.Word),
            0x5c => new(0x13e, CacheKind.Word),
            0x60 => new(0x140, CacheKind.Dword, 0x5f),
            0x61 => new(0x144, CacheKind.Word),
            0x69 => new(0x146, CacheKind.Word),
            0x70 => new(0x148, CacheKind.Dword),
            _ => default
        });

    private enum CacheKind { Word, Dword, SignExtended32To64, SplitByte }
    private readonly record struct Mapping(int Offset, CacheKind Kind, ushort HighType = 0);

    private static int Recovered_Append(int selector, uint value, Span<byte> cache,
        Span<Recovered_RawAttributePair> pendingSlots, ref int count, Mapping mapping)
    {
        New_ValidateStorage(cache, pendingSlots, ref count);
        // All six native functions reject count5 before dispatch. On normal-domain
        // rejection, every cache byte and all five physical pending slots survive.
        if (count > 4 || mapping.Offset == 0) return 0;

        if (mapping.HighType != 0)
        {
            // Native strict spare boundary: TWO pairs require THREE free slots.
            if (5 - count <= 2) return 0;
            // Recovered logical order: high pair/count, cache, low pair/count.
            pendingSlots[count] = new(mapping.HighType, unchecked((ushort)(value >> 16)));
            count++;
        }

        Span<byte> destination = cache[(mapping.Offset - CacheWindowBase)..];
        switch (mapping.Kind)
        {
            case CacheKind.Word:
                BinaryPrimitives.WriteUInt16LittleEndian(destination, unchecked((ushort)value));
                break;
            case CacheKind.Dword:
                BinaryPrimitives.WriteUInt32LittleEndian(destination, value);
                break;
            case CacheKind.SignExtended32To64:
                // 0x5320e1 movsxd, then 0x5320e8 QWORD store. Not zero extension
                // and not the unrelated 64-bit-input / three-pair 0x53326c helper.
                BinaryPrimitives.WriteInt64LittleEndian(destination, unchecked((int)value));
                break;
            case CacheKind.SplitByte:
                // 0x532276 SAR followed by BYTE stores at +0xbc then +0xbd.
                // Truncating SAR's result to BYTE equals raw bits8..15 for all v32.
                destination[0] = unchecked((byte)(value >> 8));
                destination[1] = unchecked((byte)value);
                break;
        }

        // Scalar cases reach the cache first; both paths append the original low
        // selector WORD and raw low16 value. 0x532e00/1c thus writes types1d,1c.
        pendingSlots[count] = new(unchecked((ushort)selector), unchecked((ushort)value));
        count++;
        return 1;
    }

    private static void New_ValidateStorage(Span<byte> cache,
        Span<Recovered_RawAttributePair> pendingSlots, ref int count)
    {
        // NEW managed safety boundaries, not native abnormal-domain semantics.
        // All guards run before mutation, including selector/capacity rejections.
        if (count is < 0 or > PendingCapacity)
            throw new InvalidOperationException("NEW safety guard: count must be in 0..5.");
        if (cache.Length != CacheWindowBytes)
            throw new ArgumentException("NEW safety guard: cache window must be exactly 0xa4 bytes at original +0xa8.", nameof(cache));
        if (pendingSlots.Length != PendingCapacity)
            throw new ArgumentException("NEW safety guard: exactly five physical pending slots are required.", nameof(pendingSlots));
        Span<byte> slotBytes = MemoryMarshal.AsBytes(pendingSlots);
        Span<byte> countBytes = MemoryMarshal.AsBytes(MemoryMarshal.CreateSpan(ref count, 1));
        if (cache.Overlaps(slotBytes) || cache.Overlaps(countBytes) || slotBytes.Overlaps(countBytes))
            throw new ArgumentException("NEW safety guard: cache, pending slots and count must not overlap.");
    }

    // ADDITIVE NEW borrowed full-view API. The old cache/pairs/ref-int API above
    // remains unchanged. Normal count0..5 only; invalid raw signed BYTE patterns
    // are managed shape failures, not recovered damaged-object semantics.
    public const int CheckerDataViewBytes = 0x1c0;

    public static int Recovered_Append531ff6(int selector, uint value, Span<byte> checker)
        => Recovered_AppendByteCount(selector, value, checker, selector switch
        {
            0x0f => new(0xa8, CacheKind.SignExtended32To64, 0x0e),
            0x13 => new(0xb0, CacheKind.Dword, 0x12),
            0x17 => new(0xb4, CacheKind.Dword, 0x16),
            0x1a => new(0xb8, CacheKind.Dword),
            0x1b => new(0xbc, CacheKind.SplitByte),
            0x40 => new(0xbe, CacheKind.Word),
            0x41 => new(0xc0, CacheKind.Word),
            _ => default
        });

    public static int Recovered_Append532334(int selector, uint value, Span<byte> checker)
        => Recovered_AppendByteCount(selector, value, checker, selector switch
        {
            0x11 => new(0xc4, CacheKind.Dword, 0x10),
            0x15 => new(0xc8, CacheKind.Dword, 0x14),
            0x18 => new(0xcc, CacheKind.Dword),
            0x19 => new(0xd0, CacheKind.Dword),
            0x25 => new(0xd4, CacheKind.Dword, 0x24),
            0x27 => new(0xd8, CacheKind.Dword, 0x26),
            0x29 => new(0xdc, CacheKind.Dword, 0x28),
            0x2b => new(0xe0, CacheKind.Dword, 0x2a),
            _ => default
        });

    public static int Recovered_Append53284a(int selector, uint value, Span<byte> checker)
        => Recovered_AppendByteCount(selector, value, checker, selector switch
        {
            0x2f => new(0xe4, CacheKind.Word),
            0x30 => new(0xe6, CacheKind.Word),
            0x31 => new(0xe8, CacheKind.Word),
            0x32 => new(0xea, CacheKind.Word),
            0x33 => new(0xec, CacheKind.Word),
            0x39 => new(0xee, CacheKind.Word),
            0x3a => new(0xf0, CacheKind.Word),
            0x3b => new(0xf2, CacheKind.Word),
            _ => default
        });

    public static int Recovered_Append5329b2(int selector, uint value, Span<byte> checker)
        => Recovered_AppendByteCount(selector, value, checker, selector switch
        {
            0x34 => new(0xf4, CacheKind.Word),
            0x35 => new(0xf6, CacheKind.Word),
            0x36 => new(0xf8, CacheKind.Word),
            0x37 => new(0xfa, CacheKind.Word),
            0x38 => new(0xfc, CacheKind.Word),
            0x3d => new(0xfe, CacheKind.Word),
            0x3e => new(0x100, CacheKind.Word),
            0x3f => new(0x102, CacheKind.Word),
            0x4f => new(0x104, CacheKind.Word),
            _ => default
        });

    public static int Recovered_Append532b2e(int selector, uint value, Span<byte> checker)
        => Recovered_AppendByteCount(selector, value, checker, selector switch
        {
            0x42 => new(0x106, CacheKind.Word),
            0x43 => new(0x108, CacheKind.Word),
            0x44 => new(0x10c, CacheKind.Dword),
            0x47 => new(0x114, CacheKind.Dword, 0x46),
            0x48 => new(0x110, CacheKind.Word),
            0x4a => new(0x118, CacheKind.Word),
            0x4b => new(0x11a, CacheKind.Word),
            0x4d => new(0x11c, CacheKind.Word),
            0x4e => new(0x11e, CacheKind.Word),
            0x82 => new(0x120, CacheKind.Word),
            0x83 => new(0x122, CacheKind.Word),
            0x84 => new(0x124, CacheKind.Word),
            0x85 => new(0x126, CacheKind.Word),
            0x86 => new(0x12c, CacheKind.Word),
            0x87 => new(0x12e, CacheKind.Word),
            0x88 => new(0x130, CacheKind.Word),
            0x89 => new(0x128, CacheKind.Word),
            0x8a => new(0x12a, CacheKind.Word),
            _ => default
        });

    public static int Recovered_Append532e00(int selector, uint value, Span<byte> checker)
        => Recovered_AppendByteCount(selector, value, checker, selector switch
        {
            0x1c => new(0x134, CacheKind.Dword, 0x1d),
            0x59 => new(0x138, CacheKind.Word),
            0x5a => new(0x13a, CacheKind.Word),
            0x5b => new(0x13c, CacheKind.Word),
            0x5c => new(0x13e, CacheKind.Word),
            0x60 => new(0x140, CacheKind.Dword, 0x5f),
            0x61 => new(0x144, CacheKind.Word),
            0x69 => new(0x146, CacheKind.Word),
            0x70 => new(0x148, CacheKind.Dword),
            _ => default
        });

    private static int Recovered_AppendByteCount(int selector, uint value,
        Span<byte> checker, Mapping mapping)
    {
        New_ValidateChecker(checker);
        if (checker[0x1bc] > 4 || mapping.Offset == 0) return 0;

        if (mapping.HighType != 0)
        {
            // Native TWO-pair cases require strictly MORE than two free slots.
            if (PendingCapacity - checker[0x1bc] <= 2) return 0;
            // Commit high type/value and BYTE count before touching the cache.
            Recovered_WritePendingPair(checker, mapping.HighType, unchecked((ushort)(value >> 16)));
        }

        switch (mapping.Kind)
        {
            case CacheKind.Word:
                BinaryPrimitives.WriteUInt16LittleEndian(checker[mapping.Offset..], unchecked((ushort)value));
                break;
            case CacheKind.Dword:
                BinaryPrimitives.WriteUInt32LittleEndian(checker[mapping.Offset..], value);
                break;
            case CacheKind.SignExtended32To64:
                BinaryPrimitives.WriteInt64LittleEndian(checker[mapping.Offset..], unchecked((int)value));
                break;
            case CacheKind.SplitByte:
                // Source stores +bc high BYTE before +bd low BYTE.
                checker[mapping.Offset] = unchecked((byte)(value >> 8));
                checker[mapping.Offset + 1] = unchecked((byte)value);
                break;
        }

        Recovered_WritePendingPair(checker, unchecked((ushort)selector), unchecked((ushort)value));
        return 1;
    }

    private static void Recovered_WritePendingPair(Span<byte> checker, ushort type, ushort value)
    {
        // Each original logical storage point reads the true pending BYTE.
        // No int alias, saved count followed by copyback, pair-layout dependency,
        // observer, rollback or delayed state commit is present in this path.
        BinaryPrimitives.WriteUInt16LittleEndian(checker[(0x1a8 + 4 * checker[0x1bc])..], type);
        BinaryPrimitives.WriteUInt16LittleEndian(checker[(0x1aa + 4 * checker[0x1bc])..], value);
        checker[0x1bc] = unchecked((byte)(checker[0x1bc] + 1));
    }

    private static void New_ValidateChecker(Span<byte> checker)
    {
        if (checker.Length != CheckerDataViewBytes)
            throw new ArgumentException("NEW safety guard: checker view must be exactly 0x1c0 bytes.", nameof(checker));
        if (checker[0x1bc] > PendingCapacity)
            throw new InvalidOperationException("NEW safety guard: raw pending count must be in 0..5.");
    }
}
