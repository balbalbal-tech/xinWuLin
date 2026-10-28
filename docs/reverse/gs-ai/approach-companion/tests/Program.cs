using System.Text.Json;
using System.Runtime.Intrinsics.X86;
using GsAiStaticRecovery.Approach;
int checks=0,operations=0;var cases=new List<object>();
void Eq<T>(T actual,T expected,string why)
{checks++;if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"{why}: {actual}!={expected}");}
void TraceEq(List<string> actual,List<string> expected,string why)
{checks++;if(!actual.SequenceEqual(expected))throw new Exception(why+"\nACTUAL "+string.Join("|",actual)+"\nEXPECTED "+string.Join("|",expected));}
Input[] inputs={
 new("normal-exact",0,0,100,50,30,80,40),
 new("two-rounded-divisions",0,0,100,50,40,73,36),
 new("negative-truncation-not-floor",-100,-50,0,0,40,-26,-13),
 new("default40-distance39",0,0,39,0,0,0,0),
 new("default40-distance40-equality",0,0,40,0,0,0,0),
 new("strict41-over40",0,0,40,0,41,0,0),
 new("negative-range-not-clamped",0,0,100,0,-10,110,0),
 new("same-point-default",5,-7,5,-7,0,5,-7),
 new("same-point-negative-range-masked-invalid",5,-7,5,-7,-1,int.MinValue,int.MinValue),
 new("abs-intmin-wrap",int.MinValue,0,0,0,40,int.MinValue,0),
 new("manhattan-add-wrap",int.MaxValue,int.MaxValue,0,0,40,int.MaxValue,int.MaxValue),
 new("difference-wrap-before-abs",int.MaxValue,0,-1,0,40,int.MaxValue,0),
 new("float32-target-rounds-to-invalid-int",int.MaxValue,0,int.MaxValue-40,0,40,int.MinValue,0),
 new("float32-comparison-rounds-tie",0,0,16777216,0,16777217,0,0),
 new("near-intmin-add-rounds-back",int.MinValue+40,0,int.MinValue,0,40,int.MinValue,0),
 new("range-intmin-masked-invalid",0,0,100,0,int.MinValue,int.MinValue,0),
 new("zero-wrapped-distance-negative-range",int.MinValue,int.MinValue,0,0,-1,int.MinValue,int.MinValue),
 new("zero-wrapped-distance-default",int.MinValue,int.MinValue,0,0,0,int.MinValue,int.MinValue),
 new("range-max-early",0,0,1,0,int.MaxValue,0,0),
 new("mixed-quadrant-range1",100,-100,-200,300,1,-199,299),
 new("large-nonexact-ratio",131071,0,0,0,65535),
 new("large-two-axis-nonexact",123456789,-34567890,-23456789,76543210,12345),
 new("negative-large-range",1000,-2000,3000,-4000,-123456789),
 new("signed-zero-components",0,0,1,0,-1,2,0),
 new("float32-result-beyond-int32-not-int64-wrap",0,0,1000,0,int.MinValue,int.MinValue,0)
};
void Run(Input input,IApproachFloat32 fp,string mode,bool golden)
{
    var plan=ReferencePlan.Make(input);List<string> trace=new();var outputX=new Output("X",trace);var outputY=new Output("Y",trace);
    var core=new ApproachCore(new RecordingFp(fp,trace));int result=core.Approach641FAA(input.AX,input.AY,input.BX,input.BY,input.Range,outputX,outputY);
    Eq(result,1,"native geometry return is1");Eq(outputX.Value,(int?)plan.X,"X rational-oracle coordinate");Eq(outputY.Value,(int?)plan.Y,"Y rational-oracle coordinate");TraceEq(trace,plan.Trace,"each FP operation/result and output interleave");
    if(golden&&input.GoldenX.HasValue){Eq(plan.X,input.GoldenX.Value,"manually stated X golden");Eq(plan.Y,input.GoldenY!.Value,"manually stated Y golden");}
    operations+=trace.Count;cases.Add(new{name=input.Name,mode,input=new{input.AX,input.AY,input.BX,input.BY,input.Range},x=outputX.Value,y=outputY.Value,result,operations=trace.Count,trace});
}
foreach(var input in inputs)Run(input,new PureReferenceFp(),"exact-rational-RN-projection",true);
{
 var i=inputs[0];List<string> trace=new();var shared=new Output("SHARED",trace);var core=new ApproachCore(new RecordingFp(new PureReferenceFp(),trace));
 Eq(core.Approach641FAA(i.AX,i.AY,i.BX,i.BY,i.Range,shared,shared),1,"output alias return");Eq(shared.Value,(int?)40,"same output address finalY");
 var expected=ReferencePlan.Make(i).Trace.Select(s=>s.Replace("WRITE_X:","WRITE_SHARED:").Replace("WRITE_Y:","WRITE_SHARED:")).ToList();TraceEq(trace,expected,"alias stores remain ordered");operations+=trace.Count;
 cases.Add(new{name="output-X-Y-alias",mode="exact-rational-RN-projection",operations=trace.Count,trace});
}
var controlCases=new List<object>();
foreach(uint bits in new uint[]{0x1f80,0x1f81,0x1fbf,0x1f00,0x1e80,0x1d80,0x1b80,0x1780,0x0f80,0x3f80,0x5f80,0x7f80,0x1fc0,0x9f80,0x1001f80})
{
 bool expected=bits is 0x1f80 or 0x1f81 or 0x1fbf;bool actual=SseApproachFloat32.IsSupportedControlState(bits);Eq(actual,expected,"explicit MXCSR control-domain mask, sticky status ignored");controlCases.Add(new{bits=$"{bits:x8}",accepted=actual});
}
// Reproducible trace countermodel: caching D/range leaves values unchanged here,
// but removes the required Y-side conversion and first DIVSS after the X store.
{
 var plan=ReferencePlan.Make(inputs[0]);var wrong=plan.Trace.ToList();int store=wrong.FindIndex(s=>s.StartsWith("WRITE_X:"));wrong.RemoveAt(store+2);wrong.RemoveAt(store+2);
 Eq(wrong.SequenceEqual(plan.Trace),false,"cached-ratio mutation rejected even when endpoint values happen to agree");
 cases.Add(new{name="countermodel-cache-ratio",mode="test-only-trace-omission-not-recovered-code",expectedMismatch=true,requiredYPrefix=plan.Trace.Skip(store+1).Take(3).ToArray(),omittedOperations=2});
}
// Countermodel: computing all Y FP operations before WRITE_X changes observable order.
{
 var plan=ReferencePlan.Make(inputs[0]);var wrong=plan.Trace.ToList();int store=wrong.FindIndex(s=>s.StartsWith("WRITE_X:"));string write=wrong[store];wrong.RemoveAt(store);wrong.Insert(wrong.Count-1,write);
 Eq(wrong.SequenceEqual(plan.Trace),false,"precompute-Y mutation rejected");cases.Add(new{name="countermodel-precompute-Y-before-X-store",mode="test-only-order-mutation-not-recovered-code",expectedMismatch=true});
}
// Ideal double/real arithmetic would keep actorX=INT_MAX at distance==standOff;
// original float32 target conversion rounds to2^31, leading masked CVTT indefinite.
Eq(ReferencePlan.Make(inputs[12]).X,int.MinValue,"float32 versus ideal/double counterexample");
var primitiveCases=new List<object>();
void PrimitiveChecks(IApproachFloat32 fp,string mode)
{
 foreach(var row in new[]{(Value:-1,Bits:0xbf800000u),(Value:int.MinValue,Bits:0xcf000000u),(Value:int.MaxValue,Bits:0x4f000000u),(Value:16777217,Bits:0x4b800000u),(Value:-16777217,Bits:0xcb800000u)})
 {
  var actual=fp.Cvtsi2ss(row.Value);Eq(actual.Bits,row.Bits,"signed32 CVTSI2SS/RN-even boundary");primitiveCases.Add(new{mode,operation="CVTSI2SS",input=row.Value,result=actual.Bits.ToString("x8")});
 }
 foreach(var row in new[]{(Bits:0x4effffffu,Value:2147483520),(Bits:0x4f000000u,Value:int.MinValue),(Bits:0x4f000001u,Value:int.MinValue),(Bits:0x4f400000u,Value:int.MinValue),
  (Bits:0xcf000000u,Value:int.MinValue),(Bits:0xcf000001u,Value:int.MinValue),(Bits:0x7f800000u,Value:int.MinValue),(Bits:0xff800000u,Value:int.MinValue),
  (Bits:0x7fc00001u,Value:int.MinValue),(Bits:0x3ff33333u,Value:1),(Bits:0xbff33333u,Value:-1),(Bits:0x80000000u,Value:0)})
 {
  int actual=fp.Cvttss2si(new(row.Bits));Eq(actual,row.Value,"32-bit truncation/invalid indefinite, not int64 conversion plus wrap");primitiveCases.Add(new{mode,operation="CVTTSS2SI",input=row.Bits.ToString("x8"),result=actual});
 }
}
PrimitiveChecks(new PureReferenceFp(),"exact-rational-RN-projection");
var boundedComparisons=new List<object>();
void BoundedCompare(IApproachFloat32 fp,string mode)
{
 uint seed=0x6d5a27b1,state=seed,digest=2166136261;int operationCount=0;
 int Next(){state=unchecked(state*1664525+1013904223);return unchecked((int)state);}
 for(int i=0;i<256;i++)
 {
  var input=new Input("bounded-"+i,Next(),Next(),Next(),Next(),Next());var plan=ReferencePlan.Make(input);
  List<string> trace=new();var x=new Output("X",trace);var y=new Output("Y",trace);
  int result=new ApproachCore(new RecordingFp(fp,trace)).Approach641FAA(input.AX,input.AY,input.BX,input.BY,input.Range,x,y);
  Eq(result,1,"bounded return");Eq(x.Value,(int?)plan.X,"bounded X");Eq(y.Value,(int?)plan.Y,"bounded Y");TraceEq(trace,plan.Trace,"bounded FP trace");operationCount+=trace.Count;
  foreach(string line in trace)foreach(char ch in line)digest=unchecked((digest^ch)*16777619);
 }
 boundedComparisons.Add(new{mode,count=256,checks=1024,operations=operationCount,seed=$"{seed:x8}",traceDigest=$"{digest:x8}",generator="self-written test LCG; not original GS RNG",fullTracesPersisted=false,nanPayloadAndStatusFlagsCompared=false});
}
BoundedCompare(new PureReferenceFp(),"exact-rational-RN-projection");
object hardware=new{requested=false,executed=false,reason="No explicit --mxcsr-probe path; library never invents an FP context."};
if(args.Length!=0)
{
 if(args.Length!=2||args[0]!="--mxcsr-probe")throw new ArgumentException("Optional: --mxcsr-probe <library compiled from tests/mxcsr_probe.c>");
 using var probe=new NativeMxcsrProbe(args[1]);uint observed=probe.ReadCurrentThreadMxcsr();Eq(Sse.IsSupported,true,"explicit hardware mode requires SSE");Eq(SseApproachFloat32.IsSupportedControlState(observed),true,"actual calling thread MXCSR control domain");
 var sse=new SseApproachFloat32(probe);
 foreach(var input in inputs)Run(input,sse,"SSE-intrinsics-actual-thread-checked",false);
 PrimitiveChecks(sse,"SSE-intrinsics-actual-thread-checked");
 BoundedCompare(sse,"SSE-intrinsics-actual-thread-checked");
 hardware=new{requested=true,executed=true,sseSupported=Sse.IsSupported,verifiedControlBits=$"{observed&0xffffffc0u:x8}",controlReadCount=probe.Reads,source="explicitly supplied read-only current-thread helper compiled from new test source",nanPayloadAndStatusFlagsCompared=false};
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",cases=cases.Count,checks,strictFpAndOutputOperations=operations,controlPolicyChecks=controlCases.Count,controlCases,primitiveCases,boundedComparisons,scenarios=cases,hardware,
 originalExecuted=false,originalEmulated=false,productionAdapterProvided=false,originalFpEnvironmentVerified=false,
 scope="source-ordered operation projection, exact rational RN value tests and optionally SSE values under measured test-thread controls; NaN payload/status/traps not equivalence-claimed"},new JsonSerializerOptions{WriteIndented=true}));
