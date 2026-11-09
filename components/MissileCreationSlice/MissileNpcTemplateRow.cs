namespace Jianxia2.SourceComponents;
public interface IMissileNpcEffectRows
{
    // Native addresses: skill+0x10a6c+4*level and skill+0x10ac0+0x5a0*level+0x48*index+field.
    int ReadCount(int level);
    int ReadRecordDword(int level,int index,int field);
}
public readonly record struct MissileNpcTemplateSelection(int PhysicalRow,byte[] Name32,uint NameKey);
public static class MissileNpcTemplateRow
{
    // Reached 6ab184 AFTER successful caster lookup. No allocation or world registration.
    public static MissileNpcTemplateSelection? ResolveReached6ab184(IMissileNpcEffectRows skill,int level,NpcTemplateRawTable table)
    {
        int physicalRow=0;
        for(int i=0;i<skill.ReadCount(level);i=unchecked(i+1))
        {
            if(skill.ReadRecordDword(level,i,0x3c)!=0x25b)continue;
            physicalRow=skill.ReadRecordDword(level,i,0x38);
            break; // First matching record wins, including an invalid/nonpositive row.
        }
        if(physicalRow<=0)return null;
        byte[] name=new byte[32];
        // Actual vslot38/f5add4 input is one-based row and column 1, empty default.
        if(table.TryReadCell(physicalRow-1,0,out var cell)&&!cell.IsEmpty)
            cell.Span[..Math.Min(cell.Length,31)].CopyTo(name);
        if(name[0]==0)return null;
        uint key=NpcDefendTemplateLookup.NameKey(name);
        if(key==0)return null;
        return new(physicalRow,name,key);
    }
}
