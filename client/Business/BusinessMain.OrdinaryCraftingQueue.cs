using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private readonly OrdinaryCraftingQueue _craftingQueue = new();
    private CraftingQueueOwner? _craftingQueueOwner;
    private sealed record CraftingQueueOwner(object Transport,int TransportGeneration,long Connection,long Authentication,uint Character,int Generation,
        string Session,int GsMap,int ClientMap,long PositionRevision,long Sequence,long X,long Y,string MapEpoch,long ViewEpoch,int RecipeId);
    private CraftingQueueOwner? CurrentCraftingQueueOwner => LegacyGameplayEnabled && CraftingOwner && _connection.Connected &&
        MobileCombatWindowFocused && _ui.OrdinaryCraftingQueueView && !OrdinaryCombatDeathBlocked &&
        _adventureMovement is {Moving:false,Saved:true} m && _pendingAdventureMovement is null ?
        new(_connection,_connection.CaptureReceiveLease().Generation,_connectionGeneration,_authenticationGeneration,_selected,_cachedBusinessState!.Generation,
            m.Session,m.GsMap,m.ClientMap,m.PositionRevision,m.LastSequence,m.XQ16,m.YQ16,_travelState?.MapEpoch??"",_ui.OrdinaryCraftingViewEpoch,_ui.OrdinaryCraftingRecipeId) : null;
    private void StartOrdinaryCraftingSelection()
    {
        if (_craftingQueue.Active) return;
        int count=_ui.OrdinaryCraftingCount;
        if (count == 1) { _craftingQueue.Reset(); SendOrdinaryCrafting(OrdinaryCraftingOp.Start); return; }
        if (CurrentCraftingQueueOwner is not {} owner || !CraftingFresh || SelectedCraftingState is not {} s ||
            _pendingOrdinaryCrafting is not null || !_craftingQueue.Begin(count,s,Time.GetTicksMsec())) return;
        _craftingQueueOwner=owner; SendOrdinaryCrafting(OrdinaryCraftingOp.Start);
        if (_craftingQueue.Ready) StopOrdinaryCraftingQueue("制造条件已变化，后续已停止");
        RefreshOrdinaryCrafting();
    }
    private void CancelOrdinaryCraftingSelection()
    {
        if (_craftingQueue.Active) { StopOrdinaryCraftingQueue("后续已停止；当前结果仍由服务器确认"); RefreshOrdinaryCrafting(); }
        else SendOrdinaryCrafting(OrdinaryCraftingOp.Cancel);
    }
    private void StopOrdinaryCraftingQueue(string reason)
    { _craftingQueue.Stop(reason); }
    private void CheckOrdinaryCraftingQueueOwner()
    {
        if (_craftingQueue.Active && (CurrentCraftingQueueOwner is not {} owner || owner != _craftingQueueOwner ||
            !_ordinaryCombatLife.AllowsSnapshot(OrdinaryCombatLifeOwner,_craftingQueue.InitialPlayerRevision)))
            StopOrdinaryCraftingQueue("场景、移动或输入状态变化，后续已停止");
    }
    private void ProcessOrdinaryCraftingQueue(ulong now)
    {
        CheckOrdinaryCraftingQueueOwner(); _craftingQueue.Tick(now);
        if (!_craftingQueue.Ready || _pendingOrdinaryCrafting is not null || !CraftingFresh) return;
        // Completion itself asks the existing growth controller to refresh. It
        // runs before crafting in the real frame loop. Wait behind all existing
        // admission locks (bounded by Tick), rather than drop the queue merely
        // because that read's reply is in the next receive batch. Never bypass it.
        if (_pendingStarterStory is not null || _pendingStarterTraining is not null || _pendingNoviceHunting is not null ||
            _pendingOrdinaryGrowth is not null || _pending.Count>=32) return;
        if (SelectedCraftingState is not {CanStart:true,Pending:null}) { StopOrdinaryCraftingQueue("制造条件不足，后续已停止"); return; }
        SendOrdinaryCrafting(OrdinaryCraftingOp.Start);
        if (_craftingQueue.Ready) StopOrdinaryCraftingQueue("制造条件已变化，后续已停止");
    }
}
