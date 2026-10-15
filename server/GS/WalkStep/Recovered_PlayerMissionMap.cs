namespace Jianxia2.Server.GS.WalkStep;

/// Source-width live reads. Unknown storage must throw rather than invent zero.
public interface IRecovered_PlayerMissionMapMemory
{
    ulong Read64(ulong address);
    int Read32(ulong address);
}

public static class Recovered_PlayerMissionMap
{
    /// 74401a: original grid lookup, including fresh pointer/dimension/cell reads
    /// and duplicate-left/above exclusion. Checked address formation is NEW.
    public static int Map74401a(IRecovered_PlayerMissionMapMemory memory,ulong mapping,int kind,int slot)
    {
        ArgumentNullException.ThrowIfNull(memory);
        if(memory.Read64(mapping)==0)return -1;
        if(kind<0||memory.Read32(checked(mapping+12))<=kind||slot<0||memory.Read32(checked(mapping+16))<=slot)return -1;
        int index=unchecked(memory.Read32(checked(mapping+12))*slot+kind);
        ulong cell=Offset(memory.Read64(mapping),index);
        if(memory.Read32(cell)<=0)return 0;
        int value=memory.Read32(cell);
        if(index>0&&memory.Read32(checked(cell-4))==value)return -1;
        if(memory.Read32(checked(mapping+12))>index)return value;
        if(memory.Read32(Offset(cell,-(long)memory.Read32(checked(mapping+12))))==value)return -1;
        return value;
    }
    private static ulong Offset(ulong address,long cells)=>cells>=0
        ?checked(address+(ulong)cells*4):checked(address-(ulong)(-cells)*4);
}
