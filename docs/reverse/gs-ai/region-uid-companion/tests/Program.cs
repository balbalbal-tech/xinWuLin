using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using GsAiStaticRecovery.RegionUid;
int checks=0,ops=0;var regionRows=new List<object>();var listRows=new List<object>();var nextRows=new List<object>();var negativeRows=new List<object>();
void Eq<T>(T actual,T expected,string why){checks++;if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"{why}: {actual}!={expected}");}
string Hash(Script s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('\n',s.Trace)))).ToLowerInvariant();
object Row(string name,int value,Script s,string domain)
{ops+=s.Trace.Count;return new{name,value,operations=s.Trace.Count,traceSha256=Hash(s),trace=s.Trace,domain};}
var regions=new List<RegionSpec>
{
 new("negative-world-no-root",0){World=-1},new("negative-region-no-root",0){Region=-1},
 new("own08-first-positive-stops",7){Own08=new("match",7)},
 new("own38-after-empty08",9){Own38=new("match",9)},
 new("own08-uid-match-return0-still-try38",9){Own08=new("match",0),Own38=new("match",9)},
 new("own08-negative-match-still-try38",9){Own08=new("match",-3),Own38=new("match",9)},
 new("last-negative-preserved-all-neighbors-skip",-5){Own08=new("match",-3),Own38=new("match",-5)},
 new("all-lists-empty-all-neighbors-negative",0),
 new("world-region-zero-not-rejected",4){World=0,Region=0,Own08=new("match",4)},
 new("intmax-world-region-address-not-int32-wrap",4){World=int.MaxValue,Region=int.MaxValue,Own08=new("match",4),Domain="address-projection-not-backing-allocation-validity"},
};
for(int i=0;i<8;i++)
{
 var c=new RegionSpec($"neighbor-{i}-08-first-positive",11+i);c.Neighbors[i]=new(){Check=3,Index08=3,List08=new("match",11+i)};regions.Add(c);
}
{
 var c=new RegionSpec("neighbor38-after08-nonpositive",21);c.Neighbors[0]=new(){Check=3,Index08=3,Index38=4,List08=new("match",-1),List38=new("match",21)};regions.Add(c);
}
{
 var c=new RegionSpec("neighbor0-index-is-valid",22);c.Neighbors[0]=new(){Check=0,Index08=0,List08=new("match",22)};regions.Add(c);
}
{
 var c=new RegionSpec("guard-index-not-cached-for-address",23){Domain="changing-index-observation-not-concurrency-equivalence"};c.Neighbors[0]=new(){Check=5,Index08=-1,List08=new("match",23)};regions.Add(c);
}
{
 var c=new RegionSpec("both-neighbor-list-indices-fresh",24);c.Neighbors[0]=new(){Check=5,Index08=2,Index38=7,List38=new("match",24)};regions.Add(c);
}
{
 var c=new RegionSpec("last-negative-from-final38-returned",-17);c.Neighbors[7]=new(){Check=0,Index08=0,Index38=0,List08=new("match",-3),List38=new("match",-17)};regions.Add(c);
}
{
 var c=new RegionSpec("all8-neighbors-both-lists-empty",0);for(int i=0;i<8;i++)c.Neighbors[i]=new(){Check=i,Index08=i,Index38=i};regions.Add(c);
}
{
 var c=new RegionSpec("duplicate-neighbor-not-deduplicated",25);c.Neighbors[0]=new(){Check=3,Index08=3,Index38=3};c.Neighbors[1]=new(){Check=3,Index08=3,List08=new("match",25)};regions.Add(c);
}
foreach(var c in regions)
{
 var s=new Script();Plan.Region(s,c);int actual=new RegionUidCore(new Roots(s)).RegionUid64140A(c.World,c.Region,c.Uid);
 Eq(actual,c.Expected,c.Name+" result");Eq(s.Remaining,0,c.Name+" exact sequence");regionRows.Add(Row(c.Name,actual,s,c.Domain));
}
var direct=new[]{
 (Name:"empty-mode1",Spec:new ListSpec(),Mode:1,Expected:0),
 (Name:"empty-mode0-first-before-mode",Spec:new ListSpec(),Mode:0,Expected:0),
 (Name:"actor-mode1-match",Spec:new ListSpec("match",7),Mode:1,Expected:7),
 (Name:"related-mode0-byte-identical-pool",Spec:new ListSpec("match",8),Mode:0,Expected:8),
 (Name:"negative-mode-is-actor-mode",Spec:new ListSpec("match",9),Mode:-1,Expected:9),
 (Name:"mode2-is-actor-mode",Spec:new ListSpec("match",10),Mode:2,Expected:10),
 (Name:"uid-bits-ffffffff-equal-signed-minus1",Spec:new ListSpec("match",11),Mode:1,Expected:11),
 (Name:"fresh-match-index0-not-cached5",Spec:new ListSpec("match",0),Mode:1,Expected:0),
 (Name:"fresh-match-index-negative",Spec:new ListSpec("match",int.MinValue),Mode:1,Expected:int.MinValue),
 (Name:"pool-index0-allowed",Spec:new ListSpec("match",12){InitialIndex=0},Mode:1,Expected:12),
 (Name:"mismatch-null-next",Spec:new ListSpec("miss-null"){ActualUid=0},Mode:1,Expected:0),
 (Name:"mismatch-tail-next",Spec:new ListSpec("miss-tail"){ActualUid=0},Mode:1,Expected:0),
 (Name:"two-nodes-first-miss-second-match",Spec:new ListSpec("miss-then-match",13){ActualUid=0},Mode:1,Expected:13),
 (Name:"related-two-nodes-first-miss-second-match",Spec:new ListSpec("miss-then-match",14){ActualUid=0},Mode:0,Expected:14)
};
foreach(var c in direct)
{
 var s=new Script();Node list=Plan.List(s,"L",c.Spec,0xffffffff,c.Mode);int actual=new RegionUidCore(new Roots(s)).FindUid6418F8(list,0xffffffff,c.Mode);
 Eq(actual,c.Expected,c.Name+" value");Eq(s.Remaining,0,c.Name+" exact sequence");listRows.Add(Row(c.Name,actual,s,"finite-valid-access-hypothetical-pointer-observations"));
}
foreach(string kind in new[]{"first-null","second-referent-next-null","third-different","third-null"})
{
 var s=new Script();var node=new Node(s,"N");var a=new Node(s,"A");var b=new Node(s,"B");var c=new Node(s,"C");Node? expected=null;
 s.E("N.Next08",kind=="first-null"?null:a);
 if(kind!="first-null")
 {
  s.E("N.Next08",b);s.E("B.Next08",kind=="second-referent-next-null"?null:c);
  if(kind!="second-referent-next-null"){expected=kind=="third-null"?null:c;s.E("N.Next08",expected);}
 }
 var result=RegionUidCore.Next4F230C(node);Eq(ReferenceEquals(result,expected),true,kind+" pointer identity");Eq(s.Remaining,0,kind+" all observations");nextRows.Add(Row(kind,result==null?0:1,s,"pointer-observation-projection-not-concurrency-equivalence"));
}
foreach(string kind in new[]{"negative-index-fault","capacity-equality-fault","null-actor-fault","second-next-null-fault"})
{
 var s=new Script();bool threw=false;
 try
 {
  if(kind=="second-next-null-fault")
  {var node=new Node(s,"N");s.E("N.Next08",new Node(s,"A"));s.E("N.Next08",null);_ =RegionUidCore.Next4F230C(node);}
  else
  {var spec=new ListSpec(kind){InitialIndex=kind=="negative-index-fault"?-1:5};Node list=Plan.List(s,"L",spec,1,1);_ =new RegionUidCore(new Roots(s)).FindUid6418F8(list,1,1);}
 }
 catch(NullReferenceException){threw=true;}
 Eq(threw,true,kind+" must not invent null skip/default0");Eq(s.Remaining,0,kind+" source-prefix observations");ops+=s.Trace.Count;negativeRows.Add(new{name=kind,value=(int?)null,managedException="NullReferenceException",operations=s.Trace.Count,traceSha256=Hash(s),trace=s.Trace,domain="OUTSIDE-valid-access-domain: managed exception only; no native fault/ABI equivalence or native return claimed"});
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",regionScenarios=regionRows.Count,listScenarios=listRows.Count,nextScenarios=nextRows.Count,negativeDomainScenarios=negativeRows.Count,checks,strictBoundaryOperations=ops,regionCases=regionRows,listCases=listRows,nextCases=nextRows,negativeDomainCases=negativeRows,originalExecuted=false,originalEmulated=false,actualNativeFaultAsserted=false,productionAdapterProvided=false,actualMapOrUidMappingProvided=false},new JsonSerializerOptions{WriteIndented=true}));
