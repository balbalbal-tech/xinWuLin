using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
namespace Jianxia2.Server.GS.WalkStep;

public interface IExternal_PlayerPreTransferPreparation
{
    void Dispatch5175f8(ulong playerChild5fd0, int reason);
    ulong ResolveNpc4bb42e(ulong actualNpcPool, int index);
    void NotifyAttribute609580(ulong npcAttributes);
}

// Exact 4E1E32 preparation leaf plus its finite flags helpers. No Host caller.
// Missing live memory/pool/business providers must throw. Exceptions preserve
// earlier writes; no synthetic rollback or transfer-success receipt is supplied.
public sealed class Recovered_PlayerPreTransferPreparation
{
    private readonly IExternal_PlayerCallbackMemory memory;
    private readonly IExternal_PlayerPreTransferPreparation calls;
    public Recovered_PlayerPreTransferPreparation(IExternal_PlayerCallbackMemory memory,
        IExternal_PlayerPreTransferPreparation calls)
    { this.memory=memory??throw new ArgumentNullException(nameof(memory));this.calls=calls??throw new ArgumentNullException(nameof(calls)); }

    public void Run4e1e32(ulong player, int dispatchReason2)
    {
        ClearPlayerFlag4dcea8(player,0x80);
        ClearPlayerFlag4dcea8(player,0x4000);
        ClearPlayerFlag4dcea8(player,0x400);
        ClearPlayerFlag4dcea8(player,0x800);
        ClearPlayerFlag4dcea8(player,0x100);
        ClearPlayerFlag4dcea8(player,1);
        ClearPlayerFlag4dcea8(player,0x1000);
        if(dispatchReason2!=0)calls.Dispatch5175f8(checked(player+0x5fd0),2);
        ulong npc=ResolveNpc4e3452(player);
        if(npc==0)return;
        SetNpcFlag80000_5a9398(npc);
        memory.Write32(checked(npc+0x18d4),1); // 4F25EA, even kind13
    }
    private void ClearPlayerFlag4dcea8(ulong player,uint mask)
    {
        ulong address=checked(player+0x8720c);
        uint flags=memory.Read32(address); // fresh read for every original call
        memory.Write32(address,flags&~mask);
    }
    private ulong ResolveNpc4e3452(ulong player)
    {
        if(unchecked((int)memory.Read32(checked(player+0x178)))<=0)return 0;
        int index=unchecked((int)memory.Read32(checked(player+0x178)));
        ulong global=memory.Read64(0x1e8e4c8);
        ulong pool=memory.Read64(checked(global+0x12a9e8));
        return calls.ResolveNpc4bb42e(pool,index);
    }
    private void SetNpcFlag80000_5a9398(ulong npc)
    {
        // Only the exact 80000/set1 consumer is recovered here. Generic mask8
        // has another business branch and is deliberately not exposed.
        if(memory.Read32(checked(npc+0x15c))==13)return;
        bool notify=false;
        if(memory.Read32(checked(npc+0x1c0+0x182*4))!=0)
            notify=(memory.Read32(checked(npc+0x1448))&0x80000)==0;
        uint flags=memory.Read32(checked(npc+0x1448));
        memory.Write32(checked(npc+0x1448),flags|0x80000);
        if(notify)calls.NotifyAttribute609580(checked(npc+0x1c0));
    }
}
