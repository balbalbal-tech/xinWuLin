using Jianxia2.Server.GS.NativeSkill701;
namespace Jianxia2.Server.GS.Actors;

public readonly record struct NewNpc701AdmissionStep(uint SourcePc,string Operation,int Offset,int Width,ulong? Bits);
internal sealed record Original701CurrentAdmissionResult(bool Supported,uint BoundaryPc,string Detail,int? SourceReturnValue,
    int? MetadataType,int? EffectiveLevel,short? DefaultSkill);
public sealed partial class Recovered_NpcFreshConstruction
{
    // Only the real held consumer may call this bounded type0/nonPlayer path. It has
    // already popped command3. Source prefix writes survive every unsupported exit.
    internal Original701CurrentAdmissionResult NewAdmitHeldOriginal701(object owner,NewOwnedSkill701Cache cache,
        int id,int level,Action<NewNpc701AdmissionStep> mark)
    {
        NewAssertAuthority(owner);ArgumentNullException.ThrowIfNull(cache);ArgumentNullException.ThrowIfNull(mark);
        if(!NewHasInstalledOriginal701(owner)||id!=701||level!=2||CurrentKindAt15c!=0)
            throw new InvalidOperationException("Actual installed native NPC701/L2 admission owner required.");
        int? type=null,effective=null;short? defaultSkill=null;
        Original701CurrentAdmissionResult Stop(uint pc,string why)=>new(false,pc,why,null,type,effective,defaultSkill);
        bool Read(uint pc,int offset,int width,out ulong value)
        {
            if(!NewTryReadScalar(owner,offset,width,out value))return false;
            mark(new(pc,"Read",offset,width,value));return true;
        }
        void Write(uint pc,int offset,int width,ulong bits)
        {
            NewFiniteScalar(owner,offset,width,bits);mark(new(pc,"AdmissionWrite",offset,width,bits));
            if(!NewTryReadScalar(owner,offset,width,out var current)||current!=bits)
                throw new InvalidOperationException("Actual admission write lost held-root view agreement.");
        }
        Write(0x5bfcde,0x1394,2,0);Write(0x5bfcee,0x1396,1,0);
        if(!cache.NewTryReadOriginalType(id,out int index,out int found))return Stop(0x5bfd12,"Original metadata lookup outside owned finite manager.");
        type=found;mark(new(0x5bfd12,"OriginalTypeLookup",index,4,unchecked((uint)found)));
        if(found!=0)return Stop(0x5bfd30,"Only the original701 type0 admission branch is recovered.");
        if(!Read(0x5bfd81,0x138,4,out var flags))return Stop(0x5bfd81,"Unknown actual Player classification flags.");
        if((flags&0x200)!=0)return Stop(0x5bfd93,"Non-null Player restrictions remain unsupported after original resets.");
        var child=child14d8??throw new InvalidOperationException("Missing actual owned skill child.");
        var map=child.NewReadOriginal701Map();
        if(map.Count!=1||map.Slot!=1||map.Entry is null||
            !new[]{0x10,0x18,0x20}.All(o=>currentReferences.TryGetValue(0x14d8+0x248+o,out var e)&&ReferenceEquals(e,map.Entry))||
            ReadKnownDword(0x14d8)!=(uint)CurrentIndexAt0c||ReadKnownDword(0x14d8+0x34+8*map.Slot)!=(uint)id)
            throw new InvalidOperationException("Same actual14d8 map/slot/root owner required.");
        mark(new(0x5bfee8,"ExistingOriginalMapSlot",0x14d8+0x248,4,unchecked((uint)map.Slot)));
        //56d5ee existing slot>0; level>0;4f24e6(true) zero-extends effective byte.
        if(!Read(0x5bff18,0x14d8+0x39+8*map.Slot,1,out var actualEffective))return Stop(0x5bff18,"Unknown actual effective slot level.");
        effective=(int)actualEffective;
        if(map.Slot<=0||level<=0||effective.Value<level)return Stop(0x5bff39,"Original admission fallback/default-current branch remains unsupported.");
        for(int i=0;i<4;i++)
        {
            if(!Read(0x5c009c,0x1c0+4*(0x145+i),4,out var first))return Stop(0x5c009c,"Unknown actual replacement selector attribute.");
            if(!Read(0x5c00c2,0x1c0+4*(0x149+i),4,out var second))return Stop(0x5c00c2,"Unknown actual replacement result attribute.");
            uint a=unchecked((uint)first),b=unchecked((uint)second);
            if(a!=0&&b!=0&&((a&0xffff)==(uint)id||(a>>16)==(uint)id))
                return Stop(0x5c00f4,"Matched original replacement-skill branch remains unsupported; resets are retained.");
        }
        //5d7150(0) reads child+4 signed SHORT. This is not the installed map slot1 ID.
        //Its known zero was produced by6b2b1c memset(14d8+4,0,16); this path reads current bytes.
        if(!Read(0x5c0147,0x14d8+4,2,out var rawDefault))return Stop(0x5c0147,"Unknown actual child default skill.");
        defaultSkill=unchecked((short)rawDefault);
        if(defaultSkill!=0)return Stop(0x5c0164,"Type0/nonzero default skill requires unrecovered Player branch.");
        //No matched replacement; actual type0 skips4/12/13/11 and reaches5c0f57.
        Write(0x5c0f66,0x1388,2,unchecked((ushort)id));Write(0x5c0f7c,0x138a,1,unchecked((byte)level));
        //The actual flags138 path left local Player null;5c0f8a skips anti-bot callback.
        mark(new(0x5c0faa,"AdmissionReturned1",-1,0,1));
        return new(true,0x5c0faa,"Original type0/current-skill admission returned1.",1,type,effective,defaultSkill);
    }
}
