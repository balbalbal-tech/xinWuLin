namespace Jianxia2.MobileWorldProtocol;

// Original63: complete GUID + Vec3 direction. The consumer projects onto XZ.
public sealed record ObjectFaceMessage(ObjGuid Guid, Vector3f Direction);
public static partial class MobileWorldCodec
{
    private static ObjectFaceMessage ValidateObjectFace(ObjectFaceMessage value)
    {
        MovementVector(value.Direction); // NEW finite-only input admission; zero and vertical are valid.
        return value;
    }
    public static ObjectFaceMessage DecodeObjectFace(Packet packet, ProtocolLimits? limits = null) =>
        Decode(packet, 63, r => ValidateObjectFace(new(r.Guid(), r.Vec3())), limits);
    public static Packet EncodeObjectFace(ObjectFaceMessage value, ProtocolLimits? limits = null) =>
        Encode(63, w => { ValidateObjectFace(value); w.Guid(value.Guid); w.Vec3(value.Direction); }, limits);
}
