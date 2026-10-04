using System.Buffers.Binary;

namespace Jianxia2.Server.GS;

/// <summary>Two scalar transport states only. No authentication/setup authority.</summary>
public readonly record struct Recovered_SetupStatePair(uint Outgoing, uint Incoming);

/// <summary>
/// Source mode-0 arithmetic and bounded same-ELF field consumption only. No Recv,
/// security-wrapper construction, KSG payload decoder or original setup completion.
/// </summary>
public static class Recovered_Mode0SetupFields
{
    public const int SourcePayloadBytes = 42;
    public static uint Recovered_StateStep(uint value) => unchecked(value * 0x343fdU + 0x269ec3U);
    private static uint SwapOuterBytes(uint value) => (value >> 24) | (value << 24) | (value & 0x00ffff00U);
    internal static uint Encode(uint value) => unchecked(~SwapOuterBytes(value) + 0x2e6d2399U) ^ 0x2e6d23cfU;
    internal static uint Decode(uint value) => SwapOuterBytes(~unchecked((value ^ 0x2e6d23cfU) - 0x2e6d2399U));

    public static bool Recovered_TryProjectPeerFields(ReadOnlySpan<byte> payload, out Recovered_SetupStatePair peerStates)
    {
        peerStates = default; // NEW out API default on refusal; original wrapper returns null.
        if (payload.Length != SourcePayloadBytes || payload[0] != 0x20 || payload[1] != 0) return false;
        peerStates = new(Decode(BinaryPrimitives.ReadUInt32LittleEndian(payload[8..12])),
            Decode(BinaryPrimitives.ReadUInt32LittleEndian(payload[17..21])));
        return true;
    }
}
