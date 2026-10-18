namespace Jianxia2.MobileWorldProtocol;

// Original C→S GameSession.SendHeroMovePathSync. This has no GUID prefix and
// must not be decoded as the S→C Player48 notification. Payload only: no live
// sender, accepted path index, movement proof or authority update is installed.
public sealed record MobileWalkSyncRequest(uint SpeedEpoch, Vector3f Position,
    Vector3f Direction, uint PathIndex);

public static partial class MobileWorldCodec
{
    private static MobileWalkSyncRequest WalkSyncRequest(MobileWalkSyncRequest value)
    {
        if (value is null) throw new ProtocolException("Missing path sync request.");
        MovementVector(value.Position); MovementVector(value.Direction);
        // This fixed-size original uint is not a list count or allocation size.
        // Route/epoch admission belongs to a future explicit server contract.
        return value;
    }
    public static Packet EncodeWalkSyncRequest(MobileWalkSyncRequest value, ProtocolLimits? limits = null) => Encode(48, w =>
    {
        WalkSyncRequest(value); w.U32(value.SpeedEpoch); w.Vec3(value.Position);
        w.Vec3(value.Direction); w.U32(value.PathIndex);
    }, limits);
    public static MobileWalkSyncRequest DecodeWalkSyncRequest(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 48, r =>
        WalkSyncRequest(new(r.U32(), r.Vec3(), r.Vec3(), r.U32())), limits);
}
