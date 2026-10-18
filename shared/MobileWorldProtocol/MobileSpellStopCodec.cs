namespace Jianxia2.MobileWorldProtocol;

// Original mobile197 has twelve fields, not the stage193/194/195 tail.
public sealed record MobileSpellStop(ObjGuid Caster,Vector3f Position,Vector3f Direction,ulong InstanceId,
    uint SpellId,uint Level,ObjGuid Target,Vector3f TargetPosition,uint SpellSerial,int Flags,bool IsCanceled,int InterruptBy);
public static partial class MobileWorldCodec
{
    private static void ValidateSpellStop(MobileSpellStop v)
    {
        MovementVector(v.Position);MovementVector(v.Direction);MovementVector(v.TargetPosition);
        if(v.InterruptBy is <0 or >5)throw new ProtocolException("spell_interrupt_domain");
    }
    public static Packet EncodeSpellStop(MobileSpellStop v,ProtocolLimits? limits=null)
    {
        ValidateSpellStop(v);
        return Encode(197,w=>{w.Guid(v.Caster);w.Vec3(v.Position);w.Vec3(v.Direction);w.U64(v.InstanceId);
            w.U32(v.SpellId);w.U32(v.Level);w.Guid(v.Target);w.Vec3(v.TargetPosition);w.U32(v.SpellSerial);
            w.I32(v.Flags);w.Bool(v.IsCanceled);w.I32(v.InterruptBy);},limits);
    }
    public static MobileSpellStop DecodeSpellStop(Packet p,ProtocolLimits? limits=null)
        =>Decode(p,197,r=>{var v=new MobileSpellStop(r.Guid(),r.Vec3(),r.Vec3(),r.U64(),r.U32(),r.U32(),
            r.Guid(),r.Vec3(),r.U32(),r.I32(),r.Bool(),r.I32());ValidateSpellStop(v);return v;},limits);
}
