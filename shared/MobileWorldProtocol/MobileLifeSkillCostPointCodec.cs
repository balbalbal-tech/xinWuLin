using System.Buffers.Binary;

namespace Jianxia2.MobileWorldProtocol;

public sealed record LifeSkillCostPointRequest(ulong Sequence);
public sealed record MobileLifeSkillCostPointInfo(
    uint DailyAddedJingLi, uint DailyAddedQiLi, uint ItemAddedJingLi, uint ItemAddedQiLi,
    ulong NextRecoverTime);

public static partial class MobileWorldCodec
{
    // Original standalone 603 cost-point mask 2, separate from SkillInfo4 and query30.
    // These codecs do not send requests or grant crafting/gathering/claim permissions.
    public static Packet EncodeLifeSkillCostPointRequest(LifeSkillCostPointRequest value,
        ProtocolLimits? limits = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return Encode(603, w => { w.U32(2); w.U64(value.Sequence); }, limits);
    }

    public static LifeSkillCostPointRequest DecodeLifeSkillCostPointRequest(Packet packet,
        ProtocolLimits? limits = null) =>
        Decode(packet, 603, r =>
        {
            if (r.U32() != 2) throw new ProtocolException("Life skill query is outside CostPoint2 domain.");
            return new LifeSkillCostPointRequest(r.U64());
        }, limits);

    // Four original uint counters plus an opaque ulong. Its time unit and server meaning
    // are not inferred here. RPC error/EOF/ownership and freshness belong to the caller.
    public static MobileLifeSkillCostPointInfo DecodeLifeSkillCostPointInfoBody(byte[] body,
        ProtocolLimits? limits = null)
    {
        ArgumentNullException.ThrowIfNull(body);
        limits ??= ProtocolLimits.Default;
        limits.Validate();
        if (body.Length != 24 || body.Length + 13L > limits.MaxPayloadBytes)
            throw new ProtocolException("Life skill cost-point body length or safety bound.");
        return new(
            BinaryPrimitives.ReadUInt32LittleEndian(body),
            BinaryPrimitives.ReadUInt32LittleEndian(body.AsSpan(4)),
            BinaryPrimitives.ReadUInt32LittleEndian(body.AsSpan(8)),
            BinaryPrimitives.ReadUInt32LittleEndian(body.AsSpan(12)),
            BinaryPrimitives.ReadUInt64LittleEndian(body.AsSpan(16)));
    }
}
