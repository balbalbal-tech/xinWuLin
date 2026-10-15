namespace Jianxia2.MobileWorldProtocol;

// Original51: complete GUID, read-and-discard U32, immediate world yaw in degrees.
public sealed record PlayerTurnMessage(ObjGuid Guid, uint IgnoredU32, float AngleY);
public static partial class MobileWorldCodec
{
    private static PlayerTurnMessage ValidatePlayerTurn(PlayerTurnMessage value)
    {
        if (!float.IsFinite(value.AngleY)) throw new ProtocolException("Nonfinite Player turn angle.");
        return value;
    }
    public static PlayerTurnMessage DecodePlayerTurn(Packet packet, ProtocolLimits? limits = null) =>
        Decode(packet, 51, r => ValidatePlayerTurn(new(r.Guid(), r.U32(), r.F32())), limits);
    public static Packet EncodePlayerTurn(PlayerTurnMessage value, ProtocolLimits? limits = null) =>
        Encode(51, w => { ValidatePlayerTurn(value); w.Guid(value.Guid); w.U32(value.IgnoredU32); w.F32(value.AngleY); }, limits);
}
