using GsAiStaticRecovery.Search;

// TEST ONLY: every memory projection and native call requires an exact queued
// observation. There is no real pool, region container, relationship or attribute.
sealed class ScriptedSearch:IActiveSearchNative
{
    readonly Queue<(string Key,object? Result)> expected=new();
    public readonly List<string> Trace=new();
    public void E(string key,object? result=null)=>expected.Enqueue((key,result));
    public object? Take(string key)
    {
        Trace.Add(key);
        if(expected.Count==0)throw new InvalidOperationException("UNSCRIPTED: "+key);
        var item=expected.Dequeue();
        if(item.Key!=key)throw new InvalidOperationException($"ORDER expected {item.Key}, got {key}");
        return item.Result;
    }
    public T Get<T>(string key)=>(T)(Take(key)??throw new InvalidOperationException("Missing fixture: "+key));
    public void Done(){if(expected.Count!=0)throw new InvalidOperationException("Unconsumed: "+expected.Peek().Key);}
    public ISearchWorldTable ReadWorldTable641AD3()=>Get<ISearchWorldTable>("M:WorldTable");
    public SearchPoint32 Position5FFC8A(ISearchActorImage a)=>Get<SearchPoint32>($"N:Position:{a}");
    public ISearchNodeImage? First4F23A8(ISearchListImage l)=>(ISearchNodeImage?)Take($"N:First:{l}");
    public ISearchNodeImage? Next4F230C(ISearchNodeImage x)=>(ISearchNodeImage?)Take($"N:Next:{x}");
    public ISearchActorImage? PoolLookup4BB42E(int i)=>(ISearchActorImage?)Take($"N:Pool:{i}");
    public uint Uid4B9ECA(ISearchActorImage a)=>Get<uint>($"N:Uid:{a}");
    public int Index4D48BC(ISearchActorImage a)=>Get<int>($"N:Index:{a}");
    public int Relation4C8DC8(ISearchActorImage a,ISearchActorImage b)=>Get<int>($"N:Relation:{a}:{b}");
    public int Relation4C8F0A(int a,int b,int z)=>Get<int>($"N:RelationIndices:{a}:{b}:{z}");
    public int CandidateGate5D0B00(ISearchActorImage a)=>Get<int>($"N:Gate:{a}");
    public int ActionEquals4D4906(ISearchActorImage a,int x)=>Get<int>($"N:Action:{a}:{x}");
    public int Attribute4D483A(ISearchActorImage a,int x)=>Get<int>($"N:Attr:{a}:{x:x}");
    public int Flags1448And4D48E2(ISearchActorImage a,int mask)=>Get<int>($"N:Flags:{a}:{mask:x}");
}
sealed class Actor(string name,ScriptedSearch n):ISearchActorImage
{
    public override string ToString()=>name;
    public int ReadI32(int o)=>n.Get<int>($"R:Actor:{name}:{o:x}");
}
sealed class Worlds(string name,ScriptedSearch n):ISearchWorldTable
{
    public override string ToString()=>name;
    public ISearchWorldImage AtStrideC70(int i)=>n.Get<ISearchWorldImage>($"M:WorldAt:{name}:{i}");
}
sealed class World(string name,ScriptedSearch n):ISearchWorldImage
{
    public override string ToString()=>name;
    public ISearchRegionTable ReadRegions18()=>n.Get<ISearchRegionTable>($"R:WorldRegions:{name}");
}
sealed class Regions(string name,ScriptedSearch n):ISearchRegionTable
{
    public override string ToString()=>name;
    public ISearchRegionImage AtStride1F88(int i)=>n.Get<ISearchRegionImage>($"M:RegionAt:{name}:{i}");
}
sealed class Region(string name,ScriptedSearch n):ISearchRegionImage
{
    public override string ToString()=>name;
    public int ReadI32(int o)=>n.Get<int>($"R:Region:{name}:{o:x}");
    public ISearchListImage ListAddressAt08()=>n.Get<ISearchListImage>($"M:ListAt08:{name}");
}
sealed class Node(string name,ScriptedSearch n):ISearchNodeImage
{
    public override string ToString()=>name;
    public int ReadI32(int o)=>n.Get<int>($"R:Node:{name}:{o:x}");
}
sealed class SearchList(string name):ISearchListImage { public override string ToString()=>name; }
