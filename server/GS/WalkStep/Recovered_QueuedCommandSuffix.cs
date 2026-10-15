namespace Jianxia2.Server.GS.WalkStep;

public interface IExternal_QueuedCommandSuffixMemory
{
    uint Read32(ulong address);
    void Write32(ulong address,uint value);
}

// 5ACC7A..5ACCCC, only after all six original command DWORDs were stored.
// No FIFO mutation/rollback here. A failed read preserves all preceding writes.
public sealed class Recovered_QueuedCommandSuffix(IExternal_QueuedCommandSuffixMemory memory,Func<uint> readGlobalFrame)
{
    public void RunAfterSuccessfulStore(ulong npc)
    {
        ArgumentNullException.ThrowIfNull(memory);ArgumentNullException.ThrowIfNull(readGlobalFrame);
        if((memory.Read32(checked(npc+0x138))&0x200)!=0)
            memory.Write32(checked(npc+0x1448),memory.Read32(checked(npc+0x1448))&0xfff7ffff);
        // 5CDF62 reads global+1C directly. 4D4A8A ignores its owner parameter
        // and independently reads that SAME global+1C. Do not cache one read.
        memory.Write32(checked(npc+0x18d8),readGlobalFrame()); //5CDF78
        memory.Write32(checked(npc+0x18e4),readGlobalFrame()); //5ACCCC
    }
}
