using GsAiStaticRecovery.Angle;
using System.Text.Json;
int checks=0,scenarios=0,ops=0;
void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
void Test(string name,Action<Fixture,AngleTable> run){var f=new Fixture();try{run(f,new(f,f));}catch(Exception e){throw new Exception(name,e);}scenarios++;ops+=f.Trace.Count;}
Test("same-point-no-distance-no-roots",(f,c)=>{Eq(c.Angle516D81(7,9,7,9),-1);Eq(f.Trace.Count,0);});
Test("distance-zero-no-roots",(f,c)=>{f.Length=(x,y,tx,ty)=>0;Eq(c.Angle516D81(0,0,1,0),-1);Eq(f.Trace.Count,1);});
foreach(var v in new[]{(1,0,48),(-1,0,16),(1,1024,0),(-1,1024,0),(1,-1024,32),(-1,-1024,32),(1,32,49),(1,33,49),(1,31,48)})
 Test("manual-table-vector",(f,c)=>{f.Setup();f.Length=(x,y,tx,ty)=>1024;Eq(c.Angle516D81(0,0,v.Item1,v.Item2),v.Item3);});
Test("wrap-dx-sign-controls-reflection",(f,c)=>{f.Setup();f.Length=(x,y,tx,ty)=>1024;Eq(c.Angle516D81(int.MaxValue,0,int.MinValue,0),48);});
Test("wrap-dy-shift-before-division",(f,c)=>{f.Setup();f.Length=(x,y,tx,ty)=>1024;Eq(c.Angle516D81(0,0,1,1<<22),48);});
Test("best-minus1-no-invented-clamp",(f,c)=>{f.Setup();f.I(0x3ffc,2048);f.Length=(x,y,tx,ty)=>1024;Eq(c.Angle516D81(0,0,-1,2048),-1);Eq(f.Trace.Contains("I@3ffc=2048"),true);});
Test("best-minus1-reflection65-preserved",(f,c)=>{f.Setup();f.I(0x3ffc,2048);f.Length=(x,y,tx,ty)=>1024;Eq(c.Angle516D81(0,0,1,2048),65);});
Test("fresh-best-read-after-loop",(f,c)=>{f.Setup();f.Length=(x,y,tx,ty)=>1024;f.After=e=>{if(e=="I@4044=-64")f.I(0x4040,100);};Eq(c.Angle516D81(0,0,1,0),47);});
Test("fresh-table-root-for-final-read",(f,c)=>{f.Setup();f.I(0x5040,0);f.Length=(x,y,tx,ty)=>1024;f.After=e=>{if(e=="I@4044=-64")f.U(0x3000,0x5000);};Eq(c.Angle516D81(0,0,1,0),48);Eq(f.Trace.Contains("U@3000=5000"),true);});
Test("fresh-best-read-in-distance-compare",(f,c)=>{f.Setup();f.Length=(x,y,tx,ty)=>1024;int reads=0;f.After=e=>{if(e=="I@403c=64"&&++reads==2)f.I(0x403c,100);};Eq(c.Angle516D81(0,0,1,32),48);Eq(f.Trace.Contains("I@403c=100"),true);});
Test("missing-required-distance-fails",(f,c)=>{bool t=false;try{c.Angle516D81(0,0,1,0);}catch(InvalidOperationException){t=true;}Eq(t,true);});
Test("missing-table-fails-not-atan2",(f,c)=>{f.Length=(x,y,tx,ty)=>1;bool t=false;try{c.Angle516D81(0,0,1,0);}catch(KeyNotFoundException){t=true;}Eq(t,true);});
Test("negative-distance-not-absolute-repaired",(f,c)=>{f.Setup();f.Length=(x,y,tx,ty)=>-1024;Eq(c.Angle516D81(0,0,1,1024),32);});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios,checks,storageAndDistanceOperations=ops,requiredUnknownNativeFunctions=1,originalSinTableProvided=false,originalExecuted=false,productionAdapterProvided=false},new JsonSerializerOptions{WriteIndented=true}));
sealed class Fixture:IAngleMemory,IAngleDistance {
 readonly Dictionary<ulong,byte> bytes=new();public List<string> Trace=new();public Func<int,int,int,int,int>? Length;public Action<string>? After;
 void Put(ulong a,ulong v,int n){for(int i=0;i<n;i++)bytes[unchecked(a+(ulong)i)]=(byte)((v>>(8*i))&255);}
 public void U(ulong a,ulong v)=>Put(a,v,8);public void I(ulong a,int v)=>Put(a,unchecked((uint)v),4);
 ulong Get(ulong a,int n){ulong v=0;for(int i=0;i<n;i++)v|=(ulong)bytes[unchecked(a+(ulong)i)]<<(8*i);return v;}
 public int ReadI32(ulong a){int v=unchecked((int)Get(a,4));string e=$"I@{a:x}={v}";Trace.Add(e);After?.Invoke(e);return v;}
 public ulong ReadU64(ulong a){ulong v=Get(a,8);string e=$"U@{a:x}={v:x}";Trace.Add(e);After?.Invoke(e);return v;}
 public int Distance506118(int x,int y,int tx,int ty){Trace.Add($"Distance({x},{y},{tx},{ty})");return Length is null?throw new InvalidOperationException("required original distance"):Length(x,y,tx,ty);}
 public void Setup(){U(0x1e8a8b0,0x3000);U(0x3000,0x4000);for(int i=0;i<=32;i++)I(0x4000+(ulong)i*4,1024-i*64);}
}
