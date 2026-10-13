using System.Buffers.Binary;

namespace Jianxia2.Server.GS.AttributePackets;

/// <summary>
/// Only the fully written application-message bytes of GS S2C 0x34.
/// Sources: 0x64c262 ordinary byte builder; 0x52f964 fixed cached subset builder.
/// No send/self/AOI, player lookup, slot advancement, pending drain, transport,
/// current-value getter, client mapping or network-success behavior is included.
/// This is separate from the existing incoming C2S application-frame validator.
/// </summary>
public static class Recovered_S2C34Encoder
{
    public const byte Opcode = 0x34;
    public const int CachedSubsetCount = 18;
    public const int CachedSubsetMessageBytes = 81;
    public const ulong OrdinarySourceAddress = 0x64c262;
    public const ulong CachedSubsetSourceAddress = 0x52f964;

    // Original DWORD table at VA 0x1e95560, truncated to WORD by 0x52fa37.
    // This is cache INDEX order, not slot0's getter/check order.
    private static ReadOnlySpan<ushort> CachedSubsetTypes =>
    [0x1e, 0x1f, 0x2c, 0x20, 0x21, 0x22, 0x23, 0x50, 0x3c,
     0x54, 0x55, 0x45, 0x52, 0x64, 0x66, 0x67, 0x80, 0x81];

    /// <summary>
    /// Encodes only the caller-proven ordinary drain domain N=1..5 (0x52f8c1..8d2).
    /// 0x64c262 source byte SHA256:
    /// 1b26c75a8f91e078e544d2bbd0bbaa720dcf985f051575ca9edbc85c8eda0bbd.
    /// Returns a NEW owned managed byte array; input pairs remain unchanged.
    /// The N restriction/exception is an explicit supported-domain guard, not a
    /// recovered limit on all uses of opcode 0x34 or the entire native function.
    /// </summary>
    public static byte[] Recovered_EncodePending(
        uint rawNpcId,
        ReadOnlySpan<Recovered_RawAttributePair> pendingPairs)
    {
        int count = pendingPairs.Length;
        if (count is < 1 or > 5)
            throw new ArgumentOutOfRangeException(nameof(pendingPairs), "NEW supported-domain guard: ordinary drain N must be 1..5.");

        // Preserve 0x64c290..2a1's integer expression in its proven count domain.
        int length = ((count - 1) << 2) + 13;
        byte[] message = New_AllocateHeader(rawNpcId, length);
        for (int i = 0; i < count; i++)
            Recovered_WritePair(message.AsSpan(9 + 4 * i, 4), pendingPairs[i].RawType, pendingPairs[i].RawValue);
        return message;
    }

    /// <summary>
    /// Encodes eighteen existing checker WORDs at +0x17c+2*i in index order.
    /// 0x52fa53 reads cached WORDs directly: old/initial-zero values are valid.
    /// No current getter is accepted or called; this does not refresh the cache.
    /// 0x52f964 source byte SHA256:
    /// 9021098fcc09888295f862f93d63fc294b84824d8563bcf96c633638c901eb0b.
    /// NEW supported-domain guard requires exactly eighteen supplied cache WORDs.
    /// Native target/owner guards and callback return value are outside this encoder.
    /// </summary>
    public static byte[] Recovered_EncodeCachedSubset18(
        uint rawNpcId,
        ReadOnlySpan<ushort> cachedWordsAt0x17c)
    {
        if (cachedWordsAt0x17c.Length != CachedSubsetCount)
            throw new ArgumentException("NEW supported-domain guard: exactly eighteen cached WORDs are required.", nameof(cachedWordsAt0x17c));

        byte[] message = New_AllocateHeader(rawNpcId, CachedSubsetMessageBytes);
        for (int i = 0; i < CachedSubsetCount; i++)
            Recovered_WritePair(message.AsSpan(9 + 4 * i, 4), CachedSubsetTypes[i], cachedWordsAt0x17c[i]);
        return message;
    }

    private static byte[] New_AllocateHeader(uint rawNpcId, int length)
    {
        byte[] message = new byte[length];
        message[0] = Opcode;
        BinaryPrimitives.WriteUInt32LittleEndian(message.AsSpan(1, 4), (uint)(length - 1));
        BinaryPrimitives.WriteUInt32LittleEndian(message.AsSpan(5, 4), rawNpcId);
        return message;
    }

    private static void Recovered_WritePair(Span<byte> destination, ushort rawType, ushort rawValue)
    {
        BinaryPrimitives.WriteUInt16LittleEndian(destination[..2], rawType);
        BinaryPrimitives.WriteUInt16LittleEndian(destination[2..], rawValue);
    }
}
