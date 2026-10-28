using System.Text.Json;
using System.Text;
using System.Security.Cryptography;
using GsAiStaticRecovery;
using GsAiStaticRecovery.Approach;
using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.CommandConsumer;
int checks=0,operations=0;var cases=new List<object>();var primitives=new List<object>();
void Eq<T>(T a,T b,string why){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{why}: {a}!={b}");}
string Digest(List<string> trace)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('\n',trace)))).ToLowerInvariant();
bool hardware=args.Length!=0;NativeMxcsrProbe? probe=null;IConsumerFloat32 fp=new PureConsumerFp();uint? control=null;
if(hardware)
{
 if(args.Length!=2||args[0]!="--mxcsr-probe")throw new ArgumentException("Optional --mxcsr-probe <new own tests/mxcsr_probe.c library>");
 probe=new NativeMxcsrProbe(args[1]);control=probe.ReadCurrentThreadMxcsr()&0xffffffc0u;Eq(control,(uint?)0x1f80,"actual test-thread optional SSE domain");fp=new SseConsumerFloat32(probe);
}
var specs=new[]{
 new Spec("empty-count0") {PeekCount=0},
 new Spec("negative-count-no-head-or-gate") {PeekCount=-1,Domain="invalid-queue-state-arithmetic-projection"},
 new Spec("gate-zero-no-caller-copy-pop-dispatch") {Gate=0},
 new Spec("gate-negative-nonzero-proceeds") {Gate=-7},
 new Spec("dispatch-zero-already-popped-no-rollback") {Dispatch=0},
 new Spec("gate-accepts-but-pop-observes-zero") {PopCount=0,Domain="scripted-callee-changing-metadata-not-reachability-proof"},
 new Spec("ordinary-command2-attribute-rewrite"),
 new Spec("ordinary-command18-three-fresh-command-tests") {Command=18},
 new Spec("ordinary-command24-last-match") {Command=24},
 new Spec("unknown-command-packet-low-byte-only") {Command=0x123},
 new Spec("head4-wraps-to0") {Head=4},
 new Spec("head127-byte-wrap-before-modulo") {Head=127,Domain="corrupt-metadata-address-projection"},
 new Spec("negative-head-address-not-sanitized") {Head=-15,Domain="corrupt-metadata-address-projection-no-raw-memory-alias-claim"},
 new Spec("flagged-related-null-suppresses-packet") {FlagsFirst=0x200,FlagsSecond=0x200,RelatedMode=0},
 new Spec("flagged-related-id-equal-suppresses-packet") {FlagsFirst=0x200,FlagsSecond=0x200,RelatedMode=1},
 new Spec("flagged-related-id-different-sends-boundary") {FlagsFirst=0x200,FlagsSecond=0x200,RelatedMode=2},
 new Spec("skill-selected-null-default-pack") {Command=3},
 new Spec("skill-type-not20-no-second-selector") {Command=3,SkillMode=1},
 new Spec("skill-next-selector0-default-pack") {Command=3,SkillMode=2},
 new Spec("third-selector-not-reused-replacement-null") {Command=3,SkillMode=3,ThirdId=-7},
 new Spec("replacement-two-ratios-and-fresh-levels") {Command=3,SkillMode=4},
 new Spec("first-denominator0-skips-only-first-FP") {Command=3,SkillMode=4,Den0=0},
 new Spec("second-denominator-negative-skips-second-FP") {Command=3,SkillMode=4,Den1=-1},
 new Spec("both-denominators-nonpositive-no-constant-read") {Command=3,SkillMode=4,Den0=-1,Den1=0},
 new Spec("binary32-rounding-before-multiply") {Command=3,SkillMode=4,Num0=16777217,Den0=1,Num1=1,Den1=3},
 new Spec("masked-invalid-conversion-not-clamped") {Command=3,SkillMode=4,Num0=int.MaxValue,Den0=1,Num1=int.MinValue,Den1=1},
 new Spec("negative-ratios-and-truncating-div10") {Command=3,SkillMode=4,Num0=-1,Den0=3,Num1=-11,Den1=7},
 new Spec("default-timing-full-signed-boundaries") {Command=3,Default0=int.MinValue,Default1=int.MaxValue},
 new Spec("positive-aux-id-lookup-level-before-fresh-id") {Command=3,SkillMode=4,AuxCondition=900,LookupAuxId=901},
 new Spec("final-follow-id-and-unsigned-level-pack") {Command=3,FinalAuxCondition=902,FinalAuxId=902,FinalAuxLevel=255},
 new Spec("actual-id-level-truncated-to-original-width") {Command=3,ActualId=short.MinValue,ActualLevel=sbyte.MinValue,Opaque=255},
 new Spec("normalization-effect-makes-command25-extra-call") {Command=3,AfterCommand=25,FlagsAfterNormalization=0x200},
 new Spec("command25-independent-fresh-flags-and-related") {Command=25,FlagsAfterNormalization=0x200,FlagsFirst=0x200,FlagsSecond=0x200,RelatedMode=2},
 new Spec("packet-fields-fresh-after-required-effect") {Command=3,ChangePacketFieldsAfterNative=true},
 new Spec("dispatch-changes-command2-to3") {Command=2,PostDispatchCommand=3},
 new Spec("dispatch-changes-command3-to2") {Command=3,PostDispatchCommand=2},
 new Spec("dispatch-negative-nonzero-keeps-post-path") {Command=3,Dispatch=-7}
};
foreach(var spec in specs)
{
 var s=new Script();Plan.Build(s,spec);var core=new ConsumerCore(new Roots(s),new Memory(s),new Native(s),new RecordedFp(s,fp),new Constants(s));
 core.ConsumeOne5AF3CC(new Actor(s));Eq(s.Remaining,0,"every strict original-order boundary consumed");operations+=s.Trace.Count;
 cases.Add(new{name=spec.Name,domain=spec.Domain,operations=s.Trace.Count,traceSha256=Digest(s.Trace),trace=hardware?null:s.Trace,actualExecutionOrDeliveryAsserted=false});
}
// Test exact source magic signed/10 arithmetic against the readable /10 form.
int MagicDiv10(int value){long product=(long)value*0x66666667;int high=(int)(product>>32);return (high>>2)-(value>>31);}
int magicChecks=0;
foreach(int v in new[]{int.MinValue,int.MinValue+1,-101,-100,-99,-11,-10,-9,-1,0,1,9,10,11,99,100,101,int.MaxValue-1,int.MaxValue})
{Eq(MagicDiv10(v),v/10,"signed high-multiply SAR2 minus sign is signed/10");magicChecks++;}
uint state=0x73ac29d1;for(int i=0;i<256;i++){state=unchecked(state*1664525+1013904223);int v=unchecked((int)state);Eq(MagicDiv10(v),v/10,"bounded pure arithmetic sample, NOT GS RNG");magicChecks++;}
Eq(ConsumerCore.PackTiming(128,254,500,500),unchecked((int)0x3232fe80),"manual four-byte packing");
Eq(ConsumerCore.PackTiming(128,254,123,-456),unchecked((int)0xd30cfe80),"signed/10 truncation and low-byte pack");
foreach(var row in new[]{(A:1,D:3,Expected:33),(A:-1,D:3,Expected:-33),(A:16777217,D:1,Expected:1677721600),(A:int.MaxValue,D:1,Expected:int.MinValue),(A:5,D:0,Expected:0)})
{Eq(ReferenceConsumerFp.Ratio(row.A,row.D),row.Expected,"explicit rational value boundary");primitives.Add(new{operation="REFERENCE_RATIO",row.A,row.D,result=row.Expected});}
foreach(var row in new[]{(Bits:0x3f800000u,Product:0x42c80000u),(Bits:0xbf800000u,Product:0xc2c80000u),(Bits:0u,Product:0u),(Bits:0x80000000u,Product:0x80000000u),(Bits:0x4b800000u,Product:0x4ec80000u)})
{var actual=fp.Mulss(new(row.Bits),new(0x42c80000));Eq(actual.Bits,row.Product,"manual MULSS by100 vector");primitives.Add(new{operation="MULSS_100",input=$"{row.Bits:x8}",product=$"{actual.Bits:x8}"});}
var queueCases=new List<object>();
foreach(sbyte count in new sbyte[]{0,-1,1})
{
 var s=new Script();s.Expect("Q.R8+78",count);
 if(count>0)
 {
  s.Expect("Q.R8+79",(sbyte)4);s.Expect("Q.slot@96",new Slot(s,"PopSlot"));s.Expect("PopSlot.W32+0=0");
  s.Expect("Q.R8+79",(sbyte)127);s.Expect("Q.W8+79=-128");s.Expect("Q.R8+79",(sbyte)-128);s.Expect("Q.W8+79=-3");
  s.Expect("Q.R8+78",(sbyte)0);s.Expect("Q.W8+78=-1");
 }
 ConsumerQueueCore.Pop5DAACC(new QueueImage(s));Eq(s.Remaining,0,"pop guard/fresh head and count/write sequence");operations+=s.Trace.Count;
 queueCases.Add(new{name="direct-pop-"+count,domain="metadata-observation-projection-not-concurrency-equivalence",operations=s.Trace.Count,traceSha256=Digest(s.Trace),trace=hardware?null:s.Trace});
}
{
 var s=new Script();s.Expect("Q.R8+79",(sbyte)0);s.Expect("Q.W8+79=1");s.Expect("Q.R8+79",(sbyte)5);s.Expect("Q.W8+79=0");
 ConsumerQueueCore.Advance5DAB44(new QueueImage(s));Eq(s.Remaining,0,"advance must reread after byte write, not snapshot AdvanceHead");operations+=s.Trace.Count;
 queueCases.Add(new{name="direct-advance-changed-second-read",domain="metadata-observation-projection-not-concurrency-equivalence",operations=s.Trace.Count,traceSha256=Digest(s.Trace),trace=hardware?null:s.Trace});
}
int stableAdvanceChecks=0;
for(int value=-128;value<=127;value++)
{
 var q=new StableQueue(1,(sbyte)value);ConsumerQueueCore.Advance5DAB44(q);Eq(q.Head,RecoveredCommandLeaves.AdvanceHead((sbyte)value),"stable advance matches exact frozen scalar");
 Eq(string.Join(',',q.Calls),"R79,W79,R79,W79","two head reads and writes even for stable storage");stableAdvanceChecks+=2;
}
int stablePeekChecks=0;
foreach(sbyte count in new sbyte[]{-128,-1,0,1,4,5,127})foreach(sbyte head in new sbyte[]{-128,-1,0,1,4,5,127})
{
 var q=new StableQueue(count,head);var result=ConsumerQueueCore.Peek5DAA8E(q);int? offset=RecoveredCommandLeaves.PeekByteOffset(count,head);
 Eq(q.Offset,offset,"stable peek signed head/24 stride");Eq(result==null,offset==null,"stable peek null count");Eq(string.Join(',',q.Calls),count>0?"R78,R79,ADDRESS":"R78","peek no head read on nonpositive count");stablePeekChecks+=3;
}
var report=new{status="PASS",mode=hardware?"actual-SSE-conversions-with-scripted-native-boundaries":"pure-rational-conversions-with-scripted-native-boundaries",consumerScenarios=cases.Count,queueScenarios=queueCases.Count,checks,strictNamedBoundaryOperations=operations,
 pureArithmetic=new{magicDiv10Checks=magicChecks,generator="self-written bounded test LCG seed73ac29d1; not GS RNG",stableAdvanceStates=256,stableAdvanceChecks,stablePeekStates=49,stablePeekChecks},
 cases,queueCases,primitiveCases=primitives,hardware=new{requested=hardware,executed=hardware,verifiedControlBits=control?.ToString("x8"),controlReadCount=probe?.Reads},
 fullTraceStringsPersisted=!hardware,summaryHashIsNotTheSoleTest="Every scripted step and FP result was strictly checked before hashing; hardware summary avoids duplicated trace payloads.",
 originalExecuted=false,originalEmulated=false,actualSkillExecutionOrDamageAsserted=false,packetDeliveryAsserted=false,originalFpEnvironmentVerified=false,productionAdapterProvided=false};
Console.WriteLine(JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));probe?.Dispose();
sealed class StableQueue(sbyte count,sbyte head):ICommandQueueImage,ICommandSlotImage
{
 public sbyte Count=count,Head=head;public int? Offset;public readonly List<string> Calls=new();
 public sbyte ReadI8(int o){Calls.Add("R"+o.ToString("x"));return o switch{0x78=>Count,0x79=>Head,_=>throw new Exception("Unknown storage")};}
 public void WriteI8(int o,sbyte v){Calls.Add("W"+o.ToString("x"));if(o==0x79)Head=v;else if(o==0x78)Count=v;else throw new Exception("Unknown storage");}
 public ICommandSlotImage SlotAddressAtByteOffset(long o){Calls.Add("ADDRESS");Offset=checked((int)o);return this;}
 public void WriteI32(int o,int v)=>throw new Exception("Stable peek/advance must not write a record");
}
