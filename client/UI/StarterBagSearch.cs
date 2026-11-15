using System.Globalization;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

// NEW local query over the admitted current inventory, never a slot reorder.
internal static class StarterBagSearch
{
    internal enum Scope { Bag, Equipped }
    internal static StarterStoryItemState[] Matches(IReadOnlyList<StarterStoryItemState> items,string query,Scope scope=Scope.Bag)
    {
        query=query.Trim();if(query.Length is 0 or >64)return [];
        var bag=items.Where(i=>i.BagCell>=0).ToArray();
        if(bag.Any(i=>i.BagCell>=64||i.InstanceId<=0||i.Generation<1||i.Quantity<1||i.EquipmentSlot!=0)||
            items.Select(i=>i.InstanceId).Distinct().Count()!=items.Count||bag.Select(i=>i.BagCell).Distinct().Count()!=bag.Length)return [];
        if(scope is not (Scope.Bag or Scope.Equipped))return [];
        var equipped=items.Where(i=>i.EquipmentSlot is 2 or 16).ToArray();
        if(scope==Scope.Equipped&&(equipped.Any(i=>i.BagCell!=-1||i.InstanceId<=0||i.Generation<1||i.Quantity!=1)||
            equipped.Select(i=>i.EquipmentSlot).Distinct().Count()!=equipped.Length))return [];
        var candidates=scope==Scope.Bag?bag.OrderBy(i=>i.BagCell).ToArray():equipped.OrderBy(i=>i.EquipmentSlot).ToArray();
        if(query.StartsWith('#'))
            return long.TryParse(query.AsSpan(1),NumberStyles.None,CultureInfo.InvariantCulture,out long id)&&id>0
                ? candidates.Where(i=>i.InstanceId==id).ToArray():[];
        return candidates.Where(i=>i.Name.Contains(query,StringComparison.OrdinalIgnoreCase)).ToArray();
    }
}
