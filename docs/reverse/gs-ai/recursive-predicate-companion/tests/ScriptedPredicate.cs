using GsAiStaticRecovery.RecursivePredicate;

// TEST ONLY; no implicit native/storage value. Budget sentinel is external test
// instrumentation, not a depth/cycle guard added to the recovered core.
sealed class TestObservationBudget : Exception { }
sealed class ScriptedPredicate:IPredicateRoots
{
    readonly Queue<(string Key,object? Value)> steps=new();
    public readonly List<string> Trace=new();
    public void E(string key,object? value)=>steps.Enqueue((key,value));
    public object? Take(string key)
    {
        Trace.Add(key);if(steps.Count==0)throw new InvalidOperationException("UNSCRIPTED: "+key);
        var item=steps.Dequeue();if(item.Key!=key)throw new InvalidOperationException($"ORDER expected {item.Key}, got {key}");
        if(item.Value is TestObservationBudget e)throw e;
        return item.Value;
    }
    public T Get<T>(string key)=>(T)(Take(key)??throw new InvalidOperationException("Missing fixture value "+key));
    public void Done(){if(steps.Count!=0)throw new InvalidOperationException("Unconsumed: "+steps.Peek().Key);}
    public IPredicatePoolImage? ReadPool5D0C30()=>(IPredicatePoolImage?)Take("PoolRoot");
}
sealed class Actor(string name,ScriptedPredicate n):IPredicateActorImage
{
    public override string ToString()=>name;
    public int ReadI32(long offset)=>n.Get<int>($"Actor32:{name}:{offset}");
}
sealed class Pool(string name,ScriptedPredicate n):IPredicatePoolImage
{
    public override string ToString()=>name;
    public int ReadCapacity08()=>n.Get<int>("Capacity08:"+name);
    public IPredicatePointerArrayImage? ReadArray00()=>(IPredicatePointerArrayImage?)n.Take("Array00:"+name);
}
sealed class PointerArray(string name,ScriptedPredicate n):IPredicatePointerArrayImage
{
    public override string ToString()=>name;
    public IPredicateActorImage? ReadActorAtByteOffset(long offset)=>(IPredicateActorImage?)n.Take($"ArrayActor:{name}:{offset}");
}
