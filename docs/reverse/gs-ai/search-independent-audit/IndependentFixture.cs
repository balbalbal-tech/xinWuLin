using GsAiStaticRecovery.Search;

// Independently written stateful TEST FIXTURE. Does not import the author's
// ScriptedSearch/Program/case labels. Every native return is explicit fixture
// data; unsupported offsets/selectors/identities throw. Not a live adapter.
sealed record Facts(int Index,uint Uid,int Gate,int Action5,int Action6,int AttributeC2,
    int Flags,int PointerRelation,int IndexRelation);
sealed class A(string name,EnvironmentModel e,Facts facts,SearchPoint32 point):ISearchActorImage
{
    public string Name=>name;public Facts Data=facts;public SearchPoint32 Point=point;
    public Dictionary<int,Func<int>> Fields=new();public Action? OnRelation;
    public void Set(int offset,int value)=>Fields[offset]=()=>value;
    public int ReadI32(int offset){e.Log.Add($"A:{name}:{offset:x}");return Fields[offset]();}
}
sealed class N(string name,EnvironmentModel e,int index):ISearchNodeImage
{
    public string Name=>name;public N? NextNode;
    public int ReadI32(int offset)
    {if(offset!=0x18)throw new Exception("unknown node offset");e.Log.Add($"Node:{name}:18");return index;}
}
sealed class L(string name,N? first):ISearchListImage {public string Name=>name;public N? First=first;}
sealed class R(string name,EnvironmentModel e,L list,int[] neighbors):ISearchRegionImage
{
    public int ReadI32(int offset)
    {if(offset<0x128||offset>0x144||(offset&3)!=0)throw new Exception("unknown region offset");e.Log.Add($"R:{name}:{offset:x}");return neighbors[(offset-0x128)/4];}
    public ISearchListImage ListAddressAt08(){e.Log.Add($"List:{name}:8");return list;}
}
sealed class RT(string name,EnvironmentModel e):ISearchRegionTable
{
    public Dictionary<int,R> Regions=new();
    public ISearchRegionImage AtStride1F88(int index){e.Log.Add($"RT:{name}:{index}");return Regions[index];}
}
sealed class W(string name,EnvironmentModel e,RT initial):ISearchWorldImage
{
    public Func<RT> Read=()=>initial;
    public ISearchRegionTable ReadRegions18(){e.Log.Add($"W:{name}:18");return Read();}
}
sealed class WT(EnvironmentModel e):ISearchWorldTable
{
    public Dictionary<int,W> Worlds=new();
    public ISearchWorldImage AtStrideC70(int index){e.Log.Add($"WT:{index}");return Worlds[index];}
}
sealed class EnvironmentModel:IActiveSearchNative
{
    public List<string> Log=new();public Dictionary<int,A?> Pool=new();public WT Worlds;
    public EnvironmentModel(){Worlds=new(this);}
    public A Actor(string name,Facts f,SearchPoint32 point)
    {var a=new A(name,this,f,point);Pool.Add(f.Index,a);return a;}
    static A Actor(ISearchActorImage a)=>a as A??throw new Exception("unknown actor type");
    public ISearchWorldTable ReadWorldTable641AD3(){Log.Add("Root");return Worlds;}
    public SearchPoint32 Position5FFC8A(ISearchActorImage a){var x=Actor(a);Log.Add("Pos:"+x.Name);return x.Point;}
    public ISearchNodeImage? First4F23A8(ISearchListImage list){var x=(L)list;Log.Add("First:"+x.Name);return x.First;}
    public ISearchNodeImage? Next4F230C(ISearchNodeImage node){var x=(N)node;Log.Add("Next:"+x.Name);return x.NextNode;}
    public ISearchActorImage? PoolLookup4BB42E(int index){Log.Add("Pool:"+index);return Pool[index];}
    public uint Uid4B9ECA(ISearchActorImage a){var x=Actor(a);Log.Add("Uid:"+x.Name);return x.Data.Uid;}
    public int Index4D48BC(ISearchActorImage a){var x=Actor(a);Log.Add("Index:"+x.Name);return x.Data.Index;}
    public int Relation4C8DC8(ISearchActorImage a,ISearchActorImage b)
    {var x=Actor(a);var y=Actor(b);Log.Add($"Rel:{x.Name}:{y.Name}");y.OnRelation?.Invoke();return y.Data.PointerRelation;}
    public int Relation4C8F0A(int a,int b,int zero)
    {if(zero!=0)throw new Exception("unexpected relation arg");Log.Add($"RelIndex:{a}:{b}:0");var x=Pool[b]??throw new Exception();x.OnRelation?.Invoke();return x.Data.IndexRelation;}
    public int CandidateGate5D0B00(ISearchActorImage a){var x=Actor(a);Log.Add("Gate:"+x.Name);return x.Data.Gate;}
    public int ActionEquals4D4906(ISearchActorImage a,int action)
    {var x=Actor(a);Log.Add($"Action:{x.Name}:{action}");return action switch{5=>x.Data.Action5,6=>x.Data.Action6,_=>throw new Exception("unconfigured action")};}
    public int Attribute4D483A(ISearchActorImage a,int attribute)
    {if(attribute!=0xc2)throw new Exception("unconfigured attr");var x=Actor(a);Log.Add("Attr:"+x.Name+":c2");return x.Data.AttributeC2;}
    public int Flags1448And4D48E2(ISearchActorImage a,int mask)
    {if(mask!=0x80000)throw new Exception("unconfigured mask");var x=Actor(a);Log.Add("Flags:"+x.Name+":80000");return x.Data.Flags&mask;}
}
