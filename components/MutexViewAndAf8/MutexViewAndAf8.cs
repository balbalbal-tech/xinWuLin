namespace Jianxia2.SourceComponents;
// Normal-completion key/count projection only. Not a native tree, allocator, or value owner.
public sealed class ObservedAf8Keys
{
    private readonly SortedDictionary<uint,ulong> counts=new();
    public ulong Count {get;private set;}
    public ObservedAf8Keys(ReadOnlySpan<uint> completeObservedKeys)
    {
        foreach(uint key in completeObservedKeys){counts.TryGetValue(key,out ulong n);counts[key]=n+1;Count++;}
    }
    public ulong CountEqual(uint key)=>counts.TryGetValue(key,out ulong n)?n:0;
    public IReadOnlyList<uint> OrderedDistinctKeys=>counts.Keys.ToArray();
    public ulong EraseEqualNormalCompletion(uint key)
    {
        ulong before=Count;
        if(counts.Remove(key,out ulong removed))Count-=removed;
        return before-Count; // original618180 reports size_before-size_after
    }
}
// Reached60c823 after nonnull target and any prior Type25 text branch.
public sealed class MutexViewAndAf8
{
    public MutexViewClear Views {get;}
    public ObservedAf8Keys Af8 {get;}
    private bool busy;
    public bool Faulted {get;private set;}
    public MutexViewAndAf8(ReadOnlySpan<int> completeB28,ReadOnlySpan<uint> completeAf8Keys)
    {Views=new(completeB28);Af8=new(completeAf8Keys);}
    public void ClearReached60c823To60c8ea(int heldSkill,Func<int> readRecipient2FC,Action<int,byte[]> send130B20)
    {
        if(busy||Faulted)throw new InvalidOperationException("NEW no reentry/replay after partial cleanup.");
        busy=true;
        try
        {
            Views.ClearReached60c823(heldSkill,readRecipient2FC,send130B20);
            _=Af8.EraseEqualNormalCompletion(unchecked((uint)heldSkill)); // native caller ignores removed count
        }
        catch{Faulted=true;throw;}
        finally{busy=false;}
    }
}
