using Jianxia2.Server.GS.NativeSkill701;
namespace Jianxia2.Server.GS.Actors;

internal readonly record struct Original701SourceResult(bool Supported,uint BoundaryPc,int Value,string Detail);
public readonly record struct NewCurrentNpcSkill701(short SkillId,sbyte Level);
public sealed partial class Recovered_NpcFreshConstruction
{
    internal bool NewHasInstalledOriginal701(object owner)
    {NewAssertAuthority(owner);return newSkill701Installed&&newSkill701View?.IsAlive==true&&child14d8?.NewReadOriginal701Map() is{Count:1,Slot:1};}
    internal NewCurrentNpcSkill701 NewReadCurrentOriginal701(object owner)
    {
        NewAssertAuthority(owner);
        if(!NewTryReadScalar(owner,0x1390,2,out var id)||!NewTryReadScalar(owner,0x1392,1,out var level))
            throw new NotSupportedException("Source current skill1390/1392 is unknown.");
        return new(unchecked((short)id),unchecked((sbyte)level)); //56d63c/56d652
    }
    internal bool NewSetSelectedOriginal701(object owner,int id,int level,List<NewNpcSkill701Write> trace)
    {
        NewAssertAuthority(owner);
        if(!NewHasInstalledOriginal701(owner)||id!=701||level!=2)throw new NotSupportedException("Only installed original701/L2 selection is supported.");
        //56d5ee: original operator[] returns the existing SAME map entry's slot.
        var m=child14d8!.NewReadOriginal701Map();if(m.Slot<=0||level<=0)return false;
        if(!NewTryReadScalar(owner,0x14d8+0x39+8*m.Slot,1,out ulong effective))throw new NotSupportedException("Unknown actual effective slot byte.");
        if((int)effective<level)return false; //4f2548 zero-extends ff to255;5c11b2 signed comparison.
        NewFiniteScalar(owner,0x1390,2,unchecked((ushort)id));trace.Add(new(0x5c11cd,0x1390,2,unchecked((ushort)id)));
        NewFiniteScalar(owner,0x1392,1,unchecked((byte)level));trace.Add(new(0x5c11dd,0x1392,1,unchecked((byte)level)));
        return true;
    }
    internal Original701SourceResult NewReadOriginal701Range(object owner,NewBorrowedSkill701 actualSkill)
    {
        NewAssertAuthority(owner);
        Original701SourceResult Stop(uint pc,string why)=>new(false,pc,0,why);
        if(!NewHasInstalledOriginal701(owner)||!ReferenceEquals(actualSkill,newSkill701View))return Stop(0x56d6ad,"Actual current owned-cache skill identity differs.");
        if(unchecked((int)ReadKnownDword(0xf00))<=0||ReadKnownDword(0xefc)==0)return new(true,0x56d7f6,0,"Original missing-target range returns0.");
        if(!NewTryReadScalar(owner,0x1c0+4*0x16e,4,out var modifier))return Stop(0x56d6f2,"Unknown actual range modifier16E.");
        if(modifier!=0)return Stop(0x56d704,"Nonzero range modifier16E is outside this finite branch.");
        //Actual KSkill address point1c228b0+20 ->6ab57e ->virtual18=6b1400.
        //selector3,level2 reads this+98+160*2+4*3 =364. No constant128 output.
        if(!actualSkill.NewTryReadKnownInt32(0x98+2*0x160+4*3,out int raw))return Stop(0x6b143a,"Unknown held KSkill range field.");
        //6ab5e5 ->cc214e ->cc2040(type1) chooses actual child1928+40.
        //Prove this same live root's empty map before the original null-root lookup.
        var h=child1928.HeaderAt40;int map=0x1928+0x40;
        if(h.RootAt10 is not null||h.CountAt28!=0||!ReferenceEquals(h.LeftAt18,h.HeaderAt08)||!ReferenceEquals(h.RightAt20,h.HeaderAt08)||
            !IsKnownNull(map+0x10)||!NewTryReadScalar(owner,map+0x28,8,out var count)||count!=0||
            !currentReferences.TryGetValue(map+0x18,out var left)||!ReferenceEquals(left,h.HeaderAt08)||
            !currentReferences.TryGetValue(map+0x20,out var right)||!ReferenceEquals(right,h.HeaderAt08))
            return Stop(0xcc2090,"Nonempty or inconsistent actual1928 modifier map remains unsupported.");
        //cc984e null root =>cc9872 skips nodes; find/end are same actual header.
        //cc20d7 returnsnull;cc21c4 preservesraw. No nonempty iterator is synthesized.
        return new(true,0x56d7f4,raw,"Actual empty source modifier map preserves the held original-script range.");
    }
}
