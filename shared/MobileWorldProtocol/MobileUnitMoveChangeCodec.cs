namespace Jianxia2.MobileWorldProtocol;

// Original218: GUID + I32 discriminator + F32 keep distance or Vec3 face position.
public sealed record UnitMoveChange(ObjGuid Guid, int Kind, float KeepDistance, Vector3f FacePosition);
public static partial class MobileWorldCodec
{
    private static UnitMoveChange ValidateMoveChange(UnitMoveChange value)
    {
        // NEW finite admission; original switch ignores unknown kinds.
        if (value.Kind == 0)
        {
            if (!float.IsFinite(value.KeepDistance) || value.KeepDistance < 0 || value.KeepDistance > 100000)
                throw new ProtocolException("Invalid move-change keep distance.");
        }
        else if (value.Kind == 1)
        {
            MovementVector(value.FacePosition);
            if (Math.Abs(value.FacePosition.X) > 100000 || Math.Abs(value.FacePosition.Z) > 100000 ||
                value.FacePosition.Y < 2147483648f && value.FacePosition.Y != 0)
                throw new ProtocolException("Move-change face outside bounded world.");
        }
        else throw new ProtocolException("Unsupported move-change kind.");
        return value;
    }
    public static UnitMoveChange DecodeUnitMoveChange(Packet packet, ProtocolLimits? limits = null) =>
        Decode(packet, 218, r =>
        {
            var guid = r.Guid(); int kind = r.I32();
            return ValidateMoveChange(kind switch
            {
                0 => new(guid, kind, r.F32(), default),
                1 => new(guid, kind, 0, r.Vec3()),
                _ => throw new ProtocolException("Unsupported move-change kind.")
            });
        }, limits);
    public static Packet EncodeUnitMoveChange(UnitMoveChange value, ProtocolLimits? limits = null) =>
        Encode(218, w =>
        {
            ValidateMoveChange(value); w.Guid(value.Guid); w.I32(value.Kind);
            if (value.Kind == 0) w.F32(value.KeepDistance); else w.Vec3(value.FacePosition);
        }, limits);
}
