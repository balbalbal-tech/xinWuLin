using System.Text.Json;
using GsAiStaticRecovery.Search;

// Independent audit inputs/countermodels. Does not import the author's tests or
// assert their declared totals. Countermodels are intentionally WRONG rewrites,
// not an emulator/reference execution of the original GS.
int checks=0;var cases=new List<object>();
void Eq<T>(T actual,T expected,string why)
{checks++;if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"{why}: {actual} != {expected}");}
void Seq(IEnumerable<string> actual,params string[] expected)
    =>Eq(string.Join("|",actual),string.Join("|",expected),"independently derived observation order");
(EnvironmentModel E,ActiveSearchCore Core,A Self) Rig()
{
    var e=new EnvironmentModel();var a=e.Actor("A",new(1,101,0,0,0,0,0,0,0),new());
    a.Set(0x74,0);a.Set(0x7c,0);a.Set(0x15c,0);a.Set(0xf10,100);
    return(e,new(e),a);
}
A Target(EnvironmentModel e,string name,int index,SearchPoint32 p,int flags=0)
    =>e.Actor(name,new(index,(uint)(100+index),1,0,0,0,flags,8,8),p);
(L List,Dictionary<string,N> Nodes) Chain(EnvironmentModel e,params A[] actors)
{
    var nodes=new Dictionary<string,N>();N? previous=null,first=null;
    foreach(A actor in actors)
    {
        var node=new N("n"+actor.Name,e,actor.Data.Index){NextNode=null};nodes.Add(actor.Name,node);
        if(previous!=null)previous.NextNode=node;else first=node;previous=node;
    }
    return(new L("L",first),nodes);
}
int[] None()=>new[]{-1,-1,-1,-1,-1,-1,-1,-1};
void OwnWorld(EnvironmentModel e,L list)
{
    var rt=new RT("T",e);rt.Regions[0]=new R("r0",e,list,None());e.Worlds.Worlds[0]=new W("W",e,rt);
}
void Save(string name,EnvironmentModel e,object observed,object incorrectAlternative,bool domain=true)
    =>cases.Add(new{name,ordinaryDomain=domain,observed,incorrectAlternative,trace=e.Log.ToArray(),originalExecuted=false});
void Numeric(string name,SearchPoint32 self,SearchPoint32 target,int vision,bool win,int distance,
    bool wrongWin,string wrongMeaning)
{
    var(e,c,a)=Rig();a.Point=self;var b=Target(e,"B",2,target);var(list,nodes)=Chain(e,b);
    ListSearchResult r=c.SearchOneList6422FE(a,vision,8,list,0,0);
    Eq(ReferenceEquals(r.Actor,b),win,"native signed arithmetic expected winner");
    Eq(r.Distance,win?distance:65535,"native distance or unchanged DWORD sentinel");
    Eq(wrongWin!=win,true,"wrong rewrite must be distinguished");
    Seq(e.Log,"Pos:A","First:L","Node:nB:18","Pool:2","Uid:B","A:A:15c",
        "Rel:A:B","Gate:B","Action:B:5","Action:B:6","Attr:B:c2","Pos:B","Next:nB");
    Save(name,e,new{winner=win?"B":null,distance=r.Distance},new{wrongMeaning,wrongWinner=wrongWin?"B":null});
}
{
    int d=65536,vision=100000;int truncated=unchecked((ushort)d);
    Numeric("not-a-ushort-distance",new(),new(d,0),vision,false,d,
        truncated<vision&&truncated<65535,"cast each distance to ushort before comparison");
}
Numeric("65535-is-exclusive-signed-best",new(),new(65535,0),100000,false,65535,true,
    "replace strictly-smaller best with <=");
{
    int d=-2,vision=0;
    Numeric("signed-overflow-not-unsigned-distance",new(),new(int.MaxValue,int.MaxValue),vision,true,d,
        unchecked((uint)d)<unchecked((uint)vision)&&unchecked((uint)d)<65535u,"compare wrapped result as unsigned");
}
Numeric("vision-equality-rejects",new(),new(10,0),10,false,10,true,"change distance<vision to <=");
{
    long wide=Math.Abs((long)int.MaxValue-int.MinValue);
    Numeric("subtract-wraps-before-absolute",new(int.MaxValue,0),new(int.MinValue,0),10,true,1,
        wide<10&&wide<65535,"widen subtraction to Int64 before absolute");
}
{
    var(e,c,a)=Rig();var b=Target(e,"B",2,new(int.MinValue,0));var(list,nodes)=Chain(e,b);
    var r=c.SearchOneList6422FE(a,1,8,list,0,0);Eq(r,new ListSearchResult(b,int.MinValue),"INT_MIN absolute remains INT_MIN");
    bool throws=false;try{_=Math.Abs(int.MinValue);}catch(OverflowException){throws=true;}
    Eq(throws,true,"Math.Abs countermodel throws instead");
    Save("abs-int-min-is-not-MathAbs",e,new{winner="B",r.Distance},new{wrongMeaning="Math.Abs(int)",throws});
}
{
    var(e,c,a)=Rig();var b=Target(e,"B",2,new(3,4));var d=Target(e,"C",3,new(-3,-4));var(list,nodes)=Chain(e,b,d);
    var r=c.SearchOneList6422FE(a,100,8,list,0,0);Eq(r.Actor,b,"first wins exact Manhattan tie");Eq(r.Distance,7,"Manhattan not Euclidean");
    Save("equal-node-distance-does-not-replace",e,new{winner="B",r.Distance},new{wrongMeaning="<= best",winner="C"});
}
{
    var(e,c,a)=Rig();var b=Target(e,"B",2,new(1,0),0x80000);var d=Target(e,"C",3,new(2,0));var(list,nodes)=Chain(e,b,d);OwnWorld(e,list);
    Eq(c.Search641C32(a,100),b,"raw search must return flagged nearest");e.Log.Clear();
    Eq(c.ProactiveIndexE0A656(a),0,"final flagged winner rejected");
    Seq(e.Log.Where(x=>x.StartsWith("Flags:")),"Flags:B:80000");
    Eq(e.Log.Any(x=>x.StartsWith("Index:")),false,"no fallback index getter");
    Eq(e.Log.Count(x=>x=="Root"),1,"one search only");
    // Both deliberately wrong policies choose the existing unflagged runner-up.
    int wrongPrefilter=d.Data.Index,wrongRetry=d.Data.Index;
    Eq(wrongPrefilter==0||wrongRetry==0,false,"negative models have different externally visible index");
    Save("final-winner-not-prefilter-or-retry",e,new{index=0},new{wrongPrefilter,wrongRetry,runnerUp="C"});
}
{
    var(e,c,a)=Rig();var b=Target(e,"B",2,new(10,0));var d=Target(e,"C",3,new(102,0));
    var(l0,n0)=Chain(e,b);var(l1,n1)=Chain(e,d);var rt=new RT("T",e);
    rt.Regions[0]=new R("r0",e,l0,new[]{1,-1,-1,-1,-1,-1,-1,-1});rt.Regions[1]=new R("r1",e,l1,None());
    e.Worlds.Worlds[0]=new W("W",e,rt);b.OnRelation=()=>a.Point=new(100,0);
    Eq(c.Search641C32(a,50),d,"each list obtains new self position after opaque relation effect");
    Eq(e.Log.Count(x=>x=="Pos:A"),2,"one self position per visited list");
    Save("self-position-fresh-for-each-list",e,new{winner="C",distance=2},new{wrongMeaning="reuse entire-search self point",winner="B"});
}
{
    var(e,c,a)=Rig();var b=Target(e,"B",2,new(5,0));var d=Target(e,"C",3,new(3,0));var(list,nodes)=Chain(e,b,d);
    b.OnRelation=()=>a.Point=new(100,0);
    var r=c.SearchOneList6422FE(a,50,8,list,0,0);Eq(r.Actor,d,"within same list original captured self point remains");
    Eq(r.Distance,3,"no callback-induced recenter inside list");Eq(e.Log.Count(x=>x=="Pos:A"),1,"single list caches own point");
    Save("self-position-not-reread-for-each-node",e,new{winner="C",r.Distance},new{wrongMeaning="reread self before each node",winner="B"});
}
{
    var(e,c,a)=Rig();var b=Target(e,"B",2,new(5,0));var old=Target(e,"C",3,new(0,0));var fresh=Target(e,"D",4,new(1,0));
    var(list,nodes)=Chain(e,b,old);var replacement=new N("nD",e,4){NextNode=null};
    b.OnRelation=()=>nodes["B"].NextNode=replacement;
    var r=c.SearchOneList6422FE(a,100,8,list,0,0);Eq(r.Actor,fresh,"Next read after candidate callbacks sees replacement");
    Eq(e.Log.Contains("Uid:C"),false,"prefetched old next must not be processed");
    Eq(e.Log.IndexOf("Next:nB")>e.Log.IndexOf("Rel:A:B"),true,"post-callback next timing");
    Save("next-not-prefetched-before-candidate",e,new{winner="D"},new{wrongMeaning="prefetch next before relation",winner="C"});
}
{
    var(e,c,a)=Rig();var correct=Target(e,"C",3,new(4,0));var cached=Target(e,"D",4,new(1,0));
    var(lc,nc)=Chain(e,correct);var(ld,nd)=Chain(e,cached);var empty=new L("empty",null);
    var own=new RT("OWN",e);own.Regions[0]=new R("own",e,empty,None());
    var guard=new RT("GUARD",e);guard.Regions[1]=new R("guard1",e,empty,new[]{1,-1,-1,-1,-1,-1,-1,-1});guard.Regions[2]=new R("guard2",e,empty,None());
    var index=new RT("INDEX",e);index.Regions[2]=new R("index",e,empty,new[]{3,-1,-1,-1,-1,-1,-1,-1});
    var destination=new RT("DEST",e);destination.Regions[3]=new R("correct",e,lc,None());destination.Regions[1]=new R("cached",e,ld,None());
    var world=new W("W",e,own);int bases=0;world.Read=()=>++bases switch{1=>own,2=>guard,3=>destination,4=>index,_=>guard};e.Worlds.Worlds[0]=world;
    int regions=0;a.Fields[0x7c]=()=>++regions switch{1=>0,2=>1,_=>2};
    correct.OnRelation=()=>a.Set(0x74,99); // does not change the captured world pointer
    Eq(c.Search641C32(a,100),correct,"valid but different positive second neighbor uses destination base");
    var structural=e.Log.Where(x=>x.StartsWith("W:")||x.StartsWith("RT:")||x.StartsWith("R:")||x.StartsWith("List:")||x=="A:A:7c");
    Seq(structural.Take(15),"W:W:18","A:A:7c","RT:OWN:0","List:own:8",
        "W:W:18","A:A:7c","RT:GUARD:1","R:guard1:128","W:W:18","W:W:18",
        "A:A:7c","RT:INDEX:2","R:index:128","RT:DEST:3","List:correct:8");
    Eq(bases,11,"own +8 guard reads +2 positive-branch base rereads");Eq(regions,10,"own +8 guard source indices +1 positive-branch reread");
    Eq(e.Log.Count(x=>x=="A:A:74"),1,"world selected once even after relation effect");Eq(a.Fields[0x74](),99,"world field actually changed in fixture");
    Save("neighbor-and-base-rereads-with-valid-positive-indices",e,new{winner="C",bases,regions},
        new{wrongMeaning="reuse first neighbor1 instead of second3",winner="D"});
}
{
    var(e,c,a)=Rig();a.Set(0x15c,13);var b=Target(e,"B",2,new(1,0));b.Data=b.Data with{PointerRelation=0,IndexRelation=8};var(list,nodes)=Chain(e,b);
    var ordinary=c.SearchOneList6422FE(a,100,8,list,0,0);Eq(ordinary.Actor,b,"value API leaves actor kind13 unchanged");
    // One self-written countermodel store for native outBest aliasing actor+15c.
    // Native642340 writes this BEFORE Position/First/UID/kind. No original runs.
    a.Set(0x15c,65535);e.Log.Clear();var aliasedTail=c.SearchOneList6422FE(a,100,8,list,0,0);
    Eq(aliasedTail.Actor,null,"aliased initial store selects pointer relation0 instead");
    Eq(a.Fields[0x15c](),65535,"countermodel initial DWORD store visible");
    Save("out-of-domain-outBest-aliases-actor15c",e,new{valueApiWinner="B"},
        new{outBestAliases="actor+15c",initialStore=65535,winner=(string?)null},domain:false);
}
// Additional independent data-driven branch checks. Expected prefix is derived
// from native call order, not the author's queued fake or original case labels.
foreach(string rejected in new[]{"pool","uid","relation","gate","action5","action6","attr"})
{
    var(e,c,a)=Rig();var b=Target(e,"B",2,new(1,0));var(list,nodes)=Chain(e,b);
    string last;
    switch(rejected)
    {
        case "pool":e.Pool[2]=null;last="Pool:2";break;
        case "uid":b.Data=b.Data with{Uid=0};last="Uid:B";break;
        case "relation":b.Data=b.Data with{PointerRelation=0};last="Rel:A:B";break;
        case "gate":b.Data=b.Data with{Gate=0};last="Gate:B";break;
        case "action5":b.Data=b.Data with{Action5=1};last="Action:B:5";break;
        case "action6":b.Data=b.Data with{Action6=1};last="Action:B:6";break;
        default:b.Data=b.Data with{AttributeC2=3};last="Attr:B:c2";break;
    }
    var r=c.SearchOneList6422FE(a,100,8,list,0,0);Eq(r.Actor,null,"eligibility rejection");Eq(r.Distance,65535,"no best write on rejected candidate");
    string[] ordered={"Pos:A","First:L","Node:nB:18","Pool:2","Uid:B","A:A:15c","Rel:A:B","Gate:B","Action:B:5","Action:B:6","Attr:B:c2"};
    Seq(e.Log,ordered.Take(Array.IndexOf(ordered,last)+1).Concat(new[]{"Next:nB"}).ToArray());
    Save("independent-rejection-"+rejected,e,new{winner=(string?)null},new{invalidRewrite="continue into later callees after rejection"});
}
{
    var(e,c,a)=Rig();var b=Target(e,"B",2,new(1,0));b.Data=b.Data with{PointerRelation=4,Gate=0};var(list,nodes)=Chain(e,b);
    Eq(c.SearchOneList6422FE(a,100,4,list,0,-2).Actor,b,"nonzero bypass does not call rejecting gate");
    Eq(e.Log.Contains("Gate:B"),false,"gate call skipped, not called then ignored");
    Save("independent-nonzero-bypass-mask4",e,new{winner="B"},new{invalidRewrite="always invoke gate",winner=(string?)null});
}
foreach(bool empty in new[]{true,false})
{
    var(e,c,a)=Rig();var b=Target(e,"B",2,new(1,0));var(list,nodes)=Chain(e,empty?Array.Empty<A>():new[]{b});OwnWorld(e,list);
    Eq(c.ProactiveIndexE0A656(a),empty?0:2,"outer null/nonflagged result");
    Seq(e.Log.Where(x=>x.StartsWith("Flags:")||x.StartsWith("Index:")),
        empty?Array.Empty<string>():new[]{"Flags:B:80000","Index:B"});
    Save("independent-outer-empty-"+empty,e,new{index=empty?0:2},new{invalidRewrite="call flags on null or index before flags"});
}
{
    var(e,c,a)=Rig();var b=Target(e,"B",2,new(3,4));var d=Target(e,"C",3,new(-3,-4));
    var(l0,n0)=Chain(e,b);var(l1,n1)=Chain(e,d);var rt=new RT("T",e);
    rt.Regions[0]=new R("r0",e,l0,new[]{1,-1,-1,-1,-1,-1,-1,-1});rt.Regions[1]=new R("r1",e,l1,None());e.Worlds.Worlds[0]=new W("W",e,rt);
    Eq(c.Search641C32(a,100),b,"cross-region strict tie retains own-region winner");
    Save("independent-cross-region-tie",e,new{winner="B"},new{wrongMeaning="replace region best on <=",winner="C"});
}
Console.WriteLine(JsonSerializer.Serialize(new{
    status="PASS",scenarios=cases.Count,explicitChecks=checks,cases,
    originalExecuted=false,originalEmulated=false,authorTestsImported=false,
    ordinaryDomainMismatchFound=false,formalEquivalenceProven=false,
    scope="Independent hypothetical fixtures and deliberately incorrect rewrite countermodels; no native execution"
},new JsonSerializerOptions{WriteIndented=true}));
