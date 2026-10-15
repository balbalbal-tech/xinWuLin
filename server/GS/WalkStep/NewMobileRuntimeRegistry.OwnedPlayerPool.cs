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
        private readonly NewOwnedPlayerData data=new(NewPlayerRepresentedExtent);
        private NewOwnedPlayerData.Lease? lease;
        internal Player? Owner=>lease?.Wrapper as Player;
        internal PlayerData? Children;
        internal NewOwnedPlayerData.Lease Claim(Player player)
        {
            if(lease is not null)throw new InvalidOperationException("NEW persistent Player slot already leased");
            var children=new PlayerData();
            lease=data.Claim(player);Children=children;return lease;
        }
        internal void Detach(Player player)
        {
            var active=lease??throw new InvalidOperationException("NEW Player wrapper missing");
            data.Detach(active,player);lease=null;
        }
        internal NewOwnedPlayerData.Lease Attach(Player player)
        {
            if(Children is null||lease is not null)throw new InvalidOperationException("NEW detached Player data required");
            return lease=data.Attach(player);
        }
        internal void Release(Player player)
        {
            var active=lease??throw new InvalidOperationException("NEW persistent Player slot owner missing");
            data.Release(active,player);lease=null;Children=null;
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
