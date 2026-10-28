using GsAiStaticRecovery.Direction;
using System.Text.Json;
int checks=0,scenarios=0,ops=0;
void Eq(int a,int b){checks++;if(a!=b)throw new Exception($"{a}!={b}");}
void Test(string name,Action<Memory,DirectionTable> run){var m=new Memory();try{run(m,new(m));if(m.Q.Count!=0)throw new Exception("remaining reads");}catch(Exception e){throw new Exception(name,e);}scenarios++;ops+=m.Count;}
foreach(int dir in new[]{int.MinValue,-1,0,1,63,64,127,int.MaxValue})
 foreach(int divisions in new[]{int.MinValue,-1,0,1,64,int.MaxValue})
 Test("signed boundary and scaling",(m,c)=>{
 if(dir<0||dir>=divisions)Eq(c.Table4C16D0(0,dir,divisions),-1);
 else {int index=unchecked(dir<<6)/divisions;m.I(unchecked(0x4000UL+(ulong)((long)index*4)),123);Eq(c.Table4C16D0(0x4000,dir,divisions),123);}
 });
foreach(int dir in new[]{-1,0,63,64})
 foreach(bool x in new[]{false,true})
 Test("wrapper reads roots even invalid",(m,c)=>{
 m.U(x?0x1e8c050UL:0x1e8a8b0UL,0x1000);m.U(0x1000,0x4000);
 if(dir>=0&&dir<64)m.I(0x4000UL+(ulong)dir*4,-99);
 Eq(x?c.Direction5D787E(dir,64):c.Direction5D7854(dir,64),dir>=0&&dir<64?-99:-1);
 });
Test("wrap32 negative scaled index",(m,c)=>{m.I(0x3f04,9);Eq(c.Table4C16D0(0x4000,1<<25,(1<<25)+1),9);});
Test("fresh wrapper root twice",(m,c)=>{m.U(0x1e8c050,0x1000);m.U(0x1000,0x4000);m.I(0x4000,1);m.U(0x1e8c050,0x2000);m.U(0x2000,0x5000);m.I(0x5000,2);Eq(c.Direction5D787E(0,64),1);Eq(c.Direction5D787E(0,64),2);});
Test("wrap table address",(m,c)=>{m.I(0,77);Eq(c.Table4C16D0(ulong.MaxValue-3,1,64),77);});
Test("missing-table-read-is-not-default",(m,c)=>{bool t=false;try{c.Direction5D787E(0,64);}catch(InvalidOperationException){t=true;}Eq(t?1:0,1);});
foreach(var vector in new[]{(45,360,8),(90,360,16),(359,360,63),(1,3,21),(2,3,42)})
 Test("manual scale vector",(m,c)=>{m.I(0x4000UL+(ulong)vector.Item3*4,42);Eq(c.Table4C16D0(0x4000,vector.Item1,vector.Item2),42);});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios,checks,strictOperations=ops,originalTableDataProvided=false,originalExecuted=false,productionAdapterProvided=false},new JsonSerializerOptions{WriteIndented=true}));
sealed class Memory:IDirectionMemory {
 public Queue<(bool Wide,ulong Address,ulong Value)> Q=new();public int Count;
 public void I(ulong a,int v)=>Q.Enqueue((false,a,unchecked((uint)v)));public void U(ulong a,ulong v)=>Q.Enqueue((true,a,v));
 ulong R(bool wide,ulong a){if(Q.Count==0)throw new InvalidOperationException("required storage missing");var e=Q.Dequeue();if(e.Wide!=wide||e.Address!=a)throw new Exception($"{a:x}!={e.Address:x}");Count++;return e.Value;}
 public int ReadI32(ulong a)=>unchecked((int)R(false,a));public ulong ReadU64(ulong a)=>R(true,a);
}
