using System.Collections;
using Jianxia2.Server.GS.CheckerRouting;
namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewMobileRuntimeRegistry
{
    private OwnedPlayerSlot?[]? ownedPlayerSlots;
    private Recovered_LoadedPlayerPool? ownedPlayerPool;
    private PlayerPoolState? playerPoolState;
    // NEW finite storage ownership, not complete native Player construction.
    private sealed class OwnedPlayerSlot
    {
        internal readonly ulong Address=AllocatePlayerAddress();
        internal readonly Recovered_PlayerScriptMenuStorage ScriptMenu;
        internal OwnedPlayerSlot()=>ScriptMenu=new(Address);
        private readonly NewOwnedPlayerData data=new(NewPlayerRepresentedExtent);
        private NewOwnedPlayerData.Lease? lease;
        internal Player? Owner=>lease?.Wrapper as Player;
        internal PlayerData? Children;
        internal NewOwnedPlayerData.Lease Claim(Player player)
        {
            if(lease is not null)throw new InvalidOperationException("NEW persistent Player slot already leased");
            var children=new PlayerData();
            lease=data.Claim(player);Children=children;
            // Native allocation4CB372 calls reset4DACD6 even on a first claim.
            // The constructor ran once above; reuse clears only saved slots/cursor.
            ScriptMenu.ResetSavedAtA6ff2c();return lease;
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
        internal NewOwnedPlayerData.Lease PrepareReplacement(Player previous,Player next)
        {return data.PrepareReplacement(lease??throw new InvalidOperationException("Player lease missing"),previous,next);}
        internal void ValidateReplacement(Player previous,Player next,NewOwnedPlayerData.Lease prepared)
        {data.ValidateReplacement(lease??throw new InvalidOperationException("Player lease missing"),previous,prepared,next);}
        internal void Replace(Player previous,Player next,NewOwnedPlayerData.Lease prepared)
        {
            data.Replace(lease??throw new InvalidOperationException("Player lease missing"),previous,prepared,next);
            lease=prepared;
        }
        internal void Release(Player player)
        {
            var active=lease??throw new InvalidOperationException("NEW persistent Player slot owner missing");
            data.Release(active,player);lease=null;Children=null;
        }
    }
    private void InitializeOwnedPlayerPool(PlayerPoolState state)
    {
        playerPoolState=state;ownedPlayerSlots=state.Slots;ownedPlayerPool=state.Pool;
    }
    // Find returns persistent backing identity even when no live lease exists.
    // It grants no read/write authority and never resolves an old lifetime wrapper.
    public ulong FindOwnedPlayerBackingAddress(int playerPoolIndex)
    {
        lock(gate){ObjectDisposedException.ThrowIf(disposed,this);return (ownedPlayerPool??throw new InvalidOperationException("NEW metric owned pool required")).Find(playerPoolIndex);}
    }
}
