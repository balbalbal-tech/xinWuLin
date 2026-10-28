using GsAiStaticRecovery.CandidateGate;

// TEST ONLY. Every external observation/result is supplied explicitly.
sealed class ScriptedGate
{
    readonly Queue<(string Key,object? Value)> steps=new();
    public readonly List<string> Trace=new();
    public void E(string key,object? value)=>steps.Enqueue((key,value));
    public object? Take(string key)
    {
        Trace.Add(key);if(steps.Count==0)throw new InvalidOperationException("UNSCRIPTED: "+key);
        var item=steps.Dequeue();if(item.Key!=key)throw new InvalidOperationException($"ORDER expected {item.Key}, got {key}");return item.Value;
    }
    public T Get<T>(string key)=>(T)(Take(key)??throw new InvalidOperationException("Missing fixture result "+key));
    public void Done(){if(steps.Count!=0)throw new InvalidOperationException("Unconsumed: "+steps.Peek().Key);}
}
sealed class Actor(string name,ScriptedGate n):IGateActorImage
{
    public override string ToString()=>name;
    public int ReadI32(int offset)=>n.Get<int>($"Actor32:{name}:{offset:x}");
    public IGateStrategyImage? ReadCurrentStrategyFA0()=>(IGateStrategyImage?)n.Take("CurrentFA0:"+name);
}
sealed class Strategy(string name,ScriptedGate n):IGateStrategyImage
{
    public override string ToString()=>name;
    public IGateVTableImage ReadVTable00()=>n.Get<Table>("Vptr00:"+name);
    public int ReadI32(int offset)=>n.Get<int>($"Strategy32:{name}:{offset:x}");
}
sealed class Table(string name,ScriptedGate n):IGateVTableImage
{
    public override string ToString()=>name;
    public IGateVirtual20 ReadSlot20()=>n.Get<Slot>("Vslot20:"+name);
}
sealed class Slot(string name,ScriptedGate n):IGateVirtual20
{
    public override string ToString()=>name;
    public int Invoke(IGateStrategyImage receiver,int selector)
    {
        object? result=n.Take($"Invoke:{name}:{receiver}:{selector}");
        if(result is Func<IGateStrategyImage,int,int> leaf)return leaf(receiver,selector);
        return result is int value?value:throw new InvalidOperationException("No explicit virtual result/leaf supplied");
    }
}
