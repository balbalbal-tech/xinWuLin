using GsRecovery.Slot20New20261029;
using GsAiStaticRecovery.SkillType;
using GsAiStaticRecovery.KSkillFields;
using System.Text.Json;
static class Program {
 const ulong Skill=0x40000,Actor=0x1000,Modifier=Actor+0x1928,Table=0x1c228b0,OuterNode=0x70000,InnerNode=0x71000;
 static int checks;static List<string> cases=new();
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a} != {b}");}
 static void Case(string n,Action a){a();cases.Add(n);}
 static void Fails<T>(Action a)where T:Exception {try{a();}catch(T){checks++;return;}throw new Exception("expected required failure");}
 static (Memory,Dispatch,Slot20) New(){var m=new Memory();m.U(Skill,Table);m.U(Table+0x18,0x6b1400);m.I(Skill+8,7);m.I(Skill+3*352+3*4+0x98,100);var d=new Dispatch(m,Skill);return(m,d,new(m,d));}
 static void Maps(Memory m,int id=7,int selector=3,int category=1,int addend=10,int percent=20,ulong receiver=Modifier) {
  ulong outer=unchecked(receiver+((ulong)category*3+1)*16);m.U(outer+16,OuterNode);m.I(OuterNode+32,id);m.U(OuterNode+16,0);m.U(OuterNode+24,0);
  m.U(OuterNode+0x28+16,InnerNode);m.I(InnerNode+32,selector);m.U(InnerNode+16,0);m.U(InnerNode+24,0);m.I(InnerNode+0x28,addend);m.I(InnerNode+0x2c,percent);
 }
 static int Oracle(int v,int add,int percent){long factor=((long)percent+100)&0xffffffffL;if(factor>=0x80000000L)factor-=0x100000000L;long product=((long)v*factor)&0xffffffffL;if(product>=0x80000000L)product-=0x100000000L;long result=((long)add+product/100)&0xffffffffL;if(result>=0x80000000L)result-=0x100000000L;return (int)result;}
 static void Main(){
 Case("actorzero still realvirtual18 beforeguard noID",()=>{var(m,_,s)=New();m.Data.Remove(Skill+8);Eq(s.Read6AB57E(Skill,3,3,0),100);Eq(m.Events.Contains("4:40008"),false);});
 Case("actualouterempty returnsunmodified",()=>{var(m,_,s)=New();m.U(Modifier+64+16,0);Eq(s.Read6AB57E(Skill,3,3,Actor),100);});
 Case("realnestedmap modifier hit",()=>{var(m,_,s)=New();Maps(m);Eq(s.Read6AB57E(Skill,3,3,Actor),130);Eq(string.Join(',',m.Events.TakeLast(2)),"4:71028,4:7102c");});
 Case("categoryguards noreads",()=>{var(m,_,s)=New();foreach(int cat in new[]{int.MinValue,-1,3,int.MaxValue})Eq(s.FindCC2040(0,0,cat,0),0UL);Eq(m.Events.Count,0);});
 Case("categorieszeroonetwo",()=>{foreach(int cat in new[]{0,1,2}){var(m,_,s)=New();Maps(m,category:cat);Eq(s.FindCC2040(Modifier,7,cat,3),InnerNode+36);}});
 Case("signednegativeextreme keys",()=>{foreach(int id in new[]{int.MinValue,-7,0,int.MaxValue})foreach(int selector in new[]{int.MinValue,-3,0,int.MaxValue}){var(m,_,s)=New();Maps(m,id,selector);Eq(s.FindCC2040(Modifier,id,1,selector),InnerNode+36);}});
 Case("outermiss doesnotreadinner",()=>{var(m,_,s)=New();Maps(m);Eq(s.FindCC2040(Modifier,-7,1,3),0UL);Eq(m.Events.Contains("8:70038"),false);});
 Case("innerempty actualmiss",()=>{var(m,_,s)=New();Maps(m);m.U(OuterNode+0x38,0);Eq(s.ApplyCC214E(Modifier,7,1,3,-44),-44);});
 Case("innermiss noentryreads",()=>{var(m,_,s)=New();Maps(m);Eq(s.ApplyCC214E(Modifier,7,1,-3,55),55);Eq(m.Events.Contains("4:71028"),false);});
 Case("arithmeticedges factorproductaddwrap signedtrunc",()=>{foreach(int v in new[]{int.MinValue,-101,-1,0,1,101,int.MaxValue})foreach(int add in new[]{int.MinValue,-1,0,int.MaxValue})foreach(int percent in new[]{int.MinValue,-101,-100,-99,0,100,int.MaxValue}){var(m,_,s)=New();Maps(m,addend:add,percent:percent);Eq(s.ApplyCC214E(Modifier,7,1,3,v),Oracle(v,add,percent));}});
 Case("IDfresh after actualvirtual18",()=>{var(m,d,s)=New();Maps(m,id:8);d.After=()=>m.I(Skill+8,8);Eq(s.Read6AB57E(Skill,3,3,Actor),130);});
 Case("capturedfunction beforetable mutation",()=>{var(m,_,s)=New();m.After=(a,n)=>{if(a==Table+0x18)m.U(Table+0x18,0xdead);};Eq(s.Read6AB57E(Skill,3,3,0),100);});
 Case("percentfresh after capturedaddend",()=>{var(m,_,s)=New();Maps(m);m.After=(a,n)=>{if(a==InnerNode+0x28){m.I(InnerNode+0x28,999);m.I(InnerNode+0x2c,100);}};Eq(s.ApplyCC214E(Modifier,7,1,3,100),210);});
 Case("unknownvirtual required evenactorzero",()=>{var(m,_,s)=New();m.U(Table+0x18,0xdead);Fails<InvalidOperationException>(()=>s.Read6AB57E(Skill,3,3,0));});
 Case("unknownreceiver identity required",()=>{var(m,_,s)=New();m.U(0x50000,Table);Fails<InvalidOperationException>(()=>s.Read6AB57E(0x50000,3,3,0));});
 Case("missingfield notsuccessfulzero",()=>{var(m,_,s)=New();m.Data.Remove(Skill+3*352+3*4+0x98);Fails<KeyNotFoundException>(()=>s.Read6AB57E(Skill,3,3,0));});
 Case("missingmap notactualmiss",()=>{var(_,_,s)=New();Fails<KeyNotFoundException>(()=>s.Read6AB57E(Skill,3,3,Actor));});
 Case("missingpercent required afteraddend",()=>{var(m,_,s)=New();Maps(m);m.Data.Remove(InnerNode+0x2c);Fails<KeyNotFoundException>(()=>s.ApplyCC214E(Modifier,7,1,3,100));Eq(m.Events.Last(),"4:7102c");});
 Case("fieldnegative selectors levels actualleaf",()=>{foreach(int selector in new[]{-3,0,3})foreach(int level in new[]{-1,0,3}){var(m,_,s)=New();ulong a=unchecked(Skill+(ulong)(long)level*352+(ulong)(long)selector*4+0x98);m.I(a,-123);Eq(s.Read6AB57E(Skill,selector,level,0),-123);}});
 Case("manager pointerwrap actualnestedtree",()=>{var(m,_,s)=New();ulong receiver=unchecked(0UL-64UL);Maps(m,receiver:receiver);Eq(s.FindCC2040(receiver,7,1,3),InnerNode+36);Eq(m.Events.Contains("8:10"),true);});
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_RECONSTRUCTED_SLOT20_PARTIAL_VIRTUAL_BOUNDARY",scenarios=cases.Count,checks,cases}));
 }
}
sealed class Memory:ISkillTypeMemory,IKSkillFieldMemory {
 public Dictionary<ulong,byte> Data=new();public List<string> Events=new();public Action<ulong,int>? After;
 public void Put(ulong a,ulong v,int n){for(int i=0;i<n;i++)Data[unchecked(a+(ulong)i)]=unchecked((byte)(v>>(8*i)));}
 public void U(ulong a,ulong v)=>Put(a,v,8);public void I(ulong a,int v)=>Put(a,unchecked((uint)v),4);
 ulong Read(ulong a,int n){Events.Add($"{n}:{a:x}");ulong v=0;for(int i=0;i<n;i++)v|=(ulong)Data[unchecked(a+(ulong)i)]<<(8*i);After?.Invoke(a,n);return v;}
 public ulong ReadU64(ulong a)=>Read(a,8);public int ReadI32(ulong a)=>unchecked((int)Read(a,4));
}
sealed class Dispatch(Memory backing,ulong canonicalReceiver):ISlot18Dispatch {
 public Action? After;
 public int InvokeCaptured(ulong fn,ulong receiver,int selector,int level){if(receiver!=canonicalReceiver||fn!=0x6b1400)throw new InvalidOperationException("required canonical receiver and known captured virtual18");int v=new KSkillLeaves(backing).Field6B1400(receiver,selector,level);After?.Invoke();return v;}
}
