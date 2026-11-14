using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private sealed record CraftProductIntent(OrdinaryCraftingProductLocation Product,long Epoch,string RequestId,long Connection,long Authentication);
    private CraftProductIntent? _craftProductIntent;
    private void OpenOrdinaryCraftingProduct()
    {
        if(!CraftingOwner || !CraftingFresh || !_ui.OrdinaryCraftingQueueView || _craftingQueue.Active ||
            _pendingOrdinaryCrafting is not null || CombatTestOwner ||
            OrdinaryCraftingProductLocation.From(_ordinaryCraftingState) is not {} product ||
            !CanSendStarterStory(StarterStoryOp.StateRequest))return;
        // Only this explicit click opens the existing read-only inventory request.
        long beforeEpoch=_starterStoryEpoch;
        OpenStarterInventory();
        if(_starterStoryView=="inventory" && _pendingStarterStory is {Opcode:StarterStoryOp.StateRequest} pending && pending.Epoch==_starterStoryEpoch && pending.Epoch>beforeEpoch)
            _craftProductIntent=new(product,pending.Epoch,pending.Id,_connectionGeneration,_authenticationGeneration);
    }
    private long TakeOrdinaryCraftingProduct(StarterStoryReply reply,StarterStoryPending? pending)
    {
        if(_craftProductIntent is not {} intent)return 0;
        _craftProductIntent=null;
        if(pending is null || pending.Epoch!=intent.Epoch || pending.Id!=intent.RequestId ||
            intent.Connection!=_connectionGeneration || intent.Authentication!=_authenticationGeneration ||
            intent.Product.Character!=_selected || intent.Product.Generation!=_cachedBusinessState?.Generation ||
            !reply.Accepted || !reply.Saved || reply.State is not {} state || reply.InventoryContext is not {} context ||
            context.CharacterId!=state.CharacterId || context.Generation!=state.Generation || context.Revision!=state.Revision ||
            context.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())return 0;
        var item=intent.Product.Find(state);
        _ui.SetAdventureNotice(item is null?"上次成品已不在当前行囊或身份待确认；未选中其他物品":"已定位上次成品："+item.Name+" · 行囊第"+(item.BagCell+1)+"格");
        return item?.InstanceId??0;
    }
}
