using System.Buffers.Binary;
namespace Jianxia2.MobileWorldProtocol;

public sealed record LifeSkillInfoRequest(uint QueryType, ulong Sequence);
public sealed record MobileLifeSkillRecord(uint SkillId, uint Experience, uint Grade);

public static partial class MobileWorldCodec
{
    // Original standalone QueryLifeSkillInfo, not the combined page query30.
    public static Packet EncodeLifeSkillInfoRequest(LifeSkillInfoRequest value, ProtocolLimits? limits = null)
    {
        if(value.QueryType!=4)throw new ProtocolException("Life skill query is outside SkillInfo4 domain.");
        return Encode(603,w=>{w.U32(value.QueryType);w.U64(value.Sequence);},limits);
    }
    public static LifeSkillInfoRequest DecodeLifeSkillInfoRequest(Packet packet, ProtocolLimits? limits = null)
    {
        var value=Decode(packet,603,r=>new LifeSkillInfoRequest(r.U32(),r.U64()),limits);
        if(value.QueryType!=4)throw new ProtocolException("Life skill query is outside SkillInfo4 domain.");
        return value;
    }
    public static IReadOnlyList<MobileLifeSkillRecord> DecodeLifeSkillInfoBody(byte[] body, ProtocolLimits? limits = null)
    {
        ArgumentNullException.ThrowIfNull(body);limits??=ProtocolLimits.Default;limits.Validate();
        if(body.Length<4||body.Length+13L>limits.MaxPayloadBytes)throw new ProtocolException("Life skill body length.");
        uint count=BinaryPrimitives.ReadUInt32LittleEndian(body);
        if(count>limits.MaxCollectionCount||(ulong)body.Length!=4UL+12UL*count)throw new ProtocolException("Life skill count or trailing bytes.");
        var records=new MobileLifeSkillRecord[(int)count];
        for(int i=0;i<records.Length;i++)
        {
            var row=body.AsSpan(4+i*12,12);
            records[i]=new(BinaryPrimitives.ReadUInt32LittleEndian(row),BinaryPrimitives.ReadUInt32LittleEndian(row[4..]),BinaryPrimitives.ReadUInt32LittleEndian(row[8..]));
        }
        return Array.AsReadOnly(records);
    }
    public static Packet EncodeLifeSkillInfoResponse(IReadOnlyList<MobileLifeSkillRecord> records,ulong sequence,ProtocolLimits? limits=null)
    {
        ArgumentNullException.ThrowIfNull(records);limits??=ProtocolLimits.Default;limits.Validate();
        if(records.Count>limits.MaxCollectionCount||4L+12L*records.Count+13>limits.MaxPayloadBytes)throw new ProtocolException("Life skill response exceeds safety bound.");
        byte[] body=new byte[checked(4+12*records.Count)];BinaryPrimitives.WriteUInt32LittleEndian(body,(uint)records.Count);
        for(int i=0;i<records.Count;i++)
        {
            var row=body.AsSpan(4+i*12,12);var value=records[i]??throw new ProtocolException("Missing life skill row.");
            BinaryPrimitives.WriteUInt32LittleEndian(row,value.SkillId);BinaryPrimitives.WriteUInt32LittleEndian(row[4..],value.Experience);BinaryPrimitives.WriteUInt32LittleEndian(row[8..],value.Grade);
        }
        return EncodeRpcResponse(new(body,sequence,0,true),limits);
    }
}
