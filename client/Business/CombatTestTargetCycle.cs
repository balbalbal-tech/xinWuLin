namespace Jianxia2.Client.Business;

// NEW local selection ordering, never a range/visibility/attack authority.
internal static class CombatTestTargetCycle
{
    internal static long? Next(IEnumerable<long> visibleLivingIds,long? selected,bool reverse)
    {
        var ids=visibleLivingIds.Where(id=>id>0).Distinct().Order().ToArray();
        if(ids.Length==0)return null;
        int current=selected is long id?Array.IndexOf(ids,id):-1;
        if(current<0)return reverse?ids[^1]:ids[0];
        return ids[(current+(reverse?-1:1)+ids.Length)%ids.Length];
    }
}
