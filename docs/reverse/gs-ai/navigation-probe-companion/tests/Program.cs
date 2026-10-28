using GsAiStaticRecovery.NavigationProbe;
using System.Text.Json;
int checks=0;var rows=new List<object>();
void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
void Test(string name,Action<Fixture> run){var f=new Fixture();try{run(f);}catch(Exception e){throw new Exception(name+" "+string.Join("|",f.Trace),e);}rows.Add(new{name,flags=f.Flags,trace=f.Trace.ToArray()});}
void Angle0(Fixture f){f.Angle=(x,y,tx,ty)=>{Eq(x,0);Eq(y,0);return 0;};}
Test("world-flag-match-before-distance",f=>{Angle0(f);f.Flag=(w,x,y)=>{Eq(w,0x3000UL);Eq(x,31);Eq(y,0);return 1;};Eq(f.Core.Probe5EA968(0x1118,31,0,1),0);Eq(f.Flags,1);});
Test("explicit-clear-and-near-positive",f=>{Angle0(f);f.Flag=(w,x,y)=>0;Eq(f.Core.Probe5EA968(0x1118,31,0,1),1);Eq(f.Flags,1);});
Test("exact31-boundary-continues",f=>{Angle0(f);f.Flag=(w,x,y)=>0;Eq(f.Core.Probe5EA968(0x1118,62,0,1),1);Eq(f.Flags,2);});
Test("100-step-exhaustion-rejects",f=>{Angle0(f);f.Flag=(w,x,y)=>0;Eq(f.Core.Probe5EA968(0x1118,4000,0,1),0);Eq(f.Flags,100);Eq(f.Trace.Contains("Flag(3000,3100,0)"),true);});
Test("100th-step-near-still-positive",f=>{Angle0(f);f.Flag=(w,x,y)=>0;Eq(f.Core.Probe5EA968(0x1118,3100,0,1),1);Eq(f.Flags,100);});
Test("second-step-blocked",f=>{Angle0(f);f.Flag=(w,x,y)=>(byte)(f.Flags==2?1:0);Eq(f.Core.Probe5EA968(0x1118,93,0,1),0);Eq(f.Flags,2);});
Test("flag-byte-not-nonzero-boolean",f=>{Angle0(f);f.Flag=(w,x,y)=>255;Eq(f.Core.Probe5EA968(0x1118,31,0,1),1);});
Test("negative-rejected-flag-never-equals-byte",f=>{Angle0(f);f.Flag=(w,x,y)=>255;Eq(f.Core.Probe5EA968(0x1118,31,0,-1),1);});
Test("fresh-world-index-after-global-root",f=>{Angle0(f);f.I(0x9074,-1);f.Flag=(w,x,y)=>{Eq(w,0x2390UL);return 1;};f.After=e=>{if(e=="U@6000=7000")f.U(0x1118,0x9000);};Eq(f.Core.Probe5EA968(0x1118,31,0,1),0);});
Test("fresh-owner-not-supplied-actor-assumption",f=>{int n=0;f.After=e=>{if(e=="U@1118=1000"&&++n==1)f.U(0x1118,0xbeef);};bool t=false;try{f.Core.Probe5EA968(0x1118,31,0,1);}catch(InvalidOperationException){t=true;}Eq(t,true);Eq(f.Angles,0);});
Test("required-angle-no-default",f=>{bool t=false;try{f.Core.Probe5EA968(0x1118,31,0,1);}catch(InvalidOperationException){t=true;}Eq(t,true);Eq(f.Flags,0);});
Test("required-world-flag-no-default",f=>{Angle0(f);bool t=false;try{f.Core.Probe5EA968(0x1118,31,0,1);}catch(InvalidOperationException){t=true;}Eq(t,true);});
foreach(var v in new[]{(0,0,0,0,31,0),(31,0,0,0,31,1),(30,0,0,0,31,0),(0,31,0,0,31,1),(int.MaxValue,0,-1,0,31,0),(50000,0,0,0,31,0),(0,0,0,0,0,1)})
 Test("wrap32-square-signed-compare",f=>Eq(NavigationProbe.Outside5EA5F0(0,v.Item1,v.Item2,v.Item3,v.Item4,v.Item5),v.Item6));
Test("direction-product-wrap32",f=>{Angle0(f);f.I(0x5000,int.MaxValue);f.Flag=(w,x,y)=>{Eq(x,2097151);Eq(y,0);return 1;};Eq(f.Core.Probe5EA968(0x1118,0,0,1),0);});
Test("fresh-world-root-second-iteration",f=>{Angle0(f);f.U(0x8000,0xa000);f.Flag=(w,x,y)=>{if(f.Flags==1){Eq(w,0x3000UL);f.U(0x1e8df68,0x8000);return 0;}Eq(w,0xa000UL);Eq(x,62);return 1;};Eq(f.Core.Probe5EA968(0x1118,1000,0,1),0);Eq(f.Flags,2);});
Test("fresh-direction-table-on-second-step",f=>{Angle0(f);f.Flag=(w,x,y)=>{if(f.Flags==1){f.I(0x5000,2048);return 0;}Eq(x,124);return 1;};Eq(f.Core.Probe5EA968(0x1118,1000,0,1),0);});
Test("same-canonical-owner-view",f=>{Eq(ReferenceEquals(f.RequirePositionActor(0x1000),f.RequirePositionActor(0x1000)),true);});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios=rows.Count,checks,requiredUnknownNativeFunctions=2,positiveResultsUseExplicitFixtures=true,originalExecuted=false,productionAdapterProvided=false,rows},new JsonSerializerOptions{WriteIndented=true}));
