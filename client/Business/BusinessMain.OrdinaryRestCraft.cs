using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private readonly OrdinaryRestCraftIntent _restCraftIntent=new();
    private CraftingQueueOwner? _restCraftOwner;
    private bool CanPlanRestCraft=>!_craftingUnavailable&&!_restCraftIntent.Active&&!_restMutation.Blocked&&!_craftingQueue.Active&&
        CurrentCraftingQueueOwner is not null&&CraftingFresh&&SelectedCraftingState is{} s&&
        OrdinaryCraftingQueue.Known(s)&&s.Rest?.CanStart==true&&s.Pending is null&&_pendingOrdinaryCrafting is null;
    private void StartRestThenOneCraft()
    {
        if(!CanPlanRestCraft||CurrentCraftingQueueOwner is not{} owner||SelectedCraftingState is not{} state)return;
        SendOrdinaryCrafting(OrdinaryRestOp.Start);
        if(_pendingOrdinaryCrafting is not {Opcode:OrdinaryRestOp.Start,Request:OrdinaryRestStartRequest request}||
            !_restCraftIntent.Begin(state,request,Time.GetTicksMsec()))return;
        _restCraftOwner=owner;RefreshOrdinaryCrafting();
    }
    private void StopRestThenCraft(string reason)
    {if(_restCraftIntent.Active)_restCraftIntent.Stop(reason);_restCraftOwner=null;}
    private void ProcessRestThenCraft(ulong now)
    {
        if(!_restCraftIntent.Active)return;
        if(_craftingUnavailable||CurrentCraftingQueueOwner is not{} owner||owner!=_restCraftOwner||_craftingQueue.Active||
            !_ordinaryCombatLife.AllowsSnapshot(OrdinaryCombatLifeOwner,_restCraftIntent.InitialPlayerRevision))
        {StopRestThenCraft("场景、选项或输入状态变化；未发制作已撤销，已发休息不因此取消");return;}
        if(_restMutation.Blocked&&_pendingOrdinaryCrafting is null)
        {StopRestThenCraft("休息结果未知；未发制作已撤销，请仅核对原休息请求");return;}
        _restCraftIntent.Observe(SelectedCraftingState,CraftingFresh,now);
        if(!_restCraftIntent.Active){_restCraftOwner=null;return;}
        if(!_restCraftIntent.Ready||_restMutation.Blocked||!CraftingFresh||_pendingOrdinaryCrafting is not null||
            _pendingStarterStory is not null||_pendingStarterTraining is not null||_pendingNoviceHunting is not null||
            _pendingOrdinaryGrowth is not null||_pendingAdventureMovement is not null||_pending.Count>=32)return;
        // Consume BEFORE sending: a failed admission is not an automatic retry.
        if(!_restCraftIntent.Consume())return;
        _restCraftOwner=null;
        SendOrdinaryCrafting(OrdinaryCraftingOp.Start);
        if(_pendingOrdinaryCrafting is not{Opcode:OrdinaryCraftingOp.Start,Request:OrdinaryCraftingStartRequest sent}||sent.RecipeId!=_restCraftIntent.RecipeId)
            _restCraftIntent.Stop("制作未获发送准入；本地计划已结束，不会重试或重新休息");
    }
}
