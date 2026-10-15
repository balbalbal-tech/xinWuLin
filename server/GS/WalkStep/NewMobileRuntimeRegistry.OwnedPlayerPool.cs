using System.Collections;
using Jianxia2.Server.GS.CheckerRouting;
namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewMobileRuntimeRegistry
{
    private OwnedPlayerSlot?[]? ownedPlayerSlots;
    private Recovered_LoadedPlayerPool? ownedPlayerPool;
    // NEW finite storage ownership, not complete native Player construction.
    private sealed class OwnedPlayerSlot
    {
        internal readonly ulong Address=AllocatePlayerAddress();
        internal readonly byte[] Bytes=new byte[NewPlayerRepresentedExtent];
        internal readonly BitArray Known=new(NewPlayerRepresentedExtent);
        internal Player? Owner;
        internal void Claim(Player player)
        {
            if(Owner is not null)throw new InvalidOperationException("NEW persistent Player slot already leased");
            Array.Clear(Bytes);Known.SetAll(false);Owner=player;
        }
        internal void Release(Player player)
        {
            if(!ReferenceEquals(Owner,player))throw new InvalidOperationException("NEW persistent Player slot owner mismatch");
            Owner=null;Known.SetAll(false);Array.Clear(Bytes);
        }
    }
    private void InitializeOwnedPlayerPool(int capacity)
    {
        ownedPlayerSlots=new OwnedPlayerSlot?[capacity+1];var addresses=new ulong[capacity+1];
        for(int i=1;i<=capacity;i++){ownedPlayerSlots[i]=new();addresses[i]=ownedPlayerSlots[i]!.Address;}
        ownedPlayerPool=new(capacity+1,capacity+1,addresses);
    }
    // Find returns persistent backing identity even when no live lease exists.
    // It grants no read/write authority and never resolves an old lifetime wrapper.
    public ulong FindOwnedPlayerBackingAddress(int playerPoolIndex)
    {
        lock(gate){ObjectDisposedException.ThrowIf(disposed,this);return (ownedPlayerPool??throw new InvalidOperationException("NEW metric owned pool required")).Find(playerPoolIndex);}
    }
}
