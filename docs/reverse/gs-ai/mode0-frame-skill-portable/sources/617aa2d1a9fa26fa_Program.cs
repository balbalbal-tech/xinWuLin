using System.Text.Json;
using GsAiStaticRecovery.Compiled;
int checks=0;var rows=new List<object>();
void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
var initial=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"initial-table.json"))).RootElement.GetProperty("values").EnumerateArray().Select(v=>v.GetInt32()).ToArray();
void Test(string name,Action<Fixture,TickBridge,ActiveAttack2Core> run){var f=new Fixture(initial);f.M.AfterRead=null;f.M.AfterWrite=null;foreach(int o in new[]{0xf64,0xefc,0xf08,0xf04,0xf20,0xf00,0xf24,0xf5c,0x138})f.M.I(0x1000+(ulong)o,0);foreach(ulong a in new[]{0x1000UL,0x8000UL,0xa000UL}){f.M.I(a+0xe8,-1);f.M.I(a+0x4c4,0);f.M.I(a+0x4c0,0);f.M.Put(a+0xd6,1,2);}f.M.Put(0x10d6,5,2);f.M.U(0x90040,0);f.M.I(0x301c,100);f.M.I(0x129f94,1);f.M.I(0x129f88,1);f.M.I(0x100c,3);f.M.I(0xb0008,4);f.M.U(0xb1018,0x1000);f.M.U(0xb1000,0);var n=new TickBridge(f){ActorVirtual=()=>1,Distance=(a,b)=>10};var c=new ActiveAttack2Core(n);Eq(c.TickE09052(f.A),1);Eq(f.A.ReadU32(0xefc),11U);f.M.I(0x1f1c,90);f.M.I(0x1f18,10);f.M.I(0x127c,0);foreach(int o in new[]{0xf4c,0xf50,0xf54,0xf58})f.M.I(0x1000+(ulong)o,1);run(f,n,c);rows.Add(new{name,n.Searches,n.Distances});}

void StopsAt(ActiveAttack2Core c,Fixture f,string boundary){bool stop=false;try{c.TickE09052(f.A);}catch(InvalidOperationException e)when(e.Message==boundary){stop=true;}Eq(stop,true);Eq(f.A.ReadU32(0xefc),11U);}
const string Position="required original Position5FFC8A",Rng="required original RNG";
Test("elapsed-equality-does-not-select",(f,n,c)=>StopsAt(c,f,Position));
Test("elapsed-above-threshold-enters-selection-required-rng",(f,n,c)=>{f.M.I(0x301c,101);StopsAt(c,f,Rng);Eq(n.Rands,1);});
Test("elapsed-below-threshold",(f,n,c)=>{f.M.I(0x1f1c,95);StopsAt(c,f,Position);Eq(n.Rands,0);});
Test("fresh-second-f18-affects-threshold",(f,n,c)=>{f.M.I(0x301c,115);f.M.I(0x127c,100);f.M.AfterRead=t=>{if(t.StartsWith("R4@1f18="))f.M.I(0x1f18,20);};StopsAt(c,f,Position);Eq(n.Rands,0);});
Test("threshold-multiply-wrap32",(f,n,c)=>{f.M.I(0x301c,101);f.M.I(0x127c,int.MaxValue);StopsAt(c,f,Rng);});
Test("elapsed-subtract-wrap32",(f,n,c)=>{f.M.I(0x301c,int.MinValue);f.M.I(0x1f20,int.MinValue);f.M.I(0x1f1c,int.MaxValue);StopsAt(c,f,Position);});
Test("frame-reloads-global-root-each-invocation",(f,n,c)=>{Eq(n.Frame4D4A8A(),100U);f.M.U(0x1e8e4c8,0x60000);f.M.I(0x6001c,222);Eq(n.Frame4D4A8A(),222U);});
Test("frame-captures-root-before-mutating-GOT",(f,n,c)=>{f.M.I(0x6001c,222);f.M.AfterRead=t=>{if(t.StartsWith("R8@1e8e4c8="))f.M.U(0x1e8e4c8,0x60000);};Eq(n.Frame4D4A8A(),100U);Eq(n.Frame4D4A8A(),222U);});
Test("missing-frame-memory-not-default-zero",(f,n,c)=>{f.M.Bytes.Remove(0x301c);bool fault=false;try{n.Frame4D4A8A();}catch(KeyNotFoundException){fault=true;}Eq(fault,true);});
Test("caller-world-root-read-precedes-frame-global-root",(f,n,c)=>{f.M.I(0x6001c,333);f.M.AfterRead=t=>{if(t.StartsWith("R8@1e8df68="))f.M.U(0x1e8e4c8,0x60000);};Eq(n.Frame4D4A8A(),333U);});
Test("missing-caller-root-is-not-skipped",(f,n,c)=>{f.M.Bytes.Remove(0x1e8df68);bool fault=false;try{n.Frame4D4A8A();}catch(KeyNotFoundException){fault=true;}Eq(fault,true);});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_FRAME_RETENTION_PARTIAL_BOUNDARIES",scenarios=rows.Count,checks,actualFrameSourceReused=true,selectionAndMovementStillRequired=true,originalExecuted=false,rows},new JsonSerializerOptions{WriteIndented=true}));
