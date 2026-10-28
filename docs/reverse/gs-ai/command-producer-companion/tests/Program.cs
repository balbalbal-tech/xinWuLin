using System.Text.Json;
using GsAiStaticRecovery;
using GsAiStaticRecovery.CommandProducer;
int checks=0,operations=0;var results=new List<object>();var traces=new Dictionary<string,List<string>>();
void Eq<T>(T a,T b,string why){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{why}: {a}!={b}");}
var request=new CommandRequest32(3,11,-22,33,-44,55,0,0);
var cases=new List<Case>();
void Add(string name,CommandRequest32 r,Action<Script,CommandRequest32> plan,string domain="ordinary-storage-scripted-unknown-callees",string? fault=null)=>cases.Add(new(name,r,plan,domain,fault));
Add("initial-100000-flag-rejects-before-gate",request,(s,r)=>s.Expect("A.i32+1448",0x100000));
Add("required-gate-zero-short-circuits",request,(s,r)=>Plan.Prefix(s,r,gate:0));
Add("required-gate-negative-nonzero-not-bool-true-only",request,(s,r)=>{Plan.Prefix(s,r,gate:-7);Plan.Append(s,r);Plan.Tail(s);});
Add("related-40000-blocks-command3",request,(s,r)=>Plan.Prefix(s,r,relatedFlags:0x40000));
Add("related-zero-flags-allow-request-only",request,(s,r)=>{Plan.Prefix(s,r,relatedFlags:0);Plan.Append(s,r);Plan.Tail(s);});
Add("related-null-allows-queue-path",request,(s,r)=>{Plan.Prefix(s,r);Plan.Append(s,r);Plan.Tail(s);});
foreach(int command in new[]{8,9})Add("command"+command+"-exempt-clears-count-then-head-only",request with{Command=command},(s,r)=>
{Plan.Prefix(s,r,relatedFlags:0x40000);var q=Plan.Clear(s);Plan.Append(s,r,q:q);Plan.Tail(s);});
var move=request with{Command=2};
Add("command2-non7-still-fresh-action23-check",move,(s,r)=>{Plan.Prefix(s,r);s.Expect("A.i32+140",0);s.Expect("A.i32+140",0);Plan.Append(s,r);Plan.Tail(s);});
Add("current-skill-null-keeps-p4",move,(s,r)=>
{Plan.Prefix(s,r);s.Expect("A.i32+140",7);Plan.Current(s,new[]{7},701,2,null);s.Expect("A.i32+140",0);Plan.Append(s,r);Plan.Tail(s);});
Add("current-fresh-action8-and-signed-id-level-type-not20",move,(s,r)=>
{Plan.Prefix(s,r);s.Expect("A.i32+140",7);Plan.Current(s,new[]{0,8},short.MinValue,sbyte.MinValue,new Skill(s));Plan.SkillType(s,19);s.Expect("A.i32+140",0);Plan.Append(s,r);Plan.Tail(s);});
Add("type20-virtual42-zero-keeps-p4-and-resolves-before-level",move,(s,r)=>
{Plan.Prefix(s,r);s.Expect("A.i32+140",7);Plan.Current(s,new[]{7},701,2,new Skill(s));Plan.SkillType(s,20);Plan.Skill42(s,-1,0);s.Expect("A.i32+140",0);Plan.Append(s,r);Plan.Tail(s);});
Add("negative-virtual42-replaces-p4-effect-return-ignored-fresh-tail",move,(s,r)=>
{
 Plan.Prefix(s,r);s.Expect("A.i32+140",7);Plan.Current(s,new[]{7},701,-128,new Skill(s));Plan.SkillType(s,20);Plan.Skill42(s,127,-1);
 s.Expect("A.i32+1300",9876);s.Expect("A.i32+140",23);s.Expect("EFFECT23(A)",0);Plan.Append(s,r,9876);Plan.Tail(s,0x200,unchecked((int)0xfff80001));
});
Add("override-and-effect-happen-before-full-queue-no-success",move,(s,r)=>
{
 Plan.Prefix(s,r);s.Expect("A.i32+140",7);Plan.Current(s,new[]{7},701,2,new Skill(s));Plan.SkillType(s,20);Plan.Skill42(s,2,-9);
 s.Expect("A.i32+1300",123);s.Expect("A.i32+140",23);s.Expect("EFFECT23(A)",-7);Plan.Append(s,r,123,count:5);
});
Add("all-five-current-action-reads-miss",move,(s,r)=>
{Plan.Prefix(s,r);s.Expect("A.i32+140",7);Plan.Current(s,new[]{0,0,0,0,0},0,0,null);s.Expect("A.i32+140",0);Plan.Append(s,r);Plan.Tail(s);});
Add("initial-not7-fresh23-effect-before-full",move,(s,r)=>
{Plan.Prefix(s,r);s.Expect("A.i32+140",0);s.Expect("A.i32+140",23);s.Expect("EFFECT23(A)",1);Plan.Append(s,r,count:5);});
Add("full-signed-positive127-no-head-read-or-tail",request,(s,r)=>{Plan.Prefix(s,r);Plan.Append(s,r,count:127);});
Add("dynamic-count-check4-index9-increment127",request,(s,r)=>
{Plan.Prefix(s,r);Plan.Append(s,r,count:4,head:3,indexCount:9,incrementCount:127);Plan.Tail(s);},"changing-metadata-address-projection-not-valid-five-entry-state");
Add("fresh-valid-valued-counts-change-slot-and-increment",request,(s,r)=>
{Plan.Prefix(s,r);Plan.Append(s,r,count:1,head:1,indexCount:2,incrementCount:3);Plan.Tail(s);},"changing-metadata-observation-projection-not-concurrency-equivalence");
Add("negative-signed-metadata-addresses-before-queue",request,(s,r)=>
{Plan.Prefix(s,r);Plan.Append(s,r,count:-128,head:-128,indexCount:-128,incrementCount:-1);Plan.Tail(s);},"negative-metadata-address-projection-not-valid-five-entry-state");
Add("negative-related-index-null-pool-skips-storage",request,(s,r)=>{Plan.Prefix(s,r,index:-1,nullPool:true);Plan.Append(s,r);Plan.Tail(s);});
Add("invalid-null-related-pool-positive-index",request,(s,r)=>Plan.Prefix(s,r,nullPool:true),"invalid-storage-managed-prefix-not-native-fault-equivalence","NullReferenceException");
var wide=request with{P1=int.MinValue,P2=int.MaxValue,P3=-1,P4=int.MinValue,P5=int.MaxValue};
Add("all-six-dwords-wide-values-tail-frame-fresh",wide,(s,r)=>{Plan.Prefix(s,r);Plan.Append(s,r,head:4,count:4);Plan.Tail(s,firstFrame:int.MinValue,secondFrame:int.MaxValue);});
foreach(byte p in new byte[]{0,255})Add("unused-P6-P7-"+p,request with{P6=p,P7=p},(s,r)=>{Plan.Prefix(s,r);Plan.Append(s,r);Plan.Tail(s);});
foreach(var c in cases)
{
 var s=new Script();c.Plan(s,c.Request);var core=new CommandProducerCore(new Root(s),new Native(s));string? fault=null;
 try{core.Request5ACA52(new Actor(s),c.Request);}catch(NullReferenceException){fault="NullReferenceException";}
 Eq(fault,c.Fault,"explicit invalid-domain prefix only");Eq(s.Remaining,0,"all strict calls/observations/stores consumed");operations+=s.Trace.Count;traces[c.Name]=s.Trace;
 results.Add(new{name=c.Name,domain=c.Domain,fault,operations=s.Trace.Count,trace=s.Trace,nativeSuccessReturnAsserted=false});
}
Eq(string.Join('|',traces["unused-P6-P7-0"]),string.Join('|',traces["unused-P6-P7-255"]),"byte args are captured but unused in this FDE");
var currentCases=new List<object>();
foreach(var actions in new[]{new[]{7},new[]{0,8},new[]{0,0,15},new[]{0,0,0,14},new[]{0,0,0,0,16},new[]{0,0,0,0,0}})
{
 var s=new Script();var skill=actions[^1]==0?null:new Skill(s);Plan.Current(s,actions,-32768,-128,skill);
 var result=new CommandProducerCore(new Root(s),new Native(s)).CurrentSkill5D74F8(new Actor(s));Eq(ReferenceEquals(result,skill),true,"captured current lookup/null result");Eq(s.Remaining,0,"current-skill fresh-action ordered reads");operations+=s.Trace.Count;
 currentCases.Add(new{actions,operations=s.Trace.Count,trace=s.Trace});
}
// Stable-metadata cross-check against the EXACT frozen Phase2 scalar. This does
// not replace the wrapper: changing reads above are intentionally not a snapshot.
int stableChecks=0;var stableCases=new List<object>();
foreach(sbyte count in new sbyte[]{-128,-1,0,1,4,5,127})foreach(sbyte head in new sbyte[]{-128,-1,0,1,4,5,127})
{
 var q=new SnapshotQueue(count,head);int? expectedOffset=RecoveredCommandLeaves.AppendByteOffset(count,head,out sbyte expectedCount);
 var slot=CommandQueueCore.Append5DAA0C(q);Eq(slot==null,expectedOffset==null,"stable full/null result");Eq(q.Offset,expectedOffset,"stable signed remainder/24 stride");Eq(q.Count,expectedCount,"stable wrap8 count");
 string[] expected=expectedOffset.HasValue?new[]{"R78","R79","R78","R78","W78","ADDRESS"}:new[]{"R78"};Eq(string.Join('|',q.Calls),string.Join('|',expected),"wrapper keeps all three count observations even for stable input");stableChecks+=4;
 stableCases.Add(new{count,head,offset=q.Offset,newCount=q.Count,readWriteCalls=q.Calls.Count});
}
{
 var s=new Script();s.Expect("Q.W8+78=0");s.Expect("Q.W8+79=0");CommandQueueCore.Clear5DAB2A(new QueueImage(s));Eq(s.Remaining,0,"clear metadata only and in order");operations+=s.Trace.Count;currentCases.Add(new{clearOnly=true,operations=s.Trace.Count,trace=s.Trace});
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",producerScenarios=results.Count,currentAndClearScenarios=currentCases.Count,checks,strictBoundaryOperations=operations,stableSnapshotComparisons=new{cases=stableCases.Count,checks=stableChecks,source="exact frozen RecoveredCommandLeaves.AppendByteOffset",entries=stableCases},producerCases=results,currentCases,nativeSuccessReturnAsserted=false,actualConsumptionOrSkillExecutionAsserted=false,unknownNativeCalleesImplemented=false,originalExecuted=false,originalEmulated=false,productionAdapterProvided=false,scope="Strict new-code read/call/write traces, stable arithmetic comparison and explicit domain-negative prefixes only; not original execution or full equivalence."},new JsonSerializerOptions{WriteIndented=true}));
record Case(string Name,CommandRequest32 Request,Action<Script,CommandRequest32> Plan,string Domain,string? Fault);
sealed class SnapshotQueue(sbyte count,sbyte head):ICommandQueueImage,ICommandSlotImage
{
 public sbyte Count=count;public int? Offset;public List<string> Calls=new();
 public sbyte ReadI8(int o){Calls.Add(o==0x78?"R78":"R79");return o switch{0x78=>Count,0x79=>head,_=>throw new Exception("Unexpected offset")};}
 public void WriteI8(int o,sbyte value){if(o!=0x78)throw new Exception("Unexpected write");Calls.Add("W78");Count=value;}
 public ICommandSlotImage SlotAddressAtByteOffset(long offset){Calls.Add("ADDRESS");Offset=checked((int)offset);return this;}
 public void WriteI32(int offset,int value)=>throw new Exception("Direct append must not write a record");
}
