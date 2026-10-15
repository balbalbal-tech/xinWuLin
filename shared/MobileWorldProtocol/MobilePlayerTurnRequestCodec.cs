namespace Jianxia2.MobileWorldProtocol;

// Original C2S51, GameSession.SendPlayerTurn: U32 speed instance then mesh-local yaw.
// This is distinct from S2C51's GUID + ignored U32 + yaw layout.
public sealed record PlayerTurnRequest(uint SpeedSyncInstance, float AngleY);
public static partial class MobileWorldCodec
{
    private static PlayerTurnRequest ValidatePlayerTurnRequest(PlayerTurnRequest value)
    {
        if (!float.IsFinite(value.AngleY)) throw new ProtocolException("Nonfinite Player turn request angle.");
        return value;
    }
    public static PlayerTurnRequest DecodePlayerTurnRequest(Packet packet, ProtocolLimits? limits = null) =>
        Decode(packet, 51, r => ValidatePlayerTurnRequest(new(r.U32(), r.F32())), limits);
    public static Packet EncodePlayerTurnRequest(PlayerTurnRequest value, ProtocolLimits? limits = null) =>
        Encode(51, w => { ValidatePlayerTurnRequest(value); w.U32(value.SpeedSyncInstance); w.F32(value.AngleY); }, limits);
}
