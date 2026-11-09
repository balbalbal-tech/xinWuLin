namespace Jianxia2.SourceComponents;

public interface IMissileSuccessorObject { int ReadDword(int offset); }
public interface IMissileSuccessorSkill : IMissileSuccessorObject
{
    // Address is skill + baseOffset + signed(level) * 0x160. No level clamp.
    int ReadLevelDword(int level, int baseOffset);
}
public interface IMissileSuccessorCalls
{
    int ReadMissileCapacity14();
    int ReadNpcCapacity08();
    IMissileSuccessorObject? LookupNpc4bb42e(int index);
    int Guid4b9eca(IMissileSuccessorObject npc);
    IMissileSuccessorSkill? LookupSkill6c0140(int id,int level,int zero,int minusOne);
    (int X,int Y) Position5d7ab4(IMissileSuccessorObject missile);
    int Emit6a3714(IMissileSuccessorSkill skill,int source,int level,int x,int y,int sourceKind,byte special);
    int Spawn6ab104(IMissileSuccessorSkill skill,int caster,int level,int x,int y);
}
public static class MissileSuccessorDispatch
{
    // Explicit observed objects and mandatory leaves, not a live pool/Host adapter.
    public static int Run6a3260(IMissileSuccessorSkill original,int stage,int level,
        IMissileSuccessorObject? missile,IMissileSuccessorCalls calls)
    {
        if(missile is null) return 0;
        if(missile.ReadDword(0x2c)<=0 || missile.ReadDword(0x2c)>=calls.ReadMissileCapacity14()
            || missile.ReadDword(0x4c)<=0 || missile.ReadDword(0x4c)>=calls.ReadNpcCapacity08()) return 0;
        var caster=calls.LookupNpc4bb42e(missile.ReadDword(0x4c));
        if(caster is null || calls.Guid4b9eca(caster)!=missile.ReadDword(0x50)
            || caster.ReadDword(0x74)!=missile.ReadDword(0x3c) || caster.ReadDword(0x7c)<0) return 0;
        int offset=stage switch {0=>0x1bc,1=>0x1b4,2=>0x1b8,_=>-1};
        if(offset<0) return 0;
        if(original.ReadLevelDword(level,offset)<=0 || original.ReadLevelDword(level,offset)>65535) return 0;
        int id=original.ReadLevelDword(level,offset);
        var next=calls.LookupSkill6c0140(id,level,0,-1);
        if(next is null) return 0;
        if(next.ReadDword(0x18)==1) return Emit(next,0);
        if(next.ReadDword(0x18)==0x16)
        {
            var p=calls.Position5d7ab4(missile);
            return calls.Spawn6ab104(next,missile.ReadDword(0x4c),level,p.X,p.Y);
        }
        if(next.ReadDword(0x18)==0x13) return Emit(next,1);
        return 1; // Native no-dispatch result, NOT successful generation or damage.

        int Emit(IMissileSuccessorSkill skill,byte special)
        {
            if(missile.ReadDword(0x54)>0)
            {
                int target=missile.ReadDword(0x54);
                return calls.Emit6a3714(skill,missile.ReadDword(0x2c),level,-1,target,2,special);
            }
            var p=calls.Position5d7ab4(missile);
            return calls.Emit6a3714(skill,missile.ReadDword(0x2c),level,p.X,p.Y,2,special);
        }
    }
}
