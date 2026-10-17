namespace Jianxia2.MobileWorldProtocol;

// Original mobile layouts; GS35 -> mobile11069 is an explicit NEW practice mapping.
public sealed record MobileSpellCastRequest(int SpellId,uint SpellSerial,ObjGuid Target,Vector3f TargetPosition,uint SpeedEpoch,Vector3f Position,Vector3f Direction);
public sealed record MobileSpellCastResponse(uint SpellSerial,ulong InstanceId,int Error);
public sealed record MobileSpellStage(ObjGuid Caster,Vector3f Position,Vector3f Direction,ulong InstanceId,uint SpellId,uint Level,ObjGuid Target,Vector3f TargetPosition,uint SpellSerial,int Flags,uint AnimationTime,int SubSkillId,float CastSpeed);
public sealed record MobileUnitHurt(ObjGuid Target,ObjGuid Attacker,int AttackResult,long Damage,long FinalHp,uint SpellId);
public static partial class MobileWorldCodec
{
    public static Packet EncodeSpellCastRequest(MobileSpellCastRequest v,ProtocolLimits? limits=null)=>Encode(187,w=>{MovementVector(v.Position);MovementVector(v.TargetPosition);MovementVector(v.Direction);w.I32(v.SpellId);w.U32(v.SpellSerial);w.Guid(v.Target);w.Vec3(v.TargetPosition);w.U32(v.SpeedEpoch);w.Vec3(v.Position);w.Vec3(v.Direction);},limits);
    public static MobileSpellCastRequest DecodeSpellCastRequest(Packet p,ProtocolLimits? limits=null)=>Decode(p,187,r=>{var v=new MobileSpellCastRequest(r.I32(),r.U32(),r.Guid(),r.Vec3(),r.U32(),r.Vec3(),r.Vec3());MovementVector(v.Position);MovementVector(v.TargetPosition);MovementVector(v.Direction);return v;},limits);
    public static Packet EncodeSpellCastResponse(MobileSpellCastResponse v,ProtocolLimits? limits=null)=>Encode(188,w=>{w.U32(v.SpellSerial);w.U64(v.InstanceId);w.I32(v.Error);},limits);
    public static MobileSpellCastResponse DecodeSpellCastResponse(Packet p,ProtocolLimits? limits=null)=>Decode(p,188,r=>new MobileSpellCastResponse(r.U32(),r.U64(),r.I32()),limits);
    public static Packet EncodeSpellStage(ushort opcode,MobileSpellStage v,ProtocolLimits? limits=null)
    {if(opcode is not (193 or 194 or 195))throw new ProtocolException("spell_stage_domain");return Encode(opcode,w=>{MovementVector(v.Position);MovementVector(v.Direction);MovementVector(v.TargetPosition);if(!float.IsFinite(v.CastSpeed))throw new ProtocolException("cast_speed");w.Guid(v.Caster);w.Vec3(v.Position);w.Vec3(v.Direction);w.U64(v.InstanceId);w.U32(v.SpellId);w.U32(v.Level);w.Guid(v.Target);w.Vec3(v.TargetPosition);w.U32(v.SpellSerial);w.I32(v.Flags);w.U32(v.AnimationTime);w.I32(v.SubSkillId);w.F32(v.CastSpeed);},limits);}
    public static MobileSpellStage DecodeSpellStage(Packet p,ProtocolLimits? limits=null)
    {if(p.Opcode is not (193 or 194 or 195))throw new ProtocolException("spell_stage_domain");return Decode(p,p.Opcode,r=>{var v=new MobileSpellStage(r.Guid(),r.Vec3(),r.Vec3(),r.U64(),r.U32(),r.U32(),r.Guid(),r.Vec3(),r.U32(),r.I32(),r.U32(),r.I32(),r.F32());MovementVector(v.Position);MovementVector(v.Direction);MovementVector(v.TargetPosition);if(!float.IsFinite(v.CastSpeed))throw new ProtocolException("cast_speed");return v;},limits);}
    public static Packet EncodeUnitHurt(MobileUnitHurt v,ProtocolLimits? limits=null)=>Encode(176,w=>{w.Guid(v.Target);w.Guid(v.Attacker);w.I32(v.AttackResult);w.I64(v.Damage);w.I64(v.FinalHp);w.U32(v.SpellId);},limits);
    public static MobileUnitHurt DecodeUnitHurt(Packet p,ProtocolLimits? limits=null)=>Decode(p,176,r=>new MobileUnitHurt(r.Guid(),r.Guid(),r.I32(),r.I64(),r.I64(),r.U32()),limits);
}
