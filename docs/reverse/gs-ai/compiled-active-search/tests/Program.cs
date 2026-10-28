using System.Text.Json;
using GsAiStaticRecovery.Search;

int assertions=0,boundaryCalls=0,nativeCalls=0;
var cases=new List<object>();
void Eq<T>(T actual,T expected,string why)
{assertions++;if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"{why}: {actual} != {expected}");}
(ScriptedSearch N,ActiveSearchCore C,Actor A,Actor B,SearchList L,Node Node) Rig()
{var n=new ScriptedSearch();return(n,new(n),new("A",n),new("B",n),new("L"),new("node",n));}
void Done(string name,ScriptedSearch n)
{
    n.Done();boundaryCalls+=n.Trace.Count;nativeCalls+=n.Trace.Count(x=>x.StartsWith("N:"));
    cases.Add(new{name,strictBoundaryCalls=n.Trace.Count,exactTrace=n.Trace.ToArray()});
}
// Each rejection stage is explicit; no actual environment/predicate is computed.
void Candidate(ScriptedSearch n,Actor a,Actor b,Node node,int index,SearchPoint32 point,
    int reject=-1,bool special=false,bool bypass=false,uint uid=7,int relation=8,int attr=0)
{
    n.E($"R:Node:{node}:18",index);n.E($"N:Pool:{index}",reject==0?null:b);if(reject==0)return;
    n.E($"N:Uid:{b}",reject==1?0u:uid);if(reject==1)return;
    n.E($"R:Actor:{a}:15c",special?13:0);
    if(special){n.E($"N:Index:{b}",index);n.E($"N:Index:{a}",1);n.E($"N:RelationIndices:1:{index}:0",reject==2?0:relation);}
    else n.E($"N:Relation:{a}:{b}",reject==2?0:relation);
    if(reject==2)return;
    if(!bypass){n.E($"N:Gate:{b}",reject==3?0:1);if(reject==3)return;}
    n.E($"N:Action:{b}:5",reject==4?1:0);if(reject==4)return;
    n.E($"N:Action:{b}:6",reject==5?1:0);if(reject==5)return;
    n.E($"N:Attr:{b}:c2",reject==6?1:attr);if(reject==6)return;
    n.E($"N:Position:{b}",point);
}

{
    var(n,c,a,b,l,node)=Rig();bool threw=false;
    try{c.SearchOneList6422FE(a,100,8,l,0,0);}catch(InvalidOperationException){threw=true;}
    Eq(threw,true,"missing required environment fails closed");
    cases.Add(new{name="missing-boundary-fails-closed",strictBoundaryCalls=0,
        exactTrace=n.Trace.ToArray(),expectedRejectedUnscriptedAttempts=1});
}
{
    var(n,c,a,b,l,node)=Rig();n.E("N:Position:A",new SearchPoint32(1,2));n.E("N:First:L",null);
    Eq(c.SearchOneList6422FE(a,100,8,l,0,0),new ListSearchResult(null,65535),"empty still positions first");
    Done("empty-list-position-before-first",n);
}
for(int reject=0;reject<=6;reject++)
{
    var(n,c,a,b,l,node)=Rig();n.E("N:Position:A",new SearchPoint32());n.E("N:First:L",node);
    Candidate(n,a,b,node,2,new(1,1),reject);n.E("N:Next:node",null);
    Eq(c.SearchOneList6422FE(a,100,8,l,0,0),new ListSearchResult(null,65535),"ordered rejection short circuit");
    Done("reject-stage-"+reject,n);
}
{
    var(n,c,a,b,l,node)=Rig();n.E("N:Position:A",new SearchPoint32());n.E("N:First:L",node);
    n.E("R:Node:node:18",2);n.E("N:Pool:2",b);n.E("N:Uid:B",uint.MaxValue);n.E("N:Next:node",null);
    Eq(c.SearchOneList6422FE(a,100,8,l,uint.MaxValue,0).Actor,null,"excluded UID compares all32bits");
    Done("explicit-excluded-uid-all-bits",n);
}
foreach(bool special in new[]{false,true})
{
    var(n,c,a,b,l,node)=Rig();n.E("N:Position:A",new SearchPoint32());n.E("N:First:L",node);
    Candidate(n,a,b,node,2,new(3,4),special:special);n.E("N:Next:node",null);
    Eq(c.SearchOneList6422FE(a,100,8,l,0,0),new ListSearchResult(b,7),"relation branch retains order");
    Done("kind13-relation-"+special,n);
}
{
    var(n,c,a,b,l,node)=Rig();n.E("N:Position:A",new SearchPoint32());n.E("N:First:L",node);
    Candidate(n,a,b,node,2,new(3,4),bypass:true,relation:4,attr:-2);n.E("N:Next:node",null);
    Eq(c.SearchOneList6422FE(a,100,4,l,0,-1),new ListSearchResult(b,7),"nonzero bypass skips gate, mask and low attr bit exact");
    Done("nonzero-gate-bypass-mask4-even-negative-attr",n);
}
foreach(var f in new[]{
    (Name:"vision-below",Vision:10,X:9,Y:0,Distance:9,Win:true),
    (Name:"vision-equal",Vision:10,X:10,Y:0,Distance:10,Win:false),
    (Name:"vision-above",Vision:10,X:11,Y:0,Distance:11,Win:false),
    (Name:"cap-below",Vision:100000,X:65534,Y:0,Distance:65534,Win:true),
    (Name:"cap-equal",Vision:100000,X:65535,Y:0,Distance:65535,Win:false),
    (Name:"cap-above",Vision:100000,X:65536,Y:0,Distance:65536,Win:false),
    (Name:"abs-int-min",Vision:-1,X:int.MinValue,Y:0,Distance:int.MinValue,Win:true),
    (Name:"sum-overflow",Vision:0,X:int.MaxValue,Y:int.MaxValue,Distance:-2,Win:true)})
{
    var(n,c,a,b,l,node)=Rig();n.E("N:Position:A",new SearchPoint32());n.E("N:First:L",node);
    Candidate(n,a,b,node,2,new(f.X,f.Y));n.E("N:Next:node",null);
    Eq(c.SearchOneList6422FE(a,f.Vision,8,l,0,0),new ListSearchResult(f.Win?b:null,f.Win?f.Distance:65535),"strict wrap32 Manhattan/cap");
    Done(f.Name,n);
}
foreach(bool addNearer in new[]{false,true})
{
    var(n,c,a,b,l,node)=Rig();var other=new Actor("C",n);var next=new Node("next",n);
    n.E("N:Position:A",new SearchPoint32());n.E("N:First:L",node);
    Candidate(n,a,b,node,2,new(3,4));n.E("N:Next:node",next);
    Candidate(n,a,other,next,3,addNearer?new(2,0):new(-3,-4));n.E("N:Next:next",null);
    Eq(c.SearchOneList6422FE(a,100,8,l,0,0),new ListSearchResult(addNearer?other:b,addNearer?2:7),"strict nearer, ties keep first");
    Done("list-tie-or-nearer-"+addNearer,n);
}
{
    var(n,c,a,b,l,node)=Rig();var next=new Node("late",n);
    n.E("N:Position:A",new SearchPoint32());n.E("N:First:L",node);
    Candidate(n,a,b,node,2,new(0,0));n.E("N:Next:node",next);
    Candidate(n,a,b,next,2,new(1,0));n.E("N:Next:late",null);
    Eq(c.SearchOneList6422FE(a,100,8,l,0,0),new ListSearchResult(b,0),"zero distance is not an early exit");
    Done("next-fetched-after-callbacks-no-zero-early-exit",n);
}

// Whole own+8-neighbor scan. First/second neighbor observations deliberately
// differ, even changing nonnegative to negative. Different region-base handles are
// returned for destination and index calculation. These are opaque valid fixture
// handles, not an assertion that a negative native array index is normally valid.
void RegionalFixture(ScriptedSearch n,Actor a,Actor b,Actor c,Actor d,bool allTies=false)
{
    var worlds=new Worlds("WT",n);var world=new World("W",n);var own=new Regions("OWN",n);
    var ownRegion=new Region("own",n);var ownList=new SearchList("ownL");var ownNode=new Node("ownN",n);
    n.E("M:WorldTable",worlds);n.E("R:Actor:A:74",1);n.E("M:WorldAt:WT:1",world);
    n.E("R:WorldRegions:W",own);n.E("R:Actor:A:7c",10);n.E("M:RegionAt:OWN:10",ownRegion);n.E("M:ListAt08:own",ownList);
    n.E("N:Position:A",new SearchPoint32());n.E("N:First:ownL",ownNode);
    Candidate(n,a,b,ownNode,2,new(5,0));n.E("N:Next:ownN",null);
    for(int i=0;i<8;i++)
    {
        var guard=new Regions("G"+i,n);var gr=new Region("guard"+i,n);int o=0x128+4*i;
        n.E("R:WorldRegions:W",guard);n.E("R:Actor:A:7c",20+i);n.E($"M:RegionAt:G{i}:{20+i}",gr);
        n.E($"R:Region:guard{i}:{o:x}",i==0?0:i==1?2:-1);if(i>=2)continue;
        var dest=new Regions("DEST"+i,n);var indices=new Regions("IDX"+i,n);
        var sourceRegion=new Region("source"+i,n);var targetRegion=new Region("target"+i,n);
        var list=new SearchList("neighborL"+i);var node=new Node("neighborN"+i,n);int second=i==0?-3:4;
        n.E("R:WorldRegions:W",dest);n.E("R:WorldRegions:W",indices);n.E("R:Actor:A:7c",30+i);
        n.E($"M:RegionAt:IDX{i}:{30+i}",sourceRegion);n.E($"R:Region:source{i}:{o:x}",second);
        n.E($"M:RegionAt:DEST{i}:{second}",targetRegion);n.E($"M:ListAt08:target{i}",list);
        n.E("N:Position:A",new SearchPoint32(100,0));n.E($"N:First:neighborL{i}",node);
        Candidate(n,a,i==0?c:d,node,i+3,new(i==0||allTies?105:104,0));n.E($"N:Next:neighborN{i}",null);
    }
}
foreach(int wrapperMode in new[]{-1,0,1})
{
    var(n,core,a,b,l,node)=Rig();var c=new Actor("C",n);var d=new Actor("D",n);
    if(wrapperMode>=0)n.E("R:Actor:A:f10",50);
    RegionalFixture(n,a,b,c,d);
    if(wrapperMode<0)Eq(core.Search641C32(a,50),d,"raw search returns nearest before flags80000");
    else
    {
        n.E("N:Flags:D:80000",wrapperMode==1?0x80000:0);if(wrapperMode==0)n.E("N:Index:D",4);
        Eq(core.ProactiveIndexE0A656(a),wrapperMode==1?0:4,"final winner reject never retries runner-up");
    }
    Done("regional-rereads-final-wrapper-"+wrapperMode,n);
}
{
    var(n,core,a,b,l,node)=Rig();var c=new Actor("C",n);var d=new Actor("D",n);
    RegionalFixture(n,a,b,c,d,allTies:true);
    Eq(core.Search641C32(a,50),b,"equal nearest in both later regions retains own-region first winner");
    Done("cross-region-ties-retain-own-region-first",n);
}
{
    var(n,core,a,b,l,node)=Rig();var worlds=new Worlds("WT",n);var world=new World("W",n);
    var regions=new Regions("R",n);var region=new Region("r",n);
    n.E("R:Actor:A:f10",100);n.E("M:WorldTable",worlds);n.E("R:Actor:A:74",0);n.E("M:WorldAt:WT:0",world);
    n.E("R:WorldRegions:W",regions);n.E("R:Actor:A:7c",0);n.E("M:RegionAt:R:0",region);n.E("M:ListAt08:r",l);
    n.E("N:Position:A",new SearchPoint32());n.E("N:First:L",null);
    for(int i=0;i<8;i++)
    {
        n.E("R:WorldRegions:W",regions);n.E("R:Actor:A:7c",0);n.E("M:RegionAt:R:0",region);
        n.E($"R:Region:r:{0x128+4*i:x}",-1);
    }
    Eq(core.ProactiveIndexE0A656(a),0,"null winner skips final flags/index and does not rescan");
    Done("empty-region-eight-negative-slots-null-winner",n);
}
Console.WriteLine(JsonSerializer.Serialize(new{
    status="PASS",scenarios=cases.Count,assertions,strictBoundaryCalls=boundaryCalls,strictNativeCalls=nativeCalls,
    cases,expectedRejectedUnscriptedAttempts=1,originalExecuted=false,originalEmulated=false,productionAdapterProvided=false,
    scope="injected native/storage traces of four recovered search functions; no live data or formal equivalence"
},new JsonSerializerOptions{WriteIndented=true}));
