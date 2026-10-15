namespace Jianxia2.MobileWorldProtocol;

public static partial class MobileWorldCodec
{
    /// <summary>
    /// Opcode34's signed result with no optional FormatArgs payload. Original
    /// HandleCharacterLoginResp passes a nonzero result and remaining packet to
    /// ShowErrorCode; that method explicitly permits an empty remainder.
    /// This finite contract does not encode formatted error arguments.
    /// </summary>
    public static Packet EncodeCharacterLoginResultWithoutArguments(int error, ProtocolLimits? limits = null)
        => Encode(34, w => w.I32(error), limits);

    /// <summary>Decode exactly the no-arguments result, including nonzero failures.</summary>
    public static int DecodeCharacterLoginResultWithoutArguments(Packet packet, ProtocolLimits? limits = null)
        => Decode(packet, 34, r => r.I32(), limits);
}
