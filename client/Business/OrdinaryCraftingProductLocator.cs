using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW read-only navigation intent. Recipe v2 creates generation-1 singleton products.
internal sealed record OrdinaryCraftingProductLocation(uint Character,int Generation,long MinimumRevision,int RecipeId,long InstanceId)
{
    internal const string Source = "fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812";
    internal static OrdinaryCraftingProductLocation? From(OrdinaryCraftingState? state)
    {
        if (!OrdinaryCraftingQueue.Known(state) || state!.CharacterId==0 || state.Generation<1 || state.PlayerRevision<1 ||
            state.Pending is not null || state.LastReceipt is not {Status:"completed",Code:"",ItemInstanceId:>0} receipt ||
            !OrdinaryCraftingDefinitions.KnownId(receipt.RecipeId)) return null;
        return new(state.CharacterId,state.Generation,state.PlayerRevision,receipt.RecipeId,receipt.ItemInstanceId);
    }
    internal StarterStoryItemState? Find(StarterStoryState state)
    {
        if(state.CharacterId!=Character || state.Generation!=Generation || state.Revision<MinimumRevision ||
            !OrdinaryCraftingDefinitions.KnownId(RecipeId))return null;
        var matches=state.Items.Where(i=>i.InstanceId==InstanceId).ToArray();
        if(matches.Length!=1)return null;
        var item=matches[0];var recipe=OrdinaryCraftingDefinitions.Recipe(RecipeId);
        return item.Generation==1 && item.Quantity==1 && item.BagCell is >=0 and <64 && item.EquipmentSlot==0 &&
            state.Items.Count(i=>i.BagCell==item.BagCell)==1 && item.SourceCatalogSha256==Source &&
            item.Genre==recipe.OutputGenre && item.Detail==recipe.OutputDetail && item.Particular==recipe.OutputParticular &&
            item.Name==recipe.Name && item.Weight==recipe.OutputWeight && item.RequiredLevel==1 ? item : null;
    }
    internal static int Page(int cell)=>cell<60?0:1;
}
