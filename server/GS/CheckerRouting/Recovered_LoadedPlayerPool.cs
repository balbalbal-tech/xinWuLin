namespace Jianxia2.Server.GS.CheckerRouting;

public interface IExternal_AcquiredPlayerReset
{
    void Reset4dacd6(ulong player);
    void AssignIndex4dcf06(ulong player,int index);
}

/// <summary>Serialized, fully loaded, initially inactive normal domain of 4d60ca/
/// 4d52d2/4d5136. Mandatory preconstructed backing; no lazy allocation or fake Players.
/// Original observed geometry is1800/300. Smaller geometry is an explicit NEW test/domain
/// parameter, never evidence that current Host capacity2 represents the original pool.</summary>
public sealed class Recovered_LoadedPlayerPool
{
    private readonly ulong[] players;
    private readonly Recovered_PlayerIndexPermutation[] blocks;
    public int SlotCount=>players.Length;
    public int BlockSize {get;}
    public int EmptyLoadedBlocks {get;private set;}
    public Recovered_LoadedPlayerPool(int slotCount,int blockSize,IReadOnlyList<ulong> preconstructedPlayers)
    {
        ArgumentNullException.ThrowIfNull(preconstructedPlayers);
        if(blockSize<2||slotCount<blockSize||slotCount%blockSize!=0||preconstructedPlayers.Count!=slotCount)
            throw new ArgumentException("NEW: complete integral loaded blocks required");
        // Validate the entire supported domain before any membership operation.
        players=new ulong[slotCount];var identities=new HashSet<ulong>();
        for(int i=0;i<slotCount;i++)
        {
            ulong p=preconstructedPlayers[i];
            if(i%blockSize==0?p!=0:p==0||!identities.Add(p))
                throw new ArgumentException("NEW: each local0 is null; all other preconstructed identities must be unique/present");
            players[i]=p;
        }
        BlockSize=blockSize;blocks=new Recovered_PlayerIndexPermutation[slotCount/blockSize];
        for(int i=0;i<blocks.Length;i++)blocks[i]=new(blockSize);
        EmptyLoadedBlocks=blocks.Length;
    }
    public ulong Find(int index)=>index<0||index>=players.Length?0:players[index];
    public int Next(int cursor)
    {
        if(cursor<0||cursor>=SlotCount)return 0;
        int b=cursor/BlockSize,local=cursor%BlockSize;
        for(;b<blocks.Length;b++,local=0)
        {int n=blocks[b].Next(local);if(n!=0)return checked(b*BlockSize+n);}
        return 0;
    }
    public int Acquire(out ulong player)
    {
        for(int b=0;b<blocks.Length;b++)
        {
            var block=blocks[b];if(block.Count==BlockSize-1)continue;
            if(block.Count==0)EmptyLoadedBlocks--; // 4d6146 before f61386 count++.
            int local=block.AcquireNextFree();
            int index=checked(b*BlockSize+local);
            player=players[index];return index;
        }
        player=0;return 0;
    }
    // 4cb325 → 4cb372 → 4cb383 prefix only, not complete Player/NPC admission.
    // Reset exceptions retain the already acquired membership. No fabricated rollback.
    public int AcquireAndReset(IExternal_AcquiredPlayerReset reset,out ulong player)
    {
        ArgumentNullException.ThrowIfNull(reset);
        int index=Acquire(out player);if(index==0)return 0;
        reset.Reset4dacd6(player);
        reset.AssignIndex4dcf06(player,index);
        return index;
    }
    // Caller must perform its actual Player cleanup before invoking this membership tail.
    // Original Find continues to resolve backing after release; no identity revocation here.
    public bool Release(int index)
    {
        if(index<=0||index>=SlotCount)return false;
        var block=blocks[index/BlockSize];int local=index%BlockSize;
        if(!block.Contains(local))return false;
        block.Remove(local);
        if(block.Count==0)EmptyLoadedBlocks++;
        return true;
    }
}
