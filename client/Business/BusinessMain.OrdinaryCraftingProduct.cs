using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private sealed record CraftProductIntent(OrdinaryCraftingProductLocation Product,long Epoch,string RequestId,long Connection,long Authentication,int ReturnRecipeId);
    private CraftProductIntent? _craftProductIntent;
    private sealed record CraftProductReturn(StarterStoryState State,StarterStoryInventoryContext Context,int RecipeId,long Epoch,long Connection,long Authentication,object Transport);
    private CraftProductReturn? _craftProductReturn;
    private void OpenOrdinaryCraftingProduct()
    {
        if(!CraftProductSelectionReady())return;
        var last=OrdinaryCraftingProductLocation.From(_ordinaryCraftingState);
        var batch=_craftingQueue.ProductBatch;
        var owner=_craftingQueueOwner;
        var products=_craftingQueue.ConfirmedProducts.ToArray();
        bool Current()=>CraftProductSelectionReady()&&ReferenceEquals(batch,_craftingQueue.ProductBatch)&&
            ReferenceEquals(owner,_craftingQueueOwner)&&CraftProductBatchOwnerCurrent(owner);
        if(products.Length==0||!Current()) { if(last is not null)OpenOrdinaryCraftingProductLocation(last);return; }
        var choices=new List<(string Label,Action Choose)>();
        if(last is not null)choices.Add(("上次已确认成品",()=>{if(Current())OpenOrdinaryCraftingProductLocation(last);}));
        for(int n=0;n<products.Length;n++)
        {
            var product=products[n];
            choices.Add(($"本轮记录{n+1} · {OrdinaryCraftingDefinitions.Recipe(product.RecipeId).Name} · 实例{product.InstanceId}",()=>
            {
                if(!Current()||!_craftingQueue.ConfirmedProducts.Any(x=>ReferenceEquals(x,product)))return;
                OpenOrdinaryCraftingProductLocation(new(product.Character,product.Generation,product.PlayerRevision,product.RecipeId,product.InstanceId));
            }));
        }
        _ui.ShowCraftProductChoices(choices,Current);
    }
    private bool CraftProductBatchOwnerCurrent(CraftingQueueOwner? owner)=>owner is not null&&
        ReferenceEquals(owner.Transport,_connection)&&owner.TransportGeneration==_connection.CaptureReceiveLease().Generation&&
        owner.Connection==_connectionGeneration&&owner.Authentication==_authenticationGeneration&&
        owner.Character==_selected&&owner.Generation==_cachedBusinessState?.Generation;
    private bool CraftProductSelectionReady()=>CraftingOwner&&CraftingFresh&&_ui.OrdinaryCraftingQueueView&&
        !_craftingQueue.Active&&_pendingOrdinaryCrafting is null&&!CombatTestOwner&&
        CanSendStarterStory(StarterStoryOp.StateRequest);
    private void OpenOrdinaryCraftingProductLocation(OrdinaryCraftingProductLocation product)
    {
        if(!CraftProductSelectionReady()||product.Character!=_selected||product.Generation!=_cachedBusinessState?.Generation)return;
        // Only this explicit click opens the existing read-only inventory request.
        int returnRecipe=_ui.OrdinaryCraftingRecipeId;
        if(returnRecipe is not (1 or 2))return;
        var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration;
        long beforeEpoch=_starterStoryEpoch;
        OpenStarterInventory();
        if(_starterStoryView=="inventory" && _pendingStarterStory is {Opcode:StarterStoryOp.StateRequest} pending && pending.Epoch==_starterStoryEpoch && pending.Epoch>beforeEpoch&&ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&authentication==_authenticationGeneration)
            _craftProductIntent=new(product,pending.Epoch,pending.Id,_connectionGeneration,_authenticationGeneration,returnRecipe);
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
        if(intent.ReturnRecipeId is not (1 or 2))return 0;
        _craftProductReturn=new(state,context,intent.ReturnRecipeId,intent.Epoch,intent.Connection,intent.Authentication,_connection);
        var item=intent.Product.Find(state);
        _ui.SetAdventureNotice(item is null?"上次成品已不在当前行囊或身份待确认；未选中其他物品":"已定位上次成品："+item.Name+" · 行囊第"+(item.BagCell+1)+"格");
        return item?.InstanceId??0;
    }
    private bool CraftProductReturnCurrent(CraftProductReturn token) =>
        ReferenceEquals(token,_craftProductReturn)&&ReferenceEquals(token.Transport,_connection)&&_connection.Connected&&
        token.Connection==_connectionGeneration&&token.Authentication==_authenticationGeneration&&token.Epoch==_starterStoryEpoch&&
        _starterStoryView=="inventory"&&_pendingStarterStory is null&&
        ReferenceEquals(token.State,_starterStoryReply?.State)&&ReferenceEquals(token.Context,_starterStoryReply?.InventoryContext)&&
        token.State.CharacterId==_selected&&token.State.Generation==_cachedBusinessState?.Generation&&
        token.Context.ExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()&&token.RecipeId is 1 or 2&&
        CraftingOwner&&!_craftingQueue.Active&&_pendingOrdinaryCrafting is null&&CanSendStarterStory(StarterStoryOp.StateRequest);
    private (int Recipe,Action? Return) CraftProductReturnFor(StarterStoryState state,StarterStoryInventoryContext context)
    {
        if(_craftProductReturn is not {} token)return (0,null);
        if(!ReferenceEquals(token.State,state)||!ReferenceEquals(token.Context,context)){_craftProductReturn=null;return (0,null);}
        if(!CraftProductReturnCurrent(token))return (0,null);
        return (token.RecipeId,()=>
        {
            if(!CraftProductReturnCurrent(token)||_ui.OrdinaryCraftingOpen)return;
            _craftProductReturn=null;
            OpenOrdinaryCraftingAtRecipe(token.RecipeId);
        });
    }

}
