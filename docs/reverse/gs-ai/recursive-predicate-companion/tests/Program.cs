using System.Text.Json;
using GsAiStaticRecovery.RecursivePredicate;
int assertions=0,operations=0;var cases=new List<object>();
void Eq<T>(T actual,T expected,string why)
{assertions++;if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"{why}: {actual}!={expected}");}
(ScriptedPredicate N,RecursivePredicateCore Core,Actor A,Actor B,Pool P,PointerArray Array) Rig()
{var n=new ScriptedPredicate();return(n,new(n),new("A",n),new("B",n),new("P",n),new("Array",n));}
void Done(string name,ScriptedPredicate n,string domain="finite-valid-storage")
{n.Done();operations+=n.Trace.Count;cases.Add(new{name,domain,strictOperations=n.Trace.Count,exactTrace=n.Trace.ToArray()});}
void R(ScriptedPredicate n,Actor a,long offset,int value)=>n.E($"Actor32:{a}:{offset}",value);
void Terminal(ScriptedPredicate n,Actor a,int first,int second,int c1,int c2)
{
 R(n,a,0x140,first);if(first==5)return;R(n,a,0x140,second);if(second==6)return;
 R(n,a,0x4c4,c1);if((c1&2)!=0||(c1&0xc000)==0x4000)return;R(n,a,0x4c8,c2);
}
void Link(ScriptedPredicate n,Actor a,Actor b,Pool p,PointerArray array,int id,int expected)
{
 R(n,a,0xe8,0);n.E("PoolRoot",p);n.E("Capacity08:"+p,1);n.E("Array00:"+p,array);n.E("ArrayActor:"+array+":0",b);
 R(n,b,8,id);R(n,a,0xec,expected);
}
foreach(int index in new[]{-1,int.MinValue})
{
 var(n,c,a,b,p,array)=Rig();Eq(RecursivePredicateCore.PoolLookup4BB42E(null,index),null,"negative index needs no pool object/count/base");Done("pool-negative-null-"+index,n);
}
foreach(var item in new[]{(Index:0,Count:0),(Index:0,Count:-1),(Index:1,Count:1),(Index:int.MaxValue,Count:int.MaxValue)})
{
 var(n,c,a,b,p,array)=Rig();n.E("Capacity08:P",item.Count);Eq(RecursivePredicateCore.PoolLookup4BB42E(p,item.Index),null,"signed count<=index rejects before array load");Done($"pool-count-bound-{item.Index}-{item.Count}",n);
}
foreach(var item in new[]{(Index:0,Count:1,Offset:0L),(Index:int.MaxValue-1,Count:int.MaxValue,Offset:17179869168L)})
{
 var(n,c,a,b,p,array)=Rig();n.E("Capacity08:P",item.Count);n.E("Array00:P",array);n.E("ArrayActor:Array:"+item.Offset,a);
 Eq(ReferenceEquals(RecursivePredicateCore.PoolLookup4BB42E(p,item.Index),a),true,"signextend then x8, no int32 address wrap");Done("pool-array-offset-"+item.Index,n,item.Index==0?"finite-valid-storage":"address-arithmetic-observation-only");
}
{
 var(n,c,a,b,p,array)=Rig();n.E("Capacity08:P",1);n.E("Array00:P",array);n.E("ArrayActor:Array:0",null);
 Eq(RecursivePredicateCore.PoolLookup4BB42E(p,0),null,"valid slot may contain null actor pointer");Done("pool-null-entry",n);
}
foreach(var item in new[]{(State:0,Expected:0,Want:1),(State:5,Expected:5,Want:1),(State:5,Expected:6,Want:0),(State:int.MinValue,Expected:int.MinValue,Want:1),(State:-1,Expected:int.MaxValue,Want:0)})
{
 var(n,c,a,b,p,array)=Rig();R(n,a,0x140,item.State);Eq(RecursivePredicateCore.ActionEquals4D4906(a,item.Expected),item.Want,"DWORD+140 equality, not flag mask");Done($"action-equality-{item.State}-{item.Expected}",n);
}
foreach(var item in new[]{(First:5,Second:0,Want:1),(First:6,Second:6,Want:1),(First:0,Second:6,Want:1),(First:6,Second:5,Want:0),(First:0,Second:5,Want:0),(First:6,Second:0,Want:0),(First:-1,Second:-1,Want:0)})
{
 var(n,c,a,b,p,array)=Rig();R(n,a,0x140,item.First);if(item.First!=5)R(n,a,0x140,item.Second);
 Eq(RecursivePredicateCore.Action5Or6_4D492A(a),item.Want,"first==5 short circuit, otherwise fresh second==6 observation");Done($"action-pair-{item.First}-{item.Second}",n);
}
foreach(var item in new[]{(Index:0xc1,Offset:1220L),(Index:0xc2,Offset:1224L),(Index:0,Offset:448L),(Index:-1,Offset:444L),(Index:int.MinValue,Offset:-8589934144L),(Index:int.MaxValue,Offset:8589935036L)})
{
 var(n,c,a,b,p,array)=Rig();R(n,a,item.Offset,-7);Eq(RecursivePredicateCore.Attribute4D483A(a,item.Index),-7,"signextend index before x4 plus actor1C0 projection");
 Done("attribute-address-"+item.Index,n,item.Index==0xc1||item.Index==0xc2?"finite-valid-storage":"address-arithmetic-observation-only");
}
foreach(int value in new[]{0,-1,int.MinValue,int.MaxValue})
{
 var(n,c,a,b,p,array)=Rig();R(n,a,8,value);Eq(RecursivePredicateCore.Dword08_4B9ECA(a),value,"uninterpreted DWORD+8");Done("dword08-"+value,n);
}
foreach(var item in new[]{
 (Name:"first5",First:5,Second:0,C1:0,C2:0,Want:0),(Name:"second6",First:0,Second:6,C1:0,C2:0,Want:0),
 (Name:"fresh6then5",First:6,Second:5,C1:0,C2:0,Want:0),(Name:"bit2",First:0,Second:0,C1:2,C2:0,Want:1),
 (Name:"masked4000",First:0,Second:0,C1:0x4000,C2:0,Want:1),(Name:"maskedC000",First:0,Second:0,C1:0xc000,C2:0,Want:0),
 (Name:"masked8000-c2one",First:0,Second:0,C1:0x8000,C2:1,Want:1),(Name:"masked4001",First:0,Second:0,C1:0x4001,C2:0,Want:1),
 (Name:"bit2precedence",First:0,Second:0,C1:0x4002,C2:0,Want:1),(Name:"negativeC1",First:0,Second:0,C1:-1,C2:0,Want:1),
 (Name:"highC1-negativeC2",First:0,Second:0,C1:int.MinValue,C2:-1,Want:1),(Name:"c2bit2notbit1",First:0,Second:0,C1:0,C2:2,Want:0),
 (Name:"c2high-only",First:0,Second:0,C1:0,C2:int.MinValue,Want:0)})
{
 var(n,c,a,b,p,array)=Rig();R(n,a,0xe8,-1);n.E("PoolRoot",null);Terminal(n,a,item.First,item.Second,item.C1,item.C2);
 Eq(c.Predicate5D0C1A(a),item.Want,"terminal source branch order and bit predicates");Done("predicate-terminal-"+item.Name,n);
}
{
 var(n,c,a,b,p,array)=Rig();R(n,a,0xe8,0);n.E("PoolRoot",p);n.E("Capacity08:P",0);Terminal(n,a,0,0,2,0);
 Eq(c.Predicate5D0C1A(a),1,"out-of-range link skips linked08 and actorEC reads");Done("predicate-out-of-range-link",n);
}
{
 var(n,c,a,b,p,array)=Rig();R(n,a,0xe8,0);n.E("PoolRoot",p);n.E("Capacity08:P",1);n.E("Array00:P",array);n.E("ArrayActor:Array:0",null);Terminal(n,a,0,0,0,1);
 Eq(c.Predicate5D0C1A(a),1,"null link slot skips both identity reads");Done("predicate-null-slot",n);
}
{
 var(n,c,a,b,p,array)=Rig();Link(n,a,b,p,array,5,6);Terminal(n,a,0,0,0,0);
 Eq(c.Predicate5D0C1A(a),0,"mismatch uses original actor local checks, linked08 read precedes actorEC");Done("predicate-link-identity-mismatch",n);
}
foreach(int identity in new[]{0,-1,int.MinValue})
{
 var(n,c,a,b,p,array)=Rig();var p2=new Pool("P2",n);Link(n,a,b,p,array,identity,identity);
 R(n,b,0xe8,-1);n.E("PoolRoot",p2);Terminal(n,b,0,0,2,0);
 Eq(c.Predicate5D0C1A(a),1,"matching bit-pattern identity recurses, child result returned, parent local checks skipped");Done("predicate-link-identity-match-"+identity,n);
}
foreach(int length in new[]{1,2,8,64})foreach(int want in new[]{0,1})
{
 var(n,c,a,b,p,array)=Rig();var actors=Enumerable.Range(0,length).Select(i=>new Actor("N"+i,n)).ToArray();
 for(int i=0;i<length-1;i++)Link(n,actors[i],actors[i+1],new Pool("P"+i,n),new PointerArray("Array"+i,n),i+1,i+1);
 R(n,actors[^1],0xe8,-1);n.E("PoolRoot",null);Terminal(n,actors[^1],0,0,want==1?2:0,0);
 Eq(c.Predicate5D0C1A(actors[0]),want,"finite chain returns terminal result unchanged and reloads global root at every level");Done($"finite-chain-{length}-result-{want}",n);
}
{
 var(n,c,a,b,p,array)=Rig();Link(n,a,a,p,array,7,7);Link(n,a,a,p,array,7,8);Terminal(n,a,0,0,2,0);
 Eq(c.Predicate5D0C1A(a),1,"repeated same pointer may terminate on later mismatch; no invented visited-set shortcut");Done("self-link-observation-later-breaks",n);
}
foreach(int period in new[]{1,2})foreach(int followed in new[]{2,5})
{
 var(n,c,a,b,p,array)=Rig();Actor current=a;
 for(int i=0;i<followed;i++){Actor next=period==1?a:ReferenceEquals(current,a)?b:a;Link(n,current,next,p,array,7,7);current=next;}
 R(n,current,0xe8,0);n.E("PoolRoot",new TestObservationBudget());bool stopped=false;
 try{c.Predicate5D0C1A(a);}catch(TestObservationBudget){stopped=true;}
 Eq(stopped,true,"external TEST sentinel bounds observation; recovered core has no cycle/depth return");
 Done($"cycle-period-{period}-external-cutoff-{followed}",n,"nonterminating-observation-cycle-with-external-test-cutoff");
}
foreach(bool missingArray in new[]{false,true})
{
 var(n,c,a,b,p,array)=Rig();if(missingArray){n.E("Capacity08:P",1);n.E("Array00:P",null);}bool fault=false;
 try{RecursivePredicateCore.PoolLookup4BB42E(missingArray?p:null,0);}catch(NullReferenceException){fault=true;}
 Eq(fault,true,"no extra source null guard; managed witness, not native crash equivalence");Done("invalid-pool-storage-managed-fault-"+missingArray,n,"outside-domain-managed-fault-witness");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios=cases.Count,assertions,strictBoundaryOperations=operations,cases,
 originalExecuted=false,originalEmulated=false,productionAdapterProvided=false,
 scope="six recovered native bodies, required storage/root only; finite-chain pure traces, arithmetic observations and explicitly externally bounded cycle/managed-fault witnesses"},new JsonSerializerOptions{WriteIndented=true}));
