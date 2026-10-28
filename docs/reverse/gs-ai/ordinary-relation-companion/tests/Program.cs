using System.Text.Json;
using GsAiStaticRecovery.Relations;
int assertions=0,operations=0;var cases=new List<object>();
void Eq<T>(T actual,T expected,string why)
{assertions++;if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"{why}: {actual}!={expected}");}
(ScriptedRelation N,OrdinaryRelationCore Core,Actor A,Actor B,Context X,Context Y,Manager M,Entry E,Token F,Token End,Table T) Rig()
{
    var n=new ScriptedRelation();var e=new Entry("E",n);var f=new Token("F");n.Entries[f]=e;
    return(n,new(n),new("A",n),new("B",n),new("X",1,1),new("Y",2,3),new("M",n),e,f,new("END"),new("T",n));
}
void Done(string name,ScriptedRelation n)
{n.Done();operations+=n.Trace.Count;cases.Add(new{name,strictOperations=n.Trace.Count,exactTrace=n.Trace.ToArray()});}
void Lookup(ScriptedRelation n,Context x,Context y,Manager m,Token found,Token end,bool miss=false)
{
    // Fixtures below use fixed X=1,Y=2 except the explicitly separate equal-ID test.
    n.E("ContextIndex:"+x,x.Index);n.E("ContextIndex:"+y,y.Index);
    n.E("Find:M:131073",miss?end:found);n.E("End:M",end);
    n.E(miss?"Equals:END:END":"Equals:F:END",miss?(byte)1:(byte)0);
}
void ActorContextPrefix(ScriptedRelation n,Actor a,Actor b,Context x,Context y,Manager m,
    IRelationContextImage? reloadFirst,IRelationContextImage? reloadSecond)
{
    n.E("Actor32:A:15c",2);n.E("Actor32:B:15c",3);
    n.E("ContextPtr:A",x);n.E("ContextPtr:B",y);
    n.E("ContextPtr:B",reloadSecond);n.E("ContextPtr:A",reloadFirst);n.E("ManagerRoot",m);
}
foreach(var item in new[]{(A:1,B:2,K:131073),(A:2,B:1,K:131073),(A:7,B:7,K:458759),
    (A:-1,B:2,K:131071),(A:2,B:-1,K:131071),(A:int.MinValue,B:0,K:int.MinValue),
    (A:int.MaxValue,B:int.MaxValue,K:2147418111)})
{
    var(n,c,a,b,x,y,m,e,f,end,t)=Rig();x.Index=item.A;y.Index=item.B;
    n.E("ContextIndex:X",item.A);n.E("ContextIndex:Y",item.B);
    Eq(c.PairKey96A6E6(x,y),item.K,"signed compare, shift+add wraps, no ushort/OR repair");
    Done($"pair-key-{item.A}-{item.B}",n);
}
foreach(int mode in new[]{0,1,2})
{
    var(n,c,a,b,x,y,m,e,f,end,t)=Rig();
    Eq(c.ContextRelation96A358(m,mode==0||mode==2?null:x,mode==1||mode==2?null:y),0,"null context short circuit");
    Done("null-context-"+mode,n);
}
{
    var(n,c,a,b,x,y,m,e,f,end,t)=Rig();Eq(c.ContextRelation96A358(m,x,x),4,"same pointer returns4 without key/map");Done("same-context-pointer",n);
}
{
    var(n,c,a,b,x,y,m,e,f,end,t)=Rig();x.Fallback=9;y.Index=1;
    n.E("ContextIndex:X",1);n.E("ContextIndex:Y",1);n.E("Find:M:65537",end);n.E("End:M",end);n.E("Equals:END:END",(byte)1);n.E("Fallback:X",9);
    Eq(c.ContextRelation96A358(m,x,y),9,"equal identifiers do not imply same pointer");Done("different-context-pointers-equal-identifiers",n);
}
{
    var(n,c,a,b,x,y,m,e,f,end,t)=Rig();x.Fallback=-9;Lookup(n,x,y,m,f,end,miss:true);n.E("Fallback:X",-9);
    Eq(c.ContextRelation96A358(m,x,y),-9,"miss fallback uses first context, not hardcoded1");Done("missing-map-entry-first-fallback",n);
}
{
    var(n,c,a,b,x,y,m,e,f,end,t)=Rig();Lookup(n,x,y,m,f,end);
    n.E("Deref:F",e);n.E("Entry64:E:10",0L);n.E("Deref:F",e);n.E("Entry32:E:8",8);
    Eq(c.ContextRelation96A358(m,x,y),8,"zero threshold skips second threshold and manager load");Done("zero-threshold-no-manager-read",n);
}
foreach(var item in new[]{
    (Name:"future",First:11L,Second:11L,Now:10L,Valid:true),
    (Name:"equal",First:10L,Second:10L,Now:10L,Valid:false),
    (Name:"past",First:9L,Second:9L,Now:10L,Valid:false),
    (Name:"negative-expired",First:-1L,Second:-1L,Now:0L,Valid:false),
    (Name:"negative-valid",First:-1L,Second:-1L,Now:-2L,Valid:true),
    (Name:"signed-min",First:long.MinValue,Second:long.MinValue,Now:long.MaxValue,Valid:false),
    (Name:"signed-max",First:long.MaxValue,Second:long.MaxValue,Now:long.MinValue,Valid:true),
    (Name:"fresh-second-observation",First:100L,Second:50L,Now:75L,Valid:false),
    (Name:"second-zero-expires",First:100L,Second:0L,Now:1L,Valid:false),
    (Name:"second-zero-still-signed",First:100L,Second:0L,Now:-1L,Valid:true)})
{
    var(n,c,a,b,x,y,m,e,f,end,t)=Rig();Lookup(n,x,y,m,f,end);
    n.E("Deref:F",e);n.E("Entry64:E:10",item.First);n.E("Deref:F",e);n.E("Entry64:E:10",item.Second);n.E("Manager64:M:0",item.Now);
    if(item.Valid){n.E("Deref:F",e);n.E("Entry32:E:8",13);}
    else
    {
        // Unknown erase may change backing; known fallback getter reads afterward.
        n.E("Erase:M:F",null,()=>x.Fallback=9);n.E("Fallback:X",9);
    }
    Eq(c.ContextRelation96A358(m,x,y),item.Valid?13:9,"signed64 strict deadline predicate");
    Done("threshold-"+item.Name,n);
}
foreach(int mode in new[]{0,1})
{
    var(n,c,a,b,x,y,m,e,f,end,t)=Rig();n.E("Actor32:A:15c",2);n.E("Actor32:B:15c",3);
    n.E("ContextPtr:A",mode==0?null:x);if(mode==1)n.E("ContextPtr:B",null);
    n.E("Actor32:A:15c",2);n.E("Actor32:B:15c",3);n.E("TableRoot",t);n.E("Table32:T:35",8);
    Eq(c.Relation4C8DC8(a,b),8,"missing context chooses table with fresh kinds");Done("table-context-shortcircuit-"+mode,n);
}
foreach(int mode in new[]{0,1,2})
{
    var(n,c,a,b,x,y,m,e,f,end,t)=Rig();ActorContextPrefix(n,a,b,x,y,m,mode==2?null:x,mode==0?x:mode==1?null:y);
    Eq(c.Relation4C8DC8(a,b),mode==0?4:0,"reloaded contexts determine same/null path, not earlier check values");Done("check-versus-reloaded-context-"+mode,n);
}
foreach(int fallback in new[]{0,1,-7,8})
{
    var(n,c,a,b,x,y,m,e,f,end,t)=Rig();x.Fallback=fallback;ActorContextPrefix(n,a,b,x,y,m,x,y);
    Lookup(n,x,y,m,f,end,miss:true);n.E("Fallback:X",fallback);
    if(fallback==1)
    {n.E("Actor32:A:15c",4);n.E("Actor32:B:15c",5);n.E("TableRoot",t);n.E("Table32:T:69",32);}
    Eq(c.Relation4C8DC8(a,b),fallback==1?32:fallback,"only relation1 falls back to kind matrix");Done("wrapper-override-"+fallback,n);
}
{
    var(n,c,a,b,x,y,m,e,f,end,t)=Rig();var aa=new Actor("AA",n);var bb=new Actor("BB",n);
    n.E("Actor32:A:15c",7);n.E("Actor32:A:e8",9);n.E("Pool:9",aa);
    n.E("Actor32:B:15c",7);n.E("Actor32:B:e8",10);n.E("Pool:10",bb);
    n.E("ContextPtr:AA",null);n.E("Actor32:AA:15c",4);n.E("Actor32:BB:15c",5);n.E("TableRoot",t);n.E("Table32:T:69",8);
    Eq(c.Relation4C8DC8(a,b),8,"both replacement actors used, in first-then-second order");Done("kind7-both-pool-replacements",n);
}
{
    var(n,c,a,b,x,y,m,e,f,end,t)=Rig();n.E("Actor32:A:15c",7);n.E("Actor32:A:e8",0);n.E("Pool:0",null);n.E("Actor32:B:15c",3);
    n.E("ContextPtr:A",null);n.E("Actor32:A:15c",7);n.E("Actor32:B:15c",3);n.E("TableRoot",t);n.E("Table32:T:115",4);
    Eq(c.Relation4C8DC8(a,b),4,"null pool result retains original actor; zero index not pre-rejected");Done("kind7-null-pool-retains-original",n);
}
{
    var(n,c,a,b,x,y,m,e,f,end,t)=Rig();var aa=new Actor("AA",n);
    n.E("Actor32:A:15c",7);n.E("Actor32:A:e8",9);n.E("Pool:9",aa);n.E("Actor32:B:15c",3);
    n.E("ContextPtr:AA",null);n.E("Actor32:AA:15c",7);n.E("Actor32:B:15c",3);n.E("TableRoot",t);n.E("Table32:T:115",8);
    Eq(c.Relation4C8DC8(a,b),8,"replacement kind7 is not recursively replaced");Done("kind7-single-level-only",n);
}
{
    var(n,c,a,b,x,y,m,e,f,end,t)=Rig();n.E("Actor32:A:15c",2);n.E("Actor32:B:15c",7);n.E("Actor32:B:e8",-1);n.E("Pool:-1",null);
    n.E("ContextPtr:A",null);n.E("Actor32:A:15c",2);n.E("Actor32:B:15c",7);n.E("TableRoot",t);n.E("Table32:T:39",8);
    Eq(c.Relation4C8DC8(a,b),8,"second pool null retains original second actor; negative index is not pre-rejected");Done("kind7-second-null-pool-retains-original",n);
}
foreach(var item in new[]{(Row:0,Column:0,Index:0L,Result:1),(Row:15,Column:15,Index:255L,Result:-1)})
{
    var(n,c,a,b,x,y,m,e,f,end,t)=Rig();n.E("Actor32:A:15c",item.Row);n.E("Actor32:B:15c",item.Column);n.E("ContextPtr:A",null);
    n.E("Actor32:A:15c",item.Row);n.E("Actor32:B:15c",item.Column);n.E("TableRoot",t);n.E("Table32:T:"+item.Index,item.Result);
    Eq(c.Relation4C8DC8(a,b),item.Result,"matrix boundary address and uninterpreted result");Done("table-edge-"+item.Index,n);
}
Console.WriteLine(JsonSerializer.Serialize(new{
    status="PASS",scenarios=cases.Count,assertions,strictBoundaryOperations=operations,cases,
    originalExecuted=false,originalEmulated=false,productionAdapterProvided=false,
    scope="instruction-backed caller/key control flow with explicit hypothetical native/storage observations; no original relation table"
},new JsonSerializerOptions{WriteIndented=true}));
