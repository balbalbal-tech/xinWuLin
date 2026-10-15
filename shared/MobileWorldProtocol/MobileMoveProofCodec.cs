namespace Jianxia2.MobileWorldProtocol;

public sealed record MobileMovementFragment(Vector3f Position, Vector3f Direction, float CostSeconds);
public sealed record MobileMovementProof(float TotalCostSeconds, float MoveSpeed, uint SpeedEpoch,
    IReadOnlyList<MobileMovementFragment> Fragments);

public static partial class MobileWorldCodec
{
    // NEW safety bound; source sends a nonempty frame batch with no wire count.
    public const int MaximumMovementProofFragments = 256;
    private static void ProofScalar(float value)
    { if (!float.IsFinite(value) || value < 0) throw new ProtocolException("Invalid bounded movement proof scalar."); }
    private static void ProofFragment(MobileMovementFragment value)
    {
        if (value is null) throw new ProtocolException("Missing movement fragment.");
        MovementVector(value.Position); MovementVector(value.Direction); ProofScalar(value.CostSeconds);
    }
    public static Packet EncodeMovementProof(MobileMovementProof value, ProtocolLimits? limits = null) => Encode(54, w =>
    {
        if (value is null || value.Fragments is null || value.Fragments.Count is < 1 or > MaximumMovementProofFragments)
            throw new ProtocolException("Movement proof fragment limit.");
        ProofScalar(value.TotalCostSeconds); ProofScalar(value.MoveSpeed); w.CheckCount(value.Fragments.Count);
        w.F32(value.TotalCostSeconds); w.F32(value.MoveSpeed); w.U32(value.SpeedEpoch);
        foreach (var fragment in value.Fragments)
        { ProofFragment(fragment); w.Vec3(fragment.Position); w.Vec3(fragment.Direction); w.F32(fragment.CostSeconds); }
    }, limits);
    public static MobileMovementProof DecodeMovementProof(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 54, r =>
    {
        float total=r.F32(), speed=r.F32(); uint epoch=r.U32();
        ProofScalar(total); ProofScalar(speed);
        if (r.Remaining % 28 != 0 || r.Remaining / 28 is < 1 or > MaximumMovementProofFragments)
            throw new ProtocolException("Movement proof must contain complete nonempty fragments.");
        int count=r.Count((uint)(r.Remaining/28),28);
        var fragments=new MobileMovementFragment[count];
        for(int i=0;i<count;i++)
        { var fragment=new MobileMovementFragment(r.Vec3(),r.Vec3(),r.F32()); ProofFragment(fragment); fragments[i]=fragment; }
        return new MobileMovementProof(total,speed,epoch,Array.AsReadOnly(fragments));
    }, limits);
}
