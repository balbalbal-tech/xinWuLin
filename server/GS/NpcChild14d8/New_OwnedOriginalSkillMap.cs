using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.NpcFreshConstruction")]
namespace Jianxia2.Server.GS.Actors;

/// <summary>NEW owned ordered-container adapter at the external libstdc++ boundary.
/// No original RB rotations, native pointers or arbitrary iterator API are claimed.</summary>
public sealed partial class Recovered_NpcChild14d8
{
    private sealed class NewOwnedSkillEntry(int key)
    { internal readonly int Key=key; internal int Slot; internal bool Released; }
    private readonly SortedDictionary<int,NewOwnedSkillEntry> newSkillMap=new(Comparer<int>.Default);
    private int newCommittedIndexCount;
    internal void NewRequireFreshSkillIndex()
    {
        EnsureLive();
        if(newSkillMap.Count!=0||newCommittedIndexCount!=0)throw new NotSupportedException("Only first original skill installation is recovered.");
        for(int i=0;i<BackingEntryCount;i++)
        {
            var pair=Recovered_ReadIndexEntry(Recovered_GetIndexReference(i));
            if(pair.First!=i||pair.Second!=i)throw new InvalidOperationException("Actual original index backing is no longer fresh.");
        }
    }
    internal object NewInsertOriginal701Default()
    {
        NewRequireFreshSkillIndex();
        //4f3770/4fc5a2: original operator[] inserts int value0 before slot allocation.
        var entry=new NewOwnedSkillEntry(701);newSkillMap.Add(701,entry);return entry;
    }
    internal int NewPeekFirstOriginalIndex()
    {
        EnsureLive();
        if(newSkillMap.Count!=1||newSkillMap[701].Slot!=0||newCommittedIndexCount!=0)
            throw new InvalidOperationException("Default map entry must precede the original free-index peek.");
        //f61386(false): no increment; actual backing[(count+1)*8].First.
        return newCommittedIndexCount<SourceCapacityAt240-1
            ?Recovered_ReadIndexEntry(Recovered_GetIndexReference(newCommittedIndexCount+1)).First:0;
    }
    internal void NewCommitFirstOriginalIndex(int slot)
    {
        EnsureLive();
        if(slot<=0||slot>=SourceCapacityAt240||slot!=1||newCommittedIndexCount!=0)
            throw new NotSupportedException("Only the source fresh first-slot commit is recovered.");
        int position=Recovered_ReadIndexEntry(Recovered_GetIndexReference(slot)).Second;
        if(position!=1)throw new InvalidOperationException("Exact original backing position required.");
        newCommittedIndexCount++; //f6121f; count==position => f612ee, no backing swap.
    }
    internal void NewAssignOriginal701Slot(int slot)
    {
        EnsureLive();
        if(slot!=1||newCommittedIndexCount!=1||!newSkillMap.TryGetValue(701,out var entry)||entry.Slot!=0||entry.Released)
            throw new InvalidOperationException("Original slot commit must precede map assignment.");
        entry.Slot=slot; //6b3529
    }
    internal (object? Entry,int Count,int Slot) NewReadOriginal701Map()
    {
        EnsureLive();
        if(!newSkillMap.TryGetValue(701,out var entry))return(null,0,0);
        if(entry.Released||entry.Key!=701)throw new InvalidOperationException("Owned map identity changed.");
        return(entry,newSkillMap.Count,entry.Slot);
    }
    private void NewReleaseOwnedSkillMap()
    {
        //6b2d2e ->4f33a6: this map is released before child index backing.
        //Deletion is a NEW managed container adaptation, not native RB node destruction.
        if(newSkillMap.Count==0)return;
        foreach(var entry in newSkillMap.Values)entry.Released=true;
        newSkillMap.Clear();
        disposalEvents.Add("NEW owned skill map release before index backing");
    }
}
