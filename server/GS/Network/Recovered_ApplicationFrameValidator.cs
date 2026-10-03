using System.Buffers.Binary;

namespace Jianxia2.Server.GS;

// New managed result types. Names are descriptive, not claimed original GS symbols.
public enum Recovered_FrameError
{
    None,
    EmptyPacket,
    OpcodeOutOfRange,
    TruncatedVariableHeader,
    VariableLengthBelowHeader,
    VariableLengthOverflow,
    LengthMismatch
}

public readonly record struct Recovered_FrameValidation(
    Recovered_FrameError Error,
    int? ExpectedLength,
    bool NewSafetyGuard)
{
    public bool IsValid => Error == Recovered_FrameError.None;
}

/// <summary>
/// Bounded reconstruction of the application-length check at GS VA 0x67b834.
/// The original method/class name is not recovered. This is not TCP framing,
/// encryption, a session check, a gameplay decoder or the Unity/Godot protocol.
/// </summary>
public static class Recovered_ApplicationFrameValidator
{
    public const byte MinimumOpcode = 0x20;
    public const byte MaximumOpcode = 0x73;
    public const ulong OriginalValidatorAddress = 0x67b834;

    /// <summary>
    /// Exact ushort truncation at 0x67b89a..0x67b8a0. Pure evidence arithmetic:
    /// 65535 + 1 wraps to 0. This method does not validate or accept a packet.
    /// </summary>
    public static ushort Recovered_LegacyVariableLength(ushort encodedLength)
        => unchecked((ushort)(encodedLength + 1));

    /// <summary>
    /// The supplied span is exactly ONE already-delimited application frame.
    /// Read only within the span. Empty/truncated headers and unrepresentable
    /// variable lengths fail closed under explicit NEW safety guards.
    /// </summary>
    public static Recovered_FrameValidation Recovered_Validate(ReadOnlySpan<byte> packet)
    {
        // The original code dereferences packet[0] before checking passed length.
        // Reproducing that unsafe read is deliberately not part of this port.
        if (packet.IsEmpty) return new(Recovered_FrameError.EmptyPacket, null, true);
        byte opcode = packet[0];
        if (opcode < MinimumOpcode || opcode > MaximumOpcode)
            return new(Recovered_FrameError.OpcodeOutOfRange, null, false);

        int size = Recovered_ProtocolCatalog.g_nProtocolSize[opcode - 0x1f];
        if (size != -1)
            return new(packet.Length == size ? Recovered_FrameError.None : Recovered_FrameError.LengthMismatch, size, false);

        // The old pointer-based function could read beyond a short received frame.
        if (packet.Length < 3) return new(Recovered_FrameError.TruncatedVariableHeader, null, true);
        ushort field = BinaryPrimitives.ReadUInt16LittleEndian(packet.Slice(1, 2));
        ushort legacyExpected = Recovered_LegacyVariableLength(field);
        if (field == ushort.MaxValue)
            return new(Recovered_FrameError.VariableLengthOverflow, legacyExpected, true);
        if (legacyExpected < 3)
            return new(Recovered_FrameError.VariableLengthBelowHeader, legacyExpected, true);
        return new(packet.Length == legacyExpected ? Recovered_FrameError.None : Recovered_FrameError.LengthMismatch, legacyExpected, false);
    }
}
