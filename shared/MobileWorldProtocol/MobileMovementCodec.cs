namespace Jianxia2.MobileWorldProtocol;

public sealed record MobileSpeedSettings(uint SpeedEpoch, uint AckKey, float Speed);
public sealed record MobileSpeedAcknowledgment(uint SpeedEpoch, uint AckKey);
public sealed record MobileWalkRequest(uint SpeedEpoch, Vector3f Position, Vector3f Direction,
    Vector3f Target, float KeepDistance, uint PathIndex, IReadOnlyList<Vector3f> Points);
// Source GameSession.SendHeroMovePathStop names this bit isKeepServerMoving.
// It is not an OffMesh marker; one OffMesh traversal happens to pass true.
public sealed record MobileStopRequest(uint SpeedEpoch, Vector3f Position, Vector3f Direction, bool IsKeepServerMoving);
public sealed record MobileStopNotification(ObjGuid HeroGuid, uint SpeedEpoch, Vector3f Position, Vector3f Direction);

// Exact jian2Code byte layouts. Limits below are NEW bounded parsing policy.
public static partial class MobileWorldCodec
{
    public const int MaximumMovementPoints = 4096;
    private static void MovementVector(Vector3f p)
    {
        if (!float.IsFinite(p.X) || !float.IsFinite(p.Y) || !float.IsFinite(p.Z))
            throw new ProtocolException("Nonfinite movement vector.");
    }
    private static void Speed(float speed)
    { if (!float.IsFinite(speed) || speed <= 0) throw new ProtocolException("Invalid movement speed."); }
    private static MobileWalkRequest Walk(MobileWalkRequest value)
    {
        MovementVector(value.Position); MovementVector(value.Direction); MovementVector(value.Target);
        if (!float.IsFinite(value.KeepDistance) || value.KeepDistance < 0 || value.Points is null ||
            value.Points.Count > MaximumMovementPoints || value.PathIndex > MaximumMovementPoints ||
            (ulong)value.PathIndex + (uint)value.Points.Count > MaximumMovementPoints)
            throw new ProtocolException("Invalid bounded movement path.");
        foreach (var point in value.Points) MovementVector(point);
        return value;
    }
    public static Packet EncodeSpeedSettings(MobileSpeedSettings v, ProtocolLimits? limits = null) => Encode(56, w =>
    { Speed(v.Speed); w.U32(v.SpeedEpoch); w.U32(v.AckKey); w.F32(v.Speed); }, limits);
    public static MobileSpeedSettings DecodeSpeedSettings(Packet p, ProtocolLimits? limits = null) => Decode(p, 56, r =>
    { var v = new MobileSpeedSettings(r.U32(), r.U32(), r.F32()); Speed(v.Speed); return v; }, limits);
    public static Packet EncodeSpeedAcknowledgment(MobileSpeedAcknowledgment v, ProtocolLimits? limits = null) =>
        Encode(57, w => { w.U32(v.SpeedEpoch); w.U32(v.AckKey); }, limits);
    public static MobileSpeedAcknowledgment DecodeSpeedAcknowledgment(Packet p, ProtocolLimits? limits = null) =>
        Decode(p, 57, r => new MobileSpeedAcknowledgment(r.U32(), r.U32()), limits);
    public static Packet EncodeWalkRequest(MobileWalkRequest v, ProtocolLimits? limits = null) => Encode(47, w =>
    {
        Walk(v); w.CheckCount(v.Points.Count); w.U32(v.SpeedEpoch); w.Vec3(v.Position); w.Vec3(v.Direction);
        w.Vec3(v.Target); w.F32(v.KeepDistance); w.U32(v.PathIndex); w.U32((uint)v.Points.Count);
        foreach (var point in v.Points) w.Vec3(point);
    }, limits);
    public static MobileWalkRequest DecodeWalkRequest(Packet p, ProtocolLimits? limits = null) => Decode(p, 47, r =>
    {
        uint epoch = r.U32(); var position = r.Vec3(); var direction = r.Vec3(); var target = r.Vec3();
        float keep = r.F32(); uint index = r.U32(); int count = r.Count(r.U32(), 12);
        if (count > MaximumMovementPoints) throw new ProtocolException("Movement point limit.");
        var points = new Vector3f[count]; for (int i = 0; i < count; i++) points[i] = r.Vec3();
        return Walk(new(epoch, position, direction, target, keep, index, Array.AsReadOnly(points)));
    }, limits);
    public static Packet EncodeStopRequest(MobileStopRequest v, ProtocolLimits? limits = null) => Encode(49, w =>
    { MovementVector(v.Position); MovementVector(v.Direction); w.U32(v.SpeedEpoch); w.Vec3(v.Position); w.Vec3(v.Direction); w.Bool(v.IsKeepServerMoving); }, limits);
    public static MobileStopRequest DecodeStopRequest(Packet p, ProtocolLimits? limits = null) => Decode(p, 49, r =>
    { var v = new MobileStopRequest(r.U32(), r.Vec3(), r.Vec3(), r.Bool()); MovementVector(v.Position); MovementVector(v.Direction); return v; }, limits);
    public static Packet EncodeStopNotification(MobileStopNotification v, ProtocolLimits? limits = null) => Encode(49, w =>
    { MovementVector(v.Position); MovementVector(v.Direction); w.Guid(v.HeroGuid); w.U32(v.SpeedEpoch); w.Vec3(v.Position); w.Vec3(v.Direction); }, limits);
    public static MobileStopNotification DecodeStopNotification(Packet p, ProtocolLimits? limits = null) => Decode(p, 49, r =>
    { var v = new MobileStopNotification(r.Guid(), r.U32(), r.Vec3(), r.Vec3()); MovementVector(v.Position); MovementVector(v.Direction); return v; }, limits);
}
