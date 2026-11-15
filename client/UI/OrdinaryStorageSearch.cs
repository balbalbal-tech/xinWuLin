using System.Globalization;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
// NEW local lookup of already admitted current-state items, not transfer authority.
internal static class OrdinaryStorageSearch
{
    internal sealed record Match(OrdinaryStorageItem Item,bool Deposit);
    internal static IReadOnlyList<Match> Find(OrdinaryStorageState? state,string query)
    {
        query=query.Trim();
        if(state is null||!state.Unlocked||query.Length==0||query.Length>80)return [];
        bool? deposit=null;
        foreach(var prefix in new[]{("bag:",true),("box:",false),("行囊:",true),("仓库:",false)})
            if(query.StartsWith(prefix.Item1,StringComparison.OrdinalIgnoreCase))
            {deposit=prefix.Item2;query=query[prefix.Item1.Length..].Trim();break;}
        long exact=0;
        if(query.StartsWith('#')&&(!long.TryParse(query.AsSpan(1),NumberStyles.None,CultureInfo.InvariantCulture,out exact)||exact<1))return [];
        return state.BagItems.Where(i=>state.Depositable.Contains(i)).Select(i=>new Match(i,true)).Concat(state.Stored.Select(i=>new Match(i,false)))
            .Where(m=>(deposit is null||m.Deposit==deposit.Value)&&(exact>0?m.Item.InstanceId==exact:m.Item.Name.Contains(query,StringComparison.OrdinalIgnoreCase))&&
                state.BagItems.Concat(state.Stored).Count(i=>i.InstanceId==m.Item.InstanceId)==1&&
                OrdinaryStorageSelection.Capture(state,m.Item,m.Deposit,0,0) is not null)
            .OrderBy(m=>m.Deposit?0:1).ThenBy(m=>m.Item.Slot).ThenBy(m=>m.Item.InstanceId).ToArray();
    }
    internal static int Page(Match match)=>match.Deposit&&match.Item.Slot>=60?1:0;
}
