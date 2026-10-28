using System.Text.Json;
using GsAiStaticRecovery.CandidateGate;
int assertions=0,operations=0;var cases=new List<object>();
void Eq<T>(T actual,T expected,string why)
{assertions++;if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"{why}: {actual}!={expected}");}
(ScriptedGate N,Actor Actor,Strategy A,Strategy B,Table TB,Slot Slot) Rig()
{var n=new ScriptedGate();return(n,new("Actor",n),new("A",n),new("B",n),new("TB",n),new("Target",n));}
void Done(string name,ScriptedGate n,bool domain=true)
{n.Done();operations+=n.Trace.Count;cases.Add(new{name,supportedOrdinaryDomain=domain,strictOperations=n.Trace.Count,exactTrace=n.Trace.ToArray()});}
foreach(var item in new[]{(Flags:0,Mask:8,Want:0),(Flags:8,Mask:8,Want:1),(Flags:-1,Mask:8,Want:1),(Flags:int.MinValue,Mask:8,Want:0),
 (Flags:int.MinValue,Mask:int.MinValue,Want:1),(Flags:1,Mask:-1,Want:1),(Flags:-1,Mask:0,Want:0),(Flags:16,Mask:8,Want:0)})
{
 var(n,actor,a,b,t,slot)=Rig();n.E("Actor32:Actor:1448",item.Flags);
 Eq(CandidateGateCore.Flags4D48E2(actor,item.Mask),item.Want,"exact DWORD bitmask normalized0/1");Done($"flag-leaf-{item.Flags}-{item.Mask}",n);
}
foreach(int flags in new[]{8,-1,0x1008})
{
 var(n,actor,a,b,t,slot)=Rig();n.E("Actor32:Actor:1448",flags);
 Eq(CandidateGateCore.Gate5D0B00(actor),0,"mask8 rejects before any current pointer read");Done("gate-mask8-reject-"+flags,n);
}
foreach(int flags in new[]{0,16,int.MinValue})
{
 var(n,actor,a,b,t,slot)=Rig();n.E("Actor32:Actor:1448",flags);n.E("CurrentFA0:Actor",null);
 Eq(CandidateGateCore.Gate5D0B00(actor),1,"null FIRST pointer accepts without second getter or virtual call");Done("gate-first-current-null-"+flags,n);
}
foreach(bool different in new[]{false,true})foreach(int result in new[]{0,1,-1,int.MinValue,int.MaxValue})
{
 var(n,actor,a,b,t,slot)=Rig();var second=different?b:a;
 n.E("Actor32:Actor:1448",0);n.E("CurrentFA0:Actor",a);n.E("CurrentFA0:Actor",second);
 n.E("Vptr00:"+second,t);n.E("Vslot20:TB",slot);n.E($"Invoke:Target:{second}:0",result);
 Eq(CandidateGateCore.Gate5D0B00(actor),result==0?0:1,"use SECOND object vptr and receiver, normalize any nonzero virtual return");
 Done($"gate-current-{(different?"changed":"same")}-virtual-{result}",n);
}
{
 var(n,actor,a,b,t,slot)=Rig();n.E("Actor32:Actor:1448",0);n.E("CurrentFA0:Actor",a);n.E("CurrentFA0:Actor",null);
 bool rejected=false;try{CandidateGateCore.Gate5D0B00(actor);}catch(NullReferenceException){rejected=true;}
 Eq(rejected,true,"no fabricated second-null fallback; managed fault witness only, not native fault equivalence");
 Done("outside-domain-second-current-null",n,false);
}
foreach(int selector in new[]{int.MinValue,-1,1,int.MaxValue})
{
 var(n,actor,a,b,t,slot)=Rig();Eq(CandidateGateCore.SelectorE0B96C(a,selector),-1,"invalid selector returns-1 without strategy read");
 Done("known-e0b96c-selector-outside-zero-"+selector,n);
}
foreach(int value in new[]{0,1,-1,int.MinValue,int.MaxValue})
{
 var(n,actor,a,b,t,slot)=Rig();n.E("Strategy32:A:8",value);
 Eq(CandidateGateCore.SelectorE0B96C(a,0),value,"valid selector reads raw DWORD+8 without normalization");Done("known-e0b96c-selector-zero-value-"+value,n);
}
foreach(int value in new[]{0,1,-1,int.MinValue})
{
 var(n,actor,a,b,t,slot)=Rig();n.E("Actor32:Actor:1448",0);n.E("CurrentFA0:Actor",a);n.E("CurrentFA0:Actor",b);
 n.E("Vptr00:B",t);n.E("Vslot20:TB",slot);n.E("Invoke:Target:B:0",(Func<IGateStrategyImage,int,int>)CandidateGateCore.SelectorE0B96C);n.E("Strategy32:B:8",value);
 Eq(CandidateGateCore.Gate5D0B00(actor),value==0?0:1,"EXPLICIT known target fixture, not automatic class binding");Done("conditional-e0b96c-gate-value-"+value,n);
}
foreach(var leaf in new (string Name,Func<IGateStrategyImage,int,int> Call)[]{("560c70",CandidateGateCore.Selector560C70),("8d5b24",CandidateGateCore.Selector8D5B24),("59b2e6",CandidateGateCore.Selector59B2E6)})
{
 foreach(int selector in new[]{-1,0,1})
 {
  var(n,actor,a,b,t,slot)=Rig();Eq(leaf.Call(a,selector),0,"instruction-proven constant, no strategy storage read");Done($"known-constant-{leaf.Name}-selector-{selector}",n);
 }
 {
  var(n,actor,a,b,t,slot)=Rig();n.E("Actor32:Actor:1448",0);n.E("CurrentFA0:Actor",a);n.E("CurrentFA0:Actor",b);
  n.E("Vptr00:B",t);n.E("Vslot20:TB",slot);n.E("Invoke:Target:B:0",leaf.Call);
  Eq(CandidateGateCore.Gate5D0B00(actor),0,"EXPLICIT known constant target fixture rejects");Done("conditional-constant-gate-"+leaf.Name,n);
 }
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios=cases.Count,assertions,strictBoundaryOperations=operations,cases,
 originalExecuted=false,originalEmulated=false,productionAdapterProvided=false,liveTypeBindingEstablished=false,
 scope="instruction-backed gate and tiny leaves with injected storage/virtual dispatch; hypothetical pure traces, one explicitly outside-domain managed fault witness"},new JsonSerializerOptions{WriteIndented=true}));
