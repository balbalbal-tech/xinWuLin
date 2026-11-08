namespace Jianxia2.SourceComponents;
// Finite owned BE8 sequences; actual NPC/container population remains external.
public sealed class HeldAssociations
{
    private readonly Dictionary<int,List<int>> entries=new();
    private readonly HashSet<int> active=new();
    public bool Faulted {get;private set;}
    public bool Contains(int key)=>entries.ContainsKey(key);
    public IReadOnlyList<int> Observe(int key)=>entries.TryGetValue(key,out var values)?values.ToArray():Array.Empty<int>();
    // Reached60eaf8 append: deliberately permits duplicate and self references.
    public void AppendReached60eaf8(int key,int associated)
    {
        if(Faulted)throw new InvalidOperationException("NEW failed owner cannot mutate.");
        if(!entries.TryGetValue(key,out var values))entries.Add(key,values=new());
        values.Add(associated);
    }
    public void RemoveReached60eb36(int key,Action<int> removeBySkill60b5cc)
    {
        if(Faulted)throw new InvalidOperationException("NEW no replay after partial dependency failure.");
        ArgumentNullException.ThrowIfNull(removeBySkill60b5cc);
        if(!entries.TryGetValue(key,out var values))return;
        // NEW unsupported-cycle/depth guard. Do not erase first or silently skip a recursive edge.
        if(active.Contains(key)||active.Count>=64){Faulted=true;throw new NotSupportedException("NEW cyclic or deeper-than64 association traversal unsupported.");}
        active.Add(key);
        try
        {
            for(int index=0;index<values.Count;index++)
            {
                if(values[index]!=key)removeBySkill60b5cc(values[index]);
            }
            entries.Remove(key); // AFTER all callbacks, never before recursive work
        }
        catch{Faulted=true;throw;}
        finally{active.Remove(key);}
    }
}
