using GsAiStaticRecovery.Position;

// TEST ONLY. No unscripted storage observations or default world/region values.
sealed class ScriptedPosition:IPositionRoots
{
    readonly Queue<(string Key,object? Value,Action? Effect)> steps=new();
    public readonly List<string> Trace=new();
    public void E(string key,object? value,Action? effect=null)=>steps.Enqueue((key,value,effect));
    public object? Take(string key)
    {
        Trace.Add(key);if(steps.Count==0)throw new InvalidOperationException("UNSCRIPTED: "+key);
        var item=steps.Dequeue();if(item.Key!=key)throw new InvalidOperationException($"ORDER expected {item.Key}, got {key}");item.Effect?.Invoke();return item.Value;
    }
    public T Get<T>(string key)=>(T)(Take(key)??throw new InvalidOperationException("Missing fixture value "+key));
    public void Done(){if(steps.Count!=0)throw new InvalidOperationException("Unconsumed: "+steps.Peek().Key);}
    public IPositionWorldTable ReadWorldTable5FFCCF()=>Get<WorldTable>("WorldRoot");
}
sealed class Actor(string name,ScriptedPosition n):IPositionActorImage
{
    public override string ToString()=>name;
    public int ReadI32(int offset)=>n.Get<int>($"Actor32:{name}:{offset:x}");
}
sealed class WorldTable(string name,ScriptedPosition n):IPositionWorldTable
{
    public readonly Dictionary<long,World?> Images=new();
    public override string ToString()=>name;
    public IPositionWorldImage? AtByteOffset(long offset)
    {
        var result=(World?)n.Take($"WorldAddress:{name}:{offset}");
        if(!Images.TryGetValue(offset,out var image)||!ReferenceEquals(result,image))throw new Exception("Fixture contradicts fixed world address projection");return result;
    }
}
sealed class World(string name,ScriptedPosition n):IPositionWorldImage
{
    public override string ToString()=>name;
    public int ReadI32(int offset)=>n.Get<int>($"World32:{name}:{offset:x}");
    public IPositionRegionTable ReadRegions18()=>n.Get<RegionTable>("Regions18:"+name);
}
sealed class RegionTable(string name,ScriptedPosition n):IPositionRegionTable
{
    public readonly Dictionary<long,Region> Images=new();
    public override string ToString()=>name;
    public IPositionRegionImage AtByteOffset(long offset)
    {
        var result=n.Get<Region>($"RegionAddress:{name}:{offset}");
        if(!Images.TryGetValue(offset,out var image)||!ReferenceEquals(result,image))throw new Exception("Fixture contradicts fixed region address projection");return result;
    }
}
sealed class Region(string name,ScriptedPosition n):IPositionRegionImage
{
    public override string ToString()=>name;
    public int ReadI32(int offset)=>n.Get<int>($"Region32:{name}:{offset:x}");
}
sealed class Output(string name,ScriptedPosition n):IPositionI32Output
{
    public int? Written;
    public void WriteI32(int value){n.Take($"Write:{name}:{value}");Written=value;}
}
