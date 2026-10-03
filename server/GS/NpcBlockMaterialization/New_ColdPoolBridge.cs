using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.NpcPoolInitialization")]
namespace Jianxia2.Server.GS.Actors;

// A finite same-owner bridge, not another registry or caller assertion. Value results keep
// the new authoritative +14 owner from allocating between membership mutation and its commit.
public sealed partial class New_OwnedNpcBlockPool
{
    internal int CountActualLocalUsed(int blockIndex)
    {lock(gate){Live();BlockRange(blockIndex);return CountUsed(blockIndex);}}
    private int CountUsed(int blockIndex)
    {
        int n=0;for(int i=1;i<BlockStride;i++)
            if(indices.Recovered_IsLocalIndexReserved(blockIndex*BlockStride+i))n++;
        return n;
    }
    internal (Recovered_ActorIndexAllocation Index,Recovered_NpcFreshConstruction? Root,int PreviousUsed)
        ReserveActualLocalWithoutResultAllocation()
    {
        lock(gate)
        {
            Live();_=ChildLive();var a=indices.Recovered_ReserveLocalIndex();
            bool reserved=a.Status==Recovered_ActorIndexAllocationStatus.ReservedLocalIndex;
            return(a,reserved?table[a.Handle.RawIndex]:null,
                a.BlockIndex<0?0:CountUsed(a.BlockIndex)-(reserved?1:0));
        }
    }
    internal (bool Released,int BlockIndex,int RemainingUsed) ReleaseActualLocalWithoutResultAllocation(Recovered_LocalActorIndexHandle handle)
    {
        lock(gate)
        {
            Live();_=ChildLive();bool released=indices.Recovered_ReleaseLocalIndex(handle);
            return released?(true,handle.RawIndex/BlockStride,CountUsed(handle.RawIndex/BlockStride)):(false,-1,0);
        }
    }
}
