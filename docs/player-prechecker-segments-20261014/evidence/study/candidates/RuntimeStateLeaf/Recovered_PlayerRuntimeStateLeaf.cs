using Jianxia2.Server.GS.InplaceAttributeCallers;
namespace Jianxia2.Server.GS.PlayerRuntimeStateLeaf;

/// Four finite source-shaped read-only helpers over the existing exact-width live
/// memory contract. Unknown memory must throw, never invent zero or an identity.
/// Providers remain synchronous and may not mutate/reenter the checker, retain
/// borrowed storage or perform asynchronous reads. No pool constructor, membership
/// policy, snapshot selection, Host registration or caller writes are supplied.
/// NEW safety domain: checked opaque-address arithmetic instead of native wrapping.
/// Source scalar arithmetic itself deliberately wraps32 and has no clamp.
public sealed class Recovered_PlayerRuntimeStateLeaf
{
    public const ulong GlobalVariableGot=0x1e8e4c8;
    private readonly IRecovered_CheckerRawMemory memory;
    public Recovered_PlayerRuntimeStateLeaf(IRecovered_CheckerRawMemory memory)
    {this.memory=memory??throw new ArgumentNullException(nameof(memory));}
    private int Signed32(ulong address)=>unchecked((int)memory.Read32(address));
    private ulong Global()=>memory.Read64(GlobalVariableGot);
    public ulong PoolPointer4bb42e(ulong pool,int index)
    {
        if(index<0)return 0; // before any pool dereference
        int count=Signed32(checked(pool+8));
        if(count<=index)return 0;
        ulong table=memory.Read64(pool);
        return memory.Read64(checked(table+(ulong)index*8));
    }
    public ulong ResolveNpc4e3452(ulong player)
    {
        if(Signed32(checked(player+0x178))<=0)return 0;
        int index=Signed32(checked(player+0x178)); // independent fresh second load
        ulong pool=memory.Read64(checked(Global()+0x12a9e8));
        // No extra index>0 check: second index0 may resolve actual slot0; second
        // negative index reaches pool leaf only AFTER global/pool pointer reads.
        return PoolPointer4bb42e(pool,index);
    }
    public int HasMask4d48e2(ulong npc,uint mask)
        =>(memory.Read32(checked(npc+0x1448))&mask)!=0?1:0;
    public int Scalar4e4864(ulong player)
    {
        ulong npc=ResolveNpc4e3452(player); // fresh NPC, not visit's saved NPC
        if(npc==0)return 0;
        if(HasMask4d48e2(npc,0x8)!=0)return 0;
        int basis=Signed32(checked(Global()+0x126f54));
        int scale=Signed32(checked(Global()+0x126f58)); // distinct fresh global
        short level=unchecked((short)memory.Read16(checked(npc+0xd6)));
        return unchecked(basis+(level/5)*scale); // signed16 truncation, two wrap32 operations
    }
}
