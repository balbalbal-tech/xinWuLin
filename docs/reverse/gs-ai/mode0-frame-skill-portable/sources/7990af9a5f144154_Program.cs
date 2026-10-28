using GsAiStaticRecovery.SkillType;
using GsAiStaticRecovery.SkillLookupPartial;
using System.Text.Json;
sealed class Memory:ISkillTypeMemory {
 public readonly Dictionary<ulong,byte> Bytes=[]; public readonly List<string> Reads=[];
 public Action<ulong,int>? AfterRead {get;set;}
 public void Put(ulong address,ulong value,int width){for(int i=0;i<width;i++)Bytes[address+(ulong)i]=unchecked((byte)(value>>(8*i)));}
 public void I(ulong a,int v)=>Put(a,unchecked((uint)v),4);public void U(ulong a,ulong v)=>Put(a,v,8);
 ulong Read(ulong a,int width){ulong v=0;for(int i=0;i<width;i++)v|=(ulong)Bytes[a+(ulong)i]<<(8*i);Reads.Add($"{a:x}/{width}");AfterRead?.Invoke(a,width);return v;}
 public int ReadI32(ulong a)=>unchecked((int)Read(a,4));public ulong ReadU64(ulong a)=>Read(a,8);
}
sealed class Dispatch(Memory memory):IMode0SkillDispatch {
 public readonly HashSet<ulong> Live=[0x4000,0x4100];public int Result=1,Calls;public (ulong F,ulong R,ulong D,int I,int L,int E) Last;
 public int InvokeCaptured28(ulong function,ulong receiver,ulong data,int id,int level,int existing){
  if(!Live.Contains(receiver))throw new RequiredLookupBoundary("required live canonical receiver");
  if(function!=0x9000)throw new RequiredLookupBoundary("required unknown virtual function");
  if(!memory.Bytes.ContainsKey(receiver))throw new RequiredLookupBoundary("required same backing");
  Calls++;Last=(function,receiver,data,id,level,existing);return Result;
 }
}
sealed class Fixture {
 public readonly Memory M=new();public readonly Dispatch D;public readonly Mode0Lookup Lookup;
 public Fixture(){D=new(M);Lookup=new(M,D);
  // manager1000,map1108,header1110,root1118,node2000. Actual signed tree query.
  M.U(0x1118,0x2000);M.U(0x2010,0);M.U(0x2018,0);M.I(0x2020,7);M.I(0x2024,1);
  M.U(0x10c8,0x3000);M.I(0x307c,5);M.I(0x304c,707);
  M.U(0x10d0,0x3500);M.U(0x3508,0x4000);M.U(0x4000,0x5000);M.U(0x4100,0x5100);
  M.U(0x5028,0x9000);M.U(0x5128,0x9000);M.U(0x10f0,0x6000);
 }
 public ulong Go(int id=7,int level=2,int mode=0,int last=-1)=>Lookup.Lookup6C0140Partial(0x1000,id,level,mode,last);
}
static class Program {
 static int checks,scenarios;
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"expected {b}, actual {a}");}
 static void Test(Action<Fixture> a){var f=new Fixture();a(f);scenarios++;}
 static void Required(Action a){checks++;try{a();}catch(RequiredLookupBoundary){return;}throw new Exception("required boundary not raised");}
 static void Main(){
  Test(f=>{Eq(f.Go(),0x4000UL);Eq(f.D.Calls,1);Eq(f.D.Last,(0x9000UL,0x4000UL,0x6000UL,707,2,1));});
  Test(f=>{f.D.Result=0;Eq(f.Go(),0UL);Eq(f.D.Calls,1);});
  Test(f=>{f.D.Result=-1;Eq(f.Go(),0x4000UL);});
  Test(f=>{Eq(f.Go(id:8),0UL);Eq(f.D.Calls,0);Eq(f.M.Reads.Contains("10c8/8"),false);});
  Test(f=>{f.M.I(0x2024,0);Eq(f.Go(),0UL);Eq(f.D.Calls,0);});
  Test(f=>{f.M.I(0x2024,-5);Eq(f.Go(),0UL);});
  Test(f=>{Eq(f.Go(level:0),0UL);Eq(f.M.Reads.Contains("10c8/8"),false);});
  Test(f=>{Eq(f.Go(level:-1),0UL);});
  Test(f=>{Eq(f.Go(level:6),0UL);Eq(f.M.Reads.Contains("10d0/8"),false);});
  Test(f=>{Eq(f.Go(level:5),0x4000UL);});
  Test(f=>{Required(()=>f.Go(mode:1));Eq(f.M.Reads.Count,0);});
  Test(f=>{f.M.U(0x3508,0);Required(()=>f.Go());Eq(f.D.Calls,0);});
  Test(f=>{f.D.Live.Remove(0x4000);Required(()=>f.Go());});
  Test(f=>{f.M.U(0x5028,0x9999);Required(()=>f.Go());});
  Test(f=>{f.M.AfterRead=(a,w)=>{if(a==0x3508)f.M.U(0x3508,0x4100);};Eq(f.Go(),0x4100UL);Eq(f.D.Last.R,0x4100UL);});
  Test(f=>{f.M.U(0x3608,0x4100);f.M.AfterRead=(a,w)=>{if(a==0x3508)f.M.U(0x10d0,0x3600);};Eq(f.Go(),0x4100UL);});
  Test(f=>{f.M.I(0x604c,909);f.M.AfterRead=(a,w)=>{if(a==0x5028){f.M.U(0x5028,0x9999);f.M.U(0x10c8,0x6000);f.M.U(0x10f0,0x7000);}};Eq(f.Go(),0x4000UL);Eq(f.D.Last,(0x9000UL,0x4000UL,0x7000UL,909,2,1));});
  Test(f=>{Eq(f.Go(last:123),0x4000UL);});
  Test(f=>{f.M.AfterRead=(a,w)=>{if(a==0x10f0)f.M.U(0x3508,0x4100);};Eq(f.Go(),0x4000UL);Eq(f.D.Last.R,0x4000UL);});
  Test(f=>{for(ulong a=0x5028;a<0x5030;a++)f.M.Bytes.Remove(a);bool fault=false;try{f.Go();}catch(KeyNotFoundException){fault=true;}Eq(fault,true);Eq(f.D.Calls,0);});
  Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_PARTIAL_MODE0_CACHE_CONTROL_ONLY",scenarios,checks,notFullLookup=true,originalExecuted=false}));
 }
}
