using System.Text.Json;
using System.Runtime.Intrinsics.X86;
using GsAiStaticRecovery;
using GsAiStaticRecovery.Approach;
using GsAiStaticRecovery.Distance;

int assertions=0,operations=0;var results=new List<object>();
void Eq<T>(T actual,T expected,string label)
{assertions++;if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"{label}: {actual}!={expected}");}
var cases=new List<Case>();
void Add(string name,Func<Script,int> plan,int first=1,int second=2,string? fault=null)=>cases.Add(new(name,first,second,plan,fault));
(Actor,Actor) Pair(Script s,int first=1,int second=2,bool same=false)
{var a=s.Actor("A");var b=same?a:s.Actor("B");Plan.Lookup(s,"P",first,a);Plan.Lookup(s,"Q",second,b);return(a,b);}
Add("different-world-only-safe-minus1",s=>{var(a,b)=Pair(s);Plan.Worlds(s,a,b,1,2);return -1;});
Add("same-index-fresh-pool-root-and-lookup",s=>{var(a,b)=Pair(s,2,2);Plan.Worlds(s,a,b,7,8);return -1;},2,2);
Add("same-pointer-fresh-world-field-read",s=>{var(a,b)=Pair(s,same:true);Plan.Worlds(s,a,b,7,8);return -1;});
var sameInputs=new[]{
 new SameInput("same-region-3-4-5",0,0,3072,0,0,0,4096,0,25,0x4014000000000000),
 new SameInput("difference-before-signed-shift",0,0,0,1,0,0,0,0,1,0x3ff0000000000000),
 new SameInput("square-wrap-negative",0,0,46341*1024,0,0,0,0,0,-2147479015,0x7ff8000000000001),
 new SameInput("square-wrap-zero-65536",2048,0,0,0,0,0,0,0,0,0),
 new SameInput("shift-wrap-intmin-square-zero",67108864,0,0,0,0,0,0,0,0,0),
 new SameInput("two-squares-add-wrap",1250,0,0,0,1250,0,0,0,-1094967296,0x7ff8000000000001),
 new SameInput("fraction-difference-wrap-first",0,0,int.MinValue,1,0,0,0,0,-4194303,0x7ff8000000000001),
 new SameInput("callee-script-positive-fraction-truncation",0,0,3072,0,0,0,4096,0,25,0x400f333333333333),
 new SameInput("callee-script-negative-fraction-not-floor",0,0,3072,0,0,0,4096,0,25,0xbffe666666666666),
 new SameInput("callee-script-positive-infinity",0,0,3072,0,0,0,4096,0,25,0x7ff0000000000000),
 new SameInput("callee-script-beyond-int32",0,0,3072,0,0,0,4096,0,25,0x41e8000000000000),
 new SameInput("callee-script-nan-not-real-sqrt-proof",0,0,3072,0,0,0,4096,0,25,0x7ff8000000000001)
};
foreach(var i in sameInputs)Add(i.Name,s=>
{
 var(a,b)=Pair(s);Plan.Worlds(s,a,b);Plan.Regions(s,a,b);
 int square=Plan.Same(s,a,b,i.ACX,i.BCX,i.AFX,i.BFX,i.ACY,i.BCY,i.AFY,i.BFY);Eq(square,i.Square,"manual wrapped square golden");
 return Plan.Fp(s,square,new(i.Sqrt));
});
Add("same-pointer-region-and-cell-reads-not-cached",s=>
{
 var(a,b)=Pair(s,same:true);Plan.Worlds(s,a,b);Plan.Regions(s,a,b);
 int square=Plan.Same(s,a,b,0,0,0,1,0,0,0,0);return Plan.Fp(s,square,new(0x3ff0000000000000));
});
Add("cross-region-fresh-position-world-and-base-reads",s=>
{
 var(a,b)=Pair(s);Plan.Worlds(s,a,b,1,1);Plan.Regions(s,a,b,3,4);
 var pa=Plan.Position(s,a,"AP",5,2,1,2,1025,-1,100,200);
 var pb=Plan.Position(s,b,"BP",6,3,2,3,2049,1025,-100,-200);
 int dx=unchecked(pb.X-pa.X),dy=unchecked(pb.Y-pa.Y);return Plan.Fp(s,unchecked(dx*dx+dy*dy),new(0x4024000000000000));
});
Add("cross-region-both-negative-still-load-world-roots",s=>
{
 var(a,b)=Pair(s);Plan.Worlds(s,a,b);Plan.Regions(s,a,b,-1,-2);
 Plan.Position(s,a,"AP",-1,-1,5,6,7,8,0,0);Plan.Position(s,b,"BP",-2,int.MinValue,9,10,11,12,0,0);
 return Plan.Fp(s,0,new(0));
});
Add("cross-region-position-bound-zeroes-then-negative",s=>
{
 var(a,b)=Pair(s);Plan.Worlds(s,a,b);Plan.Regions(s,a,b,3,4);
 Plan.Position(s,a,"AP",20,0,0,0,0,0,1,2,20);Plan.Position(s,b,"BP",-1,0,0,0,0,0,1,2);
 return Plan.Fp(s,0,new(0));
});
Add("same-pointer-changing-region-takes-two-position-calls",s=>
{
 var(a,b)=Pair(s,same:true);Plan.Worlds(s,a,b);Plan.Regions(s,a,b,3,4);
 var pa=Plan.Position(s,a,"AP",3,0,0,0,0,0,0,0);var pb=Plan.Position(s,b,"BP",4,0,0,0,0,0,3,4);
 int dx=pb.X-pa.X,dy=pb.Y-pa.Y;return Plan.Fp(s,dx*dx+dy*dy,new(0x4014000000000000));
});
Add("invalid-null-first-lookups-both-before-deref",s=>{Plan.Lookup(s,"P",1,null);var b=s.Actor("B");Plan.Lookup(s,"Q",2,b);return 0;},fault:"NullReferenceException");
Add("invalid-null-second-reads-first-region-then-deref",s=>{var a=s.Actor("A");Plan.Lookup(s,"P",1,a);Plan.Lookup(s,"Q",2,null);Plan.Read(s,a,0x7c,3);return 0;},fault:"NullReferenceException");
Add("invalid-both-null-no-world-fields",s=>{Plan.Lookup(s,"P",1,null);Plan.Lookup(s,"Q",2,null);return 0;},fault:"NullReferenceException");
Add("negative-index-null-pool-skips-pool-storage-but-not-later-deref",s=>{s.Expect("pool-root",null);var b=s.Actor("B");Plan.Lookup(s,"Q",2,b);return 0;},-1,2,"NullReferenceException");
Add("capacity-equality-null-result-not-safe-minus1",s=>{Plan.Lookup(s,"P",1,null,1);var b=s.Actor("B");Plan.Lookup(s,"Q",2,b);return 0;},fault:"NullReferenceException");
Add("invalid-null-pool-nonnegative-faults-before-second-root",s=>{s.Expect("pool-root",null);return 0;},fault:"NullReferenceException");
void Run(Case c,IDistanceConversions fp,string mode)
{
 var s=new Script();int expected=c.Plan(s);var roots=new Roots(s);var core=new DistanceCore(roots,roots,new RecordedConversions(s,fp),new ScriptedSqrt(s));
 string? fault=null;int? result=null;
 try{result=core.Distance4CA0A4(c.First,c.Second);}catch(NullReferenceException){fault="NullReferenceException";}
 Eq(fault,c.Fault,"managed invalid-domain marker, not native fault equivalence");Eq(s.Remaining,0,"all exact ordered calls consumed");if(c.Fault==null)Eq(result,(int?)expected,"return from required sqrt/conversion boundary");
 operations+=s.Trace.Count;results.Add(new{name=c.Name,mode,domain=c.Fault==null?"valid-ordinary-storage-scripted-callee":"invalid-native-storage-managed-prefix-only",result,fault,operations=s.Trace.Count,trace=s.Trace});
}
foreach(var c in cases)Run(c,new PureDistanceConversions(),"pure-rational-conversions-scripted-sqrt");
// Specific known non-equivalence, independent of the injected sqrt return.
Eq(RecoveredAiScalarLeaves.SameRegionAxisDelta(0,0,0,1),-1,"same-region difference-first");
Eq(unchecked(RecoveredAiScalarLeaves.WorldAxis(0,0,0)-RecoveredAiScalarLeaves.WorldAxis(0,0,1)),0,"converted-position difference is not a valid replacement");
var primitives=new List<object>();
void PrimitiveChecks(IDistanceConversions fp,string mode)
{
 foreach(var p in new[]{(Value:0,Single:0u,Double:0ul),(Value:-1,Single:0xbf800000u,Double:0xbff0000000000000ul),(Value:int.MaxValue,Single:0x4f000000u,Double:0x41e0000000000000ul),(Value:int.MinValue,Single:0xcf000000u,Double:0xc1e0000000000000ul),(Value:16777217,Single:0x4b800000u,Double:0x4170000000000000ul)})
 {
  var f=fp.Cvtsi2ss(p.Value);var d=fp.DuplicateLowAndCvtps2pd(f);Eq(f.Bits,p.Single,"CVTSI2SS signed32 RN boundary");Eq(d.Bits,p.Double,"CVTPS2PD exact low lane, AFTER float32 rounding");primitives.Add(new{mode,operation="I32_TO_F32_TO_F64",input=p.Value,single=f.Bits.ToString("x8"),wide=d.Bits.ToString("x16")});
 }
 foreach(var p in new[]{(Bits:0x41dfffffffc00000ul,Value:int.MaxValue),(Bits:0x41e0000000000000ul,Value:int.MinValue),(Bits:0x41e8000000000000ul,Value:int.MinValue),(Bits:0xc1e0000000000000ul,Value:int.MinValue),(Bits:0xc1e0000000200000ul,Value:int.MinValue),(Bits:0x7ff0000000000000ul,Value:int.MinValue),(Bits:0x7ff8000000000001ul,Value:int.MinValue),(Bits:0xbffe666666666666ul,Value:-1),(Bits:0x3ffe666666666666ul,Value:1),(Bits:0x8000000000000000ul,Value:0)})
 {int v=fp.Cvttsd2si(new(p.Bits));Eq(v,p.Value,"CVTTSD2SI signed32 masked value, not int64 wrap/floor");primitives.Add(new{mode,operation="CVTTSD2SI",input=p.Bits.ToString("x16"),result=v});}
}
PrimitiveChecks(new PureDistanceConversions(),"pure-rational-conversions-scripted-sqrt");
object hardware=new{requested=false,executed=false,reason="No explicit own-test --mxcsr-probe; sqrt remains required and never computed."};
if(args.Length!=0)
{
 if(args.Length!=2||args[0]!="--mxcsr-probe")throw new ArgumentException("Optional --mxcsr-probe <own compiled tests/mxcsr_probe.c library>");
 using var probe=new NativeMxcsrProbe(args[1]);uint observed=probe.ReadCurrentThreadMxcsr();Eq(Sse2.IsSupported,true,"actual optional SSE2 support");Eq(SseApproachFloat32.IsSupportedControlState(observed),true,"actual optional calling-thread controls");
 var fp=new SseDistanceConversions(probe);foreach(var c in cases)Run(c,fp,"actual-SSE-conversions-scripted-sqrt");PrimitiveChecks(fp,"actual-SSE-conversions-scripted-sqrt");
 hardware=new{requested=true,executed=true,sse2Supported=Sse2.IsSupported,verifiedControlBits=$"{observed&0xffffffc0u:x8}",controlReadCount=probe.Reads,sqrtImplementationExecuted=false,originalFpEnvironmentVerified=false};
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios=results.Count,assertions,strictBoundaryOperations=operations,nativeSqrtRecovered=false,nativeSqrtExecuted=false,originalExecuted=false,originalEmulated=false,productionAdapterProvided=false,hardware,primitiveCases=primitives,cases=results,scope="Exact required read/call ordering and scoped conversion values, scripted unknown sqrt; invalid storage only checks managed prefix, not native fault equivalence."},new JsonSerializerOptions{WriteIndented=true}));
record Case(string Name,int First,int Second,Func<Script,int> Plan,string? Fault);
record SameInput(string Name,int ACX,int BCX,int AFX,int BFX,int ACY,int BCY,int AFY,int BFY,int Square,ulong Sqrt);
