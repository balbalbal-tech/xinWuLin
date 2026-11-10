namespace Jianxia2.SourceComponents;

// NEW explicit finite-world binding. Supplied queue ownership is a prerequisite,
// not discovered from a missile's fields and not a live Host capability.
public sealed class MissileRetirementQueueBinding
{
    private readonly Dictionary<int,MissileWorldMessageSlice> worlds;
    public MissileRetirementQueueBinding(IEnumerable<KeyValuePair<int,MissileWorldMessageSlice>> bindings)
    {
        ArgumentNullException.ThrowIfNull(bindings);
        worlds=new();
        foreach(var binding in bindings)
        {
            ArgumentNullException.ThrowIfNull(binding.Value);
            if(binding.Key<0||!worlds.TryAdd(binding.Key,binding.Value))
                throw new ArgumentException("Distinct nonnegative observed world bindings required.",nameof(bindings));
        }
        if(worlds.Values.Distinct().Count()!=worlds.Count)
            throw new ArgumentException("One held queue cannot represent multiple worlds.",nameof(bindings));
    }
    public void QueueRetirement(int world,int command,int arg1,int arg2,int arg3)
    {
        if(command!=0xfa1||arg2!=0||arg3!=0)
            throw new ArgumentException("Only the observed e275c4 forced-retirement request is supported.");
        if(!worlds.TryGetValue(world,out var queue))
            throw new InvalidOperationException("Exact observed world queue is unavailable.");
        // Existing managed capacity is NEW, not recovered malloc semantics. Failure
        // is explicit and cannot be relabeled as a successful retirement request.
        if(!queue.TryAppend(new(command,arg1,arg2,arg3)))
            throw new InvalidOperationException("Observed world queue capacity exhausted.");
    }
}
